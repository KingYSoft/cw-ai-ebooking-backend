using SjcEBooking.Application.WhsOrder.Dto;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
  public interface IWhsOrderApplication : ISjcEBookingApplicationBase
  {
    Task<WhsOrderQueryPageOutput> QueryPage(WhsOrderQueryPageInput input);

    Task<WhsOrderDetailOutput> Detail(string pk);

    Task<WhsOrderSaveOutput> Save(WhsOrderSaveInput input);

    Task<WhsOrderSaveOutput> Submit(WhsOrderSubmitInput input);
    Task<WhsOrderImportJsonOutput> ImportWhsBookingJsonAsync(WhsOrderImportJsonInput input);
    Task<WhsBookingFileRecognizeOutput> RecognizeWhsBookingFileAsync(string fileName, byte[] bytes, CancellationToken cancellationToken);
  }
}
