using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Group.Dto
{
    public class GroupSaveInput
    {
        public EbookingSysGroupCreateUpdateDtoInput group_detail { get; set; } = new EbookingSysGroupCreateUpdateDtoInput();
        public List<string> selected_user_pks { get; set; } = new List<string>();
        public List<string> permission_names { get; set; } = new List<string>();
    }
}
