using System.Data;
using CashRadar.Data;
using CashRadar.Models;
using CashRadar.Models.Domain;
using CashRadar.Models.Enums;
using CashRadar.Repositories;
using CashRadar.Security;
using CashRadar.ViewModels.Cash;
using Microsoft.EntityFrameworkCore;

namespace CashRadar.Services
{
    public class CashAvailabilityService : ICashAvailabilityService
    {
        private const string EntityType = "CashUpdate";
        private const decimal MaxDecimal12_2 = 9_999_999_999.99m;

        private readonly ApplicationDbContext _dbContext;
        private readonly IAtmRepository _atmRepository;
        private readonly ICashRepository _cashRepository;
        private readonly ICashFreshnessService _freshnessService;
        private readonly IAuditService _auditService;

        public CashAvailabilityService(
            ApplicationDbContext dbContext,
            IAtmRepository atmRepository,
            ICashRepository cashRepository,
            ICashFreshnessService freshnessService,
            IAuditService auditService)
        {
            _dbContext = dbContext;
            _atmRepository = atmRepository;
            _cashRepository = cashRepository;
            _freshnessService = freshnessService;
            _auditService = auditService;
        }

        public async Task<CurrentCashSnapshotDto> GetCurrentCashSnapshotAsync(
            long atmId,
            CancellationToken cancellationToken = default)
        {
            var latest = await _cashRepository.GetLatestSnapshotAsync(atmId, cancellationToken);
            return MapSnapshotDto(atmId, latest);
        }

        public async Task<IReadOnlyDictionary<long, CurrentCashSnapshotDto>> GetCurrentCashSnapshotsForAtmsAsync(
            IReadOnlyCollection<long> atmIds,
            CancellationToken cancellationToken = default)
        {
            var latestMap = await _cashRepository.GetLatestSnapshotsForAtmsAsync(atmIds, cancellationToken);
            var result = new Dictionary<long, CurrentCashSnapshotDto>(atmIds.Count);

            foreach (var atmId in atmIds.Distinct())
            {
                latestMap.TryGetValue(atmId, out var snapshot);
                result[atmId] = MapSnapshotDto(atmId, snapshot);
            }

            return result;
        }

        public async Task<CashOverviewViewModel> GetAdminOverviewAsync(CancellationToken cancellationToken = default)
        {
            var atms = await _atmRepository.GetAllAsync(cancellationToken: cancellationToken);
            var atmIds = atms.Select(a => a.AtmId).ToList();
            var latestSnapshots = await _cashRepository.GetLatestSnapshotsForAtmsAsync(atmIds, cancellationToken);
            var nowUtc = DateTime.UtcNow;

            var items = atms.Select(a =>
            {
                latestSnapshots.TryGetValue(a.AtmId, out var snapshot);
                return new CashOverviewItemViewModel
                {
                    AtmId = a.AtmId,
                    AtmCode = a.AtmCode,
                    BranchName = a.BranchName,
                    Area = a.Area,
                    City = a.City,
                    PinCode = a.PinCode,
                    OperationalStatus = a.OperationalStatus,
                    IsActive = a.IsActive,
                    CurrentTotalEstimatedCash = snapshot?.TotalEstimatedCash,
                    LastUpdatedUtc = snapshot is null ? null : NormalizeUtc(snapshot.UpdateTimeUtc),
                    FreshnessStatus = _freshnessService.Evaluate(snapshot?.UpdateTimeUtc, nowUtc)
                };
            }).ToList();

            return new CashOverviewViewModel { Items = items };
        }

        public async Task<CashUpdateViewModel?> BuildUpdateViewModelAsync(
            long atmId,
            CancellationToken cancellationToken = default)
        {
            if (atmId <= 0)
            {
                return null;
            }

            var atm = await _atmRepository.GetByIdAsync(atmId, trackChanges: false, cancellationToken);
            if (atm is null)
            {
                return null;
            }

            var latest = await _cashRepository.GetLatestSnapshotAsync(atmId, cancellationToken);
            var activeDenominations = await _cashRepository.GetActiveDenominationsAsync(cancellationToken);
            var priorCounts = latest?.Details.ToDictionary(d => d.DenominationId, d => d.NoteCount)
                ?? new Dictionary<long, int>();

            return new CashUpdateViewModel
            {
                AtmId = atm.AtmId,
                AtmCode = atm.AtmCode,
                BranchName = atm.BranchName,
                LocationSummary = $"{atm.Area}, {atm.City}, {atm.State} - {atm.PinCode}",
                OperationalStatus = atm.OperationalStatus,
                IsActive = atm.IsActive,
                CurrentTotalEstimatedCash = latest?.TotalEstimatedCash,
                LastUpdatedUtc = latest is null ? null : NormalizeUtc(latest.UpdateTimeUtc),
                FreshnessStatus = _freshnessService.Evaluate(latest?.UpdateTimeUtc),
                CurrentBreakdown = MapBreakdown(latest),
                ExpectedLatestCashUpdateId = latest?.CashUpdateId,
                TransactionType = CashTransactionType.CashDeposit,
                Entries = activeDenominations.Select(d => new CashDenominationEntryViewModel
                {
                    DenominationId = d.DenominationId,
                    DenominationValue = d.DenominationValue,
                    CurrentNoteCount = priorCounts.GetValueOrDefault(d.DenominationId, 0),
                    NoteCount = 0
                }).ToList()
            };
        }

