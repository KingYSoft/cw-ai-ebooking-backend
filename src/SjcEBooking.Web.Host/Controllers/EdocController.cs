// using Abp.IO.Extensions;
// using Facade;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.StaticFiles;
// using SjcEBooking.Application.Edoc;
// using SjcEBooking.Application.Edoc.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.DomainService.Folders;
// using SjcEBooking.Web.Core.Controllers;
// using System.ComponentModel.DataAnnotations;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("edoc")]
//     public class EdocController : SjcEBookingControllerBase
//     {
//         private readonly IEdocApplication _edocApplication;
//         private readonly IAppFolders _appFolders;
//         public EdocController(IEdocApplication edocApplication, IAppFolders appFolders)
//         {
//             _edocApplication = edocApplication;
//             _appFolders = appFolders;
//         }

//         [Route("search")]
//         [HttpPost]
//         public async Task<JsonResponse<EdocTblOutput>> EdocSearch([Required][FromBody] EdocSearchInput input)
//         {
//             return new JsonResponse<EdocTblOutput>
//             {
//                 Data = await _edocApplication.Search(input)
//             };
//         }

//         [Route("save")]
//         [HttpPost]
//         public async Task<JsonResponse<JobEDocsDtoOutput>> EdocSave(IFormFile file, [FromForm] string parent_table,
//             [FromForm] string file_type, [FromForm] string ref_no)
//         {
//             if (file == null)
//             {
//                 throw new AppException("file can not null.");
//             }
//             var allowedTypes = new[]
//             {
//                 "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", // .xlsx
//                 "application/vnd.ms-excel",                                           // .xls
//                 "application/vnd.openxmlformats-officedocument.wordprocessingml.document", // .docx
//                 "application/msword",                                                 // .doc
//                 "application/pdf",                                                    // .pdf
//                 "image/jpeg",                                                         // .jpeg/.jpg
//                 "image/png",                                                          // .png
//                 "application/zip",                                                    // .zip
//                 "application/x-zip-compressed",                                       // .zip (Windows)
//             };

//             if (!allowedTypes.Contains(file.ContentType))
//             {
//                 throw new AppException("file type incorrect. Allowed: word, excel, pdf, jpeg, png, zip.");
//             }
//             if (file.Length > 100 * 1024 * 1024)
//             {
//                 throw new AppException($"{file.FileName} too large, exceed 100M.");
//             }
//             byte[] fileBytes;
//             using (var stream = file.OpenReadStream())
//             {
//                 fileBytes = stream.GetAllBytes();
//             }

//             var input = new EdocSaveInput
//             {
//                 parent_table = parent_table,
//                 file_type = file_type,
//                 ref_no = ref_no,
//             };

//             return new JsonResponse<JobEDocsDtoOutput>()
//             {
//                 Data = await _edocApplication.Save(input, fileBytes, file.FileName)
//             };
//         }

//         [Route("download-files")]
//         [HttpPost]
//         public async Task<IActionResult> DownloadFiles([Required][FromBody] JobEDocsCreateUpdateDtoInput input)
//         {
//             var filePath = Path.GetFullPath($"{_appFolders.WebRootPath}{input.file_path}");
//             if (!System.IO.File.Exists(filePath))
//             {
//                 throw new AppException("file not found.");
//             }
//             var ff = new System.IO.FileInfo(filePath);
//             // 获取 content-type 工具
//             var provider = new FileExtensionContentTypeProvider();
//             if (!provider.TryGetContentType(ff.Name, out string contentType))
//             {
//                 contentType = "application/octet-stream";
//             }
//             var bytes = System.IO.File.ReadAllBytes(filePath);
//             await Task.CompletedTask;
//             return File(bytes, contentType);
//         }
//     }
// }
