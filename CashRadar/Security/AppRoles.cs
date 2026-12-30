namespace CashRadar.Security
{
    /// <summary>
    /// Canonical ASP.NET Core Identity role names for CashRadar 2.0.
    /// </summary>
    public static class AppRoles
    {
        public const string Customer = "Customer";
        public const string OpsAdmin = "OpsAdmin";
        public const string SysAdmin = "SysAdmin";

        public static readonly string[] All = [Customer, OpsAdmin, SysAdmin];
    }
}

