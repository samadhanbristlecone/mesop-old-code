using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExerciseNotificationJob.Mailer;

namespace ExerciseNotificationJob
{
    class Program
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        static void Main(string[] args)
        {
            Entities db = new Entities();           

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "ExerciseJob")
            ).FirstOrDefault();          

             List<EmployeeDetails> empdet = db.Database.SqlQuery<EmployeeDetails>("usp_getexerciseemployeedetails").ToList();

            int emailcount = empdet.Count;

            StringBuilder html = new StringBuilder();
            string content = "";


            foreach (EmployeeDetails item in empdet)
            {
                if (item.EmailID != null && item.Token != null)
                {
                    List <ExerciseDetails> exercisedet = db.Database.SqlQuery<ExerciseDetails>("usp_GetExercisableOptionsMailer @Token",
                    new SqlParameter("Token", item.Token)
                    ).ToList();

                    if (exercisedet != null && exercisedet.Count > 0)
                    {                        

                        html.Append("<table class='GeneratedTable'>");
                        html.Append("<thead>");
                        html.Append("<tr>");                        
                        html.Append("<th width = '25%'>Grant Date</th>");
                        html.Append("<th width = '25%'>Vesting Date</th>");
                        html.Append("<th width = '25%'>Expiry Date</th>");
                        html.Append("<th width = '25%'>No. of Options Vested & Exercisable</th>");
                        html.Append("</tr>");
                        html.Append("</thead>");
                        html.Append("<tbody>");

                        foreach (ExerciseDetails item1 in exercisedet)
                        {
                            var GrantDate = item1.GrantDate.ToShortDateString();
                            var VestingDate = item1.VestingDate.ToShortDateString();
                            var ExpiryDate = item1.ExpiryDate.ToShortDateString(); 
                           
                            html.Append("<tr>");
                            html.Append("<td>" + GrantDate);
                            html.Append("</td>");
                            html.Append("<td >" +VestingDate);
                            html.Append("</td>");
                            html.Append("<td>" + ExpiryDate);
                            html.Append("</td>");
                            html.Append("<td>" + item1.NoOfOptions);
                            html.Append("</td>");
                            html.Append("</tr>");
                            
                        }

                        html.Append("</tbody>");
                        html.Append("</table>");
                    }                   

                     content = data.EmailContent.Replace("_FirstName_", item.FirstName).Replace("_Table_", Convert.ToString(html));
                }

                bool emailsent = Mailer.SendEmail(item.EmailID, data.EmailSubject, content, "", "ExerciseJob", Convert.ToString(INDIAN_ZONE));
            }
        }
    }
}
