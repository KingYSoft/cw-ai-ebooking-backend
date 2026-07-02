using SjcEBooking.Application.WhsOrder.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
    public interface IWhsOrderApplication : ISjcEBookingApplicationBase
    {
        Task<WhsOrderQueryPageOutput> QueryPage(WhsOrderQueryPageInput input);

        Task<WhsOrderDetailOutput> Detail(string pk);

        Task<WhsOrderSaveOutput> Save(WhsOrderSaveInput input);

        Task<WhsOrderSaveOutput> Submit(WhsOrderSubmitInput input);
    }
}
