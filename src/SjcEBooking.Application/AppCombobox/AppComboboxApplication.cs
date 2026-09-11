using System.Threading.Tasks;
using SjcEBooking.DomainService.AppCombobox;
using SjcEBooking.DomainService.AppCombobox.Dto;

namespace SjcEBooking.Application.AppCombobox
{
    public class AppComboboxApplication : SjcEBookingApplicationBase, IAppComboboxApplication
    {
        private readonly IAppComboboxService _appComboboxService;
        public AppComboboxApplication(IAppComboboxService appComboboxService)
        {
            _appComboboxService = appComboboxService;
        }
        public async Task<AppComboboxConfigDto> ComboboxConfig()
        {
            return await _appComboboxService.ComboboxConfig();
        }
    }
}
