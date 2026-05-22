using System.Text.Json;
using System.Text.Json.Serialization;

namespace SjcEBooking.Application.Baiwang.Dto;

/// <summary>
/// 销项发票开具（baiwang.s.outputinvoice.invoice，SDK 3.4.754+）。<see cref="Invoice"/> 须与百望 PDF 第二节 JSON 根结构一致。
/// </summary>
public class BaiwangOutputInvoiceInvoiceInput
{
    /// <summary>开放平台 accessToken（仅 Query，不参与发票 JSON）。</summary>
    public string AccessToken { get; set; }

    /// <summary>发票开具业务报文根对象（与 PDF 请求示例中除公共参数外的 JSON 一致）。</summary>
    public JsonElement Invoice { get; set; }
}

/// <summary>成功时 response 中的申请流水号（PDF 第四节）。</summary>
public class BaiwangOutputInvoiceInvoiceOutput
{
    public string SerialNo { get; set; }
}

internal sealed class BaiwangOutputInvoiceInvoiceResponsePayload
{
    [JsonPropertyName("serialNo")]
    public string SerialNo { get; set; }
}
