using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PaymentPendingNotification.Mailer;

namespace PaymentPendingNotification
{
    class Program
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        static void Main(string[] args)
        {
            Entities db = new Entities();
            try
            {
                List<PayUPendingExerciseDetails> payu = new List<PayUPendingExerciseDetails>();
                payu = db.Database.SqlQuery<PayUPendingExerciseDetails>("[DBO].[GetPendingPaymentByExerciseDate]"
                     ).ToList();

                if (payu.Count > 0)
                {
                    foreach (PayUPendingExerciseDetails item in payu)
                    {
                        PaymentPendingWhatsApp.Send(item);

                        if (item.ExerciseNumber != null && item.OfficialEmailID != null)
                        {
                            string etype = (item.ReminderDays == 15) ? "PaymentPendingin15" : (item.ReminderDays == 21) ? "PaymentPendingin21" : (item.ReminderDays == 28) ? "PaymentPendingin28" : "";

                            ////mrise api
                            //string mtype = (item.ReminderDays == 15) ? "MESOP Pending Payment 15" : (item.ReminderDays == 21) ? "MESOP Pending Payment 21" : (item.ReminderDays == 28) ? "MESOP Pending Payment 28" : "";

                            EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                            new SqlParameter("mailer", etype)
                            ).FirstOrDefault();

                            //        //mrise api
                            //        bool sendMRise = true;
                            //        MRiseDetResponse mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity, @TokenNumber",
                            //        new SqlParameter("Activity", mtype),
                            //        new SqlParameter("TokenNumber", item.TokenNumber)
                            //        ).FirstOrDefault();
                            //        if (mRiseDetResponse.isMnM == true)
                            //        {
                            //            sendMRise = true;
                            //        }

                            if (item.ReminderDays == 15 || item.ReminderDays == 21)
                            {
                                if (item.LapseExists != null)
                                {
                                    if (item.LapseExists == true)
                                    {
                                        data.EmailContent = data.EmailContent.Replace("reversal", "lapse");

                                        //mrise api
                                        //if (sendMRise == true)
                                        //{
                                        //    mRiseDetResponse.Content.Replace("reversal", "lapse");
                                        //}
                                    }
                                }
                            }
                            else
                            {
                                if (item.LapseExists != null)
                                {
                                    if (item.LapseExists == true)
                                    {
                                        data.EmailContent = data.EmailContent.Replace("reversed", "lapsed").Replace("You can exercise the options on a later date before the expiry date.", "Once the options are lapsed, they cannot be exercised anymore.");

                                        //mrise api
                                        //if (sendMRise == true)
                                        //{
                                        //    mRiseDetResponse.Content.Replace("reversed", "lapsed").Replace("You can exercise the options on a later date before the expiry date.", "Once the options are lapsed, they cannot be exercised anymore.");
                                        //}
                                    }
                                }
                            }

                            string content = data.EmailContent.Replace("_EmployeeName_", item.EmployeeName).Replace("_ExerciseOptions_", Convert.ToString(item.ExerciseOptions)).Replace("_ExerciseDate_", Convert.ToDateTime(item.ExerciseDate).ToString("dd/MM/yyyy")).Replace("_ExerciseNumber_", item.ExerciseNumber);

                            ////mrise api
                            //string mcontent = "";
                            //if (sendMRise == true)
                            //{
                            //    mcontent = mRiseDetResponse.Content.Replace("_EmployeeName_", item.EmployeeName).Replace("_ExerciseOptions_", Convert.ToString(item.ExerciseOptions)).Replace("_ExerciseDate_", Convert.ToDateTime(item.ExerciseDate).ToString("dd/MM/yyyy")).Replace("_ExerciseNumber_", item.ExerciseNumber);
                            //}

                            List<string> CC = new List<string>();
                            if (item.ReminderDays == 28)
                            {
                                CC.Add("mesophelpdesk@mahindra.com");
                                CC.Add("chitnis.neha@mahindra.com");
                                CC.Add("parab.rajesh@mahindra.com");

                            }
                            bool emailsent = Mailer.SendEmail(item.OfficialEmailID, data.EmailSubject, content, null, etype, Convert.ToString(INDIAN_ZONE), CC, item.TokenNumber);

                            ////mrise api
                            //if (sendMRise == true)
                            //{
                            //    bool mrise = MriseAuth.GetServiceResponseActionable(item.TokenNumber, Convert.ToInt32(item.ExerciseNumber), mRiseDetResponse.Identifier, mcontent, "https://mesop.in/#/exercise-now-multi/pending-transaction");
                            //}
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Data not available");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
