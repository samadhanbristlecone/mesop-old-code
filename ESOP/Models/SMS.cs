using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ESOP.Models
{
    public class SMS
    {
        public void SMSSend(string To, string Text)
        {
            try
            {
                if (To != "" && Text != "")
                {
                    string url = "https://alerts.solutionsinfini.com/api/v4/?method=sms&api_key=A62fb0e07c8df6a0ec19e6113d07b0679&to=" + To + "&sender=ESOPMM&message=" + Text;

                    HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(url);
                    NetworkCredential myCred = new NetworkCredential("empbenifit", "Mahindra@123");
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

       public class Product
        {
            public string To { get; set; }
            public string Text { get; set; }
            
        }

        //public async Task SMSSend_LDAPServer(string To, string Text)
        //{
        //    try
        //    {
                 
        //        using (var client = new HttpClient())
        //        {
        //            HttpResponseMessage response = new HttpResponseMessage();
        //            client.BaseAddress = new Uri("http://localhost:55048/");
        //            client.DefaultRequestHeaders.Accept.Clear();
        //            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


        //            // HTTP POST
        //            var gizmo = new Product() { To = To, Text= Text };
        //            response = await client.GetAsync("api/Common/SMSSend?To=8108821077&", gizmo).Result;
        //            if (response.IsSuccessStatusCode)
        //            {
        //                Uri gizmoUrl = response.Headers.Location;

        //                // HTTP PUT
        //                //gizmo.Price = 80;   // Update price
        //                //response = await client.PutAsJsonAsync(gizmoUrl, gizmo);

        //                //// HTTP DELETE
        //                //response = await client.DeleteAsync(gizmoUrl);
        //            }
        //        }
        //        //string responseString = string.Empty;
        //        //if (To != "" && Text != "")
        //        //{
        //        //    //string url = "https://alerts.solutionsinfini.com/api/v4/?method=sms&api_key=A62fb0e07c8df6a0ec19e6113d07b0679&to=" + To + "&sender=ESOPMM&message=" + Text;
        //        //    string url = "https://esopwebapp01-uat.azurewebsites.net/api/Common/SMSSend?To=" + To  + "&Text=" +Text;
        //        //       HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(url);
        //        //    NetworkCredential myCred = new NetworkCredential("104.211.76.95", "Mahindra@123");
        //        //    //Get response from the SMS Gateway Server and read the answer
        //        //    HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
        //        //    System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
        //        //    responseString = respStreamReader.ReadToEnd();
        //        //    respStreamReader.Close();
        //        //    myResp.Close();

        //        //}
        //      //  return response;

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }
}