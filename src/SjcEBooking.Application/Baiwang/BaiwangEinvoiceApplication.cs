// using Abp.Collections.Extensions;
// using Abp.Domain.Repositories;
// using Abp.Json;
// using Azure.Core;
// using Dapper;
// using Facade;
// using MailKit.Search;
// using Microsoft.CodeAnalysis.Text;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Logging;
// using SjcEBooking.Application.Baiwang.Dto;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using SjcEBooking.SqlServer.EntityFrameworkCore.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Globalization;
// using System.Linq;
// using System.Net.Http;
// using System.Reflection.Emit;
// using System.Reflection.PortableExecutable;
// using System.Text;
// using System.Text.Json;
// using System.Text.Json.Nodes;
// using System.Threading;
// using System.Threading.Tasks;
// using static Dapper.SqlMapper;
// using static Quartz.Logging.OperationName;

// namespace SjcEBooking.Application.Baiwang;
// /// <summary>
// /// 百望电子发票应用服务类
// ///  负责业务校验、查本地数据库、组装开票 JSON
// /// </summary>
// public class BaiwangEinvoiceApplication : SjcEBookingApplicationBase, IBaiwangEinvoiceApplication
// {
//     #region 依赖注入
//     private readonly BaiwangOpenApiClient _client;
//     private readonly ISessionManager _sessionManager;
//     private readonly ITtlTransactionLinesRepository _ttlTransactionLinesRepository;
//     private readonly ITtlTempLinesRepository _ttlTempLinesRepositor;
//     private readonly ITthTransactionHeaderRepository _tthTransactionHeaderRepository;
//     private readonly IAppSqlServerRepository _appSqlServerRepository;
//     private readonly IRepositoryService _repositoryService;
//     private readonly IBaiwangInvoiceRepository _baiwangInvoiceRepository;
//     private readonly IBaiwangInvoiceLinesRepository _baiwangInvoiceLinesRepository;
//     private readonly IFacadeConfiguration _facadeConfiguration;
//     private readonly IJobJobRepository _jobJobRepository;
//     private readonly ISysBranchRepository _sysBranchRepository;
//     private readonly ISysCompanyRepository _sysCompanyRepository;


//     public BaiwangEinvoiceApplication(BaiwangOpenApiClient client, ISessionManager sessionManager,
//         ITtlTransactionLinesRepository ttlTransactionLinesRepository,
//         ITthTransactionHeaderRepository tthTransactionHeaderRepository,
//         IAppSqlServerRepository appSqlServerRepository, IRepositoryService repositoryService,
//         IBaiwangInvoiceRepository baiwangInvoiceRepository,
//         IFacadeConfiguration facadeConfiguration, IJobJobRepository jobJobRepository,
//         BaiwangInvoiceLinesRepository baiwangInvoiceLinesRepository,
//         ISysBranchRepository sysBranchRepository,
//         ISysCompanyRepository sysCompanyRepository, ITtlTempLinesRepository ttlTempLinesRepositor)
//     {
//         _client = client;
//         _sessionManager = sessionManager;
//         _ttlTransactionLinesRepository = ttlTransactionLinesRepository;
//         _tthTransactionHeaderRepository = tthTransactionHeaderRepository;
//         _appSqlServerRepository = appSqlServerRepository;
//         _repositoryService = repositoryService;
//         _baiwangInvoiceRepository = baiwangInvoiceRepository;
//         _facadeConfiguration = facadeConfiguration;
//         _jobJobRepository = jobJobRepository;
//         _baiwangInvoiceLinesRepository = baiwangInvoiceLinesRepository;
//         _sysBranchRepository = sysBranchRepository;
//         _sysCompanyRepository = sysCompanyRepository;
//         _ttlTempLinesRepositor = ttlTempLinesRepositor;
//     }
//     #endregion

//     #region 查询百望统一登录结果
//     /// <summary>
//     /// 查询百望统一登录结果
//     /// 校验税号、数字账户、token，然后调用百望查询登录结果接口。
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BaiwangGetLoginResultOutput> GetLoginResultAsync(BaiwangGetLoginResultInput input)
//     {
//         input ??= new BaiwangGetLoginResultInput();
//         var taxNo = NormalizeInput(input.TaxNo);
//         var digitAccount = NormalizeInput(input.DigitAccount);
//         var token = NormalizeInput(input.AccessToken);

//         if (string.IsNullOrEmpty(taxNo))
//         {
//             throw new AppException("taxNo is required.");
//         }

//         if (string.IsNullOrEmpty(digitAccount))
//         {
//             throw new AppException("digitAccount is required.");
//         }

//         if (string.IsNullOrEmpty(token))
//         {
//             throw new AppException("accessToken is required.");
//         }

//         return await _client.GetLoginResultAsync(taxNo, digitAccount, token).ConfigureAwait(false);
//     }
//     #endregion

//     #region 发起百望统一登录
//     /// <summary>
//     /// 发起百望统一登录
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BaiwangUnifiedLoginOutput> UnifiedLoginAsync(BaiwangUnifiedLoginInput input)
//     {
//         input ??= new BaiwangUnifiedLoginInput();
//         var taxNo = NormalizeInput(input.TaxNo);
//         var digitAccount = NormalizeInput(input.DigitAccount);
//         var operatorType = NormalizeInput(input.OperatorType);
//         var token = NormalizeInput(input.AccessToken);
//         var loginType = NormalizeInput(input.LoginType) ?? string.Empty;
//         var onlyGetCode = NormalizeInput(input.OnlyGetCode) ?? string.Empty;

//         if (string.IsNullOrEmpty(taxNo))
//         {
//             throw new AppException("taxNo is required.");
//         }

//         if (string.IsNullOrEmpty(digitAccount))
//         {
//             throw new AppException("digitAccount is required.");
//         }

//         if (string.IsNullOrEmpty(operatorType))
//         {
//             throw new AppException("operatorType is required.");
//         }

//         if (operatorType != "1" && operatorType != "2")
//         {
//             throw new AppException("operatorType must be 1 or 2.");
//         }

//         if (string.IsNullOrEmpty(token))
//         {
//             throw new AppException("accessToken is required.");
//         }

//         return await _client.UnifiedLoginAsync(taxNo, digitAccount, operatorType, loginType, onlyGetCode, token)
//             .ConfigureAwait(false);
//     }
//     #endregion

//     #region 快速红冲发票。
//     /// <summary>
//     /// 已开票据做冲红处理
//     /// accessToken 必填
//     /// taxNo 必填
//     /// orderNo 必填
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BaiwangOutputInvoiceFastRedOutput> OutputInvoiceFastRedAsync(BaiwangOutputInvoiceFastRedInput input)
//     {
//         input ??= new BaiwangOutputInvoiceFastRedInput();
//         var token = NormalizeInput(input.AccessToken);
//         if (string.IsNullOrEmpty(token))
//         {
//             throw new AppException("accessToken is required.");
//         }

//         if (string.IsNullOrEmpty(NormalizeInput(input.TaxNo)))
//         {
//             throw new AppException("taxNo is required.");
//         }

//         if (string.IsNullOrEmpty(NormalizeInput(input.OrderNo)))
//         {
//             throw new AppException("orderNo is required.");
//         }

//         var originalSerial = NormalizeInput(input.OriginalSerialNo);
//         var originalOrder = NormalizeInput(input.OriginalOrderNo);
//         if (string.IsNullOrEmpty(originalSerial) && string.IsNullOrEmpty(originalOrder))
//         {
//             throw new AppException("originalSerialNo or originalOrderNo is required (provide at least one).");
//         }

//         Logger.Info($"快速红冲发票 ：Baiwang OutputInvoiceFastRedAsync input: {input.ToJsonString()}");
//         return await _client.OutputInvoiceFastRedAsync(input).ConfigureAwait(false);
//     }
//     #endregion

//     #region 正式调用百望开票接口
//     /// <summary>
//     /// 检查开票 JSON 是否符合基本要求，然后调用百望开票接口
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BaiwangOutputInvoiceInvoiceOutput> OutputInvoiceInvoiceAsync(BaiwangOutputInvoiceInvoiceInput input)
//     {
//         input ??= new BaiwangOutputInvoiceInvoiceInput();
//         if (string.IsNullOrEmpty(NormalizeInput(input.AccessToken)))
//         {
//             throw new AppException("accessToken is required.");
//         }

//         if (input.Invoice.ValueKind != JsonValueKind.Object)
//         {
//             throw new AppException("invoice is required and must be a JSON object.");
//         }

//         var inv = input.Invoice;
//         foreach (var name in new[]
//                  {
//                      "orderNo", "orderDateTime", "taxNo", "buyerName", "invoiceType", "invoiceTypeCode", "priceTaxMark"
//                  })
//         {
//             if (!InvoiceRootHasPresentValue(inv, name))
//             {
//                 throw new AppException($"invoice.{name} is required per Baiwang documentation.");
//             }
//         }
//         Logger.Info($"正式调用百望开票接口：Baiwang OutputInvoiceInvoiceAsync input: {input.ToJsonString()}");
//         return await _client.OutputInvoiceInvoiceAsync(input).ConfigureAwait(false);
//     }
//     #endregion

//     #region 查询发票开具结果或发票信息
//     /// <summary>
//     /// 查询发票开具结果或发票信息
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BaiwangOutputInvoiceQueryOutput> OutputInvoiceQueryAsync(BaiwangOutputInvoiceQueryInput input)
//     {
//         input ??= new BaiwangOutputInvoiceQueryInput();
//         if (string.IsNullOrEmpty(NormalizeInput(input.AccessToken)))
//         {
//             throw new AppException("accessToken is required.");
//         }

//         if (string.IsNullOrEmpty(NormalizeInput(input.TaxNo)))
//         {
//             throw new AppException("taxNo is required.");
//         }

//         var serials = NormalizeStringList(input.SerialNos);
//         var orders = NormalizeStringList(input.OrderNos);
//         if (serials.Count == 0 && orders.Count == 0)
//         {
//             throw new AppException("serialNos or orderNos is required (at least one non-empty value).");
//         }

//         if (serials.Count > 100 || orders.Count > 100)
//         {
//             throw new AppException("serialNos and orderNos each support at most 100 entries.");
//         }

//         input.SerialNos = serials.Count > 0 ? serials : null;
//         input.OrderNos = orders.Count > 0 ? orders : null;

//         return await _client.OutputInvoiceQueryAsync(input).ConfigureAwait(false);
//     }
//     #endregion

//     #region 获取百望开放平台 token
//     /// <summary>
//     /// 获取百望开放平台 token。
//     /// </summary>
//     public async Task<string> GetOauthTokenAsync()
//     {
//         return await _client.GetOauthTokenAsync().ConfigureAwait(false);
//     }
//     #endregion

//     #region 查询当前用户公司/分部下待开票的账单列表
//     /// <summary>
//     /// 查询当前用户公司/分部下待开票的账单列表
//     /// 从本地交易头表查询当前用户公司/分部下可开票的 INV/BILL 记录，并返回前 N 条。
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BaiwangQueryPendingTaxInvoicesForBaiwangOutput> QueryPendingTaxInvoicesForBaiwangAsync(BaiwangQueryPendingTaxInvoicesForBaiwangInput input)
//     {
//         input ??= new BaiwangQueryPendingTaxInvoicesForBaiwangInput();
//         var output = new BaiwangQueryPendingTaxInvoicesForBaiwangOutput();
//         var userSession = await _sessionManager.UserSession();
//         ////测试
//         //var (companyPk, branchPk) = await GetCompanyBranchForBaiwangAsync();
//         //userSession.company_pk = companyPk;
//         //userSession.branch_pk = branchPk;

//         if (string.IsNullOrWhiteSpace(userSession?.company_pk))
//         {
//             throw new AppException(L("UserCompanyNotFound"));
//         }

//         var take = Math.Clamp(input.maxCount, 1, 1000);
//         var companyPk = userSession.company_pk;
//         var branchPk = userSession.branch_pk;
//         var jobNo = NormalizeInput(input.jobNumber);

//         // 公司维度 + 分部兜底：历史数据常见 tth_company 为空或与 token 不一致，仅按公司会查不到
//         IQueryable<TTH_TRANSACTION_HEADER> headersQuery = _tthTransactionHeaderRepository.GetAll()
//             .Where(x => x.tth_company == companyPk
//                         || (!string.IsNullOrEmpty(branchPk) && x.tth_branch == branchPk))
//             .Where(x => x.tth_is_cancelled == 0)
//             .Where(x => x.tth_type == "INV" || x.tth_type == "BILL")
//             .Where(x => (x.tth_ts_total ?? 0) > 0);

//         if (!string.IsNullOrEmpty(jobNo))
//         {
//             headersQuery = headersQuery.Where(x => x.tth_job_number == jobNo);
//         }

//         var query = headersQuery
//             .OrderByDescending(x => x.tth_invoice_date)
//             .ThenByDescending(x => x.tth_number)
//             .Take(take)
//             .Select(x => new PendingTaxInvoiceForBaiwangRow
//             {
//                 RecordId = x.Id,
//                 JobNumber = x.tth_job_number,
//                 JobInvoiceNo = x.tth_number,
//                 TaxInvoiceNo = x.tth_tax_invoice_number,
//                 CancelVoid = x.tth_is_cancelled == 1 ? "Y" : "N",
//                 BillingParty = x.tth_billing_party,
//                 InvoiceDate = x.tth_invoice_date,
//                 FullyPaidDate = x.tth_fully_paid_date,
//                 Currency = x.tth_ts_currency,
//                 InvoiceAmt = x.tth_ts_total,
//                 OutstandingAmt = x.tth_outstanding_amount,
//                 Type = x.tth_type,
//                 Status = "待开票",
//                 Description = x.tth_desc
//             });
//         var list = await query.ToListAsync();
//         output.list = list;
//         return output;
//     }

//     #endregion

//     #region 根据本地交易记录 RecordId，自动生成百望开票所需的 invoice JSON
//     /// <summary>
//     /// 根据本地交易记录 RecordId，自动生成百望开票所需的 invoice JSON
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BuildBaiwangInvoiceJsonOutput> BuildBaiwangInvoiceJsonFromRecordAsync(BuildBaiwangInvoiceJsonInput input)
//     {
//         if (input == null)
//         {
//             throw new AppException("input is required.");
//         }

//         if (input.RecordId <= 0)
//         {
//             throw new AppException("recordId must be a positive TTH Id.");
//         }

//         var sellerTaxNo = NormalizeInput(input.SellerTaxNo);
//         if (string.IsNullOrEmpty(sellerTaxNo))
//         {
//             throw new AppException("sellerTaxNo is required.");
//         }

//         var userSession = await _sessionManager.UserSession();

//         ////测试
//         //var (companyPk, branchPk) = await GetCompanyBranchForBaiwangAsync();
//         //userSession.company_pk = companyPk;
//         //userSession.branch_pk = branchPk;

