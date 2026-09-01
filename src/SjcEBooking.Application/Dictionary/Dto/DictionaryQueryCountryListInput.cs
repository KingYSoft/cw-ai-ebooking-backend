namespace SjcEBooking.Application.Dictionary.Dto
{
  /// <summary>
  /// 国家列表查询入参。
  /// </summary>
  public class DictionaryQueryCountryListInput
  {
    /// <summary>
    /// 国家名称模糊查询关键字，对应 country.[desc]。
    /// </summary>
    public string query { get; set; }

    /// <summary>
    /// 是否系统数据，1=系统；不传时不过滤。
    /// </summary>
    public int? is_system { get; set; }
  }
}
