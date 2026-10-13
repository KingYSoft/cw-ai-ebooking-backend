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

        public static WHS_ORDER_ITEM CopyItem(
      EBOOKING_WHS_ORDER_ITEM source,
      string parentPk)
        {
            var target = new WHS_ORDER_ITEM
            {
                Id = 0,
                woi_parent_id = parentPk,
                woi_parent_table = "WHS"
            };


            CopySameNameProperties(
                source,
                target,
                AuditCopyProperties
                    .Append(nameof(WHS_ORDER_ITEM.pk))
                    .ToArray());


            target.pk =
                !string.IsNullOrWhiteSpace(source.pk)
                    ? source.pk
                    : Guid.NewGuid().ToString();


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
        public static void CopyItem(
      EBOOKING_WHS_ORDER_ITEM source,
      WHS_ORDER_ITEM target,
      string parentPk)
        {
            if (source == null || target == null)
            {
                return;
            }


            CopySameNameProperties(
                source,
                target,
                AuditCopyProperties
                    .Append(nameof(WHS_ORDER_ITEM.pk))
                    .Append(nameof(WHS_ORDER_ITEM.Id))
                    .Append(nameof(WHS_ORDER_ITEM.woi_parent_id))
                    .Append(nameof(WHS_ORDER_ITEM.woi_parent_table))
                    .ToArray());


            // 保持 WMS 关联关系
            target.woi_parent_id = parentPk;
            target.woi_parent_table = "WHS";


            // 保留原 PK
            // 不重新生成
        }

        public static void UpdateItem(EBOOKING_WHS_ORDER_ITEM source,WHS_ORDER_ITEM target,string parentPk)
        {
            if (source == null || target == null)
            {
                return;
            }

            CopySameNameProperties(
                source,
                target,
                AuditCopyProperties
                    .Append(nameof(WHS_ORDER_ITEM.pk))
                    .Append(nameof(WHS_ORDER_ITEM.Id))
                    .Append(nameof(WHS_ORDER_ITEM.woi_parent_id))
                    .Append(nameof(WHS_ORDER_ITEM.woi_parent_table))
                    .ToArray());

            target.woi_parent_id = parentPk;
            target.woi_parent_table = "WHS";
        }

        /// <summary>
        /// EBooking Unlock 后重新 Submit：
        /// 仅将 Portal 维护的 Shipping Order Header 同步到 WMS。
        ///
        /// 保留 WMS：
        /// Id / PK / 正式 SO Number / Shipment Status / Cancelled
        /// Carrier SO 及其关联字段
        /// WMS 审计字段
        /// 不修改 WMS Item 和 Address。
        /// </summary>
        public static void UpdateOrderForResubmit(EBOOKING_WHS_ORDER source,WHS_ORDER target)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (string.IsNullOrWhiteSpace(source.pk) ||
                string.IsNullOrWhiteSpace(target.pk) ||
                !string.Equals(
                    source.pk.Trim(),
                    target.pk.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "EBooking and WMS Shipping Order PK do not match.");
            }

            #region 1. Shipping Order Basic Information

            target.wso_transport_mode = source.wso_transport_mode;
            target.wso_shipment_type = source.wso_shipment_type;
            target.wso_booking_reference = source.wso_booking_reference;
            target.wso_trade_type = source.wso_trade_type;

            target.wso_po_number = source.wso_po_number;
            target.wso_supplier_booking = source.wso_supplier_booking;
            target.wso_booking_party = source.wso_booking_party;

            #endregion

            #region 2. Market / Warehouse

            target.wso_market_pk = source.wso_market_pk;
            target.wso_market = source.wso_market;
            target.wso_warehouse_pk = source.wso_warehouse_pk;

            #endregion

            #region 3. Goods Information

            target.wso_goods_description = source.wso_goods_description;
            target.wso_marks_nos = source.wso_marks_nos;

            target.wso_goods_value = source.wso_goods_value;
            target.wso_goods_value_currency = source.wso_goods_value_currency;

            target.wso_insurance_value = source.wso_insurance_value;
            target.wso_insurance_currency = source.wso_insurance_currency;

            target.wso_commodity = source.wso_commodity;

            #endregion

            #region 4. Shipping Terms

            target.wso_release_type = source.wso_release_type;
            target.wso_freight_terms = source.wso_freight_terms;
            target.wso_service_level = source.wso_service_level;
            target.wso_inco = source.wso_inco;
            target.wso_additional_terms = source.wso_additional_terms;

            #endregion

            #region 5. Packing Information

            target.wso_packing_mode = source.wso_packing_mode;
            target.wso_total_package_count = source.wso_total_package_count;
            target.wso_outer_packs = source.wso_outer_packs;
            target.wso_pack_type = source.wso_pack_type;
            target.wso_pack_type_desc = source.wso_pack_type_desc;

            target.wso_is_split = source.wso_is_split;

            #endregion

            #region 6. Weight / Volume

            target.wso_actual_volume = source.wso_actual_volume;
            target.wso_unit_of_volume = source.wso_unit_of_volume;

            target.wso_actual_weight = source.wso_actual_weight;
            target.wso_unit_of_weight = source.wso_unit_of_weight;

            target.wso_actual_chargeable = source.wso_actual_chargeable;
            target.wso_actual_chargeable_unit = source.wso_actual_chargeable_unit;

            target.wso_volume_weight = source.wso_volume_weight;
            target.wso_volume_weight_unit = source.wso_volume_weight_unit;
            target.wso_volume_factor = source.wso_volume_factor;

            #endregion

            #region 7. Cargo / Delivery Information

            target.wso_cargo_ready = source.wso_cargo_ready;
            target.wso_est_pickup = source.wso_est_pickup;
            target.wso_est_delivery = source.wso_est_delivery;
            target.wso_delivery_due_date = source.wso_delivery_due_date;

            target.wso_client_requested_eta = source.wso_client_requested_eta;

            // Delivery Mode 由 Portal 用户维护。
            target.wso_delivery_mode = source.wso_delivery_mode;

            #endregion

            #region 8. Origin / Destination

            target.wso_origin = source.wso_origin;
            target.wso_origin_name = source.wso_origin_name;

            target.wso_destination = source.wso_destination;
            target.wso_destination_name = source.wso_destination_name;

            target.wso_place_of_receipt = source.wso_place_of_receipt;
            target.wso_place_of_receipt_name = source.wso_place_of_receipt_name;

            #endregion

            #region 9. Warehouse / Factory

            target.wso_warehouse_location = source.wso_warehouse_location;
            target.factory_short_code = source.factory_short_code;

            #endregion

            #region 10. 不覆盖的字段

            // WMS 核心身份 / 状态
            // ----------------------------
            // Id
            // pk
            // wso_consign_no
            // wso_shipment_status
            // wso_is_cancelled
            // wso_ebooking_pk
            // wso_temp_number

            // WMS 内部业务字段
            // ----------------------------
            // wso_cargo_receipt
            // wso_house_bill
            // wso_so_confirm_date

            // Carrier SO 及其字段
            // ----------------------------
            // wso_so_number
            // wso_load_port
            // wso_load_port_name
            // wso_discharge_port
            // wso_discharge_port_name
            // wso_etd
            // wso_eta
            // wso_si_cut_off
            // wso_cfs_cut_off
            // wso_vgm_cut_off_date
            // wso_doc_cut_off_date
            // wso_port_cargo_cut_off_date
            // wso_intended_vessel
            // wso_place_of_delivery
            // wso_place_of_delivery_name

            // 审计字段
            // ----------------------------
            // create_user
            // last_modify_user
            // CreationTime
            // CreatorUserId
            // LastModificationTime
            // LastModifierUserId

            #endregion
        }

    }
}
