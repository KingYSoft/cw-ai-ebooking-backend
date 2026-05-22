using Abp.Dependency;

namespace SjcEBooking.DomainService.Folders
{
    public class AppFolders : IAppFolders, ISingletonDependency
    {
        public string TempFileUploadFolder { get; set; }
        public string TempFileDownloadFolder { get; set; }
        public string FileUploadFolder { get; set; }
        public string FilePdfFolder { get; set; }
        public string FilePdfUrl { get; set; }

        public string FileEDocFolder { get; set; }
        public string WebRootPath { get; set; }
        public string FileEDocUrl { get; set; }

        public string SunDir { get; set; }
    }
}
