using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class EBOOKING_BKG_BOOKING : BKG_BOOKING_BASE
    {
        public long? source_email_id { get; set; }

        /// <summary>
        /// 关联 当前用户登入的 org_Header_pk, 用于数据隔离
        /// </summary>
        [MaxLength(200)]
        public string bkg_org_header_pk { get; set; }

        /// <summary>
        /// 以 agent 登入时的 org_header_pk
        /// </summary>
        [MaxLength(200)]
        public string bkg_agent_org_header_pk { get; set; }
        /// <summary>
        /// 手动选择 consignee 的 org header pk
        /// </summary>
        [MaxLength(200)]
        public string bkg_consignee_org_header_pk { get; set; }
        /// <summary>
        /// 手动选择 shipper 的 org header pk
        /// </summary>
        [MaxLength(200)]
        public string bkg_shipper_org_header_pk { get; set; }

        /// <summary>
        /// 1 = deactive
        /// </summary>
        public int bkg_is_deactive { get; set; }
    }
}

