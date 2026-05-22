using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Currency.Dto
{
    /// <summary>
    /// 货币查询输入 DTO
    /// </summary>
    public class CurrencyQueryInput : PagedAndSortedResultRequestDto
    {
        public List<CurrencyQueryInputDto> filters { get; set; } = new List<CurrencyQueryInputDto>();
    }
    public class CurrencyQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
