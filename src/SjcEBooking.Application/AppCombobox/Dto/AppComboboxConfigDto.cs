

// using System.Collections.Generic;
// using Abp.Application.Services.Dto;
// using Abp.Domain.Entities;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.AppCombobox.Dto
// {
//     public class AppComboboxConfigDto
//     {
//         public List<AppComboboxConfigDetailDto> packageTypes { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> currency { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigUserWarehouseDto> userWarehouse { get; set; } = new List<AppComboboxConfigUserWarehouseDto>();

//         public List<AppComboboxConfigDetailDto> transportMode { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> containerMode { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> weightUnit { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> cbmUnit { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> containerType { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> incoTerm { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> releaseType { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigDetailDto> freightTerms { get; set; } = new List<AppComboboxConfigDetailDto>();
//         public List<AppComboboxConfigOriginTypeDto> originTypes { get; set; } = new List<AppComboboxConfigOriginTypeDto>();

//     }
//     public class AppComboboxConfigDetailDto : EntityDto<long>
//     {
//         public string code { get; set; }
//         public string desc { get; set; }
//     }
//     public class AppComboboxConfigUserWarehouseDto : EntityDto<long>
//     {
//         public string pk { get; set; }
//         public string code { get; set; }
//         public string name { get; set; }
//     }
//     public class AppComboboxConfigOriginTypeDto : EntityDto<long>
//     {
//         public string pk { get; set; }
//         /// <summary>
//         /// code
//         /// </summary>
//         public string rl_code { get; set; }
//         /// <summary>
//         /// name
//         /// </summary>
//         public string rl_port_name { get; set; }
//         public string rl_country_code { get; set; }
//         public string dept_pk { get; set; }
//     }
// }