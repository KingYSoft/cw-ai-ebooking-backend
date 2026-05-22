namespace SjcEBooking.DomainService.Folders
{
    public interface IAppFolders
    {
        /// <summary>
        /// 临时文件下载文件夹 /temps//downloads/
        /// </summary>
        string TempFileDownloadFolder { get; }
        /// <summary>
        /// 临时文件上传文件夹 /temps/uploads/
        /// </summary>
        string TempFileUploadFolder { get; }

        /// <summary>
        /// 文件上传后保存的路径 /files/uploads/
        /// </summary>
        string FileUploadFolder { get; }
        /// <summary>
        /// /files/pdf/
        /// </summary>
        string FilePdfFolder { get; }
        /// <summary>
        /// /files/pdf/
        /// </summary>
        string FilePdfUrl { get; }
        string WebRootPath { get; }
        string FileEDocFolder { get; }
        /// <summary>
        /// /files/edoc
        /// </summary>
        string FileEDocUrl { get; }
        /// <summary>
        /// sun dir
        /// </summary>
        string SunDir { get; }
    }
}
