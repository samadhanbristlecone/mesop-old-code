using ESOPMailer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VestingExpiryJob
{
    class Program
    {
        static void Main(string[] args)
        {
            Entities db = new Entities();
            List<Details> Expiries, Vestings = new List<Details>();
            int successful = 0;
            int failed = 0;
            EmailData expiryEmailData = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "ExpiryJob")
            ).FirstOrDefault();
            EmailData vestingEmailData = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
            new SqlParameter("mailer", "VestingJob")
            ).FirstOrDefault();
            Expiries = db.Database.SqlQuery<Details>("sp_getVestingExpiryDetails @Type",
            new SqlParameter("Type", "E")
            ).ToList();
            Vestings = db.Database.SqlQuery<Details>("sp_getVestingExpiryDetails @Type",
            new SqlParameter("Type", "V")
            ).ToList();
            if (Expiries != null)
            {
                foreach (Details d in Expiries)
                {
                    if (d.Options > 0)
                    {
                        //bool emailsent = Mailer.SendEmailAll(d.TokenNumber, d.EmpName, d.Email, expiryEmailData.EmailSubject, expiryEmailData.EmailContent.Replace("_DATE_",d.Today.ToString("dd-MMM-yyyy")).Replace("_NAME_",d.EmpName).Replace("_TOKEN_",d.TokenNumber).Replace("_OPTIONS_",d.Options.ToString()).Replace("_GRANTDATE_",d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_",d.ExpiryDate.ToString("dd-MMM-yyyy")), expiryEmailData.Attachment, "Expiry");
                        bool emailsent = Mailer.SendEmailAll(d.TokenNumber, d.EmpName, d.Email, expiryEmailData.EmailSubject, expiryEmailData.EmailContent.Replace("_DATE_", d.Today.ToString("dd-MMM-yyyy")).Replace("_NAME_", d.EmpName).Replace("_TOKEN_", d.TokenNumber).Replace("_OPTIONS_", d.Options.ToString()).Replace("_GRANTDATE_", d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_", d.ExpiryDate.ToString("dd-MMM-yyyy")).Replace("_VESTINGDATE_", d.VestingDate.ToString("dd-MMM-yyyy")), expiryEmailData.Attachment, "ExpiryJob");

                        // [Start] Mrise                      

                        //        MRiseDetResponse mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity, @TokenNumber",
                        //new SqlParameter("Activity", "MESOP Expiry"),
                        //new SqlParameter("TokenNumber", d.TokenNumber ?? (object)DBNull.Value)
                        //).FirstOrDefault();
                        //        if (mRiseDetResponse.isMnM == true)
                        //        {
                        //            string token_ = "0";
                        //            int x = 0;
                        //            if (Int32.TryParse(d.TokenNumber, out x))
                        //            {
                        //                token_ = Convert.ToInt32((x / 10000)).ToString();
                        //            }
                        //            mRiseDetResponse.Content = mRiseDetResponse.Content.Replace("_OPTIONS_", d.Options.ToString()).Replace("_GRANTDATE_", d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_", d.ExpiryDate.ToString("dd-MMM-yyyy")).Replace("_VESTINGDATE_", d.VestingDate.ToString("dd-MMM-yyyy"));
                        //            bool mrise = MriseAuth.GetServiceResponse(d.TokenNumber, Convert.ToInt32(token_ + d.ExpiryDate.ToString("ddMM")), mRiseDetResponse.Identifier, mRiseDetResponse.Content);

                        //        }

                        //        else
                        //        {

                        //        }

                        //[END] Mrise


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

                        bool personalemailsent = Mailer.SendEmailAll(d.TokenNumber, d.EmpName, d.PersonalEmail, expiryEmailData.EmailSubject, expiryEmailData.EmailContent.Replace("_DATE_", d.Today.ToString("dd-MMM-yyyy")).Replace("_NAME_", d.EmpName).Replace("_TOKEN_", d.TokenNumber).Replace("_OPTIONS_", d.Options.ToString()).Replace("_GRANTDATE_", d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_", d.ExpiryDate.ToString("dd-MMM-yyyy")).Replace("_VESTINGDATE_", d.VestingDate.ToString("dd-MMM-yyyy")), expiryEmailData.Attachment, "ExpiryJob");
                        if (personalemailsent)
                        {
                            Console.WriteLine("Email sent to '" + d.Email + "' successfully.");
                            successful++;
                        }
                        else
                        {
                            Console.WriteLine("Email sending to '" + d.Email + "' failed.");
                            failed++;
                        }

                        //bool smssent = Mailer.SendSMS(d.PhoneNo, d.Options.ToString()+" options which were granted to you on "+ d.GrantDate.ToString("dd-MMM-yyyy") + " and vested to you on "+ d.VestingDate.ToString("dd-MMM-yyyy") + " will expire on "+ d.ExpiryDate.ToString("dd-MMM-yyyy") + ". These options will be lapsed after the expiry date, please exercise options before expiry date", "ExpiryJob");
                        bool smssent = Mailer.SendSMS(d.PhoneNo, d.Options.ToString() + " options which were granted to you on " + d.GrantDate.ToString("dd-MMM-yyyy") + " and vested to you on " + d.VestingDate.ToString("dd-MMM-yyyy") + " will expire on " + d.ExpiryDate.ToString("dd-MMM-yyyy") + ". These options will be lapsed after the expiry date, please exercise options before expiry date", "ExpiryJob");
                        if (smssent)
                        {
                            Console.WriteLine("SMS sent to '" + d.PhoneNo + "' successfully.");
                            successful++;
                        }
                        else
                        {
                            Console.WriteLine("SMS sending to '" + d.PhoneNo + "' failed.");
                            failed++;
                        }

                        VestingExpiryWhatsApp.Send(d, "expiry_job");
                    }
                }
            }

            if (Vestings != null)
            {
                foreach (Details d in Vestings)
                {
                    if (d.Options > 0)
                    {
                        //bool emailsent = Mailer.SendEmailAll(d.TokenNumber, d.EmpName, d.Email, expiryEmailData.EmailSubject, expiryEmailData.EmailContent.Replace("_DATE_",d.Today.ToString("dd-MMM-yyyy")).Replace("_NAME_",d.EmpName).Replace("_TOKEN_",d.TokenNumber).Replace("_OPTIONS_",d.Options.ToString()).Replace("_GRANTDATE_",d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_",d.ExpiryDate.ToString("dd-MMM-yyyy")), expiryEmailData.Attachment, "Expiry");
                        bool emailsent = Mailer.SendEmailAll(d.TokenNumber, d.EmpName, d.Email, vestingEmailData.EmailSubject, vestingEmailData.EmailContent.Replace("_DATE_", d.Today.ToString("dd-MMM-yyyy")).Replace("_NAME_", d.EmpName).Replace("_TOKEN_", d.TokenNumber).Replace("_OPTIONS_", d.Options.ToString()).Replace("_GRANTDATE_", d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_", d.ExpiryDate.ToString("dd-MMM-yyyy")).Replace("_VESTINGDATE_", d.VestingDate.ToString("dd-MMM-yyyy")), vestingEmailData.Attachment, "VestingJob");

                        //[Start] mrise                      

                        //        MRiseDetResponse mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity, @TokenNumber",
                        //new SqlParameter("Activity", "MESOP Vesting"),
                        //new SqlParameter("TokenNumber", d.TokenNumber ?? (object)DBNull.Value)
                        //).FirstOrDefault();
                        //        if (mRiseDetResponse.isMnM == true)
                        //        {
                        //            string token_ = "0";
                        //            int x = 0;
                        //            if (Int32.TryParse(d.TokenNumber, out x))
                        //            {
                        //                token_ = Convert.ToInt32((x / 10000)).ToString();
                        //            }
                        //            mRiseDetResponse.Content = mRiseDetResponse.Content.Replace("_OPTIONS_", d.Options.ToString()).Replace("_GRANTDATE_", d.GrantDate.ToString("dd-MMM-yyyy")).Replace("_EXPIRYDATE_", d.ExpiryDate.ToString("dd-MMM-yyyy")).Replace("_VESTINGDATE_", d.VestingDate.ToString("dd-MMM-yyyy"));
                        //            bool mrise = MriseAuth.GetServiceResponse(d.TokenNumber, Convert.ToInt32(token_ + d.VestingDate.ToString("ddMM")), mRiseDetResponse.Identifier, mRiseDetResponse.Content);

                        //        }

                        //        else
                        //        {

                        //        }

                        //[END] Mrise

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
                        //bool smssent = Mailer.SendSMS(d.PhoneNo, d.Options.ToString()+" options which were granted to you on "+ d.GrantDate.ToString("dd-MMM-yyyy") + " and vested to you on "+ d.VestingDate.ToString("dd-MMM-yyyy") + " will expire on "+ d.ExpiryDate.ToString("dd-MMM-yyyy") + ". These options will be lapsed after the expiry date, please exercise options before expiry date", "ExpiryJob");
                        bool smssent = Mailer.SendSMS(d.PhoneNo, d.Options.ToString() + " options against grant date " + d.GrantDate.ToString("dd-MMM-yyyy") + " is vested to you on " + d.VestingDate.ToString("dd-MMM-yyyy") + " and are exercisable upto " + d.ExpiryDate.ToString("dd-MMM-yyyy") + ". Please exercise options before expiry date", "VestingJob");
                        if (smssent)
                        {
                            Console.WriteLine("SMS sent to '" + d.PhoneNo + "' successfully.");
                            successful++;
                        }
                        else
                        {
                            Console.WriteLine("SMS sending to '" + d.PhoneNo + "' failed.");
                            failed++;
                        }
                        VestingExpiryWhatsApp.Send(d, "vesting_job");
                    }
                }
            }
        }
    }
}
