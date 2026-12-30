using System.ComponentModel.DataAnnotations;
using CashRadar.Models.Enums;

namespace CashRadar.Models.Domain
{
    public class CashDenomination
    {
        public long DenominationId { get; set; }

        public int DenominationValue { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<CashUpdateDetail> CashUpdateDetails { get; set; } = new List<CashUpdateDetail>();
    }

    public class CashUpdate
    {
        public long CashUpdateId { get; set; }

        public long AtmId { get; set; }
        public Atm Atm { get; set; } = null!;

        [Required]
        [StringLength(450)]
        public string UpdatedByUserId { get; set; } = string.Empty;
        public ApplicationUser UpdatedByUser { get; set; } = null!;

        public CashTransactionType TransactionType { get; set; }

        public decimal TotalEstimatedCash { get; set; }

        [StringLength(255)]
        public string? Remarks { get; set; }

        public DateTime UpdateTimeUtc { get; set; } = DateTime.UtcNow;

        public ICollection<CashUpdateDetail> Details { get; set; } = new List<CashUpdateDetail>();
    }

    public class CashUpdateDetail
    {
        public long DetailId { get; set; }

        public long CashUpdateId { get; set; }
        public CashUpdate CashUpdate { get; set; } = null!;

        public long DenominationId { get; set; }
        public CashDenomination Denomination { get; set; } = null!;

        public int NoteCount { get; set; }

        public decimal EstimatedAmount { get; set; }
    }
}

