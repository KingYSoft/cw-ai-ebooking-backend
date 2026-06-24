namespace SjcEBooking.DomainService.Share
{
    public class SjcEBookingConsts
    {
        public const string LocalizationSourceName = "SjcEBooking";

        public const string ConnectionStringName = "Default";
        // public const string SqlServerConnectionStringName = "SqlServer";
        public const string MySqlConnectionStringName = "MySql";

        public const bool MultiTenancyEnabled = true;

        public const string DebounceCacheName = "Debounce";
        public const int TenantId = 2;


    }

    public static class SjcEBookingClaimTypes
    {
        public static string CompanyPK = "https://www.sjc.com/identity/claims/companyPK";
        public static string BranchPK = "https://www.sjc.com/identity/claims/branchPK";
        public static string DeptPK = "https://www.sjc.com/identity/claims/deptPK";
    }
}
