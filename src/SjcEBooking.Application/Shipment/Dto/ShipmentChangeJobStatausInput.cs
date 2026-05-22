using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Shipment.Dto
{
    public class ShipmentChangeJobStatausInput
    {
        public string shipment_pk { get; set; }
        public string job_status { get; set; }
    }
}
