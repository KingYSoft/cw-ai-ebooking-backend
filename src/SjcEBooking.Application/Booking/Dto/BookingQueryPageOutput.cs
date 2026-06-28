using Abp.Application.Services.Dto;
using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingQueryPageOutput : PagedResultDto<EbookingBkgBookingDtoOutput>
    {
        public BookingQueryPageOutput()
        {
        }

        public BookingQueryPageOutput(int totalCount, IReadOnlyList<EbookingBkgBookingDtoOutput> items)
            : base(totalCount, items)
        {
        }
    }
}