//         if (string.IsNullOrWhiteSpace(userSession?.company_pk))
//         {
//             throw new AppException(L("UserCompanyNotFound"));
//         }

//         var companyPk = userSession.company_pk;
//         var branchPk = userSession.branch_pk;
//         var tth = await _tthTransactionHeaderRepository.GetAll()
//             .FirstOrDefaultAsync(x => x.Id == input.RecordId
//                                       && (x.tth_company == companyPk
//                                           || (!string.IsNullOrEmpty(branchPk) && x.tth_branch == branchPk)));

//         if (tth == null)
//         {
//             throw new AppException("Transaction header not found or not in your company/branch scope.");
//         }

//         var lines = await _ttlTransactionLinesRepository.GetAll()
//             .Where(x => x.ttl_tth == tth.pk && x.ttl_is_cancelled == 0)
//             .OrderBy(x => x.ttl_sequence ?? int.MaxValue)
//             .ThenBy(x => x.Id)
//             .ToListAsync();

//         if (lines.Count == 0)
//         {
//             throw new AppException("No active transaction lines found for this invoice; cannot build Baiwang payload.");
//         }

//         var orderDateTime = NormalizeOrderDateTimeForBaiwang(tth.tth_invoice_date);
//         var invoiceType = string.IsNullOrWhiteSpace(input.InvoiceType) ? "1" : input.InvoiceType.Trim();
//         var invoiceTypeCode =
//    tth.tth_sub_type == "FDA"
//        ? "01"   // 数电发票(增值税专用发票)
//        : tth.tth_sub_type == "FDB"
//            ? "02"   // 数电发票(普通发票)
//            : !string.IsNullOrWhiteSpace(input.InvoiceTypeCode)
//                ? input.InvoiceTypeCode
//                : "02";
//         var priceTaxMark = string.IsNullOrWhiteSpace(input.PriceTaxMark) ? "0" : input.PriceTaxMark.Trim();

//         var root = new JsonObject
//         {
//             ["orderNo"] = tth.tth_number ?? string.Empty,
//             ["orderDateTime"] = orderDateTime,
//             //["taxNo"] = sellerTaxNo,
//             ["taxNo"] = "338888888888SMB",//测试环境 模拟账户
//             ["buyerName"] = tth.tth_billing_party ?? string.Empty,
//             ["invoiceType"] = invoiceType,
//             ["invoiceTypeCode"] = invoiceTypeCode,
//             ["priceTaxMark"] = priceTaxMark,
//             ["callBackUrl"] = _facadeConfiguration.BaiwangCallBackUrl,//企业回调地址
//         };

//         var terminal = NormalizeInput(input.InvoiceTerminalCode);
//         if (!string.IsNullOrEmpty(terminal))
//         {
//             root["invoiceTerminalCode"] = terminal;
//         }

//         var jobNumber = NormalizeInput(tth.tth_job_number);
//         if (!string.IsNullOrEmpty(jobNumber))
//         {
//             root["bizOrderNo"] = jobNumber;
//         }

//         var detailArray = new JsonArray();
//         var lineNo = 1;
//         foreach (var line in lines)
//         {
//             var total = line.ttl_ts_amount ?? 0m;// total：价税合计金额
//             var tax = line.ttl_gstvat ?? 0m;// tax：税额。
//             var excl = total - tax;  // excl：不含税金额 = 价税合计 - 税额。
//             if (excl < 0)
//             {
//                 excl = total;
//                 tax = 0;
//             }

//             var qtyVal = line.ttl_unit_qty is > 0 ? line.ttl_unit_qty.Value : 1m;

//             var rate = NormalizeVatTaxRate(line.ttl_vat_tax_rate ?? 0m);
//             var goodsName = TruncateForBaiwang(string.IsNullOrWhiteSpace(line.ttl_desc) ? line.ttl_charge_code : line.ttl_desc, 90);
//             if (string.IsNullOrEmpty(goodsName))
//             {
//                 goodsName = "Charge line";
//             }

//             var lineObj = new JsonObject
//             {
//                 ["goodsLineNo"] = lineNo.ToString(CultureInfo.InvariantCulture),
//                 ["goodsName"] = goodsName,
//                 //["goodsName"] = "国际货物运输代理服务费",
//                 ["goodsCode"] = "3040802010200000000",
//                 ["goodsQuantity"] = FormatDecimalInvariant(qtyVal, 6),
//                 ["goodsPrice"] = FormatDecimalInvariant(excl / qtyVal, 6),
//                 ["goodsTaxRate"] = FormatDecimalInvariant(rate, 6),
//                 ["goodsTotalPrice"] = FormatDecimalInvariant(excl, 2),
//                 ["goodsTotalTax"] = FormatDecimalInvariant(tax, 2),
//                 ["goodsTotalPriceTax"] = FormatDecimalInvariant(total, 2),
//                 ["invoiceLineNature"] = "0"
//             };

//             detailArray.Add(lineObj);
//             lineNo++;
//         }

//         root["invoiceDetailList"] = detailArray;

//         if (input.Overrides.HasValue && input.Overrides.Value.ValueKind == JsonValueKind.Object)
//         {
//             MergeJsonObject(root, input.Overrides.Value);
//         }

//         var json = root.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
//         using var doc = JsonDocument.Parse(json);
//         return new BuildBaiwangInvoiceJsonOutput { Invoice = doc.RootElement.Clone() };
//     }
//     #endregion

//     #region 发票结果回调
//     public async Task<BaiwangCallbackResponse> HandleInvoiceCallbackAsync(BaiwangInvoiceCallbackInput input)
//     {
//         if (input == null)
//         {
//             return BaiwangCallbackResponse.Fail("A0010", "请求报文不正确：body is required.");
//         }

//         Logger.Info($"发票结果回调：Baiwang HandleInvoiceCallbackAsync input: {input.ToJsonString()}");

//         if (string.IsNullOrWhiteSpace(input.Method))
//         {
//             return BaiwangCallbackResponse.Fail("A0010", "请求报文不正确：method is required.");
//         }

//         var isInvoiceCallback =
//      string.Equals(input.Method, "baiwang.s.callback.invoice", StringComparison.OrdinalIgnoreCase)
//      || string.Equals(input.Method, "baiwang.s.output.callback.invoice", StringComparison.OrdinalIgnoreCase);

//         var isRedConfirmCallback =
//             string.Equals(input.Method, "baiwang.s.callback.redconfirm", StringComparison.OrdinalIgnoreCase);
//         if (!isInvoiceCallback && !isRedConfirmCallback)
//         {
//             return BaiwangCallbackResponse.Fail("A0011", $"不支持的回调业务类型：{input.Method}");
//         }

//         if (string.IsNullOrWhiteSpace(input.Type))
//         {
//             return BaiwangCallbackResponse.Fail("A0010", "请求报文不正确：type is required.");
//         }

//         if (input.Type != "01" && input.Type != "02")
//         {
//             return BaiwangCallbackResponse.Fail("A0010", "请求报文不正确：type must be 01 or 02.");
//         }

//         if (string.IsNullOrWhiteSpace(input.TaxNo))
//         {
//             return BaiwangCallbackResponse.Fail("A0010", "请求报文不正确：taxNo is required.");
//         }

//         if (string.IsNullOrWhiteSpace(input.Data))
//         {
//             return BaiwangCallbackResponse.Fail("A0010", "请求报文不正确：data is required.");
//         }

//         BaiwangInvoiceCallbackData data;

//         try
//         {
//             data = JsonSerializer.Deserialize<BaiwangInvoiceCallbackData>(
//                 input.Data,
//                 new JsonSerializerOptions
//                 {
//                     PropertyNameCaseInsensitive = true
//                 });
//         }
//         catch (JsonException ex)
//         {
//             return BaiwangCallbackResponse.Fail("A0010", $"请求报文不正确：data is invalid JSON. {ex.Message}");
//         }

//         if (data == null)
//             return BaiwangCallbackResponse.Fail("A0010", "请求报文不正确：data is empty.");

//         var hasNormalInvoiceKey =
//      !string.IsNullOrWhiteSpace(data.SerialNo)
//      || !string.IsNullOrWhiteSpace(data.OrderNo)
//      || !string.IsNullOrWhiteSpace(data.InvoiceNo)
//      || !string.IsNullOrWhiteSpace(data.DigitInvoiceNo);

//         var hasRedInvoiceKey =
//             !string.IsNullOrWhiteSpace(data.RedConfirmSerialNo)
//             || !string.IsNullOrWhiteSpace(data.RedInfoSerialNo);

//         if (!hasNormalInvoiceKey && !hasRedInvoiceKey)
//         {
//             return BaiwangCallbackResponse.Fail(
//                 "A0010",
//                 "请求报文不正确：serialNo/orderNo/invoiceNo/digitInvoiceNo/redConfirmSerialNo/redInfoSerialNo/redInvoiceNo 至少需要一个.");
//         }
//         try
//         {
//             if (isRedConfirmCallback)
//             {
//                 // 红冲确认回调：
//                 // 不新增 baiwang_invoice，只更新原蓝票记录的 red_xxx 字段
//                 await UpdateTthVatStatusByCallbackAsync(input, data)
//                     .ConfigureAwait(false);
//             }
//             else
//             {
//                 // 正常开票回调：
//                 // 更新蓝票结果字段
//                 if (hasNormalInvoiceKey)
//                 {
//                     await SaveInvoiceCallbackResultAsync(input, data).ConfigureAwait(false);
//                 }

//                 await UpdateTthVatStatusByCallbackAsync(input, data).ConfigureAwait(false);
//             }

//             await CurrentUnitOfWork.SaveChangesAsync()
//                 .ConfigureAwait(false);

//             return BaiwangCallbackResponse.Ok();
//         }
//         catch (Exception ex)
//         {
//             Logger.Error($"Baiwang HandleInvoiceCallbackAsync failed: {ex}");
//             return BaiwangCallbackResponse.Fail("B9999", $"系统处理失败：{ex.Message}");
//         }
//     }
//     /// <summary>
//     /// 保存发票回调结果：优先更新 Create VAT Invoice 阶段生成的 baiwang_invoice，找不到时兜底新增
//     /// </summary>
//     /// <param name="callback"></param>
//     /// <param name="data"></param>
//     /// <returns></returns>
//     private async Task SaveInvoiceCallbackResultAsync(BaiwangInvoiceCallbackInput callback, BaiwangInvoiceCallbackData data)
//     {
//         //只处理正常开票回调，不处理红冲
//         if (string.Equals(callback.Method, "baiwang.s.callback.redconfirm", StringComparison.OrdinalIgnoreCase))
//         {
//             return;
//         }
//         var entity = await FindExistingInvoiceAsync(
//         data.SerialNo,
//         data.OrderNo,
//         data.InvoiceNo,
//         data.DigitInvoiceNo,
//         data.BizOrderNo
//     ).ConfigureAwait(false);
//         if (entity == null)
//         {
//             // 理论上 Create VAT Invoice 后应该已经有 baiwang_invoice
//             // 如果找不到，可以选择返回错误，或者保底新增
//             entity = new BAIWANG_INVOICE
//             {
//                 pk = Guid.NewGuid().ToString("N"),
//                 is_cancelled = 0,
//                 CreationTime = DateTime.UtcNow,
//                 CreatorUserId = AbpSession.UserId
//             };
//         }

//         entity.serial_no = data.SerialNo;
//         entity.order_no = data.OrderNo;
//         entity.biz_order_no = data.BizOrderNo;
//         entity.invoice_no = data.InvoiceNo;
//         entity.digit_invoice_no = data.DigitInvoiceNo;
//         entity.status = data.Status;
//         entity.status_message = data.StatusMessage;
//         entity.invoice_time = data.InvoiceTime;
//         entity.invoice_total_price_tax = data.InvoiceTotalPriceTax;
//         entity.buyer_name = data.BuyerName;
//         entity.seller_name = data.SellerName;
//         entity.tax_no = data.TaxNo;
//         entity.pdf_url = data.PdfUrl;
//         entity.deliver_short_url = data.DeliverShortUrl;

//         entity.buyer_tax_no = data.BuyerTaxNo;
//         entity.seller_tax_no = data.TaxNo;

//         if (callback.Type == "01" && data.Status == "01")
//         {
//             entity.vat_status = "Invoiced";
//             entity.success_time = DateTime.UtcNow;
//             entity.error_code = null;
//             entity.error_message = null;
//         }
//         else
//         {
//             entity.vat_status = "InvoiceFailed";
//             entity.error_code = data.Status;
//             entity.error_message = data.StatusMessage;
//         }

//         entity.LastModificationTime = DateTime.UtcNow;
//         entity.LastModifierUserId = AbpSession.UserId;

//         if (entity.Id > 0)
//         {
//             await _baiwangInvoiceRepository.UpdateAsync(entity)
//                 .ConfigureAwait(false);
//         }
//         else
//         {
//             await _baiwangInvoiceRepository.InsertAsync(entity)
//                 .ConfigureAwait(false);
//         }
//     }
//     /// <summary>
//     /// 查找 baiwang invoice 是否存在
//     /// </summary>
//     /// <param name="serialNo"></param>
//     /// <param name="orderNo"></param>
//     /// <param name="invoiceNo"></param>
//     /// <param name="digitInvoiceNo"></param>
//     /// <param name="bizOrderNo"></param>
//     /// <returns></returns>
//     private async Task<BAIWANG_INVOICE> FindExistingInvoiceAsync(string serialNo, string orderNo, string invoiceNo, string digitInvoiceNo, string bizOrderNo = null)
//     {
//         var query = _baiwangInvoiceRepository.GetAll()
//        .Where(x => x.is_cancelled == 0);

//         // 1. 优先 serial_no
//         if (!string.IsNullOrWhiteSpace(serialNo))
//         {
//             var entity = await query
//                 .FirstOrDefaultAsync(x => x.serial_no == serialNo)
//                 .ConfigureAwait(false);

//             if (entity != null) return entity;
//         }
//         // 2. Create 时一般已经存了 order_no / biz_order_no
//         if (!string.IsNullOrWhiteSpace(orderNo) && !string.IsNullOrWhiteSpace(bizOrderNo))
//         {
//             var entity = await query
//                 .OrderByDescending(x => x.Id)
//                 .FirstOrDefaultAsync(x =>
//                     x.order_no == orderNo &&
//                     x.biz_order_no == bizOrderNo)
//                 .ConfigureAwait(false);

//             if (entity != null) return entity;
//         }

//         // 3. order_no 找 Draft / Submitting 的本地草稿单
//         if (!string.IsNullOrWhiteSpace(orderNo))
//         {
//             var entity = await query
//                 .OrderByDescending(x => x.Id)
//                 .FirstOrDefaultAsync(x =>
//                     x.order_no == orderNo &&
//                     (x.vat_status == "Draft" ||
//                      x.vat_status == "Submitting" ||
//                      x.vat_status == "Submitted"))
//                 .ConfigureAwait(false);

