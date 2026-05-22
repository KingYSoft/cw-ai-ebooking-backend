using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Shipment.Dto
{
    public class ShipmentQueryOrgAddressInput
    {
        public string query { get; set; }
        /// <summary>
        /// SHIPPER,CONSIGNEE
        /// </summary>
        public string address_type { get; set; }
    }
}
