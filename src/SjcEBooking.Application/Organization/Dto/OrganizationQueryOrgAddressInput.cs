using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Organization.Dto
{
    public class OrganizationQueryOrgAddressInput : PagedAndSortedResultRequestDto
    {
        public string query { get; set; }
        /// <summary>
        /// SHIPPER,CONSIGNEE
        /// </summary>
        public string address_type { get; set; }
        /// <summary>
        /// org_code 数组，精确搜索
        /// </summary>
        public List<string> code_arr { get; set; } = new List<string>();
    }
}