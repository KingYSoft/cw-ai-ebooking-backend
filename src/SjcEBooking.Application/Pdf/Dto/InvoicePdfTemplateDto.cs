using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Invoice PDF 模板渲染模型。
    /// </summary>
    public class InvoicePdfTemplateDto
    {
        public string LogoBase64 { get; set; }
        /// <summary>
        /// 获取或设置发票标题。
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 获取或设置水印文字。
        /// </summary>
        public string Watermark { get; set; }

        /// <summary>
        /// 获取或设置公司名称。
        /// </summary>
        public string CompanyName { get; set; }
        public string CompanyAddress1 { get; set; }
        public string CompanyAddress2 { get; set; }
        public string CompanyPhone { get; set; }
        
        /// <summary>
        /// 获取或设置 Logo 的 DataUri 内容。
        /// </summary>
        public string LogoDataUri { get; set; }

        /// <summary>
        /// 获取或设置开票方地址信息。
        /// </summary>
        public string BillingPartyAddress { get; set; }
        public string BillingPartyCompanyName { get; set; }


        /// <summary>
        /// 获取或设置发票号。
        /// </summary>
        public string InvoiceNo { get; set; }

        /// <summary>
        /// 获取或设置发票日期。
        /// </summary>
        public string InvoiceDate { get; set; }

        /// <summary>
        /// 获取或设置发货人名称。
        /// </summary>
        public string ShipperName { get; set; }

        /// <summary>
        /// 获取或设置收货人名称。
        /// </summary>
        public string ConsigneeName { get; set; }

        /// <summary>
        /// 获取或设置业务单号。
        /// </summary>
        public string ShipmentNo { get; set; }

        /// <summary>
        /// 获取或设置条款信息。
        /// </summary>
        public string Terms { get; set; }

        /// <summary>
        /// 获取或设置船名航次。
        /// </summary>
        public string VesselVoyage { get; set; }

        /// <summary>
        /// 获取或设置箱量。
        /// </summary>
        public string ContainerCount { get; set; }

        /// <summary>
        /// 获取或设置主提单号。
        /// </summary>
        public string MblNo { get; set; }

        /// <summary>
        /// 获取或设置分提单号。
        /// </summary>
        public string HblNo { get; set; }

        /// <summary>
        /// 获取或设置箱封号信息。
        /// </summary>
        public string ContainerSealNos { get; set; }

        /// <summary>
        /// 获取或设置毛重。
        /// </summary>
        public string GrossWeight { get; set; }

        /// <summary>
        /// 获取或设置体积。
        /// </summary>
        public string Cbm { get; set; }

        /// <summary>
        /// 获取或设置预计开船时间。
        /// </summary>
        public string Etd { get; set; }

        /// <summary>
        /// 获取或设置预计到港时间。
        /// </summary>
        public string Eta { get; set; }

        /// <summary>
        /// 获取或设置起运地。
        /// </summary>
        public string Origin { get; set; }

        /// <summary>
        /// 获取或设置目的地。
        /// </summary>
        public string Destination { get; set; }

        /// <summary>
        /// 获取或设置到期日。
        /// </summary>
        public string DueDate { get; set; }

        /// <summary>
        /// 获取或设置签发日期。
        /// </summary>
        public string IssuedDate { get; set; }

        /// <summary>
        /// 获取或设置签发人。
        /// </summary>
        public string IssuedBy { get; set; }

        /// <summary>
        /// 获取或设置费用明细行集合。
        /// </summary>
        public List<InvoiceChargeLineDto> ChargeLines { get; set; } = new List<InvoiceChargeLineDto>();

        /// <summary>
        /// 获取或设置币种。
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// 获取或设置账单对象编码。
        /// </summary>
        public string BillingPartyCode { get; set; }

        /// <summary>
        /// 获取或设置运输方式。
        /// </summary>
        public string TransportMode { get; set; }

        /// <summary>
        /// 获取或设置汇率。
        /// </summary>
        public string ExchangeRate { get; set; }

        /// <summary>
        /// 获取或设置本位币币种。
        /// </summary>
        public string HomeCurrency { get; set; }

        /// <summary>
        /// 获取或设置本位币金额。
        /// </summary>
        public string HomeAmount { get; set; }

        /// <summary>
        /// 获取或设置小计金额。
        /// </summary>
        public string SubTotal { get; set; }

        /// <summary>
        /// 获取或设置税额。
        /// </summary>
        public string Vat { get; set; }

        /// <summary>
        /// 获取或设置合计金额。
        /// </summary>
        public string Total { get; set; }

        /// <summary>
        /// 获取或设置是否为草稿。
        /// </summary>
        public bool IsDraft { get; set; }

        /// <summary>
        /// 获取或设置银行收款人。
        /// </summary>
        public string BankBeneficiary { get; set; }

        /// <summary>
        /// 获取或设置银行名称。
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 获取或设置银行 Swift Code。
        /// </summary>
        public string BankSwift { get; set; }

        /// <summary>
        /// 获取或设置银行账号。
        /// </summary>
        public string BankAccountNumber { get; set; }

        /// <summary>
        /// 获取或设置银行地址。
        /// </summary>
        public string BankAddress { get; set; }

        /// <summary>
        /// 获取或设置公司地址。
        /// </summary>
        public string CompanyAddress { get; set; }

        public string ConsolNo { get; set; }

        /// <summary>
        /// 获取或设置 PO Number。
        /// </summary>
        public string PoNumber { get; set; }

    }

    /// <summary>
    /// Invoice PDF 中的费用明细行模型。
    /// </summary>
    public class InvoiceChargeLineDto
    {
        /// <summary>
        /// 获取或设置费用代码。
        /// </summary>
        public string ChargeCode { get; set; }

        /// <summary>
        /// 获取或设置费用描述。
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 获取或设置费用行类型。
        /// </summary>
        public string LineType { get; set; }

        /// <summary>
        /// 获取或设置业务单号。
        /// </summary>
        public string JobNo { get; set; }

        /// <summary>
        /// 获取或设置单价。
        /// </summary>
        public string UnitPrice { get; set; }

        /// <summary>
        /// 获取或设置数量。
        /// </summary>
        public string Qty { get; set; }

        /// <summary>
        /// 获取或设置计量单位。
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 获取或设置金额。
        /// </summary>
        public string Amount { get; set; }
        public string TtlTsCurrency { get; set; }
        public string TtlUnitPrice { get; set; }
        public string TtlTsAmount { get; set; }
        public string ChargeCurrency { get; set; }
        public string InvoiceExchangeRate { get; set; }
        public string InvoiceCurrency { get; set; }
        public string InvoiceAmount { get; set; }

    }
}
