using Abp.Application.Services.Dto;
using Facade;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Booking.EmailImport;
using SjcEBooking.Web.Core.Controllers;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("email-booking")]
    public class EmailBookingController : SjcEBookingControllerBase
    {
        private readonly EmailBookingQuery query;

        public EmailBookingController(EmailBookingQuery query)
        {
            this.query = query;
        }

        [HttpPost("query-page")]
        public async Task<JsonResponse<PagedResultDto<EmailBookingDto>>> QueryPage([FromBody] EmailBookingPageInput input)
        {
            if (input == null) throw new AppException("Pagination parameters are required.");
            return new JsonResponse<PagedResultDto<EmailBookingDto>>
            {
                Data = await query.QueryPageAsync(input)
            };
        }

        [HttpGet("detail")]
        public async Task<JsonResponse<EmailBookingDetailDto>> Detail([FromQuery] int emailId)
        {
            return new JsonResponse<EmailBookingDetailDto>
            {
                Data = await query.DetailAsync(emailId)
            };
        }
    }
}
