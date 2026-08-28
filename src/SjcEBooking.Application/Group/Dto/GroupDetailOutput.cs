using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Group.Dto
{
    public class GroupDetailOutput
    {
        public EbookingSysGroupDtoOutput group_detail { get; set; } = new EbookingSysGroupDtoOutput();
        public List<EbookingSysUserDtoOutput> users { get; set; } = new List<EbookingSysUserDtoOutput>();
        public List<string> permission_names { get; set; } = new List<string>();
    }
}
