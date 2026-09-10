using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class EBOOKING_SYS_USER : SYS_USER_BASE
    {
        /// <summary>
        /// 设置当前用户属于哪个 org_header
        /// 关联 org_header.pk
        /// </summary>
        [MaxLength(200)]
        public string org_header_pk { get; set; }

        [MaxLength(200)]
        public string home_port { get; set; }

        /// <summary>
        /// AGENT / CONSIGNEE / SHIPPER
        /// </summary>
        [MaxLength(200)]
        public string role_type { get; set; }
    }
}
