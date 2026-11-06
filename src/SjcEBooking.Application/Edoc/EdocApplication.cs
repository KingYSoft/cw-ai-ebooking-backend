using Abp.Timing;
using Facade;
using Microsoft.EntityFrameworkCore;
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
    }
}