        public async Task<CashHistoryViewModel?> GetHistoryViewModelAsync(
            long atmId,
            CancellationToken cancellationToken = default)
        {
            if (atmId <= 0)
            {
                return null;
            }

            var atm = await _atmRepository.GetByIdAsync(atmId, trackChanges: false, cancellationToken);
            if (atm is null)
            {
                return null;
            }

            var history = await _cashRepository.GetHistoryForAtmAsync(atmId, take: null, cancellationToken);
            var latest = history.Count > 0 ? history[0] : null;
            var nowUtc = DateTime.UtcNow;

            return new CashHistoryViewModel
            {
                AtmId = atm.AtmId,
                AtmCode = atm.AtmCode,
                BranchName = atm.BranchName,
                LocationSummary = $"{atm.Area}, {atm.City}, {atm.State} - {atm.PinCode}",
                OperationalStatus = atm.OperationalStatus,
                IsActive = atm.IsActive,
                CurrentTotalEstimatedCash = latest?.TotalEstimatedCash,
                LastUpdatedUtc = latest is null ? null : NormalizeUtc(latest.UpdateTimeUtc),
                FreshnessStatus = _freshnessService.Evaluate(latest?.UpdateTimeUtc, nowUtc),
                CurrentBreakdown = MapBreakdown(latest),
                History = history.Select(h => new CashHistoryItemViewModel
                {
                    CashUpdateId = h.CashUpdateId,
                    TransactionType = h.TransactionType,
                    TotalEstimatedCash = h.TotalEstimatedCash,
                    Remarks = h.Remarks,
                    UpdateTimeUtc = NormalizeUtc(h.UpdateTimeUtc),
                    UpdatedByDisplay = FormatSafeActorDisplay(h.UpdatedByUser),
                    Breakdown = MapBreakdown(h)
                }).ToList()
            };
        }

        public async Task<CashOperationResult> RecordCashTransactionAsync(
            long atmId,
            CashUpdateViewModel model,
            string actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            if (atmId <= 0)
            {
                return CashOperationResult.Failure(CashOperationErrorType.NotFound, "Invalid ATM ID.");
            }

            var errors = new List<string>();

            if (!Enum.IsDefined(model.TransactionType))
            {
                errors.Add("Select a valid cash transaction type.");
            }

            var remarks = string.IsNullOrWhiteSpace(model.Remarks) ? null : model.Remarks.Trim();
            if (remarks is not null && remarks.Length > 255)
            {
                errors.Add("Remarks cannot exceed 255 characters.");
            }

            var entries = model.Entries ?? [];
            if (entries.Count == 0)
            {
                errors.Add("Enter note counts for at least one denomination.");
            }

            if (entries.Any(e => e.DenominationId <= 0))
            {
                errors.Add("One or more denomination IDs are invalid.");
            }

            if (entries.Select(e => e.DenominationId).Distinct().Count() != entries.Count)
            {
                errors.Add("Duplicate denomination entries are not allowed.");
            }

            if (entries.Any(e => e.NoteCount < 0))
            {
                errors.Add("Note counts must be non-negative whole numbers.");
            }

            if (errors.Count > 0)
            {
                return CashOperationResult.Failure(CashOperationErrorType.Validation, errors[0], errors);
            }

            long totalNotesMoved;
            try
            {
                totalNotesMoved = 0;
                foreach (var entry in entries)
                {
                    totalNotesMoved = checked(totalNotesMoved + entry.NoteCount);
                }
            }
            catch (OverflowException)
            {
                return CashOperationResult.Failure(
                    CashOperationErrorType.Overflow,
                    "Total entered note count exceeds supported limits.");
            }

            if (totalNotesMoved == 0)
            {
                return CashOperationResult.Failure(
                    CashOperationErrorType.Validation,
                    "Enter at least one note to deposit or withdraw.");
            }

            // Validate posted denomination IDs strictly against trusted DB (never trust posted DenominationValue or totals).
            var postedIds = entries.Select(e => e.DenominationId).ToList();
            var trustedPostedDenominations = await _cashRepository.GetDenominationsByIdsAsync(postedIds, cancellationToken);
            if (trustedPostedDenominations.Count != postedIds.Count)
            {
                return CashOperationResult.Failure(
                    CashOperationErrorType.Validation,
                    "One or more selected denominations do not exist.");
            }

            var inactivePosted = trustedPostedDenominations.Where(d => !d.IsActive).ToList();
            if (inactivePosted.Count > 0)
            {
                var names = string.Join(", ", inactivePosted.OrderBy(d => d.DenominationValue).Select(d => $"₹{d.DenominationValue}"));
                return CashOperationResult.Failure(
                    CashOperationErrorType.Validation,
                    $"Inactive denomination(s) cannot be transacted: {names}.");
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable, cancellationToken);

                try
                {
                    // Serialize concurrent updates for the same ATM so simultaneous transactions cannot lose notes.
                    var locked = await _cashRepository.LockAtmForCashUpdateAsync(atmId, cancellationToken);
                    if (!locked)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return CashOperationResult.Failure(CashOperationErrorType.NotFound, "ATM was not found.");
                    }

                    var atm = await _atmRepository.GetByIdAsync(atmId, trackChanges: false, cancellationToken);
                    if (atm is null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return CashOperationResult.Failure(CashOperationErrorType.NotFound, "ATM was not found.");
                    }

                    if (!atm.IsActive)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return CashOperationResult.Failure(
                            CashOperationErrorType.Validation,
                            $"Cannot record cash updates for deactivated ATM '{atm.AtmCode}'. Reactivate the ATM first.");
                    }

