using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Abp.Dependency;

namespace SjcEBooking.Application.EditLock
{
    public class EditLockRecordLockProvider : ISingletonDependency
    {
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new ConcurrentDictionary<string, SemaphoreSlim>();

        // 单实例部署下，按业务记录串行化抢锁流程，避免两个用户同时检查到未占用后都写入成功。
        public async Task<T> ForRecord<T>(string recordKey, Func<Task<T>> action)
        {
            var gate = _locks.GetOrAdd(recordKey ?? string.Empty, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                return await action();
            }
            finally
            {
                gate.Release();
            }
        }
    }
}
