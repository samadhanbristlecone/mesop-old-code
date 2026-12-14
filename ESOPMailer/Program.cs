using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ESOPMailer
{
    class Program
    {
        static void Main(string[] args)
        
        {
            Entities db = new Entities();

            ////SMS

            //List<string> SMSNumbers = db.Database.SqlQuery<string>("usp_AllMobileDetails").ToList();
            ////List<string> SMSNumbers = new List<string>();
            ////SMSNumbers.Add("9960097184");
            ////SMSNumbers.Add("9819025542");
            ////SMSNumbers.Add("7869483161");

            //foreach (string m in SMSNumbers)
            //{
            //    bool emailsent = Mailer.SendSMS(m, "Please ignore the auto generated email received from ESOP-DONOTREPLY email ID on 6th January, 2021. Kindly note that the trading window shall remain closed till 7th February, 2021 as previously communicated.", "TradingError");
            //    if (emailsent)
            //    {
            //        Console.WriteLine("SMS sent to '" + m + "' successfully.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("SMS sending to '" + m + "' failed.");
            //    }
            //}
            ////SMS End

            Console.WriteLine("Welcome to M-ESOP Mailer!");
            Console.WriteLine("Enter the name of the mailer you wish to send.");
            string mailertype = Console.ReadLine();
            if (mailertype == "")
            {
                Console.WriteLine("No mailer found with that name. Press any key to exit.");
            }
            else
            {

                bool exists = false;
                try
                {
                    exists = db.Database.SqlQuery<bool>("usp_CheckMailerExists @mailer",
            new SqlParameter("mailer", mailertype)
            ).FirstOrDefault();
                }
                catch (Exception ex)
                {

                }
                if (!exists)
                {
                    Console.WriteLine("No active mailer found with that name. Press any key to exit.");
                }
                else
                {


                    Console.WriteLine("Do you wish to send the mailer to all ESOP holders or to a selected few?\r\nEnter 1 for all or 2 for selected few.");
                    string sendto = Console.ReadLine();
                    if (sendto == "1")
                    {
                        if (ConfigurationManager.AppSettings["IsSendToAllActive"] != "1")
                        {
                            Console.WriteLine("Send to all is currently not active. Press any key to exit.");
                        }
                        else
                        {
                            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", mailertype)
            ).FirstOrDefault();
                            List<AllEmails> list = db.Database.SqlQuery<AllEmails>("usp_AllEmailIdDetails").ToList();
                            //List<AllEmails> list = new List<AllEmails>();
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "60106",
                            //    EmpName = "Shannan Alphonso",
                            //    OfficialEmailId = "shannan.alphonso2@bcone.com"
                            //});
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "666666",
                            //    EmpName = "Nishad Lad",
                            //    OfficialEmailId = "nishad.lad@bcone.com"
                            //});
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "909329",
                            //    EmpName = "Rajesh Parab",
                            //    OfficialEmailId = "parab.rajesh@mahindra.com"
                            //});
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "909329",
                            //    EmpName = "Rajesh Parab",
                            //    OfficialEmailId = "parab.rajesh@mahindra.com"
                            //});
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "666666",
                            //    EmpName = "sameer Kulkarni",
                            //    OfficialEmailId = "kulkarni.sameer@mahindra.com"
                            //});
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "666666",
                            //    EmpName = "Shruti Bugde",
                            //    OfficialEmailId = "bugde.shruti@mahindra.com"
                            //});
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "666666",
                            //    EmpName = "Hemangi Patil",
                            //    OfficialEmailId = "patil.hemangi2@mahindra.com"
                            //});
                            //list.Add(new AllEmails
                            //{
                            //    EmpID = "666666",
                            //    EmpName = "Anita Halbe",
                            //    OfficialEmailId = "halbe.anita@mahindra.com"
                            //});
                            int emailcount = list.Count;
                            int successful = 0;
                            int failed = 0;
                            for (int i = 0; i < emailcount; i++)
                            {
                                Console.WriteLine("Processing " + (i + 1).ToString() + " of " + emailcount.ToString());
                                //bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmpName, list[i].OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_NAME_", list[i].EmpName).Replace("_EMAIL_", list[i].OfficialEmailId).Replace("_TOKEN_", list[i].EmpID).Replace("_OPTIONS_", list[i].VestingOptions.ToString()), data.Attachment, mailertype);
                                bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmpName, list[i].OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("((name))", list[i].EmpName), data.Attachment, mailertype);
                                if (emailsent)
                                {
                                    Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");
                                    successful++;
                                }
                                else
                                {
                                    Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                                    failed++;
                                }
                            }
                            Console.WriteLine("Completed! " + successful.ToString() + " sent, " + failed.ToString() + " failed.\r\nPress any key to exit.");

                        }
                    }
                    else if (sendto == "2")
                    {
                        Console.WriteLine("Enter email addresses seperated by ','.");
                        string rawemails = Console.ReadLine();
                        EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", mailertype)
            ).FirstOrDefault();
                        if (rawemails.Contains(","))
                        {
                            string[] emails = rawemails.Split(',');
                            bool validemails = true;
                            foreach (string id in emails)
                            {
                                if (!IsEmailValid(id))
                                {
                                    validemails = false;
                                    Console.WriteLine("Invalid input. Press any key to exit.");
                                    break;
                                }
                            }
                            if (validemails)
                            {

                                int emailcount = emails.Length;
                                int successful = 0;
                                int failed = 0;
                                for (int i = 0; i < emailcount; i++)
                                {
                                    Console.WriteLine("Processing " + (i + 1).ToString() + " of " + emailcount.ToString());
                                    bool emailsent = Mailer.SendEmail(emails[i], data.EmailSubject, data.EmailContent, data.Attachment, mailertype);
                                    if (emailsent)
                                    {
                                        Console.WriteLine("Email sent to '" + emails[i] + "' successfully.");
                                        successful++;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Email sending to '" + emails[i] + "' failed.");
                                        failed++;
                                    }
                                }
                                Console.WriteLine("Completed! " + successful.ToString() + " sent, " + failed.ToString() + " failed.\r\nPress any key to exit.");
                            }
                        }
                        else
                        {
                            if (IsEmailValid(rawemails))
                            {
                                bool emailsent = Mailer.SendEmail(rawemails, data.EmailSubject, data.EmailContent, data.Attachment, mailertype);
                                if (emailsent)
                                {
                                    Console.WriteLine("Email sent to '" + rawemails + "' successfully.");
                                }
                                else
                                {
                                    Console.WriteLine("Email sending to '" + rawemails + "' failed.");
                                }
                                Console.WriteLine("Completed!\r\nPress any key to exit.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid input. Press any key to exit.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Press any key to exit.");
                    }
                }
            }
            Console.ReadKey();
        }

        static bool IsEmailValid(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

    }
}
