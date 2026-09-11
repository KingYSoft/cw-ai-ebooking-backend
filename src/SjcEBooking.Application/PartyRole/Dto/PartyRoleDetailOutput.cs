using System.Collections.Generic;

namespace SjcEBooking.Application.PartyRole.Dto
{
    public class PartyRoleDetailOutput
    {
        public PartyRoleDto role_detail { get; set; }
        public List<PartyRelationDto> relations { get; set; } = new();
    }
}
