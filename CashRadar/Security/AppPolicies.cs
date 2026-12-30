namespace CashRadar.Security
{
    /// <summary>
    /// Authorization policy names used across CashRadar controllers and views.
    /// </summary>
    public static class AppPolicies
    {
        public const string CustomerOnly = "CustomerOnly";
        public const string OpsAdminOrSysAdmin = "OpsAdminOrSysAdmin";
        public const string SysAdminOnly = "SysAdminOnly";
    }
}

