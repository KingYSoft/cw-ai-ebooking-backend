using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Company.Dto
{
    public class CompanyQueryInput : PagedAndSortedResultRequestDto
    {
        public string query { get; set; }
        public List<CompanyQueryInputDto> filters { get; set; } = new List<CompanyQueryInputDto>();
    }

    public class CompanyQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }

    public class GetCompanyInput
    {
        public string CompanyCode {  get; set; }
        public List<string> HomeCurrency { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceCurrency { get; set; }
    }

    public class ExchangeRateQueryInput
    {
        /// <summary>Currency From (对应 exrate_from)</summary>
        public string CurrencyFrom { get; set; }

        /// <summary>Currency To (对应 exrate_to)</summary>
        public string CurrencyTo { get; set; }

        /// <summary>Period (对应 exrate_start ~ exrate_end 范围内的日期)</summary>
        public string Period { get; set; }
    }
}
