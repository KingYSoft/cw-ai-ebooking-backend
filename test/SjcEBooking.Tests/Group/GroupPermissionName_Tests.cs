using SjcEBooking.Application.Group;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace SjcEBooking.Tests.Group
{
    public class GroupPermissionName_Tests
    {
        [Fact]
        public void BuildDistinctPermissionNames_Should_Remove_Blanks_And_Duplicates()
        {
            var result = GroupApplication.BuildDistinctPermissionNames(new[]
            {
                "PERMISSION_SYSTEM_USER",
                " ",
                null,
                "PERMISSION_SYSTEM_USER",
                "permission_system_user",
            });

            result.Count.ShouldBe(1);
            result.Single().ShouldBe("PERMISSION_SYSTEM_USER");
        }

        [Fact]
        public void BuildUserGroupPermissionNames_Should_Return_Active_Group_Permissions_For_User()
        {
            var result = GroupApplication.BuildUserGroupPermissionNames(
                userPk: "USER-1",
                groupUsers: new List<EBOOKING_SYS_GROUP_USER>
                {
                    new EBOOKING_SYS_GROUP_USER { user_pk = "USER-1", group_pk = "GROUP-1" },
                    new EBOOKING_SYS_GROUP_USER { user_pk = "USER-2", group_pk = "GROUP-2" },
                },
                groups: new List<EBOOKING_SYS_GROUP>
                {
                    new EBOOKING_SYS_GROUP { pk = "GROUP-1", is_active = 1 },
                    new EBOOKING_SYS_GROUP { pk = "GROUP-2", is_active = 1 },
                    new EBOOKING_SYS_GROUP { pk = "GROUP-3", is_active = 0 },
                },
                permissionNames: new List<EBOOKING_SYS_GROUP_PERMISSION_NAME>
                {
                    new EBOOKING_SYS_GROUP_PERMISSION_NAME { group_pk = "GROUP-1", permission_name = "PERMISSION_SYSTEM" },
                    new EBOOKING_SYS_GROUP_PERMISSION_NAME { group_pk = "GROUP-1", permission_name = "PERMISSION_SYSTEM_USER" },
                    new EBOOKING_SYS_GROUP_PERMISSION_NAME { group_pk = "GROUP-2", permission_name = "PERMISSION_SYSTEM_GROUP" },
                    new EBOOKING_SYS_GROUP_PERMISSION_NAME { group_pk = "GROUP-3", permission_name = "PERMISSION_DASHBOARD" },
                });

            result.OrderBy(x => x).ToList().ShouldBe(new[]
            {
                "PERMISSION_SYSTEM",
                "PERMISSION_SYSTEM_USER",
            });
        }
    }
}
