using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ORG_HEADER : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// org code
        /// </summary>
        [MaxLength(200)]
        public string org_code { get; set; }

        public int org_is_active { get; set; }
        /// <summary>
        /// full company name
        /// </summary>
        [MaxLength(200)]
        public string org_full_name { get; set; }
        /// <summary>
        /// is consignee
        /// </summary>

        public int org_is_consignee { get; set; }
        /// <summary>
        /// is shipper
        /// </summary>

        public int org_is_consignor { get; set; }
        /// <summary>
        /// is transport client
        /// </summary>

        public int org_is_transport_client { get; set; }
        /// <summary>
        /// is warehouse client
        /// </summary>

        public int org_is_warehouse_client { get; set; }
        /// <summary>
        /// agent
        /// </summary>
        public int org_is_forwarder { get; set; }

        public int org_is_shipping_provider { get; set; }

        public int org_is_air_cto { get; set; }

        public int org_is_sea_cto { get; set; }

        public int org_is_air_line { get; set; }
        /// <summary>
        /// broker
        /// </summary>
        public int org_is_broker { get; set; }

        public int org_is_container_yard { get; set; }

        public int org_is_local_transport { get; set; }
        /// <summary>
        /// Carrier
        /// </summary>
        public int org_is_shipping_line { get; set; }

        public int org_is_container_leasing_company { get; set; }

        public int org_is_global_account { get; set; }

        public int org_is_national_account { get; set; }
        /// <summary>
        /// temp account
        /// </summary>
        public int org_is_temp_account { get; set; }

        public int org_is_distribution_centre { get; set; }

        public int org_is_vgm_contractor { get; set; }
        /// <summary>
        /// AP
        /// </summary>
        public int org_is_payable { get; set; }
        /// <summary>
        /// AR
        /// </summary>
        public int org_is_receivable { get; set; }


        [MaxLength(200)]
        public string org_language { get; set; }
        [MaxLength(200)]
        public string org_category { get; set; }
        [MaxLength(200)]
        public string org_screening_status { get; set; }
        [MaxLength(200)]
        public string org_approved_by { get; set; }


        /// <summary>
        /// is consignee
        /// </summary>

        public int org_is_consignee_warehouse { get; set; }
        /// <summary>
        /// is shipper
        /// </summary>

        public int org_is_consignor_warehouse { get; set; }

        /// <summary>
        /// broker
        /// </summary>
        public int org_is_broker_warehouse { get; set; }

        /// <summary>
        /// Carrier
        /// </summary>
        public int org_is_shipping_line_warehouse { get; set; }

        /// <summary>
        /// is transport client
        /// </summary>

        public int org_is_transport_client_warehouse { get; set; }
        /// <summary>
        /// is warehouse client
        /// </summary>

        public int org_is_warehouse_client_warehouse { get; set; }
        /// <summary>
        /// agent
        /// </summary>
        public int org_is_forwarder_warehouse { get; set; }

        /// <summary>
        /// temp account
        /// </summary>
        public int org_is_temp_account_warehouse { get; set; }
        /// <summary>
        /// AP
        /// </summary>
        public int org_is_payable_warehouse { get; set; }
        /// <summary>
        /// AR
        /// </summary>
        public int org_is_receivable_warehouse { get; set; }

        /// <summary>
        /// is consignee
        /// </summary>

        public int org_is_consignee_trucking { get; set; }
        /// <summary>
        /// is shipper
        /// </summary>

        public int org_is_consignor_trucking { get; set; }

        /// <summary>
        /// broker
        /// </summary>
        public int org_is_broker_trucking { get; set; }

        /// <summary>
        /// Carrier
        /// </summary>
        public int org_is_shipping_line_trucking { get; set; }

        /// <summary>
        /// is transport client
        /// </summary>

        public int org_is_transport_client_trucking { get; set; }
        /// <summary>
        /// is warehouse client
        /// </summary>

        public int org_is_warehouse_client_trucking { get; set; }
        /// <summary>
        /// agent
        /// </summary>
        public int org_is_forwarder_trucking { get; set; }

        /// <summary>
        /// temp account
        /// </summary>
        public int org_is_temp_account_trucking { get; set; }
        /// <summary>
        /// AP
        /// </summary>
        public int org_is_payable_trucking { get; set; }
        /// <summary>
        /// AR
        /// </summary>
        public int org_is_receivable_trucking { get; set; }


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
