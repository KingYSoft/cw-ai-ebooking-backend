using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JOB_DOC_DATA : JOB_DOC_DATA_BASE
    {
    }
    public abstract class JOB_DOC_DATA_BASE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// related table ,eg. shipment => SHP
        /// </summary>

        [MaxLength(200)]
        public string parent_table { get; set; }
        /// <summary>
        /// related table pk ,eg. shipment.pk
        /// </summary>
        [MaxLength(200)]
        public string related_key { get; set; }

        [MaxLength(200)]
        public string housebill_number { get; set; }
        [MaxLength(200)]
        public string masterbill_number { get; set; }
        /// <summary>
        /// 空 = HBL, HBL / SBL
        /// </summary>
        [MaxLength(200)]
        public string bill_type { get; set; }
        [MaxLength(200)]
        public string doc_data_code { get; set; }
        [MaxLength(200)]
        public string shipper_code { get; set; }
        [MaxLength(500)]
        public string shipper_name { get; set; }
        [MaxLength(1000)]
        public string shipper_name_desc { get; set; }
        [MaxLength(1000)]
        public string shipper_address1 { get; set; }
        [MaxLength(1000)]
        public string shipper_address2 { get; set; }
        [MaxLength(1000)]
        public string shipper_address3 { get; set; }
        [MaxLength(1000)]
        public string shipper_address_desc { get; set; }
        [MaxLength(200)]
        public string shipper_city { get; set; }
        [MaxLength(200)]
        public string shipper_state { get; set; }
        [MaxLength(200)]
        public string shipper_postal { get; set; }
        [MaxLength(200)]
        public string shipper_country { get; set; }
        [MaxLength(200)]
        public string shipper_contact { get; set; }
        [MaxLength(200)]
        public string shipper_email { get; set; }
        [MaxLength(200)]
        public string shipper_phone { get; set; }
        [MaxLength(200)]
        public string shipper_fax { get; set; }
        [MaxLength(1000)]
        public string shipper_contact_desc { get; set; }

        [MaxLength(200)]
        public string consignee_code { get; set; }
        [MaxLength(500)]
        public string consignee_name { get; set; }
        [MaxLength(1000)]
        public string consignee_name_desc { get; set; }
        [MaxLength(1000)]
        public string consignee_address_desc { get; set; }
        [MaxLength(1000)]
        public string consignee_address1 { get; set; }
        [MaxLength(1000)]
        public string consignee_address2 { get; set; }
        [MaxLength(1000)]
        public string consignee_address3 { get; set; }
        [MaxLength(200)]
        public string consignee_city { get; set; }
        [MaxLength(200)]
        public string consignee_state { get; set; }
        [MaxLength(200)]
        public string consignee_postal { get; set; }
        [MaxLength(200)]
        public string consignee_country { get; set; }
        [MaxLength(200)]
        public string consignee_contact { get; set; }
        [MaxLength(200)]
        public string consignee_email { get; set; }
        [MaxLength(200)]
        public string consignee_phone { get; set; }
        [MaxLength(200)]
        public string consignee_fax { get; set; }
        [MaxLength(1000)]
        public string consignee_contact_desc { get; set; }

        [MaxLength(1000)]
        public string np1_address_desc { get; set; }
        [MaxLength(200)]
        public string np1_code { get; set; }
        [MaxLength(500)]
        public string np1_name { get; set; }
        [MaxLength(1000)]
        public string np1_address1 { get; set; }
        [MaxLength(1000)]
        public string np1_address2 { get; set; }
        [MaxLength(1000)]
        public string np1_address3 { get; set; }
        [MaxLength(200)]
        public string np1_city { get; set; }
        [MaxLength(200)]
        public string np1_state { get; set; }
        [MaxLength(200)]
        public string np1_postal { get; set; }
        [MaxLength(200)]
        public string np1_country { get; set; }
        [MaxLength(200)]
        public string np1_contact { get; set; }
        [MaxLength(200)]
        public string np1_email { get; set; }
        [MaxLength(200)]
        public string np1_phone { get; set; }
        [MaxLength(200)]
        public string np1_fax { get; set; }

        [MaxLength(1000)]
        public string np2_address_desc { get; set; }
        [MaxLength(200)]
        public string np2_code { get; set; }
        [MaxLength(500)]
        public string np2_name { get; set; }
        [MaxLength(1000)]
        public string np2_address1 { get; set; }
        [MaxLength(1000)]
        public string np2_address2 { get; set; }
        [MaxLength(1000)]
        public string np2_address3 { get; set; }
        [MaxLength(200)]
        public string np2_city { get; set; }
        [MaxLength(200)]
        public string np2_state { get; set; }
        [MaxLength(200)]
        public string np2_postal { get; set; }
        [MaxLength(200)]
        public string np2_country { get; set; }
        [MaxLength(200)]
        public string np2_contact { get; set; }
        [MaxLength(200)]
        public string np2_email { get; set; }
        [MaxLength(200)]
        public string np2_phone { get; set; }
        [MaxLength(200)]
        public string np2_fax { get; set; }

        [MaxLength(1000)]
        public string delivery_agent_name_desc { get; set; }

        [MaxLength(1000)]
        public string delivery_agent_address_desc { get; set; }
        [MaxLength(200)]
        public string delivery_agent_code { get; set; }
        [MaxLength(500)]
        public string delivery_agent_name { get; set; }
        [MaxLength(1000)]
        public string delivery_agent_address1 { get; set; }
        [MaxLength(1000)]
        public string delivery_agent_address2 { get; set; }
        [MaxLength(1000)]
        public string delivery_agent_address3 { get; set; }
        [MaxLength(200)]
        public string delivery_agent_city { get; set; }
        [MaxLength(200)]
        public string delivery_agent_state { get; set; }
        [MaxLength(200)]
        public string delivery_agent_postal { get; set; }
        [MaxLength(200)]
        public string delivery_agent_country { get; set; }
        [MaxLength(200)]
        public string delivery_agent_contact { get; set; }
        [MaxLength(200)]
        public string delivery_agent_email { get; set; }
        [MaxLength(200)]
        public string delivery_agent_phone { get; set; }
        [MaxLength(200)]
        public string delivery_agent_fax { get; set; }


        [MaxLength(200)]
        public string origin_code { get; set; }
        [MaxLength(200)]
        public string origin_name { get; set; }
        [MaxLength(200)]
        public string destination_code { get; set; }
        [MaxLength(200)]
        public string destination_name { get; set; }
        [MaxLength(200)]
        public string place_of_receipt { get; set; }
        [MaxLength(200)]
        public string place_of_receipt_name { get; set; }
        [MaxLength(200)]
        public string port_of_loading { get; set; }
        [MaxLength(200)]
        public string port_of_loading_name { get; set; }
        [MaxLength(200)]
        public string port_of_discharge { get; set; }
        [MaxLength(200)]
        public string port_of_discharge_name { get; set; }
        [MaxLength(200)]
        public string place_of_delivery { get; set; }
        [MaxLength(200)]
        public string place_of_delivery_name { get; set; }
        [MaxLength(200)]
        public string vessel_name { get; set; }
        [MaxLength(200)]
        public string voyage_number { get; set; }
        [MaxLength(200)]
        public string flight_number { get; set; }
        [MaxLength(200)]
        public string freight_terms { get; set; }
        [MaxLength(200)]
        public string inco_terms { get; set; }
        [MaxLength(200)]
        public string iata_code { get; set; }
        [MaxLength(200)]
        public string account_no { get; set; }
        [MaxLength(200)]
        public string ref_no { get; set; }
        [MaxLength(200)]
        public string sci { get; set; }
        [MaxLength(200)]
        public string dv_carriage { get; set; }
        [MaxLength(200)]
        public string dv_customs { get; set; }
        [MaxLength(200)]
        public string number_of_copy { get; set; }
        public int? number_of_original { get; set; }
        /// <summary>
        /// Y = rated
        /// </summary>
        [MaxLength(200)]
        public string is_rated { get; set; }
        /// <summary>
        /// Y = agreed
        /// </summary>
        [MaxLength(200)]
        public string is_agreed { get; set; }
        [MaxLength(200)]
        public string place_of_issue { get; set; }
        [MaxLength(200)]
        public string place_of_issue_name { get; set; }
        [MaxLength(200)]
        public string issue_date { get; set; }
        [MaxLength(200)]
        public string pay_at { get; set; }
        [MaxLength(200)]
        public string pay_at_desc { get; set; }

        [Column(TypeName = "ntext")]
        public string goods_description { get; set; }

        [Column(TypeName = "ntext")]
        public string marks_nos { get; set; }

        [MaxLength(500)]
        public string no_of_package_desc { get; set; }
        [MaxLength(500)]
        public string gross_weight_desc { get; set; }
        [MaxLength(500)]
        public string cbm_desc { get; set; }

        [MaxLength(200)]
        public string cargo_value_currency { get; set; }
        [MaxLength(200)]
        public string cargo_value { get; set; }
        [MaxLength(200)]
        public string additional_value { get; set; }
        [MaxLength(200)]
        public string additional_value_currency { get; set; }
        [Column(TypeName = "ntext")]
        public string remarks { get; set; }
        [MaxLength(200)]
        public string service_level { get; set; }
        [MaxLength(200)]
        public string delivery_mode { get; set; }
        [MaxLength(200)]
        public string eta { get; set; }
        [MaxLength(200)]
        public string etd { get; set; }
        [MaxLength(200)]
        public string on_board_date { get; set; }
        /// <summary>
        /// Y = wooden
        /// </summary>
        [MaxLength(200)]
        public string wooden { get; set; }
        [MaxLength(200)]
        public string wooden_desc { get; set; }

        [MaxLength(200)]
        public string say_total { get; set; }

        /// <summary>
        /// AS CARRIER
        /// AS AGENT
        /// AS AGENT FOR CARRIER
        /// AS AGENT FOR
        /// </summary>
        [MaxLength(200)]
        public string as_agent_option { get; set; }

        [MaxLength(200)]
        public string as_agent_detail { get; set; }
        /// <summary>
        /// Y = *Shipper load and count
        /// </summary>
        [MaxLength(200)]
        public string shipper_load_and_count { get; set; }
        /// <summary>
        /// SHIPPED_ON_BOARD / CARGO_RECEIVED
        /// </summary>
        [MaxLength(200)]
        public string fcr_date_type { get; set; }
        /// <summary>
        /// fcr_date_type 对应的日期
        /// </summary>
        [MaxLength(200)]
        public string fcr_date { get; set; }

        [Column(TypeName = "ntext")]
        public string charge_line_desc { get; set; }
        [MaxLength(200)]
        public string default_template_code { get; set; }


        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        /// <summary>
        /// 临时字段
        /// </summary>
        [MaxLength(200)]
        public string feeder { get; set; }
        /// <summary>
        /// 临时字段
        /// </summary>
        [MaxLength(200)]
        public string voy { get; set; }


        /// <summary>
        /// gross weight
        /// </summary>
        [Precision(18, 5)]
        public decimal? doc_actual_weight { get; set; }
        /// <summary>
        /// gross weight unit
        /// </summary>
        [MaxLength(200)]
        public string doc_unit_of_weight { get; set; }

        /// <summary>
        /// CBM
        /// </summary>
        [Precision(18, 5)]
        public decimal? doc_actual_volume { get; set; }
        /// <summary>
        /// CBM unit
        /// </summary>
        [MaxLength(200)]
        public string doc_unit_of_volume { get; set; }
        /// <summary>
        /// volume weight
        /// </summary>
        [Precision(18, 5)]
        public decimal? doc_volume_weight { get; set; }
        /// <summary>
        /// volume weight unit
        /// </summary>
        [MaxLength(200)]
        public string doc_volume_weight_unit { get; set; }
        /// <summary>
        /// chargeable weight
        /// </summary>
        [Precision(18, 5)]
        public decimal? doc_actual_chargeable { get; set; }
        /// <summary>
        /// chargeable weight unit
        /// </summary>
        [MaxLength(200)]
        public string doc_actual_chargeable_unit { get; set; }


        /// <summary>
        /// package count
        /// </summary>
        public int? doc_total_package_count { get; set; }
        /// <summary>   
        /// package type
        /// </summary>
        [MaxLength(200)]
        public string doc_pack_type { get; set; }
        /// <summary> 
        /// package type desc
        /// </summary>
        [MaxLength(200)]
        public string doc_pack_type_desc { get; set; }
        [MaxLength(200)]
        public string doc_cargo_ready { get; set; }
        [MaxLength(200)]
        public string doc_release_type { get; set; }
        [MaxLength(200)]
        public string doc_service_level { get; set; }
        /// <summary>
        /// CY/CY
        /// </summary>
        [MaxLength(200)]
        public string doc_delivery_mode { get; set; }
        [MaxLength(1000)]
        public string doc_commodity { get; set; }

        [MaxLength(200)]
        public string doc_inco { get; set; }
        [MaxLength(200)]
        public string doc_freight_terms { get; set; }


        [Precision(18, 5)]
        public decimal? doc_goods_value { get; set; }

        [MaxLength(200)]
        public string doc_goods_value_currency { get; set; }

        [Precision(18, 5)]
        public decimal? doc_insurance_value { get; set; }

        [MaxLength(200)]
        public string doc_insurance_currency { get; set; }

        /// <summary>
        /// shipperRef
        /// </summary>
        [MaxLength(200)]
        public string doc_booking_reference { get; set; }


        [MaxLength(200)]
        public string doc_additional_terms { get; set; }

        [MaxLength(200)]
        public string doc_po_number { get; set; }

        /// <summary>
        /// 是否需要触发 get data
        /// </summary>
        public int doc_is_tigger_get_data { get; set; }
    }
}
