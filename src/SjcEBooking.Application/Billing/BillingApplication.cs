// using Abp.Application.Services.Dto;
// using Abp.BackgroundJobs;
// using Abp.EntityFrameworkCore.Repositories;
// using Abp.Extensions;
// using Facade;
// using Facade.Core.Web;
// using Microsoft.EntityFrameworkCore;
// using Org.BouncyCastle.Crypto;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.Billing.Job;
// using SjcEBooking.Application.Pdf;
// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.User;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Folders;
// using SjcEBooking.DomainService.Sequence;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Linq.Dynamic.Core;
// using System.Reflection;
// using System.Text.Json;
// using System.Threading.Tasks;
// using static Quartz.Logging.OperationName;

// namespace SjcEBooking.Application.Billing;

// public class BillingApplication : SjcEBookingApplicationBase, IBillingApplication
// {
//     private readonly IJobJobRepository _jobJobRepository;
//     private readonly IJchJobChargeRepository _jchJobChargeRepository;
//     private readonly ISessionManager _sessionManager;
//     private readonly IAppSqlServerRepository _appSqlServerRepository;
//     private readonly ITtlTempLinesRepository _tempLinesRepository;
//     private readonly ISysBranchRepository _sysBranchRepository;
//     private readonly IShpShipmentRepository _shpShipmentRepository;
//     private readonly ITthTransactionHeaderRepository _tthTransactionHeaderRepository;
//     private readonly ITtlTransactionLinesRepository _ttlTransactionLinesRepository;
//     private readonly IOrgHeaderRepository _orgHeaderRepository;
//     private readonly IOrgDetailRepository _orgDetailRepository;
//     private readonly IOrgArTermsRepository _orgArTermsRepository;
//     private readonly IPdfApplication _pdfApplication;
//     private readonly ISequenceService _sequenceService;
//     private readonly IAppFolders _appFolders;
//     private readonly IBackgroundJobManager _backgroundJobManager;
//     private readonly IBaiwangInvoiceRepository _baiwangInvoiceRepository;
//     private readonly IBaiwangInvoiceLinesRepository _baiwangInvoiceLinesRepository;

//     public BillingApplication(IJobJobRepository jobJobRepository, IJchJobChargeRepository jchJobChargeRepository,
//         ISessionManager sessionManager, ITtlTempLinesRepository tempLinesRepository,
//         IAppSqlServerRepository appSqlServerRepository,
//         ISysBranchRepository sysBranchRepository,
//         IShpShipmentRepository shpShipmentRepository,
//         ITthTransactionHeaderRepository tthTransactionHeaderRepository,
//         ITtlTransactionLinesRepository ttlTransactionLinesRepository,
//         IOrgHeaderRepository orgHeaderRepository,
//         IOrgDetailRepository orgDetailRepository,
//         IOrgArTermsRepository orgArTermsRepository,
//         IPdfApplication pdfApplication,
//         ISequenceService sequenceService,
//         IAppFolders appFolders,
//         IBackgroundJobManager backgroundJobManager,
//         IBaiwangInvoiceRepository baiwangInvoiceRepository,
//     IBaiwangInvoiceLinesRepository baiwangInvoiceLinesRepository
//     )
//     {
//         _jobJobRepository = jobJobRepository;
//         _jchJobChargeRepository = jchJobChargeRepository;
//         _sessionManager = sessionManager;
//         _appSqlServerRepository = appSqlServerRepository;
//         _tempLinesRepository = tempLinesRepository;
//         _sysBranchRepository = sysBranchRepository;
//         _shpShipmentRepository = shpShipmentRepository;
//         _tthTransactionHeaderRepository = tthTransactionHeaderRepository;
//         _ttlTransactionLinesRepository = ttlTransactionLinesRepository;
//         _orgHeaderRepository = orgHeaderRepository;
//         _orgDetailRepository = orgDetailRepository;
//         _orgArTermsRepository = orgArTermsRepository;
//         _pdfApplication = pdfApplication;
//         _sequenceService = sequenceService;
//         _appFolders = appFolders;
//         _backgroundJobManager = backgroundJobManager;
//         _baiwangInvoiceRepository = baiwangInvoiceRepository;
//         _baiwangInvoiceLinesRepository = baiwangInvoiceLinesRepository;
//     }

//     /// <summary>
//     /// 查询 ship 关联的应收应付账单
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BillingQueryPageOutput> QueryMatchingchargeLine(BillingQueryInput input)
//     {
//         // 1. 校验入参
//         if (string.IsNullOrWhiteSpace(input.shpPk))
//             throw new AppException(L("ShpPkCannotBeEmpty"));

//         if (string.IsNullOrWhiteSpace(input.chargeType))
//             throw new AppException(L("ChargeTypeCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;

//         var jobs = await _jobJobRepository.GetAll()
//             .Where(x => x.job_parent_id == input.shpPk
//                         && x.job_parent_table_code == "SHP"
//                         && x.job_branch == userBranchPk
//                         && x.job_is_active == 1)
//             .ToListAsync();
//         if (jobs == null || !jobs.Any())
//         {
//             // 没有符合条件的数据
//             return new BillingQueryPageOutput
//             {
//                 TotalCount = 0,
//                 Items = new List<BillingQueryPageDto>()
//             };
//         }
//         //var jobPks = await _jobJobRepository.GetAll()
//         //    .Where(x => x.job_parent_id == input.shpPk
//         //                && x.job_parent_table_code == "SHP"
//         //                && x.job_branch == userBranchPk
//         //                && x.job_is_active == 1)
//         //    .Select(x => x.pk)
//         //.ToListAsync();

//         // 拿所有 job 的主键
//         var jobPks = jobs.Select(x => x.pk).ToList();

//         //if (jobPks.Count == 0)
//         //{
//         //    return new BillingQueryPageOutput
//         //    {
//         //        TotalCount = 0,
//         //        Items = new List<BillingQueryPageDto>()
//         //    };
//         //}

//         // 1.2 分页查询 JCH_JOB_CHARGE 表：jch_line_type = chargeType, jch_job in jobPks
//         var query = _jchJobChargeRepository.GetAll()
//             .Where(x => x.jch_line_type == input.chargeType
//                         && x.jch_branch == userBranchPk
//                         && jobPks.Contains(x.jch_job));

//         var totalCount = await query.CountAsync();

//         if (!string.IsNullOrWhiteSpace(input.Sorting) &&
//             input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
//         {
//             query = query.OrderByDescending(x => x.Id);
//         }
//         else
//         {
//             query = query.OrderBy(x => x.Id);
//         }

//         var items = await query
//             .Skip(input.SkipCount)
//             .Take(input.MaxResultCount)
//             .ToListAsync();

//         var branckPks = items.Select(x => x.jch_branch).Distinct().ToList();
//         var branches = new List<SYS_BRANCH>();
//         if (branckPks.Count > 0)
//         {
//             branches = await _sysBranchRepository.GetAll()
//                 .Where(b => branckPks.Contains(b.pk))
//                 .ToListAsync();
//         }

//         // 查询关联的草稿发票号和 consolidated_invoice_ref（job_charge_pk 存的是单个 charge pk）
//         var itemPks = items.Select(x => x.pk).ToList();
//         var draftInvoiceMap = await _tempLinesRepository.GetAll()
//             .Where(x => itemPks.Contains(x.job_charge_pk) && x.ttl_is_cancelled == 0)
//             .Select(x => new { x.job_charge_pk, x.ttl_temp_number, x.ttl_consolidated_invoice_ref, x.ttl_home_invoice_amount })
//             .ToListAsync();
//         var invoiceDict = draftInvoiceMap
//             .GroupBy(x => x.job_charge_pk)
//             .ToDictionary(g => g.Key, g => g.First().ttl_temp_number);
//         var consolidatedRefDict = draftInvoiceMap
//             .Where(x => !string.IsNullOrWhiteSpace(x.ttl_consolidated_invoice_ref))
//             .GroupBy(x => x.job_charge_pk)
//             .ToDictionary(g => g.Key, g => g.First().ttl_consolidated_invoice_ref);
//         var invoiceHomeAmountDict = draftInvoiceMap
//             .Where(x => x.ttl_home_invoice_amount.HasValue)
//             .GroupBy(x => x.job_charge_pk)
//             .ToDictionary(g => g.Key, g => g.First().ttl_home_invoice_amount);


//         var dtos = items.Select(x =>
//         {
//             var dto = ObjectMapper.Map<BillingQueryPageDto>(x);
//             dto.branch_code = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.code;
//             dto.branch_name = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.branch_name;
//             dto.job_status = jobs.FirstOrDefault(a => a.pk == x.jch_job).job_status;
//             invoiceDict.TryGetValue(x.pk, out var invoiceNo);
//             dto.invoice_no = invoiceNo;
//             consolidatedRefDict.TryGetValue(x.pk, out var consolidatedRef);
//             dto.consolidated_invoice_ref = consolidatedRef;
//             invoiceHomeAmountDict.TryGetValue(x.pk, out var invoiceHomeAmount);
//             dto.invoice_home_amount = invoiceHomeAmount;
//             return dto;
//         }).ToList();

//         return new BillingQueryPageOutput
//         {
//             TotalCount = totalCount,
//             Items = dtos
//         };
//     }

//     /// <summary>
//     /// 批量逻辑删除应收应付账单
//     /// </summary>
//     /// <param name="ids"></param>
//     /// <returns></returns>
//     public async Task<JsonResponse> Delete(List<string> ids)
//     {
//         if (ids == null || ids.Count == 0)
//             throw new AppException(L("IdsCannotBeEmpty"));

//         // 查找关联的未作废草稿行
//         var linkedDraftLines = await _tempLinesRepository.GetAll()
//             .Where(x => ids.Contains(x.job_charge_pk)
//                         && x.ttl_is_cancelled == 0)
//             .ToListAsync();

//         if (linkedDraftLines.Count == 0)
//             throw new AppException(L("RecordsNotFound"));

//         // 已过账的发票不允许删除
//         if (linkedDraftLines.Any(x => !string.IsNullOrWhiteSpace(x.ttl_post_date)))
//             throw new AppException(L("CannotDeletePostedCharges"));

//         // 作废关联的草稿行，并解锁 charge
//         foreach (var line in linkedDraftLines)
//         {
//             line.ttl_is_cancelled = 1;
//             await _tempLinesRepository.UpdateAsync(line);

//             // 解锁关联的 charge
//             if (!string.IsNullOrWhiteSpace(line.job_charge_pk))
//             {
//                 var jch = await _jchJobChargeRepository.FirstOrDefaultAsync(x => x.pk == line.job_charge_pk);
//                 if (jch != null)
//                 {
//                     jch.jch_is_locked = 0;
//                     await _jchJobChargeRepository.UpdateAsync(jch);
//                 }
//             }
//         }

//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 生成草稿箱
//     /// 同一个结算单位+币种+line_type 共享同一个发票号，每条 charge 独立生成一条 TTL_TEMP_LINES 明细行
//     /// 如果已有匹配的未过账草稿，新 charge 追加到同一个发票号下
//     /// </summary>
//     /// <returns></returns>
//     public async Task<JsonResponse> GenerateDraft(GenerateDraftInput input)
//     {
//         var pks = input?.pks;
//         if (pks == null || pks.Count == 0)
//             throw new AppException(L("PksCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;

//         // 获取当前用户的home currency
//         var homeCurrency = userSession.home_currency;

//         // 第一步：找到这些账单数据 (当前 Branch)
//         var jchJobCharges = await _jchJobChargeRepository.GetAll()
//             .Where(x => pks.Contains(x.pk)
//                         && x.jch_branch == userBranchPk)
//             .ToListAsync();

//         if (jchJobCharges.Count == 0)
//             throw new AppException(L("RecordsNotFound"));

//         // 检查是否已经有 Invoiced(1) 或 Posted(2) 的记录
//         var lockedRecords = jchJobCharges.Where(x => x.jch_is_locked >= 1).ToList();
//         if (lockedRecords.Count > 0)
//         {
//             var lockedPks = string.Join(", ", lockedRecords.Select(x => x.pk));
//             throw new AppException(L($"RecordsAlreadyLocked: {lockedPks}"));
//         }

//         // 查找这些 charge 关联的 job，用于查找已有草稿
//         var jobPks = jchJobCharges.Select(x => x.jch_job).Distinct().ToList();

//         // 通过 job 找到 shipment，获取 shp_consign_no 用于生成发票号
//         var jobs = await _jobJobRepository.GetAll()
//             .Where(x => jobPks.Contains(x.pk)
//                         && x.job_branch == userBranchPk
//                         && x.job_is_active == 1)
//             .ToListAsync();

//         if (!jobs.Any())
//         {
//             return new JsonResponse();
//         }

//         var shpPks = jobs.Where(x => x.job_parent_table_code == "SHP")
//             .Select(x => x.job_parent_id).Distinct().ToList();
//         var shipment = shpPks.Count > 0
//             ? await _shpShipmentRepository.FirstOrDefaultAsync(x => shpPks.Contains(x.pk))
//             : null;
//         var shipmentNo = shipment?.shp_consign_no;
//         if (string.IsNullOrWhiteSpace(shipmentNo))
//             throw new AppException(L("ShipmentConsignNoNotFound"));

//         // 查找该 shipment 下所有已有发票号（包括已过账和未过账），用于计算下一个后缀 
//         var allExistingInvoiceNos = await _tempLinesRepository.GetAll()
//             .Where(x => jobPks.Contains(x.ttl_job)
//                         && x.ttl_branch == userBranchPk
//                         /*&& x.ttl_is_cancelled == 0*/)
//             .Select(x => x.ttl_temp_number)
//             .Distinct()
//             .ToListAsync();

//         // 查找已有的未过账草稿（ttl_post_date 为空 = 未过账）
//         var existingDrafts = await _tempLinesRepository.GetAll()
//             .Where(x => jobPks.Contains(x.ttl_job)
//                         && x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0
//                         && x.ttl_post_date == null)
//             .ToListAsync();

//         // 收集已有草稿中已包含的 charge pk，避免重复计入
//         var existingChargePks = new HashSet<string>();
//         foreach (var draft in existingDrafts)
//         {
//             if (!string.IsNullOrWhiteSpace(draft.job_charge_pk))
//                 existingChargePks.Add(draft.job_charge_pk.Trim());
//         }

//         // 过滤掉已经在草稿中的 charge
//         var newCharges = jchJobCharges.Where(x => !existingChargePks.Contains(x.pk)).ToList();
//         if (newCharges.Count == 0)
//             return new JsonResponse();

//         // 查询已有 AP consolidated_invoice_ref，用于生成下一个
//         var allExistingConsolidatedInvoiceRefs = await _tempLinesRepository.GetAll()
//             .Where(x => x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0
//                         && x.ttl_consolidated_invoice_ref != null)
//             .Select(x => x.ttl_consolidated_invoice_ref)
//             .Distinct()
//             .ToListAsync();

//         // 第二步：按结算单位+币种+line_type分组，同组共享一个发票号，每条 charge 各自生成一行
//         var grouped = newCharges.GroupBy(jch => new
//         {
//             BillingParty = jch.jch_line_type == "AR" ? jch.jch_sell_account : jch.jch_cost_account,
//             Currency = jch.jch_line_type == "AR" ? jch.jch_sell_currency : jch.jch_cost_currency,
//             LineType = jch.jch_line_type
//         });

//         foreach (var group in grouped)
//         {
//             var items = group.ToList();

//             // 查找是否已有匹配的未过账草稿（同结算单位+同币种+同line_type），复用其发票号
//             var matchingDraft = existingDrafts.FirstOrDefault(d =>
//                 d.ttl_billing_party == group.Key.BillingParty
//                 && d.ttl_ts_currency == group.Key.Currency
//                 && d.ttl_line_type == group.Key.LineType);

//             var isAP = group.Key.LineType == "AP";
//             var isAR = group.Key.LineType == "AR";
//             string tempNumber = null;
//             string consolidatedInvoiceRef = null;

//             if (isAP)
//             {
//                 // AP: 生成 consolidated_invoice_ref (AP前缀)，不生成发票号
//                 consolidatedInvoiceRef = await _sequenceService.GenerateAPSeqAsync(); //GenerateNextConsolidatedInvoiceRef(allExistingConsolidatedInvoiceRefs, "P");
//             }
//             else if (isAR)
//             {
//                 // AR: 生成 consolidated_invoice_ref (AR前缀)，同时生成发票号
//                 consolidatedInvoiceRef = await _sequenceService.GenerateARSeqAsync(); // GenerateNextConsolidatedInvoiceRef(allExistingConsolidatedInvoiceRefs, "R");
//                 if (matchingDraft != null)
//                 {
//                     tempNumber = matchingDraft.ttl_temp_number;
//                 }
//                 else
//                 {
//                     var maxIndex = -1;
//                     var prefix = shipmentNo + "/";
//                     foreach (var existingNo in allExistingInvoiceNos)
//                     {
//                         if (existingNo != null && existingNo.StartsWith(prefix))
//                         {
//                             var suffixPart = existingNo.Substring(prefix.Length);
//                             var idx = ParseInvoiceSuffix(suffixPart);
//                             if (idx > maxIndex) maxIndex = idx;
//                         }
//                     }

