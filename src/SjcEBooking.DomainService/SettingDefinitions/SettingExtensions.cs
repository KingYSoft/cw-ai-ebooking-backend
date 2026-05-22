using Abp.Configuration;
using Abp.MailKit;
using Abp.Net.Mail.Smtp;
using MailKit.Net.Smtp;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.DomainService.SettingDefinitions
{
    /// <summary>
    /// Implements methods to convert objects between SettingInfo and Setting classes.
    /// </summary>
    internal static class SettingExtensions
    {
        /// <summary>
        /// Creates new <see cref="SYS_SETTING"/> object from given <see cref="SettingInfo"/> object.
        /// </summary>
        public static SYS_SETTING ToSetting(this SettingInfo settingInfo)
        {
            return settingInfo == null
                ? null
                : new SYS_SETTING(settingInfo.TenantId, settingInfo.UserId, settingInfo.Name, settingInfo.Value);
        }

        /// <summary>
        /// Creates new <see cref="SettingInfo"/> object from given <see cref="SYS_SETTING"/> object.
        /// </summary>
        public static SettingInfo ToSettingInfo(this SYS_SETTING setting)
        {
            return setting == null
                ? null
                : new SettingInfo(setting.TenantId, setting.UserId, setting.Name, setting.Value);
        }
    }
}