using Abp.Dependency;
using Abp.ObjectMapping;
using Facade;
using Microsoft.EntityFrameworkCore;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
    /// <summary>
    /// 将第三方 OCR Booking JSON 映射为 eBooking WHS 订单输出。
    /// 负责用本地基础资料匹配识别出的地址和 Market，但不负责调用 OCR 服务或保存订单数据。
    /// </summary>
    public class WhsBookingRecognitionResponseHelper : ITransientDependency
    {
        private readonly IRepositoryService _repositoryService;
        private readonly IObjectMapper _objectMapper;

        public WhsBookingRecognitionResponseHelper(
            IRepositoryService repositoryService,
            IObjectMapper objectMapper)
        {
            _repositoryService = repositoryService;
            _objectMapper = objectMapper;
        }

        /// <summary>
        /// 解析 Booking 识别响应，并补全前端确认所需的订单资料。
        /// </summary>
        public async Task<WhsBookingFileRecognizeOutput> MapBookingRecognitionResponseAsync(
            string responseJson,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(responseJson))
            {
                throw new AppException("Booking recognition response can not be empty.");
            }

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            using var jsonDocument = JsonDocument.Parse(responseJson);

            var orderElements = GetThirdPartyOrderElements(jsonDocument.RootElement);

            if (!orderElements.Any())
            {
                return new WhsBookingFileRecognizeOutput
                {
                    orders = new List<EbookingWhsOrderDetailOutput>()
                };
            }

            // 先解析所有订单，再批量加载基础资料，避免每条订单重复查询。
            var parsedOrders = new List<ParsedBookingOrder>();

            foreach (var orderElement in orderElements)
            {
                var order = JsonSerializer.Deserialize<WhsBookingFileRecognizeParsedOrder>(
                    orderElement.GetRawText(),
                    jsonOptions);

                if (order == null)
                {
                    continue;
                }

                parsedOrders.Add(new ParsedBookingOrder
                {
                    Order = order,
                    Shipper = ReadThirdPartyAddress(orderElement, "shipper", jsonOptions),
                    Consignee = ReadThirdPartyAddress(orderElement, "consignee", jsonOptions),
                    Others = ReadThirdPartyAddress(orderElement, "others", jsonOptions),
                    Market = ReadThirdPartyMarket(orderElement, jsonOptions)
                });
            }

            var organizationDictionary = await GetOrganizationDictionary(parsedOrders, cancellationToken);
            var whsMarketDictionary = await GetWhsMarketDictionary(parsedOrders, cancellationToken);

            foreach (var parsedOrder in parsedOrders)
            {
                parsedOrder.Order.shipper = await ResolveBookingAddress(parsedOrder.Shipper, organizationDictionary);
                parsedOrder.Order.consignee = await ResolveBookingAddress(parsedOrder.Consignee, organizationDictionary);
                parsedOrder.Order.notify_party = await ResolveBookingAddress(parsedOrder.Others, organizationDictionary);

                var resolvedMarket = ResolveBookingMarket(parsedOrder.Market, parsedOrder.Order, whsMarketDictionary);

                parsedOrder.Order.market = resolvedMarket;
                parsedOrder.Order.wso_market = resolvedMarket.market;
                parsedOrder.Order.wso_market_pk = resolvedMarket.pk;
                parsedOrder.Order.item_list ??= new List<EbookingWhsOrderItemDtoOutput>();

                foreach (var item in parsedOrder.Order.item_list)
                {
                    if (!string.IsNullOrWhiteSpace(resolvedMarket.pk))
                    {
                        item.woi_market_pk = resolvedMarket.pk;
                        item.woi_market = resolvedMarket.market;
                    }
                    else
                    {
                        item.woi_market_pk = null;

                        if (string.IsNullOrWhiteSpace(item.woi_market))
                        {
                            item.woi_market = resolvedMarket.market;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(item.woi_plant_id))
                    {
                        item.woi_plant_id = resolvedMarket.plant_id;
                    }
                }

                parsedOrder.Order.wso_plant_id = resolvedMarket.plant_id;
            }

            return new WhsBookingFileRecognizeOutput
            {
                orders = parsedOrders
                    .Select(x => _objectMapper.Map<EbookingWhsOrderDetailOutput>(x.Order))
                    .ToList()
            };
        }

        private async Task<Dictionary<string, ORG_HEADER>> GetOrganizationDictionary(
            IEnumerable<ParsedBookingOrder> parsedOrders,
            CancellationToken cancellationToken)
        {
            var organizationNames = parsedOrders
                .SelectMany(x => new[]
                {
                    x.Shipper?.add_name,
                    x.Consignee?.add_name,
                    x.Others?.add_name
                })
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!organizationNames.Any())
            {
                return new Dictionary<string, ORG_HEADER>(StringComparer.OrdinalIgnoreCase);
            }

            var organizations = await _repositoryService.OrgHeaderRepository
                .GetAllReadonly()
                .Where(x =>
                    x.org_full_name != null
                    && organizationNames.Contains(x.org_full_name.Trim()))
                .ToListAsync(cancellationToken);

            return organizations
                .Where(x => !string.IsNullOrWhiteSpace(x.org_full_name))
                .GroupBy(
                    x => x.org_full_name.Trim(),
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    x => x.Key,
                    x => x.First(),
                    StringComparer.OrdinalIgnoreCase);
        }

        private async Task<Dictionary<string, WHS_MARKET>> GetWhsMarketDictionary(
            IEnumerable<ParsedBookingOrder> parsedOrders,
            CancellationToken cancellationToken)
        {
            var whsMarketCodes = parsedOrders
                .Select(x => GetBookingMarketCode(x.Market, x.Order))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(NormalizeBookingMarketCode)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!whsMarketCodes.Any())
            {
                return new Dictionary<string, WHS_MARKET>(StringComparer.OrdinalIgnoreCase);
            }

            var whsMarketList = await _repositoryService.WhsMarketRepository
                .GetAllReadonly()
                .Where(x =>
                    x.market != null
                    && whsMarketCodes.Contains(x.market.Trim().ToUpper()))
                .ToListAsync(cancellationToken);

            return whsMarketList
                .Where(x => !string.IsNullOrWhiteSpace(x.market))
                .GroupBy(
                    x => NormalizeBookingMarketCode(x.market),
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    x => x.Key,
                    x => x.First(),
                    StringComparer.OrdinalIgnoreCase);
        }

        private static List<JsonElement> GetThirdPartyOrderElements(JsonElement rootElement)
        {
            var result = new List<JsonElement>();

            if (rootElement.ValueKind == JsonValueKind.Object)
            {
                AddOrdersFromWrapper(rootElement, result);
                return result;
            }

            if (rootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var wrapperElement in rootElement.EnumerateArray())
                {
                    AddOrdersFromWrapper(wrapperElement, result);
                }

                return result;
            }

            throw new AppException("Booking recognition service returned an unsupported JSON structure.");
        }

        private static void AddOrdersFromWrapper(JsonElement wrapperElement, List<JsonElement> result)
        {
            if (wrapperElement.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            if (!wrapperElement.TryGetProperty("orders", out var ordersElement))
            {
                return;
            }

            if (ordersElement.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            foreach (var orderElement in ordersElement.EnumerateArray())
            {
                result.Add(orderElement);
            }
        }

        private static ThirdPartyBookingAddressDto ReadThirdPartyAddress(
            JsonElement orderElement,
            string propertyName,
            JsonSerializerOptions jsonOptions)
        {
            if (!orderElement.TryGetProperty(propertyName, out var addressElement))
            {
                return null;
            }

            if (addressElement.ValueKind == JsonValueKind.Null || addressElement.ValueKind == JsonValueKind.Undefined)
            {
                return null;
            }

            return JsonSerializer.Deserialize<ThirdPartyBookingAddressDto>(
                addressElement.GetRawText(),
                jsonOptions);
        }

        private static ThirdPartyBookingMarketDto ReadThirdPartyMarket(
            JsonElement orderElement,
            JsonSerializerOptions jsonOptions)
        {
            if (!orderElement.TryGetProperty("market", out var marketElement))
            {
                return null;
            }

            if (marketElement.ValueKind == JsonValueKind.Null || marketElement.ValueKind == JsonValueKind.Undefined)
            {
                return null;
            }

            return JsonSerializer.Deserialize<ThirdPartyBookingMarketDto>(
                marketElement.GetRawText(),
                jsonOptions);
        }

        private async Task<AddJobAddressDtoOutput> ResolveBookingAddress(
            ThirdPartyBookingAddressDto source,
            IReadOnlyDictionary<string, ORG_HEADER> organizationDictionary)
        {
            if (source == null)
            {
                return new AddJobAddressDtoOutput();
            }

            var organizationName = source.add_name?.Trim();

            if (!string.IsNullOrWhiteSpace(organizationName)
                && organizationDictionary.TryGetValue(organizationName, out var organization))
            {
                var matchedAddress = await MapOrganizationToAddress(organization);
                matchedAddress.add_address_name ??= source.add_name;
                matchedAddress.add_address_code ??= source.add_address_code;
                matchedAddress.add_address ??= source.add_address_desc;
                matchedAddress.add_contact ??= source.add_contact;
                matchedAddress.add_email ??= source.add_email;
                matchedAddress.add_phone ??= source.add_tel;
                matchedAddress.add_gov_reg_num ??= source.add_tax_no;
                return matchedAddress;
            }

            return MapThirdPartyAddress(source);
        }

        private static WhsMarketDtoOutput ResolveBookingMarket(
            ThirdPartyBookingMarketDto source,
            WhsBookingFileRecognizeParsedOrder order,
            IReadOnlyDictionary<string, WHS_MARKET> whsMarketDictionary)
        {
            var normalizedMarketCode = NormalizeBookingMarketCode(GetBookingMarketCode(source, order));

            if (!string.IsNullOrWhiteSpace(normalizedMarketCode)
                && whsMarketDictionary.TryGetValue(normalizedMarketCode, out var whsMarket))
            {
                return MapWhsMarketToInput(whsMarket, source);
            }

            return MapThirdPartyMarketToInput(source, order);
        }

        private static WhsMarketDtoOutput MapThirdPartyMarketToInput(
            ThirdPartyBookingMarketDto source,
            WhsBookingFileRecognizeParsedOrder order)
        {
            var existingMarket = order?.market;

            return new WhsMarketDtoOutput
            {
                Id = 0,
                pk = null,
                market = FirstNotEmpty(source?.market, existingMarket?.market, order?.wso_market),
                plant_id = FirstNotEmpty(source?.plant_id, existingMarket?.plant_id),
                shipping_mode = FirstNotEmpty(source?.shipping_mode, existingMarket?.shipping_mode),
                port_code = FirstNotEmpty(source?.port_code, existingMarket?.port_code),
                port_of_discharge = FirstNotEmpty(
                    source?.port_of_discharge,
                    existingMarket?.port_of_discharge,
                    order?.wso_discharge_port_name),
                destination = FirstNotEmpty(
                    source?.destination,
                    existingMarket?.destination,
                    order?.wso_destination_name)
            };
        }

        private static WhsMarketDtoOutput MapWhsMarketToInput(
            WHS_MARKET whsMarket,
            ThirdPartyBookingMarketDto source)
        {
            if (whsMarket == null)
            {
                return new WhsMarketDtoOutput();
            }

            return new WhsMarketDtoOutput
            {
                Id = whsMarket.Id,
                pk = whsMarket.pk,
                market = UseDatabaseOrThirdPartyValue(whsMarket.market, source?.market),
                plant_id = UseDatabaseOrThirdPartyValue(whsMarket.plant_id, source?.plant_id),
                shipping_mode = UseDatabaseOrThirdPartyValue(whsMarket.shipping_mode, source?.shipping_mode),
                port_code = UseDatabaseOrThirdPartyValue(whsMarket.port_code, source?.port_code),
                port_of_discharge = UseDatabaseOrThirdPartyValue(whsMarket.port_of_discharge, source?.port_of_discharge),
                destination = UseDatabaseOrThirdPartyValue(whsMarket.destination, source?.destination)
            };
        }

        private static string GetBookingMarketCode(
            ThirdPartyBookingMarketDto source,
            WhsBookingFileRecognizeParsedOrder order)
        {
            if (!string.IsNullOrWhiteSpace(source?.market))
            {
                return source.market.Trim();
            }

            if (!string.IsNullOrWhiteSpace(order?.wso_market))
            {
                return order.wso_market.Trim();
            }

            var itemMarket = order?.item_list?
                .Select(x => x.woi_market)
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));

            return itemMarket?.Trim();
        }

        private static string NormalizeBookingMarketCode(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim().ToUpperInvariant();
        }

        private static AddJobAddressDtoOutput MapThirdPartyAddress(ThirdPartyBookingAddressDto source)
        {
            if (source == null)
            {
                return new AddJobAddressDtoOutput();
            }

            return new AddJobAddressDtoOutput
            {
                add_address_name = source.add_name?.Trim(),
                add_address_code = source.add_address_code?.Trim(),
                add_address = source.add_address_desc?.Trim(),
                add_contact = source.add_contact?.Trim(),
                add_email = source.add_email?.Trim(),
                add_phone = source.add_tel?.Trim(),
                add_gov_reg_num = source.add_tax_no?.Trim()
            };
        }

        private async Task<AddJobAddressDtoOutput> MapOrganizationToAddress(ORG_HEADER organization)
        {
            if (organization == null)
            {
                return new AddJobAddressDtoOutput();
            }

            var orgAddress = await _repositoryService.OrgAddressRepository.GetAllReadonly()
                .Where(x => x.is_active == 1)
                .Where(x => x.org_header == organization.pk)
                .FirstOrDefaultAsync();

            return new AddJobAddressDtoOutput
            {
                add_address_name = organization.org_full_name,
                add_address_code = organization.org_code,
                add_address = orgAddress?.address1,
                add_contact = orgAddress?.phone,
                add_email = orgAddress?.email,
                add_phone = orgAddress?.phone,
                add_mobile = orgAddress?.mobile,
                add_fax = orgAddress?.fax,
                add_city = orgAddress?.city,
                add_postal_code = orgAddress?.postal_code,
                add_state = orgAddress?.state,
                add_country_code = orgAddress?.country_code
            };
        }

        private static string UseDatabaseOrThirdPartyValue(string databaseValue, string thirdPartyValue)
        {
            return !string.IsNullOrWhiteSpace(databaseValue)
                ? databaseValue.Trim()
                : thirdPartyValue?.Trim();
        }

        private static string FirstNotEmpty(params string[] values)
        {
            return values?
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
                ?.Trim();
        }

        private sealed class ThirdPartyBookingAddressDto
        {
            public string add_name { get; set; }

            public string add_address_code { get; set; }

            public string add_address_desc { get; set; }

            public string add_contact { get; set; }

            public string add_email { get; set; }

            public string add_tel { get; set; }

            public string add_tax_no { get; set; }
        }

        private sealed class ParsedBookingOrder
        {
            public WhsBookingFileRecognizeParsedOrder Order { get; set; }

            public ThirdPartyBookingAddressDto Shipper { get; set; }

            public ThirdPartyBookingAddressDto Consignee { get; set; }

            public ThirdPartyBookingAddressDto Others { get; set; }

            public ThirdPartyBookingMarketDto Market { get; set; }
        }

        private sealed class ThirdPartyBookingMarketDto
        {
            public string market { get; set; }

            public string plant_id { get; set; }

            public string port_of_discharge { get; set; }

            public string destination { get; set; }

            public string shipping_mode { get; set; }

            public string port_code { get; set; }
        }

        public class WhsBookingFileRecognizeParsedOrder : EbookingWhsOrderDtoOutput
        {
            public List<EbookingWhsOrderItemDtoOutput> item_list { get; set; } = new List<EbookingWhsOrderItemDtoOutput>();
            public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
            public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
            public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
            public WhsMarketDtoOutput market { get; set; } = new WhsMarketDtoOutput();

            public string wso_plant_id { get; set; }
        }
    }
}
