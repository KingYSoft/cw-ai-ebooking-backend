using System.Collections.Generic;

namespace SjcEBooking.Application.PartyRole.Dto
{
    public class PartyRoleSaveInput
    {
        public PartyRoleDto role_detail { get; set; }
        public List<PartyRelationDto> added_relations { get; set; } = new();
        public List<PartyRelationDto> updated_relations { get; set; } = new();
        public List<string> deleted_relation_pks { get; set; } = new();
    }
}
