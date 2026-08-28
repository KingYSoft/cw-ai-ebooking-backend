using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingQueryPageInput : PagedAndSortedResultRequestDto
    {
        public List<BookingQueryPageInputDto> filters { get; set; } = new List<BookingQueryPageInputDto>();
    }

    public class BookingQueryPageInputDto
    {
        public string key { get; set; }

        public string op { get; set; }

        public string val { get; set; }

        public string start { get; set; }

        public string end { get; set; }
    }
}
