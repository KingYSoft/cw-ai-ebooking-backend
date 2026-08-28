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

        /// <summary>
        /// 删除单条 Switch Bill 单证数据。原单单证数据不允许删除。
        /// </summary>
        /// <param name="input">单证数据主键。</param>
        /// <returns>删除结果。</returns>
        [Route("delete-doc-data")]
        [HttpPost]
        public async Task<JsonResponse<ShipmentDeleteDocDataOutput>> DeleteDocData([Required][FromBody] ShipmentDeleteDocDataInput input)
        {
            return new JsonResponse<ShipmentDeleteDocDataOutput>
            {
                Data = await _shipmentSwitchBillApplication.DeleteDocData(input),
            };
        }

        /// <summary>
        /// 单独保存 Shipment 单证数据。
        /// </summary>
        /// <param name="input">单证数据。</param>
        /// <returns>保存结果。</returns>
        [Route("save-doc-data")]
        [HttpPost]
        public async Task<JsonResponse<ShipmentSaveDocDataOutput>> SaveDocData([Required][FromBody] ShipmentSaveDocDataInput input)
        {
            return new JsonResponse<ShipmentSaveDocDataOutput>
            {
                Data = await _shipmentSwitchBillApplication.SaveDocData(input),
            };
        }
    }
}
