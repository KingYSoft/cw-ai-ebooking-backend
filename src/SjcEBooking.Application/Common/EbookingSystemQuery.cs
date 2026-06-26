using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.Group.Dto;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SjcEBooking.Application.Common
{
    public static class EbookingSystemQuery
    {
        private static readonly HashSet<string> UserAllowedKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "id",
            "pk",
            "login_name",
            "full_name",
            "email_address",
            "mobile_phone",
            "can_login",
            "is_admin",
            "is_active",
        };

        private static readonly HashSet<string> GroupAllowedKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "id",
            "pk",
            "code",
            "desc",
            "is_admin",
            "is_active",
        };

        public static IQueryable<EBOOKING_SYS_USER> ApplyUsers(IQueryable<EBOOKING_SYS_USER> query, UserQueryInput input)
        {
            input ??= new UserQueryInput();
            input.filters ??= new List<UserQueryInputDto>();

            var filters = input.filters.Select(x => new QueryFilterDto
            {
                key = x.key,
                op = x.op,
                val = x.val,
            }).ToList();

            return query.Where(x => x.is_active == 1).ApplyFilters(filters, UserAllowedKeys);
        }

        public static IQueryable<EBOOKING_SYS_GROUP> ApplyGroups(IQueryable<EBOOKING_SYS_GROUP> query, GroupQueryInput input)
        {
            input ??= new GroupQueryInput();
            input.filters ??= new List<GroupQueryInputDto>();

            var filters = input.filters.Select(x => new QueryFilterDto
            {
                key = x.key,
                op = x.op,
                val = x.val,
            }).ToList();

            return query.Where(x => x.is_active == 1).ApplyFilters(filters, GroupAllowedKeys);
        }
    }
}
