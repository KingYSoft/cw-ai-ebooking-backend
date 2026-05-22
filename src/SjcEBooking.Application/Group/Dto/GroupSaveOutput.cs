using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Group.Dto
{
    public class GroupSaveOutput : EntityDto<long>
    {
        public string pk { get; set; }
    }
}