//             if (entity != null) return entity;
//         }

//         // 4. invoice_no
//         if (!string.IsNullOrWhiteSpace(invoiceNo))
//         {
//             var entity = await query
//                 .FirstOrDefaultAsync(x => x.invoice_no == invoiceNo)
//                 .ConfigureAwait(false);

//             if (entity != null) return entity;
//         }

//         // 5. digit_invoice_no
//         if (!string.IsNullOrWhiteSpace(digitInvoiceNo))
//         {
//             var entity = await query
//                 .FirstOrDefaultAsync(x => x.digit_invoice_no == digitInvoiceNo)
//                 .ConfigureAwait(false);

//             if (entity != null) return entity;
//         }

//         return null;
//     }

//     /// <summary>
//     /// baiwang invoice callback update tth_transaction_header
//     /// </summary>
//     /// <param name="callback"></param>
//     /// <param name="data"></param>
//     /// <returns></returns>
//     private async Task UpdateTthVatStatusByCallbackAsync(BaiwangInvoiceCallbackInput callback, BaiwangInvoiceCallbackData data)
//     {
//         #region 红冲回调

//         // 1. 先判断是否红冲回调
//         var isRedConfirmCallback =
//       string.Equals(
//           callback.Method,
//           "baiwang.s.callback.redconfirm",
//           StringComparison.OrdinalIgnoreCase);

//         // 1. 红冲确认回调：按 red_order_no / red_serial_no 找原蓝票记录
//         if (isRedConfirmCallback)
//         {
//             var baiwangInvoice = await _baiwangInvoiceRepository.GetAll()
//                 .Where(x => x.is_cancelled == 0)
//                 .Where(x => x.red_order_no == data.OrderNo)
//                 .Where(x=> x.red_serial_no == data.RedConfirmSerialNo)
//                     //x.red_order_no == data.OrderNo
//                     //|| x.red_serial_no == data.RedConfirmSerialNo
//                     //|| x.red_serial_no == data.RedInfoSerialNo)
//                 .OrderByDescending(x => x.Id)
//                 .FirstOrDefaultAsync();

//             if (baiwangInvoice == null)
//             {
//                 Logger.Warn(
//                     $"Red confirm callback cannot find baiwang_invoice. " +
//                     $"orderNo={data.OrderNo}, redConfirmSerialNo={data.RedConfirmSerialNo}, redInfoSerialNo={data.RedInfoSerialNo}");

//                 return;
//             }

//             TTH_TRANSACTION_HEADER redTth = null;

//             if (!string.IsNullOrWhiteSpace(baiwangInvoice.tth_pk))
//             {
//                 redTth = await _tthTransactionHeaderRepository.GetAll()
//                     .FirstOrDefaultAsync(x => x.pk == baiwangInvoice.tth_pk)
//                     .ConfigureAwait(false);
//             }

//             if (redTth == null &&
//                 !string.IsNullOrWhiteSpace(baiwangInvoice.order_no))
//             {
//                 redTth = await _tthTransactionHeaderRepository.GetAll()
//                     .FirstOrDefaultAsync(x => x.tth_number == baiwangInvoice.order_no)
//                     .ConfigureAwait(false);
//             }

//             if (redTth == null)
//             {
//                 Logger.Warn(
//                     $"Red confirm callback cannot find tth. " +
//                     $"baiwangInvoicePk={baiwangInvoice.pk}, tthPk={baiwangInvoice.tth_pk}");

//                 return;
//             }

//             await UpdateRedInvoiceCallbackStatusAsync(redTth, callback, data).ConfigureAwait(false);

//             return;
//         }

//         #endregion

//         #region 蓝票回调

//         // 2. 普通蓝票回调：优先从 baiwang_invoice.tth_pk 找 TTH
//         var normalInvoice = await FindExistingInvoiceAsync(
//             data.SerialNo,
//             data.OrderNo,
//             data.InvoiceNo,
//             data.DigitInvoiceNo,
//             data.BizOrderNo
//         ).ConfigureAwait(false);

//         TTH_TRANSACTION_HEADER tth = null;

//         if (normalInvoice != null && !string.IsNullOrWhiteSpace(normalInvoice.tth_pk))
//         {
//             tth = await _tthTransactionHeaderRepository.GetAll()
//                 .FirstOrDefaultAsync(x => x.pk == normalInvoice.tth_pk)
//                 .ConfigureAwait(false);
//         }

//         if (tth == null)
//         {
//             tth = await FindTthByNormalInvoiceCallbackAsync(data)
//                 .ConfigureAwait(false);
//         }

//         if (tth == null)
//             return;

//         if (callback.Type == "01" && data.Status == "01")
//         {
//             tth.tth_vat_status = "Invoiced";

//             if (!string.IsNullOrWhiteSpace(data.SerialNo))
//                 tth.tth_baiwang_serial_no = data.SerialNo;

//             tth.tth_tax_invoice_number =
//                 !string.IsNullOrWhiteSpace(data.DigitInvoiceNo)
//                     ? data.DigitInvoiceNo
//                     : !string.IsNullOrWhiteSpace(data.InvoiceNo)
//                         ? data.InvoiceNo
//                         : tth.tth_tax_invoice_number;
//         }
//         else
//         {
//             tth.tth_vat_status = "InvoiceFailed";
//         }


//         await _tthTransactionHeaderRepository.UpdateAsync(tth).ConfigureAwait(false);
//         #endregion
//     }
//     /// <summary>
//     /// 新增正常开票查 TTH 的方法
//     /// </summary>
//     /// <param name="data"></param>
//     /// <returns></returns>
//     private async Task<TTH_TRANSACTION_HEADER> FindTthByNormalInvoiceCallbackAsync(BaiwangInvoiceCallbackData data)
//     {
//         var query = _tthTransactionHeaderRepository.GetAll();

//         if (!string.IsNullOrWhiteSpace(data.SerialNo))
//         {
//             var tth = await query
//                 .FirstOrDefaultAsync(x => x.tth_baiwang_serial_no == data.SerialNo)
//                 .ConfigureAwait(false);

//             if (tth != null) return tth;
//         }

//         if (!string.IsNullOrWhiteSpace(data.OrderNo))
//         {
//             var tth = await query
//                 .FirstOrDefaultAsync(x => x.tth_number == data.OrderNo
//                                           || x.tth_tax_invoice_number == data.OrderNo)
//                 .ConfigureAwait(false);

//             if (tth != null) return tth;
//         }

//         if (!string.IsNullOrWhiteSpace(data.InvoiceNo))
//         {
//             var tth = await query
//                 .FirstOrDefaultAsync(x => x.tth_tax_invoice_number == data.InvoiceNo)
//                 .ConfigureAwait(false);

//             if (tth != null) return tth;
//         }

//         if (!string.IsNullOrWhiteSpace(data.DigitInvoiceNo))
//         {
//             var tth = await query
//                 .FirstOrDefaultAsync(x => x.tth_tax_invoice_number == data.DigitInvoiceNo)
//                 .ConfigureAwait(false);

//             if (tth != null) return tth;
//         }

//         return null;
//     }
//     /// <summary>
//     /// 红冲回调处理
//     /// </summary>
//     /// <param name="tth"></param>
//     /// <param name="callback"></param>
//     /// <param name="data"></param>
//     /// <returns></returns>
//     private async Task UpdateRedInvoiceCallbackStatusAsync(TTH_TRANSACTION_HEADER tth, BaiwangInvoiceCallbackInput callback, BaiwangInvoiceCallbackData data)
//     {
//         var baiwangInvoice = await _baiwangInvoiceRepository.GetAll()
//           .Where(x => x.is_cancelled == 0)
//           .Where(x =>x.tth_pk == tth.pk)
//           .Where(x=> x.red_order_no == data.OrderNo)
//            .Where(x => x.red_serial_no == data.RedConfirmSerialNo)
//           .OrderByDescending(x => x.Id)
//           .FirstOrDefaultAsync()
//           .ConfigureAwait(false);

//         var redStatus = !string.IsNullOrWhiteSpace(data.RedConfirmStatus)
//             ? data.RedConfirmStatus
//             : data.Status;

//         var redMessage = !string.IsNullOrWhiteSpace(data.RedConfirmMessage)
//             ? data.RedConfirmMessage
//             : data.StatusMessage;

//         if (redStatus == "01")
//         {
//             tth.tth_vat_status = "Voided";

//             if (baiwangInvoice != null)
//             {
//                 baiwangInvoice.vat_status = "Voided";

//                 baiwangInvoice.red_status = redStatus;
//                 baiwangInvoice.red_status_message = redMessage;

//                 baiwangInvoice.red_serial_no = data.RedConfirmSerialNo;
//                 baiwangInvoice.red_order_no = data.OrderNo;
//                 baiwangInvoice.red_invoice_no = !string.IsNullOrWhiteSpace(data.RedInvoiceNo)
//                     ? data.RedInvoiceNo
//                     : data.InvoiceNo;
//                 baiwangInvoice.red_digit_invoice_no = !string.IsNullOrWhiteSpace(data.RedInvoiceNo)
//                     ? data.RedInvoiceNo
//                     : data.DigitInvoiceNo;

//                 if (!string.IsNullOrWhiteSpace(data.EntryTime))
//                     baiwangInvoice.red_invoice_time = Convert.ToDateTime(data.EntryTime);
//                 else if (!string.IsNullOrWhiteSpace(data.InvoiceTime))
//                     baiwangInvoice.red_invoice_time = Convert.ToDateTime(data.InvoiceTime);

//                 if (!string.IsNullOrWhiteSpace(data.InvoiceTotalPriceTax))
//                     baiwangInvoice.red_invoice_total_price_tax = Convert.ToDecimal(data.InvoiceTotalPriceTax);

//                 baiwangInvoice.red_pdf_url = data.PdfUrl;
//                 baiwangInvoice.red_deliver_short_url = data.DeliverShortUrl;

//                 baiwangInvoice.red_time = DateTime.UtcNow;
//                 baiwangInvoice.error_code = null;
//                 baiwangInvoice.error_message = null;
//                 baiwangInvoice.LastModificationTime = DateTime.UtcNow;
//                 baiwangInvoice.LastModifierUserId = AbpSession.UserId;

//                 await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice)
//                     .ConfigureAwait(false);
//             }
//         }
//         else
//         {
//             tth.tth_vat_status = "RedFailed";

//             if (baiwangInvoice != null)
//             {
//                 baiwangInvoice.vat_status = "RedFailed";
//                 baiwangInvoice.red_status = redStatus;
//                 baiwangInvoice.red_status_message = redMessage;
//                 baiwangInvoice.error_code = redStatus;
//                 baiwangInvoice.error_message = redMessage;
//                 baiwangInvoice.LastModificationTime = DateTime.UtcNow;
//                 baiwangInvoice.LastModifierUserId = AbpSession.UserId;

//                 await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice)
//                     .ConfigureAwait(false);
//             }
//         }

//         tth.LastModificationTime = DateTime.UtcNow;
//         tth.LastModifierUserId = AbpSession.UserId;

//         await _tthTransactionHeaderRepository.UpdateAsync(tth).ConfigureAwait(false);
//     }
//     #endregion

//     #region 保存开票结果
//     public async Task<SaveBaiwangInvoiceQueryResultOutput> SaveBaiwangInvoiceQueryResultAsync(
//     SaveBaiwangInvoiceQueryResultInput input)
//     {
//         if (input == null)
//         {
//             throw new AppException("input is required.");
//         }

//         if (input.QueryResult.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
//         {
//             throw new AppException("queryResult is required.");
//         }

//         var invoices = ExtractInvoiceElements(input.QueryResult);
//         if (invoices.Count == 0)
//         {
//             throw new AppException("No invoices found in Baiwang query result.");
//         }

//         var output = new SaveBaiwangInvoiceQueryResultOutput();

//         foreach (var invoiceEl in invoices)
//         {
//             var serialNo = GetFirstJsonString(invoiceEl, "serialNo");
//             var orderNo = GetFirstJsonString(invoiceEl, "orderNo");
//             var bizOrderNo = GetFirstJsonString(invoiceEl, "bizOrderNo");
//             var invoiceNo = GetFirstJsonString(invoiceEl, "invoiceNo");
//             var digitInvoiceNo = GetFirstJsonString(invoiceEl, "digitInvoiceNo");
//             var status = GetFirstJsonString(invoiceEl, "status");
//             var statusMessage = GetFirstJsonString(invoiceEl, "statusMessage");
//             var invoiceTimeText = GetFirstJsonString(invoiceEl, "invoiceTime");
//             var invoiceTotalPriceTaxText = GetFirstJsonString(invoiceEl, "invoiceTotalPriceTax");
//             var buyerName = GetFirstJsonString(invoiceEl, "buyerName");
//             var sellerName = GetFirstJsonString(invoiceEl, "sellerName");
//             var taxNo = GetFirstJsonString(invoiceEl, "taxNo");
//             var pdfUrl = GetFirstJsonString(invoiceEl, "pdfUrl");
//             var deliverShortUrl = GetFirstJsonString(invoiceEl, "deliverShortUrl");

//             if (string.IsNullOrWhiteSpace(serialNo)
//                 && string.IsNullOrWhiteSpace(orderNo)
//                 && string.IsNullOrWhiteSpace(invoiceNo))
//             {
//                 continue;
//             }

//             var invoiceTime = ParseNullableDateTime(invoiceTimeText);
//             var invoiceTotalPriceTax = ParseNullableDecimal(invoiceTotalPriceTaxText);

//             var rawInvoiceJson = invoiceEl.GetRawText();

//             var entity = await FindExistingBaiwangInvoiceResultAsync(
//                 serialNo,
//                 orderNo,
//                 invoiceNo);

//             var isNew = entity == null;

//             if (isNew)
//             {
//                 entity = new BAIWANG_INVOICE_RESULT
//                 {
//                     created_time = DateTime.Now
//                 };
//             }
//             else
//             {
//                 entity.updated_time = DateTime.Now;
//             }

//             entity.serial_no = serialNo;
//             entity.order_no = orderNo;
//             entity.biz_order_no = bizOrderNo;
//             entity.invoice_no = invoiceNo;
//             entity.digit_invoice_no = digitInvoiceNo;
//             entity.status = status;
//             entity.status_message = statusMessage;
//             entity.invoice_time = invoiceTime;
//             entity.invoice_total_price_tax = invoiceTotalPriceTax;
//             entity.buyer_name = buyerName;
//             entity.seller_name = sellerName;
//             entity.tax_no = taxNo;
//             entity.pdf_url = pdfUrl;
//             entity.deliver_short_url = deliverShortUrl;
//             entity.raw_invoice_json = rawInvoiceJson;

