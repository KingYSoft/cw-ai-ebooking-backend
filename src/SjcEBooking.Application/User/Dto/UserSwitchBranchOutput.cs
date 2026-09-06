
using System.Collections.Generic;

namespace SjcEBooking.Application.User.Dto
{
    public class UserSwitchBranchOutput
    {
        public string access_token { get; set; }
        // 切换分支后返回新的 refresh token，保证后续续期使用当前分支上下文。
        public string refresh_token { get; set; }
        // access token 有效秒数。
        public int expires_in { get; set; }
        // refresh token 有效秒数。
        public int refresh_expires_in { get; set; }
    }
}
