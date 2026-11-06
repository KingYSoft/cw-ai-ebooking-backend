using Facade;
using Facade.Core.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Booking;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.Web.Core.Controllers;
using System;
using System.IO;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("booking")]
    public class BookingController : SjcEBookingControllerBase
    {
        private readonly IBookingApplication _bookingApplication;
        public BookingController(IBookingApplication bookingApplication)
        {
            _bookingApplication = bookingApplication;
        }

        [HttpPost]
        [Route("query-page")]
        public async Task<JsonResponse<BookingQueryPageOutput>> QueryPage([FromBody] BookingQueryPageInput input)
        {
            return new JsonResponse<BookingQueryPageOutput>
            {
                Data = await _bookingApplication.QueryPage(input),
            };
        }

        [HttpGet]
        [Route("detail")]
        public async Task<JsonResponse<BookingDetailOutput>> Detail([FromQuery] string pk)
        {
            return new JsonResponse<BookingDetailOutput>
            {
                Data = await _bookingApplication.Detail(pk),
            };
        }

        [HttpPost]
        [Route("save")]
        public async Task<JsonResponse<BookingSaveOutput>> Save([FromBody] BookingSaveInput input)
        {
            return new JsonResponse<BookingSaveOutput>
            {
                Data = await _bookingApplication.Save(input),
            };
        }

        [HttpPost]
        [Route("copy")]
        public async Task<JsonResponse<BookingSaveOutput>> Copy([FromBody] BookingCopyInput input)
        {
            return new JsonResponse<BookingSaveOutput>
            {
                Data = await _bookingApplication.Copy(input),
            };
        }

        [HttpGet]
        [Route("status-logs")]
        public async Task<JsonResponse<System.Collections.Generic.List<BookingStatusLogOutput>>> QueryStatusLogs([FromQuery] string pk)
        {
            return new JsonResponse<System.Collections.Generic.List<BookingStatusLogOutput>>
            {
                Data = await _bookingApplication.QueryStatusLogs(pk),
            };
        }

        [HttpPost]
        [Route("submit")]
        public async Task<JsonResponse<BookingSubmitOutput>> Submit([FromBody] BookingSubmitInput input)
        {
            return new JsonResponse<BookingSubmitOutput>
            {
                Data = await _bookingApplication.Submit(input),
            };
        }

        [HttpPost]
        [Route("request-modification")]
        public async Task<JsonResponse<BookingSubmitOutput>> RequestModification([FromBody] BookingRequestModificationInput input)
        {
            return new JsonResponse<BookingSubmitOutput>
            {
                Data = await _bookingApplication.RequestModification(input),
            };
        }

        [HttpPost]
        [Route("si-submit")]
        public async Task<JsonResponse<BookingSiSubmitOutput>> SiSubmit([FromBody] BookingSubmitInput input)
        {
            return new JsonResponse<BookingSiSubmitOutput>
            {
                Data = await _bookingApplication.SiSubmit(input),
            };
        }

        [HttpPost]
        [Route("cancel")]
        public async Task<JsonResponse<BookingSubmitOutput>> Cancel([FromBody] BookingCancelInput input)
        {
            return new JsonResponse<BookingSubmitOutput>
            {
                Data = await _bookingApplication.Cancel(input),
            };
        }

        [HttpPost]
        [Route("ocr-new-booking")]
        public async Task<JsonResponse<BookingOcrNewBookingOutput>> OcrNewBooking(IFormFile file)
        {
            if (file == null)
            {
                throw new AppException("file can not null.");
            }

            var extension = Path.GetExtension(file.FileName);
            if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(extension, ".xls", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException("file type incorrect.");
            }

            var contentType = string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase)
                ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                : string.Equals(extension, ".xls", StringComparison.OrdinalIgnoreCase)
                    ? "application/vnd.ms-excel"
                    : "application/pdf";

            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var fileName = Path.GetFileName(file.FileName);
            var fileBytes = stream.ToArray();
            return new JsonResponse<BookingOcrNewBookingOutput>
            {
                Data = await _bookingApplication.OcrNewBooking(fileName, fileBytes, contentType),
            };
        }
    }
}
