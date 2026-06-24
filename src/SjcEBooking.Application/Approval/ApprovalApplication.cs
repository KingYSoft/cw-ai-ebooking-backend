// using SjcEBooking.DomainService.Share.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Approval.Dto;
// using Facade.Core.Web;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.Application.Billing;
// using SjcEBooking.Application.Common;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Approval
// {
//     public class ApprovalApplication : SjcEBookingApplicationBase, IApprovalApplication
//     {
//         private readonly IJobApproveRepository _jobApproveRepository;
//         private readonly IJobJobRepository _jobJobRepository;
//         private readonly IJchJobChargeRepository _jchJobChargeRepository;
//         private readonly IShpShipmentRepository _shpShipmentRepository;
//         private readonly ISessionManager _sessionManager;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IBillingApplication _billingApplication;
//         private readonly IExchangeRateRepository _exchangeRateRepository;
//         private readonly ITtlTempLinesRepository _ttlTempLinesRepository;
//         private readonly ITthTransactionHeaderRepository _tthTransactionHeaderRepository;
//         private static readonly string _tableCodeSHP = "SHP";
//         private static readonly string _tableCodeINV = "INV";
//         private static readonly string _tableCodeEXR = "EXR";

//         private const string StatusPending = "PENDING";
//         private const string StatusApprove = "APPROVE";
//         private const string StatusReject = "REJECT";


//         public ApprovalApplication(
//             IJobApproveRepository jobApproveRepository,
//             IJobJobRepository jobJobRepository,
//             IJchJobChargeRepository jchJobChargeRepository,
//             IShpShipmentRepository shpShipmentRepository,
//             ISessionManager sessionManager,
//             IAppSqlServerRepository appSqlServerRepository,
//             IBillingApplication billingApplication,
//             IExchangeRateRepository exchangeRateRepository,
//             ITtlTempLinesRepository ttlTempLinesRepository,
//             ITthTransactionHeaderRepository tthTransactionHeaderRepository)
//         {
//             _jobApproveRepository = jobApproveRepository;
//             _jobJobRepository = jobJobRepository;
//             _jchJobChargeRepository = jchJobChargeRepository;
//             _shpShipmentRepository = shpShipmentRepository;
//             _sessionManager = sessionManager;
//             _appSqlServerRepository = appSqlServerRepository;
//             _billingApplication = billingApplication;
//             _exchangeRateRepository = exchangeRateRepository;
//             _ttlTempLinesRepository = ttlTempLinesRepository;
//             _tthTransactionHeaderRepository = tthTransactionHeaderRepository;
//         }

//         private async Task<Dictionary<string, string>> GetChargeToInvoiceMapAsync(List<string> chargePks, bool filterCancelled = false)
//         {
//             if (chargePks == null || chargePks.Count == 0)
//                 return new Dictionary<string, string>();

//             var tempLines = await _ttlTempLinesRepository.GetAll()
//                 .Where(x => chargePks.Contains(x.job_charge_pk))
//                 .OrderByDescending(x => x.Id)
//                 .ToListAsync();

//             var tthPks = tempLines
//                 .Select(x => x.ttl_tth)
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Distinct()
//                 .ToList();

//             var headers = new List<TTH_TRANSACTION_HEADER>();
//             if (tthPks.Any())
//             {
//                 var query = _tthTransactionHeaderRepository.GetAll()
//                     .Where(x => tthPks.Contains(x.pk));

//                 if (filterCancelled)
//                 {
//                     query = query.Where(x => x.tth_is_cancelled == 0);
//                 }

//                 headers = await query.ToListAsync();
//             }

//             var headerDict = headers.ToDictionary(h => h.pk, h => h.tth_number);

//             var result = new Dictionary<string, string>();
//             foreach (var tl in tempLines.Where(x => !string.IsNullOrWhiteSpace(x.ttl_tth)))
//             {
//                 if (headerDict.TryGetValue(tl.ttl_tth, out var tthNumber))
//                 {
//                     if (!result.ContainsKey(tl.job_charge_pk))
//                     {
//                         result[tl.job_charge_pk] = tthNumber;
//                     }
//                 }
//             }

//             return result;
//         }