                    var latestSnapshot = await _cashRepository.GetLatestSnapshotAsync(atmId, cancellationToken);

                    // Reject stale form submissions if another update landed after this page was opened.
                    if (model.ExpectedLatestCashUpdateId != latestSnapshot?.CashUpdateId)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return CashOperationResult.Failure(
                            CashOperationErrorType.ConcurrencyConflict,
                            "Cash balance changed since you opened this page. Reload the latest balance and try again.");
                    }

                    var activeDenominations = await _cashRepository.GetActiveDenominationsAsync(cancellationToken);

                    // Union active denominations with ALL previously represented snapshot denominations
                    // so unchanged balances are always retained even on partial entries or deactivated denominations.
                    var allDenominations = new Dictionary<long, CashDenomination>();
                    foreach (var denom in activeDenominations)
                    {
                        allDenominations[denom.DenominationId] = denom;
                    }

                    var priorCounts = new Dictionary<long, int>();
                    if (latestSnapshot is not null)
                    {
                        foreach (var detail in latestSnapshot.Details)
                        {
                            priorCounts[detail.DenominationId] = detail.NoteCount;
                            if (!allDenominations.ContainsKey(detail.DenominationId))
                            {
                                allDenominations[detail.DenominationId] = detail.Denomination;
                            }
                        }
                    }

                    var deltaById = entries.ToDictionary(e => e.DenominationId, e => e.NoteCount);
                    var resultingDetails = new List<CashUpdateDetail>();
                    var movedDescriptions = new List<string>();
                    decimal totalEstimatedCash = 0m;

                    foreach (var denom in allDenominations.Values.OrderBy(d => d.DenominationValue))
                    {
                        var priorCount = priorCounts.GetValueOrDefault(denom.DenominationId, 0);
                        var deltaCount = deltaById.GetValueOrDefault(denom.DenominationId, 0);
                        int newCount;

                        try
                        {
                            if (model.TransactionType == CashTransactionType.CashDeposit)
                            {
                                newCount = checked(priorCount + deltaCount);
                            }
                            else
                            {
                                if (deltaCount > priorCount)
                                {
                                    await transaction.RollbackAsync(cancellationToken);
                                    return CashOperationResult.Failure(
                                        CashOperationErrorType.InsufficientNotes,
                                        $"Insufficient ₹{denom.DenominationValue} notes: available {priorCount}, requested withdrawal {deltaCount}.");
                                }

                                newCount = checked(priorCount - deltaCount);
                            }

                            var estimatedAmount = checked((decimal)newCount * denom.DenominationValue);
                            if (estimatedAmount > MaxDecimal12_2)
                            {
                                await transaction.RollbackAsync(cancellationToken);
                                return CashOperationResult.Failure(
                                    CashOperationErrorType.Overflow,
                                    $"Estimated amount for ₹{denom.DenominationValue} exceeds the maximum supported limit.");
                            }

                            totalEstimatedCash = checked(totalEstimatedCash + estimatedAmount);
                            if (totalEstimatedCash > MaxDecimal12_2)
                            {
                                await transaction.RollbackAsync(cancellationToken);
                                return CashOperationResult.Failure(
                                    CashOperationErrorType.Overflow,
                                    "Resulting total estimated cash exceeds the maximum supported limit (9,999,999,999.99).");
                            }

                            if (deltaCount > 0)
                            {
                                movedDescriptions.Add($"₹{denom.DenominationValue} x {deltaCount}");
                            }

                            resultingDetails.Add(new CashUpdateDetail
                            {
                                DenominationId = denom.DenominationId,
                                NoteCount = newCount,
                                EstimatedAmount = decimal.Round(estimatedAmount, 2, MidpointRounding.AwayFromZero)
                            });
                        }
                        catch (OverflowException)
                        {
                            await transaction.RollbackAsync(cancellationToken);
                            return CashOperationResult.Failure(
                                CashOperationErrorType.Overflow,
                                $"Arithmetic overflow while calculating ₹{denom.DenominationValue} balance.");
                        }
                    }

