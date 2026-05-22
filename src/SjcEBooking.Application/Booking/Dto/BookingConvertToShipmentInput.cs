using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingConvertToShipmentInput : EntityDto<long>
    {
        public string pk { get; set; }
        /// <summary>
        /// Y = YES
        /// </summary>
        public string is_create_consol { get; set; }
    }
}