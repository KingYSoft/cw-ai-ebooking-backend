// using SjcEBooking.Application.Currency.Dto;
// using Abp.Application.Services.Dto;
// using System;
// using System.Threading.Tasks;
// using SjcEBooking.Application.Po.Dto;
// using System.Collections.Generic;

// namespace SjcEBooking.Application.Currency
// {
//     /// <summary>
//     /// 货币应用服务接口
//     /// </summary>
//     public interface ICurrencyApplication : ISjcEBookingApplicationBase
//     {
//         /// <summary>
//         /// 分页查询货币列表
//         /// </summary>
//         Task<PagedResultDto<CurrencyDtoOutput>> QueryPage(CurrencyQueryInput input);

//         /// <summary>
//         /// 创建或更新货币
//         /// </summary>
//         Task<CurrencyDtoOutput> Save(CurrencySaveInput input);

//         /// <summary>
//         /// 删除货币
//         /// </summary>
//         Task Delete(long id);

//         /// <summary>
//         /// 前端下拉框
//         /// </summary>
//         Task<List<CurrencyOptionOutput>> Options(string query);

//     }
// }
