using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// 提单 PDF 模板渲染模型。
    /// </summary>
    public class BillOfLadingPdfTemplateDto
    {
        /// <summary>
        /// 获取或设置 Logo 的 DataUri 内容。
        /// </summary>
        public string LogoDataUri { get; set; }

        /// <summary>
        /// 获取或设置提单号。
        /// </summary>
        public string BillNo { get; set; }

        /// <summary>
        /// 获取或设置单证标题。
        /// </summary>
        public string DocumentTitle { get; set; } = "BILL OF LADING";

        /// <summary>
        /// 获取或设置发货人描述。
        /// </summary>
        public string ShipperDesc { get; set; }

        /// <summary>
        /// 获取或设置收货人描述。
        /// </summary>
        public string ConsigneeDesc { get; set; }

        /// <summary>
        /// 获取或设置通知方描述。
        /// </summary>
        public string NotifyPartyDesc { get; set; }

        /// <summary>
        /// 获取或设置交货代理描述。
        /// </summary>
        public string DeliveryAgentDesc { get; set; }

        /// <summary>
        /// 获取或设置收货地。
        /// </summary>
        public string PlaceOfReceipt { get; set; }

        /// <summary>
        /// 获取或设置船名航次。
        /// </summary>
        public string VesselVoyage { get; set; }

        /// <summary>
        /// 获取或设置装货港。
        /// </summary>
        public string PortOfLoading { get; set; }

        /// <summary>
        /// 获取或设置卸货港。
        /// </summary>
        public string PortOfDischarge { get; set; }

        /// <summary>
        /// 获取或设置交货地。
        /// </summary>
        public string PlaceOfDelivery { get; set; }

        /// <summary>
        /// 获取或设置预计开船时间。
        /// </summary>
        public string Etd { get; set; }

        /// <summary>
        /// 获取或设置预计到港时间。
        /// </summary>
        public string Eta { get; set; }

        /// <summary>
        /// 获取或设置运费支付地点。
        /// </summary>
        public string FreightPayableAt { get; set; }

        /// <summary>
        /// 获取或设置签发地和签发日期展示内容。
        /// </summary>
        public string PlaceOfIssueDate { get; set; }

        /// <summary>
        /// 获取或设置签发地。
        /// </summary>
        public string PlaceOfIssue { get; set; }

        /// <summary>
        /// 获取或设置正本份数。
        /// </summary>
        public string NoOfOriginalsDesc { get; set; }

        /// <summary>
        /// 获取或设置拼箱参考号。
        /// </summary>
        public string ConsolRefNo { get; set; }

        /// <summary>
        /// 获取或设置已装船日期。
        /// </summary>
        public string ShippedOnBoardDate { get; set; }

        /// <summary>
        /// 获取或设置箱信息行集合。
        /// </summary>
        public List<BillOfLadingPdfContainerRow> ContainerRows { get; set; } = new List<BillOfLadingPdfContainerRow>();

        /// <summary>
        /// 获取或设置唛头和货描行集合。
        /// </summary>
        public List<BillOfLadingPdfMarksAndNumbersRow> MarksAndNumbersRows { get; set; } = new List<BillOfLadingPdfMarksAndNumbersRow>();

        // /// <summary>
        // /// 获取或设置法律条款正文。
        // /// </summary>
        // public string law_body { get; set; } = @"The Contract evidenced by or contained in this Bill of Lading shall be governed
        //       by the law of Hong Kong and any dispute arising under this Bill of Lading shall be determined by the
        //       Courts of Hong Kong to the exclusion of the jurisdiction of the courts of any other country.";

        // /// <summary>
        // /// 获取或设置法律条款标题。
        // /// </summary>
        // public string law_title { get; set; } = @"LAW AND JURISDICTION CLAUSE";

        public string SayTotal { get; set; }
        public string FreightTerms { get; set; }
        public string TelexRelease { get; set; }

        public int PageCount { get; set; }

        public string PortOfOrigin { get; set; }
        public string PortOfDestination { get; set; }
        public string Gw { get; set; }
        public string Cbm { get; set; }
        public string PackageCount { get; set; }
        public string CountryCode { get; set; }
        public string BranchName { get; set; }
        public string PayAtDesc { get; set; }

        public string AsAgentOption { get; set; }
        public string AsAgentDetail { get; set; }
    }

    /// <summary>
    /// 提单模板中的集装箱信息行。
    /// </summary>
    public class BillOfLadingPdfContainerRow
    {
        /// <summary>
        /// 获取或设置箱号。
        /// </summary>
        public string ContainerNumber { get; set; }

        /// <summary>
        /// 获取或设置封号。
        /// </summary>
        public string SealNumber { get; set; }

        /// <summary>
        /// 获取或设置箱型。
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 获取或设置重量。
        /// </summary>
        public string Weight { get; set; }

        /// <summary>
        /// 获取或设置体积。
        /// </summary>
        public string Volume { get; set; }

        /// <summary>
        /// 获取或设置件数信息。
        /// </summary>
        public string Packages { get; set; }

        /// <summary>
        /// 获取或设置作业模式。
        /// </summary>
        public string Mode { get; set; }
    }

    /// <summary>
    /// 提单模板中的唛头和货描信息行。
    /// </summary>
    public class BillOfLadingPdfMarksAndNumbersRow
    {
        /// <summary>
        /// 获取或设置唛头和箱号信息。
        /// </summary>
        public string MarksAndNumbers { get; set; }

        /// <summary>
        /// 获取或设置货物描述。
        /// </summary>
        public string DescriptionOfGoods { get; set; }

        /// <summary>
        /// 获取或设置总毛重。
        /// </summary>
        public string TotalGrossWeight { get; set; }

        /// <summary>
        /// 获取或设置总体积。
        /// </summary>
        public string TotalMeasurement { get; set; }
    }
}
