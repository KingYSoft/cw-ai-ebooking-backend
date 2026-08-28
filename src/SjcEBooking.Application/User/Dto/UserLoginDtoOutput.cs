
using System.Collections.Generic;
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.User.Dto
{
    [AutoMapFrom(typeof(EBOOKING_SYS_USER))]
    public class UserLoginDtoOutput : EbookingSysUserDtoOutput
    {
    }
}
