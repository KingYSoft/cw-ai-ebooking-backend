using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingTblInput : PagedAndSortedResultRequestDto
    {
        public List<BookingTblInputDto> filters { get; set; } = new List<BookingTblInputDto>();
    }
    public class BookingTblInputDto
    {
        public string key { get; set; }
        /// <summary>
        /// between,=,>=,<=,Contaner,Not Contaner
        /// </summary>
        public string op { get; set; }
        public string val { get; set; }
        public string start { get; set; }
        public string end { get; set; }
    }
}