using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.DomainService.Localization
{
    public static class SjcEBookingLocalizationConfigurer
    {
        public static void Configure(ILocalizationConfiguration localizationConfiguration)
        {
            localizationConfiguration.Sources.Add(
                new DictionaryBasedLocalizationSource(SjcEBookingConsts.LocalizationSourceName,
                    new XmlEmbeddedFileLocalizationDictionaryProvider(
                        typeof(SjcEBookingLocalizationConfigurer).GetAssembly(),
                        "SjcEBooking.DomainService.Localization.SourceFiles"
                    )
                )
            );
        }
    }
}
