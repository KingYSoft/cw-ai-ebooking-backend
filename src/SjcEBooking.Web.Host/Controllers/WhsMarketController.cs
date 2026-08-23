using Abp.Application.Services.Dto;
using Facade;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using Sjc.Application.WhsMarket.Dto;
using SjcEBooking.Application.WhsMarket;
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
        /// Market 分页查询
        /// </summary>
        [HttpGet]
        [Route("page")]
        public async Task<JsonResponse<PagedResultDto<PageWhsMarketOutput>>> Page([FromQuery] PageWhsMarketInput input)
        {
            var result = await _whsMarketApplication.PageWhsMarketAsync(input);

            return new JsonResponse<PagedResultDto<PageWhsMarketOutput>>
            {
                Data = result
            };
        }

        /// <summary>
        /// 根据 pk 查询详情
        /// </summary>
        [HttpGet]
        [Route("get")]
        public async Task<JsonResponse<WhsMarketDetailOutput>> Get([Required] string pk)
        {
            var result = await _whsMarketApplication.GetWhsMarketByPkAsync(pk);

            return new JsonResponse<WhsMarketDetailOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 新增 / 修改 Market
        /// </summary>
        [HttpPost]
        [Route("save")]
        public async Task<JsonResponse<SaveWhsMarketOutput>> Save([FromBody] SaveWhsMarketInput input)
        {
            var result = await _whsMarketApplication.SaveWhsMarketAsync(input);

            return new JsonResponse<SaveWhsMarketOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 删除 Market
        /// </summary>
        [HttpPost]
        [Route("delete")]
        public async Task<JsonResponse<bool>> Delete([FromBody] DeleteWhsMarketInput input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.pk))
                throw new AppException("Market pk can not be empty.");

            await _whsMarketApplication.DeleteWhsMarketAsync(input.pk);

            return new JsonResponse<bool>
            {
                Data = true
            };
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


        /// <summary>
        /// Market 和 Plant 级联下拉
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("market-plant-options")]
        public async Task<JsonResponse<List<WhsMarketGroupOptionOutput>>> MarketPlantOptions([FromQuery] string query)
        {
            var data = await _whsMarketApplication.MarketPlantOptions(query);
            return new JsonResponse<List<WhsMarketGroupOptionOutput>>
            {
                Data = data
            };
        }
    }
}
