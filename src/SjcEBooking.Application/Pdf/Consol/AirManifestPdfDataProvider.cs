// using Facade;
// using Microsoft.AspNetCore.Hosting;
// using SjcEBooking.Application.Pdf.Internal;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Pdf.Consol
// {
//     internal class AirManifestPdfDataProvider : IPdfBusinessDataProvider
//     {
//         private readonly IRepositoryService _repositoryService;
//         private readonly IWebHostEnvironment _webHostEnvironment;

//         public AirManifestPdfDataProvider(IRepositoryService repositoryService, IWebHostEnvironment webHostEnvironment)
//         {
//             _repositoryService = repositoryService;
//             _webHostEnvironment = webHostEnvironment;
//         }


//         public string BusinessTable => "CON";
//         public string TemplateCode => "PDF_CON_000001";

//         public Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
//         {

//             var entity = _repositoryService.ConConsolRepository.GetAllReadonly()
//                 .Where(x => x.con_is_cancelled == 0)
//                 .FirstOrDefault(x => x.pk == businessPk.Trim());

//             if (entity == null)
//                 throw new AppException("consol not found.");

//             return Task.FromResult(new PdfBusinessIdentity
//             {
//                 Id = entity.Id,
//                 BusinessPk = entity.pk,
//                 BusinessNo = entity.con_unique_consign_ref,
//                 SourceEntity = entity
//             });
//         }

//         public async Task<PdfBusinessRenderData> BuildRenderDataAsync(
//             PdfBusinessIdentity identity, UserSessionInfoDto session, string versionNo)
//         {
//             var consol = identity.SourceEntity as CON_CONSOL
//                 ?? _repositoryService.ConConsolRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == identity.BusinessPk);

//             if (consol == null)
//                 throw new AppException("consol not found.");

//             await Task.CompletedTask;

//             return new PdfBusinessRenderData
//             {
//                 BusinessTable = BusinessTable,
//                 BusinessPk = consol.pk,
//                 BusinessNo = consol.con_unique_consign_ref,
//                 TemplateCode = TemplateCode,
//                 Model = AirManifestPdfTemplateFactory.Build(
//                     _repositoryService, consol, session,
//                 _webHostEnvironment.ContentRootPath)
//             };
//         }

//         public Task SavePdfUrlAsync(string businessPk, string pdfUrl)
//         {
//             // Air Manifest 暂不需要回写 PDF URL
//             return Task.CompletedTask;
//         }
//     }
// }
