using CashRadar.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashRadar.Data.Configurations
{
    public class IssueReportConfiguration : IEntityTypeConfiguration<IssueReport>
    {
        public void Configure(EntityTypeBuilder<IssueReport> builder)
        {
            builder.HasKey(i => i.IssueId);

            builder.Property(i => i.ReferenceNumber).IsRequired().HasMaxLength(30);
            builder.HasIndex(i => i.ReferenceNumber).IsUnique();

            builder.Property(i => i.CustomerId).IsRequired().HasMaxLength(450);

            builder.Property(i => i.IssueType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(i => i.Description).IsRequired().HasMaxLength(1000);

            builder.Property(i => i.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(i => i.ResolutionNotes).HasMaxLength(1000);
            builder.Property(i => i.CreatedAtUtc).IsRequired();
            builder.Property(i => i.UpdatedAtUtc).IsRequired();
            builder.Property(i => i.RowVersion).IsRowVersion();

            builder.HasOne(i => i.Atm)
                .WithMany(a => a.IssueReports)
                .HasForeignKey(i => i.AtmId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Customer)
                .WithMany()
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => new { i.CustomerId, i.CreatedAtUtc }).IsDescending(false, true);
            builder.HasIndex(i => new { i.Status, i.CreatedAtUtc }).IsDescending(false, true);
        }
    }

    public class IssueHistoryConfiguration : IEntityTypeConfiguration<IssueHistory>
    {
        public void Configure(EntityTypeBuilder<IssueHistory> builder)
        {
            builder.HasKey(h => h.HistoryId);

            builder.Property(h => h.OldStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(h => h.NewStatus)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(h => h.ChangedByUserId).IsRequired().HasMaxLength(450);
            builder.Property(h => h.Notes).HasMaxLength(1000);
            builder.Property(h => h.ChangedAtUtc).IsRequired();

            builder.HasOne(h => h.IssueReport)
                .WithMany(i => i.History)
                .HasForeignKey(h => h.IssueId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.ChangedByUser)
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(h => new { h.IssueId, h.ChangedAtUtc });
        }
    }

    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.HasKey(a => a.AuditId);

            builder.Property(a => a.ActorUserId).HasMaxLength(450);
            builder.Property(a => a.Action).IsRequired().HasMaxLength(80);
            builder.Property(a => a.EntityType).IsRequired().HasMaxLength(50);
            builder.Property(a => a.EntityId).HasMaxLength(64);
            builder.Property(a => a.Details).IsRequired().HasMaxLength(1000);
            builder.Property(a => a.CreatedAtUtc).IsRequired();

            builder.HasOne(a => a.ActorUser)
                .WithMany()
                .HasForeignKey(a => a.ActorUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.CreatedAtUtc).IsDescending();
            builder.HasIndex(a => new { a.EntityType, a.EntityId });
            builder.HasIndex(a => a.Action);
        }
    }
}

