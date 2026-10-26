using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class EBOOKING_WHS_ORDER : WHS_ORDER_BASE
    {
        /// <summary>
        /// 关联 当前用户登入的 org_Header_pk, 用于数据隔离
        /// </summary>
        [MaxLength(200)]
        public string wso_org_header_pk { get; set; }
        /// <summary>
        /// DRAFT / COMFIRMED / OPEN
        /// </summary>
        [MaxLength(200)]
        public string wso_status { get; set; }
    }
}
