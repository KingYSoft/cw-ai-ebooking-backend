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
               //{ "TSUTATHPH", "TST" },
            { "TSUTATTHO", "TST" },
            { "MUSTOYHYN", "MUV" },
        };

        private readonly IRepositoryService _repositoryService;

        public WhsSoNumberGenerateHelper(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        /// <summary>
        /// 生成正式 WHS SO Number。
        ///
        /// 格式：
        /// SO{WarehouseCode}-{VendorCode}{TradeDi}{yyMM}{SoMarket}-{PlantID}-{Sequence}
        ///
        /// 例如：
        /// SOVCC-GFTT2609NORD-EU-01
        /// SOVCC-QPT2609NORD-EU-02
        /// SOVCC-GFTT2609NORD-VN-01
        ///
        /// Sequence 维度：
        /// yyMM + SoMarket + PlantID
        ///
        /// SoMarket / PlantID 均根据 WHS_MARKET.pk 查询，
        /// 不使用前端传入值。
        /// </summary>
        public async Task<string> GenerateAsync(
      string marketPk,
      string shipperCode,
      string warehouseCode,
      string excludePk = null)
        {
            var prefix =
                GetWhsSoNumberPrefix(
                    warehouseCode);

            var vendorCode =
                GetVendorCodeByShipperCode(
                    shipperCode);

            if (string.IsNullOrWhiteSpace(
                    vendorCode))
            {
                throw new AppException(
                    $"Shipper Code [{shipperCode}] is not configured " +
                    $"with Vendor Code mapping, preventing the generation of SO Number.");
            }

            vendorCode =
                NormalizeSoNumberSegment(
                    vendorCode);

            var marketInfo =
                await GetMarketSoNumberInfoAsync(
                    marketPk);

            var soMarket =
                marketInfo.SoMarket;

            var plantId =
                marketInfo.PlantId;

            var yyMM =
                DateTime.Now.ToString("yyMM");

            var sequence =
                await GetNextSequenceAsync(
                    yyMM,
                    soMarket,
                    plantId,
                    excludePk);

            var soNumberBody =
                $"{vendorCode}{DefaultTradeDi}{yyMM}{soMarket}";

            return
                $"{prefix}-{soNumberBody}-{plantId}-{sequence:00}";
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
        public async Task<string> RegenerateIfRequiredAsync(
          string currentSoNumber,
          string marketPk,
          string shipperCode,
          string warehouseCode,
          string excludePk = null)
        {
            var isChanged =
                await IsSoNumberKeyChangedAsync(
                    currentSoNumber,
                    marketPk);

            if (!isChanged)
            {
                return currentSoNumber;
            }

            return await GenerateAsync(
                marketPk,
                shipperCode,
                warehouseCode,
                excludePk);
        }

        private async Task<bool> IsSoNumberKeyChangedAsync(
    string currentSoNumber,
    string marketPk)
        {
            if (string.IsNullOrWhiteSpace(
                    currentSoNumber))
            {
                return true;
            }

            var marketInfo =
                await GetMarketSoNumberInfoAsync(
                    marketPk);

            var newSoMarket =
                marketInfo.SoMarket;

            var newPlantId =
                marketInfo.PlantId;

            if (!TryParseWhsSoNumberKey(
                    currentSoNumber,
                    out var oldSoMarket,
                    out var oldPlantId))
            {
                /*
                 * 旧格式例如：
                 *
                 * SOVCC-GFTT2609NORD-01
                 *
                 * 没有 PlantID，
                 * 按新格式需要重新生成。
                 */
                return true;
            }

            if (!string.Equals(
                    oldSoMarket,
                    newSoMarket,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (!string.Equals(
                    oldPlantId,
                    newPlantId,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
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
        /// 获取正式 SO Number 下一流水号。
        ///
        /// Sequence 分组条件：
        /// yyMM + SoMarket + PlantID
        ///
        /// 注意：
        /// Vendor 不参与流水分组；
        /// Warehouse 不参与流水分组。
        ///
        /// 例如：
        ///
        /// 2609 + NORD + EU
        /// 01 / 02 / 03
        ///
        /// 2609 + NORD + VN
        /// 01 / 02 / 03
        /// </summary>
        private async Task<int> GetNextSequenceAsync(
            string yyMM,
            string soMarket,
            string plantId,
            string excludePk = null)
        {
            if (string.IsNullOrWhiteSpace(yyMM))
            {
                throw new AppException(
                    "SO yyMM cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(soMarket))
            {
                throw new AppException(
                    "SO Market cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(plantId))
            {
                throw new AppException(
                    "SO Plant ID cannot be empty.");
            }

            yyMM =
                NormalizeSoNumberSegment(yyMM);

            soMarket =
                NormalizeSoNumberSegment(soMarket);

            plantId =
                NormalizeSoNumberSegment(plantId);

            /*
             * EBooking Submit 后正式 SO 会同步进入 WHS_ORDER，
             * 所以继续从 WhsOrderRepository 计算正式流水。
             *
             * 这样 WMS 和 EBooking 使用同一套 Sequence。
             */
            var numbers =
                await _repositoryService
                    .WhsOrderRepository
                    .GetAllReadonly()
                    .Where(x =>
                        !string.IsNullOrWhiteSpace(
                            x.wso_consign_no)
                        &&
                        (
                            string.IsNullOrWhiteSpace(excludePk)
                            ||
                            x.pk != excludePk
                        ))
                    .Select(x =>
                        x.wso_consign_no)
                    .ToListAsync();

            var maxSequence = 0;

            foreach (var originalNumber in numbers)
            {
                if (string.IsNullOrWhiteSpace(
                        originalNumber))
                {
                    continue;
                }

                /*
                 * 新格式：
                 *
                 * SOVCC-GFTT2609NORD-EU-01
                 *
                 * Split 后：
                 *
                 * parts[0] = SOVCC
                 * parts[1] = GFTT2609NORD
                 * parts[2] = EU
                 * parts[3] = 01
                 */

                var parts =
                    originalNumber
                        .Trim()
                        .ToUpperInvariant()
                        .Split(
                            '-',
                            StringSplitOptions.RemoveEmptyEntries);

                /*
                 * 旧格式：
                 *
                 * SOVCC-GFTT2609NORD-01
                 *
                 * 只有 3 段。
                 *
                 * 旧格式不参与新的
                 * yyMM + SoMarket + PlantID 流水。
                 */
                if (parts.Length < 4)
                {
                    continue;
                }

                var body =
                    NormalizeSoNumberSegment(
                        parts[1]);

                var existingPlantId =
                    NormalizeSoNumberSegment(
                        parts[^2]);

                var sequenceText =
                    parts[^1];

                #region Plant ID

                if (!string.Equals(
                        existingPlantId,
                        plantId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                #endregion

                #region YYMM + SO Market

                var marketKey =
                    $"{yyMM}{soMarket}";

                if (!body.EndsWith(
                        marketKey,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                #endregion

                #region Sequence

                if (!int.TryParse(
                        sequenceText,
                        out var sequence))
                {
                    continue;
                }

                maxSequence =
                    Math.Max(
                        maxSequence,
                        sequence);

                #endregion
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
        /// 根据 WHS Market PK 获取
        /// SO Number 所需的 SoMarket 和 PlantID。
        /// </summary>
        private async Task<(string SoMarket, string PlantId)>
            GetMarketSoNumberInfoAsync(
                string marketPk)
        {
            if (string.IsNullOrWhiteSpace(marketPk))
            {
                throw new AppException(
                    "Market PK can not be empty.");
            }

            marketPk = marketPk.Trim();

            var marketInfo =
                await _repositoryService
                    .WhsMarketRepository
                    .GetAllReadonly()
                    .FirstOrDefaultAsync(x =>
                        x.is_active == 1 &&
                        x.pk == marketPk);

            if (marketInfo == null)
            {
                throw new AppException(
                    $"Market data not found. " +
                    $"Market PK: [{marketPk}].");
            }

            var soMarket =
                NormalizeSoNumberSegment(
                    marketInfo.so_market);

            if (string.IsNullOrWhiteSpace(soMarket))
            {
                throw new AppException(
                    $"Market [{marketInfo.market}] " +
                    $"SO Market is not configured.");
            }

            var plantId =
                NormalizeSoNumberSegment(
                    marketInfo.plant_id);

            if (string.IsNullOrWhiteSpace(plantId))
            {
                throw new AppException(
                    $"Market [{marketInfo.market}] " +
                    $"Plant ID is not configured.");
            }

            return (
                soMarket,
                plantId
            );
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

        private static bool TryParseWhsSoNumberKey(string soNumber,out string soMarket,out string plantId)
        {
            soMarket = string.Empty;
            plantId = string.Empty;

            if (string.IsNullOrWhiteSpace(
                    soNumber))
            {
                return false;
            }

            var parts =
                soNumber
                    .Trim()
                    .ToUpperInvariant()
                    .Split('-',StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 4)
            {
                return false;
            }

            var body =NormalizeSoNumberSegment(parts[1]);

            plantId = NormalizeSoNumberSegment( parts[^2]);

            if (string.IsNullOrWhiteSpace( plantId))
            {
                return false;
            }

            /*
             * 最后一段必须是 Sequence。
             */
            if (!int.TryParse(parts[^1],out _))
            {
                return false;
            }
 
            var yearMonthIndex = -1;

            for (var i = 0;i <= body.Length - 4;i++)
            {
                var temp =
                    body.Substring(
                        i,
                        4);

                if (int.TryParse(
                        temp,
                        out _))
                {
                    yearMonthIndex = i;
                    break;
                }
            }

            if (yearMonthIndex < 0)
            {
                return false;
            }

            var marketStartIndex =
                yearMonthIndex + 4;

            if (body.Length <= marketStartIndex)
            {
                return false;
            }

            soMarket =
                NormalizeSoNumberSegment(
                    body.Substring(
                        marketStartIndex));

            return
                !string.IsNullOrWhiteSpace(
                    soMarket);
        }
    }
}