//             if (input.SavePdfBase64 && !string.IsNullOrWhiteSpace(pdfUrl))
//             {
//                 try
//                 {
//                     entity.pdf_base64 = await _client.DownloadFileAsBase64Async(pdfUrl)
//       .ConfigureAwait(false);

//                     entity.file_save_status = "Success";
//                     entity.file_save_error = null;
//                 }
//                 catch (Exception ex)
//                 {
//                     /*
//                      * 这里建议不要因为 PDF 下载失败导致整张发票信息保存失败。
//                      * 发票核心信息先入库，PDF Base64 后续可以重试补写。
//                      */
//                     entity.file_save_status = "Failed";
//                     entity.file_save_error = ex.Message;
//                 }
//             }
//             else if (string.IsNullOrWhiteSpace(pdfUrl))
//             {
//                 entity.file_save_status = "NoPdfUrl";
//                 entity.file_save_error = "Baiwang query result does not contain pdfUrl.";
//             }

//             if (isNew)
//             {
//                 //await _baiwangInvoiceResultRepository.InsertAsync(entity)
//                 //    .ConfigureAwait(false);

//                 output.SavedCount++;
//             }
//             else
//             {
//                 //await _baiwangInvoiceResultRepository.UpdateAsync(entity)
//                 //    .ConfigureAwait(false);

//                 output.UpdatedCount++;
//             }

//             if (!string.IsNullOrWhiteSpace(serialNo))
//             {
//                 output.SerialNos.Add(serialNo);
//             }
//         }

//         return output;
//     }
//     #endregion

//     #region invoice title
//     public async Task<InvoicePreviewDto> GetInvoicePreviewAsync(InvoiceTitleQueryInput input)
//     {
//         //销方登陆人branch
//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));
//         //userSession.branch_pk = "2A1917B1-51A9-4033-B128-CE4095FCC1FD";

//         var userBranchPk = userSession.branch_pk;
//         //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         var tthHeader = _tthTransactionHeaderRepository.GetAllReadonly()
//             .Where(x => x.tth_is_cancelled == 0)
//             .WhereIf(input.Id.HasValue, x => x.Id == input.Id)
//             .WhereIf(!string.IsNullOrEmpty(input.Pk), x => x.pk == input.Pk)
//             .WhereIf(!string.IsNullOrEmpty(input.ConsolidatedInvoiceRef), x => x.tth_consolidated_invoice_ref == input.ConsolidatedInvoiceRef)
//             .WhereIf(!string.IsNullOrEmpty(input.JobNumber), x => x.tth_job_number == input.JobNumber)
//             .Where(x => x.tth_ledger == "AR" || x.tth_ledger == "AP")
//             .Where(x => x.tth_type == "INV")
//             .WhereIf(!string.IsNullOrEmpty(input.Ledger), x => x.tth_ledger == input.Ledger)
//             .WhereIf(!string.IsNullOrEmpty(input.Type), x => x.tth_type == input.Type)
//             .WhereIf(!string.IsNullOrEmpty(input.SubType), x => x.tth_sub_type == input.SubType)
//             .WhereIf(!string.IsNullOrEmpty(input.Number), x => x.tth_number == input.Number)
//             .FirstOrDefault();

//         if (tthHeader == null)
//         {
//             throw new AppException(("tthHeader Not Found"));
//         }

//         var seller = await GetSellerInvoiceTitleAsync();
//         var byuer = await GetBuyerInvoiceTitleAsync(tthHeader.tth_billing_party);
//         var tempLine = _repositoryService.TtlTempLinesRepository.GetAllReadonly()
//                   .FirstOrDefault(x => x.ttl_branch == tthHeader.tth_branch);
//         var job = _repositoryService.JobJobRepository.GetAllReadonly()
//             .FirstOrDefault(x => x.pk == tempLine.ttl_job && x.job_branch == tthHeader.tth_branch);
//         if (job == null)
//         {
//             throw new AppException("job not found for draft invoice.");
//         }

//         SHP_SHIPMENT shipment = null;
//         if (job.job_parent_table_code == "SHP" && !string.IsNullOrWhiteSpace(job.job_parent_id))
//         {
//             shipment = _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == job.job_parent_id);
//         }
//         var consol = _repositoryService.ConConsolRepository.GetAllReadonly()
//         .Where(x => x.con_is_cancelled == 0 && _repositoryService.CslConShipRepository.GetAllReadonly()
//         .Any(s => s.csl_consol == x.pk && _repositoryService.ShpShipmentRepository.GetAllReadonly()
//         .Any(t => t.pk == shipment.pk && t.pk == s.csl_shipment)))
//         .OrderByDescending(x => x.CreationTime)
//         .ThenByDescending(x => x.Id)
//         .FirstOrDefault();

//         var docData = _repositoryService.JobDocDataRepository.GetAllReadonly()
//            .Where(x => x.parent_table == "SHP" && x.related_key == shipment.pk)
//            .OrderByDescending(x => x.CreationTime)
//            .ThenByDescending(x => x.Id)
//            .FirstOrDefault();

//         var billNo = !string.IsNullOrWhiteSpace(docData?.housebill_number) ? docData.housebill_number
//         : !string.IsNullOrWhiteSpace(shipment.shp_house_bill) ? shipment.shp_house_bill
//         : consol?.con_master_bill_num ?? string.Empty;

//         var shipmentInfo = BuildInvoiceShipmentInfo(_repositoryService, shipment);
//         var remark =
//             $"银行 {seller.SellerBankAccount} \r\n " +
//             $"提单号：{shipmentInfo.BillNo}\r\n" +
//             $"船名：{shipmentInfo.VesselName}   航次：{shipmentInfo.VoyageNo}\r\n" +
//             $"起运地：{shipmentInfo.Origin}   目的地：{shipmentInfo.Destination}";

//         var data = new InvoicePreviewDto
//         {
//             Seller = seller,
//             Buyer = byuer,
//             Shipment = shipmentInfo,
//             Remark = remark
//         };

//         return data;
//     }

//     /// <summary>
//     /// 查询销方信息
//     /// 根据 当前登陆人的 BranchPk信息去查询
//     /// </summary>
//     /// <returns></returns>
//     public async Task<SellerInvoiceTitleDto> GetSellerInvoiceTitleAsync()
//     {
//         SellerInvoiceTitleDto seller = new SellerInvoiceTitleDto();
//         //销方登陆人branch
//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));
//         //userSession.branch_pk = "2A1917B1-51A9-4033-B128-CE4095FCC1FD";

//         var userBranchPk = userSession.branch_pk;
//         //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         if (string.IsNullOrEmpty(userBranchPk))
//         {
//             throw new AppException(("userBranchPk Cannot be empty"));
//         }
//         var branch = _repositoryService.SysBranchRepository.GetAllReadonly()
//             .Where(x => x.pk == userBranchPk)
//             .Where(x => x.is_active == 1)
//             .FirstOrDefault();

//         if (branch == null)
//         {
//             return seller;
//         }

//         var company = _repositoryService.SysCompanyRepository.GetAllReadonly()
//             .Where(x => x.org_code == branch.org_code)
//             .Where(x => x.is_active == 1)
//             .FirstOrDefault() ?? new SYS_COMPANY();

//         var bank = _repositoryService.BankRepository.GetAllReadonly()
//             .Where(x => x.company == company.pk)
//             .Where(x => x.is_active == 1)
//             .FirstOrDefault() ?? new BANK();

//         var orgHeader = _repositoryService.OrgHeaderRepository.GetAllReadonly()
//             .Where(x => x.org_code == branch.org_code)
//             .Where(x => x.org_is_active == 1)
//             .FirstOrDefault();

//         if (orgHeader == null)
//         {
//             return seller;
//         }

//         var orgAddress = _repositoryService.OrgAddressRepository.GetAllReadonly()
//             .Where(x => x.org_header == orgHeader.pk)
//             .Where(x => x.addr_language == "ZH-CN")
//             //.Where(x => x.address_type == "APM")
//             .Where(x => x.is_active == 1)
//             .FirstOrDefault() ?? new ORG_ADDRESS();

//         //查询映射到ORG_TAX_CODE
//         var OrgTaxCodeInfo = await GetOrgTaxCode(orgHeader.pk, "VAT") ?? new ORG_TAX_CODE();

//         return seller = new SellerInvoiceTitleDto
//         {
//             SellerCompanyCode = company.org_code,
//             SellerCompanyName = orgAddress.company_name,
//             SellerTaxNo = OrgTaxCodeInfo.cus_code,
//             SellerBranchCode = userSession.branch_code,
//             SellerTitleName = orgAddress.company_name,
//             SellerAddress = string.Join(" ",
//              new[]
//              {
//                 orgAddress.address1,
//                 orgAddress.address2,
//                 orgAddress.address3,
//                 orgAddress.city,
//                 orgAddress.state,
//                 orgAddress.postal_code
//              }
//              .Where(x => !string.IsNullOrWhiteSpace(x))),
//             SellerPhone = orgAddress.phone,
//             SellerBankAccount = bank.account_num,
//             SellerBankName = bank.bank_name
//         };
//     }

//     /// <summary>
//     /// 查询购方信息（客户信息）
//     /// AR场景下，根据 Debtor / Billing Party 查询客户开票信息
//     /// </summary>
//     /// <returns></returns>
//     public async Task<BuyerInvoiceTitleDto> GetBuyerInvoiceTitleAsync(string OrgHeaderCode)
//     {
//         BuyerInvoiceTitleDto buyer = new BuyerInvoiceTitleDto();

//         var orgHeader = _repositoryService.OrgHeaderRepository.GetAllReadonly()
//             .Where(x => x.org_code == OrgHeaderCode)
//             .Where(x => x.org_is_active == 1)
//             .FirstOrDefault();

//         if (orgHeader == null)
//         {
//             return buyer;
//         }

//         var company = _repositoryService.SysCompanyRepository.GetAllReadonly()
//     .Where(x => x.org_code == orgHeader.org_code)
//     .Where(x => x.is_active == 1)
//     .FirstOrDefault() ?? new SYS_COMPANY();

//         var bank = _repositoryService.BankRepository.GetAllReadonly()
//                  .Where(x => x.company == company.pk)
//                  .Where(x => x.is_active == 1)
//                  .FirstOrDefault() ?? new BANK();

//         var orgAddress = _repositoryService.OrgAddressRepository.GetAllReadonly()
//             .Where(x => x.org_header == orgHeader.pk)
//             .Where(x => x.addr_language == "ZH-CN")
//             //.Where(x => x.address_type == "ARM")
//             .Where(x => x.is_active == 1)
//             .FirstOrDefault() ?? new ORG_ADDRESS();

//         //查询映射到ORG_TAX_CODE
//         var OrgTaxCodeInfo = await GetOrgTaxCode(orgHeader.pk, "VAT") ?? new ORG_TAX_CODE();

//         return buyer = new BuyerInvoiceTitleDto
//         {
//             BuyerBillingPartyCode = OrgHeaderCode,
//             BuyerCode = company.org_code,
//             BuyerName = orgAddress.company_name,
//             BuyerTaxNo = OrgTaxCodeInfo.cus_code,
//             BuyerAddress = string.Join(" ",
//              new[]
//              {
//                 orgAddress.address1,
//                 orgAddress.address2,
//                 orgAddress.address3,
//                 orgAddress.city,
//                 orgAddress.state,
//                 orgAddress.postal_code
//              }
//              .Where(x => !string.IsNullOrWhiteSpace(x))),
//             BuyerContact = orgAddress.phone,
//             BuyerClientNumber = bank.account_num,
//             BuyerCurrency = bank.currency,
//         };
//     }

//     /// <summary>
//     /// 根据OrgHeaderPk和CodeType 查询OrgTaxCode信息
//     /// </summary>
//     /// <param name="OrgHeaderPk"></param>
//     /// <param name="CodeType"></param>
//     /// <returns></returns>
//     public async Task<ORG_TAX_CODE> GetOrgTaxCode(string OrgHeaderPk, string CodeType)
//     {
//         if (string.IsNullOrWhiteSpace(OrgHeaderPk))
//         {
//             Logger.Warn("查询 GetOrgTaxCode，OrgHeaderPk 不能为空");
//             return null;
//         }

//         var dp = new Dapper.DynamicParameters();
//         dp.Add("OrgHeader", OrgHeaderPk.Trim());
//         dp.Add("CodeType", string.IsNullOrWhiteSpace(CodeType) ? "VAT" : CodeType.Trim());
//         const string sql = @"
// SELECT TOP 1
//        *
// FROM [dbo].[org_tax_code]
// WHERE org_header = @OrgHeader
//   AND code_type = @CodeType
// ORDER BY ID DESC";

//         var result = await _appSqlServerRepository.QueryAsync<ORG_TAX_CODE>(sql, dp);

//         return result?.FirstOrDefault();
//     }
//     #endregion

//     #region VAT Invoice  

//     #region create vat invoice
//     /// <summary>
//     /// create vat invoice
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task CreateVatInvoice(CreateVatInvoiceInput input)
//     {
//         if (input == null || string.IsNullOrWhiteSpace(input.InvoiceNo))
//             throw new AppException("InvoiceNo cannot be empty.");

//         if (input.Lines == null || !input.Lines.Any())
//             throw new AppException("VAT invoice lines cannot be empty.");

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession?.branch_pk;

//         //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         var tth = await _tthTransactionHeaderRepository.GetAll()
//             .FirstOrDefaultAsync(x =>
//                 x.tth_number == input.InvoiceNo &&
//                 x.tth_branch == userBranchPk);

//         if (tth == null)
//             throw new AppException("Transaction header not found.");

//         if (tth.tth_vat_status == "Draft")
//             throw new AppException("VAT invoice has already been Draft.");

//         if (tth.tth_vat_status == "Submitted")
//             throw new AppException("VAT invoice has already been Submitted.");

//         if (tth.tth_vat_status == "Invoiced")
//             throw new AppException("VAT invoice has already been Invoiced.");

//         var vatInvoiceNo = string.IsNullOrWhiteSpace(input.VatInvoiceNo)
//             ? input.InvoiceNo
//             : input.VatInvoiceNo;

//         var allSourcePks = input.Lines
//             .SelectMany(x => x.SourceLinePks ?? new List<string>())
//             .Distinct()
//             .ToList();

//         if (!allSourcePks.Any())
//             throw new AppException("Source lines cannot be empty.");

//         var sourceLines = await _ttlTransactionLinesRepository.GetAll()
//       .Where(x =>
//           allSourcePks.Contains(x.pk) &&
//           x.ttl_tth == tth.pk &&
//           x.ttl_is_cancelled == 0)
//       .ToListAsync();

//         if (sourceLines.Count != allSourcePks.Count)
//             throw new AppException("Some source lines were not found.");

