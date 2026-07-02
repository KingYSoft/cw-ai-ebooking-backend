using SjcEBooking.DomainService.Share.Po;
using System;
using System.Linq;
using System.Reflection;

namespace SjcEBooking.Application.WhsOrder
{
    public static class WhsOrderSubmitMapper
    {
        private static readonly string[] AuditCopyProperties =
        {
            "Id",
            "create_user",
            "last_modify_user",
            "CreationTime",
            "CreatorUserId",
            "LastModificationTime",
            "LastModifierUserId"
        };

        public static void CopyOrder(EBOOKING_WHS_ORDER source, WHS_ORDER target)
        {
            CopySameNameProperties(source, target, AuditCopyProperties);
            target.pk = source.pk;
        }

        public static WHS_ORDER_ITEM CopyItem(EBOOKING_WHS_ORDER_ITEM source, string parentPk)
        {
            var target = new WHS_ORDER_ITEM
            {
                Id = 0,
                pk = Guid.NewGuid().ToString(),
                woi_parent_id = parentPk,
                woi_parent_table = "WHS"
            };

            CopySameNameProperties(source, target, AuditCopyProperties.Append(nameof(WHS_ORDER_ITEM.pk)).ToArray());
            target.woi_parent_id = parentPk;
            target.woi_parent_table = "WHS";
            return target;
        }

        public static ADD_JOB_ADDRESS CopyAddress(ADD_JOB_ADDRESS source, string parentPk)
        {
            var target = new ADD_JOB_ADDRESS
            {
                Id = 0,
                pk = Guid.NewGuid().ToString(),
                add_parent_id = parentPk,
                add_parent_table_code = "WHS",
                add_is_active = 1
            };

            CopySameNameProperties(source, target, AuditCopyProperties.Append(nameof(ADD_JOB_ADDRESS.pk)).ToArray());
            target.add_parent_id = parentPk;
            target.add_parent_table_code = "WHS";
            target.add_is_active = 1;
            return target;
        }

        private static void CopySameNameProperties(object source, object target, params string[] ignoredProperties)
        {
            var ignored = ignoredProperties.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var targetProperties = target.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(x => x.CanWrite && !ignored.Contains(x.Name))
                .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var sourceProperty in source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!sourceProperty.CanRead ||
                    !targetProperties.TryGetValue(sourceProperty.Name, out var targetProperty) ||
                    !targetProperty.PropertyType.IsAssignableFrom(sourceProperty.PropertyType))
                {
                    continue;
                }

                targetProperty.SetValue(target, sourceProperty.GetValue(source));
            }
        }
    }
}
