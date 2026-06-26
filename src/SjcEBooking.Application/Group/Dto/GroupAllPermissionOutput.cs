using System.Collections.Generic;

namespace SjcEBooking.Application.Group.Dto
{
    public class GroupAllPermissionOutput
    {
        public List<GroupAllPermissionDto> list { get; set; } = new List<GroupAllPermissionDto>();
    }

    public class GroupAllPermissionDto
    {
        public string permission_name { get; set; }
        public string display_name { get; set; }
        public List<GroupAllPermissionDto> children { get; set; }
    }
}
