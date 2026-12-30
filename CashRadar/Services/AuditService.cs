using CashRadar.Data;
using CashRadar.Models.Domain;

namespace CashRadar.Services
{
    /// <summary>
    /// Stages AuditLog entries onto ApplicationDbContext without committing separately, allowing atomic transaction commits with the caller.
    /// </summary>
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _dbContext;

        public AuditService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task StageAsync(
            string action,
            string entityType,
            string? entityId,
            string details,
            string? actorUserId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(action);
            ArgumentException.ThrowIfNullOrWhiteSpace(entityType);

            var normalizedAction = Truncate(action.Trim(), 80);
            var normalizedEntityType = Truncate(entityType.Trim(), 50);
            var normalizedEntityId = string.IsNullOrWhiteSpace(entityId) ? null : Truncate(entityId.Trim(), 64);
            var normalizedDetails = string.IsNullOrWhiteSpace(details) ? "-" : Truncate(details.Trim(), 1000);
            var normalizedActorId = string.IsNullOrWhiteSpace(actorUserId) ? null : actorUserId.Trim();

            var log = new AuditLog
            {
                ActorUserId = normalizedActorId,
                Action = normalizedAction,
                EntityType = normalizedEntityType,
                EntityId = normalizedEntityId,
                Details = normalizedDetails,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.AuditLogs.Add(log);
            return Task.CompletedTask;
        }

        private static string Truncate(string value, int maxLength)
        {
            return value.Length <= maxLength ? value : value[..maxLength];
        }
    }
}

