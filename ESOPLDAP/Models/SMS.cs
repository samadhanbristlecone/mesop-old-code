using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Data.SqlClient;
using ESOPLDAP;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ESOP.Models
{
    public class SMS
    {
        esopdbEntities db = new esopdbEntities();
        public void SMSSend(string To, string Text)
        {
            try
            {
                //1207161789850637354
                if (To != "" && Text != "")
                {
                    string url = "https://alerts.solutionsinfini.com/api/v4/?method=sms&api_key=A62fb0e07c8df6a0ec19e6113d07b0679&to=" + To + "&sender=ESOPMM&template_id=1207161789850637354&message=" + Text;

                    HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(url);
                    NetworkCredential myCred = new NetworkCredential("empbenefit", "Mahindra@123");
                    //Get response from the SMS Gateway Server and read the answer
                    HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                    System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                    string responseString = respStreamReader.ReadToEnd();
                    respStreamReader.Close();
                    myResp.Close();

                  

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public async Task<string> HeloSMSAPi(string PhoneNo, string m)
        //{
        //    var url = "https://app.helo.ai/sms/submit";
        //    var responseContent = string.Empty;
        //    try
        //    {
        //        HttpClient client = new HttpClient();
        //        SMSRequest smsreq = new SMSRequest();
        //        List<SMSList> smsdata = db.Database.SqlQuery<SMSList>("gethelosmstemplates @Type",
        //                         new SqlParameter("Type", "1207161789850637354")
        //                         ).ToList();

        //        if (smsdata.Count > 0)
        //        {
        //            var requestPayload = new
        //            {
        //                msg_type = smsdata[0].msg_type,
        //                unicode = smsdata[0].unicode,
        //                list = new[] {
        //            new {
        //                d = PhoneNo,
        //                s = smsdata[0].s,
        //                m = m,
        //                dlt_templateid = smsdata[0].dlt_templateid
        //            }
        //        }
        //            };

        //            string json = JsonConvert.SerializeObject(requestPayload);
        //            var content1 = new StringContent(json, Encoding.UTF8, "application/json");

        //            esopdbEntities db = new esopdbEntities();
        //            db.Database.ExecuteSqlCommand(
        //                "usphelosmslogs @d, @s, @TemplateID,@m,@unicode, @msg_type",
        //                new SqlParameter("@d", PhoneNo ?? (object)DBNull.Value),
        //                new SqlParameter("@s", smsdata[0].s ?? (object)DBNull.Value),
        //                new SqlParameter("@TemplateID", "1207161789850637354"),
        //                new SqlParameter("@m", m),
        //                new SqlParameter("@unicode", smsdata[0].unicode),
        //                new SqlParameter("@msg_type", smsdata[0].msg_type)
        //            );

        //            var request = new HttpRequestMessage(HttpMethod.Post, url);
        //            request.Headers.Add("apikey", "b003707a64c373ae0ffcf71605c2c707");
        //            request.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        //            // Delay for 2 minutes (120 seconds) before sending the request
        //            var expirationTime = TimeSpan.FromMinutes(2);
        //            var expirationDelay = Task.Delay(expirationTime);

        //            // send the request and get the response
        //            var responseTask = client.SendAsync(request);

        //            // Wait for either the response or the expiration of the 2-minute timer
        //            var completedTask = await Task.WhenAny(responseTask, expirationDelay);

        //            if (completedTask == responseTask)
        //            {
        //                // Response received within the expiration time
        //                var response = await responseTask;
        //                responseContent = await response.Content.ReadAsStringAsync();
        //            }
        //            else
        //            {
        //                // Timer expired before receiving the response
        //                // Handle the expiration logic here
        //                // For example, you can throw an exception or return an error message
        //                throw new TimeoutException("OTP request timed out.");
        //            }
        //        }

        //        return responseContent;
        //    }
        //    catch (Exception ex)
        //    {
        //       // throw ex;
        //    }
        //}


           public async Task<string> HeloSMSAPi(string PhoneNo, string m)
           {
               var url = "https://app.helo.ai/sms/submit";
               var responseContent = string.Empty;
               try
               {
               HttpClient client = new HttpClient();
               SMSRequest smsreq = new SMSRequest();
               List<SMSList> smsdata = db.Database.SqlQuery<SMSList>("gethelosmstemplates @Type",
                                new SqlParameter("Type", "1207170721757262913") //1207169321799551396
                                ).ToList();

                   if (smsdata.Count > 0)
                   {

                       var requestPayload = new
                       {
                           msg_type = smsdata[0].msg_type,
                           unicode = smsdata[0].unicode,

                           list = new[] {
                                                    new {
                                                           d = PhoneNo,
                                                           s = smsdata[0].s,
                                                           m=m,
                                                           dlt_templateid = smsdata[0].dlt_templateid
                                                       }
                                               }
                       };


                       string json = JsonConvert.SerializeObject(requestPayload);
                       var content1 = new StringContent(json, Encoding.UTF8, "application/json");

                       esopdbEntities db = new esopdbEntities();
                       db.Database.ExecuteSqlCommand(
                                                  "usphelosmslogs @d, @s, @TemplateID,@m,@unicode, @msg_type",
                                                              new SqlParameter("@d", PhoneNo ?? (object)DBNull.Value),
                                                              new SqlParameter("@s", smsdata[0].s ?? (object)DBNull.Value),
                                                             new SqlParameter("@TemplateID", "1207169321799551396"),
                                                               new SqlParameter("@m", m),
                                                             new SqlParameter("@unicode", smsdata[0].unicode),
                                                              new SqlParameter("@msg_type", smsdata[0].msg_type)
                                                              );

                       var request = new HttpRequestMessage(HttpMethod.Post, url);
                       request.Headers.Add("apikey", "b003707a64c373ae0ffcf71605c2c707");
                       request.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                       // send the request and get the response
                       var response = await client.SendAsync(request);
                       // read the response content as a string
                        responseContent = await response.Content.ReadAsStringAsync();

                   }
               return responseContent;

               }

               catch (Exception ex)
               {
                   throw ex;
               }


           }

        public async Task<string> HeloSMSAPi2(string PhoneNo, string m)
        {
            var url = "https://app.helo.ai/sms/submit";
            var responseContent = string.Empty;
            try
            {
                SMSRequest smsreq = new SMSRequest();
                List<SMSList> smsdata = db.Database.SqlQuery<SMSList>("gethelosmstemplates @Type",
                                 new SqlParameter("Type", "1207170721757262913") // 1207169321799551396
                                 ).ToList();

                if (smsdata.Count > 0)
                {
                    var requestPayload = new
                    {
                        msg_type = smsdata[0].msg_type,
                        unicode = smsdata[0].unicode,

                        list = new[] {
                    new {
                            d = PhoneNo,
                            s = smsdata[0].s,
                            m=m,
                            dlt_templateid = smsdata[0].dlt_templateid
                        }
                }
                    };

                    string json = JsonConvert.SerializeObject(requestPayload);

                    // Create the request
                    var httpRequest = (HttpWebRequest)WebRequest.Create(url);
                    httpRequest.Method = "POST";
                    httpRequest.ContentType = "application/json";
                    httpRequest.Headers.Add("apikey", "b003707a64c373ae0ffcf71605c2c707");

                    // Write the JSON payload to the request stream
                    using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
                    {
                        streamWriter.Write(json);
                    }

                    // Get the response
                    using (var httpResponse = await httpRequest.GetResponseAsync() as HttpWebResponse)
                    {
                        if (httpResponse.StatusCode == HttpStatusCode.OK)
                        {
                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                            {
                                responseContent = await streamReader.ReadToEndAsync();
                            }
                        }
                    }

                    db.Database.ExecuteSqlCommand("USP_HelosmsAPIResponse @d, @TemplateID, @response",
                                                    new SqlParameter("@d", PhoneNo ?? (object)DBNull.Value),
                                                    new SqlParameter("@TemplateID", "1207170721757262913"),
                                                    new SqlParameter("@response", responseContent));
                }
                // return responseContent;
            }
            catch (Exception ex)
            {
                db.Database.ExecuteSqlCommand("USP_HelosmsAPIResponse @d, @TemplateID, @response",
                                                    new SqlParameter("@d", PhoneNo ?? (object)DBNull.Value),
                                                    new SqlParameter("@TemplateID", "1207170721757262913"),
                                                    new SqlParameter("@response", ex.Message));
            }

            return responseContent;
        }







        public class AlertInfo
        {
            public DateTime TodayDate { get; set; }
            public string TokenNumber { get; set; }
            public string Name { get; set; }
            public string FromNo { get; set; }
            public DateTime? ExerciseDate { get; set; }
            public long? Options { get; set; }
            public string DematAccountNo { get; set; }
            public bool? SendEmail { get; set; }
            public bool? SendSMS { get; set; }
            public string SMSContent { get; set; }
            public string EmailContent { get; set; }
            public string PhoneNo { get; set; }
            public string Email { get; set; }
            public string EmailSubject { get; set; }
            public string Remarks { get; set; }
            public string AppRemarks { get; set; }
            public DateTime? TransferDate { get; set; }
            public string SchemeCode { get; set; }
            public string TotalTrade { get; set; }
            public string TransactionAmount { get; set; }
            public DateTime? TransactionDate { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public string TotalOptionsAllowed { get; set; }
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


        public class SMSRequest
        {
            public bool? unicode { get; set; }
            public int? msg_type { get; set; }
            public  List<SMSList> list { get; set; }
        }

        public class SMSList
        {
            public string d { get; set; }
            public string s { get; set; }
            public string m { get; set; }
            public string dlt_templateid { get; set; }
            public bool? unicode { get; set; }
            public int? msg_type { get; set; }

        }

        public class EmailDetails
        {
            public string EmailContent { get; set; }
            public string EmailSubject { get; set; }
            public string EmailId { get; set; }
            public bool EmailExists { get; set; }
        }
        public void SendEmail(AlertInfo ai, string Type)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                //client.BaseAddress = new Uri("http://104.211.76.95/Auth/api/Mail/");
                //client.BaseAddress = new Uri("http://10.228.0.9/Auth/api/Mail/");

                client.BaseAddress = new Uri("http://10.231.0.118/Auth/api/Mail/"); //prod new
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                EmailRequest request = new EmailRequest();
                request.ToEmail = ai.Email;
                request.Subject = ai.EmailSubject;

                request.Body = ai.EmailContent;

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
                        Email = ai.Email,
                        Token = ai.TokenNumber,
                        ResponseMessage = resp.Message,
                        Type = Type
                    };
                    AlertLog(i);
                    //return resp.Status;
                }
                
            }
            catch (Exception ex)
            {
                
            }
        }

        public class HeloSMSLogItem

        {
            public string Sender { get; set; }
            public string PhoneNo  { get; set; }
            public string msg_type { get; set; }
            public string unicode { get; set; }
            public string TemplateID { get; set; }
            public bool IsSent { get; set; }
            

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
        public static void AlertLog(LogItem i)
        {
            try
            {
                esopdbEntities db = new esopdbEntities();
                db.Database.ExecuteSqlCommand(
                                           "usp_logAlert @Token, @MobileNo, @Email, @Content, @IsSent, @Type, @ResponseMessage",
                                                       new SqlParameter("@Token", i.Token),
                                                       new SqlParameter("@MobileNo", i.MobileNo ?? (object)DBNull.Value),
                                                       new SqlParameter("@Email", i.Email ?? (object)DBNull.Value),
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