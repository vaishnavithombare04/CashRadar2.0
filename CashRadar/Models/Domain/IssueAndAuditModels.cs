using System.ComponentModel.DataAnnotations;
using CashRadar.Models.Enums;

namespace CashRadar.Models.Domain
{
    public class IssueReport
    {
        public long IssueId { get; set; }

        [Required]
        [StringLength(30)]
        public string ReferenceNumber { get; set; } = string.Empty;

        public long AtmId { get; set; }
        public Atm Atm { get; set; } = null!;

        [Required]
        [StringLength(450)]
        public string CustomerId { get; set; } = string.Empty;
        public ApplicationUser Customer { get; set; } = null!;

        public IssueType IssueType { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        public IssueStatus Status { get; set; } = IssueStatus.Open;

        [StringLength(1000)]
        public string? ResolutionNotes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? ResolvedAtUtc { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public ICollection<IssueHistory> History { get; set; } = new List<IssueHistory>();
    }

    public class IssueHistory
    {
        public long HistoryId { get; set; }

        public long IssueId { get; set; }
        public IssueReport IssueReport { get; set; } = null!;

        public IssueStatus? OldStatus { get; set; }

        public IssueStatus NewStatus { get; set; }

        [Required]
        [StringLength(450)]
        public string ChangedByUserId { get; set; } = string.Empty;
        public ApplicationUser ChangedByUser { get; set; } = null!;

        [StringLength(1000)]
        public string? Notes { get; set; }

        public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    }

    public class AuditLog
    {
        public long AuditId { get; set; }

        [StringLength(450)]
        public string? ActorUserId { get; set; }
        public ApplicationUser? ActorUser { get; set; }

        [Required]
        [StringLength(80)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string EntityType { get; set; } = string.Empty;

        [StringLength(64)]
        public string? EntityId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Details { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
/*
 These classes only define the data structure. They do not automatically record activities. 
You must implement that logic in your controller, service or EF Core interceptor.
 */
