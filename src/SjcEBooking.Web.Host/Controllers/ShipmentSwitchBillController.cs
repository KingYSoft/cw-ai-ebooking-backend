using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Shipment;
using SjcEBooking.Application.Shipment.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    /// <summary>
    /// Shipment Switch Bill 接口。
    /// </summary>
    [Route("shipment")]
    public class ShipmentSwitchBillController : SjcEBookingControllerBase
    {
        private readonly IShipmentSwitchBillApplication _shipmentSwitchBillApplication;

        /// <summary>
        /// 初始化 <see cref="ShipmentSwitchBillController"/> 的新实例。
        /// </summary>
        /// <param name="shipmentSwitchBillApplication">Shipment Switch Bill 应用服务。</param>
        public ShipmentSwitchBillController(IShipmentSwitchBillApplication shipmentSwitchBillApplication)
        {
            _shipmentSwitchBillApplication = shipmentSwitchBillApplication;
        }

        /// <summary>
        /// 创建 Switch Bill。新增 SBL 单证数据，不复制 Shipper 与 Consignee。
        /// </summary>
        /// <param name="input">Shipment 主键。</param>
        /// <returns>Switch Bill 单证数据主键。</returns>
        [Route("switch-bill")]
        [HttpPost]
        public async Task<JsonResponse<ShipmentSwitchBillOutput>> SwitchBill([Required][FromBody] ShipmentSwitchBillInput input)
        {
            return new JsonResponse<ShipmentSwitchBillOutput>
            {
                Data = await _shipmentSwitchBillApplication.SwitchBill(input),
            };
        }
    }
}
