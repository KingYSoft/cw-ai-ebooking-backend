// using Abp.Extensions;
// using Facade;
// using Microsoft.AspNetCore.Hosting;
// using SjcEBooking.Application.Pdf.Internal;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     internal class ArrivalNoticePdfDataProvider : IPdfBusinessDataProvider
//     {
//         private readonly IRepositoryService _repositoryService;
//         private readonly IWebHostEnvironment _webHostEnvironment;

//         public ArrivalNoticePdfDataProvider(IRepositoryService repositoryService, IWebHostEnvironment webHostEnvironment)
//         {
//             _repositoryService = repositoryService;
//             _webHostEnvironment = webHostEnvironment;
//         }

//         public string BusinessTable => "SHP";
//         public string TemplateCode => "PDF_SHP_000002";

//         public Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
//         {
//             var query = _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                         .Where(x => x.shp_is_cancelled == 0);
//             var entity = query.FirstOrDefault(x => x.pk == businessPk.Trim());

//             if (entity == null)
//             {
//                 throw new AppException("shipment not found.");
//             }

//             return Task.FromResult(new PdfBusinessIdentity
//             {
//                 Id = entity.Id,
//                 BusinessPk = entity.pk,
//                 BusinessNo = entity.shp_consign_no,
//                 SourceEntity = entity
//             });
//         }

//         public async Task<PdfBusinessRenderData> BuildRenderDataAsync(
//             PdfBusinessIdentity identity, UserSessionInfoDto session, string versionNo)
//         {
//             var shipment = identity.SourceEntity as SHP_SHIPMENT
//                 ?? _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == identity.BusinessPk);

//             if (shipment == null)
//             {
//                 throw new AppException("shipment not found.");
//             }

//             await Task.CompletedTask;
//             return new PdfBusinessRenderData
//             {
//                 BusinessTable = BusinessTable,
//                 BusinessPk = shipment.pk,
//                 BusinessNo = shipment.shp_consign_no,
//                 TemplateCode = TemplateCode,
//                 Model = ArrivalNoticePdfTemplateFactory.Build(_repositoryService, shipment, session,_webHostEnvironment.ContentRootPath)
//             };
//         }

//         public Task SavePdfUrlAsync(string businessPk, string pdfUrl)
//         {
//             // 暂无 PDF URL 回写需求，与 AirManifestPdfDataProvider 保持一致
//             return Task.CompletedTask;
//         }
//     }
// }
