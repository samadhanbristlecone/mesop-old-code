using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using static ESOP.Helper.Logger;

namespace ESOP.Helper
{
    public class Alerts
    {
        public static AlertResponse SendDefaultAlert(string TokenId, string Type)
        {
            esopdbEntities db = new esopdbEntities();
            AlertInfo ai = new AlertInfo();
            ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertBasicDetails @Token, @Type",
                         new SqlParameter("Token", TokenId),
                         new SqlParameter("Type", Type)).FirstOrDefault();

            AlertResponse ar = new AlertResponse();
            ar.SMSSent = false;
            ar.EmailSent = false;
            if (ai != null)
            {
                ai.TokenNumber = TokenId;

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

        //public static AlertResponse SendAlertGrantAllotment(AlertGrantAllotment aga, string Type)
        public static AlertResponse SendAlertGrantAllotment(AlertGrantAllotment aga, string SchemeCode)
        {
            esopdbEntities db = new esopdbEntities();
            AlertInfo ai = new AlertInfo();
            //ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertBasicDetails @Token, @Type",
            //             new SqlParameter("Token", aga.TokenNumber),
            //             new SqlParameter("Type", Type)).FirstOrDefault();

            ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertBasicDetails_GrantEmailTemplate @Token, @SchemeCode",
                         new SqlParameter("Token", aga.TokenNumber),
                         new SqlParameter("SchemeCode", SchemeCode)).FirstOrDefault();

            AlertResponse ar = new AlertResponse();
            ar.SMSSent = false;
            ar.EmailSent = false;
            if (ai != null)
            {
                ai.TokenNumber = aga.TokenNumber;
                ai.Options = (long)aga.Options;
                ai.SchemeCode = aga.SchemeCode;
                ai.GrantDate = aga.GrantDate;
                if (ai.SendEmail == true)
                {
                    if (ai.Email != null)
                    {
                        //ar.EmailSent = Convert.ToBoolean(SendEmail(ai, Type));
                        ar.EmailSent = Convert.ToBoolean(SendEmail(ai, ai.Type));
                    }
                }

                if (ai.SendSMS == true)
                {
                    if (ai.PhoneNo != null && ai.PhoneNo.Length > 9)
                    {
                        //ar.SMSSent = Convert.ToBoolean(SendSMS(ai, Type));
                        ar.SMSSent = Convert.ToBoolean(SendSMS(ai, ai.Type));
                    }

                }
            }
            return ar;
        }

        public static AlertResponse SendCaseOfViolationAlert(AlertViolation av, string Type)
        {
            esopdbEntities db = new esopdbEntities();
            AlertInfo ai = new AlertInfo();
            ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertBasicDetails @Token, @Type",
                         new SqlParameter("Token", av.TokenNumber),
                         new SqlParameter("Type", Type)).FirstOrDefault();

