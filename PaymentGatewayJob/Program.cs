using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using Newtonsoft.Json;

namespace PaymentGatewayJob
{

    public class SplitAPIJsonSplit
    {
        public string merchantId { get; set; }
        public string splitAmount { get; set; }
        public string aggregatorSubTransactionId { get; set; }
        public string aggregatorCharges { get; set; }
        public string aggregatorDiscount { get; set; }
        public string sellerDiscount { get; set; }
        public string CODAmount { get; set; }
        public string CODMode { get; set; }
        public string splitDetails { get; set; }
        public string amountToBeSettled { get; set; }
    }

    public class SplitAPIResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public Result result { get; set; }
        public object errorCode { get; set; }
        public object responseCode { get; set; }
    }

    public class Result
    {
        public int paymentId { get; set; }
        //public Splitidmap splitIdMap { get; set; }
    }

    //public class Splitidmap
    //{
    //    public int _2021000239250521051351P { get; set; }
    //    public int _2021000239250521051351E { get; set; }
    //}

    public class ReleaseDetails
    {
        public string SubPaymentId { get; set; }
        public int PayUMerchantId { get; set; }
        public double Amount { get; set; }
    }

    public class SplitDetails
    {
        public int PayUMerchantId { get; set; }
        public double TotalAmount { get; set; }
        public double Amount { get; set; }
        public string SubTransactionId { get; set; }

        public int SplitId { get; set; }
    }
    class Program
    {
        static EntitiesProd db = new EntitiesProd();
        static void Main(string[] args)
        {

            //db.Database.ExecuteSqlCommand("usp_UpdateFailedTrans");
            int i = VerifyT();
            //int j = Split();
            //int K = Release();
            Console.ReadKey();


        }
        public static string Generatehash512(string text)
        {

            byte[] message = Encoding.UTF8.GetBytes(text);

            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] hashValue;
            SHA512Managed hashString = new SHA512Managed();
            string hex = "";
            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;

        }

        public static int Release()
        {
            List<string> str = new List<string>();
           // List<string> str = db.Database.SqlQuery<string>("[usp_GetPendingVerify] @Type", new SqlParameter("Type", "Release")).ToList();
            str.Add("2023000260200223104331");
            //str.Add("2021000447070621065636");
            //str.Add("2021000448070621070009");
            //str.Add("2021000449070621072836");
            //str.Add("2021000449070621073125");
            if (str != null)
            {
                foreach (string transid in str)
                {
                    List<ReleaseDetails> rd = new List<ReleaseDetails>();
                    rd = db.Database.SqlQuery<ReleaseDetails>(
                "usp_GetReleaseDetails @TransactionId",
                new SqlParameter("TransactionId", transid)).ToList();
                    if (rd != null)
                    {
                        if (rd.Count > 0)
                        {
                            int ct = 0;
                            foreach (ReleaseDetails r in rd)
                            {
                                if (r.Amount > 0)
                                {
                                    Newtonsoft.Json.Linq.JObject jsonrelease;
                                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                                    string spliturl = ConfigurationManager.AppSettings["ReleaseAPIUrl"];
                                    string splitparamsall = "paymentId=" + r.SubPaymentId + "&merchantId=" + r.PayUMerchantId.ToString();
                                    using (System.Net.WebClient wc = new System.Net.WebClient())
                                    {
                                        wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                                        wc.Headers[System.Net.HttpRequestHeader.Authorization] = ConfigurationManager.AppSettings["AuthorizationHeader"];
                                        string HtmlResult = wc.UploadString(spliturl, splitparamsall);
                                        jsonrelease = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                                        if (jsonrelease != null)
                                        {
                                            if (jsonrelease["status"].ToString() == "0")
                                            {
                                                db.Database.ExecuteSqlCommand(
                    "usp_UpdateReleaseSuccess @TransactionId, @SubPaymentId, @PayUMerchantId",
                    new SqlParameter("TransactionId", (object)transid ?? DBNull.Value),
                    new SqlParameter("SubPaymentId", (object)r.SubPaymentId ?? DBNull.Value),
                    new SqlParameter("PayUMerchantId", (object)r.PayUMerchantId ?? DBNull.Value)
                    );
                                                ct++;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    ct++;
                                }
                            }
                            db.Database.ExecuteSqlCommand(
                "usp_UpdateReleaseDetails @TransactionId, @PayUStatus",
                new SqlParameter("TransactionId", (object)transid ?? DBNull.Value),
                new SqlParameter("PayUStatus", ct > 1 ? "RS" : "RF")
                );
                        }
                    }
                }
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public static int Split()
        {
            List<string> str = new List<string>();
           // List<string> str = db.Database.SqlQuery<string>("[usp_GetPendingVerify] @Type", new SqlParameter("Type", "Split")).ToList();
            //str.Add("EntitiesProd");
            //str.Add("2022002835221122043917");
            //str.Add("2021000448070621070009");
            //str.Add("2021000449070621072836");
            //str.Add("2021000449070621073125");
            if (str != null)
            {
                foreach (string transid in str)
                {
                    List<SplitDetails> splitDetails = new List<SplitDetails>();
                    splitDetails = db.Database.SqlQuery<SplitDetails>(
                "usp_GetSplitPaymentDetails @TransactionId",
                new SqlParameter("TransactionId", transid)).ToList();
                    if (splitDetails != null)
                    {
                        if (splitDetails[0].SplitId != 0)
                        {
                            if (splitDetails.Count == 2)
                            {
                                List<SplitAPIJsonSplit> splitAPIJsonSplits = new List<SplitAPIJsonSplit>();
                                foreach (SplitDetails s in splitDetails)
                                {
                                    if (s.Amount > 0)
                                    {
                                        splitAPIJsonSplits.Add(new SplitAPIJsonSplit
                                        {
                                            aggregatorSubTransactionId = s.SubTransactionId,
                                            aggregatorCharges = "0",
                                            aggregatorDiscount = "0",
                                            amountToBeSettled = s.Amount.ToString(),
                                            CODAmount = "0",
                                            CODMode = "1",
                                            merchantId = s.PayUMerchantId.ToString(),
                                            sellerDiscount = "0",
                                            splitAmount = s.Amount.ToString(),
                                            splitDetails = s.SubTransactionId
                                        });
                                    }
                                }
                                Newtonsoft.Json.Linq.JObject jsonsplit;
                                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                                string spliturl = ConfigurationManager.AppSettings["SplitAPIUrl"];
                                string splitparamsall = "merchantKey=" + ConfigurationManager.AppSettings["Key"] + "&merchantTransactionId=" + transid + "&totalAmount=" + splitDetails[0].TotalAmount.ToString() + "&totalDiscount=0&jsonSplits=" + JsonConvert.SerializeObject(splitAPIJsonSplits);
                                using (System.Net.WebClient wc = new System.Net.WebClient())
                                {
                                    wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                                    wc.Headers[System.Net.HttpRequestHeader.Authorization] = ConfigurationManager.AppSettings["AuthorizationHeader"];
                                    string HtmlResult = wc.UploadString(spliturl, splitparamsall);
                                    jsonsplit = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                                    if (jsonsplit != null)
                                    {
                                        if (jsonsplit["status"].ToString() == "0")
                                        {
                                            db.Database.ExecuteSqlCommand(
                    "usp_UpdateSplitMainDetails @TransactionId,@PaymentId, @SplitId",
                    new SqlParameter("TransactionId", (object)transid ?? DBNull.Value),
                    new SqlParameter("PaymentId", (object)jsonsplit["result"]["paymentId"].ToString() ?? DBNull.Value),
                    new SqlParameter("SplitId", (object)splitDetails[0].SplitId ?? DBNull.Value)
                    );
                                            foreach (SplitDetails sd in splitDetails)
                                            {
                                                if (jsonsplit["result"]["splitIdMap"][sd.SubTransactionId] != null)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                    "usp_UpdateSplitDetails @SubTransactionId,@SubPaymentId",
                    new SqlParameter("SubTransactionId", (object)sd.SubTransactionId ?? DBNull.Value),
                    new SqlParameter("SubPaymentId", (object)jsonsplit["result"]["splitIdMap"][sd.SubTransactionId].ToString() ?? DBNull.Value));
                                                }
                                            }
                                        }
                                        else
                                        {
                                            db.Database.ExecuteSqlCommand(
                    "usp_DeleteSplit @TransactionId, @SplitReq, @SplitResp",
                    new SqlParameter("TransactionId", (object)transid ?? DBNull.Value),
                    new SqlParameter("SplitReq", (object)splitparamsall ?? DBNull.Value),
                    new SqlParameter("SplitResp", (object)HtmlResult ?? DBNull.Value)
                    );
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return 1;
            }
            else
            {
                return 0;
            }

        }

        public static int Verify()
        {
            //Entities db = new Entities();
            List<string> str = db.Database.SqlQuery<string>("[usp_GetPendingVerify] @Type", new SqlParameter("Type", "Verify")).ToList();
           // List<string> str = new List<string>();
            //str.Clear();
            str.Add("2021000915150721075803");
            if (str != null)
            {
                if (str.Count > 0)
                {
                    string order_id = str.Select(i => i).Aggregate((i, j) => i + "|" + j);
                    string hashString123 = ConfigurationManager.AppSettings["Key"] + "|verify_payment|" + order_id + "|" + ConfigurationManager.AppSettings["Salt"];
                    Newtonsoft.Json.Linq.JObject json;
                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                    string url = ConfigurationManager.AppSettings["VerifyAPIUrl"] + "postservice.php?form=2";
                    string paramsall = "key=" + ConfigurationManager.AppSettings["Key"] + "&command=verify_payment&var1=" + order_id + "&hash=" + Generatehash512(hashString123);
                    using (System.Net.WebClient wc = new System.Net.WebClient())
                    {
                        wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                        string HtmlResult = wc.UploadString(url, paramsall);
                        json = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                    }
                    if (json != null)
                    {
                        if (json["status"] != null)
                        {
                            if (Int32.Parse(json["status"].ToString()) == 1)
                            {
                                if (json["transaction_details"] != null)
                                {
                                    foreach (string order in str)
                                    {
                                        if (json["transaction_details"][order] != null)
                                        {

                                            //if (json["transaction_details"][order_id]["status"].ToString() == "pending" || json["transaction_details"][order_id]["status"].ToString() == "failed")
                                            //{
                                            bool srespv = db.Database.SqlQuery<bool>(
                                            "SP_Update_PayTransVerifyMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@Amount,@Error,@User,@AdditionalCharges,@Mihpayid,@CardNo",
                                            new SqlParameter("TransactionId", (object)order ?? DBNull.Value),
                                            new SqlParameter("status", (object)json["transaction_details"][order]["status"].ToString() ?? DBNull.Value),
                                            new SqlParameter("bankcode", (object)json["transaction_details"][order]["bankcode"].ToString() ?? DBNull.Value),
                                            new SqlParameter("PG_TYPE", (object)json["transaction_details"][order]["PG_TYPE"].ToString() ?? DBNull.Value),
                                            new SqlParameter("bank_ref_num", (object)json["transaction_details"][order]["bank_ref_num"].ToString() ?? DBNull.Value),
                                            new SqlParameter("unmappedstatus", (object)json["transaction_details"][order]["unmappedstatus"].ToString() ?? DBNull.Value),
                                            new SqlParameter("Mode", (object)json["transaction_details"][order]["mode"].ToString() ?? DBNull.Value),
                                            //new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                                            //new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                                            new SqlParameter("Amount", (object)double.Parse(json["transaction_details"][order]["amt"].ToString()) ?? DBNull.Value),
                                            new SqlParameter("Error", (object)json["transaction_details"][order]["error_code"].ToString() ?? DBNull.Value),
                                            new SqlParameter("User", "PayUVerify"),
                            new SqlParameter("AdditionalCharges", json["transaction_details"][order]["additional_charges"].ToString() == "" ? DBNull.Value : (object)double.Parse(json["transaction_details"][order]["additional_charges"].ToString())),
                            new SqlParameter("Mihpayid", (object)json["transaction_details"][order]["mihpayid"].ToString() ?? DBNull.Value),
                    new SqlParameter("CardNo", (object)json["transaction_details"][order]["card_no"].ToString() ?? DBNull.Value)
                                            ).FirstOrDefault();


                                            //Entities db = new Entities();
                                            db.Database.ExecuteSqlCommand(
                                            "SP_ConfirmPayment @TransactionId,@status",
                                            new SqlParameter("TransactionId", (object)order ?? DBNull.Value),
                                            new SqlParameter("status", (object)json["transaction_details"][order]["status"].ToString() ?? DBNull.Value)

                                            );

                                        }

                                    }
                                }
                            }
                        }


                    }
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }

        public static int VerifyT()
        {
            EntitiesProd db = new EntitiesProd();
            DateTime dt2 = new DateTime(2023,04,21);
            List<string> str = db.Database.SqlQuery<string>("[usp_GetFailureTransactions] @FromDate", new SqlParameter("FromDate", dt2)).ToList();
            // List<string> str = new List<string>();
           // str.Clear();
             //str.Add("2023000507090323014150");
            StringBuilder rs =new StringBuilder();
            if (str != null)
            {
                if (str.Count > 0)
                {
                    string order_id = str.Select(i => i).Aggregate((i, j) => i + "|" + j);
                    string hashString123 = ConfigurationManager.AppSettings["Key"] + "|verify_payment|" + order_id + "|" + ConfigurationManager.AppSettings["Salt"];
                    Newtonsoft.Json.Linq.JObject json;
                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                    string url = ConfigurationManager.AppSettings["VerifyAPIUrl"] + "postservice.php?form=2";
                    string paramsall = "key=" + ConfigurationManager.AppSettings["Key"] + "&command=verify_payment&var1=" + order_id + "&hash=" + Generatehash512(hashString123);
                    using (System.Net.WebClient wc = new System.Net.WebClient())
                    {
                        wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                        string HtmlResult = wc.UploadString(url, paramsall);
                        json = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                    }
                    if (json != null)
                    {
                        if (json["status"] != null)
                        {
                            if (Int32.Parse(json["status"].ToString()) == 1)
                            {
                                if (json["transaction_details"] != null)
                                {
                                    string r = json["transaction_details"][str[0]]["status"].ToString();
                                    if (r.Trim()=="success")
                                    {
                                        Console.WriteLine(str);
                                    }
                                    //rs.AppendLine(json.ToString());
                    //                foreach (string order in str)
                    //                {
                    //                    if (json["transaction_details"][order] != null)
                    //                    {

                                    //                        //if (json["transaction_details"][order_id]["status"].ToString() == "pending" || json["transaction_details"][order_id]["status"].ToString() == "failed")
                                    //                        //{
                                    //                        bool srespv = db.Database.SqlQuery<bool>(
                                    //                        "SP_Update_PayTransVerifyMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@Amount,@Error,@User,@AdditionalCharges,@Mihpayid,@CardNo",
                                    //                        new SqlParameter("TransactionId", (object)order ?? DBNull.Value),
                                    //                        new SqlParameter("status", (object)json["transaction_details"][order]["status"].ToString() ?? DBNull.Value),
                                    //                        new SqlParameter("bankcode", (object)json["transaction_details"][order]["bankcode"].ToString() ?? DBNull.Value),
                                    //                        new SqlParameter("PG_TYPE", (object)json["transaction_details"][order]["PG_TYPE"].ToString() ?? DBNull.Value),
                                    //                        new SqlParameter("bank_ref_num", (object)json["transaction_details"][order]["bank_ref_num"].ToString() ?? DBNull.Value),
                                    //                        new SqlParameter("unmappedstatus", (object)json["transaction_details"][order]["unmappedstatus"].ToString() ?? DBNull.Value),
                                    //                        new SqlParameter("Mode", (object)json["transaction_details"][order]["mode"].ToString() ?? DBNull.Value),
                                    //                        //new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                                    //                        //new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                                    //                        new SqlParameter("Amount", (object)double.Parse(json["transaction_details"][order]["amt"].ToString()) ?? DBNull.Value),
                                    //                        new SqlParameter("Error", (object)json["transaction_details"][order]["error_code"].ToString() ?? DBNull.Value),
                                    //                        new SqlParameter("User", "PayUVerify"),
                                    //        new SqlParameter("AdditionalCharges", json["transaction_details"][order]["additional_charges"].ToString() == "" ? DBNull.Value : (object)double.Parse(json["transaction_details"][order]["additional_charges"].ToString())),
                                    //        new SqlParameter("Mihpayid", (object)json["transaction_details"][order]["mihpayid"].ToString() ?? DBNull.Value),
                                    //new SqlParameter("CardNo", (object)json["transaction_details"][order]["card_no"].ToString() ?? DBNull.Value)
                                    //                        ).FirstOrDefault();


                                    //                        //Entities db = new Entities();
                                    //                        db.Database.ExecuteSqlCommand(
                                    //                        "SP_ConfirmPayment @TransactionId,@status",
                                    //                        new SqlParameter("TransactionId", (object)order ?? DBNull.Value),
                                    //                        new SqlParameter("status", (object)json["transaction_details"][order]["status"].ToString() ?? DBNull.Value)

                                    //                        );

                                    //                    }

                                    //                }
                                }
                            }
                        }


                    }
                    
                    string t = rs.ToString();
                    return 1;
                }
                else
                {
                    return 0;
                }
                
            }
            else
            {
                return 0;
            }
        }


    }
}
