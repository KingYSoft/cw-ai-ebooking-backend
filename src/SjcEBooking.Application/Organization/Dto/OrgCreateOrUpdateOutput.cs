using System.Collections.Generic;
using Abp.Application.Services.Dto;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Organization.Dto
{
    public class OrgCreateOrUpdateOutput : EntityDto<long>
    {
        public string pk { get; set; }
        public string org_code { get; set; }
    }
}