//                     var nextIndex = maxIndex + 1;
//                     var suffix = GenerateInvoiceSuffix(nextIndex);
//                     tempNumber = $"{shipmentNo}/{suffix}";
//                     allExistingInvoiceNos.Add(tempNumber);
//                 }
//             }
//             else if (matchingDraft != null)
//             {
//                 // 复用已有发票号
//                 tempNumber = matchingDraft.ttl_temp_number;
//             }
//             else
//             {
//                 // 生成新发票号：ShipmentNo/A, ShipmentNo/B, ...
//                 // 从已有发票号中解析最大后缀索引，避免重复
//                 var maxIndex = -1;
//                 var prefix = shipmentNo + "/";
//                 foreach (var existingNo in allExistingInvoiceNos)
//                 {
//                     if (existingNo != null && existingNo.StartsWith(prefix))
//                     {
//                         var suffixPart = existingNo.Substring(prefix.Length);
//                         var idx = ParseInvoiceSuffix(suffixPart);
//                         if (idx > maxIndex) maxIndex = idx;
//                     }
//                 }

//                 var nextIndex = maxIndex + 1;
//                 var suffix = GenerateInvoiceSuffix(nextIndex);
//                 tempNumber = $"{shipmentNo}/{suffix}";
//                 allExistingInvoiceNos.Add(tempNumber);
//             }

//             // 每条 charge 独立生成一条 TTL_TEMP_LINES，按 sort_num 排序
//             foreach (var jch in items.OrderBy(x => x.jch_sort_num))
//             {
//                 var tempLine = new TTL_TEMP_LINES
//                 {
//                     pk = Guid.NewGuid().ToString(),
//                     job_charge_pk = jch.pk,
//                     ttl_billing_party = group.Key.BillingParty,
//                     ttl_is_cancelled = 0,
//                     ttl_line_type = group.Key.LineType,
//                     ttl_sequence = jch.jch_sort_num,
//                     ttl_desc = jch.jch_charge_desc,
//                     ttl_temp_number = tempNumber,
//                     ttl_charge_code = jch.jch_charge_code,
//                     ttl_unit_qty = jch.jch_product_quantity,
//                     ttl_ts_currency = group.Key.Currency,
//                     ttl_post_period = null,
//                     ttl_post_date = null,
//                     ttl_reverse_period = null,
//                     ttl_reverse_date = null,
//                     ttl_is_final_charge = 0,
//                     ttl_rev_recognition_type = null,
//                     ttl_tth = null,
//                     ttl_job = jch.jch_job,
//                     ttl_company = jch.jch_company,
//                     ttl_department = jch.jch_department,
//                     ttl_branch = jch.jch_branch,
//                     ttl_gstvat_extra = null,
//                     ttl_ts_unit_price = null,
//                     ttl_unit = jch.jch_unit,
//                     ttl_consolidated_invoice_ref = consolidatedInvoiceRef,
//                 };

//                 if (isAR)
//                 {
//                     tempLine.ttl_ts_amount = jch.jch_ts_sell_amt;
//                     tempLine.ttl_home_amount = jch.jch_home_sell_amt;
//                     tempLine.ttl_home_currency = homeCurrency;
//                     tempLine.ttl_exchange_rate = jch.jch_ts_sell_ex_rate;
//                     tempLine.ttl_gstvat = jch.jch_ts_sell_gst_amt;
//                     // 税率
//                     tempLine.ttl_gstvat_basis = jch.jch_at_sell_gst_rate_value;
//                     tempLine.ttl_gstvat_tax_id = jch.jch_at_sell_gst_rate;

//                     tempLine.ttl_withholding_tax = jch.jch_aw_sell_wht_rate;
//                     tempLine.ttl_unit_price = jch.jch_sell_rated;
//                     tempLine.ttl_govt_charge_code = jch.jch_sell_govt_charge_code;
//                     tempLine.ttl_tax_date = jch.jch_sell_tax_date;
//                     tempLine.ttl_gb_tax_branch = jch.jch_gb_sell_tax_branch;
//                     tempLine.ttl_invoice_exchange = jch.jch_sell_invoice_exchange;
//                     tempLine.ttl_home_invoice_amount = jch.jch_sell_home_invoice_amount;
//                     tempLine.ttl_invoice_currency = jch.jch_sell_invoice_currency;
//                 }
//                 else
//                 {
//                     // AP: JCH 存正数，写入 temp 时取负
//                     tempLine.ttl_ts_amount = -(jch.jch_ts_cost_amt ?? 0);
//                     tempLine.ttl_home_amount = -(jch.jch_home_cost_amt ?? 0);
//                     tempLine.ttl_home_currency = homeCurrency;
//                     tempLine.ttl_exchange_rate = jch.jch_ts_cost_ex_rate;
//                     // 税金 （负）
//                     tempLine.ttl_gstvat = -(jch.jch_ts_cost_gst_amt ?? 0);
//                     // 税率 (正)
//                     tempLine.ttl_gstvat_basis = jch.jch_at_cost_gst_rate_value;
//                     tempLine.ttl_gstvat_tax_id = jch.jch_at_cost_gst_rate;

//                     tempLine.ttl_withholding_tax = jch.jch_aw_cost_wht_rate;
//                     tempLine.ttl_unit_price = -(jch.jch_cost_rated ?? 0);
//                     tempLine.ttl_govt_charge_code = jch.jch_cost_govt_charge_code;
//                     tempLine.ttl_tax_date = jch.jch_cost_tax_date;
//                     tempLine.ttl_gb_tax_branch = jch.jch_gb_cost_tax_branch;

//                     tempLine.ttl_invoice_exchange = jch.jch_cost_invoice_exchange;
//                     tempLine.ttl_home_invoice_amount = -(jch.jch_cost_home_invoice_amount ?? 0);
//                     tempLine.ttl_invoice_currency = jch.jch_cost_invoice_currency;
//                 }

//                 await _tempLinesRepository.InsertAsync(tempLine);

//                 // 标记 charge 为 Invoiced(1)
//                 jch.jch_is_locked = 1;
//                 await _jchJobChargeRepository.UpdateAsync(jch);
//             }
//         }

//         //生成草稿之后，Job_Job.job_status = "INV";
//         if (jobs.Any())
//         {
//             foreach (var item in jobs)
//             {
//                 item.job_status = "INV";
//                 await _jobJobRepository.UpdateAsync(item);
//             }
//         }

//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 过账：将草稿箱（TTL_TEMP_LINES）中选中的明细生成正式交易记录（TTH_TRANSACTION_HEADER + TTL_TRANSACTION_LINES）
//     /// </summary>
//     /// <param name="pks">TTL_TEMP_LINES pk 列表</param>
//     public async Task postCharge(List<string> pks)
//     {
//         if (pks == null || pks.Count == 0)
//             throw new AppException(L("PksCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;

//         //测试用的
//         //var userBranchPk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";

//         //根据入参pk查询对应的ttl_temp_number
//         var ttlTempNumbers = await _tempLinesRepository.GetAll()
//             .Where(x => pks.Contains(x.pk)
//                         && x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0)
//             .Select(x => x.ttl_temp_number)
//             .Distinct()
//             .ToListAsync();

//         if (ttlTempNumbers == null || !ttlTempNumbers.Any())
//             throw new AppException(L("Failed to retrieve ttl_temp_numbers"));

//         // 1. 根据ttl_temp_number查询选中的草稿明细
//         //var drafts = await _tempLinesRepository.GetAll()
//         //    .Where(x => pks.Contains(x.pk)
//         //                && x.ttl_branch == userBranchPk
//         //                && x.ttl_is_cancelled == 0).ToListAsync();

//         var drafts = await _tempLinesRepository.GetAll()
//             .Where(x => ttlTempNumbers.Contains(x.ttl_temp_number)
//                         && x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0).ToListAsync();

//         if (drafts.Count == 0)
//             throw new AppException(L("RecordsNotFound"));

//         // 检查是否已经过账（ttl_post_date 有值说明已过账）
//         var alreadyPosted = drafts.Where(x => !string.IsNullOrWhiteSpace(x.ttl_post_date)).ToList();
//         if (alreadyPosted.Count > 0)
//         {
//             var postedPks = string.Join(", ", alreadyPosted.Select(x => x.pk));
//             throw new AppException(L($"RecordsAlreadyPosted: {postedPks}"));
//         }

//         // 检查 job_charge_pk 是否已经被 post 过
//         var chargePks = drafts.Where(x => !string.IsNullOrWhiteSpace(x.job_charge_pk))
//             .Select(x => x.job_charge_pk)
//             .Distinct()
//             .ToList();

//         if (chargePks.Count > 0)
//         {
//             var postedCharges = await _tempLinesRepository.GetAll()
//                 .Where(x => chargePks.Contains(x.job_charge_pk)
//                             && x.ttl_is_cancelled == 0
//                             && !string.IsNullOrWhiteSpace(x.ttl_post_date))
//                 .Select(x => x.job_charge_pk)
//                 .Distinct()
//                 .ToListAsync();

//             if (postedCharges.Count > 0)
//             {
//                 var postedChargePks = string.Join(", ", postedCharges);
//                 throw new AppException(L($"ChargeAlreadyPosted: {postedChargePks}"));
//             }
//         }

//         // 2. 按发票号分组，同一发票号共享一个 TTH_TRANSACTION_HEADER，每条草稿行生成一条 TTL_TRANSACTION_LINES
//         var now = DateTime.Now.ToString("yyyy-MM-dd");

//         var groupedByInvoice = drafts.GroupBy(x => x.ttl_temp_number);

//         foreach (var invoiceGroup in groupedByInvoice)
//         {
//             var invoiceLines = invoiceGroup.ToList();
//             var first = invoiceLines.First();

//             // 查询关联的 Job 获取 job_job_num
//             var job = await _jobJobRepository.FirstOrDefaultAsync(x => x.pk == first.ttl_job);

//             // AP: tth_invoice_date 从 tmp 表 ttl_tax_date 取（EditDraftInvoice 时存入）；AR: 用当前日期
//             string invoiceDate = now;
//             if (first.ttl_line_type == "AP" && !string.IsNullOrWhiteSpace(first.ttl_tax_date))
//             {
//                 invoiceDate = first.ttl_tax_date;
//             }
//             else if (first.ttl_line_type == "AR" && job != null)
//             {
//                 var shipment = _shpShipmentRepository.GetAllReadonly()
//                          .Where(x => x.pk == job.job_parent_id)
//                          .FirstOrDefault();
//                 invoiceDate = job.job_direction == "EXP"
//                      ? shipment.shp_etd
//                      : shipment.shp_eta;
//             }

//             var ledger = first.ttl_line_type == "AR" ? "AR" : "AP";
//             var dueDate = await CalculateDueDateAsync(ledger, first.ttl_billing_party, invoiceDate, userSession.company_pk);

//             // 同一发票号生成一个 TTH_TRANSACTION_HEADER，金额为该发票下所有明细行的汇总
//             var tthPk = Guid.NewGuid().ToString();

//             var header = new TTH_TRANSACTION_HEADER
//             {
//                 pk = tthPk,
//                 tth_number = first.ttl_temp_number,
//                 tth_due_date = dueDate,
//                 tth_consolidated_invoice_ref = first.ttl_consolidated_invoice_ref,
//                 tth_job_number = job?.job_job_num,
//                 tth_ledger = ledger,
//                 tth_type = "INV",
//                 tth_invoice_date = invoiceDate,
//                 tth_invoice_amount = first.ttl_line_type == "AP"
//                     ? -invoiceLines.Sum(x => x.ttl_ts_amount ?? 0)
//                     : invoiceLines.Sum(x => x.ttl_ts_amount ?? 0),
//                 tth_gst_amount = invoiceLines.Sum(x => x.ttl_gstvat ?? 0),
//                 tth_withholding_tax = invoiceLines.Sum(x => x.ttl_withholding_tax ?? 0),
//                 tth_ts_total = first.ttl_line_type == "AP"
//                     ? -invoiceLines.Sum(x => x.ttl_ts_amount ?? 0)
//                     : invoiceLines.Sum(x => x.ttl_ts_amount ?? 0),
//                 tth_home_total = first.ttl_line_type == "AP"
//                     ? -invoiceLines.Sum(x => x.ttl_home_amount ?? 0)
//                     : invoiceLines.Sum(x => x.ttl_home_amount ?? 0),
//                 tth_ts_currency = first.ttl_ts_currency,
//                 tth_exchange_rate = first.ttl_exchange_rate,
//                 tth_post_date = now,
//                 tth_ts_outstanding_amount = invoiceLines.Sum(x => x.ttl_ts_amount ?? 0),
//                 tth_outstanding_amount = invoiceLines.Sum(x => x.ttl_home_amount ?? 0),
//                 tth_billing_party = first.ttl_billing_party,
//                 tth_job = first.ttl_job,
//                 tth_branch = first.ttl_branch,
//                 tth_company = first.ttl_company,
//                 tth_department = first.ttl_department,
//                 tth_is_cancelled = 0,
//                 tth_home_invoice_amount = first.ttl_line_type == "AP"
//                     ? -invoiceLines.Sum(x => x.ttl_home_invoice_amount ?? 0)
//                     : invoiceLines.Sum(x => x.ttl_home_invoice_amount ?? 0),
//                 tth_invoice_currency = first.ttl_invoice_currency,
//                 tth_invoice_exchange = first.ttl_invoice_exchange
//             };
//             await _tthTransactionHeaderRepository.InsertAsync(header);

//             // 3. 每条草稿行生成一条 TTL_TRANSACTION_LINES
//             var linePks = new List<string>();
//             foreach (var draft in invoiceLines)
//             {
//                 var linePk = Guid.NewGuid().ToString();
//                 linePks.Add(linePk);
//                 var line = new TTL_TRANSACTION_LINES
//                 {
//                     pk = linePk,
//                     ttl_is_cancelled = draft.ttl_is_cancelled,
//                     ttl_line_type = draft.ttl_line_type,
//                     ttl_sequence = draft.ttl_sequence,
//                     ttl_desc = draft.ttl_desc,
//                     ttl_gstvat = draft.ttl_gstvat,
//                     ttl_gstvat_basis = draft.ttl_gstvat_basis,
//                     ttl_withholding_tax = draft.ttl_withholding_tax,
//                     ttl_unit_qty = draft.ttl_unit_qty,
//                     ttl_unit_price = draft.ttl_unit_price,
//                     ttl_ts_unit_price = draft.ttl_ts_unit_price,
//                     ttl_ts_amount = draft.ttl_ts_amount,
//                     ttl_ts_currency = draft.ttl_ts_currency,
//                     ttl_home_amount = draft.ttl_home_amount,
//                     ttl_home_currency = draft.ttl_home_currency,
//                     ttl_exchange_rate = draft.ttl_exchange_rate,
//                     ttl_post_period = draft.ttl_post_period,
//                     ttl_post_date = now,
//                     ttl_reverse_period = draft.ttl_reverse_period,
//                     ttl_reverse_date = draft.ttl_reverse_date,
//                     ttl_is_final_charge = draft.ttl_is_final_charge,
//                     ttl_rev_recognition_type = draft.ttl_rev_recognition_type,
//                     ttl_tth = tthPk,
//                     ttl_job = draft.ttl_job,
//                     ttl_charge_code = draft.ttl_charge_code,
//                     ttl_company = draft.ttl_company,
//                     ttl_department = draft.ttl_department,
//                     ttl_branch = draft.ttl_branch,
//                     ttl_billing_party = draft.ttl_billing_party,
//                     ttl_govt_charge_code = draft.ttl_govt_charge_code,
//                     ttl_gstvat_extra = draft.ttl_gstvat_extra,
//                     ttl_tax_date = draft.ttl_tax_date,
//                     ttl_gb_tax_branch = draft.ttl_gb_tax_branch,
//                     ttl_invoice_exchange = draft.ttl_invoice_exchange,
//                     ttl_home_invoice_amount = draft.ttl_home_invoice_amount,
//                     ttl_invoice_currency = draft.ttl_invoice_currency,
//                     ttl_gstvat_tax_id = draft.ttl_gstvat_tax_id,
//                 };

//                 await _ttlTransactionLinesRepository.InsertAsync(line);

//                 // 4. 标记草稿已过账
//                 draft.ttl_post_date = now;
//                 draft.ttl_tth = tthPk;
//                 await _tempLinesRepository.UpdateAsync(draft);

//                 // 5. 更新原始 jobCharge 的过账状态并锁定
//                 if (!string.IsNullOrWhiteSpace(draft.job_charge_pk))
//                 {
//                     var jch = await _jchJobChargeRepository.FirstOrDefaultAsync(x => x.pk == draft.job_charge_pk);
//                     if (jch != null)
//                     {
//                         if (jch.jch_line_type == "AR")
//                             jch.jch_ar_line_posting_status = "posted";
//                         else
//                             jch.jch_ap_line_posting_status = "posted";

