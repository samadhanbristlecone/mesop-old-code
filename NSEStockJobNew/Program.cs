using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static NSEStockJobNew.Mailer;

namespace NSEStockJobNew
{
    class Program
    {
        readonly static string BSEAPIURL = "http://mahindra.cmlinks.com/MNMServices.svc/GetQuotes/BSE/365";
        readonly static string NSEAPIURL = "http://mahindra.cmlinks.com/MNMServices.svc/GetQuotes/NSE/365";

        readonly static string NEWBSEAPIURL = "http://mahindraandmahindra.cmots.com/MnM/api/GetQuoteDetails/BSE";
        readonly static string NEWNSEAPIURL = "http://mahindraandmahindra.cmots.com/MnM/api/GetQuoteDetails/NSE";



        static DateTime FDate;

        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        public static string dt = DateTime.Now.ToString("yyyy/MM/dd");



        static void Main(string[] args)
        {
            Entities db = new Entities();
            string Email = null; bool emailsent = false;
            string nseres = string.Empty; string bseres = string.Empty;
            StockPrice stockPrice = new StockPrice();

            try
            {
                // Entities db = new Entities();
                //  Entities1 db = new Entities1();
                // StockPrice stockPrice = new StockPrice();
                //stockPrice = GetStockPriceYahoo(stockPrice, "N");
                //stockPrice = GetStockPriceYahoo(stockPrice, "B");
                //stockPrice = GetStockPrice(stockPrice, "N");
                //stockPrice = GetStockPrice(stockPrice, "B");
                stockPrice = GetStockPriceNewAPI(stockPrice, "N");
                stockPrice = GetStockPriceNewAPI(stockPrice, "B");
                if (stockPrice.BSEVolume != null && stockPrice.NSEVolume != null)
                {
                    if (stockPrice.NSEVolume >= stockPrice.BSEVolume)
                    {
                        stockPrice.FMV = getFMV(stockPrice.NSEOpening ?? 0, stockPrice.NSEClosing ?? 0);
                    }
                    else
                    {
                        stockPrice.FMV = getFMV(stockPrice.BSEOpening ?? 0, stockPrice.BSEClosing ?? 0);
                    }
                }
                if (stockPrice.FMV != null && stockPrice.FMV != 0)
                {


                    db.Database.ExecuteSqlCommand(
                                          "usp_updateStockPrice @Date,@NSEOpen,@NSEClose,@NSEVolume,@BSEOpen,@BSEClose,@BSEVolume,@FMV",
                                          new SqlParameter("Date", stockPrice.Date),
                                          new SqlParameter("NSEOpen", stockPrice.NSEOpening ?? (object)DBNull.Value),
                                          new SqlParameter("NSEClose", stockPrice.NSEClosing ?? (object)DBNull.Value),
                                          new SqlParameter("NSEVolume", stockPrice.NSEVolume ?? (object)DBNull.Value),
                                          new SqlParameter("BSEOpen", stockPrice.BSEOpening ?? (object)DBNull.Value),
                                          new SqlParameter("BSEClose", stockPrice.BSEClosing ?? (object)DBNull.Value),
                                          new SqlParameter("BSEVolume", stockPrice.BSEVolume ?? (object)DBNull.Value),
                                          new SqlParameter("FMV", stockPrice.FMV ?? (object)DBNull.Value)
                                          );

                }


                stockPrice = SendFMVNotification(stockPrice);

            }
            catch (Exception ex)
            {
                EmailData temp = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                new SqlParameter("mailer", "FMVFAIL")
                 ).FirstOrDefault();

                DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);

                FMVMailer fmv = db.Database.SqlQuery<FMVMailer>("sp_CheckFMVMailer @Date, @Mode",
                new SqlParameter("Date", dt),
                new SqlParameter("Mode", "FMVFAIL")
                ).FirstOrDefault();

