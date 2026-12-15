using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace PaymentPendingNotification
{
    internal static partial class WhatsAppRepository
    {
        public static long Start(WhatsAppMessage message)
        {
            using (var db = CreateContext())
                return db.Database.SqlQuery<long>("INSERT dbo.WhatsAppLog (Source, TemplateName, TokenNumber, ReferenceNumber, PhoneNo, Status, CreatedUtc) " +
                    "VALUES (@Source, @TemplateName, @TokenNumber, @ReferenceNumber, @PhoneNo, 'Started', SYSUTCDATETIME()); SELECT CAST(SCOPE_IDENTITY() AS bigint);",
                    Text("@Source", message.Source), Text("@TemplateName", message.TemplateName), Text("@TokenNumber", message.TokenNumber),
                    Text("@ReferenceNumber", message.ReferenceNumber), Text("@PhoneNo", message.PhoneNo)).Single();
        }

        public static WhatsAppTemplate GetTemplate(string name)
        {
            using (var db = CreateContext())
                return db.Database.SqlQuery<WhatsAppTemplate>("SELECT TemplateName, ApprovedTemplateName, LanguageCode, PlaceholderOrder FROM dbo.WhatsAppTemplate " +
                    "WHERE TemplateName = @TemplateName AND IsActive = 1", Text("@TemplateName", name)).SingleOrDefault();
        }

        public static void SaveRequest(long id, string request)
        {
            using (var db = CreateContext())
                if (db.Database.ExecuteSqlCommand("UPDATE dbo.WhatsAppLog SET RequestBody = @RequestBody, Status = 'Sending' WHERE Id = @Id",
                    Text("@RequestBody", request), new SqlParameter("@Id", id)) != 1)
                    throw new InvalidOperationException("WhatsApp log entry was not updated; message not sent.");
        }

        public static void Complete(long id, WhatsAppResult result)
        {
            using (var db = CreateContext())
                if (db.Database.ExecuteSqlCommand("UPDATE dbo.WhatsAppLog SET Status = @Status, HttpStatusCode = @HttpStatusCode, ResponseBody = @ResponseBody, " +
                    "MessageId = @MessageId, ProviderStatus = @ProviderStatus, ErrorMessage = @ErrorMessage, DurationMs = @DurationMs, CompletedUtc = SYSUTCDATETIME() WHERE Id = @Id",
                    Text("@Status", result.Status), Number("@HttpStatusCode", result.HttpStatusCode), Text("@ResponseBody", result.ResponseBody),
                    Text("@MessageId", result.MessageId), Text("@ProviderStatus", result.ProviderStatus), Text("@ErrorMessage", result.ErrorMessage),
                    new SqlParameter("@DurationMs", result.DurationMs), new SqlParameter("@Id", id)) != 1)
                    throw new InvalidOperationException("WhatsApp log entry was not updated.");
        }

        private static SqlParameter Text(string name, string value)
        {
            return new SqlParameter(name, SqlDbType.NVarChar, -1) { Value = (object)value ?? DBNull.Value };
        }

        private static SqlParameter Number(string name, int? value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = (object)value ?? DBNull.Value };
        }
    }
}
