using System;
using System.Collections.Generic;
using System.Linq;
using Facade;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.User.helpers
{
    ///<summary>用户三种业务组绑定的精确替换与历史兼容校验。</summary>
    public static class UserPartyGroupBindingHelper
    {
        ///<summary>计算最终组标识；未提交的类型保留，新增停用组拒绝，历史未变更空配置允许保存。</summary>
        public static HashSet<string> Build(EBOOKING_SYS_USER user, UserSaveInput input,
            IEnumerable<EBOOKING_SYS_USER_PARTY_GROUP> existing,
            IReadOnlyDictionary<string, EBOOKING_PARTY_GROUP> groups)
        {
            var current = existing.Select(x => x.group_pk).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var final = new HashSet<string>(current, StringComparer.OrdinalIgnoreCase);
            var role = input.role_type;
            if (!new[] { "AGENT", "CONSIGNEE", "SHIPPER" }.Contains(role))
            {
                if (user != null && string.IsNullOrWhiteSpace(role) && string.IsNullOrWhiteSpace(user.role_type)
                    && input.agent_group_pks == null && input.consignee_group_pks == null && input.shipper_group_pks == null)
                    return final;
                throw new AppException("A valid user role type is required.");
            }
            foreach (var entry in new[] { ("AGENT", input.agent_group_pks), ("CONSIGNEE", input.consignee_group_pks), ("SHIPPER", input.shipper_group_pks) })
            {
                if (entry.Item2 == null) continue;
                final.RemoveWhere(pk => groups.TryGetValue(pk, out var group) && group.role_type == entry.Item1);
                foreach (var value in entry.Item2)
                {
                    var pk = value?.Trim();
                    if (string.IsNullOrEmpty(pk) || !groups.TryGetValue(pk, out var group) || group.role_type != entry.Item1)
                        throw new AppException("A selected business group does not exist or belongs to another tab.");
                    if (group.is_active != 1 && !current.Contains(pk))
                        throw new AppException("Inactive business groups cannot be added.");
                    final.Add(group.pk);
                }
            }
            var changed = !current.SetEquals(final) || user == null || !string.Equals(user.role_type?.Trim(), role, StringComparison.OrdinalIgnoreCase);
            if (changed && !final.Any(pk => groups.TryGetValue(pk, out var group) && group.role_type == role && group.is_active == 1))
                throw new AppException("Select at least one active business group for the current role.");
            return final;
        }
    }
}
