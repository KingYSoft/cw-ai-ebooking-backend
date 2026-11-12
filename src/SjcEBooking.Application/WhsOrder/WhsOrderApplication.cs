using Abp.BackgroundJobs;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Timing;
using Dapper;
using Facade;
using Facade.AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using OfficeOpenXml;
using Sjc.Application.WhsMarket.Dto;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.Organization;
using SjcEBooking.Application.Organization.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.ThirdPartyClient;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.Application.WhsOrder.Job;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Folders;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
    public class WhsOrderApplication : SjcEBookingApplicationBase, IWhsOrderApplication
    {
        #region 依赖注入

        private const string WhsOrderParentTable = "WSO";
        private const string EbookingWhsAddressTable = "EBOOKING_WHS";
        private const string SubmittedStatus = "Submited";

        private static readonly HashSet<string> WhsOrderAllowedKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "id",
            "pk",
            "wso_consign_no",
            "wso_booking_reference",
            "wso_transport_mode",
            "wso_shipment_status",
            "wso_origin",
            "wso_destination",
            "wso_etd",
            "wso_eta",
            "wso_po_number",
            "wso_so_number",
            "wso_status",
        };

        private readonly IRepositoryService _repositoryService;
        private readonly ISessionManager _sessionManager;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly IFacadeConfiguration _facadeConfiguration;
        private readonly ThirdPartyOCRApiClient _thirdPartyOCRApiClient;
        private readonly WhsBookingRecognitionResponseHelper _bookingRecognitionResponseHelper;
        private readonly WhsBookingImportNormalizeHelper _bookingImportNormalizeHelper;
        private readonly WhsSoNumberGenerateHelper _whsSoNumberGenerateHelper;
        private readonly IOrganizationApplication _organizationApplication;
        private readonly IAppFileStorage _appFileStorage;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBackgroundJobManager _backgroundJobManager;

        public WhsOrderApplication(
            IRepositoryService repositoryService,
            ISessionManager sessionManager,
            IAppSqlServerRepository appSqlServerRepository,
            IFacadeConfiguration facadeConfiguration,
            ThirdPartyOCRApiClient thirdPartyOCRApiClient,
            WhsBookingRecognitionResponseHelper bookingRecognitionResponseHelper,
            WhsBookingImportNormalizeHelper bookingImportNormalizeHelper,
            WhsSoNumberGenerateHelper whsSoNumberGenerateHelper,
            IOrganizationApplication organizationApplication,
            IAppFileStorage appFileStorage,
            IWebHostEnvironment webHostEnvironment,
            IBackgroundJobManager backgroundJobManager)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
            _appSqlServerRepository = appSqlServerRepository;
            _facadeConfiguration = facadeConfiguration;
            _thirdPartyOCRApiClient = thirdPartyOCRApiClient;
            _bookingRecognitionResponseHelper = bookingRecognitionResponseHelper;
            _bookingImportNormalizeHelper = bookingImportNormalizeHelper;
            _whsSoNumberGenerateHelper = whsSoNumberGenerateHelper;
            _organizationApplication = organizationApplication;
            _appFileStorage = appFileStorage;
            _webHostEnvironment = webHostEnvironment;
            _backgroundJobManager = backgroundJobManager;
        }

        private static class WhsTableCode
        {
            public const string Whs = "WHS";
            public const string WhsInbound = "WHS_IBD";
            public const string WhsOutbound = "WHS_OBD";
        }
        #endregion

        #region Page
        public static IQueryable<EBOOKING_WHS_ORDER> ApplyWhsOrders(IQueryable<EBOOKING_WHS_ORDER> query, WhsOrderQueryPageInput input, string orgHeaderPk)
        {
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return query.Where(x => false);
            }

            input ??= new WhsOrderQueryPageInput();
            input.filters ??= new List<WhsOrderQueryPageInputDto>();

            var filters = input.filters.Select(x => new QueryFilterDto
            {
                key = x.key,
                op = x.op,
                val = x.val,
                start = x.start,
                end = x.end,
            }).ToList();

            return query
                .Where(x => x.wso_org_header_pk == orgHeaderPk && x.wso_is_cancelled == 0)
                .ApplyFilters(filters, WhsOrderAllowedKeys);
        }
        public async Task<WhsOrderQueryPageOutput> QueryPage(WhsOrderQueryPageInput input)
        {
            input ??= new WhsOrderQueryPageInput();

            var orgHeaderPk = await GetRequiredOrgHeaderPkForQueryPage();

            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return new WhsOrderQueryPageOutput();
            }

            var query = _repositoryService
                .EbookingWhsOrderRepository
                .GetAllReadonly();

            query = ApplyWhsOrders(query, input, orgHeaderPk);

            var totalCount = await query.CountAsync();

            query = !string.IsNullOrWhiteSpace(input.Sorting) &&
                    input.Sorting.Contains("ASC", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id);

            var items = await query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            var dtos = ObjectMapper.Map<List<EbookingWhsOrderQueryPageDto>>(items);

            #region Warehouse Code

            var warehousePks = items
                .Where(x => !string.IsNullOrWhiteSpace(x.wso_warehouse_pk))
                .Select(x => x.wso_warehouse_pk.Trim())
                .Distinct()
                .ToArray();

            var warehouseCodeMap = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

            if (warehousePks.Length > 0)
            {
                var warehouses = await _repositoryService
                    .WhsWarehouseRepository
                    .GetAllReadonly()
                    .Where(x => warehousePks.Contains(x.pk))
                    .Select(x => new
                    {
                        x.pk,
                        x.warehouse_code
                    })
                    .ToListAsync();

                warehouseCodeMap = warehouses
                    .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                    .GroupBy(x => x.pk.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        x => x.Key,
                        x => x.First().warehouse_code,
                        StringComparer.OrdinalIgnoreCase);
            }

            #endregion

            #region SO Release + Warehouse Code

            // wso_so_number 有值，代表 SO 已 Release
            // 1 = Released
            // 0 = Not Released
            for (var i = 0; i < dtos.Count; i++)
            {
                var entity = items[i];
                var dto = dtos[i];

                dto.so_release = !string.IsNullOrWhiteSpace(entity.wso_so_number)
                    ? 1
                    : 0;

                dto.wso_warehouse_code = null;

                if (!string.IsNullOrWhiteSpace(entity.wso_warehouse_pk))
                {
                    warehouseCodeMap.TryGetValue(
                        entity.wso_warehouse_pk.Trim(),
                        out var warehouseCode);

                    dto.wso_warehouse_code = warehouseCode;
                }
            }

            #endregion

            #region Carrier SO

            // 当前分页已 Release 的 SO Number
            var soNumbers = items
                .Where(x => !string.IsNullOrWhiteSpace(x.wso_so_number))
                .Select(x => x.wso_so_number.Trim())
                .Distinct()
                .ToArray();

            // 初始化映射
            var carrierSoMap = new Dictionary<string, EbookingCarrierSoPageDto>(
                StringComparer.OrdinalIgnoreCase);

            if (soNumbers.Length > 0)
            {
                var carrierSoList = await _repositoryService
                    .WhsCarrierSoRepository
                    .GetAllReadonly()
                    .Where(x => soNumbers.Contains(x.carrier_so_number))
                    .Select(x => new EbookingCarrierSoPageDto
                    {
                        carrier_so_number = x.carrier_so_number,
                        booking_number = x.booking_number,
                        carrier = x.carrier,
                        shipping_mode = x.shipping_mode,
                        container_number = x.container_number,
                        container_type = x.container_type,
                        seal_number = x.seal_number,
                        vessel = x.vessel,
                        voyage = x.voyage,

                        port_of_load = x.port_of_load,
                        port_of_load_name = x.port_of_load_name,
                        port_of_discharge = x.port_of_discharge,
                        port_of_discharge_name = x.port_of_discharge_name,

                        final_destination = x.final_destination,
                        final_destination_name = x.final_destination_name,

                        etd = x.etd,
                        eta = x.eta,
                        cy_cut_off = x.cy_cut_off,
                        si_cut_off = x.si_cut_off,
                        vgm_cut_off = x.vgm_cut_off,
                        doc_cut_off = x.doc_cut_off,
                        final_destination_eta = x.final_destination_eta,

                        b_l_number = x.b_l_number,
                        transport = x.transport,
                        bol = x.bol,
                        status = x.status,
                        factory_name = x.factory_name,
                        forwarder = x.forwarder,
                        whs_market = x.whs_market
                    })
                    .ToListAsync();

                carrierSoMap = carrierSoList
                    .Where(x => !string.IsNullOrWhiteSpace(x.carrier_so_number))
                    .GroupBy(
                        x => x.carrier_so_number.Trim(),
                        StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        x => x.Key,
                        x => x.First(),
                        StringComparer.OrdinalIgnoreCase);
            }

            // 绑定 Carrier SO
            foreach (var dto in dtos)
            {
                dto.carrier_so = null;

                if (string.IsNullOrWhiteSpace(dto.wso_so_number))
                    continue;

                if (carrierSoMap.TryGetValue(
                    dto.wso_so_number.Trim(),
                    out var carrierSo))
                {
                    dto.carrier_so = carrierSo;
                }
            }

            #endregion

            var pk_list = dtos
                .Select(a => a.pk)
                .Distinct()
                .ToArray();

            var addrs = new List<AddJobAddressDtoOutput>();

            if (pk_list.Length > 0)
            {
                var mmSql = @"
                SELECT
                    t.Id,
                    t.pk,
                
                    t.wso_order_pk AS add_parent_id,
                    'EBOOKING_WHS' AS add_parent_table_code,
                
                    t.wso_is_active AS add_is_active,
                
                    t.wso_source_address_pk AS add_address,
                    t.wso_address_type AS add_address_type,
                    t.wso_address_code AS add_address_code,
                
                    t.wso_name AS add_address_name,
                    t.wso_contact AS add_contact,
                
                    t.wso_address1 AS add_address1,
                    t.wso_address2 AS add_address2,
                    t.wso_address3 AS add_address3,
                
                    CAST(NULL AS NVARCHAR(200)) AS add_city,
                
                    t.wso_state AS add_state,
                    t.wso_postal_code AS add_postal_code,
                    t.wso_country_code AS add_country_code,
                
                    t.wso_tel AS add_phone,
                    t.wso_mobile AS add_mobile,
                    t.wso_fax AS add_fax,
                    t.wso_email AS add_email,
                
                    t.wso_gov_reg_num AS add_gov_reg_num,
                
                    t.wso_address_desc AS add_address_desc,
                    t.wso_ein_number AS add_ein_number,
                    t.wso_vat_number AS add_vat_number,
                    t.wso_usci AS add_usci
                
                FROM EBOOKING_WHS_ORDER_ADDRESS t
                WHERE t.wso_is_active = 1
                  AND t.wso_order_pk IN @pks
                  AND t.wso_address_type IN
                      ('SHIPPER', 'CONSIGNEE', 'NOTIFY_PARTY');
                ";

                var dp2 = new Dapper.DynamicParameters();
                dp2.Add("pks", pk_list);

                using (var multi = await _appSqlServerRepository.QueryMultipleAsync(mmSql, dp2))
                {
                    var _list1 = await multi.ReadAsync<AddJobAddressDtoOutput>();

                    addrs = _list1.AsList();
                }
            }

            foreach (var ll in dtos)
            {
                if (addrs.Any(a => a.add_address_type == "SHIPPER"))
                {
                    ll.shipper = addrs.FirstOrDefault(a =>
                        a.add_parent_id == ll.pk
                        && a.add_parent_table_code == "EBOOKING_WHS"
                        && a.add_address_type == "SHIPPER");
                }

                if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
                {
                    ll.consignee = addrs.FirstOrDefault(a =>
                        a.add_parent_id == ll.pk
                        && a.add_parent_table_code == "EBOOKING_WHS"
                        && a.add_address_type == "CONSIGNEE");
                }

                if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
                {
                    ll.notify_party = addrs.FirstOrDefault(a =>
                        a.add_parent_id == ll.pk
                        && a.add_parent_table_code == "EBOOKING_WHS"
                        && a.add_address_type == "NOTIFY_PARTY");
                }
            }



            return new WhsOrderQueryPageOutput()
            {
                TotalCount = totalCount,
                Items = dtos,
            };
        }
        #endregion

        #region Detail  、 Save  ，Submit

        public static class WhsOrderAddressType
        {
            public const string Shipper = "SHIPPER";

            public const string Consignee = "CONSIGNEE";

            public const string NotifyParty = "NOTIFY_PARTY";

            public const string Factory = "FACTORY";
        }

        public async Task<EbookingWhsOrderDetailOutput> Detail(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
            {
                throw new AppException(L("RecordNotFound"));
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var entity = await _repositoryService.EbookingWhsOrderRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.pk == pk &&
                    x.wso_org_header_pk == orgHeaderPk &&
                    x.wso_is_cancelled == 0);

            if (entity == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            var output = ObjectMapper.Map<EbookingWhsOrderDetailOutput>(entity);

            #region 查询 Item + Item 附件

            var items = await _repositoryService
                .EbookingWhsOrderItemRepository
                .GetAllReadonly()
                .Where(x =>
                    x.woi_parent_id == entity.pk &&
                    x.woi_parent_table == WhsOrderParentTable &&
                    x.woi_org_header_pk == orgHeaderPk)
                .OrderBy(x => x.Id)
                .ToListAsync();

            output.item_list = ObjectMapper.Map<List<EbookingWhsOrderItemOutput>>(items) ?? new List<EbookingWhsOrderItemOutput>();

            // 收集当前 Order 所有 Item 的附件 PK。
            var allDocPks = output.item_list
                .SelectMany(x => ParseDocPks(x.whs_doc_pk))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (allDocPks.Any())
            {
                // 一次性查询所有附件，避免每个 Item 单独查询数据库。
                var docs = await _repositoryService
                    .WhsEDocsRepository
                    .GetAllReadonly()
                    .Where(x =>
                        x.related_key == entity.pk &&
                        x.parent_table == WhsOrderParentTable &&
                        x.file_type == "BATTERY_DOC" &&
                        allDocPks.Contains(x.pk))
                    .Select(x => new
                    {
                        x.pk,
                        x.file_name,
                        x.file_type,
                        x.file_path,
                        x.received_time
                    })
                    .ToListAsync();

                var docMap = docs
                    .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                    .ToDictionary(
                        x => x.pk,
                        x => x,
                        StringComparer.OrdinalIgnoreCase);

                foreach (var item in output.item_list)
                {
                    item.file_list ??= new List<WhsOrderItemFileOutput>();

                    var itemDocPks = ParseDocPks(item.whs_doc_pk);

                    foreach (var docPk in itemDocPks)
                    {
                        if (!docMap.TryGetValue(docPk, out var doc))
                        {
                            continue;
                        }

                        item.file_list.Add(new WhsOrderItemFileOutput
                        {
                            pk = doc.pk,
                            file_name = doc.file_name,
                            file_type = doc.file_type,
                            received_time = doc.received_time
                        });
                    }

                    item.whs_doc_file_names = string.Join(", ", item.file_list.Where(x => !string.IsNullOrWhiteSpace(x.file_name)).Select(x => x.file_name));
                }
            }

            #endregion

            #region 查询 WHS Order 地址

            // 新地址表优先。
            var orderAddressList = await _repositoryService.EbookingWhsOrderAddressRepository
                .GetAllReadonly()
                .Where(x => x.wso_order_pk == entity.pk && x.wso_is_active == 1)
                .OrderBy(x => x.Id)
                .ToListAsync();

            var shipperAddress = orderAddressList
                .FirstOrDefault(x => x.wso_address_type == WhsOrderAddressType.Shipper);

            var consigneeAddress = orderAddressList
                .FirstOrDefault(x => x.wso_address_type == WhsOrderAddressType.Consignee);

            var notifyAddress = orderAddressList
                .FirstOrDefault(x => x.wso_address_type == WhsOrderAddressType.NotifyParty);

            ADD_JOB_ADDRESS legacyShipper = null;
            ADD_JOB_ADDRESS legacyConsignee = null;
            ADD_JOB_ADDRESS legacyNotify = null;

            if (shipperAddress == null || consigneeAddress == null || notifyAddress == null)
            {
                var legacyAddressList = await _repositoryService.AddJobAddressRepository
                    .GetAllReadonly()
                    .Where(x => x.add_parent_id == entity.pk &&
                      x.add_parent_table_code == EbookingWhsAddressTable &&
                      x.add_is_active == 1)
                    .ToListAsync();

                if (shipperAddress == null)
                {
                    legacyShipper = legacyAddressList
                        .FirstOrDefault(x => x.add_address_type == WhsOrderAddressType.Shipper);
                }

                if (consigneeAddress == null)
                {
                    legacyConsignee = legacyAddressList
                        .FirstOrDefault(x => x.add_address_type == WhsOrderAddressType.Consignee);
                }

                if (notifyAddress == null)
                {
                    legacyNotify = legacyAddressList
                        .FirstOrDefault(x => x.add_address_type == WhsOrderAddressType.NotifyParty);
                }
            }

            #region 地址回显

            // 新地址优先，旧 ADD_JOB_ADDRESS 仅作为历史数据兼容。

            output.shipper = shipperAddress != null
                ? MapEbookingAddressToInput(shipperAddress)
                : MapLegacyEbookingAddressToInput(legacyShipper);

            output.consignee = consigneeAddress != null
                ? MapEbookingAddressToInput(consigneeAddress)
                : MapLegacyEbookingAddressToInput(legacyConsignee);

            output.notify_party = notifyAddress != null
                ? MapEbookingAddressToInput(notifyAddress)
                : MapLegacyEbookingAddressToInput(legacyNotify);

            #endregion

            #endregion

            #region 查询 Market

            WHS_MARKET marketEntity = null;

            if (!string.IsNullOrWhiteSpace(entity.wso_market_pk))
            {
                marketEntity = await _repositoryService.WhsMarketRepository
                    .GetAllReadonly()
                    .FirstOrDefaultAsync(x => x.pk == entity.wso_market_pk);
            }
            output.wso_plant_id = marketEntity.plant_id ?? String.Empty;
            #endregion

            #region 查询 Warehouse

            WHS_WAREHOUSE warehouseEntity = null;

            if (!string.IsNullOrWhiteSpace(entity.wso_warehouse_pk))
            {
                warehouseEntity = await _repositoryService.WhsWarehouseRepository
                    .GetAllReadonly()
                    .FirstOrDefaultAsync(x => x.pk == entity.wso_warehouse_pk);
            }
            output.wso_warehouse_code = warehouseEntity?.warehouse_code;

            #endregion

            return output;
        }

        /// <summary>
        /// EBooking 地址实体转换为前端原有地址 DTO。
        /// 保持前端原来的 add_xxx 字段结构不变。
        /// </summary>
        private static WhsOrderAddressInput MapEbookingAddressToInput(EBOOKING_WHS_ORDER_ADDRESS source)
        {
            if (source == null)
            {
                return null;
            }

            var sequence = 1;

            if (!string.IsNullOrWhiteSpace(source.wso_sequence))
            {
                int.TryParse(source.wso_sequence, out sequence);

                if (sequence <= 0)
                {
                    sequence = 1;
                }
            }

            return new WhsOrderAddressInput
            {
                Id = source.Id,
                pk = source.pk,

                // 基础字段
                add_is_active = source.wso_is_active,
                add_address = source.wso_source_address_pk,
                add_address_type = source.wso_address_type,
                add_address_code = source.wso_address_code,

                add_address_name = source.wso_name,
                add_name = source.wso_name,

                add_contact = source.wso_contact,
                add_attn = source.wso_attn,

                add_address1 = source.wso_address1,
                add_address2 = source.wso_address2,
                add_address3 = source.wso_address3,

                // EBOOKING_WHS_ORDER_ADDRESS 没有独立 wso_city
                add_city = null,

                add_state = source.wso_state,
                add_postal_code = source.wso_postal_code,
                add_country_code = source.wso_country_code,

                add_phone = source.wso_tel,
                add_tel = source.wso_tel,
                add_mobile = source.wso_mobile,
                add_fax = source.wso_fax,
                add_email = source.wso_email,

                add_gov_reg_num = source.wso_gov_reg_num,

                // OCR 扩展字段
                add_address_desc = source.wso_address_desc,
                add_ein_number = source.wso_ein_number,
                add_vat_number = source.wso_vat_number,
                add_usci = source.wso_usci,
                add_tax_no = source.wso_gov_reg_num,

                // 新表关联信息
                source_address_pk = source.wso_source_address_pk,
                source_type = source.wso_source_type,
                sequence = sequence,

                // 兼容原 ADD_JOB_ADDRESS 结构
                add_parent_id = source.wso_order_pk,
                add_parent_table_code = EbookingWhsAddressTable
            };
        }

        /// <summary>
        /// 历史 EBooking ADD_JOB_ADDRESS 转换为前端地址 DTO。
        /// 仅用于兼容地址迁移前的历史订单。
        /// </summary>
        private static WhsOrderAddressInput MapLegacyEbookingAddressToInput(ADD_JOB_ADDRESS source)
        {
            if (source == null)
            {
                return null;
            }

            return new WhsOrderAddressInput
            {
                Id = source.Id,
                pk = source.pk,

                add_address = source.add_address,
                add_address_type = source.add_address_type,
                add_address_code = source.add_address_code,
                add_address_name = source.add_address_name,
                add_name = source.add_address_name,

                add_contact = source.add_contact,
                add_attn = null,

                add_address_desc = BuildLegacyAddressDescription(source),

                add_address1 = source.add_address1,
                add_address2 = source.add_address2,
                add_address3 = source.add_address3,
                add_city = source.add_city,
                add_state = source.add_state,
                add_postal_code = source.add_postal_code,
                add_country_code = source.add_country_code,

                add_phone = source.add_phone,
                add_tel = source.add_phone,
                add_mobile = source.add_mobile,
                add_fax = source.add_fax,
                add_email = source.add_email,

                add_gov_reg_num = source.add_gov_reg_num,
                add_tax_no = source.add_gov_reg_num,

                source_address_pk = source.add_address,
                source_type = !string.IsNullOrWhiteSpace(source.add_address)
                    ? "MASTER"
                    : "MANUAL",

                sequence = 1
            };
        }

        /// <summary>
        /// 生成历史地址完整描述。
        /// </summary>
        private static string BuildLegacyAddressDescription(ADD_JOB_ADDRESS source)
        {
            if (source == null)
            {
                return null;
            }

            var parts = new[]
            {
                  source.add_address1,
                  source.add_address2,
                  source.add_address3,
                  source.add_city,
                  source.add_state,
                  source.add_postal_code,
                  source.add_country_code
              };

            return string.Join(", ", parts.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
        }
        public async Task<WhsOrderSaveOutput> Save(WhsOrderSaveInput input)
        {
            input ??= new WhsOrderSaveInput();

            input.consignee ??= new WhsOrderAddressInput();
            input.shipper ??= new WhsOrderAddressInput();
            input.notify_party ??= new WhsOrderAddressInput();
            input.item_list ??= new List<WhsOrderItemCreateUpdateInput>();

            var orgHeaderPk = await GetRequiredOrgHeaderPk();

            EBOOKING_WHS_ORDER entity;

            var isSubmitted = false;

            #region 修改

            if (input.Id > 0)
            {
                entity = await _repositoryService
                    .EbookingWhsOrderRepository
                    .GetAll()
                    .FirstOrDefaultAsync(x =>
                        x.Id == input.Id
                        && x.wso_org_header_pk == orgHeaderPk
                        && x.wso_is_cancelled == 0);

                if (entity == null)
                {
                    throw new AppException(L("RecordNotFound"));
                }

                #region 查询对应 WMS Order

                var wmsOrder = await _repositoryService
                    .WhsOrderRepository
                    .GetAllReadonly()
                    .FirstOrDefaultAsync(x => x.pk == entity.pk);

                #endregion

                #region WMS Order 状态校验

                // 新规则：
                //
                // Draft：
                // WMS Order 不存在，可以正常修改。
                //
                // Submit 后：
                // WMS Order 已存在。
                // 只有 Ordered 状态允许修改已有 Order Line。
                //
                // Received / PartialGeneratedOB / GeneratedOB /
                // Cancelled / 其他任何非 Ordered 状态全部禁止修改。
                EnsureWmsOrderLineEditable(wmsOrder);

                // 解锁后，WMS Order 仍然存在。
                // 只有在无 Inbound 的情况下才允许继续编辑。
                if (wmsOrder != null &&
                    string.Equals(
                        entity.wso_status,
                        EbookingOrderStatus.Draft,
                        StringComparison.OrdinalIgnoreCase))
                {
                    if (await HasRelatedInboundAsync(entity.pk))
                    {
                        throw new AppException(
                            "Shipping Order already has an Inbound Order. " +
                            "Modification is not allowed.");
                    }
                }

                // 兼容历史数据：
                // 如果 WMS Order 不存在，
                // 但 EBooking 本身已经标记为 Received，
                // 同样禁止修改。
                if (wmsOrder == null
                    &&
                    string.Equals(
                        entity.wso_shipment_status,
                        WhsOrderStatus.Received,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new AppException(
                        $"SO: {entity.wso_consign_no} " +
                        $"has been received and can not be modified.");
                }

                #endregion

                #region 判断是否已经 Submit

                // WMS Order 已存在，或者 EBooking 自己已经是 Submitted，
                // 都认为已经 Submit。
                //isSubmitted =
                //    IsSubmittedOrder(entity)
                //    || wmsOrder != null;

                var portalStatus = entity.wso_status?.Trim();

                var isDraft = string.Equals(
                    portalStatus,
                    EbookingOrderStatus.Draft,
                    StringComparison.OrdinalIgnoreCase);

                var isPendingApprove = string.Equals(
                    portalStatus,
                    EbookingOrderStatus.PendingApprove,
                    StringComparison.OrdinalIgnoreCase);

                if (isPendingApprove)
                {
                    throw new AppException(
                        "The Shipping Order is pending unlock approval.");
                }

                if (!isDraft && !IsSubmittedOrder(entity))
                {
                    throw new AppException(
                        $"Shipping Order status [{portalStatus}] does not allow modification.");
                }

                // Draft 才可以编辑 Header。
                //var canEditHeader = isDraft;

                // 只有正式 Submitted 才按旧规则允许编辑已有 Item。
                isSubmitted = IsSubmittedOrder(entity);

                #endregion

                #region Draft 才允许修改 Header

                if (!isSubmitted)
                {
                    #region Market 校验

                    if (string.IsNullOrWhiteSpace(input.wso_market)
                        || string.IsNullOrWhiteSpace(input.wso_market_pk))
                    {
                        throw new AppException(
                            "Market can not be null.");
                    }

                    #endregion

                    entity = ObjectMapper.Map(
                        input,
                        entity,
                        opt =>
                        {
                            opt.ForMember(
                                    d => d.Id,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.pk,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_org_header_pk,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_is_cancelled,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_consign_no,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_status,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_shipment_status,
                                    o => o.Ignore())
                                .ForMember(d => d.wso_temp_number, o => o.Ignore())

                            #region Carrier SO 相关字段只读

                                // Carrier SO Number
                                .ForMember(
                                    d => d.wso_so_number,
                                    o => o.Ignore())

                                // POL
                                .ForMember(
                                    d => d.wso_load_port,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_load_port_name,
                                    o => o.Ignore())

                                // POD
                                .ForMember(
                                    d => d.wso_discharge_port,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_discharge_port_name,
                                    o => o.Ignore())

                                // ETD / ETA
                                .ForMember(
                                    d => d.wso_etd,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_eta,
                                    o => o.Ignore())

                                // SI / VGM / DOC / CY Cut-Off
                                .ForMember(
                                    d => d.wso_si_cut_off,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_vgm_cut_off_date,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_doc_cut_off_date,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_port_cargo_cut_off_date,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.wso_intended_vessel,
                                    o => o.Ignore())

                            #endregion

                                .ForMember(
                                    d => d.create_user,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.CreatorUserId,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.CreationTime,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.LastModifierUserId,
                                    o => o.Ignore())
                                .ForMember(
                                    d => d.LastModificationTime,
                                    o => o.Ignore());
                        });

                    #region Draft 才允许重算 Consign No

                    var warehouseCode =
                        input.wso_warehouse_code;

                    if (string.IsNullOrWhiteSpace(
                            warehouseCode))
                    {
                        var warehousePk =
                            !string.IsNullOrWhiteSpace(
                                input.wso_warehouse_pk)
                                ? input.wso_warehouse_pk
                                : entity.wso_warehouse_pk;

                        var warehouse = await _repositoryService
                            .WhsWarehouseRepository
                            .GetAllReadonly()
                            .FirstOrDefaultAsync(
                                x => x.pk == warehousePk);

                        if (warehouse == null
                            ||
                            string.IsNullOrWhiteSpace(
                                warehouse.warehouse_code))
                        {
                            throw new AppException(
                                $"Warehouse [{warehousePk}] " +
                                $"code can not be empty.");
                        }

                        warehouseCode =
                            warehouse.warehouse_code;
                    }

                    //entity.wso_consign_no =
                    //    await _whsSoNumberGenerateHelper
                    //        .RegenerateIfRequiredAsync(
                    //            entity.wso_consign_no,
                    //            input.wso_market,
                    //            input.shipper?.add_address_code,
                    //            warehouseCode,
                    //            entity.pk);

                    #endregion

                    await _repositoryService
                        .EbookingWhsOrderRepository
                        .UpdateAsync(entity);
                }

                // 已 Submit：
                //
                // Header 故意不做任何修改：
                //
                // Header 不 Map
                // Market 不改
                // Warehouse 不改
                // Address 不改
                // Consign No 不重算
                // Carrier SO 字段不改
                //
                // 下面只处理已有 Item。

            }

                #endregion

            #region 新增

            else
            {
                #region Market 校验

                if (string.IsNullOrWhiteSpace(
                        input.wso_market)
                    ||
                    string.IsNullOrWhiteSpace(
                        input.wso_market_pk))
                {
                    throw new AppException(
                        "Market can not be null.");
                }

                #endregion

                input.Id = 0;

                entity =
                    ObjectMapper.Map<EBOOKING_WHS_ORDER>(
                        input);

                entity.Id = 0;

                entity.pk =
                    Guid.NewGuid().ToString();

                entity.wso_org_header_pk =
                    orgHeaderPk;

                entity.wso_status =
                    "Draft";

                entity.wso_shipment_status =
                    WhsOrderStatus.Ordered;

                entity.wso_is_cancelled =
                    0;

                #region Warehouse Code

                if (string.IsNullOrWhiteSpace(
                        input.wso_warehouse_code))
                {
                    var warehouse =
                        await _repositoryService
                            .WhsWarehouseRepository
                            .GetAllReadonly()
                            .FirstOrDefaultAsync(
                                x =>
                                    x.pk ==
                                    input.wso_warehouse_pk);

                    if (warehouse == null
                        ||
                        string.IsNullOrWhiteSpace(
                            warehouse.warehouse_code))
                    {
                        throw new AppException(
                            $"Warehouse [{input.wso_warehouse_pk}] " +
                            $"code can not be empty.");
                    }

                    input.wso_warehouse_code =
                        warehouse.warehouse_code;
                }

                #endregion

                //entity.wso_consign_no =
                //    await _whsSoNumberGenerateHelper
                //        .GenerateTemporaryAsync(
                //            input.wso_warehouse_code);

                entity.wso_temp_number =
    await _whsSoNumberGenerateHelper
        .GenerateTemporaryAsync(
            input.wso_warehouse_code);

                entity.wso_consign_no = null;

                // 普通 Save 新增时不允许人为写入 Carrier SO 字段。
                ClearCarrierSoReadOnlyFields(entity);

                entity.Id =
                    await _repositoryService
                        .EbookingWhsOrderRepository
                        .InsertAndGetIdAsync(entity);
            }

            #endregion

            #region 保存 Item

            // Draft：
            // 可新增 / 修改 / 删除。
            //
            // Submitted：
            // 只允许修改已有 Item，
            // 不允许新增 / 删除。
            await SaveEbookingOrderItemsAsync(
                entity.pk,
                orgHeaderPk,
                input.item_list,
                isSubmitted);

            #endregion

            #region 保存 EBooking WHS Order Address

            // Address 属于 Header。
            // Draft：
            // 可以新增 / 修改地址。
            // Submitted：
            // Header 已冻结，不修改地址。
            if (!isSubmitted)
            {
                await SaveEbookingWhsOrderAddressesAsync(entity.pk, input.shipper, input.consignee, input.notify_party);
            }

            #endregion

            #region 绑定 Booking OCR 附件

            if (!string.IsNullOrWhiteSpace(input.document_pk))
            {
                await BindBookingUploadDocumentAsync(input.document_pk, entity.pk, entity.wso_consign_no, entity.wso_warehouse_pk);
            }

            #endregion

            #region Submit 后同步 Item 到 WMS

            if (isSubmitted)
            {
                // 先让最新 EBooking Item 落库。
                await CurrentUnitOfWork
                    .SaveChangesAsync();

                // 再同步到 WHS_ORDER_ITEM。
                //
                // SyncSubmittedOrderItemsToWmsAsync
                // 内部还会再次校验：
                // WHS_ORDER 必须是 Ordered。
                await SyncSubmittedOrderItemsToWmsAsync(
                    entity.pk,
                    orgHeaderPk);
            }

            #endregion

            return new WhsOrderSaveOutput
            {
                Id = entity.Id,
                pk = entity.pk,
                wso_consign_no = string.IsNullOrEmpty(entity.wso_consign_no) ? entity.wso_temp_number : entity.wso_consign_no,
            };
        }
        public async Task<WhsOrderSaveOutput> Submit(WhsOrderSubmitInput input)
        {
            #region 1. 参数校验

            if (input == null || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException(L("RecordNotFound"));
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();

            var orderPk = input.pk.Trim();

            #endregion

            #region 2. 查询 EBooking Order

            var ebookingOrder = await _repositoryService
                .EbookingWhsOrderRepository
                .GetAll()
                .FirstOrDefaultAsync(x =>
                    x.pk == orderPk &&
                    x.wso_org_header_pk == orgHeaderPk &&
                    x.wso_is_cancelled == 0);

            if (ebookingOrder == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            #endregion

            #region 3. 只有 Draft 可以 Submit

            if (!string.Equals(ebookingOrder.wso_status, EbookingOrderStatus.Draft, StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException("Only Draft Shipping Orders can be submitted.");
            }

            #endregion

            #region 4. 查询 WMS Order

            var whsOrder = await _repositoryService
                .WhsOrderRepository
                .GetAll()
                .FirstOrDefaultAsync(x => x.pk == ebookingOrder.pk);

            var isFirstSubmit = whsOrder == null;

            #endregion

            #region 5. 重新 Submit 检查

            if (!isFirstSubmit)
            {
                if (whsOrder.wso_is_cancelled == 1)
                {
                    throw new AppException("Cancelled WMS Shipping Orders cannot be resubmitted.");
                }

                if (!string.Equals(whsOrder.wso_shipment_status, WhsOrderStatus.Ordered, StringComparison.OrdinalIgnoreCase))
                {
                    throw new AppException(
                        $"SO: {whsOrder.wso_consign_no} cannot be resubmitted. " +
                        $"WMS status is [{whsOrder.wso_shipment_status}].");
                }

                if (await HasRelatedInboundAsync(ebookingOrder.pk))
                {
                    throw new AppException("Cannot resubmit because an Inbound Order exists.");
                }

                if (string.IsNullOrWhiteSpace(whsOrder.wso_consign_no))
                {
                    throw new AppException("Existing WMS SO Number cannot be empty.");
                }
            }

            #endregion

            #region 6. Market 校验

            if (string.IsNullOrWhiteSpace(ebookingOrder.wso_market_pk))
            {
                throw new AppException("Market PK cannot be empty when submitting.");
            }

            #endregion

            #region Market / Plant ID 变化判断

            // 1. 校验当前 Market
            var marketEntity = await _repositoryService
                .WhsMarketRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.pk == ebookingOrder.wso_market_pk &&
                    x.is_active == 1);

            if (marketEntity == null || string.IsNullOrWhiteSpace(marketEntity.so_market) ||
                string.IsNullOrWhiteSpace(marketEntity.plant_id))
            {
                throw new AppException("The selected Market is invalid, or its SO Market / Plant ID is empty.");
            }

            // 2. 首次 Submit 一定生成正式 SO Number
            var mustRegenerateSoNumber = isFirstSubmit;

            if (!isFirstSubmit)
            {
                // 3. 比较 EBooking 和 WMS 保存的 Market PK
                var marketPkChanged = !string.Equals(
                    ebookingOrder.wso_market_pk?.Trim(),
                    whsOrder.wso_market_pk?.Trim(),
                    StringComparison.OrdinalIgnoreCase);

                // 4. 调用 Helper 严格比较旧编号中的
                // SoMarket / Plant ID 与最新 WHS_MARKET 配置
                var soNumberKeyChanged = await _whsSoNumberGenerateHelper.IsSoNumberKeyChangedAsync(whsOrder.wso_consign_no, ebookingOrder.wso_market_pk);

                // 5. 任意条件变化都需要重新生成
                mustRegenerateSoNumber = marketPkChanged || soNumberKeyChanged;
            }

            #endregion

            #region 7. 查询 Warehouse

            var warehouse = await _repositoryService
                .WhsWarehouseRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == ebookingOrder.wso_warehouse_pk);

            if (warehouse == null || string.IsNullOrWhiteSpace(warehouse.warehouse_code))
            {
                throw new AppException($"Warehouse [{ebookingOrder.wso_warehouse_pk}] code cannot be empty.");
            }

            #endregion

            #region 8. 需要生成新单号时检查 Shipper

            EBOOKING_WHS_ORDER_ADDRESS shipper = null;

            if (mustRegenerateSoNumber)
            {
                shipper = await _repositoryService
                    .EbookingWhsOrderAddressRepository
                    .GetAllReadonly()
                    .FirstOrDefaultAsync(x =>
                        x.wso_order_pk == ebookingOrder.pk &&
                        x.wso_address_type == WhsOrderAddressType.Shipper &&
                        x.wso_is_active == 1);

                if (shipper == null || string.IsNullOrWhiteSpace(shipper.wso_address_code))
                {
                    throw new AppException("Shipper Code cannot be empty when generating SO Number.");
                }
            }

            #endregion

            #region 9. 正式 SO Number

            if (mustRegenerateSoNumber)
            {
                ebookingOrder.wso_consign_no = await _whsSoNumberGenerateHelper
                        .GenerateAsync(
                            ebookingOrder.wso_market_pk,
                            shipper.wso_address_code,
                            warehouse.warehouse_code,
                            ebookingOrder.pk);
            }
            else
            {
                // 只有 Market PK 与 Plant ID 均未改变，才保留 WMS 原正式单号。
                ebookingOrder.wso_consign_no = whsOrder.wso_consign_no;
            }

            #endregion


            #region 10. 同步 WHS_ORDER Header

            if (isFirstSubmit)
            {
                whsOrder = new WHS_ORDER();

                WhsOrderSubmitMapper.CopyOrder(ebookingOrder, whsOrder);

                // 记录 WMS Order 对应的 EBooking Order
                whsOrder.wso_ebooking_pk = ebookingOrder.pk;
                whsOrder.wso_market_pk = ebookingOrder.wso_market_pk;
                whsOrder.wso_consign_no = ebookingOrder.wso_consign_no;

                whsOrder.wso_shipment_status = WhsOrderStatus.Ordered;

                whsOrder.Id = await _repositoryService.WhsOrderRepository.InsertAndGetIdAsync(whsOrder);
            }
            else
            {
                WhsOrderSubmitMapper.UpdateOrderForResubmit(ebookingOrder, whsOrder);

                // 不依赖 Mapper 对 Market PK 和 SO Number 的映射配置；
                // 二次提交时强制 WMS 与 EBooking 统一为最新权威值。
                whsOrder.wso_market_pk = ebookingOrder.wso_market_pk;
                whsOrder.wso_consign_no = ebookingOrder.wso_consign_no;

                await _repositoryService.WhsOrderRepository.UpdateAsync(whsOrder);
            }

            #endregion

            #region 10.1 更新订单级附件信息

            var orderDocuments = await _repositoryService
                .WhsEDocsRepository
                .GetAll()
                .Where(x =>
                    x.parent_table == WhsOrderParentTable &&
                    x.related_key == ebookingOrder.pk &&
                    x.file_type == BookingUploadFileType)
                .ToListAsync();

            foreach (var document in orderDocuments)
            {
                document.ref_no = ebookingOrder.wso_consign_no;
                document.warehouse_pk = ebookingOrder.wso_warehouse_pk;
            }

            if (orderDocuments.Any())
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }

            #endregion


            #region 11. 同步 WHS_ORDER_ITEM

            if (isFirstSubmit)
            {
                var ebookingItems = await _repositoryService
                    .EbookingWhsOrderItemRepository
                    .GetAllReadonly()
                    .Where(x =>
                        x.woi_parent_id == ebookingOrder.pk &&
                        x.woi_parent_table == WhsOrderParentTable &&
                        x.woi_org_header_pk == orgHeaderPk)
                    .OrderBy(x => x.Id)
                    .ToListAsync();

                foreach (var item in ebookingItems)
                {
                    var wmsItem = WhsOrderSubmitMapper.CopyItem(item, ebookingOrder.pk);

                    await _repositoryService.WhsOrderItemRepository.InsertAsync(wmsItem);
                }
            }
            else
            {
                // Unlock 后重新 Submit：
                // 根据 PK 同步更新、新增、删除。
                await SyncUnlockedOrderItemsToWmsAsync(ebookingOrder.pk, orgHeaderPk);
            }

            #endregion

            // 先保存 WMS Order Item
            // 确保后续附件同步查询能够获取刚刚新增的 Item。

            await CurrentUnitOfWork.SaveChangesAsync();

            #region 11.1 同步及校验 Item 附件

            await SyncOrderItemDocumentsToWmsAsync(ebookingOrder.pk, orgHeaderPk);

            #endregion

            #region 12. 同步 WMS Address

            // EBooking 地址来源：EBOOKING_WHS_ORDER_ADDRESS
            // WMS 地址目标：WHS_ORDER_ADDRESS
            // WMS Order PK 与 EBooking Order PK 保持一致。

            // 1. 删除 WMS 原有地址
            var oldWmsAddresses = await _repositoryService.WhsOrderAddressRepository
                .GetAll()
                .Where(x =>
                    x.wso_order_pk == ebookingOrder.pk &&
                    (
                        x.wso_address_type == WhsOrderAddressType.Shipper ||
                        x.wso_address_type == WhsOrderAddressType.Consignee ||
                        x.wso_address_type == WhsOrderAddressType.NotifyParty
                    ))
                .ToListAsync();

            foreach (var oldAddress in oldWmsAddresses)
            {
                await _repositoryService.WhsOrderAddressRepository.DeleteAsync(oldAddress);
            }

            // 2. 查询 EBooking 新地址
            var ebookingAddresses = await _repositoryService
                .EbookingWhsOrderAddressRepository
                .GetAllReadonly()
                .Where(x =>
                    x.wso_order_pk == ebookingOrder.pk &&
                    x.wso_is_active == 1 &&
                    (
                        x.wso_address_type == WhsOrderAddressType.Shipper ||
                        x.wso_address_type == WhsOrderAddressType.Consignee ||
                        x.wso_address_type == WhsOrderAddressType.NotifyParty
                    ))
                .OrderBy(x => x.Id)
                .ToListAsync();

            // 3. 转换并保存到 WMS
            var wmsAddressEntities = new List<WHS_ORDER_ADDRESS>();

            foreach (var sourceAddress in ebookingAddresses)
            {
                var address = MapEbookingAddressToWmsAddress(sourceAddress, ebookingOrder.pk);

                if (address != null)
                {
                    wmsAddressEntities.Add(address);
                }
            }

            if (wmsAddressEntities.Any())
            {
                await _repositoryService.WhsOrderAddressRepository.InsertRangeAsync(wmsAddressEntities);
            }

            #endregion

            //#region 14. 同步 Item 级附件

            //await SyncOrderItemDocumentsToWmsAsync(ebookingOrder.pk, orgHeaderPk);

            //#endregion

            #region 15. 更新 EBooking 状态

            ebookingOrder.wso_status = EbookingOrderStatus.Submitted;

            await _repositoryService.EbookingWhsOrderRepository.UpdateAsync(ebookingOrder);

            #endregion


            #region 14. 返回

            return new WhsOrderSaveOutput
            {
                Id = whsOrder.Id,
                pk = whsOrder.pk,
                wso_consign_no = whsOrder.wso_consign_no
            };

            #endregion
        }

        /// <summary>
        /// 将 EBooking Order Address 转换成 WMS WHS_ORDER_ADDRESS。
        /// </summary>
        private static WHS_ORDER_ADDRESS MapEbookingAddressToWmsAddress(EBOOKING_WHS_ORDER_ADDRESS source, string orderPk)
        {
            if (source == null)
            {
                return null;
            }

            return new WHS_ORDER_ADDRESS
            {
                Id = 0,
                pk = Guid.NewGuid().ToString(),

                wso_order_pk = orderPk,

                wso_address_type = source.wso_address_type,
                wso_sequence = source.wso_sequence,

                wso_source_address_pk = source.wso_source_address_pk,
                wso_source_type = source.wso_source_type,

                wso_address_code = source.wso_address_code,

                wso_name = source.wso_name,
                wso_contact = source.wso_contact,
                wso_attn = source.wso_attn,

                wso_address_desc = source.wso_address_desc,

                wso_address1 = source.wso_address1,
                wso_address2 = source.wso_address2,
                wso_address3 = source.wso_address3,

                wso_state = source.wso_state,
                wso_postal_code = source.wso_postal_code,
                wso_country_code = source.wso_country_code,

                wso_tel = source.wso_tel,
                wso_mobile = source.wso_mobile,
                wso_fax = source.wso_fax,
                wso_email = source.wso_email,

                wso_ein_number = source.wso_ein_number,
                wso_vat_number = source.wso_vat_number,
                wso_usci = source.wso_usci,
                wso_gov_reg_num = source.wso_gov_reg_num,

                wso_is_active = 1
            };
        }

        public async Task<WhsOrderImportJsonOutput> ImportWhsBookingJsonAsync(WhsOrderImportJsonInput input)
        {

            var output = new WhsOrderImportJsonOutput();

            if (input == null || input.orders == null || !input.orders.Any())
            {
                throw new AppException("Import orders can not be empty.");
            }

            output.totalCount = input.orders.Count;

            for (var i = 0; i < input.orders.Count; i++)
            {
                var order = input.orders[i];

                var rowResult = new WhsOrderImportJsonRowOutput
                {
                    rowNumber = i + 1,
                    wso_so_number = order?.wso_so_number
                };

                try
                {
                    await _bookingImportNormalizeHelper.NormalizeAsync(order);

                    var saveResult = await Save(order);

                    rowResult.success = true;
                    rowResult.pk = saveResult.pk;
                    rowResult.wso_consign_no = saveResult.wso_consign_no;

                    output.successCount++;
                }
                catch (Exception ex)
                {
                    rowResult.success = false;
                    rowResult.reason = ex.Message;

                    output.failedCount++;
                }

                output.results.Add(rowResult);
            }

            return output;
        }

        /// <summary>
        /// WMS Order 是否允许修改 Order Line。
        ///
        /// 规则：
        /// 只有 Ordered 状态允许修改。
        /// PartialGeneratedOB / GeneratedOB / Received / Cancelled /
        /// 以及其他任何非 Ordered 状态全部禁止修改。
        /// </summary>
        private static bool IsWmsOrderLineEditable(WHS_ORDER order)
        {
            if (order == null)
            {
                return true;
            }

            return string.Equals(
                order.wso_shipment_status,
                WhsOrderStatus.Ordered,
                StringComparison.OrdinalIgnoreCase);
        }
        private static void EnsureWmsOrderLineEditable(WHS_ORDER order)
        {
            if (order == null)
            {
                return;
            }

            if (!IsWmsOrderLineEditable(order))
            {
                throw new AppException(
                    $"SO: {order.wso_consign_no} " +
                    $"can not be modified because WMS Order status is " +
                    $"[{order.wso_shipment_status}]. " +
                    $"Only Ordered status allows Order Line modification.");
            }
        }

        /// <summary>
        /// Unlock 后重新 Submit：
        /// 将 EBooking 最新 Order Line 同步到 WMS。
        ///
        /// 规则：
        /// 1. 相同 PK：更新 WMS Item；
        /// 2. EBooking 有、WMS 没有：新增 WMS Item；
        /// 3. WMS 有、EBooking 没有：删除 WMS Item；
        /// 4. WMS 必须为 Ordered；
        /// 5. 存在 Inbound 时禁止同步；
        /// 6. 删除前检查 Inbound Item 引用。
        /// </summary>
        private async Task SyncUnlockedOrderItemsToWmsAsync(string orderPk, string orgHeaderPk)
        {
            #region 1. 参数校验

            if (string.IsNullOrWhiteSpace(orderPk))
            {
                throw new AppException("Order PK cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                throw new AppException("Organization PK cannot be empty.");
            }

            orderPk = orderPk.Trim();
            orgHeaderPk = orgHeaderPk.Trim();

            #endregion

            #region 2. 查询并校验 WMS Order

            var wmsOrder = await _repositoryService
                .WhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == orderPk);

            if (wmsOrder == null)
            {
                throw new AppException(
                    "WMS Shipping Order does not exist.");
            }

            if (wmsOrder.wso_is_cancelled == 1)
            {
                throw new AppException(
                    "Cancelled WMS Shipping Order cannot be modified.");
            }

            EnsureWmsOrderLineEditable(wmsOrder);

            #endregion

            #region 3. Inbound 校验

            if (await HasRelatedInboundAsync(orderPk))
            {
                throw new AppException(
                    "Cannot synchronize Order Lines because " +
                    "an Inbound Order already exists.");
            }

            #endregion

            #region 4. 查询 EBooking Items

            var ebookingItems = await _repositoryService
                .EbookingWhsOrderItemRepository
                .GetAllReadonly()
                .Where(x =>
                    x.woi_parent_id == orderPk &&
                    x.woi_parent_table == WhsOrderParentTable &&
                    x.woi_org_header_pk == orgHeaderPk)
                .OrderBy(x => x.Id)
                .ToListAsync();

            #endregion

            #region 5. 查询 WMS Items

            var wmsItems = await _repositoryService
                .WhsOrderItemRepository
                .GetAll()
                .Where(x =>
                    x.woi_parent_id == orderPk &&
                    x.woi_parent_table == WhsTableCode.Whs)
                .OrderBy(x => x.Id)
                .ToListAsync();

            #endregion

            #region 6. PK 合法性及重复检查

            if (ebookingItems.Any(x =>
                    string.IsNullOrWhiteSpace(x.pk)) ||
                wmsItems.Any(x =>
                    string.IsNullOrWhiteSpace(x.pk)))
            {
                throw new AppException(
                    "Order Item PK cannot be empty.");
            }

            var ebookingPks = ebookingItems
                .Select(x => x.pk.Trim())
                .ToList();

            var wmsPks = wmsItems
                .Select(x => x.pk.Trim())
                .ToList();

            if (ebookingPks.Distinct(
                    StringComparer.OrdinalIgnoreCase).Count()
                != ebookingPks.Count)
            {
                throw new AppException(
                    "Duplicate EBooking Order Item PK detected.");
            }

            if (wmsPks.Distinct(
                    StringComparer.OrdinalIgnoreCase).Count()
                != wmsPks.Count)
            {
                throw new AppException(
                    "Duplicate WMS Order Item PK detected.");
            }

            #endregion

            #region 7. 建立 PK 映射

            var ebookingPkSet = new HashSet<string>(
                ebookingPks,
                StringComparer.OrdinalIgnoreCase);

            var wmsItemMap = wmsItems.ToDictionary(
                x => x.pk.Trim(),
                x => x,
                StringComparer.OrdinalIgnoreCase);

            #endregion

            #region 8. 更新 / 新增 WMS Item

            foreach (var ebookingItem in ebookingItems)
            {
                var itemPk = ebookingItem.pk.Trim();

                if (wmsItemMap.TryGetValue(itemPk, out var wmsItem))
                {
                    // 已存在：更新原 WMS Item。
                    WhsOrderSubmitMapper.UpdateItem(ebookingItem, wmsItem, orderPk);

                    // 显式同步 Item 附件 PK。
                    wmsItem.whs_doc_pk = ebookingItem.whs_doc_pk;

                    await _repositoryService.WhsOrderItemRepository.UpdateAsync(wmsItem);
                }
                else
                {
                    // EBooking 新增的 Item：同步新增到 WMS。
                    var newWmsItem = WhsOrderSubmitMapper.CopyItem(ebookingItem, orderPk);

                    newWmsItem.pk = itemPk;

                    // 显式同步 Item 附件 PK。
                    newWmsItem.whs_doc_pk = ebookingItem.whs_doc_pk;

                    await _repositoryService.WhsOrderItemRepository.InsertAsync(newWmsItem);
                }
            }

            #endregion

            #region 9. 删除 EBooking 已不存在的 WMS Item

            var wmsItemsToDelete = wmsItems
                .Where(x => !ebookingPkSet.Contains(x.pk.Trim()))
                .ToList();

            foreach (var wmsItem in wmsItemsToDelete)
            {
                // 再次确认所属订单，防止误删其他订单的 Item。
                if (wmsItem.woi_parent_id != orderPk ||
                    wmsItem.woi_parent_table != WhsTableCode.Whs)
                {
                    throw new AppException(
                        "Cannot delete a WMS Item belonging " +
                        "to another Shipping Order.");
                }

                // 检查是否已有 Inbound Item 引用。
                var hasInboundItemReference =
                    await _repositoryService
                        .WhsInboundItemRepository
                        .GetAllReadonly()
                        .AnyAsync(x =>
                            x.whs_order_item_pk == wmsItem.pk);

                if (hasInboundItemReference)
                {
                    throw new AppException(
                        "Cannot delete Order Line because an " +
                        "Inbound Item already references it. " +
                        $"Item PK: {wmsItem.pk}");
                }

                await _repositoryService.WhsOrderItemRepository.DeleteAsync(wmsItem);
            }

            #endregion
        }

        /// <summary>
        /// 同步并校验 Order Item 附件。
        /// 1. 校验 EBooking Item 附件 PK。
        /// 2. 校验 WHS_E_DOCS 文件记录存在。
        /// 3. 确保 WMS Item 的 whs_doc_pk 与 EBooking 一致。
        /// </summary>
        private async Task SyncOrderItemDocumentsToWmsAsync(string orderPk, string orgHeaderPk)
        {
            // 1. 查询 EBooking Items
            var ebookingItems = await _repositoryService
                .EbookingWhsOrderItemRepository
                .GetAllReadonly()
                .Where(x =>
                    x.woi_parent_id == orderPk &&
                    x.woi_parent_table == WhsOrderParentTable &&
                    x.woi_org_header_pk == orgHeaderPk)
                .ToListAsync();

            // 2. 收集全部附件 PK
            var allDocPks = ebookingItems
                .SelectMany(x => ParseDocPks(x.whs_doc_pk))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (allDocPks.Any())
            {
                // 3. 查询附件记录
                var documents = await _repositoryService
                    .WhsEDocsRepository
                    .GetAllReadonly()
                    .Where(x =>
                        x.parent_table == WhsOrderParentTable &&
                        x.related_key == orderPk &&
                        allDocPks.Contains(x.pk))
                    .Select(x => x.pk)
                    .ToListAsync();

                var existingDocPks = new HashSet<string>(documents, StringComparer.OrdinalIgnoreCase);

                // 4. 检查是否存在缺失附件
                var missingDocPks = allDocPks
                    .Where(x => !existingDocPks.Contains(x))
                    .ToList();

                if (missingDocPks.Any())
                {
                    throw new AppException(
                        "Order Item attachment records do not exist. " +
                        $"OrderPK={orderPk}, " +
                        $"DocumentPK={string.Join(",", missingDocPks)}");
                }
            }

            // 5. 查询 WMS Items
            var wmsItems = await _repositoryService
                .WhsOrderItemRepository
                .GetAll()
                .Where(x =>
                    x.woi_parent_id == orderPk &&
                    x.woi_parent_table == WhsTableCode.Whs)
                .ToListAsync();

            var wmsItemMap = wmsItems.ToDictionary(x => x.pk.Trim(), x => x, StringComparer.OrdinalIgnoreCase);

            // 6. 同步附件 PK
            foreach (var ebookingItem in ebookingItems)
            {
                var itemPk = ebookingItem.pk.Trim();

                if (!wmsItemMap.TryGetValue(itemPk, out var wmsItem))
                {
                    throw new AppException($"WMS Order Item does not exist. OrderPK={orderPk}, ItemPK={itemPk}");
                }

                wmsItem.whs_doc_pk = ebookingItem.whs_doc_pk;

                await _repositoryService.WhsOrderItemRepository.UpdateAsync(wmsItem);
            }

            await CurrentUnitOfWork.SaveChangesAsync();
        }

        #endregion

        private async Task<string> GetRequiredOrgHeaderPkForQueryPage()
        {
            //return "3FC3D4B8-E335-4B98-B3D0-205B71AAB7D3";
            var session = await _sessionManager.UserSession();
            return session?.org_header_pk;
        }
        private async Task<string> GetRequiredOrgHeaderPk()
        {
            var orgHeaderPk = await GetRequiredOrgHeaderPkForQueryPage();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                throw new AppException("User organization not found.");
            }

            return orgHeaderPk;
        }

        #region ebooking from upload 

        #region Booking Dto

        private const string BookingUploadFileType = "WSO";
        private const string BookingUploadFileTypeName = "Shipper Order Upload";
        private sealed class BookingUploadDocumentResult
        {
            public string DocumentPk { get; set; }

            public string FilePath { get; set; }

            public string FileName { get; set; }
        }
        /// <summary>
        /// 第三方 Booking 地址结构
        /// </summary>
        private sealed class ThirdPartyBookingAddressDto
        {
            public string add_name { get; set; }

            public string add_address_code { get; set; }

            public string add_address_desc { get; set; }

            public string add_contact { get; set; }

            public string add_attn { get; set; }

            public string add_email { get; set; }

            public string add_tel { get; set; }

            public string add_fax { get; set; }

            /// <summary>
            /// 通用税号。
            /// </summary>
            public string add_tax_no { get; set; }

            /// <summary>
            /// EIN，：PL5262819347。
            /// </summary>
            public string add_ein_number { get; set; }

            /// <summary>
            /// VAT Number，：NIP 838-10-00-827。
            /// </summary>
            public string add_vat_number { get; set; }

            /// <summary>
            /// 统一社会信用代码。
            /// </summary>
            public string add_usci { get; set; }
        }

        /// <summary>
        /// 第三方 Booking Order 临时解析对象
        /// </summary>
        private sealed class ParsedBookingOrder
        {
            public EbookingWhsOrderDetailOutput Order { get; set; }

            public ThirdPartyBookingAddressDto Shipper { get; set; }

            public ThirdPartyBookingAddressDto Consignee { get; set; }

            public ThirdPartyBookingAddressDto Others { get; set; }

            public ThirdPartyBookingMarketDto Market { get; set; }

            /// <summary>
            /// 根据 OCR Market + Plant ID 最终匹配到的 WHS_MARKET。
            /// </summary>
            public WHS_MARKET ResolvedMarket { get; set; }
        }

        /// <summary>
        /// 第三方 Booking Market 结构
        /// </summary>
        private sealed class ThirdPartyBookingMarketDto
        {
            public string market { get; set; }

            public string plant_id { get; set; }

            public string port_of_discharge { get; set; }

            public string destination { get; set; }

            public string shipping_mode { get; set; }

            public string port_code { get; set; }
        }
        #endregion

        /// <summary>
        /// 新增
        /// 上传 Booking 文件并调用 AI Booking 识别接口。
        /// 支持 PDF、XLSX。
        /// XLSX 会先转换成 PDF，再上传给第三方接口。
        /// 本接口只识别并返回数据，不保存 WHS Order。
        /// </summary>
        public async Task<WhsBookingFileRecognizeOutput> RecognizeWhsBookingFileAsync(string fileName, byte[] fileBytes, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new AppException("File name can not be empty.");
            }

            if (fileBytes == null || fileBytes.Length == 0)
            {
                throw new AppException("Upload file can not be empty.");
            }

            if (string.IsNullOrWhiteSpace(_facadeConfiguration.WarehouseOCRUrl))
            {
                throw new AppException("WhsBookingRecognition:WarehouseOCRUrl is not configured.");
            }

            var maxFileSizeMb = 30L;
            var maxFileSizeBytes = maxFileSizeMb * 1024L * 1024L;

            if (fileBytes.LongLength > maxFileSizeBytes)
            {
                throw new AppException($"The uploaded file can not exceed {maxFileSizeMb} MB.");
            }

            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();

            if (extension != ".pdf" && extension != ".xlsx")
            {
                throw new AppException("Only PDF and XLSX files are supported.");
            }

            // 避免客户端上传的文件名带目录信息。
            var uploadFileName = Path.GetFileName(fileName);

            if (string.IsNullOrWhiteSpace(uploadFileName))
            {
                uploadFileName = extension == ".pdf" ? $"booking_{Guid.NewGuid():N}.pdf" : $"booking_{Guid.NewGuid():N}.xlsx";
            }

            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };

            using (var timeoutCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                timeoutCancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(180));

                // 防止空报文失败时被重复记录。
                var failureLogged = false;

                try
                {
                    Logger.Info(
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                        $"开始调用 Booking 解析接口，" +
                        $"文件名：{uploadFileName}，" +
                        $"文件大小：{fileBytes.Length} bytes，" +
                        $"接口地址：{_facadeConfiguration.WarehouseOCRUrl}"
                    );

                    var responseJson = await _thirdPartyOCRApiClient.OCRAsync(_facadeConfiguration.WarehouseOCRUrl,
                            fileBytes,
                            uploadFileName,
                            contentType: contentType,
                            cancellationTokenSource:
                            timeoutCancellationTokenSource
                        );

                    if (string.IsNullOrWhiteSpace(responseJson))
                    {
                        failureLogged = true;

                        Logger.Info(
                            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                            $"Booking 解析接口调用失败，" +
                            $"文件名：{uploadFileName}，" +
                            $"失败原因：解析接口返回空报文。"
                        );

                        throw new AppException("Booking recognition service returned an empty response.");
                    }

                    // 第三方接口成功返回，记录完整解析报文。
                    Logger.Info(
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                        $"Booking 解析接口调用成功，" +
                        $"文件名：{uploadFileName}，" +
                        $"解析结果：{responseJson}"
                    );

                    #region 转换识别结果

                    var recognizeResult = await MapBookingRecognitionResponseAsync(responseJson, cancellationToken);

                    recognizeResult ??= new WhsBookingFileRecognizeOutput
                    {
                        orders = new List<EbookingWhsOrderDetailOutput>()
                    };

                    recognizeResult.orders ??= new List<EbookingWhsOrderDetailOutput>();

                    #endregion

                    #region 获取识别结果中的关联信息

                    var firstOrder = recognizeResult.orders.FirstOrDefault(x => x != null);

                    var warehousePk = firstOrder?.wso_warehouse_pk;

                    //新增识别时还没有系统生成的 wso_consign_no，
                    //可以先使用 Booking Reference 作为 ref_no 和路径目录。

                    var referenceNo = firstOrder?.wso_booking_reference;

                    #endregion

                    #region 保存原始上传文件并写入 WHS_E_DOCS

                    var document = await SaveBookingUploadDocumentAsync(uploadFileName, fileBytes, orderPk: null, referenceNo: referenceNo, warehousePk: warehousePk);

                    recognizeResult.document_pk = document.DocumentPk;

                    recognizeResult.orders.ForEach((item) =>
                    {
                        item.document_pk = document.DocumentPk;
                    });

                    recognizeResult.file_path = document.FilePath;

                    recognizeResult.file_name = document.FileName;

                    #endregion

                    return recognizeResult;
                }
                catch (OperationCanceledException ex)
                    when (!cancellationToken.IsCancellationRequested)
                {
                    Logger.Info(
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                        $"Booking 解析接口调用失败，" +
                        $"文件名：{uploadFileName}，" +
                        $"失败原因：接口调用超时，超时时间为 180 秒，" +
                        $"异常信息：{ex}"
                    );

                    throw new AppException("Booking recognition service timed out after 180 seconds.");
                }
                catch (OperationCanceledException ex)
                    when (cancellationToken.IsCancellationRequested)
                {
                    Logger.Info(
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                        $"Booking 解析接口调用失败，" +
                        $"文件名：{uploadFileName}，" +
                        $"失败原因：客户端取消了请求，" +
                        $"异常信息：{ex}"
                    );

                    throw;
                }
                catch (HttpRequestException ex)
                {
                    Logger.Info(
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                        $"Booking 解析接口调用失败，" +
                        $"文件名：{uploadFileName}，" +
                        $"失败原因：无法连接 Booking 解析接口，" +
                        $"异常信息：{ex}"
                    );

                    throw new AppException("Unable to connect to Booking recognition service. " + $"Error: [{ex.Message}]");
                }
                catch (AppException ex)
                {
                    if (!failureLogged)
                    {
                        Logger.Info(
                            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                            $"Booking 解析处理失败，" +
                            $"文件名：{uploadFileName}，" +
                            $"失败原因：{ex}"
                        );
                    }

                    throw;
                }
                catch (Exception ex)
                {
                    Logger.Info(
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} " +
                        $"Booking 解析处理失败，" +
                        $"文件名：{uploadFileName}，" +
                        $"失败原因：{ex}"
                    );

                    throw;
                }
            }

        }

        /// <summary>
        /// 重新上传 Booking 文件并更新指定 WHS Order。
        ///
        /// 规则：
        /// 1. 必须传入 Order PK；
        /// 2. Order 不存在时禁止更新；
        /// 3. Received 状态禁止更新；
        /// 4. 调用现有 Booking 文件识别逻辑，不重复实现 OCR / Market / Address 等逻辑；
        /// 5. 一个 Order PK 只能对应一个识别出来的 Order；
        /// 6. Carrier SO 手动维护的字段不被识别结果清空；
        /// 7. 最终仍然调用现有 Save 方法更新 Order、Item、Address；
        /// 8. 返回结构与 RecognizeWhsBookingFileAsync 完全一致。
        /// </summary>
        public async Task<WhsBookingFileRecognizeOutput> UpdateWhsBookingFileAsync(string orderPk, string fileName, byte[] fileBytes, CancellationToken cancellationToken = default)
        {
            #region 1. 校验 Order PK

            if (string.IsNullOrWhiteSpace(orderPk))
            {
                throw new AppException("Order PK can not be empty.");
            }

            var normalizedOrderPk = orderPk.Trim();

            #endregion

            #region 2. 查询当前 WHS Order
            var orgHeaderPk = await GetRequiredOrgHeaderPk();

            var existingOrder = await _repositoryService
                .EbookingWhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.pk == normalizedOrderPk &&
                    x.wso_org_header_pk == orgHeaderPk &&
                    x.wso_is_cancelled == 0,
                    cancellationToken);

            if (existingOrder == null)
            {
                throw new AppException(
                    "Shipping Order does not exist or access denied.");
            }
            #endregion

            #region 3. Booking File Update 状态校验

            var wmsOrder = await _repositoryService
                .WhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(
                    x => x.pk == existingOrder.pk,
                    cancellationToken);

            // Pending Approve 禁止修改。
            if (string.Equals(
                existingOrder.wso_status,
                EbookingOrderStatus.PendingApprove,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException(
                    "Shipping Order is pending unlock approval.");
            }

            // 只有 Draft 可以重新上传 Booking。
            if (!string.Equals(
                existingOrder.wso_status,
                EbookingOrderStatus.Draft,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException(
                    "Only Draft Shipping Orders can update Booking files.");
            }

            // WMS 必须仍允许编辑。
            EnsureWmsOrderLineEditable(wmsOrder);

            // EBooking 自己已经 Received，也不能修改。
            if (string.Equals(existingOrder.wso_shipment_status, WhsOrderStatus.Received, StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException("Received Shipping Orders cannot be modified.");
            }

            // WMS Order 已经存在，说明可能是解锁后的 Draft。
            if (wmsOrder != null)
            {
                if (await HasRelatedInboundAsync(existingOrder.pk))
                {
                    throw new AppException(
                        "Shipping Order already has an Inbound Order. " +
                        "Cannot update Booking file.");
                }
            }

            #endregion

            #region 4. 调用原来的 Booking 文件识别接口

            var recognizeResult = await RecognizeWhsBookingFileAsync(
                fileName,
                fileBytes,
                cancellationToken
            );

            #endregion

            #region 5. 没有识别到 Order

            if (recognizeResult?.orders == null || recognizeResult.orders.Count == 0)
            {
                return recognizeResult ?? new WhsBookingFileRecognizeOutput
                {
                    orders = new List<EbookingWhsOrderDetailOutput>()
                };
            }

            #endregion

            #region 6. 更新场景只允许对应一个 Order

            if (recognizeResult.orders.Count > 1)
            {
                throw new AppException(
                    $"The uploaded Booking file recognized {recognizeResult.orders.Count} orders. " +
                    "Only one order can be used when modifying an existing WHS Order."
                );
            }

            var recognizedOrder = recognizeResult.orders.First();

            if (recognizedOrder != null)
            {
                recognizedOrder.Id = existingOrder.Id;
                recognizedOrder.pk = existingOrder.pk;

                recognizedOrder.wso_shipment_status = existingOrder.wso_shipment_status;

                recognizedOrder.wso_consign_no = existingOrder.wso_consign_no;

                recognizedOrder.wso_is_cancelled = existingOrder.wso_is_cancelled;

                #region 修改时保留原 Warehouse

                if (!string.IsNullOrWhiteSpace(existingOrder.wso_warehouse_pk))
                {
                    var existingWarehouse = await _repositoryService.WhsWarehouseRepository
                        .GetAllReadonly()
                        .FirstOrDefaultAsync(x => x.pk == existingOrder.wso_warehouse_pk, cancellationToken);

                    recognizedOrder.wso_warehouse_pk = existingOrder.wso_warehouse_pk;

                    recognizedOrder.wso_warehouse_code = existingWarehouse?.warehouse_code;
                }


                #endregion
            }

            #endregion

            #region 修改场景保留原 SO Number

            if (!string.IsNullOrWhiteSpace(existingOrder.wso_so_number))
            {
                recognizedOrder.wso_so_number = existingOrder.wso_so_number;

                var carrierSo = await _repositoryService.WhsCarrierSoRepository.GetAllReadonly()
                    .Where(x => x.carrier_so_number == existingOrder.wso_so_number)
                    .FirstOrDefaultAsync();


                if (carrierSo != null)
                {
                    recognizedOrder.wso_discharge_port = carrierSo.port_of_discharge;
                    recognizedOrder.wso_discharge_port_name = carrierSo.port_of_discharge;
                    recognizedOrder.wso_load_port = carrierSo.port_of_load;
                    recognizedOrder.wso_load_port_name = carrierSo.port_of_load;
                    recognizedOrder.wso_etd = carrierSo.etd;
                    recognizedOrder.wso_eta = carrierSo.eta;
                    recognizedOrder.wso_port_cargo_cut_off_date = carrierSo.cy_cut_off;
                    recognizedOrder.wso_intended_vessel = carrierSo.vessel;
                    recognizedOrder.wso_place_of_delivery = carrierSo.final_destination_name;
                    recognizedOrder.wso_place_of_delivery_name = carrierSo.final_destination_name;
                    recognizedOrder.wso_si_cut_off = carrierSo.si_cut_off;
                    recognizedOrder.wso_vgm_cut_off_date = carrierSo.vgm_cut_off;
                    recognizedOrder.wso_doc_cut_off_date = carrierSo.doc_cut_off;
                    recognizedOrder.wso_port_cargo_cut_off_date = carrierSo.cy_cut_off;

                    var carrierSoContainer = await _repositoryService.WhsOrderContainerRepository.GetAllReadonly()
                   .Where(a => a.carrier_so_pk == carrierSo.pk).ToListAsync();

                    List<WhsOrderContainerDtoOutput> containerDtoOutputs = new List<WhsOrderContainerDtoOutput>();

                    foreach (var item in carrierSoContainer)
                    {
                        containerDtoOutputs.Add(new WhsOrderContainerDtoOutput()
                        {
                            pk = item.pk,
                            is_cancel = item.is_cancel,
                            seal_number = item.seal_number,
                            container_number = item.container_number,
                            container_type = item.container_type
                        });
                    }

                    recognizedOrder.so_container = containerDtoOutputs;

                }
            }

            #endregion

            #region 绑定上传文件到现有 WHS Order

            await BindBookingUploadDocumentAsync(
                recognizeResult.document_pk,
                existingOrder.pk,
                existingOrder.wso_consign_no,
                existingOrder.wso_warehouse_pk,
                cancellationToken);

            #endregion

            #region 7. 只返回识别结果，不保存

            return recognizeResult;

            #endregion
        }

        /// <summary>
        /// 将第三方 Booking 识别结果转换成系统 WhsOrderSaveInput。
        /// 处理规则：
        /// Shipper：保留 OCR + ORG_HEADER 补充逻辑；
        /// Consignee / Notify：根据最终匹配到的 WHS_MARKET.pk，
        /// 从 WHS_MARKET_PARTY 获取；
        /// Market 来源优先级：
        /// market.market -> wso_market -> order.market -> item.woi_market；
        /// WHS_MARKET.market 支持 "/" 组合 Market 匹配；
        /// Market 命中多条时使用 Plant ID 继续定位；
        /// 最终无法唯一确定 Market 时抛出异常；
        /// item_list 中原有的 woi_market 保留，不被主 Market 覆盖；
        /// Notify Party.same_as_consignee = 1 时使用 Consignee 地址。
        /// </summary>
        private async Task<WhsBookingFileRecognizeOutput> MapBookingRecognitionResponseAsync(string responseJson, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(responseJson))
            {
                throw new AppException("Booking recognition response can not be empty.");
            }

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            using var jsonDocument = JsonDocument.Parse(responseJson);

            var orderElements = GetThirdPartyOrderElements(
                jsonDocument.RootElement
            );

            if (!orderElements.Any())
            {
                return new WhsBookingFileRecognizeOutput
                {
                    orders = new List<EbookingWhsOrderDetailOutput>()
                };
            }

            var parsedOrders = new List<ParsedBookingOrder>();

            foreach (var orderElement in orderElements)
            {
                var normalizedOrderJson = NormalizeBookingBooleanToInt(orderElement.GetRawText());

                normalizedOrderJson = NormalizeBookingNumberPrecision(normalizedOrderJson);

                // 必须使用格式化后的 normalizedOrderJson。
                var order = JsonSerializer.Deserialize<EbookingWhsOrderDetailOutput>(normalizedOrderJson, jsonOptions);

                if (order == null)
                    continue;

                //1.Carrier SO number不用import, 是用户手动选的
                //2.POD, POL, ETD, ETA, CY Cut - Off,Intended Vessel, Place of Delivery, 不用import,
                //是用户手动选的Carrier SO带出的数据
                //3.Delivery Mode自己选

                order.wso_est_delivery = order.wso_delivery_due_date;
                order.wso_so_number = null;
                order.wso_load_port = null;
                order.wso_load_port_name = null;
                order.wso_discharge_port = null;
                order.wso_discharge_port_name = null;
                order.wso_etd = null;
                order.wso_eta = null;
                order.wso_port_cargo_cut_off_date = null;
                order.wso_intended_vessel = null;
                order.wso_place_of_delivery = null;
                order.wso_place_of_delivery_name = null;
                order.wso_delivery_mode = null;

                // 兼容旧报文：旧报文使用 wso_shipment_type，
                // 新报文使用 wso_trade_type。
                var recognizedTradeType = order.wso_trade_type;

                if (string.IsNullOrWhiteSpace(recognizedTradeType) && orderElement.TryGetProperty("wso_shipment_type", out var shipmentTypeElement)
                    && shipmentTypeElement.ValueKind == JsonValueKind.String)
                {
                    recognizedTradeType = shipmentTypeElement.GetString();
                }

                // 只允许 TRADE 或 DI；
                // 识别不到或识别到其他值时，默认 TRADE。
                order.wso_trade_type = NormalizeBookingTradeType(recognizedTradeType);

                order.item_list ??= new List<EbookingWhsOrderItemOutput>();
                #region Booking SO Item 明细合并

                // 与 WMS 的 SO OCR 解析使用相同规则：
                // Market + Invoice No + Packing List No + Desc + Item Code
                //
                // 五个字段相同的 Item 合并为一条。
                // 数量、重量、体积进行累加。
                // Battery / DG / Palletization 任意为 1，结果为 1。
                // 其他字段保留第一条。

                var originalItemCount = order.item_list.Count;

                order.item_list = MergeEbookingBookingItems(order.item_list);

                Logger.Info(
                    $"EBooking SO Item merge completed. " +
                    $"Booking Reference: [{order.wso_booking_reference}], " +
                    $"Original Count: {originalItemCount}, " +
                    $"Merged Count: {order.item_list.Count}, " +
                    $"Reduced Count: {originalItemCount - order.item_list.Count}");

                #endregion

                var shipper = ReadThirdPartyAddress(orderElement, "shipper", jsonOptions);

                var consignee = ReadThirdPartyAddress(orderElement, "consignee", jsonOptions);

                var others = ReadThirdPartyAddress(orderElement, "notify", jsonOptions)
                    ?? ReadThirdPartyAddress(orderElement, "others", jsonOptions);

                var thirdPartyMarket = ReadThirdPartyMarket(orderElement, jsonOptions);

                #region 过滤 OCR 返回的空 Order

                // OCR 有时会在 orders 数组中返回完全空的占位对象。
                // 空 Order 不应该参与后续 Market / Address / Party Master 解析。
                var hasBookingData = (order.item_list != null && order.item_list.Any(x => x != null))
                    || !string.IsNullOrWhiteSpace(order.wso_market)
                    || !string.IsNullOrWhiteSpace(order.wso_booking_reference)
                    || !string.IsNullOrWhiteSpace(order.wso_delivery_due_date)
                    || !string.IsNullOrWhiteSpace(thirdPartyMarket?.market)
                    || !string.IsNullOrWhiteSpace(shipper?.add_name)
                    || !string.IsNullOrWhiteSpace(consignee?.add_name)
                    || !string.IsNullOrWhiteSpace(others?.add_name);

                if (!hasBookingData)
                {
                    continue;
                }

                #endregion

                parsedOrders.Add(new ParsedBookingOrder
                {
                    Order = order,
                    Shipper = shipper,
                    Consignee = consignee,
                    Others = others,
                    Market = thirdPartyMarket
                });
            }

            if (!parsedOrders.Any())
            {
                return new WhsBookingFileRecognizeOutput
                {
                    orders = new List<EbookingWhsOrderDetailOutput>()
                };
            }

            #region 查询当前部门默认 Warehouse

            var defaultWarehouse = await GetCurrentDeptDefaultWarehouseAsync(cancellationToken);

            #endregion

            #region 批量查询 ORG_HEADER

            var organizationNames = parsedOrders
                                    .Select(x => x.Shipper?.add_name)
                                    .Where(x => !string.IsNullOrWhiteSpace(x))
                                    .Select(x => x.Trim())
                                    .Distinct(StringComparer.OrdinalIgnoreCase)
                                    .ToList();

            var organizationDictionary = new Dictionary<string, ORG_HEADER>(StringComparer.OrdinalIgnoreCase);

            if (organizationNames.Any())
            {
                var organizations = await _repositoryService.OrgHeaderRepository
                    .GetAllReadonly()
                    .Where(x => x.org_full_name != null && organizationNames.Contains(x.org_full_name.Trim()))
                    .ToListAsync(cancellationToken);

                organizationDictionary = organizations
                    .Where(x => !string.IsNullOrWhiteSpace(x.org_full_name))
                    .GroupBy(x => x.org_full_name.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
            }

            #endregion

            #region 查询 WHS Market，并根据 OCR Market + Plant ID 解析最终 Market

            // Market 主数据量不大。
            // 这里全部读取 Active Market，后续在内存中处理 "/" 组合 Market。
            var whsMarketList = await _repositoryService.WhsMarketRepository
                .GetAllReadonly()
                .Where(x => x.is_active == 1)
                .ToListAsync(cancellationToken);

            if (!whsMarketList.Any())
            {
                throw new AppException("WHS Market Master Data is empty.");
            }

            foreach (var parsedOrder in parsedOrders)
            {
                if (parsedOrder == null || parsedOrder.Order == null)
                {
                    continue;
                }

                parsedOrder.ResolvedMarket =
                    ResolveBookingMarketEntity(
                        parsedOrder.Market,
                        parsedOrder.Order,
                        whsMarketList);
            }

            #endregion

            #region 批量查询 WHS Market Party

            var resolvedMarketPks = parsedOrders
                .Where(x =>
                    x?.ResolvedMarket != null &&
                    !string.IsNullOrWhiteSpace(
                        x.ResolvedMarket.pk))
                .Select(x => x.ResolvedMarket.pk.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var marketParties = await _repositoryService.WhsMarketPartyRepository
                .GetAllReadonly()
                .Where(x =>
                    x.is_active == 1 &&
                    resolvedMarketPks.Contains(
                        x.whs_market_pk))
                .ToListAsync(cancellationToken);

            #endregion

            #region 组装最终返回结果

            foreach (var parsedOrder in parsedOrders)
            {
                var order = parsedOrder.Order;

                #region Market

                var marketEntity = parsedOrder.ResolvedMarket;

                var resolvedMarket = MapWhsMarketToInput(marketEntity, parsedOrder.Market);

                order.market = resolvedMarket;

                order.wso_market_pk = marketEntity.pk;

                // 主表 Market 使用 Market Master 的 so_market。
                // Group Market 完整名称仍保留在 order.market.market。
                order.wso_market = FirstNotEmpty(marketEntity.so_market, marketEntity.market);

                if (string.IsNullOrWhiteSpace(order.wso_plant_id))
                {
                    order.wso_plant_id = marketEntity.plant_id;
                }

                #endregion

                #region Shipper

                // Shipper 当前 Party Master 没数据，
                // 暂时保留原逻辑。
                order.shipper = await ResolveBookingAddress(parsedOrder.Shipper, organizationDictionary);

                var shipperCode = await QueryBookingOrganizationCodeAsync(parsedOrder.Shipper, "SHIPPER");

                if (!string.IsNullOrWhiteSpace(shipperCode))
                {
                    order.shipper.add_address_code = shipperCode;
                }

                #endregion

                #region Consignee / Notify

                var consigneeParty = ResolveMarketParty(marketEntity, marketParties, "CONSIGNEE");

                if (consigneeParty == null)
                {
                    throw new AppException(
                        $"Consignee Party Master Data not found. " +
                        $"Market: {marketEntity.market}, " +
                        $"Plant: {marketEntity.plant_id}, " +
                        $"Market PK: {marketEntity.pk}");
                }

                var notifyParty = ResolveMarketParty(marketEntity, marketParties, "NOTIFY");

                if (notifyParty == null)
                {
                    throw new AppException(
                        $"Notify Party Master Data not found. " +
                        $"Market: {marketEntity.market}, " +
                        $"Plant: {marketEntity.plant_id}, " +
                        $"Market PK: {marketEntity.pk}");
                }

                order.consignee = MapMarketPartyToAddress(consigneeParty, marketEntity.consignee_code);

                if (notifyParty != null && notifyParty.same_as_consignee == 1)
                {
                    order.notify_party = MapMarketPartyToAddress(consigneeParty, marketEntity.consignee_code);
                }
                else
                {
                    order.notify_party = MapMarketPartyToAddress(notifyParty, marketEntity.notify_party_code);
                }

                #endregion

                #region 明细处理

                order.item_list ??= new List<EbookingWhsOrderItemOutput>();

                foreach (var item in order.item_list)
                {
                    if (item == null)
                    {
                        continue;
                    }

                    item.woi_market_pk = string.IsNullOrWhiteSpace(resolvedMarket.pk)
                            ? null
                            : resolvedMarket.pk;

                    if (!string.IsNullOrWhiteSpace(item.woi_market))
                    {
                        item.woi_market = item.woi_market.Trim();
                    }

                    if (string.IsNullOrWhiteSpace(item.woi_plant_id))
                    {
                        item.woi_plant_id = FirstNotEmpty(order.wso_plant_id, resolvedMarket.plant_id);
                    }

                    item.woi_item = item.woi_item_code;
                }

                #endregion

                #region Warehouse 处理

                // Warehouse 不使用 OCR 识别值，
                // 统一根据当前登录用户部门关联的 Warehouse 进行回填。
                order.wso_warehouse_pk = defaultWarehouse.pk;

                // 如果 WhsOrderSaveInput 中已经有 warehouse_code 字段，
                // 同时回填 Warehouse Code。
                order.wso_warehouse_code = defaultWarehouse.warehouse_code;

                #endregion
            }

            #endregion

            return new WhsBookingFileRecognizeOutput
            {
                orders = parsedOrders
                    .Select(x => x.Order)
                    .ToList()
            };
        }

        #region EBooking SO Item Merge

        /// <summary>
        /// EBooking Booking OCR 明细合并。
        ///
        /// 合并条件：
        /// 1. Market 相同；
        /// 2. Invoice No 相同；
        /// 3. Packing List No 相同；
        /// 4. Description 相同；
        /// 5. Item Code 相同。
        ///
        /// 合并规则：
        /// 1. Gross Weight 累加；
        /// 2. Net Weight 累加；
        /// 3. Outer Pack 累加；
        /// 4. Pieces 累加；
        /// 5. Volume 累加；
        /// 6. Battery / DG / Palletization 任意为 1，合并后为 1；
        /// 7. 其他字段保留第一条数据。
        ///
        /// 注意：完全相同的重复行也会累加，不会直接删除。
        /// </summary>
        private static List<EbookingWhsOrderItemOutput> MergeEbookingBookingItems(List<EbookingWhsOrderItemOutput> items)
        {
            if (items == null || items.Count == 0)
            {
                return new List<EbookingWhsOrderItemOutput>();
            }

            var validItems = items.Where(x => x != null).ToList();

            if (validItems.Count <= 1)
            {
                return validItems;
            }

            #region 根据五个字段分组

            var groupedItems = validItems
                .GroupBy(x => new
                {
                    Market = NormalizeEbookingItemMergeKey(x.woi_market),
                    InvoiceNo = NormalizeEbookingItemMergeKey(x.woi_invoice_no),
                    PackListNo = NormalizeEbookingItemMergeKey(x.woi_packlist_no),
                    Desc = NormalizeEbookingItemMergeKey(x.woi_desc),
                    ItemCode = NormalizeEbookingItemMergeKey(x.woi_item_code)
                })
                .ToList();

            #endregion

            var result = new List<EbookingWhsOrderItemOutput>();

            foreach (var group in groupedItems)
            {
                var mergedItem = group.First();

                // 只有一条，不需要合并。
                if (group.Count() == 1)
                {
                    result.Add(mergedItem);
                    continue;
                }

                #region 数量 / 重量 / 体积累加
                mergedItem.woi_gross_wt = group.Sum(x => x.woi_gross_wt);
                mergedItem.woi_net_wt = group.Sum(x => x.woi_net_wt);
                mergedItem.woi_outer_pack = group.Sum(x => x.woi_outer_pack);
                mergedItem.woi_pieces = group.Sum(x => x.woi_pieces);
                mergedItem.woi_volume = group.Sum(x => x.woi_volume);
                #endregion

                #region 布尔字段处理

                // 任意一条包含 Battery，则合并后包含 Battery。
                mergedItem.woi_is_battery_included = group.Any(x => x.woi_is_battery_included == 1) ? 1 : 0;

                // 任意一条为 Dangerous Goods，则合并后为 1。
                mergedItem.woi_is_dg = group.Any(x => x.woi_is_dg == 1) ? 1 : 0;

                // 任意一条需要 Palletization，则合并后为 1。
                mergedItem.woi_is_palletization = group.Any(x => x.woi_is_palletization == 1) ? 1 : 0;

                #endregion

                // 其余字段保留第一条明细。
                result.Add(mergedItem);
            }

            return result;
        }

        /// <summary>
        /// EBooking SO Item 合并 Key 标准化。
        /// 1. null / 空字符串统一为空；
        /// 2. 去除首尾空白；
        /// 3. 连续空白统一成一个空格；
        /// 4. 忽略大小写；
        /// 5. 不修改实际返回字段的原始内容。
        /// </summary>
        private static string NormalizeEbookingItemMergeKey(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var normalizedValue = Regex.Replace(value.Trim(), @"\s+", " ");

            return normalizedValue.ToUpperInvariant();
        }

        #endregion

        #region 统一处理 Booking 识别 JSON 中的数字精度。
        /// <summary>
        /// 统一处理 Booking 识别 JSON 中的数字精度。
        ///
        /// 处理规则：
        /// 1. 重量、体积相关字段保留 3 位小数；
        /// 2. 数量相关字段保留 2 位小数；
        /// 3. 使用四舍五入，0.5 时远离 0；
        /// 4. 支持嵌套对象和数组。
        /// </summary>
        private static string NormalizeBookingNumberPrecision(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return json;

            var rootNode = JsonNode.Parse(json);

            if (rootNode == null)
                return json;

            NormalizeBookingNumberPrecisionNode(rootNode);

            return rootNode.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = false
            });
        }

        /// <summary>
        /// 将 Booking 识别结果中数据库为 int 类型的布尔字段转换为 0/1。
        ///
        /// 转换规则：
        /// false -> 0
        /// true  -> 1
        ///
        /// 当前处理字段：
        /// 1. woi_is_battery_included
        /// 2. woi_is_dg
        /// 3. woi_is_palletization
        ///
        /// 同时兼容第三方已经返回 0、1、"0"、"1"、"true"、"false" 的情况。
        /// </summary>
        /// <summary>
        /// 将第三方返回的布尔类型字段统一转换成数据库使用的 0/1。
        /// 会递归处理 item_list 等嵌套对象。
        /// </summary>
        private static string NormalizeBookingBooleanToInt(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return json;
            }

            JsonNode rootNode;

            try
            {
                rootNode = JsonNode.Parse(json);
            }
            catch (JsonException)
            {
                // 保留原始 JSON，由后面的反序列化统一抛出格式错误。
                return json;
            }

            if (rootNode == null)
            {
                return json;
            }

            NormalizeBookingBooleanNode(rootNode);

            return rootNode.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = false
            });
        }

        private static readonly HashSet<string> BookingBooleanIntFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "woi_is_battery_included",
            "woi_is_dg",
            "woi_is_palletization"
        };

        /// <summary>
        /// 递归查找需要转换的布尔字段。
        /// </summary>
        private static void NormalizeBookingBooleanNode(JsonNode node)
        {
            if (node is JsonObject jsonObject)
            {
                // ToList 避免遍历过程中修改 JsonObject。
                foreach (var property in jsonObject.ToList())
                {
                    if (BookingBooleanIntFields.Contains(property.Key))
                    {
                        jsonObject[property.Key] =
                            ConvertBookingBooleanValueToInt(property.Value);

                        continue;
                    }

                    if (property.Value != null)
                    {
                        NormalizeBookingBooleanNode(property.Value);
                    }
                }

                return;
            }

            if (node is JsonArray jsonArray)
            {
                foreach (var item in jsonArray)
                {
                    if (item != null)
                    {
                        NormalizeBookingBooleanNode(item);
                    }
                }
            }
        }

        /// <summary>
        /// 将单个字段值转换成 0/1。
        /// </summary>
        private static int ConvertBookingBooleanValueToInt(JsonNode value)
        {
            if (value == null)
            {
                return 0;
            }

            // 使用 JsonElement 判断原始 JSON 类型，避免类型转换异常。
            using var document = JsonDocument.Parse(value.ToJsonString());

            var element = document.RootElement;

            switch (element.ValueKind)
            {
                case JsonValueKind.True:
                    return 1;

                case JsonValueKind.False:
                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    return 0;

                case JsonValueKind.Number:
                    if (element.TryGetDecimal(out var numberValue))
                    {
                        return numberValue == 0 ? 0 : 1;
                    }

                    return 0;

                case JsonValueKind.String:
                    {
                        var stringValue = element.GetString()?.Trim();

                        if (string.IsNullOrWhiteSpace(stringValue))
                        {
                            return 0;
                        }

                        if (string.Equals(
                                stringValue,
                                "true",
                                StringComparison.OrdinalIgnoreCase)
                            || string.Equals(
                                stringValue,
                                "yes",
                                StringComparison.OrdinalIgnoreCase)
                            || string.Equals(
                                stringValue,
                                "y",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            return 1;
                        }

                        if (string.Equals(
                                stringValue,
                                "false",
                                StringComparison.OrdinalIgnoreCase)
                            || string.Equals(
                                stringValue,
                                "no",
                                StringComparison.OrdinalIgnoreCase)
                            || string.Equals(
                                stringValue,
                                "n",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            return 0;
                        }

                        if (decimal.TryParse(stringValue, out var numbervalue))
                        {
                            return numbervalue == 0 ? 0 : 1;
                        }

                        return 0;
                    }

                default:
                    return 0;
            }
        }

        /// <summary>
        /// 递归查找 JSON 中需要转换的布尔字段。
        /// </summary>
        private static void NormalizeBookingBooleanToIntNode(JsonNode node)
        {
            if (node == null)
            {
                return;
            }

            if (node is JsonObject jsonObject)
            {
                // 转成 List，避免遍历时修改 JsonObject 导致异常。
                foreach (var property in jsonObject.ToList())
                {
                    if (property.Value == null)
                    {
                        continue;
                    }

                    if (IsBookingIntBooleanField(property.Key)
                        && TryConvertBookingBooleanToInt(
                            property.Value,
                            out var convertedNode))
                    {
                        jsonObject[property.Key] = convertedNode;
                        continue;
                    }

                    NormalizeBookingBooleanToIntNode(property.Value);
                }

                return;
            }

            if (node is JsonArray jsonArray)
            {
                foreach (var item in jsonArray)
                {
                    if (item != null)
                    {
                        NormalizeBookingBooleanToIntNode(item);
                    }
                }
            }
        }

        /// <summary>
        /// 判断字段是否为数据库 int 类型的布尔字段。
        /// </summary>
        private static bool IsBookingIntBooleanField(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return false;
            }

            return string.Equals(
                       propertyName,
                       "woi_is_battery_included",
                       StringComparison.OrdinalIgnoreCase)
                   || string.Equals(
                       propertyName,
                       "woi_is_dg",
                       StringComparison.OrdinalIgnoreCase)
                   || string.Equals(
                       propertyName,
                       "woi_is_palletization",
                       StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 将 bool、数字或字符串形式的布尔值统一转换为数据库使用的 0/1。
        /// </summary>
        private static bool TryConvertBookingBooleanToInt(JsonNode valueNode, out JsonNode convertedNode)
        {
            convertedNode = null;

            if (valueNode is not JsonValue jsonValue)
            {
                return false;
            }

            // JSON bool：false / true
            if (jsonValue.TryGetValue<bool>(out var boolValue))
            {
                convertedNode = JsonValue.Create(boolValue ? 1 : 0);

                return true;
            }

            // JSON int：0 / 1
            if (jsonValue.TryGetValue<int>(out var intValue))
            {
                convertedNode = JsonValue.Create(intValue == 0 ? 0 : 1);

                return true;
            }

            // JSON long：0 / 1
            if (jsonValue.TryGetValue<long>(out var longValue))
            {
                convertedNode = JsonValue.Create(longValue == 0 ? 0 : 1);

                return true;
            }

            // 字符串："false"、"true"、"0"、"1"
            if (jsonValue.TryGetValue<string>(out var stringValue))
            {
                if (string.IsNullOrWhiteSpace(stringValue))
                {
                    convertedNode = JsonValue.Create(0);
                    return true;
                }

                var normalizedValue = stringValue.Trim();

                if (string.Equals(normalizedValue, "true", StringComparison.OrdinalIgnoreCase))
                {
                    convertedNode = JsonValue.Create(1);
                    return true;
                }

                if (string.Equals(normalizedValue, "false", StringComparison.OrdinalIgnoreCase))
                {
                    convertedNode = JsonValue.Create(0);
                    return true;
                }

                if (int.TryParse(normalizedValue, out var parsedValue))
                {
                    convertedNode = JsonValue.Create(
                        parsedValue == 0 ? 0 : 1
                    );

                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 递归处理 JSON 节点。
        /// </summary>
        private static void NormalizeBookingNumberPrecisionNode(JsonNode node)
        {
            if (node == null)
                return;

            if (node is JsonObject jsonObject)
            {
                // 使用 ToList，避免遍历过程中修改 JsonObject 引发异常。
                foreach (var property in jsonObject.ToList())
                {
                    var propertyValue = property.Value;

                    if (propertyValue == null)
                        continue;

                    var decimalPlaces = GetBookingNumberDecimalPlaces(property.Key);

                    if (decimalPlaces.HasValue
                        && propertyValue is JsonValue jsonValue
                        && TryRoundJsonNumber(
                            jsonValue,
                            decimalPlaces.Value,
                            out var roundedNode))
                    {
                        jsonObject[property.Key] = roundedNode;
                        continue;
                    }

                    NormalizeBookingNumberPrecisionNode(propertyValue);
                }

                return;
            }

            if (node is JsonArray jsonArray)
            {
                foreach (var item in jsonArray)
                {
                    if (item != null)
                    {
                        NormalizeBookingNumberPrecisionNode(item);
                    }
                }
            }
        }

        /// <summary>
        /// 根据字段名称判断需要保留的小数位数。
        /// </summary>
        private static int? GetBookingNumberDecimalPlaces(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return null;

            var normalizedName = NormalizeBookingNumericFieldName(propertyName);

            var compactName = normalizedName.Replace("_", string.Empty);

            var fieldTokens = normalizedName.Split('_', StringSplitOptions.RemoveEmptyEntries);

            //重量、体积：3 位小数。
            //可以识别：
            //gross_weight
            //grossWeight
            //net_weight
            //woi_gross_wt
            //woi_net_wt
            //weight
            //volume
            //actual_cbm
            //planned_cbm
            var isWeightOrVolume = compactName.Contains("weight")
                || compactName.Contains("volume")
                || fieldTokens.Contains("wt")
                || fieldTokens.Contains("cbm");

            if (isWeightOrVolume)
                return 3;


            //数量：2 位小数。
            //可以识别：
            //quantity
            //woi_quantity
            //qty
            //package_qty
            //containerQty
            //ctn
            //carton
            //cartons
            //pieces
            //pcs
            //pallets

            var isQuantity = compactName.Contains("quantity")
                || fieldTokens.Contains("qty")
                || fieldTokens.Contains("ctn")
                || fieldTokens.Contains("carton")
                || fieldTokens.Contains("cartons")
                || fieldTokens.Contains("piece")
                || fieldTokens.Contains("pieces")
                || fieldTokens.Contains("pcs")
                || fieldTokens.Contains("pallet")
                || fieldTokens.Contains("pallets");

            if (isQuantity)
                return 2;

            return null;
        }

        /// <summary>
        /// 将 camelCase、PascalCase、下划线等字段名统一转换成小写下划线形式。
        ///
        /// 例如：
        /// GrossWeight -> gross_weight
        /// packageQty -> package_qty
        /// woi_gross_wt -> woi_gross_wt
        /// </summary>
        private static string NormalizeBookingNumericFieldName(string propertyName)
        {
            var builder = new StringBuilder();

            for (var index = 0; index < propertyName.Length; index++)
            {
                var currentChar = propertyName[index];

                if (char.IsUpper(currentChar) && index > 0 && (char.IsLower(propertyName[index - 1]) || char.IsDigit(propertyName[index - 1])))
                {
                    builder.Append('_');
                }

                if (char.IsLetterOrDigit(currentChar))
                {
                    builder.Append(char.ToLowerInvariant(currentChar));
                }
                else
                {
                    builder.Append('_');
                }
            }

            return string.Join("_", builder.ToString().Split('_', StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// 对 JSON 数字执行四舍五入。
        /// </summary>
        private static bool TryRoundJsonNumber(JsonValue jsonValue, int decimalPlaces, out JsonNode roundedNode)
        {
            roundedNode = null;

            // 优先使用 decimal，适合业务数量、重量、体积。
            if (jsonValue.TryGetValue<decimal>(out var decimalValue))
            {
                var roundedValue = Math.Round(decimalValue, decimalPlaces, MidpointRounding.AwayFromZero);

                roundedNode = JsonValue.Create(roundedValue);
                return true;
            }

            // 兼容科学计数法或无法转换成 decimal 的 JSON 数字。
            if (jsonValue.TryGetValue<double>(out var doubleValue))
            {
                var roundedValue = Math.Round(doubleValue, decimalPlaces, MidpointRounding.AwayFromZero);

                roundedNode = JsonValue.Create(roundedValue);
                return true;
            }

            return false;
        }
        #endregion

        /// <summary>
        /// 兼容第三方返回对象或者数组。
        /// </summary>
        private static List<JsonElement> GetThirdPartyOrderElements(JsonElement rootElement)
        {
            var result = new List<JsonElement>();

            if (rootElement.ValueKind == JsonValueKind.Object)
            {
                AddOrdersFromWrapper(rootElement, result);

                return result;
            }

            if (rootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var wrapperElement in rootElement.EnumerateArray())
                {
                    AddOrdersFromWrapper(wrapperElement, result);
                }

                return result;
            }

            throw new AppException("Booking recognition service returned an unsupported JSON structure.");
        }
        private static void AddOrdersFromWrapper(JsonElement wrapperElement, List<JsonElement> result)
        {
            if (wrapperElement.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            if (!wrapperElement.TryGetProperty("orders", out var ordersElement))
            {
                return;
            }

            if (ordersElement.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            foreach (var orderElement in ordersElement.EnumerateArray())
            {
                result.Add(orderElement);
            }
        }
        private static ThirdPartyBookingAddressDto ReadThirdPartyAddress(JsonElement orderElement, string propertyName, JsonSerializerOptions jsonOptions)
        {
            if (!orderElement.TryGetProperty(propertyName, out var addressElement))
            {
                return null;
            }

            if (addressElement.ValueKind == JsonValueKind.Null || addressElement.ValueKind == JsonValueKind.Undefined)
            {
                return null;
            }

            return JsonSerializer.Deserialize<ThirdPartyBookingAddressDto>(addressElement.GetRawText(), jsonOptions);
        }

        /// <summary>
        /// Booking 地址处理规则：
        /// 1. 地址内容优先使用 OCR 识别结果；
        /// 2. OCR 某个字段为空时，使用 ORG_HEADER 数据补充；
        /// 3. add_address1/2/3 优先根据 OCR add_address_desc 生成；
        /// 4. OCR 没有地址时，才使用 ORG_HEADER 地址生成 address1/2/3；
        /// 5. add_address_code 最终仍由外层 QueryBookingOrganizationCodeAsync
        /// 调用 Organization QueryOrgAddress 获取 org_code 后覆盖。
        /// </summary>
        private async Task<WhsOrderAddressInput> ResolveBookingAddress(ThirdPartyBookingAddressDto source, IReadOnlyDictionary<string, ORG_HEADER> organizationDictionary)
        {
            #region OCR 没有返回地址

            if (source == null)
            {
                return new WhsOrderAddressInput();
            }

            #endregion

            #region 1. 先使用 OCR 数据生成地址

            var result = MapThirdPartyAddress(source);

            #endregion

            #region 2. 根据 OCR add_name 匹配 ORG_HEADER

            var organizationName = source.add_name?.Trim();

            if (string.IsNullOrWhiteSpace(organizationName)
                || organizationDictionary == null
                || !organizationDictionary.TryGetValue(organizationName, out var organization))
            {
                return result;
            }

            #endregion

            #region 3. ORG_HEADER 只用于补充 OCR 没有识别到的字段

            var organizationAddress = await MapOrganizationToAddress(organization);

            if (organizationAddress == null)
            {
                return result;
            }

            result.add_address_name = FirstNotEmpty(result.add_address_name, organizationAddress.add_address_name);

            result.add_address = FirstNotEmpty(result.add_address, organizationAddress.add_address);

            result.add_contact = FirstNotEmpty(result.add_contact, organizationAddress.add_contact);

            result.add_email = FirstNotEmpty(result.add_email, organizationAddress.add_email);

            result.add_phone = FirstNotEmpty(result.add_phone, organizationAddress.add_phone);

            result.add_fax = FirstNotEmpty(result.add_fax, organizationAddress.add_fax);

            result.add_gov_reg_num = FirstNotEmpty(result.add_gov_reg_num, organizationAddress.add_gov_reg_num);

            #endregion

            #region 4. Address Code 暂时保留已有值

            result.add_address_code = FirstNotEmpty(result.add_address_code, organizationAddress.add_address_code);

            #endregion

            #region 5. 地址拆行
            var fullAddressForLines = FirstNotEmpty(source.add_address_desc, result.add_address, organizationAddress.add_address);

            ApplyBookingAddressLines(result, fullAddressForLines);

            #endregion

            return result;
        }

        /// <summary>
        /// 根据第三方识别出的 Market Code 查询 WHS Market。
        /// 查询成功：
        /// 使用 WHS Market 表中维护的数据，并返回 pk。
        /// 查询失败：
        /// 保留第三方识别的数据，pk 保持为空。
        /// 不用了
        /// </summary>
        private static WhsMarkeDtoInput ResolveBookingMarket(ThirdPartyBookingMarketDto source, EbookingWhsOrderDetailOutput order, IReadOnlyDictionary<string, WHS_MARKET> whsMarketDictionary)
        {
            var marketCode = GetBookingMarketCode(source, order);

            var normalizedMarketCode = NormalizeBookingMarketCode(marketCode);

            if (string.IsNullOrWhiteSpace(normalizedMarketCode))
            {
                throw new AppException(
                    "Market can not be empty. " +
                    "No Market was recognized from market.market, " +
                    "wso_market or item woi_market.");
            }

            if (whsMarketDictionary == null || !whsMarketDictionary.TryGetValue(normalizedMarketCode, out var whsMarket))
            {
                throw new AppException($"Market Master Data not found: {normalizedMarketCode}");
            }

            return MapWhsMarketToInput(whsMarket, source);
        }
        private static WhsOrderAddressInput MapThirdPartyAddress(ThirdPartyBookingAddressDto source)
        {
            if (source == null)
            {
                return new WhsOrderAddressInput();
            }

            var addressName = source.add_name?.Trim();

            var addressDesc = source.add_address_desc?.Trim();

            var telephone = source.add_tel?.Trim();

            var attention = source.add_attn?.Trim();

            var recognizedContact = source.add_contact?.Trim();

            var contact = FirstNotEmpty(attention, LooksLikePhoneNumber(recognizedContact) ? null : recognizedContact);

            var phone = FirstNotEmpty(telephone, LooksLikePhoneNumber(recognizedContact) ? recognizedContact : null);

            var governmentRegistrationNumber = GetThirdPartyGovernmentRegistrationNumber(source);

            var result = new WhsOrderAddressInput
            {
                // 第三方原始字段。
                add_name = addressName,
                add_address_desc = addressDesc,
                add_tel = telephone,
                add_attn = attention,
                add_tax_no = source.add_tax_no?.Trim(),
                add_ein_number = source.add_ein_number?.Trim(),
                add_vat_number = source.add_vat_number?.Trim(),
                add_usci = source.add_usci?.Trim(),
                add_address_name = addressName,
                add_address_code = source.add_address_code?.Trim(),
                add_address = addressDesc,
                add_contact = contact,
                add_email = source.add_email?.Trim(),
                add_phone = phone,
                add_fax = source.add_fax?.Trim(),
                add_gov_reg_num = governmentRegistrationNumber
            };

            ApplyBookingAddressLines(result, addressDesc);

            return result;
        }

        /// <summary>
        /// 每一个地址行允许的最大长度。
        /// 需要与数据库 add_address1、add_address2、add_address3
        /// 的字段长度保持一致。
        /// </summary>
        private const int BookingAddressLineMaxLength = 60;

        /// <summary>
        /// 将完整地址填充到 add_address1、add_address2、add_address3。
        ///
        /// 处理规则：
        /// 1. 短地址全部放到 add_address1；
        /// 2. 长地址优先根据逗号、分号分割；
        /// 3. 单个地址段过长时，再根据空格分割；
        /// 4. 不截断单词；
        /// 5. add_address_desc 和 add_address 中的完整地址不受影响。
        /// </summary>
        private static void ApplyBookingAddressLines(WhsOrderAddressInput target, string fullAddress)
        {
            if (target == null)
            {
                return;
            }

            target.add_address1 = null;
            target.add_address2 = null;
            target.add_address3 = null;

            if (string.IsNullOrWhiteSpace(fullAddress))
            {
                return;
            }

            var addressLines = SplitBookingAddress(
                fullAddress,
                BookingAddressLineMaxLength
            );

            target.add_address1 = addressLines.ElementAtOrDefault(0);
            target.add_address2 = addressLines.ElementAtOrDefault(1);

            // 第三行开始的所有内容全部合并到 add_address3
            if (addressLines.Count >= 3)
            {
                target.add_address3 = string.Join(
                    ", ",
                    addressLines.Skip(2)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                );
            }
        }

        /// <summary>
        /// 根据最大长度分割地址。
        /// 优先在逗号或分号处换行。
        /// </summary>
        private static List<string> SplitBookingAddress(string fullAddress, int maxLineLength)
        {
            var result = new List<string>();

            if (string.IsNullOrWhiteSpace(fullAddress))
            {
                return result;
            }

            if (maxLineLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxLineLength));
            }

            var normalizedAddress = fullAddress
                .Replace("\r\n", ", ")
                .Replace("\n", ", ")
                .Replace("\r", ", ")
                .Trim();

            normalizedAddress = Regex.Replace(normalizedAddress, @"\s+", " ");

            // 短地址直接放入第一行。
            if (normalizedAddress.Length <= maxLineLength)
            {
                result.Add(normalizedAddress);

                return result;
            }

            var addressParts = Regex.Matches(normalizedAddress, @"[^,;]+(?:[,;]|$)")
                .Cast<Match>()
                .Select(x => x.Value.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            if (!addressParts.Any())
            {
                addressParts.Add(normalizedAddress);
            }

            var currentLine = string.Empty;

            foreach (var addressPart in addressParts)
            {
                var partLines = WrapBookingAddressPart(addressPart, maxLineLength);

                foreach (var partLine in partLines)
                {
                    if (string.IsNullOrWhiteSpace(currentLine))
                    {
                        currentLine = partLine;

                        continue;
                    }

                    var candidateLine = $"{currentLine} {partLine}".Trim();

                    var cleanedCandidate = CleanBookingAddressLine(candidateLine);

                    if (cleanedCandidate.Length <= maxLineLength)
                    {
                        currentLine = candidateLine;
                    }
                    else
                    {
                        var completedLine = CleanBookingAddressLine(currentLine);

                        if (!string.IsNullOrWhiteSpace(completedLine))
                        {
                            result.Add(completedLine);
                        }

                        currentLine = partLine;
                    }
                }
            }

            var lastLine = CleanBookingAddressLine(currentLine);

            if (!string.IsNullOrWhiteSpace(lastLine))
            {
                result.Add(lastLine);
            }

            return result;
        }

        /// <summary>
        /// 单个地址段超过最大长度时，根据单词进行换行。
        /// </summary>
        private static List<string> WrapBookingAddressPart(string addressPart, int maxLineLength)
        {
            var result = new List<string>();

            if (string.IsNullOrWhiteSpace(addressPart))
            {
                return result;
            }

            var normalizedPart = Regex.Replace(
                addressPart.Trim(),
                @"\s+",
                " "
            );

            if (CleanBookingAddressLine(normalizedPart).Length
                <= maxLineLength)
            {
                result.Add(normalizedPart);

                return result;
            }

            var words = normalizedPart.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            );

            var currentLine = string.Empty;

            foreach (var word in words)
            {
                if (word.Length > maxLineLength)
                {
                    if (!string.IsNullOrWhiteSpace(currentLine))
                    {
                        result.Add(CleanBookingAddressLine(currentLine));

                        currentLine = string.Empty;
                    }

                    var startIndex = 0;

                    while (startIndex < word.Length)
                    {
                        var remainingLength = word.Length - startIndex;

                        var takeLength = Math.Min(maxLineLength, remainingLength);

                        result.Add(word.Substring(startIndex, takeLength));

                        startIndex += takeLength;
                    }

                    continue;
                }

                var candidateLine = string.IsNullOrWhiteSpace(currentLine)
                        ? word
                        : $"{currentLine} {word}";

                if (CleanBookingAddressLine(candidateLine).Length <= maxLineLength)
                {
                    currentLine = candidateLine;
                }
                else
                {
                    result.Add(CleanBookingAddressLine(currentLine));

                    currentLine = word;
                }
            }

            if (!string.IsNullOrWhiteSpace(currentLine))
            {
                result.Add(CleanBookingAddressLine(currentLine));
            }

            return result;
        }

        /// <summary>
        /// 清理单行地址。
        /// 换行处不保留结尾逗号或分号。
        /// </summary>
        private static string CleanBookingAddressLine(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value
                .Trim()
                .TrimEnd(',', ';')
                .Trim();
        }

        /// <summary>
        /// 根据 Booking OCR 识别出的地址名称 + 地址类型，
        /// 调用 Organization QueryOrgAddress 查询对应的系统 Org Code。
        ///
        /// 地址类型：
        /// SHIPPER    -> Shipper
        /// CONSIGNEE  -> Consignee
        /// NOTIFY     -> Notify Party / Others
        /// </summary>
        private async Task<string> QueryBookingOrganizationCodeAsync(ThirdPartyBookingAddressDto source, string addressType)
        {
            if (source == null)
            {
                return null;
            }

            var organizationName = source.add_name?.Trim();

            if (string.IsNullOrWhiteSpace(organizationName))
            {
                return null;
            }

            var output = await _organizationApplication.QueryOrgAddress(
                new OrganizationQueryOrgAddressInput
                {
                    address_type = addressType,
                    query = organizationName,
                    SkipCount = 0,
                    MaxResultCount = 50,
                    code_arr = new List<string>()
                });

            if (output?.Items == null || output.Items.Count == 0)
            {
                return null;
            }

            var matchedOrganization = output.Items
                .FirstOrDefault(x =>
                    !string.IsNullOrWhiteSpace(x.org_full_name)
                    && string.Equals(x.org_full_name.Trim(), organizationName, StringComparison.OrdinalIgnoreCase));

            return matchedOrganization?.org_code?.Trim();
        }

        #region
        /// <summary>
        /// 从第三方地址中获取统一的政府登记号。
        /// </summary>
        private static string GetThirdPartyGovernmentRegistrationNumber(ThirdPartyBookingAddressDto source)
        {
            if (source == null)
            {
                return null;
            }

            return FirstNotEmpty(source.add_tax_no, source.add_usci, source.add_ein_number, source.add_vat_number);
        }
        /// <summary>
        /// 简单判断字符串是否主要是电话号码。
        /// </summary>
        private static bool LooksLikePhoneNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var normalizedValue = value.Trim();

            var digitCount = normalizedValue.Count(char.IsDigit);

            if (digitCount < 7)
            {
                return false;
            }

            return normalizedValue.All(x =>
                char.IsDigit(x)
                || char.IsWhiteSpace(x)
                || x == '+'
                || x == '-'
                || x == '.'
                || x == '('
                || x == ')'
                || x == '/'
            );
        }
        /// <summary>
        /// 保存 Booking OCR 原始上传文件，并写入 WHS_E_DOCS。
        /// </summary>
        /// <param name="uploadFileName">原始上传文件名</param>
        /// <param name="fileBytes">文件内容</param>
        /// <param name="orderPk">
        /// WHS_ORDER.pk。
        /// 新增识别阶段尚未生成 Order PK 时可以为空，
        /// 方法会暂时使用 documentPk 作为 related_key。
        /// </param>
        /// <param name="referenceNo">
        /// Booking Reference 或 SO Number。
        /// </param>
        /// <param name="warehousePk">Warehouse PK</param>
        private async Task<BookingUploadDocumentResult> SaveBookingUploadDocumentAsync(string uploadFileName, byte[] fileBytes, string orderPk = null, string referenceNo = null, string warehousePk = null)
        {
            if (fileBytes == null || fileBytes.Length == 0)
            {
                throw new AppException("Booking upload file can not be empty.");
            }

            var originalFileName = Path.GetFileName(uploadFileName);

            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                throw new AppException("Booking upload file name can not be empty.");
            }

            var documentPk = Guid.NewGuid().ToString();

            #region 生成唯一文件名

            var extension = Path.GetExtension(originalFileName);

            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);

            if (string.IsNullOrWhiteSpace(fileNameWithoutExtension))
            {
                fileNameWithoutExtension = "booking";
            }

            var uniqueSuffix = Guid.NewGuid().ToString("N").Substring(0, 8);

            var storageFileName =
                $"{fileNameWithoutExtension}_" +
                $"{Clock.Now:yyyyMMddHHmmssfff}_" +
                $"{uniqueSuffix}" +
                $"{extension}";

            #endregion


            //新增识别阶段还没有 WHS_ORDER.pk，
            //所以路径目录优先使用：
            //1. referenceNo
            //2. orderPk
            //3. documentPk

            var businessKey = !string.IsNullOrWhiteSpace(referenceNo)
                    ? referenceNo.Trim()
                    : !string.IsNullOrWhiteSpace(orderPk)
                    ? orderPk.Trim()
                    : documentPk;

            var blobName = AppBlobPath.BuildUploadBlobName(AppBlobModule.Warehouse, null, AppBlobFunction.So, businessKey, storageFileName);

            var savedFileName = Path.GetFileName(blobName);

            var blobSaved = false;

            try
            {
                #region 保存文件

                using (var content = new MemoryStream(fileBytes, writable: false))
                {
                    await _appFileStorage.SaveAsync(blobName, content);
                }

                blobSaved = true;

                #endregion

                #region 当前登录用户

                var session = await _sessionManager.UserSession();

                #endregion

                #region 写入 WHS_E_DOCS

                var entity = new WHS_E_DOCS
                {
                    pk = documentPk,
                    parent_table = WhsOrderParentTable,
                    related_key = string.IsNullOrWhiteSpace(orderPk)
                            ? documentPk
                            : orderPk.Trim(),
                    //file_name = savedFileName,
                    file_name = originalFileName,
                    file_type = BookingUploadFileType,
                    file_path = blobName,
                    ref_no = referenceNo,
                    received_time = Clock.Now,
                    //company_pk = session?.company_pk,
                    //department_pk = session?.dept_pk,
                    //branch_pk = session?.branch_pk,
                    remarks = BookingUploadFileTypeName,
                    file_type_code = BookingUploadFileType,
                    file_type_name = BookingUploadFileTypeName,
                    warehouse_pk = warehousePk,

                    is_ebooking_visible = 1
                };

                _ = await _repositoryService
                    .WhsEDocsRepository
                    .InsertAndGetIdAsync(entity);

                // 确保 file_path 已经落库。
                await CurrentUnitOfWork.SaveChangesAsync();

                #endregion

                return new BookingUploadDocumentResult
                {
                    DocumentPk = documentPk,
                    FilePath = blobName,
                    FileName = originalFileName
                };
            }
            catch
            {
                //文件已经保存，但写表失败时删除孤儿文件。
                if (blobSaved)
                {
                    try
                    {
                        await _appFileStorage.DeleteAsync(blobName);
                    }
                    catch (Exception cleanupException)
                    {
                        Logger.Warn($"Delete orphan Booking upload file failed. " + $"BlobName={blobName}", cleanupException);
                    }
                }

                throw;
            }
        }
        /// <summary>
        /// 将 Booking 上传文件绑定到正式 WHS Order。
        /// </summary>
        private async Task BindBookingUploadDocumentAsync(string documentPk, string orderPk, string soNumber, string warehousePk, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(documentPk))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(orderPk))
            {
                throw new AppException("WHS Order PK can not be empty.");
            }

            var document = await _repositoryService
                .WhsEDocsRepository
                .GetAll()
                .FirstOrDefaultAsync(x => x.pk == documentPk, cancellationToken);

            if (document == null)
            {
                throw new AppException($"Booking upload document does not exist. " + $"Document PK: {documentPk}.");
            }

            if (document.parent_table != WhsOrderParentTable)
            {
                throw new AppException(
                    "Invalid Booking upload document.");
            }

            // 只允许：
            // 1. 尚未绑定的 OCR 文件（related_key = document.pk）
            // 2. 已经绑定当前订单的文件（重复保存）
            var currentRelatedKey = document.related_key?.Trim();

            if (!string.Equals(currentRelatedKey, document.pk, StringComparison.OrdinalIgnoreCase)
                &&
                !string.Equals(currentRelatedKey, orderPk.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException("Booking upload document has already been bound to another order.");
            }

            document.parent_table = WhsOrderParentTable;
            document.related_key = orderPk.Trim();
            document.ref_no = soNumber;
            document.warehouse_pk = warehousePk;

            await CurrentUnitOfWork.SaveChangesAsync();
        }
        /// <summary>
        /// 获取 Booking 中所有用于匹配 WHS_MARKET 的 Market Code。
        ///
        /// 优先级：
        /// 1. OCR market.market
        /// 2. order.wso_market
        /// 3. order.market.market
        /// 4. item_list 中所有 distinct woi_market
        ///
        /// 当主表 Market 没有识别到时， 取当前 Order 所有 Item Market。
        /// </summary>
        private static HashSet<string> GetBookingMarketCodes(ThirdPartyBookingMarketDto source, EbookingWhsOrderDetailOutput order)
        {
            var result = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            void AddMarket(string value)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                // OCR 或数据库本身都可能返回：
                // EUXP / NORD / EXEU
                var parts = value.Split(
                    '/',
                    StringSplitOptions.RemoveEmptyEntries);

                foreach (var part in parts)
                {
                    var normalized =
                        NormalizeBookingMarketCode(part);

                    if (!string.IsNullOrWhiteSpace(normalized))
                    {
                        result.Add(normalized);
                    }
                }
            }

            #region 1. OCR market.market

            if (!string.IsNullOrWhiteSpace(source?.market))
            {
                AddMarket(source.market);

                return result;
            }

            #endregion

            #region 2. wso_market

            if (!string.IsNullOrWhiteSpace(order?.wso_market))
            {
                AddMarket(order.wso_market);

                return result;
            }

            #endregion

            #region 3. order.market.market

            if (!string.IsNullOrWhiteSpace(
                    order?.market?.market))
            {
                AddMarket(order.market.market);

                return result;
            }

            #endregion

            #region 4. Item Market

            if (order?.item_list != null)
            {
                foreach (var item in order.item_list)
                {
                    if (item == null ||
                        string.IsNullOrWhiteSpace(
                            item.woi_market))
                    {
                        continue;
                    }

                    AddMarket(item.woi_market);
                }
            }

            #endregion

            return result;
        }
        #endregion

        private async Task<WhsOrderAddressInput> MapOrganizationToAddress(ORG_HEADER organization)
        {
            if (organization == null)
            {
                return new WhsOrderAddressInput();
            }

            var orgAddress = await _repositoryService.OrgAddressRepository
                .GetAllReadonly()
                .Where(x => x.is_active == 1)
                .Where(x => x.org_header == organization.pk)
                .FirstOrDefaultAsync();

            var addressName = organization.org_full_name?.Trim();
            var addressCode = organization.org_code?.Trim();
            var addressDesc = orgAddress?.address1?.Trim();
            var phone = orgAddress?.phone?.Trim();

            return new WhsOrderAddressInput
            {
                Id = organization.Id,
                pk = organization.pk,
                add_name = addressName,
                add_address_desc = addressDesc,
                add_tel = phone,
                add_address_name = addressName,
                add_address_code = addressCode,
                add_address = addressDesc,
                add_contact = phone,
                add_email = orgAddress?.email?.Trim(),
                add_phone = phone,
                add_mobile = orgAddress?.mobile?.Trim(),
                add_fax = orgAddress?.fax?.Trim(),
                add_city = orgAddress?.city?.Trim(),
                add_postal_code = orgAddress?.postal_code?.Trim(),
                add_state = orgAddress?.state?.Trim(),
                add_country_code = orgAddress?.country_code?.Trim()
            };
        }
        private static string GetBookingMarketCode(ThirdPartyBookingMarketDto source, EbookingWhsOrderDetailOutput order)
        {
            // 1. 优先使用第三方外层 market.market
            if (!string.IsNullOrWhiteSpace(source?.market))
            {
                return source.market.Trim();
            }

            // 2. 新报文可能直接使用 wso_market
            if (!string.IsNullOrWhiteSpace(order?.wso_market))
            {
                return order.wso_market.Trim();
            }

            // 3. 兼容 market 已经反序列化到 Order.market 的情况
            if (!string.IsNullOrWhiteSpace(order?.market?.market))
            {
                return order.market.market.Trim();
            }

            // 4. 主表没有 Market 时，
            // 使用明细中第一个非空的 woi_market 作为兜底。
            var itemMarket = order?.item_list?
                .Where(x =>
                    x != null &&
                    !string.IsNullOrWhiteSpace(x.woi_market))
                .Select(x => x.woi_market.Trim())
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(itemMarket))
            {
                return itemMarket;
            }

            return null;
        }
        private static WhsMarkeDtoInput MapWhsMarketToInput(WHS_MARKET whsMarket, ThirdPartyBookingMarketDto source)
        {
            if (whsMarket == null)
            {
                return new WhsMarkeDtoInput();
            }

            return new WhsMarkeDtoInput
            {
                id = whsMarket.Id,
                pk = whsMarket.pk,

                market = UseDatabaseOrThirdPartyValue(
                    whsMarket.market,
                    source?.market
                ),

                plant_id = UseDatabaseOrThirdPartyValue(
                    whsMarket.plant_id,
                    source?.plant_id
                ),

                shipping_mode = UseDatabaseOrThirdPartyValue(
                    whsMarket.shipping_mode,
                    source?.shipping_mode
                ),

                port_code = UseDatabaseOrThirdPartyValue(
                    whsMarket.port_code,
                    source?.port_code
                ),

                port_of_discharge = UseDatabaseOrThirdPartyValue(
                    whsMarket.port_of_discharge,
                    source?.port_of_discharge
                ),

                destination = UseDatabaseOrThirdPartyValue(
                    whsMarket.destination,
                    source?.destination
                )
            };
        }
        private static WhsMarkeDtoInput MapThirdPartyMarketToInput(ThirdPartyBookingMarketDto source, WhsOrderSaveInput order)
        {
            var existingMarket = order?.market;

            return new WhsMarkeDtoInput
            {
                id = 0,
                pk = null,
                market = FirstNotEmpty(
                    source?.market,
                    existingMarket?.market,
                    order?.wso_market
                ),
                plant_id = FirstNotEmpty(
                    source?.plant_id,
                    existingMarket?.plant_id
                ),
                shipping_mode = FirstNotEmpty(
                    source?.shipping_mode,
                    existingMarket?.shipping_mode
                ),
                port_code = FirstNotEmpty(
                    source?.port_code,
                    existingMarket?.port_code
                ),
                port_of_discharge = FirstNotEmpty(
                    source?.port_of_discharge,
                    existingMarket?.port_of_discharge,
                    order?.wso_discharge_port_name
                ),

                destination = FirstNotEmpty(
                    source?.destination,
                    existingMarket?.destination,
                    order?.wso_destination_name
                )
            };
        }
        private static ThirdPartyBookingMarketDto ReadThirdPartyMarket(JsonElement orderElement, JsonSerializerOptions jsonOptions)
        {
            if (!orderElement.TryGetProperty("market", out var marketElement))
            {
                return null;
            }

            if (marketElement.ValueKind == JsonValueKind.Null || marketElement.ValueKind == JsonValueKind.Undefined)
            {
                return null;
            }

            return JsonSerializer.Deserialize<ThirdPartyBookingMarketDto>(marketElement.GetRawText(), jsonOptions);
        }
        private static string NormalizeBookingMarketCode(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim().ToUpperInvariant();
        }
        private static string LimitText(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, maxLength) + "...";
        }
        private static string UseDatabaseOrThirdPartyValue(string databaseValue, string thirdPartyValue)
        {
            return !string.IsNullOrWhiteSpace(databaseValue)
                ? databaseValue.Trim()
                : thirdPartyValue?.Trim();
        }
        /// <summary>
        /// 标准化 Booking Trade Type。
        ///
        /// 系统仅允许：
        /// 1. TRADE
        /// 2. DI
        ///
        /// 无法识别时默认 TRADE。
        /// </summary>
        private static string NormalizeBookingTradeType(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "TRADE";
            }

            var normalizedValue = value.Trim();

            if (string.Equals(
                normalizedValue,
                "DI",
                StringComparison.OrdinalIgnoreCase))
            {
                return "DI";
            }

            if (string.Equals(
                normalizedValue,
                "TRADE",
                StringComparison.OrdinalIgnoreCase))
            {
                return "TRADE";
            }

            return "TRADE";
        }
        /// <summary>
        /// 将 WHS_MARKET.market 拆成可以匹配的 Market Code。
        ///
        /// 例如：
        /// BENE / FRAN / FREU
        /// =>
        /// BENE
        /// FRAN
        /// FREU
        /// </summary>
        private static HashSet<string> SplitBookingMarketCodes(string value)
        {
            var result = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(value))
            {
                return result;
            }

            // 完整值也保留
            var fullValue = NormalizeBookingMarketCode(value);

            if (!string.IsNullOrWhiteSpace(fullValue))
            {
                result.Add(fullValue);
            }

            // "/" 拆分
            var parts = value.Split(
                '/',
                StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                var normalized = NormalizeBookingMarketCode(part);

                if (!string.IsNullOrWhiteSpace(normalized))
                {
                    result.Add(normalized);
                }
            }

            return result;
        }
        /// <summary>
        /// 根据 Booking OCR Market 匹配 WHS_MARKET。
        /// 支持：
        /// 1. 单 Market：EUXP
        /// 2. OCR Group：EUXP / NORD
        /// 3. Item 多 Market：EUXP + NORD
        /// 4. WHS_MARKET Group：EUXP / NORD / EXEU
        ///
        /// 主表没有识别到 Market 时，
        /// 使用全部 Item Market 判断它们是否属于同一个 Market Group。
        /// </summary>
        private static WHS_MARKET ResolveBookingMarketEntity(ThirdPartyBookingMarketDto source, EbookingWhsOrderDetailOutput order, IReadOnlyCollection<WHS_MARKET> whsMarketList)
        {
            #region 1. 获取 OCR / Order / Item Market Codes

            var recognizedMarketCodes = GetBookingMarketCodes(source, order);

            if (recognizedMarketCodes == null || recognizedMarketCodes.Count == 0)
            {
                throw new AppException(
                    "Market can not be empty. " +
                    "No Market was recognized from " +
                    "market.market, wso_market, " +
                    "order.market or item woi_market.");
            }

            #endregion

            #region 2. 匹配 WHS_MARKET

            var candidates = whsMarketList
                .Where(x => x != null && x.is_active == 1)
                .Where(x =>
                {
                    var marketCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    #region WHS_MARKET.market

                    if (!string.IsNullOrWhiteSpace(x.market))
                    {
                        var parts = x.market.Split('/', StringSplitOptions.RemoveEmptyEntries);

                        foreach (var part in parts)
                        {
                            var normalized = NormalizeBookingMarketCode(part);

                            if (!string.IsNullOrWhiteSpace(normalized))
                            {
                                marketCodes.Add(normalized);
                            }
                        }
                    }

                    #endregion

                    #region WHS_MARKET.so_market

                    // so_market 也作为别名参与匹配。
                    if (!string.IsNullOrWhiteSpace(x.so_market))
                    {
                        var normalizedSoMarket = NormalizeBookingMarketCode(x.so_market);

                        if (!string.IsNullOrWhiteSpace(normalizedSoMarket))
                        {
                            marketCodes.Add(normalizedSoMarket);
                        }
                    }

                    #endregion

                    // 关键：
                    // OCR / Item 中识别出的所有 Market 必须全部属于这一条 WHS_MARKET。

                    return recognizedMarketCodes.IsSubsetOf(marketCodes);
                })
                .ToList();

            #endregion

            #region 3. 没有找到 Market

            if (!candidates.Any())
            {
                throw new AppException(
                    $"Market Master Data not found. " +
                    $"Recognized Markets: " +
                    $"[{string.Join(", ", recognizedMarketCodes)}]");
            }

            #endregion

            #region 4. 唯一 Market

            if (candidates.Count == 1)
            {
                return candidates[0];
            }

            #endregion

            #region 5. 多条 Market 使用 Plant ID 二次定位

            var recognizedPlantId = FirstNotEmpty(source?.plant_id, order?.wso_plant_id, order?.market?.plant_id, order?.item_list?.Where(x => x != null && !string.IsNullOrWhiteSpace(x.woi_plant_id))
                        .Select(x => x.woi_plant_id)
                        .FirstOrDefault()
                );

            if (!string.IsNullOrWhiteSpace(
                    recognizedPlantId))
            {
                var plantMatches = candidates
                    .Where(x => !string.IsNullOrWhiteSpace(x.plant_id)
                        && string.Equals(x.plant_id.Trim(), recognizedPlantId.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (plantMatches.Count == 1)
                {
                    return plantMatches[0];
                }

                if (plantMatches.Count > 1)
                {
                    candidates = plantMatches;
                }
            }

            #endregion

            #region 6. 仍然存在多条 Market

            var candidateDescriptions =
                candidates
                    .Select(x =>
                        $"{x.market} / " +
                        $"Plant:{x.plant_id} / " +
                        $"PK:{x.pk}")
                    .ToList();

            throw new AppException(
                $"Multiple Market Master Data records matched " +
                $"Markets " +
                $"[{string.Join(", ", recognizedMarketCodes)}]. " +
                $"Please check Plant ID. " +
                $"Candidates: " +
                $"{string.Join("; ", candidateDescriptions)}");

            #endregion
        }
        private static WHS_MARKET_PARTY ResolveMarketParty(WHS_MARKET market, IReadOnlyCollection<WHS_MARKET_PARTY> parties, string partyType)
        {
            if (market == null || parties == null)
            {
                return null;
            }

            string partyPk = null;

            if (string.Equals(
                partyType,
                "CONSIGNEE",
                StringComparison.OrdinalIgnoreCase))
            {
                partyPk = market.consignee_pk;
            }
            else if (string.Equals(
                partyType,
                "NOTIFY",
                StringComparison.OrdinalIgnoreCase))
            {
                partyPk = market.notify_party_pk;
            }

            // 第一优先：Market 表已经指定的 Party PK
            if (!string.IsNullOrWhiteSpace(partyPk))
            {
                var matchedByPk = parties.FirstOrDefault(x =>
                    string.Equals(
                        x.pk,
                        partyPk,
                        StringComparison.OrdinalIgnoreCase));

                if (matchedByPk != null)
                {
                    return matchedByPk;
                }
            }

            // 兜底：
            // whs_market_pk + party_type
            return parties.FirstOrDefault(x =>
                string.Equals(
                    x.whs_market_pk,
                    market.pk,
                    StringComparison.OrdinalIgnoreCase)
                &&
                string.Equals(
                    x.party_type,
                    partyType,
                    StringComparison.OrdinalIgnoreCase));
        }
        private static WhsOrderAddressInput MapMarketPartyToAddress(WHS_MARKET_PARTY party, string addressCode)
        {
            if (party == null)
            {
                return new WhsOrderAddressInput();
            }

            var fullAddress = party.full_address?.Trim();

            if (string.IsNullOrWhiteSpace(fullAddress))
            {
                fullAddress = string.Join(", ", new[]
                    {
                        party.address_line1,
                        party.address_line2,
                        party.city,
                        party.state_province,
                        party.postal_code,
                        party.country
                    }
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim()));
            }

            var result = new WhsOrderAddressInput
            {
                add_name = party.company_name?.Trim(),
                add_address_name = party.company_name?.Trim(),
                add_address_code = FirstNotEmpty(addressCode, party.company_code),
                add_address_desc = fullAddress,
                add_address = fullAddress,
                add_contact = party.contact_name?.Trim(),
                add_phone = party.telephone?.Trim(),
                add_tel = party.telephone?.Trim(),
                add_mobile = party.mobile?.Trim(),
                add_fax = party.fax?.Trim(),
                add_email = FirstNotEmpty(party.email1, party.email2),
                add_city = party.city?.Trim(),
                add_state = party.state_province?.Trim(),
                add_postal_code = party.postal_code?.Trim(),
                add_country_code = party.country_code?.Trim()
            };

            ApplyBookingAddressLines(result, fullAddress);

            return result;
        }
        private static string FirstNotEmpty(params string[] values)
        {
            if (values == null)
            {
                return null;
            }

            return values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();
        }

        #region get dept by current user
        /// <summary>
        /// 查询当前登录用户部门关联的默认 Warehouse。
        /// 一个部门关联多个 Warehouse 时，按关联表 Id 取第一个。
        /// </summary>
        private async Task<WHS_WAREHOUSE> GetCurrentDeptDefaultWarehouseAsync(CancellationToken cancellationToken)
        {
            #region 当前用户部门

            var warehouse = await _repositoryService.WhsWarehouseRepository.GetAllReadonly()
                .FirstOrDefaultAsync();
            #endregion

            if (warehouse == null)
            {
                throw new AppException("No Warehouse is associated with the current user department.");
            }

            return warehouse;
        }
        #endregion

        #endregion

        #region Save With Item Files

        /// <summary>
        /// WHS Order 新增/修改，并保存 Order Item 明细附件。
        ///
        /// 说明：
        /// 1. upload_key 只用于本次请求匹配明细和文件，不保存数据库；
        /// 2. WHS_ORDER_ITEM.pk 仍在原 Save 方法中正常生成；
        /// 3. WHS_E_DOCS.related_key 保存 WHS_ORDER.pk；
        /// 4. 每条 Item 的附件 PK 保存到 WHS_ORDER_ITEM.whs_doc_pk；
        /// 5. 多个附件 PK 使用英文逗号拼接；
        /// 6. woi_is_battery_included = 1 的明细必须有附件。
        /// </summary>
        public async Task<WhsOrderSaveOutput> SaveItemWithFiles(string data, List<WhsOrderUploadFileInput> files)
        {
            #region 参数校验

            if (string.IsNullOrWhiteSpace(data))
            {
                throw new AppException(
                    "Order data can not be empty.");
            }

            files ??=
                new List<WhsOrderUploadFileInput>();

            #endregion

            #region JSON 转 WhsOrderSaveInput

            WhsOrderSaveInput input;

            try
            {
                input =
                    JsonSerializer.Deserialize<WhsOrderSaveInput>(
                        data,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
            }
            catch (Exception ex)
            {
                throw new AppException(
                    $"Order data format error: {ex.Message}");
            }

            if (input == null)
            {
                throw new AppException(
                    "Order data can not be empty.");
            }

            input.item_list ??=
                new List<WhsOrderItemCreateUpdateInput>();

            if (!input.item_list.Any())
            {
                throw new AppException(
                    "Order item can not be empty.");
            }

            #endregion

            #region 整理 upload_key

            var uploadKeySet =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (var item in input.item_list)
            {
                if (item == null)
                {
                    throw new AppException(
                        "Order item can not be null.");
                }

                if (string.IsNullOrWhiteSpace(
                        item.upload_key))
                {
                    if (!string.IsNullOrWhiteSpace(
                            item.pk))
                    {
                        item.upload_key =
                            item.pk.Trim();
                    }
                }
                else
                {
                    item.upload_key =
                        item.upload_key.Trim();
                }

                if (string.IsNullOrWhiteSpace(
                        item.upload_key))
                {
                    continue;
                }

                if (!uploadKeySet.Add(
                        item.upload_key))
                {
                    throw new AppException(
                        $"Duplicate item upload key: " +
                        $"{item.upload_key}");
                }
            }

            #endregion

            #region 获取有效附件

            var validFiles =
                files
                    .Where(x =>
                        x != null
                        &&
                        !string.IsNullOrWhiteSpace(
                            x.item_file_key)
                        &&
                        x.file_bytes != null
                        &&
                        x.file_bytes.Length > 0)
                    .ToList();

            foreach (var file in validFiles)
            {
                file.item_file_key =
                    file.item_file_key.Trim();

                file.file_name =
                    Path.GetFileName(
                        file.file_name);

                if (string.IsNullOrWhiteSpace(
                        file.file_name))
                {
                    throw new AppException(
                        "Upload file name can not be empty.");
                }

                var maxFileSizeBytes =
                    30L * 1024L * 1024L;

                if (file.file_bytes.LongLength >
                    maxFileSizeBytes)
                {
                    throw new AppException(
                        $"File size can not exceed 30MB. " +
                        $"File: {file.file_name}");
                }
            }

            #endregion

            #region 校验上传文件能否匹配明细

            var inputItemByUploadKey =
                input.item_list
                    .Where(x =>
                        !string.IsNullOrWhiteSpace(
                            x.upload_key))
                    .ToDictionary(
                        x => x.upload_key,
                        x => x,
                        StringComparer.OrdinalIgnoreCase);

            foreach (var file in validFiles)
            {
                if (!inputItemByUploadKey
                        .ContainsKey(
                            file.item_file_key))
                {
                    throw new AppException(
                        $"Uploaded file does not match any order item. " +
                        $"UploadKey={file.item_file_key}, " +
                        $"File={file.file_name}");
                }
            }

            var filesByUploadKey =
                validFiles
                    .GroupBy(
                        x => x.item_file_key,
                        StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        x => x.Key,
                        x => x.ToList(),
                        StringComparer.OrdinalIgnoreCase);

            #endregion

            EBOOKING_WHS_ORDER oldOrder = null;

            var isSubmitted = false;

            var oldItemMap =
                new Dictionary<
                    string,
                    EBOOKING_WHS_ORDER_ITEM>(
                    StringComparer.OrdinalIgnoreCase);

            #region 修改时读取历史明细附件

            if (input.Id > 0)
            {
                var currentOrgHeaderPk = await GetRequiredOrgHeaderPk();

                oldOrder = await _repositoryService
                        .EbookingWhsOrderRepository
                        .GetAllReadonly()
                        .FirstOrDefaultAsync(x =>
                            x.Id == input.Id &&
                            x.wso_org_header_pk == currentOrgHeaderPk &&
                            x.wso_is_cancelled == 0);

                if (oldOrder == null)
                {
                    throw new AppException(
                        "数据不存在");
                }

                #region Cancelled 禁止修改

                if (oldOrder.wso_is_cancelled == 1)
                {
                    throw new AppException(
                        "Cancelled order can not be modified.");
                }

                #endregion

                #region 查询 WMS Order

                var oldWmsOrder =
                    await _repositoryService
                        .WhsOrderRepository
                        .GetAllReadonly()
                        .FirstOrDefaultAsync(
                            x => x.pk == oldOrder.pk);

                #endregion

                #region WMS Order 状态校验

                // Submit 后只有 Ordered 状态
                // 可以修改已有 Order Line。
                EnsureWmsOrderLineEditable(
                    oldWmsOrder);

                // 兼容历史数据：
                // WMS Order 不存在，
                // 但 EBooking 自己已经 Received，
                // 同样禁止修改。
                if (oldWmsOrder == null
                    &&
                    string.Equals(
                        oldOrder.wso_shipment_status,
                        WhsOrderStatus.Received,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new AppException(
                        $"SO: {oldOrder.wso_consign_no} " +
                        $"has been received and can not be modified.");
                }

                #endregion

                #region 判断是否 Submit

                // 等待审批，禁止编辑。
                if (string.Equals(
                    oldOrder.wso_status,
                    EbookingOrderStatus.PendingApprove,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new AppException(
                        "Shipping Order is pending unlock approval.");
                }

                var isDraft = string.Equals(
                    oldOrder.wso_status,
                    EbookingOrderStatus.Draft,
                    StringComparison.OrdinalIgnoreCase);

                if (!isDraft && !IsSubmittedOrder(oldOrder))
                {
                    throw new AppException(
                        $"Shipping Order status [{oldOrder.wso_status}] " +
                        "does not allow modification.");
                }

                // Draft：false
                // Submited：true
                isSubmitted = IsSubmittedOrder(oldOrder);

                // 解锁后的 Draft，检查是否已有 Inbound。
                if (isDraft && oldWmsOrder != null)
                {
                    if (await HasRelatedInboundAsync(oldOrder.pk))
                    {
                        throw new AppException(
                            "Shipping Order already has an Inbound Order. " +
                            "Cannot modify Order Lines.");
                    }
                }

                #endregion

                #region 查询已有 EBooking Items

                var oldItems =
                    await _repositoryService
                        .EbookingWhsOrderItemRepository
                        .GetAllReadonly()
                        .Where(x =>
                            x.woi_parent_id ==
                            oldOrder.pk
                            &&
                            x.woi_parent_table ==
                            WhsOrderParentTable)
                        .ToListAsync();

                oldItemMap =
                    oldItems
                        .Where(x =>
                            !string.IsNullOrWhiteSpace(
                                x.pk))
                        .ToDictionary(
                            x => x.pk,
                            x => x,
                            StringComparer.OrdinalIgnoreCase);

                #endregion

                foreach (var item in input.item_list)
                {
                    if (!string.IsNullOrWhiteSpace(
                            item.pk)
                        &&
                        oldItemMap.TryGetValue(
                            item.pk.Trim(),
                            out var oldItem))
                    {
                        // 已有 Line。
                        item.pk =
                            oldItem.pk;

                        // 保留原附件。
                        item.whs_doc_pk =
                            oldItem.whs_doc_pk;

                        if (string.IsNullOrWhiteSpace(
                                item.upload_key))
                        {
                            item.upload_key =
                                oldItem.pk;
                        }
                    }
                    else
                    {
                        #region Submitted 后不允许新增 Line

                        if (isSubmitted)
                        {
                            throw new AppException(
                                "The Order has already been submitted. " +
                                "New Order Lines can not be added. " +
                                "Only existing Order Line detail can be modified.");
                        }

                        #endregion

                        // Draft 新增 Line。
                        item.pk = null;

                        item.whs_doc_pk = null;
                    }
                }
            }
            else
            {
                foreach (var item in input.item_list)
                {
                    item.pk = null;

                    item.whs_doc_pk = null;
                }
            }

            #endregion

            #region 查询历史附件是否真实存在

            var allHistoryDocPks =
                input.item_list
                    .SelectMany(
                        x => ParseDocPks(
                            x.whs_doc_pk))
                    .Distinct(
                        StringComparer.OrdinalIgnoreCase)
                    .ToList();

            var existingDocPkSet =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            if (oldOrder != null
                &&
                allHistoryDocPks.Any())
            {
                var existingDocs =
                    await _repositoryService
                        .WhsEDocsRepository
                        .GetAllReadonly()
                        .Where(x =>
                            allHistoryDocPks.Contains(x.pk)
                            &&
                            x.related_key ==
                            oldOrder.pk
                            &&
                            x.parent_table ==
                            WhsOrderParentTable
                            &&
                            x.file_type ==
                            "BATTERY_DOC")
                        .Select(x => new
                        {
                            x.pk
                        })
                        .ToListAsync();

                existingDocPkSet =
                    new HashSet<string>(
                        existingDocs
                            .Where(x =>
                                !string.IsNullOrWhiteSpace(
                                    x.pk))
                            .Select(x => x.pk),
                        StringComparer.OrdinalIgnoreCase);
            }

            #endregion

            #region Battery 明细逐行校验

            foreach (var item in input.item_list)
            {
                if (item.woi_is_battery_included != 1)
                {
                    continue;
                }

                var historyDocPks =
                    ParseDocPks(
                        item.whs_doc_pk);

                var hasExistingFile =
                    historyDocPks.Any(
                        existingDocPkSet.Contains);

                var hasNewFile = false;

                if (!string.IsNullOrWhiteSpace(
                        item.upload_key))
                {
                    hasNewFile =
                        filesByUploadKey.TryGetValue(
                            item.upload_key,
                            out var itemFiles)
                        &&
                        itemFiles.Any();
                }

                if (!hasExistingFile
                    &&
                    !hasNewFile)
                {
                    var itemNo =
                        !string.IsNullOrWhiteSpace(
                            item.woi_item)
                            ? item.woi_item
                            : item.upload_key;

                    throw new AppException(
                        $"Item [{itemNo}] contains battery, " +
                        $"please upload battery document.");
                }
            }

            #endregion

            var createdBlobNames =
                new List<string>();

            try
            {
                #region 调用原来的 Save

                // Save 内部会再次校验：
                //
                // 如果已经 Submit：
                // WHS_ORDER 必须是 Ordered。
                //
                // 同时 Save 会：
                // 1. 修改 EBOOKING_WHS_ORDER_ITEM
                // 2. 同步 WHS_ORDER_ITEM
                var output =
                    await Save(input);

                if (output == null
                    ||
                    string.IsNullOrWhiteSpace(
                        output.pk))
                {
                    throw new AppException(
                        "Save WHS Order failed.");
                }

                await CurrentUnitOfWork
                    .SaveChangesAsync();

                #endregion

                #region 建立 upload_key 与最终明细 PK 映射

                var itemPkByUploadKey = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                foreach (var item in input.item_list)
                {
                    if (string.IsNullOrWhiteSpace(
                            item.upload_key))
                    {
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(
                            item.pk))
                    {
                        throw new AppException(
                            $"Saved order item PK can not be found. " +
                            $"UploadKey={item.upload_key}");
                    }

                    itemPkByUploadKey[item.upload_key] = item.pk.Trim();
                }

                #endregion

                #region 保存附件到 WHS_E_DOCS

                var newDocPksByItemPk =
                    new Dictionary<
                        string,
                        List<string>>(
                        StringComparer.OrdinalIgnoreCase);

                foreach (var fileGroup in filesByUploadKey)
                {
                    var uploadKey = fileGroup.Key;

                    if (!itemPkByUploadKey.TryGetValue(uploadKey, out var orderItemPk))
                    {
                        throw new AppException(
                            $"Can not find saved order item. " +
                            $"UploadKey={uploadKey}");
                    }

                    foreach (var file in fileGroup.Value)
                    {
                        var fileResult = await SaveWhsOrderItemFileAsync(file, output.pk, orderItemPk, output.wso_consign_no);

                        // 记录成功保存的 Blob，供异常回滚清理
                        createdBlobNames.Add(fileResult.blob_name);

                        if (!newDocPksByItemPk.TryGetValue(orderItemPk, out var itemDocPks))
                        {
                            itemDocPks = new List<string>();

                            newDocPksByItemPk[orderItemPk] = itemDocPks;
                        }

                        itemDocPks.Add(fileResult.doc_pk);
                    }
                }

                #endregion

                #region 回写 EBOOKING_WHS_ORDER_ITEM.whs_doc_pk

                if (newDocPksByItemPk.Any())
                {
                    var affectedItemPks = newDocPksByItemPk
                            .Keys
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Select(x => x.Trim())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToList();

                    var affectedItems = await _repositoryService
                            .EbookingWhsOrderItemRepository
                            .GetAll()
                            .Where(x => x.woi_parent_id == output.pk
                                && x.woi_parent_table == WhsOrderParentTable
                                && affectedItemPks.Contains(x.pk))
                            .ToListAsync();

                    var foundItemPkSet = new HashSet<string>(affectedItems
                                .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                                .Select(x => x.pk.Trim()), StringComparer.OrdinalIgnoreCase);

                    var missingItemPk = affectedItemPks
                            .FirstOrDefault(x => !foundItemPkSet.Contains(x));

                    if (!string.IsNullOrWhiteSpace(missingItemPk))
                    {
                        throw new AppException(
                            $"Saved order item does not exist. " +
                            $"OrderPK={output.pk}, " +
                            $"ItemPK={missingItemPk}, " +
                            $"ParentTable={WhsOrderParentTable}");
                    }

                    foreach (var itemEntity in affectedItems)
                    {
                        var finalDocPks = ParseDocPks(itemEntity.whs_doc_pk);

                        if (newDocPksByItemPk.TryGetValue(itemEntity.pk, out var newDocPks))
                        {
                            finalDocPks.AddRange(newDocPks);
                        }

                        itemEntity.whs_doc_pk = string.Join(",", finalDocPks
                                    .Where(x => !string.IsNullOrWhiteSpace(x))
                                    .Select(x => x.Trim())
                                    .Distinct(StringComparer.OrdinalIgnoreCase));

                        await _repositoryService
                            .EbookingWhsOrderItemRepository
                            .UpdateAsync(itemEntity);
                    }

                    await CurrentUnitOfWork.SaveChangesAsync();
                }

                #endregion

                #region Submitted Order 附件更新后重新同步 WMS Item

                if (isSubmitted)
                {
                    // 保存最新附件 PK。
                    await CurrentUnitOfWork
                        .SaveChangesAsync();

                    var orgHeaderPk =
                        await GetRequiredOrgHeaderPk();

                    // 再同步一次，
                    // 让 WHS_ORDER_ITEM.whs_doc_pk
                    // 也拿到最新附件。
                    await SyncSubmittedOrderItemsToWmsAsync(
                        output.pk,
                        orgHeaderPk);

                    await CurrentUnitOfWork
                        .SaveChangesAsync();
                }

                #endregion

                #region 返回明细和附件名称

                output.item_list =
                    await GetOrderItemOutputsWithFilesAsync(
                        output.pk);

                #endregion

                return output;
            }
            catch
            {
                foreach (var blobName in
                         createdBlobNames
                             .Where(x =>
                                 !string.IsNullOrWhiteSpace(
                                     x))
                             .Distinct(
                                 StringComparer.OrdinalIgnoreCase))
                {
                    try
                    {
                        await _appFileStorage
                            .DeleteAsync(
                                blobName);
                    }
                    catch (Exception cleanupException)
                    {
                        Logger.Warn(
                            $"Delete orphan WHS item blob failed. " +
                            $"BlobName={blobName}",
                            cleanupException);
                    }
                }

                throw;
            }
        }

        private static List<string> ParseDocPks(string docPkText)
        {
            if (string.IsNullOrWhiteSpace(docPkText))
            {
                return new List<string>();
            }

            return docPkText
                .Split(
                    new[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x))
                .Distinct(
                    StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private async Task<(string doc_pk, string blob_name)> SaveWhsOrderItemFileAsync(
         WhsOrderUploadFileInput file,
         string orderPk,
         string orderItemPk,
         string soNumber)
        {
            if (file == null || file.file_bytes == null || file.file_bytes.Length <= 0)
            {
                throw new AppException("Upload file can not be empty.");
            }

            if (string.IsNullOrWhiteSpace(orderPk))
            {
                throw new AppException("WHS Order PK can not be empty.");
            }

            if (string.IsNullOrWhiteSpace(orderItemPk))
            {
                throw new AppException("WHS Order Item PK can not be empty.");
            }

            //// 1. 查询当前附件所属的 Order Item
            //var orderItem = await _repositoryService.WhsOrderItemRepository
            //    .GetAllReadonly()
            //    .Where(x =>
            //        x.pk == orderItemPk &&
            //        x.woi_parent_id == orderPk
            //        &&
            //        x.woi_parent_table == WhsTableCode.Whs
            //        )
            //    .Select(x => new
            //    {
            //        x.woi_market,
            //        x.woi_item
            //    })
            //    .FirstOrDefaultAsync();

            // 1. 查询当前附件所属的 Order Item
            var orderItem = await _repositoryService.EbookingWhsOrderItemRepository
                .GetAllReadonly()
                .Where(x =>
                    x.pk == orderItemPk &&
                    x.woi_parent_id == orderPk
                    && x.woi_parent_table == WhsOrderParentTable)
                .Select(x => new
                {
                    x.woi_market,
                    x.woi_item
                })
                .FirstOrDefaultAsync();

            if (orderItem == null)
            {
                throw new AppException(
                    $"WHS Order Item does not exist. " +
                    $"OrderPK={orderPk}, " +
                    $"ItemPK={orderItemPk}, " +
                    $"ParentTable={WhsTableCode.Whs}");
            }

            var market = orderItem.woi_market?.Trim() ?? "";
            var itemCode = orderItem.woi_item?.Trim() ?? "";

            // 2. 检查文件名
            var originalFileName = Path.GetFileName(file.file_name);

            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                throw new AppException("File name can not be empty.");
            }

            // 3. 提前获取 Session，避免 Blob 上传后才发生 Session 异常
            var session = await _sessionManager.UserSession();

            // 4. 生成 Blob 路径
            var storageFileName = $"{orderItemPk}_{Guid.NewGuid():N}_{originalFileName}";

            var blobName = AppBlobPath.BuildUploadBlobName(AppBlobModule.Warehouse, null, AppBlobFunction.So, soNumber, storageFileName);

            try
            {
                // 5. 上传 Blob
                using (var stream = new MemoryStream(file.file_bytes, writable: false))
                {
                    await _appFileStorage.SaveAsync(blobName, stream);
                }

                // 6. 创建附件数据库记录
                var entity = new WHS_E_DOCS
                {
                    pk = Guid.NewGuid().ToString(),
                    parent_table = WhsOrderParentTable,
                    related_key = orderPk,
                    file_name = originalFileName,
                    file_type = "BATTERY_DOC",
                    file_path = blobName,
                    ref_no = soNumber,
                    file_type_code = "WSO",
                    file_type_name = "Shipper Order Upload",
                    remarks = $"Market={market}; Item Code={itemCode}",
                    received_time = Clock.Now,
                    //company_pk = session?.company_pk,
                    department_pk = session?.org_header_pk,
                    //branch_pk = session?.branch_pk,
                    is_ebooking_visible = 0
                };

                entity.Id = await _repositoryService.WhsEDocsRepository.InsertAndGetIdAsync(entity);

                return (entity.pk, blobName);
            }
            catch (Exception ex)
            {
                // 7. 上传或数据库保存失败，清理可能已经生成的 Blob
                try
                {
                    await _appFileStorage.DeleteAsync(blobName);
                }
                catch (Exception cleanupException)
                {
                    Logger.Warn(
                        "Delete orphan WHS item blob failed. " +
                        $"BlobName={blobName}",
                        cleanupException);
                }

                Logger.Error(
                    $"Save WHS Order Item file failed. " +
                    $"OrderPK={orderPk}, " +
                    $"ItemPK={orderItemPk}, " +
                    $"BlobName={blobName}",
                    ex);

                throw;
            }
        }
        private async Task<List<WhsOrderItemSaveOutput>> GetOrderItemOutputsWithFilesAsync(string orderPk)
        {
            var itemEntities =
                await _repositoryService.EbookingWhsOrderItemRepository
                    .GetAllReadonly()
                    .Where(x => x.woi_parent_id == orderPk && x.woi_parent_table == WhsOrderParentTable)
                    .OrderBy(x => x.Id)
                    .ToListAsync();

            var itemOutputs = ObjectMapper.Map<List<WhsOrderItemSaveOutput>>(itemEntities);

            var allDocPks = itemOutputs
                .SelectMany(x => ParseDocPks(x.whs_doc_pk))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!allDocPks.Any())
            {
                return itemOutputs;
            }

            var docs = await _repositoryService
                .WhsEDocsRepository
                .GetAllReadonly()
                .Where(x =>
                    x.related_key == orderPk
                    && x.parent_table == WhsOrderParentTable
                    && allDocPks.Contains(x.pk))
                .Select(x => new
                {
                    x.pk,
                    x.file_name,
                    x.file_type,
                    x.received_time
                })
                .ToListAsync();

            var docMap = docs.ToDictionary(
                x => x.pk,
                x => x,
                StringComparer.OrdinalIgnoreCase);

            foreach (var item in itemOutputs)
            {
                var itemDocPks =
                    ParseDocPks(item.whs_doc_pk);

                foreach (var docPk in itemDocPks)
                {
                    if (!docMap.TryGetValue(
                            docPk,
                            out var doc))
                    {
                        continue;
                    }

                    item.file_list.Add(
                        new WhsOrderItemFileOutput
                        {
                            pk = doc.pk,
                            file_name = doc.file_name,
                            file_type = doc.file_type,
                            received_time =
                                doc.received_time
                        });
                }

                item.whs_doc_file_names = string.Join(
                    ", ",
                    item.file_list
                        .Select(x => x.file_name)
                        .Where(x =>
                            !string.IsNullOrWhiteSpace(x)));
            }

            return itemOutputs;
        }
        #endregion

        #region
        /// <summary>
        /// 判断 EBooking Order 是否已经 Submit。
        /// 当前历史代码使用 "Submited"，同时兼容 "Submitted"。
        /// </summary>
        private static bool IsSubmittedOrder(EBOOKING_WHS_ORDER order)
        {
            if (order == null)
            {
                return false;
            }

            return string.Equals(
                       order.wso_status,
                       SubmittedStatus,
                       StringComparison.OrdinalIgnoreCase)
                   ||
                   string.Equals(
                       order.wso_status,
                       "Submitted",
                       StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 判断 WMS Order 是否已经收货。
        /// </summary>
        private static bool IsWmsOrderReceived(WHS_ORDER order)
        {
            if (order == null)
            {
                return false;
            }

            return string.Equals(
                order.wso_shipment_status,
                WhsOrderStatus.Received,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 普通 Order Save 不允许维护 Carrier SO 带出的只读字段。
        /// 新增时统一清空，后续只能由 Carrier SO 专用逻辑维护。
        /// </summary>
        private static void ClearCarrierSoReadOnlyFields(EBOOKING_WHS_ORDER entity)
        {
            if (entity == null)
            {
                return;
            }

            // Carrier SO Number
            entity.wso_so_number = null;

            // POL
            entity.wso_load_port = null;
            entity.wso_load_port_name = null;

            // POD
            entity.wso_discharge_port = null;
            entity.wso_discharge_port_name = null;

            // ETD / ETA
            entity.wso_etd = null;
            entity.wso_eta = null;

            // Cut Off
            entity.wso_si_cut_off = null;
            entity.wso_vgm_cut_off_date = null;
            entity.wso_doc_cut_off_date = null;
            entity.wso_port_cargo_cut_off_date = null;
            entity.wso_intended_vessel = null;
        }

        /// <summary>
        /// 保存 EBooking WHS Order Item。
        ///
        /// Draft：
        /// 1. 有 PK -> 更新；
        /// 2. 无 PK -> 新增；
        /// 3. 数据库有但本次未传 -> 删除。
        ///
        /// Submitted：
        /// 1. 只允许更新已经存在的 Item；
        /// 2. 不允许新增；
        /// 3. 不允许删除；
        /// 4. 未传的历史 Item 保留。
        /// </summary>
        private async Task SaveEbookingOrderItemsAsync(string orderPk, string orgHeaderPk, List<WhsOrderItemCreateUpdateInput> inputItems, bool isSubmitted)
        {
            inputItems ??= new List<WhsOrderItemCreateUpdateInput>();

            var existingItems = await _repositoryService
                .EbookingWhsOrderItemRepository
                .GetAll()
                .Where(x =>
                    x.woi_parent_id == orderPk
                    && x.woi_parent_table == WhsOrderParentTable
                    && x.woi_org_header_pk == orgHeaderPk)
                .ToListAsync();

            var existingItemMap = existingItems
                .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                .ToDictionary(
                    x => x.pk.Trim(),
                    x => x,
                    StringComparer.OrdinalIgnoreCase);

            var incomingPkSet = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var inputItem in inputItems)
            {
                if (inputItem == null)
                {
                    throw new AppException("Order item can not be null.");
                }

                #region 修改已有 Item

                if (!string.IsNullOrWhiteSpace(inputItem.pk))
                {
                    var itemPk = inputItem.pk.Trim();

                    if (!existingItemMap.TryGetValue(
                            itemPk,
                            out var existingItem))
                    {
                        throw new AppException(
                            $"Order Item does not exist or does not belong to this Order. " +
                            $"Item PK: {itemPk}");
                    }

                    incomingPkSet.Add(itemPk);

                    ObjectMapper.Map(
                        inputItem,
                        existingItem,
                        opt =>
                        {
                            opt.ForMember(d => d.Id, o => o.Ignore())
                                .ForMember(d => d.pk, o => o.Ignore())
                                .ForMember(d => d.woi_parent_id, o => o.Ignore())
                                .ForMember(d => d.woi_parent_table, o => o.Ignore())
                                .ForMember(d => d.woi_org_header_pk, o => o.Ignore())

                                // 附件由 SaveItemWithFiles 专门维护，
                                // 普通 Item Save 不允许覆盖。
                                .ForMember(d => d.whs_doc_pk, o => o.Ignore());

                            // Item 可编辑字段
                            // ============================

                            opt.ForMember(
                                d => d.woi_buyer,
                                o => o.MapFrom(s => s.woi_buyer));

                            opt.ForMember(
                                d => d.woi_seller,
                                o => o.MapFrom(s => s.woi_seller));

                            opt.ForMember(
                                d => d.woi_po_number,
                                o => o.MapFrom(s => s.woi_po_number));

                            opt.ForMember(
                                d => d.woi_item,
                                o => o.MapFrom(s => s.woi_item));

                            opt.ForMember(
                                d => d.woi_desc,
                                o => o.MapFrom(s => s.woi_desc));


                            // Market
                            opt.ForMember(
                                d => d.woi_market_pk,
                                o => o.MapFrom(s => s.woi_market_pk));

                            opt.ForMember(
                                d => d.woi_market,
                                o => o.MapFrom(s => s.woi_market));

                            opt.ForMember(
                                d => d.woi_plant_id,
                                o => o.MapFrom(s => s.woi_plant_id));


                            // Packing
                            opt.ForMember(
                                d => d.woi_packlist_no,
                                o => o.MapFrom(s => s.woi_packlist_no));


                            // Weight / Volume
                            opt.ForMember(
                                d => d.woi_gross_wt,
                                o => o.MapFrom(s => s.woi_gross_wt));

                            opt.ForMember(
                                d => d.woi_gw_unit,
                                o => o.MapFrom(s => s.woi_gw_unit));

                            opt.ForMember(
                                d => d.woi_net_wt,
                                o => o.MapFrom(s => s.woi_net_wt));

                            opt.ForMember(
                                d => d.woi_nw_unit,
                                o => o.MapFrom(s => s.woi_nw_unit));

                            opt.ForMember(
                                d => d.woi_volume,
                                o => o.MapFrom(s => s.woi_volume));

                            opt.ForMember(
                                d => d.woi_vol_unit,
                                o => o.MapFrom(s => s.woi_vol_unit));


                            // Package
                            opt.ForMember(
                                d => d.woi_outer_pack,
                                o => o.MapFrom(s => s.woi_outer_pack));

                            opt.ForMember(d => d.woi_inner_pack, o => o.MapFrom(s => s.woi_inner_pack));
                            opt.ForMember(d => d.woi_outpack_unit, o => o.MapFrom(s => s.woi_outpack_unit));
                            opt.ForMember(d => d.woi_innerpack_unit, o => o.MapFrom(s => s.woi_innerpack_unit));
                            // Qty
                            opt.ForMember(d => d.woi_pieces, o => o.MapFrom(s => s.woi_pieces));
                            // Flags
                            opt.ForMember(d => d.woi_is_palletization, o => o.MapFrom(s => s.woi_is_palletization));
                            opt.ForMember(d => d.woi_is_battery_included, o => o.MapFrom(s => s.woi_is_battery_included));
                            opt.ForMember(d => d.woi_is_dg, o => o.MapFrom(s => s.woi_is_dg));
                            // DG
                            opt.ForMember(d => d.woi_dg_type, o => o.MapFrom(s => s.woi_dg_type));
                            opt.ForMember(d => d.woi_dg_desc, o => o.MapFrom(s => s.woi_dg_desc));
                            // Invoice
                            opt.ForMember(d => d.woi_invoice_no, o => o.MapFrom(s => s.woi_invoice_no));
                            // HS Code
                            opt.ForMember(d => d.woi_hs_code, o => o.MapFrom(s => s.woi_hs_code));
                        });

                    await _repositoryService
                        .EbookingWhsOrderItemRepository
                        .UpdateAsync(existingItem);

                    // SaveItemWithFiles 后面还会用 inputItem.pk。
                    inputItem.pk = existingItem.pk;

                    continue;
                }

                #endregion

                #region Submit 后不允许新增 Line

                if (isSubmitted)
                {
                    throw new AppException(
                        "The Order has already been submitted. " +
                        "New Order Lines can not be added. " +
                        "Only existing Order Line detail can be modified.");
                }

                #endregion

                #region Draft 新增 Item

                var childEntity = ObjectMapper.Map<EBOOKING_WHS_ORDER_ITEM>(inputItem);
                childEntity.Id = 0;
                childEntity.pk = Guid.NewGuid().ToString();
                childEntity.woi_parent_id = orderPk;
                childEntity.woi_parent_table = WhsOrderParentTable;
                childEntity.woi_org_header_pk = orgHeaderPk;

                await _repositoryService.EbookingWhsOrderItemRepository.InsertAsync(childEntity);

                // 非常重要：
                // SaveItemWithFiles 后续需要这个最终 PK。
                inputItem.pk = childEntity.pk;

                incomingPkSet.Add(childEntity.pk);

                #endregion
            }

            #region Draft 才允许删除前端没有传回来的 Line

            if (!isSubmitted)
            {
                foreach (var existingItem in existingItems)
                {
                    if (string.IsNullOrWhiteSpace(existingItem.pk))
                    {
                        continue;
                    }

                    var itemPk = existingItem.pk.Trim();

                    // 前端仍然传回来的 Item 不删除。
                    if (incomingPkSet.Contains(itemPk))
                    {
                        continue;
                    }

                    // 删除 EBooking Item。
                    // 不写入任何删除记录表。
                    // 后续重新 Submit 时，由
                    // SyncUnlockedOrderItemsToWmsAsync
                    // 根据 PK 差异同步 WMS 删除。
                    await _repositoryService.EbookingWhsOrderItemRepository.DeleteAsync(existingItem);
                }
            }

            #endregion
        }

        /// <summary>
        /// Submit 后 EBooking Order Line 修改完成，
        /// 将最新 Item 同步到 WMS WHS_ORDER_ITEM。
        ///
        /// 注意：
        /// 1. 只同步 Item；
        /// 2. 不修改 WHS_ORDER Header；
        /// 3. WMS Received 后禁止同步。
        /// </summary>

        private async Task SyncSubmittedOrderItemsToWmsAsync(string orderPk, string orgHeaderPk)
        {
            #region 1. 参数校验

            if (string.IsNullOrWhiteSpace(orderPk))
            {
                throw new AppException(
                    "Order PK cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                throw new AppException(
                    "Organization PK cannot be empty.");
            }

            orderPk = orderPk.Trim();

            #endregion

            #region 2. 查询 WMS Order

            var wmsOrder = await _repositoryService
                .WhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == orderPk);

            if (wmsOrder == null)
            {
                throw new AppException(
                    $"Submitted WMS Order does not exist. " +
                    $"Order PK: {orderPk}");
            }

            if (wmsOrder.wso_is_cancelled == 1)
            {
                throw new AppException(
                    "Cancelled WMS Order cannot be modified.");
            }

            EnsureWmsOrderLineEditable(wmsOrder);

            #endregion

            #region 3. 查询 EBooking Items

            var ebookingItems = await _repositoryService
                .EbookingWhsOrderItemRepository
                .GetAllReadonly()
                .Where(x =>
                    x.woi_parent_id == orderPk &&
                    x.woi_parent_table == WhsOrderParentTable &&
                    x.woi_org_header_pk == orgHeaderPk)
                .OrderBy(x => x.Id)
                .ToListAsync();

            #endregion

            #region 4. 查询 WMS Items

            var wmsItems = await _repositoryService
                .WhsOrderItemRepository
                .GetAll()
                .Where(x =>
                    x.woi_parent_id == orderPk &&
                    x.woi_parent_table == WhsTableCode.Whs)
                .OrderBy(x => x.Id)
                .ToListAsync();

            #endregion

            #region 5. 检查数量

            if (ebookingItems.Count != wmsItems.Count)
            {
                throw new AppException(
                    "Order Line count does not match " +
                    "between EBooking and WMS. " +
                    $"SO: {wmsOrder.wso_consign_no}, " +
                    $"EBooking: {ebookingItems.Count}, " +
                    $"WMS: {wmsItems.Count}.");
            }

            #endregion

            #region 6. 检查 PK

            if (ebookingItems.Any(x =>
                    string.IsNullOrWhiteSpace(x.pk)) ||
                wmsItems.Any(x =>
                    string.IsNullOrWhiteSpace(x.pk)))
            {
                throw new AppException(
                    "Order Item PK cannot be empty.");
            }

            var ebookingPks = ebookingItems
                .Select(x => x.pk.Trim())
                .ToList();

            var wmsPks = wmsItems
                .Select(x => x.pk.Trim())
                .ToList();

            if (ebookingPks.Distinct(
                    StringComparer.OrdinalIgnoreCase).Count()
                != ebookingPks.Count ||
                wmsPks.Distinct(
                    StringComparer.OrdinalIgnoreCase).Count()
                != wmsPks.Count)
            {
                throw new AppException(
                    "Duplicate Order Item PK detected.");
            }

            #endregion

            #region 7. 建立 WMS PK Map

            var wmsItemByPk = wmsItems.ToDictionary(
                x => x.pk.Trim(),
                x => x,
                StringComparer.OrdinalIgnoreCase);

            #endregion

            #region 8. 验证全部明细匹配

            foreach (var ebookingItem in ebookingItems)
            {
                var pk = ebookingItem.pk.Trim();

                if (!wmsItemByPk.ContainsKey(pk))
                {
                    throw new AppException(
                        "EBooking Order Item cannot be matched " +
                        "to a WMS Order Item by PK. " +
                        $"SO: {wmsOrder.wso_consign_no}, " +
                        $"Item: {ebookingItem.woi_item}, " +
                        $"EBooking Item PK: {pk}. " +
                        "Please repair the historical Item mapping.");
                }
            }

            #endregion

            #region 9. 按 PK 更新 WMS Items

            foreach (var ebookingItem in ebookingItems)
            {
                var pk = ebookingItem.pk.Trim();

                var wmsItem = wmsItemByPk[pk];

                WhsOrderSubmitMapper.UpdateItem(
                    ebookingItem,
                    wmsItem,
                    orderPk);

                await _repositoryService
                    .WhsOrderItemRepository
                    .UpdateAsync(wmsItem);
            }

            #endregion
        }


        /// <summary>
        /// 构造 EBooking WHS Order 地址快照。
        /// 兼容旧前端地址字段和 OCR 地址字段。
        /// </summary>
        private static void AddEbookingAddress(List<EBOOKING_WHS_ORDER_ADDRESS> list, string orderPk,
            string addressType, WhsOrderAddressInput input)
        {
            if (input == null)
            {
                return;
            }

            #region 兼容旧前端 + OCR 字段

            // 地址名称：兼容新旧字段
            var name = FirstNotEmpty(input.add_name, input.add_address_name);

            var contact = input.add_contact?.Trim();
            var attn = input.add_attn?.Trim();

            // 电话：兼容新旧字段
            var tel = FirstNotEmpty(input.add_tel, input.add_phone);

            var mobile = input.add_mobile?.Trim();
            var fax = input.add_fax?.Trim();
            var email = input.add_email?.Trim();

            // 完整地址描述
            var addressDesc = input.add_address_desc?.Trim();

            if (string.IsNullOrWhiteSpace(addressDesc))
            {
                addressDesc = BuildAddressDescription(input);
            }

            // 地址主数据关联
            //var sourceAddressPk = FirstNotEmpty(input.source_address_pk, input.add_address);

            var sourceAddressPk = input.source_address_pk?.Trim();

            var sourceType = input.source_type?.Trim();

            if (string.IsNullOrWhiteSpace(sourceType))
            {
                sourceType = !string.IsNullOrWhiteSpace(sourceAddressPk)
                    ? "MASTER"
                    : "MANUAL";
            }

            // EIN
            var einNumber = input.add_ein_number?.Trim();

            // VAT
            var vatNumber = input.add_vat_number?.Trim();

            // USCI
            var usci = FirstNotEmpty(input.add_usci, input.add_uscl);

            // Tax Number
            var taxNo = FirstNotEmpty(input.add_tax_no, input.add_taxId);

            // Government Registration Number
            var govRegNum = FirstNotEmpty(input.add_gov_reg_num, taxNo);

            #endregion

            #region 空地址不保存

            var hasValue =
                  !string.IsNullOrWhiteSpace(name)
                  || !string.IsNullOrWhiteSpace(addressDesc)
                  || !string.IsNullOrWhiteSpace(input.add_address_code)
                  || !string.IsNullOrWhiteSpace(input.add_address1)
                  || !string.IsNullOrWhiteSpace(input.add_address2)
                  || !string.IsNullOrWhiteSpace(input.add_address3)
                  || !string.IsNullOrWhiteSpace(input.add_city)
                  || !string.IsNullOrWhiteSpace(input.add_state)
                  || !string.IsNullOrWhiteSpace(input.add_postal_code)
                  || !string.IsNullOrWhiteSpace(input.add_country_code)
                  || !string.IsNullOrWhiteSpace(contact)
                  || !string.IsNullOrWhiteSpace(attn)
                  || !string.IsNullOrWhiteSpace(tel)
                  || !string.IsNullOrWhiteSpace(mobile)
                  || !string.IsNullOrWhiteSpace(fax)
                  || !string.IsNullOrWhiteSpace(email)
                  || !string.IsNullOrWhiteSpace(sourceAddressPk)
                  || !string.IsNullOrWhiteSpace(einNumber)
                  || !string.IsNullOrWhiteSpace(vatNumber)
                  || !string.IsNullOrWhiteSpace(usci)
                  || !string.IsNullOrWhiteSpace(govRegNum);

            if (!hasValue)
            {
                return;
            }

            #endregion

            #region 构造 EBooking 地址实体

            list.Add(new EBOOKING_WHS_ORDER_ADDRESS
            {
                Id = 0,
                pk = Guid.NewGuid().ToString(),
                // 关联 EBOOKING_WHS_ORDER.pk
                wso_order_pk = orderPk,
                // SHIPPER / CONSIGNEE / NOTIFY_PARTY
                wso_address_type = addressType,
                // 地址序列
                wso_sequence = input.sequence <= 0
                    ? "1"
                    : input.sequence.ToString(),
                // 地址主数据关联
                wso_source_address_pk = sourceAddressPk,
                wso_source_type = sourceType,
                // 基础信息
                wso_address_code = input.add_address_code,
                wso_name = name,
                wso_contact = contact,
                wso_attn = attn,
                // 地址信息
                wso_address_desc = addressDesc,
                wso_address1 = input.add_address1,
                wso_address2 = input.add_address2,
                wso_address3 = input.add_address3,
                // 地区信息
                // 当前 EBOOKING_WHS_ORDER_ADDRESS 实体没有 wso_city 字段
                wso_state = input.add_state,
                wso_postal_code = input.add_postal_code,
                wso_country_code = input.add_country_code,
                // 联系方式
                wso_tel = tel,
                wso_mobile = mobile,
                wso_fax = fax,
                wso_email = email,
                // 企业认证信息
                wso_ein_number = einNumber,
                wso_vat_number = vatNumber,
                wso_usci = usci,
                wso_gov_reg_num = govRegNum,
                // Factory Code
                factory_short_code = input.add_address_code,
                // 启用状态
                wso_is_active = 1
            });

            #endregion
        }

        /// <summary>
        /// 根据结构化地址字段生成完整地址描述。
        /// </summary>
        private static string BuildAddressDescription(WhsOrderAddressInput input)
        {
            if (input == null)
            {
                return null;
            }

            var parts = new[]
                         {
                     input.add_address1,
                     input.add_address2,
                     input.add_address3,
                     input.add_city,
                     input.add_state,
                     input.add_postal_code,
                     input.add_country_code
                          };

            return string.Join(", ", parts
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim()));
        }


        private async Task SaveEbookingWhsOrderAddressesAsync(string orderPk, WhsOrderAddressInput shipper,
      WhsOrderAddressInput consignee, WhsOrderAddressInput notify)
        {
            if (string.IsNullOrWhiteSpace(orderPk))
                throw new AppException("EBooking Order PK cannot be empty.");

            var oldAddresses = await _repositoryService
                .EbookingWhsOrderAddressRepository
                .GetAll()
                .Where(x => x.wso_order_pk == orderPk)
                .ToListAsync();

            foreach (var old in oldAddresses)
            {
                await _repositoryService.EbookingWhsOrderAddressRepository.DeleteAsync(old);
            }

            var entities = new List<EBOOKING_WHS_ORDER_ADDRESS>();

            AddEbookingAddress(entities, orderPk, "SHIPPER", shipper);

            AddEbookingAddress(entities, orderPk, "CONSIGNEE", consignee);

            AddEbookingAddress(entities, orderPk, "NOTIFY_PARTY", notify);

            if (entities.Any())
            {
                await _repositoryService.EbookingWhsOrderAddressRepository.InsertRangeAsync(entities);
            }
        }
        #endregion

        #endregion

        #region Parse Order Item Excel

        public async Task<EbookingWhsOrderItemExcelParseOutput> ParseEbookingWhsOrderItemsExcelAsync(EbookingWhsOrderItemExcelParseInput input, string fileName, byte[] fileBytes, CancellationToken cancellationToken = default)
        {
            if (input == null)
                throw new AppException("Input cannot be empty.");
            if (string.IsNullOrWhiteSpace(input.whs_market_pk))
                throw new AppException("WHS Market PK is required.");
            if (string.IsNullOrWhiteSpace(fileName) ||
                !string.Equals(Path.GetExtension(fileName), ".xlsx",
                    StringComparison.OrdinalIgnoreCase))
                throw new AppException("Only .xlsx files are supported.");
            if (fileBytes == null || fileBytes.Length == 0)
                throw new AppException("Upload file cannot be empty.");
            if (fileBytes.LongLength > 30L * 1024 * 1024)
                throw new AppException("The uploaded file cannot exceed 30 MB.");

            cancellationToken.ThrowIfCancellationRequested();
            var orderPk = input.ebooking_whs_order_pk?.Trim();
            var marketPk = input.whs_market_pk.Trim();

            // 必须查询数据库。不能只相信前端 Market 名称或 PK。
            var market = await _repositoryService.WhsMarketRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == marketPk && x.is_active == 1,
                    cancellationToken);
            if (market == null)
                throw new AppException("WHS Market does not exist or is inactive.");

            var allowedMarkets = SplitItemImportMarkets(market.market);
            if (allowedMarkets.Count == 0)
                throw new AppException("The selected WHS Market has an empty Market code.");

            if (!string.IsNullOrWhiteSpace(input.whs_market) &&
                !allowedMarkets.SetEquals(SplitItemImportMarkets(input.whs_market)))
                throw new AppException(
                    $"Submitted Market [{input.whs_market}] does not match " +
                    $"Market PK [{market.pk}], whose Market is [{market.market}].");

            // 新增场景也必须已登录并具有客户组织身份。
            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var isSubmitted = false;
            var existingItems = new List<EBOOKING_WHS_ORDER_ITEM>();

            if (!string.IsNullOrWhiteSpace(orderPk))
            {
                var order = await _repositoryService.EbookingWhsOrderRepository
                    .GetAllReadonly().FirstOrDefaultAsync(x =>
                        x.pk == orderPk && x.wso_org_header_pk == orgHeaderPk,
                        cancellationToken);
                if (order == null)
                    throw new AppException("EBooking Order does not exist or access is denied.");
                if (order.wso_is_cancelled == 1 ||
                    string.Equals(order.wso_shipment_status?.Trim(), "Cancelled",
                        StringComparison.OrdinalIgnoreCase))
                    throw new AppException("Cancelled EBooking Order cannot import items.");

                // 即使 WMS 尚未同步状态，只要任一侧显示已收货/后续出库状态，都阻止导入。
                var ebookingStatus = order.wso_shipment_status?.Trim();
                if (new[] { "Received", "Receiced", "PartialGeneratedOB", "GeneratedOB" }
                    .Contains(ebookingStatus, StringComparer.OrdinalIgnoreCase))
                    throw new AppException("EBooking Order has been received and cannot import items.");

                // 附件 Submit / Save 都使用 WMS.pk == EBooking.pk 关联。
                var wmsOrder = await _repositoryService.WhsOrderRepository.GetAllReadonly()
                    .FirstOrDefaultAsync(x => x.pk == order.pk, cancellationToken);
                if (wmsOrder?.wso_is_cancelled == 1)
                    throw new AppException("The linked WMS Order has been cancelled.");
                EnsureWmsOrderLineEditable(wmsOrder);


                // Pending Approve 禁止 Excel 解析/导入。
                if (string.Equals(order.wso_status, EbookingOrderStatus.PendingApprove, StringComparison.OrdinalIgnoreCase))
                {
                    throw new AppException("Shipping Order is pending unlock approval.");
                }

                var isDraft = string.Equals(order.wso_status, EbookingOrderStatus.Draft, StringComparison.OrdinalIgnoreCase);

                if (!isDraft && !IsSubmittedOrder(order))
                {
                    throw new AppException(
                        $"Shipping Order status [{order.wso_status}] " +
                        "does not allow Order Line import.");
                }

                // 解锁后的 Draft，不再因为 WMS Order 存在
                // 就视为 Submitted。
                isSubmitted = IsSubmittedOrder(order);

                if (isSubmitted && wmsOrder == null)
                {
                    throw new AppException(
                        "Submitted WMS Order does not exist. " +
                        "Please check order synchronization.");
                }

                // 解锁后的 Draft 检查 Inbound。
                if (isDraft && wmsOrder != null)
                {
                    if (await HasRelatedInboundAsync(order.pk))
                    {
                        throw new AppException(
                            "Shipping Order already has an Inbound Order. " +
                            "Cannot import Order Lines.");
                    }
                }

                if (string.IsNullOrWhiteSpace(order.wso_market_pk) ||
                    !string.Equals(order.wso_market_pk.Trim(), market.pk?.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    throw new AppException(
                        $"Submitted Market [{market.market}] does not match EBooking Order Market [{order.wso_market}].");


                // 只有 Submitted 状态才要求 EBooking
                // 与 WMS 的 Market 完全一致。
                // Draft 解锁后，Portal Header 可能已经变化，
                // 但 WMS Header 尚未同步。
                if (isSubmitted &&
                    wmsOrder != null &&
                    !string.Equals(
                        wmsOrder.wso_market_pk?.Trim(),
                        market.pk?.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new AppException(
                        "EBooking and WMS Order Market PKs are inconsistent.");
                }

                existingItems = await _repositoryService.EbookingWhsOrderItemRepository
                    .GetAllReadonly().Where(x =>
                        x.woi_parent_id == order.pk &&
                        x.woi_parent_table == WhsOrderParentTable &&
                        x.woi_org_header_pk == orgHeaderPk)
                    .ToListAsync(cancellationToken);
            }

            using var stream = new MemoryStream(fileBytes);
            ExcelPackage package;
            try
            {
                package = new ExcelPackage(stream);
            }
            catch (InvalidDataException)
            {
                throw new AppException("Invalid XLSX file. Please upload a valid Excel workbook.");
            }

            using (package)
            {
                var sheet = package.Workbook.Worksheets.FirstOrDefault(x =>
                    string.Equals(x.Name.Trim(), "Shipping Order",
                        StringComparison.OrdinalIgnoreCase));
                if (sheet?.Dimension == null)
                    throw new AppException("Worksheet [Shipping Order] is missing or empty.");
                if (sheet.Dimension.End.Row > 20001 || sheet.Dimension.End.Column > 256)
                    throw new AppException(
                        "Template exceeds 20000 data rows or 256 columns. " +
                        "Please remove excess rows/columns, including unused formatting.");

                // 表头规范化只处理大小写、空格、换行和标点，不改变明细内容。
                var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (var col = 1; col <= sheet.Dimension.End.Column; col++)
                {
                    var key = NormalizeItemImportHeader(sheet.Cells[1, col].Text);
                    if (key.Length == 0) continue;
                    if (headers.ContainsKey(key))
                        throw new AppException($"Duplicate Excel header: {sheet.Cells[1, col].Text}.");
                    headers.Add(key, col);
                }

                int Column(params string[] names)
                {
                    var matches = names.Select(NormalizeItemImportHeader)
                        .Where(headers.ContainsKey).Select(x => headers[x]).Distinct().ToList();
                    if (matches.Count == 0)
                        throw new AppException($"Missing Excel column: {names[0]}.");
                    if (matches.Count > 1)
                        throw new AppException($"Ambiguous Excel columns for: {names[0]}.");
                    return matches[0];
                }

                var cMarket = Column("Market");
                var cInvoice = Column("Invoice number");
                var cPacking = Column("Packing list number");
                var cDesc = Column("Description of goods");
                var cItem = Column("ITEM CODE (with Dash)", "ITEM CODE");
                var cPcs = Column("Number of PCS");
                var cCtn = Column("Number of Cartons");
                var cGross = Column("Gross Weight (KG)");
                var cNet = Column("Net Weight (KG)");
                var cVolume = Column("Measurement (CBM)");
                // 兼容附件中的 Palletiztion 拼写，以及修正后的 Palletization。
                var cPallet = Column("Palletiztion? (Y/N)", "Palletization? (Y/N)");
                var cBattery = Column("Battery included? (If yes, please provide MSDS)",
                    "Battery included? (Y/N)", "Battery included?");
                var cHs = Column("HS CODE");
                var importColumns = new[] { cMarket, cInvoice, cPacking, cDesc, cItem,
            cPcs, cCtn, cGross, cNet, cVolume, cPallet, cBattery, cHs };

                var output = new EbookingWhsOrderItemExcelParseOutput
                {
                    ebooking_whs_order_pk = string.IsNullOrWhiteSpace(orderPk) ? null : orderPk,
                    whs_market_pk = market.pk,
                    whs_market = market.market,
                    is_edit = !string.IsNullOrWhiteSpace(orderPk)
                };

                for (var row = 2; row <= sheet.Dimension.End.Row; row++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    bool hasData = importColumns.Any(col =>
                        (sheet.Cells[row, col].Value != null &&
                         (!(sheet.Cells[row, col].Value is string text) ||
                          !string.IsNullOrWhiteSpace(text))) ||
                        !string.IsNullOrWhiteSpace(sheet.Cells[row, col].Formula));
                    if (!hasData) continue;

                    foreach (var col in importColumns)
                    {
                        var cell = sheet.Cells[row, col];
                        if (cell.Merge)
                            throw new AppException(
                                $"Shipping Order!{cell.Address}: merged detail cells are not supported.");
                        if (!string.IsNullOrWhiteSpace(cell.Formula))
                            throw new AppException(
                                $"Shipping Order!{cell.Address}: please paste formulas as values before importing.");
                        if (cell.Value is ExcelErrorValue)
                            throw new AppException(
                                $"Shipping Order!{cell.Address}: Excel error value [{cell.Text}].");
                    }

                    var itemMarket = ReadItemImportText(sheet, row, cMarket, true);
                    var itemMarkets = SplitItemImportMarkets(itemMarket);
                    if (itemMarkets.Count == 0 || !itemMarkets.IsSubsetOf(allowedMarkets))
                        throw new AppException(
                            $"Excel row {row}: Item Market [{itemMarket}] is not in " +
                            $"Order Market [{market.market}].");

                    var itemCode = ReadItemImportText(sheet, row, cItem, true);
                    output.item_list.Add(new WhsOrderItemCreateUpdateInput
                    {
                        // 先解析为临时行，随后按完整业务键回填唯一匹配的旧行 Id/PK。
                        Id = 0,
                        pk = null,
                        upload_key = Guid.NewGuid().ToString("N"),
                        woi_parent_id = output.ebooking_whs_order_pk,
                        woi_parent_table = WhsOrderParentTable,
                        woi_market = itemMarket,
                        woi_market_pk = market.pk,
                        woi_plant_id = market.plant_id,
                        woi_item = itemCode,
                        woi_item_code = itemCode,
                        woi_invoice_no = ReadItemImportText(sheet, row, cInvoice),
                        woi_packlist_no = ReadItemImportText(sheet, row, cPacking),
                        woi_desc = ReadItemImportText(sheet, row, cDesc, false, null),
                        woi_hs_code = ReadItemImportText(sheet, row, cHs),
                        woi_pieces = ReadItemImportInteger(sheet, row, cPcs),
                        woi_outer_pack = ReadItemImportInteger(sheet, row, cCtn),
                        woi_gross_wt = ReadItemImportMeasure(sheet, row, cGross, true),
                        woi_net_wt = ReadItemImportMeasure(sheet, row, cNet, false),
                        woi_volume = ReadItemImportMeasure(sheet, row, cVolume, true),
                        woi_gw_unit = "KG",
                        woi_nw_unit = "KG",
                        woi_vol_unit = "CBM",
                        woi_outpack_unit = "CTN",
                        woi_is_palletization = ReadItemImportFlag(sheet, row, cPallet),
                        woi_is_battery_included = ReadItemImportFlag(sheet, row, cBattery),
                        woi_is_dg = 0
                    });
                }

                if (output.item_list.Count == 0)
                {
                    throw new AppException("No Order Item rows found in [Shipping Order].");
                }

                #region SO Item 五字段合并

                var originalItemCount = output.item_list.Count;

                output.item_list = MergeEbookingImportedItems(output.item_list);

                Logger.Info(
                    $"EBooking SO Item Excel merge completed. " +
                    $"Original Count: {originalItemCount}, " +
                    $"Merged Count: {output.item_list.Count}, " +
                    $"Reduced Count: {originalItemCount - output.item_list.Count}");

                #endregion

                // 必须在合并后匹配旧行身份。
                // 避免重复 Excel 行分别匹配同一个数据库 PK。
                BindEbookingImportedItemIdentities(
                    output.item_list,
                    existingItems,
                    isSubmitted);

                output.item_count = output.item_list.Count;
                output.total_pieces = output.item_list.Sum(x => (long)(x.woi_pieces ?? 0));
                output.total_cartons = output.item_list.Sum(x => (long)(x.woi_outer_pack ?? 0));
                output.total_gross_weight = output.item_list.Sum(x => x.woi_gross_wt ?? 0m);
                // 有任意明细缺净重，则汇总也未知，避免把部分净重误当完整总净重。
                output.total_net_weight = output.item_list.All(x => x.woi_net_wt.HasValue)
                    ? output.item_list.Sum(x => x.woi_net_wt.Value)
                    : (decimal?)null;
                output.total_volume = output.item_list.Sum(x => x.woi_volume ?? 0m);
                return output;
            }
        }

        private static HashSet<string> SplitItemImportMarkets(string value)
        {
            return new HashSet<string>(
                (value ?? string.Empty).Replace('／', '/')
                    .Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim()).Where(x => x.Length > 0),
                StringComparer.OrdinalIgnoreCase);
        }

        private static string NormalizeItemImportHeader(string value)
        {
            return Regex.Replace((value ?? string.Empty).Trim().ToUpperInvariant(),
                @"[^\p{L}\p{N}]", string.Empty);
        }

        private static string ReadItemImportText(
            ExcelWorksheet sheet, int row, int col,
            bool required = false, int? maxLength = 200)
        {
            // Text 保留如 Packing List/HS Code 的 Excel 显示格式和前导零。
            var value = sheet.Cells[row, col].Text?.Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    throw new AppException(
                        $"Excel row {row}, [{sheet.Cells[1, col].Text}]: value is required.");
                return null;
            }
            if (maxLength.HasValue && value.Length > maxLength.Value)
                throw new AppException(
                    $"Excel row {row}, [{sheet.Cells[1, col].Text}]: " +
                    $"maximum length is {maxLength.Value}.");
            return value;
        }

        private static decimal? ReadItemImportNumber(
            ExcelWorksheet sheet, int row, int col, bool required)
        {
            var cell = sheet.Cells[row, col];
            var raw = cell.Value;
            var label = $"Excel row {row}, [{sheet.Cells[1, col].Text}]";
            if (raw == null || (raw is string blank && string.IsNullOrWhiteSpace(blank)))
            {
                if (required) throw new AppException($"{label}: value is required.");
                return null;
            }

            decimal number;
            if (raw is string text)
            {
                text = text.Trim();
                if (!Regex.IsMatch(text, @"^[+-]?(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]+)?$") ||
                    !decimal.TryParse(text, NumberStyles.AllowLeadingSign |
                        NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                        CultureInfo.InvariantCulture, out number))
                    throw new AppException($"{label}: invalid number [{text}].");
            }
            else
            {
                if (!(raw is byte || raw is short || raw is int || raw is long ||
                      raw is float || raw is double || raw is decimal))
                    throw new AppException($"{label}: a numeric value is required.");
                try { number = Convert.ToDecimal(raw, CultureInfo.InvariantCulture); }
                catch (OverflowException)
                { throw new AppException($"{label}: number is out of range."); }
            }

            if (number < 0)
                throw new AppException($"{label}: negative values are not allowed.");
            return number;
        }

        private static int ReadItemImportInteger(ExcelWorksheet sheet, int row, int col)
        {
            var number = ReadItemImportNumber(sheet, row, col, true).Value;
            if (number != decimal.Truncate(number) || number > int.MaxValue)
                throw new AppException(
                    $"Excel row {row}, [{sheet.Cells[1, col].Text}]: " +
                    $"a whole number from 0 to {int.MaxValue} is required.");
            return (int)number;
        }

        private static decimal? ReadItemImportMeasure(
            ExcelWorksheet sheet, int row, int col, bool required)
        {
            var number = ReadItemImportNumber(sheet, row, col, required);
            if (!number.HasValue) return null;
            var rounded = decimal.Round(number.Value, 5, MidpointRounding.AwayFromZero);
            if (rounded > 9999999999999.99999m)
                throw new AppException(
                    $"Excel row {row}, [{sheet.Cells[1, col].Text}]: exceeds decimal(18,5).");
            return rounded;
        }

        private static int ReadItemImportFlag(ExcelWorksheet sheet, int row, int col)
        {
            var text = ReadItemImportText(sheet, row, col)?.ToUpperInvariant();
            switch (text)
            {
                case null: case "N": case "NO": case "0": case "FALSE": return 0;
                case "Y": case "YES": case "1": case "TRUE": return 1;
                default:
                    throw new AppException(
                        $"Excel row {row}, [{sheet.Cells[1, col].Text}]: " +
                        $"invalid flag [{text}], please use Y or N.");
            }
        }



        // 模板没有数据库 PK。仅用完整业务键唯一匹配，不只凭 Item Code 猜测。
        private static string EbookingImportItemKey(string market, string invoice, string packing, string desc, string itemCode)
        {
            var normalizedMarket = string.Join("/",
                SplitItemImportMarkets(market)
                    .Select(x => x.ToUpperInvariant())
                    .OrderBy(x => x, StringComparer.Ordinal));

            return JsonSerializer.Serialize(new[]
                      {
                  normalizedMarket,
                  NormalizeEbookingItemMergeKey(invoice),
                  NormalizeEbookingItemMergeKey(packing),
                  NormalizeEbookingItemMergeKey(desc),
                  NormalizeEbookingItemMergeKey(itemCode)
                        });
        }

        #region EBooking Excel SO Item Merge

        /// <summary>
        /// Excel SO 明细五字段合并。
        /// 与 OCR 的 MergeEbookingBookingItems 保持相同规则。
        /// </summary>
        private static List<WhsOrderItemCreateUpdateInput> MergeEbookingImportedItems(List<WhsOrderItemCreateUpdateInput> items)
        {
            if (items == null || items.Count == 0)
            {
                return new List<WhsOrderItemCreateUpdateInput>();
            }

            var validItems = items
                .Where(x => x != null)
                .ToList();

            if (validItems.Count <= 1)
            {
                return validItems;
            }

            var groups = validItems
                .GroupBy(x => new
                {
                    Market = NormalizeEbookingItemMergeKey(x.woi_market),
                    InvoiceNo = NormalizeEbookingItemMergeKey(x.woi_invoice_no),
                    PackListNo = NormalizeEbookingItemMergeKey(x.woi_packlist_no),
                    Desc = NormalizeEbookingItemMergeKey(x.woi_desc),
                    ItemCode = NormalizeEbookingItemMergeKey(x.woi_item_code)
                })
                .ToList();

            var result = new List<WhsOrderItemCreateUpdateInput>();

            foreach (var group in groups)
            {
                var item = group.First();

                if (group.Count() == 1)
                {
                    result.Add(item);
                    continue;
                }

                // 数量累计。
                // checked 防止 int 数量累加溢出。
                item.woi_outer_pack = checked(
                    group.Sum(x => (long)(x.woi_outer_pack ?? 0))
                        is var cartons && cartons <= int.MaxValue
                        ? (int)cartons
                        : throw new AppException(
                            "Merged cartons exceed the maximum integer value."));

                item.woi_pieces = checked(
                    group.Sum(x => (long)(x.woi_pieces ?? 0))
                        is var pieces && pieces <= int.MaxValue
                        ? (int)pieces
                        : throw new AppException(
                            "Merged pieces exceed the maximum integer value."));

                // 重量、体积累计。
                item.woi_gross_wt = group.Sum(x => x.woi_gross_wt);
                item.woi_net_wt = group.Sum(x => x.woi_net_wt);
                item.woi_volume = group.Sum(x => x.woi_volume);

                // 任意一行为 1，则合并后为 1。
                item.woi_is_battery_included = group.Any(x => x.woi_is_battery_included == 1) ? 1 : 0;

                item.woi_is_dg = group.Any(x => x.woi_is_dg == 1) ? 1 : 0;

                item.woi_is_palletization = group.Any(x => x.woi_is_palletization == 1) ? 1 : 0;

                // 其他字段保留第一条。
                result.Add(item);
            }

            return result;
        }

        #endregion

        private static void BindEbookingImportedItemIdentities(List<WhsOrderItemCreateUpdateInput> imported, List<EBOOKING_WHS_ORDER_ITEM> existing, bool isSubmitted)
        {
            var byKey = existing
                .GroupBy(x => EbookingImportItemKey(
                    x.woi_market,
                    x.woi_invoice_no,
                    x.woi_packlist_no,
                    x.woi_desc,
                    x.woi_item))
                .ToDictionary(x => x.Key, x => x.ToList());

            var seen = new HashSet<string>(StringComparer.Ordinal);

            for (var index = 0; index < imported.Count; index++)
            {
                var item = imported[index];

                var key = EbookingImportItemKey(
                    item.woi_market,
                    item.woi_invoice_no,
                    item.woi_packlist_no,
                    item.woi_desc,
                    item.woi_item);

                if (!seen.Add(key))
                {
                    throw new AppException(
                        $"Imported detail {index + 1}, Item [{item.woi_item}]: " +
                        "duplicate Market + Invoice + Packing List + " +
                        "Description + Item Code after merging.");
                }

                if (!byKey.TryGetValue(key, out var matches))
                {
                    if (isSubmitted)
                    {
                        throw new AppException(
                            $"Imported detail {index + 1}, " +
                            $"Item [{item.woi_item}]: " +
                            "no matching existing line. " +
                            "Submitted orders cannot add lines. " +
                            "Market, Invoice, Packing List, Description " +
                            "and Item Code must match.");
                    }

                    continue;
                }

                if (matches.Count != 1)
                {
                    throw new AppException(
                        $"Item [{item.woi_item}] matches multiple existing lines. " +
                        "Import cannot determine which line to update.");
                }

                var old = matches[0];

                item.Id = old.Id;
                item.pk = old.pk;

                // Excel 未提供的字段继续保留。
                item.woi_buyer = old.woi_buyer;
                item.woi_seller = old.woi_seller;
                item.woi_po_number = old.woi_po_number;
                item.woi_inner_pack = old.woi_inner_pack;
                item.woi_innerpack_unit = old.woi_innerpack_unit;
                item.woi_is_dg = old.woi_is_dg;
                item.woi_dg_type = old.woi_dg_type;
                item.woi_dg_desc = old.woi_dg_desc;
                item.whs_doc_pk = old.whs_doc_pk;
                item.create_user = old.create_user;
                item.sync_status = old.sync_status;
                item.sync_time = old.sync_time;
            }
        }

        #endregion

        #region Download Order Line Template

        /// <summary>
        /// 下载 Shipper Order - Order Line 模板
        /// 1，读取路径找物理模板
        /// 2，物理模板没读到，记录日志取容灾版本
        /// </summary>
        public async Task<byte[]> DownloadOrderLineTemplateAsync()
        {
            var templatePath = GetOrderLineTemplatePath();

            //使用物理模板
            if (System.IO.File.Exists(templatePath))
            {
                return await System.IO.File.ReadAllBytesAsync(templatePath);
            }

            //模板不存在，只记录日志，不影响用户下载
            Logger.Warn(
                $"Shipper Order Line Excel template does not exist. " +
                $"Fallback to dynamically generated template. " +
                $"Environment: [{_webHostEnvironment.EnvironmentName}], " +
                $"Template path: [{templatePath}]"
            );

            //动态生成一个同样的模板
            return BuildOrderLineTemplate();
        }

        /// <summary>
        /// 物理主模版
        /// </summary>
        /// <returns></returns>
        /// <exception cref="AppException"></exception>
        private string GetOrderLineTemplatePath()
        {
            const string fileName = "_SHIPPER_ORDER_LINE_FORMAT_v1.xlsx";

            string templatePath;

            if (_webHostEnvironment.IsDevelopment())
            {
                templatePath = Path.Combine(
                    Directory.GetCurrentDirectory(), "WarehouseTemplate", "ShipperOrder", "OrderLine", fileName
                );
            }
            else
            {
                templatePath = Path.Combine(
                    _webHostEnvironment.ContentRootPath, "wwwroot", "WarehouseTemplate", "ShipperOrder", "OrderLine", fileName
                );
            }

            templatePath = Path.GetFullPath(templatePath);

            if (!System.IO.File.Exists(templatePath))
            {
                //throw new AppException(
                //    $"Shipper Order Line Excel template does not exist. " +
                //    $"Environment: [{_webHostEnvironment.EnvironmentName}], " +
                //    $"Template path: [{templatePath}]"
                //);
            }

            return templatePath;
        }

        /// <summary>
        /// 容灾
        /// </summary>
        /// <returns></returns>
        private byte[] BuildOrderLineTemplate()
        {
            using var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add("Shipping Order");

            #region Header

            var headers = new[]
            {
                "Market",
                "Invoice number",
                "Packing list number",
                "Description of goods",
                "ITEM CODE\n(with Dash)",
                "Number of PCS",
                "Number of Cartons",
                "Gross Weight (KG)",
                "Net Weight (KG)",
                "Measurement\n(CBM)",
                "Palletiztion?\n(Y/N)",
                "Battery included? (If yes, please provide MSDS)",
                "HS CODE"
            };

            for (var i = 0; i < headers.Length; i++)
            {
                ws.Cells[1, i + 1].Value = headers[i];
            }

            #endregion

            #region Column Width

            // 按你上传的 Excel 实际列宽设置
            ws.Column(1).Width = 15.3984375; // A Market
            ws.Column(2).Width = 12;         // B Invoice
            ws.Column(3).Width = 16;         // C Packing list
            ws.Column(4).Width = 20.8984375; // D Description
            ws.Column(5).Width = 14.3984375; // E Item Code
            ws.Column(6).Width = 17.09765625;// F PCS
            ws.Column(7).Width = 16.5;       // G Cartons
            ws.Column(8).Width = 13.8984375; // H GW
            ws.Column(9).Width = 15.5;       // I NW
            ws.Column(10).Width = 14.3984375;// J CBM
            ws.Column(11).Width = 13.69921875;// K Palletization
            ws.Column(12).Width = 17.59765625;// L Battery
            ws.Column(13).Width = 17.59765625;// M HS Code

            #endregion

            #region Row Height

            // 原始模板第一行高度约 51.9
            ws.Row(1).Height = 51.9;

            // Excel 默认行高
            for (var row = 2; row <= 21; row++)
            {
                ws.Row(row).Height = 15.6;
            }

            #endregion

            #region Template Range Style

            // 原模板主要填写区域
            const int firstRow = 1;
            const int lastRow = 21;
            const int firstCol = 1;
            const int lastCol = 13;

            var range = ws.Cells[firstRow, firstCol, lastRow, lastCol];

            // 黄色背景
            range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Yellow);

            // 黑色细边框
            range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            range.Style.Border.Top.Color.SetColor(System.Drawing.Color.Black);
            range.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Black);
            range.Style.Border.Left.Color.SetColor(System.Drawing.Color.Black);
            range.Style.Border.Right.Color.SetColor(System.Drawing.Color.Black);

            // 垂直居中
            range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            #endregion

            #region Header Style

            var headerRange = ws.Cells[1, 1, 1, 13];

            headerRange.Style.Font.Name = "Calibri";
            headerRange.Style.Font.Size = 11;
            headerRange.Style.Font.Bold = true;

            headerRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            headerRange.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            headerRange.Style.WrapText = true;

            #endregion

            #region Detail Style

            var detailRange = ws.Cells[2, 1, 21, 13];

            detailRange.Style.Font.Name = "Calibri";
            detailRange.Style.Font.Size = 11;

            detailRange.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            #endregion

            #region Print Settings

            ws.PrinterSettings.PrintArea = ws.Cells["A1:M21"];
            ws.PrinterSettings.HorizontalCentered = true;
            ws.PrinterSettings.Orientation = OfficeOpenXml.eOrientation.Portrait;
            ws.PrinterSettings.PaperSize = OfficeOpenXml.ePaperSize.A4;
            ws.PrinterSettings.LeftMargin = 0.31496062992125984m;
            ws.PrinterSettings.RightMargin = 0.19685039370078741m;
            ws.PrinterSettings.TopMargin = 0.39370078740157483m;
            ws.PrinterSettings.BottomMargin = 0.39370078740157483m;
            ws.PrinterSettings.HeaderMargin = 0.31496062992125984m;
            ws.PrinterSettings.FooterMargin = 0.31496062992125984m;

            #endregion

            // 默认打开 Shipping Order
            ws.View.SetTabSelected();

            return package.GetAsByteArray();
        }

        #endregion

        #region Reuqest Unlock

        private static class EbookingOrderStatus
        {
            public const string Draft = "Draft";
            // 保留现有数据库拼写
            public const string Submitted = "Submited";
            public const string PendingApprove = "Pending Approve";
        }

        public async Task RequestUnlockAsync(string orderPk)
        {
            #region 1. 参数校验

            if (string.IsNullOrWhiteSpace(orderPk))
            {
                throw new AppException("Order PK cannot be empty.");
            }

            orderPk = orderPk.Trim();

            var orgHeaderPk = await GetRequiredOrgHeaderPk();

            #endregion

            #region 2. 查询 EBooking Order

            var order = await _repositoryService
                .EbookingWhsOrderRepository
                .GetAll()
                .FirstOrDefaultAsync(x =>
                    x.pk == orderPk &&
                    x.wso_org_header_pk == orgHeaderPk &&
                    x.wso_is_cancelled == 0);

            if (order == null)
            {
                throw new AppException(
                    "Shipping Order does not exist or access denied.");
            }

            #endregion

            #region 3. 检查 Portal Status

            if (string.Equals(
                order.wso_status,
                EbookingOrderStatus.PendingApprove,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException(
                    "Unlock request is already pending approval.");
            }

            if (!IsSubmittedOrder(order))
            {
                throw new AppException(
                    "Only submitted Shipping Orders can request unlock.");
            }

            #endregion

            #region 4. 查询 WMS Order

            var wmsOrder = await _repositoryService
                .WhsOrderRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == order.pk);

            if (wmsOrder == null)
            {
                throw new AppException(
                    "The Shipping Order has not been synchronized to WMS.");
            }

            if (wmsOrder.wso_is_cancelled == 1)
            {
                throw new AppException(
                    "Cancelled WMS Shipping Orders cannot request unlock.");
            }

            #endregion

            #region 5. WMS 必须是 Ordered

            if (!string.Equals(
                wmsOrder.wso_shipment_status,
                WhsOrderStatus.Ordered,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException(
                    $"SO: {wmsOrder.wso_consign_no} cannot request unlock. " +
                    $"WMS status is [{wmsOrder.wso_shipment_status}]. " +
                    "Only Ordered status is allowed.");
            }

            #endregion

            #region 6. 检查关联 Inbound

            if (await HasRelatedInboundAsync(order.pk))
            {
                throw new AppException(
                    "This Shipping Order already has an Inbound Order " +
                    "and cannot request unlock.");
            }

            #endregion

            #region 7. 修改 Portal Status

            order.wso_status = EbookingOrderStatus.PendingApprove;

            await _repositoryService
                .EbookingWhsOrderRepository
                .UpdateAsync(order);

            #endregion

            #region 8. 发送 Request Unlock 邮件通知

            await _backgroundJobManager.EnqueueAsync<
            SendWhsOrderUnlockEmailJob,
            SendWhsOrderUnlockEmailJobArgs>(
            new SendWhsOrderUnlockEmailJobArgs
            {
                order_pk = order.pk,
                user_id = AbpSession.UserId,
                // 记录用户申请解锁的时间
                request_time = Clock.Now,
                request_id = Guid.NewGuid().ToString("N")
            });

            #endregion
        }
        private async Task<bool> HasRelatedInboundAsync(string orderPk)
        {
            if (string.IsNullOrWhiteSpace(orderPk))
            {
                return false;
            }

            orderPk = orderPk.Trim();

            return await _repositoryService
                .WhsInboundItemRepository
                .GetAllReadonly()
                .AnyAsync(x => x.whs_order_pk == orderPk);
        }
        #endregion

        #region DI-  OCR

        #region Dto

        private sealed class DIRecognitionAddressDto
        {
            public string add_name { get; set; }

            public string add_address_code { get; set; }

            public string add_address_desc { get; set; }

            public string add_address1 { get; set; }

            public string add_address2 { get; set; }

            public string add_address3 { get; set; }

            public string add_city { get; set; }

            public string add_state { get; set; }

            public string add_country { get; set; }

            public string add_postal_code { get; set; }

            public string add_contact { get; set; }

            public string add_attn { get; set; }

            public string add_tel { get; set; }

            public string add_email { get; set; }

            public string add_fax { get; set; }

            public string add_ein_number { get; set; }

            public string add_vat_number { get; set; }

            public string add_usci { get; set; }
        }


        #endregion

        /// <summary>
        /// DI OCR 文件识别。
        /// 只负责识别、映射和返回前端预览数据，不保存 Ebooking WHS Order。
        /// 支持 PDF、XLSX。
        /// </summary>
        public async Task<WhsBookingFileRecognizeOutput> RecognizeWhsDIFileAsync(string fileName, byte[] fileBytes,
            CancellationToken cancellationToken = default)
        {
            #region 校验

            if (string.IsNullOrWhiteSpace(fileName))
                throw new AppException("File name can not be empty.");

            if (fileBytes == null || fileBytes.Length == 0)
                throw new AppException("Upload file can not be empty.");

            if (string.IsNullOrWhiteSpace(_facadeConfiguration.WarehouseOCRUrl))
                throw new AppException("WarehouseOCRUrl is not configured.");

            const long maxFileSizeMb = 30;
            var maxFileSizeBytes = maxFileSizeMb * 1024L * 1024L;

            if (fileBytes.LongLength > maxFileSizeBytes)
                throw new AppException(
                    $"The uploaded file can not exceed {maxFileSizeMb} MB.");

            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();

            if (extension != ".pdf" && extension != ".xlsx")
                throw new AppException("Only PDF and XLSX files are supported.");

            var uploadFileName = Path.GetFileName(fileName);

            if (string.IsNullOrWhiteSpace(uploadFileName))
                uploadFileName = $"di_{Guid.NewGuid():N}{extension}";

            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            timeoutCts.CancelAfter(TimeSpan.FromSeconds(180));
            #endregion

            try
            {
                Logger.Info($"开始调用 DI OCR，文件名：{uploadFileName}");

                // 1. 调用 AI OCR
                var responseJson = await _thirdPartyOCRApiClient.OCRAsync(
                    _facadeConfiguration.WarehouseDIOCRUrl,
                    fileBytes,
                    uploadFileName,
                    contentType: contentType,
                    cancellationTokenSource: timeoutCts);

                if (string.IsNullOrWhiteSpace(responseJson))
                    throw new AppException("DI recognition service returned an empty response.");

                Logger.Info($"DI OCR 识别成功，文件名：{uploadFileName}，结果：{responseJson}");

                // 2. 独立 DI JSON 映射
                var recognizeResult = await MapDIRecognitionResponseAsync(responseJson, cancellationToken);

                recognizeResult ??= new WhsBookingFileRecognizeOutput
                {
                    orders = new List<EbookingWhsOrderDetailOutput>()
                };

                recognizeResult.orders ??= new List<EbookingWhsOrderDetailOutput>();

                // 3. 获取默认 Warehouse
                var defaultWarehouse = await GetCurrentDeptDefaultWarehouseAsync(cancellationToken);

                if (defaultWarehouse == null)
                    throw new AppException("Current department has no default Warehouse.");

                foreach (var order in recognizeResult.orders)
                {
                    order.wso_trade_type = "DI";

                    order.wso_warehouse_pk = defaultWarehouse.pk;
                    order.wso_warehouse_code = defaultWarehouse.warehouse_code;
                }

                if (!recognizeResult.orders.Any())
                {
                    throw new AppException("No valid DI order was recognized from the uploaded file.");
                }

                // 4. 保存原始上传文件
                var firstOrder = recognizeResult.orders.FirstOrDefault();

                var document = await SaveBookingUploadDocumentAsync(
                   uploadFileName,
                   fileBytes,
                   orderPk: null,
                   referenceNo: firstOrder?.wso_consign_no,
                   warehousePk: defaultWarehouse.pk);

                // 5. 返回附件信息
                recognizeResult.document_pk = document.DocumentPk;
                recognizeResult.file_path = document.FilePath;
                recognizeResult.file_name = document.FileName;

                foreach (var order in recognizeResult.orders)
                {
                    order.document_pk = document.DocumentPk;
                }

                return recognizeResult;
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                Logger.Error("DI recognition service timed out after 180 seconds.");

                throw new AppException("DI recognition service timed out after 180 seconds.");
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("DI OCR connection failed.", ex);

                throw new AppException("Unable to connect to DI recognition service. " + $"Error: [{ex.Message}]");
            }
            catch (Exception ex)
            {
                Logger.Error($"DI OCR processing failed. File: {uploadFileName}", ex);

                throw;
            }
        }

        #region DI Json映射 转换dto

        /// <summary>
        /// DI OCR JSON 转换为 WhsOrderSaveInput。
        /// 只负责识别结果映射，不查询 Market / Organization。
        /// </summary>
        private async Task<WhsBookingFileRecognizeOutput> MapDIRecognitionResponseAsync(string responseJson, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(responseJson))
                throw new AppException("DI recognition response can not be empty.");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            using var jsonDocument = JsonDocument.Parse(responseJson);

            var orderElements = GetThirdPartyOrderElements(jsonDocument.RootElement);

            var result = new WhsBookingFileRecognizeOutput
            {
                orders = new List<EbookingWhsOrderDetailOutput>()
            };

            var soNumberSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var element in orderElements)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (element.ValueKind != JsonValueKind.Object)
                    continue;

                // 1. 数字精度和布尔值处理
                var normalizedJson = NormalizeBookingBooleanToInt(element.GetRawText());

                normalizedJson = NormalizeBookingNumberPrecision(normalizedJson);

                // 2. 转换主表和 Item
                var order = JsonSerializer.Deserialize<EbookingWhsOrderDetailOutput>(normalizedJson, options);

                if (order == null)
                    continue;

                // 3. DI 类型
                order.wso_trade_type = "DI";

                // 4. Mattel SO Number
                order.wso_consign_no = GetJsonString(element, "Mattel_SO_No");

                if (!string.IsNullOrWhiteSpace(order.wso_consign_no))
                {
                    var normalizedSoNumber = order.wso_consign_no.Trim();

                    // 1. 检查当前 OCR 文件内部是否重复
                    if (!soNumberSet.Add(normalizedSoNumber))
                    {
                        throw new AppException($"Duplicate Mattel SO Number [{normalizedSoNumber}] found in DI OCR result.");
                    }

                    // 2. 检查数据库中是否已经存在
                    await ValidateDiSoNumberAsync(normalizedSoNumber);

                    order.wso_consign_no = normalizedSoNumber;
                }
                else
                {
                    // Mattel SO Number 未识别到，正常返回，不做重复校验
                    order.wso_consign_no = null;
                }
                // 5. DI 额外预览字段
                order.wso_oc_number = GetJsonString(element, "OC_No");

                order.wso_customer_code = GetJsonString(element, "customer_code");

                order.wso_customer_name = GetJsonString(element, "customer_name");

                // 6. DI 不使用 Market
                order.market = null;
                order.wso_market = null;
                order.wso_market_pk = null;
                order.wso_plant_id = null;

                // 7. Factory
                order.factory = MapDIFactory(element);

                // 8. Shipper
                order.shipper = MapDIAddress(element, "shipper");

                // 9. Consignee
                order.consignee = MapDIAddress(element, "consignee");

                // 10. Notify
                order.notify_party = MapDIAddress(element, "notify");

                // 11. Item
                order.item_list ??= new List<EbookingWhsOrderItemOutput>();


                foreach (var item in order.item_list)
                {
                    if (item == null)
                        continue;

                    // DI 无 Market
                    item.woi_market = null;
                    item.woi_market_pk = null;
                    item.woi_plant_id = null;

                    // Item Code
                    item.woi_item = FirstNotEmpty(item.woi_item_code, item.woi_item);
                }

                // 12. 过滤完全空白订单
                var hasData =!string.IsNullOrWhiteSpace(order.wso_consign_no)
                    || !string.IsNullOrWhiteSpace(order.wso_customer_code)
                    || !string.IsNullOrWhiteSpace(order.wso_customer_name)
                    || order.item_list.Any()
                    || !string.IsNullOrWhiteSpace(order.shipper.add_name)
                    || !string.IsNullOrWhiteSpace(order.consignee.add_name)
                    || !string.IsNullOrWhiteSpace(order.notify_party.add_name);

                if (!hasData)
                    continue;

                result.orders.Add(order);
            }

            return result;
        }

        #endregion

        #region Private

        /// <summary>
        /// DI Mattel SO Number 重复校验。
        /// 不区分大小写，忽略首尾空格。
        /// 新增时检查全部历史记录；修改时排除当前订单。
        /// </summary>
        private async Task ValidateDiSoNumberAsync(string soNumber, string currentOrderPk = null)
        {
            // Mattel SO Number 为空时，不需要进行重复校验
            if (string.IsNullOrWhiteSpace(soNumber))
            {
                return;
            }

            soNumber = soNumber.Trim();

            var normalizedNumber = soNumber.ToUpperInvariant();

            var query = _repositoryService.EbookingWhsOrderRepository
                .GetAllReadonly()
                .Where(x => x.wso_consign_no != null && x.wso_consign_no.Trim().ToUpper() == normalizedNumber);

            // 修改时排除当前订单
            if (!string.IsNullOrWhiteSpace(currentOrderPk))
            {
                query = query.Where(x => x.pk != currentOrderPk);
            }

            var exists = await query.AnyAsync();

            if (exists)
            {
                throw new AppException($"Mattel SO Number [{soNumber}] already exists.");
            }
        }


        /// <summary>
        /// DI 地址直接映射，不查询系统地址主数据。
        /// </summary>
        private static WhsOrderAddressInput MapDIAddress(JsonElement orderElement, string propertyName)
        {
            if (!orderElement.TryGetProperty(propertyName, out var addressElement))
            {
                return new WhsOrderAddressInput();
            }

            if (addressElement.ValueKind != JsonValueKind.Object)
                return new WhsOrderAddressInput();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var source = JsonSerializer.Deserialize<ThirdPartyBookingAddressDto>(addressElement.GetRawText(), options);

            if (source == null)
                return new WhsOrderAddressInput();

            // 直接保留 OCR 地址内容
            var address1 = GetJsonString(addressElement, "add_address1");
            var address2 = GetJsonString(addressElement, "add_address2");
            var address3 = GetJsonString(addressElement, "add_address3");

            var fullAddress = string.Join(", ", new[] { address1, address2, address3 }.Where(x => !string.IsNullOrWhiteSpace(x)));

            return new WhsOrderAddressInput
            {
                add_name = source.add_name,
                add_address_name = source.add_name,
                add_address_code = source.add_address_code,
                add_address_desc = FirstNotEmpty(source.add_address_desc, fullAddress),
                add_address = FirstNotEmpty(source.add_address_desc, fullAddress),
                add_address1 = address1,
                add_address2 = address2,
                add_address3 = address3,
                add_contact = source.add_contact,
                add_attn = source.add_attn,
                add_tel = source.add_tel,
                add_phone = source.add_tel,
                add_email = source.add_email,
                add_fax = source.add_fax,
                add_tax_no = source.add_tax_no,
                add_ein_number = source.add_ein_number,
                add_vat_number = source.add_vat_number,
                add_usci = source.add_usci,
                source_type = "OCR",
                sequence = 1
            };
        }

        private static string GetJsonString(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var value)) return null;

            return value.ValueKind == JsonValueKind.String
                ? value.GetString()?.Trim()
                : null;
        }

        /// <summary>
        /// DI Factory 地址。
        /// </summary>
        private static WhsOrderAddressInput MapDIFactory(JsonElement orderElement)
        {
            var factoryName = GetDIJsonString(orderElement, "factory_name");

            var factoryAddress = GetDIJsonString(orderElement, "factory_address");

            var result = new WhsOrderAddressInput
            {
                add_name = factoryName,
                add_address_name = factoryName,

                add_address_desc = factoryAddress,
                add_address = factoryAddress,

                source_type = "OCR",
                sequence = 1
            };

            ApplyBookingAddressLines(result, factoryAddress);

            return result;
        }

        /// <summary>
        /// 安全获取 JSON 字符串。
        /// </summary>
        private static string GetDIJsonString(JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(
                propertyName, out var value))
                return null;

            if (value.ValueKind == JsonValueKind.Null ||
                value.ValueKind == JsonValueKind.Undefined)
                return null;

            return value.ValueKind == JsonValueKind.String
                ? value.GetString()?.Trim()
                : value.ToString()?.Trim();
        }
        #endregion


        #endregion

    }
}