//                         jch.jch_is_locked = 2;
//                         await _jchJobChargeRepository.UpdateAsync(jch);
//                     }
//                 }
//             }

//             // 生成发票文件到 sun 目录
//             await GenerateInvoiceFileAsync(tthPk, first.ttl_temp_number, linePks);
//         }
//     }

//     /// <summary>
//     /// 生成发票信息文件到 sun 目录，文件名为发票号.txt，内容为 JSON
//     /// </summary>
//     private async Task GenerateInvoiceFileAsync(string headPk, string invoiceNumber, List<string> linePks)
//     {
//         var dirPath = _appFolders.SunDir;
//         if (!Directory.Exists(dirPath))
//         {
//             Directory.CreateDirectory(dirPath);
//         }

//         var content = new
//         {
//             head_pk = headPk,
//             invoice_number = invoiceNumber,
//             lines = linePks
//         };

//         var json = JsonSerializer.Serialize(content, new JsonSerializerOptions
//         {
//             WriteIndented = true
//         });

//         var safeFileName = invoiceNumber.Replace("/", "_");
//         var filePath = Path.Combine(dirPath, $"{safeFileName}.txt");
//         await File.WriteAllTextAsync(filePath, json);
//     }

//     /// <summary>
//     /// 分页查询草稿箱数据
//     /// </summary>
//     public async Task<PagedResultDto<TtlTempLinesDraftOutput>> QueryDraftPage(DraftQueryInput input)
//     {
//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;
//         //var userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         var queryJobJobs = _jobJobRepository.GetAll()
//             .Where(x => x.job_parent_table_code == "SHP"
//                         && x.job_branch == userBranchPk
//                         && x.job_is_active == 1);
//         if (!string.IsNullOrWhiteSpace(input.shpPk))
//         {
//             queryJobJobs = queryJobJobs.Where(x => x.job_parent_id == input.shpPk);
//         }

//         var jobPks = await queryJobJobs
//             .Select(x => x.pk)
//             .ToListAsync();

//         if (jobPks.Count == 0)
//         {
//             return new PagedResultDto<TtlTempLinesDraftOutput>
//             {
//                 TotalCount = 0,
//                 Items = new List<TtlTempLinesDraftOutput>()
//             };
//         }

//         // 2. 通过 ttl_job + ttl_branch 查找草稿箱数据（修复逗号分隔 pk 无法匹配的 BUG）
//         var query = _tempLinesRepository.GetAll()
//             .Where(x => jobPks.Contains(x.ttl_job)
//                         && x.ttl_branch == userBranchPk
//             //&& x.ttl_is_cancelled == 0
//             );

//         if (!string.IsNullOrWhiteSpace(input.chargeType))
//         {
//             query = query.Where(x => x.ttl_line_type == input.chargeType);
//         }

//         if (!string.IsNullOrWhiteSpace(input.Sorting) &&
//             input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
//         {
//             query = query.OrderByDescending(x => x.Id);
//         }
//         else
//         {
//             query = query.OrderBy(x => x.Id);
//         }

//         // 查全量，在内存中按 ttl_temp_number 分组汇总后再分页
//         var items = await query.ToListAsync();

//         var branckPks = items.Select(x => x.ttl_branch).Distinct().ToList();
//         var branches = new List<SYS_BRANCH>();
//         if (branckPks.Count > 0)
//         {
//             branches = await _sysBranchRepository.GetAll()
//                 .Where(b => branckPks.Contains(b.pk))
//                 .ToListAsync();
//         }

//         // 获取所有关联的 job 和 shipment，用于设置 tth_invoice_date
//         var ttlJobPks = items.Select(x => x.ttl_job).Distinct().ToList();
//         var jobs = await _jobJobRepository.GetAll()
//             .Where(x => ttlJobPks.Contains(x.pk))
//             .ToListAsync();

//         // 获取所有 shipment pk
//         var shpPks = jobs.Where(x => x.job_parent_table_code == "SHP")
//             .Select(x => x.job_parent_id).Distinct().ToList();

//         var shipments = new List<SHP_SHIPMENT>();
//         if (shpPks.Count > 0)
//         {
//             shipments = await _shpShipmentRepository.GetAll()
//                 .Where(x => shpPks.Contains(x.pk))
//                 .ToListAsync();
//         }

//         // 构建 job_pk -> job 的映射
//         var jobDict = jobs.ToDictionary(x => x.pk, x => x);
//         // 构建 shp_pk -> shipment 的映射
//         var shipmentDict = shipments.ToDictionary(x => x.pk, x => x);

//         var tthPks = items
//             .Where(x => !string.IsNullOrWhiteSpace(x.ttl_tth))
//             .Select(x => x.ttl_tth)
//             .Distinct()
//             .ToList();

//         var tths = new List<TTH_TRANSACTION_HEADER>();
//         if (tthPks.Count > 0)
//         {
//             tths = await _tthTransactionHeaderRepository.GetAll()
//                 .Where(t => tthPks.Contains(t.pk))
//                 .ToListAsync();
//         }

//         var tthDict = tths.ToDictionary(x => x.pk, x => x);
//         // 先查哪些 invoice 已经 create VAT invoice draft
//         var vatDraftTthPks = new HashSet<string>();

//         if (tthPks.Count > 0)
//         {
//             var draftTthPks = await _baiwangInvoiceRepository.GetAll()
//                  .Where(x => tthPks.Contains(x.tth_pk)
//                              && x.is_cancelled == 0)
//                  .Select(x => x.tth_pk)
//                  .Distinct()
//                  .ToListAsync();

//             vatDraftTthPks = new HashSet<string>(draftTthPks);
//         }

//         #region 查询tth_fully_paid_date
//         var allTths = new List<TTH_TRANSACTION_HEADER>();

//         var tthJobNumbers = tths.Select(a => a.tth_job_number).ToList();
//         allTths = await _tthTransactionHeaderRepository.GetAll()
//                 .Where(t => tthJobNumbers.Contains(t.tth_job_number))
//                 .ToListAsync();
//         #endregion

//         // 按发票号分组汇总：AR 用 ttl_temp_number，AP 用 ttl_consolidated_invoice_ref
//         // 加上 ttl_line_type 作为联合 key，防止 AP/AR 混查时 null key 碰撞
//         var grouped = items
//             .GroupBy(x => new
//             {
//                 LineType = x.ttl_line_type,
//                 GroupKey = x.ttl_line_type == "AP"
//                     ? x.ttl_consolidated_invoice_ref
//                     : x.ttl_temp_number
//             })
//             .Select(g =>
//             {
//                 var first = g.First();
//                 var dto = ObjectMapper.Map<TtlTempLinesDraftOutput>(first);
//                 dto.Draft = string.IsNullOrWhiteSpace(first.ttl_post_date) ? "Y" : "N";
//                 dto.branch_code = branches.FirstOrDefault(a => a.pk == first.ttl_branch)?.code;
//                 dto.branch_name = branches.FirstOrDefault(a => a.pk == first.ttl_branch)?.branch_name;
//                 dto.ttl_ts_amount = g.Sum(x => x.ttl_ts_amount ?? 0);
//                 dto.ttl_home_amount = g.Sum(x => x.ttl_home_amount ?? 0);
//                 dto.ttl_gstvat = g.Sum(x => x.ttl_gstvat ?? 0);
//                 dto.ttl_gstvat_basis = g.Sum(x => x.ttl_gstvat_basis ?? 0);
//                 dto.ttl_withholding_tax = g.Sum(x => x.ttl_withholding_tax ?? 0);
//                 dto.invoice_amt = g.Sum(x => x.ttl_home_amount ?? 0);
//                 // 通过 ttl_tth -> tth.pk 获取 fully paid date
//                 if (!string.IsNullOrWhiteSpace(first.ttl_tth) && tthDict.TryGetValue(first.ttl_tth, out var tth))
//                 {
//                     dto.tth_fully_paid_date = tth.tth_fully_paid_date;
//                 }

//                 // 查询 fully paid date
//                 if (allTths.Count > 0)
//                 {
//                     // 当前发票号
//                     var invoiceNo = first.ttl_line_type == "AP"
//                         ? first.ttl_consolidated_invoice_ref
//                         : first.ttl_temp_number;

//                     // AR -> REC
//                     // AP -> PAY
//                     var targetType = first.ttl_line_type == "AP"
//                         ? "PAY"
//                         : "REC";

//                     var currentTth = allTths
//                         .FirstOrDefault(x =>
//                             x.tth_number == invoiceNo
//                             && x.tth_type == targetType);

//                     dto.tth_fully_paid_date = currentTth?.tth_fully_paid_date;
//                 }
//                 else
//                 {
//                     dto.tth_fully_paid_date = null;
//                 }

//                 // 是否已经 create VAT invoice draft
//                 dto.HasVatInvoiceDraft =
//                     !string.IsNullOrWhiteSpace(first.ttl_tth)
//                     && vatDraftTthPks.Contains(first.ttl_tth)
//                         ? 1
//                         : 0;

//                 // tth_invoice_date：AP 从 tmp 表 ttl_tax_date 取（EditDraftInvoice 时存入），AR 从 shipment 动态算
//                 if (first.ttl_line_type == "AP" && !string.IsNullOrWhiteSpace(first.ttl_tax_date))
//                 {
//                     dto.tth_invoice_date = first.ttl_tax_date;
//                 }
//                 else if (jobDict.TryGetValue(first.ttl_job, out var job) &&
//                          !string.IsNullOrWhiteSpace(job.job_parent_id) &&
//                          shipmentDict.TryGetValue(job.job_parent_id, out var shipment))
//                 {
//                     dto.tth_invoice_date = job.job_direction == "EXP"
//                         ? shipment.shp_etd
//                         : shipment.shp_eta;
//                 }

//                 return dto;
//             }).ToList();

//         var totalCount = grouped.Count;
//         var pagedItems = grouped
//             .Skip(input.SkipCount)
//             .Take(input.MaxResultCount)
//             .ToList();

//         return new PagedResultDto<TtlTempLinesDraftOutput>
//         {
//             TotalCount = totalCount,
//             Items = pagedItems
//         };
//     }

//     /// <summary>
//     /// 创建或修改应收应付账单（有 pk 的做修改，无 pk 的做新增，同一批次可混合）
//     /// </summary>
//     public async Task<BillingCreateOrUpdateOutput> CreateOrUpdate(BillingCreateInput input)
//     {
//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;
//         var changeLogs = new List<ChargeChangeLog>();

//         string jobPk = string.Empty;
//         var currentJob = await _jobJobRepository.GetAll()
//             .Where(x => x.job_parent_id == input.shp_pk
//                         && x.job_parent_table_code == "SHP"
//                         && x.job_branch == userBranchPk
//                         && x.job_is_active == 1)
//             .OrderByDescending(x => x.pk).FirstOrDefaultAsync();

//         if (currentJob != null)
//         {
//             jobPk = currentJob.pk;
//         }
//         // 查找或创建 Job（复用现有 Create 逻辑）
//         //var jobPk = await _jobJobRepository.GetAll()
//         //    .Where(x => x.job_parent_id == input.shp_pk
//         //                && x.job_parent_table_code == "SHP"
//         //                && x.job_branch == userBranchPk
//         //                && x.job_is_active == 1)
//         //    .OrderByDescending(x => x.pk)
//         //    .Select(x => x.pk)
//         //    .FirstOrDefaultAsync();

//         if (string.IsNullOrEmpty(jobPk))
//         {
//             // 创建 新的 job
//             var sourceJob = await _jobJobRepository.GetAll()
//                 .Where(x => x.job_parent_id == input.shp_pk
//                             && x.job_parent_table_code == "SHP"
//                             && x.job_is_active == 1)
//                 .OrderByDescending(x => x.pk)
//                 .FirstOrDefaultAsync();

//             if (sourceJob == null)
//                 throw new AppException(L("JobNotFound"));

//             var shipment = await _shpShipmentRepository.FirstOrDefaultAsync(x => x.pk == input.shp_pk);
//             var jobDirection = await _sequenceService.ResolveImportExportType(shipment?.shp_origin);

//             var newJob = new JOB_JOB
//             {
//                 pk = Guid.NewGuid().ToString(),
//                 job_parent_id = sourceJob.job_parent_id,
//                 job_parent_table_code = sourceJob.job_parent_table_code,
//                 job_job_num = sourceJob.job_job_num,
//                 job_direction = jobDirection,
//                 job_job_local_reference = sourceJob.job_job_local_reference,
//                 job_ar_invoice_reference = sourceJob.job_ar_invoice_reference,
//                 job_quote_number = sourceJob.job_quote_number,
//                 job_is_profit_share_posted = sourceJob.job_is_profit_share_posted,
//                 job_local_charges_addr = sourceJob.job_local_charges_addr,
//                 job_local_billing_contact = sourceJob.job_local_billing_contact,
//                 job_agent_collect_addr = sourceJob.job_agent_collect_addr,
//                 job_profit_share_invoice = sourceJob.job_profit_share_invoice,
//                 job_branch = userBranchPk,
//                 job_department = sourceJob.job_department,
//                 job_company = sourceJob.job_company,
//                 job_hold_reason = sourceJob.job_hold_reason,
//                 job_status = "WRK",
//             };
//             await _jobJobRepository.InsertAsync(newJob);
//             jobPk = newJob.pk;
//         }
//         else
//         {
//             currentJob.job_status = "WRK";
//             await _jobJobRepository.UpdateAsync(currentJob);
//         }

//         // 步骤 1：获取该 job 下所有已存在的 charge（用于判断删除）
//         var existingChargesByJob = await _jchJobChargeRepository.GetAll()
//             .Where(x => x.jch_job == jobPk && x.jch_branch == userBranchPk)
//             .ToListAsync();

//         var existingChargesDict = existingChargesByJob.ToDictionary(x => x.pk);

//         // 步骤 2：构建前端传入的 pk 集合（用于判断哪些需要保留）
//         var inputPkSet = new HashSet<string>();
//         foreach (var charge in input.charges)
//         {
//             if (!string.IsNullOrWhiteSpace(charge.pk))
//             {
//                 inputPkSet.Add(charge.pk);
//             }
//         }

//         // 步骤 3：验证每条 charge 的必填字段
//         foreach (var charge in input.charges)
//         {
//             if (string.IsNullOrWhiteSpace(charge.jch_line_type) ||
//                 (charge.jch_line_type != "AR" && charge.jch_line_type != "AP"))
//                 throw new AppException(L("ChargeLineTypeMustBeARorAP"));

//             if (charge.jch_line_type == "AR")
//             {
//                 if (string.IsNullOrWhiteSpace(charge.jch_sell_account))
//                     throw new AppException(L("ARSellAccountRequired"));
//                 if (string.IsNullOrWhiteSpace(charge.jch_sell_currency))
//                     throw new AppException(L("ARSellCurrencyRequired"));
//             }
//             else
//             {
//                 if (string.IsNullOrWhiteSpace(charge.jch_cost_account))
//                     throw new AppException(L("APCostAccountRequired"));
//                 if (string.IsNullOrWhiteSpace(charge.jch_cost_currency))
//                     throw new AppException(L("APCostCurrencyRequired"));
//             }

//             // 修改时：已锁定的跳过，不报错
//             if (!string.IsNullOrWhiteSpace(charge.pk) && existingChargesDict.TryGetValue(charge.pk, out var existing))
//             {
//                 if (existing.jch_is_locked >= 1)
//                     continue;
//                 if (existing.jch_branch != userBranchPk)
//                     throw new AppException(L("BranchMismatch"));
//             }
//         }

//         // 步骤 4：处理删除（数据库中有，但前端没传的）
//         // 预查询哪些 charge 已关联草稿
//         var allExistingPks = existingChargesByJob.Select(x => x.pk).ToList();
//         var chargesWithDraft = new HashSet<string>(
//             await _tempLinesRepository.GetAll()
//                 .Where(x => allExistingPks.Contains(x.job_charge_pk) && x.ttl_is_cancelled == 0)
//                 .Select(x => x.job_charge_pk)
//                 .ToListAsync());

//         foreach (var existingCharge in existingChargesByJob)
//         {
//             if (!inputPkSet.Contains(existingCharge.pk))
//             {
//                 // 前端没传这条记录，需要删除
//                 if (existingCharge.jch_is_locked >= 1)
//                     continue;
//                 if (chargesWithDraft.Contains(existingCharge.pk))
//                     throw new AppException(L("CannotDeleteChargesWithInvoice"));
//                 if (existingCharge.jch_branch != userBranchPk)
//                     throw new AppException(L("BranchMismatch"));

//                 await _jchJobChargeRepository.DeleteAsync(existingCharge);

//                 changeLogs.Add(new ChargeChangeLog
//                 {
//                     Pk = existingCharge.pk,
//                     Action = "Delete",
//                     Changes = new List<FieldChangeRecord>()
//                 });
//             }
//         }

