using Facade;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SjcEBooking.Application.Baiwang.Dto;
using SjcEBooking.DomainService.Share;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using static Abp.Domain.Uow.AbpDataFilters;

namespace SjcEBooking.Application.Baiwang;

/// <summary>
/// 百望开放平台 HTTP 客户端（router/rest）。
/// 负责签名、拼 URL、发 HTTP 请求、解析百望返回
/// 百望开放平台 router/rest
/// </summary>
public class BaiwangOpenApiClient
{
    #region 依赖注入
    private const string MethodGetLoginResult = "baiwang.s.einvoicebasic.getLoginResult";
    private const string MethodUnifiedLogin = "baiwang.s.einvoicebasic.unifiedLogin";
    private const string MethodOutputInvoiceFastRed = "baiwang.s.outputinvoice.fastRed";
    private const string MethodOutputInvoiceInvoice = "baiwang.s.outputinvoice.invoice";
    private const string MethodOutputInvoiceQuery = "baiwang.s.outputinvoice.query";
    private const string MethodOauthToken = "baiwang.oauth.token";
    //private const string BaiwangSalt = "521c0eea19f04367ad20a3be12c9b4bc";
    private readonly ILogger<BaiwangOpenApiClient> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>fastRed / outputinvoice.query 请求体序列化：忽略 null，不输出 accessToken（JsonIgnore）。</summary>
    private static readonly JsonSerializerOptions FastRedRequestJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly IFacadeConfiguration _facadeConfiguration;

    public BaiwangOpenApiClient(HttpClient httpClient, IFacadeConfiguration facadeConfiguration, ILogger<BaiwangOpenApiClient> logger)
    {
        _httpClient = httpClient;
        _facadeConfiguration = facadeConfiguration;
        _logger=logger;
    }
    #endregion

    #region 查询对应税号下数电账号的登录状态及登录方式
    /// <summary>
    /// 查询对应税号下数电账号的登录状态及登录方式（SDK 3.4.561+ 对应接口）。
    /// </summary>
    public async Task<BaiwangGetLoginResultOutput> GetLoginResultAsync(
        string taxNo,
        string digitAccount,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        var requestId = Guid.NewGuid().ToString();
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);

