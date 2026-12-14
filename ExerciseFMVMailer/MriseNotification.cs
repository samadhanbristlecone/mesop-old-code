using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Infrastructure;
using System.Text;
using System.Configuration;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Web;
using System.Globalization;
using System.Net.Http;
using System.Data.SqlClient;
using System.Net;
using System.IO;
using Newtonsoft.Json;

namespace ExerciseFMVMailer
{
    class MriseNotification
    {
    }
    public class MriseAuth
    {
        public static string resourceUri = ConfigurationManager.AppSettings["MRiseResourceURL"];
        public static string key = ConfigurationManager.AppSettings["MRiseKey"];
        public static string keyName = ConfigurationManager.AppSettings["MRiseKeyName"];
        public static string URL = ConfigurationManager.AppSettings["MRiseURL"];
        public static string workflowid = DateTime.Now.ToString("ddMMyyyymmss");
        public static string KeyURL = ConfigurationManager.AppSettings["MRiseKeyURL"];




        private static string createToken()
        {
            TimeSpan sinceEpoch = DateTime.UtcNow - new DateTime(1970, 1, 1);
            var week = 60 * 60 * 24 * 7;
            var expiry = Convert.ToString((int)sinceEpoch.TotalSeconds + week);
            string stringToSign = HttpUtility.UrlEncode(resourceUri) + "\n" + expiry;
            HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));

            var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(stringToSign)));

            var sasToken = String.Format(CultureInfo.InvariantCulture, "SharedAccessSignature sr={0}&sig={1}&se={2}&skn={3}", HttpUtility.UrlEncode(resourceUri), HttpUtility.UrlEncode(signature), expiry, keyName);

            return sasToken;
        }


        private static string GetKey()
        {
            string newkey = "";

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            WebRequest request = HttpWebRequest.Create(KeyURL);
            WebResponse response = request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream());
            newkey = reader.ReadToEnd();

            return newkey;

        }

        public static bool GetServiceResponse(string TokenNumber, int ExerciseID, string Activity, string content)
        {
            bool RespMessage;
            List<MRiseRequest> MRiseRequest = new List<MRiseRequest>();
            // string sasToken = MriseAuth.createToken();
            string sasToken = MriseAuth.GetKey();
            Entities db = new Entities();
            MRiseRequest.Add(new MRiseRequest
            {
                employeeId = TokenNumber,
                activityType = "MESOP",
                activity = Activity,
                identifier = Activity + "_" + ExerciseID + "_" + workflowid,
                workflowId = workflowid,
                status = "PENDING",
                viewUrl = null,
                approveUrl = null,
                rejectUrl = null,
                message = content,
                dueDate = null,
                isactionable = false,
                date = DateTime.Now.ToString("yyyyMMdd"),
                time = DateTime.Now.ToString("HH:mm:ss")
            });


            string json = JsonConvert.SerializeObject(MRiseRequest);

            HttpClient client = new HttpClient();

            client.BaseAddress = new Uri(URL);
            client.DefaultRequestHeaders.Add("Authorization", sasToken);
            client.DefaultRequestHeaders.Add("BrokerProperties", "{\"MessageId\" : \"notification\"}");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var postTask = client.PostAsJsonAsync("", MRiseRequest);
            var result = postTask.Result;

            if (result.IsSuccessStatusCode)
            {
                RespMessage = true;
                var log = db.Database.ExecuteSqlCommand("SubmitMriseLog @TokenNumber,@Body,@RespStatus",
                    new SqlParameter("TokenNumber", TokenNumber),
                    new SqlParameter("Body", json),
                    new SqlParameter("RespStatus", RespMessage));
            }
            else
            {
                RespMessage = false;
            }
            return RespMessage;
        }
    }

    public class MRiseRequest

    {
        public string employeeId { get; set; }
        public string activityType { get; set; }
        public string activity { get; set; }
        public string identifier { get; set; }
        public string workflowId { get; set; }
        public string status { get; set; }
        public object viewUrl { get; set; }
        public object approveUrl { get; set; }
        public object rejectUrl { get; set; }
        public string message { get; set; }
        public object dueDate { get; set; }
        public bool isactionable { get; set; }
        public string date { get; set; }
        public string time { get; set; }
    }


    public class MRiseDetResponse
    {
        public string Identifier { get; set; }
        public string Activity { get; set; }
        public string Content { get; set; }
        public bool? IsActionable { get; set; }
        public bool? isMnM { get; set; }
    }
}
