using System;
using System.Collections.Generic;
using System.Configuration;
//using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
//using System.Configuration;
namespace ExerciseFMVMailer
{


    class Program
    {
        private static MRiseDetResponse MriseNotification;

        static void Main(string[] args)
        {
            //IsExerciseFMVMail();

            //IsFormCTransferMail();

            //DateTime moment = DateTime.Now;
            //// Year gets 1999.
            //int year = moment.Year;

            //// Month gets 1 (January).
            //int month = moment.Month;

            //// Day gets 13.
            //int day = moment.Day;

            //// Hour gets 3.
            //int hour = moment.Hour;

            //// Minute gets 57.
            //int minute = moment.Minute;

            //if(day==31 && month==3)
            //{
            //    IsFormETransferMail();
            //}

            IsFormETransferMail();

            //Console.ReadKey();
        }

        public static void IsExerciseFMVMail()
        {
            Entities db = new Entities();

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "ConfirmExerciseFMV")
            ).FirstOrDefault();
            List<AllEmails> list = db.Database.SqlQuery<AllEmails>("USP_ConfirmExerciseFMV").ToList();
            //List<AllEmails> list = new List<AllEmails>();

            int emailcount = list.Count;
            int successful = 0;
            int failed = 0;


            for (int i = 0; i < emailcount; i++)
            {

                Console.WriteLine("Processing " + (i + 1).ToString() + " of " + emailcount.ToString());
                //bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmpName, list[i].OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_NAME_", list[i].EmpName).Replace("_EMAIL_", list[i].OfficialEmailId).Replace("_TOKEN_", list[i].EmpID).Replace("_OPTIONS_", list[i].VestingOptions.ToString()), data.Attachment, mailertype);
                bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmployeeName, list[i].OfficialEmailId, data.EmailSubject.Replace("_Date_", list[i].ExerciseDate.ToString("dd-MMM-yyyy")), data.EmailContent.Replace("_Date_", list[i].ExerciseDate.ToString("dd-MMM-yyyy")).Replace("_ExerciseID_", list[i].ExerciseNumber).Replace("_FirstName_", list[i].EmployeeName), data.Attachment, "ConfirmExerciseFMV");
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

