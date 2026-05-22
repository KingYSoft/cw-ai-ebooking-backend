using System.Threading.Tasks;
using SjcEBooking.Application.EditLock.Dto;

namespace SjcEBooking.Application.EditLock
{
    public interface IEditLockApplication : ISjcEBookingApplicationBase
    {
        Task<EditLockResultDto> Acquire(EditLockAcquireInput input);
        Task<EditLockResultDto> Release(EditLockReleaseInput input);
        Task<EditLockResultDto> ReleaseCurrentUserLock();
        Task ValidateCanSave(string businessType, string pk);
        // Task ValidateCanSaveAny(string pk, params string[] businessTypes);
    }
}
