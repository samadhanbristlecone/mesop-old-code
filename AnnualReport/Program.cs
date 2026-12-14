using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AnnualReport.Mailer;

namespace AnnualReport
{
    class Program
    {

        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        static void Main(string[] args)
        {
            Entities db = new Entities();

            //EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            //new SqlParameter("mailer", "AnnualRepo")
            //).FirstOrDefault();

            //EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            //new SqlParameter("mailer", "AnnualGrant2")
            //).FirstOrDefault();

            //   EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            //new SqlParameter("mailer", "NCLT")
            //).FirstOrDefault();

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "FYEnd2026")
            ).FirstOrDefault();
            
            //List<Mailer.AnnualReport> empdet = db.Database.SqlQuery<Mailer.AnnualReport>("[DBO].[uspAnnualReport]").ToList();
            //List<Mailer.AnnualReport> empdet = db.Database.SqlQuery<Mailer.AnnualReport>("[DBO].[apology_EmailID]").ToList();

            List<Mailer.AnnualReport> empdet = db.Database.SqlQuery<Mailer.AnnualReport>("[DBO].[usp_GetFYEndExerciseWindowClosureEmails]").ToList();

            int emailcount = empdet.Count;

            StringBuilder html = new StringBuilder();
            string content = "";

            foreach (Mailer.AnnualReport item in empdet)
            {
                if (item.EmpID != null)
                {

                    content = data.EmailContent.Replace("_DATE_", item.TodayDate.ToString("dd-MM-yyyy")).Replace("_NAME_", item.Name).Replace("_DATE_", item.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", item.EmpID);

                    //bool emailsent = Mailer.SendEmail(item.Email, data.EmailSubject, content, "", "AnnualRepo", Convert.ToString(INDIAN_ZONE));

                    bool emailsent = Mailer.SendEmail(item.EmpID,item.Email, data.EmailSubject, content, "", "FYEnd2026", Convert.ToString(INDIAN_ZONE));
              

                    //  bool emailsent = Mailer.SendEmail(item.Email, data.EmailSubject, content, "", "NCLT", Convert.ToString(INDIAN_ZONE));

                    Console.WriteLine("Count:" + empdet.Count);

                }


            }
        }
    }
}

