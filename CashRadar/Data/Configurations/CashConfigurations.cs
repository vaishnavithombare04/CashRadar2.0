using CashRadar.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashRadar.Data.Configurations
{
    public class CashDenominationConfiguration : IEntityTypeConfiguration<CashDenomination>
    {
        public void Configure(EntityTypeBuilder<CashDenomination> builder)
        {
            builder.ToTable(t => t.HasCheckConstraint("CK_CashDenominations_DenominationValue_Positive", "[DenominationValue] > 0"));

            builder.HasKey(d => d.DenominationId);
            builder.Property(d => d.DenominationValue).IsRequired();
            builder.HasIndex(d => d.DenominationValue).IsUnique();
            builder.Property(d => d.IsActive).HasDefaultValue(true);
        }
    }

    public class CashUpdateConfiguration : IEntityTypeConfiguration<CashUpdate>
    {
        public void Configure(EntityTypeBuilder<CashUpdate> builder)
        {
            builder.HasKey(c => c.CashUpdateId);

            builder.Property(c => c.UpdatedByUserId).IsRequired().HasMaxLength(450);
            builder.Property(c => c.TransactionType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(c => c.TotalEstimatedCash).HasPrecision(12, 2);
            builder.Property(c => c.Remarks).HasMaxLength(255);
            builder.Property(c => c.UpdateTimeUtc).IsRequired();

            builder.HasOne(c => c.Atm)
                .WithMany(a => a.CashUpdates)
                .HasForeignKey(c => c.AtmId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.UpdatedByUser)
                .WithMany()
                .HasForeignKey(c => c.UpdatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => new { c.AtmId, c.UpdateTimeUtc, c.CashUpdateId })
                .IsDescending(false, true, true);
        }
    }

    public class CashUpdateDetailConfiguration : IEntityTypeConfiguration<CashUpdateDetail>
    {
        public void Configure(EntityTypeBuilder<CashUpdateDetail> builder)
        {
            builder.ToTable(t => t.HasCheckConstraint("CK_CashUpdateDetails_NoteCount_NonNegative", "[NoteCount] >= 0"));

            builder.HasKey(d => d.DetailId);
            builder.Property(d => d.NoteCount).IsRequired();
            builder.Property(d => d.EstimatedAmount).HasPrecision(12, 2);

            builder.HasOne(d => d.CashUpdate)
                .WithMany(c => c.Details)
                .HasForeignKey(d => d.CashUpdateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.Denomination)
                .WithMany(den => den.CashUpdateDetails)
                .HasForeignKey(d => d.DenominationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(d => new { d.CashUpdateId, d.DenominationId }).IsUnique();
        }
    }
}

