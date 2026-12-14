/*
================================================================================
  DI SLIP FUNCTIONALITY — COMPLETE MIGRATION REFERENCE
  Extracted from: mesopWebAPI-CAMSPayVAPT_UAT_PROD_3rdMarch2025 (Old Project)
  Database: esopdb-uat01 (.\SQLEXPRESS)
================================================================================

TABLE OF CONTENTS
-----------------
  SECTION 1  : API Controller         — DISlipController
  SECTION 2  : Models / DTOs          — Models\DISlip.cs + supporting classes
  SECTION 3  : Entity Classes         — EF auto-generated entities
  SECTION 4  : Helper Classes         — Authorization, Alerts, Action filters
  SECTION 5  : Configuration          — Web.config AppSettings keys
  SECTION 6  : Stored Procedures      — All 21 SPs referenced by the APIs
================================================================================
*/

// ============================================================================
// SECTION 1 : API CONTROLLER
// File: ESOP\Controllers\DISlipController.cs
// ============================================================================

using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static ESOP.Helper.Alerts;
using System.Net.Mail;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 3, 4, 5, 6, 7 })]
    public class DISlipController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        string DISlipUploads = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("DISlipUploads");

        // ------------------------------------------------------------------
        // API: DISlip/GetDepositoryNameList
        // ------------------------------------------------------------------
        [HttpPost, ActionName("GetDepositoryNameList")]
        public IHttpActionResult GetDepositoryNameList(HttpRequestMessage requestMessage)
        {
            try
            {
                List<GetDemat> getDematResponseP = new List<GetDemat>();
                List<Client> cl = new List<Client>();
                var Data1 = db.Database.SqlQuery<GetDemat>("Usp_GetDepositoryNameList").ToList();

                foreach (var e in Data1)
                {
                    var Data = db.Database.SqlQuery<Client>("usp_GetClientByDepositoryID @DepositoryID",
                       new SqlParameter("@DepositoryID", e.ID)).ToList();
                    if (Data != null)
                    {
                        if (Data.Count > 0)
                        {
                            e.Client = new List<Client>();
                            e.Client = Data;
                        }
                    }
                }

                return Ok(Data1);
            }
            catch (Exception ex)
            {
                return InternalServerError();
            }
        }

        // ------------------------------------------------------------------
        // API: DISlip/GetAnnextureListView
        // ------------------------------------------------------------------
        [HttpPost, ActionName("GetAnnextureListView")]
        public IHttpActionResult GetAnnextureListView(HttpRequestMessage requestMessage, [FromBody] AnnextureListDIslip req)
        {
            var ListResponse = new ListResponse();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {
                    var r_ = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r_.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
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
                }
                else
                {
                    return BadRequest();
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

        // ------------------------------------------------------------------
        // API: DISlip/GetAnnextureDetailedView
        // ------------------------------------------------------------------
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
                        List<long> optionsCount;
                        foreach (AnnextureDetailedViewResp advr in result)
                        {
                            advr.SchemeName = db.Database.SqlQuery<string>("usp_getExercisedSchemes @ExerciseId",
                                 new SqlParameter("ExerciseId", advr.ExerciseID)).ToList();
                            optionsCount = null;
                            optionsCount = db.Database.SqlQuery<long>("usp_getExercisedOptions @ExerciseId",
                                 new SqlParameter("ExerciseId", advr.ExerciseID)).ToList();
                            if (optionsCount != null)
                            {
                                if (optionsCount.Count > 0)
                                {
                                    advr.OptionsOpted = optionsCount[0];
                                }
                            }
                        }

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

        // ------------------------------------------------------------------
        // API: DISlip/GetDISlipList
        // ------------------------------------------------------------------
        [HttpPost, ActionName("GetDISlipList")]
        public IHttpActionResult GetDISlipList(HttpRequestMessage requestMessage, [FromBody] GetDISlip pg)
        {
            var ListResponse = new ListResponse();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {
                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
                    {
                        var Data = db.Database.SqlQuery<DISlipList>("USP_getDISlipList @search, @FromDate, @ToDate, @Status",
                            new SqlParameter("search", pg.Search),
                            new SqlParameter("FromDate", ((object)pg.FromDate) ?? DBNull.Value),
                            new SqlParameter("ToDate", ((object)pg.ToDate) ?? DBNull.Value),
                            new SqlParameter("Status", ((object)pg.Distatus) ?? DBNull.Value)
                        ).ToList();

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
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        // ------------------------------------------------------------------
        // API: DISlip/AddDISlip
        // ------------------------------------------------------------------
        [ActionName("AddDISlip")]
        [HttpPost]
        public IHttpActionResult AddDISlip(HttpRequestMessage requestMessage, [FromBody] DISlipReq reqjson)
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
                    IEnumerable<string> test;
                    if (requestMessage.Headers.TryGetValues("UserName", out test))
                    {
                        var r = requestMessage.Headers.GetValues("UserName");
                        if (!db.Database.SqlQuery<bool>(
                                     "usp_checkUserTrust @Username",
                                     new SqlParameter("@Username", r.ElementAt(0))
                                     ).FirstOrDefault())
                        {
                            return BadRequest();
                        }
                        else
                        {
                            // Check for duplicate serial number
                            var disc = (from dis in db.DIslips
                                        where (dis.SerialNo == reqjson.SerialNo)
                                        select new { dis.Id }).ToList();
                            if (disc.Count > 0)
                            {
                                ListResponse = new ListResponse()
                                {
                                    ID = 0,
                                    ResponseData = null,
                                    Message = "DI Slip Serial No. already exists."
                                };
                                return Ok(ListResponse);
                            }

                            // Generate random request number
                            Random strRandomNo = new Random();
                            string strrno = strRandomNo.Next(100000, 999999).ToString();

                            // Insert DISlip record
                            DIslip d = (new DIslip
                            {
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
                                Instruction = reqjson.Instruction,
                                IsActive = true,
                                DISlip_RequestNo = strrno
                            });
                            db.DIslips.Add(d);
                            db.SaveChanges();
                            int id = d.Id;

                            // Send notifications to employees
                            int AnnId = Convert.ToInt32(d.AnnexureId);
                            var empN = (from aem in db.AnnexureExerciseMappings
                                        join eef in db.EmployeeExerciseForms on aem.ExerciseId equals eef.ID
                                        join em in db.EmployeeMasters on eef.TokenNumber equals em.EmpID
                                        where (aem.AnnexureId == AnnId)
                                        select new { em.Id, eef.ExerciseNumber }).ToList();

                            foreach (var item in empN)
                            {
                                var message = "Trust has been created DI Slip  for request number " + item.ExerciseNumber + " !!";
                                notify(message, "L", DateTime.Now, item.Id, 0, false, false);
                            }

                            // Insert ISIN records and mappings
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

                            // Update exercise status for the annexure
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
                    }
                    else
                    {
                        return BadRequest();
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
        }

        // ------------------------------------------------------------------
        // API: DISlip/UploadDISlip
        // ------------------------------------------------------------------
        [ActionName("UploadDISlip")]
        [HttpPost]
        public IHttpActionResult UploadDISlip([FromBody] DISlipUpload reqUp)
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
                    bool filevalidity = true;

                    if (reqUp.UploadFile != null)
                    {
                        if (reqUp.UploadFile != "")
                        {
                            byte[] bytes = Convert.FromBase64String(reqUp.UploadFile);
                            string hex = BitConverter.ToString(bytes);
                            string magicCheck = hex.Substring(0, 35);

                            // Magic byte validation for allowed file types:
                            // JPEG, PDF, PNG, DOC/XLS (OLE2), DOCX/XLSX (ZIP-based)
                            if (magicCheck == "FF-D8-FF-E0-00-10-4A-46-49-46-00-01" ||
                                magicCheck.Substring(0, 14) == "25-50-44-46-2D" ||
                                magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" ||
                                magicCheck.Substring(0, 14) == "25-50-44-46-2d" ||
                                magicCheck.Substring(0, 11) == "FF-D8-FF-DB" ||
                                magicCheck.Substring(0, 11) == "FF-D8-FF-EE" ||
                                magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" ||
                                magicCheck.Substring(0, 11) == "50-4B-03-04")
                            {
                                filevalidity = true;
                            }
                            else
                            {
                                filevalidity = false;
                            }
                        }
                    }

                    if (!filevalidity)
                    {
                        return BadRequest("Invalid File Type");
                    }
                    else
                    {
                        string file = DISlipUploads + reqUp.UploadFile;
                        if (File.Exists(file))
                        {
                            System.IO.Directory.Move(file, DISlipUploads + reqUp.UploadFile);
                        }

                        // Update DISlip status to "Close" and set uploaded file
                        var di = db.DIslips.Where(e => e.Id == reqUp.DISlipID).SingleOrDefault();
                        if (di != null)
                        {
                            di.Status = "Close"; // "Submitted" on insertion → "Close" when document uploaded
                            di.UploadFile = reqUp.UploadFile;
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

        // ------------------------------------------------------------------
        // API: DISlip/ExerciseStatusUpdation
        // ------------------------------------------------------------------
        [HttpPost, ActionName("ExerciseStatusUpdation")]
        public IHttpActionResult ExerciseStatusUpdation([FromBody] ExerciseApprovRejectList_req request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    AlertResponse ar = new AlertResponse();
                    MRiseDetResponse mRiseDetResponse = new MRiseDetResponse();
                    if (request.ExerciseApprovRejectListData.Count > 0 && request.ExerciseApprovRejectListData != null)
                    {
                        string _remarks = string.Empty;
                        _remarks = request.Remarks;
                        bool minusCount = false;
                        bool JExists = false;
                        if (request.ExerciseApprovRejectListData[0].Status.Trim() == "J")
                        {
                            JExists = true;
                        }
                        foreach (ExerciseApprovRejectListData AppRejList in request.ExerciseApprovRejectListData)
                        {
                            if (AppRejList.Status.Trim() == "J")
                            {
                                minusCount = true;
                                ar = SendAlert(AppRejList.ExerciseId ?? 0, "ShareTransferJ");
                            }

                            // Update exercise approval/rejection status
                            db.Database.SqlQuery<ExerciseApprovRejectListData>("sp_Update_ExerciseApproveRejectStatus @ExerciseId,@Status,@Remarks",
                                new SqlParameter("ExerciseId", AppRejList.ExerciseId),
                                new SqlParameter("Status", AppRejList.Status),
                                new SqlParameter("Remarks", _remarks ?? SqlString.Null)
                            ).ToList();

                            if (AppRejList.Status.Trim() == "K")
                            {
                                // Reverse options on rejection (K)
                                db.Database.ExecuteSqlCommand(
                                    "usp_reverseOptionsK @ExerciseId",
                                    new SqlParameter("ExerciseId", AppRejList.ExerciseId));
                                ar = SendAlert(AppRejList.ExerciseId ?? 0, "ShareTransferK");
                            }

                            if (JExists)
                            {
                                // Update demat account shares count from annexure (J = Transfer Approved)
                                db.Database.ExecuteSqlCommand(
                                    "usp_GetOptionsCountFromAnnexureNew @ExId",
                                    new SqlParameter("ExId", AppRejList.ExerciseId));
                            }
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

        // ------------------------------------------------------------------
        // Supporting APIs (referenced in controller but not in primary list)
        // ------------------------------------------------------------------

        // API: DISlip/GenerateAnnexure
        [HttpPost, ActionName("GenerateAnnexure")]
        public IHttpActionResult GenerateAnnexure(HttpRequestMessage requestMessage, [FromBody] GenerateAnnextureReq req)
        {
            List<string> lstType = new List<string>();
            string response = string.Empty;
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {
                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
                    {
                        var result_type = db.Database.SqlQuery<ExerciseDetailsType>("sp_getExerciseDetailsType").ToList();
                        if (result_type != null && result_type.Count > 0)
                        {
                            foreach (var i in result_type)
                            {
                                string Timestamp = DateTime.Now.ToString("yyyyMMddHHmmssf");
                                string number = i.Type + '_' + Timestamp;
                                string Type = i.Type;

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

                                db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexure @id,@Type,@CreatedBy",
                                     new SqlParameter("id", _id),
                                     new SqlParameter("Type", Type),
                                     new SqlParameter("@CreatedBy", req.TokenNo)
                                    ).ToList();

                                var empN = (from aem in db.AnnexureExerciseMappings
                                            join eef in db.EmployeeExerciseForms on aem.ExerciseId equals eef.ID
                                            join em in db.EmployeeMasters on eef.TokenNumber equals em.EmpID
                                            where (aem.AnnexureId == _id)
                                            select new { em.Id, eef.ExerciseNumber }).ToList();

                                foreach (var item in empN)
                                {
                                    var message = "Trust has been created annexure for request number " + item.ExerciseNumber + " !!";
                                    notify(message, "U", DateTime.Now, item.Id, 0, false, false);
                                }
                            }
                            ListResponse = new ListResponse() { ID = 1, ResponseData = null, Message = "Success" };
                            return Ok(ListResponse);
                        }
                        else
                        {
                            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Failed" };
                            return Ok(ListResponse);
                        }
                    }
                }
                else return BadRequest();
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Some error occurred while processign the request" + " " + ex.Message };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        // API: DISlip/GenerateAnnexureForSelectedTokenNos
        [HttpPost, ActionName("GenerateAnnexureForSelectedTokenNos")]
        public IHttpActionResult GenerateAnnexureForSelectedTokenNos(GenerateAnnextureReqList req)
        {
            List<string> lstType = new List<string>();
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                req.ExerciseList = new List<GenerateAnnextureExer>();
                var result_type = db.Database.SqlQuery<ExerciseDetailsType>("sp_getExerciseDetailsType").ToList();
                if (result_type != null && result_type.Count > 0)
                {
                    foreach (var i in result_type)
                    {
                        string Timestamp = DateTime.Now.ToString("yyyyMMddHHmmssf");
                        string number = i.Type + '_' + Timestamp;
                        string Type = i.Type;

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

                        foreach (var l in req.ExerciseList)
                        {
                            db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexureList @id,@Type,@CreatedBy,@ExerciseID",
                                 new SqlParameter("id", _id),
                                 new SqlParameter("Type", Type),
                                 new SqlParameter("@CreatedBy", req.TokenNo),
                                 new SqlParameter("@ExerciseId", l.ExerciseID)
                                ).ToList();

                            var empN = (from aem in db.AnnexureExerciseMappings
                                        join eef in db.EmployeeExerciseForms on aem.ExerciseId equals eef.ID
                                        join em in db.EmployeeMasters on eef.TokenNumber equals em.EmpID
                                        where (aem.AnnexureId == _id)
                                        select new { em.Id, eef.ExerciseNumber }).ToList();

                            foreach (var item in empN)
                            {
                                var message = "Trust has been created annexure for request number " + item.ExerciseNumber + " !!";
                                notify(message, "U", DateTime.Now, item.Id, 0, false, false);
                            }
                        }
                    }
                    ListResponse = new ListResponse() { ID = 1, ResponseData = null, Message = "Success" };
                    return Ok(ListResponse);
                }
                else
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Failed" };
                    return Ok(ListResponse);
                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Some error occurred while processign the request" + " " + ex.Message };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        // API: DISlip/Get_PendingAnnextureList
        [HttpPost, ActionName("Get_PendingAnnextureList")]
        public IHttpActionResult Get_PendingAnnextureList(HttpRequestMessage requestMessage, [FromBody] AnnexurePendingReq request)
        {
            AnnextureList objAnnextureList = new AnnextureList();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {
                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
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
                }
                else return BadRequest();
            }
            catch (Exception ex)
            {
                objAnnextureList.Message = "Error occurred.";
                return Content(HttpStatusCode.InternalServerError, objAnnextureList);
            }
        }

        // API: DISlip/Get_InstructionSlipAnnexureList
        [HttpPost, ActionName("Get_InstructionSlipAnnexureList")]
        public IHttpActionResult Get_InstructionSlipAnnexureList(HttpRequestMessage requestMessage, [FromBody] Get_InstructionSlipAnnexureList_req req)
        {
            var ListResponse = new ListResponse();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {
                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
                    {
                        var Data = db.Database.SqlQuery<Get_InstructionSlipAnnexureList_resp>("Usp_Get_InstructionSlipAnnexureList @AnnexureId",
                            new SqlParameter("AnnexureId", req.AnnexureID)).ToList();

                        if (Data != null && Data.Count > 0)
                        {
                            ListResponse = new ListResponse() { ID = 1, ResponseData = Data, Message = "Success" };
                            return Ok(ListResponse);
                        }
                        else
                        {
                            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Success" };
                            return Ok(ListResponse);
                        }
                    }
                }
                else return BadRequest();
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Some error occurred while processign the request" + " " + ex.Message };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        // API: DISlip/Add_InstructionSlipAnnexureList
        [HttpPost, ActionName("Add_InstructionSlipAnnexureList")]
        public IHttpActionResult Add_InstructionSlipAnnexureList(HttpRequestMessage requestMessage, [FromBody] Add_InstructionSlipAnnexureList_req req)
        {
            var ListResponse = new ListResponse();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {
                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
                    {
                        db.Database.SqlQuery<Add_InstructionSlipAnnexureList_req>("Usp_Insert_InstructionSlipAnnexureList @AnnexureID,@SlipSrNo,@SourceDPID,@SourceClientID,@ExecutionDate,@CreatedBy",
                                 new SqlParameter("AnnexureID", req.AnnexureID),
                                 new SqlParameter("SlipSrNo", DBNull.Value),
                                 new SqlParameter("SourceDPID", req.SourceDPID),
                                 new SqlParameter("SourceClientID", req.SourceClientID),
                                 new SqlParameter("ExecutionDate", req.ExecutionDate),
                                 new SqlParameter("CreatedBy", req.CreatedBy)).ToList();

                        ListResponse = new ListResponse() { ID = 1, ResponseData = null, Message = "Success" };
                        return Ok(ListResponse);
                    }
                }
                else return BadRequest();
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Failed" };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        // ------------------------------------------------------------------
        // Private Helper: notify — wraps sp_Notification stored procedure
        // ------------------------------------------------------------------
        private void notify(string notifi, string type, DateTime specficDate, int forUser, int forRole, bool forAll, bool IsViewed)
        {
            var notif = db.Database.ExecuteSqlCommand(
                "sp_Notification @Notification,@Type,@ForSpecficDate,@ForUser,@ForRole,@ForAll,@IsViewed",
                new SqlParameter("Notification", notifi),
                new SqlParameter("Type", type),
                new SqlParameter("ForSpecficDate", specficDate),
                new SqlParameter("ForUser", forUser),
                new SqlParameter("ForRole", forRole),
                new SqlParameter("ForAll", forAll),
                new SqlParameter("IsViewed", IsViewed)
            );
        }

        // ------------------------------------------------------------------
        // Private Helper: IsEmailValid
        // ------------------------------------------------------------------
        static bool IsEmailValid(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}


// ============================================================================
// SECTION 2 : MODELS / DTOs
// File: ESOP\Models\DISlip.cs
// ============================================================================

/*
namespace ESOP.Models
{
    // Request model for AddDISlip API
    public class DISlipReq
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string DISlipFormURL { get; set; }
        public List<ISINData> ISINs { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string DPMasterID { get; set; }
        public int? DepositoryMasterID { get; set; }
        public DateTime? DISlipDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SerialNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string AnnexureID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string CounterDPID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string CounterClientID { get; set; }
        public DateTime? AllocationDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Instruction { get; set; }
    }

    // Request model for UploadDISlip API
    public class DISlipUpload : BaseClass
    {
        public int DISlipID { get; set; }
        public string UploadFile { get; set; }
    }

    // ISIN data nested inside DISlipReq
    public class ISINData
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string ISIN { get; set; }
        public string SecurityName { get; set; }
        public int? Quantity { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string QuantityInWords { get; set; }
    }

    // Result of sp_getExerciseDetailsforGenerateAnnexure
    public class ExerciseDetails
    {
        public int? ExerciseId { get; set; }
        public int? DepositoryID { get; set; }
        public string TokenNumber { get; set; }
        public string Type { get; set; }
    }

    // Result of sp_getExerciseDetailsType
    public class ExerciseDetailsType
    {
        public string Type { get; set; }
        public string AnnexureCode { get; set; }
    }

    // Response row for Usp_getAnnextureListView
    public class AnnextureListView
    {
        public int? AnnexureId { get; set; }
        public string AnnexureCode { get; set; }
        public string Type { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? TotalNoOfShares { get; set; }
        public int? TotalNoOfRequest { get; set; }
        public string SourceDPID { get; set; }
        public string SourceClientID { get; set; }
    }

    // Standard list response wrapper used across all DISlip APIs
    public class ListResponse
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
    }

    public class ListResponseNew
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
        public bool Status { get; set; }
    }

    // Response for Usp_GetDepositoryNameList (parent)
    public class GetDemat
    {
        public int ID { get; set; }
        public string DepositoryID { get; set; }
        public string DPName { get; set; }
        public int DepositoryMastersID { get; set; }
        public List<Client> Client { get; set; }
    }

    // Response for usp_GetClientByDepositoryID (child of GetDemat)
    public class Client
    {
        public string ClientID { get; set; }
        public long? NoOfShares { get; set; }
    }

    // Request for GenerateAnnexure
    public class GenerateAnnextureReq
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNo { get; set; }
    }

    // Request body for GetAnnextureListView
    public class AnnextureListDIslip
    {
        public int CreatedDiSlip { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SearchValue { get; set; }
    }

    // Request body for GetDISlipList
    public class GetDISlip
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Search { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Distatus { get; set; }
    }

    // Request for GetAnnextureDetailedView
    public class AnnextureDetailedViewReq
    {
        public int? AnnexureId { get; set; }
    }

    // Response row for Usp_getAnnextureDetailedView (extended with lazy-loaded fields)
    public class AnnextureDetailedViewResp
    {
        public DateTime? PaymentDate { get; set; }
        public int? AnnexureID { get; set; }
        public string AnnexureCategory { get; set; }
        public DateTime? AnnexureCreatedDate { get; set; }
        public int? ExerciseRequestID { get; set; }
        public string EmpID { get; set; }
        public string ModeofPayment { get; set; }
        public string AnnexureCode { get; set; }
        public int? ExerciseID { get; set; }
        public int? SchemeID { get; set; }
        public string TokenNumber { get; set; }
        public long? OptionsOpted { get; set; }       // populated from usp_getExercisedOptions
        public decimal? MarketPrice { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public bool? isPerquisiteTaxPaid { get; set; }
        public bool? isOfferedPricePaid { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal? ExerciseAmount { get; set; }
        public string EmpName { get; set; }
        public int? Entity { get; set; }
        public int? SBU { get; set; }
        public string DPIDNo { get; set; }
        public string ClientID { get; set; }
        public string AccountNo { get; set; }
        public string DPName { get; set; }
        public List<string> SchemeName { get; set; } // populated from usp_getExercisedSchemes
        public string SchemeCode { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsActive { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal? ExercisePrice { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public string Remarks { get; set; }
        public string GrantOptionId { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string AnnexureStatus { get; set; }
        public int? LotId { get; set; }
        public string LotName { get; set; }
    }

    // Response row for USP_getDISlipList
    public class DISlipList
    {
        public int? ID { get; set; }
        public string DPID { get; set; }
        public int? DepositoryMasterID { get; set; }
        public string ClientID { get; set; }
        public string AnnexureId { get; set; }
        public string SerialNo { get; set; }
        public DateTime? AllocationDate { get; set; }
        public DateTime? DISlipCreationDate { get; set; }
        public string DISlip_RequestNo { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string AnnexureCode { get; set; }
        public string AnnexureCategory { get; set; }
        public DateTime? AnnexureCreatedDate { get; set; }
        public DateTime? AnnexureApprovedDate { get; set; }
        public string AnnexureApprovedBy { get; set; }
        public string Instruction { get; set; }
        public string ISIN { get; set; }
        public string SecurityName { get; set; }
        public int? Quantity { get; set; }
        public string QuantityInWords { get; set; }
    }

    // Request for Get_PendingAnnextureList
    public class AnnexurePendingReq
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SearchValue { get; set; }
    }

    // Response wrapper for Get_PendingAnnextureList
    public class AnnextureList
    {
        public List<PendingAnnextureList> PendingAnnextureList { get; set; }
        public string Message { get; set; }
        public int? Count { get; set; }
    }

    // Response row for USP_AnnexurePending
    public class PendingAnnextureList
    {
        public string AnnexureCode { get; set; }
        public string Type { get; set; }
        public DateTime? AnnexureDate { get; set; }
        public string CreatedBy { get; set; }
        public int? Id { get; set; }
        public int? ExerciseId { get; set; }
        public int? AnnexureId { get; set; }
    }

    // Request for ExerciseStatusUpdation
    public class ExerciseApprovRejectList_req
    {
        public List<ExerciseApprovRejectListData> ExerciseApprovRejectListData { get; set; }
        public string Remarks { get; set; }
        public int AnnexureId { get; set; }
    }

    // Per-exercise entry in ExerciseStatusUpdation
    public class ExerciseApprovRejectListData
    {
        public int? ExerciseId { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Status { get; set; }
        // Status values:
        //   "J" = Transfer Approved  (triggers SendAlert ShareTransferJ + usp_GetOptionsCountFromAnnexureNew)
        //   "K" = Transfer Rejected  (triggers SendAlert ShareTransferK + usp_reverseOptionsK)
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Remarks { get; set; }
    }

    // Result placeholder for Usp_Update_ExerciseStatus
    public class AddDISlip_statusUpdation
    {
        public string AnnexureID { get; set; }
    }

    // Response for Usp_GetDepositoryNameList (legacy/detail view)
    public class DepositoryMasterResp
    {
        public int? DPMasterID { get; set; }
        public string DepositoryID { get; set; }
        public int? DepositoryName { get; set; }
        public string AccountTypeValue { get; set; }
        public string DPName { get; set; }
    }

    // Request for Get_InstructionSlipAnnexureList
    public class Get_InstructionSlipAnnexureList_req
    {
        public int? AnnexureID { get; set; }
    }

    // Response row for Usp_Get_InstructionSlipAnnexureList
    public class Get_InstructionSlipAnnexureList_resp
    {
        public string ISIN { get; set; }
        public string SecurityName { get; set; }
        public string SourceClientName { get; set; }
        public string TokenNumber { get; set; }
        public int? Quantity { get; set; }
        public string TargetDPAccount { get; set; }
        public string TargetDPId { get; set; }
        public string SlipSrNo { get; set; }
        public string SourceDPID { get; set; }
        public string SourceClientID { get; set; }
        public DateTime? ExecutionDate { get; set; }
    }

    // Request for Add_InstructionSlipAnnexureList
    public class Add_InstructionSlipAnnexureList_req
    {
        public int? AnnexureID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SlipSrNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SourceDPID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SourceClientID { get; set; }
        public DateTime ExecutionDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string CreatedBy { get; set; }
    }

    // Request for GenerateAnnexureForSelectedTokenNos
    public class GenerateAnnextureReqList
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNo { get; set; }
        public List<GenerateAnnextureExer> ExerciseList { get; set; }
    }

    public class GenerateAnnextureExer
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string ExerciseID { get; set; }
    }

    // Base class for request models requiring auth fields
    public class BaseClass
    {
        public string UserName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@_-]+)$", ErrorMessage = "Invalid request")]
        public string DeviceNumber { get; set; }
        public Boolean IsMobile { get; set; }
        public Boolean IsWeb { get; set; }
    }
}
*/


// ============================================================================
// SECTION 3 : ENTITY CLASSES (EF Auto-Generated)
// ============================================================================

/*
// File: ESOP\DIslip.cs
namespace ESOP
{
    public partial class DIslip
    {
        public int Id { get; set; }
        public string TFIdNo { get; set; }
        public string SerialNo { get; set; }
        public string DPMasterID { get; set; }
        public Nullable<int> DepositoryId { get; set; }
        public Nullable<DateTime> DISlipDate { get; set; }
        public string DISlipFormURL { get; set; }
        public string CounterDPId { get; set; }
        public string CounterClientId { get; set; }
        public Nullable<bool> AnnexureAttach { get; set; }
        public string AnnexureId { get; set; }          // links to AnnexureMaster.Id
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public string DP_MasterID { get; set; }
        public string Status { get; set; }              // "Submitted" → "Close"
        public string UploadFile { get; set; }
        public Nullable<DateTime> AllocationDate { get; set; }
        public string DISlip_RequestNo { get; set; }    // Random 6-digit request number
        public string Instruction { get; set; }
    }
}

// File: ESOP\DISlipISINMapping.cs
namespace ESOP
{
    public partial class DISlipISINMapping
    {
        public int Id { get; set; }
        public Nullable<int> ISINId { get; set; }
        public Nullable<int> DISlipId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
    }
}

// File: ESOP\ISIN.cs
namespace ESOP
{
    public partial class ISIN
    {
        public int Id { get; set; }
        public string ISIN1 { get; set; }
        public string SecurityName { get; set; }
        public Nullable<int> Quantity { get; set; }
        public string QuantityInWords { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
    }
}

// File: ESOP\AnnexureMaster.cs
namespace ESOP
{
    public partial class AnnexureMaster
    {
        public int Id { get; set; }
        public string AnnexureCode { get; set; }
        public Nullable<bool> Attached { get; set; }
        public string Type { get; set; }               // "NSDL" or "CDSL"
        public string Status { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string SlipSrNo { get; set; }
        public string SourceClientName { get; set; }
        public string SourceDPID { get; set; }
        public string SourceClientID { get; set; }
        public Nullable<DateTime> ExecutionDate { get; set; }
        public Nullable<DateTime> CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public virtual ICollection<TrustDematAccountLog> TrustDematAccountLogs { get; set; }
    }
}

// File: ESOP\AnnexureExerciseMapping.cs
namespace ESOP
{
    public partial class AnnexureExerciseMapping
    {
        public int Id { get; set; }
        public Nullable<int> AnnexureId { get; set; }
        public Nullable<int> ExerciseId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<DateTime> CreatedOn { get; set; }
    }
}
*/


// ============================================================================
// SECTION 4 : HELPER CLASSES
// ============================================================================

/*
// ---- File: ESOP\Helper\Authorization.cs ----
// [BasicAuthantication] attribute — validates JWT token from Authorization header
//
// Validates Authorization header Bearer token via JWT.authenticateTokenOnly()
// Returns HTTP 401 Unauthorized if invalid, HTTP 403 Forbidden on exception

// ---- File: ESOP\Helper\Action.cs ----
// [BasicAction] attribute — refreshes JWT token in response header after each action
//
// Calls JWT.createRefreshToken() and appends to response header as "authtoken"

// ---- File: ESOP\Helper\AllRolesAuthorization.cs ----
// [AllRolesAuthorization(new int[] {3,4,5,6,7})] attribute
//
// - Roles permitted for DISlipController: 3 (Trust), 4, 5, 6, 7
// - Validates via stored procedure: usp_IsApiallowed @EmpID
// - Returns HTTP 401 if role not in allowed list

// ---- File: ESOP\Helper\Alerts.cs ----
// SendAlert(int ExerciseId, string Type) — sends email+SMS notification
//
// Alert Types used in DISlipController:
//   "ShareTransferJ" — Transfer Approved (status = "J")
//   "ShareTransferK" — Transfer Rejected (status = "K")
//
// Internally calls:
//   usp_getAlertDetails @ExerciseId, @Type    → AlertInfo (email, SMS, content, token)
//   SendEmail(AlertInfo, Type)                 → POST to https://www.mesop.in/Auth/api/Mail/SendMail
//   SendSMS(AlertInfo, Type)                   → POST to https://www.mesop.in/Auth/api/SMS/SendSMS
//
// notify(string, string, DateTime, int, int, bool, bool) — wraps sp_Notification SP
//   Type "U" = Annexure created notification
//   Type "L" = DI Slip created notification

// ---- AlertInfo class (inside Alerts.cs) ----
// public class AlertInfo
// {
//     public DateTime TodayDate { get; set; }
//     public string TokenNumber { get; set; }
//     public string Name { get; set; }
//     public string FromNo { get; set; }
//     public DateTime? ExerciseDate { get; set; }
//     public long? Options { get; set; }
//     public string DematAccountNo { get; set; }
//     public bool? SendEmail { get; set; }
//     public bool? SendSMS { get; set; }
//     public string SMSContent { get; set; }
//     public string EmailContent { get; set; }
//     public string PhoneNo { get; set; }
//     public string Email { get; set; }
//     public string EmailSubject { get; set; }
//     public string Remarks { get; set; }
//     public string AppRemarks { get; set; }
//     public DateTime? TransferDate { get; set; }
//     public string SchemeCode { get; set; }
//     public string TotalOptionsAllowed { get; set; }
//     public decimal? Shareprice { get; set; }
//     public DateTime? GrantDate { get; set; }
//     public string Type { get; set; }
// }
//
// public class AlertResponse
// {
//     public bool? SMSSent { get; set; }
//     public bool? EmailSent { get; set; }
// }
*/


// ============================================================================
// SECTION 5 : CONFIGURATION
// File: ESOP\Web.config — AppSettings relevant to DISlip
// ============================================================================

/*
<appSettings>
  <!-- Physical path for uploaded DI Slip documents (used in UploadDISlip) -->
  <add key="DISlipUploads" value="D:\ESOPLatest\ESOP\DISlipUploads\"/>

  <!-- Virtual/relative path (used in older file-save logic, now commented out) -->
  <add key="DISlip" value="DISlips"/>
</appSettings>

Database connection string key: "esopdbEntities" (Entity Framework context)
SQL Server Instance: .\SQLEXPRESS
Database Name: esopdb-uat01
*/


/*
================================================================================
  SECTION 6 : STORED PROCEDURES
  Database: esopdb-uat01 (.\SQLEXPRESS)
  Total: 21 procedures
================================================================================
*/

/*
===========================================================================
SP 01: USP_getDISlipList
Called by: DISlip/GetDISlipList
===========================================================================

-- [dbo].[USP_getDISlipList] 'CDSL_201912041220277','5-dec-2019','8-may-2020','submitted'
-- [dbo].[USP_getDISlipList] null,null,null,'close'

CREATE PROCEDURE [dbo].[USP_getDISlipList]
(
  @search varchar(50) null,
  @FromDate datetime null,
  @ToDate datetime null,
  @Status varchar(20) = null
)
AS
BEGIN

  DECLARE @sqlCommand nvarchar(max),
          @check bit = 0

  set @sqlCommand = '
    select DS.[Id] as ID, DS.DPMasterID as DPID, DS.DepositoryId as DepositoryMasterID,
    DS.CounterClientId as ClientID, DS.[AnnexureId], DS.[SerialNo], DS.AllocationDate,
    DS.[DISlipDate] as DISlipCreationDate,
    ISNULL(DS.DISlip_RequestNo, '''') AS DISlip_RequestNo, DS.Status, DS.[CreatedDate],
    AM.AnnexureCode, am.Type as AnnexureCategory, am.CreatedOn as AnnexureCreatedDate,
    AM.CreatedOn as AnnexureApprovedDate, AM.CreatedBy as AnnexureApprovedBy, DS.Instruction,
    isin.ISIN, isin.SecurityName, isin.Quantity, isin.QuantityInWords
    from DIslip DS
    inner join AnnexureMaster AM on AM.Id = DS.AnnexureId
    inner join DISlipISINMapping DSM on DS.Id = DSM.DISlipId
    inner JOIN ISIN isin on DSM.ISINId = isin.Id '

  if (@search is not null and @search != '')
  begin
    SET @search = '%' + @search + '%'
    SET @sqlCommand = @sqlCommand + 'where (AM.AnnexureCode like @search or DS.DISlip_RequestNo like @search or DS.SerialNo like @search) '
    SET @check = 1
  end

  if (@FromDate is not null)
  begin
    if @check = 0
      SET @sqlCommand = @sqlCommand + 'where '
    else
    begin
      set @check = 1
      SET @sqlCommand = @sqlCommand + 'and '
    end
    SET @sqlCommand = @sqlCommand + 'DS.[CreatedDate] >= @FromDate '
  end

  if (@ToDate is not null)
  begin
    if @check = 0
      SET @sqlCommand = @sqlCommand + 'where '
    else
    begin
      set @check = 1
      SET @sqlCommand = @sqlCommand + 'and '
    end
    SET @sqlCommand = @sqlCommand + 'DS.[CreatedDate] <= @ToDate '
  end

  if (@Status is not null and @Status != '')
  begin
    if @check = 0
      SET @sqlCommand = @sqlCommand + 'where '
    else
    begin
      set @check = 1
      SET @sqlCommand = @sqlCommand + 'and '
    end
    SET @sqlCommand = @sqlCommand + 'DS.[Status] = @Status '
  end

  EXECUTE sp_executesql @sqlCommand,
    N'@search varchar(50), @FromDate datetime, @ToDate datetime, @Status varchar(20)',
    @search, @FromDate, @ToDate, @Status

END


===========================================================================
SP 02: Usp_getAnnextureDetailedView
Called by: DISlip/GetAnnextureDetailedView
===========================================================================

CREATE PROCEDURE [dbo].[Usp_getAnnextureDetailedView]
  @AnnexureId int
AS
BEGIN

  select Distinct CONVERT(date, ECPL.CreatedDate) as PaymentDate,
    AM.Id as AnnexureID, AM.Type as AnnexureCategory, AEM.CreatedOn as AnnexureCreatedDate,
    EEF.ID as ExerciseRequestID, EM.EmpID, EEF.ExercisePaymentMethod as ModeofPayment,
    trim(EEF.Approval) as AnnexureStatus, EM.EmpName, EM.Entity, EM.SBU,
    AM.AnnexureCode, EEF.[ID] as ExerciseID,
    isnull(EEF.[SchemeID], 0),
    EEF.[TokenNumber],
    isnull(EEF.[OptionsOpted], 0),
    EEF.[MarketPrice], EEF.[PerquisiteTax], EEF.[isPerquisiteTaxPaid], EEF.[isOfferedPricePaid],
    EEF.[InternetPaymentCharges], EEF.[ExercisePaymentMethod], EEF.[ExerciseDate],
    EEF.[CreatedDate], EEF.[IsActive], EEF.[ExerciseNumber],
    EEF.[OfferedPrice] as ExercisePrice, EEF.[PerquesitePaymentMethod],
    EEF.[Remarks], EEF.[GrantOptionId], EEF.[ApprovedBy], EEF.[ApprovedDate],
    EEF.ExerciseAmount, dad.AccountNo, dad.ClientID,
    dad.DepositoryParticipantsName as DPName, dad.DPIDNo,
    lmast.Id as LotId, lmast.LotName
  from AnnexureExerciseMapping AEM
  inner join AnnexureMaster AM on AEM.AnnexureId = AM.Id
  left join DIslip DS on AM.Id = DS.AnnexureId
  inner join EmployeeExerciseForm EEF on AEM.ExerciseId = EEF.ID
  left join ExerciseChequePaymentLog ECPL on EEF.ID = ECPL.ExerciseID
  inner join EmployeeMaster EM on EEF.TokenNumber = EM.EmpID
  LEFT JOIN DematAccountDetails dad on dad.ID = (
    select top 1 dm.DematID
    from DematAccountDetails dd
    inner join DematAccountMapping dm on dd.ID = dm.DematID
    where (dm.Status = 1 AND dm.DematID = dd.ID AND dm.TokenID = eef.TokenNumber AND dm.IsActive = 1)
  )
  left join [dbo].[LotMapping] lm on lm.ExerciseId = EEF.ID and lm.IsActive = 1
  left join [dbo].[LotMaster] lmast on lmast.Id = lm.LotId
  where AEM.AnnexureId = @AnnexureId

END


===========================================================================
SP 03: Usp_GetDepositoryNameList
Called by: DISlip/GetDepositoryNameList
===========================================================================

CREATE PROCEDURE [dbo].[Usp_GetDepositoryNameList]
AS
BEGIN
  select DPMaster1.ID, RTRIM(LTRIM(DPMaster1.DepositoryID)) DepositoryID, DPMaster1.DPName,
    DepositoryMasters1.AccountTypeValue,
    DepositoryMasters1.ID as DepositoryMastersID
  from dbo.DPMaster DPMaster1
  inner join dbo.DepositoryMaster DepositoryMasters1 on DPMaster1.DepositoryName = DepositoryMasters1.ID
  where (DPMaster1.DepositoryName = DepositoryMasters1.ID) and DPMaster1.IsActive = CONVERT(BIT, 1)
END


===========================================================================
SP 04: usp_GetClientByDepositoryID
Called by: DISlip/GetDepositoryNameList (child query per depository)
===========================================================================

CREATE PROCEDURE [dbo].[usp_GetClientByDepositoryID]
  @DepositoryID int
AS
BEGIN
  select [ClientId] as ClientID, NoOfShares
  from [dbo].[TrustDematAccounts]
  where IsActive = 1 and [DPMasterId] = @DepositoryID
END


===========================================================================
SP 05: Usp_getAnnextureListView
Called by: DISlip/GetAnnextureListView
===========================================================================

-- [Usp_getAnnextureListView] 1  (CreatedDiSlip=1 → show annexures WITH DI slip created)
-- [Usp_getAnnextureListView] 0  (CreatedDiSlip=0 → show all active annexures)

CREATE PROCEDURE [dbo].[Usp_getAnnextureListView]
  @CreatedDiSlip int
AS
BEGIN

  if (@CreatedDiSlip = 1)
  begin
    Select am.Id as AnnexureId, AM.AnnexureCode, AM.SourceClientID, AM.SourceDPID, AM.[Type],
      AM.[CreatedOn] as CreatedDate,
      (select SUM(eh.ExerciseOptions) from ExerciseHistory eh
       inner join EmployeeExerciseForm eef on eef.ExerciseNumber = eh.ExerciseId
       inner join AnnexureExerciseMapping aem on aem.ExerciseId = eef.ID
       inner join AnnexureMaster a on a.Id = aem.AnnexureId
       where a.Id = am.Id and eh.IsActive = 1) as TotalNoOfShares,
      (select count(eef.ID) from EmployeeExerciseForm eef
       inner join AnnexureExerciseMapping aem on aem.ExerciseId = eef.ID
       inner join AnnexureMaster a on a.Id = aem.AnnexureId
       where a.Id = am.Id) as TotalNoOfRequest
    from EmployeeExerciseForm EEF
    inner join ExerciseHistory eh on eh.ExerciseId = EEF.ExerciseNumber
    inner join EmployeeExerciseForm ex on ex.ExerciseNumber = EEF.ExerciseNumber
    inner join AnnexureExerciseMapping AEM on AEM.ExerciseId = EEF.ID
    inner join AnnexureMaster AM on AM.Id = AEM.AnnexureId
    where Am.Id in (select AM.Id from [dbo].[AnnexureMaster] AM where AM.[IsActive] = 1)
    group by am.Id, AM.AnnexureCode, AM.[Type], AM.SourceClientID, AM.SourceDPID, AM.[CreatedOn]
    order by CreatedDate DESC
  end
  else
  begin
    Select am.Id as AnnexureId, AM.AnnexureCode, AM.SourceClientID, AM.SourceDPID, AM.[Type],
      AM.[CreatedOn] as CreatedDate,
      (select SUM(eh.ExerciseOptions) from ExerciseHistory eh
       inner join EmployeeExerciseForm eef on eef.ExerciseNumber = eh.ExerciseId
       inner join AnnexureExerciseMapping aem on aem.ExerciseId = eef.ID
       inner join AnnexureMaster a on a.Id = aem.AnnexureId
       where a.Id = am.Id and eh.IsActive = 1) as TotalNoOfShares,
      (select count(eef.ID) from EmployeeExerciseForm eef
       inner join AnnexureExerciseMapping aem on aem.ExerciseId = eef.ID
       inner join AnnexureMaster a on a.Id = aem.AnnexureId
       where a.Id = am.Id) as TotalNoOfRequest
    from EmployeeExerciseForm EEF
    inner join ExerciseHistory eh on eh.ExerciseId = EEF.ExerciseNumber
    inner join EmployeeExerciseForm ex on ex.ExerciseNumber = EEF.ExerciseNumber
    inner join AnnexureExerciseMapping AEM on AEM.ExerciseId = EEF.ID
    inner join AnnexureMaster AM on AM.Id = AEM.AnnexureId
    where Am.Id in (select AM.Id from [dbo].[AnnexureMaster] AM where AM.[IsActive] = 1)
    group by am.Id, AM.AnnexureCode, AM.[Type], AM.SourceClientID, AM.SourceDPID, AM.[CreatedOn]
    order by CreatedDate DESC
  end

END


===========================================================================
SP 06: sp_getExerciseDetailsType
Called by: DISlip/GenerateAnnexure, DISlip/GenerateAnnexureForSelectedTokenNos
===========================================================================

CREATE PROCEDURE [dbo].[sp_getExerciseDetailsType]
AS
BEGIN
  select distinct [Type]
  from (
    select EE.ID, DM.AccountTypeValue as ExerciseId, EE.TokenNumber,
      dad.DepositoryID, DM.AccountTypeValue as 'Type'
    from EmployeeExerciseForm EE
    inner join EmployeeMaster EM on EE.TokenNumber = EM.EmpID
    inner join DematAccountMapping dam on dam.TokenID = em.EmpID
    inner join DematAccountDetails dad on dad.ID = dam.DematID
    inner join DepositoryMaster dm on dm.ID = dad.DepositoryID
    where trim(EE.Approval) = 'A' and dam.IsActive = 1 and dam.Status = 1
  ) a
END


===========================================================================
SP 07: sp_getExerciseDetailsforGenerateAnnexure
Called by: DISlip/GenerateAnnexure
===========================================================================

CREATE PROCEDURE [dbo].[sp_getExerciseDetailsforGenerateAnnexure]
  @id int,
  @Type varchar(50),
  @CreatedBy varchar(50)
AS
BEGIN
  -- Insert all approved exercises of given depository type into AnnexureExerciseMapping
  Insert Into AnnexureExerciseMapping(AnnexureId, ExerciseId, CreatedBy)
  select distinct @id, EE.ID as ExerciseId, @CreatedBy
  from EmployeeExerciseForm EE
  inner join EmployeeMaster EM on EE.TokenNumber = EM.EmpID
  inner join DematAccountMapping dam on dam.TokenID = em.EmpID
  inner join DematAccountDetails dad on dad.ID = dam.DematID
  inner join DepositoryMaster dm on dm.ID = dad.DepositoryID
  where trim(EE.Approval) = 'A' and DM.AccountTypeValue = @Type and dam.IsActive = 1 and dam.Status = 1

  -- Mark exercises as "U" (Under process / Annexure Created)
  update EmployeeExerciseForm set Approval = 'U'
  where ID in (
    select EE.ID as ID
    from EmployeeExerciseForm EE
    inner join EmployeeMaster EM on EE.TokenNumber = EM.EmpID
    inner join DematAccountMapping dam on dam.TokenID = em.EmpID
    inner join DematAccountDetails dad on dad.ID = dam.DematID
    inner join DepositoryMaster dm on dm.ID = dad.DepositoryID
    where trim(EE.Approval) = 'A' and DM.AccountTypeValue = @Type and dam.IsActive = 1 and dam.Status = 1
  )

  -- Generate unique serial number and assign to AnnexureMaster
  DECLARE @serialnumber nvarchar(MAX)
  exec dbo.generateserialnumber @serialnumber OUTPUT
  WHILE EXISTS(Select 1 from AnnexureMaster where SlipSrNo = @serialnumber)
  BEGIN
    exec dbo.generateserialnumber @serialnumber OUTPUT
  END
  update AnnexureMaster set SlipSrNo = @serialnumber where Id = @id
END


===========================================================================
SP 08: sp_getExerciseDetailsforGenerateAnnexureList
Called by: DISlip/GenerateAnnexureForSelectedTokenNos
===========================================================================

CREATE PROCEDURE [dbo].[sp_getExerciseDetailsforGenerateAnnexureList]
  @id int,
  @Type varchar(50),
  @CreatedBy varchar(50),
  @ExerciseId varchar(50)
AS
BEGIN
  -- Insert specific exercise into AnnexureExerciseMapping
  Insert Into AnnexureExerciseMapping(AnnexureId, ExerciseId, CreatedBy)
  select @id, @ExerciseId, @CreatedBy
  from EmployeeExerciseForm EE
  inner join EmployeeMaster EM on EE.TokenNumber = EM.EmpID
  inner join DematAccountMapping dam on dam.TokenID = em.EmpID
  inner join DematAccountDetails dad on dad.ID = dam.DematID
  inner join DepositoryMaster dm on dm.ID = dad.DepositoryID
  where trim(EE.Approval) = 'A' and DM.AccountTypeValue = @Type

  -- Mark exercises as "U"
  update EmployeeExerciseForm set Approval = 'U'
  where ID in (
    select EE.ID as ID
    from EmployeeExerciseForm EE
    inner join EmployeeMaster EM on EE.TokenNumber = EM.EmpID
    inner join DematAccountMapping dam on dam.TokenID = em.EmpID
    inner join DematAccountDetails dad on dad.ID = dam.DematID
    inner join DepositoryMaster dm on dm.ID = dad.DepositoryID
    where trim(EE.Approval) = 'A' and DM.AccountTypeValue = @Type
  )

  -- Generate unique serial number and assign to AnnexureMaster
  DECLARE @serialnumber nvarchar(MAX)
  exec dbo.generateserialnumber @serialnumber OUTPUT
  WHILE EXISTS(Select 1 from AnnexureMaster where SlipSrNo = @serialnumber)
  BEGIN
    exec dbo.generateserialnumber @serialnumber OUTPUT
  END
  update AnnexureMaster set SlipSrNo = @serialnumber where Id = @id
END


===========================================================================
SP 09: sp_Notification
Called by: DISlipController.notify() — invoked from AddDISlip, GenerateAnnexure
===========================================================================

-- exec [sp_Notification] 'ANuradha','aaaaaa','07 jul 2019',0,0,1,1

CREATE PROCEDURE [dbo].[sp_Notification]
  @Notification nvarchar(100),
  @Type nvarchar(50),
  @ForSpecficDate datetime = null,
  @ForUser int,
  @ForRole int,
  @ForAll bit,
  @IsViewed bit
AS
BEGIN
  insert into [dbo].[Notification]
    ([Notification], [Type], [ForSpecficDate], [ForUser], [ForRole], [ForAll], [IsViewed], [CreatedBy], [CreatedDate], [IsActive])
  values
    (@Notification, @Type, @ForSpecficDate, @ForUser, @ForRole, @ForAll, @IsViewed, 1, getdate(), 1)
END


===========================================================================
SP 10: Usp_Update_ExerciseStatus
Called by: DISlip/AddDISlip (after DI Slip is created)
===========================================================================

CREATE PROCEDURE [dbo].[Usp_Update_ExerciseStatus]
  @AnnexureID varchar(20)
AS
BEGIN
  -- When DI Slip is created for an annexure, mark all exercises under it as "L" (DI Slip Linked)
  If exists (select * from AnnexureExerciseMapping where AnnexureId = @AnnexureID)
    update EmployeeExerciseForm set Approval = 'L'
    where ID IN (
      SELECT aem.ExerciseId FROM AnnexureExerciseMapping aem
      WHERE aem.AnnexureId = @AnnexureID
    )
END


===========================================================================
SP 11: usp_checkUserTrust
Called by: DISlip/GetAnnextureListView, GetDISlipList, AddDISlip,
           GenerateAnnexure, Get_PendingAnnextureList, Get_InstructionSlipAnnexureList,
           Add_InstructionSlipAnnexureList
===========================================================================

CREATE PROCEDURE [dbo].[usp_checkUserTrust]
  @Username varchar(50)
AS
BEGIN
  -- Returns 1 if user has RoleID=3 (Trust) and is active, else 0
  if exists(
    select 1 from EmployeeMaster em
    inner join RoleMapping rm on rm.EmpID = em.Id
    where em.EmpID = @Username and rm.RoleID = 3 and em.IsActive = 1
  )
    select CONVERT(BIT, 1)
  else
    select CONVERT(BIT, 0)
END


===========================================================================
SP 12: usp_getExercisedSchemes
Called by: DISlip/GetAnnextureDetailedView (per exercise row)
===========================================================================

CREATE PROCEDURE [dbo].[usp_getExercisedSchemes]
  @ExerciseId int
AS
BEGIN
  select distinct sm.SchemeName
  from EmployeeExerciseForm eef
  inner join [dbo].[ExerciseHistory] eh on eef.ExerciseNumber = eh.ExerciseId
  inner join [dbo].[EmployeeVestingOptionsMapping] evom on eh.[EmployeeVestingOptionsId] = evom.Id
  inner join [dbo].[SchemeVestingMapping] svm on evom.[SchemeVestingId] = svm.[SchemeVestingID]
  inner join SchemeMaster sm on sm.SchemeID = svm.SchemeID
  where eef.Id = @ExerciseId
END


===========================================================================
SP 13: usp_getExercisedOptions
Called by: DISlip/GetAnnextureDetailedView (per exercise row)
===========================================================================

CREATE PROCEDURE [dbo].[usp_getExercisedOptions]
  @ExerciseId int
AS
BEGIN
  select SUM(eh.[ExerciseOptions])
  from EmployeeExerciseForm eef
  inner join [dbo].[ExerciseHistory] eh on eef.ExerciseNumber = eh.ExerciseId
  where eef.Id = @ExerciseId and eh.IsActive = 1
END


===========================================================================
SP 14: sp_Update_ExerciseApproveRejectStatus
Called by: DISlip/ExerciseStatusUpdation
===========================================================================

CREATE PROCEDURE [dbo].[sp_Update_ExerciseApproveRejectStatus]
  @ExerciseId int,
  @Status char(1),
  @Remarks VARCHAR(500) = null
AS
BEGIN
  if @Status = 'K'
  begin
    -- K = Rejected: reset to "L" (DI Slip Linked) and deactivate lot mapping
    update EmployeeExerciseForm set Approval = 'L', Remarks = @Remarks where ID = @ExerciseId
    update LotMapping set IsActive = 0 where ExerciseId = @ExerciseId and IsActive = 1
  end
  else
  begin
    -- J = Approved (Transfer): update approval status with timestamp
    update EmployeeExerciseForm set Approval = @Status, Remarks = @Remarks,
      ModifiedDate = DATEADD(minute, 330, GETUTCDATE()) where ID = @ExerciseId
  end
END


===========================================================================
SP 15: usp_reverseOptionsK
Called by: DISlip/ExerciseStatusUpdation (when Status = "K")
===========================================================================

CREATE PROCEDURE [dbo].[usp_reverseOptionsK]
  @ExerciseId int
AS
BEGIN
  -- Deactivate lot mapping
  update LotMapping set IsActive = 0 where ExerciseId = @ExerciseId and IsActive = 1
  -- Revert exercise to "E" (Exercised / pending state)
  update EmployeeExerciseForm set Approval = 'E' where ID = @ExerciseId
END


===========================================================================
SP 16: usp_GetOptionsCountFromAnnexureNew
Called by: DISlip/ExerciseStatusUpdation (when Status = "J")
===========================================================================

CREATE PROCEDURE [dbo].[usp_GetOptionsCountFromAnnexureNew]
  @ExId int
AS
BEGIN
  declare @RemainingShares bigint
  declare @AnnexureId int = (
    select [AnnexureId] from [dbo].[AnnexureExerciseMapping]
    where ExerciseId = @ExId and IsActive = 1
  )

  Declare @ExercisedShares bigint = (
    select SUM(eh.[ExerciseOptions])
    from EmployeeExerciseForm eef
    inner join ExerciseHistory eh on eh.ExerciseId = eef.ExerciseNumber
    where eef.ID = @ExId and eh.IsActive = 1
  )

  -- Calculate remaining shares in trust demat account
  set @RemainingShares = (
    select tda.[NoOfShares]
    from [dbo].[TrustDematAccounts] tda
    inner join [dbo].[AnnexureMaster] am on am.SourceClientID = tda.ClientId
    where am.Id = @AnnexureId
  ) - @ExercisedShares

  -- Log the debit transfer in TrustDematAccountLog
  Insert into [dbo].[TrustDematAccountLog] ([TrustDematId], [NoOfShares], [Type], [AnnexureId], CreatedDate)
  select tda.Id, @ExercisedShares, 'Transfer', @AnnexureId, DATEADD(Minute, 330, GETUTCDATE())
  from [dbo].[TrustDematAccounts] tda
  inner join [dbo].[AnnexureMaster] am on am.SourceClientID = tda.ClientId
  where am.Id = @AnnexureId

  -- Update main demat account balance
  Update tda set tda.NoOfShares = @RemainingShares
  from [dbo].[TrustDematAccounts] tda
  inner join [dbo].[AnnexureMaster] am on am.SourceClientID = tda.ClientId
  where am.Id = @AnnexureId

  -- Update quarterly balance
  Update tdb set NoOfShares = @RemainingShares
  From [TrustDematBalances] tdb
  inner join [TrustDematAccounts] tda on tda.Id = tdb.TrustDematId
  inner join [dbo].[AnnexureMaster] am on am.SourceClientID = tda.ClientId
  Where tdb.BalanceDateId = (select top 1 Id from [TrustDematBalanceDateMaster] order by Id desc)
    and am.Id = @AnnexureId

  -- Debit from credit log (FIFO order)
  Select IDENTITY(int, 1, 1) AS RowID, tdcl.Id, tdcl.TrustDematId, tdcl.Balance, tdcl.IsActive
  into #temp from [TrustDematAccountCreditLog] tdcl
  inner join [TrustDematAccounts] tda on tda.Id = tdcl.TrustDematId
  inner join [dbo].[AnnexureMaster] am on am.SourceClientID = tda.ClientId
  where am.Id = @AnnexureId and tdcl.IsActive = 1

  IF EXISTS (Select top 1 id from #temp)
  BEGIN
    Declare @Count int = 1;
    Declare @Total int = (Select count(1) from #temp);
    WHILE @Count <= @Total
    BEGIN
      Declare @Bal bigint = (Select top 1 balance from #temp where RowID = @Count)
      Declare @Id int = (Select top 1 Id from #temp where RowID = @Count)

      If @Bal > @ExercisedShares
        Begin
          Update #temp set Balance = (Balance - @ExercisedShares) where Id = @Id
          Update [TrustDematAccountCreditLog] set Balance = (Balance - @ExercisedShares),
            ModifiedDate = DATEADD(Minute, 330, GETUTCDATE()) where Id = @Id
          Break;
        End
      Else If @Bal <= @ExercisedShares
        Begin
          Declare @BalNeed bigint = (@ExercisedShares - @Bal)
          Update #temp set Balance = 0, IsActive = 0 where Id = @Id
          Update [TrustDematAccountCreditLog] set Balance = 0,
            ModifiedDate = DATEADD(Minute, 330, GETUTCDATE()), IsActive = 0 where Id = @Id
          IF @BalNeed > 0
            Begin
              Set @Count = (@Count + 1)
              Set @ExercisedShares = @BalNeed
              Continue;
            End
          Else If @BalNeed = 0
            Begin Break; End
        End
    END
  END

  drop table #temp

  -- Debit from AccountsSharesWithTrust (FIFO cursor)
  DECLARE @MyCursor CURSOR;
  DECLARE @Acc INT, @Shares BIGINT, @AccBal BIGINT = @ExercisedShares, @TempAccShares bigint;

  BEGIN
    SET @MyCursor = CURSOR FOR
    select [Id], [NoOfSharesPostBonus] from [dbo].[AccountsSharesWithTrust]
    where IsActive = 1 and [NoOfSharesPostBonus] > 0 order by Id

    OPEN @MyCursor
    FETCH NEXT FROM @MyCursor INTO @Acc, @Shares

    WHILE @@FETCH_STATUS = 0 and @AccBal > 0
    BEGIN
      if @Shares >= @AccBal
      begin
        set @TempAccShares = @Shares - @AccBal
        insert into [dbo].[AccountsSharesTransferLog] ([AccountId], [Shares], [Action])
          values (@Acc, CONVERT(INT, @AccBal), 'Exercise')
        update [dbo].[AccountsSharesWithTrust] set [NoOfSharesPostBonus] = @TempAccShares where Id = @Acc
        set @AccBal = 0
      end
      else
      begin
        insert into [dbo].[AccountsSharesTransferLog] ([AccountId], [Shares], [Action])
          values (@Acc, CONVERT(INT, @Shares), 'Exercise')
        update [dbo].[AccountsSharesWithTrust] set [NoOfSharesPostBonus] = 0 where Id = @Acc
        set @AccBal = @AccBal - @Shares
      end
      FETCH NEXT FROM @MyCursor INTO @Acc, @Shares
    END;

    CLOSE @MyCursor;
    DEALLOCATE @MyCursor;
  END;

END


===========================================================================
SP 17: USP_AnnexurePending
Called by: DISlip/Get_PendingAnnextureList
===========================================================================

-- USP_AnnexurePending ''

CREATE PROCEDURE [dbo].[USP_AnnexurePending]
  @SearchValue varchar(50) = null
AS
BEGIN
  select a.*, AM.[Type], AM.AnnexureCode, AM.[Type] AnnexureCategory
  from (
    select AEM.Id, ExerciseId, AEM.AnnexureId, AEM.CreatedBy, AEM.CreatedOn as AnnexureDate
    from AnnexureExerciseMapping AEM
    left join DIslip DI on DI.AnnexureId = AEM.AnnexureId
    where DI.AnnexureId is null
  ) a
  inner join AnnexureMaster AM on AM.Id = a.AnnexureId
  where (
    AM.AnnexureCode like '%' + ISNULL(@SearchValue, '') + '%' OR
    convert(varchar, a.AnnexureDate, 105) like '%' + ISNULL(@SearchValue, '') + '%' OR
    AM.[Type] like '%' + ISNULL(@SearchValue, '') + '%'
  )
END


===========================================================================
SP 18: usp_getAlertDetails
Called by: DISlip/ExerciseStatusUpdation (via Alerts.SendAlert)
===========================================================================

CREATE PROCEDURE [dbo].[usp_getAlertDetails]
  @ExerciseId int,
  @Type varchar(20)
AS
BEGIN
  DECLARE @SendMail bit, @SendSMS bit, @SMSContent varchar(400),
          @EmailContent varchar(6000), @EmailSubject varchar(500),
          @Remarks varchar(2000), @AppRemarks varchar(2000), @TransferDate datetime

  select @SendMail = [SendEmail], @SendSMS = [SendSMS], @SMSContent = [SMSContent],
    @EmailContent = [EmailContent], @EmailSubject = [EmailSubject]
  from SMSEmailAlerts where [Type] = @Type and IsActive = 1

  select @Remarks = (
    ISNULL((select [Remarks] from ExerciseChequePaymentLog where ExerciseId = @ExerciseId and Mode = 'Exercise' and IsActive = 1 and [Status] = 'R'), '')
    + ' ' +
    ISNULL((select [Remarks] from ExerciseChequePaymentLog where ExerciseId = @ExerciseId and Mode = 'Perquesite' and IsActive = 1 and [Status] = 'R'), '')
  )

  select @AppRemarks = (select Remarks from EmployeeExerciseForm where ID = @ExerciseId)
  select @TransferDate = (select ModifiedDate from EmployeeExerciseForm where ID = @ExerciseId and [Approval] = 'J')

  select CONVERT(DATE, DATEADD(minute, 330, getutcdate())) as TodayDate,
    eef.TokenNumber,
    em.FirstName + ' ' + em.LastName as [Name],
    eef.ExerciseNumber as FromNo,
    eef.MarketPrice as Shareprice,
    eef.ExerciseDate,
    (select SUM(eh.ExerciseOptions) from ExerciseHistory eh
     inner join EmployeeExerciseForm eef__ on eef__.ExerciseNumber = eh.ExerciseId
     where eef__.Id = @ExerciseId and eh.IsActive = 1) as Options,
    (select top 1 DPIDNo + ClientID from EmployeeExerciseForm eef_
     inner join DematAccountMapping dam on dam.TokenID = eef_.TokenNumber
     inner join DematAccountDetails dad on dam.DematID = dad.ID
     where dam.[Status] = 1 and dam.IsActive = 1 and dam.TokenID = eef_.TokenNumber
     and eef_.Id = @ExerciseId) as DematAccountNo,
    @SendMail as SendEmail, @SendSMS as SendSMS,
    @SMSContent as SMSContent, @EmailContent as EmailContent,
    em.[OfficialEmailID] as Email, em.[PhoneNo], @EmailSubject as EmailSubject,
    @Remarks as Remarks, @AppRemarks as AppRemarks, @TransferDate as TransferDate
  from EmployeeExerciseForm eef
  inner join EmployeeMaster em on em.EmpID = eef.TokenNumber and em.enablesmsemail = 1
  where eef.Id = @ExerciseId
END


===========================================================================
SP 19: usp_IsApiallowed
Called by: [AllRolesAuthorization] attribute (on all DISlip APIs)
===========================================================================

CREATE PROCEDURE usp_IsApiallowed
  @EmpID varchar(50)
AS
BEGIN
  -- Returns the RoleID of the employee; compared against allowed roles {3,4,5,6,7}
  select rm.RoleID from employeemaster em
  inner join RoleMapping rm on rm.EmpID = em.ID
  where em.EmpID = @EmpID and em.IsActive = 1
END


===========================================================================
SP 20: Usp_Get_InstructionSlipAnnexureList
Called by: DISlip/Get_InstructionSlipAnnexureList
===========================================================================

CREATE PROCEDURE [dbo].[Usp_Get_InstructionSlipAnnexureList]
  @AnnexureId int
AS
BEGIN
  select DISTINCT eef.TokenNumber,
    'INE101A01026' as ISIN,
    'M&M Ltd' as SecurityName,
    'Mahindra & Mahindra Employees Stock Option Trust' as SourceClientName,
    [dbo].[fn_TotalOptionTokenwiseNew](@AnnexureId, eef.TokenNumber) as Quantity,
    (select top 1 SerialNo from DIslip where AnnexureID = @AnnexureId) as [SlipSrNo],
    am.SourceDPID, am.SourceClientID, am.ExecutionDate,
    dad.ClientID as TargetDPAccount, dad.DPIDNo as TargetDPId
  from AnnexureExerciseMapping aem
  INNER join EmployeeExerciseForm eef on aem.ExerciseId = eef.ID
  INNER join AnnexureMaster am on aem.AnnexureId = am.Id
  LEFT JOIN DematAccountDetails dad on dad.ID = (
    select top 1 dm.DematID
    from DematAccountDetails dd
    inner join DematAccountMapping dm on dd.ID = dm.DematID
    where (dm.Status = 1 AND dm.DematID = dd.ID AND dm.TokenID = eef.TokenNumber AND dm.IsActive = 1)
  )
  where AnnexureId = @AnnexureId and aem.IsActive = 1
  order by dad.DPIDNo asc, dad.ClientID asc
END

-- Dependency: scalar function [dbo].[fn_TotalOptionTokenwiseNew](@AnnexureId, @TokenNumber)
-- Calculates total exercised options for a token within an annexure


===========================================================================
SP 21: Usp_Insert_InstructionSlipAnnexureList
Called by: DISlip/Add_InstructionSlipAnnexureList
===========================================================================

CREATE PROCEDURE [dbo].[Usp_Insert_InstructionSlipAnnexureList]
  @AnnexureID int,
  @SlipSrNo varchar(10) = null,
  @SourceDPID varchar(50),
  @SourceClientID varchar(50),
  @ExecutionDate datetime,
  @CreatedBy varchar(10)
AS
BEGIN
  If exists (select 1 from annexuremaster where Id = @AnnexureID)
  BEGIN
    update annexuremaster set
      [SourceClientName] = 'Mahindra & Mahindra Employees Stock Option Trust',
      [SourceDPID] = @SourceDPID,
      [SourceClientID] = @SourceClientID,
      [ExecutionDate] = @ExecutionDate,
      [CreatedOn] = GETDATE(),
      [CreatedBy] = @CreatedBy
    where id = @AnnexureID
  END
END


===========================================================================
ADDITIONAL DEPENDENCY: generateserialnumber
Called by SP 07 and SP 08 (sp_getExerciseDetailsforGenerateAnnexure/List)
===========================================================================

-- NOTE: The stored procedure [dbo].[generateserialnumber] generates a unique
-- serial number for AnnexureMaster.SlipSrNo. Its definition must also be
-- migrated as a dependency of SP 07 and SP 08.
-- Retrieve with: EXEC sp_helptext 'generateserialnumber'


===========================================================================
ADDITIONAL DEPENDENCY: fn_TotalOptionTokenwiseNew
Called by SP 20 (Usp_Get_InstructionSlipAnnexureList)
===========================================================================

-- NOTE: The scalar function [dbo].[fn_TotalOptionTokenwiseNew](@AnnexureId, @TokenNumber)
-- calculates total exercised options per token within an annexure.
-- Its definition must also be migrated as a dependency of SP 20.
-- Retrieve with: EXEC sp_helptext 'fn_TotalOptionTokenwiseNew'


================================================================================
END OF DI SLIP MIGRATION REFERENCE
================================================================================

EXERCISE APPROVAL STATUS CODES (EmployeeExerciseForm.Approval):
  'A' = Approved (ready for annexure generation)
  'U' = Under process (annexure created, awaiting DI Slip)
  'L' = Linked to DI Slip
  'J' = Transfer Approved (shares transferred to employee demat)
  'K' = Transfer Rejected (rejected after DI Slip creation)
  'E' = Exercised (reset state on rejection reversal)

DI SLIP STATUS CODES (DIslip.Status):
  "Submitted" = DI Slip created, awaiting document upload
  "Close"     = Document uploaded, process complete

NOTIFICATION TYPES (sp_Notification @Type):
  'U' = Annexure created
  'L' = DI Slip created

ALERT TYPES (SMSEmailAlerts.Type):
  'ShareTransferJ' = Transfer Approved notification (email + SMS to employee)
  'ShareTransferK' = Transfer Rejected notification (email + SMS to employee)
================================================================================
*/
