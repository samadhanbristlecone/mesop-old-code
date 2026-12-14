using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Expiry60Days.Mailer;

namespace Expiry60Days
{
    class Program
    {
        static void Main(string[] args)
        {
            Entities db = new Entities();
            List<Details> Vestings = new List<Details>();           
            int successful = 0;
            int failed = 0;
            EmailData expiry = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "VestingJob")
            ).FirstOrDefault();
            Vestings = db.Database.SqlQuery<Details>("GetExpiryin60days").ToList();            

            if (Vestings != null)
            {
                foreach (Details d in Vestings)
                {
                    if (d.Options > 0)
                    {                        
                        bool emailsent = Mailer.SendEmail(d.Email, expiry.EmailSubject, expiry.EmailContent.Replace("_DATE_", d.Today.ToString("dd-MMM-yyyy")).Replace("_NAME_", d.EmpName).Replace("_TOKEN_", d.TokenNumber).Replace("_OPTIONS_", d.Options.ToString()).Replace("_GRANTDATE_", d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_", d.ExpiryDate.ToString("dd-MMM-yyyy")).Replace("_VESTINGDATE_", d.VestingDate.ToString("dd-MMM-yyyy")), expiry.Attachment, "VestingJob");
                        
                        if (emailsent)
                        {
                            Console.WriteLine("Email sent to '" + d.Email + "' successfully.");
                            successful++;
                        }
                        else
                        {
                            Console.WriteLine("Email sending to '" + d.Email + "' failed.");
                            failed++;
                        }
                    }
                }
            }
        }
    }
}
