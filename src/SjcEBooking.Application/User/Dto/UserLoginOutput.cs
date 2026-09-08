
using System.Collections.Generic;

namespace SjcEBooking.Application.User.Dto
{
    public class UserLoginOutput
    {
        public string access_token { get; set; }
        public string full_name { get; set; }
        public string login_name { get; set; }
        public string email_address { get; set; }
        // 前端保存 refresh token，用于 access token 过期后的自动续期。
        public string refresh_token { get; set; }
        // access token 有效秒数，前端记录本地过期时间。
        public int expires_in { get; set; }
        // refresh token 有效秒数，前端可用于判断是否还具备续期能力。
        public int refresh_expires_in { get; set; }
    }
}
