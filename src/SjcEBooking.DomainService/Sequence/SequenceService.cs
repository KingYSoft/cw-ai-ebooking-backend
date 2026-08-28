using Abp.Domain.Uow;
using Abp.Timing;
using Dapper;
using Facade;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Share.App;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace SjcEBooking.DomainService.Sequence
{
    public class SequenceService : SjcEBookingDomainServiceBase, ISequenceService
    {
        private const string BusinessTypeBooking = "BKG";
        private const string BusinessTypeShipment = "SHP";
        private const string BusinessTypeConsol = "CON";
        private const string ConsolSequenceName = "s_seq_consol";

        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly ISessionManager _sessionManager;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public SequenceService(
            IAppSqlServerRepository appSqlServerRepository,
            ISessionManager sessionManager,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _appSqlServerRepository = appSqlServerRepository;
            _sessionManager = sessionManager;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task<string> GenerateAsync(string businessType)
        {
            var normalizedBusinessType = businessType?.Trim().ToUpperInvariant();
            if (normalizedBusinessType == BusinessTypeBooking || normalizedBusinessType == BusinessTypeShipment)
            {
                var nextValue = await GetNextSequenceValueAsync($"seq_s");
                // BKG/SHP 按当前分公司共享序列，最终编号保留分公司内部代码大写。
                return $"S{Clock.Now:yy}{nextValue:D7}";
            }
            else if (normalizedBusinessType == BusinessTypeConsol)
            {
                // CON 使用全局序列。
                var sequence = await GetNextSequenceValueAsync(ConsolSequenceName);
                return $"J{sequence:D8}";
            }
            else
            {
                throw new AppException("business type only supports BKG/SHP/CON.");
            }
        }
        public async Task<string> GenerateWarehouseSeqAsync()
        {
            var sequence = await GetNextSequenceValueAsync("s_seq_warehouse");
            return $"VNWO{Clock.Now:yy}{sequence:D6}";
        }
        // public async Task<string> GenerateARSeqAsync()
        // {
        //     var sequence = await GetNextSequenceValueAsync("s_seq_ar");
        //     return $"R{sequence:D14}";
        // }
        // public async Task<string> GenerateAPSeqAsync()
        // {
        //     var sequence = await GetNextSequenceValueAsync("s_seq_ap");
        //     return $"P{sequence:D14}";
        // }
        private static string NormalizeInternalCode(string internalCode)
        {
            var normalizedInternalCode = internalCode?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedInternalCode))
            {
                throw new AppException("BranchInternalCodeNotFound");
            }

            // internal_code 会参与数据库对象名拼接，只允许安全字符。
            if (normalizedInternalCode.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
            {
                throw new AppException("branch internal code contains invalid characters.");
            }

            return normalizedInternalCode;
        }

        private async Task<long> GetNextSequenceValueAsync(string sequenceName)
        {
            var normalizedSequenceName = NormalizeSequenceName(sequenceName);
            using (var uow = _unitOfWorkManager.Begin(TransactionScopeOption.Suppress))
            {
                // 创建序列不能和 NEXT VALUE FOR 放在同一个事务里。
                await EnsureSequenceAsync(normalizedSequenceName);
                await uow.CompleteAsync();
            }

            return await _appSqlServerRepository.ExecuteScalarAsync<long>(
                $"SELECT NEXT VALUE FOR [dbo].[{normalizedSequenceName}]");
        }

        private async Task EnsureSequenceAsync(string sequenceName)
        {
            var normalizedSequenceName = NormalizeSequenceName(sequenceName);
            // 用应用锁保护首次创建，避免并发请求同时 CREATE SEQUENCE。
            var sql = $@"
DECLARE @LockResult int;
EXEC @LockResult = sp_getapplock
    @Resource = @lockName,
    @LockMode = 'Exclusive',
    @LockOwner = 'Session',
    @LockTimeout = 10000;

IF @LockResult < 0
BEGIN
    THROW 51000, 'Failed to acquire sequence creation lock.', 1;
END

IF NOT EXISTS (
    SELECT 1
    FROM sys.sequences
    WHERE name = @sequenceName
        AND schema_id = SCHEMA_ID('dbo')
)
BEGIN
    EXEC(N'CREATE SEQUENCE [dbo].[{normalizedSequenceName}] AS BIGINT START WITH 1 INCREMENT BY 1 MINVALUE 1 NO CACHE');
END

EXEC sp_releaseapplock
    @Resource = @lockName,
    @LockOwner = 'Session';
";
            var parameters = new DynamicParameters();
            parameters.Add("sequenceName", normalizedSequenceName);
            parameters.Add("lockName", $"sequence:{normalizedSequenceName}");

            await _appSqlServerRepository.ExecuteAsync(sql, parameters);
        }

        private static string NormalizeSequenceName(string sequenceName)
        {
            var normalizedSequenceName = sequenceName?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedSequenceName))
            {
                throw new AppException("sequence name cannot be empty.");
            }

            // NEXT VALUE FOR 不能参数化对象名，先白名单校验再拼接。
            if (normalizedSequenceName.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
            {
                throw new AppException("sequence name contains invalid characters.");
            }

            return normalizedSequenceName;
        }

        // public async Task<string> ResolveImportExportType(string origin)
        // {
        //     var userSession = await _sessionManager.UserSession();
        //     var originCountry = string.Empty;
        //     if (!string.IsNullOrWhiteSpace(origin) && origin.Length >= 2)
        //     {
        //         originCountry = origin.Substring(0, 2).ToUpperInvariant();
        //     }
        //     var branchCountry = userSession.branch_country_code?.ToUpperInvariant();
        //     var direction = "EXP";
        //     if (!string.IsNullOrWhiteSpace(originCountry) && !string.IsNullOrWhiteSpace(branchCountry))
        //     {
        //         // 香港 在中国 算出口
        //         if (originCountry == "HK")
        //         {
        //             originCountry = "CN";
        //         }
        //         if (branchCountry == "HK")
        //         {
        //             branchCountry = "CN";
        //         }
        //         direction = originCountry == branchCountry ? "EXP" : "IMP";
        //     }

        //     return direction;
        // }

    }
}