                    var updateTimeUtc = DateTime.UtcNow;
                    var cashUpdate = new CashUpdate
                    {
                        AtmId = atm.AtmId,
                        UpdatedByUserId = actorUserId,
                        TransactionType = model.TransactionType,
                        TotalEstimatedCash = decimal.Round(totalEstimatedCash, 2, MidpointRounding.AwayFromZero),
                        Remarks = remarks,
                        UpdateTimeUtc = updateTimeUtc,
                        Details = resultingDetails
                    };

                    _cashRepository.AddCashUpdate(cashUpdate);
                    await _dbContext.SaveChangesAsync(cancellationToken);

                    var sign = model.TransactionType == CashTransactionType.CashDeposit ? "+" : "-";
                    var safeDetails = $"ATM={atm.AtmCode}, type={model.TransactionType}, moved=[{sign}{string.Join(", " + sign, movedDescriptions)}], resultingEstimatedTotal={cashUpdate.TotalEstimatedCash:0.00}.";

                    await _auditService.StageAsync(
                        AuditActions.UpdateCash,
                        EntityType,
                        cashUpdate.CashUpdateId.ToString(),
                        safeDetails,
                        actorUserId,
                        cancellationToken);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    var actionVerb = model.TransactionType == CashTransactionType.CashDeposit ? "deposit" : "withdrawal";
                    return CashOperationResult.Success(
                        cashUpdate.CashUpdateId,
                        cashUpdate.TotalEstimatedCash,
                        $"Estimated cash {actionVerb} recorded for ATM '{atm.AtmCode}'. New estimated balance: ₹{cashUpdate.TotalEstimatedCash:N2}.");
                }
                catch (DbUpdateException)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return CashOperationResult.Failure(
                        CashOperationErrorType.ConcurrencyConflict,
                        "Unable to save cash update due to a database constraint or concurrent modification. Reload and try again.");
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        private CurrentCashSnapshotDto MapSnapshotDto(long atmId, CashUpdate? snapshot)
        {
            if (snapshot is null)
            {
                return new CurrentCashSnapshotDto(
                    atmId,
                    CashUpdateId: null,
                    TotalEstimatedCash: null,
                    UpdateTimeUtc: null,
                    FreshnessStatus: FreshnessStatus.NotAvailable,
                    Breakdown: []);
            }

            var utcTime = NormalizeUtc(snapshot.UpdateTimeUtc);
            return new CurrentCashSnapshotDto(
                atmId,
                snapshot.CashUpdateId,
                snapshot.TotalEstimatedCash,
                utcTime,
                _freshnessService.Evaluate(utcTime),
                MapBreakdown(snapshot));
        }

        private static IReadOnlyList<CashDenominationBreakdownDto> MapBreakdown(CashUpdate? snapshot)
        {
            if (snapshot is null)
            {
                return [];
            }

            return snapshot.Details
                .OrderBy(d => d.Denomination.DenominationValue)
                .Select(d => new CashDenominationBreakdownDto(
                    d.DenominationId,
                    d.Denomination.DenominationValue,
                    d.NoteCount,
                    d.EstimatedAmount))
                .ToList();
        }

        private static string FormatSafeActorDisplay(ApplicationUser? user)
        {
            if (user is null)
            {
                return "Unknown";
            }

            if (!string.IsNullOrWhiteSpace(user.FullName))
            {
                return user.FullName;
            }

            return string.IsNullOrWhiteSpace(user.Email) ? "Admin User" : user.Email;
        }

        private static DateTime NormalizeUtc(DateTime value)
        {
            return value.Kind == DateTimeKind.Utc
                ? value
                : DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }
    }
}
