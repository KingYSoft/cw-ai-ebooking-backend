using Abp.Timing;
using Facade;
using Microsoft.EntityFrameworkCore;
using Sjc.Application.Edoc.Dto;
using SjcEBooking.Application.Edoc.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Folders;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Edoc
{
    /// <summary>eBooking 电子文档应用服务。</summary>
    public class EdocApplication : SjcEBookingApplicationBase, IEdocApplication
    {
        private readonly IRepositoryService _repositoryService;
        private readonly IAppFileStorage _appFileStorage;
        private readonly ISessionManager _sessionManager;

        /// <summary>初始化 eBooking 电子文档应用服务。</summary>
        public EdocApplication(
            IRepositoryService repositoryService,
            IAppFileStorage appFileStorage,
            ISessionManager sessionManager)
        {
            _repositoryService = repositoryService;
            _appFileStorage = appFileStorage;
            _sessionManager = sessionManager;
        }

        /// <inheritdoc />
        public async Task<JobEDocsDtoOutput> Save(EdocSaveInput input, Stream file, string fileName)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.ref_no))
            {
                throw new AppException("eBooking reference can not be empty.");
            }
            if (string.IsNullOrWhiteSpace(input.file_type))
            {
                throw new AppException("File type can not be empty.");
            }
            if (file == null)
            {
                throw new AppException("File content can not be empty.");
            }

            var session = await _sessionManager.UserSession();
            if (string.IsNullOrWhiteSpace(session.org_header_pk))
            {
                throw new AppException("Current company is not available.");
            }

            var reference = input.ref_no.Trim();
            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_is_cancelled == 0
                    && x.bkg_org_header_pk == session.org_header_pk
                    && (x.pk == reference || x.bkg_consign_no == reference))
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
            if (ebooking == null)
            {
                throw new AppException("eBooking is not found or access is denied.");
            }

            var storedFileName = $"{Guid.NewGuid():N}_{Path.GetFileName(fileName)}";
            var blobName = AppBlobPath.BuildUploadBlobName(
                AppBlobModule.Forwarding,
                session.org_header_code ?? session.org_header_pk,
                AppBlobFunction.Booking,
                ebooking.bkg_consign_no,
                storedFileName);

            await _appFileStorage.SaveAsync(blobName, file);
            try
            {
                // 文件只保存一次；EBOOKING、BKG、SHP 通过多条 job_e_docs 共享同一 Blob Key。
                var ebookingDocument = new JOB_E_DOCS
                {
                    pk = Guid.NewGuid().ToString(),
                    parent_table = "EBOOKING",
                    related_key = ebooking.pk,
                    file_name = Path.GetFileName(fileName),
                    file_type = input.file_type,
                    file_type_code = input.file_type,
                    file_path = blobName,
                    ref_no = ebooking.bkg_consign_no,
                    received_time = Clock.Now,
                    company_pk = session.org_header_pk,
                    create_user = session.login_name,
                    is_ebooking_visible = 1,
                    is_forward = 1,
                };
                ebookingDocument.Id = await _repositoryService.JobEDocsRepository.InsertAndGetIdAsync(ebookingDocument);

                var sjcBooking = await _repositoryService.BkgBookingRepository.GetAllReadonly()
                    .Where(x => x.bkg_is_cancelled == 0
                        && x.bkg_is_ebooking == 1
                        && x.bkg_ebooking_number == ebooking.bkg_consign_no)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync();
                if (sjcBooking != null)
                {
                    var bookingJob = await _repositoryService.JobJobRepository.GetAllReadonly()
                        .FirstOrDefaultAsync(x => x.job_is_active == 1
                            && x.job_parent_table_code == "BKG"
                            && x.job_parent_id == sjcBooking.pk);
                    await _repositoryService.JobEDocsRepository.InsertAsync(new JOB_E_DOCS
                    {
                        pk = Guid.NewGuid().ToString(),
                        parent_table = "BKG",
                        related_key = sjcBooking.pk,
                        file_name = ebookingDocument.file_name,
                        file_type = ebookingDocument.file_type,
                        file_type_code = ebookingDocument.file_type_code,
                        file_path = blobName,
                        ref_no = sjcBooking.bkg_consign_no,
                        received_time = ebookingDocument.received_time,
                        company_pk = bookingJob?.job_company,
                        branch_pk = bookingJob?.job_branch,
                        department_pk = bookingJob?.job_department,
                        create_user = session.login_name,
                        is_ebooking_visible = 1,
                        is_forward = 0,
                    });

                    var shipment = await _repositoryService.ShpShipmentRepository.GetAllReadonly()
                        .Where(x => x.shp_is_cancelled == 0
                            && (x.shp_ebooking_number == ebooking.bkg_consign_no
                                || x.shp_consign_no == sjcBooking.bkg_consign_no))
                        .OrderByDescending(x => x.Id)
                        .FirstOrDefaultAsync();
                    if (shipment != null)
                    {
                        var shipmentJob = await _repositoryService.JobJobRepository.GetAllReadonly()
                            .FirstOrDefaultAsync(x => x.job_is_active == 1
                                && x.job_parent_table_code == "SHP"
                                && x.job_parent_id == shipment.pk);
                        await _repositoryService.JobEDocsRepository.InsertAsync(new JOB_E_DOCS
                        {
                            pk = Guid.NewGuid().ToString(),
                            parent_table = "SHP",
                            related_key = shipment.pk,
                            file_name = ebookingDocument.file_name,
                            file_type = ebookingDocument.file_type,
                            file_type_code = ebookingDocument.file_type_code,
                            file_path = blobName,
                            ref_no = shipment.shp_consign_no,
                            received_time = ebookingDocument.received_time,
                            company_pk = shipmentJob?.job_company,
                            branch_pk = shipmentJob?.job_branch,
                            department_pk = shipmentJob?.job_department,
                            create_user = session.login_name,
                            is_ebooking_visible = 1,
                            is_forward = 0,
                        });
                    }
                }

                return ObjectMapper.Map<JobEDocsDtoOutput>(ebookingDocument);
            }
            catch
            {
                await _appFileStorage.DeleteAsync(blobName);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<EdocTblOutput> Search(EdocSearchInput input)
        {
            var output = new EdocTblOutput();
            if (input == null || string.IsNullOrWhiteSpace(input.related_key))
            {
                return output;
            }

            var session = await _sessionManager.UserSession();
            var reference = input.related_key.Trim();
            var ebookingPk = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_is_cancelled == 0
                    && x.bkg_org_header_pk == session.org_header_pk
                    && (x.pk == reference || x.bkg_consign_no == reference))
                .Select(x => x.pk)
                .FirstOrDefaultAsync();
            if (string.IsNullOrWhiteSpace(ebookingPk))
            {
                return output;
            }

            var documents = await _repositoryService.JobEDocsRepository.GetAllReadonly()
                .Where(x => x.parent_table == "EBOOKING"
                    && x.related_key == ebookingPk
                    && x.is_ebooking_visible == 1)
                .OrderByDescending(x => x.received_time)
                .ToListAsync();
            output.list = ObjectMapper.Map<List<JobEDocsDtoOutput>>(documents);
            return output;
        }

        /// <inheritdoc />
        public async Task<EdocDownloadOutput> Download(long id)
        {
            var session = await _sessionManager.UserSession();
            var document = await _repositoryService.JobEDocsRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.Id == id
                    && x.parent_table == "EBOOKING"
                    && x.is_ebooking_visible == 1);
            if (document == null)
            {
                throw new AppException("Document is not found.");
            }

            var ebookingDocument = await _repositoryService.JobEDocsRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.parent_table == "EBOOKING"
                    && x.file_path == document.file_path
                    && x.is_ebooking_visible == 1);
            var canAccess = ebookingDocument != null
                && await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                    .AnyAsync(x => x.pk == ebookingDocument.related_key
                        && x.bkg_is_cancelled == 0
                        && x.bkg_org_header_pk == session.org_header_pk);
            if (!canAccess)
            {
                throw new AppException("Document is not found or access is denied.");
            }

            return new EdocDownloadOutput
            {
                file_name = document.file_name,
                content = await _appFileStorage.OpenReadAsync(document.file_path),
            };
        }

        /// <inheritdoc />
        public async Task Delete(long id)
        {
            var session = await _sessionManager.UserSession();
            var document = await _repositoryService.JobEDocsRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == id
                    && x.parent_table == "EBOOKING"
                    && x.is_ebooking_visible == 1);
            if (document == null)
            {
                throw new AppException("Document is not found.");
            }

            var ebookingDocument = await _repositoryService.JobEDocsRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.parent_table == "EBOOKING"
                    && x.file_path == document.file_path
                    && x.is_ebooking_visible == 1);
            var canAccess = ebookingDocument != null
                && await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                    .AnyAsync(x => x.pk == ebookingDocument.related_key
                        && x.bkg_is_cancelled == 0
                        && x.bkg_org_header_pk == session.org_header_pk);
            if (!canAccess)
            {
                throw new AppException("Document is not found or access is denied.");
            }

            var linkedDocuments = await _repositoryService.JobEDocsRepository.GetAll()
                .Where(x => x.file_path == document.file_path)
                .ToListAsync();
            foreach (var linkedDocument in linkedDocuments)
            {
                await _repositoryService.JobEDocsRepository.DeleteAsync(linkedDocument);
            }
            await _appFileStorage.DeleteAsync(document.file_path);
        }

        #region ebooking warehouse

        /// <inheritdoc />
        public async Task WhsSave(WhsEdocSaveInput input,Stream file,string fileName,CancellationToken cancellationToken = default)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.ref_no))
            {
                throw new AppException("Ref No can not null.");
            }
            if (string.IsNullOrWhiteSpace(input.file_type))
            {
                throw new AppException("File Type can not null.");
            }
            if (file == null)
            {
                throw new AppException("File content can not be empty.");
            }

            // WHS 文档固定关联未取消的 whs_order，related_key 只保存主表 pk。
            var relatedKey = await _repositoryService.EbookingWhsOrderRepository.GetAllReadonly()
                .Where(order => order.wso_consign_no == input.ref_no&& order.wso_is_cancelled == 0)
                .Select(order => order.pk)
                .FirstOrDefaultAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(relatedKey))
            {
                throw new AppException($"No record found for WHS with ref_no: {input.ref_no}");
            }

            var blobName = AppBlobPath.BuildUploadBlobName(
                AppBlobModule.Warehouse,
                null,
                AppBlobFunction.So,
                input.ref_no,
                fileName);
            var safeFileName = Path.GetFileName(blobName);

            // 先保存 Blob，再写业务记录；数据库失败时补偿删除本次文件，避免产生孤儿对象。
            await _appFileStorage.SaveAsync(blobName, file, cancellationToken: cancellationToken);
            var entity = new WHS_E_DOCS
            {
                parent_table = "WSO",
                related_key = relatedKey,
                file_name = safeFileName,
                file_type = input.file_type,
                file_path = blobName,
                ref_no = input.ref_no,
                received_time = Clock.Now,
                file_type_code = input.file_type,
            };

            try
            {
                entity.Id = await _repositoryService.WhsEDocsRepository.InsertAndGetIdAsync(entity);
            }
            catch
            {
                try
                {
                    // 即使请求已取消，也必须尝试完成数据库失败后的 Blob 补偿清理。
                    await _appFileStorage.DeleteAsync(blobName, CancellationToken.None);
                }
                catch (Exception cleanupException)
                {
                    Logger.Warn($"Delete orphan WHS blob failed. BlobName={blobName}", cleanupException);
                }

                throw;
            }
        }

        /// <inheritdoc />
        public async Task<WhsEdocSearchOutput> WhsSearch(WhsEdocSearchInput input,CancellationToken cancellationToken = default)
        {
            var output = new WhsEdocSearchOutput();
            if (input == null || string.IsNullOrWhiteSpace(input.related_key))
            {
                return output;
            }

            var relatedKey = input.related_key.Trim();

            // WHS 查询以 whs_order.pk 为唯一关联条件，不使用当前用户部门限制。
            output.list = await _repositoryService.WhsEDocsRepository.GetAllReadonly()
                .Where(document => document.related_key == relatedKey)
                .OrderByDescending(document => document.received_time)
                .Select(document => new WhsEDocsDtoOutput
                {
                    Id = document.Id,
                    pk = document.pk,
                    parent_table = document.parent_table,
                    related_key = document.related_key,
                    file_name = document.file_name,
                    file_type = document.file_type,
                    file_path = document.file_path,
                    ref_no = document.ref_no,
                    remarks = document.remarks,
                    received_time = document.received_time,
                    company_pk = document.company_pk,
                    department_pk = document.department_pk,
                    branch_pk = document.branch_pk,
                    create_user = document.create_user,
                    last_modify_user = document.last_modify_user,
                    is_ebooking_visible = document.is_ebooking_visible,
                    file_type_code = document.file_type_code,
                    file_type_name = document.file_type_name,
                })
                .ToListAsync(cancellationToken);

            return output;
        }


        #endregion
    }
}
