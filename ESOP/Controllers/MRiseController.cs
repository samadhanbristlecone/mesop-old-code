using ESOP.Models;
using HtmlAgilityPack;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Http;
using ESOP.Helper;
using System.Web.Configuration;
using static ESOP.Models.FMVBindingModel;
using System.Net.Http;
using static ESOP.Helper.Alerts;
using System.Data.Entity.Infrastructure;
using System.Text;
using System.Configuration;
using System.Net.Http.Headers;
using System.Security.Cryptography;

namespace ESOP.Controllers
{

     [BasicAuthantication]
     [BasicAction]

    public class MRiseController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("SubmitPaymentListStatus")]
        [HttpPost]
        public IHttpActionResult SubmitPaymentListStatus([FromBody] SubmitPaymentListStatus_req getpaymentlistFilter)
        {
            try
            {
                var ListResp = new SubmitPaymentListStatusResponseNew();
                string msg = string.Empty;
                AlertInfo ai = new AlertInfo();
                MRiseDetResponse mRiseDetResponse = new MRiseDetResponse();

                foreach (var item in getpaymentlistFilter.ExerciseList)
                {
                    var d = db.Database.SqlQuery<SubmitPaymentListStatusResponse>("usp_SubmitPaymentListStatus @TokenNumber,@EmployeeID,@ExerciseRequestID,@Status,@ExercisedStatus,@PerquisiteStatus,@ExerciseRemarks,@PerquisiteRemarks",
                   new SqlParameter("TokenNumber", getpaymentlistFilter.TokenNumber),
                   new SqlParameter("EmployeeID", item.EmployeeID),
                   new SqlParameter("ExerciseRequestID", item.ExerciseRequestID != null ? item.ExerciseRequestID : 0),
                   new SqlParameter("Status", getpaymentlistFilter.Status),
                   new SqlParameter("ExercisedStatus", DbNullable(getpaymentlistFilter.ExercisedStatus)),
                   new SqlParameter("PerquisiteStatus", DbNullable(getpaymentlistFilter.PerquisiteStatus)),
                   new SqlParameter("ExerciseRemarks", DbNullable(getpaymentlistFilter.ExercisedRemarks)),
                   new SqlParameter("PerquisiteRemarks", DbNullable(getpaymentlistFilter.PerquisiteRemarks))

                   ).ToList();

                    var exe = db.EmployeeExerciseForms.Where(e => e.ID == item.ExerciseRequestID).SingleOrDefault();
                    var empN = db.EmployeeMasters.Where(x => x.EmpID == item.EmployeeID).SingleOrDefault();
                    if (getpaymentlistFilter.Status == "E")
                    {
                        var message = "Trust has been acknowledged payment details for request number " + exe.ExerciseNumber + " !!";
                        notify(message, "E", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferE");

                        // [Start] Mrise

                        ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertDetails @ExerciseId, @Type",
                                     new SqlParameter("ExerciseId", exe.ID),
                                     new SqlParameter("Type", "ShareTransferE")).FirstOrDefault();



                        mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity",
                    new SqlParameter("Activity", "MESOP Application Form In Order")).FirstOrDefault();

                        string content = mRiseDetResponse.Content.Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", DateTime.Now.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", Convert.ToString(ai.Options));

                        bool mrise = MriseAuth.GetServiceResponse(getpaymentlistFilter.TokenNumber, exe.ID, "MESOP Application Form In Order", content);


                        //[End] MRise

                    }
                    if (getpaymentlistFilter.Status.Trim() == "R")
                    {
                        db.Database.ExecuteSqlCommand(
                       "usp_reverseOptions @ExerciseId",
                       new SqlParameter("ExerciseId", item.ExerciseRequestID ?? 0));

                        var message = "Trust has been rejected payment for request number " + exe.ExerciseNumber + " Reason : " + getpaymentlistFilter.ExercisedRemarks + " !!";
                        notify(message, "R", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferR");
                    }
                    if (getpaymentlistFilter.Status == "O")
                    {
                        var message = "Please Re-Submit you request.Trust has been rejected payment for request number " + exe.ExerciseNumber + " Reason : " + getpaymentlistFilter.ExercisedRemarks + " !!";
                        notify(message, "O", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferO");


                        // [Start] Mrise                        
                        ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertDetails @ExerciseId, @Type",
                                     new SqlParameter("ExerciseId", exe.ID),
                                     new SqlParameter("Type", "ShareTransferO")).FirstOrDefault();

                        mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity",
                    new SqlParameter("Activity", "MESOP Application Form Discrepancy")).FirstOrDefault();

                        string content = mRiseDetResponse.Content.Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", DateTime.Now.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", Convert.ToString(ai.Options));

                        bool mrise = MriseAuth.GetServiceResponse(getpaymentlistFilter.TokenNumber, exe.ID, "MESOP Application Form Discrepancy", content);


                        //[End] MRise

                    }

                    if (getpaymentlistFilter.Status == "A")
                    {
                        var message = "Trust has been approved payment for request number " + exe.ExerciseNumber + " !!";
                        notify(message, "A", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferA");
                    }

                    msg = d[0].Message;
                }

                ListResp.ID = "1";
                ListResp.Message = msg;
                return Ok(ListResp);
            }
            catch (Exception ex)
            {
                var ListResp = new SubmitPaymentListStatusResponse()
                {
                    ID = "0",
                    Message = "Failed"
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        private void notify(string notifi, string type, DateTime specficDate, int forUser, int forRole, bool forAll, bool IsViewed)
        {
            var notif = db.Database.ExecuteSqlCommand(
   "sp_Notification @Notification,@Type,@ForSpecficDate,@ForUser,@ForRole,@ForAll," +
   "@IsViewed",
    new SqlParameter("Notification", notifi),
    new SqlParameter("Type", type),
    new SqlParameter("ForSpecficDate", specficDate),
   new SqlParameter("ForUser", forUser),
   new SqlParameter("ForRole", forRole),
    new SqlParameter("ForAll", forAll),
    new SqlParameter("IsViewed", IsViewed)
     );

        }

        public static SqlString DbNullable(string t)
        {
            if (t == null)
            {
                return SqlString.Null;
            }
            else
            {
                return t;
            }
        }

        [ActionName("TransferToDemat")]
        [HttpPost]
        public IHttpActionResult TransferToDemat([FromBody] SubmitPaymentListStatus_req getpaymentlistFilter)
        {
            try
            {

            }
            catch (Exception ex)
            {
                throw;
            }

            return Ok();
        }
    }
}
