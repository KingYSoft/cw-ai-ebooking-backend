using Abp.AutoMapper;
using Microsoft.AspNetCore.Http;
using Sjc.Application.WhsMarket.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sjc.Application.WhsOrder.Dto
{
    public class WhsOrderSaveInput : WhsOrderCreateUpdateDtoInput
    {
        /// <summary>
        /// Booking 识别时保存的 WHS_E_DOCS.pk。
        /// 保存 WHS Order 后用于绑定文件。
        /// </summary>
        public string document_pk { get; set; }

        public string wso_plant_id { get; set; }
        public decimal? wso_total_gross_weight { get; set; }
        public decimal? wso_total_net_weight { get; set; }
        public decimal? wso_total_volume { get; set; }
        public string wso_delivery_date { get; set; }
        public string wso_warehouse_code { get; set; }
        //发件人
        public WhsOrderAddressInput shipper { get; set; } = new WhsOrderAddressInput();
        //收货人
        public WhsOrderAddressInput consignee { get; set; } = new WhsOrderAddressInput();
        ///// <summary>
        ///// notify party
        ///// </summary>
        //[JsonPropertyName("notify")]
        public WhsOrderAddressInput notify_party { get; set; } = new WhsOrderAddressInput();
        public WhsOrderAddressInput factory { get; set; } = new WhsOrderAddressInput();
        public WhsMarkeDtoInput market { get; set; } = new WhsMarkeDtoInput();
        public List<WhsOrderItemCreateUpdateInput> item_list { get; set; } = new List<WhsOrderItemCreateUpdateInput>();
        public List<WhsOrderContainerDtoOutput> so_container { get; set; } = new List<WhsOrderContainerDtoOutput>();
    }

    public class WhsBookingRecognizeAddressDto
    {
        public string add_address_code { get; set; }

        public string add_name { get; set; }

        public string add_address_desc { get; set; }

        public string add_contact { get; set; }

        public string add_tel { get; set; }

        public string add_email { get; set; }

        public string add_tax_no { get; set; }
    }

    [AutoMapFrom(typeof(WHS_ORDER_ITEM))]
    public class WhsOrderItemCreateUpdateInput : EbookingWhsOrderItemCreateUpdateDtoInput
    {
        public string woi_item_code { get; set; }

        /// <summary>
        /// 前端明细行临时唯一标识。
        /// 只用于本次保存时关联上传文件，不保存数据库。
        /// </summary>
        public string upload_key { get; set; }
    }

    [AutoMapFrom(typeof(ADD_JOB_ADDRESS))]
    public class AddJobAddressCreateUpdateInput : AddJobAddressCreateUpdateDtoInput
    {
        /// <summary>
        /// 公司名称。
        /// 第三方 JSON 字段：add_name。
        /// 保存时对应 ADD_JOB_ADDRESS.add_address_name。
        /// </summary>
        public string add_name { get; set; }

        /// <summary>
        /// 完整地址描述。
        /// 第三方 JSON 字段：add_address_desc。
        /// 保存时对应 ADD_JOB_ADDRESS.add_address。
        /// </summary>
        public string add_address_desc { get; set; }

        /// <summary>
        /// 电话号码。
        /// 第三方 JSON 字段：add_tel。
        /// 保存时对应 ADD_JOB_ADDRESS.add_phone。
        /// </summary>
        public string add_tel { get; set; }

        /// <summary>
        /// Attention / 经办人。
        /// 第三方 JSON 字段：add_attn。
        /// </summary>
        public string add_attn { get; set; }

        /// <summary>
        /// EIN 税务登记号。
        /// 第三方 JSON 字段：add_ein_number。
        /// </summary>
        public string add_ein_number { get; set; }

        /// <summary>
        /// VAT 税号。
        /// 第三方 JSON 字段：add_vat_number。
        /// </summary>
        public string add_vat_number { get; set; }

        /// <summary>
        /// 统一社会信用代码。
        /// 第三方 JSON 字段：add_usci。
        /// </summary>
        public string add_usci { get; set; }
        public string add_tax_no { get; set; }

    }


    public class WhsOrderEDocInput
    {
        /// <summary>
        /// WHS_E_DOCS.pk
        /// 已经保存过的文件详情返回时有值
        /// 新上传文件为空
        /// </summary>
        public string pk { get; set; }
        /// <summary>
        /// 原始文件名
        /// </summary>
        public string file_name { get; set; }

        /// <summary>
        /// 文件业务类型
        /// Battery 文件固定 BATTERY_DOC
        /// </summary>
        public string file_type { get; set; }

        /// <summary>
        /// 上传接口返回的文件路径
        /// </summary>
        public string file_url { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remarks { get; set; }
    }

    #region save with file
    /// <summary>
    /// WHS Order 保存 + 附件
    /// Content-Type: multipart/form-data
    /// </summary>
    public class WhsOrderSaveWithFilesInput
    {
        /// <summary>
        /// WhsOrderSaveInput 完整 JSON
        /// </summary>
        [Required]
        public string data { get; set; }

        /// <summary>
        /// Battery附件
        /// 支持多个
        /// </summary>
        public List<IFormFile> files { get; set; } = new List<IFormFile>();
    }

    public class WhsOrderUploadFileInput
    {
        /// <summary>
        /// 原始文件名
        /// </summary>
        public string file_name { get; set; }

        /// <summary>
        /// 文件内容
        /// </summary>
        public byte[] file_bytes { get; set; }

        /// <summary>
        /// ContentType
        /// </summary>
        public string content_type { get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        public long file_size { get; set; }

        /// <summary>
        /// 对应 WhsOrderItemCreateUpdateInput.file_key。
        /// 空值代表原来的 Order 主表 Battery 文件；
        /// 有值代表 Item 明细附件。
        /// </summary>
        public string item_file_key { get; set; }
    }

    public class WhsOrderUploadFilesInput
    {
        /// <summary>
        /// 对应明细的 upload_key
        /// </summary>
        public string item_upload_key { get; set; }

        public string file_name { get; set; }

        public string content_type { get; set; }

        public byte[] file_bytes { get; set; }
    }

    public class WhsOrderItemFileOutput
    {
        public string pk { get; set; }

        public string file_name { get; set; }

        public string file_type { get; set; }

        public DateTime? received_time { get; set; }
    }


    #endregion

    #region whs order address

    /// <summary>
    /// WHS Order 地址入参。
    ///
    /// 为兼容原前端，继续继承 AddJobAddressCreateUpdateInput，
    /// 前端原来的 add_xxx 字段无需整体修改。
    /// </summary>
    public class WhsOrderAddressInput : AddJobAddressCreateUpdateInput
    {
        /// <summary>
        /// 地址顺序。
        /// 当前 SHIPPER / CONSIGNEE / NOTIFY_PARTY 默认均为 1。
        /// </summary>
        public int sequence { get; set; } = 1;

        /// <summary>
        /// 系统地址主数据 PK。
        /// 如果地址来自已有系统地址，则保存该 PK。
        /// </summary>
        public string source_address_pk { get; set; }

        /// <summary>
        /// MASTER / OCR / MANUAL
        /// </summary>
        public string source_type { get; set; }


        #region 兼容旧前端字段

        /// <summary>
        /// 旧前端目前使用了 add_uscl，
        /// 实际正确字段应为 add_usci。
        /// 后端暂时兼容。
        /// </summary>
        public string add_uscl { get; set; }

        /// <summary>
        /// 旧前端目前使用 add_taxId，
        /// 实际统一字段为 add_tax_no。
        /// </summary>
        public string add_taxId { get; set; }

        #endregion
    }

    /// <summary>
    /// WHS Order 地址详情出参。
    ///
    /// 保留原 ADD_JOB_ADDRESS 的 add_* 字段，
    /// 确保前端原来的地址回显逻辑可以继续使用；
    /// 同时增加 Booking OCR 地址扩展字段。
    /// </summary>
    public class WhsOrderAddressOutput : AddJobAddressDtoOutput
    {
        /// <summary>
        /// OCR / Booking 公司名称
        /// </summary>
        public string add_name { get; set; }

        /// <summary>
        /// OCR 原始完整地址
        /// </summary>
        public string add_address_desc { get; set; }

        /// <summary>
        /// OCR 电话
        /// </summary>
        public string add_tel { get; set; }

        public string add_attn { get; set; }

        public string add_ein_number { get; set; }

        public string add_vat_number { get; set; }

        public string add_usci { get; set; }

        public string add_tax_no { get; set; }

        /// <summary>
        /// 原系统地址主数据 PK
        /// </summary>
        public string source_address_pk { get; set; }

        /// <summary>
        /// MASTER / OCR / MANUAL
        /// </summary>
        public string source_type { get; set; }

        public int sequence { get; set; } = 1;
    }
    #endregion
}
