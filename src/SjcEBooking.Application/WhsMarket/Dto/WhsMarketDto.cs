using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Sjc.Application.Common.Dto;
using Sjc.Application.Po.Dto;
using Sjc.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sjc.Application.WhsMarket.Dto
{
    public class PageWhsMarketInput : PagedAndSortedResultRequestDto
    {
        public List<QueryFilterDto> filters { get; set; } = new List<QueryFilterDto>();
    }

    [AutoMapFrom(typeof(WHS_MARKET))]
    public class PageWhsMarketOutput : WhsMarketDtoOutput
    {
    }
    #region Save
    public class SaveWhsMarketInput
    {
        public long Id { get; set; }
        public string pk { get; set; }

        public int? is_active { get; set; }

        public string market { get; set; }
        public string plant_id { get; set; }
        public string shipping_mode { get; set; }
        public string port_code { get; set; }
        public string port_of_discharge { get; set; }
        public string destination { get; set; }
        public string remarks { get; set; }
        public string port_of_discharge_name { get; set; }
        public string destination_name { get; set; }
        public string market_type { get; set; }
        public string so_market { get; set; }
        public string consignee_code { get; set; }
        public string consignee_pk { get; set; }
        public string notify_party_code { get; set; }
        public string notify_party_pk { get; set; }
        public WhsMarketPartySaveInput consignee { get; set; }

        public WhsMarketPartySaveInput notify { get; set; }
    }
    public class WhsMarketPartySaveInput
    {
        public string pk { get; set; }

        public string company_name { get; set; }

        public string address_line1 { get; set; }

        public string address_line2 { get; set; }

        public string city { get; set; }

        public string state_province { get; set; }

        public string postal_code { get; set; }

        public string country { get; set; }

        public string country_code { get; set; }

        public string full_address { get; set; }

        public string contact_name { get; set; }

        public string country_department { get; set; }

        public string telephone { get; set; }

        public string extension_no { get; set; }

        public string mobile { get; set; }

        public string fax { get; set; }

        public string email1 { get; set; }

        public string email2 { get; set; }

        public int same_as_consignee { get; set; }

        public string source_text { get; set; }

        public string remarks { get; set; }

        public List<WhsMarketPartyIdentifierSaveInput> identifier_list { get; set; }
            = new List<WhsMarketPartyIdentifierSaveInput>();
    }

    public class WhsMarketPartyIdentifierSaveInput
    {
        public string pk { get; set; }

        public string identifier_type { get; set; }

        public string identifier_value { get; set; }

        public int is_primary { get; set; }
    }
    #endregion

    public class SaveWhsMarketOutput
    {
        public long Id { get; set; }
        public string pk { get; set; }
    }

    public class WhsMarketDetailOutput
    {
        public long Id { get; set; }
        public string pk { get; set; }
        public int is_active { get; set; }

        public string market { get; set; }
        public string plant_id { get; set; }
        public string shipping_mode { get; set; }
        public string port_code { get; set; }
        public string port_of_discharge { get; set; }
        public string port_of_discharge_name { get; set; }

        public string destination { get; set; }
        public string destination_name { get; set; }
        public string market_type { get; set; }
        public string so_market { get; set; }
        public string consignee_code { get; set; }
        public string consignee_pk { get; set; }
        public string notify_party_code { get; set; }
        public string notify_party_pk { get; set; }

        public string remarks { get; set; }

        public string create_user { get; set; }
        public string last_modify_user { get; set; }
        public DateTime? LastModificationTime { get; set; }
        public long? LastModifierUserId { get; set; }
        public DateTime CreationTime { get; set; }
        public long? CreatorUserId { get; set; }

        //party
        public List<string> market_list { get; set; } = new();

        public WhsMarketPartyOutput consignee { get; set; }

        public WhsMarketPartyOutput notify { get; set; }
    }

    public class DeleteWhsMarketInput
    {
        public string pk { get; set; }
    }

    public class WhsMarketOptionOutput
    {
        public long id { get; set; }
        public string pk { get; set; }
        public string market { get; set; }
        public string plant_id { get; set; }
        public string shipping_mode { get; set; }
        public string port_code { get; set; }
        public string port_of_discharge { get; set; }
        public string destination { get; set; }
    }

    public class WhsMarkeDtoInput
    {
        public long id { get; set; }
        public string pk { get; set; }
        public string market { get; set; }
        public string plant_id { get; set; }
        public string shipping_mode { get; set; }
        public string port_code { get; set; }
        public string port_of_discharge { get; set; }
        public string destination { get; set; }
    }

    public class WhsMarketGetInput
    {
        public string pk { set; get; }
        public string market { set; get; }
    }


    #region 下拉接口Dto
    public class WhsMarketOptionsOutput
    {
        public List<WhsMarketGroupOptionOutput> market_options { get; set; } = new List<WhsMarketGroupOptionOutput>();
    }

    /// <summary>
    /// Market Group 下拉数据
    /// </summary>
    public class WhsMarketGroupOptionOutput
    {
        /// <summary>
        /// 数据库原始 Market Group，例如 BENE / FRAN / FREU
        /// </summary>
        public string market_group { get; set; }

        /// <summary>
        /// 拆分后供前端选择的 Market
        /// </summary>
        public List<string> market_list { get; set; } = new List<string>();

        /// <summary>
        /// 拆分后供前端选择的 POD
        /// </summary>
        public List<string> pod_list { get; set; } = new List<string>();

        /// <summary>
        /// 该 Market Group 对应的 Plant 配置
        /// </summary>
        public List<WhsMarketPlantOptionOutput> plant_options { get; set; } = new List<WhsMarketPlantOptionOutput>();
    }

    public class WhsMarketSelectionOptionOutput
    {
        /// <summary>
        /// 实际选择的 Market，例如 BENE
        /// </summary>
        public string market { get; set; }

        /// <summary>
        /// 该 Market 可选择的 Plant
        /// </summary>
        public List<WhsMarketPlantOptionOutput> plant_options { get; set; } = new();
    }

    public class WhsMarketPlantOptionOutput
    {
        public long id { get; set; }

        /// <summary>
        /// WHS_MARKET.pk
        /// </summary>
        public string pk { get; set; }

        public string plant_id { get; set; }

        /// <summary>
        /// 原始 Market Group
        /// </summary>
        public string market_group { get; set; }

        public string so_market { get; set; }

        public string shipping_mode { get; set; }

        public string port_code { get; set; }

        public string port_of_discharge { get; set; }

        public string port_of_discharge_name { get; set; }

        public string destination { get; set; }

        public string destination_name { get; set; }
    }
    #endregion

    #region Party 和 Identifier 的 DTO

    public class WhsMarketPartyOutput
    {
        public string pk { get; set; }

        public string whs_market_pk { get; set; }

        public string party_type { get; set; }

        public string company_name { get; set; }

        public string address_line1 { get; set; }

        public string address_line2 { get; set; }

        public string city { get; set; }

        public string state_province { get; set; }

        public string postal_code { get; set; }

        public string country { get; set; }

        public string country_code { get; set; }

        public string full_address { get; set; }

        public string contact_name { get; set; }

        public string country_department { get; set; }

        public string telephone { get; set; }

        public string extension_no { get; set; }

        public string mobile { get; set; }

        public string fax { get; set; }

        public string email1 { get; set; }

        public string email2 { get; set; }

        public int same_as_consignee { get; set; }

        public string source_text { get; set; }

        public string remarks { get; set; }

        public List<WhsMarketPartyIdentifierOutput> identifier_list { get; set; } = new();
    }

    public class WhsMarketPartyIdentifierOutput
    {
        public string pk { get; set; }

        public string market_party_pk { get; set; }

        public string identifier_type { get; set; }

        public string identifier_value { get; set; }

        public int is_primary { get; set; }
    }

    #endregion

}
