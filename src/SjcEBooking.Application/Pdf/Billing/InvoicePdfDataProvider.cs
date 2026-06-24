// using Abp.Extensions;
// using Facade;
// using Microsoft.AspNetCore.Hosting;
// using SjcEBooking.Application.Pdf.Internal;
// using SjcEBooking.DomainService.Authorization.Session.Dto;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.Po;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Pdf.Billing
// {
//     internal class InvoicePdfDataProvider : IPdfBusinessDataProvider
//     {
//         private readonly IRepositoryService _repositoryService;
//         private readonly IWebHostEnvironment _webHostEnvironment;
//         public InvoicePdfDataProvider(IRepositoryService repositoryService, IWebHostEnvironment webHostEnvironment)
//         {
//             _repositoryService = repositoryService;
//             _webHostEnvironment = webHostEnvironment;
//         }

//         public string BusinessTable => "TTL_TEMP";
//         public string TemplateCode => "PDF_INV_000001";

//         public Task<PdfBusinessIdentity> ResolveIdentityAsync(string businessPk)
//         {
//             var query = _repositoryService.TtlTempLinesRepository.GetAllReadonly()
//                         .Where(x => x.ttl_is_cancelled == 0);
//             var entity = query.FirstOrDefault(x => x.pk == businessPk.Trim());

//             if (entity == null)
//             {
//                 throw new AppException("draft invoice line not found.");
//             }

//             return Task.FromResult(new PdfBusinessIdentity
//             {
//                 Id = entity.Id,
//                 BusinessPk = entity.pk,
//                 BusinessNo = entity.ttl_temp_number,
//                 SourceEntity = entity
//             });
//         }

//         public async Task<PdfBusinessRenderData> BuildRenderDataAsync(PdfBusinessIdentity identity, UserSessionInfoDto session, string versionNo)
//         {

//             if (string.IsNullOrWhiteSpace(session?.branch_pk))
//             {
//                 throw new AppException(("UserBranchNotFound"));
//             }
//             var userBranchPk = session.branch_pk;
//             //测试
//             //var userBranchPk = "D1BA2834-B1CC-4493-BDC0-0758CAB7FD97";

//             var tempLine = identity.SourceEntity as TTL_TEMP_LINES
//                 ?? _repositoryService.TtlTempLinesRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == identity.BusinessPk && x.ttl_branch == userBranchPk);

//             if (tempLine == null)
//             {
//                 throw new AppException("draft invoice line not found.");
//             }

//             // Get all lines with the same invoice number (ttl_temp_number)
//             var allLinesForInvoice = _repositoryService.TtlTempLinesRepository.GetAllReadonly()
//                 .Where(x => x.ttl_temp_number == tempLine.ttl_temp_number
//                     && x.ttl_is_cancelled != 1 && x.ttl_branch == userBranchPk)
//                 .ToList();

//             // Resolve JOB_JOB from ttl_job
//             var job = _repositoryService.JobJobRepository.GetAllReadonly()
//                 .FirstOrDefault(x => x.pk == tempLine.ttl_job && x.job_branch == userBranchPk);
//             if (job == null)
//             {
//                 throw new AppException("job not found for draft invoice.");
//             }

//             // Resolve SHP_SHIPMENT from job_parent_id
//             SHP_SHIPMENT shipment = null;
//             if (job.job_parent_table_code == "SHP" && !job.job_parent_id.IsNullOrWhiteSpace())
//             {
//                 shipment = _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                     .FirstOrDefault(x => x.pk == job.job_parent_id);
//             }
//             if (shipment == null)
//             {
//                 throw new AppException("shipment not found for draft invoice.");
//             }

//             await Task.CompletedTask;

//             return new PdfBusinessRenderData
//             {
//                 BusinessTable = BusinessTable,
//                 BusinessPk = tempLine.pk,
//                 BusinessNo = tempLine.ttl_temp_number,
//                 TemplateCode = TemplateCode,
//                 Model = InvoicePdfTemplateFactory.Build(_repositoryService, tempLine, allLinesForInvoice, job, shipment, session,
//                 _webHostEnvironment.ContentRootPath)
//             };
//         }

//         public Task SavePdfUrlAsync(string businessPk, string pdfUrl)
//         {
//             // No-op for now; invoice PDFs don't need to write back a URL to the draft line
//             return Task.CompletedTask;
//         }
//     }
// }
