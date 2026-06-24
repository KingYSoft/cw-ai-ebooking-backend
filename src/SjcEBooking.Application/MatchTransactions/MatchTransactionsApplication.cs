// using Abp.UI;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.MatchTransactions
// {
//     public class MatchTransactionsApplication : SjcEBookingApplicationBase, IMatchTransactionsApplication
//     {
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly ITthTransactionHeaderRepository _tthTransactionHeaderRepository;
//         private readonly ISessionManager _sessionManager;

//         public MatchTransactionsApplication(IAppSqlServerRepository appSqlServerRepository,
//             ITthTransactionHeaderRepository tthTransactionHeaderRepository,
//             ISessionManager sessionManager)
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//             _tthTransactionHeaderRepository = tthTransactionHeaderRepository;
//             _sessionManager = sessionManager;
//         }

//         /// <summary>
//         /// 查询核销的账单--主表
//         /// </summary>
//         /// <returns></returns>
//         public async Task<MatchTransactionsPageOutput> GetReceivablesForWriteOffAsync(MatchTransactionsPageInput input)
//         {
//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.company_pk))
//                 throw new UserFriendlyException("User company not found");

//             var output = new MatchTransactionsPageOutput();
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;
//             //whereIf += " AND tth_type = 'INV' ";
//             whereIf += " And  tth_type in ('REC','PAY') ";
//             whereIf += " AND tth_is_cancelled = 0 ";
//             //whereIf += " AND ISNULL(tth_outstanding_amount, 0) > 0 ";
//             /*whereIf += " AND tth_company = @CompanyPk ";
//             dp.Add("CompanyPk", userSession.company_pk);*/

//             if (!string.IsNullOrWhiteSpace(userSession.branch_pk))
//             {
//                 whereIf += " AND tth_branch = @BranchPk ";
//                 dp.Add("BranchPk", userSession.branch_pk);
//             }

//             if (!string.IsNullOrWhiteSpace(input.JobNumber))
//             {
//                 whereIf += " AND tth_job_number LIKE @JobNumber ";
//                 dp.Add("JobNumber", $"%{input.JobNumber.Trim()}%");
//             }

//             if (!string.IsNullOrWhiteSpace(input.MatchNumber))
//             {
//                 whereIf += " AND tth_job_number LIKE @MatchNumber ";
//                 dp.Add("MatchNumber", $"%{input.MatchNumber.Trim()}%");
//             }

//             if (!string.IsNullOrWhiteSpace(input.Shipper))
//             {
//                 whereIf += " AND tth_billing_party = @Shipper ";
//                 dp.Add("Shipper", input.Shipper.Trim());
//             }

//             var totalSql = @$"
// SELECT COUNT(1)
// FROM tth_transaction_header
// WHERE 1 = 1
//     {whereIf}
// ";

//             output.TotalCount = await _appSqlServerRepository.ExecuteScalarAsync<int>(totalSql, dp);

//             var sql = @$"
// SELECT
// pk as Pk,
//     tth_ledger              AS Ledger,
//     tth_job_number          AS MatchNumber,
//     tth_billing_party       AS BillingParty,
//     tth_ts_currency         AS Currency,
//     CAST( tth_invoice_amount AS NVARCHAR(50)) AS SettledAmount,
//     tth_post_date           AS PaymentDate,
//     tth_desc                AS Description
// FROM tth_transaction_header
// WHERE 1 = 1
//     {whereIf}
// ORDER BY CreationTime DESC
// ";

//             var list = await _appSqlServerRepository.QueryAsync<MatchTransactionsOutput>(sql, dp);

//             output.Items = list?.ToList() ?? new List<MatchTransactionsOutput>();
//             return output;

//             #region

//             //// 1. 构建查询
//             //var query = _tthTransactionHeaderRepository.GetAll()
//             //    .Where(x => x.tth_type == "INV")                  // 账单
//             //    //.Where(x => x.TthLedger == "AR")                 // 应收
//             //    .Where(x => x.tth_is_cancelled == 0)               // 未取消
//             //    .Where(x => x.tth_outstanding_amount > 0);         // 有未结金额

//             //// 2. 条件过滤
//             //if (!string.IsNullOrEmpty(input.JobNumber))
//             //{
//             //    query = query.Where(x => x.tth_job_number.Contains(input.JobNumber));
//             //}

