using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_PO : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1 = cancel
        /// </summary>
        public int wpo_is_cancel { get; set; }

        [MaxLength(200)]
        public string wpo_number { get; set; }
        [MaxLength(200)]
        public string wpo_reference { get; set; }
        [MaxLength(200)]
        public string wpo_date { get; set; }
        /// <summary>
        /// 1=priority
        /// </summary>
        public int wpo_is_priority { get; set; }
        /// <summary>
        /// 1=released
        /// </summary>
        public int wpo_is_released { get; set; }
        [MaxLength(200)]
        public string wpo_origin_name { get; set; }
        [MaxLength(200)]
        public string wpo_origin_code { get; set; }
        [MaxLength(200)]
        public string wpo_destination_name { get; set; }
        [MaxLength(200)]
        public string wpo_destination_code { get; set; }
        [MaxLength(200)]
        public string wpo_loading_name { get; set; }
        [MaxLength(200)]
        public string wpo_loading_code { get; set; }
        [MaxLength(200)]
        public string wpo_discharge_name { get; set; }
        [MaxLength(200)]
        public string wpo_discharge_code { get; set; }
        [MaxLength(200)]
        public string wpo_ex_required_date { get; set; }
        [MaxLength(200)]
        public string wpo_in_store_date { get; set; }
        [MaxLength(200)]
        public string wpo_incoterm { get; set; }
        [MaxLength(200)]
        public string wpo_service_level { get; set; }
        [MaxLength(200)]
        public string wpo_booking_conf_date { get; set; }
        [MaxLength(200)]
        public string wpo_booking_con_number { get; set; }
        [MaxLength(200)]
        public string wpo_invoice_number { get; set; }
        [MaxLength(200)]
        public string wpo_invoice_date { get; set; }
        [MaxLength(200)]
        public string wpo_transport_mode { get; set; }
        [MaxLength(200)]
        public string wpo_container_mode { get; set; }
        [MaxLength(200)]
        public string wpo_currency { get; set; }

        public int? wpo_outer_packs { get; set; }
        [MaxLength(200)]
        public string wpo_outer_packs_type { get; set; }
        [Precision(18, 5)]
        public decimal? wpo_weight { get; set; }
        [MaxLength(200)]
        public string wpo_weight_unit { get; set; }
        [Precision(18, 5)]
        public decimal? wpo_total_volume { get; set; }
        [MaxLength(200)]
        public string wpo_total_volume_unit { get; set; }
        [MaxLength(200)]
        public string wpo_shipment_start { get; set; }
        [MaxLength(200)]
        public string wpo_shipment_end { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_name { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_address1 { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_address2 { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_city { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_state { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_postal { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_country_name { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_country_code { get; set; }
        [MaxLength(200)]
        public string wpo_buyer_external_code { get; set; }

        [MaxLength(200)]
        public string wpo_seller_name { get; set; }
        [MaxLength(200)]
        public string wpo_seller_address1 { get; set; }
        [MaxLength(200)]
        public string wpo_seller_address2 { get; set; }
        [MaxLength(200)]
        public string wpo_seller_city { get; set; }
        [MaxLength(200)]
        public string wpo_seller_state { get; set; }
        [MaxLength(200)]
        public string wpo_seller_postal { get; set; }
        [MaxLength(200)]
        public string wpo_seller_country_name { get; set; }
        [MaxLength(200)]
        public string wpo_seller_country_code { get; set; }
        [MaxLength(200)]
        public string wpo_seller_external_code { get; set; }

        [MaxLength(200)]
        public string wpo_pickup_name { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_address1 { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_address2 { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_city { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_state { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_postal { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_country_name { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_country_code { get; set; }
        [MaxLength(200)]
        public string wpo_pickup_external_code { get; set; }

        [MaxLength(200)]
        public string wpo_delivery_name { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_address1 { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_address2 { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_city { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_state { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_postal { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_country_name { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_country_code { get; set; }
        [MaxLength(200)]
        public string wpo_delivery_external_code { get; set; }

        [MaxLength(200)]
        public string wpo_control_party_name { get; set; }
        [MaxLength(200)]
        public string wpo_control_party_code { get; set; }

        [MaxLength(200)]
        public string wpo_teu { get; set; }
        [MaxLength(200)]
        public string wpo_ship_to_address { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }
        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }


    }
}
