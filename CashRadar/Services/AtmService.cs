using System.Text.RegularExpressions;
using CashRadar.Data;
using CashRadar.Models.Domain;
using CashRadar.Models.Enums;
using CashRadar.Repositories;
using CashRadar.Security;
using CashRadar.ViewModels.Atm;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AtmEntity = CashRadar.Models.Domain.Atm;

namespace CashRadar.Services
{
    public partial class AtmService : IAtmService
    {
        private const string EntityType = "Atm";
        private const string ServiceTypeEntityType = "AtmServiceType";
        private const string CreateServiceTypeAuditAction = "CREATE_ATM_SERVICE_TYPE";
        private const string UpdateServiceTypeAuditAction = "UPDATE_ATM_SERVICE_TYPE";

        // Explicit business-rule toggle: confirm with team if an ATM must always have at least one service.
        private static readonly bool AllowEmptyServiceSelection = true;

        private readonly ApplicationDbContext _dbContext;
        private readonly IAtmRepository _atmRepository;
        private readonly IAuditService _auditService;

        public AtmService(
            ApplicationDbContext dbContext,
            IAtmRepository atmRepository,
            IAuditService auditService)
        {
            _dbContext = dbContext;
            _atmRepository = atmRepository;
            _auditService = auditService;
        }

        public async Task<AtmListViewModel> GetAdminListAsync(
            string? search = null,
            OperationalStatus? operationalStatus = null,
            bool? isActive = null,
            CancellationToken cancellationToken = default)
        {
            var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
            OperationalStatus? validStatus = operationalStatus.HasValue && Enum.IsDefined(operationalStatus.Value)
                ? operationalStatus.Value
                : null;

            var atms = await _atmRepository.GetAllAsync(normalizedSearch, validStatus, isActive, cancellationToken);

            return new AtmListViewModel
            {
                Search = normalizedSearch,
                OperationalStatus = validStatus,
                IsActive = isActive,
                Items = atms.Select(a => new AtmListItemViewModel
                {
                    AtmId = a.AtmId,
                    AtmCode = a.AtmCode,
                    BranchName = a.BranchName,
                    Area = a.Area,
                    City = a.City,
                    State = a.State,
                    PinCode = a.PinCode,
                    ContactDetails = a.ContactDetails,
                    OperationalStatus = a.OperationalStatus,
                    IsActive = a.IsActive,
                    CreatedAtUtc = a.CreatedAtUtc,
                    RowVersion = Convert.ToBase64String(a.RowVersion),
                    SupportedServices = a.ServiceMappings
                        .Select(m => m.ServiceType.ServiceName)
                        .OrderBy(name => name)
                        .ToList()
                }).ToList()
            };
        }

        public async Task<IReadOnlyList<ActiveAtmOptionDto>> GetActiveAtmsForIssueSelectionAsync(
            CancellationToken cancellationToken = default)
        {
            var atms = await _atmRepository.GetActiveForSelectionAsync(cancellationToken);

            return atms
                .Select(a => new ActiveAtmOptionDto(
                    a.AtmId,
                    a.AtmCode,
                    a.BranchName,
                    a.Area,
                    a.City,
                    a.PinCode,
                    a.OperationalStatus))
                .ToList();
        }

        public async Task<AtmFormViewModel?> GetForEditAsync(long atmId, CancellationToken cancellationToken = default)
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

            var existingMappings = await _atmRepository.GetServiceMappingsForAtmAsync(
                atmId, trackChanges: false, cancellationToken);
            var selectedIds = existingMappings.Select(m => m.ServiceId).ToList();

            return new AtmFormViewModel
            {
                AtmCode = atm.AtmCode,
                BranchName = atm.BranchName,
                AddressLine = atm.AddressLine,
                Area = atm.Area,
                City = atm.City,
                State = atm.State,
                PinCode = atm.PinCode,
                ContactDetails = atm.ContactDetails,
                OperationalStatus = atm.OperationalStatus,
                RowVersion = Convert.ToBase64String(atm.RowVersion),
                SelectedServiceIds = selectedIds,
                AvailableServices = await GetServiceCheckboxOptionsAsync(selectedIds, cancellationToken)
            };
        }

