using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace PaymentPendingNotification
{
    internal static partial class WhatsAppRepository
    {
        private static Entities CreateContext()
        {
            return new Entities();
        }
    }

    internal static class PaymentPendingWhatsApp
    {
        public static void Send(PayUPendingExerciseDetails item)
        {
            try
            {
                if (Enabled()) SendMessage(item);
            }
            catch (Exception ex) { Console.Error.WriteLine("WhatsApp notification failed: " + ex.Message); }
        }

        private static bool Enabled()
        {
            bool enabled;
            if (!bool.TryParse(ConfigurationManager.AppSettings["WhatsAppEnabled"], out enabled))
                throw new ConfigurationErrorsException("WhatsAppEnabled must be true or false.");
            return enabled;
        }

        private static void SendMessage(PayUPendingExerciseDetails item)
        {
            var message = CreateMessage(item);
            try { message.PhoneNo = GetPhoneNumber(item.TokenNumber); }
            catch (Exception ex) { message.ValidationError = "Phone lookup failed: " + ex.Message; }
            WhatsAppService.Send(message);
        }

        private static string GetPhoneNumber(string tokenNumber)
        {
            if (string.IsNullOrWhiteSpace(tokenNumber)) throw new ArgumentException("Employee token is missing.");
            using (var db = new Entities())
            {
                var phones = db.Database.SqlQuery<string>("SELECT TOP (2) PhoneNo FROM dbo.EmployeeMaster WHERE EmpID = @EmpId",
                    new SqlParameter("@EmpId", tokenNumber)).ToList();
                if (phones.Count != 1) throw new InvalidOperationException("Employee lookup did not return exactly one record.");
                return phones[0];
            }
        }

        private static WhatsAppMessage CreateMessage(PayUPendingExerciseDetails item)
        {
            return new WhatsAppMessage
            {
                Source = "PaymentPendingNotification", TemplateName = GetTemplateName(item),
                TokenNumber = item.TokenNumber, ReferenceNumber = item.ExerciseNumber, Values = GetValues(item)
            };
        }

        private static string GetTemplateName(PayUPendingExerciseDetails item)
        {
            if (item.LapseExists == true) return "PaymentPendingLapse";
            if (item.ReminderDays == 15) return "PaymentPendingin15";
            if (item.ReminderDays == 21) return "PaymentPendingin21";
            if (item.ReminderDays == 28) return "PaymentPendingin28";
            return null;
        }

        private static IDictionary<string, string> GetValues(PayUPendingExerciseDetails item)
        {
            return new Dictionary<string, string>
            {
                { "EmployeeName", item.EmployeeName }, { "ExerciseNumber", item.ExerciseNumber },
                { "ExerciseOptions", item.ExerciseOptions.HasValue ? item.ExerciseOptions.Value.ToString(CultureInfo.InvariantCulture) : null },
                { "ExerciseDate", item.ExerciseDate.HasValue ? item.ExerciseDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : null },
                { "ExerciseDateVendor", item.ExerciseDate.HasValue ? item.ExerciseDate.Value.ToString("dd MMMM yyyy", CultureInfo.GetCultureInfo("en-GB")) : null }
            };
        }
    }
}
