using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
using static ESOP.Helper.Alerts;

namespace ESOP.Controllers
{
   [BasicAuthantication]
   [BasicAction]
    [AllRolesAuthorization(new int[] { 3 })]
    public class TestAuthController : ApiController
    {

        esopdbEntities db = new esopdbEntities();
        string DISlipUploads = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("DISlipUploads");

        [HttpPost, ActionName("AlertTest")]
        public IHttpActionResult AlertTest()
        {

            //UATSMS();
            //try
            //{
            //    AlertResponse ar = new AlertResponse();
            //    AlertGrantAllotment aga = new AlertGrantAllotment();
            //    aga.SchemeCode = "asnbckjascb";
            //    aga.TokenNumber = "Emp_001";
            //    aga.Options = 678;
            //    ar = SendAlertGrantAllotment(aga, "GrantAllot");


            //    return Ok(ar);


            //    //return Ok(Data);//.AddHeader("AccessToken", Token);

            //}
            //catch (Exception ex)
            //{
            //    return InternalServerError(ex);
            //}
            return Ok();
        }

        [HttpPost, ActionName("GetDepositoryNameList")]
        public IHttpActionResult GetDepositoryNameList()
        {
            try
            {
                var Data = from DPMaster1 in db.DPMasters
                           join DepositoryMasters1 in db.DepositoryMasters on DPMaster1.DepositoryName equals DepositoryMasters1.ID

                           select new
                           {
                               DPMaster1.ID,
                               DPMaster1.DepositoryID,
                               DPMaster1.DPName,
                               DepositoryMasters1.AccountTypeValue,
                               DepositoryMastersID = DepositoryMasters1.ID,
                           };


                return Ok(Data);//.AddHeader("AccessToken", Token);

            }
            catch (Exception ex)
            {
                return InternalServerError();
            }

        }

