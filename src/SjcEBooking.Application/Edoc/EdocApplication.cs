// using Abp.IO;
// using Abp.Runtime.Caching;
// using Abp.Timing;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Edoc.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.DomainService.Folders;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Edoc
// {
//     public class EdocApplication : SjcEBookingApplicationBase, IEdocApplication
//     {
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IRepositoryService _repositoryService;
//         private readonly ICacheManager _cacheManager;
//         private readonly IAppFolders _appFolders;

//         public EdocApplication(
//             IAppSqlServerRepository appSqlServerRepository,
//             IRepositoryService repositoryService,
//             ICacheManager cacheManager,
//             IAppFolders appFolders
//             )
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//             _repositoryService = repositoryService;
//             _cacheManager = cacheManager;
//             _appFolders = appFolders;
//         }


//         public async Task<JobEDocsDtoOutput> Save(EdocSaveInput input, byte[] file, string fileName)
//         {
//             if (string.IsNullOrWhiteSpace(input.ref_no))
//             {
//                 throw new AppException("Ref No can not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.file_type))
//             {
//                 throw new AppException("File Type can not null.");
//             }
//             //保存文件到服务器上
//             var mm = Clock.Now.ToString("yyyyMM");
//             var ext = Path.GetExtension(fileName).ToLower();
//             var newName = $"{Guid.NewGuid().ToString()}{ext}";
//             string mmPath = Path.Combine(_appFolders.FileEDocFolder, mm);
//             DirectoryHelper.CreateIfNotExists(mmPath);
//             string abPaht = Path.Combine(mmPath, newName);
//             File.WriteAllBytes(abPaht, file);

//             var relatedPath = $"{_appFolders.FileEDocUrl}/{mm}/{newName}";


//             //根据 parent_table 类型和 ref_no 查询对应表的 pk 作为 related_key
//             var relatedKey = string.Empty;
//             if (input.parent_table == "BKG")
//             {
//                 var dd = _repositoryService.BkgBookingRepository.GetAllReadonly()
//                       .Where(x => x.bkg_consign_no == input.ref_no).FirstOrDefault();
//                 if (dd != null)
//                 {
//                     if (dd.bkg_is_forward_registered == 1)
//                     {
//                         throw new AppException($"Booking {dd.bkg_consign_no} is locked.");
//                     }
//                     relatedKey = dd.pk;
//                 }
//             }
//             else if (input.parent_table == "SHP")
//             {
//                 var dd = _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                             .Where(x => x.shp_consign_no == input.ref_no).FirstOrDefault();
//                 if (dd != null)
//                 {
//                     relatedKey = dd.pk;
//                 }
//             }
//             else if (input.parent_table == "CON")
//             {
//                 var dd = _repositoryService.ConConsolRepository.GetAllReadonly()
//                             .Where(x => x.con_unique_consign_ref == input.ref_no).FirstOrDefault();
//                 if (dd != null)
//                 {
//                     relatedKey = dd.pk;
//                 }
//             }
//             else
//             {
//                 throw new AppException($"Unsupported parent_table: {input.parent_table}");
//             }

//             if (string.IsNullOrWhiteSpace(relatedKey))
//             {
//                 throw new Facade.AppException($"No record found for {input.parent_table} with ref_no: {input.ref_no}");
//             }

//             //保存数据到db
//             var entity = new JOB_E_DOCS
//             {
//                 parent_table = input.parent_table,
//                 related_key = relatedKey,
//                 file_name = fileName,
//                 file_type = input.file_type,
//                 file_path = relatedPath,
//                 ref_no = input.ref_no,
//                 received_time = Clock.Now,
//             };

//             entity.Id = await _repositoryService.JobEDocsRepository.InsertAndGetIdAsync(entity);
//             return ObjectMapper.Map<JobEDocsDtoOutput>(entity);
//         }

//         public async Task<EdocTblOutput> Search(EdocSearchInput input)
//         {
//             var output = new EdocTblOutput();
//             var query = _repositoryService.JobEDocsRepository.GetAll()
//                 .Where(x => x.parent_table == input.parent_table && x.related_key == input.related_key);
//             var items = await query.OrderByDescending(x => x.received_time)
//                 .ToListAsync();
//             var edocList = ObjectMapper.Map<List<JobEDocsDtoOutput>>(items);

//             output.list = edocList;
//             return output;
//         }
//     }
// }
