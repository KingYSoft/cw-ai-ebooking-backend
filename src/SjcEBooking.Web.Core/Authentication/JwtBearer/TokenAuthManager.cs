using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Runtime.Security;
using Facade;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SjcEBooking.Application;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Web.Core.Authentication.JwtBearer
{
  public class TokenAuthManager : ITokenAuthManager, ITransientDependency
  {
    private readonly TokenAuthConfiguration _configuration;
    private readonly IRepository<EBOOKING_SYS_USER, long> _userRepository;
    private readonly IRepository<SYS_USER_REFRESH_TOKEN, long> _refreshTokenRepository;

    public TokenAuthManager(
        TokenAuthConfiguration configuration,
        IRepository<EBOOKING_SYS_USER, long> userRepository,
        IRepository<SYS_USER_REFRESH_TOKEN, long> refreshTokenRepository)
    {
      _configuration = configuration;
      _userRepository = userRepository;
      _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<TokenAuthResult> CreateForLoginAsync(UserLoginDtoOutput user)
    {
      // 当前需求指定 TenantId 固定为 2，这里统一写入 JWT Claim。
      // var identity = CreateClaimsIdentity($"{user.Id}", user.full_name, $"{SjcConsts.TenantId}",
      //     user.current_login_company_pk, user.current_login_branch_pk, user.current_login_dept_pk);
      var identity = CreateClaimsIdentity($"{user.Id}", user.full_name, $"{SjcEBookingConsts.TenantId}", user.org_header_pk);

      return await CreateTokenResultAsync(CreateJwtClaims(identity));
    }

    public async Task<TokenAuthResult> RefreshAsync(UserRefreshTokenInput input)
    {
      // access token 可能已经过期，刷新时只校验签名/Issuer/Audience，不校验生命周期。
      var principal = GetPrincipalFromExpiredToken(input.access_token);
      var userIdClaim = principal.Claims.FirstOrDefault(c => c.Type == AbpClaimTypes.UserId);
      if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
      {
        throw new AppException("Invalid token.");
      }
      var tenantIdClaim = principal.Claims.FirstOrDefault(c => c.Type == AbpClaimTypes.TenantId);
      if (tenantIdClaim == null || !int.TryParse(tenantIdClaim.Value, out var tenantId))
      {
        throw new AppException("Invalid token.");
      }

      var user = await _userRepository.GetAllReadonly()
          .Where(a => a.Id == userId && a.is_active == 1 && a.can_login == 1)
          .FirstOrDefaultAsync();
      if (user == null)
      {
        throw new AppException("Invalid token.");
      }

      var refreshTokenHash = HashRefreshToken(input.refresh_token);
      var now = DateTime.UtcNow;
      // 数据库只保存 refresh token 的 hash，不保存明文 token。
      var tokenRecord = await _refreshTokenRepository.GetAll()
          .Where(a => a.token_hash == refreshTokenHash)
          .FirstOrDefaultAsync();

      // 用户不匹配、已撤销、已过期，任一情况都视为刷新失败。
      if (tokenRecord == null ||
          tokenRecord.user_id != userId ||
          tokenRecord.tenant_id != tenantId ||
          tokenRecord.revoked_time.HasValue ||
          tokenRecord.expires_time <= now)
      {
        throw new AppException("Invalid refresh token.");
      }

      var jwtId = principal.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;
      // refresh token 与原 access token 的 jti 绑定，避免不同 token 之间串用刷新。
      if (!string.IsNullOrWhiteSpace(tokenRecord.jwt_id) &&
          !string.Equals(tokenRecord.jwt_id, jwtId, StringComparison.Ordinal))
      {
        throw new AppException("Invalid refresh token.");
      }

      var result = await CreateTokenResultAsync(principal.Claims
          .Where(c => c.Type != JwtRegisteredClaimNames.Jti &&
                      c.Type != JwtRegisteredClaimNames.Iat &&
                      c.Type != JwtRegisteredClaimNames.Sub)
          .ToList());

      // refresh token 使用一次后立即撤销，并记录被新的 refresh token 替换。
      tokenRecord.revoked_time = now;
      tokenRecord.replaced_by_token_hash = HashRefreshToken(result.RefreshToken);
      await _refreshTokenRepository.UpdateAsync(tokenRecord);

      return result;
    }

    public async Task RevokeAsync(string refreshToken)
    {
      if (string.IsNullOrWhiteSpace(refreshToken))
      {
        // 登出接口允许空 token，按静默处理要求直接返回。
        return;
      }

      var refreshTokenHash = HashRefreshToken(refreshToken);
      var tokenRecord = await _refreshTokenRepository.GetAll()
          .Where(a => a.token_hash == refreshTokenHash)
          .FirstOrDefaultAsync();
      if (tokenRecord == null || tokenRecord.revoked_time.HasValue)
      {
        // 找不到或已经撤销都视为登出成功，不向外抛异常。
        return;
      }

      tokenRecord.revoked_time = DateTime.UtcNow;
      await _refreshTokenRepository.UpdateAsync(tokenRecord);
    }

    private async Task<TokenAuthResult> CreateTokenResultAsync(IEnumerable<Claim> claims)
    {
      var claimList = CreateJwtClaims(new ClaimsIdentity(claims));
      var jwtId = claimList.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value;
      var accessToken = CreateAccessToken(claimList);
      var refreshToken = CreateRefreshToken();
      var refreshTokenHash = HashRefreshToken(refreshToken);

      // 每次签发 access token 都创建一条 refresh token 记录，支持服务端撤销和轮换。
      await _refreshTokenRepository.InsertAsync(new SYS_USER_REFRESH_TOKEN
      {
        user_id = long.Parse(claimList.First(c => c.Type == AbpClaimTypes.UserId).Value),
        tenant_id = int.Parse(claimList.First(c => c.Type == AbpClaimTypes.TenantId).Value),
        token_hash = refreshTokenHash,
        jwt_id = jwtId,
        expires_time = DateTime.UtcNow.Add(_configuration.RefreshTokenExpiration),
        created_time = DateTime.UtcNow
      });

      return new TokenAuthResult
      {
        AccessToken = GetEncrpyedAccessToken(accessToken),
        RefreshToken = refreshToken,
        ExpiresIn = (int)_configuration.Expiration.TotalSeconds,
        RefreshExpiresIn = (int)_configuration.RefreshTokenExpiration.TotalSeconds
      };
    }

    private ClaimsIdentity CreateClaimsIdentity(string userId, string userName,
        string tenantId, string org_header_pk)
    {
      var claims = new List<Claim>
            {
                new Claim(AbpClaimTypes.UserId, userId),
                new Claim(AbpClaimTypes.UserName, string.IsNullOrWhiteSpace(userName) ? string.Empty : userName),
                new Claim(AbpClaimTypes.TenantId, tenantId),
                new Claim(SjcEBookingClaimTypes.ORG_HEADER_PK, org_header_pk),
            };
      var claimsIdentity = new ClaimsIdentity(claims);
      var principal = new ClaimsPrincipal(claimsIdentity);

      var identity = principal.Identity as ClaimsIdentity;
      return identity;
    }

    private string CreateAccessToken(IEnumerable<Claim> claims, TimeSpan? expiration = null)
    {
      var now = DateTime.UtcNow;

      var jwtSecurityToken = new JwtSecurityToken(
          issuer: _configuration.Issuer,
          audience: _configuration.Audience,
          claims: claims,
          notBefore: now,
          expires: now.Add(expiration ?? _configuration.Expiration),
          signingCredentials: _configuration.SigningCredentials
      );

      return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
    }

    private static List<Claim> CreateJwtClaims(ClaimsIdentity identity)
    {
      var claims = identity.Claims
          .Where(c => c.Type != JwtRegisteredClaimNames.Jti &&
                      c.Type != JwtRegisteredClaimNames.Iat &&
                      c.Type != JwtRegisteredClaimNames.Sub)
          .ToList();
      var userIdClaim = claims.First(c => c.Type == AbpClaimTypes.UserId);

      claims.AddRange(new[]
      {
                new Claim(JwtRegisteredClaimNames.Sub, userIdClaim.Value),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            });

      return claims;
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string encryptedAccessToken)
    {
      string accessToken;
      try
      {
        accessToken = SimpleStringCipher.Instance.Decrypt(encryptedAccessToken, AppConsts.DefaultPassPhrase);
      }
      catch
      {
        throw new AppException("Invalid token.");
      }

      var tokenValidationParameters = new TokenValidationParameters
      {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = _configuration.SecurityKey,
        ValidateIssuer = true,
        ValidIssuer = _configuration.Issuer,
        ValidateAudience = true,
        ValidAudience = _configuration.Audience,
        ValidateLifetime = false,
        ClockSkew = TimeSpan.Zero
      };

      var tokenHandler = new JwtSecurityTokenHandler();
      ClaimsPrincipal principal;
      SecurityToken securityToken;
      try
      {
        principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out securityToken);
      }
      catch
      {
        throw new AppException("Invalid token.");
      }

      if (securityToken is not JwtSecurityToken jwtSecurityToken ||
          !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
      {
        throw new AppException("Invalid token.");
      }

      return principal;
    }

    private static string GetEncrpyedAccessToken(string accessToken)
    {
      return SimpleStringCipher.Instance.Encrypt(accessToken, AppConsts.DefaultPassPhrase);
    }

    private static string CreateRefreshToken()
    {
      var bytes = new byte[64];
      using var randomNumberGenerator = RandomNumberGenerator.Create();
      randomNumberGenerator.GetBytes(bytes);

      // 使用强随机字节并做 Base64Url 编码，方便前端按普通字符串保存和传输。
      return Base64UrlEncoder.Encode(bytes);
    }

    private static string HashRefreshToken(string refreshToken)
    {
      // refresh token 明文只返回给前端，服务端持久化固定使用 SHA256 hash。
      var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken ?? string.Empty));
      return Convert.ToHexString(bytes);
    }
  }
}
