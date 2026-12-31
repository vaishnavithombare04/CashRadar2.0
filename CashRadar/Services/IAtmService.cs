using CashRadar.Models.Enums;
using CashRadar.ViewModels.Atm;

namespace CashRadar.Services
{
    public interface IAtmService
    {
        Task<AtmListViewModel> GetAdminListAsync(
            string? search = null,
            OperationalStatus? operationalStatus = null,
            bool? isActive = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Active-ATM read contract exposed for Member 3 customer issue selection.
        /// Returns all soft-active ATMs (IsActive = true), ordered by City, BranchName, AtmCode.
        /// </summary>
        Task<IReadOnlyList<ActiveAtmOptionDto>> GetActiveAtmsForIssueSelectionAsync(
            CancellationToken cancellationToken = default);

        Task<AtmFormViewModel?> GetForEditAsync(long atmId, CancellationToken cancellationToken = default);

        Task<List<ServiceCheckboxOptionViewModel>> GetServiceCheckboxOptionsAsync(
            IEnumerable<long>? selectedServiceIds = null,
            CancellationToken cancellationToken = default);

        Task<AtmServiceTypesPageViewModel> GetServiceTypesPageAsync(CancellationToken cancellationToken = default);

        Task<AtmOperationResult> CreateServiceTypeAsync(
            string serviceName,
            string actorUserId,
            CancellationToken cancellationToken = default);

        Task<AtmOperationResult> RenameServiceTypeAsync(
            long serviceId,
            string serviceName,
            string actorUserId,
            CancellationToken cancellationToken = default);

        Task<AtmOperationResult> CreateAtmAsync(
            AtmFormViewModel model,
            string actorUserId,
            CancellationToken cancellationToken = default);

        Task<AtmOperationResult> UpdateAtmAsync(
            long atmId,
            AtmFormViewModel model,
            string actorUserId,
            CancellationToken cancellationToken = default);

        Task<AtmOperationResult> ChangeOperationalStatusAsync(
            long atmId,
            OperationalStatus newStatus,
            string? rowVersion,
            string actorUserId,
            CancellationToken cancellationToken = default);

        Task<AtmOperationResult> SetActiveStateAsync(
            long atmId,
            bool isActive,
            string? rowVersion,
            string actorUserId,
            CancellationToken cancellationToken = default);
    }
}
