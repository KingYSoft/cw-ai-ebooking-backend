using Abp.Application.Services.Dto;
using Abp.Timing;
using AutoMapper.Internal.Mappers;
using Facade;
using Microsoft.EntityFrameworkCore;
using Sjc.Application.WhsMarket.Dto;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace SjcEBooking.Application.WhsMarket
{
    public class WhsMarketApplication : SjcEBookingApplicationBase, IWhsMarketApplication
    {
        private readonly IWhsMarketRepository _whsMarketRepository;
        private readonly IWhsMarketPartyRepository _whsMarketPartyRepository;
        private readonly IWhsMarketPartyIdentifierRepository _whsMarketPartyIdentifierRepository;

        public WhsMarketApplication(
          IWhsMarketRepository whsMarketRepository,
          IWhsMarketPartyRepository whsMarketPartyRepository,
          IWhsMarketPartyIdentifierRepository whsMarketPartyIdentifierRepository)
        {
            _whsMarketRepository = whsMarketRepository;
            _whsMarketPartyRepository = whsMarketPartyRepository;
            _whsMarketPartyIdentifierRepository = whsMarketPartyIdentifierRepository;
        }

        /// <summary>
        /// Market 分页查询
        /// </summary>
        public async Task<PagedResultDto<PageWhsMarketOutput>> PageWhsMarketAsync(PageWhsMarketInput input)
        {
            input ??= new PageWhsMarketInput();
            input.filters ??= new List<QueryFilterDto>();

            var query = _whsMarketRepository.GetAllReadonly();

            query = query.ApplyFilters(input.filters, new HashSet<string>
                    {
                       "market",
                       "plant_id",
                       "shipping_mode",
                       "port_code",
                       "port_of_discharge",
                       "port_of_discharge_name",
                       "destination",
                       "destination_name",
                       "so_market",
                       "market_type",
                       "consignee_code",
                       "notify_party_code",
                       "is_active"
                    });

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreationTime)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            var dtos = ObjectMapper.Map<List<PageWhsMarketOutput>>(items);

            return new PagedResultDto<PageWhsMarketOutput>
            {
                TotalCount = totalCount,
                Items = dtos
            };
        }

        /// <summary>
        /// 根据 pk 查询详情
        /// </summary>
        public async Task<WhsMarketDetailOutput> GetWhsMarketByPkAsync(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
                throw new AppException("Market pk can not be empty.");

            var entity = await _whsMarketRepository.GetAllReadonly().FirstOrDefaultAsync(x => x.pk == pk && x.is_active == 1);

            if (entity == null)
                throw new AppException("Market does not exist.");

            var partyEntities = await _whsMarketPartyRepository
                                 .GetAllReadonly()
                                 .Where(x => x.whs_market_pk == pk && x.is_active == 1)
                                 .ToListAsync();

            var partyPks = partyEntities
                .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                .Select(x => x.pk)
                .ToList();

            var identifiers = await _whsMarketPartyIdentifierRepository
                .GetAllReadonly()
                .Where(x =>
                    x.is_active == 1 &&
                    partyPks.Contains(x.market_party_pk))
                .OrderByDescending(x => x.is_primary)
                .ThenBy(x => x.Id)
                .ToListAsync();

            var consigneeEntity = partyEntities.FirstOrDefault(x =>
                string.Equals(
                    x.party_type,
                    "CONSIGNEE",
                    StringComparison.OrdinalIgnoreCase));

            var notifyEntity = partyEntities.FirstOrDefault(x =>
                string.Equals(
                    x.party_type,
                    "NOTIFY",
                    StringComparison.OrdinalIgnoreCase));

            var consignee = MapPartyOutput(
                consigneeEntity,
                identifiers);

            var notify = MapPartyOutput(
                notifyEntity,
                identifiers);

            //Notify 是 Same as Consignee 时，
            if (notifyEntity?.same_as_consignee == 1 && consignee != null)
            {
                notify = CloneAsNotify(consignee, notifyEntity);
            }

            return new WhsMarketDetailOutput
            {
                Id = entity.Id,
                pk = entity.pk,
                is_active = entity.is_active,

                market = entity.market,
                market_list = SplitMarketCodes(entity.market),

                plant_id = entity.plant_id,
                shipping_mode = entity.shipping_mode,
                port_code = entity.port_code,

                port_of_discharge = entity.port_of_discharge,
                port_of_discharge_name = entity.port_of_discharge_name,

                destination = entity.destination,
                destination_name = entity.destination_name,

                market_type = entity.market_type,
                so_market = entity.so_market,

                consignee_code = entity.consignee_code,
                consignee_pk = entity.consignee_pk,

                notify_party_code = entity.notify_party_code,
                notify_party_pk = entity.notify_party_pk,

                remarks = entity.remarks,

                consignee = consignee,
                notify = notify,

                create_user = entity.create_user,
                last_modify_user = entity.last_modify_user,
                LastModificationTime = entity.LastModificationTime,
                LastModifierUserId = entity.LastModifierUserId,
                CreationTime = entity.CreationTime,
                CreatorUserId = entity.CreatorUserId
            };
        }

        #region Void:GetWhsMarketByPkAsync Private Helper
        /// <summary>
        /// 映射Output
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="identifiers"></param>
        /// <returns></returns>
        private static WhsMarketPartyOutput MapPartyOutput(WHS_MARKET_PARTY entity, List<WHS_MARKET_PARTY_IDENTIFIER> identifiers)
        {
            if (entity == null)
                return null;

            return new WhsMarketPartyOutput
            {
                pk = entity.pk,
                whs_market_pk = entity.whs_market_pk,
                party_type = entity.party_type,

                company_name = entity.company_name,
                address_line1 = entity.address_line1,
                address_line2 = entity.address_line2,
                city = entity.city,
                state_province = entity.state_province,
                postal_code = entity.postal_code,
                country = entity.country,
                country_code = entity.country_code,
                full_address = entity.full_address,

                contact_name = entity.contact_name,
                country_department = entity.country_department,
                telephone = entity.telephone,
                extension_no = entity.extension_no,
                mobile = entity.mobile,
                fax = entity.fax,
                email1 = entity.email1,
                email2 = entity.email2,

                same_as_consignee = entity.same_as_consignee,
                source_text = entity.source_text,
                remarks = entity.remarks,

                identifier_list = identifiers
                    .Where(x => x.market_party_pk == entity.pk)
                    .Select(x => new WhsMarketPartyIdentifierOutput
                    {
                        pk = x.pk,
                        market_party_pk = x.market_party_pk,
                        identifier_type = x.identifier_type,
                        identifier_value = x.identifier_value,
                        is_primary = x.is_primary
                    })
                    .ToList()
            };
        }

        /// <summary>
        /// 处理Notify: Same as Consignee
        /// </summary>
        /// <param name="consignee"></param>
        /// <param name="notifyEntity"></param>
        /// <returns></returns>
        private static WhsMarketPartyOutput CloneAsNotify(WhsMarketPartyOutput consignee, WHS_MARKET_PARTY notifyEntity)
        {
            return new WhsMarketPartyOutput
            {
                pk = notifyEntity.pk,
                whs_market_pk = notifyEntity.whs_market_pk,
                party_type = "NOTIFY",

                company_name = consignee.company_name,
                address_line1 = consignee.address_line1,
                address_line2 = consignee.address_line2,
                city = consignee.city,
                state_province = consignee.state_province,
                postal_code = consignee.postal_code,
                country = consignee.country,
                country_code = consignee.country_code,
                full_address = consignee.full_address,

                contact_name = consignee.contact_name,
                country_department = consignee.country_department,
                telephone = consignee.telephone,
                extension_no = consignee.extension_no,
                mobile = consignee.mobile,
                fax = consignee.fax,
                email1 = consignee.email1,
                email2 = consignee.email2,

                same_as_consignee = 1,
                source_text = notifyEntity.source_text,
                remarks = notifyEntity.remarks,

                identifier_list = consignee.identifier_list
                    .Select(x => new WhsMarketPartyIdentifierOutput
                    {
                        pk = x.pk,
                        market_party_pk = x.market_party_pk,
                        identifier_type = x.identifier_type,
                        identifier_value = x.identifier_value,
                        is_primary = x.is_primary
                    })
                    .ToList()
            };
        }
        #endregion


        /// <summary>
        /// 新增 / 修改 Market
        /// 1. 校验输入
        /// 2. 新增或更新 WHS_MARKET
        /// 3. 保存 CONSIGNEE Party
        /// 4. 保存 NOTIFY Party
        /// 5. 同步双方 Identifier
        /// 6. 将 Party PK 写回 WHS_MARKET
        /// </summary>
        public async Task<SaveWhsMarketOutput> SaveWhsMarketAsync(SaveWhsMarketInput input)
        {
            if (input == null)
                throw new AppException("Input can not be null.");

            if (string.IsNullOrWhiteSpace(input.market))
                throw new AppException("Market can not be empty.");

            if (string.IsNullOrWhiteSpace(input.plant_id))
                throw new AppException("Plant ID can not be empty.");

            //if (string.IsNullOrWhiteSpace(input.shipping_mode))
            //    throw new AppException("Shipping Mode can not be empty.");

            if (string.IsNullOrWhiteSpace(input.port_of_discharge))
                throw new AppException("Port Of Discharge can not be empty.");

            if (string.IsNullOrWhiteSpace(input.destination))
                throw new AppException("Destination can not be empty.");

            WHS_MARKET entity;

            if (input.Id > 0)
            {
                entity = await _whsMarketRepository.FirstOrDefaultAsync(x => x.Id == input.Id);

                if (entity == null)
                    throw new AppException("Market does not exist.");

                // 修改时校验重复，排除自己
                await CheckDuplicateAsync(input, entity.pk);

                MapToEntity(input, entity);

                entity.LastModificationTime = Clock.Now;

                await _whsMarketRepository.UpdateAsync(entity);
            }
            else
            {
                await CheckDuplicateAsync(input, null);

                entity = new WHS_MARKET
                {
                    pk = Guid.NewGuid().ToString(),
                    CreationTime = Clock.Now
                };

                MapToEntity(input, entity);

                entity.Id = await _whsMarketRepository.InsertAndGetIdAsync(entity);
            }

            return new SaveWhsMarketOutput
            {
                Id = entity.Id,
                pk = entity.pk
            };
        }

        /// <summary>
        /// 删除 Market
        /// 这里建议做软删除：is_active = 0
        /// </summary>
        public async Task DeleteWhsMarketAsync(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
                throw new AppException("Market pk can not be empty.");

            var entity = await _whsMarketRepository.FirstOrDefaultAsync(x => x.pk == pk);

            if (entity == null)
                throw new AppException("Market does not exist.");

            var parties = await _whsMarketPartyRepository
                .GetAll()
                .Where(x => x.whs_market_pk == pk)
                .ToListAsync();

            var partyPks = parties
                .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                .Select(x => x.pk)
                .ToList();

            var identifiers = await _whsMarketPartyIdentifierRepository
                .GetAll()
                .Where(x => partyPks.Contains(x.market_party_pk))
                .ToListAsync();

            foreach (var identifier in identifiers)
            {
                identifier.is_active = 0;
                identifier.LastModificationTime = Clock.Now;

                await _whsMarketPartyIdentifierRepository.UpdateAsync(identifier);
            }

            foreach (var party in parties)
            {
                party.is_active = 0;
                party.LastModificationTime = Clock.Now;

                await _whsMarketPartyRepository.UpdateAsync(party);
            }

            entity.is_active = 0;
            entity.LastModificationTime = Clock.Now;

            await _whsMarketRepository.UpdateAsync(entity);
        }

        private void MapToEntity(SaveWhsMarketInput input, WHS_MARKET entity)
        {
            entity.is_active = input.is_active ?? 1;
            entity.market = input.market?.Trim();
            entity.plant_id = input.plant_id?.Trim();
            entity.shipping_mode = input.shipping_mode?.Trim();
            entity.port_code = input.port_code?.Trim();
            entity.port_of_discharge = input.port_of_discharge?.Trim();
            entity.port_of_discharge_name = input.port_of_discharge_name?.Trim();
            entity.destination = input.destination?.Trim();
            entity.destination_name = input.destination_name?.Trim();
            entity.market_type = input.market_type?.Trim();
            entity.so_market = input.so_market?.Trim();
            entity.consignee_code = input.consignee_code?.Trim();
            entity.notify_party_code = input.notify_party_code?.Trim();
            entity.remarks = input.remarks;
        }

        /// <summary>
        /// 重复校验
        /// 同一个 market + plant_id + shipping_mode + port_of_discharge + destination 不允许重复
        /// </summary>
        private async Task CheckDuplicateAsync(SaveWhsMarketInput input, string excludePk)
        {
            var market = input.market?.Trim();
            var plantId = input.plant_id?.Trim();

            var exists = await _whsMarketRepository
                .GetAllReadonly()
                .Where(x => x.is_active == 1)
                .Where(x => x.market == market)
                .Where(x => x.plant_id == plantId)
                .Where(x =>
                    string.IsNullOrWhiteSpace(excludePk)
                    || x.pk != excludePk)
                .AnyAsync();

            if (exists)
            {
                throw new AppException(
                    $"Market Group [{market}] with Plant ID [{plantId}] already exists.");
            }
        }

        /// <summary>
        /// Market 下拉选项
        /// </summary>
        /// <param name="query">搜索关键字</param>
        /// <returns></returns>
        public async Task<List<WhsMarketOptionOutput>> MarketOptions(string query)
        {
            var q = _whsMarketRepository.GetAllReadonly().Where(x => x.is_active == 1);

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
                    id = x.Id,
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

        /// <summary>
        /// Market 和 Plant 级联下拉
        /// </summary>
        public async Task<List<WhsMarketGroupOptionOutput>> MarketPlantOptions(string query)
        {
            var queryable = _whsMarketRepository.GetAllReadonly().Where(x => x.is_active == 1);

            if (!string.IsNullOrWhiteSpace(query))
            {
                var keyword = query.Trim();

                queryable = queryable.Where(x => (x.market != null && x.market.Contains(keyword))
                    || (x.plant_id != null && x.plant_id.Contains(keyword))
                    || (x.so_market != null && x.so_market.Contains(keyword))
                    || (x.shipping_mode != null && x.shipping_mode.Contains(keyword))
                    || (x.port_code != null && x.port_code.Contains(keyword))
                    || (x.port_of_discharge != null && x.port_of_discharge.Contains(keyword))
                    || (x.port_of_discharge_name != null && x.port_of_discharge_name.Contains(keyword))
                    || (x.destination != null && x.destination.Contains(keyword))
                    || (x.destination_name != null && x.destination_name.Contains(keyword)));
            }

            var rows = await queryable
                .OrderBy(x => x.market)
                .ThenBy(x => x.plant_id)
                .Select(x => new WhsMarketPlantOptionOutput
                {
                    id = x.Id,
                    pk = x.pk,
                    plant_id = x.plant_id,
                    market_group = x.market,
                    so_market = x.so_market,
                    shipping_mode = x.shipping_mode,
                    port_code = x.port_code,
                    port_of_discharge = x.port_of_discharge,
                    port_of_discharge_name = x.port_of_discharge_name,
                    destination = x.destination,
                    destination_name = x.destination_name
                })
                .ToListAsync();

            var marketGroups = rows
                .Where(x => !string.IsNullOrWhiteSpace(x.market_group))
                .GroupBy(x => x.market_group.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => new WhsMarketGroupOptionOutput
                {
                    market_group = group.Key,
                    market_list = SplitMarketCodes(group.Key),
                    plant_options = group
                        .GroupBy(x => new { x.pk, x.plant_id })
                        .Select(x => x.First())
                        .OrderBy(x => x.plant_id)
                        .ToList(),
                    // 汇总当前 Market Group 下所有 Plant 的 POD。
                    // 优先使用 port_of_discharge；
                    // port_of_discharge 为空时使用 port_of_discharge_name。
                    pod_list = group.SelectMany(x =>
                    {
                        var podValue = x.port_of_discharge;
                        return SplitPodValues(podValue);
                    })
                                .Where(x => !string.IsNullOrWhiteSpace(x))
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .OrderBy(x => x)
                                .ToList(),
                })
                .OrderBy(x => x.market_group)
                .ToList();

            //如果 query 搜索的是拆分后的 Market，
            //例如 FRAN，则只返回包含 FRAN 的 Market Group。
            if (!string.IsNullOrWhiteSpace(query))
            {
                var keyword = query.Trim();

                var matchedBySplitValues = marketGroups
                    .Where(x => x.market_list.Any(market => market.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                      || x.pod_list.Any(pod => pod.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (matchedBySplitValues.Any())
                {
                    marketGroups = matchedBySplitValues;
                }
            }

            return marketGroups;
        }

        #region Private Helper
        /// <summary>
        /// 拆分Market
        /// </summary>
        /// <param name="market"></param>
        /// <returns></returns>
        private static List<string> SplitMarketCodes(string market)
        {
            if (string.IsNullOrWhiteSpace(market))
                return new List<string>();

            return market
                .Split(
                    new[] { '/' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static List<string> SplitPodValues(string pod)
        {
            if (string.IsNullOrWhiteSpace(pod))
                return new List<string>();

            const string separatorPattern =
                @"\s*(?:"
                + @"/"          // 斜杠
                + @"|\\"
                + @"|\|"
                + @"|,"
                + @"|，"
                + @"|、"
                + @"|;"
                + @"|；"
                + @"|\r\n"
                + @"|\r"
                + @"|\n"
                + @"|\bOR\b"
                + @"|或"
                + @")\s*";

            return Regex
                .Split(
                    pod,
                    separatorPattern,
                    RegexOptions.IgnoreCase)
                .Select(NormalizeOptionValue)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// 清理下拉选项值。
        /// 合并连续空格，并移除首尾空格。
        /// </summary>
        private static string NormalizeOptionValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return Regex
                .Replace(value.Trim(), @"\s+", " ");
        }
        #endregion
    }
}
