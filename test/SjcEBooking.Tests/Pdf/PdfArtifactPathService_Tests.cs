using Shouldly;
using SjcEBooking.Application.Pdf.Internal;
using SjcEBooking.DomainService.Folders;
using System.IO;
using System.Text;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    public class PdfArtifactPathService_Tests
    {
        [Fact]
        public void BuildFullPdfPath_Should_Convert_Output_Url_Back_To_Disk_Path()
        {
            var appFolders = new AppFolders
            {
                FilePdfFolder = @"E:\pdf-root"
            };
            var service = new PdfArtifactPathService(appFolders);

            var result = service.BuildFullPdfPath("/files/pdf/202604/demo.pdf");

            result.ShouldBe(@"E:\pdf-root\202604\demo.pdf");
        }

        [Fact]
        public void BuildFullHtmlPath_Should_Use_Same_Folder_And_File_Name_As_Pdf()
        {
            var appFolders = new AppFolders
            {
                FilePdfFolder = @"E:\pdf-root"
            };
            var service = new PdfArtifactPathService(appFolders);

            var result = service.BuildFullHtmlPath(@"E:\pdf-root\202604\demo.pdf");

            result.ShouldBe(@"E:\pdf-root\202604\demo.html");
        }

        [Fact]
        public void SaveHtmlArtifact_Should_Write_Html_Content_Using_Utf8()
        {
            var root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(root);

            try
            {
                var appFolders = new AppFolders
                {
                    FilePdfFolder = root
                };
                var service = new PdfArtifactPathService(appFolders);
                var pdfFullPath = Path.Combine(root, "202604", "demo.pdf");
                const string html = "<html><body>pdf preview</body></html>";

                service.SaveHtmlArtifact(pdfFullPath, html);

                var htmlFullPath = Path.Combine(root, "202604", "demo.html");
                File.Exists(htmlFullPath).ShouldBeTrue();
                File.ReadAllText(htmlFullPath, Encoding.UTF8).ShouldBe(html);
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }
    }
}
