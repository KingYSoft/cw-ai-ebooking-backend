using SjcEBooking.Application.Common;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using System.Linq;
using Xunit;

namespace SjcEBooking.Tests.User
{
    public class UserApplication_QueryPage_Tests
    {
        [Fact]
        public void ApplyUsers_Should_Return_Active_Ebooking_Users_With_Filter()
        {
            var users = new[]
            {
                new EBOOKING_SYS_USER
                {
                    Id = 1,
                    is_active = 1,
                    can_login = 1,
                    is_admin = 0,
                    login_name = "ebooking-alpha",
                    full_name = "Alpha User",
                    email_address = "alpha@example.com",
                    mobile_phone = "13800000001",
                },
                new EBOOKING_SYS_USER
                {
                    Id = 2,
                    is_active = 0,
                    can_login = 1,
                    is_admin = 0,
                    login_name = "ebooking-alpha-inactive",
                    full_name = "Inactive User",
                    email_address = "inactive@example.com",
                    mobile_phone = "13800000002",
                },
                new EBOOKING_SYS_USER
                {
                    Id = 3,
                    is_active = 1,
                    can_login = 1,
                    is_admin = 0,
                    login_name = "other",
                    full_name = "Other User",
                    email_address = "other@example.com",
                    mobile_phone = "13800000003",
                },
            }.AsQueryable();

            var result = EbookingSystemQuery.ApplyUsers(users, new UserQueryInput
            {
                filters =
                {
                    new UserQueryInputDto { key = "login_name", op = "Contain", val = "ebooking-alpha" },
                },
            }).ToList();

            result.Count.ShouldBe(1);
            result.Single().Id.ShouldBe(1);
        }
    }
}
