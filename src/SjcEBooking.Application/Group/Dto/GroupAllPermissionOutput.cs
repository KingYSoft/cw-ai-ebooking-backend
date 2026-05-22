using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfinityPortal.Application.Role.Dto
{


    public class GroupAllPermissionOutput
    {
        public List<GroupAllPermissionDto> list { get; set; } = new List<GroupAllPermissionDto>();
    }

    public class GroupAllPermissionDto
    {
        public string permission_name { get; set; }
        public string display_name { get; set; }
        /// <summary>
        /// 没有子集必须为null
        /// </summary>
        public List<GroupAllPermissionDto> children { get; set; }
    }

}