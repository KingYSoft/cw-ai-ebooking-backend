
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.User.Dto
{
    [AutoMapFrom(typeof(EBOOKING_SYS_USER))]
    public class UserDetailOutput : EntityDto<long>
    {
        /// <summary>
        /// GUID PK
        /// </summary>
        public string pk { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int is_active { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int can_login { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int is_admin { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string short_code { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string login_name { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string full_name { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string work_phone { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string work_extension { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string mobile_phone { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string email_address { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string country_code { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string home_port { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string org_header_pk { get; set; }
        public string org_header_code { get; set; }
        public string org_header_name { get; set; }
        public List<string> warehouse_list { get; set; } = new List<string>();
        public List<string> group_list { get; set; } = new List<string>();
        /// <summary>
        ///
        /// </summary>
        public string last_logon_date { get; set; }

        public string address1 { get; set; }
        public string address2 { get; set; }

    }
}
