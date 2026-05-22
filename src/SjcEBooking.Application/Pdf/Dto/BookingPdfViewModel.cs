using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Booking PDF 页面渲染模型。
    /// </summary>
    public class BookingPdfViewModel
    {
        /// <summary>
        /// 获取或设置模板版本展示值。
        /// </summary>
        public string TemplateVersion { get; set; }

        /// <summary>
        /// 获取或设置生成时间展示值。
        /// </summary>
        public string GeneratedAt { get; set; }

        /// <summary>
        /// 获取或设置 Logo 的 DataUri 内容。
        /// </summary>
        public string LogoDataUri { get; set; }

        /// <summary>
        /// 获取或设置公司名称。
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 获取或设置公司地址。
        /// </summary>
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 获取或设置公司联系方式。
        /// </summary>
        public string CompanyContact { get; set; }

        /// <summary>
        /// 获取或设置分公司名称。
        /// </summary>
        public string BranchName { get; set; }

        /// <summary>
        /// 获取或设置分公司地址。
        /// </summary>
        public string BranchAddress { get; set; }

        /// <summary>
        /// 获取或设置分公司联系方式。
        /// </summary>
        public string BranchContact { get; set; }

        /// <summary>
        /// 获取或设置订舱号。
        /// </summary>
        public string BookingNo { get; set; }

        /// <summary>
        /// 获取或设置订舱业务主键。
        /// </summary>
        public string BookingPk { get; set; }

        /// <summary>
        /// 获取或设置运输方式。
        /// </summary>
        public string TransportMode { get; set; }

        /// <summary>
        /// 获取或设置包装方式。
        /// </summary>
        public string PackingMode { get; set; }

        /// <summary>
        /// 获取或设置起运地。
        /// </summary>
        public string Origin { get; set; }

        /// <summary>
        /// 获取或设置目的地。
        /// </summary>
        public string Destination { get; set; }

        /// <summary>
        /// 获取或设置预计开船时间。
        /// </summary>
        public string Etd { get; set; }

        /// <summary>
        /// 获取或设置货好时间。
        /// </summary>
        public string CargoReady { get; set; }

        /// <summary>
        /// 获取或设置品名。
        /// </summary>
        public string Commodity { get; set; }

        /// <summary>
        /// 获取或设置货物描述。
        /// </summary>
        public string GoodsDescription { get; set; }

        /// <summary>
        /// 获取或设置唛头唛号。
        /// </summary>
        public string MarksNos { get; set; }

        /// <summary>
        /// 获取或设置服务等级。
        /// </summary>
        public string ServiceLevel { get; set; }

        /// <summary>
        /// 获取或设置运费条款。
        /// </summary>
        public string FreightTerms { get; set; }

        /// <summary>
        /// 获取或设置放单方式。
        /// </summary>
        public string ReleaseType { get; set; }

        /// <summary>
        /// 获取或设置总件数。
        /// </summary>
        public string TotalPackages { get; set; }

        /// <summary>
        /// 获取或设置总毛重。
        /// </summary>
        public string GrossWeight { get; set; }

        /// <summary>
        /// 获取或设置总体积。
        /// </summary>
        public string Volume { get; set; }

        /// <summary>
        /// 获取或设置发货人信息。
        /// </summary>
        public BookingPdfAddressViewModel Shipper { get; set; } = new BookingPdfAddressViewModel();

        /// <summary>
        /// 获取或设置收货人信息。
        /// </summary>
        public BookingPdfAddressViewModel Consignee { get; set; } = new BookingPdfAddressViewModel();

        /// <summary>
        /// 获取或设置通知方信息。
        /// </summary>
        public BookingPdfAddressViewModel NotifyParty { get; set; } = new BookingPdfAddressViewModel();

        /// <summary>
        /// 获取或设置整箱信息集合。
        /// </summary>
        public List<BookingPdfContainerViewModel> Containers { get; set; } = new List<BookingPdfContainerViewModel>();

        /// <summary>
        /// 获取或设置散货信息集合。
        /// </summary>
        public List<BookingPdfLooseItemViewModel> LooseItems { get; set; } = new List<BookingPdfLooseItemViewModel>();
    }

    /// <summary>
    /// Booking PDF 中的地址块模型。
    /// </summary>
    public class BookingPdfAddressViewModel
    {
        /// <summary>
        /// 获取或设置名称。
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置联系人信息。
        /// </summary>
        public string Contact { get; set; }

        /// <summary>
        /// 获取或设置地址多行文本。
        /// </summary>
        public string AddressLines { get; set; }

        /// <summary>
        /// 获取或设置邮箱。
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 获取或设置电话。
        /// </summary>
        public string Phone { get; set; }
    }

    /// <summary>
    /// Booking PDF 中的整箱明细模型。
    /// </summary>
    public class BookingPdfContainerViewModel
    {
        /// <summary>
        /// 获取或设置箱型。
        /// </summary>
        public string ContainerType { get; set; }

        /// <summary>
        /// 获取或设置箱量。
        /// </summary>
        public string Count { get; set; }

        /// <summary>
        /// 获取或设置品名。
        /// </summary>
        public string Commodity { get; set; }

        /// <summary>
        /// 获取或设置毛重。
        /// </summary>
        public string GrossWeight { get; set; }

        /// <summary>
        /// 获取或设置体积。
        /// </summary>
        public string Volume { get; set; }

        /// <summary>
        /// 获取或设置件数。
        /// </summary>
        public string Packages { get; set; }

        /// <summary>
        /// 获取或设置包装类型。
        /// </summary>
        public string PackageType { get; set; }

        /// <summary>
        /// 获取或设置货物描述。
        /// </summary>
        public string Description { get; set; }
    }

    /// <summary>
    /// Booking PDF 中的散货明细模型。
    /// </summary>
    public class BookingPdfLooseItemViewModel
    {
        /// <summary>
        /// 获取或设置品名。
        /// </summary>
        public string Commodity { get; set; }

        /// <summary>
        /// 获取或设置毛重。
        /// </summary>
        public string GrossWeight { get; set; }

        /// <summary>
        /// 获取或设置体积。
        /// </summary>
        public string Volume { get; set; }

        /// <summary>
        /// 获取或设置件数。
        /// </summary>
        public string Packages { get; set; }

        /// <summary>
        /// 获取或设置包装类型。
        /// </summary>
        public string PackageType { get; set; }

        /// <summary>
        /// 获取或设置货物描述。
        /// </summary>
        public string Description { get; set; }
    }
}
