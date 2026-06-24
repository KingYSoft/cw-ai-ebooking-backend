// using Abp.Application.Services.Dto;
// using Facade;
// using Facade.Core.Web;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.Consol.Billing.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Reflection;
// using System.Threading.Tasks;
// using SjcEBooking.Application.Pdf;
// using SjcEBooking.Application.Pdf.Dto;

// namespace SjcEBooking.Application.Consol.Billing
// {
//     /// <summary>
//     /// Consol 账单 应用服务实现
//     /// 注意: JCH_CON_CHARGE.jch_job 字段在本模块中保存的是 CON_CONSOL.pk
//     ///       CON_TEMP_LINES.ttl_job 字段同样保存 CON_CONSOL.pk
//     /// </summary>
//     public class ConBillingApplication : SjcEBookingApplicationBase, IConBillingApplication
//     {
//         private readonly IJchConChargeRepository _jchConChargeRepository;
//         private readonly IConTempLinesRepository _conTempLinesRepository;
//         private readonly IConConsolRepository _conConsolRepository;
//         private readonly IConCostRepository _conCostRepository;
//         private readonly ITthTransactionHeaderRepository _tthTransactionHeaderRepository;
//         private readonly ITtlTransactionLinesRepository _ttlTransactionLinesRepository;
//         private readonly ISysBranchRepository _sysBranchRepository;
//         private readonly ISessionManager _sessionManager;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IPdfApplication _pdfApplication;
//         private readonly ICslConShipRepository _cslConShipRepository;
//         private readonly IShpShipmentRepository _shpShipmentRepository;
//         private readonly IJobJobRepository _jobJobRepository;
//         public ConBillingApplication(
//             IJchConChargeRepository jchConChargeRepository,
//             IConTempLinesRepository conTempLinesRepository,
//             IConConsolRepository conConsolRepository,
//             IConCostRepository conCostRepository,
//             ITthTransactionHeaderRepository tthTransactionHeaderRepository,
//             ITtlTransactionLinesRepository ttlTransactionLinesRepository,
//             ISysBranchRepository sysBranchRepository,
//             ISessionManager sessionManager,
//             IAppSqlServerRepository appSqlServerRepository,
//             IPdfApplication pdfApplication,
//             ICslConShipRepository cslConShipRepository,
//             IShpShipmentRepository shpShipmentRepository,
//             IJobJobRepository jobJobRepository)
//         {
//             _jchConChargeRepository = jchConChargeRepository;
//             _conTempLinesRepository = conTempLinesRepository;
//             _conConsolRepository = conConsolRepository;
//             _conCostRepository = conCostRepository;
//             _tthTransactionHeaderRepository = tthTransactionHeaderRepository;
//             _ttlTransactionLinesRepository = ttlTransactionLinesRepository;
//             _sysBranchRepository = sysBranchRepository;
//             _sessionManager = sessionManager;
//             _appSqlServerRepository = appSqlServerRepository;
//             _pdfApplication = pdfApplication;
//             _cslConShipRepository = cslConShipRepository;
//             _shpShipmentRepository = shpShipmentRepository;
//             _jobJobRepository = jobJobRepository;
//         }

//         #region 费用 CRUD + 查询

//         /// <summary>
//         /// 分页查询 Consol 关联的应收应付费用
//         /// </summary>
//         public async Task<ConBillingQueryPageOutput> QueryMatchingchargeLine(ConBillingQueryInput input)
//         {
//             if (string.IsNullOrWhiteSpace(input.conPk))
//                 throw new AppException(L("ConPkCannotBeEmpty"));

//             if (string.IsNullOrWhiteSpace(input.chargeType))
//                 throw new AppException(L("ChargeTypeCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;

//             var query = _jchConChargeRepository.GetAll()
//                 .Where(x => x.jch_line_type == input.chargeType
//                             && x.jch_branch == userBranchPk
//                             && x.jch_job == input.conPk);

//             var totalCount = await query.CountAsync();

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

//             var branchPks = items.Select(x => x.jch_branch).Distinct().ToList();
//             var branches = new List<SYS_BRANCH>();
//             if (branchPks.Count > 0)
//             {
//                 branches = await _sysBranchRepository.GetAll()
//                     .Where(b => branchPks.Contains(b.pk))
//                     .ToListAsync();
//             }

//             // 查询关联的草稿发票号
//             var itemPks = items.Select(x => x.pk).ToList();
//             var draftInvoiceMap = await _conTempLinesRepository.GetAll()
//                 .Where(x => itemPks.Contains(x.job_charge_pk) && x.ttl_is_cancelled == 0)
//                 .Select(x => new { x.job_charge_pk, x.ttl_temp_number, x.ttl_consolidated_invoice_ref, x.ttl_home_invoice_amount })
//                 .ToListAsync();

//             var invoiceDict = draftInvoiceMap
//                 .GroupBy(x => x.job_charge_pk)
//                 .ToDictionary(g => g.Key, g => g.First().ttl_temp_number);
//             var consolidatedRefDict = draftInvoiceMap
//                 .Where(x => !string.IsNullOrWhiteSpace(x.ttl_consolidated_invoice_ref))
//                 .GroupBy(x => x.job_charge_pk)
//                 .ToDictionary(g => g.Key, g => g.First().ttl_consolidated_invoice_ref);
//             var invoiceHomeAmountDict = draftInvoiceMap
//                 .Where(x => x.ttl_home_invoice_amount.HasValue)
//                 .GroupBy(x => x.job_charge_pk)
//                 .ToDictionary(g => g.Key, g => g.First().ttl_home_invoice_amount);

//             // 子表: 一次性按 jch.pk 拉所有 CON_COST
//             var costItems = await _conCostRepository.GetAll()
//                 .Where(x => itemPks.Contains(x.consol_cost_owner) && x.is_cancelled == 0)
//                 .ToListAsync();
//             var costDict = costItems
//                 .GroupBy(x => x.consol_cost_owner)
//                 .ToDictionary(g => g.Key, g => g.Select(c => ObjectMapper.Map<ConCostDtoOutput>(c)).ToList());

//             var dtos = items.Select(x =>
//             {
//                 var dto = ObjectMapper.Map<ConBillingQueryPageDto>(x);
//                 dto.branch_code = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.code;
//                 dto.branch_name = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.branch_name;
//                 invoiceDict.TryGetValue(x.pk, out var invoiceNo);
//                 dto.invoice_no = invoiceNo;
//                 consolidatedRefDict.TryGetValue(x.pk, out var consolidatedRef);
//                 dto.consolidated_invoice_ref = consolidatedRef;
//                 invoiceHomeAmountDict.TryGetValue(x.pk, out var invoiceHomeAmount);
//                 dto.invoice_home_amount = invoiceHomeAmount;
//                 dto.cost_items = costDict.TryGetValue(x.pk, out var costs) ? costs : new List<ConCostDtoOutput>();
//                 return dto;
//             }).ToList();

//             return new ConBillingQueryPageOutput
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         /// <summary>
//         /// 创建或修改费用 (有 pk 修改, 无 pk 新增, 前端没传的逻辑删除, 已锁定跳过)
//         /// </summary>
//         public async Task<ConBillingCreateOrUpdateOutput> CreateOrUpdate(ConBillingCreateInput input)
//         {
//             if (string.IsNullOrWhiteSpace(input?.con_pk))
//                 throw new AppException(L("ConPkCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;
//             var changeLogs = new List<ConChargeChangeLog>();

//             // 验证 consol 存在
//             var consol = await _conConsolRepository.FirstOrDefaultAsync(x => x.pk == input.con_pk);
//             if (consol == null)
//                 throw new AppException(L("ConsolNotFound"));

//             // 该 consol 下当前 branch 已有的 charge
//             var existingCharges = await _jchConChargeRepository.GetAll()
//                 .Where(x => x.jch_job == input.con_pk && x.jch_branch == userBranchPk)
//                 .ToListAsync();

//             var existingDict = existingCharges.ToDictionary(x => x.pk);

//             // 前端传入的 pk 集合
//             var inputPkSet = new HashSet<string>();
//             if (input.charges != null)
//             {
//                 foreach (var charge in input.charges)
//                 {
//                     if (!string.IsNullOrWhiteSpace(charge.pk))
//                         inputPkSet.Add(charge.pk);
//                 }
//             }

//             // 验证每条 charge 的必填字段
//             if (input.charges != null)
//             {
//                 foreach (var charge in input.charges)
//                 {
//                     if (string.IsNullOrWhiteSpace(charge.jch_line_type) ||
//                         (charge.jch_line_type != "AR" && charge.jch_line_type != "AP"))
//                         throw new AppException(L("ChargeLineTypeMustBeARorAP"));

//                     if (charge.jch_line_type == "AR")
//                     {
//                         if (string.IsNullOrWhiteSpace(charge.jch_sell_account))
//                             throw new AppException(L("ARSellAccountRequired"));
//                         if (string.IsNullOrWhiteSpace(charge.jch_sell_currency))
//                             throw new AppException(L("ARSellCurrencyRequired"));
//                     }
//                     else
//                     {
//                         if (string.IsNullOrWhiteSpace(charge.jch_cost_account))
//                             throw new AppException(L("APCostAccountRequired"));
//                         if (string.IsNullOrWhiteSpace(charge.jch_cost_currency))
//                             throw new AppException(L("APCostCurrencyRequired"));
//                     }

