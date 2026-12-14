using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Globalization;
using System.Configuration;
using System.IO;
using System.Reflection;

namespace AlertTradingWindowClosure.Helper
{
    public class Logger
    {
        public class LogItem
        {
            public string Token { get; set; }
            public string Type { get; set; }
            public string MobileNo { get; set; }
            public string Email { get; set; }
            public string Content { get; set; }
            public bool IsSent { get; set; }
            public string ResponseMessage { get; set; }
        }

        public static void Log(string logMessage, System.IO.TextWriter w)
        {
            w.WriteLine("{0} : {1}", DateTime.UtcNow.AddMinutes(330).ToString("yyyy-MM-dd HH:mm:ss.fff",
                                            CultureInfo.InvariantCulture), logMessage);
        }

        public static void SMSLogTxt(string s)
        {
            //string appPath = Path.GetDirectoryName(Application.ExecutablePath);
            string appPath = Path.GetDirectoryName(Assembly.GetAssembly(typeof(Program)).CodeBase)+"/";
            System.IO.StreamWriter w = System.IO.File.AppendText(appPath+(ConfigurationManager.AppSettings["SMSLog"]) + "Logger.log");
            try
            {
                Log(s, w);
            }
            finally
            {
                w.Close();
            }
        }

        public static void AlertLog(LogItem i)
        {
            try
            {
                Entities db = new Entities();
                db.Database.ExecuteSqlCommand(
                                           "usp_logAlert @Token, @MobileNo, @Email, @Content, @IsSent, @Type, @ResponseMessage",
                                                       new SqlParameter("@Token", i.Token),
                                                       new SqlParameter("@MobileNo", i.MobileNo ?? (object)DBNull.Value),
                                                       new SqlParameter("@Email", i.Email ?? (object)DBNull.Value),
                                                       new SqlParameter("@Content", i.Content),
                                                       new SqlParameter("@IsSent", i.IsSent),
                                                       new SqlParameter("@Type", i.Type),
                                                       new SqlParameter("@ResponseMessage", i.ResponseMessage)
                                                       );
            }
            catch (Exception ex)
            {

            }


        }
    }
}
