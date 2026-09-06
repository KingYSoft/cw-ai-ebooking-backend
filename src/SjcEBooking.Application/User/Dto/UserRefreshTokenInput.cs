using System.ComponentModel.DataAnnotations;

namespace SjcEBooking.Application.User.Dto
{
  public class UserRefreshTokenInput
  {
    // 允许传入已过期 access token，后端只解析用户和 jti 信息。
    [Required]
    public string access_token { get; set; }

    // refresh token 用于服务端校验、撤销旧 token 并签发新 token。
    [Required]
    public string refresh_token { get; set; }
  }
}