        public static void IsFormCTransferMail()
        {
            Entities db = new Entities();

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "FormCCreated_10Lakhs")
            ).FirstOrDefault();
            List<AllEmailsFormCUrl> list = db.Database.SqlQuery<AllEmailsFormCUrl>("USP_FormCTransferMail").ToList();
            //List<AllEmails> list = new List<AllEmails>();

            int emailcount = list.Count;
            int successful = 0;
            int failed = 0;


            for (int i = 0; i < emailcount; i++)
            {
                string str = ConfigurationManager.AppSettings["FormCUrl"] + list[i].FormCID.ToString();
                Console.WriteLine("Processing " + (i + 1).ToString() + " of " + emailcount.ToString());
                //bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmpName, list[i].OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_NAME_", list[i].EmpName).Replace("_EMAIL_", list[i].OfficialEmailId).Replace("_TOKEN_", list[i].EmpID).Replace("_OPTIONS_", list[i].VestingOptions.ToString()), data.Attachment, mailertype);
                bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmployeeName, list[i].OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_DATE_", list[i].CreatedDate.ToString("dd-MMM-yyyy")).Replace("_FormCID_", list[i].FormCID.ToString()).Replace("_NAME_", list[i].EmployeeName).Replace("_TOKEN_", list[i].EmpID).Replace("_FormCLink_", str), data.Attachment, "FormCCreated_10Lakhs");
                if (emailsent)
                {
                    Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");

                    db.Database.ExecuteSqlCommand("USP_FormCUpdateMailURL @FormCID", new SqlParameter("FormCID", list[i].FormCID));

                    //[Start]Mrise Notification above 10 Lakhs

                    bool sendMRise = true;
                    MRiseDetResponse mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity, @TokenNumber",
                    new SqlParameter("Activity", "MESOP Above 10 Lakhs"),
                    new SqlParameter("TokenNumber", list[i].EmpID)
                    ).FirstOrDefault();
                    if (mRiseDetResponse.isMnM == true)
                    {
                        string content = MriseNotification.Content;

                        bool mrise = MriseAuth.GetServiceResponse(list[i].EmpID, list[i].FormCID, mRiseDetResponse.Identifier, content);
                    }

                    else
                    {                

                        //bool mrise = MriseAuth.GetServiceResponse(item.TokenNumber, Convert.ToInt32(item.ExerciseNumber), mRiseDetResponse.Identifier, content;
                    }


                    //[End] Mrise Notification above 10 Lakhs

                    successful++;
                    ///
                }
                else
                {
                    Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                    failed++;
                }
            }
            Console.WriteLine("Completed! " + successful.ToString() + " sent, " + failed.ToString() + " failed.\r\nPress any key to exit.");
        }

        public static void IsFormETransferMail()
        {
            Entities db = new Entities();
            //Get All Designated Person End of Finicail Year 31 March till 7 PM
            db.Database.ExecuteSqlCommand("SP_FormEDesignatedEmp");

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "FormECreated")
            ).FirstOrDefault();

            List<AllEmailsFormEUrl> list = db.Database.SqlQuery<AllEmailsFormEUrl>("USP_FormEAnnaulMail").ToList();
            int emailcount = list.Count;
            int successful = 0;
            int failed = 0;

            for (int i = 0; i < emailcount; i++)
            {
                string str = ConfigurationManager.AppSettings["FormEUrl"] + list[i].FormEID.ToString();

                string prv = string.Empty;

                if (list[i].PrevFormEId == null)
                {
                    prv = str + "&PrevFromEId=" + "" + "&formStatus=" + list[i].FormStatus.ToString();
                }
                else
                {
                    prv = str + "&PrevFromEId=" + list[i].PrevFormEId.ToString() + "&formStatus=" + list[i].FormStatus.ToString();
                }

                bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmployeeName, list[i].OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_DATE_", list[i].FormECreatedDate.ToString("dd-MMM-yyyy")).Replace("_FormEID_", list[i].FormEID.ToString()).Replace("_NAME_", list[i].EmployeeName).Replace("_TOKEN_", list[i].EmpID).Replace("_Link_", prv).Replace("_Year_", DateTime.Now.Year.ToString()), data.Attachment, "FormECreated");
                if (emailsent)
                {
                    Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");
                    db.Database.ExecuteSqlCommand("USP_FormEUpdateMailURL @FormEID", new SqlParameter("FormEID", list[i].FormEID));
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






        public static void Apologymail()
        {
            Entities db = new Entities();



            //Get All Designated Person End of Finicail Year 31 March till 7 PM
            //db.Database.ExecuteSqlCommand("SP_FormEDesignatedEmp");





            //EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            //new SqlParameter("mailer", "FormECreated")
            //).FirstOrDefault();



            //List<AllEmailsFormEUrl> list = db.Database.SqlQuery<AllEmailsFormEUrl>("USP_FormEAnnaulMail").ToList();
            List<string> list = new List<string>();
            //list.Add("bhojraj.singh@bristlecone.com");
            //list.Add("arya.naik@bristlecone.com");
            //list.Add("puri.dhobi@bristlecone.com");



            list.Add("pravinshah14@gmail.com");
            list.Add("ashoksingh2711@gmail.com");
            list.Add("200936@mahindra.com");




            int emailcount = list.Count;
            int successful = 0;
            int failed = 0;




            for (int i = 0; i < emailcount; i++)
            {

                bool emailsent = Mailer.SendEmailAll("", "", list[i], "RE: Annual Disclosure in Form E - Code of Conduct for Prevention of Insider Trading in Securities of Mahindra & Mahindra Limited", "Dear Sir,</br></br>The email on Annual Disclosure Form E was sent by mistake while testing the server by the Development team.</br></br>You may please ignore the same.</br></br>Apologies for any inconvenience caused.</br></br>Regards</br></br>MESOP Portal Team.", "", "FormECreated");
                if (emailsent)
                {
                    Console.WriteLine("Email sent to '" + list[i] + "' successfully.");



                    //db.Database.ExecuteSqlCommand("USP_FormEUpdateMailURL @FormEID", new SqlParameter("FormEID", list[i].FormEID));



                    successful++;
                }
                else
                {
                    Console.WriteLine("Email sending to '" + list[i] + "' failed.");
                    failed++;
                }
            }
            Console.WriteLine("Completed! " + successful.ToString() + " sent, " + failed.ToString() + " failed.\r\nPress any key to exit.");
        }


        public static void IsFormATransferMail()
        {
            Entities db = new Entities();

            //Get Form A Id
            //int FormAId = db.Database.SqlQuery<int>("usp_GetFormAId @TokenId",
            //new SqlParameter("TokenId", empMaster.EmpID)).FirstOrDefault();                                      

            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "FormACreated")
            ).FirstOrDefault();

            List<AllEmailsFormAUrl> list = db.Database.SqlQuery<AllEmailsFormAUrl>("USP_FormATransferMail2days").ToList();        


            int emailcount = list.Count;
            int successful = 0;
            int failed = 0;


            for (int i = 0; i < emailcount; i++)
            {
                string str = ConfigurationManager.AppSettings["FormAUrl"] + list[i].FormAID.ToString();

                bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmployeeName, list[i].OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_Link_", str).Replace("_NAME_", list[i].EmployeeName), data.Attachment, "FormACreated");
                if (emailsent)
                {
                    //Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");

                    //db.Database.ExecuteSqlCommand("USP_FormAUpdateMailURL @FormAID", new SqlParameter("FormAID", list[i].FormAID));

                    successful++;
                }
                else
                {
                    //Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                    failed++;
                }
            }
            Console.WriteLine("Completed! " + successful.ToString() + " sent, " + failed.ToString() + " failed.\r\nPress any key to exit.");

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
