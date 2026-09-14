
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.User.Dto
{
    [AutoMapFrom(typeof(EBOOKING_SYS_USER))]
    public class UserDetailOutput : EntityDto<long>
    {
        ///<summary>
        ///GUID PK
        ///</summary>
        public string pk { get; set; }
        ///<summary>当前用户业务角色。</summary>
        public string role_type { get; set; }
        ///<summary>AGENT 绑定组。</summary>
        public List<string> agent_group_pks { get; set; } = new();
        ///<summary>CONSIGNEE 绑定组。</summary>
        public List<string> consignee_group_pks { get; set; } = new();
        ///<summary>SHIPPER 绑定组。</summary>
        public List<string> shipper_group_pks { get; set; } = new();
        ///<summary>全部已绑定组的显示资料，包括停用组。</summary>
        public List<UserDetailPartyGroupDto> party_groups { get; set; } = new();

        ///<summary>
        ///
        ///</summary>
        public int is_active { get; set; }
        ///<summary>
        ///
        ///</summary>
        public int can_login { get; set; }
        ///<summary>
        ///
        ///</summary>
        public int is_admin { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string short_code { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string login_name { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string full_name { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string work_phone { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string work_extension { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string mobile_phone { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string email_address { get; set; }

        ///<summary>
        ///
        ///</summary>
        public string country_code { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string home_port { get; set; }
        ///<summary>
        ///
        ///</summary>
        public string org_header_pk { get; set; }
        public string org_header_code { get; set; }
        public string org_header_name { get; set; }
        public List<string> warehouse_list { get; set; } = new List<string>();
        ///<summary>
        ///角色权限
        ///</summary>
        public List<string> group_list { get; set; } = new List<string>();
        ///<summary>
        ///
        ///</summary>
        public string last_logon_date { get; set; }

        public string address1 { get; set; }
        public string address2 { get; set; }

    }
    ///<summary>用户组绑定显示资料。</summary>
    public class UserDetailPartyGroupDto
    {
        ///<summary>组标识。</summary>
        public string pk { get; set; }
        ///<summary>组类型。</summary>
        public string role_type { get; set; }
        ///<summary>编码。</summary>
        public string code { get; set; }
        ///<summary>说明。</summary>
        public string description { get; set; }
        ///<summary>启用状态。</summary>
        public int is_active { get; set; }
    }
}
