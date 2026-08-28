using SjcEBooking.Application.Shipment.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Shipment
{
    /// <summary>
    /// Shipment Switch Bill 应用服务。
    /// </summary>
    public interface IShipmentSwitchBillApplication : ISjcEBookingApplicationBase
    {
        /// <summary>
        /// 基于原分单创建一条 SBL 单证数据，不复制 Shipper 与 Consignee 信息。
        /// </summary>
        /// <param name="input">Shipment 主键。</param>
        /// <returns>Switch Bill 单证数据主键。</returns>
        Task<ShipmentSwitchBillOutput> SwitchBill(ShipmentSwitchBillInput input);
    }
}