            AlertResponse ar = new AlertResponse();
            ar.SMSSent = false;
            ar.EmailSent = false;
            if (ai != null)
            {
                ai.TokenNumber = av.TokenNumber;
                ai.TotalTrade = av.TotalTrade;
                ai.TransactionAmount = av.TransactionAmount;
                ai.Name = av.Name;
                ai.FromDate = av.FromDate;
                ai.ToDate = av.ToDate;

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
            esopdbEntities db = new esopdbEntities();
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
                else if (Type == "GrantAllot" || Type == "GrantAllotWindowClosed")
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
                else if (Type == "Preclearance_Req" || Type == "TradeWindowClosure")
                {
                    string fromdate = ai.FromDate == null ? "_" : ((DateTime)ai.FromDate).ToString("dd-MM-yyyy");
                    string todate = ai.ToDate == null ? "_" : ((DateTime)ai.ToDate).ToString("dd-MM-yyyy");

                    request.Send_Msg = ai.SMSContent.Replace("_FROMDATE_", fromdate).Replace("_TODATE_", todate);
                }
                else if (Type == "Preclearance_Reject" || Type == "Preclearance_Approve")
                {
                    string fromdate = ai.FromDate == null ? "_" : ((DateTime)ai.FromDate).ToString("dd-MM-yyyy");
                    string todate = ai.ToDate == null ? "_" : ((DateTime)ai.ToDate).ToString("dd-MM-yyyy");

                    request.Send_Msg = ai.SMSContent.Replace("_SHARES_", ai.TotalOptionsAllowed).Replace("_FROMDATE_", fromdate).Replace("_TODATE_", todate);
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
                //client.BaseAddress = new Uri("http://104.211.76.95/Auth/api/Mail/");

                client.BaseAddress = new Uri("http://10.231.0.118/Auth/api/Mail/"); //prod New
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
                else if (Type == "ShareTransferA" || Type == "GrantAllotWindowClosed" /* || Type == "ShareTransferK"*/)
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
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_FORMDATE_", dt.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", ai.Options.ToString()).Replace("_TRANSFERDATE_", dt_.ToString("dd-MM-yyyy")).Replace("_SHAREPRICE_", ai.Shareprice.ToString());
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
                else if (Type == "EmpGrantAllot")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_GRANTDATE_", ai.GrantDate.HasValue? ai.GrantDate.Value.ToString("yyyy-MM-dd") : "").Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }

                else if (Type == "SpecialGrant")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_GRANTDATE_", ai.GrantDate.HasValue ? ai.GrantDate.Value.ToString("dd-MM-yyyy") : "").Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "AnnualGrant")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_GRANTDATE_", ai.GrantDate.HasValue ? ai.GrantDate.Value.ToString("dd-MM-yyyy") : "").Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
                }
                else if (Type == "OneTimeGrant")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_GRANTDATE_", ai.GrantDate.HasValue ? ai.GrantDate.Value.ToString("dd-MM-yyyy") : "").Replace("_SCHEMECODE_", ai.SchemeCode).Replace("_OPTIONS_", ai.Options.ToString());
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
                else if (Type == "DPUpdate" || Type == "CaseOfViolation_Reminder" || Type == "CodeOfConduct")
                {
                    DateTime dt = DateTime.Now;
                    if (ai.ExerciseDate != null)
                    {
                        dt = ai.ExerciseDate ?? DateTime.Now;
                    }
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name);
                }
                else if (Type == "CovidTransferDelay")
                {
                    DateTime dt = DateTime.Now;
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).Replace("_NAME_", ai.Name).Replace("_MONTH_", ai.TodayDate.ToString("MMMM")).Replace("_YEAR_", ai.TodayDate.Year.ToString()).Replace("_LASTDAYMONTH_", DateTime.DaysInMonth(ai.TodayDate.Year, ai.TodayDate.Month).ToString() + GetDaySuffix(DateTime.DaysInMonth(ai.TodayDate.Year, ai.TodayDate.Month)));
                }
                else if (Type == "CaseOfViolation_10Lakhs" || Type == "CaseOfViolation_2.5Cr")
                {
                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).
                        Replace("_NAME_", ai.Name).Replace("_TXNAMOUNT_", ai.TransactionAmount).Replace("_TXNTRADE_", ai.TotalTrade);
                }
                else if (Type == "CaseOfViolation_WC" || Type == "CaseOfViolation_WC_A")
                {
                    DateTime endDate = ai.TodayDate.AddDays(2);
                    string fromdate = ai.FromDate == null ? "_" : ((DateTime)ai.FromDate).ToString("dd-MM-yyyy");
                    string todate = ai.ToDate == null ? "_" : ((DateTime)ai.ToDate).ToString("dd-MM-yyyy");

                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).
                        Replace("_NAME_", ai.Name).Replace("_TXNAMOUNT_", ai.TransactionAmount).Replace("_TXNTRADE_", ai.TotalTrade).
                        Replace("_FROMDATE_", fromdate).Replace("_TODATE_", todate).Replace("_ENDDATE_", endDate.ToString("dd-MM-yyyy"));
                }
                else if (Type == "Preclearance_Req" || Type == "TradeWindowClosure")
                {
                    string fromdate = ai.FromDate == null ? "_" : ((DateTime)ai.FromDate).ToString("dd-MM-yyyy");
                    string todate = ai.ToDate == null ? "_" : ((DateTime)ai.ToDate).ToString("dd-MM-yyyy");

                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).
                        Replace("_NAME_", ai.Name).Replace("_FROMDATE_", fromdate).Replace("_TODATE_", todate);
                }
                else if (Type == "Preclearance_Reject" || Type == "Preclearance_Approve")
                {
                    string fromdate = ai.FromDate == null ? "_" : ((DateTime)ai.FromDate).ToString("dd-MM-yyyy");
                    string todate = ai.ToDate == null ? "_" : ((DateTime)ai.ToDate).ToString("dd-MM-yyyy");

                    request.Body = ai.EmailContent.Replace("_DATE_", ai.TodayDate.ToString("dd-MM-yyyy")).Replace("_TOKEN_", ai.TokenNumber).
                        Replace("_NAME_", ai.Name).Replace("_SHARES_", ai.TotalOptionsAllowed).Replace("_FROMDATE_", fromdate).Replace("_TODATE_", todate);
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
                        Type = ai.Type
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

        public static int SendEmailBasic(AlertInfo ai, string Type)
        {
            try
            {
                ApiAlertResponse resp = new ApiAlertResponse();
                HttpClient client = new HttpClient();
                //client.BaseAddress = new Uri("http://104.211.76.95/Auth/api/Mail/");

                client.BaseAddress = new Uri("http://10.231.0.118/Auth/api/Mail/");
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
            esopdbEntities db = new esopdbEntities();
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
                ai.FromDate = apr.FromDate;
                ai.ToDate = apr.ToDate;
                ai.TotalOptionsAllowed = apr.TotalOptionsAllowed;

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

        public static AlertResponse SendAlertDPUpdate(AlertPreClearanceRequest apr)
        {
            string Type = apr.Type;
            esopdbEntities db = new esopdbEntities();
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

                if (ai.SendEmail == true)
                {
                    if (ai.Email != null)
                    {
                        ar.EmailSent = Convert.ToBoolean(SendEmail(ai, Type));
                    }
                }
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
            public string TotalTrade { get; set; }
            public string TransactionAmount { get; set; }
            public DateTime? TransactionDate { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public string TotalOptionsAllowed { get; set; }
            public decimal? Shareprice { get; set; }
            public DateTime? GrantDate { get; set; }

            public string Type { get; set; }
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
            public string Attachment { get; set; }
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
            public DateTime? GrantDate { get; set; }
        }

        public class AlertViolation
        {
            public string TotalTrade { get; set; }
            public string TransactionAmount { get; set; }
            public DateTime? TodayDate { get; set; }
            public DateTime? TransactionDate { get; set; }
            public string TokenNumber { get; set; }
            public string Name { get; set; }
            public bool? SendEmail { get; set; }
            public bool? SendSMS { get; set; }
            public string SMSContent { get; set; }
            public string EmailContent { get; set; }
            public string PhoneNo { get; set; }
            public string EmailSubject { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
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
            public DateTime? TransactionDate { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public string TotalOptionsAllowed { get; set; }
        }

        public static string GetDaySuffix(int day)
        {
            switch (day)
            {
                case 1:
                case 21:
                case 31:
                    return "st";
                case 2:
                case 22:
                    return "nd";
                case 3:
                case 23:
                    return "rd";
                default:
                    return "th";
            }
        }
    }
}