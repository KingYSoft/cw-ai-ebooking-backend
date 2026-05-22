using System.Text.Json.Serialization;

namespace SjcEBooking.Application.Baiwang.Dto;

/// <summary>
/// 数电账号统一登录（baiwang.s.einvoicebasic.unifiedLogin，SDK 3.4.714+）。
/// </summary>
public class BaiwangUnifiedLoginInput
{
    /// <summary>销方税号</summary>
    public string TaxNo { get; set; }

    /// <summary>数电账号（电子税局实名手机号）</summary>
    public string DigitAccount { get; set; }

    /// <summary>操作类型：1-登录/生成登录二维码，2-获取登录二维码生成结果</summary>
    public string OperatorType { get; set; }

    /// <summary>
    /// 登录方式（可选）：0-账号密码，1-短信验证码，2-税务APP扫码，3-个税APP扫码，5-外层税务APP扫码，6-外层个税APP扫码
    /// </summary>
    public string LoginType { get; set; }

    /// <summary>是否只获取二维码/短信验证码：0-否（默认），1-是</summary>
    public string OnlyGetCode { get; set; }

    /// <summary>开放平台 accessToken</summary>
    public string AccessToken { get; set; }
}

public class BaiwangUnifiedLoginOutput
{
    public string DigitAccount { get; set; }
    public string LoginType { get; set; }
    public string BatchNo { get; set; }
    public string Status { get; set; }
    public string StatusMessage { get; set; }
    public string QrCode { get; set; }
    public string QrCodeId { get; set; }
    public string EndTime { get; set; }
}

internal sealed class BaiwangUnifiedLoginRequestBody
{
    [JsonPropertyName("taxNo")]
    public string TaxNo { get; set; }

    [JsonPropertyName("digitAccount")]
    public string DigitAccount { get; set; }

    [JsonPropertyName("operatorType")]
    public string OperatorType { get; set; }

    [JsonPropertyName("loginType")]
    public string LoginType { get; set; }

    [JsonPropertyName("onlyGetCode")]
    public string OnlyGetCode { get; set; }
}

internal sealed class BaiwangUnifiedLoginEnvelope
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("method")]
    public string Method { get; set; }

    [JsonPropertyName("requestId")]
    public string RequestId { get; set; }

    [JsonPropertyName("response")]
    public BaiwangUnifiedLoginResponsePayload Response { get; set; }

    [JsonPropertyName("errorResponse")]
    public BaiwangErrorResponsePayload ErrorResponse { get; set; }
}

internal sealed class BaiwangUnifiedLoginResponsePayload
{
    [JsonPropertyName("digitAccount")]
    public string DigitAccount { get; set; }

    [JsonPropertyName("loginType")]
    public string LoginType { get; set; }

    [JsonPropertyName("batchNo")]
    public string BatchNo { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("statusMessage")]
    public string StatusMessage { get; set; }

    [JsonPropertyName("qrCode")]
    public string QrCode { get; set; }

    [JsonPropertyName("qrCodeId")]
    public string QrCodeId { get; set; }

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; }
}
