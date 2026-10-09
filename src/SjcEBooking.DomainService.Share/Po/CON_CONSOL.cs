using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class CSL_CON_BOOKING : CreationAuditedEntity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(200)]
        public string csl_consol { get; set; }
        [MaxLength(200)]
        public string csl_booking { get; set; }
    }
    public class CSL_CON_SHIP : CreationAuditedEntity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(200)]
        public string csl_consol { get; set; }
        [MaxLength(200)]
        public string csl_shipment { get; set; }
    }

    public class CON_CONSOL : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 0=not cancelled, 1=cancelled
        /// </summary>
        public int con_is_cancelled { get; set; }

        [MaxLength(200)]
        public string con_transport_mode { get; set; }

        [MaxLength(200)]
        public string con_consol_mode { get; set; }

        [MaxLength(200)]
        public string con_agent_type { get; set; }

        [MaxLength(200)]
        public string con_awb_service_level { get; set; }

        [MaxLength(200)]
        public string con_unique_consign_ref { get; set; }

        [MaxLength(200)]
        public string con_master_bill_num { get; set; }

        [MaxLength(200)]
        public string con_shipped_on_board_date { get; set; }

        [MaxLength(200)]
        public string con_booking_reference { get; set; }

        /// <summary>
        /// 代理使用的号码
        /// </summary>
        [MaxLength(200)]
        [Comment("agents reference number")]
        public string con_agents_reference { get; set; }

        [MaxLength(200)]
        public string con_customs_reference { get; set; }

        [MaxLength(200)]
        public string con_con_master_consol { get; set; }

        [MaxLength(200)]
        public string con_prepaid_collect { get; set; }

        [MaxLength(200)]
        public string con_sending_forwarder_address { get; set; }

        [MaxLength(200)]
        public string con_receiving_forwarder_address { get; set; }

        [MaxLength(200)]
        public string con_load_port { get; set; }
        [MaxLength(200)]
        public string con_load_port_name { get; set; }

        [MaxLength(200)]
        public string con_discharge_port { get; set; }
        [MaxLength(200)]
        public string con_discharge_port_name { get; set; }
        [MaxLength(200)]
        public string con_place_of_delivery { get; set; }
        [MaxLength(200)]
        public string con_place_of_delivery_name { get; set; }
        [MaxLength(200)]
        public string con_place_of_receipt { get; set; }
        [MaxLength(200)]
        public string con_place_of_receipt_name { get; set; }

        [MaxLength(200)]
        public string con_first_foreign_port { get; set; }

        [MaxLength(200)]
        public string con_last_foreign_port { get; set; }

        [MaxLength(200)]
        public string con_port_of_first_arrival { get; set; }

        [MaxLength(200)]
        public string con_consol_cut_off_date { get; set; }

        [Precision(18, 5)]
        public decimal? con_consol_chargeable { get; set; }

        [MaxLength(200)]
        public string con_release_type { get; set; }

        [MaxLength(200)]
        public string con_co_load_master_bill { get; set; }
        public int con_is_hazardous { get; set; }

        [MaxLength(200)]
        public string con_carrier_contract_number { get; set; }

        [MaxLength(200)]
        public string con_allocation_line { get; set; }

        [MaxLength(1000)]
        public string con_consol_commodity { get; set; }

        [MaxLength(200)]
        public string con_create_branch { get; set; }

        [MaxLength(200)]
        public string con_create_department { get; set; }
        [MaxLength(200)]
        public string con_create_company { get; set; }

        [MaxLength(200)]
        public string con_vessel { get; set; }

        [MaxLength(200)]
        public string con_voyage { get; set; }

        [MaxLength(200)]
        public string con_etd { get; set; }

        [MaxLength(200)]
        public string con_eta { get; set; }

        [MaxLength(200)]
        public string con_origin { get; set; }
        [MaxLength(200)]
        public string con_origin_name { get; set; }

        [MaxLength(200)]
        public string con_destination { get; set; }
        [MaxLength(200)]
        public string con_destination_name { get; set; }

        [MaxLength(200)]
        public string con_carrier { get; set; }
        [MaxLength(200)]
        public string con_carrier_name { get; set; }

        [MaxLength(200)]
        public string con_booking_agent { get; set; }

        [MaxLength(200)]
        public string con_coload_agent { get; set; }
        [MaxLength(200)]
        public string con_coload_agent_name { get; set; }

        [MaxLength(200)]
        public string con_coload_ref { get; set; }

        public int? con_total_shipmentcount { get; set; }

        public int? con_total_packs { get; set; }
        [Precision(18, 5)]
        public decimal? con_total_gw { get; set; }
        [Precision(18, 5)]
        public decimal? con_total_vw { get; set; }
        [Precision(18, 5)]
        public decimal? con_total_cbm { get; set; }
        [Precision(18, 5)]
        public decimal? con_total_cw { get; set; }

        [MaxLength(200)]
        public string con_so_confirm_date { get; set; }
        [MaxLength(200)]
        public string con_vgm_cut_off_date { get; set; }
        [MaxLength(200)]
        public string con_port_cut_off_date { get; set; }
        [MaxLength(200)]
        public string con_doc_cut_off_date { get; set; }
        [MaxLength(200)]
        public string con_int_vgm_cut_off_date { get; set; }
        [MaxLength(200)]
        public string con_int_port_cut_off_date { get; set; }
        [MaxLength(200)]
        public string con_port_cargo_cut_off_date { get; set; }
        [MaxLength(200)]
        public string con_int_doc_cut_off_date { get; set; }
        [MaxLength(200)]
        public string con_gate_in { get; set; }
        [Precision(18, 5)]
        public decimal? con_vgm_weight { get; set; }
        [MaxLength(200)]
        public string con_vgm_weight_unit { get; set; }
        [MaxLength(200)]
        public string con_delivery_mode { get; set; }
        /// <summary>
        /// DRT, CLD
        /// </summary>
        [MaxLength(200)]
        public string con_consol_type { get; set; }

        [MaxLength(200)]
        public string create_user { get; set; }
        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        [MaxLength(200)]
        public string con_atd { get; set; }

        [MaxLength(200)]
        public string con_ata { get; set; }
        /// <summary>
        /// Cargowise consol number
        /// </summary>
        [MaxLength(200)]
        [Comment("Cargowise consol number")]
        public string con_agent_system_no { get; set; }
    }
}

