using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace SjcEBooking.Application.Baiwang;

/// <summary>
/// 百望开放平台 router/rest 请求 MD5 签名（除 sign 外的参数参与签名，参数名 ASCII 字典序，拼接为 key+value…+appSecret）。
/// 若与现场网关校验不一致，请以百望官方《签名说明》为准调整本类。
/// </summary>
public static class BaiwangRouterSignature
{
    public static string ComputeSign(IReadOnlyDictionary<string, string> parameters, string appSecret)
    {
        var orderedKeys = parameters.Keys.OrderBy(k => k, System.StringComparer.Ordinal).ToList();
        var sb = new StringBuilder();
        foreach (var key in orderedKeys)
        {
            var value = parameters[key];
            if (value == null)
            {
                continue;
            }

            sb.Append(key);
            sb.Append(value);
        }

        sb.Append(appSecret ?? string.Empty);
        var plain = sb.ToString();
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(plain));
        return Convert.ToHexString(hash);
    }
}
