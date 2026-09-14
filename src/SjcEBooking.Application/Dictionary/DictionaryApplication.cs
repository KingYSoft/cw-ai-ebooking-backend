using SjcEBooking.Application.Dictionary.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Runtime.Caching;
using Abp.Json;
using Abp.Extensions;
using Dapper;

namespace SjcEBooking.Application.Dictionary
{
  public class DictionaryApplication : SjcEBookingApplicationBase, IDictionaryApplication
  {
    // private readonly IAirlinesRepository _irlinesRepository;
    // private readonly IBankRepository _iBankRepository;
    private readonly IAppSqlServerRepository _appSqlServerRepository;

    // private readonly ICommodityRepository _commodityRepository;
    private readonly IContainerTypeRepository _containerTypeRepository;
    // private readonly IShippingLinesRepository _shippingLinesRepository;
    // private readonly IVesselListRepository _vesselListRepository;
    private readonly ICacheManager _cacheManager;

    public DictionaryApplication(
       //  IAirlinesRepository airlinesRepository,
       //  IBankRepository ibankRepository,
       IAppSqlServerRepository appSqlServerRepository,
       //  ICommodityRepository commodityRepository,
       IContainerTypeRepository containerTypeRepository,
       //  IShippingLinesRepository shippingLinesRepository,
       //  IVesselListRepository vesselListRepository,
       ICacheManager cacheManager
       )
    {
      // _irlinesRepository = airlinesRepository;
      // _iBankRepository = ibankRepository;
      _appSqlServerRepository = appSqlServerRepository;
      // _commodityRepository = commodityRepository;
      _containerTypeRepository = containerTypeRepository;
      // _shippingLinesRepository = shippingLinesRepository;
      // _vesselListRepository = vesselListRepository;
      _cacheManager = cacheManager;
    }
    //         /// <summary>
    //         /// get page airlines data
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         public async Task<PagedResultDto<AirlinesDtoOutput>> QueryPage(DictionaryQueryInput input)
    //         {
    //             input ??= new DictionaryQueryInput();
    //             input.filters ??= new List<DictionaryQueryQueryDto>();
    //             var query = _irlinesRepository.GetAll().Where(x => x.is_active == 1); ;

    //             foreach (var f in input.filters)
    //             {
    //                 if (string.IsNullOrWhiteSpace(f.val))
    //                     continue;
    //                 if (f.key == "three_char")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.three_char == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.three_char.Contains(f.val));

    //                 }
    //                 if (f.key == "two_character_code")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.two_character_code == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.two_character_code.Contains(f.val));
    //                 }
    //                 if (f.key == "numeric_code")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.numeric_code == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.numeric_code.Contains(f.val));
    //                 }
    //                 if (f.key == "airline_name1")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.airline_name1 == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.airline_name1.Contains(f.val));
    //                 }
    //                 if (f.key == "airline_name2")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.airline_name2 == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.airline_name2.Contains(f.val));
    //                 }
    //                 if (f.key == "airline_city")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.airline_city == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.airline_city.Contains(f.val));
    //                 }
    //                 if (f.key == "airline_state")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.airline_state == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.airline_state.Contains(f.val));
    //                 }
    //                 if (f.key == "postcode")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.postcode == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.postcode.Contains(f.val));
    //                 }
    //                 if (f.key == "airline_country")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.airline_country == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.airline_country.Contains(f.val));
    //                 }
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
    //             .ToList();

    //             var dtos = items.Select(x => ObjectMapper.Map<AirlinesDtoOutput>(x)).ToList();
    //             return new PagedResultDto<AirlinesDtoOutput>
    //             {
    //                 TotalCount = totalCount,
    //                 Items = dtos
    //             };
    //         }

    //         /// <summary>
    //         /// airlines Save
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task<AirlinesDtoOutput> Save(AirlinesCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _irlinesRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("NotFound"));

    //                 ObjectMapper.Map(input, entity);

    //                 await _irlinesRepository.UpdateAsync(entity);
    //                 return ObjectMapper.Map<AirlinesDtoOutput>(entity);
    //             }
    //             else
    //             {

