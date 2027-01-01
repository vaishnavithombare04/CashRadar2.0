using CashRadar.ViewModels.Search;

namespace CashRadar.Services
{
    public interface IAtmSearchService
    {
        Task<AtmSearchPageViewModel> SearchAsync(
            AtmSearchCriteriaViewModel criteria,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns public ATM details + latest cash snapshot for soft-active ATMs only.
        /// Returns null for missing or deactivated ATMs. Contains zero private user data.
        /// </summary>
        Task<AtmPublicDetailsViewModel?> GetPublicDetailsAsync(
            long atmId,
            CancellationToken cancellationToken = default);

        Task<HomeLandingViewModel> GetLandingPageAsync(
            int recentCount = 6,
            CancellationToken cancellationToken = default);
    }
}