//             //if (!string.IsNullOrEmpty(input.MatchNumber))
//             //{
//             //    query = query.Where(x => x.tth_job_number.Contains(input.MatchNumber));
//             //}

//             //if (!string.IsNullOrEmpty(input.Shipper))
//             //{
//             //    query = query.Where(x => x.tth_billing_party == input.Shipper);
//             //}

//             //// 3. 总数
//             //var totalCount = await query.CountAsync();

//             //// 4. 分页 + 排序
//             //var list = await query.ToListAsync();

//             //// 5. 转 DTO
//             //var result = list.Select(x => new MatchTransactionsOutput
//             //{
//             //    Ledger = x.tth_ledger,
//             //    MatchNumber = x.tth_job_number,
//             //    BillingParty = x.tth_billing_party,
//             //    Currency = x.tth_ts_currency,
//             //    SettledAmount = x.tth_outstanding_amount?.ToString(), // 未结金额 = 可核销金额
//             //    PaymentDate = x.tth_post_date,
//             //    Description = x.tth_desc 
//             //}).ToList();

//             //return new MatchTransactionsPageOutput
//             //{
//             //    TotalCount = totalCount,
//             //    Items = result
//             //};

//             #endregion

//         }

//         /// <summary>
//         /// 查询能核销的账单--主表
//         /// </summary>
//         /// <returns></returns>
//         public async Task<MatchTransactionsLinesOutput> GetReceivablesLinesForWriteOffAsync(
//             MatchTransactionsLinesInput input)
//         {
//             if (string.IsNullOrWhiteSpace(input.TthPk))
//             {
//                 throw new UserFriendlyException("账单不能为空");
//             }

//             var output = new MatchTransactionsLinesOutput();
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;

//             whereIf += " AND t.pk = @TthPk ";
//             whereIf += " AND (t.tth_type = 'REC' OR  t.tth_type = 'PAY') ";
//             whereIf += " AND ISNULL(t.tth_is_cancelled, 0) = 0 ";

//             dp.Add("TthPk", input.TthPk.Trim());

//             var sql = @$"
// SELECT
//     t.pk AS TthPk,
//     t.tth_ledger AS Ledger,
//     t.tth_type,
//     t.tth_job_number AS JobNo,
//     t.tth_number AS TaxInvoiceNo,
//     t.tth_number AS InvoiceNumber,
//     t.tth_invoice_date AS BillingDate,
//     '' AS ChargeDesc,
//     t.tth_outstanding_amount AS Outstanding,
//     t.tth_ts_outstanding_amount AS SettlementAmountOriginal,
//     ISNULL(t.tth_exchange_rate, 1) AS ExRate,
//     t.tth_outstanding_amount AS SettlementAmountHome,
//     t.tth_ts_currency AS Currency
// FROM tth_transaction_header t
// WHERE 1 = 1
//     {whereIf} ";

//             var list = await _appSqlServerRepository.QueryAsync<MatchTransactionsLineDto>(sql, dp);

//             output.Items = list?.ToList() ?? new List<MatchTransactionsLineDto>();
//             return output;
//         }

//         /// <summary>
//         /// 查询结算公司（未核销INV的billing_party）
//         /// </summary>
//         /// <returns></returns>
//         public async Task<MatchQueryOrgAddressOutput> QueryOrgAddress(MatchQueryOrgAddressInput input)
//         {
//             var output = new MatchQueryOrgAddressOutput();
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;

//             var userSession = await _sessionManager.UserSession();
//             if (!string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             {
//                 whereIf += " AND h.tth_branch = @BranchPk ";
//                 dp.Add("BranchPk", userSession.branch_pk);
//             }

//             if (!string.IsNullOrWhiteSpace(input?.query))
//             {
//                 whereIf += " AND h.tth_billing_party LIKE @Query ";
//                 dp.Add("Query", $"{input.query.Trim()}%");
//             }

//             var sql = @$"
// SELECT DISTINCT
//     h.tth_billing_party AS billing_party,
//     oh.org_full_name AS org_code
// FROM tth_transaction_header AS h
// INNER JOIN org_header AS oh
//     ON h.tth_billing_party = oh.org_code
// WHERE h.tth_fully_paid_date IS NULL
//   AND h.tth_type = 'INV'
//   AND h.tth_is_cancelled = 0
//   {whereIf}
// ORDER BY h.tth_billing_party ASC";

