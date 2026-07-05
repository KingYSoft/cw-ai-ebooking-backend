

using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.App.Dto
{
    public class AppComboboxConfigDto
    {
        public List<AppComboboxConfigDetailDto> packageTypes { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> currency { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigUserWarehouseDto> userWarehouse { get; set; } = new List<AppComboboxConfigUserWarehouseDto>();

        public List<AppComboboxConfigDetailDto> transportMode { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> containerMode { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> weightUnit { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> cbmUnit { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> containerType { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> incoTerm { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> releaseType { get; set; } = new List<AppComboboxConfigDetailDto>();
        public List<AppComboboxConfigDetailDto> freightTerms { get; set; } = new List<AppComboboxConfigDetailDto>();

    }
    public class AppComboboxConfigDetailDto : EntityDto<long>
    {
        public string code { get; set; }
        public string desc { get; set; }
    }
    public class AppComboboxConfigUserWarehouseDto : EntityDto<long>
    {
        public string pk { get; set; }
        public string code { get; set; }
        public string name { get; set; }
    }
}