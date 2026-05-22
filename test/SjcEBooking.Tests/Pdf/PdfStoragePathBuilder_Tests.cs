using Shouldly;
using SjcEBooking.Application.Pdf.Internal;
using System;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    public class PdfStoragePathBuilder_Tests
    {
        [Fact]
        public void Build_Should_Use_YearMonth_Folder_And_File_Name()
        {
            var now = new DateTime(2026, 3, 29, 10, 30, 0);

            var output = PdfStoragePathBuilder.Build(
                @"E:\pdf-root",
                "BOOKING_DEMO",
                "BKG0001",
                now,
                "pdf");

            output.FolderName.ShouldBe("202603");
            output.RelativePath.ShouldBe(@"202603\BOOKING_DEMO_BKG0001_20260329103000.pdf");
            output.FullPath.ShouldBe(@"E:\pdf-root\202603\BOOKING_DEMO_BKG0001_20260329103000.pdf");
        }
    }

    public class PdfRenderTaskReuseEvaluator_Tests
    {
        [Fact]
        public void Evaluate_Should_Return_None_For_Pending_Task_When_Only_Success_Can_Be_Reused()
        {
            var task = new SjcEBooking.DomainService.Share.Po.PDF_RENDER_TASK
            {
                status = "PENDING",
                CreationTime = new System.DateTime(2026, 3, 29, 10, 0, 0),
                output_relative_path = null
            };

            var result = PdfRenderTaskReuseEvaluator.Evaluate(task, false, new System.DateTime(2026, 3, 29, 10, 3, 0), false, System.TimeSpan.FromMinutes(5));

            result.ShouldBe(PdfRenderTaskReuseKind.None);
        }

        [Fact]
        public void Evaluate_Should_Return_Success_When_File_Exists_Within_Reuse_Window()
        {
            var task = new SjcEBooking.DomainService.Share.Po.PDF_RENDER_TASK
            {
                status = "SUCCESS",
                CreationTime = new System.DateTime(2026, 3, 29, 10, 0, 0),
                output_relative_path = @"202603\file.pdf"
            };

            var result = PdfRenderTaskReuseEvaluator.Evaluate(task, true, new System.DateTime(2026, 3, 29, 10, 4, 59), false, System.TimeSpan.FromMinutes(5));

            result.ShouldBe(PdfRenderTaskReuseKind.Success);
        }

        [Fact]
        public void Evaluate_Should_Ignore_Reused_Success_When_Force_Regenerate_Is_Enabled()
        {
            var task = new SjcEBooking.DomainService.Share.Po.PDF_RENDER_TASK
            {
                status = "SUCCESS",
                CreationTime = new System.DateTime(2026, 3, 29, 10, 0, 0),
                output_relative_path = @"202603\file.pdf"
            };

            var result = PdfRenderTaskReuseEvaluator.Evaluate(task, true, new System.DateTime(2026, 3, 29, 10, 3, 0), true, System.TimeSpan.FromMinutes(5));

            result.ShouldBe(PdfRenderTaskReuseKind.None);
        }
    }
}
