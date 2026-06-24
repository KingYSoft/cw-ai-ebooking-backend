// using Facade;
// using Microsoft.AspNetCore.Hosting;
// using SjcEBooking.Application.Pdf.Dto;
// using SjcEBooking.Application.Pdf.Internal;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     /// <summary>
//     /// Ocean Manifest PDF 数据提供者 — 负责业务数据查询和验证。
//     /// </summary>
//     internal class OceanManifestPdfDataProvider : IPdfBusinessDataProvider
//     {
//         private readonly IRepositoryService _repositoryService;
//         private readonly IWebHostEnvironment _webHostEnvironment;
//         public OceanManifestPdfDataProvider(IRepositoryService repositoryService, IWebHostEnvironment webHostEnvironment)
//         {
//             _repositoryService = repositoryService;
//             _webHostEnvironment = webHostEnvironment;
//         }
//         /// <summary>业务表标识。</summary>
//         public string BusinessTable => "CON";

//         /// <summary>模板代码。</summary>
//         public string TemplateCode => "PDF_SHP_000004";

//         /// <summary>
//         /// 解析业务主键，验证并装单有效性。
//         /// </summary>
//         public Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
//         {
//             var entity = _repositoryService.ConConsolRepository.GetAllReadonly()
//                 .Where(x => x.con_is_cancelled == 0)
//                 .FirstOrDefault(x => x.pk == businessPk.Trim());

//             if (entity == null)
//                 throw new AppException("Consol not found or has been cancelled.");

//             return Task.FromResult(new PdfBusinessIdentity
//             {
//                 Id = entity.Id,
//                 BusinessPk = entity.pk,
//                 BusinessNo = entity.con_unique_consign_ref,
//                 SourceEntity = entity
//             });
//         }

//         /// <summary>
//         /// 构建PDF渲染数据。
//         /// </summary>
//         public async Task<PdfBusinessRenderData> BuildRenderDataAsync(
//             PdfBusinessIdentity identity,
//             UserSessionInfoDto session,
//             string versionNo)
//         {
//             var consol = identity.SourceEntity as CON_CONSOL
//                 ?? _repositoryService.ConConsolRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == identity.BusinessPk);

//             if (consol == null)
//                 throw new AppException("Consol not found.");

//             var templateDto = await Task.Run(() =>
//                 OceanManifestPdfTemplateFactory.Build(
//                     _repositoryService, consol, session, _webHostEnvironment));

//             return new PdfBusinessRenderData
//             {
//                 BusinessTable = BusinessTable,
//                 BusinessPk = consol.pk,
//                 BusinessNo = consol.con_unique_consign_ref,
//                 TemplateCode = TemplateCode,
//                 Model = templateDto
//             };
//         }

//         /// <summary>
//         /// Ocean Manifest 不需要回写 PDF URL（报表类文档）。
//         /// </summary>
//         public Task SavePdfUrlAsync(string businessPk, string pdfUrl)
//         {
//             return Task.CompletedTask;
//         }
//     }
// }
