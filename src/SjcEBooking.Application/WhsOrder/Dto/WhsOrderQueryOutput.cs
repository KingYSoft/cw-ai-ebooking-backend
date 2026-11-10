using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderQueryPageOutput : PagedResultDto<EbookingWhsOrderQueryPageDto>
    {
    }

    [AutoMapFrom(typeof(EBOOKING_WHS_ORDER))]
    public class EbookingWhsOrderQueryPageDto : EbookingWhsOrderDtoOutput
    {
        public int so_release { get; set; }
        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public string shipper_name { get { return shipper?.add_address_name; } }
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public string consignee_name { get { return consignee?.add_address_name; } }

        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public string notify_party_name { get { return notify_party?.add_address_name; } }

        /// <summary>
        /// Warehouse Code
        /// </summary>
        public string wso_warehouse_code { get; set; }
        /// <summary>
        /// Carrier SO 信息
        /// </summary>
        public EbookingCarrierSoPageDto carrier_so { get; set; }
    }

    [AutoMapFrom(typeof(EBOOKING_WHS_ORDER_ITEM))]
    public class EbookingWhsOrderItemOutput : EbookingWhsOrderItemDtoOutput
    {
        public decimal? plan_quantity { get; set; }
        public decimal? inbound_qty { get; set; }
        public decimal? available_qty { get; set; }
        public string woi_item_code { get; set; }
        public decimal? plan_package { get; set; }
        public decimal? inbound_package { get; set; }
        public decimal? available_package { get; set; }
        /// <summary>
        /// 附件名称，多个使用逗号显示
        /// </summary>
        public string whs_doc_file_names { get; set; }

        /// <summary>
        /// 附件详细信息
        /// </summary>
        public List<WhsOrderItemFileOutput> file_list { get; set; } = new List<WhsOrderItemFileOutput>();

    }

    /// <summary>
    /// Carrier SO 分页展示信息
    /// </summary>
    public class EbookingCarrierSoPageDto
    {
        public string carrier_so_number { get; set; }

        public string booking_number { get; set; }

        public string carrier { get; set; }

        public string shipping_mode { get; set; }

        public string container_number { get; set; }

        public string container_type { get; set; }

        public string seal_number { get; set; }

        public string vessel { get; set; }

        public string voyage { get; set; }

        /// <summary>
        /// Origin
        /// </summary>
        public string origin { get; set; }

        /// <summary>
        /// Destination
        /// </summary>
        public string destination { get; set; }

        public string port_of_load { get; set; }

        public string port_of_load_name { get; set; }

        public string port_of_discharge { get; set; }

        public string port_of_discharge_name { get; set; }

        public string final_destination { get; set; }

        public string final_destination_name { get; set; }

        public string etd { get; set; }

        public string eta { get; set; }

        public string cy_cut_off { get; set; }

        public string si_cut_off { get; set; }

        public string vgm_cut_off { get; set; }

        public string doc_cut_off { get; set; }

        public string final_destination_eta { get; set; }

        public string b_l_number { get; set; }

        public string transport { get; set; }

        public string bol { get; set; }

        public string status { get; set; }

        public string factory_name { get; set; }

        public string forwarder { get; set; }

        public string whs_market { get; set; }
    }
}
