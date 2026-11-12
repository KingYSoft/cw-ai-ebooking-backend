using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.WhsOrder.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
    public interface IWhsOrderApplication : ISjcEBookingApplicationBase
    {
        Task<WhsOrderQueryPageOutput> QueryPage(WhsOrderQueryPageInput input);
        Task<EbookingWhsOrderDetailOutput> Detail(string pk);
        Task<WhsOrderSaveOutput> Save(WhsOrderSaveInput input);
        Task<WhsOrderSaveOutput> Submit(WhsOrderSubmitInput input);
        Task<WhsOrderImportJsonOutput> ImportWhsBookingJsonAsync(WhsOrderImportJsonInput input);
        Task<WhsBookingFileRecognizeOutput> RecognizeWhsBookingFileAsync(string fileName, byte[] bytes, CancellationToken cancellationToken);
        Task<WhsOrderSaveOutput> SaveItemWithFiles(string data, List<WhsOrderUploadFileInput> files);
        Task<EbookingWhsOrderItemExcelParseOutput> ParseEbookingWhsOrderItemsExcelAsync(EbookingWhsOrderItemExcelParseInput input, string fileName, byte[] fileBytes, CancellationToken cancellationToken = default);
        Task<byte[]> DownloadOrderLineTemplateAsync();
        Task RequestUnlockAsync(string orderPk);
        Task<WhsBookingFileRecognizeOutput> RecognizeWhsDIFileAsync(string fileName, byte[] fileBytes, CancellationToken cancellationToken = default);
    }
}
