using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VestingNotificationJob
{
    class Program
    {
        static void Main(string[] args)
        {
            Entities db = new Entities();
            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "Vesting")
            ).FirstOrDefault();
            List<VestingNotifications> list = db.Database.SqlQuery<VestingNotifications>("usp_GetVestingNotifications").ToList();
            if(list!=null)
            {
                if(list.Count>0)
                {
                    foreach(VestingNotifications item in list)
                    {
                        if(item.Email!=null)
                        {
                            string content = data.EmailContent.Replace("_VESTDATE_", item.VestingDate.ToString("dd/MMM/yyyy")).Replace("_NAME_", item.Name).Replace("_SCHEMENAME_", item.SchemeName).Replace("_GRANTDATE_", item.GrantDate.ToString("dd/MMM/yyyy")).Replace("_OPTIONS_", item.VestingOptions.ToString()).Replace("_PRICE_", item.ExercisePrice.ToString()).Replace("_EXPIRY_", item.ExpiryDate.ToString("dd/MMM/yyyy")); 
                            bool emailsent = Mailer.SendEmail(item.Email, data.EmailSubject, content, "", "Vesting");
                            if (emailsent)
                            {
                                Console.WriteLine("Email sent to "+ item.Email);
                            }
                            else
                            {
                                Console.WriteLine("Email sending failed for "+ item.Email);
                            }
                        }
                    }
                    //string content = data.EmailContent.Replace("_VESTDATE_", list[0].VestingDate.ToString("dd/MMM/yyyy")).Replace("_NAME_", "Shannan Alphonso").Replace("_SCHEMENAME_", list[0].SchemeName).Replace("_GRANTDATE_", list[0].GrantDate.ToString("dd/MMM/yyyy")).Replace("_OPTIONS_", list[0].VestingOptions.ToString()).Replace("_PRICE_", list[0].ExercisePrice.ToString());
                    //bool emailsent = Mailer.SendEmail("shannan.alphonso2@bcone.com", data.EmailSubject, content, "", "Vesting");
                    //if (emailsent)
                    //{
                    //    Console.WriteLine("Email sent to shannan.alphonso2@bcone.com");
                    //}
                    //else
                    //{
                    //    Console.WriteLine("Email sending failed for shannan.alphonso2@bcone.com");
                    //}
                }
            }
            //Console.ReadKey();
        }
    }
}
