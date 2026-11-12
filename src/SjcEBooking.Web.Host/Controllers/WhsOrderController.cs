using Abp.Auditing;
using Facade;
using Facade.AspNetCore.Mvc.Authorization;
using Facade.Core.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.WhsOrder;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.Web.Core.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("whs-order")]
    public class WhsOrderController : SjcEBookingControllerBase
    {
        private readonly IWhsOrderApplication _whsOrderApplication;

        public WhsOrderController(IWhsOrderApplication whsOrderApplication)
        {
            _whsOrderApplication = whsOrderApplication;
        }

        [HttpPost]
        [Route("query-page")]
        public async Task<JsonResponse<WhsOrderQueryPageOutput>> QueryPage([FromBody] WhsOrderQueryPageInput input)
        {
            return new JsonResponse<WhsOrderQueryPageOutput>
            {
                Data = await _whsOrderApplication.QueryPage(input),
            };
        }

        [HttpGet]
        [Route("detail")]
        public async Task<JsonResponse<EbookingWhsOrderDetailOutput>> Detail([FromQuery] string pk)
        {
            return new JsonResponse<EbookingWhsOrderDetailOutput>
            {
                Data = await _whsOrderApplication.Detail(pk),
            };
        }

        [HttpPost]
        [Route("save")]
        public async Task<JsonResponse<WhsOrderSaveOutput>> Save([FromBody] WhsOrderSaveInput input)
        {
            return new JsonResponse<WhsOrderSaveOutput>
            {
                Data = await _whsOrderApplication.Save(input),
            };
        }

        [HttpPost]
        [Route("submit")]
        public async Task<JsonResponse<WhsOrderSaveOutput>> Submit([FromBody] WhsOrderSubmitInput input)
        {
            return new JsonResponse<WhsOrderSaveOutput>
            {
                Data = await _whsOrderApplication.Submit(input),
            };
        }

        /// <summary>
        /// Import WHS Booking by JSON
        /// </summary>
        [Route("import-whs-booking-json")]
        [HttpPost]
        public async Task<JsonResponse<WhsOrderImportJsonOutput>> ImportWhsBookingJson(
            [FromBody] WhsOrderImportJsonInput input)
        {
            var result = await _whsOrderApplication.ImportWhsBookingJsonAsync(input);

            return new JsonResponse<WhsOrderImportJsonOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 上传 PDF/XLSX Booking 文件进行识别
        /// </summary>
        [Route("recognize-whs-booking-file")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(30 * 1024 * 1024)]
        public async Task<JsonResponse<WhsBookingFileRecognizeOutput>> RecognizeWhsBookingFile(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                throw new AppException("Upload file can not be empty.");
            }

            await using var memoryStream = new MemoryStream();

            await file.CopyToAsync(memoryStream, cancellationToken);

            var result = await _whsOrderApplication.RecognizeWhsBookingFileAsync(file.FileName, memoryStream.ToArray(), cancellationToken);

            return new JsonResponse<WhsBookingFileRecognizeOutput>
            {
                Data = result
            };
        }


        /// <summary>
        /// 保存 WHS Order，并上传明细附件
        /// </summary>
        [HttpPost("save-with-item-files")]
        [RequestSizeLimit(100 * 1024 * 1024)]
        public async Task<WhsOrderSaveOutput> SaveWithItemFiles()
        {
            if (!Request.HasFormContentType)
            {
                throw new AppException("Content-Type must be multipart/form-data.");
            }

            var form = await Request.ReadFormAsync();

            var data = form["data"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(data))
            {
                throw new AppException("Order data can not be empty.");
            }

            var uploadFiles = new List<WhsOrderUploadFileInput>();

            const string fileFieldPrefix = "itemFiles__";

            foreach (var formFile in form.Files)
            {
                if (!formFile.Name.StartsWith(fileFieldPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var uploadKey = formFile.Name
                    .Substring(fileFieldPrefix.Length)
                    .Trim();

                if (string.IsNullOrWhiteSpace(uploadKey))
                {
                    throw new AppException($"Item upload key can not be empty. " + $"File: {formFile.FileName}");
                }

                if (formFile.Length <= 0)
                {
                    continue;
                }

                var maxFileSize = 30L * 1024L * 1024L;

                if (formFile.Length > maxFileSize)
                {
                    throw new AppException($"File size can not exceed 30MB. " + $"File: {formFile.FileName}");
                }

                using var stream = new MemoryStream();

                await formFile.CopyToAsync(stream);

                uploadFiles.Add(new WhsOrderUploadFileInput
                {
                    item_file_key = uploadKey,
                    file_name = Path.GetFileName(formFile.FileName),
                    content_type = formFile.ContentType,
                    file_bytes = stream.ToArray()
                });
            }

            return await _whsOrderApplication.SaveItemWithFiles(data, uploadFiles);
        }

        [HttpPost("parse-ebooking-whs-order-items-excel")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(32L * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 32L * 1024 * 1024)]
        [NoToken]
        public async Task<EbookingWhsOrderItemExcelParseOutput> ParseEbookingWhsOrderItemsExcel(EbookingWhsOrderItemExcelUploadForm form, CancellationToken cancellationToken)
        {
            if (form?.file == null || form.file.Length == 0)
                throw new AppException("Upload file cannot be empty.");
            if (form.file.Length > 30L * 1024 * 1024)
                throw new AppException("The uploaded file cannot exceed 30 MB.");
            if (string.IsNullOrWhiteSpace(form.whs_market_pk))
                throw new AppException("WHS Market PK is required.");

            using var stream = new MemoryStream();
            await form.file.CopyToAsync(stream, cancellationToken);
            return await _whsOrderApplication.ParseEbookingWhsOrderItemsExcelAsync(
                new EbookingWhsOrderItemExcelParseInput
                {
                    ebooking_whs_order_pk = form.ebooking_whs_order_pk,
                    whs_market_pk = form.whs_market_pk,
                    whs_market = form.whs_market
                },
                form.file.FileName, stream.ToArray(), cancellationToken);
        }

        /// <summary>
        /// 下载order line导出模板
        /// </summary>
        [Route("download-order-line-template")]
        [HttpGet]
        public async Task<IActionResult> DownloadOrderLineTemplate()
        {
            var bytes = await _whsOrderApplication.DownloadOrderLineTemplateAsync();

            var fileName = $"_SHIPPER_ORDER_LINE_FORMAT_v1_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }


        [HttpGet]
        [Route("whs-ebooking-order-request-unlock")]
        [DisableAuditing]
        public async Task ApproveUnlock( string orderPk)
        {
            await _whsOrderApplication.RequestUnlockAsync(orderPk);
        }

        /// <summary>
        /// 上传 DI PDF/XLSX Booking 文件进行识别
        /// </summary>
        [Route("recognize-di-whs-booking-file")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(30 * 1024 * 1024)]
        [NoToken]
        [DisableAuditing]
        public async Task<JsonResponse<WhsBookingFileRecognizeOutput>> RecognizeWhsDIFile(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                throw new AppException("Upload file can not be empty.");
            }

            await using var memoryStream = new MemoryStream();

            await file.CopyToAsync(memoryStream, cancellationToken);

            var result = await _whsOrderApplication .RecognizeWhsDIFileAsync(
                    file.FileName,
                    memoryStream.ToArray(),
                    cancellationToken);

            return new JsonResponse<WhsBookingFileRecognizeOutput>
            {
                Data = result
            };
        }
    }
}