//             var list = await _appSqlServerRepository.QueryAsync<MatchQueryOrgAddressDto>(sql, dp);
//             output.list = list?.ToList() ?? new List<MatchQueryOrgAddressDto>();
//             return output;
//         }        /// <summary>
//         /// 查询可用于核销匹配的未核销账单
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         public async Task<QueryOutstandingInvoicesForMatchingOutput> QueryOutstandingInvoicesForMatchingAsync(
//             QueryOutstandingInvoicesForMatchingInput input)
//         {
//             var output = new QueryOutstandingInvoicesForMatchingOutput();
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;

//             whereIf += " AND ISNULL(t.tth_is_cancelled, 0) = 0 ";
//             // AR(INV) outstanding > 0 表示未核销; AP(BILL) outstanding < 0 表示未核销
//             whereIf += " AND ISNULL(t.tth_outstanding_amount, 0) != 0 ";
//             whereIf += " AND t.tth_type IN ('INV', 'REC') ";

//             if (!string.IsNullOrWhiteSpace(input.BillingParty))
//             {
//                 whereIf += " AND t.tth_billing_party = @BillingParty ";
//                 dp.Add("BillingParty", input.BillingParty.Trim());
//             }

//             if (!string.IsNullOrWhiteSpace(input.LedgerScope) && input.LedgerScope != "BOTH")
//             {
//                 whereIf += " AND t.tth_ledger = @Ledger ";
//                 dp.Add("Ledger", input.LedgerScope.Trim());
//             }

//             if (!string.IsNullOrWhiteSpace(input.Query))
//             {
//                 whereIf += @"
//  AND (
//         UPPER(ISNULL(t.tth_job_number, '')) LIKE UPPER(@QueryLike)
//      OR UPPER(ISNULL(t.tth_number, '')) LIKE UPPER(@QueryLike)
//  ) ";
//                 dp.Add("QueryLike", $"%{input.Query.Trim()}%");
//             }

//             if (!string.IsNullOrWhiteSpace(input.StatementNo))
//             {
//                 // 当前先按账单号 / Job No. 兼容查询
//                 whereIf += @"
//  AND (
//         UPPER(ISNULL(t.tth_invoice_statement, '')) LIKE UPPER(@StatementNoLike)
//      OR UPPER(ISNULL(t.tth_number, '')) LIKE UPPER(@StatementNoLike)
//  ) ";
//                 dp.Add("StatementNoLike", $"%{input.StatementNo.Trim()}%");
//             }

//             if (!string.IsNullOrWhiteSpace(input.Currency))
//             {
//                 whereIf += " AND UPPER(ISNULL(t.tth_ts_currency, '')) LIKE UPPER(@CurrencyLike) ";
//                 dp.Add("CurrencyLike", $"%{input.Currency.Trim()}%");
//             }

//             // ChargeDesc filter removed - only head table is queried now

//             var countSql = $@"
// SELECT COUNT(1)
// FROM tth_transaction_header t
// WHERE 1 = 1
//     {whereIf}
// ";

//             output.TotalCount = await _appSqlServerRepository.ExecuteScalarAsync<int>(countSql, dp);

//             var skip = (input.PageIndex <= 1 ? 0 : (input.PageIndex - 1) * input.PageSize);
//             var take = input.PageSize <= 0 ? 2000 : input.PageSize;

//             dp.Add("Skip", skip);
//             dp.Add("Take", take);

//             var orderBy = " ORDER BY t.CreationTime DESC, t.Id DESC ";
//             if (!string.IsNullOrWhiteSpace(input.Sorting))
//             {
//                 // 如后续需要开放排序，可在这里做白名单控制
//                 // 当前先固定排序，避免注入风险
//             }

//             var sql = $@"
// SELECT
//     CAST(t.pk AS NVARCHAR(50)) AS Id,
//     t.pk AS TthPk,
//     t.tth_ledger AS Ledger,
//     t.tth_job_number AS JobNo,
//     t.tth_number AS TaxInvoiceNo,
//     t.tth_number AS InvoiceNumber,
//     t.tth_invoice_date AS BillingDate,
//     '' AS ChargeDesc,
//     t.tth_outstanding_amount AS Outstanding,
//     t.tth_ts_outstanding_amount AS SettlementAmountOriginal,
//     ISNULL(t.tth_exchange_rate, 1) AS ExRate,
//     t.tth_outstanding_amount AS SettlementAmountHome,
//     t.tth_ts_currency AS Currency
// FROM tth_transaction_header t
// WHERE 1 = 1
//     {whereIf}
// {orderBy}
// OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY
// ";

//             var list = await _appSqlServerRepository.QueryAsync<OutstandingInvoiceForMatchingDto>(sql, dp);
//             output.Items = list?.ToList() ?? new List<OutstandingInvoiceForMatchingDto>();

//             return output;
//         }

//         /// <summary>
//         /// 保存核销
//         /// receipt => 生成 REC
//         /// payment => 生成 PAY
//         /// 按原INV逐张生成核销记录（仅写head表）
//         /// </summary>
//         public async Task<SaveMatchWriteOffOutput> SaveMatchWriteOffAsync(SaveMatchWriteOffInput input)
//         {
//             if (input == null)
//             {
//                 throw new UserFriendlyException("Request parameters cannot be empty");
//             }

//             if (string.IsNullOrWhiteSpace(input.Mode))
//             {
//                 throw new UserFriendlyException("The write-off mode cannot be left blank");
//             }

//             if (input.Lines == null || !input.Lines.Any())
//             {
//                 throw new UserFriendlyException("Please select at least one bill for write-off");
//             }

//             var newTthType = input.Mode.ToLower() switch
//             {
//                 "receipt" => "REC",
//                 "payment" => "PAY",
//                 _ => throw new UserFriendlyException("The write off mode only supports: receipt / payment")
//             };

//             var expectedLedger = input.Mode.ToLower() switch
//             {
//                 "receipt" => "AR",
//                 "payment" => "AP",
//                 _ => throw new UserFriendlyException("The write off mode only supports: receipt / payment")
//             };

//             var invoicePks = input.Lines
//                 .Where(x => !string.IsNullOrWhiteSpace(x.TthPk))
//                 .Select(x => x.TthPk)
//                 .Distinct()
//                 .ToList();

//             var invoices = await _tthTransactionHeaderRepository.GetAll()
//                 .Where(x => invoicePks.Contains(x.pk))
//                 .ToListAsync();

//             if (invoices.Count != invoicePks.Count)
//             {
//                 throw new UserFriendlyException("Part of the original bills do not exist");
//             }

//             var newHeaderPks = new List<string>();
//             decimal totalOriginal = 0;
//             decimal totalHome = 0;

//             decimal remainingSettleOriginal = input.SettleAmount ?? 0;
//             decimal remainingSettleHome = input.SettleAmount ?? 0;

//             var matchNumber = string.IsNullOrWhiteSpace(input.MatchNumber)
//                 ? $"MCH-{DateTime.Now:yyyyMMddHHmmssfff}"
//                 : input.MatchNumber;

//             foreach (var inputLine in input.Lines)
//             {
//                 // 如果本次可核销金额已经分配完了，后面的单据不再处理
//                 if (Math.Abs(remainingSettleOriginal) < 0.001m && Math.Abs(remainingSettleHome) < 0.001m)
//                 {
//                     break;
//                 }

//                 var inv = invoices.FirstOrDefault(x => x.pk == inputLine.TthPk);
//                 if (inv == null)
//                 {
//                     throw new UserFriendlyException("There is an invalid bill that cannot be written off");
//                 }

//                 if (inv.tth_type != "INV" && inv.tth_type != "BILL")
//                 {
//                     throw new UserFriendlyException($"bill：[{inv.tth_number}]Not INV/BILL，Cannot be verified");
//                 }

//                 if (inv.tth_is_cancelled == 1)
//                 {
//                     throw new UserFriendlyException($"bill：[{inv.tth_number}]Canceled，Cannot be verified");
//                 }

//                 if (inv.tth_ledger != expectedLedger)
//                 {
//                     throw new UserFriendlyException(
//                         $"bill：[{inv.tth_number}]Not{expectedLedger}，Cannot perform current write off");
//                 }

//                 if (!string.IsNullOrWhiteSpace(input.BillingParty) &&
//                     !string.Equals(inv.tth_billing_party, input.BillingParty, StringComparison.OrdinalIgnoreCase))
//                 {
//                     throw new UserFriendlyException(
//                         $"bill：[{inv.tth_number}]Inconsistent settlement companies，Cannot be verified");
//                 }

//                 var currentOutstandingOriginal = inv.tth_ts_outstanding_amount ?? 0;
//                 var currentOutstandingHome = inv.tth_outstanding_amount ?? 0;
//                 // AR outstanding 为正，AP outstanding 为负，用绝对值判断是否已核销
//                 if (currentOutstandingOriginal == 0 && currentOutstandingHome == 0)
//                 {
//                     continue;
//                 }

//                 // 核心修改点：
//                 // 本次核销金额由 remainingSettle 分配得出，而不是直接取前端 line 上的 WriteOffAmount
//                 // AR: outstanding 为正，writeOff 为正；AP: outstanding 为负，writeOff 为负
//                 var isAP = expectedLedger == "AP";
//                 decimal writeOffOriginal;
//                 decimal writeOffHome;

//                 if (isAP)
//                 {
//                     // AP: outstanding 为负数，取绝对值后取较小值，再还原为负数
//                     writeOffOriginal = -Math.Min(Math.Abs(currentOutstandingOriginal),
//                         Math.Abs(remainingSettleOriginal));
//                     writeOffHome = -Math.Min(Math.Abs(currentOutstandingHome), Math.Abs(remainingSettleHome));
//                 }
//                 else
//                 {
//                     writeOffOriginal = Math.Min(currentOutstandingOriginal, remainingSettleOriginal);
//                     writeOffHome = Math.Min(currentOutstandingHome, remainingSettleHome);
//                 }

//                 // 用绝对值判断：任一币种分配金额为 0 则跳过
//                 if (Math.Abs(writeOffOriginal) < 0.001m || Math.Abs(writeOffHome) < 0.001m)
//                 {
//                     continue;
//                 }

//                 if (Math.Abs(writeOffOriginal) > Math.Abs(currentOutstandingOriginal) + 0.001m)
//                 {
//                     throw new UserFriendlyException(
//                         $"bill：[{inv.tth_number}]The original currency amount for verification cannot be greater than the outstanding original currency amount");
//                 }

//                 if (Math.Abs(writeOffHome) > Math.Abs(currentOutstandingHome) + 0.001m)
//                 {
//                     throw new UserFriendlyException(
//                         $"bill：[{inv.tth_number}]The write off amount in the functional currency cannot be greater than the outstanding amount in the functional currency");
//                 }

//                 var newHeaderPk = Guid.NewGuid().ToString();

//                 var newHeader = new TTH_TRANSACTION_HEADER
//                 {
//                     pk = newHeaderPk,
//                     //tth_job_number = $"Match{inv.tth_job_number}",
//                     tth_job_number = matchNumber,
//                     tth_ledger = expectedLedger,
//                     tth_type = newTthType,
//                     tth_sub_type = inv.tth_sub_type,
//                     tth_number = inv.tth_number,
//                     tth_reference = input.RefNo,
//                     tth_desc = string.IsNullOrWhiteSpace(input.Description)
//                         ? $"Match Write Off - {inv.tth_number}"
//                         : input.Description,
//                     tth_invoice_date = input.SettleDate.Value.ToString("yyyy-MM-dd"),
//                     tth_due_date = input.SettleDate.Value.ToString("yyyy-MM-dd"),
//                     tth_invoice_amount = writeOffHome,
//                     tth_gst_amount = 0,
//                     tth_withholding_tax = 0,
//                     tth_ts_total = writeOffOriginal,
//                     tth_home_total = writeOffHome,
//                     tth_ts_currency = inv.tth_ts_currency,
//                     tth_exchange_rate = inv.tth_exchange_rate,
//                     tth_post_date = input.SettleDate.Value.ToString("yyyy-MM-dd"),
//                     tth_fully_paid_date = input.SettleDate.Value.ToString("yyyy-MM-dd"),
//                     tth_is_cancelled = 0,
//                     tth_outstanding_amount = 0,
//                     tth_ts_outstanding_amount = 0,
//                     tth_transaction_created_by_matching = 1,
//                     tth_bank = input.BankPK,
//                     tth_billing_party = inv.tth_billing_party,
//                     tth_invoice_address = inv.tth_invoice_address,
//                     tth_invoice_contact = inv.tth_invoice_contact,
//                     tth_job = inv.tth_job,
//                     tth_branch = inv.tth_branch,
//                     tth_company = inv.tth_company,
//                     tth_department = inv.tth_department,
//                     tth_invoice_statement = inv.tth_invoice_statement,
//                     tth_invoice_payment_reference_code = input.ChequeNo,
//                     tth_match_status = "Completed",
//                     tth_override_exchange_rate = inv.tth_override_exchange_rate,
//                     tth_create_branch = inv.tth_create_branch,
//                     tth_create_department = inv.tth_create_department
//                 };

//                 await _tthTransactionHeaderRepository.InsertAsync(newHeader);

//                 inv.tth_ts_outstanding_amount = (inv.tth_ts_outstanding_amount ?? 0) - writeOffOriginal;
//                 inv.tth_outstanding_amount = (inv.tth_outstanding_amount ?? 0) - writeOffHome;
//                 inv.tth_transaction_created_by_matching = 1;

//                 // AR 核销后趋向 0（从正变小），AP 核销后也趋向 0（从负变大）
//                 if (Math.Abs(inv.tth_ts_outstanding_amount ?? 0) < 0.01m &&
//                     Math.Abs(inv.tth_outstanding_amount ?? 0) < 0.01m)
//                 {
//                     inv.tth_ts_outstanding_amount = 0;
//                     inv.tth_outstanding_amount = 0;
//                     inv.tth_match_status = "Completed";
//                     inv.tth_fully_paid_date = input.SettleDate.Value.ToString("yyyy-MM-dd");
//                 }
//                 else
//                 {
//                     inv.tth_match_status = "Partial";
//                 }

//                 await _tthTransactionHeaderRepository.UpdateAsync(inv);

//                 newHeaderPks.Add(newHeaderPk);
//                 totalOriginal += Math.Abs(writeOffOriginal);
//                 totalHome += Math.Abs(writeOffHome);

//                 // 用绝对值扣减，确保 AR(正数writeOff) 和 AP(负数writeOff) 都能正确递减
//                 remainingSettleOriginal -= Math.Abs(writeOffOriginal);
//                 remainingSettleHome -= Math.Abs(writeOffHome);
//             }

//             if (!newHeaderPks.Any())
//             {
//                 throw new UserFriendlyException(
//                     "There are no bills available for verification or the amount for this verification has been allocated");
//             }

//             await CurrentUnitOfWork.SaveChangesAsync();

//             return new SaveMatchWriteOffOutput
//             {
//                 MatchNumber = matchNumber,
//                 TransactionHeaderPks = newHeaderPks,
//                 AffectedInvoiceCount = newHeaderPks.Count,
//                 TotalWriteOffAmountOriginal = totalOriginal,
//                 TotalWriteOffAmountHome = totalHome
//             };
//         }

//         /// <summary>
//         /// 查询核销记录详情
//         /// </summary>
//         public async Task<GetMatchWriteOffDetailOutput> GetMatchWriteOffDetailAsync(GetMatchWriteOffDetailInput input)
//         {
//             if (string.IsNullOrWhiteSpace(input.Pk))
//             {
//                 throw new UserFriendlyException("Pk cannot be empty");
//             }

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.company_pk))
//                 throw new UserFriendlyException("User company not found");

