using Abp.Application.Services.Dto;
using Dapper;
using Facade;
using Facade.AutoMapper;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.ThirdPartyClient;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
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
        private readonly IFacadeConfiguration _facadeConfiguration;
        private readonly ThirdPartyOCRApiClient _thirdPartyOCRApiClient;
        private readonly WhsBookingRecognitionResponseHelper _bookingRecognitionResponseHelper;
        private readonly WhsBookingImportNormalizeHelper _bookingImportNormalizeHelper;
        private readonly WhsSoNumberGenerateHelper _whsSoNumberGenerateHelper;

        public WhsOrderApplication(
            IRepositoryService repositoryService,
            ISessionManager sessionManager,
            IAppSqlServerRepository appSqlServerRepository,
            IFacadeConfiguration facadeConfiguration,
            ThirdPartyOCRApiClient thirdPartyOCRApiClient,
            WhsBookingRecognitionResponseHelper bookingRecognitionResponseHelper,
            WhsBookingImportNormalizeHelper bookingImportNormalizeHelper,
            WhsSoNumberGenerateHelper whsSoNumberGenerateHelper)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
            _appSqlServerRepository = appSqlServerRepository;
            _facadeConfiguration = facadeConfiguration;
            _thirdPartyOCRApiClient = thirdPartyOCRApiClient;
            _bookingRecognitionResponseHelper = bookingRecognitionResponseHelper;
            _bookingImportNormalizeHelper = bookingImportNormalizeHelper;
            _whsSoNumberGenerateHelper = whsSoNumberGenerateHelper;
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

                entity = ObjectMapper.Map(input, entity, opt =>
                {
                    opt.ForMember(d => d.Id, opt => opt.Ignore())
                        .ForMember(d => d.pk, opt => opt.Ignore())
                        .ForMember(d => d.wso_org_header_pk, opt => opt.Ignore())
                        .ForMember(d => d.wso_is_cancelled, opt => opt.Ignore())
                        .ForMember(d => d.wso_consign_no, opt => opt.Ignore())
                        .ForMember(d => d.wso_status, opt => opt.Ignore())
                        .ForMember(d => d.wso_shipment_status, opt => opt.Ignore())
                        .ForMember(d => d.create_user, opt => opt.Ignore())
                        .ForMember(d => d.CreatorUserId, opt => opt.Ignore())
                        .ForMember(d => d.CreationTime, opt => opt.Ignore())
                        .ForMember(d => d.LastModifierUserId, opt => opt.Ignore())
                        .ForMember(d => d.LastModificationTime, opt => opt.Ignore());
                });
                entity.wso_consign_no = await _whsSoNumberGenerateHelper.RegenerateIfRequiredAsync(
                    entity.wso_consign_no,
                    input.wso_market,
                    input.shipper.add_address_code,
                    entity.pk);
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
                entity.wso_shipment_status = WhsOrderStatus.Ordered;
                entity.wso_is_cancelled = 0;
                entity.wso_consign_no = await _whsSoNumberGenerateHelper.GenerateTemporaryAsync();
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
        public async Task<WhsBookingFileRecognizeOutput> RecognizeWhsBookingFileAsync(string fileName, byte[] fileBytes, CancellationToken cancellationToken)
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
                uploadFileName = extension == ".pdf"
                    ? $"booking_{Guid.NewGuid():N}.pdf"
                    : $"booking_{Guid.NewGuid():N}.xlsx";
            }

            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".xlsx" =>
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",

                _ => "application/octet-stream"
            };

            using (var timeoutCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                timeoutCancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(180));
                try
                {

                    var responseJson = await _thirdPartyOCRApiClient.OCRAsync(_facadeConfiguration.WarehouseOCRUrl, fileBytes, fileName,
                            contentType: contentType, cancellationTokenSource: timeoutCancellationTokenSource);

                    // if (!response.IsSuccessStatusCode)
                    // {
                    //     throw new AppException(
                    //         "Booking recognition service request failed. " +
                    //         $"HTTP Status: [{(int)response.StatusCode} " +
                    //         $"{response.StatusCode}], " +
                    //         $"Response: [{LimitText(responseJson, 2000)}]"
                    //     );
                    // }

                    if (string.IsNullOrWhiteSpace(responseJson))
                    {
                        throw new AppException("Booking recognition service returned an empty response.");
                    }

                    // WhsBookingFileRecognizeOutput result;
                    // try
                    // {
                    return await _bookingRecognitionResponseHelper.MapBookingRecognitionResponseAsync(
                        responseJson,
                        cancellationToken
                    );
                    // }
                    // catch (JsonException ex)
                    // {
                    //     throw new AppException(
                    //         "Booking recognition service returned invalid JSON. " +
                    //         $"Response: [{LimitText(responseJson, 2000)}]. " +
                    //         $"Error: [{ex.Message}]"
                    //     );
                    // }

                    // if (result == null)
                    // {
                    //     throw new AppException("Booking recognition service response can not be parsed.");
                    // }

                    // result.orders ??= new List<WhsOrderSaveInput>();

                    // return result;
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    throw new AppException($"Booking recognition service timed out after " + $"{180} seconds.");
                }
                catch (HttpRequestException ex)
                {
                    throw new AppException("Unable to connect to Booking recognition service. " + $"Error: [{ex.Message}]");
                }
            }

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
