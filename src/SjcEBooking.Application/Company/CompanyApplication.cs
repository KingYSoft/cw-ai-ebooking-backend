// using Abp.Application.Services.Dto;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Company.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// using SjcEBooking.Application.User;

// namespace SjcEBooking.Application.Company
// {
//     public class CompanyApplication : SjcEBookingApplicationBase, ICompanyApplication
//     {
//         private readonly ISysCompanyRepository _sysCompanyRepository;
//         private readonly ISessionManager _sessionManager;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IUserApplication _userApplication;
//         private readonly IExchangeRateRepository _exchangeRateRepository;
//         public CompanyApplication(ISysCompanyRepository sysCompanyRepository
//             , ISessionManager sessionManager, IAppSqlServerRepository appSqlServerRepository
//             , IUserApplication userApplication
//             , IExchangeRateRepository exchangeRateRepository
//             )
//         {
//             _sysCompanyRepository = sysCompanyRepository;
//             _sessionManager = sessionManager;
//             _appSqlServerRepository = appSqlServerRepository;
//             _userApplication = userApplication;
//             _exchangeRateRepository = exchangeRateRepository;
//         }

//         public async Task<PagedResultDto<SysCompanyDtoOutput>> QueryPage(CompanyQueryInput input)
//         {
//             input ??= new CompanyQueryInput();
//             input.filters ??= new List<CompanyQueryInputDto>();

//             var query = _sysCompanyRepository.GetAll().Where(x => x.is_active == 1);

//             foreach (var f in input.filters)
//             {
//                 if (string.IsNullOrWhiteSpace(f.val))
//                     continue;

//                 if (f.key == "code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.code.Contains(f.val));
//                 }
//                 if (f.key == "name")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.name == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.name != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.name.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.name.Contains(f.val));
//                 }
//                 if (f.key == "business_reg_no")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.business_reg_no == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.business_reg_no != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.business_reg_no.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.business_reg_no.Contains(f.val));
//                 }
//                 if (f.key == "business_reg_no2")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.business_reg_no2 == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.business_reg_no2 != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.business_reg_no2.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.business_reg_no2.Contains(f.val));
//                 }
//                 if (f.key == "customs_registration_no")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.customs_registration_no == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.customs_registration_no != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.customs_registration_no.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.customs_registration_no.Contains(f.val));
//                 }
//                 if (f.key == "address1")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.address1 == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.address1 != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.address1.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.address1.Contains(f.val));
//                 }
//                 if (f.key == "address2")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.address2 == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.address2 != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.address2.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.address2.Contains(f.val));
//                 }
//                 if (f.key == "address3")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.address3 == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.address3 != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.address3.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.address3.Contains(f.val));
//                 }
//                 if (f.key == "city")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.city == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.city != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.city.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.city.Contains(f.val));
//                 }
//                 if (f.key == "postal_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.postal_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.postal_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.postal_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.postal_code.Contains(f.val));
//                 }
//                 if (f.key == "state")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.state == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.state != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.state.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.state.Contains(f.val));
//                 }
//                 if (f.key == "country_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.country_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.country_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.country_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.country_code.Contains(f.val));
//                 }
//                 if (f.key == "phone")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.phone == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.phone != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.phone.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.phone.Contains(f.val));
//                 }
//                 if (f.key == "fax")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.fax == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.fax != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.fax.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.fax.Contains(f.val));
//                 }
//                 if (f.key == "email")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.email == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.email != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.email.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.email.Contains(f.val));
//                 }
//                 if (f.key == "website")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.website == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.website != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.website.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.website.Contains(f.val));
//                 }
//                 if (f.key == "home_currency")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.home_currency == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.home_currency != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.home_currency.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.home_currency.Contains(f.val));
//                 }
//                 if (f.key == "org_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.org_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.org_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.org_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.org_code.Contains(f.val));
//                 }
//                 if (f.key == "id")
//                 {
//                     if (f.op == "Equal" && long.TryParse(f.val, out long id))
//                         query = query.Where(x => x.Id == id);
//                 }
//                 if (f.key == "pk")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.pk == f.val);
//                 }
//             }
//             if (!string.IsNullOrWhiteSpace(input.query))
//             {
//                 query = query.Where(x => x.code.Contains(input.query) || x.name.Contains(input.query));
//             }
//             var totalCount = await query.CountAsync();

