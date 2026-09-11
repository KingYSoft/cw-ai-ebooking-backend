using Abp.Dependency;
using Facade;
using Microsoft.EntityFrameworkCore;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.DomainService.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder
{
    /// <summary>
    /// WHS SO Number 生成辅助类。
    /// 负责 Shipper 与 Vendor 映射、编号格式、旧编号解析和序号计算，不负责保存订单。
    /// </summary>
    public class WhsSoNumberGenerateHelper : ITransientDependency
    {
        /// <summary>
        /// 当前 WHS SO Number 固定使用 SOVCC 前缀。
        /// </summary>
        private const string WhsSoNumberPrefix = "SOVCC";
        private const string WhsSoNumberTypePrefix = "SO";
        /// <summary>
        /// TRADE/DI 当前固定使用 T。
        /// </summary>
        private const string DefaultTradeDi = "T";

        /// <summary>
        /// 临时 SO Number 固定使用 WBVCC 前缀，每天最多生成 9999 个编号。
        /// </summary>
        private const string TemporarySoNumberPrefix = "WBVCC";
        private const string TemporarySoNumberTypePrefix = "WB";
        private const int TemporarySoNumberMaxSequence = 9999;

        private static readonly Dictionary<string, string> ShipperVendorCodeMapping = new(StringComparer.OrdinalIgnoreCase)
        {
            { "FIRANIHPH", "FU" },
            { "FANINTSGN", "MHF" },
            { "GFTUNIHPH", "GFT" },
            { "BRAOFJHYN", "JC" },
            { "QPENTEPLY", "QP" },
            { "SKYDRAHPH", "SDV" },
            { "VIEBAOSGN", "PLT" },
            { "GYUANTDAD", "YT" },
            { "DAICATHPH", "ET" },
            { "FOOYINSGN", "FY" },
            { "FANTECHYN", "MHG" },
            { "BILMAXDAD", "BM" },
            { "GREHONXNG", "GH" },
            { "UKWONGBNH", "UKW" },
            { "TSUTATHPH", "TST" },
        };

        private readonly IRepositoryService _repositoryService;

        public WhsSoNumberGenerateHelper(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        /// <summary>
        /// 生成新的 WHS SO Number。
        /// 格式：
        /// SO{WarehouseCode}-{Vendor}T{yyMM}{Market}-{Sequence}
        /// </summary>
        public async Task<string> GenerateAsync(string marketCode, string shipperCode, string warehouseCode, string excludePk = null)
        {
            #region Warehouse Prefix

            var prefix = GetWhsSoNumberPrefix(warehouseCode);

            #endregion

            #region Vendor

            var vendorCode = GetVendorCodeByShipperCode(shipperCode);

            if (string.IsNullOrWhiteSpace(vendorCode))
            {
                throw new AppException($"Shipper Code [{shipperCode}] is not configured with Vendor Code mapping, preventing the generation of SO Number");
            }

            #endregion

            #region Market

            var market =
                await GetMarketSoPrefixAsync(marketCode);

            if (string.IsNullOrWhiteSpace(market))
            {
                throw new AppException("Market can not be empty when generate SO Number.");
            }

            #endregion

            var yyMM = DateTime.Now.ToString("yyMM");

            var soNumberBody = $"{vendorCode}{DefaultTradeDi}{yyMM}{market}";

            var sequence = await GetNextSequenceAsync(yyMM, market, excludePk);

            return $"{prefix}-{soNumberBody}-{sequence:00}";
        }

        /// <summary>
        /// 生成当月临时 SO Number。
        /// 格式：WB{WarehouseCode}-yyyyMM0001
        /// 例如：WBVCC-2026090001
        /// 同一个月内序号依次递增，每月重新从 0001 开始。
        /// </summary>
        public async Task<string> GenerateTemporaryAsync(string warehouseCode, string excludePk = null)
        {
            var prefix = GetTemporarySoNumberPrefix(warehouseCode);

            var generationDate = DateTime.Now;

            // 例如：WBVCC-202609
            var searchPrefix = $"{prefix}-{generationDate:yyyyMM}";

            var query = _repositoryService
                .EbookingWhsOrderRepository
                .GetAllReadonly()
                .Where(x =>
                    x.wso_temp_number != null &&
                    x.wso_temp_number != "" &&
                    x.wso_temp_number.StartsWith(searchPrefix));

            // 修改订单时排除当前订单
            if (!string.IsNullOrWhiteSpace(excludePk))
            {
                query = query.Where(x => x.pk != excludePk);
            }

            var existingNumbers = await query
                .Select(x => x.wso_temp_number)
                .ToListAsync();

            return BuildTemporarySoNumber(
                prefix,
                generationDate,
                existingNumbers);
        }


        /// <summary>
        /// 根据指定月份及已有号码计算下一个临时 SO Number。
        /// 格式：WB{WarehouseCode}-yyyyMM0001。
        /// 其他月份或者格式不正确的号码不参与序号计算。
        /// </summary>
        internal static string BuildTemporarySoNumber(string temporaryPrefix, DateTime generationDate, IEnumerable<string> existingNumbers)
        {
            if (string.IsNullOrWhiteSpace(temporaryPrefix))
            {
                throw new AppException(
                    "Temporary SO Number prefix can not be empty.");
            }

            // 例如：WBVCC-202609
            var numberPrefix =
                $"{temporaryPrefix.Trim().ToUpperInvariant()}-{generationDate:yyyyMM}";

            // 前缀长度 + 后面4位流水号
            var expectedLength = numberPrefix.Length + 4;

            var maxSequence = 0;

            foreach (var originalNumber in
                     existingNumbers ?? Enumerable.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(originalNumber))
                {
                    continue;
                }

                var number = originalNumber.Trim();

                // 例如 WBVCC-2026090001
                if (number.Length != expectedLength)
                {
                    continue;
                }

                if (!number.StartsWith(
                        numberPrefix,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var sequenceText =
                    number.Substring(numberPrefix.Length, 4);

                if (!int.TryParse(sequenceText, out var sequence))
                {
                    continue;
                }

                if (sequence <= 0 ||
                    sequence > TemporarySoNumberMaxSequence)
                {
                    continue;
                }

                maxSequence = Math.Max(maxSequence, sequence);
            }

            if (maxSequence >= TemporarySoNumberMaxSequence)
            {
                throw new AppException(
                    $"The temporary SO Number sequence for " +
                    $"[{generationDate:yyyyMM}] has reached its limit: " +
                    $"{TemporarySoNumberMaxSequence:0000}.");
            }

            return $"{numberPrefix}{maxSequence + 1:0000}";
        }

        /// <summary>
        /// Market 或对应 Vendor 发生变化时重新生成编号，否则保留当前编号。
        /// </summary>
        public async Task<string> RegenerateIfRequiredAsync(string currentSoNumber, string marketCode, string shipperCode, string warehouseCode, string excludePk = null)
        {
            //var isChanged = await IsMarketOrVendorChangedAsync(currentSoNumber, marketCode, shipperCode);

            var isChanged = await IsMarketChangedAsync(currentSoNumber, marketCode);

            if (!isChanged)
            {
                return currentSoNumber;
            }

            return await GenerateAsync(marketCode, shipperCode, warehouseCode, excludePk);
        }

        private static string GetVendorCodeByShipperCode(string shipperCode)
        {
            if (string.IsNullOrWhiteSpace(shipperCode))
            {
                return string.Empty;
            }

            return ShipperVendorCodeMapping.TryGetValue(shipperCode.Trim(), out var vendorCode)
                ? vendorCode
                : string.Empty;
        }

        /// <summary>
        /// 查询相同编号主体的现有记录；更新订单时排除当前订单，避免自身占用序号。
        /// </summary>
        private async Task<int> GetNextSequenceAsync(string yyMM, string market, string excludePk)
        {
            if (string.IsNullOrWhiteSpace(yyMM))
            {
                return 1;
            }

            if (string.IsNullOrWhiteSpace(market))
            {
                return 1;
            }

            yyMM = NormalizeSoNumberSegment(yyMM);
            market = NormalizeSoNumberSegment(market);

            var marketKey = $"{yyMM}{market}";

            var numbers = await _repositoryService
                .WhsOrderRepository
                .GetAllReadonly()
                .Where(x => !string.IsNullOrWhiteSpace(x.wso_consign_no) && (string.IsNullOrWhiteSpace(excludePk) || x.pk != excludePk))
                .Select(x => x.wso_consign_no)
                .ToListAsync();

            var maxSequence = 0;

            foreach (var number in numbers)
            {
                if (string.IsNullOrWhiteSpace(number))
                {
                    continue;
                }

                var parts = number.Split('-', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 3)
                {
                    continue;
                }

                var body = parts[1];
                // Sequence
                var sequenceText = parts[2];

                if (!body.EndsWith(marketKey, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }


                if (int.TryParse(sequenceText, out var sequence))
                {
                    maxSequence = Math.Max(maxSequence, sequence);
                }
            }


            return maxSequence + 1;
        }
        private static string NormalizeSoNumberSegment(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim().Replace(" ", "").ToUpperInvariant();
        }

        /// <summary>
        /// 根据业务 Market 获取 SO Number 使用的 Market Prefix。
        /// 例如：
        /// BENE -> EU
        /// FRAN -> EU
        /// </summary>
        private async Task<string> GetMarketSoPrefixAsync(string market)
        {
            if (string.IsNullOrWhiteSpace(market))
            {
                throw new AppException("Market can not be empty.");
            }

            var normalizedMarket = market.Trim();

            var marketInfo = await _repositoryService
                .WhsMarketRepository
                .GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.is_active == 1 &&
                    x.market == normalizedMarket);

            if (marketInfo == null)
            {
                throw new AppException(
                    $"Market [{normalizedMarket}] data not found.");
            }

            if (string.IsNullOrWhiteSpace(marketInfo.so_market))
            {
                throw new AppException(
                    $"Market [{normalizedMarket}] SO Market is not configured.");
            }

            return NormalizeSoNumberSegment(marketInfo.so_market);
        }

        private static bool IsMarketOrVendorChanged(
            string currentSoNumber,
            string marketCode,
            string shipperCode)
        {
            var newMarket = NormalizeSoNumberSegment(marketCode);

            if (string.IsNullOrWhiteSpace(newMarket))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(currentSoNumber))
            {
                return true;
            }

            var vendorCode = GetVendorCodeByShipperCode(shipperCode);

            if (string.IsNullOrWhiteSpace(vendorCode))
            {
                return true;
            }

            var oldMarket = TryGetMarketFromSoNumber(currentSoNumber);

            if (string.IsNullOrWhiteSpace(oldMarket))
            {
                return true;
            }

            return !string.Equals(oldMarket, newMarket, StringComparison.OrdinalIgnoreCase);
        }

        private async Task<bool> IsMarketOrVendorChangedAsync(string currentSoNumber, string marketCode, string shipperCode)
        {
            // 查询 WHS_MARKET 后得到 so_market，比如 EU
            var newMarket = await GetMarketSoPrefixAsync(marketCode);

            if (string.IsNullOrWhiteSpace(newMarket))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(currentSoNumber))
            {
                return true;
            }

            var vendorCode = GetVendorCodeByShipperCode(shipperCode);

            if (string.IsNullOrWhiteSpace(vendorCode))
            {
                return true;
            }

            // 旧 SO Number 里面已经存的是 SO Market，
            // 所以这里直接从号码里面解析即可，不需要再查 WHS_MARKET。
            var oldMarket = TryGetMarketFromSoNumber(currentSoNumber);

            if (string.IsNullOrWhiteSpace(oldMarket))
            {
                return true;
            }

            return !string.Equals(
                oldMarket,
                newMarket,
                StringComparison.OrdinalIgnoreCase);
        }

        private static string GetWhsSoNumberPrefix(string warehouseCode)
        {
            warehouseCode =
                NormalizeSoNumberSegment(warehouseCode);

            if (string.IsNullOrWhiteSpace(warehouseCode))
            {
                throw new AppException(
                    "Warehouse Code can not be empty when generate SO Number.");
            }

            return $"{WhsSoNumberTypePrefix}{warehouseCode}";
        }

        private static string GetTemporarySoNumberPrefix(string warehouseCode)
        {
            warehouseCode = NormalizeSoNumberSegment(warehouseCode);

            if (string.IsNullOrWhiteSpace(warehouseCode))
            {
                throw new AppException("Warehouse Code can not be empty when generate temporary SO Number.");
            }

            return $"{TemporarySoNumberTypePrefix}{warehouseCode}";
        }

        private async Task<bool> IsMarketChangedAsync(string currentSoNumber, string marketCode)
        {
            var newMarket = await GetMarketSoPrefixAsync(marketCode);

            if (string.IsNullOrWhiteSpace(newMarket))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(currentSoNumber))
            {
                return true;
            }

            var oldMarket = TryGetMarketFromSoNumber(currentSoNumber);

            if (string.IsNullOrWhiteSpace(oldMarket))
            {
                return true;
            }

            return !string.Equals(oldMarket, newMarket, StringComparison.OrdinalIgnoreCase);
        }

        //private static string TryGetMarketFromSoNumber(string soNumber, string vendorCode)
        //{
        //    if (string.IsNullOrWhiteSpace(soNumber)
        //        || string.IsNullOrWhiteSpace(vendorCode))
        //    {
        //        return string.Empty;
        //    }

        //    var parts = soNumber.Split(
        //        '-',
        //        StringSplitOptions.RemoveEmptyEntries);

        //    if (parts.Length < 3)
        //    {
        //        return string.Empty;
        //    }

        //    var body = parts[1];

        //    if (!body.StartsWith(
        //            vendorCode,
        //            StringComparison.OrdinalIgnoreCase))
        //    {
        //        return string.Empty;
        //    }

        //    var marketStartIndex =
        //        vendorCode.Length
        //        + DefaultTradeDi.Length
        //        + 4;

        //    if (body.Length <= marketStartIndex)
        //    {
        //        return string.Empty;
        //    }

        //    var oldMarket = body.Substring(marketStartIndex);

        //    return NormalizeSoNumberSegment(oldMarket);
        //}

        private static string TryGetMarketFromSoNumber(string soNumber)
        {
            if (string.IsNullOrWhiteSpace(soNumber))
            {
                return string.Empty;
            }

            var parts = soNumber.Split('-', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
            {
                return string.Empty;
            }

            var body = parts[1];

            for (var i = 0; i <= body.Length - 4; i++)
            {
                var temp = body.Substring(i, 4);

                if (int.TryParse(temp, out _))
                {
                    var market = body.Substring(i + 4);

                    return NormalizeSoNumberSegment(market);
                }
            }

            return string.Empty;
        }

    }
}
