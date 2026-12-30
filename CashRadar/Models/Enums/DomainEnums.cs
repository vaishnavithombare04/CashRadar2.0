namespace CashRadar.Models.Enums
{
    public enum OperationalStatus
    {
        Active,
        OutOfService,
        TemporarilyClosed
    }

    public enum CashTransactionType
    {
        CashDeposit,
        CashWithdrawal
    }

    /// <summary>
    /// Calculated at query/service time from latest CashUpdate.UpdateTimeUtc; never persisted as authoritative state.
    /// </summary>
    public enum FreshnessStatus
    {
        RecentlyUpdated,
        Outdated,
        NotAvailable
    }

    public enum IssueType
    {
        AtmOutOfService,
        CashUnavailable,
        CashNotDispensed,
        Other
    }

    public enum IssueStatus
    {
        Open,
        InProgress,
        Resolved
    }
}