//         public async Task<ApprovalVoidInvoiceQueryPageOutput> QueryVoidInvoicePageAsync(ApprovalVoidInvoiceQueryInput input)
//         {
//             var userSession = await _sessionManager.UserSession();
//             if (userSession == null)
//             {
//                 return new ApprovalVoidInvoiceQueryPageOutput
//                 {
//                     TotalCount = 0,
//                     Items = new List<ApprovalVoidInvoiceQueryPageDto>()
//                 };
//             }

//             var userBranchPk = userSession.branch_pk;

//             var query = _jobApproveRepository.GetAll()
//                 .Where(x => x.branch_pk == userBranchPk
//                             && x.parent_table_code == _tableCodeINV
//                             && x.approve_type == 2
//                             && x.is_active == 1);

//             var totalCount = await query.CountAsync();

//             if (totalCount == 0)
//             {
//                 return new ApprovalVoidInvoiceQueryPageOutput
//                 {
//                     TotalCount = 0,
//                     Items = new List<ApprovalVoidInvoiceQueryPageDto>()
//                 };
//             }

//             if (!string.IsNullOrWhiteSpace(input.Sorting) &&
//                 input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
//             {
//                 query = query.OrderByDescending(x => x.Id);
//             }
//             else
//             {
//                 query = query.OrderBy(x => x.Id);
//             }

//             var items = await query
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToListAsync();


//             var chargePks = items
//                 .Select(x => x.parent_pk)
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Distinct()
//                 .ToList();

//             var chargeToInvoiceDict = await GetChargeToInvoiceMapAsync(chargePks);

//             var dtos = ObjectMapper.Map<List<ApprovalVoidInvoiceQueryPageDto>>(items);
//             foreach (var dto in dtos)
//             {
//                 if (!string.IsNullOrWhiteSpace(dto.parent_pk))
//                 {
//                     dto.invoice_number = chargeToInvoiceDict.GetValueOrDefault(dto.parent_pk) ?? string.Empty;
//                 }
//             }

//             return new ApprovalVoidInvoiceQueryPageOutput
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<ApprovalReOpenQueryPageOutput> QueryReOpenPageAsync(ApprovalReOpenQueryInput input)
//         {
//             var userSession = await _sessionManager.UserSession();
//             if (userSession == null)
//             {
//                 return new ApprovalReOpenQueryPageOutput
//                 {
//                     TotalCount = 0,
//                     Items = new List<ApprovalReOpenQueryPageDto>()
//                 };
//             }

//             var userBranchPk = userSession.branch_pk;

//             var query = _jobApproveRepository.GetAll()
//                 .Where(x => x.branch_pk == userBranchPk
//                             && x.parent_table_code == _tableCodeSHP
//                             && x.approve_type == 1
//                             && x.is_active == 1);

//             var totalCount = await query.CountAsync();

//             if (totalCount == 0)
//             {
//                 return new ApprovalReOpenQueryPageOutput
//                 {
//                     TotalCount = 0,
//                     Items = new List<ApprovalReOpenQueryPageDto>()
//                 };
//             }

//             if (!string.IsNullOrWhiteSpace(input.Sorting) &&
//                 input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
//             {
//                 query = query.OrderByDescending(x => x.Id);
//             }
//             else
//             {
//                 query = query.OrderBy(x => x.Id);
//             }

//             var items = await query
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToListAsync();

//             var shipmentPks = items
//                 .Select(x => x.parent_pk)
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Distinct()
//                 .ToList();

//             var shipments = new List<SHP_SHIPMENT>();
//             if (shipmentPks.Count > 0)
//             {
//                 shipments = await _shpShipmentRepository.GetAll()
//                     .Where(s => shipmentPks.Contains(s.pk))
//                     .ToListAsync();
//             }

//             var shipmentDict = shipments.ToDictionary(s => s.pk, s => s);

//             var dtos = ObjectMapper.Map<List<ApprovalReOpenQueryPageDto>>(items);
//             foreach (var dto in dtos)
//             {
//                 if (!string.IsNullOrWhiteSpace(dto.parent_pk) && shipmentDict.TryGetValue(dto.parent_pk, out var shipment))
//                 {
//                     dto.shipment_pk = shipment.pk;
//                     dto.shipment_name = shipment.shp_origin_name;
//                     dto.shipment_no = shipment.shp_consign_no;
//                 }
//                 else
//                 {
//                     dto.shipment_pk = string.Empty;
//                     dto.shipment_name = string.Empty;
//                     dto.shipment_no = string.Empty;
//                 }
//             }

