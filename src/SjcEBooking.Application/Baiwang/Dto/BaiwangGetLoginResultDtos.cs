using System.Text.Json.Serialization;

namespace SjcEBooking.Application.Baiwang.Dto;

public class BaiwangGetLoginResultInput
{
    /// <summary>税号（20）</summary>
    public string TaxNo { get; set; }

    /// <summary>数电账号（电子税局实名手机号，11）</summary>
    public string DigitAccount { get; set; }

    /// <summary>调用前授权检查用的 token（SDK 中通过登录接口获取的 accessToken）。</summary>
    public string AccessToken { get; set; }
}

public class BaiwangGetLoginResultOutput
{
    /// <summary>数电账号</summary>
    public string DigitAccount { get; set; }

    /// <summary>登录状态：0-未登录，1-已登录，2-登录中</summary>
    public string LoginStatus { get; set; }

    /// <summary>登录方式：0-账号密码，1-短信验证码，2-税务APP扫码，3-个税APP扫码</summary>
    public string LoginType { get; set; }
}

internal sealed class BaiwangGetLoginResultRequestBody
{
    [JsonPropertyName("taxNo")]
    public string TaxNo { get; set; }

    [JsonPropertyName("digitAccount")]
    public string DigitAccount { get; set; }
}

internal sealed class BaiwangGetLoginResultEnvelope
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("method")]
    public string Method { get; set; }

    [JsonPropertyName("requestId")]
    public string RequestId { get; set; }

    [JsonPropertyName("response")]
    public BaiwangGetLoginResultResponsePayload Response { get; set; }

    [JsonPropertyName("errorResponse")]
    public BaiwangErrorResponsePayload ErrorResponse { get; set; }
}

internal sealed class BaiwangGetLoginResultResponsePayload
{
    [JsonPropertyName("digitAccount")]
    public string DigitAccount { get; set; }

    [JsonPropertyName("loginStatus")]
    public string LoginStatus { get; set; }

    [JsonPropertyName("loginType")]
    public string LoginType { get; set; }
}

internal sealed class BaiwangErrorResponsePayload
{
    [JsonPropertyName("code")]
    public int? Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("subCode")]
    public string SubCode { get; set; }

    [JsonPropertyName("subMessage")]
    public string SubMessage { get; set; }
}