//                     if (!string.IsNullOrWhiteSpace(charge.pk) && existingDict.TryGetValue(charge.pk, out var existing))
//                     {
//                         if (existing.jch_is_locked >= 1) continue;
//                         if (existing.jch_branch != userBranchPk)
//                             throw new AppException(L("BranchMismatch"));
//                     }
//                 }
//             }

//             // 处理删除 (数据库有但前端没传)
//             var allExistingPks = existingCharges.Select(x => x.pk).ToList();
//             var chargesWithDraft = new HashSet<string>(
//                 await _conTempLinesRepository.GetAll()
//                     .Where(x => allExistingPks.Contains(x.job_charge_pk) && x.ttl_is_cancelled == 0)
//                     .Select(x => x.job_charge_pk)
//                     .ToListAsync());

//             foreach (var existingCharge in existingCharges)
//             {
//                 if (!inputPkSet.Contains(existingCharge.pk))
//                 {
//                     if (existingCharge.jch_is_locked >= 1) continue;
//                     if (chargesWithDraft.Contains(existingCharge.pk))
//                         throw new AppException(L("CannotDeleteChargesWithInvoice"));
//                     if (existingCharge.jch_branch != userBranchPk)
//                         throw new AppException(L("BranchMismatch"));

//                     await _jchConChargeRepository.DeleteAsync(existingCharge);

//                     changeLogs.Add(new ConChargeChangeLog
//                     {
//                         Pk = existingCharge.pk,
//                         Action = "Delete",
//                         Changes = new List<ConFieldChangeRecord>()
//                     });
//                 }
//             }

//             // 新增 / 修改
//             if (input.charges != null)
//             {
//                 foreach (var charge in input.charges)
//                 {
//                     string chargePk;
//                     if (string.IsNullOrWhiteSpace(charge.pk))
//                     {
//                         // 新增主表
//                         charge.jch_job = input.con_pk;
//                         var entity = ObjectMapper.Map<JCH_CON_CHARGE>(charge);
//                         entity.jch_branch = userBranchPk;
//                         entity.jch_job = input.con_pk;
//                         entity.pk = Guid.NewGuid().ToString();
//                         await _jchConChargeRepository.InsertAsync(entity);
//                         chargePk = entity.pk;

//                         changeLogs.Add(new ConChargeChangeLog
//                         {
//                             Pk = entity.pk,
//                             Action = "Create",
//                             Changes = new List<ConFieldChangeRecord>()
//                         });
//                     }
//                     else if (existingDict.TryGetValue(charge.pk, out var oldEntity))
//                     {
//                         if (oldEntity.jch_is_locked >= 1) continue;

//                         var changes = CompareFields(oldEntity, charge);

//                         var originalPk = oldEntity.pk;
//                         var originalId = oldEntity.Id;
//                         var originalJob = oldEntity.jch_job;
//                         var originalBranch = oldEntity.jch_branch;
//                         var originalDepartment = oldEntity.jch_department;
//                         var originalCompany = oldEntity.jch_company;

//                         ObjectMapper.Map(charge, oldEntity);

//                         oldEntity.pk = originalPk;
//                         oldEntity.Id = originalId;
//                         oldEntity.jch_job = originalJob;
//                         oldEntity.jch_branch = originalBranch;
//                         oldEntity.jch_department = originalDepartment;
//                         oldEntity.jch_company = originalCompany;

//                         await _jchConChargeRepository.UpdateAsync(oldEntity);
//                         chargePk = oldEntity.pk;

//                         changeLogs.Add(new ConChargeChangeLog
//                         {
//                             Pk = oldEntity.pk,
//                             Action = "Update",
//                             Changes = changes
//                         });
//                     }
//                     else
//                     {
//                         continue;
//                     }

//                     // 子表 cost_items 增量保存
//                     await SaveCostItemsAsync(chargePk, charge.cost_items, input.con_pk, userBranchPk);
//                 }
//             }

//             return new ConBillingCreateOrUpdateOutput { ChangeLogs = changeLogs };
//         }

//         /// <summary>
//         /// 子表 CON_COST 增量保存:
//         /// - 数据库有但前端没传的 -> 作废 (is_cancelled=1)
//         /// - 有 pk 的 -> 修改
//         /// - 无 pk 的 -> 新增, consol_cost_owner = chargePk
//         /// </summary>
//         private async Task SaveCostItemsAsync(
//             string chargePk,
//             List<ConCostCreateUpdateDtoInput> inputCosts,
//             string conPk,
//             string userBranchPk)
//         {
//             var existingCosts = await _conCostRepository.GetAll()
//                 .Where(x => x.consol_cost_owner == chargePk && x.is_cancelled == 0)
//                 .ToListAsync();

//             var existingCostDict = existingCosts.ToDictionary(x => x.pk);

//             var inputPkSet = new HashSet<string>();
//             if (inputCosts != null)
//             {
//                 foreach (var c in inputCosts)
//                 {
//                     if (!string.IsNullOrWhiteSpace(c.pk)) inputPkSet.Add(c.pk);
//                 }
//             }

//             // 作废未传的
//             foreach (var oldCost in existingCosts)
//             {
//                 if (!inputPkSet.Contains(oldCost.pk))
//                 {
//                     oldCost.is_cancelled = 1;
//                     await _conCostRepository.UpdateAsync(oldCost);
//                 }
//             }

//             if (inputCosts == null) return;

//             foreach (var c in inputCosts)
//             {
//                 if (string.IsNullOrWhiteSpace(c.pk))
//                 {
//                     // 新增
//                     var entity = ObjectMapper.Map<CON_COST>(c);
//                     entity.pk = Guid.NewGuid().ToString();
//                     entity.consol_cost_owner = chargePk;
//                     entity.con_pk = conPk;
//                     entity.parent_table = "SHP";
//                     entity.sys_branch = userBranchPk;
//                     entity.is_cancelled = 0;
//                     await _conCostRepository.InsertAsync(entity);
//                 }
//                 else if (existingCostDict.TryGetValue(c.pk, out var oldCost))
//                 {
//                     // 修改
//                     var originalPk = oldCost.pk;
//                     var originalId = oldCost.Id;
//                     var originalOwner = oldCost.consol_cost_owner;
//                     var originalConPk = oldCost.con_pk;

//                     ObjectMapper.Map(c, oldCost);

//                     oldCost.pk = originalPk;
//                     oldCost.Id = originalId;
//                     oldCost.consol_cost_owner = originalOwner;
//                     oldCost.con_pk = originalConPk;
//                     await _conCostRepository.UpdateAsync(oldCost);
//                 }
//             }
//         }

//         /// <summary>
//         /// 批量删除费用 (有草稿关联的抛异常)
//         /// </summary>
//         public async Task<JsonResponse> Delete(List<string> ids)
//         {
//             if (ids == null || ids.Count == 0)
//                 throw new AppException(L("IdsCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;

//             var charges = await _jchConChargeRepository.GetAll()
//                 .Where(x => ids.Contains(x.pk) && x.jch_branch == userBranchPk)
//                 .ToListAsync();

//             if (charges.Count == 0)
//                 throw new AppException(L("RecordsNotFound"));

//             // 已锁定的不允许删
//             if (charges.Any(x => x.jch_is_locked >= 1))
//                 throw new AppException(L("CannotDeleteLockedCharges"));

//             // 有未作废草稿关联的不允许删
//             var chargePks = charges.Select(x => x.pk).ToList();
//             var hasDraft = await _conTempLinesRepository.GetAll()
//                 .AnyAsync(x => chargePks.Contains(x.job_charge_pk) && x.ttl_is_cancelled == 0);
//             if (hasDraft)
//                 throw new AppException(L("CannotDeleteChargesWithInvoice"));

//             foreach (var charge in charges)
//             {
//                 await _jchConChargeRepository.DeleteAsync(charge);
//             }

//             // 级联作废子表
//             var allChargePks = charges.Select(x => x.pk).ToList();
//             var childCosts = await _conCostRepository.GetAll()
//                 .Where(x => allChargePks.Contains(x.consol_cost_owner) && x.is_cancelled == 0)
//                 .ToListAsync();
//             foreach (var c in childCosts)
//             {
//                 c.is_cancelled = 1;
//                 await _conCostRepository.UpdateAsync(c);
//             }

//             return new JsonResponse();
//         }

//         #endregion

//         #region 草稿发票流程

//         /// <summary>
//         /// 生成草稿发票 (按 BillingParty + LineType 分组)
//         /// </summary>
//         public async Task<JsonResponse> GenerateDraftInvoice(ConGenerateDraftInput input)
//         {
//             var pks = input?.pks;
//             if (pks == null || pks.Count == 0)
//                 throw new AppException(L("PksCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;
//             var homeCurrency = userSession.home_currency;

