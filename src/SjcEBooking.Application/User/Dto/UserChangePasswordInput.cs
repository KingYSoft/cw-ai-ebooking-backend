using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.User.Dto
{
    public class UserChangePasswordInput
    {
        public string pwd_old { get; set; }
        public string pwd_new { get; set; }
        public string pwd_new2 { get; set; }
    }
}
