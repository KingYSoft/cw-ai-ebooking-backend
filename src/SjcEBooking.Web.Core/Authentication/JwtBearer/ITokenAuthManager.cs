using System.Threading.Tasks;
using SjcEBooking.Application.User.Dto;

namespace SjcEBooking.Web.Core.Authentication.JwtBearer
{
    public interface ITokenAuthManager
    {
        // 登录或切换分支成功后创建 access token + refresh token。
        Task<TokenAuthResult> CreateForLoginAsync(UserLoginDtoOutput user);

        // 使用旧 access token 和 refresh token 尝试换新 token。
        Task<TokenAuthResult> RefreshAsync(UserRefreshTokenInput input);

        // 登出时撤销 refresh token；调用方会按静默要求处理失败。
        Task RevokeAsync(string refreshToken);
    }
}
