using System.Text.RegularExpressions;
using CashRadar.Data;
using CashRadar.Models.Enums;
using CashRadar.ViewModels.Atm;
using CashRadar.ViewModels.Search;
using Microsoft.EntityFrameworkCore;

namespace CashRadar.Services
{
    public partial class AtmSearchService : IAtmSearchService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ICashAvailabilityService _cashAvailabilityService;

        public AtmSearchService(
            ApplicationDbContext dbContext,
            ICashAvailabilityService cashAvailabilityService)
        {
            _dbContext = dbContext;
            _cashAvailabilityService = cashAvailabilityService;
        }

        public async Task<AtmSearchPageViewModel> SearchAsync(
            AtmSearchCriteriaViewModel criteria,
            CancellationToken cancellationToken = default)
        {
            criteria ??= new AtmSearchCriteriaViewModel();
            var validationMessages = new List<string>();

            var city = NormalizeOptional(criteria.City, 100, "City", validationMessages);
            var area = NormalizeOptional(criteria.Area, 100, "Area", validationMessages);
            var pinCode = string.IsNullOrWhiteSpace(criteria.PinCode) ? null : criteria.PinCode.Trim();

            if (pinCode is not null && !PinPrefixRegex().IsMatch(pinCode))
            {
                validationMessages.Add("PIN code filter must contain digits only (up to 10 digits).");
                pinCode = null;
            }

            // Default to Active when StatusFilter is omitted; accept "All" explicitly to show all statuses.
            var rawStatus = string.IsNullOrWhiteSpace(criteria.StatusFilter)
                ? nameof(OperationalStatus.Active)
                : criteria.StatusFilter.Trim();

            OperationalStatus? statusFilter = null;
            string effectiveStatusValue;

            if (string.Equals(rawStatus, AtmSearchCriteriaViewModel.AllStatusesValue, StringComparison.OrdinalIgnoreCase))
            {
                statusFilter = null;
                effectiveStatusValue = AtmSearchCriteriaViewModel.AllStatusesValue;
            }
            else if (Enum.TryParse<OperationalStatus>(rawStatus, ignoreCase: true, out var parsedStatus)
                     && Enum.IsDefined(parsedStatus))
            {
                statusFilter = parsedStatus;
                effectiveStatusValue = parsedStatus.ToString();
            }
            else
            {
                validationMessages.Add("Invalid operational status filter; showing Active ATMs.");
                statusFilter = OperationalStatus.Active;
                effectiveStatusValue = nameof(OperationalStatus.Active);
            }

            var pageSize = Math.Clamp(
                criteria.PageSize <= 0 ? AtmSearchCriteriaViewModel.DefaultPageSize : criteria.PageSize,
                1,
                AtmSearchCriteriaViewModel.MaxPageSize);
            var requestedPage = Math.Max(1, criteria.Page);

            // Load service options once (no private fields).
            var allServices = await _dbContext.AtmServiceTypes
                .AsNoTracking()
                .OrderBy(s => s.ServiceName)
                .Select(s => new { s.ServiceId, s.ServiceName })
                .ToListAsync(cancellationToken);

            var validServiceIdSet = allServices.Select(s => s.ServiceId).ToHashSet();
            var submittedServiceIds = criteria.ServiceIds ?? [];
            var validSelectedServiceIds = new List<long>();

            if (submittedServiceIds.Count > 0)
            {
                if (submittedServiceIds.Any(id => id <= 0 || !validServiceIdSet.Contains(id)))
                {
                    validationMessages.Add("One or more selected service filters are invalid and were ignored.");
                }

                validSelectedServiceIds = submittedServiceIds
                    .Where(id => id > 0 && validServiceIdSet.Contains(id))
                    .Distinct()
                    .ToList();
            }

            var selectedSet = validSelectedServiceIds.ToHashSet();
            var availableServices = allServices.Select(s => new ServiceCheckboxOptionViewModel
            {
                ServiceId = s.ServiceId,
                ServiceName = s.ServiceName,
                IsSelected = selectedSet.Contains(s.ServiceId)
            }).ToList();

            // Base public directory query: soft-active ATMs only.
            var query = _dbContext.Atms
                .AsNoTracking()
                .Where(a => a.IsActive);

            if (statusFilter.HasValue)
            {
                query = query.Where(a => a.OperationalStatus == statusFilter.Value);
            }

            if (city is not null)
            {
                query = query.Where(a => a.City.Contains(city));
            }

            if (area is not null)
            {
                query = query.Where(a => a.Area.Contains(area));
            }

            if (pinCode is not null)
            {
                query = query.Where(a => a.PinCode.StartsWith(pinCode));
            }

            // Match ANY selected service (OR semantics, preserving original CashRadar behavior).
            if (validSelectedServiceIds.Count > 0)
            {
                query = query.Where(a => a.ServiceMappings.Any(m => validSelectedServiceIds.Contains(m.ServiceId)));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling((double)totalCount / pageSize);
            var effectivePage = totalPages == 0 ? 1 : Math.Min(requestedPage, totalPages);

            var projectedPage = await query
                .OrderBy(a => a.BranchName)
                .ThenBy(a => a.AtmId)
                .Skip((effectivePage - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new
                {
                    a.AtmId,
                    a.AtmCode,
                    a.BranchName,
                    a.AddressLine,
                    a.Area,
                    a.City,
                    a.State,
                    a.PinCode,
                    a.ContactDetails,
                    a.OperationalStatus,
                    SupportedServices = a.ServiceMappings
                        .OrderBy(m => m.ServiceType.ServiceName)
                        .Select(m => m.ServiceType.ServiceName)
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            // Single batch latest-snapshot query (avoids N+1 and never sums history).
            var pageAtmIds = projectedPage.Select(a => a.AtmId).ToList();
            var latestCashMap = await _cashAvailabilityService.GetCurrentCashSnapshotsForAtmsAsync(
                pageAtmIds, cancellationToken);

            var items = projectedPage.Select(a =>
            {
                latestCashMap.TryGetValue(a.AtmId, out var snapshot);
                return new AtmSearchResultItemViewModel
                {
                    AtmId = a.AtmId,
                    AtmCode = a.AtmCode,
                    BranchName = a.BranchName,
                    AddressLine = a.AddressLine,
                    Area = a.Area,
                    City = a.City,
                    State = a.State,
                    PinCode = a.PinCode,
                    ContactDetails = a.ContactDetails,
                    OperationalStatus = a.OperationalStatus,
                    SupportedServices = a.SupportedServices,
                    EstimatedCash = snapshot?.TotalEstimatedCash,
                    LastUpdatedUtc = snapshot?.UpdateTimeUtc,
                    FreshnessStatus = snapshot?.FreshnessStatus ?? FreshnessStatus.NotAvailable
                };
            }).ToList();

            return new AtmSearchPageViewModel
            {
                Criteria = new AtmSearchCriteriaViewModel
                {
                    City = city,
                    Area = area,
                    PinCode = pinCode,
                    StatusFilter = effectiveStatusValue,
                    ServiceIds = validSelectedServiceIds,
                    Page = effectivePage,
                    PageSize = pageSize
                },
                AvailableServices = availableServices,
                Items = items,
                ValidationMessages = validationMessages,
                TotalCount = totalCount,
                Page = effectivePage,
                PageSize = pageSize
            };
        }

        public async Task<AtmPublicDetailsViewModel?> GetPublicDetailsAsync(
            long atmId,
            CancellationToken cancellationToken = default)
        {
            if (atmId <= 0)
            {
                return null;
            }

            var atm = await _dbContext.Atms
                .AsNoTracking()
                .Where(a => a.AtmId == atmId && a.IsActive)
                .Select(a => new
                {
                    a.AtmId,
                    a.AtmCode,
                    a.BranchName,
                    a.AddressLine,
                    a.Area,
                    a.City,
                    a.State,
                    a.PinCode,
                    a.ContactDetails,
                    a.OperationalStatus,
                    SupportedServices = a.ServiceMappings
                        .OrderBy(m => m.ServiceType.ServiceName)
                        .Select(m => m.ServiceType.ServiceName)
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (atm is null)
            {
                return null;
            }

            var snapshot = await _cashAvailabilityService.GetCurrentCashSnapshotAsync(atm.AtmId, cancellationToken);

            return new AtmPublicDetailsViewModel
            {
                AtmId = atm.AtmId,
                AtmCode = atm.AtmCode,
                BranchName = atm.BranchName,
                AddressLine = atm.AddressLine,
                Area = atm.Area,
                City = atm.City,
                State = atm.State,
                PinCode = atm.PinCode,
                ContactDetails = atm.ContactDetails,
                OperationalStatus = atm.OperationalStatus,
                SupportedServices = atm.SupportedServices,
                EstimatedCash = snapshot.TotalEstimatedCash,
                LastUpdatedUtc = snapshot.UpdateTimeUtc,
                FreshnessStatus = snapshot.FreshnessStatus,
                DenominationBreakdown = snapshot.Breakdown
            };
        }

        public async Task<HomeLandingViewModel> GetLandingPageAsync(
            int recentCount = 6,
            CancellationToken cancellationToken = default)
        {
            var take = Math.Clamp(recentCount, 1, 12);

            var services = await _dbContext.AtmServiceTypes
                .AsNoTracking()
                .OrderBy(s => s.ServiceName)
                .Select(s => new ServiceCheckboxOptionViewModel
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    IsSelected = false
                })
                .ToListAsync(cancellationToken);

            // Recently updated soft-active ATMs (strictly those with at least one snapshot).
            var recentProjected = await _dbContext.Atms
                .AsNoTracking()
                .Where(a => a.IsActive && a.CashUpdates.Any())
                .Select(a => new
                {
                    a.AtmId,
                    a.AtmCode,
                    a.BranchName,
                    a.AddressLine,
                    a.Area,
                    a.City,
                    a.State,
                    a.PinCode,
                    a.ContactDetails,
                    a.OperationalStatus,
                    SupportedServices = a.ServiceMappings
                        .OrderBy(m => m.ServiceType.ServiceName)
                        .Select(m => m.ServiceType.ServiceName)
                        .ToList(),
                    LatestUpdateTimeUtc = a.CashUpdates.Max(c => c.UpdateTimeUtc)
                })
                .OrderByDescending(a => a.LatestUpdateTimeUtc)
                .ThenBy(a => a.AtmId)
                .Take(take)
                .ToListAsync(cancellationToken);

            var atmIds = recentProjected.Select(a => a.AtmId).ToList();
            var latestCashMap = await _cashAvailabilityService.GetCurrentCashSnapshotsForAtmsAsync(
                atmIds, cancellationToken);

            var recentItems = recentProjected.Select(a =>
            {
                latestCashMap.TryGetValue(a.AtmId, out var snapshot);
                return new AtmSearchResultItemViewModel
                {
                    AtmId = a.AtmId,
                    AtmCode = a.AtmCode,
                    BranchName = a.BranchName,
                    AddressLine = a.AddressLine,
                    Area = a.Area,
                    City = a.City,
                    State = a.State,
                    PinCode = a.PinCode,
                    ContactDetails = a.ContactDetails,
                    OperationalStatus = a.OperationalStatus,
                    SupportedServices = a.SupportedServices,
                    EstimatedCash = snapshot?.TotalEstimatedCash,
                    LastUpdatedUtc = snapshot?.UpdateTimeUtc,
                    FreshnessStatus = snapshot?.FreshnessStatus ?? FreshnessStatus.NotAvailable
                };
            }).ToList();

            return new HomeLandingViewModel
            {
                Criteria = new AtmSearchCriteriaViewModel(),
                AvailableServices = services,
                RecentlyUpdatedAtms = recentItems
            };
        }

        private static string? NormalizeOptional(
            string? value,
            int maxLength,
            string label,
            List<string> validationMessages)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var trimmed = value.Trim();
            if (trimmed.Length > maxLength)
            {
                validationMessages.Add($"{label} filter cannot exceed {maxLength} characters and was truncated.");
                return trimmed[..maxLength];
            }

            return trimmed;
        }

        [GeneratedRegex(@"^\d{1,10}$")]
        private static partial Regex PinPrefixRegex();
    }
}