//             // 1. 找到 charge
//             var jchCharges = await _jchConChargeRepository.GetAll()
//                 .Where(x => pks.Contains(x.pk) && x.jch_branch == userBranchPk)
//                 .ToListAsync();

//             if (jchCharges.Count == 0)
//                 throw new AppException(L("RecordsNotFound"));

//             var lockedRecords = jchCharges.Where(x => x.jch_is_locked >= 1).ToList();
//             if (lockedRecords.Count > 0)
//             {
//                 var lockedPks = string.Join(", ", lockedRecords.Select(x => x.pk));
//                 throw new AppException(L($"RecordsAlreadyLocked: {lockedPks}"));
//             }

//             // 2. 找到关联的 consol (jch_job 在本模块存的是 con_pk)
//             var conPks = jchCharges.Select(x => x.jch_job).Distinct().ToList();

//             var consols = await _conConsolRepository.GetAll()
//                 .Where(x => conPks.Contains(x.pk))
//                 .ToListAsync();

//             if (consols.Count == 0)
//                 return new JsonResponse();

//             // 取第一个 consol 的 unique_consign_ref 作为发票号前缀
//             var consol = consols.First();
//             var consignNo = consol.con_unique_consign_ref;
//             if (string.IsNullOrWhiteSpace(consignNo))
//                 throw new AppException(L("ConsignRefNotFound"));

//             // 3. 查询该 consol 下已有发票号 (用于计算下一个字母后缀)
//             var allExistingInvoiceNos = await _conTempLinesRepository.GetAll()
//                 .Where(x => conPks.Contains(x.ttl_job) && x.ttl_branch == userBranchPk)
//                 .Select(x => x.ttl_temp_number)
//                 .Distinct()
//                 .ToListAsync();

//             // 4. 已有的未过账草稿
//             var existingDrafts = await _conTempLinesRepository.GetAll()
//                 .Where(x => conPks.Contains(x.ttl_job)
//                             && x.ttl_branch == userBranchPk
//                             && x.ttl_is_cancelled == 0
//                             && x.ttl_post_date == null)
//                 .ToListAsync();

//             var existingChargePks = new HashSet<string>(
//                 existingDrafts
//                     .Where(d => !string.IsNullOrWhiteSpace(d.job_charge_pk))
//                     .Select(d => d.job_charge_pk.Trim()));

//             var newCharges = jchCharges.Where(x => !existingChargePks.Contains(x.pk)).ToList();
//             if (newCharges.Count == 0)
//                 return new JsonResponse();

//             // 已有 consolidated_invoice_ref (用于生成 AP 编号)
//             var allExistingConsolidatedRefs = await _conTempLinesRepository.GetAll()
//                 .Where(x => x.ttl_branch == userBranchPk
//                             && x.ttl_is_cancelled == 0
//                             && x.ttl_consolidated_invoice_ref != null)
//                 .Select(x => x.ttl_consolidated_invoice_ref)
//                 .Distinct()
//                 .ToListAsync();

//             // 5. 按 BillingParty + LineType 分组
//             var grouped = newCharges.GroupBy(jch => new
//             {
//                 BillingParty = jch.jch_line_type == "AR" ? jch.jch_sell_account : jch.jch_cost_account,
//                 LineType = jch.jch_line_type
//             });

//             foreach (var group in grouped)
//             {
//                 var items = group.ToList();

//                 var matchingDraft = existingDrafts.FirstOrDefault(d =>
//                     d.ttl_billing_party == group.Key.BillingParty
//                     && d.ttl_line_type == group.Key.LineType);

//                 var isAP = group.Key.LineType == "AP";
//                 var isAR = group.Key.LineType == "AR";
//                 string tempNumber;
//                 string consolidatedInvoiceRef = null;

//                 if (isAP)
//                 {
//                     consolidatedInvoiceRef = GenerateNextConsolidatedInvoiceRef(allExistingConsolidatedRefs, "P");
//                     tempNumber = BuildNextInvoiceNo(allExistingInvoiceNos, consignNo);
//                 }
//                 else if (isAR)
//                 {
//                     consolidatedInvoiceRef = GenerateNextConsolidatedInvoiceRef(allExistingConsolidatedRefs, "R");
//                     if (matchingDraft != null)
//                     {
//                         tempNumber = matchingDraft.ttl_temp_number;
//                     }
//                     else
//                     {
//                         tempNumber = BuildNextInvoiceNo(allExistingInvoiceNos, consignNo);
//                     }
//                 }
//                 else if (matchingDraft != null)
//                 {
//                     tempNumber = matchingDraft.ttl_temp_number;
//                 }
//                 else
//                 {
//                     tempNumber = BuildNextInvoiceNo(allExistingInvoiceNos, consignNo);
//                 }

//                 foreach (var jch in items.OrderBy(x => x.jch_sort_num))
//                 {
//                     var currency = isAR ? jch.jch_sell_currency : jch.jch_cost_currency;
//                     var tempLine = new CON_TEMP_LINES
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         job_charge_pk = jch.pk,
//                         ttl_billing_party = group.Key.BillingParty,
//                         ttl_is_cancelled = 0,
//                         ttl_line_type = group.Key.LineType,
//                         ttl_sequence = jch.jch_sort_num,
//                         ttl_desc = jch.jch_charge_desc,
//                         ttl_temp_number = tempNumber,
//                         ttl_charge_code = jch.jch_charge_code,
//                         ttl_unit_qty = jch.jch_product_quantity,
//                         ttl_ts_currency = currency,
//                         ttl_post_period = null,
//                         ttl_post_date = null,
//                         ttl_reverse_period = null,
//                         ttl_reverse_date = null,
//                         ttl_is_final_charge = 0,
//                         ttl_rev_recognition_type = null,
//                         ttl_tth = null,
//                         ttl_job = jch.jch_job,
//                         ttl_company = jch.jch_company,
//                         ttl_department = jch.jch_department,
//                         ttl_branch = jch.jch_branch,
//                         ttl_gstvat_extra = null,
//                         ttl_ts_unit_price = null,
//                         ttl_unit = jch.jch_unit,
//                         ttl_consolidated_invoice_ref = consolidatedInvoiceRef,
//                     };

//                     if (isAR)
//                     {
//                         tempLine.ttl_ts_amount = jch.jch_ts_sell_amt;
//                         tempLine.ttl_home_amount = jch.jch_home_sell_amt;
//                         tempLine.ttl_home_currency = homeCurrency;
//                         tempLine.ttl_exchange_rate = jch.jch_ts_sell_ex_rate;
//                         tempLine.ttl_gstvat = jch.jch_ts_sell_gst_amt;
//                         tempLine.ttl_gstvat_basis = jch.jch_at_sell_gst_rate_value;
//                         tempLine.ttl_gstvat_tax_id = jch.jch_at_sell_gst_rate;
//                         tempLine.ttl_withholding_tax = jch.jch_aw_sell_wht_rate;
//                         tempLine.ttl_unit_price = jch.jch_sell_rated;
//                         tempLine.ttl_govt_charge_code = jch.jch_sell_govt_charge_code;
//                         tempLine.ttl_tax_date = jch.jch_sell_tax_date;
//                         tempLine.ttl_gb_tax_branch = jch.jch_gb_sell_tax_branch;
//                         tempLine.ttl_invoice_exchange = jch.jch_sell_invoice_exchange;
//                         tempLine.ttl_home_invoice_amount = jch.jch_sell_home_invoice_amount;
//                         tempLine.ttl_invoice_currency = jch.jch_sell_invoice_currency;
//                     }
//                     else
//                     {
//                         tempLine.ttl_ts_amount = -(jch.jch_ts_cost_amt ?? 0);
//                         tempLine.ttl_home_amount = -(jch.jch_home_cost_amt ?? 0);
//                         tempLine.ttl_home_currency = homeCurrency;
//                         tempLine.ttl_exchange_rate = jch.jch_ts_cost_ex_rate;
//                         tempLine.ttl_gstvat = -(jch.jch_ts_cost_gst_amt ?? 0);
//                         tempLine.ttl_gstvat_basis = jch.jch_at_cost_gst_rate_value;
//                         tempLine.ttl_gstvat_tax_id = jch.jch_at_cost_gst_rate;
//                         tempLine.ttl_withholding_tax = jch.jch_aw_cost_wht_rate;
//                         tempLine.ttl_unit_price = -(jch.jch_cost_rated ?? 0);
//                         tempLine.ttl_govt_charge_code = jch.jch_cost_govt_charge_code;
//                         tempLine.ttl_tax_date = jch.jch_cost_tax_date;
//                         tempLine.ttl_gb_tax_branch = jch.jch_gb_cost_tax_branch;
//                         tempLine.ttl_invoice_exchange = jch.jch_sell_invoice_exchange;
//                         tempLine.ttl_home_invoice_amount = jch.jch_sell_home_invoice_amount;
//                         tempLine.ttl_invoice_currency = jch.jch_sell_invoice_currency;
//                     }

//                     await _conTempLinesRepository.InsertAsync(tempLine);

//                     jch.jch_is_locked = 1;
//                     await _jchConChargeRepository.UpdateAsync(jch);
//                 }
//             }

