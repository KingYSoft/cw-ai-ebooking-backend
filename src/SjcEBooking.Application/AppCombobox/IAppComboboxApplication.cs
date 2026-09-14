using System;
using System.Threading.Tasks;
using SjcEBooking.DomainService.AppCombobox.Dto;

namespace SjcEBooking.Application.AppCombobox
{
    public interface IAppComboboxApplication : ISjcEBookingApplicationBase
    {
        Task<AppComboboxConfigDto> ComboboxConfig();
    }
}
