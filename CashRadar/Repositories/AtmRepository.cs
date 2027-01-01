using CashRadar.Data;
using CashRadar.Models.Enums;
using Microsoft.EntityFrameworkCore;
using AtmEntity = CashRadar.Models.Domain.Atm;

namespace CashRadar.Repositories
{
    public class AtmRepository : IAtmRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public AtmRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<AtmEntity>> GetAllAsync(
            string? search = null,
            OperationalStatus? operationalStatus = null,
            bool? isActive = null,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Atms.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(a =>
                    a.AtmCode.Contains(term) ||
                    a.BranchName.Contains(term) ||
                    a.Area.Contains(term) ||
                    a.City.Contains(term) ||
                    a.PinCode.Contains(term));
            }

            if (operationalStatus.HasValue)
            {
                query = query.Where(a => a.OperationalStatus == operationalStatus.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(a => a.IsActive == isActive.Value);
            }

            return await query
                .OrderByDescending(a => a.IsActive)
                .ThenBy(a => a.City)
                .ThenBy(a => a.BranchName)
                .ThenBy(a => a.AtmCode)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<AtmEntity>> GetActiveForSelectionAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Atms
                .AsNoTracking()
                .Where(a => a.IsActive)
                .OrderBy(a => a.City)
                .ThenBy(a => a.BranchName)
                .ThenBy(a => a.AtmCode)
                .ToListAsync(cancellationToken);
        }
        
        public Task<AtmEntity?> GetByIdAsync(long atmId, bool trackChanges = false, CancellationToken cancellationToken = default)
        {
            var query = trackChanges ? _dbContext.Atms.AsQueryable() : _dbContext.Atms.AsNoTracking();
            return query.FirstOrDefaultAsync(a => a.AtmId == atmId, cancellationToken);
        }

        public Task<bool> ExistsByCodeAsync(string normalizedAtmCode, long? excludeAtmId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Atms.AsNoTracking().Where(a => a.AtmCode == normalizedAtmCode);

            if (excludeAtmId.HasValue)
            {
                query = query.Where(a => a.AtmId != excludeAtmId.Value);
            }

            return query.AnyAsync(cancellationToken);
        }

        public void Add(AtmEntity atm)
        {
            _dbContext.Atms.Add(atm);
        }
    }
}
