using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static BlankEntityNotification.Mailer;
using System.Configuration;

namespace BlankEntityNotification
{
    class Program
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        static void Main(string[] args)
        {

            Entities1 db = new Entities1();

            string Email = null;
            string content;
            EmailData data = new EmailData();

            try
            {

                List<Mailer.TokenDetails> empdet = db.Database.SqlQuery<Mailer.TokenDetails>("[DBO].[SP_GetBlankEntity]").ToList();

                if (empdet.Count > 0)
                {
                    data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                    new SqlParameter("mailer", "BlankEntity")
                    ).FirstOrDefault();

                    // STEP 1: Build HTML content from empdet
                    StringBuilder empHtml = new StringBuilder();
                    //empHtml.Append("<div style='font-family: Roboto, sans-serif; font - size:14px'>");
                    empHtml.Append("<table border='1' cellpadding='5' cellspacing='0' style='border-collapse:collapse; font-size:14px;'>");
                    empHtml.Append("<tr><th>EmpID</th><th>EmpName</th></tr>");

                    foreach (var emp in empdet)
                    {
                        empHtml.AppendFormat("<tr><td>{0}</td><td>{1}</td></tr>", emp.EmpID, emp.EmpName);
                    }

                    empHtml.Append("</table>");

                    // STEP 2: Replace '1' in the email content with actual HTML table
                    data.EmailContent = data.EmailContent.Replace("<b>1</b>", empHtml.ToString());


                    foreach (string key in ConfigurationManager.AppSettings)
                    {

                        Email = ConfigurationManager.AppSettings[key];

                        bool emailsent = Mailer.SendEmail(Email, data.EmailSubject, data.EmailContent, "", "BlankEntity", Convert.ToString(INDIAN_ZONE));

                    }
                }
                else
                {
                    data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                    new SqlParameter("mailer", "NoBlankEntity")
                    ).FirstOrDefault();

                    foreach (string key in ConfigurationManager.AppSettings)
                    {

                        Email = ConfigurationManager.AppSettings[key];

                        bool emailsent = Mailer.SendEmail(Email, data.EmailSubject, data.EmailContent, "", "NoBlankEntity", Convert.ToString(INDIAN_ZONE));

                    }
                }
            }

            catch(Exception ex)
            {
                
            }

            



        }
    }
}
