using CashRadar.Models.Enums;

namespace CashRadar.Services
{
    public interface ICashFreshnessService
    {
        TimeSpan FreshnessWindow { get; }

        FreshnessStatus Evaluate(DateTime? lastUpdateTimeUtc, DateTime? nowUtc = null);

        string GetDisplayLabel(FreshnessStatus status);

        string GetBadgeClass(FreshnessStatus status);
    }
}
