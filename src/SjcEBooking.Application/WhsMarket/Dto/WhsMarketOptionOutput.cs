using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsMarket.Dto
{
  public class WhsMarketOptionOutput : EntityDto<long>
  {
    public string pk { get; set; }

    public string market { get; set; }
    public string plant_id { get; set; }
    public string shipping_mode { get; set; }
    public string port_code { get; set; }
    public string port_of_discharge { get; set; }
    public string destination { get; set; }
  }
}