//         // 如果之前已经 Create 过 Draft，则先作废旧的 baiwang_invoice 和 lines
//         var oldDraftInvoices = await _baiwangInvoiceRepository.GetAll()
//             .Where(x =>
//                 x.tth_pk == tth.pk &&
//                 x.is_cancelled == 0 &&
//                 x.vat_status == "Draft")
//             .ToListAsync();

//         foreach (var oldInvoice in oldDraftInvoices)
//         {
//             oldInvoice.is_cancelled = 1;
//             oldInvoice.LastModificationTime = DateTime.UtcNow;
//             oldInvoice.LastModifierUserId = AbpSession.UserId;
//             await _baiwangInvoiceRepository.UpdateAsync(oldInvoice);

//             var oldLines = await _baiwangInvoiceLinesRepository.GetAll()
//                 .Where(x =>
//                     x.baiwang_invoice_pk == oldInvoice.pk &&
//                     x.is_cancelled == 0)
//                 .ToListAsync();

//             foreach (var oldLine in oldLines)
//             {
//                 oldLine.is_cancelled = 1;
//                 oldLine.LastModificationTime = DateTime.UtcNow;
//                 oldLine.LastModifierUserId = AbpSession.UserId;
//                 await _baiwangInvoiceLinesRepository.UpdateAsync(oldLine);
//             }
//         }

//         var hasMerge = input.Lines.Any(x => x.SourceLinePks != null && x.SourceLinePks.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct().Count() > 1);
//         var baiwangInvoicePk = Guid.NewGuid().ToString();

//         var baiwangInvoice = new BAIWANG_INVOICE
//         {
//             pk = baiwangInvoicePk,
//             is_cancelled = 0,

//             tth_pk = tth.pk,
//             order_no = input.InvoiceNo,
//             biz_order_no = vatInvoiceNo,

//             branch_pk = tth.tth_branch,
//             company_pk = tth.tth_company,

//             vat_status = "Draft",
//             status = "Draft",

//             is_red_invoice = 0,

//             buyer_name = tth.tth_billing_party,
//             seller_name = null,

//             buyer_tax_no = null,
//             seller_tax_no = null,

//             remark = input.InvoiceRemark,

//             CreationTime = DateTime.UtcNow,
//             CreatorUserId = AbpSession.UserId
//         };

//         await _baiwangInvoiceRepository.InsertAsync(baiwangInvoice);
//         var lineNo = 1;

//         foreach (var lineInput in input.Lines)
//         {
//             var currentSourcePks = lineInput.SourceLinePks?
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Distinct()
//                 .ToList() ?? new List<string>();

//             if (!currentSourcePks.Any())
//                 throw new AppException("SourceLinePks cannot be empty.");

//             var currentSources = sourceLines
//                 .Where(x => currentSourcePks.Contains(x.pk))
//                 .ToList();

//             if (currentSources.Count != currentSourcePks.Count)
//                 throw new AppException("Source line mismatch.");

//             var first = currentSources.First();
//             var mergeGroup = Guid.NewGuid().ToString();
//             var displayPk = Guid.NewGuid().ToString();
//             var isMerged = currentSourcePks.Count > 1 ? 1 : 0;
//             var amount = lineInput.Amount;
//             var taxAmount = lineInput.VatTaxAmount ?? 0;
//             var amountWithTax = amount + taxAmount;
//             var baiwangLine = new BAIWANG_INVOICE_LINES
//             {
//                 pk = Guid.NewGuid().ToString(),
//                 is_cancelled = 0,
//                 baiwang_invoice_pk = baiwangInvoicePk,
//                 tth_pk = tth.pk,
//                 source_ttl_pk = string.Join(",", currentSourcePks),
//                 merge_group = mergeGroup,
//                 display_pk = displayPk,
//                 is_merged = isMerged,
//                 line_no = lineNo.ToString(),
//                 item_name = lineInput.VatItemName,
//                 goods_code = string.IsNullOrWhiteSpace(first.ttl_gstvat_tax_id)
//                     ? "3040802010200000000"
//                     : first.ttl_gstvat_tax_id,
//                 charge_code = first.ttl_charge_code,
//                 spec_model = lineInput.VatSpecModel,
//                 unit = lineInput.VatUnit,
//                 qty = Convert.ToInt32(lineInput.Qty),
//                 unit_price = lineInput.UnitPrice,
//                 amount = amount,
//                 tax_rate = lineInput.VatTaxRate,
//                 tax_amount = taxAmount,
//                 amount_with_tax = amountWithTax,
//                 currency = "CNY",
//                 job_pk = first.ttl_job,
//                 billing_party = first.ttl_billing_party ?? tth.tth_billing_party,
//                 branch_pk = first.ttl_branch ?? tth.tth_branch,
//                 company_pk = first.ttl_company ?? tth.tth_company,
//                 CreationTime = DateTime.UtcNow,
//                 CreatorUserId = AbpSession.UserId
//             };
//             await _baiwangInvoiceLinesRepository.InsertAsync(baiwangLine);
//             lineNo++;
//         }

//         tth.tth_tax_invoice_number = vatInvoiceNo;
//         tth.tth_vat_status = "Draft";
//         tth.tth_vat_has_merge = hasMerge ? 1 : 0;
//         tth.tth_baiwang_serial_no = baiwangInvoicePk;
//         tth.LastModificationTime = DateTime.UtcNow;
//         tth.LastModifierUserId = AbpSession.UserId;

//         await _tthTransactionHeaderRepository.UpdateAsync(tth);

//         await CurrentUnitOfWork.SaveChangesAsync();
//         //123123
//     }
//     #endregion

//     #region query vat invoice
//     /// <summary>
//     /// query vat invoice
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<List<QueryVatInvoiceDraftOutput>> QueryVatInvoiceDraft(QueryVatInvoiceDraftInput input)
//     {
//         if (input == null)
//             throw new AppException("input is required.");

//         var userSession = await _sessionManager.UserSession();

//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;
//         //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         /*
//      * 如果传了 ShpPk，说明用户要查这个 shipment 下所有 VAT invoice。
//      * shipment.pk -> JOB_JOB.job_parent_id
//      * JOB_JOB.pk -> TTH_TRANSACTION_HEADER.tth_job
//      */
//         List<string> shipmentJobPks = null;

//         if (!string.IsNullOrWhiteSpace(input.ShpPk))
//         {
//             shipmentJobPks = await _jobJobRepository.GetAll()
//                 .Where(x =>
//                     x.job_parent_table_code == "SHP"
//                     && x.job_parent_id == input.ShpPk
//                     && x.job_branch == userBranchPk
//                     && x.job_is_active == 1)
//                 .Select(x => x.pk)
//                 .ToListAsync();

//             if (!shipmentJobPks.Any())
//                 return new List<QueryVatInvoiceDraftOutput>();
//         }

//         // 1. 查询业务主单
//         var tthQuery = _tthTransactionHeaderRepository.GetAll()
//             .Where(x => x.tth_is_cancelled == 0)
//             .Where(x => x.tth_branch == userBranchPk)
//             .WhereIf(shipmentJobPks != null && shipmentJobPks.Any(), x => shipmentJobPks.Contains(x.tth_job))
//             .WhereIf(input.Id.HasValue, x => x.Id == input.Id)
//             .WhereIf(!string.IsNullOrWhiteSpace(input.Pk), x => x.pk == input.Pk)
//             .WhereIf(!string.IsNullOrWhiteSpace(input.ConsolidatedInvoiceRef), x => x.tth_consolidated_invoice_ref == input.ConsolidatedInvoiceRef)
//             .WhereIf(!string.IsNullOrWhiteSpace(input.JobNumber), x => x.tth_job_number == input.JobNumber)
//             .WhereIf(!string.IsNullOrWhiteSpace(input.Ledger), x => x.tth_ledger == input.Ledger)
//             .WhereIf(!string.IsNullOrWhiteSpace(input.Type), x => x.tth_type == input.Type)
//             .WhereIf(!string.IsNullOrWhiteSpace(input.SubType), x => x.tth_sub_type == input.SubType)
//             .WhereIf(!string.IsNullOrWhiteSpace(input.Number), x => x.tth_number == input.Number);

//         var tths = tthQuery.OrderByDescending(x => x.Id).ToList();

//         if (!tths.Any())
//             return new List<QueryVatInvoiceDraftOutput>();

//         var tthPks = tths.Select(x => x.pk).Distinct().ToList();

//         // 2. 查询 VAT 主表
//         var baiwangInvoices = await _baiwangInvoiceRepository.GetAll()
//             .Where(x => x.is_cancelled == 0 && tthPks.Contains(x.tth_pk)).OrderByDescending(x => x.Id)
//             .ToListAsync();

//         if (!baiwangInvoices.Any())
//             return new List<QueryVatInvoiceDraftOutput>();

//         var invoicePks = baiwangInvoices.Select(x => x.pk).Distinct().ToList();

//         // 3. 查询 VAT 明细
//         var allInvoiceLines = await _baiwangInvoiceLinesRepository.GetAll()
//             .Where(x => x.is_cancelled == 0 && invoicePks.Contains(x.baiwang_invoice_pk))
//             .OrderBy(x => x.line_no).ToListAsync();

//         var lineDict = allInvoiceLines.GroupBy(x => x.baiwang_invoice_pk).ToDictionary(x => x.Key, x => x.ToList());

//         var result = new List<QueryVatInvoiceDraftOutput>();

//         foreach (var invoice in baiwangInvoices)
//         {
//             var tth = tths.FirstOrDefault(x => x.pk == invoice.tth_pk);

//             if (tth == null)
//                 continue;

//             var preview = await GetInvoicePreviewAsync(
//                 new InvoiceTitleQueryInput
//                 {
//                     Id = tth.Id,
//                     Pk = tth.pk,
//                     ConsolidatedInvoiceRef = tth.tth_consolidated_invoice_ref,
//                     JobNumber = tth.tth_job_number,
//                     Ledger = tth.tth_ledger,
//                     Type = tth.tth_type,
//                     SubType = tth.tth_sub_type,
//                     Number = tth.tth_number
//                 });

//             var lines = lineDict.TryGetValue(invoice.pk, out var invoiceLines)
//                 ? invoiceLines
//                 : new List<BAIWANG_INVOICE_LINES>();

//             var invoiceAmt = lines.Sum(x => x.amount ?? 0);

//             result.Add(new QueryVatInvoiceDraftOutput
//             {
//                 InvoiceNo = invoice.order_no,

//                 // VAT发票号
//                 VatInvoiceNo = !string.IsNullOrWhiteSpace(invoice.digit_invoice_no)
//                         ? invoice.digit_invoice_no : invoice.invoice_no,
//                 VatStatus = invoice.vat_status,
//                 VatHasMerge = lines.Any(x => x.is_merged == 1) ? 1 : 0,
//                 Seller = preview.Seller,
//                 Buyer = preview.Buyer,
//                 Shipment = preview.Shipment,
//                 Remark = !string.IsNullOrWhiteSpace(invoice.remark) ? invoice.remark : preview.Remark,
//                 TthPk = tth.pk,
//                 TthSerialNo = tth.tth_baiwang_serial_no,
//                 TthRedSerialNo = tth.tth_baiwang_red_serial_no,
//                 JobInvoiceNo = tth.tth_number,
//                 TaxInvoiceNo = !string.IsNullOrWhiteSpace(invoice.digit_invoice_no) ? invoice.digit_invoice_no : invoice.invoice_no,
//                 CancelVoid = invoice.is_cancelled,
//                 BillingPartyLocalCompanyName = tth.tth_billing_party,
//                 InvoiceDate = tth.tth_invoice_date,
//                 FullyPaidDate = string.IsNullOrWhiteSpace(tth.tth_fully_paid_date)
//                         ? null : Convert.ToDateTime(tth.tth_fully_paid_date).ToString("yyyy-MM-dd"),
//                 Currency = "CNY",
//                 InvoiceAmt = invoiceAmt,
//                 Status = invoice.vat_status,
//                 Lines = lines.Select(x =>
//                 {
//                     var amount = x.amount ?? 0;
//                     var taxAmount = x.tax_amount ?? 0;
//                     return new QueryVatInvoiceDraftLineOutput
//                     {
//                         Pk = x.pk,
//                         MergeGroup = x.merge_group,
//                         SourcePks = x.source_ttl_pk,
//                         VatStatus = invoice.vat_status,
//                         ItemName = x.item_name,
//                         SpecModel = x.spec_model,
//                         Unit = x.unit,
//                         Qty = x.qty,
//                         UnitPrice = x.unit_price,
//                         Amount = amount,
//                         TaxRate = x.tax_rate,
//                         TaxAmount = taxAmount,
//                         AmountWithTax = x.amount_with_tax ?? (amount + taxAmount)
//                     };
//                 }).ToList()
//             });
//         }
//         return result;
//     }
//     #endregion

//     #region update vat invoice
//     /// <summary>
//     /// 修改vat invoice 
//     /// 仅允许 Draft 状态修改
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     public async Task UpdateVatInvoice(CreateVatInvoiceInput input)
//     {
//         if (input == null)
//             throw new AppException("input is required.");

//         if (string.IsNullOrWhiteSpace(input.InvoiceNo))
//             throw new AppException("InvoiceNo cannot be empty.");

//         if (input.Lines == null || !input.Lines.Any())
//             throw new AppException("VAT invoice lines cannot be empty.");

//         var userSession = await _sessionManager.UserSession();

//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;
//         //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         // 1. 查询业务主单
//         var tth = await _tthTransactionHeaderRepository.GetAll()
//             .FirstOrDefaultAsync(x =>
//                 x.tth_number == input.InvoiceNo
//                 && x.tth_branch == userBranchPk
//                 && x.tth_is_cancelled == 0);

//         if (tth == null)
//             throw new AppException("Transaction header not found.");

//         // 2. 查询 VAT Draft
//         var baiwangInvoice = await _baiwangInvoiceRepository.GetAll()
//             .FirstOrDefaultAsync(x =>
//                 x.tth_pk == tth.pk
//                 && x.is_cancelled == 0
//                 && x.vat_status == "Draft");

//         if (baiwangInvoice == null)
//             throw new AppException("Draft VAT invoice not found.");

//         // 3. Draft 才允许修改
//         if (baiwangInvoice.vat_status != "Draft")
//             throw new AppException(
//                 $"Current VAT invoice status [{baiwangInvoice.vat_status}] cannot be modified.");
//         // 4. 查询来源业务行
//         var allSourcePks = input.Lines
//             .SelectMany(x => x.SourceLinePks ?? new List<string>())
//             .Where(x => !string.IsNullOrWhiteSpace(x))
//             .Distinct()
//             .ToList();

//         if (!allSourcePks.Any())
//             throw new AppException("Source lines cannot be empty.");

//         var sourceLines = await _ttlTransactionLinesRepository.GetAll()
//             .Where(x =>
//                 allSourcePks.Contains(x.pk)
//                 && x.ttl_tth == tth.pk
//                 && x.ttl_is_cancelled == 0)
//             .ToListAsync();