//             if (!string.IsNullOrWhiteSpace(input.Sorting) && input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
//             {
//                 query = query.OrderByDescending(x => x.Id);
//             }
//             else
//             {
//                 query = query.OrderBy(x => x.Id);
//             }

//             var items = query
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToList();

//             var dtos = items.Select(x => ObjectMapper.Map<SysCompanyDtoOutput>(x)).ToList();

//             return new PagedResultDto<SysCompanyDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<SysCompanyDtoOutput> Save(SysCompanyCreateUpdateDtoInput input)
//         {
//             if (input.Id > 0)
//             {
//                 var entity = await _sysCompanyRepository.GetAllReadonly()
//                     .Where(x => x.Id == input.Id && x.is_active == 1)
//                     .FirstOrDefaultAsync();
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 entity.code = input.code;
//                 entity.name = input.name;
//                 entity.business_reg_no = input.business_reg_no;
//                 entity.business_reg_no2 = input.business_reg_no2;
//                 entity.customs_registration_no = input.customs_registration_no;
//                 entity.address1 = input.address1;
//                 entity.address2 = input.address2;
//                 entity.address3 = input.address3;
//                 entity.city = input.city;
//                 entity.postal_code = input.postal_code;
//                 entity.state = input.state;
//                 entity.country_code = input.country_code;
//                 entity.phone = input.phone;
//                 entity.fax = input.fax;
//                 entity.email = input.email;
//                 entity.website = input.website;
//                 entity.is_gst_registered = input.is_gst_registered;
//                 entity.is_gst_cash_basis = input.is_gst_cash_basis;
//                 entity.is_withholding_tax = input.is_withholding_tax;
//                 entity.is_withholding_tax_cash_basis = input.is_withholding_tax_cash_basis;
//                 entity.home_currency = input.home_currency;
//                 entity.org_code = input.org_code;

//                 await _sysCompanyRepository.UpdateAsync(entity);
//                 return ObjectMapper.Map<SysCompanyDtoOutput>(entity);
//             }

//             input.Id = 0;
//             input.pk = null;
//             input.is_active = 1;
//             var newEntity = ObjectMapper.Map<SYS_COMPANY>(input);
//             newEntity.Id = await _sysCompanyRepository.InsertAndGetIdAsync(newEntity);
//             return ObjectMapper.Map<SysCompanyDtoOutput>(newEntity);
//         }

//         public async Task Delete(long id)
//         {
//             var entity = await _sysCompanyRepository.FirstOrDefaultAsync(x => x.Id == id && x.is_active == 1);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.is_active = 0;
//             await _sysCompanyRepository.UpdateAsync(entity);
//         }

//         /// <summary>
//         /// 根据公司code和 本位币获取汇率信息
//         /// exrate_from = InvoiceCurrency (charge lines 的币种)
//         /// exrate_to = HomeCurrency (登录用户的本位币)
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         public async Task<List<CompanyQueryRateOutput>> Get(GetCompanyInput input)
//         {
//             if (input == null)
//                 throw new AppException(L("Input cannot be empty"));

//             var userSession = await _sessionManager.UserSession();
//             if (userSession == null)
//                 throw new AppException(L("User session not found"));

//             if (string.IsNullOrWhiteSpace(userSession.company_pk))
//                 throw new AppException(L("UserCompanyNotFound"));

//             if (string.IsNullOrWhiteSpace(userSession.company_code))
//                 throw new AppException(L("UserCompanyCodeNotFound"));

//             var exrateTo = !string.IsNullOrWhiteSpace(input.InvoiceCurrency)
//                 ? input.InvoiceCurrency.Trim().ToUpperInvariant()
//                 : userSession.home_currency?.Trim().ToUpperInvariant();

//             var invoiceDateRaw = input.InvoiceDate?.Trim();
//             if (string.IsNullOrWhiteSpace(invoiceDateRaw))
//                 throw new AppException(L("invoiceDate cannot be empty"));

//             if (!DateTime.TryParse(invoiceDateRaw, out var invoiceDate))
//                 throw new AppException(L("invoiceDate is invalid"));

//             // 统一只保留日期部分，相当于固定为 yyyy-MM-dd 这一天
//             invoiceDate = invoiceDate.Date;