        [HttpPost, ActionName("GetAnnextureListView")]
        public IHttpActionResult GetAnnextureListView(AnnextureListDIslip req)
        {
            var ListResponse = new ListResponse();
            try
            {
                var Data = db.Database.SqlQuery<AnnextureListView>("Usp_getAnnextureListView @CreatedDiSlip",
                    new SqlParameter("CreatedDiSlip", req.CreatedDiSlip)).ToList();

                if (Data != null && Data.Count > 0)
                {

                    if (req.SearchValue != null && req.SearchValue != "")
                    {
                        Data = Data.Where(r => r.AnnexureCode.Contains(req.SearchValue)).ToList();
                    }
                    if (req.From != null && req.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture))
                    {
                        Data = Data.Where(r => r.CreatedDate >= req.From).ToList();
                    }
                    if (req.To != null && req.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture))
                    {
                        Data = Data.Where(r => r.CreatedDate <= req.To).ToList();
                    }

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = Data,
                        Message = "Success"
                    };
                    return Ok(ListResponse);
                }
                else

                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Success"
                    };
                    return Ok(ListResponse);


                }

            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        [HttpPost, ActionName("GenerateAnnexure")]
        public IHttpActionResult GenerateAnnexure(GenerateAnnextureReq req)
        {
            //ExerciseDetailsType objExerciseDetailsType = new ExerciseDetailsType();
            List<string> lstType = new List<string>();
            string response = string.Empty;
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    var result_type = db.Database.SqlQuery<ExerciseDetailsType>("sp_getExerciseDetailsType").ToList();

                    if (result_type != null && result_type.Count > 0)
                    {
                        foreach (var i in result_type)
                        {
                            string number = string.Empty;
                            string Type = string.Empty;
                            string Timestamp = string.Empty;
                            Timestamp = DateTime.Now.ToString("yyyyMMddHHmmssf");


                            number = i.Type + '_' + Timestamp;
                            Type = i.Type;

                            AnnexureMaster AM = (new AnnexureMaster
                            {
                                AnnexureCode = number,
                                Type = Type,
                                IsActive = true,
                                CreatedBy = req.TokenNo,
                                CreatedOn = DateTime.Now
                            });
                            db.AnnexureMasters.Add(AM);
                            db.SaveChanges();
                            int _id = AM.Id;

                            //  var result = db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexure @id,@Type").ToList();
                            db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexure @id,@Type,@CreatedBy",
                                 new SqlParameter("id", _id),
                               new SqlParameter("Type", Type),
                               new SqlParameter("@CreatedBy", req.TokenNo)
                                ).ToList();

                            // lstType.Add(number);
                        }
                        ListResponse = new ListResponse()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "Success"
                        };
                        return Ok(ListResponse);
                    }
                    else
                    {
                        ListResponse = new ListResponse()
                        {
                            ID = 0,
                            ResponseData = null,
                            Message = "Failed"
                        };
                        return Ok(ListResponse);
                    }

                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }

        }


        [HttpPost, ActionName("GetAnnextureDetailedView")]
        public IHttpActionResult GetAnnextureDetailedView(AnnextureDetailedViewReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    var result = db.Database.SqlQuery<AnnextureDetailedViewResp>("Usp_getAnnextureDetailedView @AnnexureId",
                     new SqlParameter("AnnexureId", req.AnnexureId)).ToList();

                    if (result != null && result.Count > 0)
                    {
                        ListResponse = new ListResponse()
                        {
                            ID = 1,
                            ResponseData = result,
                            Message = "Success"

                        };
                        return Ok(ListResponse);
                    }
                    else
                    {
                        ListResponse = new ListResponse()
                        {
                            ID = 0,
                            ResponseData = null,
                            Message = "Success"
                        };
                        return Ok(ListResponse);
                    }

                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }

        }


        [ActionName("AddDISlip")]
        [HttpPost]
        public IHttpActionResult AddDISlip([FromBody]DISlipReq reqjson)
        {
            var ListResponse = new ListResponse();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    //DISlipReq reqjson = JsonConvert.DeserializeObject<DISlipReq>(HttpContext.Current.Request.Params["reqjson"]);
                    /* if (HttpContext.Current.Request.Files.Count > 0)
                     {
                         string parentDirectory = ConfigurationManager.AppSettings["DISlip"];
                         if (!Directory.Exists(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory)))
                         {
                             Directory.CreateDirectory(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory));
                         }
                         foreach (string key in HttpContext.Current.Request.Files)
                         {
                             HttpPostedFile f = HttpContext.Current.Request.Files[key];
                             string FileName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                             var FileExtension = Path.GetExtension(f.FileName).Substring(1);
                             var Fname = FileName + "." + FileExtension;
                             f.SaveAs(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory + "/") + Fname);
                             reqjson.DISlipFormURL = ConfigurationManager.AppSettings["DISlip"] + "/" + parentDirectory + "/" + Fname;
                         }
                     }*/

                    Random strRandomNo = new Random();
                    string strrno = strRandomNo.Next(100000, 999999).ToString();

                    DIslip d = (new DIslip
                    {
                        //AccountNo = reqjson.AccountNo,
                        DISlipDate = reqjson.DISlipDate,
                        DISlipFormURL = reqjson.DISlipFormURL,
                        DPMasterID = reqjson.DPMasterID,
                        DepositoryId = reqjson.DepositoryMasterID,
                        AnnexureId = reqjson.AnnexureID,
                        CounterDPId = reqjson.CounterDPID,
                        CounterClientId = reqjson.CounterClientID,
                        SerialNo = reqjson.SerialNo,
                        CreatedDate = DateTime.Now,
                        Status = "Submitted",
                        AllocationDate = reqjson.AllocationDate,
                        //ExecutionDate = reqjson.ExecutionDate,
                        //ExerciseID = reqjson.ExerciseID,
                        //FirstHolder = reqjson.FirstHolder,
                        //MarketTradeCMName = reqjson.MarketTradeCMName,
                        //MarketTradeINCMBPId = reqjson.MarketTradeINCMBPId,
                        //MarketTradeMarketType = reqjson.MarketTradeMarketType,
                        //MarketTradeSettlementNo = reqjson.MarketTradeSettlementNo,
                        //OffMarketTradeClientId = reqjson.OffMarketTradeClientId,
                        //OffMarketTradeConsideration = reqjson.OffMarketTradeConsideration,
                        //OffMarketTradeDPName = reqjson.OffMarketTradeDPName,
                        //OffMarketTradeINDPId = reqjson.OffMarketTradeINDPId,
                        //OffMarketTradeReason = reqjson.OffMarketTradeReason,
                        //SecondHolder = reqjson.SecondHolder,
                        //TFIdNo = reqjson.TFIdNo,
                        //ThirdHolder = reqjson.ThirdHolder,
                        //TotalISINs = reqjson.TotalISINs,
                        IsActive = true,
                        DISlip_RequestNo = strrno

                    });
                    db.DIslips.Add(d);
                    db.SaveChanges();
                    int id = d.Id;
                    foreach (ISINData isind in reqjson.ISINs)
                    {
                        ISIN i = (new ISIN
                        {
                            ISIN1 = isind.ISIN,
                            SecurityName = isind.SecurityName,
                            Quantity = isind.Quantity,
                            QuantityInWords = isind.QuantityInWords,
                            IsActive = true
                        });
                        db.ISINs.Add(i);
                        db.SaveChanges();
                        int _id = i.Id;
                        DISlipISINMapping map = (new DISlipISINMapping
                        {
                            ISINId = _id,
                            DISlipId = id,
                            IsActive = true
                        });
                        db.DISlipISINMappings.Add(map);
                        db.SaveChanges();
                    }


                    db.Database.SqlQuery<AddDISlip_statusUpdation>("Usp_Update_ExerciseStatus @AnnexureID",
                           new SqlParameter("AnnexureID", reqjson.AnnexureID)
                            ).ToList();

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = null,
                        Message = "Record saved successfully"
                    };
                    return Ok(ListResponse);
                }
                catch (Exception ex)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Some error occurred while processign the request" + " " + ex.Message
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }

            }

        }



        [ActionName("UploadDISlip")]
        [HttpPost]
        public IHttpActionResult UploadDISlip([FromBody]DISlipUpload reqUp)
        {
            var ListResponse = new ListResponse();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    string file = DISlipUploads + reqUp.UploadFile;
                    if (File.Exists(file))
                    {
                        System.IO.Directory.Move(file, DISlipUploads + reqUp.UploadFile);
                    }
                    var di = db.DIslips.Where(e => e.Id == reqUp.DISlipID).SingleOrDefault();
                    if (di != null)
                    {
                        di.Status = "Close"; // Status value on DIslip insertion : "Submitted" and when document uploaded it with be "Close"  
                        di.UploadFile = reqUp.UploadFile;
                        //DIslip d = (new DIslip
                        //{
                        //   Status = "Close", // Status value on DIslip insertion : "Submitted" and when document uploaded it with be "Close"                 
                        //    UploadFile = file

                        //});



                    }
                    db.SaveChanges();
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = null,
                        Message = "Record saved successfully"
                    };
                    return Ok(ListResponse);
                }
                catch (Exception ex)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Some error occurred while processign the request" + " " + ex.Message
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }

            }

        }
        [HttpPost, ActionName("GetDISlipList")]
        public IHttpActionResult GetDISlipList(GetDISlip pg)
        {
            var ListResponse = new ListResponse();
            try
            {
                var Data = db.Database.SqlQuery<DISlipList>("USP_getDISlipList @search",
                    new SqlParameter("search", pg.Search)).ToList();

                if (Data != null && Data.Count > 0)
                {
                    int iPageSize = 10;
                    var paged = Data.OrderByDescending(x => x.CreatedDate).Skip((int.Parse(pg.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    ListResponse.ID = 1;
                    ListResponse.ResponseData = paged;
                    ListResponse.Message = "Success";
                    ListResponse.Count = Data.Count();
                    return Ok(ListResponse);
                }

                else
                {
                    ListResponse.ID = 0;
                    ListResponse.ResponseData = null;
                    ListResponse.Message = "Failed";
                    ListResponse.Count = 0;
                    return Ok(ListResponse);

                }

            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }


        [HttpPost, ActionName("Get_PendingAnnextureList")]
        public IHttpActionResult Get_PendingAnnextureList([FromBody]AnnexurePendingReq request)
        {

            AnnextureList objAnnextureList = new AnnextureList();
            try
            {
                objAnnextureList.PendingAnnextureList = new List<PendingAnnextureList>();
                objAnnextureList.PendingAnnextureList = db.Database.SqlQuery<PendingAnnextureList>("USP_AnnexurePending @SearchValue",
                    new SqlParameter("SearchValue", request.SearchValue)
                    ).ToList();

                if (objAnnextureList.PendingAnnextureList.Count > 0)
                {
                    int iPageSize = 100;
                    var paged = objAnnextureList.PendingAnnextureList.OrderByDescending(x => x.AnnexureDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    objAnnextureList.PendingAnnextureList = paged.AsEnumerable().ToList();
                    objAnnextureList.Message = "Success";
                    objAnnextureList.Count = objAnnextureList.PendingAnnextureList.Count();
                    return Ok(objAnnextureList);
                }
                else
                {
                    objAnnextureList.Count = 0;
                    objAnnextureList.Message = "No Record Found!!!";
                    return Ok(objAnnextureList);
                }
            }
            catch (Exception ex)
            {
                objAnnextureList.Message = "Error occurred.";
                return Content(HttpStatusCode.InternalServerError, objAnnextureList);
            }
        }

        [HttpPost, ActionName("ExerciseStatusUpdation")]
        public IHttpActionResult ExerciseStatusUpdation([FromBody]ExerciseApprovRejectList_req request)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    if (request.ExerciseApprovRejectListData.Count > 0 && request.ExerciseApprovRejectListData != null)
                    {
                        string _remarks = string.Empty;
                        _remarks = request.Remarks;
                        foreach (ExerciseApprovRejectListData AppRejList in request.ExerciseApprovRejectListData)
                        {

                            db.Database.SqlQuery<ExerciseApprovRejectListData>("sp_Update_ExerciseApproveRejectStatus @ExerciseId,@Status,@Remarks",
                                new SqlParameter("ExerciseId", AppRejList.ExerciseId),
                              new SqlParameter("Status", AppRejList.Status),
                              new SqlParameter("Remarks", _remarks ?? SqlString.Null)
                               ).ToList();


                        }
                        return Ok("Success");
                    }
                    else
                    {
                        return Ok("No Record Found!!!");
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
    }
}
