using SjcEBooking.Application.PortCode;
using SjcEBooking.Application.PortCode.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Web.Core.Controllers;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Web.Host.Controllers
{
  [Route("port-code")]
  public class PortCodeController : SjcEBookingControllerBase
  {
    private readonly IPortCodeApplication _portCodeApplication;

    public PortCodeController(IPortCodeApplication portCodeApplication)
    {
      _portCodeApplication = portCodeApplication;
    }

    // /// <summary>
    // /// 分页查询港口代码列表
    // /// </summary>
    // [HttpGet]
    // [Route("query-page")]
    // public async Task<JsonResponse<PagedResultDto<RlPortCodeDtoOutput>>> QueryPage([FromQuery] PortCodeQueryInput input)
    // {
    //     var data = await _portCodeApplication.QueryPage(input);
    //     return new JsonResponse<PagedResultDto<RlPortCodeDtoOutput>>
    //     {
    //         Data = data
    //     };
    // }

    // /// <summary>
    // /// 创建或更新
    // /// </summary>
    // [HttpPost]
    // [Route("save")]
    // public async Task<JsonResponse<RlPortCodeDtoOutput>> Save([FromBody] RlPortCodeCreateUpdateDtoInput input)
    // {
    //     var data = await _portCodeApplication.Save(input);
    //     return new JsonResponse<RlPortCodeDtoOutput>
    //     {
    //         Data = data
    //     };
    // }

    // /// <summary>
    // /// 删除港口代码（根据 ID）
    // /// </summary>
    // [Route("delete/{id}")]
    // [HttpPost]
    // public async Task<JsonResponse> Delete([Required] long id)
    // {
    //     await _portCodeApplication.Delete(id);
    //     return new JsonResponse();
    // }

    [Route("query-options")]
    [HttpGet]
    public async Task<JsonResponse<PortCodeQueryOptionsOutput>> QueryOptions([FromQuery] PortCodeQueryOptionsInput input)
    {
      return new JsonResponse<PortCodeQueryOptionsOutput>
      {
        Data = await _portCodeApplication.QueryOptions(input)
      };
    }
  }
}
