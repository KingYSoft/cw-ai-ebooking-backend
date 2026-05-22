using System;
using System.Threading.Tasks;
using SjcEBooking.Application.App.Dto;

namespace SjcEBooking.Application.App
{
    public interface IAppApplication : ISjcEBookingApplicationBase
    {
        Task<AppComboboxConfigDto> ComboboxConfig();
    }
}
