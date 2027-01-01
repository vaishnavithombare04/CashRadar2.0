using CashRadar.Repositories;
using CashRadar.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CashRadar.DependencyInjection
{
    public static class IssueModuleServiceCollectionExtensions
    {
        public static IServiceCollection AddIssueModule(
            this IServiceCollection services)
        {
            services.AddScoped<IIssueRepository, IssueRepository>();

            services.AddScoped<IIssueService, IssueService>();

            return services;
        }
    }
}