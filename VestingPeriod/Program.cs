using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static VestingPeriod.Mailer;

namespace VestingPeriod
{
    class Program
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        static void Main(string[] args)
        {
            Entities db = new Entities();

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "VestingPeriod")
            ).FirstOrDefault();

            List<EmployeeDetails> empdet = db.Database.SqlQuery<EmployeeDetails>("[DBO].[usp_getevestingperiodemployees]").ToList();

            int emailcount = empdet.Count;

            StringBuilder html = new StringBuilder();
            string content = "";


            foreach (EmployeeDetails item in empdet)
            {
                if (item.TokenNumber != null)
                {
                    List<VestingDetails> vestings = db.Database.SqlQuery<VestingDetails>("usp_GetVestingPeriod @TokenNumber",
                    new SqlParameter("TokenNumber", item.TokenNumber)
                    ).ToList();

                    if (vestings != null && vestings.Count > 0)
                    {
                        content = data.EmailContent.Replace("_FirstName_", item.FirstName).Replace("_GrantName_", vestings[0].GrantName).Replace("_GrantDate_", Convert.ToString(vestings[0].GrantDate)).Replace("_ExpiryDate_", Convert.ToString(vestings[0].ExpiryDate));

                        bool emailsent = Mailer.SendEmail(item.EmailID, data.EmailSubject, content, "", "VestingPeriod", Convert.ToString(INDIAN_ZONE));
                    }
                }

               
            }
        }
    }
}