//             return new ApprovalReOpenQueryPageOutput
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<JsonResponse> ApproveVoidInvoiceAsync(ApprovalVoidInvoiceInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             if (input?.Items == null || input.Items.Count == 0)
//             {
//                 return new JsonResponse(false, "No items to approve.");
//             }


//             var validApproves = new List<(ApprovalVoidInvoiceItem item, JOB_APPROVE jobApprove)>();
//             foreach (var item in input.Items)
//             {
//                 if (string.IsNullOrWhiteSpace(item?.pk))
//                     continue;

//                 var (isSuccess, errorMsg, jobApprove) = await ValidateJobApproveForPendingAsync(item.pk, userSession.branch_pk);
//                 if (!isSuccess)
//                 {
//                     return new JsonResponse(false, errorMsg);
//                 }

//                 validApproves.Add((item, jobApprove));
//             }


//             var chargePks = new List<string>();
//             foreach (var (item, jobApprove) in validApproves)
//             {
//                 if (!string.IsNullOrWhiteSpace(jobApprove.parent_pk))
//                 {
//                     chargePks.Add(jobApprove.parent_pk);
//                 }
//             }


//             var chargeToInvoiceDict = await GetChargeToInvoiceMapAsync(chargePks, filterCancelled: true);
//             var invoiceNos = chargeToInvoiceDict.Values.Distinct().ToList();

//             if (invoiceNos.Count == 0)
//             {
//                 return new JsonResponse(false, "Cannot find associated posted invoice(s) for the selected charge(s).");
//             }

//             foreach (var (item, jobApprove) in validApproves)
//             {
//                 jobApprove.approve_user = userSession.full_name;
//                 jobApprove.approve_date = DateTime.Now;
//                 SetJobApproveStatus(jobApprove, true, item.reason);
//                 await _jobApproveRepository.UpdateAsync(jobApprove);
//             }

//             await _billingApplication.VoidPostedInvoiceAsync(invoiceNos);

//             return new JsonResponse(true, "Void Invoice approval requests approved successfully.");
//         }

//         public async Task<JsonResponse> RejectVoidInvoiceAsync(ApprovalVoidInvoiceInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             if (input?.Items == null || input.Items.Count == 0)
//             {
//                 return new JsonResponse(false, "No items to reject.");
//             }

//             var validApproves = new List<(ApprovalVoidInvoiceItem item, JOB_APPROVE jobApprove)>();
//             foreach (var item in input.Items)
//             {
//                 if (string.IsNullOrWhiteSpace(item?.pk))
//                     continue;

//                 var (isSuccess, errorMsg, jobApprove) = await ValidateJobApproveForPendingAsync(item.pk, userSession.branch_pk);
//                 if (!isSuccess)
//                 {
//                     return new JsonResponse(false, errorMsg);
//                 }

//                 validApproves.Add((item, jobApprove));
//             }


//             foreach (var (item, jobApprove) in validApproves)
//             {
//                 jobApprove.approve_user = userSession.full_name;
//                 jobApprove.approve_date = DateTime.Now;
//                 SetJobApproveStatus(jobApprove, false, item.reason);
//                 await _jobApproveRepository.UpdateAsync(jobApprove);
//             }

//             return new JsonResponse(true, "Void Invoice approval requests rejected successfully.");
//         }

//         public async Task<JsonResponse> ApproveReOpenAsync(ApprovalReOpenInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             var (isSuccess, message, jobApprove) = await UpdateJobApprove(input, true, userSession);
//             if (!isSuccess)
//             {
//                 return new JsonResponse(false, message);
//             }

//             if (jobApprove != null && !string.IsNullOrWhiteSpace(jobApprove.parent_pk))
//             {
//                 var shipmentPk = jobApprove.parent_pk;
//                 var jobs = await _jobJobRepository.GetAll()
//                     .Where(x => x.job_parent_id == shipmentPk
//                                 && x.job_parent_table_code == _tableCodeSHP
//                                 && x.job_branch == userSession.branch_pk
//                                 && x.job_is_active == 1)
//                     .ToListAsync();

//                 foreach (var job in jobs)
//                 {
//                     job.job_status = "INV";
//                     await _jobJobRepository.UpdateAsync(job);
//                 }
//             }

//             return new JsonResponse(true, message);
//         }

//         public async Task<JsonResponse> RejectReOpenAsync(ApprovalReOpenInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             var (isSuccess, message, _) = await UpdateJobApprove(input.pk, input.reason, false, userSession);
//             return new JsonResponse(isSuccess, message);
//         }

//         public async Task<JsonResponse> AddExchangeRateAsync(AddExchangeRateInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             if (string.IsNullOrWhiteSpace(input.pk))
//             {
//                 return new JsonResponse(false, "Exchange Rate PK is required.");
//             }

//             var exchangeRate = await _exchangeRateRepository.FirstOrDefaultAsync(x => x.pk == input.pk);
//             if (exchangeRate == null)
//             {
//                 return new JsonResponse(false, $"Exchange Rate with pk [{input.pk}] not found.");
//             }

//             var exists = await _jobApproveRepository.FirstOrDefaultAsync(x =>
//                 x.parent_pk == input.pk
//                 && x.parent_table_code == _tableCodeEXR
//                 && x.approve_type == 3
//                 && x.is_active == 1
//                 && x.approve_status == StatusPending);

//             if (exists != null)
//             {
//                 return new JsonResponse(false, "An Exchange Rate approval request for this record already exists with PENDING status.");
//             }

//             var requestUniqueNo = await GetRequestUniqueNoAsync();

//             var jobApprove = new JOB_APPROVE
//             {
//                 pk = Guid.NewGuid().ToString(),
//                 parent_pk = input.pk,
//                 parent_table_code = _tableCodeEXR,
//                 branch_pk = userSession.branch_pk,
//                 request_unique_no = requestUniqueNo,
//                 request_user = userSession.full_name,
//                 request_date = DateTime.Now,
//                 approve_status = StatusPending,
//                 approve_type = 3,
//                 is_active = 1
//             };

//             await _jobApproveRepository.InsertAsync(jobApprove);

//             return new JsonResponse(true, "Exchange Rate approval request created successfully.");
//         }

//         public async Task<JsonResponse> ApproveExchangeRateAsync(ApprovalExchangeRateInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             var (isSuccess, message, jobApprove) = await UpdateJobApprove(input.pk, input.reason, true, userSession);
//             if (!isSuccess)
//             {
//                 return new JsonResponse(false, message);
//             }

//             if (jobApprove != null && !string.IsNullOrWhiteSpace(jobApprove.parent_pk))
//             {
//                 var exchangeRate = await _exchangeRateRepository.FirstOrDefaultAsync(x => x.pk == jobApprove.parent_pk);
//                 if (exchangeRate != null)
//                 {
//                     exchangeRate.is_active = 1;
//                     await _exchangeRateRepository.UpdateAsync(exchangeRate);
//                 }
//             }

//             return new JsonResponse(true, message);
//         }

//         public async Task<JsonResponse> RejectExchangeRateAsync(ApprovalExchangeRateInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             var (isSuccess, message, _) = await UpdateJobApprove(input.pk, input.reason, false, userSession);
//             return new JsonResponse(isSuccess, message);
//         }

//         public async Task<JsonResponse> AddReOpenAsync(AddReOpenInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             if (string.IsNullOrWhiteSpace(input.pk))
//             {
//                 return new JsonResponse(false, "Shipment PK is required.");
//             }

//             var exists = await _jobApproveRepository.FirstOrDefaultAsync(x =>
//                 x.parent_pk == input.pk
//                 && x.parent_table_code == _tableCodeSHP
//                 && x.approve_type == 1
//                 && x.is_active == 1
//                 && x.approve_status == StatusPending);

//             if (exists != null)
//             {
//                 return new JsonResponse(false, "A Re-Open approval request for this shipment already exists.");
//             }

//             var requestUniqueNo = await GetRequestUniqueNoAsync();

//             var jobApprove = new JOB_APPROVE
//             {
//                 pk = Guid.NewGuid().ToString(),
//                 parent_pk = input.pk,
//                 parent_table_code = _tableCodeSHP,
//                 branch_pk = userSession.branch_pk,
//                 request_unique_no = requestUniqueNo,
//                 request_user = userSession.full_name,
//                 request_date = DateTime.Now,
//                 approve_status = StatusPending,
//                 approve_type = 1,
//                 is_active = 1
//             };

//             await _jobApproveRepository.InsertAsync(jobApprove);

//             return new JsonResponse(true, "Re-Open approval request created successfully.");
//         }

//         public async Task<JsonResponse> AddVoidInvoiceAsync(AddVoidInvoiceInput input)
//         {
//             var userSession = await GetUserSessionAsync();
//             if (userSession == null)
//             {
//                 return new JsonResponse(false, "Invalid session.");
//             }

//             if (input.Items == null || input.Items.Count == 0)
//             {
//                 return new JsonResponse(false, "Charge items are required.");
//             }

//             foreach (var item in input.Items)
//             {
//                 var chargePk = item.pk;
//                 if (string.IsNullOrWhiteSpace(chargePk))
//                     continue;


//                 var charge = await _jchJobChargeRepository.FirstOrDefaultAsync(x =>
//                     x.pk == chargePk && x.jch_branch == userSession.branch_pk);
//                 if (charge == null)
//                 {
//                     return new JsonResponse(false, $"Charge record with pk [{chargePk}] not found or does not belong to your branch.");
//                 }


//                 var exists = await _jobApproveRepository.FirstOrDefaultAsync(x =>
//                     x.parent_pk == chargePk
//                     && x.parent_table_code == _tableCodeINV
//                     && x.approve_type == 2
//                     && x.is_active == 1
//                     && x.approve_status == StatusPending);

//                 if (exists != null)
//                 {
//                     return new JsonResponse(false, $"A Void Invoice approval request for charge [{chargePk}] already exists with PENDING status.");
//                 }

//                 var requestUniqueNo = await GetRequestUniqueNoAsync();

//                 var jobApprove = new JOB_APPROVE
//                 {
//                     pk = Guid.NewGuid().ToString(),
//                     parent_pk = chargePk,
//                     parent_table_code = _tableCodeINV,
//                     branch_pk = userSession.branch_pk,
//                     request_unique_no = requestUniqueNo,
//                     request_user = userSession.full_name,
//                     request_date = DateTime.Now,
//                     approve_status = StatusPending,
//                     approve_type = 2,
//                     is_active = 1
//                 };

//                 await _jobApproveRepository.InsertAsync(jobApprove);
//             }

//             return new JsonResponse(true, "Void Invoice approval requests created successfully.");
//         }

//         private async Task<string> GetRequestUniqueNoAsync()
//         {
//             var sequence = await _appSqlServerRepository.ExecuteScalarAsync<long>("SELECT NEXT VALUE FOR seq_approve");
//             var requestUniqueNo = $"RQ{sequence:D8}";
//             return requestUniqueNo;
//         }

//         private async Task<(bool IsSuccess, string Message, JOB_APPROVE JobApprove)> UpdateJobApprove(string pk, string reason, bool isApproved, UserSessionInfoDto userSession)
//         {
//             if (userSession == null)
//             {
//                 return (false, "Invalid session.", null);
//             }

//             var (isValidJobApprove, jobApprove) = await ValidateAndGetJobApproveAsync(pk, userSession.branch_pk);
//             if (!isValidJobApprove)
//             {
//                 return (false, "Invalid approval record.", null);
//             }

//             jobApprove.approve_user = userSession.full_name;
//             jobApprove.approve_date = DateTime.Now;

//             SetJobApproveStatus(jobApprove, isApproved, reason);

//             await _jobApproveRepository.UpdateAsync(jobApprove);

//             var message = isApproved ? "Approved successfully." : "Rejected successfully.";
//             return (true, message, jobApprove);
//         }

//         private async Task<(bool IsSuccess, string Message, JOB_APPROVE JobApprove)> UpdateJobApprove(ApprovalReOpenInput input, bool isApproved, UserSessionInfoDto userSession)
//         {
//             return await UpdateJobApprove(input.pk, input.reason, isApproved, userSession);
//         }

//         private async Task<UserSessionInfoDto> GetUserSessionAsync()
//         {
//             var userSession = await _sessionManager.UserSession();

//             return userSession;
//         }

//         private void SetJobApproveStatus(JOB_APPROVE jobApprove, bool isApproved, string rejectReason = "")
//         {
//             if (isApproved)
//             {
//                 jobApprove.approve_status = StatusApprove;
//             }
//             else
//             {
//                 jobApprove.approve_status = StatusReject;
//             }

//             jobApprove.approve_remark = rejectReason;
//         }

//         private async Task<(bool isValid, JOB_APPROVE jobApprove)> ValidateAndGetJobApproveAsync(string pk, string branchPk)
//         {

//             if (string.IsNullOrWhiteSpace(pk))
//             {
//                 return (false, null);
//             }

//             var jobApprove = await _jobApproveRepository.FirstOrDefaultAsync(x => x.pk == pk);

//             if (jobApprove == null || jobApprove.is_active != 1 || jobApprove.approve_status != StatusPending)
//             {
//                 return (false, null);
//             }

//             if (jobApprove.branch_pk != branchPk)
//             {
//                 return (false, null);
//             }

//             return (true, jobApprove);
//         }

//         private async Task<(bool IsSuccess, string ErrorMessage, JOB_APPROVE JobApprove)> ValidateJobApproveForPendingAsync(string pk, string branchPk)
//         {
//             if (string.IsNullOrWhiteSpace(pk))
//             {
//                 return (false, "Approval PK is required.", null);
//             }

//             var jobApprove = await _jobApproveRepository.FirstOrDefaultAsync(x => x.pk == pk && x.is_active == 1);
//             if (jobApprove == null)
//             {
//                 return (false, $"Approval record with pk [{pk}] not found.", null);
//             }

//             if (jobApprove.branch_pk != branchPk)
//             {
//                 return (false, $"Approval record with pk [{pk}] does not belong to your branch.", null);
//             }

//             if (jobApprove.approve_status != StatusPending)
//             {
//                 return (false, $"Approval record with pk [{pk}] has already been processed (current status: {jobApprove.approve_status}).", null);
//             }

//             return (true, null, jobApprove);
//         }

//         public async Task<ApprovalExchangeRateQueryPageOutput> QueryExchangeRatePageAsync(ApprovalExchangeRateQueryInput input)
//         {
//             var userSession = await _sessionManager.UserSession();
//             if (userSession == null)
//             {
//                 return new ApprovalExchangeRateQueryPageOutput
//                 {
//                     TotalCount = 0,
//                     Items = new List<ApprovalExchangeRateQueryPageDto>()
//                 };
//             }

//             var userBranchPk = userSession.branch_pk;

//             var query = _jobApproveRepository.GetAll()
//                 .Where(x => x.branch_pk == userBranchPk
//                             && x.parent_table_code == _tableCodeEXR
//                             && x.approve_type == 3
//                             && x.is_active == 1)
//                 .ApplyFilters(input.filters, new HashSet<string>
//                 {
//                     "approve_status", "request_user", "approve_user", "request_unique_no"
//                 });

//             var totalCount = await query.CountAsync();

//             if (totalCount == 0)
//             {
//                 return new ApprovalExchangeRateQueryPageOutput
//                 {
//                     TotalCount = 0,
//                     Items = new List<ApprovalExchangeRateQueryPageDto>()
//                 };
//             }

//             if (!string.IsNullOrWhiteSpace(input.Sorting) &&
//                 input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
//             {
//                 query = query.OrderByDescending(x => x.Id);
//             }
//             else
//             {
//                 query = query.OrderBy(x => x.Id);
//             }

//             var items = await query
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToListAsync();

//             var exchangeRatePks = items
//                 .Select(x => x.parent_pk)
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Distinct()
//                 .ToList();

//             var exchangeRates = new List<EXCHANGE_RATE>();
//             if (exchangeRatePks.Any())
//             {
//                 exchangeRates = await _exchangeRateRepository.GetAll()
//                     .Where(e => exchangeRatePks.Contains(e.pk))
//                     .ToListAsync();
//             }

//             var exchangeRateDict = exchangeRates.ToDictionary(e => e.pk, e => e);

//             var dtos = ObjectMapper.Map<List<ApprovalExchangeRateQueryPageDto>>(items);
//             foreach (var dto in dtos)
//             {
//                 if (!string.IsNullOrWhiteSpace(dto.parent_pk) && exchangeRateDict.TryGetValue(dto.parent_pk, out var exRate))
//                 {
//                     dto.exrate_currency = exRate.exrate_currency;
//                     dto.exrate_buy_rate = exRate.exrate_buy_rate;
//                     dto.exrate_sell_rate = exRate.exrate_sell_rate;
//                 }
//             }

//             return new ApprovalExchangeRateQueryPageOutput
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//     }

// }