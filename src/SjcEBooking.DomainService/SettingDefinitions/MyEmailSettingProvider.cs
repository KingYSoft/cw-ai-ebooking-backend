using Abp.Configuration;
using Abp.Localization;
using Abp.Net.Mail;
using Abp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Dependency;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.DomainService.SettingDefinitions
{
    public class MyEmailSettingProvider : SettingProvider
    {
        private readonly IFacadeConfiguration _configuration;

        public MyEmailSettingProvider(IFacadeConfiguration configuration)
        {
            _configuration = configuration;
        }
        public override IEnumerable<SettingDefinition> GetSettingDefinitions(SettingDefinitionProviderContext context)
        {
            var smtpHost = _configuration.SmtpHost;
            var smtpPort = _configuration.SmtpPort;
            var smtpUser = _configuration.SmtpUserName;
            var smtpPwd = string.IsNullOrWhiteSpace(_configuration.SmtpPassword) ? "nopwd" : _configuration.SmtpPassword;
            var credentials = smtpPwd == "nopwd" ? "true" : "false";
            return new[]
                   {
                       new SettingDefinition(EmailSettingNames.Smtp.Host, smtpHost, L("SmtpHost")),
                       new SettingDefinition(EmailSettingNames.Smtp.Port, smtpPort, L("SmtpPort")),
                       new SettingDefinition(EmailSettingNames.Smtp.UserName, smtpUser, L("Username")),
                       new SettingDefinition(EmailSettingNames.Smtp.Password, smtpPwd, L("Password")),
                       new SettingDefinition(EmailSettingNames.Smtp.Domain, "", L("DomainName")),
                       new SettingDefinition(EmailSettingNames.Smtp.EnableSsl, "false", L("UseSSL")),
                       new SettingDefinition(EmailSettingNames.Smtp.UseDefaultCredentials, credentials, L("UseDefaultCredentials")),
                       new SettingDefinition(EmailSettingNames.DefaultFromAddress, smtpUser, L("DefaultFromSenderEmailAddress")),
                       new SettingDefinition(EmailSettingNames.DefaultFromDisplayName, "Ebooking", L("DefaultFromSenderDisplayName"))
                   };
            // return new[]
            //        {
            //            new SettingDefinition(EmailSettingNames.Smtp.Host, "xxxx.mail.protection.xxx.com", L("SmtpHost")),
            //            new SettingDefinition(EmailSettingNames.Smtp.Port, "25", L("SmtpPort")),
            //            new SettingDefinition(EmailSettingNames.Smtp.UserName, "noreplyprd@xxxx.com", L("Username")),
            //            new SettingDefinition(EmailSettingNames.Smtp.Password, "nopwd", L("Password")),
            //            new SettingDefinition(EmailSettingNames.Smtp.Domain, "", L("DomainName")),
            //            new SettingDefinition(EmailSettingNames.Smtp.EnableSsl, "false", L("UseSSL")),
            //            new SettingDefinition(EmailSettingNames.Smtp.UseDefaultCredentials, "true", L("UseDefaultCredentials")),
            //            new SettingDefinition(EmailSettingNames.DefaultFromAddress, "noreplyprd@xxx.com", L("DefaultFromSenderEmailAddress")),
            //            new SettingDefinition(EmailSettingNames.DefaultFromDisplayName, "SjcEBooking System", L("DefaultFromSenderDisplayName"))
            //        };
        }

        private static LocalizableString L(string name)
        {
            return new LocalizableString(name, AbpConsts.LocalizationSourceName);
        }
    }
}
