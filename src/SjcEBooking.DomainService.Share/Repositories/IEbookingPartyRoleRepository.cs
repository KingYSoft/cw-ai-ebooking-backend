using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Share.Repositories
{
    public partial interface IEbookingPartyRoleRepository
    {
        Task AcquireTransactionLockAsync(string rolePk);
    }
}
