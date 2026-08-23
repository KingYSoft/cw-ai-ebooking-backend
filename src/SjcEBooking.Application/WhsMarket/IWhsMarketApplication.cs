using Abp.Application.Services.Dto;
using Sjc.Application.WhsMarket.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsMarket
{
    public interface IWhsMarketApplication
    {
        Task<PagedResultDto<PageWhsMarketOutput>> PageWhsMarketAsync(PageWhsMarketInput input);

        Task<WhsMarketDetailOutput> GetWhsMarketByPkAsync(string pk);

        Task<SaveWhsMarketOutput> SaveWhsMarketAsync(SaveWhsMarketInput input);

        Task DeleteWhsMarketAsync(string pk);

        Task<List<WhsMarketOptionOutput>> MarketOptions(string query);
        /// <summary>
        /// Market 和 Plant 级联下拉
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        Task<List<WhsMarketGroupOptionOutput>> MarketPlantOptions(string query);
    }
}
