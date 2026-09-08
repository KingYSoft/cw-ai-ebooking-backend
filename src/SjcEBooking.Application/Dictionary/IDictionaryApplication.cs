using Abp.Application.Services.Dto;
using SjcEBooking.Application.Dictionary.Dto;
using SjcEBooking.Application.Po.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Dictionary
{
  public interface IDictionaryApplication : ISjcEBookingApplicationBase
  {
    //         Task<PagedResultDto<AirlinesDtoOutput>> QueryPage(DictionaryQueryInput input);


    //         Task<AirlinesDtoOutput> Save(AirlinesCreateUpdateDtoInput input);
    //         Task Delete(long id);

    //         Task<PagedResultDto<BankDtoOutput>> QueryBankPage(DictionaryQueryInput input);


    //         Task<BankDtoOutput> SaveBank(BankCreateUpdateDtoInput input);

    //         Task DeleteBank(long id);

    //         Task<List<CurrencyDtoOutput>> GetCurrency();


    //         Task<PagedResultDto<CommodityDtoOutput>> QueryCommodityPage(DictionaryQueryInput input);

    //         Task<CommodityDtoOutput> SaveCommodity(CommodityCreateUpdateDtoInput input);

    //         Task DeleteCommodity(long id);


    //         Task<PagedResultDto<ContainerTypeDtoOutput>> QueryContainerTypePage(DictionaryQueryInput input);

    //         Task<ContainerTypeDtoOutput> SaveContainerType(ContainerTypeCreateUpdateDtoInput input);

    //         Task DeleteContainerType(long id);


    //         Task<PagedResultDto<ShippingLinesDtoOutput>> QueryShippingLinesPage(DictionaryQueryInput input);
    //         Task<ShippingLinesDtoOutput> SaveShippingLines(ShippingLinesCreateUpdateDtoInput input);

    //         Task DeleteShippingLines(long id);

    //         Task<PagedResultDto<VesselListDtoOutput>> QueryVesselPage(DictionaryQueryInput input);

    //         Task<VesselListDtoOutput> SaveVessel(VesselListCreateUpdateDtoInput input);

    //         Task DeleteVessel(long id);
    Task<DictionaryQueryContainerTypeListOutput> QueryContainerTypeList(DictionaryQueryContainerTypeListInput input);
    Task<DictionaryQueryCountryListOutput> QueryCountryList(DictionaryQueryCountryListInput input);
  }
}
