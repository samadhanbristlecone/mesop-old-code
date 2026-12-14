using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using System.Net.Http;
using System.Net.Http.Headers;
using static AlertTradingWindowClosure.Helper.Logger;
using System.Net.Http;
using System.Net;
using System.IO;
using Newtonsoft.Json;

namespace AlertTradingWindowClosure.Helper
{
    public class Alerts
    {
        public static AlertResponse SendAlertGrantAllotment(AlertGrantAllotment aga, string Type)
        {
            Entities db = new Entities();
            AlertInfo ai = new AlertInfo();
            AlertGrantAllotment aga_Resp = new AlertGrantAllotment();
            ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertBasicDetails @Token, @Type",
                         new SqlParameter("Token", aga.TokenNumber),
                         new SqlParameter("Type", Type)).FirstOrDefault();
            
            AlertResponse ar = new AlertResponse();
            ar.SMSSent = false;
            ar.EmailSent = false;
            if (ai != null)
            {
                ai.TokenNumber = aga.TokenNumber;
                ai.Options = (long)aga.Options;
                ai.SchemeCode = aga.SchemeCode;

                if (ai.SendEmail == true)
                {
                    if (ai.Email != null)
                    {
                        ar.EmailSent = Convert.ToBoolean(SendEmail(ai, Type));
                    }
                }

                if (ai.SendSMS == true)
                {
                    if (ai.PhoneNo != null && ai.PhoneNo.Length > 9)
                    {
                        ar.SMSSent = Convert.ToBoolean(SendSMS(ai, Type));
                    }

                }
            }
            return ar;
        }

