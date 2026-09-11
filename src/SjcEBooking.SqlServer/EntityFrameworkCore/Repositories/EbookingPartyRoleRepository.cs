using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace SjcEBooking.SqlServer.EntityFrameworkCore.Repositories
{
    public partial class EbookingPartyRoleRepository
    {
        public async Task AcquireTransactionLockAsync(string rolePk)
        {
            // The application starts a transactional UOW before any role/relation reads.
            // Transaction ownership releases the lock only on commit or rollback, across hosts.
            var resource = "party-role:" + rolePk.Trim().ToUpperInvariant();
            var context = await GetDbContextAsync();
            await context.Database.ExecuteSqlInterpolatedAsync($@"
DECLARE @result int;
EXEC @result = sys.sp_getapplock
    @Resource = {resource}, @LockMode = 'Exclusive',
    @LockOwner = 'Transaction', @LockTimeout = 15000;
IF @result < 0
    THROW 51000, 'Failed to acquire Party Role transaction lock.', 1;");
        }
    }
}
