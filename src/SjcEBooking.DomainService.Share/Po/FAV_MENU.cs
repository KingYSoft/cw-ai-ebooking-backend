using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class FAV_MENU : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 页面定义的编码 = 菜单编码 = 路由名 = 中英文切换的 KEY
        /// </summary>
        public string menu_code { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int sort_order { get; set; }

        [MaxLength(200)]
        public string create_user { get; set; }
        [MaxLength(200)]
        public string last_modify_user { get; set; }
    }
}