//         // 步骤 5：遍历 charges：有 pk 且存在数据库中的做修改，没有 pk 的做新增
//         foreach (var charge in input.charges)
//         {
//             if (string.IsNullOrWhiteSpace(charge.pk))
//             {
//                 // 新增
//                 charge.jch_job = jobPk;
//                 var entity = ObjectMapper.Map<JCH_JOB_CHARGE>(charge);
//                 entity.jch_branch = userBranchPk;
//                 entity.jch_company = userSession.company_pk;
//                 entity.jch_department = userSession.dept_pk;
//                 entity.pk = Guid.NewGuid().ToString();
//                 await _jchJobChargeRepository.InsertAsync(entity);

//                 changeLogs.Add(new ChargeChangeLog
//                 {
//                     Pk = entity.pk,
//                     Action = "Create",
//                     Changes = new List<FieldChangeRecord>()
//                 });
//             }
//             else if (existingChargesDict.TryGetValue(charge.pk, out var oldEntity))
//             {
//                 // 已开票(1)或已过账(>=2)的跳过，不修改
//                 if (oldEntity.jch_is_locked >= 1)
//                     continue;

//                 // 修改：根据 pk 查出旧记录，直接更新原记录（保留原 pk，避免关联的 TTL_TEMP_LINES 失效）
//                 // 逐字段对比差异
//                 var changes = CompareFields(oldEntity, charge);

//                 // 保存不应被覆盖的关键字段
//                 var originalPk = oldEntity.pk;
//                 var originalId = oldEntity.Id;
//                 var originalJob = oldEntity.jch_job;
//                 var originalBranch = oldEntity.jch_branch;
//                 var originalDepartment = oldEntity.jch_department;
//                 var originalCompany = oldEntity.jch_company;

//                 // 更新字段到已有实体
//                 ObjectMapper.Map(charge, oldEntity);

//                 // 恢复关键字段，防止 DTO 传入的值覆盖
//                 oldEntity.pk = originalPk;
//                 oldEntity.Id = originalId;
//                 oldEntity.jch_job = originalJob;
//                 oldEntity.jch_branch = originalBranch;
//                 oldEntity.jch_department = originalDepartment;
//                 oldEntity.jch_company = originalCompany;

//                 await _jchJobChargeRepository.UpdateAsync(oldEntity);

//                 changeLogs.Add(new ChargeChangeLog
//                 {
//                     Pk = oldEntity.pk,
//                     Action = "Update",
//                     Changes = changes
//                 });
//             }
//         }

//         return new BillingCreateOrUpdateOutput
//         {
//             ChangeLogs = changeLogs
//         };
//     }

//     /// <summary>
//     /// 根据索引生成字母后缀：0->A, 1->B, ... 25->Z, 26->AA, 27->AB, ...
//     /// </summary>
//     private static string GenerateInvoiceSuffix(int index)
//     {
//         var result = "";
//         var n = index;
//         do
//         {
//             result = (char)('A' + n % 26) + result;
//             n = n / 26 - 1;
//         } while (n >= 0);

//         return result;
//     }

//     /// <summary>
//     /// 将字母后缀解析为索引：A->0, B->1, ... Z->25, AA->26, AB->27, ...
//     /// </summary>
//     private static int ParseInvoiceSuffix(string suffix)
//     {
//         if (string.IsNullOrEmpty(suffix)) return -1;
//         var result = 0;
//         foreach (var c in suffix.ToUpperInvariant())
//         {
//             if (c < 'A' || c > 'Z') return -1;
//             result = result * 26 + (c - 'A' + 1);
//         }

//         return result - 1;
//     }

//     /// <summary>
//     /// AP charge 的 cost 金额字段：如果是正数则取负存入数据库，已经是负数则不变。
//     /// 前端填写正数，后端保证数据库中 AP 金额始终为负数。
//     /// </summary>
//     private static void NegateApCostFieldsIfPositive(JCH_JOB_CHARGE entity)
//     {
//         if (entity.jch_line_type != "AP") return;

//         if (entity.jch_ts_cost_amt > 0) entity.jch_ts_cost_amt = -entity.jch_ts_cost_amt;
//         if (entity.jch_home_cost_amt > 0) entity.jch_home_cost_amt = -entity.jch_home_cost_amt;
//         if (entity.jch_cost_rated > 0) entity.jch_cost_rated = -entity.jch_cost_rated;
//         if (entity.jch_ts_cost_gst_amt > 0) entity.jch_ts_cost_gst_amt = -entity.jch_ts_cost_gst_amt;
//         if (entity.jch_ts_cost_wht_amt > 0) entity.jch_ts_cost_wht_amt = -entity.jch_ts_cost_wht_amt;
//     }

//     private static readonly HashSet<string> SkippedFields = new() { "pk", "Id" };

//     private static readonly HashSet<string> EditDraftSkippedFields = new()
//     {
//         "pk", "Id", "jch_job", "jch_branch", "jch_company", "jch_department", "jch_is_locked",
//         "jch_ar_line_posting_status", "jch_ap_line_posting_status"
//     };

//     private List<FieldChangeRecord> CompareFields(JCH_JOB_CHARGE oldEntity, JchJobChargeCreateUpdateDtoInput newInput)
//     {
//         var changes = new List<FieldChangeRecord>();
//         var properties =
//             typeof(JchJobChargeCreateUpdateDtoInput).GetProperties(BindingFlags.Public | BindingFlags.Instance);

//         foreach (var prop in properties)
//         {
//             if (SkippedFields.Contains(prop.Name)) continue;

//             var oldProp = typeof(JCH_JOB_CHARGE).GetProperty(prop.Name, BindingFlags.Public | BindingFlags.Instance);
//             if (oldProp == null) continue;

//             var oldVal = oldProp.GetValue(oldEntity);
//             var newVal = prop.GetValue(newInput);

//             if (!Equals(oldVal, newVal))
//             {
//                 changes.Add(new FieldChangeRecord
//                 {
//                     FieldName = prop.Name,
//                     OldValue = oldVal?.ToString(),
//                     NewValue = newVal?.ToString()
//                 });
//             }
//         }

//         return changes;
//     }

//     /// <summary>
//     /// 获取账单汇总统计（毛利率、应收账款、应付账款、利润）
//     /// </summary>
//     /// <param name="shpPk">shipment PK</param>
//     /// <returns>账单汇总统计</returns>
//     public async Task<BillingSummaryDto> GetBillingSummary(string shpPk)
//     {
//         if (string.IsNullOrWhiteSpace(shpPk))
//             throw new AppException(L("ShpPkCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;

//         // 1. 通过 shpPk 查找关联的 job
//         var jobPks = await _jobJobRepository.GetAll()
//             .Where(x => x.job_parent_id == shpPk
//                         && x.job_parent_table_code == "SHP"
//                         && x.job_branch == userBranchPk
//                         && x.job_is_active == 1)
//             .Select(x => x.pk)
//             .ToListAsync();

//         if (jobPks.Count == 0)
//         {
//             return new BillingSummaryDto
//             {
//                 grossProfitMargin = 0.00m,
//                 ar = 0.00m,
//                 ap = 0.00m,
//                 profits = 0.00m
//             };
//         }

//         // 2. 查询所有关联的应收应付账单
//         var jobCharges = await _jchJobChargeRepository.GetAll()
//             .Where(x => jobPks.Contains(x.jch_job)
//                         && x.jch_branch == userBranchPk)
//             .ToListAsync();

//         // 3. 计算 AR（应收账款）- 只计算已确认的收入金额
//         var ar = jobCharges
//             .Where(x => x.jch_line_type == "AR")
//             .Sum(x => x.jch_home_sell_amt ?? 0);

//         // 4. 计算 AP（应付账款）- AP 金额在 JCH 中以正数存储
//         var ap = jobCharges
//             .Where(x => x.jch_line_type == "AP")
//             .Sum(x => x.jch_home_cost_amt ?? 0);

//         // 5. 计算利润 = AR - AP（AP 为正数）
//         var profits = ar - ap;

//         // 6. 计算毛利率 = (AR - AP) / AR × 100%
//         var grossProfitMargin = ar > 0 ? (profits / ar) * 100 : 0;

//         return new BillingSummaryDto
//         {
//             grossProfitMargin = Math.Round(grossProfitMargin, 2),
//             ar = Math.Round(ar, 2),
//             ap = Math.Round(ap, 2),
//             profits = Math.Round(profits, 2),
//             home_currency = userSession.home_currency
//         };
//     }

//     /// <summary>
//     /// 根据发票号查询关联的 charge 明细（draft=Y 查 JCH_JOB_CHARGE，draft=N 查 TTL_TRANSACTION_LINES）
//     /// </summary>
//     public async Task<QueryChargesByInvoiceOutput> QueryChargesByInvoiceNo(string invoiceNo, string draft,
//         string consolidatedInvoiceRef = null)
//     {
//         var isAPQuery = !string.IsNullOrWhiteSpace(consolidatedInvoiceRef);

//         if (!isAPQuery && string.IsNullOrWhiteSpace(invoiceNo))
//             throw new AppException(L("InvoiceNoCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;
//         //var userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";


//         var result = new QueryChargesByInvoiceOutput { Draft = draft };

//         if (draft == "N")
//         {
//             // 已过账：通过发票号或 consolidated_invoice_ref 找 TTH_TRANSACTION_HEADER
//             TTH_TRANSACTION_HEADER tth;
//             if (isAPQuery)
//             {
//                 tth = await _tthTransactionHeaderRepository.GetAll()
//                     .FirstOrDefaultAsync(x => x.tth_consolidated_invoice_ref == consolidatedInvoiceRef
//                                               && x.tth_branch == userBranchPk
//                                               /*&& x.tth_is_cancelled == 0*/);
//             }
//             else
//             {
//                 tth = await _tthTransactionHeaderRepository.GetAll()
//                     .FirstOrDefaultAsync(x => x.tth_number == invoiceNo
//                                               && x.tth_branch == userBranchPk
//                                               /*&& x.tth_is_cancelled == 0*/);
//             }

//             if (tth == null)
//             {
//                 result.TransactionLines = new List<TtlTransactionLinesDtoOutput>();
//                 return result;
//             }

//             var lines = await _ttlTransactionLinesRepository.GetAll()
//                 .Where(x => x.ttl_tth == tth.pk /*&& x.ttl_is_cancelled == 0*/)
//                 .Where(x => x.ttl_line_type != "VAT_DISPLAY")
//                 .ToListAsync();

//             // 关联 TTL_TEMP_LINES 获取 ttl_unit
//             var tempLines = await _tempLinesRepository.GetAll()
//                 .Where(x => x.ttl_tth == tth.pk /*&& x.ttl_is_cancelled == 0*/)
//                 .ToListAsync();

//             var lineBranchPks = lines.Select(x => x.ttl_branch).Distinct().ToList();
//             var lineBranches = lineBranchPks.Count > 0
//                 ? await _sysBranchRepository.GetAll().Where(b => lineBranchPks.Contains(b.pk)).ToListAsync()
//                 : new List<SYS_BRANCH>();

//             result.TthBillingParty = tth.tth_billing_party;
//             result.Head = ObjectMapper.Map<TthTransactionHeaderDtoOutput>(tth);
//             result.TransactionLines = lines.Select(x =>
//             {
//                 var dto = ObjectMapper.Map<TtlTransactionLinesDtoOutput>(x);
//                 dto.branch_code = lineBranches.FirstOrDefault(a => a.pk == x.ttl_branch)?.code;
//                 dto.branch_name = lineBranches.FirstOrDefault(a => a.pk == x.ttl_branch)?.branch_name;

//                 dto.ttl_sequence = x.ttl_sequence; //补充

//                 var temp = tempLines.FirstOrDefault(t =>
//                     t.ttl_charge_code == x.ttl_charge_code && t.ttl_job == x.ttl_job);
//                 if (temp != null)
//                     dto.ttl_unit = temp.ttl_unit;

//                 return dto;
//             }).ToList();
//             return result;
//         }

//         // 未过账（draft=Y）：通过发票号或 consolidated_invoice_ref 找草稿行
//         List<string> chargePks;
//         if (isAPQuery)
//         {
//             chargePks = await _tempLinesRepository.GetAll()
//                 .Where(x => x.ttl_consolidated_invoice_ref == consolidatedInvoiceRef /*&& x.ttl_is_cancelled == 0*/)
//                 .Select(x => x.job_charge_pk)
//                 .ToListAsync();
//         }
//         else
//         {
//             chargePks = await _tempLinesRepository.GetAll()
//                 .Where(x => x.ttl_temp_number == invoiceNo /*&& x.ttl_is_cancelled == 0*/)
//                 .Select(x => x.job_charge_pk)
//                 .ToListAsync();
//         }

//         if (chargePks.Count == 0)
//         {
//             result.Charges = new List<BillingQueryPageDto>();
//             return result;
//         }

//         var charges = await _jchJobChargeRepository.GetAll()
//             .Where(x => chargePks.Contains(x.pk)
//                         && x.jch_branch == userBranchPk)
//             .ToListAsync();

//         var branchPks = charges.Select(x => x.jch_branch).Distinct().ToList();
//         var branches = branchPks.Count > 0
//             ? await _sysBranchRepository.GetAll().Where(b => branchPks.Contains(b.pk)).ToListAsync()
//             : new List<SYS_BRANCH>();

//         result.Charges = charges.Select(x =>
//         {
//             var dto = ObjectMapper.Map<BillingQueryPageDto>(x);
//             dto.branch_code = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.code;
//             dto.branch_name = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.branch_name;
//             dto.invoice_no = invoiceNo;
//             return dto;
//         }).ToList();

//         return result;
//     }

//     /// <summary>
//     /// 批量作废临时发票：将发票号下所有未过账的草稿行标记为作废，并解锁关联的 charge
//     /// </summary>
//     public async Task<JsonResponse> VoidInvoice(VoidInvoiceInput input)
//     {
//         if (input?.nos == null || input.nos.Count == 0)
//             throw new AppException(L("InvoiceNoCannotBeEmpty"));

//         var isAP = string.Equals(input.ledger_type, "AP", StringComparison.OrdinalIgnoreCase);

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;

//         foreach (var no in input.nos)
//         {
//             if (string.IsNullOrWhiteSpace(no)) continue;

//             // AR 按 ttl_temp_number 查找，AP 按 ttl_consolidated_invoice_ref 查找
//             var query = _tempLinesRepository.GetAll()
//                 .Where(x => x.ttl_branch == userBranchPk && x.ttl_is_cancelled == 0);

//             query = isAP
//                 ? query.Where(x => x.ttl_consolidated_invoice_ref == no)
//                 : query.Where(x => x.ttl_temp_number == no);

//             var draftLines = await query.ToListAsync();

//             if (draftLines.Count == 0)
//                 continue;

//             // 已过账的不允许作废
//             var postedLines = draftLines.Where(x => !string.IsNullOrWhiteSpace(x.ttl_post_date)).ToList();
//             if (postedLines.Count > 0)
//                 throw new AppException(L("CannotVoidPostedInvoice"));

//             var tthPks = draftLines
//                 .Where(x => !string.IsNullOrWhiteSpace(x.ttl_tth))
//                 .Select(x => x.ttl_tth)
//                 .Distinct()
//                 .ToList();

//             if (tthPks.Any())
//             {
//                 var tthTranEntity = await _tthTransactionHeaderRepository.FirstOrDefaultAsync(t =>
//                     tthPks.Contains(t.pk) && !string.IsNullOrWhiteSpace(t.tth_fully_paid_date));
//                 if (tthTranEntity != null)
//                 {
//                     throw new AppException(L("CannotVoidPaidInvoice"));
//                 }
//             }

//             // 作废草稿行并解锁关联的 charge
//             foreach (var line in draftLines)
//             {
//                 line.ttl_is_cancelled = 1;
//                 await _tempLinesRepository.UpdateAsync(line);

//                 // 解锁关联的 charge
//                 if (!string.IsNullOrWhiteSpace(line.job_charge_pk))
//                 {
//                     var jch = await _jchJobChargeRepository.FirstOrDefaultAsync(x => x.pk == line.job_charge_pk);
//                     if (jch != null)
//                     {
//                         jch.jch_is_locked = 0;
//                         await _jchJobChargeRepository.UpdateAsync(jch);
//                     }
//                 }
//             }
//         }

//         return new JsonResponse();
//     }

//     public async Task<GenerateInvoicePdfOutput> GenerateInvoicePdf(GenerateInvoicePdfInput input)
//     {
//         if (input?.invoice_nos == null || input.invoice_nos.Count == 0)
//         {
//             throw new AppException("invoice_nos is required.");
//         }

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;
//         //userBranchPk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";

//         var isAP = input.ledger_type == "AP";
//         var invoiceNos = input.invoice_nos.Where(n => !string.IsNullOrWhiteSpace(n)).Select(n => n.Trim()).ToList();

