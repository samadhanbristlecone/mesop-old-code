using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using static WeeklyMonitoringReport.Mailer;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;

namespace WeeklyMonitoringReport
{
    class Program
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        static void Main(string[] args)
        {
            Entities db = new Entities();

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "WeeklyMonitoringReport")
            ).FirstOrDefault();

             WeeeklyReport response = new WeeeklyReport();            

            var command = db.Database.Connection.CreateCommand();
            command.CommandText = "[usp_GetWeeklyReport]";
            command.CommandType = CommandType.StoredProcedure;

            db.Database.Connection.Open();
            var reader = command.ExecuteReader();

            List<IBCount> ib = new List<IBCount>();
            ib = ((IObjectContextAdapter)db).ObjectContext.Translate<IBCount>(reader).ToList();

            reader.NextResult();

            List<PGCount> pg = new List<PGCount>();
            pg = ((IObjectContextAdapter)db).ObjectContext.Translate<PGCount>(reader).ToList();

            reader.NextResult();

            List<CqCount> cq = new List<CqCount>();
            cq = ((IObjectContextAdapter)db).ObjectContext.Translate<CqCount>(reader).ToList();

            reader.NextResult();

            List<UserCount> uc = new List<UserCount>();
            uc = ((IObjectContextAdapter)db).ObjectContext.Translate<UserCount>(reader).ToList();
                        

            response.IBCount = ib;
            response.PGCount = pg;
            response.CqCount = cq;
            response.UserCount = uc;

            DateTime mondayOfLastWeek = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek - 6);

            DateTime fridayOfLastWeek = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek);

            string content = "", Email = null; bool emailsent;

            content = data.EmailContent.Replace("_IBCount_", Convert.ToString(ib[0].IBCnt)).Replace("_PGCount_", Convert.ToString(pg[0].PGCnt)).Replace("_CqCount_", Convert.ToString(cq[0].CqCnt)).Replace("_UserCount_", Convert.ToString(uc[0].UserCnt)).Replace("_Monday_", (mondayOfLastWeek).ToString("dd/MM/yyyy")).Replace("_Friday_", (fridayOfLastWeek).ToString("dd/MM/yyyy"));

            foreach (string key in ConfigurationManager.AppSettings)
            {
                Email = ConfigurationManager.AppSettings[key];
                emailsent = Mailer.SendEmail(Email, data.EmailSubject.Replace("_Monday_", mondayOfLastWeek.ToString("dd/MM/yyyy")).Replace("_Friday_", fridayOfLastWeek.ToString("dd/MM/yyyy")), content,null, "WeeklyMonitoringReport", Convert.ToString(INDIAN_ZONE));
            }
        }
    }
}
