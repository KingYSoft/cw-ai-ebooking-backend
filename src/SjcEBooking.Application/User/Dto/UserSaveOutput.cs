

using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.User.Dto
{
    public class UserSaveOutput : EntityDto<long>
    {
        public string pk { get; set; }
        public string login_name { get; set; }
    }
}