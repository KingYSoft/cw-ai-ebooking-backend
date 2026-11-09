using Abp.Timing;
using Facade;
using Sjc.Application.Pdf.Dto;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sjc.Application.Pdf.Warehouse
{
    internal static class WhsOrderSIPdfTemplateFactory
    {
        private const string ParentTable = "WSO";
        private const string ShipperType = "SHIPPER";
        private const string ConsigneeType = "CONSIGNEE";
        private const string NotifyPartyType = "NOTIFY_PARTY";

        public static WhsOrderSIPdfOutput Build(IRepositoryService repositoryService, EBOOKING_WHS_ORDER order, UserSessionInfoDto session)
        {
            if (repositoryService == null)
                throw new ArgumentNullException(nameof(repositoryService));

            if (order == null)
                throw new AppException("WHS Order can not be empty.");

            if (string.IsNullOrWhiteSpace(order.pk))
                throw new AppException("WHS Order PK can not be empty.");

            var orderPk = order.pk.Trim();

            #region 1. 查询订单明细

            var items = repositoryService.EbookingWhsOrderItemRepository
                .GetAllReadonly()
                .Where(x =>
                    x.woi_parent_id == orderPk &&
                    x.woi_parent_table == ParentTable)
                .OrderBy(x => x.Id)
                .ToList();

            #endregion

            #region 2. 查询地址

            var addresses = repositoryService.EbookingWhsOrderAddressRepository
                .GetAllReadonly()
                .Where(x =>
                    x.wso_order_pk == orderPk &&
                    x.wso_is_active == 1)
                .OrderBy(x => x.Id)
                .ToList();

            var shipper = GetLatestAddress(
                addresses, ShipperType);

            var consignee = GetLatestAddress(
                addresses, ConsigneeType);

            var notifyParty = GetLatestAddress(
                addresses, NotifyPartyType);

            // 以下两种地址类型需要根据实际业务数据判断。
            var informationContact = GetLatestAddress(
                addresses, "INFORMATION_CONTACT");

            var secondNotifyParty = GetLatestAddress(
                addresses, "SECOND_NOTIFY_PARTY");

            if (secondNotifyParty == null)
            {
                secondNotifyParty = GetLatestAddress(
                    addresses, "2ND_NOTIFY_PARTY");
            }

            #endregion

            #region 3. 查询 Container

            var containers = repositoryService
    .WhsOrderContainerRepository
    .GetAllReadonly()
    .Where(x =>
        x.whs_order_pk == orderPk &&
        x.is_cancel == 0)
    .OrderBy(x => x.Id)
    .ToList();

            var containerRows = containers.Select(x =>
                new WhsOrderSIContainerOutput
                {
                    ContainerNumber = x.container_number,
                    SealNumber = x.seal_number,
                    ContainerSealNo = JoinText(
                        x.container_number,
                        x.seal_number,
                        " / "),
                    ContainerType = x.container_type
                }).ToList();

            #endregion

            #region 4. 查询 Carrier SO

            // WHS_ORDER -> WHS_CARRIER_SO_MAPPING
            var carrierMapping = repositoryService
                .WhsCarrierSoMappingRepository
                .GetAllReadonly()
                .Where(x => x.whs_order_pk == orderPk)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            var carrierSo = carrierMapping == null
                ? null
                : repositoryService.WhsCarrierSoRepository
                    .GetAllReadonly()
                    .FirstOrDefault(x =>
                        x.pk == carrierMapping.carrier_so_pk);

            #endregion

            #region 5. Vessel / Voyage

            // Carrier SO 中已有 vessel / voyage 字段。
            var feederName = carrierSo?.vessel;
            var feederVoyage = carrierSo?.voyage;


            var motherVessel = string.Empty;
            var motherVoyage = string.Empty;

            // Mother Voyage：通过 SO Number 关联 WHS_CARRIER_SO
            var motherCarrierSo = string.IsNullOrWhiteSpace(order.wso_so_number)
                ? null
                : repositoryService.WhsCarrierSoRepository
                    .GetAllReadonly()
                    .Where(x => x.carrier_so_number == order.wso_so_number)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefault();

            if (motherCarrierSo!=null)
            {
                 motherVessel = motherCarrierSo.vessel;
                 motherVoyage = motherCarrierSo?.voyage;
            }
          

            #endregion

            #region 6. 构建货物明细

            // Item 的 Goods Description：woi_item 去重并换行
            var goodsDescription = JoinDistinctLines(
                items.Select(x => x.woi_item));

            // HS Code：woi_hs_code 去重并换行
            var hsCodes = JoinDistinctLines(
                items.Select(x => x.woi_hs_code));

            // Market Group：取订单主表
            var marketGroup = order.wso_market;

            // Cargo 明细：只负责包装、重量、体积
            var cargoRows = items.Select(item =>
            {
                var packageCount = ToDecimal(item.woi_outer_pack);

                var grossWeight = ToDecimal(item.woi_gross_wt);

                var netWeight = ToDecimal(item.woi_net_wt);

                var measurement = ToDecimal(item.woi_volume);

                var packageKind = JoinText(
                    packageCount > 0
                        ? packageCount.ToString("0.##")
                        : null,
                    item.woi_outpack_unit,
                    " ");

                return new WhsOrderSICargoRowOutput
                {
                    PackageKind = packageKind,

                    Packages = packageCount,

                    GrossWeight = Math.Round(grossWeight, 2, MidpointRounding.AwayFromZero),

                    NetWeight = Math.Round(netWeight, 2, MidpointRounding.AwayFromZero),

                    Measurement = Math.Round(measurement, 3, MidpointRounding.AwayFromZero)
                };
            }).ToList();

            #endregion

            #region 7. 汇总

            var totalPackages = items.Sum(
                x => ToDecimal(x.woi_outer_pack));

            var totalGrossWeight = items.Sum(
                x => ToDecimal(x.woi_gross_wt));

            var totalNetWeight = items.Sum(
                x => ToDecimal(x.woi_net_wt));

            var totalMeasurement = items.Sum(
                x => ToDecimal(x.woi_volume));

            #endregion

            #region 8. Bill of Lading Type

            var blType = order.wso_release_type?.Trim();

            #endregion

            #region 10. 构建 PDF Model

            return new WhsOrderSIPdfOutput
            {
                Country = "VIETNAM",

                Date = Clock.Now.ToString("yyyy/MM/dd"),

                Attn = order.wso_booking_party,

                BookingNo = order.wso_booking_reference,

                BillOfLadingType = blType,

                IsNegotiable = IsSelected(blType, "NEGOTIABLE"),
                IsSeaway = IsSelected(blType, "SEAWAY"),
                IsWeb = IsSelected(blType, "WEB"),

                Shipper = ConvertAddress(shipper),

                Consignee = ConvertAddress(consignee),

                NotifyParty = ConvertAddress(notifyParty),

                InformationContact =
                    ConvertAddress(informationContact),

                SecondNotifyParty =
                    ConvertAddress(secondNotifyParty),

                // 该字段目前没有确认的数据库来源。
                InformationRequirement = string.Empty,

                FeederName = feederName,
                FeederVoyage = feederVoyage,

                MotherVessel = motherVessel,
                MotherVoyage = motherVoyage,

                PortOfLoading = FirstNotEmpty(
                    order.wso_load_port_name,
                    order.wso_load_port),

                PortOfDischarge = FirstNotEmpty(
                    order.wso_discharge_port_name,
                    order.wso_discharge_port),

                PlaceOfReceipt = FirstNotEmpty(
                    order.wso_place_of_receipt_name,
                    order.wso_place_of_receipt),

                PlaceOfDelivery = FirstNotEmpty(
                    order.wso_place_of_delivery_name,
                    order.wso_place_of_delivery),

                ExportLicenceNo = string.Empty,

                // Shipping Marks：订单主表
                ShippingMarks = order.wso_marks_nos,

                // Goods Description：Item 的 woi_item 去重后换行
                GoodsDescription = goodsDescription,

                // Market Group：订单主表
                MarketGroup = marketGroup,

                // HS Codes：Item 的 woi_hs_code 去重后换行
                HsCodes = hsCodes,

                // Container 独立数据
                ContainerRows = containerRows,

                // Item 独立数据
                CargoRows = cargoRows,

                TotalPackages = Math.Round(totalPackages, 2, MidpointRounding.AwayFromZero),

                TotalGrossWeight = Math.Round(totalGrossWeight, 2, MidpointRounding.AwayFromZero),

                TotalNetWeight = Math.Round(totalNetWeight, 2, MidpointRounding.AwayFromZero),

                TotalMeasurement = Math.Round(totalMeasurement, 3, MidpointRounding.AwayFromZero),

                PaymentTerms = order.wso_freight_terms,

                PrepaidAt = string.Empty,

                IssuingLocation = string.Empty,

                IssuingDate = Clock.Now.ToString("yyyy/MM/dd"),

                DraftBillOfLadingDeliver = string.Empty,

                ReeferTemperature = string.Empty,

                ReeferHumidity = string.Empty,

                OtherRequirement = order.wso_additional_terms
            };

            #endregion
        }

        #region Address Helpers

        private static EBOOKING_WHS_ORDER_ADDRESS GetLatestAddress(IEnumerable<EBOOKING_WHS_ORDER_ADDRESS> addresses,string addressType)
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

        private static WhsOrderSIPartyOutput ConvertAddress(
            EBOOKING_WHS_ORDER_ADDRESS source)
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

            return new WhsOrderSIPartyOutput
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
                    !string.IsNullOrWhiteSpace(x))
            );
        }

        #endregion

        #region Common Helpers

        private static string FirstNotEmpty(params string[] values)
        {
            return values?
                .FirstOrDefault(x =>
                    !string.IsNullOrWhiteSpace(x))
                ?.Trim() ?? string.Empty;
        }

        private static string JoinText(
            string first,
            string second,
            string separator)
        {
            var values = new[] { first, second }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return string.Join(separator, values);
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

        private static bool IsSelected(string value, string option)
        {
            return string.Equals(
                value?.Trim(),
                option,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 去重并按换行符拼接
        /// 保留原始顺序，不区分大小写
        /// </summary>
        private static string JoinDistinctLines(IEnumerable<string> values)
        {
            if (values == null)
                return string.Empty;

            var result = values
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return string.Join(Environment.NewLine, result);
        }

        #endregion
    }
}