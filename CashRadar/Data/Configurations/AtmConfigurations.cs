using CashRadar.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashRadar.Data.Configurations
{
    public class AtmConfiguration : IEntityTypeConfiguration<Atm>
    {
        public void Configure(EntityTypeBuilder<Atm> builder)
        {
            builder.HasKey(a => a.AtmId);

            builder.Property(a => a.AtmCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(a => a.AtmCode).IsUnique();

            builder.Property(a => a.BranchName).IsRequired().HasMaxLength(150);
            builder.Property(a => a.AddressLine).IsRequired().HasMaxLength(255);
            builder.Property(a => a.Area).IsRequired().HasMaxLength(100);
            builder.Property(a => a.City).IsRequired().HasMaxLength(100);
            builder.Property(a => a.State).IsRequired().HasMaxLength(100);
            builder.Property(a => a.PinCode).IsRequired().HasMaxLength(10);
            builder.Property(a => a.ContactDetails).HasMaxLength(150);

            builder.Property(a => a.OperationalStatus)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(a => a.IsActive).HasDefaultValue(true);
            builder.Property(a => a.CreatedAtUtc).IsRequired();
            builder.Property(a => a.RowVersion).IsRowVersion();

            builder.HasIndex(a => new { a.IsActive, a.OperationalStatus, a.City, a.Area, a.PinCode });
        }
    }

    public class AtmServiceTypeConfiguration : IEntityTypeConfiguration<AtmServiceType>
    {
        public void Configure(EntityTypeBuilder<AtmServiceType> builder)
        {
            builder.HasKey(s => s.ServiceId);
            builder.Property(s => s.ServiceName).IsRequired().HasMaxLength(100);
            builder.HasIndex(s => s.ServiceName).IsUnique();
        }
    }

    public class AtmServiceMappingConfiguration : IEntityTypeConfiguration<AtmServiceMapping>
    {
        public void Configure(EntityTypeBuilder<AtmServiceMapping> builder)
        {
            builder.HasKey(m => new { m.AtmId, m.ServiceId });

            builder.HasOne(m => m.Atm)
                .WithMany(a => a.ServiceMappings)
                .HasForeignKey(m => m.AtmId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.ServiceType)
                .WithMany(s => s.AtmMappings)
                .HasForeignKey(m => m.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

