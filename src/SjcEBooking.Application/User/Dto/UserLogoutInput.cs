namespace SjcEBooking.Application.User.Dto
{
  public class UserLogoutInput
  {
    // 登出时只需要 refresh token；缺失或无效时后端静默处理。
    public string refresh_token { get; set; }
  }
}