//         if (sourceLines.Count != allSourcePks.Count)
//             throw new AppException("Some source lines were not found.");

//         // 5. 先逻辑删除旧明细
//         var oldLines = await _baiwangInvoiceLinesRepository.GetAll()
//             .Where(x =>
//                 x.baiwang_invoice_pk == baiwangInvoice.pk
//                 && x.is_cancelled == 0)
//             .ToListAsync();

//         foreach (var oldLine in oldLines)
//         {
//             oldLine.is_cancelled = 1;
//             oldLine.LastModificationTime = DateTime.UtcNow;
//             oldLine.LastModifierUserId = AbpSession.UserId;

//             await _baiwangInvoiceLinesRepository.UpdateAsync(oldLine);
//         }

//         // 6. 重建最新 VAT 行
//         var lineNo = 1;

//         var hasMerge = false;

//         foreach (var lineInput in input.Lines)
//         {
//             var currentSourcePks = lineInput.SourceLinePks?
//                 .Where(x => !string.IsNullOrWhiteSpace(x))
//                 .Distinct()
//                 .ToList() ?? new List<string>();

//             if (!currentSourcePks.Any())
//                 throw new AppException("SourceLinePks cannot be empty.");

//             var currentSources = sourceLines
//                 .Where(x => currentSourcePks.Contains(x.pk))
//                 .ToList();

//             if (currentSources.Count != currentSourcePks.Count)
//                 throw new AppException("Source line mismatch.");

//             var first = currentSources.First();
//             var mergeGroup = Guid.NewGuid().ToString();
//             var displayPk = Guid.NewGuid().ToString();
//             var isMerged = currentSourcePks.Count > 1 ? 1 : 0;

//             if (isMerged == 1)
//                 hasMerge = true;

//             var amount = lineInput.Amount;
//             var taxAmount = lineInput.VatTaxAmount ?? 0;
//             var amountWithTax = amount + taxAmount;
//             var baiwangLine = new BAIWANG_INVOICE_LINES
//             {
//                 pk = Guid.NewGuid().ToString(),
//                 is_cancelled = 0,
//                 baiwang_invoice_pk = baiwangInvoice.pk,
//                 tth_pk = tth.pk,
//                 // 多来源行用逗号保存
//                 source_ttl_pk = string.Join(",", currentSourcePks),
//                 merge_group = mergeGroup,
//                 display_pk = displayPk,
//                 is_merged = isMerged,
//                 line_no = lineNo.ToString(),
//                 item_name = lineInput.VatItemName,
//                 goods_code = string.IsNullOrWhiteSpace(first.ttl_gstvat_tax_id) ? "3040208000000000000" : first.ttl_gstvat_tax_id,
//                 charge_code = first.ttl_charge_code,
//                 spec_model = lineInput.VatSpecModel,
//                 unit = lineInput.VatUnit,
//                 qty = Convert.ToInt32(lineInput.Qty),
//                 unit_price = lineInput.UnitPrice,
//                 amount = amount,
//                 tax_rate = lineInput.VatTaxRate,
//                 tax_amount = taxAmount,
//                 amount_with_tax = amountWithTax,
//                 currency = "CNY",
//                 job_pk = first.ttl_job,
//                 billing_party = first.ttl_billing_party ?? tth.tth_billing_party,
//                 branch_pk = first.ttl_branch ?? tth.tth_branch,
//                 company_pk = first.ttl_company ?? tth.tth_company,
//                 CreationTime = DateTime.UtcNow,
//                 CreatorUserId = AbpSession.UserId
//             };
//             await _baiwangInvoiceLinesRepository.InsertAsync(baiwangLine);
//             lineNo++;
//         }

//         // 7. 更新 VAT 主表
//         baiwangInvoice.order_no = input.InvoiceNo ?? baiwangInvoice.order_no;
//         baiwangInvoice.biz_order_no = input.VatInvoiceNo ?? baiwangInvoice.biz_order_no;
//         baiwangInvoice.remark = input.InvoiceRemark ?? baiwangInvoice.remark;
//         await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice);

//         // 8. 更新 TTH
//         //tth.tth_tax_invoice_number = input.VatInvoiceNo;
//         tth.tth_vat_has_merge = hasMerge ? 1 : 0;
//         await _tthTransactionHeaderRepository.UpdateAsync(tth);
//         await CurrentUnitOfWork.SaveChangesAsync();
//     }
//     #endregion

//     #region view created vat invoice lines
//     public async Task<GetBaiwangInvoicedOutput> ViewCreatedVatInvoiceLines(ViewCreatedVatInvoiceLinesInput input)
//     {
//         var isAPQuery = !string.IsNullOrWhiteSpace(input.ConsolidatedInvoiceRef);

//         if (!isAPQuery && string.IsNullOrWhiteSpace(input.InvoiceNo))
//             throw new AppException(L("InvoiceNoCannotBeEmpty"));

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;
//         //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         var result = new GetBaiwangInvoicedOutput
//         {
//             Draft = "N",
//             TransactionLines = new List<TtlTransactionLinesDtoOutput>()
//         };

//         // 1. 查业务主单
//         TTH_TRANSACTION_HEADER tth;

//         if (isAPQuery)
//         {
//             tth = await _tthTransactionHeaderRepository.GetAll()
//                 .FirstOrDefaultAsync(x =>
//                     x.tth_consolidated_invoice_ref == input.ConsolidatedInvoiceRef
//                     && x.tth_branch == userBranchPk
//                     && x.tth_is_cancelled == 0);
//         }
//         else
//         {
//             tth = await _tthTransactionHeaderRepository.GetAll()
//                 .FirstOrDefaultAsync(x =>
//                     x.tth_number == input.InvoiceNo
//                     && x.tth_branch == userBranchPk
//                     && x.tth_is_cancelled == 0);
//         }

//         if (tth == null)
//             return result;

//         // 2. 查 Create VAT Invoice 生成的 baiwang_invoice
//         var baiwangInvoice = await _baiwangInvoiceRepository.GetAll()
//             .Where(x =>
//                 x.tth_pk == tth.pk
//                 && x.is_cancelled == 0)
//             .OrderByDescending(x => x.Id)
//             .FirstOrDefaultAsync();

//         if (baiwangInvoice == null)
//             return result;

//         // 3. 查已 Create 的实际开票明细
//         var vatLines = await _baiwangInvoiceLinesRepository.GetAll()
//             .Where(x =>
//                 x.baiwang_invoice_pk == baiwangInvoice.pk
//                 && x.is_cancelled == 0)
//             .OrderBy(x => x.line_no)
//             .ToListAsync();

//         result.BaiwangInvoiceLines = vatLines;

//         if (!vatLines.Any())
//         {
//             result.TthBillingParty = tth.tth_billing_party;
//             result.Head = ObjectMapper.Map<TthTransactionHeaderDtoOutput>(tth);
//             return result;
//         }

//         // 4. 找来源 ttl，用于补充 branch、job、charge 等原始信息
//         var sourcePks = vatLines
//             .Where(x => !string.IsNullOrWhiteSpace(x.source_ttl_pk))
//             .SelectMany(x => x.source_ttl_pk.Split(',', StringSplitOptions.RemoveEmptyEntries))
//             .Select(x => x.Trim())
//             .Where(x => !string.IsNullOrWhiteSpace(x))
//             .Distinct()
//             .ToList();

//         var sourceLines = sourcePks.Any()
//             ? await _ttlTransactionLinesRepository.GetAll()
//                 .Where(x =>
//                     sourcePks.Contains(x.pk)
//                     && x.ttl_tth == tth.pk
//                     && x.ttl_is_cancelled == 0
//                     && x.ttl_line_type != "VAT_DISPLAY")
//                 .ToListAsync()
//             : new List<TTL_TRANSACTION_LINES>();

//         var tempLines = await _ttlTempLinesRepositor.GetAll()
//        .Where(x => x.ttl_tth == tth.pk)
//        .ToListAsync();

//         var branchPks = sourceLines
//         .Select(x => x.ttl_branch)
//         .Where(x => !string.IsNullOrWhiteSpace(x))
//         .Distinct()
//         .ToList();

//         var branches = branchPks.Any()
//             ? await _sysBranchRepository.GetAll()
//                 .Where(x => branchPks.Contains(x.pk))
//                 .ToListAsync()
//             : new List<SYS_BRANCH>();

//         result.TthBillingParty = tth.tth_billing_party;
//         result.Head = ObjectMapper.Map<TthTransactionHeaderDtoOutput>(tth);


//         // 5. 按前端原来 TransactionLines 的结构返回
//         result.TransactionLines = sourceLines.Select(x =>
//         {
//             var dto = ObjectMapper.Map<TtlTransactionLinesDtoOutput>(x);

//             dto.branch_code = branches.FirstOrDefault(a => a.pk == x.ttl_branch)?.code;
//             dto.branch_name = branches.FirstOrDefault(a => a.pk == x.ttl_branch)?.branch_name;
//             dto.ttl_sequence = x.ttl_sequence;

//             var temp = tempLines.FirstOrDefault(t =>
//                 t.ttl_charge_code == x.ttl_charge_code && t.ttl_job == x.ttl_job);

//             if (temp != null)
//                 dto.ttl_unit = temp.ttl_unit;

//             var matchedVatLine = vatLines.FirstOrDefault(v =>
//                 !string.IsNullOrWhiteSpace(v.source_ttl_pk)
//                 && v.source_ttl_pk
//                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
//                     .Select(p => p.Trim())
//                     .Contains(x.pk));

//             if (matchedVatLine != null)
//             {
//                 dto.ttl_vat_invoice_no =
//                     !string.IsNullOrWhiteSpace(baiwangInvoice.digit_invoice_no)
//                         ? baiwangInvoice.digit_invoice_no
//                         : !string.IsNullOrWhiteSpace(baiwangInvoice.invoice_no)
//                             ? baiwangInvoice.invoice_no
//                             : baiwangInvoice.biz_order_no;

//                 dto.ttl_vat_item_name = matchedVatLine.item_name;
//                 dto.ttl_vat_spec_model = matchedVatLine.spec_model;
//                 dto.ttl_vat_unit = matchedVatLine.unit;
//                 dto.ttl_vat_tax_rate = matchedVatLine.tax_rate;
//                 dto.ttl_vat_tax_amount = matchedVatLine.tax_amount;
//                 dto.ttl_vat_merge_group = matchedVatLine.merge_group;
//                 dto.ttl_vat_source_pks = matchedVatLine.source_ttl_pk;
//             }

//             return dto;
//         }).ToList();
//         return result;
//     }

//     #endregion

//     #region vat invoice submit
//     /// <summary>
//     /// vat invoice submit
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     /// <exception cref="AppException"></exception>
//     public async Task<BaiwangOutputInvoiceInvoiceOutput> SubmitBaiwangInvoiceAsync(SubmitBaiwangInvoiceInput input)
//     {
//         if (input == null)
//             throw new AppException("input is required.");

//         if (string.IsNullOrWhiteSpace(input.OrderNo))
//             throw new AppException("orderNo is required.");

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;

//         //userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         // 1. 查 TTH
//         var tth = await _tthTransactionHeaderRepository.GetAll()
//          .FirstOrDefaultAsync(x =>
//              x.tth_number == input.OrderNo
//              && x.tth_branch == userBranchPk
//              && x.tth_is_cancelled == 0);

//         if (tth == null)
//             throw new AppException("Transaction header not found.");

//         var baiwangInvoice = await _baiwangInvoiceRepository.GetAll()
//             .Where(x =>
//                 x.tth_pk == tth.pk
//                 && x.is_cancelled == 0)
//             .OrderByDescending(x => x.Id)
//             .FirstOrDefaultAsync();

//         if (baiwangInvoice == null)
//             throw new AppException("VAT invoice draft not found. Please create VAT invoice first.");

//         if (baiwangInvoice.vat_status == "Submitted")
//             throw new AppException("VAT invoice has already been Submitted.");

//         if (baiwangInvoice.vat_status == "Invoiced")
//             throw new AppException("VAT invoice has already been Invoiced.");

//         if (baiwangInvoice.vat_status != "Draft")
//             throw new AppException($"Only Draft VAT invoice can be submitted. Current status: {baiwangInvoice.vat_status}");

//         var invoiceLines = await _baiwangInvoiceLinesRepository.GetAll()
//             .Where(x =>
//                 x.baiwang_invoice_pk == baiwangInvoice.pk
//                 && x.is_cancelled == 0)
//             .OrderBy(x => x.line_no)
//             .ToListAsync();

//         if (!invoiceLines.Any())
//             throw new AppException("VAT invoice draft lines not found. Please create VAT invoice first.");


//         // 3. 校验百望基础入参

//         if (input.Seller == null || string.IsNullOrEmpty(input.Seller.SellerTaxNo))
//         {
//             var SellerInfo = await GetSellerInvoiceTitleAsync();
//             input.Seller = new SellerInvoiceInfo()
//             {
//                 SellerName = string.IsNullOrEmpty(SellerInfo.SellerTitleName) ? SellerInfo.SellerCompanyName : SellerInfo.SellerTitleName,
//                 SellerAddress = SellerInfo.SellerAddress,
//                 SellerPhone = SellerInfo.SellerPhone,
//                 SellerBankName = SellerInfo.SellerBankName,
//                 SellerBankAccount = SellerInfo.SellerBankAccount,
//                 SellerTaxNo = SellerInfo.SellerTaxNo
//             };
//         }

//         if (input.Buyer == null || string.IsNullOrEmpty(input.Buyer.BuyerTaxNo))
//         {
//             var BuyerInfo = await GetBuyerInvoiceTitleAsync(tth.tth_billing_party);
//             input.Buyer = new BuyerInvoiceInfo()
//             {
//                 BuyerName = BuyerInfo.BuyerName,
//                 BuyerTaxNo = BuyerInfo.BuyerTaxNo,
//                 BuyerAddress = BuyerInfo.BuyerAddress,
//                 BuyerPhone = BuyerInfo.BuyerContact,
//                 BuyerBankName = BuyerInfo.BuyerClientNumber,
//                 BuyerBankAccount = BuyerInfo.BuyerClientNumber,
//             };
//         }
//         if (string.IsNullOrWhiteSpace(input.Seller.SellerTaxNo))
//             throw new AppException("sellerTaxNo is required.");

//         if (string.IsNullOrWhiteSpace(input.Buyer.BuyerName))
//             throw new AppException("buyerName is required.");

//         var accessToken = await GetOauthTokenAsync();

//         if (string.IsNullOrWhiteSpace(accessToken))
//             throw new AppException("Failed to get Baiwang access token.");

//         var detailArray = new JsonArray();
//         var lineNo = 1;

