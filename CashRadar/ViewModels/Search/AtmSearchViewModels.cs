using CashRadar.Models.Enums;
using CashRadar.ViewModels.Atm;
using CashRadar.ViewModels.Cash;

namespace CashRadar.ViewModels.Search
{
    public class AtmSearchCriteriaViewModel
    {
        public const int DefaultPageSize = 6;
        public const int MaxPageSize = 24;
        public const string AllStatusesValue = "All";

        public string? City { get; set; }
        public string? Area { get; set; }
        public string? PinCode { get; set; }

        /// <summary>
        /// Defaults to "Active". Accepts "Active", "OutOfService", "TemporarilyClosed", or "All".
        /// </summary>
        public string StatusFilter { get; set; } = nameof(OperationalStatus.Active);

        /// <summary>
        /// Matches ANY selected service (OR semantics, matching original CashRadar reference).
        /// </summary>
        public List<long> ServiceIds { get; set; } = [];

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = DefaultPageSize;
    }

    public class AtmSearchResultItemViewModel
    {
        public long AtmId { get; set; }
        public string AtmCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public string? ContactDetails { get; set; }
        public OperationalStatus OperationalStatus { get; set; }
        public IReadOnlyList<string> SupportedServices { get; set; } = [];

        /// <summary>
        /// Null when no cash snapshot exists (distinct from actual zero 0.00).
        /// </summary>
        public decimal? EstimatedCash { get; set; }
        public DateTime? LastUpdatedUtc { get; set; }
        public FreshnessStatus FreshnessStatus { get; set; } = FreshnessStatus.NotAvailable;
    }

    public class AtmSearchPageViewModel
    {
        public AtmSearchCriteriaViewModel Criteria { get; set; } = new();
        public IReadOnlyList<ServiceCheckboxOptionViewModel> AvailableServices { get; set; } = [];
        public IReadOnlyList<AtmSearchResultItemViewModel> Items { get; set; } = [];
        public IReadOnlyList<string> ValidationMessages { get; set; } = [];

        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = AtmSearchCriteriaViewModel.DefaultPageSize;
        public int TotalPages => TotalCount == 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }

    public class AtmPublicDetailsViewModel
    {
        public long AtmId { get; set; }
        public string AtmCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public string? ContactDetails { get; set; }
        public OperationalStatus OperationalStatus { get; set; }
        public IReadOnlyList<string> SupportedServices { get; set; } = [];

        public decimal? EstimatedCash { get; set; }
        public DateTime? LastUpdatedUtc { get; set; }
        public FreshnessStatus FreshnessStatus { get; set; } = FreshnessStatus.NotAvailable;
        public IReadOnlyList<CashDenominationBreakdownDto> DenominationBreakdown { get; set; } = [];
    }

    public class HomeLandingViewModel
    {
        public AtmSearchCriteriaViewModel Criteria { get; set; } = new();
        public IReadOnlyList<ServiceCheckboxOptionViewModel> AvailableServices { get; set; } = [];
        public IReadOnlyList<AtmSearchResultItemViewModel> RecentlyUpdatedAtms { get; set; } = [];
    }
}
