using Abp.Application.Services.Dto;
using Dapper;
using Facade;
using Facade.AutoMapper;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Sequence;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
    public class WhsOrderApplication : SjcEBookingApplicationBase, IWhsOrderApplication
    {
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
        private readonly ISequenceService _sequenceService;

        public WhsOrderApplication(
            IRepositoryService repositoryService,
            ISessionManager sessionManager,
            IAppSqlServerRepository appSqlServerRepository,
            ISequenceService sequenceService)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
            _appSqlServerRepository = appSqlServerRepository;
            _sequenceService = sequenceService;
        }

        public static IQueryable<EBOOKING_WHS_ORDER> ApplyWhsOrders(
            IQueryable<EBOOKING_WHS_ORDER> query,
            WhsOrderQueryPageInput input,
            string orgHeaderPk)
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
                return new WhsOrderQueryPageOutput(0, new List<WhsOrderQueryPageDto>());
            }

            var query = _repositoryService.EbookingWhsOrderRepository.GetAllReadonly();
            query = ApplyWhsOrders(query, input, orgHeaderPk);

            var totalCount = await query.CountAsync();
            query = !string.IsNullOrWhiteSpace(input.Sorting) &&
                    input.Sorting.Contains("ASC", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id);

            var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
            var dtos = ObjectMapper.Map<List<WhsOrderQueryPageDto>>(items);
            var pk_list = dtos.Select(a => a.pk).Distinct().ToArray();
            var addrs = new List<AddJobAddressDtoOutput>();

            if (pk_list.Length > 0)
            {
                var mmSql = @"
SELECT t.*
FROM add_job_address t
where 1 = 1
    AND t.add_is_active = 1
    AND t.add_parent_table_code ='EBOOKING_WHS'
    AND t.add_parent_id in @pks;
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
                    ll.shipper = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
                        && a.add_parent_table_code == "EBOOKING_WHS"
                        && a.add_address_type == "SHIPPER");
                }
                if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
                {
                    ll.consignee = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
                        && a.add_parent_table_code == "EBOOKING_WHS"
                        && a.add_address_type == "CONSIGNEE");
                }
                if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
                {
                    ll.notify_party = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
                        && a.add_parent_table_code == "EBOOKING_WHS"
                        && a.add_address_type == "NOTIFY_PARTY");
                }
            }
            return new WhsOrderQueryPageOutput(totalCount, dtos);
        }

        public async Task<WhsOrderDetailOutput> Detail(string pk)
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

            var output = ObjectMapper.Map<WhsOrderDetailOutput>(entity);

            var items = await _repositoryService.EbookingWhsOrderItemRepository.GetAllReadonly()
                .Where(x =>
                    x.woi_parent_id == entity.pk &&
                    x.woi_parent_table == WhsOrderParentTable &&
                    x.woi_org_header_pk == orgHeaderPk)
                .OrderBy(x => x.Id)
                .ToListAsync();
            output.item_list = ObjectMapper.Map<List<EbookingWhsOrderItemDtoOutput>>(items);

            var addrs = new List<AddJobAddressDtoOutput>();
            var market = new WhsMarketDtoOutput();
            var mmSql = @"
SELECT t.*
FROM add_job_address t
where 1 = 1
    AND t.add_is_active = 1
    AND t.add_parent_table_code ='EBOOKING_WHS'
    AND t.add_parent_id = @pk;

SELECT
  TOP 1 t.*
FROM
  WHS_MARKET t
WHERE
  1 = 1
  AND t.is_active = 1
  AND t.pk = @market_pk;