//         foreach (var line in invoiceLines)
//         {
//             var quantity = line.qty ?? 1;
//             var price = line.unit_price ?? 0;
//             var totalPrice = line.amount ?? 0;
//             var totalTax = line.tax_amount ?? 0;
//             var totalPriceTax = line.amount_with_tax ?? (totalPrice + totalTax);
//             var taxRate = NormalizeVatTaxRate(line.tax_rate ?? 0);

//             detailArray.Add(new JsonObject
//             {
//                 ["goodsLineNo"] = lineNo.ToString(CultureInfo.InvariantCulture),
//                 ["goodsName"] = line.item_name,
//                 ["goodsCode"] = "3040802010200000000",
//                 ["goodsSpecification"] = line.spec_model,
//                 ["goodsUnit"] = line.unit,
//                 ["goodsQuantity"] = FormatDecimalInvariant(quantity, 6),
//                 ["goodsPrice"] = FormatDecimalInvariant(price, 6),
//                 ["goodsTaxRate"] = FormatDecimalInvariant(taxRate, 6),
//                 ["goodsTotalPrice"] = FormatDecimalInvariant(totalPrice, 2),
//                 ["goodsTotalTax"] = FormatDecimalInvariant(totalTax, 2),
//                 ["goodsTotalPriceTax"] = FormatDecimalInvariant(totalPrice + totalTax, 2),
//                 ["invoiceLineNature"] = "0"
//             });

//             lineNo++;
//         }

//         var invoiceTotalPrice = invoiceLines.Sum(x => x.amount ?? 0);
//         var invoiceTotalTax = invoiceLines.Sum(x => x.tax_amount ?? 0);
//         var invoiceTotalPriceTax = invoiceLines.Sum(x =>
//             x.amount_with_tax ?? ((x.amount ?? 0) + (x.tax_amount ?? 0)));

//         var bizOrderNo = string.IsNullOrWhiteSpace(input.BizOrderNo)
//             ? !string.IsNullOrWhiteSpace(baiwangInvoice.biz_order_no)
//                 ? baiwangInvoice.biz_order_no
//                 : !string.IsNullOrWhiteSpace(tth.tth_tax_invoice_number)
//                     ? tth.tth_tax_invoice_number
//                     : input.OrderNo
//             : input.BizOrderNo;

//         var invoiceTypeCode =
//     tth.tth_sub_type == "FDA"
//         ? "01"   // 数电发票(增值税专用发票)
//         : tth.tth_sub_type == "FDB"
//             ? "02"   // 数电发票(普通发票)
//             : !string.IsNullOrWhiteSpace(input.InvoiceTypeCode)
//                 ? input.InvoiceTypeCode
//                 : "02";

//         var invoice = new JsonObject
//         {
//             ["orderNo"] = input.OrderNo,
//             ["bizOrderNo"] = bizOrderNo,

//             ["orderDateTime"] = string.IsNullOrWhiteSpace(input.OrderDateTime)
//            ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
//            : input.OrderDateTime,

//             // 正式环境用这个：
//             // ["taxNo"] = input.Seller.SellerTaxNo,

//             // 测试环境模拟账户：
//             ["taxNo"] = "338888888888SMB",

//             ["buyerName"] = input.Buyer.BuyerName,
//             ["buyerTaxNo"] = input.Buyer.BuyerTaxNo,
//             ["buyerAddress"] = input.Buyer.BuyerAddress,
//             ["buyerPhone"] = input.Buyer.BuyerPhone,
//             ["buyerBankName"] = input.Buyer.BuyerBankName,
//             ["buyerBankAccount"] = input.Buyer.BuyerBankAccount,

//             ["sellerName"] = input.Seller.SellerName,
//             ["sellerAddress"] = input.Seller.SellerAddress,
//             ["sellerPhone"] = input.Seller.SellerPhone,
//             ["sellerBankName"] = input.Seller.SellerBankName,
//             ["sellerBankAccount"] = input.Seller.SellerBankAccount,

//             ["invoiceType"] = input.InvoiceType,
//             ["invoiceTypeCode"] = invoiceTypeCode,
//             ["priceTaxMark"] = input.PriceTaxMark,
//             ["remark"] = input.Remark,

//             ["invoiceTotalPrice"] = FormatDecimalInvariant(invoiceTotalPrice, 2),
//             ["invoiceTotalTax"] = FormatDecimalInvariant(invoiceTotalTax, 2),
//             ["invoiceTotalPriceTax"] = FormatDecimalInvariant(invoiceTotalPriceTax, 2),

//             ["callBackUrl"] = _facadeConfiguration.BaiwangCallBackUrl,

//             ["invoiceDetailList"] = detailArray
//         };

//         try
//         {
//             baiwangInvoice.vat_status = "Submitting";
//             baiwangInvoice.status = "Submitting";
//             baiwangInvoice.submit_time = DateTime.UtcNow;
//             baiwangInvoice.order_no = input.OrderNo;
//             baiwangInvoice.biz_order_no = bizOrderNo;
//             baiwangInvoice.buyer_name = input.Buyer.BuyerName;
//             baiwangInvoice.seller_name = input.Seller.SellerName;
//             baiwangInvoice.buyer_tax_no = input.Buyer.BuyerTaxNo;
//             baiwangInvoice.seller_tax_no = input.Seller.SellerTaxNo;
//             baiwangInvoice.tax_no = input.Seller.SellerTaxNo;
//             baiwangInvoice.remark = input.Remark;
//             baiwangInvoice.invoice_total_price_tax = FormatDecimalInvariant(invoiceTotalPriceTax, 2);
//             baiwangInvoice.LastModificationTime = DateTime.UtcNow;
//             baiwangInvoice.LastModifierUserId = AbpSession.UserId;

//             tth.tth_vat_status = "Submitting";
//             tth.LastModificationTime = DateTime.UtcNow;
//             tth.LastModifierUserId = AbpSession.UserId;

//             await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice);
//             await _tthTransactionHeaderRepository.UpdateAsync(tth);
//             await CurrentUnitOfWork.SaveChangesAsync();

//             using var doc = JsonDocument.Parse(invoice.ToJsonString());

//             Logger.Info($"VAT提交：Baiwang invoice submit input: {invoice.ToJsonString()}");

//             var result = await OutputInvoiceInvoiceAsync(new BaiwangOutputInvoiceInvoiceInput
//             {
//                 AccessToken = accessToken,
//                 Invoice = doc.RootElement.Clone()
//             });

//             var isSuccess = result != null && !string.IsNullOrWhiteSpace(result.SerialNo);

//             if (!isSuccess)
//             {
//                 baiwangInvoice.vat_status = "Draft";
//                 baiwangInvoice.status = "SubmitFailed";
//                 baiwangInvoice.error_message = "Baiwang invoice submit failed.";

//                 tth.tth_vat_status = "Draft";

//                 baiwangInvoice.LastModificationTime = DateTime.UtcNow;
//                 baiwangInvoice.LastModifierUserId = AbpSession.UserId;
//                 tth.LastModificationTime = DateTime.UtcNow;
//                 tth.LastModifierUserId = AbpSession.UserId;

//                 await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice);
//                 await _tthTransactionHeaderRepository.UpdateAsync(tth);
//                 await CurrentUnitOfWork.SaveChangesAsync();

//                 Logger.Error("Baiwang invoice submit failed.");
//                 throw new AppException("Baiwang invoice submit failed.");
//             }

//             baiwangInvoice.vat_status = "Submitted";
//             baiwangInvoice.status = "Submitted";
//             baiwangInvoice.serial_no = result.SerialNo;
//             baiwangInvoice.error_code = null;
//             baiwangInvoice.error_message = null;
//             baiwangInvoice.LastModificationTime = DateTime.UtcNow;
//             baiwangInvoice.LastModifierUserId = AbpSession.UserId;

//             tth.tth_vat_status = "Submitted";
//             tth.tth_baiwang_serial_no = result.SerialNo;
//             tth.LastModificationTime = DateTime.UtcNow;
//             tth.LastModifierUserId = AbpSession.UserId;

//             await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice);
//             await _tthTransactionHeaderRepository.UpdateAsync(tth);
//             await CurrentUnitOfWork.SaveChangesAsync();

//             Logger.Info($"Baiwang invoice submit success. SerialNo: {result.SerialNo}");

//             return result;
//         }
//         catch
//         {
//             baiwangInvoice.vat_status = "Draft";
//             baiwangInvoice.status = "SubmitFailed";
//             baiwangInvoice.error_message = "Baiwang invoice submit exception.";

//             tth.tth_vat_status = "Draft";

//             baiwangInvoice.LastModificationTime = DateTime.UtcNow;
//             baiwangInvoice.LastModifierUserId = AbpSession.UserId;
//             tth.LastModificationTime = DateTime.UtcNow;
//             tth.LastModifierUserId = AbpSession.UserId;

//             await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice);
//             await _tthTransactionHeaderRepository.UpdateAsync(tth);
//             await CurrentUnitOfWork.SaveChangesAsync();

//             Logger.Error("catch: Baiwang invoice submit failed.");
//             throw;
//         }
//     }
//     /// <summary>
//     /// batch vat invoice submit
//     /// </summary>
//     public async Task<List<BatchSubmitBaiwangInvoiceOutput>> BatchSubmitBaiwangInvoiceAsync(BatchSubmitBaiwangInvoiceInput input)
//     {
//         if (input == null || input.Items == null || !input.Items.Any())
//             throw new AppException("submit items cannot be empty.");

//         var resultList = new List<BatchSubmitBaiwangInvoiceOutput>();

//         foreach (var item in input.Items)
//         {
//             var output = new BatchSubmitBaiwangInvoiceOutput
//             {
//                 OrderNo = item?.OrderNo
//             };
//             try
//             {
//                 var result = await SubmitBaiwangInvoiceAsync(item)
//                     .ConfigureAwait(false);

//                 output.Success = true;
//                 output.Result = result;
//                 output.SerialNo = result?.SerialNo;
//             }
//             catch (Exception ex)
//             {
//                 output.Success = false;
//                 output.ErrorMessage = ex.Message;
//             }
//             resultList.Add(output);
//         }
//         return resultList;
//     }

//     #endregion

//     #region vat red stamped

//     /// <summary>
//     /// 红冲接口--对接前端
//     /// </summary>
//     public async Task<BaiwangOutputInvoiceFastRedOutput> RedVatInvoiceAsync(RedVatInvoiceInput input)
//     {
//         if (input == null)
//             throw new AppException("input is required.");

//         if (string.IsNullOrWhiteSpace(input.TthPk) &&
//             string.IsNullOrWhiteSpace(input.InvoiceNo))
//             throw new AppException("TthPk or InvoiceNo is required.");

//         var userSession = await _sessionManager.UserSession();
//         if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             throw new AppException(L("UserBranchNotFound"));

//         var userBranchPk = userSession.branch_pk;
//         //var userBranchPk = "AFFA4AC6-3E25-44A7-AC95-7DC1495340C6";

//         var tth = _tthTransactionHeaderRepository.GetAll()
//        .Where(x => x.tth_is_cancelled == 0)
//        .Where(x => x.tth_branch == userBranchPk)
//        .WhereIf(!string.IsNullOrWhiteSpace(input.TthPk), x => x.pk == input.TthPk)
//        .WhereIf(!string.IsNullOrWhiteSpace(input.InvoiceNo), x => x.tth_number == input.InvoiceNo)
//        .FirstOrDefault();

//         if (tth == null)
//             throw new AppException("Invoice not found.");

//         if (tth.tth_vat_status == "Voided")
//             throw new AppException("VAT invoice has already been voided.");

//         if (tth.tth_vat_status == "RedSubmitting")
//             throw new AppException("VAT invoice red flush is already submitting.");

//         if (tth.tth_vat_status != "Invoiced")
//             throw new AppException("Only Invoiced VAT invoice can be red flushed.");


//         var baiwangInvoice = await _baiwangInvoiceRepository.GetAll()
//           .Where(x => x.is_cancelled == 0)
//           .Where(x =>
//               x.tth_pk == tth.pk
//               || x.order_no == tth.tth_number
//               || x.order_no == tth.tth_tax_invoice_number
//               || x.invoice_no == tth.tth_tax_invoice_number
//               || x.digit_invoice_no == tth.tth_tax_invoice_number
//               || x.serial_no == tth.tth_baiwang_serial_no)
//           .OrderByDescending(x => x.Id)
//           .FirstOrDefaultAsync();

//         if (baiwangInvoice == null)
//             throw new AppException("Baiwang invoice record not found.");


//         if (string.IsNullOrWhiteSpace(baiwangInvoice.serial_no) &&
//             string.IsNullOrWhiteSpace(baiwangInvoice.order_no))
//             throw new AppException("OriginalSerialNo or OriginalOrderNo not found.");

//         if (string.IsNullOrWhiteSpace(baiwangInvoice.invoice_no) &&
//             string.IsNullOrWhiteSpace(baiwangInvoice.digit_invoice_no))
//             throw new AppException("OriginalInvoiceNo or OriginalDigitInvoiceNo not found.");

//         var accessToken = await GetOauthTokenAsync();
//         if (string.IsNullOrWhiteSpace(accessToken))
//             throw new AppException("Baiwang accessToken is empty.");

//         if (string.IsNullOrWhiteSpace(baiwangInvoice.tax_no))
//             throw new AppException("TaxNo not found.");

//         var redOrderNo = !string.IsNullOrWhiteSpace(input.RedOrderNo)
//         ? input.RedOrderNo
//         : $"{tth.tth_number}-R-{DateTime.Now:yyyyMMddHHmmss}";

//         var request = new BaiwangOutputInvoiceFastRedInput
//         {
//             AccessToken = accessToken,
//             // 正式环境建议使用：
//             // TaxNo = baiwangInvoice.tax_no,

//             // 测试环境模拟账户：
//             TaxNo = "338888888888SMB",
//             OrderNo = redOrderNo, // 本次红冲的新订单号
//             OriginalSerialNo = baiwangInvoice.serial_no,// 原蓝票信息
//             OriginalOrderNo = baiwangInvoice.order_no,
//             OriginalInvoiceNo = baiwangInvoice.invoice_no,
//             OriginalDigitInvoiceNo = baiwangInvoice.digit_invoice_no,

//             //测试红冲数据
//             //OriginalSerialNo = "26051317221744000502",// 原蓝票信息
//             //OriginalOrderNo = "S260000002WG/D",
//             //OriginalInvoiceNo = "20006351634800003449",
//             //OriginalDigitInvoiceNo = "20006351634800003449",
//             CallBackUrl = _facadeConfiguration.BaiwangCallBackUrl,//企业回调地址
//         };
//         Logger.Info($"发票红冲：Baiwang RedVatInvoiceAsync request: {request.ToJsonString()}");

//         var output = await OutputInvoiceFastRedAsync(request);

//         if (output == null)
//             throw new AppException("Baiwang fast red response is empty.");

