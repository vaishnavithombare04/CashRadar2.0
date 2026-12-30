using System.ComponentModel.DataAnnotations;
using CashRadar.Models.Enums;

namespace CashRadar.Models.Domain
{
    public class Atm
    {
        public long AtmId { get; set; }

        [Required]
        [StringLength(50)]
        public string AtmCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string AddressLine { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Area { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string State { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string PinCode { get; set; } = string.Empty;

        [StringLength(150)]
        public string? ContactDetails { get; set; }

        public OperationalStatus OperationalStatus { get; set; } = OperationalStatus.Active;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public ICollection<AtmServiceMapping> ServiceMappings { get; set; } = new List<AtmServiceMapping>();
        public ICollection<CashUpdate> CashUpdates { get; set; } = new List<CashUpdate>();
        public ICollection<IssueReport> IssueReports { get; set; } = new List<IssueReport>();
    }
}

