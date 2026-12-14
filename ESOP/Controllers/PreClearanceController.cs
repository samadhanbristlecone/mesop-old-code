using ESOP.Helper;
using ESOP.Models;
using HtmlAgilityPack;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.EmployeeBindingModel;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 6 })]
    public class PreClearanceController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("GetPreClearanceStatus")]
        [HttpPost]
        public IHttpActionResult GetPreClearanceStatus([FromBody]PreClearanceGetModel request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                //PreClearanceData response = new PreClearanceData();
                //response.SharesAlloted = 3914;
                //response.PendingShares = 100;
                //response.SharesCleared = 0;
                //response.BalanceNotApproved = 3814;
                //return Ok(response);
                PreClearanceData response = new PreClearanceData();
                List<PreClearanceData> udd = new List<PreClearanceData>();
                udd = db.Database.SqlQuery<PreClearanceData>("usp_GetPreClearanceStatus @UserId",
                            new SqlParameter("UserId", request.UserId)
                            ).ToList();
                if (udd != null)
                {
                    if (udd.Count > 0)
                    {
                        response = udd[0];
                    }
                }

                return Ok(response);
            }
        }

        [ActionName("ApplyPreClearance")]
        [HttpPost]
        public IHttpActionResult ApplyPreClearance([FromBody]ApplyClearanceGetModel request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                UserDematDetails response = new UserDematDetails();
                List<UserDematDetails> udd = new List<UserDematDetails>();
                udd = db.Database.SqlQuery<UserDematDetails>("usp_ApplyPreClearance @TokenId, @NoOfShares",
                            new SqlParameter("TokenId", request.TokenNumber),
                            new SqlParameter("NoOfShares", request.NoOfShares)
                            ).ToList();
                if(udd!=null)
                {
                    if(udd.Count>0)
                    {
                        response = udd[0];
                    }
                }

                return Ok(response);
            }
        }

        [ActionName("ConfirmPreClearance")]
        [HttpPost]
        public IHttpActionResult ConfirmPreClearance([FromBody]ConfirmClearanceModel PreClearanceData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {


                ConfirmClearanceModel response = new ConfirmClearanceModel();

                try
                {

                    var PreClearancedata = db.Database.SqlQuery<ConfirmClearanceModel>(
                    "USP_InsertPreClearance @TokenNumber,@CreatedBy,@NoOfShares,@PermanentAddress,@DepositoryName,@DPIDNo,@DepositoryParticipantsName,@ClientID",
                    new SqlParameter("TokenNumber", PreClearanceData.TokenNumber),
                    new SqlParameter("CreatedBy", PreClearanceData.CreatedBy!= null ? PreClearanceData.CreatedBy : ""),
                    new SqlParameter("NoOfShares", Convert.ToInt32(PreClearanceData.NoOfShares) != 0 ? Convert.ToInt32(PreClearanceData.NoOfShares) :0),
                    new SqlParameter("PermanentAddress", PreClearanceData.PermanentAddress != null ? PreClearanceData.PermanentAddress : ""),
                    new SqlParameter("DepositoryName", PreClearanceData.DepositoryName != null ? PreClearanceData.DepositoryName : ""),
                    new SqlParameter("DPIDNo", Convert.ToInt32(PreClearanceData.DPIDNo) != 0 ? Convert.ToInt32(PreClearanceData.DPIDNo) : 0),
                    new SqlParameter("DepositoryParticipantsName", PreClearanceData.DepositoryParticipantsName != null ? PreClearanceData.DepositoryParticipantsName : ""),
                    new SqlParameter("ClientID", Convert.ToInt32(PreClearanceData.ClientID) != 0 ? Convert.ToInt32(PreClearanceData.ClientID) : 0)
                    ).SingleOrDefault();


                   // return Ok("PreClearance has been successfully created with PreClearanceId" + PreClearanceData.TokenNumber + "!!");

                    var path = System.Web.Hosting.HostingEnvironment.MapPath("~/ConfirmPreClearance/t.html");

                    var doc = new HtmlDocument();
                    doc.Load(path);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'TokenNumber')]")[0].InnerHtml = TidyTrim(PreClearanceData.TokenNumber);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'CreatedBy')]")[0].InnerHtml = TidyTrim(PreClearanceData.CreatedBy);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'NoOfShares')]")[0].InnerHtml = TidyTrim(PreClearanceData.NoOfShares);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'PermanentAddress')]")[0].InnerHtml = TidyTrim(PreClearanceData.PermanentAddress);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'DepositoryName')]")[0].InnerHtml = TidyTrim(PreClearanceData.DepositoryName);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'DPIDNo')]")[0].InnerHtml = TidyTrim(PreClearanceData.DPIDNo);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'DepositoryParticipantsName')]")[0].InnerHtml = TidyTrim(PreClearanceData.DepositoryParticipantsName);
                    doc.DocumentNode.SelectNodes("//span[contains(@id,'ClientID')]")[0].InnerHtml = TidyTrim(PreClearanceData.ClientID);

                    var body = doc.DocumentNode.SelectNodes("//body");
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        StringReader sr = new StringReader(body[0].InnerHtml);
                        Document document = new Document(PageSize.A4);
                        PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
                        document.Open();
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
                        document.Close();
                        writer.Close();
                        var bytes = memoryStream.ToArray();
                        response.PDFBase64String = Convert.ToBase64String(bytes);

                        //    PreClearancePDF response = new PreClearancePDF();
                        //response.Message = "Success";
                        //response.PDFBase64String = "JVBERi0xLjYNJeLjz9MNCjI0IDAgb2JqDTw8L0ZpbHRlci9GbGF0ZURlY29kZS9GaXJzdCA0L0xlbmd0aCAyMTYvTiAxL1R5cGUvT2JqU3RtPj5zdHJlYW0NCmjePI9RS8MwFIX/yn1bi9jepCQ6GYNpFBTEMsW97CVLbjWYNpImmz/fVsXXcw/f/c4SEFarepPTe4iFok8dU09DgtDBQx6TMwT74vaLTE7uSPDUdXM0Xe/73r1FnVwYYEtHR6d9WdY3kX4ipRMV6oojSmxQMoGyac5RLBAXf63p38aGA7XPorLewyvFcYaJile8rB+D/YcwiRdMMGScszO8/IW0MdhsaKKYGA46gXKTr/cUQVY4We/cYMNpnLVeXPJUXHs9fECr7kAFk+eZ5Xr9LcAAfKpQrA0KZW5kc3RyZWFtDWVuZG9iag0yNSAwIG9iag08PC9GaWx0ZXIvRmxhdGVEZWNvZGUvRmlyc3QgNC9MZW5ndGggNDkvTiAxL1R5cGUvT2JqU3RtPj5zdHJlYW0NCmjeslAwULCx0XfOL80rUTDU985MKY42NAIKBsXqh1QWpOoHJKanFtvZAQQYAN/6C60NCmVuZHN0cmVhbQ1lbmRvYmoNMjYgMCBvYmoNPDwvRmlsdGVyL0ZsYXRlRGVjb2RlL0ZpcnN0IDkvTGVuZ3RoIDQyL04gMi9UeXBlL09ialN0bT4+c3RyZWFtDQpo3jJTMFAwVzC0ULCx0fcrzS2OBnENFIJi7eyAIsH6LnZ2AAEGAI2FCDcNCmVuZHN0cmVhbQ1lbmRvYmoNMjcgMCBvYmoNPDwvRmlsdGVyL0ZsYXRlRGVjb2RlL0ZpcnN0IDUvTGVuZ3RoIDEyMC9OIDEvVHlwZS9PYmpTdG0+PnN0cmVhbQ0KaN4yNFIwULCx0XfOzytJzSspVjAyBgoE6TsX5Rc45VdEGwB5ZoZGCuaWRrH6vqkpmYkYogGJRUCdChZgfUGpxfmlRcmpxUAzA4ryk4NTS6L1A1zc9ENSK0pi7ez0g/JLEktSFQz0QyoLUoF601Pt7AACDADYoCeWDQplbmRzdHJlYW0NZW5kb2JqDTIgMCBvYmoNPDwvTGVuZ3RoIDM1MjUvU3VidHlwZS9YTUwvVHlwZS9NZXRhZGF0YT4+c3RyZWFtDQo8P3hwYWNrZXQgYmVnaW49Iu+7vyIgaWQ9Ilc1TTBNcENlaGlIenJlU3pOVGN6a2M5ZCI/Pgo8eDp4bXBtZXRhIHhtbG5zOng9ImFkb2JlOm5zOm1ldGEvIiB4OnhtcHRrPSJBZG9iZSBYTVAgQ29yZSA1LjQtYzAwNSA3OC4xNDczMjYsIDIwMTIvMDgvMjMtMTM6MDM6MDMgICAgICAgICI+CiAgIDxyZGY6UkRGIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyI+CiAgICAgIDxyZGY6RGVzY3JpcHRpb24gcmRmOmFib3V0PSIiCiAgICAgICAgICAgIHhtbG5zOnBkZj0iaHR0cDovL25zLmFkb2JlLmNvbS9wZGYvMS4zLyIKICAgICAgICAgICAgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIgogICAgICAgICAgICB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIKICAgICAgICAgICAgeG1sbnM6ZGM9Imh0dHA6Ly9wdXJsLm9yZy9kYy9lbGVtZW50cy8xLjEvIj4KICAgICAgICAgPHBkZjpQcm9kdWNlcj5BY3JvYmF0IERpc3RpbGxlciA2LjAgKFdpbmRvd3MpPC9wZGY6UHJvZHVjZXI+CiAgICAgICAgIDx4bXA6Q3JlYXRlRGF0ZT4yMDA2LTAzLTA2VDE1OjA2OjMzLTA1OjAwPC94bXA6Q3JlYXRlRGF0ZT4KICAgICAgICAgPHhtcDpDcmVhdG9yVG9vbD5BZG9iZVBTNS5kbGwgVmVyc2lvbiA1LjIuMjwveG1wOkNyZWF0b3JUb29sPgogICAgICAgICA8eG1wOk1vZGlmeURhdGU+MjAxNi0wNy0xNVQxMDoxMjoyMSswODowMDwveG1wOk1vZGlmeURhdGU+CiAgICAgICAgIDx4bXA6TWV0YWRhdGFEYXRlPjIwMTYtMDctMTVUMTA6MTI6MjErMDg6MDA8L3htcDpNZXRhZGF0YURhdGU+CiAgICAgICAgIDx4bXBNTTpEb2N1bWVudElEPnV1aWQ6ZmYzZGNmZDEtMjNmYS00NzZmLTgzOWEtM2U1Y2FlMmRhMmViPC94bXBNTTpEb2N1bWVudElEPgogICAgICAgICA8eG1wTU06SW5zdGFuY2VJRD51dWlkOjM1OTM1MGIzLWFmNDAtNGQ4YS05ZDZjLTAzMTg2YjRmZmIzNjwveG1wTU06SW5zdGFuY2VJRD4KICAgICAgICAgPGRjOmZvcm1hdD5hcHBsaWNhdGlvbi9wZGY8L2RjOmZvcm1hdD4KICAgICAgICAgPGRjOnRpdGxlPgogICAgICAgICAgICA8cmRmOkFsdD4KICAgICAgICAgICAgICAgPHJkZjpsaSB4bWw6bGFuZz0ieC1kZWZhdWx0Ij5CbGFuayBQREYgRG9jdW1lbnQ8L3JkZjpsaT4KICAgICAgICAgICAgPC9yZGY6QWx0PgogICAgICAgICA8L2RjOnRpdGxlPgogICAgICAgICA8ZGM6Y3JlYXRvcj4KICAgICAgICAgICAgPHJkZjpTZXE+CiAgICAgICAgICAgICAgIDxyZGY6bGk+RGVwYXJ0bWVudCBvZiBKdXN0aWNlIChFeGVjdXRpdmUgT2ZmaWNlIG9mIEltbWlncmF0aW9uIFJldmlldyk8L3JkZjpsaT4KICAgICAgICAgICAgPC9yZGY6U2VxPgogICAgICAgICA8L2RjOmNyZWF0b3I+CiAgICAgIDwvcmRmOkRlc2NyaXB0aW9uPgogICA8L3JkZjpSREY+CjwveDp4bXBtZXRhPgogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgCjw/eHBhY2tldCBlbmQ9InciPz4NCmVuZHN0cmVhbQ1lbmRvYmoNMTEgMCBvYmoNPDwvTWV0YWRhdGEgMiAwIFIvUGFnZUxhYmVscyA2IDAgUi9QYWdlcyA4IDAgUi9UeXBlL0NhdGFsb2c+Pg1lbmRvYmoNMjMgMCBvYmoNPDwvRmlsdGVyL0ZsYXRlRGVjb2RlL0xlbmd0aCAxMD4+c3RyZWFtDQpIiQIIMAAAAAABDQplbmRzdHJlYW0NZW5kb2JqDTI4IDAgb2JqDTw8L0RlY29kZVBhcm1zPDwvQ29sdW1ucyA0L1ByZWRpY3RvciAxMj4+L0ZpbHRlci9GbGF0ZURlY29kZS9JRFs8REI3Nzc1Q0NFMjI3RjZCMzBDNDQwREY0MjIxREMzOTA+PEJGQ0NDRjNGNTdGNjEzNEFCRDNDMDRBOUU0Q0ExMDZFPl0vSW5mbyA5IDAgUi9MZW5ndGggODAvUm9vdCAxMSAwIFIvU2l6ZSAyOS9UeXBlL1hSZWYvV1sxIDIgMV0+PnN0cmVhbQ0KaN5iYgACJjDByGzIwPT/73koF0wwMUiBWYxA4v9/EMHA9I/hBVCxoDOQeH8DxH2KrIMIglFwIpD1vh5IMJqBxPpArHYgwd/KABBgAP8bEC0NCmVuZHN0cmVhbQ1lbmRvYmoNc3RhcnR4cmVmDQo0NTc2DQolJUVPRg0K";
                        //return Ok(response);


                       response.Message = "Success";
                    }
                }

                catch (Exception ex)
                {
                    throw ex;
                }
                return Ok(response);
            }
        }


        public static string TidyTrim(object obj)
        {
            return (obj ?? string.Empty).ToString().Trim();
        }

        [HttpPost, ActionName("GetEmployeeBasicDetails")] //Preclerance details
        public IHttpActionResult GetEmployeeBasicDetails(HttpRequestMessage requestMessage, [FromBody]GetPayroll req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var r = requestMessage.Headers.GetValues("UserName").First();
                var Result = db.Database.SqlQuery<EmployeeBasicDetailsResp>("USP_Get_Emp_BasicDetails @UserID,@TokenNumber",
                  new SqlParameter("UserID", ((object)r) ?? string.Empty),
                  new SqlParameter("TokenNumber", ((object)req.EmpCode) ?? DBNull.Value)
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


    }
}
