using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.WhsOrder;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("whs-order")]
    public class WhsOrderController : SjcEBookingControllerBase
    {
        private readonly IWhsOrderApplication _whsOrderApplication;

        public WhsOrderController(IWhsOrderApplication whsOrderApplication)
        {
            _whsOrderApplication = whsOrderApplication;
        }

        [HttpPost]
        [Route("query-page")]
        public async Task<JsonResponse<WhsOrderQueryPageOutput>> QueryPage([FromBody] WhsOrderQueryPageInput input)
        {
            return new JsonResponse<WhsOrderQueryPageOutput>
            {
                Data = await _whsOrderApplication.QueryPage(input),
            };
        }

        [HttpGet]
        [Route("detail")]
        public async Task<JsonResponse<WhsOrderDetailOutput>> Detail([FromQuery] string pk)
        {
            return new JsonResponse<WhsOrderDetailOutput>
            {
                Data = await _whsOrderApplication.Detail(pk),
            };
        }

        [HttpPost]
        [Route("save")]
        public async Task<JsonResponse<WhsOrderSaveOutput>> Save([FromBody] WhsOrderSaveInput input)
        {
            return new JsonResponse<WhsOrderSaveOutput>
            {
                Data = await _whsOrderApplication.Save(input),
            };
        }

        [HttpPost]
        [Route("submit")]
        public async Task<JsonResponse<WhsOrderSaveOutput>> Submit([FromBody] WhsOrderSubmitInput input)
        {
            return new JsonResponse<WhsOrderSaveOutput>
            {
                Data = await _whsOrderApplication.Submit(input),
            };
        }
    }
}
