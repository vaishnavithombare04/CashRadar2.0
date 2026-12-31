using CashRadar.Data;
using CashRadar.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CashRadar.Repositories
{
    public class CashRepository : ICashRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CashRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<CashDenomination>> GetActiveDenominationsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.CashDenominations
                .AsNoTracking()
                .Where(d => d.IsActive)
                .OrderBy(d => d.DenominationValue)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<CashDenomination>> GetDenominationsByIdsAsync(
            IReadOnlyCollection<long> denominationIds,
            CancellationToken cancellationToken = default)
        {
            if (denominationIds.Count == 0)
            {
                return [];
            }

            return await _dbContext.CashDenominations
                .AsNoTracking()
                .Where(d => denominationIds.Contains(d.DenominationId))
                .ToListAsync(cancellationToken);
        }

        public Task<CashUpdate?> GetLatestSnapshotAsync(long atmId, CancellationToken cancellationToken = default)
        {
            return _dbContext.CashUpdates
                .AsNoTracking()
                .Include(c => c.Details)
                    .ThenInclude(d => d.Denomination)
                .Where(c => c.AtmId == atmId)
                .OrderByDescending(c => c.UpdateTimeUtc)
                .ThenByDescending(c => c.CashUpdateId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyDictionary<long, CashUpdate>> GetLatestSnapshotsForAtmsAsync(
            IReadOnlyCollection<long> atmIds,
            CancellationToken cancellationToken = default)
        {
            if (atmIds.Count == 0)
            {
                return new Dictionary<long, CashUpdate>();
            }

            // Pick strictly the single latest CashUpdateId per ATM (UpdateTimeUtc DESC, CashUpdateId DESC).
            var latestIds = await _dbContext.Atms
                .AsNoTracking()
                .Where(a => atmIds.Contains(a.AtmId))
                .Select(a => a.CashUpdates
                    .OrderByDescending(c => c.UpdateTimeUtc)
                    .ThenByDescending(c => c.CashUpdateId)
                    .Select(c => (long?)c.CashUpdateId)
                    .FirstOrDefault())
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .ToListAsync(cancellationToken);

            if (latestIds.Count == 0)
            {
                return new Dictionary<long, CashUpdate>();
            }

            var snapshots = await _dbContext.CashUpdates
                .AsNoTracking()
                .Include(c => c.Details)
                    .ThenInclude(d => d.Denomination)
                .Where(c => latestIds.Contains(c.CashUpdateId))
                .ToListAsync(cancellationToken);

            return snapshots.ToDictionary(c => c.AtmId);
        }

        public async Task<IReadOnlyList<CashUpdate>> GetHistoryForAtmAsync(
            long atmId,
            int? take = null,
            CancellationToken cancellationToken = default)
        {
            IQueryable<CashUpdate> query = _dbContext.CashUpdates
                .AsNoTracking()
                .Include(c => c.Details)
                    .ThenInclude(d => d.Denomination)
                .Include(c => c.UpdatedByUser)
                .Where(c => c.AtmId == atmId)
                .OrderByDescending(c => c.UpdateTimeUtc)
                .ThenByDescending(c => c.CashUpdateId);

            if (take.HasValue && take.Value > 0)
            {
                query = query.Take(take.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<bool> LockAtmForCashUpdateAsync(long atmId, CancellationToken cancellationToken = default)
        {
            // Parameterized query via FormattableString; acquires UPDLOCK, HOLDLOCK until transaction commits/rolls back.
            var lockedAtmId = await _dbContext.Database
                .SqlQuery<long>($"SELECT [AtmId] AS [Value] FROM [dbo].[Atms] WITH (UPDLOCK, HOLDLOCK) WHERE [AtmId] = {atmId}")
                .FirstOrDefaultAsync(cancellationToken);

            return lockedAtmId == atmId && lockedAtmId > 0;
        }

        public void AddCashUpdate(CashUpdate cashUpdate)
        {
            _dbContext.CashUpdates.Add(cashUpdate);
        }
    }
}
