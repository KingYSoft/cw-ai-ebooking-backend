using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Dashboard;
using SjcEBooking.Application.Dashboard.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("dashboard")]
    public class DashboardController : SjcEBookingControllerBase
    {
        private readonly IDashboardApplication _dashboardApplication;

        public DashboardController(IDashboardApplication dashboardApplication)
        {
            _dashboardApplication = dashboardApplication;
        }

        [HttpGet]
        [Route("booking-analysis")]
        public async Task<JsonResponse<DashboardBookingAnalysisOutput>> BookingAnalysis([FromQuery] string period = "lastMonth")
        {
            return new JsonResponse<DashboardBookingAnalysisOutput>
            {
                Data = await _dashboardApplication.GetBookingAnalysis(period),
            };
        }
    }
}
