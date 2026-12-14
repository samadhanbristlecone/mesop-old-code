using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static EmployeeDetailsAlert.Mailer;

namespace EmployeeDetailsAlert
{
    class Program
    {
        static DateTime FDate;

        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        //public static string dt = DateTime.Now.ToString("yyyy/MM/dd");
        //static void Main(string[] args)
        //{
        //    Entities1 db = new Entities1();

        //    EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
        //    new SqlParameter("mailer", "FYEnd2025")
        //    ).FirstOrDefault();
        //    List<EmployeeDetails> empd = db.Database.SqlQuery<EmployeeDetails>("usp_GetFYEndExerciseWindowClosureEmails").ToList();
        //    int emailcount = empd.Count;
        //    int successful = 0;
        //    int failed = 0;

        //    for (int i = 0; i < emailcount; i++)
        //    {  
        //        bool emailsent = Mailer.SendEmail(empd[i].OfficialEmailID, data.EmailSubject,data.EmailContent,null, "FYEnd2025", dt, empd[i].TokenNumber);
        //        if (emailsent)
        //        {
        //            Console.WriteLine("Email sent to '" + empd[i].OfficialEmailID + "' successfully.");
        //            successful++;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Email sending to '" + empd[i].OfficialEmailID + "' failed.");
        //            failed++;
        //        }
        //    }

        public static string dt = DateTime.Now.ToString("yyyy/MM/dd");
        static void Main(string[] args)
        {
            Entities1 db = new Entities1();

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "FYEnd2026")
            ).FirstOrDefault();

            List<EmployeeDetails> empd = db.Database.SqlQuery<EmployeeDetails>("usp_GetFYEndExerciseWindowClosureEmails_ToPersonalEmailID").ToList();

            //List<EmployeeDetails> empd = db.Database.SqlQuery<EmployeeDetails>("usp_GetFYEndExerciseWindowClosureEmails").ToList();

            int emailcount = empd.Count;
            int successful = 0;
            int failed = 0;

            for (int i = 0; i < emailcount; i++)
            {
                bool emailsent = Mailer.SendEmail(empd[i].OfficialEmailID, data.EmailSubject, data.EmailContent, null, "FYEnd2025", dt, empd[i].TokenNumber);
                if (emailsent)
                {
                    Console.WriteLine("Email sent to '" + empd[i].OfficialEmailID + "' successfully.");
                    successful++;
                }
                else
                {
                    Console.WriteLine("Email sending to '" + empd[i].OfficialEmailID + "' failed.");
                    failed++;
                }
            }
        }


        //List<EmployeeDetails> empPersonalEmail = db.Database.SqlQuery<EmployeeDetails>("usp_GetFYEndExerciseWindowClosureEmails_ToPersonalEmailID").ToList();
        //int emailcount2 = empPersonalEmail.Count;
        //int successful2 = 0;
        //int failed2 = 0;


        //for (int i = 0; i < emailcount2; i++)
        //{
        //    bool emailsent = Mailer.SendEmail(empPersonalEmail[i].EmailID, data.EmailSubject, data.EmailContent, null, "FYEnd2025", dt, empPersonalEmail[i].TokenNumber);
        //    if (emailsent)
        //    {
        //        Console.WriteLine("Email sent to '" + empPersonalEmail[i].EmailID + "' successfully.");
        //        successful2++;
        //    }
        //    else
        //    {
        //        Console.WriteLine("Email sending to '" + empPersonalEmail[i].EmailID + "' failed.");
        //        failed2++;
        //    }
        //}

    }
}


