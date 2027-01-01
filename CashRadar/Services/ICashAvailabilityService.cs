using CashRadar.ViewModels.Cash;

namespace CashRadar.Services
{
    public interface ICashAvailabilityService
    {
        /// <summary>
        /// Public-facing and reporting contract: returns strictly the single latest snapshot for an ATM.
        /// TotalEstimatedCash is null (FreshnessStatus.NotAvailable) when no update exists — never treated as zero.
        /// </summary>
        Task<CurrentCashSnapshotDto> GetCurrentCashSnapshotAsync(
            long atmId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Batch public-facing/reporting contract returning strictly the latest snapshot per ATM.
        /// </summary>
        Task<IReadOnlyDictionary<long, CurrentCashSnapshotDto>> GetCurrentCashSnapshotsForAtmsAsync(
            IReadOnlyCollection<long> atmIds,
            CancellationToken cancellationToken = default);

        Task<CashOverviewViewModel> GetAdminOverviewAsync(CancellationToken cancellationToken = default);

        Task<CashUpdateViewModel?> BuildUpdateViewModelAsync(long atmId, CancellationToken cancellationToken = default);

        Task<CashHistoryViewModel?> GetHistoryViewModelAsync(long atmId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Atomically records an immutable deposit/withdrawal snapshot and audit entry for an ATM.
        /// Uses both SQL row locking (UPDLOCK, HOLDLOCK under Serializable) and optimistic form-token checking.
        /// </summary>
        Task<CashOperationResult> RecordCashTransactionAsync(
            long atmId,
            CashUpdateViewModel model,
            string actorUserId,
            CancellationToken cancellationToken = default);
    }
}
