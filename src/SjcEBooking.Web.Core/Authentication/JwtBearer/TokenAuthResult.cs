namespace SjcEBooking.Web.Core.Authentication.JwtBearer
{
  public class TokenAuthResult
  {
    // 返回给前端的加密 access token。
    public string AccessToken { get; set; }

    // 返回给前端保存的 refresh token 明文，服务端只保存 hash。
    public string RefreshToken { get; set; }

    // access token 有效秒数。
    public int ExpiresIn { get; set; }

    // refresh token 有效秒数。
    public int RefreshExpiresIn { get; set; }
  }
}
