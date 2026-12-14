using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Security;
using System.Configuration;
using System.Net.Http;
using System.Security.Cryptography;
using System.IO;
using Newtonsoft.Json.Linq;
using CAMSPayReQueryJob;

namespace CAMSPayReQueryJob
{
    class Program
    {
        public static string key = ConfigurationManager.AppSettings["key"];
        public static string url = ConfigurationManager.AppSettings["url"];
        public static string apikey = ConfigurationManager.AppSettings["apikey"];
        public static string requeryKey = ConfigurationManager.AppSettings["requeryKey"];
        public static string merchantid = ConfigurationManager.AppSettings["merchantid"];
        public static string subbillerid = ConfigurationManager.AppSettings["subbillerid"];
        public static byte[] ivvector = Encoding.UTF8.GetBytes("camspayaesvector");

        public static void Main(string[] args)
        {
            Entities1 db = new Entities1();
            string i = ""; string resValue = "";

            List<CAMSPayRequery.PendingTrans> str = new List<CAMSPayRequery.PendingTrans>();
            try
            {
                str = db.Database.SqlQuery<CAMSPayReQueryJob.CAMSPayRequery.PendingTrans>("[usp_GetPendingCAMSPayTran]").ToList();
                if (str != null)
                {
                    foreach (var transid in str)
                    {
                        i = RequeryAsync(str[0].TransactionID, str[0].OrderNo).GetAwaiter().GetResult(); 

                        // Parse the response string into a JObject
                        JObject responseJson = JObject.Parse(i);

                        // Get the value of the "res" key
                         resValue = (string)responseJson["res"];
                        try
                        {                            
                            if (!string.IsNullOrEmpty(resValue))
                            {
                                //[start] decrypt 

                                byte[] hash = null;

                                hash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));

                                string hashstring = BitConverter.ToString(hash).Replace("-", "").ToLower().Substring(0, 32);
                                string responseplain = null;
                                using (var cipher = Aes.Create())
                                {
                                    cipher.Mode = CipherMode.CBC;
                                    cipher.Padding = PaddingMode.PKCS7;
                                    cipher.KeySize = 256;
                                    cipher.BlockSize = 128;
                                    cipher.Key = Encoding.UTF8.GetBytes(hashstring);

                                    cipher.IV = ivvector;

                                    using (var decryptor = cipher.CreateDecryptor())
                                    {
                                        resValue = resValue.Replace('-', '+').Replace('_', '/');
                                        byte[] inputBytes = Convert.FromBase64String(resValue);
                                        byte[] outputBytes = decryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
                                        responseplain = Encoding.UTF8.GetString(outputBytes);
                                    }
                                }

                                //[end] decrypt 


                                // Parse the JSON string into a JObject
                                JObject jsonObject = JObject.Parse(responseplain);

                                // Extract the status object
                                JObject statusObject = (JObject)jsonObject["status"];

                                // Extract the values of the keys
                                string CAMSPayresc = statusObject["errorcode"].ToString();
                                string Message = statusObject["message"].ToString();
                                string version = statusObject["version"].ToString();
                                string resdatetime = statusObject["resdatetime"].ToString();

                                // Extract the first item in the data array
                                JObject dataObject = (JObject)statusObject["data"][0];


                                string merchantId ="", subBillerId = "",customerId = "", transactionid = "", camspayrefno = "", customerRefNo = "", BankRefNo = "", BankName = "",
                                 trxnStatus = "", trxnStatusDesc="", amount = "", trxnDate = "", trxnNote = "", vpa = "", transactedAccNo ="",
                                 transactedAccHolderName = "", ifsc = "", upiPayeeVpa = "", AccountNo = "", payoutStatus = "", payoutRefNo = "", deviceType = "", PaymentType = "", transactionIfsc ="", transactionAccountNo = "",request ="";

                                // Check if the 'data' array exists and has at least one element
                                // Extract the first item in the data array
                              
                                if (dataObject != null && dataObject.Count > 0)
                                {
                                     merchantId = dataObject["merchantid"].ToString();
                                     subBillerId = dataObject["subbillerid"].ToString();
                                     customerId = dataObject["custid"].ToString();
                                     transactionid = dataObject["trxnno"].ToString();
                                     camspayrefno = dataObject["camspayrefno"].ToString();
                                     customerRefNo = dataObject["customerrefno"].ToString();
                                     BankRefNo = dataObject["banktrxnno"].ToString();
                                     BankName = dataObject["bankname"].ToString();
                                     trxnStatus = dataObject["trxnstatus"].ToString();
                                     trxnStatusDesc = dataObject["trxnstatusdesc"].ToString();
                                     amount = dataObject["amount"].ToString();
                                     trxnDate = dataObject["trxndate"].ToString();
                                     trxnNote = dataObject["trxnnote"].ToString();
                                     vpa = dataObject["vpa"].ToString();
                                     transactedAccNo = dataObject["transactedaccno"].ToString();
                                     transactedAccHolderName = dataObject["transactedaccholdername"].ToString();
                                     ifsc = dataObject["ifsc"].ToString();
                                     upiPayeeVpa = dataObject["upipayeevpa"].ToString();
                                     AccountNo = dataObject["accountno"].ToString();
                                     payoutStatus = dataObject["payoutstatus"].ToString();
                                     payoutRefNo = dataObject["payoutrefno"].ToString();
                                     deviceType = dataObject["devicetype"].ToString();
                                     PaymentType = dataObject["paymenttype"].ToString();
                                     transactionIfsc = dataObject["transactionifsc"].ToString();
                                     transactionAccountNo = dataObject["transactionaccountno"].ToString();
                                     request = dataObject["request"].ToString();
                                }
                                else
                                {
                                    Console.Write("No data");
                                }

                                if (CAMSPayresc == "RC111" && trxnStatus == "CAPTURED")
                                {
                                    bool sresp = db.Database.SqlQuery<bool>(
                                "SP_Update_CAMSPayTransMapping @TransactionId,@CAMSPayresc, @PaymentType,@camspayrefno,@ResponseRaw,@version,@resdatetime,@ResponsePlain,@msg",
                            new SqlParameter("TransactionId", transactionid),
                            new SqlParameter("CAMSPayresc", CAMSPayresc),
                            new SqlParameter("PaymentType", PaymentType),
                            new SqlParameter("camspayrefno", camspayrefno),
                            new SqlParameter("ResponseRaw", i),
                             new SqlParameter("version", version),
                            new SqlParameter("resdatetime", resdatetime),
                            new SqlParameter("ResponsePlain", Convert.ToString(responseplain)),
                            new SqlParameter("msg", Convert.ToString(trxnStatus))
                            ).FirstOrDefault();


                                    db.Database.ExecuteSqlCommand(
                                                "usp_AddCAMSPGDetails @TransactionId,@BankName,@BankRefNo,@AccountNo",
                                            new SqlParameter("TransactionId", transactionid),
                                            new SqlParameter("BankName", BankName),
                                            new SqlParameter("BankRefNo", BankRefNo),
                                            new SqlParameter("AccountNo", AccountNo)
                                            );
                                }

                                else 
                                {
                                    bool sresp = db.Database.SqlQuery<bool>(
                             "SP_Update_CAMSPayTransMapping @TransactionId,@CAMSPayresc, @PaymentType,@camspayrefno,@ResponseRaw,@version,@resdatetime,@ResponsePlain,@msg",
                         new SqlParameter("TransactionId", transactionid),
                         new SqlParameter("CAMSPayresc", "RC000"),
                         new SqlParameter("PaymentType", PaymentType),
                         new SqlParameter("camspayrefno", camspayrefno),
                         new SqlParameter("ResponseRaw", i),
                         new SqlParameter("version", version),
                         new SqlParameter("resdatetime", resdatetime),
                        new SqlParameter("ResponsePlain", Convert.ToString(responseplain)),
                         new SqlParameter("msg", Convert.ToString(trxnStatus))
                         ).FirstOrDefault();
                                }
                            }

                            else
                            {
                                Console.Write("No data");
                            }
                        }
                        catch (Exception ex)
                        {
                            db.Database.ExecuteSqlCommand("usp_SubmitCAMSPayResponseError @Error,@URLName",
                                        new SqlParameter("Error", ex.Message)
                                        , new SqlParameter("URLName", "ReQueryDecryptionSubmitResponse"));
                        }

                    }                    
                }
            }

