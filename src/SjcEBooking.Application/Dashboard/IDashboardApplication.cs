using SjcEBooking.Application.Dashboard.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Dashboard
{
    public interface IDashboardApplication : ISjcEBookingApplicationBase
    {
        Task<DashboardBookingAnalysisOutput> GetBookingAnalysis(string period);
    }
}