        public static AlertResponse SendAlert(int ExerciseId, string Type)
        {
            Entities db = new Entities();
            AlertInfo ai = new AlertInfo();
            ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertDetails @ExerciseId, @Type",
                         new SqlParameter("ExerciseId", ExerciseId),
                         new SqlParameter("Type", Type)).FirstOrDefault();
            AlertResponse ar = new AlertResponse();
            ar.SMSSent = false;
            ar.EmailSent = false;
            if (ai != null)
            {
                if (ai.SendEmail == true)
                {
                    if (ai.Email != null)
                    {
                        ar.EmailSent = Convert.ToBoolean(SendEmail(ai, Type));
                    }
                }

                if (ai.SendSMS == true)
                {
                    if (ai.PhoneNo != null && ai.PhoneNo.Length > 9)
                    {
                        ar.SMSSent = Convert.ToBoolean(SendSMS(ai, Type));
                    }

                }
            }
            return ar;
        }

        public static int SendSMS(AlertInfo ai, string Type)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("https://www.mesop.in/Auth/api/SMS/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                SMSRequest request = new SMSRequest();
                request.To_Mobile = ai.PhoneNo;
                if (Type == "ShareTransferJ" || Type == "ShareTransferK")
                {
                    request.Send_Msg = ai.SMSContent.Replace("XXXXXXXX", ai.Options.ToString() ?? "0");
                }
                else if (Type == "GrantAllot")
                {
                    request.Send_Msg = ai.SMSContent.Replace("XXXXXXXX", ai.Options.ToString() ?? "0").Replace("SSSSSSS", ai.SchemeCode);
                }
                else if (Type == "PreCleranceRequested_S")
                {
                    request.Send_Msg = ai.SMSContent.Replace("XXXXXXXX", ai.Options.ToString() ?? "0").Replace("SSSSSSS", ai.SchemeCode);
                }
                else if (Type == "PreCleranceRequested_CO")
                {
                    request.Send_Msg = ai.SMSContent.Replace("XXXXXXXX", ai.Options.ToString() ?? "0").Replace("SSSSSSS", ai.SchemeCode);
                }
                else if (Type == "TradeWindowClosure_DP_W")
                {
                    request.Send_Msg = ai.SMSContent.Replace("XXXXXXXX", ai.Options.ToString() ?? "0").Replace("SSSSSSS", ai.SchemeCode);
                }
                else if (Type == "TradeWindowClosure_DP_Earlier")
                {
                    request.Send_Msg = ai.SMSContent.Replace("XXXXXXXX", ai.Options.ToString() ?? "0").Replace("SSSSSSS", ai.SchemeCode);
                }
                else
                {
                    request.Send_Msg = ai.SMSContent;
                }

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
                        MobileNo = extractMobileNo(ai.PhoneNo),
                        Token = ai.TokenNumber,
                        ResponseMessage = resp.Message,
                        Type = "SMS"
                    };
                    AlertLog(i);
                    return resp.Status;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public static int SendEmail(AlertInfo ai, string Type)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("http://104.211.76.95/Auth/api/Mail/");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                EmailRequest request = new EmailRequest();
                request.ToEmail = ai.Email;
                request.Subject = ai.EmailSubject;
                if (Type == "ShareTransferE"/* || Type == "ShareTransferK"*/)
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", dt.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "ShareTransferO"/* || Type == "ShareTransferK"*/)
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", dt.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", ai.Options.ToString()).Replace("_REMARKS_", ai.AppRemarks);
                }
                else if (Type == "ShareTransferA"/* || Type == "ShareTransferK"*/)
                {
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name);
                }
                else if (Type == "ShareTransferR"/* || Type == "ShareTransferK"*/)
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", dt.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", ai.Options.ToString()).Replace("_REMARKS_", ai.Remarks);
                }
                else if (Type == "ShareTransferJ"/* || Type == "ShareTransferK"*/)
                {
                    DateTime dt = DateTime.Now;
                    DateTime dt_ = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    if (ai.TransferDate != null)
                    {
                        dt_ = ai.TransferDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_FORMDATE_", dt.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", ai.Options.ToString()).Replace("_TRANSFERDATE_", dt_.ToString("dd-MM-yyyy"));
                }
                else if (Type == "ShareTransferK"/* || Type == "ShareTransferK"*/)
                {
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_OPTIONS_", ai.Options.ToString()).Replace("_REMARKS_", ai.AppRemarks);
                }
                else if (Type == "GrantAllot"/* || Type == "ShareTransferK"*/)
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "PreCleranceRequested_S")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "PreCleranceRequested_CO")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "TradeWindowClosure_DP_W")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "TradeWindowClosure_DP_Earlier")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "NonAcknowleDocuments")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                    
                }
                else if (Type == "DPUpdate")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else
                {
                    request.Body = ai.EmailContent;
                }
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
                        Type = "Email"
                    };
                    AlertLog(i);
                    return resp.Status;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }


        public static AlertResponse SendAlertPreClearanceRequest(AlertPreClearanceRequest apr)
        {
            string Type = apr.Type;
            Entities db = new Entities();
            AlertInfo ai = new AlertInfo();
            ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertBasicDetails @Token, @Type",
                         new SqlParameter("Token", apr.TokenNumber),
                         new SqlParameter("Type", Type)).FirstOrDefault();
            
            AlertResponse ar = new AlertResponse();
            ar.SMSSent = false;
            ar.EmailSent = false;
            if (ai != null)
            {
                ai.TokenNumber = apr.TokenNumber;
                ai.Options = (long)apr.Options;
                ai.SchemeCode = apr.SchemeCode;

                if (ai.SendEmail == true)
                {
                    if (ai.Email != null)
                    {
                        ar.EmailSent = Convert.ToBoolean(SendEmail(ai, Type));
                    }
                }

                if (ai.SendSMS == true)
                {
                    if (ai.PhoneNo != null && ai.PhoneNo.Length > 9)
                    {
                        ar.SMSSent = Convert.ToBoolean(SendSMS(ai, Type));
                    }

                }
            }
            return ar;
        }

        public static AlertResponse SendAlertNonAcknowledgeDocuments(AlertPreClearanceRequest apr,string CC)
        {
            string Type = apr.Type;
            Entities db = new Entities();
            AlertInfo ai = new AlertInfo();
            ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertBasicDetails @Token, @Type",
                         new SqlParameter("Token", apr.TokenNumber),
                         new SqlParameter("Type", Type)).FirstOrDefault();
            
            AlertResponse ar = new AlertResponse();
            ar.SMSSent = false;
            ar.EmailSent = false;
            if (ai != null)
            {
                ai.TokenNumber = apr.TokenNumber;
                ai.Options = (long)apr.Options;
                ai.SchemeCode = apr.SchemeCode;
                ai.CC = CC;

                if (ai.SendEmail == true)
                {
                    if (ai.Email != null)
                    {
                        ar.EmailSent = Convert.ToBoolean(SendEmail(ai, Type));
                    }
                }

                /*if (ai.SendSMS == true)
                {
                    if (ai.PhoneNo != null && ai.PhoneNo.Length > 9)
                    {
                        ar.SMSSent = Convert.ToBoolean(SendSMS(ai, Type));
                    }

                }
                */
            }
            return ar;
        }

        public class ApiAlertResponse
        {
            public int Status { get; set; }
            public string Message { get; set; }
        }

        public static string extractMobileNo(string no)
        {
            if (no.Length == 10)
            {
                return no;
            }
            else
            {
                if (no.Length == 14 && no.Substring(0, 4) == "+91-")
                {
                    return no.Substring(4, 10);
                }
                else if (no.Length == 13 && no.Substring(0, 3) == "+91")
                {
                    return no.Substring(3, 10);
                }
                else if (no.Length == 12 && no.Substring(0, 2) == "91")
                {
                    return no.Substring(2, 10);
                }
                else if (no.Length == 11 && no.Substring(0, 1) == "0")
                {
                    return no.Substring(1, 10);
                }
                else
                {
                    return no;
                }
            }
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
            public string CC { get; set; }

        }


        public class SMSRequest
        {
            public string To_Mobile { get; set; }
            public string Send_Msg { get; set; }
        }

        public class EmailRequest
        {
            public string ToEmail { get; set; }
            public string Subject { get; set; }
            public string Body { get; set; }
        }

        public class AlertResponse
        {
            public bool? SMSSent { get; set; }
            public bool? EmailSent { get; set; }
        }

        public class AlertGrantAllotment
        {
            public string SchemeCode { get; set; }
            public decimal Options { get; set; }
            public DateTime? TodayDate { get; set; }
            public string TokenNumber { get; set; }
            public string Name { get; set; }
            public bool? SendEmail { get; set; }
            public bool? SendSMS { get; set; }
            public string SMSContent { get; set; }
            public string EmailContent { get; set; }
            public string PhoneNo { get; set; }
            public string EmailSubject { get; set; }
        }

        public class AlertPreClearanceRequest
        {
            public string SchemeCode { get; set; }
            public decimal Options { get; set; }
            public DateTime? TodayDate { get; set; }
            public string TokenNumber { get; set; }
            public string Name { get; set; }
            public bool? SendEmail { get; set; }
            public bool? SendSMS { get; set; }
            public string SMSContent { get; set; }
            public string EmailContent { get; set; }
            public string PhoneNo { get; set; }
            public string EmailSubject { get; set; }
            public string Type { get; set; }
        }

        public class Trading_Window_Closure_BasicDetails_Res
        {
            public int? Serial { get; set; }
            public int EID { get; set; }
            public string TokenNumber { get; set; }
            public string EmpName { get; set; }
            public string EmailID { get; set; }
            public string OfficialEmailID { get; set; }
            public string RoleName { get; set; }
            public string RoleId { get; set; }
            public string Type { get; set; }
            public string Message { get; set; }
        }

        public class NonAckDocuments_Details_Res : Trading_Window_Closure_BasicDetails_Res
        {
            public int? Mailer_Type { get; set; }
            public DateTime? Mailer_SenderDate { get; set; }
            public int DocTypeID { get; set; }
            public int DocID { get; set; }
            public string DocName { get; set; }
            public string CC_Mailer { get; set; }
            public bool? isMailSent { get; set; }
        }

    }
}
