using DapperExtensions;
using Facade;
using OfficeOpenXml.ConditionalFormatting.Contracts;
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
    internal static class WhsOrderPdfTemplateFactory
    {
        private const string WhsParentTableCode = "WHS";
        private const string ShipperAddressType = "SHIPPER";
        private const string ConsigneeAddressType = "CONSIGNEE";
        private const string NotifyPartyAddressType = "NOTIFY_PARTY";
        private const string DefaultLogoFileName = "PDF_WHS_000001.png";

        public static WhsOrderPdfOutput Build(IRepositoryService repositoryService, EBOOKING_WHS_ORDER whsOrder, UserSessionInfoDto session, string contentRootPath)
        {
            #region 参数校验

            if (repositoryService == null)
            {
                throw new ArgumentNullException(nameof(repositoryService));
            }

            if (whsOrder == null)
            {
                throw new AppException("WHS Order can not be empty.");
            }

            if (string.IsNullOrWhiteSpace(whsOrder.pk))
            {
                throw new AppException("WHS Order PK can not be empty.");
            }

            var orderPk = whsOrder.pk.Trim();

            #endregion

            #region 查询主表

            var main = repositoryService
                .EbookingWhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefault(x => x.pk == orderPk && x.wso_is_cancelled == 0);

            if (main == null)
                throw new AppException($"WHS Order does not exist. PK: {orderPk}");

            #endregion

            #region 查询明细

            var orderItems = repositoryService
                .WhsOrderItemRepository
                .GetAllReadonly()
                .Where(x => x.woi_parent_id == orderPk && x.woi_parent_table == WhsParentTableCode)
                .OrderBy(x => x.Id)
                .ToList();

            // 明细精度处理：
            // Weight：保留 2 位小数
            // CBM：保留 3 位小数
            foreach (var item in orderItems)
            {
                if (item.woi_gross_wt.HasValue)
                {
                    item.woi_gross_wt = Math.Round(item.woi_gross_wt.Value, 2, MidpointRounding.AwayFromZero);
                }

                if (item.woi_net_wt.HasValue)
                {
                    item.woi_net_wt = Math.Round(item.woi_net_wt.Value, 2, MidpointRounding.AwayFromZero);
                }

                if (item.woi_volume.HasValue)
                {
                    item.woi_volume = Math.Round(item.woi_volume.Value, 3, MidpointRounding.AwayFromZero);
                }
            }



            #endregion

            #region 查询地址

            // WHS Order 地址统一从 WHS_ORDER_ADDRESS 查询。
            // 关联关系：
            // WHS_ORDER.pk = WHS_ORDER_ADDRESS.wso_order_pk
            var whsOrderAddressList = repositoryService
                .WhsOrderAddressRepository
                .GetAllReadonly()
                .Where(x =>
                    x.wso_order_pk == orderPk
                    && (
                        x.wso_address_type == ShipperAddressType
                        || x.wso_address_type == ConsigneeAddressType
                        || x.wso_address_type == NotifyPartyAddressType
                    ))
                .OrderByDescending(x => x.Id)
                .ToList();

            // Shipper
            var shipperAddress = GetLatestWhsOrderAddress(whsOrderAddressList, ShipperAddressType);

            // Consignee
            var consigneeAddress = GetLatestWhsOrderAddress(whsOrderAddressList, ConsigneeAddressType);

            // Notify Party
            var notifyPartyAddress = GetLatestWhsOrderAddress(whsOrderAddressList, NotifyPartyAddressType);

            // 当前 PDF Output / Razor 仍然使用 ADD_JOB_ADDRESS 字段，
            // 所以这里把 WHS_ORDER_ADDRESS 转换成 PDF 原有地址模型，
            // 避免修改 PDF DTO 和 Razor 模板。
            var shipperEntity = ConvertWhsOrderAddressToAddJobAddress(shipperAddress);

            var consigneeEntity = ConvertWhsOrderAddressToAddJobAddress(consigneeAddress);

            var notifyPartyEntity = ConvertWhsOrderAddressToAddJobAddress(notifyPartyAddress);

            #endregion

            #region 查询当前公司

            SYS_COMPANY company = null;

            //if (!string.IsNullOrWhiteSpace(session?.company_pk))
            //{
            //    var companyPk = session.company_pk.Trim();

            //    company = repositoryService
            //        .SysCompanyRepository
            //        .GetAllReadonly()
            //        .FirstOrDefault(x => x.pk == companyPk);
            //}

            #endregion

            #region 查询 Warehouse

            WHS_WAREHOUSE warehouse = null;

            if (!string.IsNullOrWhiteSpace(main.wso_warehouse_pk))
            {
                var warehousePk = main.wso_warehouse_pk.Trim();

                warehouse = repositoryService
                    .WhsWarehouseRepository
                    .GetAllReadonly()
                    .FirstOrDefault(x => x.pk == warehousePk);
            }

            #endregion

            #region 查询 Container

            var containerList = repositoryService
                .WhsOrderContainerRepository
                .GetAllReadonly()
                .Where(x =>
                    x.whs_order_pk == orderPk
                    && x.is_cancel == 0)
                .OrderBy(x => x.Id)
                .ToList();

            var container20Gp = CountContainerByType(containerList, "20GP", "20'GP");

            var container40Gp = CountContainerByType(containerList, "40GP", "40'GP");

            var container40Hq = CountContainerByType(containerList, "40HQ", "40HC", "40H0", "40'HQ", "40'HC", "40'H0");

            var container45Hq = CountContainerByType(containerList, "45HQ", "45HC", "45H0", "45'HQ", "45'HC", "45'H0");

            var isLcl = ContainsIgnoreCase(main.wso_delivery_mode, "LCL");

            #endregion

            #region 汇总

            var totalPieces = orderItems.Sum(x => ToDecimal(x.woi_pieces));

            var totalCartons = orderItems.Sum(x => ToDecimal(x.woi_outer_pack));

            var totalGrossWeight = orderItems.Sum(x => ToDecimal(x.woi_gross_wt));

            var totalNetWeight = orderItems.Sum(x => ToDecimal(x.woi_net_wt));

            var totalVolume = orderItems.Sum(x => ToDecimal(x.woi_volume));

            var hasDangerousGoods = orderItems.Any(x => IsOne(x.woi_is_dg));

            var hasBattery = orderItems.Any(x => IsOne(x.woi_is_battery_included));

            #endregion

            #region Plant ID

            var plantId = orderItems
                    .Where(x => !string.IsNullOrWhiteSpace(x.woi_plant_id))
                    .Select(x => x.woi_plant_id.Trim())
                    .FirstOrDefault();

            #endregion

            #region Logo

            var logoBase64 = GetDeptLogoDataUri(
                repositoryService,
                session,
                contentRootPath);

            #endregion

            #region 查询Carrier

            WHS_CARRIER_SO carrier_so = new WHS_CARRIER_SO();

            //根据order pk查关联的carrier so 
            var carrierso = repositoryService.WhsCarrierSoMappingRepository
                .GetAllReadonly()
                .Where(a => a.whs_order_pk == main.pk)
                .FirstOrDefault();

            if (carrierso != null)
            {
                carrier_so = repositoryService.WhsCarrierSoRepository
                .GetAllReadonly()
                .Where(a => a.pk == carrierso.carrier_so_pk)
                .FirstOrDefault();
            }
            else
            {
                if (!string.IsNullOrEmpty(main.wso_so_number))
                {
                    carrier_so = repositoryService.WhsCarrierSoRepository
                        .GetAllReadonly()
                        .Where(a => a.carrier_so_number == main.wso_so_number)
                        .FirstOrDefault();
                }
            }

            #endregion

            #region 处理vessel/voyage

            var vesselVoyage = main.wso_intended_vessel + " " + carrier_so.voyage;
            var portOfLoadingDesc = GetRlCodeInfo(repositoryService, main.wso_load_port);
            var portOfDischargeDesc = GetRlCodeInfo(repositoryService, main.wso_discharge_port);
            var portOfDeliveryDesc = GetRlCodeInfo(repositoryService, main.wso_place_of_delivery);

            #endregion

            return new WhsOrderPdfOutput
            {
                logoBase64 = logoBase64,
                // 必须使用数据库重新查询出来的 main。
                whsOrder = main,
                vesselVoyage = vesselVoyage,
                shipper = shipperEntity,
                consignee = consigneeEntity,
                others = notifyPartyEntity,
                itemList = orderItems,
                company = company,
                warehouse = warehouse,
                plantId = plantId,
                container20Gp = container20Gp,
                container40Gp = container40Gp,
                container40Hq = container40Hq,
                container45Hq = container45Hq,
                isLcl = isLcl,
                hasDangerousGoods = hasDangerousGoods,
                hasBattery = hasBattery,
                totalPieces = Math.Round(totalPieces, 2, MidpointRounding.AwayFromZero),
                totalCartons = Math.Round(totalCartons, 2, MidpointRounding.AwayFromZero),
                // Weight 保留两位小数
                totalGrossWeight = Math.Round(totalGrossWeight, 2, MidpointRounding.AwayFromZero),
                totalNetWeight = Math.Round(totalNetWeight, 2, MidpointRounding.AwayFromZero),

                // CBM 保留三位小数
                totalVolume = Math.Round(totalVolume, 3, MidpointRounding.AwayFromZero),
                portOfLoadingDesc = portOfLoadingDesc,
                portOfDischargeDesc = portOfDischargeDesc,
                portOfDeliveryDesc = portOfDeliveryDesc,
            };
        }

        /// <summary>
        /// 从 WHS_ORDER_ADDRESS 中获取指定类型最新的一条地址。
        /// </summary>
        private static WHS_ORDER_ADDRESS GetLatestWhsOrderAddress(
            IEnumerable<WHS_ORDER_ADDRESS> addressList,
            string addressType)
        {
            if (addressList == null || string.IsNullOrWhiteSpace(addressType))
            {
                return null;
            }

            return addressList
                .Where(x =>
                    x != null
                    && !string.IsNullOrWhiteSpace(x.wso_address_type)
                    && string.Equals(
                        x.wso_address_type.Trim(),
                        addressType.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();
        }

        /// <summary>
        /// 将 WHS_ORDER_ADDRESS 转换成当前 PDF 模板使用的 ADD_JOB_ADDRESS。
        /// 数据来源仍然完全是 WHS_ORDER_ADDRESS。
        /// </summary>
        private static ADD_JOB_ADDRESS ConvertWhsOrderAddressToAddJobAddress(
            WHS_ORDER_ADDRESS source)
        {
            if (source == null)
            {
                return null;
            }

            return new ADD_JOB_ADDRESS
            {
                add_parent_id = source.wso_order_pk,
                add_parent_table_code = WhsParentTableCode,
                add_address_type = source.wso_address_type,

                add_address_code = source.wso_address_code,
                add_address_name = source.wso_name,

                add_contact = source.wso_contact,

                // WHS_ORDER_ADDRESS 的完整地址描述
                add_address = source.wso_address_desc,

                add_address1 = source.wso_address1,
                add_address2 = source.wso_address2,
                add_address3 = source.wso_address3,

                add_state = source.wso_state,
                add_postal_code = source.wso_postal_code,
                add_country_code = source.wso_country_code,

                add_phone = source.wso_tel,
                add_mobile = source.wso_mobile,
                add_fax = source.wso_fax,
                add_email = source.wso_email,

                add_gov_reg_num = source.wso_gov_reg_num
            };
        }

        private static string GetDeptLogoDataUri(IRepositoryService repositoryService, UserSessionInfoDto session, string contentRootPath)
        {

            return "data:image/png;base64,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";

            //var deptPk = session?.de?.Trim();

            //var deptCode = session?.dept_code?.Trim();

            //if (string.IsNullOrWhiteSpace(deptPk) && string.IsNullOrWhiteSpace(deptCode))
            //{
            //    throw new AppException("UserDeptNotFound");
            //}

            //SYS_DEPT dept = null;

            //// PK 优先，不能同时强制使用 PK + Code 查询，
            //// 否则其中一个值不一致时会查不到。
            //if (!string.IsNullOrWhiteSpace(deptPk))
            //{
            //    dept = repositoryService
            //        .SysDeptRepository
            //        .GetAllReadonly()
            //        .FirstOrDefault(x => x.pk == deptPk);
            //}
            //else if (!string.IsNullOrWhiteSpace(deptCode))
            //{
            //    dept = repositoryService
            //        .SysDeptRepository
            //        .GetAllReadonly()
            //        .FirstOrDefault(x => x.code == deptCode);
            //}

            //if (!string.IsNullOrWhiteSpace(dept?.logo_base64))
            //{
            //    return dept.logo_base64.Trim();
            //}

            //return GetDefaultLogoDataUri(contentRootPath);
        }

        private static string GetDefaultLogoDataUri(
            string contentRootPath)
        {
            if (string.IsNullOrWhiteSpace(contentRootPath))
            {
                return string.Empty;
            }

            var logoFullPath = Path.Combine(contentRootPath, "PdfTemplates", "LogoImage", DefaultLogoFileName);

            if (!File.Exists(logoFullPath))
            {
                return string.Empty;
            }

            var fileBytes = File.ReadAllBytes(logoFullPath);

            var base64 = Convert.ToBase64String(fileBytes);

            var contentType = GetImageContentType(logoFullPath);

            return $"data:{contentType};base64,{base64}";
        }

        private static int CountContainerByType(List<WHS_ORDER_CONTAINER> containerList, params string[] containerTypes)
        {
            if (containerList == null || containerList.Count == 0 || containerTypes == null || containerTypes.Length == 0)
            {
                return 0;
            }

            var normalizedTypes = containerTypes
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(NormalizeContainerType)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return containerList
                .Where(x =>
                    x != null
                    && !string.IsNullOrWhiteSpace(x.container_type)
                    && normalizedTypes.Contains(NormalizeContainerType(x.container_type)))
                .Sum(x =>
                {
                    var count = ToInt32(x.count);
                    // 有柜型但没有填写数量时，按一柜处理。
                    return count > 0 ? count : 1;
                });
        }

        private static string NormalizeContainerType(string value)
        {
            return (value ?? string.Empty)
                .Replace("'", string.Empty)
                .Replace("-", string.Empty)
                .Replace(" ", string.Empty)
                .Trim()
                .ToUpperInvariant();
        }

        private static bool IsOne(object value)
        {
            if (value == null)
            {
                return false;
            }

            try
            {
                return Convert.ToInt32(value, CultureInfo.InvariantCulture) == 1;
            }
            catch
            {
                return false;
            }
        }

        private static int ToInt32(object value)
        {
            if (value == null)
            {
                return 0;
            }

            try
            {
                return Convert.ToInt32(value, CultureInfo.InvariantCulture);
            }
            catch
            {
                return 0;
            }
        }

        private static decimal ToDecimal(object value)
        {
            if (value == null)
            {
                return 0m;
            }

            try
            {
                return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            }
            catch
            {
                return 0m;
            }
        }

        private static bool ContainsIgnoreCase(string source, string value)
        {
            return !string.IsNullOrWhiteSpace(source)
                && !string.IsNullOrWhiteSpace(value)
                && source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string FirstNotEmpty(params string[] values)
        {
            if (values == null)
            {
                return string.Empty;
            }

            return values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim() ?? string.Empty;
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

        public static string GetRlCodeInfo(IRepositoryService repositoryService, string Code)
        {
            return "";
            //if (string.IsNullOrWhiteSpace(Code))
            //{
            //    return null;
            //}

            //Code = Code.Trim();

            ////var portWithCountryDesc =
            ////    (from port in repositoryService.RlPortCodeRepository.GetAllReadonly()
            ////     where port.rl_code == Code
            ////     //join country in repositoryService.CountryRepository.GetAllReadonly()
            ////     //    on port.rl_country_code equals country.code
            ////         into countryGroup
            ////     from country in countryGroup.DefaultIfEmpty()
            ////     select new
            ////     {
            ////         port.rl_code,
            ////         port.rl_port_name,
            ////         CountryDesc = country != null ? country.desc : null
            ////     })
            ////    .FirstOrDefault();

            ////// Port Code 本身不存在
            ////if (portWithCountryDesc == null)
            ////{
            ////    return null;
            ////}

            ////var portName = portWithCountryDesc.rl_port_name?.Trim();
            ////var countryDesc = portWithCountryDesc.CountryDesc?.Trim();

            //if (string.IsNullOrWhiteSpace(portName) &&
            //    string.IsNullOrWhiteSpace(countryDesc))
            //{
            //    return null;
            //}

            //if (string.IsNullOrWhiteSpace(countryDesc))
            //{
            //    return portName?.ToUpper();
            //}

            //if (string.IsNullOrWhiteSpace(portName))
            //{
            //    return countryDesc.ToUpper();
            //}

            //return $"{portName},{countryDesc}".ToUpper();
        }
    }
}