//         // AP 按 ttl_consolidated_invoice_ref 查询，AR 按 ttl_temp_number 查询
//         List<TTL_TEMP_LINES> tempLines;
//         if (isAP)
//         {
//             tempLines = _tempLinesRepository.GetAllReadonly()
//                 .Where(x => invoiceNos.Contains(x.ttl_consolidated_invoice_ref)
//                             && x.ttl_is_cancelled == 0
//                             && x.ttl_branch == userBranchPk)
//                 .ToList();
//         }
//         else
//         {
//             tempLines = _tempLinesRepository.GetAllReadonly()
//                 .Where(x => invoiceNos.Contains(x.ttl_temp_number)
//                             && x.ttl_is_cancelled == 0
//                             && x.ttl_branch == userBranchPk)
//                 .ToList();
//         }

//         if (tempLines.Count == 0)
//         {
//             throw new AppException("no valid draft lines found.");
//         }

//         // AP 按 ttl_consolidated_invoice_ref 分组，AR 按 ttl_temp_number 分组
//         var groups = isAP
//             ? tempLines
//                 .GroupBy(x => x.ttl_consolidated_invoice_ref)
//                 .Select(g => new { InvoiceNo = g.Key, RepresentativePk = g.First().pk })
//                 .ToList()
//             : tempLines
//                 .GroupBy(x => x.ttl_temp_number)
//                 .Select(g => new { InvoiceNo = g.Key, RepresentativePk = g.First().pk })
//                 .ToList();

//         var output = new GenerateInvoicePdfOutput();
//         foreach (var group in groups)
//         {
//             var result = await _pdfApplication.Generate(new PdfGenerateInput
//             {
//                 business_pk = group.RepresentativePk,
//                 template_code = "PDF_INV_000001",
//                 force_regenerate = true
//             });

//             output.results.Add(new InvoicePdfResult
//             {
//                 invoice_no = group.InvoiceNo,
//                 pdf_path = result.pdfPath
//             });
//         }

//         return output;
//     }

