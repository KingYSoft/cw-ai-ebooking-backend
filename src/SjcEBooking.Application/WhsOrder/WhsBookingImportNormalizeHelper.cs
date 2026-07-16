using Abp.Dependency;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
    /// <summary>
    /// 仓库 Booking JSON 导入保存前的规范化辅助类。
    /// 负责导入业务校验、解析 WHS Market、回填默认单位和状态，并重新计算主表合计。
    /// 不负责保存订单或创建子表数据。
    /// </summary>
    public class WhsBookingImportNormalizeHelper : ITransientDependency
    {
        private readonly IRepositoryService _repositoryService;

        public WhsBookingImportNormalizeHelper(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        /// <summary>
        /// 将一条导入的仓库 Booking 订单整理为现有 Save 流程可处理的数据。
        /// </summary>
        public async Task NormalizeAsync(WhsOrderSaveInput input)
        {
            if (input == null)
            {
                throw new AppException("Order can not be null.");
            }

            input.item_list ??= new List<EbookingWhsOrderItemCreateUpdateDtoInput>();
            input.shipper ??= new AddJobAddressCreateUpdateDtoInput();
            input.consignee ??= new AddJobAddressCreateUpdateDtoInput();
            input.notify_party ??= new AddJobAddressCreateUpdateDtoInput();

            // 导入 Booking 永远按新的 eBooking WHS 订单处理。
            input.Id = 0;
            input.pk = null;
            input.wso_consign_no = null;
            input.wso_shipment_status = WhsOrderStatus.Ordered;
            input.wso_is_cancelled = 0;

            if (string.IsNullOrWhiteSpace(input.wso_so_number))
            {
                input.wso_so_number = null;
            }

            if (string.IsNullOrWhiteSpace(input.wso_market))
            {
                throw new AppException("Market can not be empty.");
            }

            var marketCode = input.wso_market;

            if (string.IsNullOrWhiteSpace(marketCode))
            {
                throw new AppException("Market can not be empty.");
            }

            var market = await GetByMarket(new WhsMarketGetInput
            {
                market = marketCode
            });

            if (market == null || string.IsNullOrWhiteSpace(market.pk))
            {
                throw new AppException($"Market does not exist. Market: [{marketCode}]");
            }

            input.wso_market = market.market;
            input.wso_market_pk = market.pk;

            if (string.IsNullOrWhiteSpace(input.shipper.add_address_code))
            {
                throw new AppException("Shipper Code can not be empty.");
            }

            if (input.item_list == null || !input.item_list.Any())
            {
                throw new AppException("Item list can not be empty.");
            }

            foreach (var item in input.item_list)
            {
                item.pk = null;

                if (string.IsNullOrWhiteSpace(item.woi_item))
                {
                    throw new AppException("Item Code can not be empty.");
                }

                if (string.IsNullOrWhiteSpace(item.woi_market))
                {
                    item.woi_market = input.wso_market;
                }

                if (string.IsNullOrWhiteSpace(item.woi_market_pk))
                {
                    item.woi_market_pk = input.wso_market_pk;
                }

                if (string.IsNullOrWhiteSpace(item.woi_gw_unit))
                {
                    item.woi_gw_unit = input.wso_unit_of_weight ?? "KG";
                }

                if (string.IsNullOrWhiteSpace(item.woi_nw_unit))
                {
                    item.woi_nw_unit = input.wso_unit_of_weight ?? "KG";
                }

                if (string.IsNullOrWhiteSpace(item.woi_vol_unit))
                {
                    item.woi_vol_unit = input.wso_unit_of_volume ?? "CBM";
                }

                if (string.IsNullOrWhiteSpace(item.woi_outpack_unit))
                {
                    item.woi_outpack_unit = input.wso_pack_type ?? "CTN";
                }
            }

            // 导入合计以后端 item_list 为准，避免 AI/OCR 识别出的主表合计不一致。
            input.wso_actual_weight = input.item_list.Sum(x => x.woi_gross_wt ?? 0);
            input.wso_actual_volume = input.item_list.Sum(x => x.woi_volume ?? 0);
            input.wso_total_package_count = input.item_list.Sum(x => x.woi_pieces ?? 0);
            input.wso_outer_packs = input.item_list.Sum(x => x.woi_outer_pack ?? 0);

            if (string.IsNullOrWhiteSpace(input.wso_unit_of_weight))
            {
                input.wso_unit_of_weight = "KG";
            }

            if (string.IsNullOrWhiteSpace(input.wso_unit_of_volume))
            {
                input.wso_unit_of_volume = "CBM";
            }

            if (string.IsNullOrWhiteSpace(input.wso_pack_type))
            {
                input.wso_pack_type = "CTN";
            }
        }

        private async Task<WhsMarketDtoOutput> GetByMarket(WhsMarketGetInput input)
        {
            if (string.IsNullOrWhiteSpace(input.pk) && string.IsNullOrWhiteSpace(input.market))
            {
                throw new AppException("Market pk and market can not be empty.");
            }

            var query = _repositoryService.WhsMarketRepository.GetAllReadonly();

            if (!string.IsNullOrWhiteSpace(input.pk))
            {
                query = query.Where(x => x.pk == input.pk);
            }

            if (!string.IsNullOrWhiteSpace(input.market))
            {
                query = query.Where(x => x.market == input.market);
            }

            var entity = await query.FirstOrDefaultAsync();

            if (entity == null)
            {
                throw new AppException($"Market does not exist. Market pk: [{input.pk}], Market: [{input.market}]");
            }

            return new WhsMarketDtoOutput
            {
                Id = entity.Id,
                pk = entity.pk,
                is_active = entity.is_active,
                market = entity.market,
                plant_id = entity.plant_id,
                shipping_mode = entity.shipping_mode,
                port_code = entity.port_code,
                port_of_discharge = entity.port_of_discharge,
                destination = entity.destination,
                remarks = entity.remarks,
                create_user = entity.create_user,
                last_modify_user = entity.last_modify_user,
            };
        }
    }
}
