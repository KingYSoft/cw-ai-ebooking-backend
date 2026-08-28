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
        public static string ORG_HEADER_PK = "https://www.sjc.com/identity/claims/org-header-pk";
    }
}