        var signParameters = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["appKey"] = _facadeConfiguration.BaiwangAppKey,
            ["digitAccount"] = digitAccount ?? string.Empty,
            ["format"] = "json",
            ["method"] = MethodGetLoginResult,
            ["requestId"] = requestId,
            ["taxNo"] = taxNo ?? string.Empty,
            ["timestamp"] = timestamp,
            ["token"] = accessToken ?? string.Empty,
            ["type"] = "sync",
            ["version"] = "6.0"
        };

        var sign = BaiwangRouterSignature.ComputeSign(signParameters, _facadeConfiguration.BaiwangAppSecret);

        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["method"] = MethodGetLoginResult,
            ["version"] = "7.0",
            ["appKey"] = _facadeConfiguration.BaiwangAppKey,
            ["sign"] = sign,
            ["token"] = accessToken ?? string.Empty,
            ["timestamp"] = timestamp,
            ["format"] = "json",
            ["type"] = "sync",
            ["requestId"] = requestId
        };

        var bodyObj = new BaiwangGetLoginResultRequestBody
        {
            TaxNo = taxNo,
            DigitAccount = digitAccount
        };

        var responseText = await PostRouterRestAsync(query, bodyObj, cancellationToken).ConfigureAwait(false);

        BaiwangGetLoginResultEnvelope envelope;
        try
        {
            envelope = JsonSerializer.Deserialize<BaiwangGetLoginResultEnvelope>(responseText, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new AppException($"Baiwang API returned invalid JSON: {ex.Message}");
        }

        if (envelope == null)
        {
            throw new AppException("Baiwang API returned an empty response.");
        }

        ThrowIfEnvelopeFailed(envelope.Success, envelope.ErrorResponse);

        if (envelope.Response == null)
        {
            throw new AppException("Baiwang API succeeded but response body is missing.");
        }

        return new BaiwangGetLoginResultOutput
        {
            DigitAccount = envelope.Response.DigitAccount,
            LoginStatus = envelope.Response.LoginStatus,
            LoginType = envelope.Response.LoginType
        };
    }
    #endregion

    #region 数电账号统一登录
    /// <summary>
    /// 数电账号统一登录（SDK 3.4.714+）。文档要求 timestamp 为毫秒级 Unix 时间戳。
    /// </summary>
    public async Task<BaiwangUnifiedLoginOutput> UnifiedLoginAsync(
        string taxNo,
        string digitAccount,
        string operatorType,
        string loginType,
        string onlyGetCode,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        var requestId = Guid.NewGuid().ToString();
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);

        var tax = taxNo ?? string.Empty;
        var digit = digitAccount ?? string.Empty;
        var op = operatorType ?? string.Empty;
        var login = loginType ?? string.Empty;
        var onlyCode = onlyGetCode ?? string.Empty;
        var token = accessToken ?? string.Empty;

        var signType = "SHA256";
        var version = "7.0";

        var bodyObj = new BaiwangUnifiedLoginRequestBody
        {
            TaxNo = tax,
            DigitAccount = digit,
            OperatorType = op,
            LoginType = login,
            OnlyGetCode = onlyCode
        };

        // 这个 bodyJson 必须就是实际发送的 body，也必须和签名 body 完全一致
        var bodyJson = NormalizeBaiwangBody(JsonSerializer.Serialize(bodyObj, JsonOptions));

        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["method"] = MethodUnifiedLogin,
            ["version"] = version,
            ["appKey"] = _facadeConfiguration.BaiwangAppKey,
            ["format"] = "json",
            ["timestamp"] = timestamp,
            ["token"] = token,
            ["type"] = "sync",
            ["signType"] = signType,
            ["encryptType"] = "NONE",
            ["encryptScope"] = "00",
            ["requestId"] = requestId
        };

        var sign = ComputeBaiwangSign(
            query,
            _facadeConfiguration.BaiwangAppSecret,
            bodyJson,
            signType);

        query["sign"] = sign;

