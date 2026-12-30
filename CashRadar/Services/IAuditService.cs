namespace CashRadar.Services
{
    /// <summary>
    /// Shared audit logging contract. Stages an AuditLog entry in ApplicationDbContext so business writes and audit records commit atomically.
    /// </summary>
    public interface IAuditService
    {
        Task StageAsync(
            string action,
            string entityType,
            string? entityId,
            string details,
            string? actorUserId,
            CancellationToken cancellationToken = default);
    }
}