    //                 input.Id = 0;
    //                 input.pk = null;
    //                 input.is_active = 1;
    //                 var newEntity = ObjectMapper.Map<AIRLINES>(input);
    //                 newEntity.Id = await _irlinesRepository.InsertAndGetIdAsync(newEntity);
    //                 return ObjectMapper.Map<AirlinesDtoOutput>(newEntity);
    //             }
    //         }

    //         /// <summary>
    //         /// delete airlines
    //         /// </summary>
    //         /// <param name="id"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task Delete(long id)
    //         {
    //             var entity = await _irlinesRepository.FirstOrDefaultAsync(x => x.Id == id);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.is_active = 0;
    //             await _irlinesRepository.UpdateAsync(entity);
    //         }


    //         /// <summary>
    //         /// get page bank data
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         public async Task<PagedResultDto<BankDtoOutput>> QueryBankPage(DictionaryQueryInput input)
    //         {
    //             input ??= new DictionaryQueryInput();
    //             input.filters ??= new List<DictionaryQueryQueryDto>();
    //             var query = _iBankRepository.GetAll().Where(x => x.is_active == 1);

    //             foreach (var f in input.filters)
    //             {
    //                 if (string.IsNullOrWhiteSpace(f.val))
    //                     continue;
    //                 if (f.key == "code")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.code == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.code.Contains(f.val));
    //                 }
    //                 if (f.key == "description")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.description == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.description.Contains(f.val));
    //                 }
    //                 if (f.key == "bank_name")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.bank_name == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.bank_name.Contains(f.val));
    //                 }
    //                 if (f.key == "currency")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.currency == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.currency.Contains(f.val));
    //                 }
    //                 if (f.key == "account_num")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.account_num == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.account_num.Contains(f.val));
    //                 }
    //                 if (f.key == "account_type")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.account_type == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.account_type.Contains(f.val));
    //                 }
    //                 if (f.key == "bank_abbreviation")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.bank_abbreviation == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.bank_abbreviation.Contains(f.val));
    //                 }
    //                 if (f.key == "account_eft")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.account_eft == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.account_eft.Contains(f.val));
    //                 }
    //                 if (f.key == "gl_account")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.gl_account == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.gl_account.Contains(f.val));
    //                 }
    //                 if (f.key == "bank_address")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.bank_address == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.bank_address.Contains(f.val));
    //                 }
    //                 if (f.key == "branch")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.branch == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.branch.Contains(f.val));
    //                 }
    //                 if (f.key == "company")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.company == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.company.Contains(f.val));
    //                 }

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
    //             .ToList();

    //             var dtos = items.Select(x => ObjectMapper.Map<BankDtoOutput>(x)).ToList();
    //             return new PagedResultDto<BankDtoOutput>
    //             {
    //                 TotalCount = totalCount,
    //                 Items = dtos
    //             };
    //         }



    //         /// <summary>
    //         /// 添加银行卡
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task<BankDtoOutput> SaveBank(BankCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _iBankRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("NotFound"));

    //                 if (input.code != entity.code)
    //                 {
    //                     var codeExist = await _iBankRepository.GetAllReadonly()
    //                         .AnyAsync(x => x.code == input.code);
    //                     if (codeExist)
    //                         throw new AppException(L("CodeAlreadyExists"));
    //                 }

    //                 ObjectMapper.Map(input, entity);

    //                 await _iBankRepository.UpdateAsync(entity);
    //                 return ObjectMapper.Map<BankDtoOutput>(entity);
    //             }
    //             else
    //             {
    //                 var codeExist = await _iBankRepository.GetAllReadonly()
    //                     .AnyAsync(x => x.code == input.code);
    //                 if (codeExist)
    //                     throw new AppException(L("CodeAlreadyExists"));
    //                 input.Id = 0;
    //                 input.pk = null;
    //                 input.is_active = 1;
    //                 var newEntity = ObjectMapper.Map<BANK>(input);
    //                 newEntity.Id = await _iBankRepository.InsertAndGetIdAsync(newEntity);
    //                 return ObjectMapper.Map<BankDtoOutput>(newEntity);
    //             }
    //         }


    //         /// <summary>
    //         /// 删除银行卡
    //         /// </summary>
    //         /// <param name="id"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task DeleteBank(long id)
    //         {
    //             var entity = await _iBankRepository.FirstOrDefaultAsync(x => x.Id == id);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.is_active = 0;
    //             await _iBankRepository.UpdateAsync(entity);
    //         }

