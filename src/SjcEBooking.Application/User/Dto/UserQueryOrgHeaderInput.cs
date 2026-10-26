using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.User.Dto
{
    public class UserQueryOrgHeaderInput : PagedAndSortedResultRequestDto
    {
        public string query { get; set; }

        /// <summary>
        /// SHIPPER / CONSIGNEE / AGENT
        /// </summary>
        public string address_type { get; set; }
    }
}
