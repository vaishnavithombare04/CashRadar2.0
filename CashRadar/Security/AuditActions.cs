namespace CashRadar.Security
{
    /// <summary>
    /// Shared audit action constants used across all CashRadar modules.
    /// </summary>
    public static class AuditActions
    {
        public const string CreateAtm = "CREATE_ATM";
        public const string UpdateAtm = "UPDATE_ATM";
        public const string AtmStatusChange = "ATM_STATUS_CHANGE";
        public const string ActivateAtm = "ACTIVATE_ATM";
        public const string DeactivateAtm = "DEACTIVATE_ATM";
        public const string UpdateCash = "UPDATE_CASH";
        public const string CreateIssueReport = "CREATE_ISSUE_REPORT";
        public const string UpdateIssueStatus = "UPDATE_ISSUE_STATUS";
        public const string UpdateUserRole = "UPDATE_USER_ROLE";
        public const string ActivateUser = "ACTIVATE_USER";
        public const string DeactivateUser = "DEACTIVATE_USER";
    }
}

