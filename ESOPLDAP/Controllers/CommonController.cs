using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOPLDAP.Controllers
{
    public class CommonController : ApiController
    {
        public string SMSSend(string To, string Text)
        {
            try
            {
                string responseString = string.Empty;
                if (To != "" && Text != "")
                {
                    string url = "https://alerts.solutionsinfini.com/api/v4/?method=sms&api_key=A62fb0e07c8df6a0ec19e6113d07b0679&to=" + To + "&sender=ESOPMM&message=" + Text;

                    HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(url);
                    NetworkCredential myCred = new NetworkCredential("empbenefit", "Mahindra@123");
                    //Get response from the SMS Gateway Server and read the answer
                    HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                    System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                    responseString = respStreamReader.ReadToEnd();
                    respStreamReader.Close();
                    myResp.Close();
                }
                return responseString;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [ActionName("EmployeeExerciseCancelReq")]
        [HttpPost]
        public IHttpActionResult EmployeeExerciseCancelReq()
        {
            {
                SMS ObjSMS = new SMS();
                //List<ExerciseDetails> lst = new List<ExerciseDetails>();
                //lst = db.Database.SqlQuery<ExerciseDetails>(
                //    "USP_Update_EmployeeExerciseCancellations").ToList();

                //foreach (ExerciseDetails a in lst)
                //{
                string TokenNo = string.Empty;
                string EmailID = string.Empty;
                string PhoneNo = string.Empty;
                string msg = string.Empty;
                string type = string.Empty;
                //TokenNo = a.TokenNumber;
                //EmailID = a.MailID;
                PhoneNo = "8109988776";
                string r = "123456878687898980980980908";

                // msg = "Use" + r + "as OTP to verify your identity. Do not share OTP with anyone. Mahindra Integrated Business Solutions";
                msg = "Dear " + PhoneNo + ", Your exercise requestid- " + r + " has been cancelled due to payment delay.";

                if (PhoneNo != null || PhoneNo != "")
                {
                    ObjSMS.SMSSend(PhoneNo, msg);
                    type = "SMS";

                    //var sms = db.Database.ExecuteSqlCommand(
                    //"USP_Insert_SmsEmailHistory @TokenNo,@To,@Message,@Type",
                    // new SqlParameter("TokenNo", TokenNo),
                    // new SqlParameter("To", EmailID),
                    // new SqlParameter("Message", msg),
                    // new SqlParameter("Type", type)
                    // );
                }


                //if (EmailID != null || EmailID != "")
                //{
                //    // ObjSMS.Email(EmailID, msg);
                //    type = "EMAIL";

                //    var email = db.Database.ExecuteSqlCommand(
                //    "USP_Insert_SmsEmailHistory @TokenNo,@To,@Message,@Type",
                //     new SqlParameter("TokenNo", TokenNo),
                //     new SqlParameter("To", EmailID),
                //     new SqlParameter("Message", msg),
                //     new SqlParameter("Type", type)
                //     );
                //}


                //string message = "Your Payment has been cancelled for ExerciseNo number " + exe.ExerciseNumber + " !!";

                //notify("", "E", DateTime.Now, empN.Id, 0, false, false);



                // }

            }
            return Ok();
        }
    }
}
