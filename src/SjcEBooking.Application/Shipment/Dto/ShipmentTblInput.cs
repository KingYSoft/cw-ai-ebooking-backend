using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Shipment.Dto
{
    public class ShipmentTblInput : PagedAndSortedResultRequestDto
    {
        public List<ShipmentTblInputDto> filters { get; set; } = new List<ShipmentTblInputDto>();
    }

    public class ShipmentTblInputDto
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
