using System.ComponentModel.DataAnnotations;
using CashRadar.Models.Enums;

namespace CashRadar.ViewModels.Cash
{
    public sealed record CashDenominationBreakdownDto(
        long DenominationId,
        int DenominationValue,
        int NoteCount,
        decimal EstimatedAmount);

    /// <summary>
    /// Public-facing and reporting contract returning strictly the single latest snapshot for an ATM.
    /// TotalEstimatedCash is null when no snapshot exists (distinct from an actual balance of 0.00).
    /// </summary>
    public sealed record CurrentCashSnapshotDto(
        long AtmId,
        long? CashUpdateId,
        decimal? TotalEstimatedCash,
        DateTime? UpdateTimeUtc,
        FreshnessStatus FreshnessStatus,
        IReadOnlyList<CashDenominationBreakdownDto> Breakdown);

    public class CashDenominationEntryViewModel
    {
        public long DenominationId { get; set; }

        /// <summary>
        /// Display-only denomination value; never trusted on POST.
        /// </summary>
        public int DenominationValue { get; set; }

        /// <summary>
        /// Display-only prior note count from the latest snapshot.
        /// </summary>
        public int CurrentNoteCount { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Note count must be a non-negative whole number.")]
        [Display(Name = "Notes")]
        public int NoteCount { get; set; }
    }

    public class CashUpdateViewModel
    {
        public long AtmId { get; set; }
        public string AtmCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string LocationSummary { get; set; } = string.Empty;
        public OperationalStatus OperationalStatus { get; set; }
        public bool IsActive { get; set; }

        public decimal? CurrentTotalEstimatedCash { get; set; }
        public DateTime? LastUpdatedUtc { get; set; }
        public FreshnessStatus FreshnessStatus { get; set; } = FreshnessStatus.NotAvailable;
        public IReadOnlyList<CashDenominationBreakdownDto> CurrentBreakdown { get; set; } = [];

        /// <summary>
        /// Concurrency token matching the latest CashUpdateId when this form was loaded (null if no snapshot existed yet).
        /// </summary>
        public long? ExpectedLatestCashUpdateId { get; set; }

        [Required(ErrorMessage = "Select a transaction type.")]
        [EnumDataType(typeof(CashTransactionType), ErrorMessage = "Invalid cash transaction type.")]
        [Display(Name = "Transaction Type")]
        public CashTransactionType TransactionType { get; set; } = CashTransactionType.CashDeposit;

        [StringLength(255, ErrorMessage = "Remarks cannot exceed 255 characters.")]
        [Display(Name = "Remarks (Optional)")]
        public string? Remarks { get; set; }

        public List<CashDenominationEntryViewModel> Entries { get; set; } = [];
    }

    public class CashHistoryItemViewModel
    {
        public long CashUpdateId { get; set; }
        public CashTransactionType TransactionType { get; set; }
        public decimal TotalEstimatedCash { get; set; }
        public string? Remarks { get; set; }
        public DateTime UpdateTimeUtc { get; set; }
        public string UpdatedByDisplay { get; set; } = string.Empty;
        public IReadOnlyList<CashDenominationBreakdownDto> Breakdown { get; set; } = [];
    }

    public class CashHistoryViewModel
    {
        public long AtmId { get; set; }
        public string AtmCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string LocationSummary { get; set; } = string.Empty;
        public OperationalStatus OperationalStatus { get; set; }
        public bool IsActive { get; set; }
        public decimal? CurrentTotalEstimatedCash { get; set; }
        public DateTime? LastUpdatedUtc { get; set; }
        public FreshnessStatus FreshnessStatus { get; set; } = FreshnessStatus.NotAvailable;
        public IReadOnlyList<CashDenominationBreakdownDto> CurrentBreakdown { get; set; } = [];
        public IReadOnlyList<CashHistoryItemViewModel> History { get; set; } = [];
    }

    public class CashOverviewItemViewModel
    {
        public long AtmId { get; set; }
        public string AtmCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PinCode { get; set; } = string.Empty;
        public OperationalStatus OperationalStatus { get; set; }
        public bool IsActive { get; set; }
        public decimal? CurrentTotalEstimatedCash { get; set; }
        public DateTime? LastUpdatedUtc { get; set; }
        public FreshnessStatus FreshnessStatus { get; set; } = FreshnessStatus.NotAvailable;
    }

    public class CashOverviewViewModel
    {
        public IReadOnlyList<CashOverviewItemViewModel> Items { get; set; } = [];
    }
}
