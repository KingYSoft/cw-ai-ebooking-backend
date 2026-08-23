using Abp.BlobStoring;
using Abp.Dependency;
using Facade;
using SjcEBooking.DomainService.Folders;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Folders
{
    /// <summary>
    /// 使用 ABP 默认 Blob Container 实现永久业务文件存储。
    /// </summary>
    public class AppFileStorage : IAppFileStorage, ITransientDependency
    {
        private readonly IAppFolders _appFolders;
        private readonly IBlobContainer _blobContainer;

        /// <summary>初始化统一文件存储。</summary>
        public AppFileStorage(IBlobContainer blobContainer, IAppFolders appFolders)
        {
            _blobContainer = blobContainer;
            _appFolders = appFolders;
        }

        /// <inheritdoc />
        public Task SaveAsync(string blobName, Stream content, bool overrideExisting = true, CancellationToken cancellationToken = default)
        {
            return _blobContainer.SaveAsync(AppBlobPath.NormalizeBlobName(blobName), content, overrideExisting, cancellationToken);
        }

        /// <inheritdoc />
        public Task<Stream> OpenReadAsync(string blobName, CancellationToken cancellationToken = default)
        {
            if (AppFileStorageResolveLegacyLocalPathHelper.TryResolve(_appFolders, blobName, out var physicalPath))
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    // 历史 PDF/EDOC 文件仅保留读取兼容；异步顺序读取可避免大文件下载阻塞工作线程。
                    Stream stream = new FileStream(physicalPath, new FileStreamOptions
                    {
                        Mode = FileMode.Open,
                        Access = FileAccess.Read,
                        Share = FileShare.Read,
                        BufferSize = 64 * 1024,
                        Options = FileOptions.Asynchronous | FileOptions.SequentialScan
                    });
                    return Task.FromResult(stream);
                }
                catch (FileNotFoundException)
                {
                    throw new AppException("File not found.");
                }
                catch (DirectoryNotFoundException)
                {
                    throw new AppException("File not found.");
                }
            }

            return _blobContainer.GetAsync(AppBlobPath.NormalizeBlobName(blobName), cancellationToken);
        }

        /// <inheritdoc />
        public Task<bool> ExistsAsync(string blobName, CancellationToken cancellationToken = default)
        {
            if (AppFileStorageResolveLegacyLocalPathHelper.TryResolve(_appFolders, blobName, out var physicalPath))
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.FromResult(File.Exists(physicalPath));
            }

            return _blobContainer.ExistsAsync(AppBlobPath.NormalizeBlobName(blobName), cancellationToken);
        }

        /// <inheritdoc />
        public Task<bool> DeleteAsync(string blobName, CancellationToken cancellationToken = default)
        {
            if (AppFileStorageResolveLegacyLocalPathHelper.TryResolve(_appFolders, blobName, out var physicalPath))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                    return Task.FromResult(true);
                }

                return Task.FromResult(false);
            }

            return _blobContainer.DeleteAsync(AppBlobPath.NormalizeBlobName(blobName), cancellationToken);
        }
    }
}