            catch (Exception ex)
            {              
                db.Database.ExecuteSqlCommand("usp_SubmitCAMSPayResponseError @Error,@URLName",
                                    new SqlParameter("Error", ex.Message)
                                    , new SqlParameter("URLName", "ReQueryAPIProc"));
            }
        }  
            
        public static async Task<string> RequeryAsync(string TransactionID, string OrderID)
        {

            string jsonResponse = "";
            try
            {
                string url = ConfigurationManager.AppSettings["url"];
                StringBuilder strbXML = new StringBuilder();
                var withBlock = strbXML;

                withBlock.Append("{");
                withBlock.Append("\"requeryKey\": \"" + requeryKey + "\",");
                withBlock.Append("\"trxnno\": \"" + TransactionID + "\",");
                withBlock.Append("\"orderno\": \"" + OrderID + "\",");
                withBlock.Append("\"merchantid\": \"" + ConfigurationManager.AppSettings["merchantid"] + "\",");
                withBlock.Append("\"subbillerid\": \"" + ConfigurationManager.AppSettings["subbillerid"] + "\"");
                withBlock.Append("}");

                var ejson = Encrypt(strbXML.ToString());
                // Create a JObject with your key-value pair
                JObject payload = new JObject();
                payload.Add("req", ejson);

                // Serialize the JObject to a string
                string jsonPayload = payload.ToString();


                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Headers.Add("apikey", apikey);
                    request.Headers.Add("Cookie", "SameSite=None; path=/i/");
                    request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                    var response = client.SendAsync(request).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        jsonResponse = response.Content.ReadAsStringAsync().Result;
                        Console.WriteLine(jsonResponse);
                    }
                }


                /*  Uri url1;
                  url1 = new Uri(url);
                   HttpClient client = new HttpClient();


                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = url1,
                        Headers = {
                            { "apikey", apikey }
                        //,{ "Content-Type", "application/json" }
                                   },
                        // Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                        Content = new StringContent(jsonPayload, null, "application/json")
                    };
                    var postTask = client.SendAsync(request);
                    postTask.Wait();
                    var result = postTask.Result;

                    if (postTask.Result.IsSuccessStatusCode)
                    {
                        var responseContent = postTask.Result.Content.ReadAsStringAsync();
                        responseContent.Wait();
                        jsonResponse = responseContent.Result;
                        Console.WriteLine(result);
                    } */


                /*  var client = new HttpClient();
                  var request = new HttpRequestMessage(HttpMethod.Post, "https://uat.camspay.com/camspayadminapi/v1/requery");
                  request.Headers.Add("apikey", "0cLi2XjJkWcvgm0I");
                //  request.Headers.Add("Cookie", "SameSite=None; path=/i/");
                  var content = new StringContent("{\"req\":\"lC_rwcgm2uUsH1gzTM7zNn_rHaWN_FJ4PkudjFn7FxGiOkMIqqUPNVuAyhy2HBPqBxXHDW1BGj7KimkMqIx5vHJFXO-TKgPyQwNWu99JWcxCV4oDEHOvfdkKM8SDHlchnO5X6OCmM68tlrw3UE7Hy5RKIOLvApBVUIeZ9bh1dY0KsCARnfu_jevTVqvkz00c\"}", null, "application/json");
                  request.Content = content;
                  var response = await client.SendAsync(request);
                  response.EnsureSuccessStatusCode();
                  Console.WriteLine(await response.Content.ReadAsStringAsync()); */




                /*  using (var client = new HttpClient())
                    {
                        var request = new HttpRequestMessage(HttpMethod.Post, url1);
                        request.Headers.Add("apikey", apikey);                   
                      //request.Content = new StringContent(jsonPayload, Encoding.UTF8);
                      request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                      var response = client.SendAsync(request).Result;
                        if (response.IsSuccessStatusCode)
                        {
                            jsonResponse = response.Content.ReadAsStringAsync().Result;

                        }
                    }*/
            }
            catch (Exception ex)
            {
                Entities1 db = new Entities1();
                db.Database.ExecuteSqlCommand("usp_SubmitCAMSPayResponseError @Error,@URLName",
                                    new SqlParameter("Error", ex.Message)
                                    , new SqlParameter("URLName", "ReQueryAPI"));
            }

            return jsonResponse;
        }

        public static string Encrypt(string inputString)
        {
            byte[] hash = null;
            
            hash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
            
            string hashstring = BitConverter.ToString(hash).Replace("-", "").ToLower().Substring(0, 32);


            using (var cipher = Aes.Create())
            {
                cipher.Mode = CipherMode.CBC;
                cipher.Padding = PaddingMode.PKCS7;
                cipher.KeySize = 256;
                cipher.BlockSize = 128;
                cipher.Key = Encoding.UTF8.GetBytes(hashstring);

                cipher.IV = ivvector;

                using (var encryptor = cipher.CreateEncryptor())
                {
                    byte[] inputBytes = Encoding.UTF8.GetBytes(inputString);
                    byte[] outputBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
                    string encrypted = Convert.ToBase64String(outputBytes);

                    encrypted = encrypted.Replace('+', '-').Replace('/', '_');
                    return encrypted;
                }
            }
        }

    }
}