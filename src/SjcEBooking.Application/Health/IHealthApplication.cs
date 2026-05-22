using System;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Health
{
    public interface IHealthApplication : ISjcEBookingApplicationBase
    {
        Task<string> Check();
        Task<object> EfCoreLinqJoinQuery();
    }
}
