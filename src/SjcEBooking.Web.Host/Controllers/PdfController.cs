using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Pdf;
using SjcEBooking.Application.Pdf.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Facade.AspNetCore.Mvc.Authorization;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("pdf")]
    public class PdfController : SjcEBookingControllerBase
    {
        private readonly IPdfApplication _pdfApplication;

        public PdfController(IPdfApplication pdfApplication)
        {
            _pdfApplication = pdfApplication;
        }

        [Route("generate")]
        [HttpPost]
        [NoToken]
        public async Task<JsonResponse<PdfGenerateOutput>> Generate([Required][FromBody] PdfGenerateInput input)
        {
            return new JsonResponse<PdfGenerateOutput>
            {
                Data = await _pdfApplication.Generate(input)
            };
        }
    }
}
