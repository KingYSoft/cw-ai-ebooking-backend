using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Air Cargo Manifest PDF 模板渲染模型。
    /// </summary>
    public class AirManifestPdfTemplateDto
    {
        // === Header 区域 — 公司信息 ===

        /// <summary>Logo DataUri (base64)。</summary>
        public string LogoDataUri { get; set; }

        /// <summary>公司名称。</summary>
        public string CompanyName { get; set; }

        /// <summary>公司地址（多行，已格式化）。</summary>
        public string CompanyAddress { get; set; }
        public string CompanyAddress1 { get; set; }
        public string CompanyAddress2 { get; set; }

        /// <summary>公司电话。</summary>
        public string CompanyTel { get; set; }

        /// <summary>公司联系邮箱。</summary>
        public string CompanyEmail { get; set; }

        // === Waybill 信息区 ===

        /// <summary>Master Air Waybill No.（格式化后，如 "160 -0945 2601"）。</summary>
        public string MasterAirWaybillNo { get; set; }

        /// <summary>目的地机场名称及 IATA 代码（如 "TECHO INTL AIRPORT (KTI)"）。</summary>
        public string DestinationAirport { get; set; }

        // === 航班与收发货信息区 ===

        /// <summary>航班号（如 "CX-607"）。</summary>
        public string FlightNo { get; set; }

        /// <summary>航班日期（格式化后，如 "11-Apr-2026"）。</summary>
        public string FlightDate { get; set; }

        /// <summary>Member 公司名称。</summary>
        public string MemberName { get; set; }

        /// <summary>Member 公司地址（多行）。</summary>
        public string MemberAddress { get; set; }

        /// <summary>Member 电话。</summary>
        public string MemberTel { get; set; }

        /// <summary>Member 传真。</summary>
        public string MemberFax { get; set; }

        /// <summary>Consigned To 公司名称。</summary>
        public string ConsignedToName { get; set; }

        /// <summary>Consigned To 地址（多行）。</summary>
        public string ConsignedToAddress { get; set; }

        /// <summary>Consigned To 电话。</summary>
        public string ConsignedToTel { get; set; }

        /// <summary>Consigned To 传真。</summary>
        public string ConsignedToFax { get; set; }

        /// <summary>Consigned To VAT 税号。</summary>
        public string ConsignedToVat { get; set; }

        // === 货物明细主表 ===

        /// <summary>HAWB 行集合。</summary>
        public List<AirManifestHawbRow> HawbRows { get; set; } = new List<AirManifestHawbRow>();

        // === 汇总区 ===

        /// <summary>合计件数。</summary>
        public string TotalPackages { get; set; }

        /// <summary>合计重量（kgs）。</summary>
        public string TotalWeight { get; set; }
    }

    /// <summary>
    /// Air Manifest HAWB 行项。
    /// </summary>
    public class AirManifestHawbRow
    {
        /// <summary>HAWB 号码。</summary>
        public string HawbNo { get; set; }

        /// <summary>件数。</summary>
        public string Packages { get; set; }

        /// <summary>重量（kg）。</summary>
        public string Weight { get; set; }

        /// <summary>品名/货物描述。</summary>
        public string Commodity { get; set; }

        /// <summary>木质包装声明文本（为空则不显示）。</summary>
        public string WoodPackingDeclaration { get; set; }

        /// <summary>发货人名称及地址（多行）。</summary>
        public string ShipperNameAddress { get; set; }

        /// <summary>收货人名称及地址（多行，含 TEL/EMAIL）。</summary>
        public string ConsigneeNameAddress { get; set; }
    }
}