                if (fmv.Message == "0")
                {
                    foreach (string key in ConfigurationManager.AppSettings)
                    {
                        Email = ConfigurationManager.AppSettings[key];
                        // string content = temp.EmailContent.Replace("_Exchange_", exchange).Replace("_UpdatedTime_", Convert.ToString(indianTime)).Replace("_OpenPrice_", resopening).Replace("_High_", reshigh).Replace("_Low_", reslow).Replace("_Close_", resclosing).Replace("_FMV_", sp.FMV.ToString()).Replace("_FDate_", Convert.ToString(indianTime));
                        //   string subject = temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime));

                        string subject = fmv.Message == "0" ? temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 1st Attempt" : temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 2nd Attempt";


                        StockPrice stockPrice1 = db.Database.SqlQuery<StockPrice>("sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",
                                new SqlParameter("IsSent", false),
                                new SqlParameter("Date", dt),
                                new SqlParameter("ResponseMessage", string.Empty),
                                new SqlParameter("Email", Email),
                                new SqlParameter("NSEResponse", nseres),
                                new SqlParameter("BSEResponse", bseres),
                                new SqlParameter("Mode", "FAIL"),
                                new SqlParameter("Type", "FMVFAIL")
                                ).FirstOrDefault();

                        emailsent = Mailer.SendEmail(Email, subject, temp.EmailContent.Replace("_Content_", ex.StackTrace), temp.Attachment, "FMVFAIL", stockPrice.Date.ToString("yyyy/MM/dd"));

                        Console.WriteLine(Email);
                    }
                }
            }
        }

        public static double getFMV(double Opening, double Closing)
        {
            return Math.Round((Opening + Closing) / 2, 2, MidpointRounding.AwayFromZero);
        }

        public static StockPrice GetStockPrice(StockPrice stockPrice, string type)
        {
            XmlDocument doc1 = new XmlDocument();
            ServicePointManager
    .ServerCertificateValidationCallback +=
    (sender, cert, chain, sslPolicyErrors) => true;
            if (type == "N")
            {
                //doc1.Load(NSEAPIURL);
                doc1.Load(NEWNSEAPIURL);
            }
            else if (type == "B")
            {
                //doc1.Load(BSEAPIURL);
            }
            XmlElement root = doc1.DocumentElement;
            XmlNodeList nodes = root.SelectNodes("/response/data/company/quote/ltpdetails");
            if (nodes != null)
            {
                if (nodes.Count > 0)
                {
                    if (type == "N")
                    {
                        stockPrice.Date = extractDate(nodes[0]["datetime"].InnerText);
                        stockPrice.NSEClosing = Convert.ToDouble(addDecimal(nodes[0]["ltp"].InnerText));
                        stockPrice.NSEOpening = Convert.ToDouble(addDecimal(nodes[0]["open"].InnerText));
                        stockPrice.NSEVolume = Convert.ToInt64(nodes[0]["totalvolume"].InnerText);
                    }
                    else if (type == "B")
                    {
                        if (stockPrice.Date == extractDate(nodes[0]["datetime"].InnerText))
                        {
                            stockPrice.BSEClosing = Convert.ToDouble(addDecimal(nodes[0]["ltp"].InnerText));
                            stockPrice.BSEOpening = Convert.ToDouble(addDecimal(nodes[0]["open"].InnerText));
                            stockPrice.BSEVolume = Convert.ToInt64(nodes[0]["totalvolume"].InnerText);
                        }
                    }
                }
            }
            return stockPrice;
        }

        public static StockPrice GetStockPriceYahoo(StockPrice stockPrice, string type)
        {
            Rootobject authResponse = new Rootobject();
            HttpClient client = new HttpClient();
            //client.BaseAddress = new Uri("http://104.211.76.95:5000/LDAP/api/LDAP/");
            //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Uri url;
            if (type == "N")
            {
                url = new Uri("https://apidojo-yahoo-finance-v1.p.rapidapi.com/stock/v3/get-historical-data?symbol=M%26M.NS&region=IN");
            }
            else
            {
                url = new Uri("https://apidojo-yahoo-finance-v1.p.rapidapi.com/stock/v3/get-historical-data?symbol=M%26M.BO&region=IN");
            }
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = url,
                Headers =
    {
        { "x-rapidapi-key", "854c39472amshb37decaedb4e499p1e341ejsn4b541e2db632" },
        { "x-rapidapi-host", "apidojo-yahoo-finance-v1.p.rapidapi.com" },
    },
            };
            var postTask = client.SendAsync(request);
            postTask.Wait();
            var result = postTask.Result;

            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsAsync<Rootobject>();
                readTask.Wait();
                authResponse = readTask.Result;
            }
            if (authResponse != null)
            {
                if (authResponse.prices != null)
                {
                    if (type == "N")
                    {
                        stockPrice.Date = extractEpochDate(authResponse.prices[0].date);
                        FDate = stockPrice.Date;
                        stockPrice.NSEClosing = Convert.ToDouble(Math.Round((double)authResponse.prices[0].close, 2));
                        stockPrice.NSEOpening = Convert.ToDouble(Math.Round((double)authResponse.prices[0].open, 2));
                        stockPrice.NSEVolume = authResponse.prices[0].volume;
                    }
                    else
                    {
                        if (extractEpochDate(authResponse.prices[0].date).Date == FDate.Date)
                        {
                            stockPrice.BSEOpening = Convert.ToDouble(Math.Round((double)authResponse.prices[0].open, 2));
                            stockPrice.BSEClosing = Convert.ToDouble(Math.Round((double)authResponse.prices[0].close, 2));
                            stockPrice.BSEVolume = authResponse.prices[0].volume;
                        }
                    }
                }
            }


            return stockPrice;
        }

        public static StockPrice GetStockPriceNewAPI(StockPrice stockPrice, string type)
        {

            HttpClient client = new HttpClient();

            Uri url;
            if (type == "N")
            {
                NewNSEAPIResponse authResponse = new NewNSEAPIResponse();
                url = new Uri(NEWNSEAPIURL);
                try
                {
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = url
                    };
                    var postTask = client.SendAsync(request);
                    postTask.Wait();
                    var result = postTask.Result;



                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<NewNSEAPIResponse>();
                        readTask.Wait();
                        authResponse = readTask.Result;
                    }



                    if (authResponse != null)
                    {
                        if (authResponse.success)
                        {
                            stockPrice.Date = authResponse.data[0].Upd_Time.Date;
                            stockPrice.NSEClosing = authResponse.data[0].Price;
                            stockPrice.NSEOpening = authResponse.data[0].open_Price;
                            stockPrice.NSEVolume = authResponse.data[0].Net_TrdQty;
                            stockPrice.NSEHigh_Price = authResponse.data[0].High_Price;
                            stockPrice.NSELow_Price = authResponse.data[0].Low_Price;
                        }
                    }
                }

                catch (Exception ex)
                {
                    Entities db1 = new Entities();
                    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
                    string nseres = string.Empty; string bseres = string.Empty;
                    bool emailsent = false;
                    string Email = null;

                    EmailData temp = db1.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                    new SqlParameter("mailer", "FMVFAIL")).FirstOrDefault();

                    foreach (string key in ConfigurationManager.AppSettings)
                    {
                        Email = ConfigurationManager.AppSettings[key];
                        string subject = temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " fetch NSE URL";

                        db1.Database.ExecuteSqlCommand("sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",
                                new SqlParameter("IsSent", false),
                                new SqlParameter("Date", dt),
                                new SqlParameter("ResponseMessage", string.Empty),
                                new SqlParameter("Email", Email),
                                new SqlParameter("NSEResponse", ex.InnerException.ToString()),
                                new SqlParameter("BSEResponse", bseres),
                                new SqlParameter("Mode", "FAIL"),
                                new SqlParameter("Type", "FMVFAIL")
                                );  //.FirstOrDefault();

                        emailsent = Mailer.SendEmail(Email, subject, temp.EmailContent.Replace("_Content_", ex.StackTrace), temp.Attachment, "FMVFAIL", indianTime.ToString("yyyy/MM/dd"));

                        Console.WriteLine(Email);
                    }

                }
            }
            else
            {
                NewBSEAPIResponse authResponse = new NewBSEAPIResponse();
                url = new Uri(NEWBSEAPIURL);

                try
                {
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = url
                    };
                    var postTask = client.SendAsync(request);
                    postTask.Wait();
                    var result = postTask.Result;

                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<NewBSEAPIResponse>();
                        readTask.Wait();
                        authResponse = readTask.Result;
                    }
                    if (authResponse != null)
                    {
                        if (authResponse.success)
                        {
                            if (stockPrice.Date == authResponse.data[0].Upd_Time.Date)
                            {
                                stockPrice.BSEClosing = authResponse.data[0].price;
                                stockPrice.BSEOpening = authResponse.data[0].Open_Price;
                                stockPrice.BSEVolume = (long)authResponse.data[0].Trd_Qty;
                                stockPrice.BSEHigh_Price = authResponse.data[0].High_Price;
                                stockPrice.BSELow_Price = authResponse.data[0].Low_Price;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Entities db1 = new Entities();
                    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
                    string nseres = string.Empty; string bseres = string.Empty;
                    bool emailsent = false;
                    string Email = null;

                    EmailData temp = db1.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                    new SqlParameter("mailer", "FMVFAIL")).FirstOrDefault();

                    foreach (string key in ConfigurationManager.AppSettings)
                    {
                        Email = ConfigurationManager.AppSettings[key];
                        string subject = temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " fetch BSE URL";

                        db1.Database.ExecuteSqlCommand("sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",
                                new SqlParameter("IsSent", false),
                                new SqlParameter("Date", dt),
                                new SqlParameter("ResponseMessage", string.Empty),
                                new SqlParameter("Email", Email),
                                new SqlParameter("NSEResponse", nseres),
                                new SqlParameter("BSEResponse", ex.InnerException.ToString()),
                                new SqlParameter("Mode", "FAIL"),
                                new SqlParameter("Type", "FMVFAIL")
                                );  //.FirstOrDefault();

                        emailsent = Mailer.SendEmail(Email, subject, temp.EmailContent.Replace("_Content_", ex.StackTrace), temp.Attachment, "FMVFAIL", indianTime.ToString("yyyy/MM/dd"));

                        Console.WriteLine(Email);
                    }

                }

            }

            return stockPrice;
        }
        public static string addDecimal(string t)
        {
            if (t.Split('.').Length > 0)
            {
                if (t.Split('.').Length == 1)
                {
                    t += ".00";
                }
                else if (t.Split('.').Length == 2 && t.Split('.')[1].Length == 1)
                {
                    t += "0";
                }
            }
            return t;
        }

        public static DateTime extractDate(string t)
        {
            string dt = t.Split(' ')[0];
            string[] dtraw = dt.Split('/');
            DateTime dt_ = new DateTime(Convert.ToInt32(dtraw[2]), Convert.ToInt32(dtraw[1]), Convert.ToInt32(dtraw[0]));
            return dt_;
        }

        public static DateTime extractEpochDate(long t)
        {
            DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(t);
            return dateTimeOffset.DateTime;
        }


        public static string extracttwodecimal(string value)
        {

            value = Convert.ToDecimal(value).ToString("0.00");

            return value;

        }


        //[START] FMV EMAIL NOTIFICATION

        public static StockPrice SendFMVNotification(StockPrice sp)
        {
            Entities db1 = new Entities();
            int successful = 0, failed = 0;
            DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
            string nseres = string.Empty; string bseres = string.Empty;

            bool emailsent = false;
            string Email = null, resopening = null, resclosing = null, reshigh = null, reslow = null, exchange = null;
            DateTime updtime;


            FMVMailer holiday = db1.Database.SqlQuery<FMVMailer>("sp_GetNSEHolidays @Date",
            new SqlParameter("Date", dt)
            ).FirstOrDefault();

            FMVMailer fmv = db1.Database.SqlQuery<FMVMailer>("sp_CheckFMVMailer @Date, @Mode",
            new SqlParameter("Date", dt),
            new SqlParameter("Mode", "FMVFAIL")
            ).FirstOrDefault();

            FMVMailer fmvsuc = db1.Database.SqlQuery<FMVMailer>("sp_CheckFMVMailer @Date, @Mode",
             new SqlParameter("Date", dt),
             new SqlParameter("Mode", "FMV")
              ).FirstOrDefault();

            try
            {
                if (holiday.Message == "0")
                {
                    if (sp != null)
                    {
                        nseres = (new WebClient()).DownloadString(NEWNSEAPIURL);
                        bseres = (new WebClient()).DownloadString(NEWBSEAPIURL);

                        if (sp.BSEVolume != null && sp.NSEVolume != null)
                        {

                            if (sp.NSEVolume >= sp.BSEVolume)
                            {
                                exchange = sp.NSEVolume.ToString() + " (NSE)";
                                updtime = sp.Date;
                                resopening = extracttwodecimal(Convert.ToString(sp.NSEOpening));
                                resclosing = extracttwodecimal(Convert.ToString(sp.NSEClosing));
                                reshigh = extracttwodecimal(Convert.ToString(sp.NSEHigh_Price));
                                reslow = extracttwodecimal(Convert.ToString(sp.NSELow_Price));
                                Console.WriteLine(sp.NSEVolume + "NSE" + sp.NSEOpening + sp.NSEClosing + sp.NSEHigh_Price + sp.NSELow_Price);
                            }
                            else
                            {
                                exchange = sp.BSEVolume.ToString() + " (BSE)";
                                updtime = sp.Date;
                                resopening = extracttwodecimal(Convert.ToString(sp.BSEOpening));
                                resclosing = extracttwodecimal(Convert.ToString(sp.BSEClosing));
                                reshigh = extracttwodecimal(Convert.ToString(sp.BSEHigh_Price));
                                reslow = extracttwodecimal(Convert.ToString(sp.BSELow_Price));
                                Console.WriteLine(sp.BSEVolume + "BSE" + sp.BSEOpening + sp.BSEClosing + sp.BSEHigh_Price + sp.BSELow_Price);
                            }

                        }

                        if (sp.FMV > 0)
                        {
                            EmailData expiryEmailData = db1.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                           new SqlParameter("mailer", "FMV")
                           ).FirstOrDefault();

                            if (fmvsuc.Message == "0")
                            {
                                foreach (string key in ConfigurationManager.AppSettings)
                                {
                                    Email = ConfigurationManager.AppSettings[key];
                                    string content = expiryEmailData.EmailContent.Replace("_Exchange_", exchange).Replace("_UpdatedTime_", Convert.ToString(indianTime)).Replace("_OpenPrice_", resopening).Replace("_High_", reshigh).Replace("_Low_", reslow).Replace("_Close_", resclosing).Replace("_FMV_", sp.FMV.ToString()).Replace("_FDate_", Convert.ToString(indianTime));

                                    //  string subject = fmvsuc.Message == "0" ? expiryEmailData.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 1st Attempt" : expiryEmailData.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 2nd Attempt";

                                    string subject = expiryEmailData.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 1st Attempt";


                                    StockPrice stockPrice = db1.Database.SqlQuery<StockPrice>("sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",
                                    new SqlParameter("IsSent", false),
                                    new SqlParameter("Date", sp.Date),
                                    new SqlParameter("ResponseMessage", string.Empty),
                                    new SqlParameter("Email", Email),
                                    new SqlParameter("NSEResponse", nseres),
                                    new SqlParameter("BSEResponse", bseres),
                                    new SqlParameter("Mode", "JSON"),
                                    new SqlParameter("Type", "FMV")
                                    ).FirstOrDefault();

                                    emailsent = Mailer.SendEmail(Email, subject, content, expiryEmailData.Attachment, "FMV", sp.Date.ToString("yyyy/MM/dd"));

                                    Console.WriteLine(Email);
                                }

                                //[start] customise notification

                                List<NotificationEmail> email = new List<NotificationEmail>();
                                email = db1.Database.SqlQuery<NotificationEmail>("GetFMVUsers").ToList();

                                foreach (NotificationEmail item in email)
                                {

                                    string subject = expiryEmailData.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 1st Attempt";

                                    string content = expiryEmailData.EmailContent.Replace("_Exchange_", exchange).Replace("_UpdatedTime_", Convert.ToString(indianTime)).Replace("_OpenPrice_", resopening).Replace("_High_", reshigh).Replace("_Low_", reslow).Replace("_Close_", resclosing).Replace("_FMV_", sp.FMV.ToString()).Replace("_FDate_", Convert.ToString(indianTime));

                                    StockPrice stockPrice = db1.Database.SqlQuery<StockPrice>("sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",
                                            new SqlParameter("IsSent", false),
                                            new SqlParameter("Date", dt),
                                            new SqlParameter("ResponseMessage", string.Empty),
                                            new SqlParameter("Email", item.OfficialEmailID),
                                            new SqlParameter("NSEResponse", nseres),
                                            new SqlParameter("BSEResponse", bseres),
                                            new SqlParameter("Mode", "JSON"),
                                            new SqlParameter("Type", "FMV")
                                            ).FirstOrDefault();

                                    emailsent = Mailer.SendEmail(item.OfficialEmailID, subject, content, expiryEmailData.Attachment, "FMV", sp.Date.ToString("yyyy/MM/dd"));


                                    Console.WriteLine(Email);
                                }

                                //[end] customise notification

                            }

                            if (emailsent == true)
                            {
                                Console.WriteLine("Email sent to '" + Email + "' successfully.");
                                successful++;
                            }
                            else
                            {
                                Console.WriteLine("Email sending to '" + Email + "' failed.");
                                failed++;
                            }
                        }
                    }

                    else
                    {
                        EmailData temp = db1.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                        new SqlParameter("mailer", "FMVFAIL")
                        ).FirstOrDefault();

                        foreach (string key in ConfigurationManager.AppSettings)
                        {
                            Email = ConfigurationManager.AppSettings[key];
                            // string content = temp.EmailContent.Replace("_Exchange_", exchange).Replace("_UpdatedTime_", Convert.ToString(indianTime)).Replace("_OpenPrice_", resopening).Replace("_High_", reshigh).Replace("_Low_", reslow).Replace("_Close_", resclosing).Replace("_FMV_", sp.FMV.ToString()).Replace("_FDate_", Convert.ToString(indianTime));
                            // string subject = temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime));

                            string subject = fmv.Message == "0" ? temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 1st Attempt" : temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 2nd Attempt";


                            StockPrice stockPrice = db1.Database.SqlQuery<StockPrice>("sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",
                            new SqlParameter("IsSent", false),
                            new SqlParameter("Date", dt),
                            new SqlParameter("ResponseMessage", string.Empty),
                            new SqlParameter("Email", Email),
                            new SqlParameter("NSEResponse", nseres),
                            new SqlParameter("BSEResponse", bseres),
                            new SqlParameter("Mode", "FAIL"),
                            new SqlParameter("Type", "FMVFAIL")
                            ).FirstOrDefault();

                            emailsent = Mailer.SendEmail(Email, subject, temp.EmailContent, temp.Attachment, "FMVFAIL", sp.Date.ToString("yyyy/MM/dd"));

                            Console.WriteLine(Email);
                        }

                        if (emailsent == true)
                        {
                            Console.WriteLine("Email sent to '" + Email + "' successfully.");
                            successful++;
                        }
                        else
                        {
                            Console.WriteLine("Email sending to '" + Email + "' failed.");
                            failed++;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                EmailData temp = db1.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                new SqlParameter("mailer", "FMVFAIL")
                 ).FirstOrDefault();

                if (fmv.Message == "0")
                {
                    foreach (string key in ConfigurationManager.AppSettings)
                    {
                        Email = ConfigurationManager.AppSettings[key];
                        // string content = temp.EmailContent.Replace("_Exchange_", exchange).Replace("_UpdatedTime_", Convert.ToString(indianTime)).Replace("_OpenPrice_", resopening).Replace("_High_", reshigh).Replace("_Low_", reslow).Replace("_Close_", resclosing).Replace("_FMV_", sp.FMV.ToString()).Replace("_FDate_", Convert.ToString(indianTime));

                        //string subject = temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime));

                        string subject = fmv.Message == "0" ? temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 1st Attempt" : temp.EmailSubject.Replace("_Date_", Convert.ToString(indianTime)) + " 2nd Attempt";


                        StockPrice stockPrice = db1.Database.SqlQuery<StockPrice>("sp_SubmitFMVMailer @IsSent, @Date, @ResponseMessage,@Email, @NSEResponse, @BSEResponse,@Mode,@Type",
                                new SqlParameter("IsSent", false),
                                new SqlParameter("Date", dt),
                                new SqlParameter("ResponseMessage", string.Empty),
                                new SqlParameter("Email", Email),
                                new SqlParameter("NSEResponse", nseres),
                                new SqlParameter("BSEResponse", bseres),
                                new SqlParameter("Mode", "FAIL"),
                                new SqlParameter("Type", "FMVFAIL")
                                ).FirstOrDefault();


                        emailsent = Mailer.SendEmail(Email, subject, temp.EmailContent.Replace("_Content_", ex.StackTrace), temp.Attachment, "FMVFAIL", sp.Date.ToString("yyyy/MM/dd"));

                        Console.WriteLine(Email);
                    }


                }
            }

            return sp;
        }
        //[END] FMV EMAIL NOTIFICATION

    }
}
