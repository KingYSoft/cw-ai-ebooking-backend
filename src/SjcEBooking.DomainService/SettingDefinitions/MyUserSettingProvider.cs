using Abp.Configuration;
using Abp.Localization;
using Abp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SjcEBooking.DomainService.Share;
using Abp.Timing;

namespace SjcEBooking.DomainService.SettingDefinitions
{
    /// <summary> 
    /// user settings
    /// </summary>
    public class MyUserSettingProvider : SettingProvider
    {
        public override IEnumerable<SettingDefinition> GetSettingDefinitions(SettingDefinitionProviderContext context)
        {
            return
                [
                    new SettingDefinition(TimingSettingNames.TimeZone, "UTC", L("TimeZone"), scopes: SettingScopes.User, clientVisibilityProvider: new VisibleSettingClientVisibilityProvider()),
                    // 用户设置
                    new SettingDefinition(MyUserSettingName.EDIT_LOCK_RECORD, null, L("EditLockRecord"), scopes:  SettingScopes.User,
                        clientVisibilityProvider: new RequiresAuthenticationSettingClientVisibilityProvider()),
                    new SettingDefinition(MyUserSettingName.MENU_FAV, null, L("MenuFav"), scopes:  SettingScopes.User,
                        clientVisibilityProvider: new RequiresAuthenticationSettingClientVisibilityProvider()),
                    new SettingDefinition(MyUserSettingName.BOOKING_TBL_HEADER_01, null, L("BookingTblHeader01"), scopes:  SettingScopes.User,
                        clientVisibilityProvider: new RequiresAuthenticationSettingClientVisibilityProvider()),
                    new SettingDefinition(MyUserSettingName.BOOKING_LOG_HEADER_01, null, L("BookingLogHeader01"), scopes:  SettingScopes.User,
                        clientVisibilityProvider: new RequiresAuthenticationSettingClientVisibilityProvider()),
                    new SettingDefinition(MyUserSettingName.SHIPMENT_TBL_HEADER_01, null, L("ShipmentTblHeader01"), scopes:  SettingScopes.User,
                        clientVisibilityProvider: new RequiresAuthenticationSettingClientVisibilityProvider())

                ];
        }

        private static LocalizableString L(string name)
        {
            return new LocalizableString(name, SjcEBookingConsts.LocalizationSourceName);
        }
    }

    public static class MyUserSettingName
    {
        public const string EDIT_LOCK_RECORD = "EDIT_LOCK_RECORD";
        public const string MENU_FAV = "MENU_FAV";
        public const string BOOKING_TBL_HEADER_01 = "BOOKING_TBL_HEADER_01";
        public const string BOOKING_LOG_HEADER_01 = "BOOKING_LOG_HEADER_01";
        public const string SHIPMENT_TBL_HEADER_01 = "SHIPMENT_TBL_HEADER_01";
    }
}
