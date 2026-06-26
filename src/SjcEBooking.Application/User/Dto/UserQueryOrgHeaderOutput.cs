

using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.User.Dto
{
    public class UserQueryOrgHeaderOutput
    {
        public List<UserQueryOrgHeaderDto> list { get; set; } = new List<UserQueryOrgHeaderDto>();
    }

    public class UserQueryOrgHeaderDto : EntityDto<long>
    {
        public string pk { get; set; }
        public string org_code { get; set; }
        public string org_full_name { get; set; }
    }
}