//     public async Task SendInvoiceEmail(BillingSendInvoiceEmailInput input)
//     {
//         var invoiceNo = input?.invoice_no?.Trim();
//         var ledgerType = input?.ledger_type?.Trim()?.ToUpperInvariant();
//         if (invoiceNo.IsNullOrWhiteSpace())
//         {
//             throw new AppException("invoice_no is required.");
//         }
//         if (ledgerType != "AR" && ledgerType != "AP")
//         {
//             throw new AppException("ledger_type must be AR or AP.");
//         }

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         await _backgroundJobManager.EnqueueAsync<SendInvoiceEmailJob, SendInvoiceEmailJobArgs>(new SendInvoiceEmailJobArgs
//         {
//             invoice_no = invoiceNo,
//             ledger_type = ledgerType,
//             branch_pk = userSession.branch_pk,
//             user_id = AbpSession.UserId
//         });
//     }

//     /// <summary>
//     /// 编辑草稿发票：添加/修改/删除 charge 并同步 TTL_TEMP_LINES
//     /// 已过账的发票不允许任何操作
//     /// </summary>
//     public async Task<JsonResponse> EditDraftInvoice(DraftInvoiceEditInput input)
//     {
//         // AP 用 ttl_consolidated_invoice_ref 查询，AR 用 invoiceNo（ttl_temp_number）查询
//         var isAPQuery = !string.IsNullOrWhiteSpace(input.ttl_consolidated_invoice_ref);
//         if (!isAPQuery && string.IsNullOrWhiteSpace(input?.invoiceNo))
//             throw new AppException(L("InvoiceNoCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;

//         // 查找草稿行：AP 按 ttl_consolidated_invoice_ref 查，AR 按 ttl_temp_number 查
//         List<TTL_TEMP_LINES> draftLines;
//         if (isAPQuery)
//         {
//             draftLines = await _tempLinesRepository.GetAll()
//                 .Where(x => x.ttl_consolidated_invoice_ref == input.ttl_consolidated_invoice_ref
//                             && x.ttl_branch == userBranchPk
//                             && x.ttl_is_cancelled == 0)
//                 .ToListAsync();
//         }
//         else
//         {
//             draftLines = await _tempLinesRepository.GetAll()
//                 .Where(x => x.ttl_temp_number == input.invoiceNo
//                             && x.ttl_branch == userBranchPk
//                             && x.ttl_is_cancelled == 0)
//                 .ToListAsync();
//         }

//         if (draftLines.Count == 0)
//             throw new AppException(L("RecordsNotFound"));

//         // 已过账的发票不允许编辑
//         if (draftLines.Any(x => !string.IsNullOrWhiteSpace(x.ttl_post_date)))
//             throw new AppException(L("CannotEditPostedInvoice"));

//         // AP: 用户填写的发票号写入 ttl_temp_number，发票日期写入 ttl_tax_date
//         if (isAPQuery)
//         {
//             foreach (var line in draftLines)
//             {
//                 if (!string.IsNullOrWhiteSpace(input.temp_numbe))
//                     line.ttl_temp_number = input.temp_numbe;
//                 if (!string.IsNullOrWhiteSpace(input.invoice_date))
//                     line.ttl_tax_date = input.invoice_date;
//                 await _tempLinesRepository.UpdateAsync(line);
//             }
//         }

//         // 取第一条草稿行作为参考（用于新增时复用 job、company、department、branch 等信息）
//         var firstDraft = draftLines.First();

//         // 获取当前用户的 home currency
//         var homeCurrency = userSession.home_currency;

//         // ====== 处理删除（作废） ======
//         if (input.deletePks != null && input.deletePks.Count > 0)
//         {
//             var linesToDelete = draftLines.Where(x => input.deletePks.Contains(x.job_charge_pk)).ToList();
//             foreach (var line in linesToDelete)
//             {
//                 line.ttl_is_cancelled = 1;
//                 await _tempLinesRepository.UpdateAsync(line);

//                 // 解锁关联的 charge
//                 if (!string.IsNullOrWhiteSpace(line.job_charge_pk))
//                 {
//                     var jch = await _jchJobChargeRepository.FirstOrDefaultAsync(x => x.pk == line.job_charge_pk);
//                     if (jch != null)
//                     {
//                         jch.jch_is_locked = 0;
//                         await _jchJobChargeRepository.UpdateAsync(jch);
//                     }
//                 }
//             }
//         }

//         // ====== 处理新增和修改 ======
//         if (input.charges != null)
//         {
//             foreach (var charge in input.charges)
//             {
//                 if (string.IsNullOrWhiteSpace(charge.pk))
//                 {
//                     // ====== 新增 charge ======
//                     charge.jch_job = firstDraft.ttl_job;
//                     charge.jch_branch = userBranchPk;
//                     charge.jch_company = firstDraft.ttl_company;
//                     charge.jch_department = firstDraft.ttl_department;

//                     var entity = ObjectMapper.Map<JCH_JOB_CHARGE>(charge);
//                     entity.pk = Guid.NewGuid().ToString();
//                     entity.jch_is_locked = 1;
//                     await _jchJobChargeRepository.InsertAsync(entity);

//                     // 生成对应的 TTL_TEMP_LINES
//                     var isAR = entity.jch_line_type == "AR";
//                     var tempLine = new TTL_TEMP_LINES
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         job_charge_pk = entity.pk,
//                         ttl_billing_party = firstDraft.ttl_billing_party,
//                         ttl_is_cancelled = 0,
//                         ttl_line_type = entity.jch_line_type,
//                         ttl_sequence = entity.jch_display_sequence,
//                         ttl_desc = entity.jch_charge_desc,
//                         ttl_temp_number = input.invoiceNo,
//                         ttl_charge_code = entity.jch_charge_code,
//                         ttl_unit_qty = entity.jch_product_quantity,
//                         ttl_ts_currency = isAR ? entity.jch_sell_currency : entity.jch_cost_currency,
//                         ttl_post_period = null,
//                         ttl_post_date = null,
//                         ttl_reverse_period = null,
//                         ttl_reverse_date = null,
//                         ttl_is_final_charge = 0,
//                         ttl_rev_recognition_type = null,
//                         ttl_tth = null,
//                         ttl_job = firstDraft.ttl_job,
//                         ttl_company = firstDraft.ttl_company,
//                         ttl_department = firstDraft.ttl_department,
//                         ttl_branch = userBranchPk,
//                         ttl_gstvat_extra = null,
//                         ttl_ts_unit_price = null,
//                         ttl_unit = entity.jch_unit,
//                     };

//                     if (isAR)
//                     {
//                         tempLine.ttl_ts_amount = entity.jch_ts_sell_amt;
//                         tempLine.ttl_home_amount = entity.jch_home_sell_amt;
//                         tempLine.ttl_home_currency = homeCurrency;
//                         tempLine.ttl_exchange_rate = entity.jch_ts_sell_ex_rate;
//                         tempLine.ttl_gstvat = entity.jch_ts_sell_gst_amt;
//                         // 税率
//                         tempLine.ttl_gstvat_basis = entity.jch_at_sell_gst_rate_value;
//                         tempLine.ttl_gstvat_tax_id = entity.jch_at_sell_gst_rate;

//                         tempLine.ttl_withholding_tax = entity.jch_aw_sell_wht_rate;
//                         tempLine.ttl_unit_price = entity.jch_sell_rated;
//                         tempLine.ttl_govt_charge_code = entity.jch_sell_govt_charge_code;
//                         tempLine.ttl_tax_date = entity.jch_sell_tax_date;
//                         tempLine.ttl_gb_tax_branch = entity.jch_gb_sell_tax_branch;
//                         tempLine.ttl_invoice_exchange = entity.jch_sell_invoice_exchange;
//                         tempLine.ttl_home_invoice_amount = entity.jch_sell_home_invoice_amount;
//                         tempLine.ttl_invoice_currency = entity.jch_sell_invoice_currency;
//                     }
//                     else
//                     {
//                         // AP: JCH 存正数，写入 temp 时取负
//                         tempLine.ttl_ts_amount = -(entity.jch_ts_cost_amt ?? 0);
//                         tempLine.ttl_home_amount = -(entity.jch_home_cost_amt ?? 0);
//                         tempLine.ttl_home_currency = homeCurrency;
//                         tempLine.ttl_exchange_rate = entity.jch_ts_cost_ex_rate;
//                         // 税金 （负）
//                         tempLine.ttl_gstvat = -(entity.jch_ts_cost_gst_amt ?? 0);
//                         // 税率 (正)
//                         tempLine.ttl_gstvat_basis = entity.jch_at_cost_gst_rate_value;
//                         tempLine.ttl_gstvat_tax_id = entity.jch_at_cost_gst_rate;
//                         tempLine.ttl_withholding_tax = entity.jch_aw_cost_wht_rate;
//                         tempLine.ttl_unit_price = -(entity.jch_cost_rated ?? 0);
//                         tempLine.ttl_govt_charge_code = entity.jch_cost_govt_charge_code;
//                         tempLine.ttl_tax_date = entity.jch_cost_tax_date;
//                         tempLine.ttl_gb_tax_branch = entity.jch_gb_cost_tax_branch;

//                         tempLine.ttl_invoice_exchange = entity.jch_cost_invoice_exchange;
//                         tempLine.ttl_home_invoice_amount = -(entity.jch_cost_home_invoice_amount ?? 0);
//                         tempLine.ttl_invoice_currency = entity.jch_cost_invoice_currency;

//                     }

//                     await _tempLinesRepository.InsertAsync(tempLine);
//                 }
//                 else
//                 {
//                     // ====== 修改 charge ======
//                     var existingCharge =
//                         await _jchJobChargeRepository.FirstOrDefaultAsync(x =>
//                             x.pk == charge.pk && x.jch_branch == userBranchPk);
//                     if (existingCharge == null)
//                         throw new AppException(L("RecordsNotFound"));

//                     // 全量更新业务字段，跳过系统关联字段（pk, Id, jch_job, jch_branch, jch_company, jch_department, jch_is_locked）
//                     var properties = typeof(JchJobChargeCreateUpdateDtoInput).GetProperties(
//                         System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
//                     foreach (var prop in properties)
//                     {
//                         if (EditDraftSkippedFields.Contains(prop.Name)) continue;
//                         var entityProp = typeof(JCH_JOB_CHARGE).GetProperty(prop.Name,
//                             System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
//                         if (entityProp == null || !entityProp.CanWrite) continue;
//                         var newVal = prop.GetValue(charge);
//                         entityProp.SetValue(existingCharge, newVal);
//                     }

//                     existingCharge.jch_is_locked = 1;
//                     await _jchJobChargeRepository.UpdateAsync(existingCharge);

//                     // 同步更新对应的 TTL_TEMP_LINES
//                     var tempLine = draftLines.FirstOrDefault(x => x.job_charge_pk == charge.pk);
//                     if (tempLine != null)
//                     {
//                         var isAR = existingCharge.jch_line_type == "AR";
//                         tempLine.ttl_billing_party =
//                             isAR ? existingCharge.jch_sell_account : existingCharge.jch_cost_account;
//                         tempLine.ttl_line_type = existingCharge.jch_line_type;
//                         tempLine.ttl_sequence = existingCharge.jch_display_sequence;
//                         tempLine.ttl_desc = existingCharge.jch_charge_desc;
//                         tempLine.ttl_charge_code = existingCharge.jch_charge_code;
//                         tempLine.ttl_unit_qty = existingCharge.jch_product_quantity;
//                         tempLine.ttl_ts_currency =
//                             isAR ? existingCharge.jch_sell_currency : existingCharge.jch_cost_currency;
//                         tempLine.ttl_unit = existingCharge.jch_unit;

//                         if (isAR)
//                         {
//                             tempLine.ttl_ts_amount = existingCharge.jch_ts_sell_amt;
//                             tempLine.ttl_home_amount = existingCharge.jch_home_sell_amt;
//                             tempLine.ttl_home_currency = homeCurrency;
//                             tempLine.ttl_exchange_rate = existingCharge.jch_ts_sell_ex_rate;
//                             tempLine.ttl_gstvat = existingCharge.jch_ts_sell_gst_amt;
//                             // 税率
//                             tempLine.ttl_gstvat_basis = existingCharge.jch_at_sell_gst_rate_value;
//                             tempLine.ttl_gstvat_tax_id = existingCharge.jch_at_sell_gst_rate;

//                             tempLine.ttl_withholding_tax = existingCharge.jch_aw_sell_wht_rate;
//                             tempLine.ttl_unit_price = existingCharge.jch_sell_rated;
//                             tempLine.ttl_govt_charge_code = existingCharge.jch_sell_govt_charge_code;
//                             tempLine.ttl_tax_date = existingCharge.jch_sell_tax_date;
//                             tempLine.ttl_gb_tax_branch = existingCharge.jch_gb_sell_tax_branch;
//                             tempLine.ttl_invoice_exchange = existingCharge.jch_sell_invoice_exchange;
//                             tempLine.ttl_home_invoice_amount = existingCharge.jch_sell_home_invoice_amount;
//                             tempLine.ttl_invoice_currency = existingCharge.jch_sell_invoice_currency;
//                         }
//                         else
//                         {
//                             // AP: JCH 存正数，写入 temp 时取负
//                             tempLine.ttl_ts_amount = -(existingCharge.jch_ts_cost_amt ?? 0);
//                             tempLine.ttl_home_amount = -(existingCharge.jch_home_cost_amt ?? 0);
//                             tempLine.ttl_home_currency = homeCurrency;
//                             tempLine.ttl_exchange_rate = existingCharge.jch_ts_cost_ex_rate;
//                             // 税金 （负）
//                             tempLine.ttl_gstvat = -(existingCharge.jch_ts_cost_gst_amt ?? 0);
//                             // 税率 (正)
//                             tempLine.ttl_gstvat_basis = existingCharge.jch_at_cost_gst_rate_value;
//                             tempLine.ttl_gstvat_tax_id = existingCharge.jch_at_cost_gst_rate;

//                             tempLine.ttl_withholding_tax = existingCharge.jch_aw_cost_wht_rate;
//                             tempLine.ttl_unit_price = -(existingCharge.jch_cost_rated ?? 0);
//                             tempLine.ttl_govt_charge_code = existingCharge.jch_cost_govt_charge_code;
//                             /*if (!string.IsNullOrWhiteSpace(existingCharge.jch_cost_tax_date))
//                                tempLine.ttl_tax_date = existingCharge.jch_cost_tax_date;*/
//                             tempLine.ttl_gb_tax_branch = existingCharge.jch_gb_cost_tax_branch;

//                             tempLine.ttl_invoice_exchange = existingCharge.jch_cost_invoice_exchange;
//                             tempLine.ttl_home_invoice_amount = -(existingCharge.jch_cost_home_invoice_amount ?? 0);
//                             tempLine.ttl_invoice_currency = existingCharge.jch_cost_invoice_currency;

//                         }

//                         await _tempLinesRepository.UpdateAsync(tempLine);
//                     }
//                     else
//                     {
//                         // charge 存在但没有对应的 temp line，需要新建（与新增 charge 和 BuildTempLine 逻辑一致）
//                         var isAR = existingCharge.jch_line_type == "AR";
//                         var newTempLine = new TTL_TEMP_LINES
//                         {
//                             pk = Guid.NewGuid().ToString(),
//                             job_charge_pk = existingCharge.pk,
//                             ttl_billing_party = firstDraft.ttl_billing_party,
//                             ttl_is_cancelled = 0,
//                             ttl_line_type = existingCharge.jch_line_type,
//                             ttl_sequence = existingCharge.jch_display_sequence,
//                             ttl_desc = existingCharge.jch_charge_desc,
//                             // AP 场景 input.invoiceNo 可能为空，从 firstDraft 取
//                             ttl_temp_number = !string.IsNullOrWhiteSpace(input.invoiceNo)
//                                 ? input.invoiceNo
//                                 : firstDraft.ttl_temp_number,
//                             ttl_charge_code = existingCharge.jch_charge_code,
//                             ttl_unit_qty = existingCharge.jch_product_quantity,
//                             ttl_ts_currency =
//                                 isAR ? existingCharge.jch_sell_currency : existingCharge.jch_cost_currency,
//                             ttl_post_period = null,
//                             ttl_post_date = null,
//                             ttl_reverse_period = null,
//                             ttl_reverse_date = null,
//                             ttl_is_final_charge = 0,
//                             ttl_rev_recognition_type = null,
//                             ttl_tth = null,
//                             ttl_job = firstDraft.ttl_job,
//                             ttl_company = firstDraft.ttl_company,
//                             ttl_department = firstDraft.ttl_department,
//                             ttl_branch = userBranchPk,
//                             ttl_gstvat_extra = null,
//                             ttl_ts_unit_price = null,
//                             ttl_unit = existingCharge.jch_unit,
//                             ttl_home_currency = homeCurrency,
//                             // AP 场景：从 firstDraft 继承 consolidated_invoice_ref
//                             ttl_consolidated_invoice_ref = firstDraft.ttl_consolidated_invoice_ref,
//                         };

//                         if (isAR)
//                         {
//                             newTempLine.ttl_ts_amount = existingCharge.jch_ts_sell_amt;
//                             newTempLine.ttl_home_amount = existingCharge.jch_home_sell_amt;
//                             newTempLine.ttl_exchange_rate = existingCharge.jch_ts_sell_ex_rate;
//                             newTempLine.ttl_gstvat = existingCharge.jch_ts_sell_gst_amt;
//                             // 税率
//                             newTempLine.ttl_gstvat_basis = existingCharge.jch_at_sell_gst_rate_value;
//                             newTempLine.ttl_gstvat_tax_id = existingCharge.jch_at_sell_gst_rate;


//                             newTempLine.ttl_withholding_tax = existingCharge.jch_aw_sell_wht_rate;
//                             newTempLine.ttl_unit_price = existingCharge.jch_sell_rated;
//                             newTempLine.ttl_govt_charge_code = existingCharge.jch_sell_govt_charge_code;
//                             newTempLine.ttl_tax_date = existingCharge.jch_sell_tax_date;
//                             newTempLine.ttl_gb_tax_branch = existingCharge.jch_gb_sell_tax_branch;
//                             newTempLine.ttl_invoice_exchange = existingCharge.jch_sell_invoice_exchange;
//                             newTempLine.ttl_home_invoice_amount = existingCharge.jch_sell_home_invoice_amount;
//                             newTempLine.ttl_invoice_currency = existingCharge.jch_sell_invoice_currency;
//                         }
//                         else
//                         {
//                             // AP: JCH 存正数，写入 temp 时取负
//                             newTempLine.ttl_ts_amount = -(existingCharge.jch_ts_cost_amt ?? 0);
//                             newTempLine.ttl_home_amount = -(existingCharge.jch_home_cost_amt ?? 0);
//                             newTempLine.ttl_exchange_rate = existingCharge.jch_ts_cost_ex_rate;
//                             // 税金 （负）
//                             newTempLine.ttl_gstvat = -(existingCharge.jch_ts_cost_gst_amt ?? 0);
//                             // 税率 (正)
//                             newTempLine.ttl_gstvat_basis = existingCharge.jch_at_cost_gst_rate_value;
//                             newTempLine.ttl_gstvat_tax_id = existingCharge.jch_at_cost_gst_rate;

//                             newTempLine.ttl_withholding_tax = existingCharge.jch_aw_cost_wht_rate;
//                             newTempLine.ttl_unit_price = -(existingCharge.jch_cost_rated ?? 0);
//                             newTempLine.ttl_govt_charge_code = existingCharge.jch_cost_govt_charge_code;
//                             newTempLine.ttl_tax_date = existingCharge.jch_cost_tax_date;
//                             newTempLine.ttl_gb_tax_branch = existingCharge.jch_gb_cost_tax_branch;

//                             newTempLine.ttl_invoice_exchange = existingCharge.jch_cost_invoice_exchange;
//                             newTempLine.ttl_home_invoice_amount = -(existingCharge.jch_cost_home_invoice_amount ?? 0);
//                             newTempLine.ttl_invoice_currency = existingCharge.jch_cost_invoice_currency;

//                         }

//                         await _tempLinesRepository.InsertAsync(newTempLine);
//                     }
//                 }
//             }
//         }

//         return new JsonResponse();
//     }

//     #region 生成草稿

//     /// <summary>
//     /// 生成草稿箱。
//     /// 同一次生成操作中：
//     /// 1. 按 结算单位 + line_type 分组；
//     /// 2. 同一分组共享同一个 ttl_temp_number；
//     /// 3. 每条 charge 独立生成一条 TTL_TEMP_LINES 明细。
//     ///
//     /// 不同次生成操作中：
//     /// 即使同一个 shipment 下已存在相同 BillingParty + LineType 的未过账草稿，
//     /// 本次新进入的 charge 也不会复用历史草稿的 ttl_temp_number，
//     /// 而是基于当前 shipment 已存在的号码继续生成下一个新号码。
//     ///
//     /// 同时，已经生成过草稿的 charge（通过 job_charge_pk 判断）不会重复生成明细。
//     /// </summary>
//     public async Task<JsonResponse> GenerateDraftInvoice(GenerateDraftInput input)
//     {
//         ValidateInput(input);

//         var context = await BuildDraftContextAsync(input);

//         var newCharges = FilterNewCharges(context.JobCharges, context.ExistingDrafts);
//         if (!newCharges.Any())
//             return new JsonResponse();

//         var groupedCharges = GroupCharges(newCharges);

//         var affectedJobIds = await CreateDraftLinesAsync(groupedCharges, context);

//         await UpdateJobsToInvAsync(context.Jobs, affectedJobIds);

//         await CurrentUnitOfWork.SaveChangesAsync();

//         return new JsonResponse();
//     }

//     #region Main Helpers

//     private void ValidateInput(GenerateDraftInput input)
//     {
//         var pks = input?.pks;
//         if (pks == null || pks.Count == 0)
//             throw new AppException(L("PksCannotBeEmpty"));
//     }

//     private async Task<DraftContext> BuildDraftContextAsync(GenerateDraftInput input)
//     {
//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//         {
//             throw new AppException(L("UserBranchNotFound"));
//         }

//         var userBranchPk = userSession.branch_pk;
//         //var userBranchPk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";

//         var homeCurrency = userSession.home_currency;

//         var jobCharges = await GetAndValidateChargesAsync(input.pks, userBranchPk);

//         // 查找这些 charge 关联的 job，用于查找已有草稿
//         var jobPks = jobCharges.Select(x => x.jch_job).Distinct().ToList();

//         // var jobs = await GetJobsAsync(jobCharges, userBranchPk);
//         var jobs = await _jobJobRepository.GetAll()
//             .Where(x => jobPks.Contains(x.pk)
//                         && x.job_branch == userBranchPk
//                         && x.job_is_active == 1)
//             .ToListAsync();

//         if (!jobs.Any())
//         {
//             return new DraftContext
//             {
//                 UserBranchPk = userBranchPk,
//                 HomeCurrency = homeCurrency,
//                 JobCharges = jobCharges,
//                 Jobs = jobs
//             };
//         }

//         var shipment = await GetShipmentAsync(jobs);
//         var shipmentNo = shipment?.shp_consign_no;
//         if (string.IsNullOrWhiteSpace(shipmentNo))
//             throw new AppException(L("ShipmentConsignNoNotFound"));


//         // 查找该 shipment 下所有已有发票号（包括已过账和未过账），用于计算下一个后缀 
//         //var allExistingInvoiceNos = await _tempLinesRepository.GetAll()
//         //    .Where(x => jobPks.Contains(x.ttl_job)
//         //                && x.ttl_branch == userBranchPk
//         //                && x.ttl_is_cancelled == 0)
//         //    .Select(x => x.ttl_temp_number)
//         //    .Distinct()
//         //    .ToListAsync();
//         var allExistingInvoiceNos = await GetAllExistingInvoiceNosAsync(shipment.pk, userBranchPk);

//         // 查找已有的未过账草稿（ttl_post_date 为空 = 未过账）
//         var existingDrafts = await _tempLinesRepository.GetAll()
//             .Where(x => jobPks.Contains(x.ttl_job)
//                         && x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0
//                         && x.ttl_post_date == null)
//             .ToListAsync();

//         //var allExistingInvoiceNos = await GetAllExistingInvoiceNosAsync(shipment.pk);

//         // var existingDrafts = await GetExistingDraftsByShipmentAsync(shipment.pk, userBranchPk);

//         var reusableDraftNumbers = await GetReusableDraftNumbersAsync(shipment.pk, userBranchPk);

//         // 查询已有 AP consolidated_invoice_ref，用于生成下一个
//         var allExistingConsolidatedInvoiceRefs = await _tempLinesRepository.GetAll()
//             .Where(x => x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0
//                         && x.ttl_consolidated_invoice_ref != null)
//             .Select(x => x.ttl_consolidated_invoice_ref)
//             .Distinct()
//             .ToListAsync();

//         return new DraftContext
//         {
//             UserBranchPk = userBranchPk,
//             HomeCurrency = homeCurrency,
//             JobCharges = jobCharges,
//             Jobs = jobs,
//             Shipment = shipment,
//             ShipmentNo = shipmentNo,
//             ExistingDrafts = existingDrafts,
//             AllExistingInvoiceNos = allExistingInvoiceNos,
//             // AllExistingConsolidatedInvoiceRefs = allExistingConsolidatedInvoiceRefs,
//             //ReusableDraftNumbers = reusableDraftNumbers
//         };
//     }

//     /// <summary>
//     /// 过滤本次真正需要生成草稿的 charge。
//     /// 已经存在于 TTL_TEMP_LINES 中的 job_charge_pk 视为已生成过草稿，不再重复生成。
//     /// </summary>
//     private List<JCH_JOB_CHARGE> FilterNewCharges(List<JCH_JOB_CHARGE> charges, List<TTL_TEMP_LINES> existingDrafts)
//     {
//         var existingChargePks = existingDrafts
//             .Where(x => !string.IsNullOrWhiteSpace(x.job_charge_pk))
//             .Select(x => x.job_charge_pk.Trim())
//             .ToHashSet();

//         return charges
//             .Where(x => !existingChargePks.Contains(x.pk))
//             .ToList();
//     }

//     /// <summary>
//     /// 按结算维度对 charge 分组。
//     /// 同一次生成中，同一个 BillingParty + Currency + LineType 的 charge 共享同一个 ttl_temp_number。
//     /// </summary>
//     private IEnumerable<IGrouping<DraftGroupKey, JCH_JOB_CHARGE>> GroupCharges(List<JCH_JOB_CHARGE> charges)
//     {
//         return charges.GroupBy(jch => new DraftGroupKey(
//             BillingParty: jch.jch_line_type == "AR" ? jch.jch_sell_account : jch.jch_cost_account,
//             LineType: jch.jch_line_type
//         ));
//     }

//     /// <summary>
//     /// 根据分组结果生成草稿明细行。
//     /// 每个分组在本次生成过程中只分配一个 ttl_temp_number，组内所有 charge 共用该号码；
//     /// 不同分组分别生成各自的 ttl_temp_number。
//     /// </summary>
//     private async Task<HashSet<string>> CreateDraftLinesAsync(
//         IEnumerable<IGrouping<DraftGroupKey, JCH_JOB_CHARGE>> groupedCharges,
//         DraftContext context)
//     {
//         var affectedJobIds = new HashSet<string>();

//         foreach (var group in groupedCharges)
//         {
//             var isAP = group.Key.LineType == "AP";
//             var isAR = group.Key.LineType == "AR";

//             // AR: 生成 ttl_temp_number（发票号）+ consolidated_invoice_ref (AR前缀); AP: 生成 ttl_consolidated_invoice_ref (AP前缀)，不生成发票号
//             string tempNumber = null;
//             string consolidatedInvoiceRef = null;

//             if (isAP)
//             {
//                 consolidatedInvoiceRef = await _sequenceService.GenerateAPSeqAsync();
//             }
//             else if (isAR)
//             {
//                 consolidatedInvoiceRef = await _sequenceService.GenerateARSeqAsync();
//                 tempNumber = ResolveTempNumberForGroup(group.Key, context);
//             }
//             else
//             {
//                 tempNumber = ResolveTempNumberForGroup(group.Key, context);
//             }

//             foreach (var jch in group.OrderBy(x => x.jch_sort_num))
//             {
//                 var tempLine = BuildTempLine(jch, group.Key, tempNumber, consolidatedInvoiceRef, context.HomeCurrency);

//                 await _tempLinesRepository.InsertAsync(tempLine);

//                 jch.jch_is_locked = 1;
//                 await _jchJobChargeRepository.UpdateAsync(jch);

//                 affectedJobIds.Add(jch.jch_job);
//             }
//         }

//         return affectedJobIds;
//     }

//     private async Task UpdateJobsToInvAsync(List<JOB_JOB> jobs, HashSet<string> affectedJobIds)
//     {
//         var affectedJobs = jobs.Where(x => affectedJobIds.Contains(x.pk)).ToList();
//         if (!affectedJobs.Any())
//             return;

//         foreach (var item in affectedJobs)
//         {
//             item.job_status = "INV";
//         }

//         await Task.CompletedTask;
//     }

//     #endregion

//     #region Query Helpers

//     private async Task<List<JCH_JOB_CHARGE>> GetAndValidateChargesAsync(List<string> pks, string userBranchPk)
//     {
//         var charges = await _jchJobChargeRepository.GetAll()
//             .Where(x => pks.Contains(x.pk)
//                         && x.jch_branch == userBranchPk)
//             .ToListAsync();

//         if (!charges.Any())
//             throw new AppException(L("RecordsNotFound"));

//         var lockedRecords = charges.Where(x => x.jch_is_locked >= 1).ToList();
//         if (lockedRecords.Any())
//         {
//             var lockedPks = string.Join(", ", lockedRecords.Select(x => x.pk));
//             throw new AppException(L($"RecordsAlreadyLocked: {lockedPks}"));
//         }

//         return charges;
//     }

//     private async Task<List<JOB_JOB>> GetJobsAsync(List<JCH_JOB_CHARGE> charges, string userBranchPk)
//     {
//         var jobPks = charges.Select(x => x.jch_job).Distinct().ToList();

//         return await _jobJobRepository.GetAll()
//             .Where(x => jobPks.Contains(x.pk)
//                         && x.job_branch == userBranchPk
//                         && x.job_is_active == 1)
//             .ToListAsync();
//     }

//     private async Task<SHP_SHIPMENT> GetShipmentAsync(List<JOB_JOB> jobs)
//     {
//         var shpPks = jobs
//             .Where(x => x.job_parent_table_code == "SHP")
//             .Select(x => x.job_parent_id)
//             .Distinct()
//             .ToList();

//         if (!shpPks.Any())
//             throw new AppException(L("ShipmentNotFound"));

//         // 如果你的业务保证本次只能处理同一个 shipment，建议保留这个校验
//         if (shpPks.Count > 1)
//             throw new AppException(L("MultipleShipmentsNotSupported"));

//         var shipment = await _shpShipmentRepository.FirstOrDefaultAsync(x => x.pk == shpPks[0]);
//         if (shipment == null)
//             throw new AppException(L("ShipmentNotFound"));

//         return shipment;
//     }

//     /// <summary>
//     /// 查询当前 shipment 下所有历史已生成的 ttl_temp_number，
//     /// 用于生成下一个新的草稿号码。
//     /// </summary>
//     private async Task<List<string>> GetAllExistingInvoiceNosAsync(string shipmentPk, string userBranchPk)
//     {
//         var allShpJobPks = await _jobJobRepository.GetAll()
//             .Where(x => x.job_parent_id == shipmentPk
//                         && x.job_parent_table_code == "SHP"
//                         && x.job_is_active == 1)
//             .Select(x => x.pk)
//             .ToListAsync();

//         return await _tempLinesRepository.GetAll()
//             .Where(x => allShpJobPks.Contains(x.ttl_job)
//                         && x.ttl_branch == userBranchPk
//                        )
//             .Select(x => x.ttl_temp_number)
//             .Distinct()
//             .ToListAsync();
//     }

//     #endregion

//     #region Temp Number Helpers

//     // /// <summary>
//     // /// 生成下一个 AP consolidated_invoice_ref，格式：P{14位序号}，如 P00000000000001
//     // /// </summary>
//     // private string GenerateNextConsolidatedInvoiceRef(List<string> allExistingRefs, string prefix)
//     // {
//     //     long maxSeq = 0;
//     //     foreach (var existingRef in allExistingRefs)
//     //     {
//     //         if (string.IsNullOrWhiteSpace(existingRef) || !existingRef.StartsWith(prefix))
//     //             continue;
//     //         var seqPart = existingRef.Substring(prefix.Length);
//     //         if (long.TryParse(seqPart, out var seq) && seq > maxSeq)
//     //             maxSeq = seq;
//     //     }

//     //     var nextSeq = maxSeq + 1;
//     //     var refNumber = $"{prefix}{nextSeq:D14}";
//     //     allExistingRefs.Add(refNumber);
//     //     return refNumber;
//     // }

//     private async Task<List<TTL_TEMP_LINES>> GetExistingDraftsByShipmentAsync(string shipmentPk, string userBranchPk)
//     {
//         var allShpJobPks = await _jobJobRepository.GetAll()
//             .Where(x => x.job_parent_id == shipmentPk
//                         && x.job_parent_table_code == "SHP"
//                         && x.job_is_active == 1)
//             .Select(x => x.pk)
//             .ToListAsync();

//         return await _tempLinesRepository.GetAll()
//             .Where(x => allShpJobPks.Contains(x.ttl_job)
//                         && x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0
//                         && x.ttl_post_date == null)
//             .ToListAsync();
//     }

//     /// <summary>
//     /// 为当前分组分配草稿号码。
//     /// 本方法不复用历史未过账草稿的 ttl_temp_number，
//     /// 每次生成草稿时都基于当前 shipment 已存在的号码生成下一个新号码。
//     /// </summary>
//     private string ResolveTempNumber(List<string> allExistingInvoiceNos, string shipmentNo)
//     {
//         return GenerateNextTempNumber(shipmentNo, allExistingInvoiceNos);
//     }

//     private string ResolveTempNumberForGroup(DraftGroupKey groupKey, DraftContext context)
//     {
//         //if (context.ReusableDraftNumbers.TryGetValue(groupKey, out var existingTempNumber)
//         //    && !string.IsNullOrWhiteSpace(existingTempNumber))
//         //{
//         //    return existingTempNumber;
//         //}

//         //var newTempNumber = GenerateNextTempNumber(context.ShipmentNo, context.AllExistingInvoiceNos);

//         //// 本次新生成后，也放进可复用映射，避免同一次调用内后续相同组重复开新号
//         //context.ReusableDraftNumbers[groupKey] = newTempNumber;

//         //return newTempNumber;

//         //相同 BillingParty + LineType 的未 post 历史草稿,也不沿用
//         return GenerateNextTempNumber(context.ShipmentNo, context.AllExistingInvoiceNos);
//     }

//     /// <summary>
//     /// 根据 shipmentNo 和当前 shipment 下已存在的号码集合，
//     /// 生成下一个可用的 ttl_temp_number。
//     /// 生成后会同步写回 allExistingInvoiceNos，确保同一次调用内后续分组不会拿到重复号码。
//     /// </summary>
//     private string GenerateNextTempNumber(string shipmentNo, List<string> allExistingInvoiceNos)
//     {
//         var maxIndex = -1;
//         var prefix = shipmentNo + "/";

//         foreach (var existingNo in allExistingInvoiceNos)
//         {
//             if (string.IsNullOrWhiteSpace(existingNo) || !existingNo.StartsWith(prefix))
//                 continue;

//             var suffixPart = existingNo.Substring(prefix.Length);
//             var idx = ParseInvoiceSuffix(suffixPart);
//             if (idx > maxIndex)
//                 maxIndex = idx;
//         }

//         var nextIndex = maxIndex + 1;
//         var suffix = GenerateInvoiceSuffix(nextIndex);
//         var tempNumber = $"{shipmentNo}/{suffix}";

//         allExistingInvoiceNos.Add(tempNumber);

//         return tempNumber;
//     }

//     #endregion

//     #region Temp Line Builders

//     private TTL_TEMP_LINES BuildTempLine(
//         JCH_JOB_CHARGE jch,
//         DraftGroupKey groupKey,
//         string tempNumber,
//         string consolidatedInvoiceRef,
//         string homeCurrency)
//     {
//         var isAR = jch.jch_line_type == "AR";

//         var tempLine = new TTL_TEMP_LINES
//         {
//             pk = Guid.NewGuid().ToString(),
//             job_charge_pk = jch.pk,
//             ttl_billing_party = groupKey.BillingParty,
//             ttl_is_cancelled = 0,
//             ttl_line_type = groupKey.LineType,
//             ttl_sequence = jch.jch_sort_num,
//             ttl_desc = jch.jch_charge_desc,
//             ttl_temp_number = tempNumber,
//             ttl_charge_code = jch.jch_charge_code,
//             ttl_unit_qty = jch.jch_product_quantity,
//             ttl_ts_currency = isAR ? jch.jch_sell_currency : jch.jch_cost_currency,
//             ttl_post_period = null,
//             ttl_post_date = null,
//             ttl_reverse_period = null,
//             ttl_reverse_date = null,
//             ttl_is_final_charge = 0,
//             ttl_rev_recognition_type = null,
//             ttl_tth = null,
//             ttl_job = jch.jch_job,
//             ttl_company = jch.jch_company,
//             ttl_department = jch.jch_department,
//             ttl_branch = jch.jch_branch,
//             ttl_gstvat_extra = null,
//             ttl_ts_unit_price = null,
//             ttl_unit = jch.jch_unit,
//             ttl_home_currency = homeCurrency,
//             ttl_consolidated_invoice_ref = consolidatedInvoiceRef,
//         };

//         FillTempLineFinancialFields(tempLine, jch);

//         return tempLine;
//     }

//     private void FillTempLineFinancialFields(TTL_TEMP_LINES tempLine, JCH_JOB_CHARGE jch)
//     {
//         var isAR = jch.jch_line_type == "AR";

//         if (isAR)
//         {
//             tempLine.ttl_ts_amount = jch.jch_ts_sell_amt;
//             tempLine.ttl_home_amount = jch.jch_home_sell_amt;
//             tempLine.ttl_exchange_rate = jch.jch_ts_sell_ex_rate;
//             tempLine.ttl_gstvat = jch.jch_ts_sell_gst_amt;
//             // 税率
//             tempLine.ttl_gstvat_basis = jch.jch_at_sell_gst_rate_value;
//             tempLine.ttl_gstvat_tax_id = jch.jch_at_sell_gst_rate;

//             tempLine.ttl_withholding_tax = jch.jch_aw_sell_wht_rate;
//             tempLine.ttl_unit_price = jch.jch_sell_rated;
//             tempLine.ttl_govt_charge_code = jch.jch_sell_govt_charge_code;
//             tempLine.ttl_tax_date = jch.jch_sell_tax_date;
//             tempLine.ttl_gb_tax_branch = jch.jch_gb_sell_tax_branch;
//             tempLine.ttl_invoice_exchange = jch.jch_sell_invoice_exchange;
//             tempLine.ttl_home_invoice_amount = jch.jch_sell_home_invoice_amount;
//             tempLine.ttl_invoice_currency = jch.jch_sell_invoice_currency;
//         }
//         else
//         {
//             // AP: JCH 存正数，写入 temp 时取负
//             tempLine.ttl_ts_amount = -(jch.jch_ts_cost_amt ?? 0);
//             tempLine.ttl_home_amount = -(jch.jch_home_cost_amt ?? 0);
//             tempLine.ttl_exchange_rate = jch.jch_ts_cost_ex_rate;
//             // 税金 （负）
//             tempLine.ttl_gstvat = -(jch.jch_ts_cost_gst_amt ?? 0);
//             // 税率 (正)
//             tempLine.ttl_gstvat_basis = jch.jch_at_cost_gst_rate_value;
//             tempLine.ttl_gstvat_tax_id = jch.jch_at_cost_gst_rate;

//             tempLine.ttl_withholding_tax = jch.jch_aw_cost_wht_rate;
//             tempLine.ttl_unit_price = -(jch.jch_cost_rated ?? 0);
//             tempLine.ttl_govt_charge_code = jch.jch_cost_govt_charge_code;
//             tempLine.ttl_tax_date = jch.jch_cost_tax_date;
//             tempLine.ttl_gb_tax_branch = jch.jch_gb_cost_tax_branch;
//             tempLine.ttl_invoice_exchange = jch.jch_cost_invoice_exchange;
//             tempLine.ttl_home_invoice_amount = -(jch.jch_cost_home_invoice_amount ?? 0);
//             tempLine.ttl_invoice_currency = jch.jch_cost_invoice_currency;
//         }
//     }

//     #endregion

//     #region Inner Types

//     //历史可复用草稿映射
//     private class DraftContext
//     {
//         public string UserBranchPk { get; set; }
//         public string HomeCurrency { get; set; }
//         public List<JCH_JOB_CHARGE> JobCharges { get; set; } = new();
//         public List<JOB_JOB> Jobs { get; set; } = new();
//         public SHP_SHIPMENT Shipment { get; set; }
//         public string ShipmentNo { get; set; }
//         public List<TTL_TEMP_LINES> ExistingDrafts { get; set; } = new();
//         public List<string> AllExistingInvoiceNos { get; set; } = new();

//         // /// <summary>
//         // /// AP consolidated_invoice_ref 已有号码列表，用于生成下一个 AP 号码
//         // /// </summary>
//         // public List<string> AllExistingConsolidatedInvoiceRefs { get; set; } = new();

//         // 新增：历史未post草稿，按 LineType + BillingParty 映射到 ttl_temp_number
//         //public Dictionary<DraftGroupKey, string> ReusableDraftNumbers { get; set; } = new();
//     }

//     //private record DraftGroupKey(string BillingParty, string Currency, string LineType);
//     //20260424修改逻辑，分组条件变为：BillingParty+ LineType
//     private record DraftGroupKey(string BillingParty, string LineType);

//     //构建“可复用历史草稿号”
//     private async Task<Dictionary<DraftGroupKey, string>> GetReusableDraftNumbersAsync(
//         string shipmentPk,
//         string userBranchPk)
//     {
//         var allShpJobPks = await _jobJobRepository.GetAll()
//             .Where(x => x.job_parent_id == shipmentPk
//                         && x.job_parent_table_code == "SHP"
//                         && x.job_is_active == 1)
//             .Select(x => x.pk)
//             .ToListAsync();

//         var existingDrafts = await _tempLinesRepository.GetAll()
//             .Where(x => allShpJobPks.Contains(x.ttl_job)
//                         && x.ttl_branch == userBranchPk
//                         && x.ttl_is_cancelled == 0
//                         && !string.IsNullOrWhiteSpace(x.job_charge_pk))
//             .ToListAsync();

//         if (!existingDrafts.Any())
//             return new Dictionary<DraftGroupKey, string>();

//         var chargePks = existingDrafts
//             .Select(x => x.job_charge_pk)
//             .Distinct()
//             .ToList();

//         var relatedCharges = await _jchJobChargeRepository.GetAll()
//             .Where(x => chargePks.Contains(x.pk))
//             .ToListAsync();

//         var chargeMap = relatedCharges.ToDictionary(x => x.pk, x => x);

//         // 只保留未post（jch_is_locked != 2）的历史草稿
//         var reusableDrafts = existingDrafts
//             .Where(x => !string.IsNullOrWhiteSpace(x.ttl_temp_number))
//             .Select(x =>
//             {
//                 chargeMap.TryGetValue(x.job_charge_pk, out var charge);
//                 return new { Draft = x, Charge = charge };
//             })
//             .Where(x => x.Charge != null && x.Charge.jch_is_locked != 2)
//             .GroupBy(x => new DraftGroupKey(
//                 BillingParty: x.Draft.ttl_billing_party,
//                 LineType: x.Draft.ttl_line_type
//             ))
//             .ToDictionary(
//                 g => g.Key,
//                 g => g
//                     .OrderBy(x => x.Draft.ttl_sequence)
//                     .ThenBy(x => x.Draft.pk)
//                     .Select(x => x.Draft.ttl_temp_number)
//                     .First()
//             );

//         return reusableDrafts;
//     }

//     #endregion

//     #endregion

//     /// <summary>
//     /// 作废正式账单（Credit Note 方式）：
//     /// 标记原始记录作废，同时创建 tth_type="CRD" 的贷项通知单（负金额）来冲销原始发票。
//     /// </summary>
//     /// <param name="invoiceNos">正式账单号，支持多个</param>
//     /// <returns></returns>
//     public async Task<JsonResponse> VoidPostedInvoiceAsync(List<string> invoiceNos)
//     {
//         if (invoiceNos == null || invoiceNos.Count == 0)
//             throw new AppException(L("InvoiceNoCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;

//         // 清洗入参
//         var invoiceNoList = invoiceNos
//             .Where(x => !string.IsNullOrWhiteSpace(x))
//             .Select(x => x.Trim())
//             .Distinct()
//             .ToList();

//         if (invoiceNoList.Count == 0)
//             throw new AppException(L("InvoiceNoCannotBeEmpty"));

//         // 1. 查询正式账单表头（支持 AR 的 INV 和 AP 的 BILL）
//         var allowedTypes = new[] { "INV", "BILL" };
//         var headers = await _tthTransactionHeaderRepository.GetAll()
//             .Where(x =>
//                 invoiceNoList.Contains(x.tth_number) &&
//                 x.tth_branch == userBranchPk &&
//                 allowedTypes.Contains(x.tth_type) &&
//                 x.tth_is_cancelled == 0)
//             .ToListAsync();

//         if (headers.Count == 0)
//             return new JsonResponse();

//         var headerPks = headers.Select(x => x.pk).Distinct().ToList();

//         // 2. 查询正式账单表体行
//         var lines = await _ttlTransactionLinesRepository.GetAll()
//             .Where(x =>
//                 headerPks.Contains(x.ttl_tth) &&
//                 x.ttl_is_cancelled == 0)
//             .ToListAsync();

//         // 3. 查询草稿账单行（TTL_TEMP_LINES）
//         var tempLines = await _tempLinesRepository.GetAll()
//             .Where(x =>
//                 invoiceNoList.Contains(x.ttl_temp_number) &&
//                 x.ttl_branch == userBranchPk &&
//                 x.ttl_is_cancelled == 0)
//             .ToListAsync();

//         // 4. 一次性查出所有需要解锁的 charge（使用 tempLines 中的 job_charge_pk）
//         var jobChargePks = tempLines
//             .Where(x => !string.IsNullOrWhiteSpace(x.job_charge_pk))
//             .Select(x => x.job_charge_pk)
//             .Distinct()
//             .ToList();

//         var charges = jobChargePks.Count == 0
//             ? new List<JCH_JOB_CHARGE>()
//             : await _jchJobChargeRepository.GetAll()
//                 .Where(x => jobChargePks.Contains(x.pk))
//                 .ToListAsync();

//         var chargeDict = charges.ToDictionary(x => x.pk, x => x);

//         // 5. 通过 tempLines 找到关联的 job，再找到 shipment，用于生成 Credit Note 号码
//         var jobPks = tempLines.Select(x => x.ttl_job).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
//         var jobs = jobPks.Count == 0
//             ? new List<JOB_JOB>()
//             : await _jobJobRepository.GetAll()
//                 .Where(x => jobPks.Contains(x.pk) && x.job_parent_table_code == "SHP" && x.job_is_active == 1)
//                 .ToListAsync();

//         // 按 shipment PK 缓存已有号码列表，避免同一 shipment 多次查库，且 GenerateNextTempNumber 会自动维护列表
//         var shipmentInvoiceNosCache = new Dictionary<string, List<string>>();
//         var shipmentNoCache = new Dictionary<string, string>();

//         var now = DateTime.Now.ToString("yyyy-MM-dd");

//         // 6. 逐个账单号处理
//         foreach (var invoiceNo in invoiceNoList)
//         {
//             var header = headers.FirstOrDefault(x => x.tth_number == invoiceNo);
//             if (header == null)
//                 continue;

//             var currentLines = lines
//                 .Where(x => x.ttl_tth == header.pk)
//                 .ToList();

//             // 校验是否已有核销/匹配：用绝对值比较，兼容 AR（正数）和 AP（负数）
//             if (Math.Abs(header.tth_outstanding_amount ?? 0) < Math.Abs(header.tth_home_total ?? 0))
//             {
//                 throw new AppException(L("CannotVoidMatchedInvoice"));
//             }

//             var currentTempLines = tempLines
//                 .Where(x => x.ttl_temp_number == invoiceNo)
//                 .ToList();

//             // 6a. 标记原始记录作废
//             header.tth_is_cancelled = 1;
//             await _tthTransactionHeaderRepository.UpdateAsync(header);

//             foreach (var line in currentLines)
//             {
//                 line.ttl_is_cancelled = 1;
//                 await _ttlTransactionLinesRepository.UpdateAsync(line);
//             }

//             foreach (var tempLine in currentTempLines)
//             {
//                 tempLine.ttl_is_cancelled = 1;
//                 await _tempLinesRepository.UpdateAsync(tempLine);
//             }

//             // 6b. 生成 Credit Note 新号码
//             var job = jobs.FirstOrDefault(x => x.pk == header.tth_job)
//                       ?? jobs.FirstOrDefault(x => currentTempLines.Any(t => t.ttl_job == x.pk));
//             if (job == null)
//                 throw new AppException(L("ShipmentNotFound"));

//             var shipmentPk = job.job_parent_id;
//             if (!shipmentNoCache.TryGetValue(shipmentPk, out var shipmentNo))
//             {
//                 var shipment = await _shpShipmentRepository.FirstOrDefaultAsync(x => x.pk == shipmentPk);
//                 if (shipment == null || string.IsNullOrWhiteSpace(shipment.shp_consign_no))
//                     throw new AppException(L("ShipmentConsignNoNotFound"));
//                 shipmentNo = shipment.shp_consign_no;
//                 shipmentNoCache[shipmentPk] = shipmentNo;
//             }

//             if (!shipmentInvoiceNosCache.TryGetValue(shipmentPk, out var allExistingInvoiceNos))
//             {
//                 allExistingInvoiceNos = await GetAllExistingInvoiceNosAsync(shipmentPk, userBranchPk);
//                 shipmentInvoiceNosCache[shipmentPk] = allExistingInvoiceNos;
//             }

//             var creditNoteNumber = GenerateNextTempNumber(shipmentNo, allExistingInvoiceNos);

//             // 6c. 创建新 TTH_TRANSACTION_HEADER (CRD)
//             // GST 和 WHT 从行级别汇总取负，避免 header 与行不一致
//             var crdGstAmount = -(currentLines.Sum(x => x.ttl_gstvat ?? 0));
//             var crdWithholdingTax = -(currentLines.Sum(x => x.ttl_withholding_tax ?? 0));

//             var crdHeaderPk = Guid.NewGuid().ToString();
//             var crdHeader = new TTH_TRANSACTION_HEADER
//             {
//                 pk = crdHeaderPk,
//                 tth_number = creditNoteNumber,
//                 tth_job_number = header.tth_job_number,
//                 tth_ledger = header.tth_ledger,
//                 tth_type = "CRD",
//                 tth_sub_type = header.tth_sub_type,
//                 tth_desc = $"Credit Note for {header.tth_number}",
//                 tth_invoice_date = now,
//                 tth_due_date = now,
//                 tth_invoice_amount = -(header.tth_invoice_amount ?? 0),
//                 tth_gst_amount = crdGstAmount,
//                 tth_withholding_tax = crdWithholdingTax,
//                 tth_ts_total = -(header.tth_ts_total ?? 0),
//                 tth_home_total = -(header.tth_home_total ?? 0),
//                 tth_ts_currency = header.tth_ts_currency,
//                 tth_exchange_rate = header.tth_exchange_rate,
//                 tth_post_date = now,
//                 tth_ts_outstanding_amount = -(header.tth_ts_total ?? 0),
//                 tth_outstanding_amount = -(header.tth_home_total ?? 0),
//                 tth_billing_party = header.tth_billing_party,
//                 tth_invoice_address = header.tth_invoice_address,
//                 tth_invoice_contact = header.tth_invoice_contact,
//                 tth_job = header.tth_job,
//                 tth_branch = header.tth_branch,
//                 tth_company = header.tth_company,
//                 tth_department = header.tth_department,
//                 tth_is_cancelled = 0,
//                 tth_reference = header.tth_number,
//                 tth_invoice_term = header.tth_invoice_term,
//                 tth_invoice_term_days = header.tth_invoice_term_days,
//                 tth_invoice_statement = header.tth_invoice_statement,
//                 tth_gb_tax_branch = header.tth_gb_tax_branch,
//                 tth_create_branch = header.tth_create_branch,
//                 tth_create_department = header.tth_create_department,
//             };
//             await _tthTransactionHeaderRepository.InsertAsync(crdHeader);

//             // 6d. 创建新 TTL_TRANSACTION_LINES（负金额）
//             var crdLinePks = new List<string>();
//             foreach (var line in currentLines)
//             {
//                 var crdLinePk = Guid.NewGuid().ToString();
//                 crdLinePks.Add(crdLinePk);
//                 var crdLine = new TTL_TRANSACTION_LINES
//                 {
//                     pk = crdLinePk,
//                     ttl_is_cancelled = 0,
//                     ttl_line_type = line.ttl_line_type,
//                     ttl_sequence = line.ttl_sequence,
//                     ttl_desc = line.ttl_desc,
//                     ttl_gstvat = -(line.ttl_gstvat ?? 0),
//                     ttl_gstvat_basis = -(line.ttl_gstvat_basis ?? 0),
//                     ttl_withholding_tax = -(line.ttl_withholding_tax ?? 0),
//                     ttl_unit_qty = line.ttl_unit_qty,
//                     ttl_unit_price = -(line.ttl_unit_price ?? 0),
//                     ttl_ts_unit_price = -(line.ttl_ts_unit_price ?? 0),
//                     ttl_ts_amount = -(line.ttl_ts_amount ?? 0),
//                     ttl_ts_currency = line.ttl_ts_currency,
//                     ttl_home_amount = -(line.ttl_home_amount ?? 0),
//                     ttl_home_currency = line.ttl_home_currency,
//                     ttl_exchange_rate = line.ttl_exchange_rate,
//                     ttl_post_period = line.ttl_post_period,
//                     ttl_post_date = now,
//                     ttl_reverse_period = line.ttl_reverse_period,
//                     ttl_reverse_date = line.ttl_reverse_date,
//                     ttl_is_final_charge = line.ttl_is_final_charge,
//                     ttl_rev_recognition_type = line.ttl_rev_recognition_type,
//                     ttl_tth = crdHeaderPk,
//                     ttl_job = line.ttl_job,
//                     ttl_charge_code = line.ttl_charge_code,
//                     ttl_company = line.ttl_company,
//                     ttl_department = line.ttl_department,
//                     ttl_branch = line.ttl_branch,
//                     ttl_billing_party = line.ttl_billing_party,
//                     ttl_govt_charge_code = line.ttl_govt_charge_code,
//                     ttl_gstvat_extra = -(line.ttl_gstvat_extra ?? 0),
//                     ttl_tax_date = line.ttl_tax_date,
//                     ttl_gb_tax_branch = line.ttl_gb_tax_branch,
//                     ttl_invoice_exchange = line.ttl_invoice_exchange,
//                     ttl_home_invoice_amount = line.ttl_home_invoice_amount,
//                     ttl_invoice_currency = line.ttl_invoice_currency,
//                 };
//                 await _ttlTransactionLinesRepository.InsertAsync(crdLine);
//             }

//             // 6e. 创建新 TTL_TEMP_LINES（负金额，已标记过账）
//             foreach (var tempLine in currentTempLines)
//             {
//                 var crdTempLine = new TTL_TEMP_LINES
//                 {
//                     pk = Guid.NewGuid().ToString(),
//                     ttl_temp_number = creditNoteNumber,
//                     ttl_is_cancelled = 0,
//                     ttl_line_type = tempLine.ttl_line_type,
//                     ttl_sequence = tempLine.ttl_sequence,
//                     ttl_desc = tempLine.ttl_desc,
//                     ttl_gstvat = -(tempLine.ttl_gstvat ?? 0),
//                     ttl_gstvat_basis = -(tempLine.ttl_gstvat_basis ?? 0),
//                     ttl_withholding_tax = -(tempLine.ttl_withholding_tax ?? 0),
//                     ttl_unit_qty = tempLine.ttl_unit_qty,
//                     ttl_unit_price = -(tempLine.ttl_unit_price ?? 0),
//                     ttl_ts_unit_price = -(tempLine.ttl_ts_unit_price ?? 0),
//                     ttl_ts_amount = -(tempLine.ttl_ts_amount ?? 0),
//                     ttl_ts_currency = tempLine.ttl_ts_currency,
//                     ttl_home_amount = -(tempLine.ttl_home_amount ?? 0),
//                     ttl_home_currency = tempLine.ttl_home_currency,
//                     ttl_exchange_rate = tempLine.ttl_exchange_rate,
//                     ttl_post_date = now,
//                     ttl_is_final_charge = tempLine.ttl_is_final_charge,
//                     ttl_rev_recognition_type = tempLine.ttl_rev_recognition_type,
//                     ttl_tth = crdHeaderPk,
//                     ttl_job = tempLine.ttl_job,
//                     ttl_charge_code = tempLine.ttl_charge_code,
//                     ttl_company = tempLine.ttl_company,
//                     ttl_department = tempLine.ttl_department,
//                     ttl_branch = tempLine.ttl_branch,
//                     ttl_billing_party = tempLine.ttl_billing_party,
//                     ttl_govt_charge_code = tempLine.ttl_govt_charge_code,
//                     ttl_gstvat_extra = -(tempLine.ttl_gstvat_extra ?? 0),
//                     ttl_tax_date = tempLine.ttl_tax_date,
//                     ttl_gb_tax_branch = tempLine.ttl_gb_tax_branch,
//                     ttl_unit = tempLine.ttl_unit,
//                     ttl_invoice_exchange = tempLine.ttl_invoice_exchange,
//                     ttl_home_invoice_amount = tempLine.ttl_home_invoice_amount,
//                     ttl_invoice_currency = tempLine.ttl_invoice_currency,
//                 };
//                 await _tempLinesRepository.InsertAsync(crdTempLine);
//             }

//             // 6f. 标记关联的 charge 为已取消
//             foreach (var tempLine in currentTempLines)
//             {
//                 if (!string.IsNullOrWhiteSpace(tempLine.job_charge_pk)
//                     && chargeDict.TryGetValue(tempLine.job_charge_pk, out var jch)
//                     && jch != null)
//                 {
//                     jch.jch_is_locked = 0; // 已取消
//                     await _jchJobChargeRepository.UpdateAsync(jch);
//                 }
//             }

//             // 6g. 生成 Credit Note 发票文件到 sun
//             await GenerateInvoiceFileAsync(crdHeaderPk, creditNoteNumber, crdLinePks);
//         }

//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 分页查询 Transaction Header（AR/AP）
//     /// </summary>
//     public async Task<TransactionHeaderQueryOutput> QueryTransactionHeaderPage(TransactionHeaderQueryInput input)
//     {
//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var branchPk = userSession.branch_pk;

//         var query = _tthTransactionHeaderRepository.GetAll()
//             .Where(x => x.tth_branch == branchPk);

//         // 账本类型: AR / AP
//         if (!string.IsNullOrWhiteSpace(input.ledger))
//         {
//             query = query.Where(x => x.tth_ledger == input.ledger);
//         }

//         // 发票日期范围（tth_invoice_date 为 string，按字符串比较）
//         if (!string.IsNullOrWhiteSpace(input.invoiceDateFrom))
//         {
//             query = query.Where(x => x.tth_invoice_date != null && x.tth_invoice_date.CompareTo(input.invoiceDateFrom) >= 0);
//         }
//         if (!string.IsNullOrWhiteSpace(input.invoiceDateTo))
//         {
//             query = query.Where(x => x.tth_invoice_date != null && x.tth_invoice_date.CompareTo(input.invoiceDateTo) <= 0);
//         }

//         var totalCount = await query.CountAsync();

//         // 排序：默认按 post date 降序
//         if (!string.IsNullOrWhiteSpace(input.Sorting))
//         {
//             query = query.OrderBy(input.Sorting);
//         }
//         else
//         {
//             query = query.OrderByDescending(x => x.tth_post_date);
//         }

//         var items = await query
//             .Skip(input.SkipCount)
//             .Take(input.MaxResultCount)
//             .ToListAsync();

//         // 关联分支名称
//         var branchPks = items.Select(x => x.tth_branch).Distinct().ToList();
//         var branches = branchPks.Count > 0
//             ? await _sysBranchRepository.GetAll().Where(b => branchPks.Contains(b.pk)).ToListAsync()
//             : new List<SYS_BRANCH>();
//         var branchDict = branches.ToDictionary(x => x.pk, x => x);

//         var dtos = items.Select(x =>
//         {
//             var dto = ObjectMapper.Map<TransactionHeaderDto>(x);
//             branchDict.TryGetValue(x.tth_branch, out var branch);
//             dto.branch_name = branch?.branch_name;
//             return dto;
//         }).ToList();

//         return new TransactionHeaderQueryOutput
//         {
//             TotalCount = totalCount,
//             Items = dtos
//         };
//     }

//     /// <summary>
//     /// 根据发票日期查询汇率（exchange_rate 表）
//     /// InvoiceDate 落在 exrate_start ~ exrate_end 范围内，且匹配 exrate_from / exrate_to，仅返回 is_active=1 的记录
//     /// </summary>
//     public async Task<List<ExchangeRateDtoOutput>> QueryExchangeRateByInvoiceDate(QueryExchangeRateInput input)
//     {
//         if (input == null)
//             throw new AppException(L("Input cannot be empty"));

//         var invoiceDate = input.InvoiceDate.Date;

//         var dp = new Dapper.DynamicParameters();
//         dp.Add("ExrateFrom", input.ExrateFrom?.Trim());
//         dp.Add("ExrateTo", input.ExrateTo?.Trim());
//         dp.Add("InvoiceDate", invoiceDate);

//         var query = @"
// SELECT
//     e.pk,
//     e.is_active,
//     e.exrate_type,
//     e.exrate_start,
//     e.exrate_end,
//     e.exrate_currency,
//     e.exrate_sys_company,
//     e.exrate_org_header,
//     e.exrate_buy_rate,
//     e.exrate_sell_rate,
//     e.exrate_is_system,
//     e.create_user,
//     e.last_modify_user,
//     e.exrate_from,
//     e.exrate_to
// FROM [dbo].[exchange_rate] e
// WHERE
//     e.is_active = 1
//     AND CAST(e.exrate_start AS date) <= @InvoiceDate
//     AND CAST(e.exrate_end AS date) >= @InvoiceDate
//     AND LTRIM(RTRIM(e.exrate_from)) = @ExrateFrom
//     AND LTRIM(RTRIM(e.exrate_to)) = @ExrateTo";

//         var result = await _appSqlServerRepository.QueryAsync<ExchangeRateDtoOutput>(query, dp);
//         return result?.ToList() ?? new List<ExchangeRateDtoOutput>();
//     }

//     /// <summary>
//     /// 根据 AP/AR 付款条款计算到期日：invoiceDate + 付款天数，查不到则返回 invoiceDate
//     /// </summary>
//     private async Task<string> CalculateDueDateAsync(string ledger, string billingParty, string invoiceDate, string companyCode)
//     {
//         if (string.IsNullOrWhiteSpace(billingParty) || string.IsNullOrWhiteSpace(invoiceDate))
//             return invoiceDate;

//         if (!DateTime.TryParse(invoiceDate, out var invDate))
//             return invoiceDate;

//         int? termDays = null;

//         // 通过 billingParty 查找 org_header（优先匹配 org_code，其次 org_full_name）
//         var orgHeader = await _orgHeaderRepository.GetAllReadonly()
//             .FirstOrDefaultAsync(x => x.org_code == billingParty)
//             ?? await _orgHeaderRepository.GetAllReadonly()
//                 .FirstOrDefaultAsync(x => x.org_full_name == billingParty);

//         if (orgHeader == null)
//             return invoiceDate;

//         if (ledger == "AP")
//         {
//             // AP: 从 org_detail 取 ap_payment_term_days
//             var orgDetail = await _orgDetailRepository.GetAllReadonly()
//                 .FirstOrDefaultAsync(x =>
//                     x.org_header == orgHeader.pk
//                     && x.is_active == 1
//                     && x.system_company == companyCode);

//             termDays = orgDetail?.ap_payment_term_days;
//         }
//         else if (ledger == "AR")
//         {
//             // AR: 从 org_ar_terms 取 ar_invoice_days
//             var orgDetail = await _orgDetailRepository.GetAllReadonly()
//                 .FirstOrDefaultAsync(x =>
//                     x.org_header == orgHeader.pk
//                     && x.is_active == 1
//                     && x.system_company == companyCode);

//             if (orgDetail != null)
//             {
//                 var arTerm = await _orgArTermsRepository.GetAllReadonly()
//                     .FirstOrDefaultAsync(x =>
//                         x.org_detail == orgDetail.pk
//                         && x.is_active == 1);

//                 if (arTerm != null && int.TryParse(arTerm.ar_invoice_days, out var days))
//                 {
//                     termDays = days;
//                 }
//             }
//         }

//         if (termDays.HasValue && termDays.Value > 0)
//         {
//             return invDate.AddDays(termDays.Value).ToString("yyyy-MM-dd");
//         }

//         return invoiceDate;
//     }
// }