//             var dp = new Dapper.DynamicParameters();
//             dp.Add("Pk", input.Pk.Trim());

//             var branchFilter = string.Empty;
//             if (!string.IsNullOrWhiteSpace(userSession.branch_pk))
//             {
//                 branchFilter = " AND t.tth_branch = @BranchPk ";
//                 dp.Add("BranchPk", userSession.branch_pk);
//             }

//             var sql = $@"
// SELECT
//     t.pk                        AS Pk,
//     t.tth_job_number            AS MatchNumber,
//     t.tth_ledger                AS Ledger,
//     t.tth_type                  AS Type,
//     t.tth_sub_type              AS SubType,
//     t.tth_number                AS InvoiceNumber,
//     t.tth_billing_party         AS BillingParty,
//     t.tth_billing_party         AS BillingPartyName,
//     t.tth_desc                  AS Description,
//     t.tth_bank                  AS BankAccountId,
//     t.tth_reference             AS RefNo,
//     t.tth_invoice_payment_reference_code AS ChequeNo,
//     t.tth_post_date             AS SettleDate,
//     t.tth_invoice_date          AS InvoiceDate,
//     t.tth_due_date              AS DueDate,
//     t.tth_fully_paid_date       AS FullyPaidDate,
//     t.tth_invoice_amount        AS InvoiceAmount,
//     t.tth_ts_total              AS SettleAmountOriginal,
//     t.tth_home_total            AS SettleAmountHome,
//     t.tth_ts_currency           AS Currency,
//     t.tth_exchange_rate         AS ExchangeRate,
//     t.tth_match_status          AS MatchStatus,
//     b.Id,
//     b.pk,
//     b.code,
//     b.description,
//     b.bank_name,
//     b.account_num,
//     b.currency,
//     b.account_type,
//     b.bank_abbreviation,
//     b.account_eft,
//     b.gl_account,
//     b.bank_address,
//     b.branch,
//     b.company,
//     b.is_active,
//     b.swift,
//     b.create_user,
//     b.last_modify_user
// FROM tth_transaction_header t
// LEFT JOIN [dbo].[bank] b ON b.pk = t.tth_bank
// WHERE t.pk = @Pk
//   AND t.tth_transaction_created_by_matching = 1 
//   {branchFilter}";

