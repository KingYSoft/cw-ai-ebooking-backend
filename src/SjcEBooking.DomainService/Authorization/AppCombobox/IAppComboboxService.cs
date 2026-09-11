

using System.Threading.Tasks;
using SjcEBooking.DomainService.AppCombobox.Dto;

namespace SjcEBooking.DomainService.AppCombobox
{
  public interface IAppComboboxService : ISjcEBookingDomainServiceBase
  {
    Task<AppComboboxConfigDto> ComboboxConfig();
  }
}