//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 分页查询草稿箱
//         /// </summary>
//         public async Task<PagedResultDto<ConTtlTempLinesDraftOutput>> QueryDraftPage(ConDraftQueryInput input)
//         {
//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;

//             var query = _conTempLinesRepository.GetAll()
//                 .Where(x => x.ttl_branch == userBranchPk);

//             if (!string.IsNullOrWhiteSpace(input.conPk))
//             {
//                 query = query.Where(x => x.ttl_job == input.conPk);
//             }

//             if (!string.IsNullOrWhiteSpace(input.chargeType))
//             {
//                 query = query.Where(x => x.ttl_line_type == input.chargeType);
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

//             var items = await query.ToListAsync();

//             var branchPks = items.Select(x => x.ttl_branch).Distinct().ToList();
//             var branches = new List<SYS_BRANCH>();
//             if (branchPks.Count > 0)
//             {
//                 branches = await _sysBranchRepository.GetAll()
//                     .Where(b => branchPks.Contains(b.pk))
//                     .ToListAsync();
//             }

//             // 按发票号分组汇总: AR 用 ttl_temp_number, AP 用 ttl_consolidated_invoice_ref
//             var grouped = items
//                 .GroupBy(x => new
//                 {
//                     LineType = x.ttl_line_type,
//                     GroupKey = x.ttl_line_type == "AP"
//                         ? x.ttl_consolidated_invoice_ref
//                         : x.ttl_temp_number
//                 })
//                 .Select(g =>
//                 {
//                     var first = g.First();
//                     var dto = ObjectMapper.Map<ConTtlTempLinesDraftOutput>(first);
//                     dto.Draft = string.IsNullOrWhiteSpace(first.ttl_post_date) ? "Y" : "N";
//                     dto.branch_code = branches.FirstOrDefault(a => a.pk == first.ttl_branch)?.code;
//                     dto.branch_name = branches.FirstOrDefault(a => a.pk == first.ttl_branch)?.branch_name;
//                     dto.ttl_ts_amount = g.Sum(x => x.ttl_ts_amount ?? 0);
//                     dto.ttl_home_amount = g.Sum(x => x.ttl_home_amount ?? 0);
//                     dto.ttl_gstvat = g.Sum(x => x.ttl_gstvat ?? 0);
//                     dto.ttl_gstvat_basis = g.Sum(x => x.ttl_gstvat_basis ?? 0);
//                     dto.ttl_withholding_tax = g.Sum(x => x.ttl_withholding_tax ?? 0);
//                     dto.invoice_amt = g.Sum(x => x.ttl_home_amount ?? 0);
//                     return dto;
//                 }).ToList();

//             var totalCount = grouped.Count;
//             var pagedItems = grouped
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToList();

//             return new PagedResultDto<ConTtlTempLinesDraftOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = pagedItems
//             };
//         }

//         /// <summary>
//         /// 作废草稿发票
//         /// </summary>
//         public async Task<JsonResponse> VoidInvoice(ConVoidInvoiceInput input)
//         {
//             if (input?.nos == null || input.nos.Count == 0)
//                 throw new AppException(L("InvoiceNoCannotBeEmpty"));

//             var isAP = string.Equals(input.ledger_type, "AP", StringComparison.OrdinalIgnoreCase);

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;

//             foreach (var no in input.nos)
//             {
//                 if (string.IsNullOrWhiteSpace(no)) continue;

//                 var query = _conTempLinesRepository.GetAll()
//                     .Where(x => x.ttl_branch == userBranchPk && x.ttl_is_cancelled == 0);

//                 query = isAP
//                     ? query.Where(x => x.ttl_consolidated_invoice_ref == no)
//                     : query.Where(x => x.ttl_temp_number == no);

//                 var draftLines = await query.ToListAsync();

//                 if (draftLines.Count == 0) continue;

//                 // 已过账的不允许作废
//                 if (draftLines.Any(x => !string.IsNullOrWhiteSpace(x.ttl_post_date)))
//                     throw new AppException(L("CannotVoidPostedInvoice"));

//                 foreach (var line in draftLines)
//                 {
//                     line.ttl_is_cancelled = 1;
//                     await _conTempLinesRepository.UpdateAsync(line);

//                     if (!string.IsNullOrWhiteSpace(line.job_charge_pk))
//                     {
//                         var jch = await _jchConChargeRepository.FirstOrDefaultAsync(x => x.pk == line.job_charge_pk);
//                         if (jch != null)
//                         {
//                             jch.jch_is_locked = 0;
//                             await _jchConChargeRepository.UpdateAsync(jch);
//                         }
//                     }
//                 }
//             }

//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 编辑草稿发票 (支持 新增/修改/删除)
//         /// </summary>
//         public async Task<JsonResponse> EditDraftInvoice(ConDraftInvoiceEditInput input)
//         {
//             var isAPQuery = !string.IsNullOrWhiteSpace(input?.ttl_consolidated_invoice_ref);
//             if (!isAPQuery && string.IsNullOrWhiteSpace(input?.invoiceNo))
//                 throw new AppException(L("InvoiceNoCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;

//             List<CON_TEMP_LINES> draftLines;
//             if (isAPQuery)
//             {
//                 draftLines = await _conTempLinesRepository.GetAll()
//                     .Where(x => x.ttl_consolidated_invoice_ref == input.ttl_consolidated_invoice_ref
//                                 && x.ttl_branch == userBranchPk
//                                 && x.ttl_is_cancelled == 0)
//                     .ToListAsync();
//             }
//             else
//             {
//                 draftLines = await _conTempLinesRepository.GetAll()
//                     .Where(x => x.ttl_temp_number == input.invoiceNo
//                                 && x.ttl_branch == userBranchPk
//                                 && x.ttl_is_cancelled == 0)
//                     .ToListAsync();
//             }

//             if (draftLines.Count == 0)
//                 throw new AppException(L("RecordsNotFound"));

//             // 已过账的不允许编辑
//             if (draftLines.Any(x => !string.IsNullOrWhiteSpace(x.ttl_post_date)))
//                 throw new AppException(L("CannotEditPostedInvoice"));

//             // AP: 用户填写的发票号/日期写入
//             if (isAPQuery)
//             {
//                 foreach (var line in draftLines)
//                 {
//                     if (!string.IsNullOrWhiteSpace(input.temp_numbe))
//                         line.ttl_temp_number = input.temp_numbe;
//                     if (!string.IsNullOrWhiteSpace(input.invoice_date))
//                         line.ttl_tax_date = input.invoice_date;
//                     await _conTempLinesRepository.UpdateAsync(line);
//                 }
//             }

//             var firstDraft = draftLines.First();
//             var homeCurrency = userSession.home_currency;

//             // 删除
//             if (input.deletePks != null && input.deletePks.Count > 0)
//             {
//                 var linesToDelete = draftLines.Where(x => input.deletePks.Contains(x.job_charge_pk)).ToList();
//                 foreach (var line in linesToDelete)
//                 {
//                     line.ttl_is_cancelled = 1;
//                     await _conTempLinesRepository.UpdateAsync(line);

//                     if (!string.IsNullOrWhiteSpace(line.job_charge_pk))
//                     {
//                         var jch = await _jchConChargeRepository.FirstOrDefaultAsync(x => x.pk == line.job_charge_pk);
//                         if (jch != null)
//                         {
//                             jch.jch_is_locked = 0;
//                             await _jchConChargeRepository.UpdateAsync(jch);
//                         }
//                     }
//                 }
//             }

//             // 新增/修改
//             if (input.charges != null)
//             {
//                 foreach (var charge in input.charges)
//                 {
//                     string chargePk;
//                     if (string.IsNullOrWhiteSpace(charge.pk))
//                     {
//                         // 新增 charge
//                         charge.jch_job = firstDraft.ttl_job;
//                         charge.jch_branch = userBranchPk;
//                         charge.jch_company = firstDraft.ttl_company;
//                         charge.jch_department = firstDraft.ttl_department;

//                         var entity = ObjectMapper.Map<JCH_CON_CHARGE>(charge);
//                         entity.pk = Guid.NewGuid().ToString();
//                         entity.jch_is_locked = 1;
//                         await _jchConChargeRepository.InsertAsync(entity);
//                         chargePk = entity.pk;

//                         var isAR = entity.jch_line_type == "AR";
//                         var tempLine = new CON_TEMP_LINES
//                         {
//                             pk = Guid.NewGuid().ToString(),
//                             job_charge_pk = entity.pk,
//                             ttl_billing_party = firstDraft.ttl_billing_party,
//                             ttl_is_cancelled = 0,
//                             ttl_line_type = entity.jch_line_type,
//                             ttl_sequence = entity.jch_display_sequence,
//                             ttl_desc = entity.jch_charge_desc,
//                             ttl_temp_number = input.invoiceNo,
//                             ttl_charge_code = entity.jch_charge_code,
//                             ttl_unit_qty = entity.jch_product_quantity,
//                             ttl_ts_currency = isAR ? entity.jch_sell_currency : entity.jch_cost_currency,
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
//                             ttl_unit = entity.jch_unit,
//                             ttl_consolidated_invoice_ref = firstDraft.ttl_consolidated_invoice_ref,
//                         };

