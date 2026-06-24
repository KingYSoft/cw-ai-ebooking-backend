using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Configuration;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.EditLock.Dto;
using SjcEBooking.Application.User;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.SettingDefinitions;

namespace SjcEBooking.Application.EditLock
{
    public class EditLockApplication : SjcEBookingApplicationBase, IEditLockApplication
    {
        private const char RecordKeySeparator = ':';

        private readonly ISessionManager _sessionManager;
        private readonly IUserApplication _userApplication;
        private readonly IRepositoryService _repositoryService;
        private readonly ISettingManager _settingManager;
        private readonly EditLockRecordLockProvider _recordLockProvider;

        public EditLockApplication(
            ISessionManager sessionManager,
            IUserApplication userApplication,
            IRepositoryService repositoryService,
            ISettingManager settingManager,
            EditLockRecordLockProvider recordLockProvider)
        {
            _sessionManager = sessionManager;
            _userApplication = userApplication;
            _repositoryService = repositoryService;
            _settingManager = settingManager;
            _recordLockProvider = recordLockProvider;
        }

        public async Task<EditLockResultDto> Acquire(EditLockAcquireInput input)
        {
            var session = await _sessionManager.UserSession();
            var businessType = NormalizeBusinessType(input?.business_type);
            var pk = NormalizePk(input?.pk);
            var recordKey = BuildRecordKey(businessType, pk);
            var currentLock = BuildCurrentLock(businessType, pk, session);
            if (currentLock == null)
            {
                return new EditLockResultDto { Acquired = false, Blocked = false };
            }

            // 检查占用和写入当前用户 setting 必须在同一条记录锁内完成，否则释放后多人同时重抢时可能都成功。
            return await _recordLockProvider.ForRecord(recordKey, async () =>
            {
                var blockingLock = await FindBlockingLock(recordKey, businessType, pk, session?.user_id ?? 0);
                if (blockingLock != null)
                {
                    return BuildBlockedResult(blockingLock);
                }

                await ChangeCurrentUserLock(recordKey);

                return new EditLockResultDto
                {
                    Acquired = true,
                    Blocked = false,
                    Lock = currentLock
                };
            });
        }

        public async Task<EditLockResultDto> Release(EditLockReleaseInput input)
        {
            var session = await _sessionManager.UserSession();
            var businessType = NormalizeBusinessType(input?.business_type);
            var pk = NormalizePk(input?.pk);
            var recordKey = BuildRecordKey(businessType, pk);
            var currentSettingValue = await GetCurrentUserSettingValue();
            if (!CanRelease(currentSettingValue, recordKey))
            {
                return new EditLockResultDto { Acquired = false, Blocked = false };
            }

            await ChangeCurrentUserLock(string.Empty);

            return new EditLockResultDto
            {
                Acquired = false,
                Blocked = false,
                Lock = BuildCurrentLock(businessType, pk, session)
            };
        }

        public async Task<EditLockResultDto> ReleaseCurrentUserLock()
        {
            var session = await _sessionManager.UserSession();
            var currentSettingValue = await GetCurrentUserSettingValue();
            var releasedLock = CreateLockInfoFromRecordKey(
                currentSettingValue,
                session?.user_id ?? 0,
                ResolveUserName(session?.full_name, session?.login_name, session?.email_address));
            if (releasedLock == null)
            {
                return new EditLockResultDto { Acquired = false, Blocked = false };
            }

            await ChangeCurrentUserLock(string.Empty);

            return new EditLockResultDto
            {
                Acquired = false,
                Blocked = false,
                Lock = releasedLock
            };
        }

        public async Task ValidateCanSave(string businessType, string pk)
        {
            var session = await _sessionManager.UserSession();
            businessType = NormalizeBusinessType(businessType);
            pk = NormalizePk(pk);
            if (string.IsNullOrWhiteSpace(pk))
            {
                return;
            }
            var recordKey = BuildRecordKey(businessType, pk);
            var blockingLock = await FindBlockingLock(recordKey, businessType, pk, session?.user_id ?? 0);
            if (blockingLock != null)
            {
                throw new AppException(BuildBlockedResult(blockingLock).Message);
            }

            // // 保存时不仅要确认没有其他用户占用，还要确认当前用户确实持有这条记录的锁。
            // var currentSettingValue = await GetCurrentUserSettingValue();
            // if (!CanRelease(currentSettingValue, recordKey))
            // {
            //     throw new AppException("this shipment connot be edited.");
            // }
        }

        // public async Task ValidateCanSaveAny(string pk, params string[] businessTypes)
        // {
        //     if (string.IsNullOrWhiteSpace(pk) || businessTypes == null || businessTypes.Length == 0)
        //     {
        //         return;
        //     }

        //     foreach (var businessType in businessTypes)
        //     {
        //         await ValidateCanSave(businessType, pk);
        //     }
        // }

