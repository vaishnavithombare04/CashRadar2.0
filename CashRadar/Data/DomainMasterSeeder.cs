using CashRadar.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CashRadar.Data
{
    /// <summary>
    /// Idempotently seeds shared master lookup values for ATM service types and cash denominations.
    /// </summary>
    public static class DomainMasterSeeder
    {
        private static readonly string[] DefaultServices =
        [
            "Cash Withdrawal",
            "Balance Enquiry",
            "Cash Deposit",
            "Mini Statement",
            "PIN Change"
        ];

        private static readonly int[] DefaultDenominations = [100, 200, 500];

        public static async Task SeedAsync(IServiceProvider services, ILogger logger)
        {
            var dbContext = services.GetRequiredService<ApplicationDbContext>();

            var existingServices = await dbContext.AtmServiceTypes
                .Select(s => s.ServiceName)
                .ToListAsync();

            var existingServiceSet = new HashSet<string>(existingServices, StringComparer.OrdinalIgnoreCase);
            var addedServices = 0;

            foreach (var serviceName in DefaultServices)
            {
                if (!existingServiceSet.Contains(serviceName))
                {
                    dbContext.AtmServiceTypes.Add(new AtmServiceType { ServiceName = serviceName });
                    addedServices++;
                }
            }

            var existingDenominations = await dbContext.CashDenominations
                .Select(d => d.DenominationValue)
                .ToListAsync();

            var existingDenominationSet = existingDenominations.ToHashSet();
            var addedDenominations = 0;

            foreach (var value in DefaultDenominations)
            {
                if (!existingDenominationSet.Contains(value))
                {
                    dbContext.CashDenominations.Add(new CashDenomination
                    {
                        DenominationValue = value,
                        IsActive = true
                    });
                    addedDenominations++;
                }
            }

            if (addedServices > 0 || addedDenominations > 0)
            {
                await dbContext.SaveChangesAsync();
                logger.LogInformation("Seeded {Services} ATM service types and {Denominations} cash denominations.",
                    addedServices, addedDenominations);
            }
        }
    }
}

