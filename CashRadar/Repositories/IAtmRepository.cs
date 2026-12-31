using CashRadar.Models.Domain;
using CashRadar.Models.Enums;
using AtmEntity = CashRadar.Models.Domain.Atm;

namespace CashRadar.Repositories
{
    public interface IAtmRepository
    {
        Task<IReadOnlyList<AtmEntity>> GetAllAsync(
            string? search = null,
            OperationalStatus? operationalStatus = null,
            bool? isActive = null,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AtmEntity>> GetActiveForSelectionAsync(CancellationToken cancellationToken = default);

        Task<AtmEntity?> GetByIdAsync(long atmId, bool trackChanges = false, CancellationToken cancellationToken = default);

        Task<bool> ExistsByCodeAsync(string normalizedAtmCode, long? excludeAtmId = null, CancellationToken cancellationToken = default);

        void Add(AtmEntity atm);

        Task<IReadOnlyList<AtmServiceType>> GetAllServiceTypesAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<(AtmServiceType ServiceType, int AssignedAtmCount)>> GetServiceTypesWithUsageAsync(
            CancellationToken cancellationToken = default);

        Task<AtmServiceType?> GetServiceTypeByIdAsync(long serviceId, bool trackChanges = false, CancellationToken cancellationToken = default);

        Task<bool> ExistsServiceTypeByNameAsync(
            string normalizedServiceName,
            long? excludeServiceId = null,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AtmServiceType>> GetServiceTypesByIdsAsync(
            IReadOnlyCollection<long> serviceIds,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AtmServiceMapping>> GetServiceMappingsForAtmAsync(
            long atmId,
            bool trackChanges = false,
            CancellationToken cancellationToken = default);

        void AddServiceType(AtmServiceType serviceType);

        void AddServiceMappings(IEnumerable<AtmServiceMapping> mappings);

        void RemoveServiceMappings(IEnumerable<AtmServiceMapping> mappings);
    }
}