//             var currencies = input.HomeCurrency?
//                 .Select(c => c?.Trim().ToUpperInvariant())
//                 .Where(c => !string.IsNullOrWhiteSpace(c))
//                 .Distinct()
//                 .ToList() ?? new List<string>();

//             var results = new List<CompanyQueryRateOutput>();

//             if (!currencies.Any())
//                 return results;

//             foreach (var exrateFrom in currencies)
//             {
//                 // 同币种，汇率为1
//                 if (!string.IsNullOrWhiteSpace(exrateTo)
//                     && string.Equals(exrateFrom, exrateTo, StringComparison.OrdinalIgnoreCase))
//                 {
//                     results.Add(new CompanyQueryRateOutput
//                     {
//                         exrate_from = exrateFrom,
//                         exrate_to = exrateTo,
//                         exrate_sell_rate = "1"
//                     });
//                     continue;
//                 }

//                 var dp = new Dapper.DynamicParameters();
//                 dp.Add("invoice_date", invoiceDate);
//                 dp.Add("exrate_from", exrateFrom);
//                 dp.Add("exrate_to", exrateTo);

//                 var query = @"
// SELECT TOP 1
//     e.exrate_from,
//     e.exrate_to,
//     e.exrate_sell_rate
// FROM [dbo].[exchange_rate] e
// WHERE
//     e.is_active = 1
//     AND CAST(e.exrate_start AS date) <= @invoice_date
//     AND CAST(e.exrate_end AS date) >= @invoice_date"
//                     + (!string.IsNullOrWhiteSpace(exrateFrom) ? @"
//     AND LTRIM(RTRIM(e.exrate_from)) = @exrate_from" : "")
//                     + (!string.IsNullOrWhiteSpace(exrateTo) ? @"
//     AND LTRIM(RTRIM(e.exrate_to)) = @exrate_to" : "") + @"
// ORDER BY
//     e.exrate_start DESC;";

//                 var result = await _appSqlServerRepository.QueryAsync<CompanyQueryRateOutput>(query, dp);
//                 var output = result?.FirstOrDefault();

//                 if (output == null)
//                     throw new AppException(L("ExchangeRateNotFound") + $" ({exrateFrom})");

//                 results.Add(output);
//             }

//             return results;
//         }

//         /// <summary>
//         /// 查询汇率（exchange_rate 表 is_active=1）
//         /// 可按 CurrencyFrom / CurrencyTo / Period 筛选
//         /// </summary>
//         public async Task<List<ExchangeRateDtoOutput>> QueryExchangeRate(ExchangeRateQueryInput input)
//         {
//             var dp = new Dapper.DynamicParameters();
//             var where = "WHERE e.is_active = 1";

//             if (!string.IsNullOrWhiteSpace(input?.CurrencyFrom))
//             {
//                 where += " AND LTRIM(RTRIM(e.exrate_from)) = @exrate_from";
//                 dp.Add("exrate_from", input.CurrencyFrom.Trim());
//             }

//             if (!string.IsNullOrWhiteSpace(input?.CurrencyTo))
//             {
//                 where += " AND LTRIM(RTRIM(e.exrate_to)) = @exrate_to";
//                 dp.Add("exrate_to", input.CurrencyTo.Trim());
//             }

//             if (!string.IsNullOrWhiteSpace(input?.Period) && DateTime.TryParse(input.Period, out var periodDate))
//             {
//                 where += " AND CAST(e.exrate_start AS date) <= @period AND CAST(e.exrate_end AS date) >= @period";
//                 dp.Add("period", periodDate.Date);
//             }

//             var sql = $@"
// SELECT e.pk, e.is_active, e.exrate_type, e.exrate_start, e.exrate_end,
//        e.exrate_currency, e.exrate_sys_company, e.exrate_org_header,
//        e.exrate_buy_rate, e.exrate_sell_rate, e.exrate_is_system,
//        e.create_user, e.last_modify_user, e.exrate_from, e.exrate_to
// FROM [dbo].[exchange_rate] e
// {where}
// ORDER BY e.exrate_start DESC";

//             var result = await _appSqlServerRepository.QueryAsync<ExchangeRateDtoOutput>(sql, dp);
//             return result?.ToList() ?? new List<ExchangeRateDtoOutput>();
//         }
//     }
// }