        private EditLockInfoDto BuildCurrentLock(string businessType, string pk, UserSessionInfoDto session)
        {
            return CreateLockInfo(
                businessType,
                pk,
                session?.user_id ?? 0,
                ResolveUserName(session?.full_name, session?.login_name, session?.email_address));
        }

        private async Task<EditLockInfoDto> FindBlockingLock(string recordKey, string businessType, string pk, long currentUserId)
        {
            if (string.IsNullOrWhiteSpace(recordKey))
            {
                return null;
            }

            // setting_value 固定为 businessType:pk，只认其他用户的同一条记录占用。
            var setting = (await _repositoryService.SysSettingRepository.GetAll()
                    .Where(s => s.TenantId == AbpSession.TenantId &&
                                s.Name == MyUserSettingName.EDIT_LOCK_RECORD &&
                                s.UserId.HasValue &&
                                s.UserId.Value != currentUserId)
                    .ToListAsync())
                .FirstOrDefault(s => string.Equals(NormalizeSettingValue(s.Value), recordKey, StringComparison.Ordinal));
            if (setting == null)
            {
                return null;
            }

            var user = await _repositoryService.EbookingSysUserRepository.GetAllReadonly()
                .Where(u => u.Id == setting.UserId.Value)
                .FirstOrDefaultAsync();

            return CreateLockInfo(
                businessType,
                pk,
                setting.UserId.Value,
                ResolveUserName(user?.full_name, user?.login_name, user?.email_address));
        }

        private async Task<string> GetCurrentUserSettingValue()
        {
            if (!AbpSession.UserId.HasValue)
            {
                return string.Empty;
            }

            return await _settingManager.GetSettingValueForUserAsync(
                MyUserSettingName.EDIT_LOCK_RECORD,
                new Abp.UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value)) ?? string.Empty;
        }

        private async Task ChangeCurrentUserLock(string recordKey)
        {
            // edit lock 的唯一存储入口：当前用户的 EDIT_LOCK_RECORD。
            await _userApplication.ChangeSetting(new UserChangeSettingInput
            {
                setting_name = MyUserSettingName.EDIT_LOCK_RECORD,
                setting_value = recordKey ?? string.Empty
            });
        }

        private static string BuildRecordKey(string businessType, string pk)
        {
            businessType = NormalizeBusinessType(businessType);
            pk = NormalizePk(pk);
            return string.IsNullOrWhiteSpace(businessType) || string.IsNullOrWhiteSpace(pk)
                ? string.Empty
                : $"{businessType}{RecordKeySeparator}{pk}";
        }

        private static bool CanRelease(string currentSettingValue, string recordKey)
        {
            return !string.IsNullOrWhiteSpace(recordKey) &&
                   string.Equals(NormalizeSettingValue(currentSettingValue), recordKey, StringComparison.Ordinal);
        }

        private static EditLockInfoDto CreateLockInfo(string businessType, string pk, long userId, string userName)
        {
            businessType = NormalizeBusinessType(businessType);
            pk = NormalizePk(pk);
            if (string.IsNullOrWhiteSpace(BuildRecordKey(businessType, pk)))
            {
                return null;
            }

            return new EditLockInfoDto
            {
                BusinessType = businessType,
                Pk = pk,
                UserId = userId,
                UserName = ResolveUserName(userName)
            };
        }

        private static EditLockInfoDto CreateLockInfoFromRecordKey(string recordKey, long userId, string userName)
        {
            recordKey = NormalizeSettingValue(recordKey);
            var delimiterIndex = recordKey.IndexOf(RecordKeySeparator);
            if (delimiterIndex <= 0 || delimiterIndex == recordKey.Length - 1)
            {
                return null;
            }

            return CreateLockInfo(
                recordKey.Substring(0, delimiterIndex),
                recordKey.Substring(delimiterIndex + 1),
                userId,
                userName);
        }

        private static EditLockResultDto BuildBlockedResult(EditLockInfoDto blockingLock)
        {
            if (blockingLock == null)
            {
                return new EditLockResultDto { Acquired = false, Blocked = false };
            }

            return new EditLockResultDto
            {
                Acquired = false,
                Blocked = true,
                Lock = blockingLock,
                Message = $"{ResolveUserName(blockingLock.UserName)} is editing, cannot save...."
            };
        }

        private static string NormalizeBusinessType(string businessType)
        {
            return (businessType ?? string.Empty).Trim().ToLowerInvariant();
        }

        private static string NormalizePk(string pk)
        {
            return (pk ?? string.Empty).Trim();
        }

        private static string NormalizeSettingValue(string settingValue)
        {
            return (settingValue ?? string.Empty).Trim();
        }

        private static string ResolveUserName(params string[] values)
        {
            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            return "Another user";
        }
    }
}
