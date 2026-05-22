using SjcEBooking.Application.Pdf.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Pdf
{
    /// <summary>
    /// PDF 生成应用服务接口。
    /// </summary>
    public interface IPdfApplication : ISjcEBookingApplicationBase
    {
        /// <summary>
        /// 根据业务数据和模板配置生成 PDF。
        /// </summary>
        Task<PdfGenerateOutput> Generate(PdfGenerateInput input);
    }
}
