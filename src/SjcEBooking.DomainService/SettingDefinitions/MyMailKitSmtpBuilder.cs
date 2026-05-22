using Abp.MailKit;
using Abp.Net.Mail.Smtp;
using MailKit.Net.Smtp;

namespace SjcEBooking.DomainService.SettingDefinitions
{
    public class MyMailKitSmtpBuilder : DefaultMailKitSmtpBuilder
    {
        private readonly ISmtpEmailSenderConfiguration _smtpEmailSenderConfiguration;
        public MyMailKitSmtpBuilder(ISmtpEmailSenderConfiguration smtpEmailSenderConfiguration, IAbpMailKitConfiguration abpMailKitConfiguration)
            : base(smtpEmailSenderConfiguration, abpMailKitConfiguration)
        {
            _smtpEmailSenderConfiguration = smtpEmailSenderConfiguration;
        }

        // public override SmtpClient Build()
        // {
        //     var client = new SmtpClient();

        //     try
        //     {
        //         client.ServerCertificateValidationCallback = (s, c, h, e) => true;
        //         ConfigureClient(client);
        //         return client;
        //     }
        //     catch
        //     {
        //         client.Dispose();
        //         throw;
        //     }
        // }
        protected override void ConfigureClient(SmtpClient client)
        {
            client.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
            base.ConfigureClient(client);
        }
    }
}
