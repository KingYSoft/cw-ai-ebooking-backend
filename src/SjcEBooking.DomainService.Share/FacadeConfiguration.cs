namespace SjcEBooking.DomainService.Share
{
    public class FacadeConfiguration : IFacadeConfiguration
    {
        public string AppName { get; set; }
        public string AppRootPath { get; set; }
        public string AppEnvName { get; set; }
        public bool IsDevelopment { get; set; }
        public string SqlServerConnString { get; set; }
        public string MySqlConnString { get; set; }

        public string WebIndexPath { get; set; }
        public string ProtCodeExcelPath { get; set; }

        public string OCRUrl { get; set; }

        public string BaiwangBaseUrl { get; set; }

        public string BaiwangAppKey { get; set; }

        public string BaiwangAppSecret { get; set; }
        public string BaiwangSaltValue { get; set; }
        public string BaiwangOrgAuthCode { get; set; }
        public string BaiwangPassword { get; set; }
        public string BaiwangUsername { get; set; }
        public string BaiwangCallBackUrl { get; set; }


        public string SmtpHost { get; set; }
        public string SmtpPort { get; set; }
        public string SmtpUserName { get; set; }
        public string SmtpPassword { get; set; }

        public string WarehouseOCRUrl { get; set; }
        public string FreightImportEdiJsonUrl { get; set; }
        public string WarehouseDIOCRUrl { get; set; }
    }
}
