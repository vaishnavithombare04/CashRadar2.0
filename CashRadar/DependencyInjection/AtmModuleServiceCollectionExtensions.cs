using CashRadar.Repositories;
using CashRadar.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CashRadar.DependencyInjection
{
    /// <summary>
    /// Module-specific DI registration for Member 2 (ATM, Services, Cash, and Public Search).
    /// Coordinator (Member 1 / Vaishnavi) adds one call in Program.cs:
    ///     builder.Services.AddAtmModule();
    /// </summary>
    public static class AtmModuleServiceCollectionExtensions
    {
        public static IServiceCollection AddAtmModule(this IServiceCollection services)
        {
            services.AddScoped<IAtmRepository, AtmRepository>();
            services.AddScoped<IAtmService, AtmService>();
            services.AddScoped<ICashRepository, CashRepository>();
            services.AddSingleton<ICashFreshnessService, CashFreshnessService>();
            services.AddScoped<ICashAvailabilityService, CashAvailabilityService>();
            services.AddScoped<IAtmSearchService, AtmSearchService>();
            return services;
        }
    }
}
