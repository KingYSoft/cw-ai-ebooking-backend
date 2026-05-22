using System.Text.Json;

namespace SjcEBooking.Application.Baiwang.Dto;

/// <summary>
/// 百望开票相关账单头列表行（列表查询不按 tth_tax_invoice_number 过滤；前端仍可用 taxInvoiceNo 展示）。
/// </summary>
public class PendingTaxInvoiceForBaiwangRow
{
    public long RecordId { get; set; }

    /// <summary>业务/作业单号（tth_job_number），与 Job Invoice No.（tth_number）区分。</summary>
    public string JobNumber { get; set; }

    public string JobInvoiceNo { get; set; }
    public string TaxInvoiceNo { get; set; }
    public string CancelVoid { get; set; }
    public string BillingParty { get; set; }
    public string InvoiceDate { get; set; }
    public string FullyPaidDate { get; set; }
    public string Currency { get; set; }
    public decimal? InvoiceAmt { get; set; }
    public decimal? OutstandingAmt { get; set; }
    public string Type { get; set; }
    public string Status { get; set; }
    public string Description { get; set; }
}

/// <summary>
/// 根据已过账账单头生成百望 <c>baiwang.s.outputinvoice.invoice</c> 请求体根 JSON（可与 BaiwangOutputInvoiceInvoiceInput.invoice 组合调用开票接口）。
/// </summary>
public class BuildBaiwangInvoiceJsonInput
{
    /// <summary>账单头 tth_transaction_header.Id（前端勾选行的 RecordId）。</summary>
    public long RecordId { get; set; }

    /// <summary>销方税号（百望必填；未传则无法生成合法报文）。</summary>
    public string SellerTaxNo { get; set; }

    /// <summary>开票终端/数电账号（建议填写）。</summary>
    public string InvoiceTerminalCode { get; set; }

    /// <summary>开票类型：1-蓝票，2-红票（默认 1）。</summary>
    public string InvoiceType { get; set; } = "1";

    /// <summary>发票种类编码（默认 02 数电普票，请按实际业务修改）。</summary>
    public string InvoiceTypeCode { get; set; } = "02";

    /// <summary>单价含税标志：0-不含税，1-含税（默认 0）。</summary>
    public string PriceTaxMark { get; set; } = "0";

    /// <summary>合并到发票根对象（覆盖同名字段；如 buyerTaxNo、invoiceDetailList 等）。</summary>
    public JsonElement? Overrides { get; set; }
}

/// <summary>百望开票接口业务根 JSON。</summary>
public class BuildBaiwangInvoiceJsonOutput
{
    public JsonElement Invoice { get; set; }
}