//                         if (isAR)
//                         {
//                             tempLine.ttl_ts_amount = entity.jch_ts_sell_amt;
//                             tempLine.ttl_home_amount = entity.jch_home_sell_amt;
//                             tempLine.ttl_home_currency = homeCurrency;
//                             tempLine.ttl_exchange_rate = entity.jch_ts_sell_ex_rate;
//                             tempLine.ttl_gstvat = entity.jch_ts_sell_gst_amt;
//                             tempLine.ttl_gstvat_basis = entity.jch_at_sell_gst_rate_value;
//                             tempLine.ttl_gstvat_tax_id = entity.jch_at_sell_gst_rate;
//                             tempLine.ttl_withholding_tax = entity.jch_aw_sell_wht_rate;
//                             tempLine.ttl_unit_price = entity.jch_sell_rated;
//                             tempLine.ttl_govt_charge_code = entity.jch_sell_govt_charge_code;
//                             tempLine.ttl_tax_date = entity.jch_sell_tax_date;
//                             tempLine.ttl_gb_tax_branch = entity.jch_gb_sell_tax_branch;
//                             tempLine.ttl_invoice_exchange = entity.jch_sell_invoice_exchange;
//                             tempLine.ttl_home_invoice_amount = entity.jch_sell_home_invoice_amount;
//                             tempLine.ttl_invoice_currency = entity.jch_sell_invoice_currency;
//                         }
//                         else
//                         {
//                             tempLine.ttl_ts_amount = -(entity.jch_ts_cost_amt ?? 0);
//                             tempLine.ttl_home_amount = -(entity.jch_home_cost_amt ?? 0);
//                             tempLine.ttl_home_currency = homeCurrency;
//                             tempLine.ttl_exchange_rate = entity.jch_ts_cost_ex_rate;
//                             tempLine.ttl_gstvat = -(entity.jch_ts_cost_gst_amt ?? 0);
//                             tempLine.ttl_gstvat_basis = entity.jch_at_cost_gst_rate_value;
//                             tempLine.ttl_gstvat_tax_id = entity.jch_at_cost_gst_rate;
//                             tempLine.ttl_withholding_tax = entity.jch_aw_cost_wht_rate;
//                             tempLine.ttl_unit_price = -(entity.jch_cost_rated ?? 0);
//                             tempLine.ttl_govt_charge_code = entity.jch_cost_govt_charge_code;
//                             tempLine.ttl_tax_date = entity.jch_cost_tax_date;
//                             tempLine.ttl_gb_tax_branch = entity.jch_gb_cost_tax_branch;
//                         }

//                         await _conTempLinesRepository.InsertAsync(tempLine);
//                     }
//                     else
//                     {
//                         // 修改 charge
//                         var existingCharge = await _jchConChargeRepository.FirstOrDefaultAsync(x =>
//                             x.pk == charge.pk && x.jch_branch == userBranchPk);
//                         if (existingCharge == null)
//                             throw new AppException(L("RecordsNotFound"));
//                         chargePk = existingCharge.pk;

//                         var properties = typeof(JchConChargeCreateUpdateDtoInput).GetProperties(
//                             BindingFlags.Public | BindingFlags.Instance);
//                         foreach (var prop in properties)
//                         {
//                             if (EditDraftSkippedFields.Contains(prop.Name)) continue;
//                             var entityProp = typeof(JCH_CON_CHARGE).GetProperty(prop.Name,
//                                 BindingFlags.Public | BindingFlags.Instance);
//                             if (entityProp == null || !entityProp.CanWrite) continue;
//                             var newVal = prop.GetValue(charge);
//                             entityProp.SetValue(existingCharge, newVal);
//                         }

//                         existingCharge.jch_is_locked = 1;
//                         await _jchConChargeRepository.UpdateAsync(existingCharge);

//                         // 同步 TTL_TEMP_LINES
//                         var tempLine = draftLines.FirstOrDefault(x => x.job_charge_pk == charge.pk);
//                         if (tempLine != null)
//                         {
//                             var isAR = existingCharge.jch_line_type == "AR";
//                             tempLine.ttl_billing_party =
//                                 isAR ? existingCharge.jch_sell_account : existingCharge.jch_cost_account;
//                             tempLine.ttl_line_type = existingCharge.jch_line_type;
//                             tempLine.ttl_sequence = existingCharge.jch_display_sequence;
//                             tempLine.ttl_desc = existingCharge.jch_charge_desc;
//                             tempLine.ttl_charge_code = existingCharge.jch_charge_code;
//                             tempLine.ttl_unit_qty = existingCharge.jch_product_quantity;
//                             tempLine.ttl_ts_currency =
//                                 isAR ? existingCharge.jch_sell_currency : existingCharge.jch_cost_currency;
//                             tempLine.ttl_unit = existingCharge.jch_unit;

//                             if (isAR)
//                             {
//                                 tempLine.ttl_ts_amount = existingCharge.jch_ts_sell_amt;
//                                 tempLine.ttl_home_amount = existingCharge.jch_home_sell_amt;
//                                 tempLine.ttl_home_currency = homeCurrency;
//                                 tempLine.ttl_exchange_rate = existingCharge.jch_ts_sell_ex_rate;
//                                 tempLine.ttl_gstvat = existingCharge.jch_ts_sell_gst_amt;
//                                 tempLine.ttl_gstvat_basis = existingCharge.jch_at_sell_gst_rate_value;
//                                 tempLine.ttl_gstvat_tax_id = existingCharge.jch_at_sell_gst_rate;
//                                 tempLine.ttl_withholding_tax = existingCharge.jch_aw_sell_wht_rate;
//                                 tempLine.ttl_unit_price = existingCharge.jch_sell_rated;
//                                 tempLine.ttl_govt_charge_code = existingCharge.jch_sell_govt_charge_code;
//                                 tempLine.ttl_tax_date = existingCharge.jch_sell_tax_date;
//                                 tempLine.ttl_gb_tax_branch = existingCharge.jch_gb_sell_tax_branch;
//                                 tempLine.ttl_invoice_exchange = existingCharge.jch_sell_invoice_exchange;
//                                 tempLine.ttl_home_invoice_amount = existingCharge.jch_sell_home_invoice_amount;
//                                 tempLine.ttl_invoice_currency = existingCharge.jch_sell_invoice_currency;
//                             }
//                             else
//                             {
//                                 tempLine.ttl_ts_amount = -(existingCharge.jch_ts_cost_amt ?? 0);
//                                 tempLine.ttl_home_amount = -(existingCharge.jch_home_cost_amt ?? 0);
//                                 tempLine.ttl_home_currency = homeCurrency;
//                                 tempLine.ttl_exchange_rate = existingCharge.jch_ts_cost_ex_rate;
//                                 tempLine.ttl_gstvat = -(existingCharge.jch_ts_cost_gst_amt ?? 0);
//                                 tempLine.ttl_gstvat_basis = existingCharge.jch_at_cost_gst_rate_value;
//                                 tempLine.ttl_gstvat_tax_id = existingCharge.jch_at_cost_gst_rate;
//                                 tempLine.ttl_withholding_tax = existingCharge.jch_aw_cost_wht_rate;
//                                 tempLine.ttl_unit_price = -(existingCharge.jch_cost_rated ?? 0);
//                                 tempLine.ttl_govt_charge_code = existingCharge.jch_cost_govt_charge_code;
//                                 tempLine.ttl_gb_tax_branch = existingCharge.jch_gb_cost_tax_branch;
//                             }

//                             await _conTempLinesRepository.UpdateAsync(tempLine);
//                         }
//                     }

//                     // 子表 cost_items 增量保存 (ttl_job 在本模块存的是 con_pk)
//                     await SaveCostItemsAsync(chargePk, charge.cost_items, firstDraft.ttl_job, userBranchPk);
//                 }
//             }

//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 过账: 将草稿箱 (CON_TEMP_LINES) 中选中的明细生成 TTH_TRANSACTION_HEADER + TTL_TRANSACTION_LINES
//         /// AR 发票日期取当前日期, AP 取用户填写的 ttl_tax_date
//         /// </summary>
//         public async Task postCharge(List<string> pks)
//         {
//             if (pks == null || pks.Count == 0)
//                 throw new AppException(L("PksCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;

//             // 1. 根据入参 pk 查对应的 ttl_temp_number
//             var ttlTempNumbers = await _conTempLinesRepository.GetAll()
//                 .Where(x => pks.Contains(x.pk)
//                             && x.ttl_branch == userBranchPk
//                             && x.ttl_is_cancelled == 0)
//                 .Select(x => x.ttl_temp_number)
//                 .Distinct()
//                 .ToListAsync();

//             if (ttlTempNumbers == null || !ttlTempNumbers.Any())
//                 throw new AppException(L("Failed to retrieve ttl_temp_numbers"));

//             // 2. 拿同发票号下所有草稿明细
//             var drafts = await _conTempLinesRepository.GetAll()
//                 .Where(x => ttlTempNumbers.Contains(x.ttl_temp_number)
//                             && x.ttl_branch == userBranchPk
//                             && x.ttl_is_cancelled == 0)
//                 .ToListAsync();

