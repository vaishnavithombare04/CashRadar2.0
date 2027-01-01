using CashRadar.Data;
using CashRadar.Models.Domain;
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
            var query = _dbContext.Atms
                .AsNoTracking()
                .Include(a => a.ServiceMappings)
                    .ThenInclude(m => m.ServiceType)
                .AsQueryable();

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

        public async Task<IReadOnlyList<AtmServiceType>> GetAllServiceTypesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.AtmServiceTypes
                .AsNoTracking()
                .OrderBy(s => s.ServiceName)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<(AtmServiceType ServiceType, int AssignedAtmCount)>> GetServiceTypesWithUsageAsync(
            CancellationToken cancellationToken = default)
        {
            var rows = await _dbContext.AtmServiceTypes
                .AsNoTracking()
                .OrderBy(s => s.ServiceName)
                .Select(s => new
                {
                    ServiceType = s,
                    AssignedCount = s.AtmMappings.Count
                })
                .ToListAsync(cancellationToken);

            return rows.Select(r => (r.ServiceType, r.AssignedCount)).ToList();
        }

        public Task<AtmServiceType?> GetServiceTypeByIdAsync(
            long serviceId,
            bool trackChanges = false,
            CancellationToken cancellationToken = default)
        {
            var query = trackChanges
                ? _dbContext.AtmServiceTypes.AsQueryable()
                : _dbContext.AtmServiceTypes.AsNoTracking();

            return query.FirstOrDefaultAsync(s => s.ServiceId == serviceId, cancellationToken);
        }

        public Task<bool> ExistsServiceTypeByNameAsync(
            string normalizedServiceName,
            long? excludeServiceId = null,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.AtmServiceTypes
                .AsNoTracking()
                .Where(s => s.ServiceName == normalizedServiceName);

            if (excludeServiceId.HasValue)
            {
                query = query.Where(s => s.ServiceId != excludeServiceId.Value);
            }

            return query.AnyAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<AtmServiceType>> GetServiceTypesByIdsAsync(
            IReadOnlyCollection<long> serviceIds,
            CancellationToken cancellationToken = default)
        {
            if (serviceIds.Count == 0)
            {
                return [];
            }

            return await _dbContext.AtmServiceTypes
                .AsNoTracking()
                .Where(s => serviceIds.Contains(s.ServiceId))
                .OrderBy(s => s.ServiceName)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<AtmServiceMapping>> GetServiceMappingsForAtmAsync(
            long atmId,
            bool trackChanges = false,
            CancellationToken cancellationToken = default)
        {
            var query = trackChanges
                ? _dbContext.AtmServiceMappings.Include(m => m.ServiceType).AsQueryable()
                : _dbContext.AtmServiceMappings.AsNoTracking().Include(m => m.ServiceType);

            return await query
                .Where(m => m.AtmId == atmId)
                .OrderBy(m => m.ServiceType.ServiceName)
                .ToListAsync(cancellationToken);
        }

        public void AddServiceType(AtmServiceType serviceType)
        {
            _dbContext.AtmServiceTypes.Add(serviceType);
        }

        public void AddServiceMappings(IEnumerable<AtmServiceMapping> mappings)
        {
            _dbContext.AtmServiceMappings.AddRange(mappings);
        }

        public void RemoveServiceMappings(IEnumerable<AtmServiceMapping> mappings)
        {
            _dbContext.AtmServiceMappings.RemoveRange(mappings);
        }
    }
}
