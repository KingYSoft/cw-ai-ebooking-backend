using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingConvertToShipmentOutput : EntityDto<long>
    {
        public string pk { get; set; }
        public string shp_consign_no { get; set; }
    }
}