//             if (drafts.Count == 0)
//                 throw new AppException(L("RecordsNotFound"));

//             var alreadyPosted = drafts.Where(x => !string.IsNullOrWhiteSpace(x.ttl_post_date)).ToList();
//             if (alreadyPosted.Count > 0)
//             {
//                 var postedPks = string.Join(", ", alreadyPosted.Select(x => x.pk));
//                 throw new AppException(L($"RecordsAlreadyPosted: {postedPks}"));
//             }

//             // 3. 校验 charge 未被重复过账
//             var chargePks = drafts.Where(x => !string.IsNullOrWhiteSpace(x.job_charge_pk))
//                 .Select(x => x.job_charge_pk).Distinct().ToList();
//             if (chargePks.Count > 0)
//             {
//                 var postedCharges = await _conTempLinesRepository.GetAll()
//                     .Where(x => chargePks.Contains(x.job_charge_pk)
//                                 && x.ttl_branch == userBranchPk
//                                 && x.ttl_is_cancelled == 0
//                                 && !string.IsNullOrWhiteSpace(x.ttl_post_date))
//                     .Select(x => x.job_charge_pk).Distinct().ToListAsync();

//                 if (postedCharges.Count > 0)
//                 {
//                     var postedChargePks = string.Join(", ", postedCharges);
//                     throw new AppException(L($"ChargeAlreadyPosted: {postedChargePks}"));
//                 }
//             }

//             // 4. 按发票号分组, 每组生成一个 TTH + 多条 TTL_TRANSACTION_LINES
//             var now = DateTime.Now.ToString("yyyy-MM-dd");
//             var groupedByInvoice = drafts.GroupBy(x => x.ttl_temp_number);

//             foreach (var invoiceGroup in groupedByInvoice)
//             {
//                 var invoiceLines = invoiceGroup.ToList();
//                 var first = invoiceLines.First();

//                 // 发票日期: AR=now, AP=用户填的 ttl_tax_date
//                 string invoiceDate = now;
//                 if (first.ttl_line_type == "AP" && !string.IsNullOrWhiteSpace(first.ttl_tax_date))
//                 {
//                     invoiceDate = first.ttl_tax_date;
//                 }

//                 var ledger = first.ttl_line_type == "AR" ? "AR" : "AP";

//                 var tthPk = Guid.NewGuid().ToString();
//                 var header = new TTH_TRANSACTION_HEADER
//                 {
//                     pk = tthPk,
//                     tth_number = first.ttl_temp_number,
//                     tth_consolidated_invoice_ref = first.ttl_consolidated_invoice_ref,
//                     tth_ledger = ledger,
//                     tth_type = "INV",
//                     tth_invoice_date = invoiceDate,
//                     tth_invoice_amount = first.ttl_line_type == "AP"
//                         ? -invoiceLines.Sum(x => x.ttl_ts_amount ?? 0)
//                         : invoiceLines.Sum(x => x.ttl_ts_amount ?? 0),
//                     tth_gst_amount = invoiceLines.Sum(x => x.ttl_gstvat ?? 0),
//                     tth_withholding_tax = invoiceLines.Sum(x => x.ttl_withholding_tax ?? 0),
//                     tth_ts_total = first.ttl_line_type == "AP"
//                         ? -invoiceLines.Sum(x => x.ttl_ts_amount ?? 0)
//                         : invoiceLines.Sum(x => x.ttl_ts_amount ?? 0),
//                     tth_home_total = first.ttl_line_type == "AP"
//                         ? -invoiceLines.Sum(x => x.ttl_home_amount ?? 0)
//                         : invoiceLines.Sum(x => x.ttl_home_amount ?? 0),
//                     tth_ts_currency = first.ttl_ts_currency,
//                     tth_exchange_rate = first.ttl_exchange_rate,
//                     tth_post_date = now,
//                     tth_ts_outstanding_amount = invoiceLines.Sum(x => x.ttl_ts_amount ?? 0),
//                     tth_outstanding_amount = invoiceLines.Sum(x => x.ttl_home_amount ?? 0),
//                     tth_billing_party = first.ttl_billing_party,
//                     tth_job = first.ttl_job,
//                     tth_branch = first.ttl_branch,
//                     tth_company = first.ttl_company,
//                     tth_department = first.ttl_department,
//                     tth_is_cancelled = 0,
//                     tth_home_invoice_amount = first.ttl_line_type == "AP"
//                         ? -invoiceLines.Sum(x => x.ttl_home_invoice_amount ?? 0)
//                         : invoiceLines.Sum(x => x.ttl_home_invoice_amount ?? 0),
//                     tth_invoice_currency = first.ttl_invoice_currency,
//                     tth_invoice_exchange = first.ttl_invoice_exchange
//                 };
//                 await _tthTransactionHeaderRepository.InsertAsync(header);

//                 foreach (var draft in invoiceLines)
//                 {
//                     var line = new TTL_TRANSACTION_LINES
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         ttl_is_cancelled = draft.ttl_is_cancelled,
//                         ttl_line_type = draft.ttl_line_type,
//                         ttl_sequence = draft.ttl_sequence,
//                         ttl_desc = draft.ttl_desc,
//                         ttl_gstvat = draft.ttl_gstvat,
//                         ttl_gstvat_basis = draft.ttl_gstvat_basis,
//                         ttl_withholding_tax = draft.ttl_withholding_tax,
//                         ttl_unit_qty = draft.ttl_unit_qty,
//                         ttl_unit_price = draft.ttl_unit_price,
//                         ttl_ts_unit_price = draft.ttl_ts_unit_price,
//                         ttl_ts_amount = draft.ttl_ts_amount,
//                         ttl_ts_currency = draft.ttl_ts_currency,
//                         ttl_home_amount = draft.ttl_home_amount,
//                         ttl_home_currency = draft.ttl_home_currency,
//                         ttl_exchange_rate = draft.ttl_exchange_rate,
//                         ttl_post_period = draft.ttl_post_period,
//                         ttl_post_date = now,
//                         ttl_reverse_period = draft.ttl_reverse_period,
//                         ttl_reverse_date = draft.ttl_reverse_date,
//                         ttl_is_final_charge = draft.ttl_is_final_charge,
//                         ttl_rev_recognition_type = draft.ttl_rev_recognition_type,
//                         ttl_tth = tthPk,
//                         ttl_job = draft.ttl_job,
//                         ttl_charge_code = draft.ttl_charge_code,
//                         ttl_company = draft.ttl_company,
//                         ttl_department = draft.ttl_department,
//                         ttl_branch = draft.ttl_branch,
//                         ttl_billing_party = draft.ttl_billing_party,
//                         ttl_govt_charge_code = draft.ttl_govt_charge_code,
//                         ttl_gstvat_extra = draft.ttl_gstvat_extra,
//                         ttl_tax_date = draft.ttl_tax_date,
//                         ttl_gb_tax_branch = draft.ttl_gb_tax_branch,
//                         ttl_invoice_exchange = draft.ttl_invoice_exchange,
//                         ttl_home_invoice_amount = draft.ttl_home_invoice_amount,
//                         ttl_invoice_currency = draft.ttl_invoice_currency,
//                         ttl_gstvat_tax_id = draft.ttl_gstvat_tax_id,
//                     };

//                     await _ttlTransactionLinesRepository.InsertAsync(line);

//                     // 标记草稿已过账
//                     draft.ttl_post_date = now;
//                     draft.ttl_tth = tthPk;
//                     await _conTempLinesRepository.UpdateAsync(draft);

//                     // 锁定 charge
//                     if (!string.IsNullOrWhiteSpace(draft.job_charge_pk))
//                     {
//                         var jch = await _jchConChargeRepository.FirstOrDefaultAsync(x => x.pk == draft.job_charge_pk);
//                         if (jch != null)
//                         {
//                             if (jch.jch_line_type == "AR")
//                                 jch.jch_ar_line_posting_status = "posted";
//                             else
//                                 jch.jch_ap_line_posting_status = "posted";
//                             jch.jch_is_locked = 2;
//                             await _jchConChargeRepository.UpdateAsync(jch);
//                         }
//                     }
//                 }
//             }
//         }

//         /// <summary>
//         /// 根据发票号查询关联的 charge 明细 (带子表 cost_items)
//         /// draft=Y: 查草稿 JCH_CON_CHARGE; draft=N: 查正式账单 TTL_TRANSACTION_LINES
//         /// </summary>
//         public async Task<ConQueryChargesByInvoiceOutput> QueryChargesByInvoiceNo(
//             string invoiceNo, string draft, string consolidatedInvoiceRef = null)
//         {
//             var isAPQuery = !string.IsNullOrWhiteSpace(consolidatedInvoiceRef);
//             if (!isAPQuery && string.IsNullOrWhiteSpace(invoiceNo))
//                 throw new AppException(L("InvoiceNoCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;
//             var result = new ConQueryChargesByInvoiceOutput { Draft = draft };

