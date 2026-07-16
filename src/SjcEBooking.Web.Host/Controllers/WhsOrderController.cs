using Facade;
using Facade.Core.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.WhsOrder;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.IO;
using System.Threading;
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

        /// <summary>
        /// Import WHS Booking by JSON
        /// </summary>
        [Route("import-whs-booking-json")]
        [HttpPost]
        public async Task<JsonResponse<WhsOrderImportJsonOutput>> ImportWhsBookingJson(
            [FromBody] WhsOrderImportJsonInput input)
        {
            var result = await _whsOrderApplication.ImportWhsBookingJsonAsync(input);

            return new JsonResponse<WhsOrderImportJsonOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 上传 PDF/XLSX Booking 文件进行识别
        /// </summary>
        [Route("recognize-whs-booking-file")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(30 * 1024 * 1024)]
        public async Task<JsonResponse<WhsBookingFileRecognizeOutput>> RecognizeWhsBookingFile(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                throw new AppException("Upload file can not be empty.");
            }

            await using var memoryStream = new MemoryStream();

            await file.CopyToAsync(memoryStream, cancellationToken);

            var result = await _whsOrderApplication.RecognizeWhsBookingFileAsync(file.FileName, memoryStream.ToArray(), cancellationToken);

            return new JsonResponse<WhsBookingFileRecognizeOutput>
            {
                Data = result
            };
        }
    }
}