    //         /// <summary>
    //         /// 查询所有币种添加银行卡需要
    //         /// </summary>
    //         /// <returns></returns>
    //         public async Task<List<CurrencyDtoOutput>> GetCurrency()
    //         {
    //             var output = new List<CurrencyDtoOutput>();
    //             var dp = new Dapper.DynamicParameters();
    //             var currencys = await _appSqlServerRepository.QueryAsync<CurrencyDtoOutput>(@"
    // SELECT * FROM [dbo].[currency] ", dp);
    //             output = currencys.ToList();
    //             return output;
    //         }

    //         /// <summary>
    //         /// 查询Commodity分页
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         public async Task<PagedResultDto<CommodityDtoOutput>> QueryCommodityPage(DictionaryQueryInput input)
    //         {
    //             input ??= new DictionaryQueryInput();
    //             input.filters ??= new List<DictionaryQueryQueryDto>();
    //             var query = _commodityRepository.GetAll().Where(x => x.is_active == 1); ;

    //             foreach (var f in input.filters)
    //             {
    //                 if (string.IsNullOrWhiteSpace(f.val))
    //                     continue;
    //                 if (f.key == "code")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.code == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.code.Contains(f.val));
    //                 }
    //                 if (f.key == "description")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.description == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.description.Contains(f.val));
    //                 }
    //                 if (f.key == "is_forwarding")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.is_forwarding == f.val);
    //                 }
    //                 if (f.key == "is_shipping")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.is_shipping == f.val);
    //                 }
    //                 if (f.key == "is_hazardous")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.is_hazardous == f.val);
    //                 }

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
    //             .ToList();

    //             var dtos = items.Select(x => ObjectMapper.Map<CommodityDtoOutput>(x)).ToList();
    //             return new PagedResultDto<CommodityDtoOutput>
    //             {
    //                 TotalCount = totalCount,
    //                 Items = dtos
    //             };
    //         }



    //         /// <summary>
    //         /// 添加Commodity
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task<CommodityDtoOutput> SaveCommodity(CommodityCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _commodityRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("NotFound"));
    //                 if (input.code != entity.code)
    //                 {
    //                     var codeExist = await _commodityRepository.GetAllReadonly()
    //                         .AnyAsync(x => x.code == input.code);
    //                     if (codeExist)
    //                         throw new AppException(L("CodeAlreadyExists"));
    //                 }
    //                 ObjectMapper.Map(input, entity);

    //                 await _commodityRepository.UpdateAsync(entity);
    //                 return ObjectMapper.Map<CommodityDtoOutput>(entity);
    //             }
    //             else
    //             {
    //                 var codeExist = await _commodityRepository.GetAllReadonly()
    //                                       .AnyAsync(x => x.code == input.code);
    //                 if (codeExist)
    //                     throw new AppException(L("CodeAlreadyExists"));
    //                 input.Id = 0;
    //                 input.pk = null;
    //                 input.is_active = 1;
    //                 var newEntity = ObjectMapper.Map<COMMODITY>(input);
    //                 newEntity.Id = await _commodityRepository.InsertAndGetIdAsync(newEntity);
    //                 return ObjectMapper.Map<CommodityDtoOutput>(newEntity);
    //             }
    //         }

    //         /// <summary>
    //         /// 作废COMMODITY
    //         /// </summary>
    //         /// <param name="id"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task DeleteCommodity(long id)
    //         {
    //             var entity = await _commodityRepository.FirstOrDefaultAsync(x => x.Id == id);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.is_active = 0;
    //             await _commodityRepository.UpdateAsync(entity);
    //         }



    // /// <summary>
    // /// 查询ContainerType分页
    // /// </summary>
    // /// <param name="input"></param>
    // /// <returns></returns>
    // public async Task<PagedResultDto<ContainerTypeDtoOutput>> QueryContainerTypePage(DictionaryQueryInput input)
    // {
    //   input ??= new DictionaryQueryInput();
    //   input.filters ??= new List<DictionaryQueryQueryDto>();
    //   var query = _containerTypeRepository.GetAll().Where(x => x.is_active == 1); ;

