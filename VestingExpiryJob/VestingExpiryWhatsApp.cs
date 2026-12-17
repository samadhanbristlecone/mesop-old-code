using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using ESOPMailer;
using PaymentPendingNotification;

namespace PaymentPendingNotification
{
    internal static partial class WhatsAppRepository
    {
        private static VestingExpiryJob.Entities CreateContext()
        {
            return new VestingExpiryJob.Entities();
        }
    }
}

namespace VestingExpiryJob
{
    internal static class VestingExpiryWhatsApp
    {
        public static void Send(Details details, string templateName)
        {
            try
            {
                if (Enabled()) WhatsAppService.Send(CreateMessage(details, templateName));
            }
            catch (Exception ex) { Console.Error.WriteLine("WhatsApp notification failed: " + ex); }
        }

        private static bool Enabled()
        {
            bool enabled;
            if (!bool.TryParse(ConfigurationManager.AppSettings["WhatsAppEnabled"], out enabled))
                throw new ConfigurationErrorsException("WhatsAppEnabled must be true or false.");
            return enabled;
        }

        private static WhatsAppMessage CreateMessage(Details details, string templateName)
        {
            return new WhatsAppMessage
            {
                Source = "VestingExpiryJob", TemplateName = templateName, TokenNumber = details.TokenNumber,
                PhoneNo = details.PhoneNo, Values = GetValues(details)
            };
        }

        private static IDictionary<string, string> GetValues(Details details)
        {
            return new Dictionary<string, string>
            {
                { "Name", details.EmpName }, { "Options", details.Options.ToString(CultureInfo.InvariantCulture) },
                { "GrantDate", FormatDate(details.GrantDate) }, { "VestingDate", FormatDate(details.VestingDate) },
                { "ExpiryDate", FormatDate(details.ExpiryDate) }
            };
        }

        private static string FormatDate(DateTime date)
        {
            return date.ToString("dd MMMM yyyy", CultureInfo.GetCultureInfo("en-GB"));
        }
    }
}
