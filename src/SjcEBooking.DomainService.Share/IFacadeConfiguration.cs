namespace SjcEBooking.DomainService.Share
{
    public interface IFacadeConfiguration
    {
        string AppName { get; }
        string AppRootPath { get; }
        /// <summary>
        /// app running env name.
        /// </summary>
        string AppEnvName { get; }
        /// <summary>
        /// is local development
        /// </summary>
        bool IsDevelopment { get; }

        string SqlServerConnString { get; }
        string MySqlConnString { get; }

        string WebIndexPath { get; }
        string ProtCodeExcelPath { get; }
        string OCRUrl { get; }

        /// <summary>
        /// 网关根地址，例如 https://host:port（不要带结尾路径）。
        /// </summary>
        string BaiwangBaseUrl { get; }

        /// <summary>
        /// 开放平台颁发的 appKey。
        /// </summary>
        string BaiwangAppKey { get; }

        /// <summary>
        /// 开放平台颁发的 appSecret（用于 MD5 签名）。
        /// </summary>
        string BaiwangAppSecret { get; }
        string BaiwangSaltValue { get; }
        string BaiwangOrgAuthCode { get; }
        string BaiwangPassword { get; }
        string BaiwangUsername { get; }
        string BaiwangCallBackUrl { get; }

        string SmtpHost { get; }
        string SmtpPort { get; }
        string SmtpUserName { get; }
        string SmtpPassword { get; }

        string WarehouseOCRUrl { get; }
        string FreightImportEdiJsonUrl { get; }
        string WarehouseDIOCRUrl { get; set; }

    }
}
