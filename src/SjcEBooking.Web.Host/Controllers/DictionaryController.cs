using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Dictionary;
using SjcEBooking.Application.Dictionary.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
  /// <summary>
  /// 字典信息
  /// </summary>
  [Route("dict")]
  public class DictionaryController : SjcEBookingControllerBase
  {
    private readonly IDictionaryApplication _dictionaryApplication;
    public DictionaryController(IDictionaryApplication dictionaryApplication)
    {
      _dictionaryApplication = dictionaryApplication;
    }

    //         /// <summary>
    //         /// 查询列表Airlines
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         [HttpGet]
    //         [Route("query-page-airlines")]
    //         public async Task<JsonResponse<PagedResultDto<AirlinesDtoOutput>>> QueryPageAirlines([FromQuery] DictionaryQueryInput input)
    //         {
    //             var data = await _dictionaryApplication.QueryPage(input);
    //             return new JsonResponse<PagedResultDto<AirlinesDtoOutput>>
    //             {
    //                 Data = data
    //             };
    //         }


    //         /// <summary>
    //         /// 创建或更新Airlines
    //         /// </summary>
    //         [HttpPost]
    //         [Route("save-airlines")]
    //         public async Task<JsonResponse<AirlinesDtoOutput>> SaveAirlines([FromBody] AirlinesCreateUpdateDtoInput input)
    //         {
    //             var data = await _dictionaryApplication.Save(input);
    //             return new JsonResponse<AirlinesDtoOutput>
    //             {
    //                 Data = data
    //             };
    //         }

    //         /// <summary>
    //         /// 删除Airlines
    //         /// </summary>
    //         [Route("delete-airlines/{id}")]
    //         [HttpPost]
    //         public async Task<JsonResponse> DeleteAirlines([Required] long id)
    //         {
    //             await _dictionaryApplication.Delete(id);
    //             return new JsonResponse();
    //         }




    //         /// <summary>
    //         /// 查询列表Bank
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         [HttpGet]
    //         [Route("query-bank-page")]
    //         public async Task<JsonResponse<PagedResultDto<BankDtoOutput>>> QueryBankPage([FromQuery] DictionaryQueryInput input)
    //         {
    //             var data = await _dictionaryApplication.QueryBankPage(input);
    //             return new JsonResponse<PagedResultDto<BankDtoOutput>>
    //             {
    //                 Data = data
    //             };
    //         }


    //         /// <summary>
    //         /// 创建或更新Bank
    //         /// </summary>
    //         [HttpPost]
    //         [Route("save-bank")]
    //         public async Task<JsonResponse<BankDtoOutput>> SaveBank([FromBody] BankCreateUpdateDtoInput input)
    //         {
    //             var data = await _dictionaryApplication.SaveBank(input);
    //             return new JsonResponse<BankDtoOutput>
    //             {
    //                 Data = data
    //             };
    //         }

    //         /// <summary>
    //         /// 删除Bank
    //         /// </summary>
    //         [Route("delete-bank/{id}")]
    //         [HttpPost]
    //         public async Task<JsonResponse> DeleteBank([Required] long id)
    //         {
    //             await _dictionaryApplication.DeleteBank(id);
    //             return new JsonResponse();
    //         }




    //         /// <summary>
    //         /// 查询列表Commodity
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         [HttpGet]
    //         [Route("query-commodity-page")]
    //         public async Task<JsonResponse<PagedResultDto<CommodityDtoOutput>>> QueryCommodityPage([FromQuery] DictionaryQueryInput input)
    //         {
    //             var data = await _dictionaryApplication.QueryCommodityPage(input);
    //             return new JsonResponse<PagedResultDto<CommodityDtoOutput>>
    //             {
    //                 Data = data
    //             };
    //         }


    //         /// <summary>
    //         /// 创建或更新Commodity
    //         /// </summary>
    //         [HttpPost]
    //         [Route("save-commodity")]
    //         public async Task<JsonResponse<CommodityDtoOutput>> SaveCommodity([FromBody] CommodityCreateUpdateDtoInput input)
    //         {
    //             var data = await _dictionaryApplication.SaveCommodity(input);
    //             return new JsonResponse<CommodityDtoOutput>
    //             {
    //                 Data = data
    //             };
    //         }

    //         /// <summary>
    //         /// 删除Commodity
    //         /// </summary>
    //         [Route("delete-commodity/{id}")]
    //         [HttpPost]
    //         public async Task<JsonResponse> DeleteCommodity([Required] long id)
    //         {
    //             await _dictionaryApplication.DeleteCommodity(id);
    //             return new JsonResponse();
    //         }


    //         /// <summary>
    //         /// 查询列表ContainerType
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         [HttpGet]
    //         [Route("query-container-type-page")]
    //         public async Task<JsonResponse<PagedResultDto<ContainerTypeDtoOutput>>> QueryContainerTypePage([FromQuery] DictionaryQueryInput input)
    //         {
    //             var data = await _dictionaryApplication.QueryContainerTypePage(input);
    //             return new JsonResponse<PagedResultDto<ContainerTypeDtoOutput>>
    //             {
    //                 Data = data
    //             };
    //         }
    /// <summary>
    /// 查询列表 ContainerType (业务中使用)
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet]
    [Route("query-container-type-list")]
    public async Task<JsonResponse<DictionaryQueryContainerTypeListOutput>> QueryContainerTypeList([FromQuery] DictionaryQueryContainerTypeListInput input)
    {
      return new JsonResponse<DictionaryQueryContainerTypeListOutput>
      {
        Data = await _dictionaryApplication.QueryContainerTypeList(input)
      };
    }

    /// <summary>
    /// 查询列表 Country (业务中使用)
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet]
    [Route("query-country-list")]
    public async Task<JsonResponse<DictionaryQueryCountryListOutput>> QueryCountryList([FromQuery] DictionaryQueryCountryListInput input)
    {
      return new JsonResponse<DictionaryQueryCountryListOutput>
      {
        Data = await _dictionaryApplication.QueryCountryList(input)
      };
    }


    //         /// <summary>
    //         /// 创建或更新ContainerType
    //         /// </summary>
    //         [HttpPost]
    //         [Route("save-container-type")]
    //         public async Task<JsonResponse<ContainerTypeDtoOutput>> SaveContainerType([FromBody] ContainerTypeCreateUpdateDtoInput input)
    //         {
    //             var data = await _dictionaryApplication.SaveContainerType(input);
    //             return new JsonResponse<ContainerTypeDtoOutput>
    //             {
    //                 Data = data
    //             };
    //         }

    //         /// <summary>
    //         /// 删除ContainerType
    //         /// </summary>
    //         [Route("delete-container-type/{id}")]
    //         [HttpPost]
    //         public async Task<JsonResponse> DeleteContainerType([Required] long id)
    //         {
    //             await _dictionaryApplication.DeleteContainerType(id);
    //             return new JsonResponse();
    //         }





    //         /// <summary>
    //         /// 查询列表ShippingLines
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         [HttpGet]
    //         [Route("query-shipping-lines-page")]
    //         public async Task<JsonResponse<PagedResultDto<ShippingLinesDtoOutput>>> QueryShippingLinesPage([FromQuery] DictionaryQueryInput input)
    //         {
    //             var data = await _dictionaryApplication.QueryShippingLinesPage(input);
    //             return new JsonResponse<PagedResultDto<ShippingLinesDtoOutput>>
    //             {
    //                 Data = data
    //             };
    //         }


    //         /// <summary>
    //         /// 创建或更新ShippingLines
    //         /// </summary>
    //         [HttpPost]
    //         [Route("save-shipping-lines")]
    //         public async Task<JsonResponse<ShippingLinesDtoOutput>> SaveShippingLines([FromBody] ShippingLinesCreateUpdateDtoInput input)
    //         {
    //             var data = await _dictionaryApplication.SaveShippingLines(input);
    //             return new JsonResponse<ShippingLinesDtoOutput>
    //             {
    //                 Data = data
    //             };
    //         }

    //         /// <summary>
    //         /// 删除ShippingLines
    //         /// </summary>
    //         [Route("delete-shipping-lines/{id}")]
    //         [HttpPost]
    //         public async Task<JsonResponse> DeleteShippingLines([Required] long id)
    //         {
    //             await _dictionaryApplication.DeleteShippingLines(id);
    //             return new JsonResponse();
    //         }


    //         /// <summary>
    //         /// 查询列表Vessel
    //         /// </summary>
    //         /// <param name="input"></param>
    //         /// <returns></returns>
    //         [HttpGet]
    //         [Route("query-vessel-page")]
    //         public async Task<JsonResponse<PagedResultDto<VesselListDtoOutput>>> QueryVesselPage([FromQuery] DictionaryQueryInput input)
    //         {
    //             var data = await _dictionaryApplication.QueryVesselPage(input);
    //             return new JsonResponse<PagedResultDto<VesselListDtoOutput>>
    //             {
    //                 Data = data
    //             };
    //         }


    //         /// <summary>
    //         /// 创建或更新Vessel
    //         /// </summary>
    //         [HttpPost]
    //         [Route("save-vessel")]
    //         public async Task<JsonResponse<VesselListDtoOutput>> SaveVessel([FromBody] VesselListCreateUpdateDtoInput input)
    //         {
    //             var data = await _dictionaryApplication.SaveVessel(input);
    //             return new JsonResponse<VesselListDtoOutput>
    //             {
    //                 Data = data
    //             };
    //         }

    //         /// <summary>
    //         /// 删除Vessel
    //         /// </summary>
    //         [Route("delete-vessel/{id}")]
    //         [HttpPost]
    //         public async Task<JsonResponse> DeleteVessel([Required] long id)
    //         {
    //             await _dictionaryApplication.DeleteVessel(id);
    //             return new JsonResponse();
    //         }
  }
}