";
            var dp2 = new Dapper.DynamicParameters();
            dp2.Add("pk", entity.pk);
            dp2.Add("market_pk", entity.wso_market_pk);
            using (var multi = await _appSqlServerRepository.QueryMultipleAsync(mmSql, dp2))
            {
                var _list1 = await multi.ReadAsync<AddJobAddressDtoOutput>();
                var _list2 = await multi.ReadFirstOrDefaultAsync<WhsMarketDtoOutput>();

                addrs = _list1.AsList();
                if (_list2 != null)
                {
                    market = _list2;
                }
            }
            if (addrs.Any(a => a.add_address_type == "SHIPPER"))
            {
                output.shipper = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_WHS"
                    && a.add_address_type == "SHIPPER");
            }
            if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
            {
                output.consignee = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_WHS"
                    && a.add_address_type == "CONSIGNEE");
            }
            if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
            {
                output.notify_party = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_WHS"
                    && a.add_address_type == "NOTIFY_PARTY");
            }
            output.wso_plant_id = market.plant_id;

            return output;
        }

        public async Task<WhsOrderSaveOutput> Save(WhsOrderSaveInput input)
        {
            input ??= new WhsOrderSaveInput();
            input.consignee ??= new AddJobAddressCreateUpdateDtoInput();
            input.shipper ??= new AddJobAddressCreateUpdateDtoInput();
            input.notify_party ??= new AddJobAddressCreateUpdateDtoInput();
            input.item_list ??= new List<EbookingWhsOrderItemCreateUpdateDtoInput>();

            var orgHeaderPk = await GetRequiredOrgHeaderPk();

            #region 参数校验
            if (string.IsNullOrWhiteSpace(input.wso_market) || string.IsNullOrWhiteSpace(input.wso_market_pk))
            {
                throw new AppException("Market is cannout null.");
            }
            #endregion

            EBOOKING_WHS_ORDER entity;
            if (input.Id > 0)
            {
                entity = await _repositoryService.EbookingWhsOrderRepository.GetAll()
                    .FirstOrDefaultAsync(x =>
                        x.Id == input.Id &&
                        x.wso_org_header_pk == orgHeaderPk &&
                        x.wso_is_cancelled == 0);

                if (entity == null)
                {
                    throw new AppException(L("RecordNotFound"));
                }

                var needRegenerateSoNumber = IsSoNumberMarketChanged(entity.wso_consign_no, input.wso_market, input.shipper.add_address_code);

                entity = ObjectMapper.Map(input, entity, opt =>
                {
                    opt.ForMember(d => d.Id, opt => opt.Ignore())
                        .ForMember(d => d.pk, opt => opt.Ignore())
                        .ForMember(d => d.wso_org_header_pk, opt => opt.Ignore())
                        .ForMember(d => d.wso_is_cancelled, opt => opt.Ignore())
                        .ForMember(d => d.wso_consign_no, opt => opt.Ignore())
                        .ForMember(d => d.wso_status, opt => opt.Ignore())
                        .ForMember(d => d.create_user, opt => opt.Ignore())
                        .ForMember(d => d.CreatorUserId, opt => opt.Ignore())
                        .ForMember(d => d.CreationTime, opt => opt.Ignore())
                        .ForMember(d => d.LastModifierUserId, opt => opt.Ignore())
                        .ForMember(d => d.LastModificationTime, opt => opt.Ignore());
                });
                if (needRegenerateSoNumber)
                {
                    entity.wso_consign_no = await GenerateWhsSoNumberAsync(input.wso_market, input.shipper.add_address_code, entity.pk);
                }
                await _repositoryService.EbookingWhsOrderRepository.UpdateAsync(entity);
            }
            else
            {
                input.Id = 0;
                entity = ObjectMapper.Map<EBOOKING_WHS_ORDER>(input);
                entity.Id = 0;
                entity.pk = Guid.NewGuid().ToString();
                entity.wso_org_header_pk = orgHeaderPk;
                entity.wso_status = "Draft";
                entity.wso_is_cancelled = 0;
                // entity.wso_consign_no = await _sequenceService.GenerateWarehouseSeqAsync();
                entity.wso_consign_no = await GenerateWhsSoNumberAsync(input.wso_market, input.shipper.add_address_code);
                entity.Id = await _repositoryService.EbookingWhsOrderRepository.InsertAndGetIdAsync(entity);
            }

            await _repositoryService.EbookingWhsOrderItemRepository.DeleteAsync(x =>
                x.woi_parent_id == entity.pk &&
                x.woi_parent_table == WhsOrderParentTable &&
                x.woi_org_header_pk == orgHeaderPk);

            foreach (var item in input.item_list)
            {
                var childEntity = ObjectMapper.Map<EBOOKING_WHS_ORDER_ITEM>(item);
                childEntity.Id = 0;
                childEntity.pk = Guid.NewGuid().ToString();
                childEntity.woi_parent_id = entity.pk;
                childEntity.woi_parent_table = WhsOrderParentTable;
                childEntity.woi_org_header_pk = orgHeaderPk;
                await _repositoryService.EbookingWhsOrderItemRepository.InsertAsync(childEntity);
            }
            #region  JOB ADDRESS 
            {
                await _appSqlServerRepository.ExecuteAsync(@"
DELETE FROM add_job_address
WHERE add_parent_id = @pk
  AND add_parent_table_code = 'EBOOKING_WHS'
  AND add_address_type IN ('SHIPPER', 'CONSIGNEE', 'NOTIFY_PARTY')
", new { pk = entity.pk });

                async Task SaveAddressRecord(string parentId, AddJobAddressCreateUpdateDtoInput addJobInput, string addressType)
                {
                    if (string.IsNullOrWhiteSpace(addJobInput.add_address_code)
                            && string.IsNullOrWhiteSpace(addJobInput.add_address_name)
                            && string.IsNullOrWhiteSpace(addJobInput.add_address1)
                            && string.IsNullOrWhiteSpace(addJobInput.add_address2)
                            && string.IsNullOrWhiteSpace(addJobInput.add_address3))
                    {
                        return;
                    }

                    addJobInput.Id = 0;
                    var addressEntity = ObjectMapper.Map<ADD_JOB_ADDRESS>(addJobInput);
                    addressEntity.add_address_type = addressType;
                    addressEntity.add_is_active = 1;
                    addressEntity.add_parent_id = parentId;
                    addressEntity.add_parent_table_code = "EBOOKING_WHS";
                    addressEntity.add_country_code = NormalizeInput(addJobInput.add_country_code)?.ToUpperInvariant();
                    await _repositoryService.AddJobAddressRepository.InsertAndGetIdAsync(addressEntity);
                }
                // shipper  
                if (!string.IsNullOrWhiteSpace(input.shipper.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.shipper, "SHIPPER");
                }
                // consignee 
                if (!string.IsNullOrWhiteSpace(input.consignee.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.consignee, "CONSIGNEE");
                }
                // notify_party 
                if (!string.IsNullOrWhiteSpace(input.notify_party.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.notify_party, "NOTIFY_PARTY");
                }
            }
            #endregion

            return new WhsOrderSaveOutput
            {
                Id = entity.Id,
                pk = entity.pk,
                wso_consign_no = entity.wso_consign_no
            };
        }
        #region Factory-》shipper mapping

        private static readonly Dictionary<string, string> ShipperVendorCodeMapping = new(StringComparer.OrdinalIgnoreCase)
        {
            { "FIRANIHPH", "FU" },
            { "FANINTSGN", "MHG" },
            { "GFTUNIHPH", "GFT" },
            { "BRAOFJHYN", "JC" },
            { "QPENTEPLY", "QP" },
            { "SKYDRAHPH", "SDV" }
        };

        private static string GetVendorCodeByShipperCode(string shipperCode)
        {
            if (string.IsNullOrWhiteSpace(shipperCode))
            {
                return string.Empty;
            }

            return ShipperVendorCodeMapping.TryGetValue(shipperCode.Trim(), out var vendorCode)
                ? vendorCode
                : string.Empty;
        }

        #endregion

        #region SO Number Generate

        /// <summary>
        /// 目前 SOVCC 固定；后续如果 VCC 要从 Warehouse Code 获取，这里改成 $"SO{warehouseCode}"
        /// </summary>
        private const string WhsSoNumberPrefix = "SOVCC";

        /// <summary>
        /// TRADE/DI 目前默认 T
        /// </summary>
        private const string DefaultTradeDi = "T";

        /// <summary>
        /// 生成 WHS SO Number
        /// 格式：SOVCC-QPT2605TURK-01
        /// </summary>
        private async Task<string> GenerateWhsSoNumberAsync(string market_code, string shipper_code, string excludePk = null)
        {
            var shipperCode = shipper_code;

            var vendorCode = GetVendorCodeByShipperCode(shipperCode);
            if (string.IsNullOrWhiteSpace(vendorCode))
            {
                throw new AppException($"Shipper Code [{shipperCode}] 未配置 Vendor Code 映射，无法生成 SO Number.");
            }

            var market = NormalizeSoNumberSegment(market_code);
            if (string.IsNullOrWhiteSpace(market))
            {
                throw new AppException("Market can not be empty when generate SO Number.");
            }

            var yyMM = DateTime.Now.ToString("yyMM");

            var soNumberBody = $"{vendorCode}{DefaultTradeDi}{yyMM}{market}";

            var sequence = await GetNextWhsSoNumberSequenceAsync(
                WhsSoNumberPrefix,
                soNumberBody,
                excludePk
            );

            return $"{WhsSoNumberPrefix}-{soNumberBody}-{sequence:00}";
        }

        /// <summary>
        /// 获取当前前缀下一个序号
        /// 例如：SOVCC-FUT2607TURK-01、SOVCC-FUT2607TURK-02
        /// </summary>
        private async Task<int> GetNextWhsSoNumberSequenceAsync(string prefix, string soNumberBody, string excludePk = null)
        {
            var searchPrefix = $"{prefix}-{soNumberBody}-";

            var query = _repositoryService.WhsOrderRepository.GetAllReadonly()
                .Where(x => x.wso_consign_no != null
                            && x.wso_consign_no != ""
                            && x.wso_consign_no.StartsWith(searchPrefix));

            if (!string.IsNullOrWhiteSpace(excludePk))
            {
                query = query.Where(x => x.pk != excludePk);
            }

            var existsNumbers = await query
                .Select(x => x.wso_consign_no)
                .ToListAsync();

            var maxSequence = 0;

            foreach (var number in existsNumbers)
            {
                if (string.IsNullOrWhiteSpace(number) || number.Length <= searchPrefix.Length)
                {
                    continue;
                }

                var sequenceText = number.Substring(searchPrefix.Length);

                if (int.TryParse(sequenceText, out var sequence))
                {
                    maxSequence = Math.Max(maxSequence, sequence);
                }
            }

            return maxSequence + 1;
        }

        private static string NormalizeSoNumberSegment(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim().Replace(" ", "").ToUpperInvariant();
        }

        private static bool IsSoNumberMarketChanged(string oldSoNumber, string market_code, string shipper_code)
        {
            var newMarket = NormalizeSoNumberSegment(market_code);

            if (string.IsNullOrWhiteSpace(newMarket))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(oldSoNumber))
            {
                return true;
            }

            var shipperCode = shipper_code;
            var vendorCode = GetVendorCodeByShipperCode(shipperCode);

            if (string.IsNullOrWhiteSpace(vendorCode))
            {
                return true;
            }

            var oldMarket = TryGetMarketFromSoNumber(oldSoNumber, vendorCode);

            if (string.IsNullOrWhiteSpace(oldMarket))
            {
                return true;
            }

            return !string.Equals(oldMarket, newMarket, StringComparison.OrdinalIgnoreCase);
        }

        private static string TryGetMarketFromSoNumber(string soNumber, string vendorCode)
        {
            if (string.IsNullOrWhiteSpace(soNumber) || string.IsNullOrWhiteSpace(vendorCode))
            {
                return string.Empty;
            }

            var parts = soNumber.Split('-', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
            {
                return string.Empty;
            }

            var body = parts[1];

            if (!body.StartsWith(vendorCode, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            var marketStartIndex = vendorCode.Length + DefaultTradeDi.Length + 4;

            if (body.Length <= marketStartIndex)
            {
                return string.Empty;
            }

            var oldMarket = body.Substring(marketStartIndex);

            return NormalizeSoNumberSegment(oldMarket);
        }
        #endregion

        public async Task<WhsOrderSaveOutput> Submit(WhsOrderSubmitInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException(L("RecordNotFound"));
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var ebookingOrder = await _repositoryService.EbookingWhsOrderRepository.GetAll()
                .FirstOrDefaultAsync(x =>
                    x.pk == input.pk &&
                    x.wso_org_header_pk == orgHeaderPk &&
                    x.wso_is_cancelled == 0);

            if (ebookingOrder == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            var whsOrder = await _repositoryService.WhsOrderRepository.GetAll()
                .FirstOrDefaultAsync(x => x.pk == ebookingOrder.pk);

            if (whsOrder == null)
            {
                whsOrder = new WHS_ORDER();
                WhsOrderSubmitMapper.CopyOrder(ebookingOrder, whsOrder);
                whsOrder.Id = await _repositoryService.WhsOrderRepository.InsertAndGetIdAsync(whsOrder);
            }
            else
            {
                WhsOrderSubmitMapper.CopyOrder(ebookingOrder, whsOrder);
                await _repositoryService.WhsOrderRepository.UpdateAsync(whsOrder);
            }

            #region  WHS_ORDER_ITEM
            await _repositoryService.WhsOrderItemRepository.DeleteAsync(x => x.woi_parent_id == ebookingOrder.pk
                && x.woi_parent_table == "WHS");

            var ebookingItems = await _repositoryService.EbookingWhsOrderItemRepository.GetAllReadonly()
                .Where(x =>
                    x.woi_parent_id == ebookingOrder.pk &&
                    x.woi_parent_table == WhsOrderParentTable &&
                    x.woi_org_header_pk == orgHeaderPk)
                .OrderBy(x => x.Id)
                .ToListAsync();

            foreach (var item in ebookingItems)
            {
                await _repositoryService.WhsOrderItemRepository.InsertAsync(
                    WhsOrderSubmitMapper.CopyItem(item, ebookingOrder.pk));
            }
            #endregion
            #region  add_job_address
            await _appSqlServerRepository.ExecuteAsync(@"
DELETE FROM add_job_address
WHERE add_parent_id = @pk
  AND add_parent_table_code = 'WHS'
  AND add_address_type IN ('SHIPPER', 'CONSIGNEE', 'NOTIFY_PARTY')
", new { pk = ebookingOrder.pk });

            var sql = @"
SELECT t.*
FROM add_job_address t
WHERE t.add_is_active = 1
    AND t.add_parent_table_code = @parentTable
    AND t.add_parent_id = @pk
    AND t.add_address_type IN ('SHIPPER', 'CONSIGNEE', 'NOTIFY_PARTY');
";
            var parameters = new Dapper.DynamicParameters();
            parameters.Add("pk", ebookingOrder.pk);
            parameters.Add("parentTable", EbookingWhsAddressTable);

            using (var multi = await _appSqlServerRepository.QueryMultipleAsync(sql, parameters))
            {
                var sourceAddresses = (await multi.ReadAsync<ADD_JOB_ADDRESS>()).AsList();
                foreach (var sourceAddress in sourceAddresses)
                {
                    await _repositoryService.AddJobAddressRepository.InsertAndGetIdAsync(
                        WhsOrderSubmitMapper.CopyAddress(sourceAddress, ebookingOrder.pk));
                }
            }
            #endregion

            ebookingOrder.wso_status = SubmittedStatus;
            await _repositoryService.EbookingWhsOrderRepository.UpdateAsync(ebookingOrder);

            return new WhsOrderSaveOutput
            {
                Id = whsOrder.Id,
                pk = whsOrder.pk,
                wso_consign_no = whsOrder.wso_consign_no
            };
        }

        private async Task<string> GetRequiredOrgHeaderPkForQueryPage()
        {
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
    }
}
