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

        public static WHS_ORDER_ITEM CopyItem(EBOOKING_WHS_ORDER_ITEM source,string parentPk)
        {
            var target = new WHS_ORDER_ITEM
            {
                Id = 0,
                woi_parent_id = parentPk,
                woi_parent_table = "WHS"
            };

            CopySameNameProperties(source,target,AuditCopyProperties.Append(nameof(WHS_ORDER_ITEM.pk)).ToArray());

            // Item PK 与 EBooking Item PK 保持一致，
            // 后续 Submit 后修改 Item 时可直接按 PK 同步。
            target.pk = !string.IsNullOrWhiteSpace(source.pk)? source.pk: Guid.NewGuid().ToString();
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

        /// <summary>
        /// 将 EBooking Item 最新数据同步到已经存在的 WMS Item。
        /// 保留 WMS Item 自身 Id / PK / Parent 信息。
        /// </summary>
        public static void CopyItem(EBOOKING_WHS_ORDER_ITEM source,WHS_ORDER_ITEM target,string parentPk)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            var originalId = target.Id;
            var originalPk = target.pk;

            CopySameNameProperties(
                source,
                target,
                AuditCopyProperties
                    .Append(nameof(WHS_ORDER_ITEM.Id))
                    .Append(nameof(WHS_ORDER_ITEM.pk))
                    .Append(nameof(WHS_ORDER_ITEM.woi_parent_id))
                    .Append(nameof(WHS_ORDER_ITEM.woi_parent_table))
                    .ToArray());

            // 这些身份字段绝对不变
            target.Id = originalId;
            target.pk = originalPk;
            target.woi_parent_id = parentPk;
            target.woi_parent_table = "WHS";
        }
    }
}