#if DEBUG
        Console.WriteLine("[Baiwang unifiedLogin query] " + JsonSerializer.Serialize(query, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("[Baiwang unifiedLogin body] " + bodyJson);
        Console.WriteLine("[Baiwang unifiedLogin sign] " + sign);
        Console.WriteLine("[Baiwang unifiedLogin sign length] " + sign.Length);
#endif

        var responseText = await PostRouterRestRawAsync(query, bodyJson, cancellationToken).ConfigureAwait(false);

        BaiwangUnifiedLoginEnvelope envelope;
        try
        {
            envelope = JsonSerializer.Deserialize<BaiwangUnifiedLoginEnvelope>(responseText, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new AppException($"Baiwang API returned invalid JSON: {ex.Message}");
        }

        if (envelope == null)
        {
            throw new AppException("Baiwang API returned an empty response.");
        }

        ThrowIfEnvelopeFailed(envelope.Success, envelope.ErrorResponse);

        if (envelope.Response == null)
        {
            throw new AppException("Baiwang API succeeded but response body is missing.");
        }

        var r = envelope.Response;
        return new BaiwangUnifiedLoginOutput
        {
            DigitAccount = r.DigitAccount,
            LoginType = r.LoginType,
            BatchNo = r.BatchNo,
            Status = r.Status,
            StatusMessage = r.StatusMessage,
            QrCode = r.QrCode,
            QrCodeId = r.QrCodeId,
            EndTime = r.EndTime
        };
    }
    #endregion

    #region 销项发票快速红冲

    /// <summary>
    /// 销项发票快速红冲（baiwang.s.outputinvoice.fastRed）。
    /// 按销项发票开具接口一致的方式生成签名：version 7.0 + SHA256 + bodyJson 参与签名。
    /// </summary>
    public async Task<BaiwangOutputInvoiceFastRedOutput> OutputInvoiceFastRedAsync( BaiwangOutputInvoiceFastRedInput input, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        if (input == null)
        {
            throw new AppException("input is required.");
        }

        var token = input.AccessToken ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new AppException("accessToken is required.");
        }
        var requestJson = NormalizeBaiwangBody(
            JsonSerializer.Serialize(input, FastRedRequestJsonOptions));

        var requestId = Guid.NewGuid().ToString("N");
        var timestamp = DateTimeOffset.UtcNow
            .ToUnixTimeMilliseconds()
            .ToString(CultureInfo.InvariantCulture);

        var signType = "SHA256";
        var version = "7.0";

        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["appKey"] = _facadeConfiguration.BaiwangAppKey,
            ["encryptScope"] = "00",
            ["encryptType"] = "NONE",
            ["format"] = "json",
            ["method"] = MethodOutputInvoiceFastRed,
            ["requestId"] = requestId,
            ["signType"] = signType,
            ["timestamp"] = timestamp,
            ["token"] = token,
            ["type"] = "sync",
            ["version"] = version,
        };

        var sign = ComputeBaiwangSign(
            query,
            _facadeConfiguration.BaiwangAppSecret,
            requestJson,
            signType);

        query["sign"] = sign;

        var responseText = await PostRouterRestRawAsync(
            query,
            requestJson,
            cancellationToken).ConfigureAwait(false);

        using var doc = JsonDocument.Parse(responseText);
        var root = doc.RootElement;

        var succeeded = root.TryGetProperty("success", out var successEl)
                        && successEl.ValueKind == JsonValueKind.True
                        && successEl.GetBoolean();

        if (!succeeded)
        {
            BaiwangErrorResponsePayload err = null;

            if (root.TryGetProperty("errorResponse", out var errEl))
            {
                try
                {
                    err = JsonSerializer.Deserialize<BaiwangErrorResponsePayload>(
                        errEl.GetRawText(),
                        JsonOptions);
                }
                catch (JsonException)
                {
                    // ignore
                }
            }

            if (err == null)
            {
                throw new AppException($"Baiwang fastRed failed: {responseText}");
            }

            ThrowIfEnvelopeFailed(false, err);
        }

        if (!root.TryGetProperty("response", out var responseEl))
        {
            return new BaiwangOutputInvoiceFastRedOutput();
        }

        var payload = JsonSerializer.Deserialize<BaiwangOutputInvoiceFastRedResponsePayload>(
            responseEl.GetRawText(),
            JsonOptions);

        if (payload == null)
        {
            return new BaiwangOutputInvoiceFastRedOutput();
        }

        return new BaiwangOutputInvoiceFastRedOutput
        {
            SerialNo = payload.SerialNo,
            OrderNo = payload.OrderNo,
            RedInfoSerialNo = payload.RedInfoSerialNo,
            RedConfirmSerialNo = payload.RedConfirmSerialNo
        };
    }

    #endregion

    #region 销项发票开具
    /// <summary>
    /// 销项发票开具（baiwang.s.outputinvoice.invoice）。业务体为 <see cref="BaiwangOutputInvoiceInvoiceInput.Invoice"/> 根对象 JSON；时间戳毫秒。
    /// </summary>
    public async Task<BaiwangOutputInvoiceInvoiceOutput> OutputInvoiceInvoiceAsync( BaiwangOutputInvoiceInvoiceInput input, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        if (input == null)
        {
            throw new AppException("input is required.");
        }

        var token = input.AccessToken ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new AppException("accessToken is required.");
        }

        if (input.Invoice.ValueKind != JsonValueKind.Object)
        {
            throw new AppException("invoice must be a JSON object (see Baiwang SOutputinvoiceInvoice PDF).");
        }

        var requestJson = NormalizeBaiwangBody(input.Invoice.GetRawText());

        var requestId = Guid.NewGuid().ToString("N");
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);

        var signType = "SHA256";
        var version = "7.0";

        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["appKey"] = _facadeConfiguration.BaiwangAppKey,
            ["encryptScope"] = "00",
            ["encryptType"] = "NONE",
            ["format"] = "json",
            ["method"] = MethodOutputInvoiceInvoice,
            ["requestId"] = requestId,
            ["signType"] = signType,
            ["timestamp"] = timestamp,
            ["token"] = token,
            ["type"] = "sync",
            ["version"] = version,
        };

        var sign = ComputeBaiwangSign(
            query,
            _facadeConfiguration.BaiwangAppSecret,
            requestJson,
            signType);

        query["sign"] = sign;

        _logger.LogInformation("Baiwang OutputInvoiceInvoice requestJson: {RequestJson}", requestJson);

        var responseText = await PostRouterRestRawAsync(query, requestJson, cancellationToken).ConfigureAwait(false);

        using var doc = JsonDocument.Parse(responseText);
        var root = doc.RootElement;

        var succeeded = root.TryGetProperty("success", out var successEl)
                        && successEl.ValueKind == JsonValueKind.True
                        && successEl.GetBoolean();

        _logger.LogInformation("Baiwang OutputInvoiceInvoice responseText: {ResponseText}", responseText);

        if (!succeeded)
        {
            BaiwangErrorResponsePayload err = null;

            if (root.TryGetProperty("errorResponse", out var errEl))
            {
                try
                {
                    err = JsonSerializer.Deserialize<BaiwangErrorResponsePayload>(errEl.GetRawText(), JsonOptions);
                }
                catch (JsonException)
                {}
            }

            if (err == null)
            {
                throw new AppException($"Baiwang invoice failed: {responseText}");
            }

            ThrowIfEnvelopeFailed(false, err);
        }

        if (!root.TryGetProperty("response", out var responseEl))
        {
            return new BaiwangOutputInvoiceInvoiceOutput();
        }

        var payload = JsonSerializer.Deserialize<BaiwangOutputInvoiceInvoiceResponsePayload>(
            responseEl.GetRawText(),
            JsonOptions);

        return payload == null
            ? new BaiwangOutputInvoiceInvoiceOutput()
            : new BaiwangOutputInvoiceInvoiceOutput
            {
                SerialNo = payload.SerialNo
            };
    }
    #endregion

    #region 销项发票查询

    /// <summary>
    /// 销项发票查询（baiwang.s.outputinvoice.query）。
    /// 按销项发票开具接口一致的方式生成签名：version 7.0 + SHA256 + bodyJson 参与签名。
    /// </summary>
    public async Task<BaiwangOutputInvoiceQueryOutput> OutputInvoiceQueryAsync(
        BaiwangOutputInvoiceQueryInput input,
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        if (input == null)
        {
            throw new AppException("input is required.");
        }

        var token = input.AccessToken ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new AppException("accessToken is required.");
        }

        var requestJson = NormalizeBaiwangBody(
            JsonSerializer.Serialize(input, FastRedRequestJsonOptions));

        var requestId = Guid.NewGuid().ToString("N");
        var timestamp = DateTimeOffset.UtcNow
            .ToUnixTimeMilliseconds()
            .ToString(CultureInfo.InvariantCulture);

        var signType = "SHA256";
        var version = "7.0";

        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["appKey"] = _facadeConfiguration.BaiwangAppKey,
            ["encryptScope"] = "00",
            ["encryptType"] = "NONE",
            ["format"] = "json",
            ["method"] = MethodOutputInvoiceQuery,
            ["requestId"] = requestId,
            ["signType"] = signType,
            ["timestamp"] = timestamp,
            ["token"] = token,
            ["type"] = "sync",
            ["version"] = version,
        };

        var sign = ComputeBaiwangSign(
            query,
            _facadeConfiguration.BaiwangAppSecret,
            requestJson,
            signType);

        query["sign"] = sign;

        var responseText = await PostRouterRestRawAsync(
            query,
            requestJson,
            cancellationToken).ConfigureAwait(false);

        using var doc = JsonDocument.Parse(responseText);
        var root = doc.RootElement;

        var succeeded = root.TryGetProperty("success", out var successEl)
                        && successEl.ValueKind == JsonValueKind.True
                        && successEl.GetBoolean();

        if (!succeeded)
        {
            BaiwangErrorResponsePayload err = null;

            if (root.TryGetProperty("errorResponse", out var errEl))
            {
                try
                {
                    err = JsonSerializer.Deserialize<BaiwangErrorResponsePayload>(
                        errEl.GetRawText(),
                        JsonOptions);
                }
                catch (JsonException)
                {
                    // ignore
                }
            }

            if (err == null)
            {
                throw new AppException($"Baiwang outputinvoice.query failed: {responseText}");
            }

            ThrowIfEnvelopeFailed(false, err);
        }

        if (!root.TryGetProperty("response", out var responseEl)
            || responseEl.ValueKind == JsonValueKind.Null
            || responseEl.ValueKind == JsonValueKind.Undefined)
        {
            return EmptyQueryOutput();
        }

        if (responseEl.ValueKind != JsonValueKind.Array)
        {
            throw new AppException("Baiwang outputinvoice.query: response is not a JSON array.");
        }

        using var invoicesDoc = JsonDocument.Parse(responseEl.GetRawText());

        return new BaiwangOutputInvoiceQueryOutput
        {
            Invoices = invoicesDoc.RootElement.Clone()
        };
    }

    #endregion

    #region 私有方法
    private static BaiwangOutputInvoiceQueryOutput EmptyQueryOutput()
    {
        using var d = JsonDocument.Parse("[]");
        return new BaiwangOutputInvoiceQueryOutput { Invoices = d.RootElement.Clone() };
    }
    /// <summary>
    /// 将业务 JSON 根节点各属性转为签名字典（键为 JSON 属性名，值为字符串；数组/对象用 GetRawText）。
    /// </summary>
    private static Dictionary<string, string> BuildSignParametersFromJsonRoot(JsonElement root)
    {
        var signParameters = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var prop in root.EnumerateObject())
        {
            signParameters[prop.Name] = JsonElementToSignString(prop.Value);
        }

        return signParameters;
    }
    private static string JsonElementToSignString(JsonElement el)
    {
        return el.ValueKind switch
        {
            JsonValueKind.String => el.GetString() ?? string.Empty,
            JsonValueKind.Number => el.GetRawText(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Array => el.GetRawText(),
            JsonValueKind.Object => el.GetRawText(),
            JsonValueKind.Null => string.Empty,
            _ => el.GetRawText()
        };
    }
    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(_facadeConfiguration.BaiwangBaseUrl))
        {
            throw new AppException("Baiwang OpenAPI BaseUrl is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_facadeConfiguration.BaiwangAppKey) || string.IsNullOrWhiteSpace(_facadeConfiguration.BaiwangAppSecret))
        {
            throw new AppException("Baiwang OpenAPI AppKey or AppSecret is not configured.");
        }
    }
    private static void ThrowIfEnvelopeFailed(bool success, BaiwangErrorResponsePayload errorResponse)
    {
        if (success)
        {
            return;
        }

        if (errorResponse == null)
        {
            throw new AppException("Baiwang API reported failure with no error details.");
        }

        var err = errorResponse;
        var msg = err.Message ?? "Baiwang API error";
        if (err.Code.HasValue)
        {
            msg = $"{msg} (code: {err.Code.Value}";
            if (!string.IsNullOrEmpty(err.SubCode))
            {
                msg += $", subCode: {err.SubCode}";
            }

            msg += ")";
        }

        if (!string.IsNullOrEmpty(err.SubMessage))
        {
            msg += $" — {err.SubMessage}";
        }

        throw new AppException(msg);
    }
    private async Task<string> PostRouterRestAsync<TBody>(IReadOnlyDictionary<string, string> query, TBody body, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(body, JsonOptions);
        return await PostRouterRestRawAsync(query, json, cancellationToken).ConfigureAwait(false);
    }
    private async Task<string> PostRouterRestRawAsync(IReadOnlyDictionary<string, string> query, string jsonBody, CancellationToken cancellationToken)
    {
        var baseUri = _facadeConfiguration.BaiwangBaseUrl.TrimEnd('/');
        var qs = BuildQueryString(query);
        var url = $"{baseUri}/router/rest?{qs}";
        using var content = new StringContent(jsonBody ?? "{}", Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(url, content, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }
    private static string BuildQueryString(IReadOnlyDictionary<string, string> parameters)
    {
        var sb = new StringBuilder();
        foreach (var kv in parameters)
        {
            if (sb.Length > 0)
            {
                sb.Append('&');
            }

            sb.Append(Uri.EscapeDataString(kv.Key));
            sb.Append('=');
            sb.Append(Uri.EscapeDataString(kv.Value ?? string.Empty));
        }

        return sb.ToString();
    }
    public async Task<string> GetOauthTokenAsync(CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        var requestId = Guid.NewGuid().ToString();
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);

        var username = _facadeConfiguration.BaiwangUsername;
        var plainPassword = _facadeConfiguration.BaiwangPassword;
        var salt = _facadeConfiguration.BaiwangSaltValue;

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new AppException("Baiwang username is not configured.");
        }

        if (string.IsNullOrWhiteSpace(plainPassword))
        {
            throw new AppException("Baiwang password is not configured.");
        }

        if (string.IsNullOrWhiteSpace(salt))
        {
            throw new AppException("Baiwang salt value is not configured.");
        }

        var encryptedPassword = Sha256Hex(plainPassword + salt);

        var query = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["method"] = MethodOauthToken,
            ["version"] = "7.0",
            ["timestamp"] = timestamp,
            ["signType"] = "SHA256",
            ["encryptType"] = "NONE",
            ["encryptScope"] = "00",
            ["client_id"] = _facadeConfiguration.BaiwangAppKey,
            ["client_secret"] = _facadeConfiguration.BaiwangAppSecret,
            ["grant_type"] = "password",
            ["username"] = username,
            ["password"] = encryptedPassword,
            ["requestId"] = requestId
        };

        var body = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["method"] = MethodOauthToken,
            ["version"] = "7.0",
            ["timestamp"] = timestamp,
            ["signType"] = "SHA256",
            ["encryptType"] = "NONE",
            ["encryptScope"] = "00",
            ["client_id"] = _facadeConfiguration.BaiwangAppKey,
            ["client_secret"] = _facadeConfiguration.BaiwangAppSecret,
            ["grant_type"] = "password",
            ["username"] = username,
            ["password"] = encryptedPassword,
            ["requestId"] = requestId,
            ["username"] = username,
            ["password"] = encryptedPassword
        };

        if (!string.IsNullOrWhiteSpace(_facadeConfiguration.BaiwangOrgAuthCode))
        {
            body["orgAuthCode"] = _facadeConfiguration.BaiwangOrgAuthCode;
        }

        var signParameters = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var kv in query)
        {
            signParameters[kv.Key] = kv.Value;
        }

        foreach (var kv in body)
        {
            signParameters[kv.Key] = kv.Value;
        }

        var sign = BaiwangRouterSignature.ComputeSign(signParameters, _facadeConfiguration.BaiwangAppSecret);
        query["sign"] = sign;

        var baseUri = _facadeConfiguration.BaiwangBaseUrl.TrimEnd('/');
        var qs = BuildQueryString(query);
        var url = $"{baseUri}/router/rest?{qs}";

        var jsonBody = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            WriteIndented = false
        });

        Console.WriteLine("[Baiwang oauth token url] " + url);
        Console.WriteLine("[Baiwang oauth token body] " + jsonBody);

        using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(url, content, cancellationToken).ConfigureAwait(false);

        var responseText = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new AppException($"Baiwang oauth token HTTP failed: {(int)response.StatusCode}, {responseText}");
        }

        using var doc = JsonDocument.Parse(responseText);
        var root = doc.RootElement;

        if (root.TryGetProperty("success", out var successEl)
            && successEl.ValueKind == JsonValueKind.False)
        {
            throw new AppException($"Baiwang oauth token failed: {responseText}");
        }

        if (root.TryGetProperty("response", out var responseEl))
        {
            if (responseEl.TryGetProperty("access_token", out var accessTokenEl))
            {
                return accessTokenEl.GetString();
            }

            if (responseEl.TryGetProperty("accessToken", out var accessTokenEl2))
            {
                return accessTokenEl2.GetString();
            }

            if (responseEl.TryGetProperty("token", out var tokenEl))
            {
                return tokenEl.GetString();
            }
        }

        throw new AppException($"Baiwang oauth token response does not contain token: {responseText}");
    }
    private static string Sha256Hex(string input)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input ?? string.Empty);
        var hash = sha256.ComputeHash(bytes);

        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
        {
            sb.Append(b.ToString("x2"));
        }

        return sb.ToString();
    }
    private static string ComputeBaiwangSign(IReadOnlyDictionary<string, string> parameters, string appSecret, string bodyJson, string signType)
    {
        var query = new StringBuilder();
        query.Append(appSecret);
        foreach (var kv in parameters
                     .Where(x => !string.Equals(x.Key, "sign", StringComparison.OrdinalIgnoreCase))
                     .OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            if (string.IsNullOrEmpty(kv.Key) || string.IsNullOrEmpty(kv.Value))
            {
                continue;
            }

            query.Append(kv.Key);
            query.Append(kv.Value);
        }

        query.Append(bodyJson ?? string.Empty);
        query.Append(appSecret);

        var plainText = query.ToString();
        var bytes = Encoding.UTF8.GetBytes(plainText);

        if (string.Equals(signType, "SHA256", StringComparison.OrdinalIgnoreCase))
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var hash = sha256.ComputeHash(bytes);
            return ToHex(hash, upper: false);
        }

        if (string.Equals(signType, "MD5", StringComparison.OrdinalIgnoreCase))
        {
            using var md5 = System.Security.Cryptography.MD5.Create();
            var hash = md5.ComputeHash(bytes);
            return ToHex(hash, upper: true);
        }

        throw new AppException($"Unsupported Baiwang signType: {signType}");
    }
    private static string ToHex(byte[] bytes, bool upper)
    {
        var sb = new StringBuilder(bytes.Length * 2);

        foreach (var b in bytes)
        {
            sb.Append(b.ToString(upper ? "X2" : "x2"));
        }

        return sb.ToString();
    }
    private static string NormalizeBaiwangBody(string bodyJson)
    {
        return (bodyJson ?? string.Empty)
            .Replace("\n", string.Empty)
            .Replace("\t", string.Empty)
            .Replace("\r", string.Empty);
    }
    #endregion

    public async Task<string> DownloadFileAsBase64Async(
     string url,
     CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }
        using var response = await _httpClient.GetAsync(url, cancellationToken)
            .ConfigureAwait(false);

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var responseText = Encoding.UTF8.GetString(bytes);

            throw new AppException(
                $"Download Baiwang invoice PDF failed: {(int)response.StatusCode} {response.ReasonPhrase}, body: {responseText}");
        }

        if (bytes.Length == 0)
        {
            throw new AppException("Download Baiwang invoice PDF failed: empty file.");
        }

        return Convert.ToBase64String(bytes);
    }
}
