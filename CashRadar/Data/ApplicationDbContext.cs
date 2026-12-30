using CashRadar.Models;
using CashRadar.Models.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CashRadar.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Atm> Atms => Set<Atm>();
        public DbSet<AtmServiceType> AtmServiceTypes => Set<AtmServiceType>();
        public DbSet<AtmServiceMapping> AtmServiceMappings => Set<AtmServiceMapping>();
        public DbSet<CashDenomination> CashDenominations => Set<CashDenomination>();
        public DbSet<CashUpdate> CashUpdates => Set<CashUpdate>();
        public DbSet<CashUpdateDetail> CashUpdateDetails => Set<CashUpdateDetail>();
        public DbSet<IssueReport> IssueReports => Set<IssueReport>();
        public DbSet<IssueHistory> IssueHistories => Set<IssueHistory>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(u => u.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.IsActive)
                    .HasDefaultValue(true);

                entity.Property(u => u.CreatedAtUtc)
                    .IsRequired();
            });

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
