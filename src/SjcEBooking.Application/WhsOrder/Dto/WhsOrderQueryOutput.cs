using Abp.Application.Services.Dto;
using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderQueryPageOutput : PagedResultDto<EbookingWhsOrderDtoOutput>
    {
        public WhsOrderQueryPageOutput()
        {
        }

        public WhsOrderQueryPageOutput(int totalCount, IReadOnlyList<EbookingWhsOrderDtoOutput> items)
            : base(totalCount, items)
        {
        }
    }

    public class WhsOrderQueryPageDto : EbookingWhsOrderDtoOutput
    {
        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public string shipper_name { get { return shipper?.add_address_name; } }
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public string consignee_name { get { return consignee?.add_address_name; } }

        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public string notify_party_name { get { return notify_party?.add_address_name; } }
    }
}
