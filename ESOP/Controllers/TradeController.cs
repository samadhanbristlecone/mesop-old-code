using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;

namespace ESOP.Controllers
{
    public class TradeController : ApiController
    {

        #region Global Variables
        private string FormFilePath;
        esopdbEntities db = new esopdbEntities();
        #endregion

        [AllRolesAuthorization(new int[] {  2, 5, 8, 9, 10, 11 })]
        [HttpPost, ActionName("InsertTrade")] //Preclerance details [FromBody]InsertTradeReq req
        public IHttpActionResult InsertTrade()
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                string fileName = "", fExtension = "";
                HttpPostedFile uploadedFile = HttpContext.Current.Request.Files["file"];
                //InsertTradeReq req = new InsertTradeReq();
                //Object obj= JsonConvert.DeserializeObject(HttpContext.Current.Request.Params["data"]);
                //req = (InsertTradeReq)obj;
                //string d = HttpContext.Current.Request.Form["data"];
                //Object obj = JsonConvert.DeserializeObject(HttpContext.Current.Request.Form["data"]);
                InsertTradeReq req = new InsertTradeReq();
                req = JsonConvert.DeserializeObject<InsertTradeReq>(HttpContext.Current.Request.Form["data"]);

                string tokenNumber = req.TokenNumber;
                if (uploadedFile != null)
                {
                    fileName = "Trade_" + tokenNumber + "_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString();
                    fExtension = Path.GetExtension(uploadedFile.FileName);
                    FormFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/TradeDocuments/");
                    uploadedFile.SaveAs(FormFilePath + fileName + fExtension);
                }

                var Result = db.Database.SqlQuery<InsertTradeRes>("USP_Insert_Trade @TokenNumber,@NoOfSharesTraded,@Trade_Transactiondate,@TransactionValue,@Doctype,@DocName,@GiftReceiverName,@GiftReceiverRelationShip,@AtoATransfer_ClientID,@AtoATransfer_DPID,@PanCard",
                  new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                  new SqlParameter("NoOfSharesTraded", ((object)req.NoOfSharesTraded) ?? DBNull.Value),
                  new SqlParameter("Trade_Transactiondate", ((object)req.Trade_Transactiondate) ?? DBNull.Value),
                  new SqlParameter("TransactionValue", ((object)req.TransactionValue) ?? DBNull.Value),
                  new SqlParameter("Doctype", ((object)req.Doctype) ?? DBNull.Value),
                  new SqlParameter("DocName", ((object)Convert.ToString(fileName + fExtension)) ?? DBNull.Value),
                  new SqlParameter("GiftReceiverName", ((object)req.GiftReceiverName) ?? DBNull.Value),
                  new SqlParameter("GiftReceiverRelationShip", ((object)req.GiftReceiverRelationShip) ?? DBNull.Value),
                  new SqlParameter("AtoATransfer_ClientID", ((object)req.AtoATransfer_ClientID) ?? DBNull.Value),
                  new SqlParameter("AtoATransfer_DPID", ((object)req.AtoATransfer_DPID) ?? DBNull.Value),
                  new SqlParameter("PanCard", ((object)req.PanCard) ?? DBNull.Value)
                 ).ToList();


                if (Result != null)
                {

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = Result,
                        Message = "Success"
                    };
                    return Ok(ListResponse);


                }
                else
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(ListResponse);
                }

            }
            catch (Exception ex)
            {
                var Errresponse = new
                {
                    ID = 2,
                    Message = "Failed, Details: " + ex.Message + "",
                    ResponseData = "Failed",
                };
                return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed, Details: " + ex.Message + ""));
            }

        }

        [AllRolesAuthorization(new int[] { 2, 5, 8, 9, 10, 11 })]
        [HttpPost, ActionName("GetTradeDetails")] //Preclerance details
        public IHttpActionResult GetTradeDetails([FromBody]InsertTradeReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<InsertTradeReq>("USP_Get_Trade @PageNo,@TokenNumber,@DocType,@FromDate,@ToDate,@Trade_Id",
                  new SqlParameter("PageNo", ((object)req.PageNo) ?? 0),
                  new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                  new SqlParameter("DocType", ((object)req.Doctype) ?? DBNull.Value),
                  new SqlParameter("FromDate", ((object)req.FromDate) ?? DBNull.Value),
                  new SqlParameter("ToDate", ((object)req.ToDate) ?? DBNull.Value),
                  new SqlParameter("Trade_Id", ((object)req.Trade_Id) ?? DBNull.Value)
                 ).ToList();


                if (Result != null)
                {

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = Result,
                        Message = "Success"
                    };
                    return Ok(ListResponse);


                }
                else
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(ListResponse);
                }

            }
            catch (Exception ex)
            {
                var Errresponse = new
                {
                    ID = 2,
                    Message = "Failed, Details: " + ex.Message + "",
                    ResponseData = "Failed",
                };
                return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed, Details: " + ex.Message + ""));
            }

        }

        [BasicAuthantication]
        [BasicAction]
        [AllRolesAuthorization(new int[] { 1,2,3,4,5,6,7,8,9,10,11})]
        [ActionName("GetWindowClosureSchedule")]
        [HttpPost]
        public IHttpActionResult GetWindowClosureSchedule()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<TradingWindowClosureSchedule> response = new List<TradingWindowClosureSchedule>();
                    response = db.Database.SqlQuery<TradingWindowClosureSchedule>(
                                                        "usp_GetWindowClosureSchedule"
                                                        ).ToList();
                    

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

    }
}
