using Facade;
using Sjc.Application.Pdf.Dto;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Sjc.Application.Pdf.Warehouse
{
    internal static class WhsDiOrderPdfTemplateFactory
    {
        private const string ParentTable = "WSO";
        private const string ShipperType = "SHIPPER";
        private const string ConsigneeType = "CONSIGNEE";
        private const string NotifyPartyType = "NOTIFY_PARTY";
        private const string FactoryType = "FACTORY";
        private const string DefaultLogoFileName = "PDF_SHP_000003.png";

        public static WhsDiOrderPdfOutput Build(IRepositoryService repositoryService, EBOOKING_WHS_ORDER order, UserSessionInfoDto session, string contentRootPath)
        {
            if (repositoryService == null)
                throw new ArgumentNullException(nameof(repositoryService));

            if (order == null || string.IsNullOrWhiteSpace(order.pk))
                throw new AppException("WHS Order can not be empty.");

            var orderPk = order.pk.Trim();

            // 1. 查询订单地址：DI 模板的 Factory 地址也保存在 WHS_ORDER_ADDRESS。
            var addresses = repositoryService.EbookingWhsOrderAddressRepository
                .GetAllReadonly()
                .Where(x => x.wso_order_pk == orderPk && x.wso_is_active == 1)
                .OrderByDescending(x => x.Id)
                .ToList();

            var shipper = GetLatestAddress(addresses, ShipperType);
            var consignee = GetLatestAddress(addresses, ConsigneeType);
            var notifyParty = GetLatestAddress(addresses, NotifyPartyType);
            var factoryAddress = GetLatestAddress(addresses, FactoryType);

            // 2. 查询订单明细。
            var orderItems = repositoryService.WhsOrderItemRepository
                .GetAllReadonly()
                .Where(x => x.woi_parent_id == orderPk && x.woi_parent_table == ParentTable)
                .OrderBy(x => x.Id)
                .ToList();

            // 3. 查询 Carrier SO，优先使用正式 Mapping，兼容旧的 SO Number 关联方式。
            var carrierMapping = repositoryService.WhsCarrierSoMappingRepository
                .GetAllReadonly()
                .Where(x => x.whs_order_pk == orderPk)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            var carrierSo = carrierMapping == null
                ? null
                : repositoryService.WhsCarrierSoRepository
                    .GetAllReadonly()
                    .FirstOrDefault(x => x.pk == carrierMapping.carrier_so_pk);

            if (carrierSo == null && !string.IsNullOrWhiteSpace(order.wso_so_number))
            {
                carrierSo = repositoryService.WhsCarrierSoRepository
                    .GetAllReadonly()
                    .Where(x => x.carrier_so_number == order.wso_so_number)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefault();
            }

            var items = orderItems.Select(item =>
            {
                var cartons = ToDecimal(item.woi_outer_pack);
                var pieces = ToDecimal(item.woi_pieces);
                var grossWeight = ToDecimal(item.woi_gross_wt);
                var cbm = ToDecimal(item.woi_volume);

                return new WhsDiOrderItemOutput
                {
                    PoNo = item.woi_po_number,

                    // 当前 WHS_ORDER_ITEM 没有独立 Style / SKU / Origin / Dimension 字段。
                    // 这些属性先保留空值，避免将不确定字段错误映射。
                    StyleNo = string.Empty,
                    SkuNo = string.Empty,
                    CountryOfOrigin = string.Empty,
                    Dimensions = string.Empty,

                    InnerPack = FormatNumber(item.woi_inner_pack),
                    MasterPack = FormatNumber(item.woi_outer_pack),
                    GoodsDescription = item.woi_desc,
                    Cartons = cartons,

                    DeliveryDate = order.wso_delivery_due_date,
                    Vendor = item.woi_seller,
                    ItemNo = item.woi_item,
                    Description = item.woi_desc,

                    PiecesPerCarton = cartons > 0 ? pieces / cartons : 0m,
                    CbmPerCarton = cartons > 0 ? cbm / cartons : 0m,
                    TotalPieces = pieces,
                    TotalCbm = cbm,
                    KgPerCarton = cartons > 0 ? grossWeight / cartons : 0m,
                    TotalKgs = grossWeight,

                    HarmonizedCode = item.woi_hs_code,
                    //CustomerCode = order.wso_customer_code,
                    //CustomerName = order.wso_customer_name,
                    SerialNumber = string.Empty
                };
            }).ToList();

            var vesselVoyage = JoinText(
                order.wso_intended_vessel,
                carrierSo?.voyage,
                " ");

            return new WhsDiOrderPdfOutput
            {
                LogoDataUri = GetBranchLogoDataUri(
                    repositoryService,
                    session,
                    contentRootPath),

                CompanyName = "SJ Clemenger International Freight",
                FactoryName = FirstNotEmpty(factoryAddress?.wso_name, order.factory_short_code),
                ItemNo = items.Select(x => x.ItemNo)
                    .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)),

                //OcNo = order.wso_oc_number,

                // DI 样张中的 REF NO 尚未确认对应字段。
                // 当前暂用 Booking Reference；如业务定义不同，只需调整此映射。
                RefNo = order.wso_booking_reference,

                // 当前实体没有独立 SJ Ref 字段。
                SjRefNo = order.wso_consign_no,

                ShipperName = shipper?.wso_name,
                ShipperAddress = GetAddressText(shipper),
                ShipperEmail = shipper?.wso_email,
                ShipperTel = shipper?.wso_tel,

                ConsigneeName = consignee?.wso_name,
                ConsigneeAddress = GetAddressText(consignee),

                //CustomerCode = order.wso_customer_code,
                //CustomerName = order.wso_customer_name,

                FactoryAddress = GetAddressText(factoryAddress),

                NotifyParty = FormatParty(notifyParty),
                FreightTerm = order.wso_freight_terms,
                Trucker = string.Empty,

                VesselVoyage = vesselVoyage,
                ETD = order.wso_etd,
                MattelSONo = order.wso_consign_no,
                PortOfLoading = FirstNotEmpty(order.wso_load_port_name, order.wso_load_port),
                PortOfDischarge = FirstNotEmpty(order.wso_discharge_port_name, order.wso_discharge_port),
                PlaceOfDelivery = FirstNotEmpty(order.wso_place_of_delivery_name, order.wso_place_of_delivery),

                Items = items,

                TotalCtns = items.Sum(x => x.Cartons),
                TotalPieces = items.Sum(x => x.TotalPieces),
                TotalKgs = items.Sum(x => x.TotalKgs),
                TotalCbm = items.Sum(x => x.TotalCbm),

                SwpmText = "NO SWPM",

                // 仓库底部信息在当前提供的 WHS_ORDER / ITEM / ADDRESS 实体中没有对应字段。
                // 先留空，待确认仓库资料表字段后补充。
                CfsWarehouseCode = string.Empty,
                WarehouseAddressVi = string.Empty,
                WarehouseAddressEn = string.Empty,
                WarehouseContact = string.Empty,
                TradingConditions = string.Empty
            };
        }

        private static EBOOKING_WHS_ORDER_ADDRESS GetLatestAddress(IEnumerable<EBOOKING_WHS_ORDER_ADDRESS> addresses, string addressType)
        {
            if (addresses == null)
                return null;

            return addresses
                .Where(x => string.Equals(
                    x.wso_address_type?.Trim(),
                    addressType,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();
        }

        private static string GetAddressText(EBOOKING_WHS_ORDER_ADDRESS address)
        {
            if (address == null)
                return string.Empty;

            if (!string.IsNullOrWhiteSpace(address.wso_address_desc))
                return address.wso_address_desc.Trim();

            return JoinLines(
                address.wso_address1,
                address.wso_address2,
                address.wso_address3,
                address.wso_state,
                address.wso_postal_code,
                address.wso_country_code);
        }

        private static string FormatParty(EBOOKING_WHS_ORDER_ADDRESS address)
        {
            if (address == null)
                return string.Empty;

            return JoinLines(
                address.wso_name,
                GetAddressText(address),
                address.wso_attn,
                address.wso_tel,
                address.wso_email);
        }

        private static string JoinLines(params string[] values)
        {
            return string.Join(
                Environment.NewLine,
                values.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
        }

        private static string FirstNotEmpty(params string[] values)
        {
            return values?
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
                ?.Trim() ?? string.Empty;
        }

        private static string JoinText(string first, string second, string separator)
        {
            var values = new[] { first, second }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim());

            return string.Join(separator, values);
        }

        private static decimal ToDecimal(object value)
        {
            if (value == null)
                return 0m;

            try
            {
                return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            }
            catch
            {
                return 0m;
            }
        }

        private static string FormatNumber(object value)
        {
            if (value == null)
                return string.Empty;

            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 根据当前登录用户的 Branch 获取 Logo。
        /// 数据库配置优先，依次回退 PDF_SHP_000003.png、logo.png。
        /// </summary>
        private static string GetBranchLogoDataUri(
            IRepositoryService repositoryService,
            UserSessionInfoDto session,
            string contentRootPath)
        {
            var logoFullPath = Path.Combine(
                contentRootPath,
                "PdfTemplates",
                "LogoImage",
                "PDF_WHS_000001.png");

            var fileBytes = File.ReadAllBytes(logoFullPath);
            var base64 = Convert.ToBase64String(fileBytes);
            var contentType = GetImageContentType(logoFullPath);

            return $"data:{contentType};base64,{base64}";
        }

        private static string GetImageContentType(string filePath)
        {
            var extension = Path.GetExtension(filePath)?.ToLowerInvariant();

            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",
                _ => "application/octet-stream"
            };
        }
    }
}