//             GetMatchWriteOffDetailOutput detail = null;
//             await _appSqlServerRepository.QueryAsync<GetMatchWriteOffDetailOutput, BankDtoOutput, GetMatchWriteOffDetailOutput>(
//                 sql,
//                 (header, bank) =>
//                 {
//                     if (detail == null) detail = header;
//                     detail.Bank = bank;
//                     return detail;
//                 },
//                 dp, splitOn: "Id");

//             if (detail == null)
//             {
//                 throw new UserFriendlyException("Match write-off record not found");
//             }

//             detail.Lines = new List<MatchWriteOffDetailLineDto>
//             {
//                 new MatchWriteOffDetailLineDto
//                 {
//                     Id = detail.Pk,
//                     TthPk = detail.Pk,
//                     Ledger = detail.Ledger,
//                     JobNo = detail.MatchNumber,
//                     TaxInvoiceNo = detail.InvoiceNumber,
//                     InvoiceNumber = detail.InvoiceNumber,
//                     BillingDate = detail.InvoiceDate,
//                     ChargeDesc = detail.Description,
//                     Outstanding = detail.SettleAmountHome,
//                     SettlementAmountOriginal = detail.SettleAmountOriginal,
//                     ExRate = detail.ExchangeRate,
//                     SettlementAmountHome = detail.SettleAmountHome,
//                     Currency = detail.Currency
//                 }
//             };

