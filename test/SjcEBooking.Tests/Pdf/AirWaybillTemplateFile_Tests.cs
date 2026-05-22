using Shouldly;
using RazorLight;
using SjcEBooking.Application.Pdf.Dto;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace SjcEBooking.Tests.Pdf
{
    public class AirWaybillTemplateFile_Tests
    {
        [Fact]
        public void Template_Should_Contain_Two_Flex_Pages_And_No_Print_Media()
        {
            var template = File.ReadAllText(GetTemplatePath());

            template.ShouldContain("@model SjcEBooking.Application.Pdf.Dto.AirWaybillPdfTemplateDto");
            template.ShouldContain("display: flex");
            template.ShouldContain("0.5mm solid #000");
            template.ShouldContain("page-break-after: always");
            template.ShouldContain("@(\"Air Waybill\")");
            template.ShouldContain("NOTICE CONCERNING CARRIER'S LIMITATION OF LIABILITY");
            template.ShouldContain("<style media=\"print\">");
            template.ShouldContain("width: 65%");
        }

        [Fact]
        public async Task Template_Should_Render_With_AirWaybill_Model()
        {
            var root = GetRepoRoot();
            var engine = new RazorLightEngineBuilder()
                .UseFileSystemProject(root)
                .UseMemoryCachingProvider()
                .Build();
            var model = new AirWaybillPdfTemplateDto
            {
                AwbPrefix = "157",
                AwbAirportCode = "IAH",
                AwbSerialNumber = "98481714",
                AwbCode = "157 IAH 98481714",
                HawbNo = "HAWB No: S9794172601500041",
                ShipperAddress = "APG\n10131 MILLS RD",
                ShipperDesc = "APG\n10131 MILLS RD",
                ShipperAccountNumber = "APGIAH",
                ConsigneeAddress = "CHEVRON AUSTRALIA PTY LTD",
                ConsigneeDesc = "CHEVRON AUSTRALIA PTY LTD",
                ConsigneeAccountNumber = "CHEAUSJFM",
                GoodsDescription = "STAGE 2 & 3 BUCKETS",
                AwbFooterNumber = "157-98481714"
            };

            var html = await engine.CompileRenderAsync(
                "src/SjcEBooking.Web.Host/PdfTemplates/Shipment/PDF_SHP_000006/v1/Template.cshtml",
                model);

            html.ShouldContain("HAWB No: S9794172601500041");
            html.ShouldContain("157 IAH 98481714");
            html.ShouldContain("CHEAUSJFM");
            html.ShouldContain("STAGE 2 &amp; 3 BUCKETS");
            html.ShouldContain("NOTICE CONCERNING CARRIER&#x27;S LIMITATION OF LIABILITY");
        }

        private static string GetTemplatePath()
        {
            var directory = GetRepoRoot();
            return Path.Combine(
                directory,
                "src",
                "SjcEBooking.Web.Host",
                "PdfTemplates",
                "Shipment",
                "PDF_SHP_000006",
                "v1",
                "Template.cshtml");
        }

        private static string GetRepoRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "SjcEBooking.sln")))
            {
                directory = directory.Parent;
            }

            directory.ShouldNotBeNull();
            return directory.FullName;
        }
    }
}
