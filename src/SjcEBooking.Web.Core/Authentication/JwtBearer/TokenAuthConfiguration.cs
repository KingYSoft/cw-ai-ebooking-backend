using Microsoft.IdentityModel.Tokens;
using System;

namespace SjcEBooking.Web.Core.Authentication.JwtBearer
{
    public class TokenAuthConfiguration
    {
        public SymmetricSecurityKey SecurityKey { get; set; }

        public string Issuer { get; set; }

        public string Audience { get; set; }

        public SigningCredentials SigningCredentials { get; set; }

        public TimeSpan Expiration { get; set; }
        // refresh token 有独立有效期，前端自动续期失败后再触发全局重新登录。
        public TimeSpan RefreshTokenExpiration { get; set; }
    }
}
