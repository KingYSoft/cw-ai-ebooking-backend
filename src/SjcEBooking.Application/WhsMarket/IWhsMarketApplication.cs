using Abp.Application.Services.Dto;
using SjcEBooking.Application.WhsMarket.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsMarket
{
    public interface IWhsMarketApplication
    { 

        Task<List<WhsMarketOptionOutput>> MarketOptions(string query);
    }
}
