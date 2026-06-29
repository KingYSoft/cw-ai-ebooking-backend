using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderSaveInput : EbookingWhsOrderCreateUpdateDtoInput
    {
        public List<EbookingWhsOrderItemCreateUpdateDtoInput> item_list { get; set; } = new List<EbookingWhsOrderItemCreateUpdateDtoInput>();
        public AddJobAddressCreateUpdateDtoInput shipper { get; set; } = new AddJobAddressCreateUpdateDtoInput();
        public AddJobAddressCreateUpdateDtoInput consignee { get; set; } = new AddJobAddressCreateUpdateDtoInput();
        public AddJobAddressCreateUpdateDtoInput notify_party { get; set; } = new AddJobAddressCreateUpdateDtoInput();
    }
}
