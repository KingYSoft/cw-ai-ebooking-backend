using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.PortCode.Dto;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.PortCode
{
  public interface IPortCodeApplication : ISjcEBookingApplicationBase
  {
    // Task<PagedResultDto<RlPortCodeDtoOutput>> QueryPage(PortCodeQueryInput input);
    // Task<RlPortCodeDtoOutput> Save(RlPortCodeCreateUpdateDtoInput input);
    // Task Delete(long id);
    Task<PortCodeQueryOptionsOutput> QueryOptions(PortCodeQueryOptionsInput input);
  }
}
