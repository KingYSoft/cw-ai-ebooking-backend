using Facade;
using Facade.Core.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Sjc.Application.Edoc.Dto;
using SjcEBooking.Application.Edoc;
using SjcEBooking.Application.Edoc.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Web.Core.Controllers;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    /// <summary>eBooking 电子文档接口。</summary>
    [Route("edoc")]
    public class EdocController : SjcEBookingControllerBase
    {
        private readonly IEdocApplication _edocApplication;

        /// <summary>初始化电子文档接口。</summary>
        public EdocController(IEdocApplication edocApplication)
        {
            _edocApplication = edocApplication;
        }

        /// <summary>查询当前公司可见的 eBooking 文档。</summary>
        [HttpGet]
        [Route("search")]
        public async Task<JsonResponse<EdocTblOutput>> Search([FromQuery] EdocSearchInput input)
        {
            return new JsonResponse<EdocTblOutput>
            {
                Data = await _edocApplication.Search(input),
            };
        }

        /// <summary>上传 eBooking 文档。</summary>
        [HttpPost]
        [Route("save")]
        public async Task<JsonResponse<JobEDocsDtoOutput>> Save(
            IFormFile file,
            [FromForm] string parent_table,
            [FromForm] string file_type,
            [FromForm] string ref_no)
        {
            if (file == null || file.Length == 0)
            {
                throw new AppException("File can not be empty.");
            }

            var allowedContentTypes = new[]
            {
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "application/vnd.ms-excel",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "application/msword",
                "application/pdf",
                "image/jpeg",
                "image/png",
                "application/zip",
                "application/x-zip-compressed",
                "message/rfc822",
                "application/vnd.ms-outlook",
            };
            var extension = Path.GetExtension(file.FileName);
            var contentTypeAllowed = allowedContentTypes.Contains(
                file.ContentType,
                StringComparer.OrdinalIgnoreCase);
            var extensionFallbackAllowed = string.Equals(extension, ".eml", StringComparison.OrdinalIgnoreCase)
                || string.Equals(extension, ".msg", StringComparison.OrdinalIgnoreCase);
            if (!contentTypeAllowed && !extensionFallbackAllowed)
            {
                throw new AppException("File type incorrect. Allowed: word, excel, pdf, jpeg, png, zip, eml, msg.");
            }
            if (file.Length > 100 * 1024 * 1024)
            {
                throw new AppException($"{file.FileName} too large, exceed 100M.");
            }

            using var stream = file.OpenReadStream();
            var document = await _edocApplication.Save(new EdocSaveInput
            {
                parent_table = parent_table,
                file_type = file_type,
                ref_no = ref_no,
            }, stream, file.FileName);
            return new JsonResponse<JobEDocsDtoOutput>(document);
        }

        /// <summary>下载或预览当前公司可见的文档。</summary>
        [HttpPost]
        [Route("download-files")]
        public async Task<IActionResult> Download([FromBody] JobEDocsCreateUpdateDtoInput input)
        {
            var output = await _edocApplication.Download(input.Id);
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(output.file_name, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            return File(output.content, contentType, output.file_name);
        }

        /// <summary>删除同一文件在 eBooking、Booking、Shipment 下的全部关联。</summary>
        [HttpDelete]
        [Route("delete")]
        public async Task<JsonResponse> Delete([FromQuery] long id)
        {
            await _edocApplication.Delete(id);
            return new JsonResponse();
        }


        /// <summary>查询当前公司可见的 whs eBooking 文档。</summary>
        [HttpGet]
        [Route("whs-search")]
        public async Task<JsonResponse<WhsEdocSearchOutput>> WhsSearch([FromQuery] WhsEdocSearchInput input)
        {
            return new JsonResponse<WhsEdocSearchOutput>
            {
                Data = await _edocApplication.WhsSearch(input),
            };
        }

        /// <summary>
        /// 保存仓储订单电子文档。
        /// </summary>
        [Route("whs-save")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(101 * 1024 * 1024)]
        public async Task<JsonResponse> WhsSave(IFormFile file, [FromForm] string file_type, [FromForm] string ref_no, CancellationToken cancellationToken)
        {
            if (file == null)
            {
                throw new AppException("file can not null.");
            }
            var allowedContentTypes = new[]
            {
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", // .xlsx
                "application/vnd.ms-excel",                                           // .xls
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document", // .docx
                "application/msword",                                                 // .doc
                "application/pdf",                                                    // .pdf
                "image/jpeg",                                                         // .jpeg/.jpg
                "image/png",                                                          // .png
                "application/zip",                                                    // .zip
                "application/x-zip-compressed",                                       // .zip (Windows)
                "message/rfc822",                                                     // .eml
                "application/vnd.ms-outlook",                                         // .msg
            };

            var extension = Path.GetExtension(file.FileName);
            var contentTypeAllowed = allowedContentTypes.Contains(file.ContentType,StringComparer.OrdinalIgnoreCase);
            var extensionFallbackAllowed = string.Equals(extension, ".eml", StringComparison.OrdinalIgnoreCase)
                || string.Equals(extension, ".msg", StringComparison.OrdinalIgnoreCase);
            if (!contentTypeAllowed && !extensionFallbackAllowed)
            {
                throw new AppException("file type incorrect. Allowed: word, excel, pdf, jpeg, png, zip, eml, msg.");
            }
            if (file.Length > 100 * 1024 * 1024)
            {
                throw new AppException($"{file.FileName} too large, exceed 100M.");
            }

            var input = new WhsEdocSaveInput
            {
                file_type = file_type,
                ref_no = ref_no,
            };

            using (var stream = file.OpenReadStream())
            {
                await _edocApplication.WhsSave(input, stream, file.FileName, cancellationToken);
            }

            return new JsonResponse();
        }
    }
}
