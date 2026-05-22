using SjcEBooking.DomainService.Share.Po;
using StackExchange.Profiling.Data;
using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Ocean Manifest PDF 模板渲染模型。
    /// </summary>
    public class OceanManifestPdfTemplateDto
    {
        public int TotalPages { get; set; } = 1;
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

        /// <summary>公司传真。</summary>
        public string CompanyFax { get; set; }

        // === 并装单头信息 ===

        /// <summary>并装单号（Consol Number）。</summary>
        public string ConsolNumber { get; set; }

        /// <summary>海运提单号（Ocean Bill of Lading）。</summary>
        public string OceanBillOfLading { get; set; }

        /// <summary>生成日期时间（DD-Mmm-YY HH:MM 格式）。</summary>
        public string GeneratedDateTime { get; set; }

        /// <summary>打印人员名称。</summary>
        public string PrintedBy { get; set; }

        // === 代理方信息 ===

        /// <summary>出口代理信息（多行）。</summary>
        public string ExportAgentInfo { get; set; }

        /// <summary>进口代理信息（多行）。</summary>
        public string ImportAgentInfo { get; set; }
        public OceanManifestAgentDto ImportAgent { get; set; }
        public OceanManifestAgentDto ExportAgent { get; set; }
        /// <summary>出发CFS信息（多行）。</summary>
        public string DepartureCfsInfo { get; set; }

        // === 统计汇总 ===

        /// <summary>总重量（KG）。</summary>
        public string TotalWeight { get; set; }

        /// <summary>总体积（M3）。</summary>
        public string TotalVolume { get; set; }

        /// <summary>可计费重量（M3）。</summary>
        public string ChargeableWeight { get; set; }

        /// <summary>船公司代码。</summary>
        public string Carrier { get; set; }

        /// <summary>海关报关号。</summary>
        public string CustomsEntryNumber { get; set; }

        /// <summary>总件数（包括单位，如 "302 PKG"）。</summary>
        public string TotalPackages { get; set; }

        /// <summary>主单代码（CCX/CCI/XXX 等）。</summary>
        public string MasterFreight { get; set; }

        // === 路由信息 ===

        /// <summary>装货港名称及代码。</summary>
        public string OriginPort { get; set; }

        /// <summary>装货港预计出发日期（DD-Mmm-YY 格式）。</summary>
        public string OriginEtd { get; set; }

        /// <summary>卸货港名称及代码。</summary>
        public string DestinationPort { get; set; }

        /// <summary>卸货港预计到达日期（DD-Mmm-YY 格式）。</summary>
        public string DestinationEta { get; set; }

        /// <summary>船公司订舱参考号。</summary>
        public string CarrierBookingReference { get; set; }

        /// <summary>代理方参考号。</summary>
        public string AgentsReference { get; set; }

        /// <summary>最后外国港口。</summary>
        public string LastForeignPort { get; set; }

        // === 路由信息表 ===

        /// <summary>路由信息行集合。</summary>
        public List<OceanManifestRoutingRow> RoutingRows { get; set; } = new List<OceanManifestRoutingRow>();

        // === 箱体信息表 ===

        /// <summary>箱体信息行集合。</summary>
        public List<OceanManifestContainerRow> ContainerRows { get; set; } = new List<OceanManifestContainerRow>();

        // === 分运单（Shipment）明细表 ===

        /// <summary>分运单明细行集合。</summary>
        public List<OceanManifestShipmentRow> ShipmentRows { get; set; } = new List<OceanManifestShipmentRow>();
    }

    /// <summary>
    /// 路由信息行（Routing Information Table）。
    /// </summary>
    public class OceanManifestRoutingRow
    {
        /// <summary>运输模式（SEA, AIR, TRUCK）。</summary>
        public string Mode { get; set; }

        /// <summary>船舶/航班信息（VESSEL / VOYAGE / IMO 格式）。</summary>
        public string VesselVoyageImo { get; set; }

        /// <summary>承运人。</summary>
        public string Carrier { get; set; }

        /// <summary>装货港代码。</summary>
        public string LoadPort { get; set; }

        /// <summary>卸货港代码。</summary>
        public string DischargePort { get; set; }

        /// <summary>预计出发日期（DD-Mmm-YY）。</summary>
        public string Etd { get; set; }

        /// <summary>预计到达日期（DD-Mmm-YY）。</summary>
        public string Eta { get; set; }
    }

    /// <summary>
    /// 箱体信息行（Container Information Table）。
    /// </summary>
    public class OceanManifestContainerRow
    {
        /// <summary>箱号。</summary>
        public string ContainerNumber { get; set; }

        /// <summary>铅封号。</summary>
        public string SealNumber { get; set; }

        /// <summary>箱型（如 40HC GRP）。</summary>
        public string ContainerType { get; set; }

        /// <summary>箱体自重（KG）。</summary>
        public string TareWeight { get; set; }

        /// <summary>净重（KG）。</summary>
        public string NetWeight { get; set; }

        /// <summary>毛重（KG）。</summary>
        public string GrossWeight { get; set; }

        /// <summary>体积（M3）。</summary>
        public string Volume { get; set; }

        /// <summary>件数（PKG）。</summary>
        public string Packages { get; set; }
    }

    /// <summary>
    /// 分运单明细行（Shipment Details Table）。
    /// </summary>
    public class OceanManifestShipmentRow
    {
        public bool PageBreakBefore { get; set; }
        public int PageNumber { get; set; } = 1;

        /// <summary>分运单号（HAWB / HBL）。</summary>
        public string HouseAirWaybillNo { get; set; }

        /// <summary>工作单参考号。</summary>
        public string JobReference { get; set; }

        /// <summary>重量/体积/件数（格式化字符串，如 "236.400 KG / 1.331 M3 / 1 PLT"）。</summary>
        public string WeightVolumePackage { get; set; }

        /// <summary>贸易术语（FOB, CIF, DDP 等）。</summary>
        public string Incoterms { get; set; }

        /// <summary>装货原点（港口代码）。</summary>
        public string BoardOrigin { get; set; }

        /// <summary>目的地（港口代码）。</summary>
        public string Destination { get; set; }

        /// <summary>发货人详情（公司名称、地址、电话、传真）。</summary>
        public string ShipperInfo { get; set; }

        /// <summary>收货人详情（公司名称、地址、电话、传真）。</summary>
        public string ConsigneeInfo { get; set; }

        /// <summary>服务等级（STD, EXP 等）。</summary>
        public string ServiceLevel { get; set; }

        /// <summary>主单号。</summary>
        public string MasterBillNo { get; set; }

        /// <summary>货物性质（Type）。</summary>
        public string GoodsType { get; set; }

        /// <summary>货物描述。</summary>
        public string GoodsDescription { get; set; }

        /// <summary>发货人参考号。</summary>
        public string ShipperReference { get; set; }

        /// <summary>唛头和编号。</summary>
        public string MarksAndNumbers { get; set; }

        /// <summary>放行方式（Original Bill Required at Destination, Freight Collect 等）。</summary>
        public string ReleaseInstructions { get; set; }
    }

    public class OceanManifestAgentDto
    {
        public string Contact { get; set; }
        public string CompanyName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string State { get; set; }
        public string CountryCode { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string PortCode { get; set; }
    }
}