        public async Task<List<ServiceCheckboxOptionViewModel>> GetServiceCheckboxOptionsAsync(
            IEnumerable<long>? selectedServiceIds = null,
            CancellationToken cancellationToken = default)
        {
            var selectedSet = (selectedServiceIds ?? []).ToHashSet();
            var services = await _atmRepository.GetAllServiceTypesAsync(cancellationToken);

            return services
                .Select(s => new ServiceCheckboxOptionViewModel
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    IsSelected = selectedSet.Contains(s.ServiceId)
                })
                .ToList();
        }

        public async Task<AtmServiceTypesPageViewModel> GetServiceTypesPageAsync(CancellationToken cancellationToken = default)
        {
            var rows = await _atmRepository.GetServiceTypesWithUsageAsync(cancellationToken);

            return new AtmServiceTypesPageViewModel
            {
                Services = rows.Select(r => new AtmServiceTypeItemViewModel
                {
                    ServiceId = r.ServiceType.ServiceId,
                    ServiceName = r.ServiceType.ServiceName,
                    AssignedAtmCount = r.AssignedAtmCount
                }).ToList()
            };
        }

        public async Task<AtmOperationResult> CreateServiceTypeAsync(
            string serviceName,
            string actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            var normalizedName = (serviceName ?? string.Empty).Trim();
            if (normalizedName.Length == 0)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.Validation, "Service name is required.");
            }

            if (normalizedName.Length > 100)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.Validation, "Service name cannot exceed 100 characters.");
            }

            if (await _atmRepository.ExistsServiceTypeByNameAsync(normalizedName, excludeServiceId: null, cancellationToken))
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.DuplicateCode,
                    $"ATM service '{normalizedName}' already exists.");
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var serviceType = new AtmServiceType { ServiceName = normalizedName };
                    _atmRepository.AddServiceType(serviceType);
                    await _dbContext.SaveChangesAsync(cancellationToken);

                    await _auditService.StageAsync(
                        CreateServiceTypeAuditAction,
                        ServiceTypeEntityType,
                        serviceType.ServiceId.ToString(),
                        $"Created ATM service type '{serviceType.ServiceName}'.",
                        actorUserId,
                        cancellationToken);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return AtmOperationResult.Success(serviceType.ServiceId, $"Service '{serviceType.ServiceName}' was added.");
                }
                catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return AtmOperationResult.Failure(
                        AtmOperationErrorType.DuplicateCode,
                        $"ATM service '{normalizedName}' already exists.");
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        public async Task<AtmOperationResult> RenameServiceTypeAsync(
            long serviceId,
            string serviceName,
            string actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            if (serviceId <= 0)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "Invalid service ID.");
            }

            var normalizedName = (serviceName ?? string.Empty).Trim();
            if (normalizedName.Length == 0)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.Validation, "Service name is required.");
            }

            if (normalizedName.Length > 100)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.Validation, "Service name cannot exceed 100 characters.");
            }

            if (await _atmRepository.ExistsServiceTypeByNameAsync(normalizedName, excludeServiceId: serviceId, cancellationToken))
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.DuplicateCode,
                    $"ATM service '{normalizedName}' already exists.");
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var serviceType = await _atmRepository.GetServiceTypeByIdAsync(serviceId, trackChanges: true, cancellationToken);
                    if (serviceType is null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "ATM service type was not found.");
                    }

                    if (string.Equals(serviceType.ServiceName, normalizedName, StringComparison.Ordinal))
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Success(serviceType.ServiceId, $"No change made to service '{serviceType.ServiceName}'.");
                    }

                    var oldName = serviceType.ServiceName;
                    serviceType.ServiceName = normalizedName;

                    await _auditService.StageAsync(
                        UpdateServiceTypeAuditAction,
                        ServiceTypeEntityType,
                        serviceType.ServiceId.ToString(),
                        $"Renamed ATM service type: '{oldName}' -> '{normalizedName}'.",
                        actorUserId,
                        cancellationToken);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return AtmOperationResult.Success(serviceType.ServiceId, $"Service renamed from '{oldName}' to '{normalizedName}'.");
                }
                catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return AtmOperationResult.Failure(
                        AtmOperationErrorType.DuplicateCode,
                        $"ATM service '{normalizedName}' already exists.");
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        public async Task<AtmOperationResult> CreateAtmAsync(
            AtmFormViewModel model,
            string actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            var (normalized, errors) = NormalizeAndValidate(model);
            var validatedServices = await ValidateSelectedServicesAsync(model.SelectedServiceIds, errors, cancellationToken);

            if (errors.Count > 0)
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.Validation,
                    "Please correct the highlighted ATM fields.",
                    errors);
            }

            if (await _atmRepository.ExistsByCodeAsync(normalized.AtmCode, excludeAtmId: null, cancellationToken))
            {
                return DuplicateCodeResult(normalized.AtmCode);
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var atm = new AtmEntity
                    {
                        AtmCode = normalized.AtmCode,
                        BranchName = normalized.BranchName,
                        AddressLine = normalized.AddressLine,
                        Area = normalized.Area,
                        City = normalized.City,
                        State = normalized.State,
                        PinCode = normalized.PinCode,
                        ContactDetails = normalized.ContactDetails,
                        OperationalStatus = normalized.OperationalStatus,
                        IsActive = true,
                        CreatedAtUtc = DateTime.UtcNow
                    };

                    _atmRepository.Add(atm);
                    await _dbContext.SaveChangesAsync(cancellationToken);

                    if (validatedServices.Count > 0)
                    {
                        var mappings = validatedServices.Select(s => new AtmServiceMapping
                        {
                            AtmId = atm.AtmId,
                            ServiceId = s.ServiceId
                        });
                        _atmRepository.AddServiceMappings(mappings);
                    }

                    var serviceSummary = validatedServices.Count == 0
                        ? "none"
                        : string.Join(", ", validatedServices.Select(s => s.ServiceName));

                    await _auditService.StageAsync(
                        AuditActions.CreateAtm,
                        EntityType,
                        atm.AtmId.ToString(),
                        $"Created ATM code={atm.AtmCode}, branch={atm.BranchName}, city={atm.City}, pin={atm.PinCode}, status={atm.OperationalStatus}, services=[{serviceSummary}].",
                        actorUserId,
                        cancellationToken);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return AtmOperationResult.Success(atm.AtmId, $"ATM '{atm.AtmCode}' was created successfully.");
                }
                catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return DuplicateCodeResult(normalized.AtmCode);
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        public async Task<AtmOperationResult> UpdateAtmAsync(
            long atmId,
            AtmFormViewModel model,
            string actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            if (atmId <= 0)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "Invalid ATM ID.");
            }

            var (normalized, errors) = NormalizeAndValidate(model);
            var validatedServices = await ValidateSelectedServicesAsync(model.SelectedServiceIds, errors, cancellationToken);

            if (errors.Count > 0)
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.Validation,
                    "Please correct the highlighted ATM fields.",
                    errors);
            }

            if (await _atmRepository.ExistsByCodeAsync(normalized.AtmCode, excludeAtmId: atmId, cancellationToken))
            {
                return DuplicateCodeResult(normalized.AtmCode);
            }

            if (!TryDecodeRowVersion(model.RowVersion, out var expectedRowVersion))
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.ConcurrencyConflict,
                    "This edit form is missing a valid concurrency token. Please reload the ATM and try again.");
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var atm = await _atmRepository.GetByIdAsync(atmId, trackChanges: true, cancellationToken);
                    if (atm is null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "ATM was not found.");
                    }

                    // Protect both scalar edits and mapping-only edits against stale tabs.
                    if (!atm.RowVersion.SequenceEqual(expectedRowVersion!))
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Failure(
                            AtmOperationErrorType.ConcurrencyConflict,
                            "This ATM was modified by another administrator. Please reload the latest values and try again.");
                    }

                    _dbContext.Entry(atm).Property(a => a.RowVersion).OriginalValue = expectedRowVersion!;

                    var changes = new List<string>();
                    if (!string.Equals(atm.AtmCode, normalized.AtmCode, StringComparison.Ordinal))
                    {
                        changes.Add($"code:{atm.AtmCode}->{normalized.AtmCode}");
                    }
                    if (!string.Equals(atm.BranchName, normalized.BranchName, StringComparison.Ordinal))
                    {
                        changes.Add("branch updated");
                    }
                    if (!string.Equals(atm.AddressLine, normalized.AddressLine, StringComparison.Ordinal))
                    {
                        changes.Add("address updated");
                    }
                    if (!string.Equals(atm.Area, normalized.Area, StringComparison.Ordinal))
                    {
                        changes.Add($"area:{atm.Area}->{normalized.Area}");
                    }
                    if (!string.Equals(atm.City, normalized.City, StringComparison.Ordinal))
                    {
                        changes.Add($"city:{atm.City}->{normalized.City}");
                    }
                    if (!string.Equals(atm.State, normalized.State, StringComparison.Ordinal))
                    {
                        changes.Add($"state:{atm.State}->{normalized.State}");
                    }
                    if (!string.Equals(atm.PinCode, normalized.PinCode, StringComparison.Ordinal))
                    {
                        changes.Add($"pin:{atm.PinCode}->{normalized.PinCode}");
                    }
                    if (!string.Equals(atm.ContactDetails, normalized.ContactDetails, StringComparison.Ordinal))
                    {
                        changes.Add("contact updated");
                    }
                    if (atm.OperationalStatus != normalized.OperationalStatus)
                    {
                        changes.Add($"status:{atm.OperationalStatus}->{normalized.OperationalStatus}");
                    }

                    // Diff service mappings atomically within the same transaction.
                    var existingMappings = await _atmRepository.GetServiceMappingsForAtmAsync(
                        atmId, trackChanges: true, cancellationToken);
                    var selectedServiceIds = validatedServices.Select(s => s.ServiceId).ToHashSet();
                    var existingServiceIds = existingMappings.Select(m => m.ServiceId).ToHashSet();

                    var mappingsToRemove = existingMappings
                        .Where(m => !selectedServiceIds.Contains(m.ServiceId))
                        .ToList();
                    var servicesToAdd = validatedServices
                        .Where(s => !existingServiceIds.Contains(s.ServiceId))
                        .ToList();

                    if (mappingsToRemove.Count > 0)
                    {
                        changes.Add($"removed services:[{string.Join(", ", mappingsToRemove.Select(m => m.ServiceType.ServiceName))}]");
                    }

                    if (servicesToAdd.Count > 0)
                    {
                        changes.Add($"added services:[{string.Join(", ", servicesToAdd.Select(s => s.ServiceName))}]");
                    }

                    if (changes.Count == 0)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Success(atm.AtmId, $"No changes were detected for ATM '{atm.AtmCode}'.");
                    }

                    // Explicit property mapping prevents over-posting (never alters AtmId, IsActive, or CreatedAtUtc).
                    atm.AtmCode = normalized.AtmCode;
                    atm.BranchName = normalized.BranchName;
                    atm.AddressLine = normalized.AddressLine;
                    atm.Area = normalized.Area;
                    atm.City = normalized.City;
                    atm.State = normalized.State;
                    atm.PinCode = normalized.PinCode;
                    atm.ContactDetails = normalized.ContactDetails;
                    atm.OperationalStatus = normalized.OperationalStatus;

                    if (mappingsToRemove.Count > 0)
                    {
                        _atmRepository.RemoveServiceMappings(mappingsToRemove);
                    }

                    if (servicesToAdd.Count > 0)
                    {
                        _atmRepository.AddServiceMappings(servicesToAdd.Select(s => new AtmServiceMapping
                        {
                            AtmId = atm.AtmId,
                            ServiceId = s.ServiceId
                        }));
                    }

                    await _auditService.StageAsync(
                        AuditActions.UpdateAtm,
                        EntityType,
                        atm.AtmId.ToString(),
                        $"Updated ATM code={atm.AtmCode} ({string.Join(", ", changes)}).",
                        actorUserId,
                        cancellationToken);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return AtmOperationResult.Success(atm.AtmId, $"ATM '{atm.AtmCode}' was updated successfully.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return AtmOperationResult.Failure(
                        AtmOperationErrorType.ConcurrencyConflict,
                        "This ATM was modified by another administrator. Please reload the latest values and try again.");
                }
                catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return DuplicateCodeResult(normalized.AtmCode);
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        public async Task<AtmOperationResult> ChangeOperationalStatusAsync(
            long atmId,
            OperationalStatus newStatus,
            string? rowVersion,
            string actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            if (atmId <= 0)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "Invalid ATM ID.");
            }

            if (!Enum.IsDefined(newStatus))
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.Validation,
                    "Invalid operational status value.");
            }

            byte[]? expectedRowVersion = null;
            if (!string.IsNullOrWhiteSpace(rowVersion) && !TryDecodeRowVersion(rowVersion, out expectedRowVersion))
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.ConcurrencyConflict,
                    "Invalid concurrency token. Please refresh the ATM list and try again.");
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var atm = await _atmRepository.GetByIdAsync(atmId, trackChanges: true, cancellationToken);
                    if (atm is null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "ATM was not found.");
                    }

                    if (expectedRowVersion is not null)
                    {
                        _dbContext.Entry(atm).Property(a => a.RowVersion).OriginalValue = expectedRowVersion;
                    }

                    if (atm.OperationalStatus == newStatus)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Success(atm.AtmId, $"ATM '{atm.AtmCode}' is already '{newStatus}'.");
                    }

                    var oldStatus = atm.OperationalStatus;
                    atm.OperationalStatus = newStatus;

                    await _auditService.StageAsync(
                        AuditActions.AtmStatusChange,
                        EntityType,
                        atm.AtmId.ToString(),
                        $"Changed operational status for ATM code={atm.AtmCode}: {oldStatus} -> {newStatus}.",
                        actorUserId,
                        cancellationToken);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return AtmOperationResult.Success(atm.AtmId, $"ATM '{atm.AtmCode}' status changed from {oldStatus} to {newStatus}.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return AtmOperationResult.Failure(
                        AtmOperationErrorType.ConcurrencyConflict,
                        "This ATM was modified by another administrator. Please refresh the list and try again.");
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        public async Task<AtmOperationResult> SetActiveStateAsync(
            long atmId,
            bool isActive,
            string? rowVersion,
            string actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            if (atmId <= 0)
            {
                return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "Invalid ATM ID.");
            }

            byte[]? expectedRowVersion = null;
            if (!string.IsNullOrWhiteSpace(rowVersion) && !TryDecodeRowVersion(rowVersion, out expectedRowVersion))
            {
                return AtmOperationResult.Failure(
                    AtmOperationErrorType.ConcurrencyConflict,
                    "Invalid concurrency token. Please refresh the ATM list and try again.");
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var atm = await _atmRepository.GetByIdAsync(atmId, trackChanges: true, cancellationToken);
                    if (atm is null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return AtmOperationResult.Failure(AtmOperationErrorType.NotFound, "ATM was not found.");
                    }

                    if (expectedRowVersion is not null)
                    {
                        _dbContext.Entry(atm).Property(a => a.RowVersion).OriginalValue = expectedRowVersion;
                    }

                    if (atm.IsActive == isActive)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        var stateLabel = isActive ? "active" : "inactive";
                        return AtmOperationResult.Success(atm.AtmId, $"ATM '{atm.AtmCode}' is already {stateLabel}.");
                    }

                    atm.IsActive = isActive;

                    var action = isActive ? AuditActions.ActivateAtm : AuditActions.DeactivateAtm;
                    var verb = isActive ? "Reactivated" : "Deactivated";

                    await _auditService.StageAsync(
                        action,
                        EntityType,
                        atm.AtmId.ToString(),
                        $"{verb} ATM code={atm.AtmCode} (soft flag IsActive={isActive}; history preserved).",
                        actorUserId,
                        cancellationToken);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return AtmOperationResult.Success(atm.AtmId, $"ATM '{atm.AtmCode}' was {verb.ToLowerInvariant()}.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return AtmOperationResult.Failure(
                        AtmOperationErrorType.ConcurrencyConflict,
                        "This ATM was modified by another administrator. Please refresh the list and try again.");
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });
        }

        private async Task<IReadOnlyList<AtmServiceType>> ValidateSelectedServicesAsync(
            List<long>? submittedIds,
            Dictionary<string, string> errors,
            CancellationToken cancellationToken)
        {
            var ids = submittedIds ?? [];

            if (ids.Count == 0)
            {
                if (!AllowEmptyServiceSelection)
                {
                    errors[nameof(AtmFormViewModel.SelectedServiceIds)] = "Select at least one supported service.";
                }

                return [];
            }

            if (ids.Any(id => id <= 0))
            {
                errors[nameof(AtmFormViewModel.SelectedServiceIds)] = "One or more selected services are invalid.";
                return [];
            }

            var distinctIds = ids.Distinct().ToList();
            if (distinctIds.Count != ids.Count)
            {
                errors[nameof(AtmFormViewModel.SelectedServiceIds)] = "Duplicate service selections are not allowed.";
                return [];
            }

            var services = await _atmRepository.GetServiceTypesByIdsAsync(distinctIds, cancellationToken);
            if (services.Count != distinctIds.Count)
            {
                errors[nameof(AtmFormViewModel.SelectedServiceIds)] = "One or more selected services do not exist.";
                return [];
            }

            return services;
        }

        private static (NormalizedAtmInput Normalized, Dictionary<string, string> Errors) NormalizeAndValidate(AtmFormViewModel model)
        {
            var errors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var atmCode = (model.AtmCode ?? string.Empty).Trim().ToUpperInvariant();
            var branchName = (model.BranchName ?? string.Empty).Trim();
            var addressLine = (model.AddressLine ?? string.Empty).Trim();
            var area = (model.Area ?? string.Empty).Trim();
            var city = (model.City ?? string.Empty).Trim();
            var state = (model.State ?? string.Empty).Trim();
            var pinCode = (model.PinCode ?? string.Empty).Trim();
            var contactDetails = string.IsNullOrWhiteSpace(model.ContactDetails) ? null : model.ContactDetails.Trim();

            if (atmCode.Length == 0)
            {
                errors[nameof(AtmFormViewModel.AtmCode)] = "ATM code is required.";
            }
            else if (atmCode.Length > 50)
            {
                errors[nameof(AtmFormViewModel.AtmCode)] = "ATM code cannot exceed 50 characters.";
            }
            else if (!AtmCodeRegex().IsMatch(atmCode))
            {
                errors[nameof(AtmFormViewModel.AtmCode)] = "ATM code may contain only letters, digits, hyphens, and underscores.";
            }

            ValidateRequired(branchName, 150, nameof(AtmFormViewModel.BranchName), "Branch name", errors);
            ValidateRequired(addressLine, 255, nameof(AtmFormViewModel.AddressLine), "Address line", errors);
            ValidateRequired(area, 100, nameof(AtmFormViewModel.Area), "Area", errors);
            ValidateRequired(city, 100, nameof(AtmFormViewModel.City), "City", errors);
            ValidateRequired(state, 100, nameof(AtmFormViewModel.State), "State", errors);

            if (pinCode.Length == 0)
            {
                errors[nameof(AtmFormViewModel.PinCode)] = "PIN code is required.";
            }
            else if (!PinCodeRegex().IsMatch(pinCode))
            {
                errors[nameof(AtmFormViewModel.PinCode)] = "PIN code must be a valid 6-digit number.";
            }

            if (contactDetails is not null && contactDetails.Length > 150)
            {
                errors[nameof(AtmFormViewModel.ContactDetails)] = "Contact details cannot exceed 150 characters.";
            }

            if (!Enum.IsDefined(model.OperationalStatus))
            {
                errors[nameof(AtmFormViewModel.OperationalStatus)] = "Select a valid operational status.";
            }

            return (
                new NormalizedAtmInput(
                    atmCode,
                    branchName,
                    addressLine,
                    area,
                    city,
                    state,
                    pinCode,
                    contactDetails,
                    model.OperationalStatus),
                errors);
        }

        private static void ValidateRequired(
            string value,
            int maxLength,
            string fieldName,
            string label,
            Dictionary<string, string> errors)
        {
            if (value.Length == 0)
            {
                errors[fieldName] = $"{label} is required.";
            }
            else if (value.Length > maxLength)
            {
                errors[fieldName] = $"{label} cannot exceed {maxLength} characters.";
            }
        }

        private static AtmOperationResult DuplicateCodeResult(string atmCode)
        {
            return AtmOperationResult.Failure(
                AtmOperationErrorType.DuplicateCode,
                $"An ATM with code '{atmCode}' already exists.",
                new Dictionary<string, string>
                {
                    [nameof(AtmFormViewModel.AtmCode)] = $"ATM code '{atmCode}' is already in use."
                });
        }

        private static bool TryDecodeRowVersion(string? rowVersion, out byte[]? bytes)
        {
            bytes = null;
            if (string.IsNullOrWhiteSpace(rowVersion))
            {
                return false;
            }

            try
            {
                var decoded = Convert.FromBase64String(rowVersion.Trim());
                if (decoded.Length == 0)
                {
                    return false;
                }

                bytes = decoded;
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool IsUniqueConstraintViolation(DbUpdateException exception)
        {
            return exception.InnerException is SqlException sqlEx &&
                   (sqlEx.Number == 2601 || sqlEx.Number == 2627);
        }

        [GeneratedRegex(@"^[A-Z0-9][A-Z0-9\-_]*$")]
        private static partial Regex AtmCodeRegex();

        [GeneratedRegex(@"^\d{6}$")]
        private static partial Regex PinCodeRegex();

        private sealed record NormalizedAtmInput(
            string AtmCode,
            string BranchName,
            string AddressLine,
            string Area,
            string City,
            string State,
            string PinCode,
            string? ContactDetails,
            OperationalStatus OperationalStatus);
    }
}