//             return detail;
//         }

//         /// <summary>
//         /// 根据当前用户branch获取银行账户
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//          public async Task<List<BankDtoOutput>> GetWriteOffBankAsync(GetWriteOffBankInput input)
//         {
//             var userSession = await _sessionManager.UserSession();

//             if (string.IsNullOrWhiteSpace(userSession?.company_pk))
//                 throw new AppException(L("UserCompanyNotFound"));

//             if (input == null)
//                 throw new AppException(L("Input cannot be empty"));

//             var dp = new Dapper.DynamicParameters();
//             dp.Add("company_pk", userSession.company_pk);

//             var query = @"
// SELECT
//     b.Id,
//     b.pk,
//     b.code,
//     b.description,
//     b.bank_name,
//     b.account_num,
//     b.currency,
//     b.account_type,
//     b.bank_abbreviation,
//     b.account_eft,
//     b.gl_account,
//     b.bank_address,
//     b.branch,
//     b.company,
//     b.is_active,
//     b.swift,
//     b.create_user,
//     b.last_modify_user
// FROM [dbo].[bank] b
// WHERE
//     ISNULL(b.is_active, 0) = 1
//     AND ISNULL(b.account_num, '') <> ''
//     AND b.company = @company_pk";

//             var searchName = input.SettleCompanyName?.Trim();
//             var searchCode = input.SettleCompanyCode?.Trim();

//             if (!string.IsNullOrWhiteSpace(searchName))
//             {
//                 dp.Add("searchName", searchName + "%");
//                 query += @"
//     AND b.bank_name LIKE @searchName";
//             }

//             if (!string.IsNullOrWhiteSpace(searchCode))
//             {
//                 dp.Add("searchCode", searchCode + "%");
//                 query += @"
//     AND b.code LIKE @searchCode";
//             }

//             query += @"
// ORDER BY b.account_num;";

//             var result = await _appSqlServerRepository.QueryAsync<BankDtoOutput>(
//                 query,
//                 dp
//             );

//             return result?.ToList() ?? new List<BankDtoOutput>();
//         }
//     }

// }
