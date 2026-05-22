using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SjcEBooking.Application.Baiwang.Dto;

/// <summary>
/// 销项发票快速红冲（baiwang.s.outputinvoice.fastRed，SDK 3.4.714+）。字段与百望 PDF 一致。
/// </summary>
public class BaiwangOutputInvoiceFastRedInput
{
    /// <summary>开放平台 accessToken（仅用于 Query，不参与请求体 JSON）。</summary>
    //[JsonIgnore]
    public string AccessToken { get; set; }

    /// <summary>销方税号（必填）</summary>
    public string TaxNo { get; set; }

    /// <summary>开票单号-红票（必填）</summary>
    public string OrderNo { get; set; }

    /// <summary>开票终端/数电账号</summary>
    public string InvoiceTerminalCode { get; set; }

    /// <summary>原蓝票请求流水号（与 originalOrderNo 二选一必填）</summary>
    public string OriginalSerialNo { get; set; }

    /// <summary>原蓝票开票单号（与 originalSerialNo 二选一必填）</summary>
    public string OriginalOrderNo { get; set; }

    /// <summary>原蓝票发票代码（税控票时必填）</summary>
    public string OriginalInvoiceCode { get; set; }

    /// <summary>原蓝票发票号码（税控票时必填）</summary>
    public string OriginalInvoiceNo { get; set; }

    /// <summary>原蓝票数电号码（数电票时必填）</summary>
    public string OriginalDigitInvoiceNo { get; set; }

    /// <summary>红票发票种类编码（见 PDF）</summary>
    public string InvoiceTypeCode { get; set; }

    /// <summary>快捷冲红类型：0-仅红字信息表/确认单，1-快捷冲红并自动开红票</summary>
    public string FastIssueRedType { get; set; }

    /// <summary>冲红原因：1-销货退回，2-开票有误，3-服务中止，4-销售折让</summary>
    public string RedInvoiceLabel { get; set; }

    /// <summary>录入方身份：01-销方(默认)，02-购方</summary>
    public string EntryIdentity { get; set; }

    /// <summary>申请方说明（税控票可选）</summary>
    public string ApplyType { get; set; }

    public string PushEmail { get; set; }
    public string PushPhone { get; set; }
    public string DrawerId { get; set; }
    public string OrgId { get; set; }
    public string CallBackUrl { get; set; }

    /// <summary>部分冲红时的明细列表</summary>
    public List<BaiwangOutputInvoiceFastRedDetailInput> Details { get; set; }
}

public class BaiwangOutputInvoiceFastRedDetailInput
{
    public string OriginalInvoiceDetailNo { get; set; }
    public string GoodsName { get; set; }
    public string GoodsCode { get; set; }
    public string GoodsQuantity { get; set; }
    public string GoodsPrice { get; set; }
    public string GoodsTaxRate { get; set; }
    public string GoodsTotalPrice { get; set; }
    public string GoodsTotalTax { get; set; }
    public string GoodsSpecification { get; set; }
    public string GoodsUnit { get; set; }
    public string FreeTaxMark { get; set; }
    public string PreferentialMark { get; set; }
    public string VatSpecialManagement { get; set; }
}

/// <summary>百望 response 业务字段（成功示例）。</summary>
public class BaiwangOutputInvoiceFastRedOutput
{
    public string SerialNo { get; set; }
    public string OrderNo { get; set; }
    public string RedInfoSerialNo { get; set; }
    public string RedConfirmSerialNo { get; set; }
}

internal sealed class BaiwangOutputInvoiceFastRedResponsePayload
{
    [JsonPropertyName("serialNo")]
    public string SerialNo { get; set; }

    [JsonPropertyName("orderNo")]
    public string OrderNo { get; set; }

    [JsonPropertyName("redInfoSerialNo")]
    public string RedInfoSerialNo { get; set; }

    [JsonPropertyName("redConfirmSerialNo")]
    public string RedConfirmSerialNo { get; set; }
}