    //   foreach (var f in input.filters)
    //   {
    //     if (string.IsNullOrWhiteSpace(f.val))
    //       continue;
    //     if (f.key == "code")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.code == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.code.Contains(f.val));
    //     }
    //     if (f.key == "description")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.description == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.description.Contains(f.val));
    //     }
    //     if (f.key == "mode")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.mode == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.mode.Contains(f.val));
    //     }
    //     if (f.key == "container_type")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.container_type == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.container_type.Contains(f.val));
    //     }
    //     if (f.key == "iata_class")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.iata_class == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.iata_class.Contains(f.val));
    //     }
    //     if (f.key == "iso_type")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.iso_type == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.iso_type.Contains(f.val));
    //     }
    //     if (f.key == "iso_size")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.iso_size == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.iso_size.Contains(f.val));
    //     }
    //     if (f.key == "iso_description")
    //     {
    //       if (f.op == "Equal")
    //         query = query.Where(x => x.iso_description == f.val);
    //       else if (f.op == "Contain")
    //         query = query.Where(x => x.iso_description.Contains(f.val));
    //     }
    //   }
    //   var totalCount = await query.CountAsync();

    //   if (!string.IsNullOrWhiteSpace(input.Sorting) && input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
    //   {
    //     query = query.OrderByDescending(x => x.Id);
    //   }
    //   else
    //   {
    //     query = query.OrderBy(x => x.Id);
    //   }

    //   var items = query
    //       .Skip(input.SkipCount)
    //       .Take(input.MaxResultCount)
    //   .ToList();

    //   var dtos = items.Select(x => ObjectMapper.Map<ContainerTypeDtoOutput>(x)).ToList();
    //   return new PagedResultDto<ContainerTypeDtoOutput>
    //   {
    //     TotalCount = totalCount,
    //     Items = dtos
    //   };
    // }

