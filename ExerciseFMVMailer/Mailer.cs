using System;
using System.Data.SqlClient;
using System.Net.Http;
using System.Net.Http.Headers;

namespace ExerciseFMVMailer
{
    class Mailer
    {
        public static bool SendEmail(string email, string subject, string content, string attachment, string type)
        {
            try
            {//test
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://52.172.157.47/Auth/api/Mail/");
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
                        Type = type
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

        public static bool SendSMS(string number, string content, string type)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://52.172.157.47/Auth/api/SMS/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                SMSRequest request = new SMSRequest();
                request.Send_Msg = content;
                request.To_Mobile = number;

                var postTask = client.PostAsJsonAsync("SendSMS", request);
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<ApiAlertResponse>();
                    readTask.Wait();
                    resp = readTask.Result;
                    LogItem i = new LogItem
                    {
                        Content = request.Send_Msg,
                        IsSent = Convert.ToBoolean(resp.Status),
                        MobileNo = request.To_Mobile,
                        Token = "",
                        ResponseMessage = resp.Message,
                        Type = type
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

        public static bool SendEmailAll(string Token, string Name, string email, string subject, string content, string attachment, string type)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();

                client.BaseAddress = new Uri("http://52.172.157.47/Auth/api/Mail/");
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
                request.Body = content.Replace("((name))", Name);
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
                        Token = Token,
                        ResponseMessage = resp.Message,
                        Type = type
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

        public static void AlertLog(LogItem i)
        {
            try
            {
                Entities db = new Entities();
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
    public class LogItem
    {
        public string Token { get; set; }
        public string Type { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }
        public bool IsSent { get; set; }
        public string ResponseMessage { get; set; }
    }

    public class EmailRequest
    {
        public string ToEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Attachment { get; set; }
    }

    public class SMSRequest
    {
        public string To_Mobile { get; set; }
        public string Send_Msg { get; set; }
    }

    public class ApiAlertResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
    }

    public class EmailData
    {
        public string EmailContent { get; set; }
        public string EmailSubject { get; set; }
        public string Attachment { get; set; }
    }
    public class AllEmailsFormAUrl
    {
        public string EmployeeName { get; set; }
        public string EmpID { get; set; }
        //public DateTime CreatedDate { get; set; }
        public int FormAID { get; set; }
        public string OfficialEmailId { get; set; }

        //public int? VestingOptions { get; set; }
    }
    public class AllEmails
    {
        public string EmpID { get; set; }
        public string EmployeeName { get; set; }
        public string OfficialEmailId { get; set; }
        public string ExerciseNumber { get; set; }
        public DateTime ExerciseDate { get; set; }
        //public int? VestingOptions { get; set; }
    }
    public class AllEmailsFormCUrl
    {
        public string EmployeeName { get; set; }
        public string EmpID { get; set; }
        public DateTime CreatedDate { get; set; }
        public int FormCID { get; set; }
        public string OfficialEmailId { get; set; }
                
        //public int? VestingOptions { get; set; }
    }

    public class AllEmailsFormEUrl
    {
        public string EmployeeName { get; set; }
        public string EmpID { get; set; }
        public DateTime FormECreatedDate { get; set; }
        public string FormEID { get; set; }
        public string OfficialEmailId { get; set; }



        public string PrevFormEId { get; set; }
        public string FormStatus { get; set; }



        //public int? VestingOptions { get; set; }
    }

}