//             if (draft == "N")
//             {
//                 // 已过账: 找 TTH_TRANSACTION_HEADER
//                 TTH_TRANSACTION_HEADER tth;
//                 if (isAPQuery)
//                 {
//                     tth = await _tthTransactionHeaderRepository.GetAll()
//                         .FirstOrDefaultAsync(x => x.tth_consolidated_invoice_ref == consolidatedInvoiceRef
//                                                   && x.tth_branch == userBranchPk);
//                 }
//                 else
//                 {
//                     tth = await _tthTransactionHeaderRepository.GetAll()
//                         .FirstOrDefaultAsync(x => x.tth_number == invoiceNo
//                                                   && x.tth_branch == userBranchPk);
//                 }

//                 if (tth == null)
//                 {
//                     result.TransactionLines = new List<TtlTransactionLinesDtoOutput>();
//                     return result;
//                 }

//                 var lines = await _ttlTransactionLinesRepository.GetAll()
//                     .Where(x => x.ttl_tth == tth.pk && x.ttl_line_type != "VAT_DISPLAY")
//                     .ToListAsync();

//                 var tempLines = await _conTempLinesRepository.GetAll()
//                     .Where(x => x.ttl_tth == tth.pk)
//                     .ToListAsync();

//                 var lineBranchPks = lines.Select(x => x.ttl_branch).Distinct().ToList();
//                 var lineBranches = lineBranchPks.Count > 0
//                     ? await _sysBranchRepository.GetAll().Where(b => lineBranchPks.Contains(b.pk)).ToListAsync()
//                     : new List<SYS_BRANCH>();

//                 result.TthBillingParty = tth.tth_billing_party;
//                 result.Head = ObjectMapper.Map<TthTransactionHeaderDtoOutput>(tth);

//                 // 过账后也要返回 charge + cost_items 子表 (通过 tempLines 反查 JCH_CON_CHARGE)
//                 var postedChargePks = tempLines
//                     .Where(t => !string.IsNullOrWhiteSpace(t.job_charge_pk))
//                     .Select(t => t.job_charge_pk)
//                     .Distinct()
//                     .ToList();

//                 if (postedChargePks.Count > 0)
//                 {
//                     var postedCharges = await _jchConChargeRepository.GetAll()
//                         .Where(x => postedChargePks.Contains(x.pk) && x.jch_branch == userBranchPk)
//                         .ToListAsync();

//                     var chargeBranchPks = postedCharges.Select(x => x.jch_branch).Distinct().ToList();
//                     var chargeBranches = chargeBranchPks.Count > 0
//                         ? await _sysBranchRepository.GetAll().Where(b => chargeBranchPks.Contains(b.pk)).ToListAsync()
//                         : new List<SYS_BRANCH>();

//                     // 一次性按 jch.pk 拉所有 CON_COST (子表)
//                     var postedCostItems = await _conCostRepository.GetAll()
//                         .Where(x => postedChargePks.Contains(x.consol_cost_owner) && x.is_cancelled == 0)
//                         .ToListAsync();
//                     var postedCostDict = postedCostItems
//                         .GroupBy(x => x.consol_cost_owner)
//                         .ToDictionary(g => g.Key, g => g.Select(c => ObjectMapper.Map<ConCostDtoOutput>(c)).ToList());

//                     result.Charges = postedCharges.Select(x =>
//                     {
//                         var dto = ObjectMapper.Map<ConBillingQueryPageDto>(x);
//                         dto.branch_code = chargeBranches.FirstOrDefault(a => a.pk == x.jch_branch)?.code;
//                         dto.branch_name = chargeBranches.FirstOrDefault(a => a.pk == x.jch_branch)?.branch_name;
//                         dto.invoice_no = tth.tth_number;
//                         dto.consolidated_invoice_ref = tth.tth_consolidated_invoice_ref;
//                         dto.cost_items = postedCostDict.TryGetValue(x.pk, out var costs)
//                             ? costs
//                             : new List<ConCostDtoOutput>();
//                         return dto;
//                     }).ToList();
//                 }
//                 else
//                 {
//                     result.Charges = new List<ConBillingQueryPageDto>();
//                 }

//                 result.TransactionLines = lines.Select(x =>
//                 {
//                     var dto = ObjectMapper.Map<TtlTransactionLinesDtoOutput>(x);
//                     dto.branch_code = lineBranches.FirstOrDefault(a => a.pk == x.ttl_branch)?.code;
//                     dto.branch_name = lineBranches.FirstOrDefault(a => a.pk == x.ttl_branch)?.branch_name;
//                     dto.ttl_sequence = x.ttl_sequence;

//                     var temp = tempLines.FirstOrDefault(t =>
//                         t.ttl_charge_code == x.ttl_charge_code && t.ttl_job == x.ttl_job);
//                     if (temp != null)
//                         dto.ttl_unit = temp.ttl_unit;

//                     return dto;
//                 }).ToList();
//                 return result;
//             }

//             // 草稿: 通过发票号 / consolidated_invoice_ref 找 charge pk
//             List<string> chargePks;
//             if (isAPQuery)
//             {
//                 chargePks = await _conTempLinesRepository.GetAll()
//                     .Where(x => x.ttl_consolidated_invoice_ref == consolidatedInvoiceRef)
//                     .Select(x => x.job_charge_pk)
//                     .ToListAsync();
//             }
//             else
//             {
//                 chargePks = await _conTempLinesRepository.GetAll()
//                     .Where(x => x.ttl_temp_number == invoiceNo)
//                     .Select(x => x.job_charge_pk)
//                     .ToListAsync();
//             }

//             if (chargePks.Count == 0)
//             {
//                 result.Charges = new List<ConBillingQueryPageDto>();
//                 return result;
//             }

//             var charges = await _jchConChargeRepository.GetAll()
//                 .Where(x => chargePks.Contains(x.pk) && x.jch_branch == userBranchPk)
//                 .ToListAsync();

//             var branchPks = charges.Select(x => x.jch_branch).Distinct().ToList();
//             var branches = branchPks.Count > 0
//                 ? await _sysBranchRepository.GetAll().Where(b => branchPks.Contains(b.pk)).ToListAsync()
//                 : new List<SYS_BRANCH>();

//             // 子表
//             var chargePkList = charges.Select(x => x.pk).ToList();
//             var costItems = await _conCostRepository.GetAll()
//                 .Where(x => chargePkList.Contains(x.consol_cost_owner) && x.is_cancelled == 0)
//                 .ToListAsync();
//             var costDict = costItems
//                 .GroupBy(x => x.consol_cost_owner)
//                 .ToDictionary(g => g.Key, g => g.Select(c => ObjectMapper.Map<ConCostDtoOutput>(c)).ToList());

//             result.Charges = charges.Select(x =>
//             {
//                 var dto = ObjectMapper.Map<ConBillingQueryPageDto>(x);
//                 dto.branch_code = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.code;
//                 dto.branch_name = branches.FirstOrDefault(a => a.pk == x.jch_branch)?.branch_name;
//                 dto.cost_items = costDict.TryGetValue(x.pk, out var costs) ? costs : new List<ConCostDtoOutput>();
//                 return dto;
//             }).ToList();

//             return result;
//         }

//         /// <summary>
//         /// 批量生成发票 PDF
//         /// AR 按 ttl_temp_number 分组, AP 按 ttl_consolidated_invoice_ref 分组
//         /// </summary>
//         public async Task<ConGenerateInvoicePdfOutput> GenerateInvoicePdf(ConGenerateInvoicePdfInput input)
//         {
//             if (input?.invoice_nos == null || input.invoice_nos.Count == 0)
//                 throw new AppException("invoice_nos is required.");

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//                 throw new AppException(L("UserBranchNotFound"));

//             var userBranchPk = userSession.branch_pk;
//             var isAP = input.ledger_type == "AP";
//             var invoiceNos = input.invoice_nos
//                 .Where(n => !string.IsNullOrWhiteSpace(n))
//                 .Select(n => n.Trim())
//                 .ToList();

//             List<CON_TEMP_LINES> tempLines;
//             if (isAP)
//             {
//                 tempLines = await _conTempLinesRepository.GetAll()
//                     .Where(x => invoiceNos.Contains(x.ttl_consolidated_invoice_ref)
//                                 && x.ttl_is_cancelled == 0
//                                 && x.ttl_branch == userBranchPk)
//                     .ToListAsync();
//             }
//             else
//             {
//                 tempLines = await _conTempLinesRepository.GetAll()
//                     .Where(x => invoiceNos.Contains(x.ttl_temp_number)
//                                 && x.ttl_is_cancelled == 0
//                                 && x.ttl_branch == userBranchPk)
//                     .ToListAsync();
//             }

//             if (tempLines.Count == 0)
//                 throw new AppException("no valid draft lines found.");

//             var groups = isAP
//                 ? tempLines
//                     .GroupBy(x => x.ttl_consolidated_invoice_ref)
//                     .Select(g => new { InvoiceNo = g.Key, RepresentativePk = g.First().pk })
//                     .ToList()
//                 : tempLines
//                     .GroupBy(x => x.ttl_temp_number)
//                     .Select(g => new { InvoiceNo = g.Key, RepresentativePk = g.First().pk })
//                     .ToList();

