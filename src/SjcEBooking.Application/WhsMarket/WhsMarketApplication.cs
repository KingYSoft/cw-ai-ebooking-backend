using Abp.Application.Services.Dto;
using Abp.Timing;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.WhsMarket.Dto;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsMarket
{
  public class WhsMarketApplication : SjcEBookingApplicationBase, IWhsMarketApplication
  {
    private readonly IWhsMarketRepository _whsMarketRepository;
    //private readonly IWhsMarketPartyRepository _whsMarketRepository;
    //private readonly IWhsMarketPartyIdentifierRepository _whsMarketPartyIdentifierRepository;

        public WhsMarketApplication(IWhsMarketRepository whsMarketRepository)
    {
      _whsMarketRepository = whsMarketRepository;
    }

    /// <summary>
    /// Market 下拉选项
    /// </summary>
    /// <param name="query">搜索关键字</param>
    /// <returns></returns>
    public async Task<List<WhsMarketOptionOutput>> MarketOptions(string query)
    {
      var q = _whsMarketRepository.GetAllReadonly()
          .Where(x => x.is_active == 1);

      if (!string.IsNullOrWhiteSpace(query))
      {
        var keyword = query.Trim();

        q = q.Where(x =>
            x.market.Contains(keyword)
            || x.plant_id.Contains(keyword)
            || x.shipping_mode.Contains(keyword)
            || x.port_code.Contains(keyword)
            || x.port_of_discharge.Contains(keyword)
            || x.destination.Contains(keyword)
        );

        q = q.OrderByDescending(x => x.market == keyword ? 1 : 0)
          .ThenByDescending(x => x.plant_id == keyword ? 1 : 0)
          .ThenBy(x => x.market)
          .ThenBy(x => x.plant_id);
      }
      else
      {
        q = q.OrderBy(x => x.market)
             .ThenBy(x => x.plant_id);
      }

      return await q
          .Take(100)
          .Select(x => new WhsMarketOptionOutput
          {
            Id = x.Id,
            pk = x.pk,
            market = x.market,
            plant_id = x.plant_id,
            shipping_mode = x.shipping_mode,
            port_code = x.port_code,
            port_of_discharge = x.port_of_discharge,
            destination = x.destination
          })
          .ToListAsync();
    }

  }
}
