using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MonthlyExercisable.Mailer;

namespace MonthlyExercisable
{
    class Program
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        static void Main(string[] args)
        {
            Entities db = new Entities();

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "MonthlyExercisable")
            ).FirstOrDefault();

            List<EmployeeDetails> empdet = db.Database.SqlQuery<EmployeeDetails>("[DBO].[usp_getexercisableemployees]").ToList();

            int emailcount = empdet.Count;

            StringBuilder html = new StringBuilder();
            string content = "";


            foreach (EmployeeDetails item in empdet)
            {
                if (item.TokenNumber != null)
                {
                    List<ExerciseDetails> exercisedet = db.Database.SqlQuery<ExerciseDetails>("usp_GetMonthlyExercisable @TokenNumber",
                    new SqlParameter("TokenNumber", item.TokenNumber)
                    ).ToList();

                    if (exercisedet != null && exercisedet.Count > 0)
                                                
                    {

                        DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
                        string subject = data.EmailSubject.Replace("_Date_",(indianTime).ToString("dd/MM/yyyy"));
                        content = data.EmailContent.Replace("_EmployeeName_", item.FirstName).Replace("_NoOfOptions_",Convert.ToString(exercisedet[0].NoOfOptions)).Replace("_Date_", DateTime.Now.ToString("dd/MM/yyyy"));

                        bool emailsent = Mailer.SendEmail(item.EmailID, subject, content, "", "MonthlyExercisable", Convert.ToString(INDIAN_ZONE));
                    }                   
                }

                
            }
        }
    }
}