    public async Task<DictionaryQueryContainerTypeListOutput> QueryContainerTypeList(DictionaryQueryContainerTypeListInput input)
    {
      input ??= new DictionaryQueryContainerTypeListInput();

      var cache = _cacheManager.GetCache<string, DictionaryQueryContainerTypeListOutput>("QueryContainerTypeList");
      cache.DefaultSlidingExpireTime = TimeSpan.FromMinutes(5);
      var cacheKey = input.ToJsonString().ToMd5();
      var output = await cache.GetAsync(cacheKey, async () =>
      {
        var result = new DictionaryQueryContainerTypeListOutput();
        var dp = new Dapper.DynamicParameters();
        var whereIf = string.Empty;
        var orderBy = "ORDER BY t.code ASC";
        if (!string.IsNullOrWhiteSpace(input.query))
        {
          whereIf += " AND (t.code LIKE @query OR t.description LIKE @query) ";
          dp.Add("query", $"%{input.query}%");

          orderBy = @"ORDER BY (CASE WHEN t.code = @queryCode THEN 1 ELSE 0 END) DESC, t.code ASC";
          dp.Add("queryCode", input.query);
        }
        else
        {
          // 常用
          var queryArr = new string[] { "20GP", "20RH", "20FR", "40GP", "40RH", "40HC", "45HC", "45G0" };
          whereIf += " AND t.code in @queryArr ";
          dp.Add("queryArr", queryArr);
        }
        var list = await _appSqlServerRepository.QueryAsync<ContainerTypeDtoOutput>(@$"
    SELECT t.*
    FROM CONTAINER_TYPE t
    WHERE t.is_active = 1
    {whereIf}
    {orderBy};
    ", dp);
        result.list = list.AsList();
        return result;
      });
      if (output.list.Count == 0)
      {
        cache.Remove(cacheKey);
      }
      return output;
    }

    /// <summary>
    /// 查询国家列表。
    /// </summary>
    /// <param name="input">查询条件，query 对 country.[desc] 做模糊查询，is_system 按系统数据标识过滤。</param>
    /// <returns>不分页国家列表。</returns>
    public async Task<DictionaryQueryCountryListOutput> QueryCountryList(DictionaryQueryCountryListInput input)
    {
      input ??= new DictionaryQueryCountryListInput();

      var cache = _cacheManager.GetCache<string, DictionaryQueryCountryListOutput>("QueryCountryList");
      cache.DefaultSlidingExpireTime = TimeSpan.FromMinutes(5);
      var cacheKey = input.ToJsonString().ToMd5();
      var output = await cache.GetAsync(cacheKey, async () =>
      {
        var result = new DictionaryQueryCountryListOutput();
        var dp = new Dapper.DynamicParameters();
        var whereIf = string.Empty;

        if (!string.IsNullOrWhiteSpace(input.query))
        {
          whereIf += " AND (t.[desc] LIKE @query or t.[code] like @likeCode ) ";
          dp.Add("query", $"%{input.query.Trim()}%");
          dp.Add("likeCode", $"{input.query.Trim()}%");
          if (input.query.Length == 2)
          {
            whereIf += " AND t.[code] = @code ";
            dp.Add("code", input.query.Trim());
          }
        }
        if (input.is_system.HasValue)
        {
          whereIf += " AND t.is_system = @isSystem ";
          dp.Add("isSystem", input.is_system.Value);
        }

        var list = await _appSqlServerRepository.QueryAsync<DictionaryQueryCountryListDto>(@$"
    SELECT
        t.Id,
        t.pk,
        t.is_system,
        t.code,
        t.[desc],
        t.country_dialing_code,
        t.address_formatting_rule,
        t.postcode_validation_rule,
        t.state_province_validation_rule,
        t.rx_nk_local_currency,
        t.rx_nk_air_waybill_currency,
        t.iso_alpha3_code
    FROM [dbo].[country] t
    WHERE t.is_active = 1
    {whereIf}
    ORDER BY t.code ASC;
    ", dp);

        result.list = list.AsList();
        return result;
      });
      if (output.list.Count == 0)
      {
        cache.Remove(cacheKey);
      }
      return output;
    }

    //         /// <summary>
    //         /// 添加ContainerType
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task<ContainerTypeDtoOutput> SaveContainerType(ContainerTypeCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _containerTypeRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("NotFound"));

    //                 if (input.code != entity.code)
    //                 {
    //                     var codeExist = await _containerTypeRepository.GetAllReadonly()
    //                         .AnyAsync(x => x.code == input.code);
    //                     if (codeExist)
    //                         throw new AppException(L("CodeAlreadyExists"));
    //                 }

    //                 ObjectMapper.Map(input, entity);

    //                 await _containerTypeRepository.UpdateAsync(entity);
    //                 return ObjectMapper.Map<ContainerTypeDtoOutput>(entity);
    //             }
    //             else
    //             {
    //                 var codeExist = await _containerTypeRepository.GetAllReadonly()
    //                         .AnyAsync(x => x.code == input.code);
    //                 if (codeExist)
    //                     throw new AppException(L("CodeAlreadyExists"));

    //                 input.Id = 0;
    //                 input.pk = null;
    //                 input.is_active = 1;
    //                 var newEntity = ObjectMapper.Map<CONTAINER_TYPE>(input);
    //                 newEntity.Id = await _containerTypeRepository.InsertAndGetIdAsync(newEntity);
    //                 return ObjectMapper.Map<ContainerTypeDtoOutput>(newEntity);
    //             }
    //         }


    //         /// <summary>
    //         /// 作废ContainerType
    //         /// </summary>
    //         /// <param name="id"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task DeleteContainerType(long id)
    //         {
    //             var entity = await _containerTypeRepository.FirstOrDefaultAsync(x => x.Id == id);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.is_active = 0;
    //             await _containerTypeRepository.UpdateAsync(entity);
    //         }



    //         /// <summary>
    //         /// 查询ShippingLines分页
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         public async Task<PagedResultDto<ShippingLinesDtoOutput>> QueryShippingLinesPage(DictionaryQueryInput input)
    //         {
    //             input ??= new DictionaryQueryInput();
    //             input.filters ??= new List<DictionaryQueryQueryDto>();
    //             var query = _shippingLinesRepository.GetAll().Where(x => x.is_active == 1); ;

    //             foreach (var f in input.filters)
    //             {
    //                 if (string.IsNullOrWhiteSpace(f.val))
    //                     continue;
    //                 if (f.key == "carrier_name")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.carrier_name == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.carrier_name.Contains(f.val));
    //                 }
    //                 if (f.key == "scac_code")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.scac_code == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.scac_code.Contains(f.val));
    //                 }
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
    //             .ToList();

    //             var dtos = items.Select(x => ObjectMapper.Map<ShippingLinesDtoOutput>(x)).ToList();
    //             return new PagedResultDto<ShippingLinesDtoOutput>
    //             {
    //                 TotalCount = totalCount,
    //                 Items = dtos
    //             };
    //         }



    //         /// <summary>
    //         /// 添加ShippingLines
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task<ShippingLinesDtoOutput> SaveShippingLines(ShippingLinesCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _shippingLinesRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("NotFound"));

    //                 ObjectMapper.Map(input, entity);

    //                 await _shippingLinesRepository.UpdateAsync(entity);

    //                 return ObjectMapper.Map<ShippingLinesDtoOutput>(entity);
    //             }
    //             else
    //             {

    //                 input.Id = 0;
    //                 input.pk = null;
    //                 input.is_active = 1;
    //                 var newEntity = ObjectMapper.Map<SHIPPING_LINES>(input);
    //                 newEntity.Id = await _shippingLinesRepository.InsertAndGetIdAsync(newEntity);
    //                 return ObjectMapper.Map<ShippingLinesDtoOutput>(newEntity);
    //             }
    //         }

    //         /// <summary>
    //         /// 作废ShippingLines
    //         /// </summary>
    //         /// <param name="id"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task DeleteShippingLines(long id)
    //         {
    //             var entity = await _shippingLinesRepository.FirstOrDefaultAsync(x => x.Id == id);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.is_active = 0;
    //             await _shippingLinesRepository.UpdateAsync(entity);
    //         }



    //         /// <summary>
    //         /// 查询Vessel分页
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         public async Task<PagedResultDto<VesselListDtoOutput>> QueryVesselPage(DictionaryQueryInput input)
    //         {
    //             input ??= new DictionaryQueryInput();
    //             input.filters ??= new List<DictionaryQueryQueryDto>();
    //             var query = _vesselListRepository.GetAll().Where(x => x.is_active == 1); ;

    //             foreach (var f in input.filters)
    //             {
    //                 if (string.IsNullOrWhiteSpace(f.val))
    //                     continue;
    //                 if (f.key == "vessel_name")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.vessel_name == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.vessel_name.Contains(f.val));
    //                 }
    //                 if (f.key == "shipping_provider")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.shipping_provider == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.shipping_provider.Contains(f.val));
    //                 }
    //                 if (f.key == "lloyds_imo")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.lloyds_imo == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.lloyds_imo.Contains(f.val));
    //                 }
    //                 if (f.key == "vessel_type")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.vessel_type == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.vessel_type.Contains(f.val));
    //                 }
    //                 if (f.key == "call_sign")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.call_sign == f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.call_sign.Contains(f.val));
    //                 }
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
    //             .ToList();

    //             var dtos = items.Select(x => ObjectMapper.Map<VesselListDtoOutput>(x)).ToList();
    //             return new PagedResultDto<VesselListDtoOutput>
    //             {
    //                 TotalCount = totalCount,
    //                 Items = dtos
    //             };
    //         }


    //         /// <summary>
    //         /// 添加VesselList
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task<VesselListDtoOutput> SaveVessel(VesselListCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _vesselListRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("NotFound"));

    //                 ObjectMapper.Map(input, entity);
    //                 await _vesselListRepository.UpdateAsync(entity);
    //                 return ObjectMapper.Map<VesselListDtoOutput>(entity);
    //             }
    //             else
    //             {
    //                 input.Id = 0;
    //                 input.pk = null;
    //                 input.is_active = 1;
    //                 var newEntity = ObjectMapper.Map<VESSEL_LIST>(input);
    //                 newEntity.Id = await _vesselListRepository.InsertAndGetIdAsync(newEntity);
    //                 return ObjectMapper.Map<VesselListDtoOutput>(newEntity);
    //             }
    //         }


    //         /// <summary>
    //         /// 作废VesselList
    //         /// </summary>
    //         /// <param name="id"></param>
    //         /// <returns></returns>
    //         /// <exception cref="AppException"></exception>
    //         public async Task DeleteVessel(long id)
    //         {
    //             var entity = await _vesselListRepository.FirstOrDefaultAsync(x => x.Id == id);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.is_active = 0;
    //             await _vesselListRepository.UpdateAsync(entity);
    //         }





  }
}
