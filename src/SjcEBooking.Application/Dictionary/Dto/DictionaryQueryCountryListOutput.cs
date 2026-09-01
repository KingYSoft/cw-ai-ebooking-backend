using System.Collections.Generic;

namespace SjcEBooking.Application.Dictionary.Dto
{
  /// <summary>
  /// 国家列表查询出参。
  /// </summary>
  public class DictionaryQueryCountryListOutput
  {
    /// <summary>
    /// 国家列表。
    /// </summary>
    public List<DictionaryQueryCountryListDto> list { get; set; } = new List<DictionaryQueryCountryListDto>();
  }

  /// <summary>
  /// 国家列表项。
  /// </summary>
  public class DictionaryQueryCountryListDto
  {
    /// <summary>
    /// 主键ID。
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// GUID业务主键。
    /// </summary>
    public string pk { get; set; }

    /// <summary>
    /// 是否系统数据，1=系统。
    /// </summary>
    public int is_system { get; set; }

    /// <summary>
    /// 国家二字码。
    /// </summary>
    public string code { get; set; }

    /// <summary>
    /// 国家名称，对应 country.[desc]。
    /// </summary>
    public string desc { get; set; }

    /// <summary>
    /// 国家电话区号。
    /// </summary>
    public string country_dialing_code { get; set; }

    /// <summary>
    /// 地址格式化规则。
    /// </summary>
    public string address_formatting_rule { get; set; }

    /// <summary>
    /// 邮编校验规则。
    /// </summary>
    public string postcode_validation_rule { get; set; }

    /// <summary>
    /// 州/省校验规则。
    /// </summary>
    public string state_province_validation_rule { get; set; }

    /// <summary>
    /// 本币代码。
    /// </summary>
    public string rx_nk_local_currency { get; set; }

    /// <summary>
    /// 空运提单币种代码。
    /// </summary>
    public string rx_nk_air_waybill_currency { get; set; }

    /// <summary>
    /// 国家三字码。
    /// </summary>
    public string iso_alpha3_code { get; set; }
  }
}
