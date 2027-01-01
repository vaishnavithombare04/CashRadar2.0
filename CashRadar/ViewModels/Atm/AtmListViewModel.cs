using CashRadar.Models.Enums;

namespace CashRadar.ViewModels.Atm
{
    public class AtmListItemViewModel
    {
        public long AtmId { get; set; }
        public string AtmCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public string? ContactDetails { get; set; }
        public OperationalStatus OperationalStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string RowVersion { get; set; } = string.Empty;
        public IReadOnlyList<string> SupportedServices { get; set; } = [];
    }

    public class AtmListViewModel
    {
        public string? Search { get; set; }
        public OperationalStatus? OperationalStatus { get; set; }
        public bool? IsActive { get; set; }
        public IReadOnlyList<AtmListItemViewModel> Items { get; set; } = [];
    }

    /// <summary>
    /// Shared active-ATM read contract for Member 3 customer issue selection (soft-active ATMs only).
    /// </summary>
    public sealed record ActiveAtmOptionDto(
        long AtmId,
        string AtmCode,
        string BranchName,
        string Area,
        string City,
        string PinCode,
        OperationalStatus OperationalStatus);
}
