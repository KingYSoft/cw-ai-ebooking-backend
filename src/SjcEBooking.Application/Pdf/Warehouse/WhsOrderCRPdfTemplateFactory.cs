using Abp.Timing;
using Facade;
using Sjc.Application.Pdf.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Sjc.Application.Pdf.Warehouse
{
    internal static class WhsOrderCRPdfTemplateFactory
    {
        private const string InboundParentTable = "WHS_IBD";
        private const string InboundReceivedStatus = "Received";
        private const string ParentTable = "WSO";
        private const string ShipperType = "SHIPPER";
        private const string ConsigneeType = "CONSIGNEE";
        private const string NotifyPartyType = "NOTIFY_PARTY";
        private const string SecondNotifyPartyType = "SECOND_NOTIFY_PARTY";
        public static WhsOrderCRPdfOutput Build(
                    EBOOKING_WHS_ORDER order,
                    IRepositoryService _repositoryService,
                    IEnumerable<WHS_ORDER_CONTAINER> orderContainers = null,
                    IEnumerable<EBOOKING_WHS_ORDER_ITEM> orderItems = null)
        {
            if (order == null)
                throw new AppException("WHS Order can not be empty.");

            if (string.IsNullOrWhiteSpace(order.pk))
                throw new AppException("WHS Order PK can not be empty.");

            var orderPk = order.pk.Trim();

            #region Party Address 查询（复用 PDF_WHS_000002）

            if (_repositoryService == null)
                throw new ArgumentNullException(nameof(_repositoryService));

            var addresses = _repositoryService.EbookingWhsOrderAddressRepository
                .GetAllReadonly()
                .Where(x =>
                    x.wso_order_pk == orderPk &&
                    x.wso_is_active == 1)
                .OrderBy(x => x.Id)
                .ToList();

            var shipper = GetLatestAddress(addresses, ShipperType);

            var consignee = GetLatestAddress(addresses, ConsigneeType);

            var notifyParty = GetLatestAddress(addresses, NotifyPartyType);

            var alsoNotifyParty = GetLatestAddress(
                addresses,
                SecondNotifyPartyType);

            if (alsoNotifyParty == null)
            {
                alsoNotifyParty = GetLatestAddress(addresses, "2ND_NOTIFY_PARTY");
            }

            #endregion

            #region 1. 查询 SO 关联的 Inbound Items

            var inboundItems = _repositoryService.WhsInboundItemRepository
                .GetAllReadonly()
                .Where(x =>
                    x.parent_table == InboundParentTable &&
                    x.whs_order_pk == orderPk)
                .OrderBy(x => x.Id)
                .ToList();

            if (!inboundItems.Any())
            {
                throw new AppException(
                    $"No inbound records found for WHS Order [{order.wso_consign_no}].");
            }

            var inboundPks = inboundItems
                .Where(x => !string.IsNullOrWhiteSpace(x.parent_id))
                .Select(x => x.parent_id.Trim())
                .Distinct()
                .ToList();

            if (!inboundPks.Any())
            {
                throw new AppException(
                    $"No valid inbound references found for WHS Order [{order.wso_consign_no}].");
            }

            #endregion

            #region 2. 查询 Received Inbound

            var receivedInbounds = _repositoryService.WhsInboundRepository
                .GetAllReadonly()
                .Where(x =>
                    inboundPks.Contains(x.pk) &&
                    x.status == InboundReceivedStatus)
                .OrderBy(x => x.entry_date)
                .ThenBy(x => x.Id)
                .ToList();

            if (!receivedInbounds.Any())
            {
                throw new AppException(
                    $"No Received Inbound found for WHS Order [{order.wso_consign_no}].");
            }

            var receivedInboundMap = receivedInbounds
                .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                .GroupBy(
                    x => x.pk.Trim(),
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    x => x.Key,
                    x => x.First(),
                    StringComparer.OrdinalIgnoreCase);

            var receivedItems = inboundItems
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x.parent_id) &&
                    receivedInboundMap.ContainsKey(x.parent_id.Trim()))
                .OrderBy(x => x.Id)
                .ToList();

            if (!receivedItems.Any())
            {
                throw new AppException(
                    $"No received cargo items found for WHS Order [{order.wso_consign_no}].");
            }

            #endregion

            #region 查询订单明细关联

            var orderItemMap = (orderItems ?? Enumerable.Empty<EBOOKING_WHS_ORDER_ITEM>())
                .Where(x => x != null && !string.IsNullOrWhiteSpace(x.pk))
                .GroupBy(x => x.pk.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            #endregion

            #region 3. 构建 Inbound 汇总

            var inboundRows = new List<WhsOrderCRInboundOutput>();

            foreach (var inbound in receivedInbounds)
            {
                var currentItems = receivedItems
                    .Where(x => string.Equals(
                        x.parent_id?.Trim(),
                        inbound.pk?.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (!currentItems.Any())
                    continue;

                inboundRows.Add(new WhsOrderCRInboundOutput
                {
                    InboundPk = inbound.pk,

                    SystemReceiptNumber = inbound.sys_receipt_number,

                    // 已确认：Cargo Receipt No = goods_receipt_number
                    CargoReceiptNo = inbound.goods_receipt_number,

                    DateCargoReceived = FormatDate(inbound.entry_date),

                    TruckNumber = inbound.truck_number,

                    Factory = inbound.factory_name,

                    AgentCode = inbound.agent_code,

                    Remarks = inbound.remarks,

                    ItemCount = currentItems.Count,

                    TotalPackages = currentItems.Sum(
                        x => ToDecimal(x.quantity)),

                    TotalGrossWeight = currentItems.Sum(
                        x => ToDecimal(x.weight)),

                    TotalMeasurement = currentItems.Sum(
                        x => ToDecimal(x.actual_cbm))
                });
            }

            if (!inboundRows.Any())
            {
                throw new AppException(
                    $"No valid received inbound records for WHS Order [{order.wso_consign_no}].");
            }

            #endregion

            #region 构建 CargoRows

            var cargoRows = receivedItems
                .Select(item =>
                {
                    EBOOKING_WHS_ORDER_ITEM orderItem = null;

                    if (!string.IsNullOrWhiteSpace(item.whs_order_item_pk))
                    {
                        orderItemMap.TryGetValue(item.whs_order_item_pk.Trim(),out orderItem);
                    }

                    return new WhsOrderCRItemOutput
                    {
                        // 优先使用实际 Inbound 的 Market
                        Market = !string.IsNullOrWhiteSpace(item.whs_market)
                            ? item.whs_market
                            : orderItem?.woi_market,

                        // 使用订单明细中的 Packing List Number
                        PackingListNumber = orderItem?.woi_packlist_no,

                        ItemCode = item.item_number,

                        // 实际收货数量
                        Quantity = item.quantity ?? 0m,

                        Description = item.item_desc,

                        GrossWeight = item.weight ?? 0m,

                        Measurement = item.actual_cbm ?? 0m
                    };
                })
                .ToList();

            #endregion

            #region 5. 汇总实际收货数据

            var totalPackages = cargoRows.Sum(x => x.Quantity);

            var totalGrossWeight = cargoRows.Sum(x => x.GrossWeight);

            var totalMeasurement = cargoRows.Sum(x => x.Measurement);

            #endregion

            #region 6. 构建 ContainerRows

            var containerRows = (orderContainers ??  Enumerable.Empty<WHS_ORDER_CONTAINER>())
                .Where(x =>
                    x != null &&
                    x.whs_order_pk == orderPk &&
                    x.is_cancel == 0)
                .OrderBy(x => x.Id)
                .Select(x => new WhsOrderCRContainerOutput
                {
                    ContainerNumber = x.container_number,

                    SealNumber = x.seal_number,

                    ContainerType = x.container_type
                })
                .ToList();

            var containerSummary = string.Join(
                "; ",
                containerRows.Select(x =>
                {
                    var parts = new List<string>();

                    if (!string.IsNullOrWhiteSpace(x.ContainerNumber))
                        parts.Add(x.ContainerNumber);

                    if (!string.IsNullOrWhiteSpace(x.SealNumber))
                        parts.Add("Seal: " + x.SealNumber);

                    if (!string.IsNullOrWhiteSpace(x.ContainerType))
                        parts.Add(x.ContainerType);

                    return string.Join(" / ", parts);
                })
                .Where(x => !string.IsNullOrWhiteSpace(x)));

            #endregion

            #region 7. Inbound Header 多值字段

            string JoinDistinct(IEnumerable<string> values)
            {
                return string.Join(
                    ", ",
                    values
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase));
            }

            //var cargoReceiptNos = JoinDistinct(inboundRows.Select(x => x.CargoReceiptNo));

            var cargoReceiptNos = order.wso_consign_no;


            var receivedDates = JoinDistinct(
                inboundRows.Select(x => x.DateCargoReceived));

            #endregion

            #region 8. WHS_ORDER 运输字段

            var origin = GetDisplayValue(
                order.wso_origin_name,
                order.wso_origin);

            var placeOfReceipt = GetDisplayValue(
                order.wso_place_of_receipt_name,
                order.wso_place_of_receipt);

            var portOfLoading = GetDisplayValue(
                order.wso_load_port_name,
                order.wso_load_port);

            var portOfDischarge = GetDisplayValue(
                order.wso_discharge_port_name,
                order.wso_discharge_port);

            var placeOfDelivery = GetDisplayValue(
                order.wso_place_of_delivery_name,
                order.wso_place_of_delivery);

            #endregion

            #region 9. 返回 PDF DTO

            return new WhsOrderCRPdfOutput
            {
                CompanyName = "SJ CLEMENGER INTERNATIONAL FREIGHT (VIETNAM) COMPANY LTD",

                // 当前提供的实体没有确认对应的 Documentation No.
                DocumentationNo = string.Empty,

                CargoReceiptNo = cargoReceiptNos,

                ExportReference = order.wso_booking_reference,

                // WHS_ORDER 本身没有完整的 Party 地址资料
                Shipper = ConvertParty(shipper),

                Consignee = ConvertParty(consignee),

                NotifyParty = ConvertParty(notifyParty),

                AlsoNotifyParty = ConvertParty(alsoNotifyParty),

                OriginOfGoods = origin,

                Origin = origin,

                VesselVoyage = order.wso_intended_vessel,

                PreCarriageBy = string.Empty,

                TypeOfMovement = order.wso_delivery_mode,

                PlaceOfReceipt = placeOfReceipt,

                PortOfLoading = portOfLoading,

                DateCargoReceived = receivedDates,

                DateLadenOnBoard = string.Empty,

                PortOfDischarge = portOfDischarge,

                PlaceOfDelivery = placeOfDelivery,

                LoadingPierTerminal = string.Empty,

                ContainerRows = containerRows,

                ContainerSummary = containerSummary,

                CargoRows = cargoRows,

                TotalPackages = Math.Round(
                    totalPackages,
                    2,
                    MidpointRounding.AwayFromZero),

                TotalGrossWeight = Math.Round(
                    totalGrossWeight,
                    3,
                    MidpointRounding.AwayFromZero),

                TotalMeasurement = Math.Round(
                    totalMeasurement,
                    3,
                    MidpointRounding.AwayFromZero),

                IssueDate = Clock.Now.ToString(
                    "dd MMM yyyy",
                    CultureInfo.InvariantCulture)
            };

            #endregion
        }

        #region Helpers

        private static string GetDisplayValue(
            string name,
            string code)
        {
            if (!string.IsNullOrWhiteSpace(name))
                return name.Trim();

            return code?.Trim() ?? string.Empty;
        }

        private static decimal ToDecimal(object value)
        {
            if (value == null)
                return 0m;

            try
            {
                return Convert.ToDecimal(
                    value,
                    CultureInfo.InvariantCulture);
            }
            catch
            {
                return 0m;
            }
        }

        private static string FormatDate(object value)
        {
            if (value == null)
                return string.Empty;

            try
            {
                return Convert.ToDateTime(value).ToString(
                    "dd MMM yyyy",
                    CultureInfo.InvariantCulture);
            }
            catch
            {
                return value.ToString();
            }
        }


        #region Party Address Helpers

        private static EBOOKING_WHS_ORDER_ADDRESS GetLatestAddress(IEnumerable<EBOOKING_WHS_ORDER_ADDRESS> addresses, string addressType)
        {
            if (addresses == null ||
                string.IsNullOrWhiteSpace(addressType))
                return null;

            return addresses
                .Where(x =>
                    string.Equals(
                        x.wso_address_type?.Trim(),
                        addressType,
                        StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();
        }

        private static WhsOrderCRPartyOutput ConvertParty(EBOOKING_WHS_ORDER_ADDRESS source)
        {
            if (source == null)
                return null;

            var address = FirstNotEmpty(
                source.wso_address_desc,
                JoinAddress(
                    source.wso_address1,
                    source.wso_address2,
                    source.wso_address3,
                    source.wso_state,
                    source.wso_postal_code,
                    source.wso_country_code));

            return new WhsOrderCRPartyOutput
            {
                Name = source.wso_name,

                Address = address,

                Contact = FirstNotEmpty(
                    source.wso_contact,
                    source.wso_attn),

                Telephone = source.wso_tel,

                Mobile = source.wso_mobile,

                Email = source.wso_email,

                Fax = source.wso_fax
            };
        }

        private static string JoinAddress(params string[] values)
        {
            return string.Join(
                Environment.NewLine,
                values.Where(x =>
                    !string.IsNullOrWhiteSpace(x)));
        }

        private static string FirstNotEmpty(params string[] values)
        {
            return values?
                .FirstOrDefault(x =>
                    !string.IsNullOrWhiteSpace(x))
                ?.Trim() ?? string.Empty;
        }

        #endregion

        #endregion
    }
}