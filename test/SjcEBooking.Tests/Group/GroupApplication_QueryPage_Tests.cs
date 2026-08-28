using SjcEBooking.Application.Common;
using SjcEBooking.Application.Group.Dto;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using System.Linq;
using Xunit;

namespace SjcEBooking.Tests.Group
{
    public class GroupApplication_QueryPage_Tests
    {
        [Fact]
        public void ApplyGroups_Should_Return_Active_Ebooking_Groups_With_Filter()
        {
            var groups = new[]
            {
                new EBOOKING_SYS_GROUP
                {
                    Id = 1,
                    code = "ebooking-admin",
                    desc = "Admin group",
                    is_admin = "Y",
                    is_active = 1,
                },
                new EBOOKING_SYS_GROUP
                {
                    Id = 2,
                    code = "ebooking-admin-inactive",
                    desc = "Inactive group",
                    is_admin = "N",
                    is_active = 0,
                },
                new EBOOKING_SYS_GROUP
                {
                    Id = 3,
                    code = "other",
                    desc = "Other group",
                    is_admin = "N",
                    is_active = 1,
                },
            }.AsQueryable();

            var result = EbookingSystemQuery.ApplyGroups(groups, new GroupQueryInput
            {
                filters =
                {
                    new GroupQueryInputDto { key = "code", op = "Contain", val = "ebooking-admin" },
                },
            }).ToList();

            result.Count.ShouldBe(1);
            result.Single().Id.ShouldBe(1);
        }
    }
}
