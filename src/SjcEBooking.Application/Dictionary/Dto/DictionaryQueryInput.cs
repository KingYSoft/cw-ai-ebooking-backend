using Abp.Application.Services.Dto;
using SjcEBooking.Application.News.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Dictionary.Dto
{
    public class DictionaryQueryInput: PagedAndSortedResultRequestDto
    {
        public List<DictionaryQueryQueryDto> filters { get; set; } = new List<DictionaryQueryQueryDto>();
    }

    public class DictionaryQueryQueryDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
