using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.News.Dto
{
    public class PubDateOutput
    {
        public string country_code { get; set; }
        public string leave_name { get; set; }
        public string local_leave_name { get; set; }
        public string pub_date { get; set; }
        public string week { get; set; }
        public string country_name_en { get; set; }
        public int Id { get; set; }
    }

    public class UserMenuFavOutput
    {
        public string menu_code { get; set; }
        public int sort_order { get; set; }
        public string CreationTime { get; set; }
        public string CreatorUserId { get; set; }
    }
    
    
}
