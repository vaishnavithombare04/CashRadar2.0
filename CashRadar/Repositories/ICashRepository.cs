using CashRadar.Models.Domain;

namespace CashRadar.Repositories
{
    public interface ICashRepository
    {
        Task<IReadOnlyList<CashDenomination>> GetActiveDenominationsAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CashDenomination>> GetDenominationsByIdsAsync(
            IReadOnlyCollection<long> denominationIds,
            CancellationToken cancellationToken = default);

        Task<CashUpdate?> GetLatestSnapshotAsync(long atmId, CancellationToken cancellationToken = default);

        Task<IReadOnlyDictionary<long, CashUpdate>> GetLatestSnapshotsForAtmsAsync(
            IReadOnlyCollection<long> atmIds,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CashUpdate>> GetHistoryForAtmAsync(
            long atmId,
            int? take = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Acquires a SQL Server update lock on the target ATM row for the duration of the current transaction
        /// so concurrent cash updates for the same ATM serialize safely and cannot lose notes.
        /// Returns false if the ATM does not exist.
        /// </summary>
        Task<bool> LockAtmForCashUpdateAsync(long atmId, CancellationToken cancellationToken = default);

        void AddCashUpdate(CashUpdate cashUpdate);
    }
}
