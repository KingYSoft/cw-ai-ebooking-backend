using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Folders
{
    /// <summary>
    /// 提供永久业务文件的统一 Blob 存储操作。
    /// </summary>
    public interface IAppFileStorage
    {
        /// <summary>保存文件内容。</summary>
        Task SaveAsync(string blobName, Stream content, bool overrideExisting = true, CancellationToken cancellationToken = default);

        /// <summary>打开文件只读流。</summary>
        Task<Stream> OpenReadAsync(string blobName, CancellationToken cancellationToken = default);

        /// <summary>检查文件是否存在。</summary>
        Task<bool> ExistsAsync(string blobName, CancellationToken cancellationToken = default);

        /// <summary>删除文件。</summary>
        Task<bool> DeleteAsync(string blobName, CancellationToken cancellationToken = default);
    }
}
