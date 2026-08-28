// using SjcEBooking.Application.Booking.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using System;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Shipment
// {
//     public interface IShipmentApplication : ISjcEBookingApplicationBase
//     {
//         Task<ShipmentTblOutput> Tbl(ShipmentTblInput input);
//         Task<ShipmentQueryOrgAddressOutput> QueryOrgAddress(ShipmentQueryOrgAddressInput input);
//         Task<ShipmentSaveOutput> Save(ShipmentSaveInput input);
//         Task<ShipmentQueryPortCodeOutput> QueryPortCode(ShipmentQueryPortCodeInput input);
//         Task<ShipmentPoDetailsUploadPoXlsxOutput> UploadPoXlsx(string fileName, byte[] input);
//         Task<byte[]> Export(ShipmentTblInput input);
//         Task<ShipmentQueryConsolRoutingOutput> QueryConsolRouting(ShipmentQueryConsolRoutingInput input);
//         Task ChangeJobStataus(ShipmentChangeJobStatausInput input);
//         Task SendHouseBillEmail(ShipmentSendHouseBillEmailInput input);

//     }
// }
