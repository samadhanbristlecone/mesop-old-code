using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ESOPAlertService.Models;
using System.Text.RegularExpressions;
using System.Configuration;
using Newtonsoft.Json;
using System.Web;

namespace ESOPAlertService.Controllers
{
    public class SMSController : ApiController
    {
        Regex regex = new Regex(@"^[0-9]+$");

        public string extractMobileNo(string no)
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

        public string Get()
        {
            return "Welcome To SMS System";
        }
        public AlertResponse SendSMS(SMSRequest request)
        {
            try
            {
                string mobileno = extractMobileNo(request.To_Mobile);
                if (mobileno.Length != 10 || (!regex.IsMatch(mobileno)))
                    return (new AlertResponse { Status = 0, Message = "Invalid Mobile Number" });

                string smsURL = ConfigurationManager.AppSettings["SMSAPILink"] + @"&to=" + mobileno + @"&sender=ESOPMM&message=" + HttpUtility.UrlEncode(request.Send_Msg);
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (WebClient client = new WebClient())
                {
                    client.Credentials = System.Net.CredentialCache.DefaultCredentials; 
                    string s = client.DownloadString(smsURL);
                     var responseObject = Newtonsoft.Json.JsonConvert.DeserializeObject<Response>(s); 
                    responseObject.Module = "SMS";
                    if (responseObject.Status != "OK")
                        return (new AlertResponse { Status = 0, Message = responseObject.Message });
                    else
                        return (new AlertResponse { Status = 1, Message = "SMS Sent" });

                }
            }
            catch (Exception  ex)
            {
                return (new AlertResponse { Status = 0, Message = ex.Message });
            }
        }
    }
}
