
using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
  public class WhsBookingFileRecognizeOutput
  {

    public List<WhsOrderDetailOutput> orders { get; set; } = new List<WhsOrderDetailOutput>();
  }

  public class WhsBookingFileRecognizeParsedOrder : EbookingWhsOrderDtoOutput
  {
    public List<EbookingWhsOrderItemDtoOutput> item_list { get; set; } = new List<EbookingWhsOrderItemDtoOutput>();
    public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
    public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
    public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
    public WhsMarketDtoOutput market { get; set; } = new WhsMarketDtoOutput();

    public string wso_plant_id { get; set; }
  }
}