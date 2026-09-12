using SjcEBooking.Application.Edoc.Dto;
using SjcEBooking.Application.Po.Dto;
using System.IO;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Edoc
{
    /// <summary>eBooking 电子文档应用服务。</summary>
    public interface IEdocApplication : ISjcEBookingApplicationBase
    {
        /// <summary>上传并关联 eBooking 文档。</summary>
        Task<JobEDocsDtoOutput> Save(EdocSaveInput input, Stream file, string fileName);

        /// <summary>查询当前公司可见的 eBooking 文档。</summary>
        Task<EdocTblOutput> Search(EdocSearchInput input);

        /// <summary>打开当前公司可见的文档。</summary>
        Task<EdocDownloadOutput> Download(long id);

        /// <summary>删除同一文件的全部业务关联及物理文件。</summary>
        Task Delete(long id);
    }
}
