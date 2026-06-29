



using Abp.Application.Services.Dto;
using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.PortCode.Dto
{
  public class PortCodeQueryOptionsOutput
  {
    public List<RlPortCodeDtoOutput> list { get; set; } = new List<RlPortCodeDtoOutput>();
  }
}