//         if (string.IsNullOrWhiteSpace(output.RedConfirmSerialNo) &&
//          string.IsNullOrWhiteSpace(output.RedInfoSerialNo) &&
//          string.IsNullOrWhiteSpace(output.SerialNo))
//             throw new AppException("Baiwang fast red response serial number is empty.");

//         /* * 百望快速红冲返回 redConfirmSerialNo，说明红冲申请已受理。
//          * 此时不要把 tth_is_cancelled 改成 1，也不要把 baiwang_invoice.is_cancelled 改成 1。
//          * 等后续回调成功后再最终红冲完成。*/
//         // 红冲申请受理成功，不代表红冲完成
//         // 等百望红冲回调成功后，再改成 Voided
//         var redSerialNo =
//      !string.IsNullOrWhiteSpace(output.RedConfirmSerialNo)
//          ? output.RedConfirmSerialNo
//          : !string.IsNullOrWhiteSpace(output.RedInfoSerialNo)
//              ? output.RedInfoSerialNo
//              : output.SerialNo;

//         tth.tth_vat_status = "RedSubmitting";
//         tth.tth_baiwang_red_serial_no = redSerialNo;
//         baiwangInvoice.vat_status = "RedSubmitting";
//         baiwangInvoice.red_order_no = redOrderNo;
//         baiwangInvoice.red_serial_no = redSerialNo;
//         baiwangInvoice.red_status = "RedSubmitting";
//         baiwangInvoice.red_status_message = "Baiwang red invoice submitting";
//         baiwangInvoice.red_time = DateTime.UtcNow;


//         await _tthTransactionHeaderRepository.UpdateAsync(tth);
//         await _baiwangInvoiceRepository.UpdateAsync(baiwangInvoice);

//         await CurrentUnitOfWork.SaveChangesAsync();

//         return output;
//     }

//     /// <summary>
//     /// batch red vat invoice
//     /// </summary>
//     public async Task<List<BatchRedVatInvoiceOutput>> BatchRedVatInvoiceAsync(BatchRedVatInvoiceInput input)
//     {
//         if (input == null || input.Items == null || !input.Items.Any())
//             throw new AppException("red invoice items cannot be empty.");

//         var resultList = new List<BatchRedVatInvoiceOutput>();

//         foreach (var item in input.Items)
//         {
//             var output = new BatchRedVatInvoiceOutput
//             {
//                 TthPk = item?.TthPk,
//                 InvoiceNo = item?.InvoiceNo
//             };

//             try
//             {
//                 var result = await RedVatInvoiceAsync(item).ConfigureAwait(false);

//                 output.Success = true;
//                 output.Result = result;

//                 output.RedConfirmSerialNo = result?.RedConfirmSerialNo;
//                 output.RedInfoSerialNo = result?.RedInfoSerialNo;
//                 output.SerialNo = result?.SerialNo;
//             }
//             catch (Exception ex)
//             {
//                 output.Success = false;
//                 output.ErrorMessage = ex.Message;
//             }

//             resultList.Add(output);
//         }

//         return resultList;
//     }

//     #endregion

//     #endregion


//     #region 私有方法封装
//     /// <summary>
//     /// 清洗字符串列表
//     /// </summary>
//     /// <param name="values"></param>
//     /// <returns></returns>
//     private static List<string> NormalizeStringList(IReadOnlyList<string> values)
//     {
//         if (values == null || values.Count == 0)
//         {
//             return new List<string>();
//         }

//         return values
//             .Select(NormalizeInput)
//             .Where(s => !string.IsNullOrEmpty(s))
//             .ToList();
//     }
//     /// <summary>
//     /// 判断一个 JSON 对象里某个字段是否存在且有值
//     /// </summary>
//     /// <param name="root"></param>
//     /// <param name="propertyName"></param>
//     /// <returns></returns>
//     private static bool InvoiceRootHasPresentValue(JsonElement root, string propertyName)
//     {
//         if (!root.TryGetProperty(propertyName, out var el))
//         {
//             return false;
//         }

//         return el.ValueKind switch
//         {
//             JsonValueKind.String => !string.IsNullOrWhiteSpace(el.GetString()),
//             JsonValueKind.Number => true,
//             JsonValueKind.True => true,
//             JsonValueKind.False => true,
//             _ => false
//         };
//     }
//     /// <summary>
//     /// 把本地发票日期转换成百望需要的格式
//     /// </summary>
//     /// <param name="invoiceDate"></param>
//     /// <returns></returns>
//     private static string NormalizeOrderDateTimeForBaiwang(string invoiceDate)
//     {
//         var s = invoiceDate?.Trim();
//         if (string.IsNullOrEmpty(s))
//         {
//             return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
//         }

//         if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
//         {
//             return dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
//         }

//         if (DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out dt))
//         {
//             return dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
//         }

//         if (s.Length == 10 && s[4] == '-' && s[7] == '-')
//         {
//             return s + " 00:00:00";
//         }

//         return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
//     }
//     /// <summary>
//     /// 把一个 JSON 对象合并到另一个 JSON 对象
//     /// </summary>
//     /// <param name="target"></param>
//     /// <param name="patch"></param>
//     private static void MergeJsonObject(JsonObject target, JsonElement patch)
//     {
//         foreach (var prop in patch.EnumerateObject())
//         {
//             target[prop.Name] = JsonNode.Parse(prop.Value.GetRawText());
//         }
//     }
//     /// <summary>
//     /// 格式化金额、数量、税率
//     /// </summary>
//     /// <param name="value"></param>
//     /// <param name="decimals"></param>
//     /// <returns></returns>
//     private static string FormatDecimalInvariant(decimal value, int decimals)
//     {
//         return decimal.Round(value, decimals, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);
//     }
//     /// <summary>
//     /// 截断字符串长度
//     /// </summary>
//     /// <param name="value"></param>
//     /// <param name="maxLen"></param>
//     /// <returns></returns>
//     private static string TruncateForBaiwang(string value, int maxLen)
//     {
//         if (string.IsNullOrEmpty(value))
//         {
//             return value;
//         }

//         return value.Length <= maxLen ? value : value.Substring(0, maxLen);
//     }
//     /// <summary>
//     /// 用 serialNo 优先查重
//     /// </summary>
//     /// <param name="serialNo"></param>
//     /// <param name="orderNo"></param>
//     /// <param name="invoiceNo"></param>
//     /// <returns></returns>
//     private async Task<BAIWANG_INVOICE_RESULT> FindExistingBaiwangInvoiceResultAsync(string serialNo, string orderNo, string invoiceNo)
//     {
//         //var query = _baiwangInvoiceResultRepository.GetAll();

//         if (!string.IsNullOrWhiteSpace(serialNo))
//         {
//             //var bySerialNo = await query
//             //    .FirstOrDefaultAsync(x => x.serial_no == serialNo)
//             //    .ConfigureAwait(false);

//             //if (bySerialNo != null)
//             //{
//             //    return bySerialNo;
//             //}
//         }

//         if (!string.IsNullOrWhiteSpace(orderNo))
//         {
//             //var byOrderNo = await query
//             //    .FirstOrDefaultAsync(x => x.order_no == orderNo)
//             //    .ConfigureAwait(false);

//             //if (byOrderNo != null)
//             //{
//             //    return byOrderNo;
//             //}
//         }

//         if (!string.IsNullOrWhiteSpace(invoiceNo))
//         {
//             //var byInvoiceNo = await query
//             //    .FirstOrDefaultAsync(x => x.invoice_no == invoiceNo)
//             //    .ConfigureAwait(false);

//             //if (byInvoiceNo != null)
//             //{
//             //    return byInvoiceNo;
//             //}
//         }

//         return null;
//     }
//     private static List<JsonElement> ExtractInvoiceElements(JsonElement root)
//     {
//         var result = new List<JsonElement>();

//         if (root.ValueKind == JsonValueKind.Array)
//         {
//             foreach (var item in root.EnumerateArray())
//             {
//                 result.AddRange(ExtractInvoiceElements(item));
//             }

//             return result;
//         }

//         if (root.ValueKind != JsonValueKind.Object)
//         {
//             return result;
//         }

//         if (root.TryGetProperty("data", out var dataEl)
//             && dataEl.ValueKind == JsonValueKind.Object
//             && dataEl.TryGetProperty("invoices", out var invoicesEl)
//             && invoicesEl.ValueKind == JsonValueKind.Array)
//         {
//             foreach (var invoiceEl in invoicesEl.EnumerateArray())
//             {
//                 if (invoiceEl.ValueKind == JsonValueKind.Object)
//                 {
//                     result.Add(invoiceEl.Clone());
//                 }
//             }

//             return result;
//         }

//         if (root.TryGetProperty("invoices", out var directInvoicesEl)
//             && directInvoicesEl.ValueKind == JsonValueKind.Array)
//         {
//             foreach (var invoiceEl in directInvoicesEl.EnumerateArray())
//             {
//                 if (invoiceEl.ValueKind == JsonValueKind.Object)
//                 {
//                     result.Add(invoiceEl.Clone());
//                 }
//             }

//             return result;
//         }

//         /*
//          * 兼容直接传入单张 invoice 对象的情况。
//          */
//         if (root.TryGetProperty("serialNo", out _)
//             || root.TryGetProperty("invoiceNo", out _)
//             || root.TryGetProperty("digitInvoiceNo", out _))
//         {
//             result.Add(root.Clone());
//         }

//         return result;
//     }
//     private static string GetFirstJsonString(JsonElement root, params string[] propertyNames)
//     {
//         if (root.ValueKind != JsonValueKind.Object)
//         {
//             return null;
//         }

//         foreach (var propertyName in propertyNames)
//         {
//             if (!root.TryGetProperty(propertyName, out var el))
//             {
//                 continue;
//             }

//             var value = el.ValueKind switch
//             {
//                 JsonValueKind.String => el.GetString(),
//                 JsonValueKind.Number => el.GetRawText(),
//                 JsonValueKind.True => "true",
//                 JsonValueKind.False => "false",
//                 _ => null
//             };

//             if (!string.IsNullOrWhiteSpace(value))
//             {
//                 return value;
//             }
//         }

//         return null;
//     }
//     private static DateTime? ParseNullableDateTime(string value)
//     {
//         if (string.IsNullOrWhiteSpace(value))
//         {
//             return null;
//         }

//         if (DateTime.TryParse(
//                 value,
//                 CultureInfo.InvariantCulture,
//                 DateTimeStyles.None,
//                 out var dt))
//         {
//             return dt;
//         }

//         if (DateTime.TryParse(value, out dt))
//         {
//             return dt;
//         }

//         return null;
//     }
//     private static decimal? ParseNullableDecimal(string value)
//     {
//         if (string.IsNullOrWhiteSpace(value))
//         {
//             return null;
//         }

//         if (decimal.TryParse(
//                 value,
//                 NumberStyles.Any,
//                 CultureInfo.InvariantCulture,
//                 out var amount))
//         {
//             return amount;
//         }

//         if (decimal.TryParse(value, out amount))
//         {
//             return amount;
//         }

//         return null;
//     }

//     private static decimal NormalizeVatTaxRate(decimal rate)
//     {
//         // 数据库现在标准是 0.06、0.13 这种，直接返回
//         // 兼容老数据：如果误存成 6、13，则转成 0.06、0.13
//         if (rate > 1)
//         {
//             return rate / 100m;
//         }

//         return rate;
//     }
//     /// <summary>
//     /// 测试用
//     /// </summary>
//     /// <returns></returns>
//     private async Task<(string CompanyPk, string BranchPk)> GetCompanyBranchForBaiwangAsync()
//     {
//         var userSession = await _sessionManager.UserSession();
//         //测试
//         var companyPk = NormalizeInput(userSession?.company_pk);
//         var branchPk = NormalizeInput(userSession?.branch_pk);

// #if DEBUG
//         // 本地调试兜底值，只在 Debug 编译下生效。
//         // 这样可以避免测试代码误带到生产环境。
//         if (string.IsNullOrWhiteSpace(companyPk))
//         {
//             companyPk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";
//         }

//         if (string.IsNullOrWhiteSpace(branchPk))
//         {
//             branchPk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";
//         }
// #endif

//         if (string.IsNullOrWhiteSpace(companyPk))
//         {
//             throw new AppException(L("UserCompanyNotFound"));
//         }

//         return (companyPk, branchPk);
//     }
//     #endregion

//     #region
//     private static InvoiceShipmentInfoDto BuildInvoiceShipmentInfo(
//     IRepositoryService repositoryService,
//     SHP_SHIPMENT shipment)
//     {
//         var consol = repositoryService.ConConsolRepository.GetAllReadonly()
//             .Where(x => x.con_is_cancelled == 0
//                 && repositoryService.CslConShipRepository.GetAllReadonly()
//                     .Any(s => s.csl_consol == x.pk
//                         && s.csl_shipment == shipment.pk))
//             .OrderByDescending(x => x.CreationTime)
//             .ThenByDescending(x => x.Id)
//             .FirstOrDefault();

//         var docData = repositoryService.JobDocDataRepository.GetAllReadonly()
//             .Where(x => x.parent_table == "SHP"
//                         && x.related_key == shipment.pk)
//             .OrderByDescending(x => x.CreationTime)
//             .ThenByDescending(x => x.Id)
//             .FirstOrDefault();

//         var transportMode = shipment.shp_transport_mode ?? string.Empty;

//         string vesselName = string.Empty;
//         string voyageNo = string.Empty;

//         switch (transportMode.ToUpperInvariant())
//         {
//             case "SEA":
//             case "OCEAN":
//                 vesselName = consol?.con_vessel ?? string.Empty;
//                 voyageNo = consol?.con_voyage ?? string.Empty;
//                 break;

//             case "AIR":
//                 vesselName = docData?.flight_number ?? string.Empty;
//                 voyageNo = docData?.voyage_number ?? string.Empty;
//                 break;

//             default:
//                 vesselName = consol?.con_vessel ?? string.Empty;
//                 voyageNo = consol?.con_voyage ?? string.Empty;
//                 break;
//         }

//         var billNo =
//             !string.IsNullOrWhiteSpace(docData?.housebill_number)
//                 ? docData.housebill_number
//                 : !string.IsNullOrWhiteSpace(shipment.shp_house_bill)
//                     ? shipment.shp_house_bill
//                     : consol?.con_master_bill_num ?? string.Empty;

//         return new InvoiceShipmentInfoDto
//         {
//             BillNo = billNo,

//             VesselName = vesselName,

//             VoyageNo = voyageNo,

//             Origin = !string.IsNullOrWhiteSpace(shipment.shp_origin)
//                 ? shipment.shp_origin
//                 : shipment.shp_origin ?? string.Empty,

//             Destination = !string.IsNullOrWhiteSpace(shipment.shp_destination)
//                 ? shipment.shp_destination
//                 : shipment.shp_destination ?? string.Empty,

//             TransportMode = transportMode
//         };
//     }
//     #endregion
// }
