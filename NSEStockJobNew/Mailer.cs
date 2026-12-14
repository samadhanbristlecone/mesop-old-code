using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace NSEStockJobNew
{

    class Mailer
    {
        public static string dt = DateTime.Now.ToString("yyyy/MM/dd");
        public static bool SendEmail(string email, string subject, string content, string attachment, string type, string date)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                //client.BaseAddress = new Uri("http://10.228.0.9/Auth/api/Mail/"); //UATnew

                client.BaseAddress = new Uri("http://10.231.0.118/Auth/api/Mail/"); //PRODnew

                //client.BaseAddress = new Uri("https://104.211.76.95/Auth/api/Mail/"); //PROD old
                //client.BaseAddress = new Uri ("http://52.172.157.47/Auth/api/Mail/");// UAT old
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                EmailRequest request = new EmailRequest();
                request.ToEmail = email;
                request.Subject = subject;
                request.Attachment = attachment;
                //if (Type == "ShareTransferE"/* || Type == "ShareTransferK"*/)
                //{
                //    DateTime dt = DateTime.Now;
                //    if (ai.ExerciseDate != null)
                //    {
                //        dt = ai.ExerciseDate ?? DateTime.Now;
                //    }
                //    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", dt.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", ai.Options.ToString());
                //}
                //else
                //{
                //    request.Body = ai.EmailContent;
                //}
                request.Body = content;
                var postTask = client.PostAsJsonAsync("SendEmail", request);
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<ApiAlertResponse>();
                    readTask.Wait();
                    resp = readTask.Result;
                    LogItem i = new LogItem
                    {
                        Content = request.Body,
                        IsSent = Convert.ToBoolean(resp.Status),
                        Email = email,
                        Token = "",
                        ResponseMessage = resp.Message,
                        Type = type,
                        Date = date
                    };
                    AlertLog(i);
                    SubmitFMVMailer(i);
                    return Convert.ToBoolean(resp.Status);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static void AlertLog(LogItem i)
        {
            try
            {
                NSEStockJobNew.Entities db = new NSEStockJobNew.Entities();
                db.Database.ExecuteSqlCommand(
                                           "usp_logAlert @Token, @MobileNo, @Email, @Content, @IsSent, @Type, @ResponseMessage",
                                                       new SqlParameter("@Token", i.Token),
                                                       new SqlParameter("@MobileNo", i.MobileNo ?? (object)DBNull.Value),
                                                       new SqlParameter("@Email", i.Email),
                                                       new SqlParameter("@Content", i.Content),
                                                       new SqlParameter("@IsSent", i.IsSent),
                                                       new SqlParameter("@Type", i.Type),
                                                       new SqlParameter("@ResponseMessage", i.ResponseMessage)
                                                       );
            }
            catch (Exception ex)
            {

            }


        }

        public static void SubmitFMVMailer(LogItem i)
        {
            try
            {
                NSEStockJobNew.Entities db = new NSEStockJobNew.Entities();
                db.Database.ExecuteSqlCommand(
                                           "sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",

                                                       new SqlParameter("@IsSent", i.IsSent),
                                                       new SqlParameter("@Date", dt),
                                                       new SqlParameter("@ResponseMessage", i.ResponseMessage),
                                                       new SqlParameter("@Email", i.Email),
                                                       new SqlParameter("@NSEResponse", string.Empty),
                                                       new SqlParameter("@BSEResponse", string.Empty),
                                                       new SqlParameter("@Mode", i.Type == "FMV" ? "LOG" : "FAILLOG"),
                                                       new SqlParameter("@Type", string.Empty)
                                                       );
            }
            catch (Exception ex)
            {

            }


        }

        public class LogItem
        {
            public string Token { get; set; }
            public string Type { get; set; }
            public string MobileNo { get; set; }
            public string Email { get; set; }
            public string Content { get; set; }
            public bool IsSent { get; set; }
            public string ResponseMessage { get; set; }
            public string Date { get; set; }
        }

        public class EmailData
        {
            public string EmailContent { get; set; }
            public string EmailSubject { get; set; }
            public string Attachment { get; set; }
        }


        public class ApiAlertResponse
        {
            public int Status { get; set; }
            public string Message { get; set; }
        }

        public class EmailRequest
        {
            public string ToEmail { get; set; }
            public string Subject { get; set; }
            public string Body { get; set; }
            public string Attachment { get; set; }
        }

        public class NotificationEmail
        {
            public string OfficialEmailID { get; set; }
        }

    }

}