//             var output = new ConGenerateInvoicePdfOutput();
//             foreach (var group in groups)
//             {
//                 var result = await _pdfApplication.Generate(new PdfGenerateInput
//                 {
//                     business_pk = group.RepresentativePk,
//                     template_code = "PDF_INV_000001",
//                     force_regenerate = true
//                 });

//                 output.results.Add(new ConInvoicePdfResult
//                 {
//                     invoice_no = group.InvoiceNo,
//                     pdf_path = result.pdfPath
//                 });
//             }

//             return output;
//         }

//         #endregion

//         #region Angie

//         #region 获取账单汇总统计（毛利率、应收账款、应付账款、利润）
//         /// <summary>
//         /// 获取账单汇总统计（毛利率、应收账款、应付账款、利润）
//         /// </summary>
//         /// <param name="consolPk">shipment PK</param>
//         /// <returns>账单汇总统计</returns>
//         public async Task<BillingSummaryDto> GetBillingSummary(string consolPk)
//         {
//             if (string.IsNullOrWhiteSpace(consolPk))
//                 throw new AppException(L("consolPkCannotBeEmpty"));

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             {
//                 throw new AppException(L("UserBranchNotFound"));
//             }

//             var userBranchPk = userSession.branch_pk;
//             //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//             //先查consol
//             var consol = await _conConsolRepository.GetAllReadonly()
//                    .FirstOrDefaultAsync(x => x.pk == consolPk && x.con_is_cancelled == 0);
//             if (consol == null) throw new AppException(L(" The target Consol was not found"));

//             var cslLinks = await _cslConShipRepository.GetAllReadonly()
//       .Where(x => x.csl_consol == consol.pk)
//       .OrderBy(x => x.Id)
//       .ToListAsync();

//             //获取 关联的shipment pk集合
//             var shipmentPks = cslLinks
//              .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//              .Select(x => x.csl_shipment)
//              .Distinct()
//              .ToList();
//             var shipmentPkOrder = cslLinks
//           .Where(x => !string.IsNullOrWhiteSpace(x.csl_shipment))
//           .Select((x, index) => new { x.csl_shipment, index })
//           .GroupBy(x => x.csl_shipment)
//           .ToDictionary(g => g.Key, g => g.Min(x => x.index));

//             //查shipments
//             var shipments = _shpShipmentRepository.GetAllReadonly()
//             .Where(x => shipmentPks.Contains(x.pk))
//             .Where(x => x.shp_is_cancelled == 0)
//             .ToList()
//             .OrderBy(x => shipmentPkOrder.ContainsKey(x.pk) ? shipmentPkOrder[x.pk] : int.MaxValue)
//             .ToList();

//             //查JobJob
//             // 1. 通过 shpPk 查找关联的 job
//             //var jobPks = await _jobJobRepository.GetAll()
//             //    .Where(x => shipmentPks.Contains( x.job_parent_id)
//             //                && x.job_parent_table_code == "SHP"
//             //                && x.job_branch == userBranchPk
//             //                && x.job_is_active == 1)
//             //    .Select(x => x.pk)
//             //    .ToListAsync();
//             //if (jobPks.Count == 0)
//             //{
//             //    return new BillingSummaryDto
//             //    {
//             //        grossProfitMargin = 0.00m,
//             //        ar = 0.00m,
//             //        ap = 0.00m,
//             //        profits = 0.00m
//             //    };
//             //}

//             // 2. 查询所有关联的应收应付账单
//             var jobCharges = await _jchConChargeRepository.GetAll()
//                 .Where(x => consol.pk == x.jch_job
//                             && x.jch_branch == userBranchPk)
//                 .ToListAsync();

//             // 3. 计算 AR（应收账款）- 只计算已确认的收入金额
//             var ar = jobCharges
//                 .Where(x => x.jch_line_type == "AR")
//                 .Sum(x => x.jch_home_sell_amt ?? 0);

//             // 4. 计算 AP（应付账款）- AP 金额在 JCH 中以正数存储
//             var ap = jobCharges
//                 .Where(x => x.jch_line_type == "AP")
//                 .Sum(x => x.jch_home_cost_amt ?? 0);

//             // 5. 计算利润 = AR - AP（AP 为正数）
//             var profits = ar - ap;

//             // 6. 计算毛利率 = (AR - AP) / AR × 100%
//             var grossProfitMargin = ar > 0 ? (profits / ar) * 100 : 0;

//             return new BillingSummaryDto
//             {
//                 grossProfitMargin = Math.Round(grossProfitMargin, 2),
//                 ar = Math.Round(ar, 2),
//                 ap = Math.Round(ap, 2),
//                 profits = Math.Round(profits, 2),
//                 home_currency = userSession.home_currency
//             };
//         }
//         #endregion

//         #endregion

//         #region 私有工具方法

//         /// <summary>
//         /// 根据索引生成字母后缀: 0->A, 1->B, ... 25->Z, 26->AA, ...
//         /// </summary>
//         private static string GenerateInvoiceSuffix(int index)
//         {
//             var result = "";
//             var n = index;
//             do
//             {
//                 result = (char)('A' + n % 26) + result;
//                 n = n / 26 - 1;
//             } while (n >= 0);

//             return result;
//         }

//         /// <summary>
//         /// 将字母后缀解析为索引: A->0, B->1, ... AA->26
//         /// </summary>
//         private static int ParseInvoiceSuffix(string suffix)
//         {
//             if (string.IsNullOrEmpty(suffix)) return -1;
//             var result = 0;
//             foreach (var c in suffix.ToUpperInvariant())
//             {
//                 if (c < 'A' || c > 'Z') return -1;
//                 result = result * 26 + (c - 'A' + 1);
//             }

//             return result - 1;
//         }

//         /// <summary>
//         /// 基于 {consignNo}/{字母后缀} 规则生成下一个可用发票号
//         /// </summary>
//         private static string BuildNextInvoiceNo(List<string> allExistingInvoiceNos, string consignNo)
//         {
//             var maxIndex = -1;
//             var prefix = consignNo + "/";
//             foreach (var existingNo in allExistingInvoiceNos)
//             {
//                 if (existingNo != null && existingNo.StartsWith(prefix))
//                 {
//                     var suffixPart = existingNo.Substring(prefix.Length);
//                     var idx = ParseInvoiceSuffix(suffixPart);
//                     if (idx > maxIndex) maxIndex = idx;
//                 }
//             }

//             var nextIndex = maxIndex + 1;
//             var suffix = GenerateInvoiceSuffix(nextIndex);
//             var tempNumber = $"{consignNo}/{suffix}";
//             allExistingInvoiceNos.Add(tempNumber);
//             return tempNumber;
//         }

//         /// <summary>
//         /// 生成下一个 consolidated_invoice_ref, 形如 R26000001 / P26000001
//         /// </summary>
//         private static string GenerateNextConsolidatedInvoiceRef(List<string> existing, string letterPrefix)
//         {
//             var yearTwoDigit = DateTime.Now.Year % 100;
//             var prefix = $"{letterPrefix}{yearTwoDigit:D2}";
//             var max = 0;
//             foreach (var item in existing)
//             {
//                 if (string.IsNullOrWhiteSpace(item)) continue;
//                 if (!item.StartsWith(prefix)) continue;
//                 var tail = item.Substring(prefix.Length);
//                 if (int.TryParse(tail, out var n) && n > max) max = n;
//             }

//             var next = max + 1;
//             var result = $"{prefix}{next:D6}";
//             existing.Add(result);
//             return result;
//         }

//         private static readonly HashSet<string> SkippedFields = new() { "pk", "Id" };

//         private static readonly HashSet<string> EditDraftSkippedFields = new()
//         {
//             "pk", "Id", "jch_job", "jch_branch", "jch_company", "jch_department", "jch_is_locked",
//             "jch_ar_line_posting_status", "jch_ap_line_posting_status"
//         };

//         private List<ConFieldChangeRecord> CompareFields(JCH_CON_CHARGE oldEntity, JchConChargeCreateUpdateDtoInput newInput)
//         {
//             var changes = new List<ConFieldChangeRecord>();
//             var properties = typeof(JchConChargeCreateUpdateDtoInput)
//                 .GetProperties(BindingFlags.Public | BindingFlags.Instance);

//             foreach (var prop in properties)
//             {
//                 if (SkippedFields.Contains(prop.Name)) continue;

//                 var oldProp = typeof(JCH_CON_CHARGE).GetProperty(prop.Name, BindingFlags.Public | BindingFlags.Instance);
//                 if (oldProp == null) continue;

//                 var oldVal = oldProp.GetValue(oldEntity);
//                 var newVal = prop.GetValue(newInput);

//                 if (!Equals(oldVal, newVal))
//                 {
//                     changes.Add(new ConFieldChangeRecord
//                     {
//                         FieldName = prop.Name,
//                         OldValue = oldVal?.ToString(),
//                         NewValue = newVal?.ToString()
//                     });
//                 }
//             }

//             return changes;
//         }

//         #endregion
//     }
// }
