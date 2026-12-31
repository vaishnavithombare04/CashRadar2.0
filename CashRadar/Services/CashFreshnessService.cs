using CashRadar.Models.Enums;

namespace CashRadar.Services
{
    /// <summary>
    /// Evaluates cash-snapshot freshness against the agreed 24-hour UTC boundary.
    /// Freshness is always computed at query time and never stored as authoritative DB state.
    /// </summary>
    public class CashFreshnessService : ICashFreshnessService
    {
        public static readonly TimeSpan DefaultFreshnessWindow = TimeSpan.FromHours(24);

        public TimeSpan FreshnessWindow => DefaultFreshnessWindow;

        public FreshnessStatus Evaluate(DateTime? lastUpdateTimeUtc, DateTime? nowUtc = null)
        {
            if (!lastUpdateTimeUtc.HasValue)
            {
                return FreshnessStatus.NotAvailable;
            }

            var utcUpdated = lastUpdateTimeUtc.Value.Kind == DateTimeKind.Utc
                ? lastUpdateTimeUtc.Value
                : DateTime.SpecifyKind(lastUpdateTimeUtc.Value, DateTimeKind.Utc);

            var utcNow = nowUtc.HasValue
                ? (nowUtc.Value.Kind == DateTimeKind.Utc
                    ? nowUtc.Value
                    : DateTime.SpecifyKind(nowUtc.Value, DateTimeKind.Utc))
                : DateTime.UtcNow;

            var age = utcNow - utcUpdated;
            return age <= FreshnessWindow
                ? FreshnessStatus.RecentlyUpdated
                : FreshnessStatus.Outdated;
        }

        public string GetDisplayLabel(FreshnessStatus status) => status switch
        {
            FreshnessStatus.RecentlyUpdated => "Recently Updated",
            FreshnessStatus.Outdated => "Outdated (>24h)",
            FreshnessStatus.NotAvailable => "No Update Yet",
            _ => "Unknown"
        };

        public string GetBadgeClass(FreshnessStatus status) => status switch
        {
            FreshnessStatus.RecentlyUpdated => "bg-success",
            FreshnessStatus.Outdated => "bg-warning text-dark",
            FreshnessStatus.NotAvailable => "bg-secondary",
            _ => "bg-secondary"
        };
    }
}
