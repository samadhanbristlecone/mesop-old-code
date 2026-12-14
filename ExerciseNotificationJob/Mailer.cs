using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ExerciseNotificationJob
{
    class Mailer
    {
        public static bool SendEmail(string email, string subject, string content, string attachment, string type, string date)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://104.211.76.95/Auth/api/Mail/"); //prod
              //  client.BaseAddress = new Uri("http://52.172.157.47/Auth/api/Mail/");// UAT
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                EmailRequest request = new EmailRequest();
                request.ToEmail = email;
                request.Subject = subject;
                request.Attachment = attachment;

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


        public class EmployeeDetails
        {
            public string Token { get; set; }
            public string FirstName { get; set; }
            public string EmailID { get; set; }
            
        }

        public class ExerciseDetails
        {
            public DateTime GrantDate { get; set; }

            public int EmployeeVestingOptionsId { get; set; }
            public DateTime VestingDate { get; set; }
            public DateTime ExpiryDate { get; set; }
            public string Token { get; set; }
            public int NoOfOptions { get; set; }          
           
            public int ExpiringIn { get; set; }
            public int SchemeId { get; set; }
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

        public static void AlertLog(LogItem i)
        {
            try
            {
                ExerciseNotificationJob.Entities db = new ExerciseNotificationJob.Entities();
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
    }
}
