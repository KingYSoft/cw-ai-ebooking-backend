using Abp.AutoMapper;
using Sjc.Application.WhsMarket.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;

namespace Sjc.Application.WhsOrder.Dto
{
    [AutoMapFrom(typeof(WHS_ORDER))]
    public class WhsOrderPageOutput : WhsOrderDtoOutput
    {
        public int so_release { get; set; }
        public string warehouse_code { get; set; }

    }

    public class WhsOrderByQueryOutput : WhsOrderDtoOutput
    {
        public int so_release { get; set; }
        public string warehouse_code { get; set; }
        public List<WhsOrderItemDtoOutput> pac_list { get; set; }
        public WhsOrderAddressOutput shipperModel { get; set; }
        public WhsOrderAddressOutput consigneeModel { get; set; }
        public WhsOrderAddressOutput othersModel { get; set; }
        public WhsOrderRelationOutput whsOrderRelationOutput { get; set; }
        public WhsMarkeDtoInput market { get; set; } = new WhsMarkeDtoInput();
        public List<WhsOrderContainerDtoOutput> so_container { get; set; } = new List<WhsOrderContainerDtoOutput>();
    }


    public class WhsOrderRelationInput
    {
        public string whs_order_pk { get; set; }
        public string so_number { get; set; }
    }
    public class WhsOrderRelationOutput
    {
        public string so_number { get; set; }
        public string inbound_order_nos { get; set; }
        public string outbound_order_nos { get; set; }
        public string load_plan_nos { get; set; }
        public string truck_numbers { get; set; }
        public string container_numbers { get; set; }

        // 新增：明细列表
        public List<WhsOrderRelationOrderOutput> inbound_orders { get; set; } = new();
        public List<WhsOrderRelationOrderOutput> outbound_orders { get; set; } = new();
        public List<WhsOrderRelationOrderOutput> load_plans { get; set; } = new();
    }
    public class WhsOrderRelationOrderOutput
    {
        public long id { get; set; }
        public string pk { get; set; }

        /// <summary>
        /// 系统单号，例如 sys_receipt_number
        /// </summary>
        public string sys_number { get; set; }

        /// <summary>
        /// 业务单号，例如 goods_receipt_number
        /// </summary>
        public string order_no { get; set; }

        public string status { get; set; }
        public DateTime? date { get; set; }

        public string truck_number { get; set; }
        public string container_number { get; set; }
    }
    public class CancelWhsOrderInput
    {
        public string pk { get; set; }
    }

    public class BatchCancelWhsOrderInput
    {
        /// <summary>
        /// SO / Warehouse Order pk 列表
        /// </summary>
        public List<string> pks { get; set; } = new List<string>();
    }

    public class BatchCancelWhsOrderOutput
    {
        public int totalCount { get; set; }

        public int successCount { get; set; }

        public int failedCount { get; set; }

        public List<BatchCancelWhsOrderResultDto> results { get; set; } = new List<BatchCancelWhsOrderResultDto>();
    }

    public class BatchCancelWhsOrderResultDto
    {
        public string pk { get; set; }

        public bool success { get; set; }

        public string reason { get; set; }
    }


    /// <summary>
    /// Booking 文件识别结果
    /// 对应第三方接口 /upload_booking 的返回结构
    /// </summary>
    public class WhsBookingFileRecognizeOutput
    {
        public List<EbookingWhsOrderDetailOutput> orders { get; set; } = new List<EbookingWhsOrderDetailOutput>();
        /// <summary>
        /// WHS_E_DOCS.pk
        /// 后续保存 WHS Order 时，建议使用该字段绑定 Order。
        /// </summary>
        public string document_pk { get; set; }

        /// <summary>
        /// 文件存储路径。
        /// 对应 WHS_E_DOCS.file_path。
        /// </summary>
        public string file_path { get; set; }

        /// <summary>
        /// 实际保存的文件名。
        /// </summary>
        public string file_name { get; set; }
    }

}
