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
    }
}
