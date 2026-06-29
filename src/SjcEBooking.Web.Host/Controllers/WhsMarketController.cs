using Abp.Application.Services.Dto;
using Facade;
using Facade.AspNetCore.Mvc.Authorization;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.WhsMarket;
using SjcEBooking.Application.WhsMarket.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
  [Route("api/whsMarket")]
  public class WhsMarketController : SjcEBookingControllerBase
  {
    private readonly IWhsMarketApplication _whsMarketApplication;

    public WhsMarketController(IWhsMarketApplication whsMarketApplication)
    {
      _whsMarketApplication = whsMarketApplication;
    }




    /// <summary>
    /// 前端下拉框
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [HttpGet]
    [Route("options")]
    public async Task<JsonResponse<List<WhsMarketOptionOutput>>> Options([FromQuery] string query)
    {
      var data = await _whsMarketApplication.MarketOptions(query);
      return new JsonResponse<List<WhsMarketOptionOutput>>
      {
        Data = data
      };
    }
  }
}
