

using System;
using Abp.Application.Services.Dto;
using SjcEBooking.Application.Po.Dto;
using System.Linq;

namespace SjcEBooking.Application.Organization.Dto
{
    public class OrganizationQueryOrgAddressOutput : PagedResultDto<OrganizationQueryOrgAddressDto>
    { }
    public class OrganizationQueryOrgAddressDto : OrgAddressDtoOutput
    {
        public string org_full_name { get; set; }
        public string org_code { get; set; }
        /// <summary>
        /// 使用 org_code
        /// </summary>
        public new string code { get { return org_code; } }
        public new string company_name { get { return org_full_name; } }
        public string address_code { get; set; }
        public string address_name { get; set; }

        public string contact
        {
            get
            {
                if (contacts.Count > 0)
                {
                    return string.Join(", ", contacts.Select(c => c.contact_name));
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }
}