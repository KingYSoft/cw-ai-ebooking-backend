using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Organization.Dto
{
    public class OrganizationQueryCarrierInput
    {
        public string inputStr { get; set; }
    }

    public class OrganizationQueryCarrierOutput
    {
        public List<OrganizationQueryCarrierOutputDto> list { get; set; } = new List<OrganizationQueryCarrierOutputDto>();
    }
    public class OrganizationQueryCarrierOutputDto
    {
        public string org_code { get; set; }
        public string org_full_name { get; set; }
    }
}
