using Abp.Application.Services.Dto;
using Abp.Domain.Entities;

namespace SjcEBooking.Application.Shipment.Dto
{
    public class ShipmentSaveOutput : EntityDto<long>
    {
        public string pk { get; set; }
        public string shp_consign_no { get; set; }
    }
}
