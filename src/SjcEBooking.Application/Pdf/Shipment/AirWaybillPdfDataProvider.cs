// using Abp.Extensions;
// using Facade;
// using SjcEBooking.Application.Pdf.Internal;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Pdf.Shipment
// {
//     internal class AirWaybillPdfDataProvider : IPdfBusinessDataProvider
//     {
//         private readonly IRepositoryService _repositoryService;

//         public AirWaybillPdfDataProvider(IRepositoryService repositoryService)
//         {
//             _repositoryService = repositoryService;
//         }

//         public string BusinessTable => "SHP";
//         public string TemplateCode => "PDF_SHP_000006";

//         public Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
//         {
//             var normalizedPk = businessPk.IsNullOrWhiteSpace() ? null : businessPk.Trim();
//             var entity = _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                 .Where(x => x.shp_is_cancelled == 0)
//                 .FirstOrDefault(x => x.pk == normalizedPk);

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
//             PdfBusinessIdentity identity,
//             UserSessionInfoDto session,
//             string versionNo)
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
//                 Model = AirWaybillPdfTemplateFactory.Build(_repositoryService, shipment, session)
//             };
//         }

//         public Task SavePdfUrlAsync(string businessPk, string pdfUrl)
//         {
//             return Task.CompletedTask;
//         }
//     }
// }
