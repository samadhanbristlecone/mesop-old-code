using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Configuration;
using System.Reflection;
using System.Web;
using System.IO;
using Newtonsoft.Json;
using static ESOP.Helper.Alerts;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
   // [AllRolesAuthorization(new int[] {  3, 4, 5, 6, 7 })]
    public class SecreterialController : ApiController
    {
        #region Global Variables
        private string FormFilePath;
        esopdbEntities db = new esopdbEntities();
        #endregion

        #region Window Closure

        [ActionName("InsertEmployeeBatchDetails")] // For Inserting Window Closure
        [HttpPost]
        public IHttpActionResult InsertEmployeeBatchDetails([FromBody]SecreterialCreateBatchReq request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    //1 - Status for Submitted Window Closure against batchid
                    //3 - Status for employee are UnChecked for Window Closure and in edit mode against batchid
                    //4 - Status for employee are UnChecked for Window Closure and in edit mode against batchid

                    db.Database.CommandTimeout = 3 * 60;
                    DataTable finalDt = new DataTable();

                    if (request.checkAll == false)
                    {
                        DataTable dtMain = new DataTable();
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        dtMain.Columns.Add("batchno", typeof(string));
                        dtMain.Columns.Add("fromdate", typeof(DateTime));
                        dtMain.Columns.Add("todate", typeof(DateTime));
                        dtMain.Columns.Add("tokennumber", typeof(string));
                        dtMain.Columns.Add("createddate", typeof(DateTime));
                        dtMain.Columns.Add("updatedby", typeof(string));
                        dtMain.Columns.Add("status", typeof(int));
                        dtMain.Columns.Add("isactive", typeof(bool));
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dtMain.Rows.Add(
                                request.batchID, request.fromdate, request.todate
                                , dt.Rows[i]["empid"], DateTime.Now, request.updatedby, 1, true
                            );
                        }

                        var parameter = new SqlParameter("@Product", SqlDbType.Structured);
                        parameter.TypeName = "dbo.secreterial_batchmastertype";
                        parameter.Value = dtMain;

                        var parameter1 = new SqlParameter("@batchid", SqlDbType.VarChar);
                        parameter1.Value = request.batchID;

                        db.Database.Connection.Open();
                        db.Database.ExecuteSqlCommand("exec dbo.proc_secreterial_InsertBatchDetails @Product,@batchid", parameter, parameter1);

                        finalDt = dtMain;
                    }
                    else
                    {
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        DataTable dtBulk = new DataTable();
                        dtBulk.Columns.Add("batchno", typeof(string));
                        dtBulk.Columns.Add("fromdate", typeof(DateTime));
                        dtBulk.Columns.Add("todate", typeof(DateTime));
                        dtBulk.Columns.Add("tokennumber", typeof(string));
                        dtBulk.Columns.Add("createddate", typeof(DateTime));
                        dtBulk.Columns.Add("updatedby", typeof(string));
                        dtBulk.Columns.Add("status", typeof(int));
                        dtBulk.Columns.Add("isactive", typeof(bool));


                        var Result = db.Database.SqlQuery<GetEmpDataResp>("proc_secreterial_getemployeedata @pageStart, @tokenNumber, @insiderType",
                                     new SqlParameter("pageStart", DBNull.Value),
                                     new SqlParameter("tokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                                     new SqlParameter("insiderType", ((object)request.InsiderType) ?? DBNull.Value)).ToList();

                        #region Insertion Using EF Linq Commented
                        //Using Entity Framwork //
                        //for (int i = 0; i < Result.Count; i++)
                        //{
                        //    var std = new secreterial_batchmaster()
                        //    {
                        //        batchno = request.batchID,
                        //        fromdate = request.fromdate,
                        //        todate = request.todate,
                        //        tokennumber = Result[i].empid,
                        //        createddate = DateTime.Now,
                        //        updatedby = request.updatedby,
                        //        status = 1,
                        //        isactive = true
                        //    };
                        //    db.secreterial_batchmaster.Add(std);

                        //}
                        //db.SaveChanges();
                        #endregion

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            var Filter = Result.Where(x => x.empid == Convert.ToString(dt.Rows[i]["empid"])).FirstOrDefault();
                            Result.Remove(Filter);
                        }
                        DataTable dtInsert = converter.ToDataTable(Result);

                        for (int i = 0; i < dtInsert.Rows.Count; i++)
                        {
                            dtBulk.Rows.Add(
                               request.batchID, request.fromdate, request.todate
                               , dtInsert.Rows[i]["empid"], DateTime.Now, request.updatedby, 1, true
                           );
                        }

                        var parameter = new SqlParameter("@Product", SqlDbType.Structured);
                        parameter.TypeName = "dbo.secreterial_batchmastertype";
                        parameter.Value = dtBulk;

                        var parameter1 = new SqlParameter("@batchid", SqlDbType.VarChar);
                        parameter1.Value = request.batchID;

                        db.Database.Connection.Open();
                        db.Database.ExecuteSqlCommand("exec dbo.proc_secreterial_InsertBatchDetails @Product,@batchid", parameter, parameter1);

                        finalDt = dtBulk;
                    }


                    if (0 < finalDt.Rows.Count)
                    {
                        for (int i = 0; i < finalDt.Rows.Count; i++)
                        {
                            var dr = finalDt.Rows[i];
                            AlertResponse alertResponse = new AlertResponse();
                            AlertPreClearanceRequest ap = new AlertPreClearanceRequest();
                            var EmpToken = dr["tokennumber"].ToString();
                            var message = "Window closure for : " + EmpToken;
                            var empdata = db.EmployeeMasters.Where(x => x.EmpID == EmpToken).FirstOrDefault();
                            notify(message, "Window closed", DateTime.Now, empdata.Id, 0, false, false);
                            ap.TokenNumber = EmpToken;
                            ap.Name = string.IsNullOrEmpty(empdata.LastName) ? empdata.FirstName : empdata.FirstName + " " + empdata.LastName;
                            ap.FromDate = (DateTime?)dr["fromdate"];
                            ap.ToDate = (DateTime?)dr["todate"];
                            ap.Type = "TradeWindowClosure";
                            alertResponse = SendAlertPreClearanceRequest(ap);
                        }
                    }

                    var response = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = "Success",
                    };
                    return Ok(response);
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

        [ActionName("EditEmployeeBatchDetails")] // For Maintaining Edited Window Closure Data Against Batch ID
        [HttpPost]
        public IHttpActionResult EditEmployeeBatchDetails([FromBody]SecreterialCreateBatchEditReq request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    //1 - Status for Submitted Window Closure against batchid
                    //3 - Status for employee are UnChecked for Window Closure and in edit mode against batchid
                    //4 - Status for employee are UnChecked for Window Closure and in edit mode against batchid
                    db.Database.CommandTimeout = 3 * 60;

                    if (request.checkAll == false)
                    {
                        DataTable dtMain = new DataTable();
                        DataTable dtr = new DataTable();
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        dtMain.Columns.Add("batchno", typeof(string));
                        dtMain.Columns.Add("fromdate", typeof(DateTime));
                        dtMain.Columns.Add("todate", typeof(DateTime));
                        dtMain.Columns.Add("tokennumber", typeof(string));
                        dtMain.Columns.Add("createddate", typeof(DateTime));
                        dtMain.Columns.Add("updatedby", typeof(string));
                        dtMain.Columns.Add("status", typeof(int));
                        dtMain.Columns.Add("isactive", typeof(bool));
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dtMain.Rows.Add(
                                request.batchID, request.fromdate, request.todate
                                , dt.Rows[i]["empid"], DateTime.Now, request.updatedby, Convert.ToString(dt.Rows[i]["check"]).ToUpper() == "TRUE" ? 3 : 4, true
                            );
                        }
                        db.Database.CommandTimeout = 3 * 60;

                        var parameter = new SqlParameter("@Product", SqlDbType.Structured);
                        parameter.TypeName = "dbo.secreterial_batchmastertype";
                        parameter.Value = dtMain;

                        var parameter1 = new SqlParameter("@batchid", SqlDbType.VarChar);
                        parameter1.Value = request.batchID;

                        db.Database.Connection.Open();
                        db.Database.ExecuteSqlCommand("exec dbo.proc_secreterial_EditBatchDetails @Product,@batchid", parameter, parameter1);

                    }
                    else
                    {
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        DataTable dtBulk = new DataTable();
                        dtBulk.Columns.Add("batchno", typeof(string));
                        dtBulk.Columns.Add("fromdate", typeof(DateTime));
                        dtBulk.Columns.Add("todate", typeof(DateTime));
                        dtBulk.Columns.Add("tokennumber", typeof(string));
                        dtBulk.Columns.Add("createddate", typeof(DateTime));
                        dtBulk.Columns.Add("updatedby", typeof(string));
                        dtBulk.Columns.Add("status", typeof(int));
                        dtBulk.Columns.Add("isactive", typeof(bool));

                        var Result = db.Database.SqlQuery<GetEmpDataResp>("proc_secreterial_getemployeedata @pageStart, @tokenNumber, @insiderType",
                                    new SqlParameter("pageStart", DBNull.Value),
                                    new SqlParameter("tokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                                    new SqlParameter("insiderType", ((object)request.InsiderType) ?? DBNull.Value)).ToList();

                        #region Insertion using EF Linq Commented
                        //Using Entity Framwork //
                        //for (int i = 0; i < Result.Count; i++)
                        //{
                        //    var std = new secreterial_batchmaster()
                        //    {
                        //        batchno = request.batchID,
                        //        fromdate = request.fromdate,
                        //        todate = request.todate,
                        //        tokennumber = Result[i].empid,
                        //        createddate = DateTime.Now,
                        //        updatedby = request.updatedby,
                        //        status = 1,
                        //        isactive = true
                        //    };
                        //    db.secreterial_batchmaster.Add(std);

                        //}
                        //db.SaveChanges();
                        #endregion

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            var Filter = Result.Where(x => x.empid == Convert.ToString(dt.Rows[i]["empid"])).FirstOrDefault();
                            Result.Remove(Filter);
                        }
                        DataTable dtInsert = converter.ToDataTable(Result);

                        for (int i = 0; i < dtInsert.Rows.Count; i++)
                        {
                            dtBulk.Rows.Add(
                               request.batchID, request.fromdate, request.todate
                               , dtInsert.Rows[i]["empid"], DateTime.Now, request.updatedby, 3, true
                           );
                        }

                        //Convert.ToString(dt.Rows[i]["check"]).ToUpper() == "TRUE" ? 3 : 4

                        var parameter = new SqlParameter("@Product", SqlDbType.Structured);
                        parameter.TypeName = "dbo.secreterial_batchmastertype";
                        parameter.Value = dtBulk;

                        var parameter1 = new SqlParameter("@batchid", SqlDbType.VarChar);
                        parameter1.Value = request.batchID;

                        db.Database.Connection.Open();
                        db.Database.ExecuteSqlCommand("exec dbo.proc_secreterial_EditBatchDetails @Product,@batchid", parameter, parameter1);
                    }
                    var response = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = "Inserted",
                    };
                    return Ok(response);
                }
            }
            catch (Exception ex)
            {
                var Errresponse = new
                {
                    ID = 2,
                    Message = "Failed, Details: " + ex.Message + "",
                    ResponseData = "",
                };
                return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed, Details: " + ex.Message + ""));
            }
        }

        [ActionName("ViewEditedBatchData")] //For Viewing Status as per BatchID
        [HttpPost]
        public HttpResponseMessage ViewEditedBatchData([FromBody]SecreterialEditBatchReqbyID request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    var result = db.Database.SqlQuery<SecreterialEditBatchResbyID>("proc_secreterial_vieweditbatchdata @pageStart"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value)
                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //[ActionName("LockUnlockStatus")] //To Set Lock Unlock Status against batch id
        //[HttpPost]
        //public IHttpActionResult LockUnlockStatus([FromBody]LockUnlockStatusReq request)
        //{
        //    try
        //    {
        //        using (var db = new esopdbEntities())
        //        {

        //            db.Database.CommandTimeout = 3 * 60;
        //            if (request.islocked == true)
        //            {
        //                db.secreterial_batchmaster.Where(x => x.isactive == true && x.batchno == request.batchID).ToList().ForEach(x =>
        //                {
        //                    x.status = 5; x.createddate = DateTime.Now; x.updatedby = request.TokenNumber;
        //                });
        //            }
        //            else
        //            {
        //                db.secreterial_batchmaster.Where(x => x.isactive == true && x.batchno == request.batchID).ToList().ForEach(x =>
        //                {
        //                    x.status = 1; x.createddate = DateTime.Now; x.updatedby = request.TokenNumber;
        //                });
        //            }

        //            db.SaveChanges();
        //        }
        //        var response = new
        //        {
        //            ID = 1,
        //            Message = "Success",
        //            ResponseData = "Updated",
        //        };
        //        return Ok(response);
        //    }
        //    catch(Exception ex)
        //    {
        //        var errresponse = new
        //        {
        //            ID = 1,
        //            Message = "Success",
        //            ResponseData = "Updated",
        //        };
        //        return Ok(errresponse);
        //    }

           
            
        //}

        [HttpPost, ActionName("GetBatchNo")]  // For Getting BatchNo
        public IHttpActionResult GetBatchNo()
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));

                }

                var Result = db.Database.SqlQuery<GetBatchNoResp>("proc_secreterial_getBatchNo").ToList();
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

        [HttpPost, ActionName("GetEmployeeData")] //For Getting All Employee Data on Window Closure Page
        public IHttpActionResult GetEmployeeData([FromBody]GetEmpData req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));

                }

                var Result = db.Database.SqlQuery<GetEmpDataResp>("proc_secreterial_getemployeedata @pageStart, @tokenNumber, @insiderType",
                   new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("tokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                   new SqlParameter("insiderType", ((object)req.InsiderType) ?? DBNull.Value)).ToList();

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

        [HttpPost, ActionName("GetEmployeeDatabyID")] //For Getting Employee Data BatchID wise on Window Closure Page
        public IHttpActionResult GetEmployeeDatabyID([FromBody]GetEditEmpData req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[proc_secreterial_getemployeedatabyid]";
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@pageStart";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = ((object)req.PageNo) ?? DBNull.Value;

                DbParameter param1 = command.CreateParameter();
                param1.ParameterName = "@batchno";
                param1.DbType = DbType.String;
                param1.Direction = ParameterDirection.Input;
                param1.Value = ((object)req.batchID) ?? DBNull.Value;

                DbParameter param2 = command.CreateParameter();
                param2.ParameterName = "@insiderType";
                param2.DbType = DbType.String;
                param2.Direction = ParameterDirection.Input;
                param2.Value = ((object)req.InsiderType) ?? DBNull.Value;

                DbParameter param3 = command.CreateParameter();
                param3.ParameterName = "@tokenNumber";
                param3.DbType = DbType.String;
                param3.Direction = ParameterDirection.Input;
                param3.Value = ((object)req.TokenNumber) ?? DBNull.Value;

                command.Parameters.Add(param);
                command.Parameters.Add(param1);
                command.Parameters.Add(param2);
                command.Parameters.Add(param3);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                GetEmpDataEditResponse getData = new GetEmpDataEditResponse();
                

                var getEditedData = new List<GetEmpDataRespEdit>();
                getEditedData = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<GetEmpDataRespEdit>(reader).ToList();

                reader.NextResult();
                var selectedData = new List<GetEmpDataRespSelectedEdit>();
                selectedData = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<GetEmpDataRespSelectedEdit>(reader).ToList();

                getData.Selected = new List<GetEmpDataRespSelectedEdit>(selectedData);
                getData.All= new List<GetEmpDataRespEdit>(getEditedData);

                var response = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = getData,
                    };
                    return Ok(response); 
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

        [HttpPost, ActionName("GetEmployeeDatabyToken")] //For Getting TokenNumber wise Employee Details
        public IHttpActionResult GetEmployeeDatabyToken([FromBody]GetEditEmpData req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<SecreterialEditBatchResbyToken>("proc_secreterial_getemployeedatabytoken @pageStart, @tokenNumber",
                   new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value)).ToList();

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

        [HttpPost, ActionName("DeleteClosure")] //While Deleting Window Closure
        public IHttpActionResult DeleteClosure([FromBody]DeleteWindow req)
        {
            try
            {

                if (req.batchID != null)
                {

                    db.secreterial_batchmaster.Where(x => x.batchno == req.batchID).ToList().ForEach(x =>
                    {
                        x.updatedby = req.TokenNumber;
                        x.modifieddate = DateTime.Now;
                        x.isactive = false;
                    });
                    db.SaveChanges();

                    var response = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = "Success",
                    };
                    return Ok(response);


                }
                else
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "BatchID Not Found"));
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
        #endregion

        #region ImmediateRelative
        [HttpPost, ActionName("AddImmediateRelative")]
        public IHttpActionResult AddImmediateRelative(InsertRelative req)
        {
            string response = string.Empty;
            var ListResponse = new ListResponseNew();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int i=db.Database.SqlQuery<int>("Usp_Insert_ImmediateRelativeNew @EmployeeToken,@RelativeName,@RelativeEmail,@RelativePAN,@RelationID,@isMinor",
                                     new SqlParameter("EmployeeToken", req.EmployeeToken),
                                   new SqlParameter("RelativeName", req.RelativeName),
                                   new SqlParameter("RelativeEmail", req.RelativeEmail),
                                   new SqlParameter("RelativePAN", req.RelativePAN),
                                   new SqlParameter("RelationID", req.RelationID),
                                   new SqlParameter("isMinor", req.isMinor)).FirstOrDefault();
                    if(i==1)
                    {
                        ListResponse = new ListResponseNew()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "Success",
                            Status = true
                        };
                    }
                    else if(i==2)
                    {
                        ListResponse = new ListResponseNew()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "PAN already exists.",
                            Status = false
                        };
                    }
                    else
                    {
                        ListResponse = new ListResponseNew()
                        {
                            ID = 0,
                            ResponseData = null,
                            Message = "Failed",
                            Status = false
                        };
                    }
                   
                    return Ok(ListResponse);
                }

                catch (Exception ex)
                {
                    ListResponse = new ListResponseNew()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Failed",
                        Status = false
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }
            }

        }

        [HttpPost, ActionName("GetImmediateRelativebyID")]
        public IHttpActionResult GetImmediateRelativebyID([FromBody]GetEmpData req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetImmediateRelativebyIDResp>("USP_GetImmediateRelativebyID @PageNo, @InsiderType,@TokenNumber",
                   new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("InsiderType", ((object)req.InsiderType) ?? DBNull.Value),
                   new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value)).ToList();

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

        [HttpPost, ActionName("GetImmediateRelativebyTokenNo")]
        public IHttpActionResult GetImmediateRelativebyTokenNo([FromBody]GetToken req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetImmediateRelativebyTokenResp>("USP_GetImmediateRelativebyToken @PageNo, @TokenNumber",
                   new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value)).ToList();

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

        [HttpPost, ActionName("EditImmediateRelative")]
        public IHttpActionResult EditImmediateRelative(EditRelative req)
        {
            string response = string.Empty;
            var ListResponse = new ListResponseNew();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int i = db.Database.SqlQuery<int>("Usp_Edit_ImmediateRelativeNew @ID,@EmployeeToken,@RelativeName,@RelativeEmail,@RelativePAN,@RelationID,@isMinor",
                                   new SqlParameter("ID", req.ID),
                                   new SqlParameter("EmployeeToken", req.EmployeeToken),
                                   new SqlParameter("RelativeName", req.RelativeName),
                                   new SqlParameter("RelativeEmail", req.RelativeEmail),
                                   new SqlParameter("RelativePAN", req.RelativePAN),
                                   new SqlParameter("RelationID", req.RelationID),
                                   new SqlParameter("isMinor", req.isMinor)).FirstOrDefault();
                    if (i == 1)
                    {
                        ListResponse = new ListResponseNew()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "Success",
                            Status = true
                        };
                    }
                    else if (i == 2)
                    {
                        ListResponse = new ListResponseNew()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "PAN already exists.",
                            Status = false
                        };
                    }
                    else
                    {
                        ListResponse = new ListResponseNew()
                        {
                            ID = 0,
                            ResponseData = null,
                            Message = "Failed",
                            Status = false
                        };
                    }
                    return Ok(ListResponse);
                }

                catch (Exception ex)
                {
                    ListResponse = new ListResponseNew()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Failed",
                        Status = false
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }
            }

        }

        [HttpPost, ActionName("DeleteImmediateRelative")]
        public IHttpActionResult DeleteImmediateRelative(DeleteRelative req)
        {
            string response = string.Empty;
            var ListResponse = new ListResponse();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    var d = db.ImmediateRelatives.Where(e => e.ID == req.ID).SingleOrDefault();
                    if (d != null)
                    {
                        d.IsActive = false;
                        db.SaveChanges();
                    }
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = null,
                        Message = "Success"
                    };
                    return Ok(ListResponse);
                }

                catch (Exception ex)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Failed"
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }
            }

        }

        [HttpPost, ActionName("GetRelation")]
        public IHttpActionResult GetRelation()
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetRelative>("USP_GET_Relation").ToList();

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
        #endregion

        #region DocumentUpload

        [HttpPost, ActionName("GetDocumentType")] //For Getting All Document Type
        public IHttpActionResult GetDocumentType()
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<documenttype>("proc_secreterial_docdetails").ToList();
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

        [HttpPost, ActionName("UploadDocuments")] //While Uploading Compliance Documents
        public IHttpActionResult UploadDocuments()
        {
            try
            {
                bool isackrequired = false;
                fileUploadData data = new fileUploadData();
                FormFilePath = ConfigurationManager.AppSettings["SecreterialDocumentPath"];
                string docid = HttpContext.Current.Request.Params["docid"];
                string docname = HttpContext.Current.Request.Params["docname"];
                string docdesc = HttpContext.Current.Request.Params["docdesc"];
                string createdby = HttpContext.Current.Request.Params["createdby"];
                if (!string.IsNullOrEmpty(HttpContext.Current.Request.Params["isackrequired"]))
                {
                    isackrequired = Convert.ToBoolean(HttpContext.Current.Request.Params["isackrequired"]);
                }



                if (!string.IsNullOrEmpty(docid))
                {
                    HttpPostedFile uploadedFile = HttpContext.Current.Request.Files["file"];
                    if (uploadedFile != null)
                    {
                        string FileName = docid + "_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                        string fExtension = Path.GetExtension(uploadedFile.FileName);
                        FormFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/SecreteriateDocuments/");
                        uploadedFile.SaveAs(FormFilePath + FileName + fExtension);
                        data.fileName = FileName;
                        data.FileSize = uploadedFile.ContentLength;
                        data.status = 1;
                        data.statusMessage = "File Uploaded Successfully";

                        var std = new SecreterialDocument
                        {
                            DocTypeID = int.Parse(docid),
                            DocName = docname,
                            DocDescription = docdesc,
                            LastUsed = DateTime.Now,
                            DocFile = FileName + fExtension,
                            IsActive = true,
                            CreatedDate = DateTime.Now,
                            createdby = createdby,
                            status=1, //Not Acknowledged
                            isackrequired=isackrequired
                        };
                        db.SecreterialDocuments.Add(std);
                        db.SaveChanges();

                        var response = new
                        {
                            ID = 1,
                            Message = "Success",
                            ResponseData = "Success",
                        };
                        return Ok(response);
                    }
                    else
                    {
                        return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "File Not Uploaded"));
                    }
                }
                else
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Doc Type Not Found"));
                }
            }
            catch(Exception ex)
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

        [HttpPost, ActionName("EditDocuments")] //While Editing Compliance Documents
        public IHttpActionResult EditDocuments()
        {
            try
            {
                bool isackrequired = false;
                fileUploadData data = new fileUploadData();
                FormFilePath = ConfigurationManager.AppSettings["SecreterialDocumentPath"];
                string docid = HttpContext.Current.Request.Params["docid"];
                string docname = HttpContext.Current.Request.Params["docname"];
                string docdesc = HttpContext.Current.Request.Params["docdesc"];
                string createdby = HttpContext.Current.Request.Params["createdby"];
                string id= HttpContext.Current.Request.Params["id"];
                if (!string.IsNullOrEmpty(HttpContext.Current.Request.Params["isackrequired"]))
                {
                    isackrequired = Convert.ToBoolean(HttpContext.Current.Request.Params["isackrequired"]);
                }

                if (!string.IsNullOrEmpty(id))
                {
                    HttpPostedFile uploadedFile = HttpContext.Current.Request.Files["file"];
                    string FileName = "";
                    string fExtension = "";
                   

                    if (uploadedFile != null)
                    {
                        FileName = docid + "_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                        fExtension = Path.GetExtension(uploadedFile.FileName);
                        FormFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/SecreteriateDocuments/");
                        uploadedFile.SaveAs(FormFilePath + FileName + fExtension);
                        data.fileName = FileName;
                        data.FileSize = uploadedFile.ContentLength;
                        data.status = 1;
                        data.statusMessage = "File Uploaded Successfully";
                    }
                        int uniqueID = int.Parse(id);
                         

                        db.SecreterialDocuments.Where(x => x.DocID == uniqueID).ToList().ForEach(x =>
                                        {
                                            if (!string.IsNullOrEmpty(docid))
                                            {
                                                x.DocTypeID = int.Parse(docid);
                                            }
                                            if (!string.IsNullOrEmpty(docname))
                                            {
                                                x.DocName = docname;
                                            }
                                            if (!string.IsNullOrEmpty(docdesc))
                                            {
                                                x.DocDescription = docdesc;
                                            }
                                            x.LastUsed = DateTime.Now;
                                            if (uploadedFile != null)
                                            {
                                                x.DocFile = FileName + fExtension;
                                            }
                                            x.IsActive = true;
                                            x.modifiedby = createdby;
                                            x.status = 1; //Not Acknowledged
                                            x.ModifiedDate = DateTime.Now;
                                            x.isackrequired = isackrequired;
                                        });
                        db.SaveChanges();

                        var response = new
                        {
                            ID = 1,
                            Message = "Success",
                            ResponseData = "Success",
                        };
                        return Ok(response);
                    
                   
                }
                else
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Doc Type Not Found"));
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

        [HttpPost, ActionName("DeleteDocuments")] //While Deleting Compliance Documents
        public IHttpActionResult DeleteDocuments([FromBody]DeleteDocReq req)
        {
            try
            {

                if (req.ID!=null)
                {

                    db.SecreterialDocuments.Where(x => x.DocID == req.ID).ToList().ForEach(x =>
                    {
                        x.IsActive = false;
                        x.modifiedby = req.TokenNumber;
                        x.status = 1; //Not Acknowledged
                        x.ModifiedDate = DateTime.Now;
                    });
                    db.SaveChanges();

                    var response = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = "Success",
                    };
                    return Ok(response);


                }
                else
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "ID Not Found"));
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

        [HttpPost, ActionName("GetUploadedDocumentDetails")] //For Getting Details of Uploaded Documents
        public IHttpActionResult GetUploadedDocumentDetails([FromBody]getuploaddataReq req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                #region using EF Commented
                //var Result = db.SecreterialDocuments.Where(o => o.DocTypeID == req.doctype && o.IsActive == true);
                #endregion

                var Result = db.Database.SqlQuery<getuploaddataRes>("proc_secreterial_uploadeddocdata @pageStart, @doctype",
                  new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                  new SqlParameter("doctype", ((object)req.docid) ?? DBNull.Value)).ToList();

                //string path = System.Web.Hosting.HostingEnvironment.MapPath("~/SecreteriateDocuments/");

                //Result.ForEach(x => x.url = "/SecreteriateDocuments/" + x.url);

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

        #endregion

        #region EmployeeDocuments
        [HttpPost, ActionName("getEmpData")] //For Getting Details of Employee Master
        public IHttpActionResult getEmpData([FromBody]GetEmpData req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                #region using EF Commented
                //var Result = db.SecreterialDocuments.Where(o => o.DocTypeID == req.doctype && o.IsActive == true);
                #endregion

                var Result = db.Database.SqlQuery<getEmpResponse>("proc_secreterial_getempdata @pageStart, @tokenNumber,@insiderType",
                  new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                  new SqlParameter("tokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                  new SqlParameter("insidertype", ((object)req.InsiderType) ?? DBNull.Value)).ToList();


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

        [HttpPost, ActionName("getEmpDocResponse")] //For Getting Details of Employee Wise Documents
        public IHttpActionResult getEmpDocResponse([FromBody]GetEmpData req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                #region using EF Commented
                //var Result = db.SecreterialDocuments.Where(o => o.DocTypeID == req.doctype && o.IsActive == true);
                #endregion

                var Result = db.Database.SqlQuery<getEmpDocResponse>("proc_secreterial_getDocDetailsEmployeeWise @pageStart, @tokenNumber",
                  new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                  new SqlParameter("tokenNumber", ((object)req.TokenNumber) ?? DBNull.Value)).ToList();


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

        [HttpPost, ActionName("AcknowledgeDocuments")] //Acknowledge Flag
        public IHttpActionResult AcknowledgeDocuments([FromBody]DocAckReq req)
        {
            try
            {

                if (req.ID != null)
                {

                    var parameter = new SqlParameter("@id", SqlDbType.Int);
                    parameter.Value = ((object)req.ID) ?? DBNull.Value;

                    var parameter1 = new SqlParameter("@tokennumber", SqlDbType.VarChar);
                    parameter1.Value = ((object)req.TokenNumber) ?? DBNull.Value;

                    db.Database.Connection.Open();
                    db.Database.ExecuteSqlCommand("exec dbo.proc_secreterial_updateDocAck @id,@tokennumber", parameter, parameter1);

                    var response = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = "Success",
                    };
                    return Ok(response);


                }
                else
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "ID Not Found"));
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
        #endregion

        #region Function
        public class ListtoDataTableConverter
        {
            public DataTable ToDataTable<T>(List<T> items)
            {
                DataTable dataTable = new DataTable(typeof(T).Name);
                PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (PropertyInfo prop in Props)
                {
                    dataTable.Columns.Add(prop.Name);
                }
                foreach (T item in items)
                {
                    var values = new object[Props.Length];

                    for (int i = 0; i < Props.Length; i++)

                    {
                        values[i] = Props[i].GetValue(item, null);
                    }

                    dataTable.Rows.Add(values);
                }
                return dataTable;

            }
        } //Function for Converting List to Datatable C# 
        #endregion

        #region Secreterial Checks

        [AllRolesAuthorization(new int[] { 1,2,3,4,5,6,7,8,9,10,11})]
        [ActionName("getwindowClosure")] //get Window Closure Status against employee
        [HttpPost]
        public HttpResponseMessage getwindowClosure([FromBody]ClosureStatusReq request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    var result = db.Database.SqlQuery<ClosureStatusRes>("proc_secreterial_getWindowClosureStatus @tokenNumber"
                        , new SqlParameter("tokenNumber", ((object)request.TokenNo) ?? DBNull.Value)
                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion


        #region Pre-Clearance

        [HttpPost, ActionName("GetPreClearanceByTokenNo")] //Preclerance details
        public IHttpActionResult GetPreClearanceByTokenNo([FromBody]GetPreClearanceDetailsReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<GetPreClearanceDetailsRes>("proc_secreterial_getSecreterial_PreclearanceByTokenNo  @TokenNumber",
                  new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value)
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



        [HttpPost, ActionName("InsertPreClearanceRequest")] //Preclerance details
        public IHttpActionResult InsertPreClearanceRequest()
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                string fileName="", fExtension="";
                HttpPostedFile uploadedFile = HttpContext.Current.Request.Files["file"];

                string tokenNumber = HttpContext.Current.Request.Params["TokenNumber"];
                string createdBy = HttpContext.Current.Request.Params["CreatedBy"];
                string Remarks = HttpContext.Current.Request.Params["Remarks"];
                string FormCType = HttpContext.Current.Request.Params["FormCType"];
                if (uploadedFile != null)
                {
                    fileName = "Pre_Clearance_"+ tokenNumber + "_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString();
                    fExtension = Path.GetExtension(uploadedFile.FileName);
                    FormFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/SecreteriateDocuments/");
                    uploadedFile.SaveAs(FormFilePath + fileName + fExtension);
                }
                /*else
                {
                   ListResponse = new ListResponse() { ID = 0, ResponseData = "file not found.", Message = "Failed" };
                   return Ok(ListResponse);
                }*/

                var Result = db.Database.SqlQuery<InsertPreClearanceRes>("proc_secreterial_Requestpreclearance  @filename, @tokennumber,@createdby,@type,@FormCType",
                  new SqlParameter("filename", ((object)Convert.ToString(fileName+fExtension)) ?? DBNull.Value),
                   new SqlParameter("tokennumber", ((object)tokenNumber) ?? DBNull.Value),
                    new SqlParameter("createdby", ((object)createdBy) ?? DBNull.Value),
                     new SqlParameter("type", ((object)Remarks) ?? DBNull.Value),
                     new SqlParameter("FormCType", ((object)FormCType) ?? DBNull.Value)
                 ).ToList();


                if (Result != null)
                {
                    
                        ListResponse = new ListResponse()
                        {
                            ID = 1,
                            ResponseData = Result[0].Status,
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

        [HttpPost, ActionName("InsertPreClearanceRequestBySchemes")] //Preclerance details [FromBody]InsertPreClearanceBySchemeReq req
        public IHttpActionResult InsertPreClearanceRequestBySchemes()
        {
            var ListResponse = new ListResponse();
            var action = 0;
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }

                string fileName = "", fExtension = "";
                HttpPostedFile uploadedFile = HttpContext.Current.Request.Files["file"];
                InsertPreClearanceBySchemeReq req = new InsertPreClearanceBySchemeReq();
                var t = (HttpContext.Current.Request.Form["data"]).Replace("\"[", "[").Replace("]\"", "]");
                t = (t).Replace("\\", "").Replace("//", "");
                req = JsonConvert.DeserializeObject<InsertPreClearanceBySchemeReq>(t);
                string tokenNumber = req.TokenNumber;
                string FormCType = req.formCtype;
                if (uploadedFile != null)
                {
                    fileName = "Pre_Clearance_" + tokenNumber + "_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString();
                    fExtension = Path.GetExtension(uploadedFile.FileName);
                    FormFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/SecreteriateDocuments/");
                    uploadedFile.SaveAs(FormFilePath + fileName + fExtension);
                }


                var listVestedOption = new List<VestedOptionsResult_Multi>();
                listVestedOption = req.PreClearanceRequest.OrderByDescending(x => x.AllocationDate).ToList();

                var listSchemes = new List<PreClearance_Schemes_BonusSchemes>();

                Converter c = new Converter();

                foreach (var SchemeItem in listVestedOption)
                {
                    var obj = new PreClearance_Schemes_BonusSchemes()
                    {
                        TokenNumber = req.TokenNumber,
                        SchemeId = SchemeItem.SchemeID,
                        OptionsAllow = SchemeItem.OptionsAllow
                    };
                    listSchemes.Add(obj);

                    var listBonusOptions = new List<BonusOptions_Multi>();
                    listBonusOptions = SchemeItem.BonusOptions.ToList();


                    foreach (var SchemeBonusItem in listBonusOptions)
                    {
                        if (SchemeBonusItem.isBonus == true)
                        {
                            var objB = new PreClearance_Schemes_BonusSchemes()
                            {
                                TokenNumber = req.TokenNumber,
                                SchemeId = SchemeBonusItem.SchemeID,
                                OptionsAllow = SchemeItem.OptionsAllow
                            };
                            listSchemes.Add(objB);
                        }
                    }

                    //listSchemes.Clear();
                }


                var dtSchemes = new SqlParameter("udf_BulkUploadPreClearanceSchemes", SqlDbType.Structured);
                dtSchemes.Value = c.ToDataTable(listSchemes);
                dtSchemes.TypeName = "dbo.BulkUploadPreClearanceSchemes";

                //var para_filename = new SqlParameter("filename", ((object)Convert.ToString(fileName + fExtension)) ?? DBNull.Value);
                //var para_FormCType = new SqlParameter("FormCType", ((object)FormCType) ?? DBNull.Value);

                SqlParameter[] parameters =
               {
                    dtSchemes,
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Input,
                        ParameterName = "filename",
                        Value = ((object)Convert.ToString(fileName + fExtension)) ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Input,
                        ParameterName = "FormCType",
                        Value = ((object)FormCType) ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Input,
                        ParameterName = "appliedfor",
                        Value = ((object)req.appliedfor) ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Input,
                        ParameterName = "relName",
                        Value = ((object)req.relName) ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Input,
                        ParameterName = "relPan",
                        Value = ((object)req.relPan) ?? DBNull.Value
                    }
                };

                var Result = db.Database.SqlQuery<InsertPreClearanceRes>("usp_Secreterial_PreClearanceBySchemes @udf_BulkUploadPreClearanceSchemes,@filename,@FormCType,@appliedfor,@relName,@relPan",
                         parameters
                        ).ToList();

                /*if (Result.Count > 0)
                {
                    action = 1;
                }
                else { action = 0; }

                if (action>0)*/
                if (Result.Count > 0)
                {

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = "Success",
                        Message = "Success"
                    };

                    #region Preclearance Mailer start
                    if (FormCType == "esop")
                    {
                        int tempid = 0;
                        var pa = db.Database.SqlQuery<PreClearanceAlertDetail>("SP_GetPreClearanceAlertDetail @EmpToken, @TransactionId, @StatusId",
                                         new SqlParameter("EmpToken", ((object)req.TokenNumber) ?? DBNull.Value),
                                         new SqlParameter("TransactionId", tempid),
                                         new SqlParameter("StatusId", 1)).FirstOrDefault();

                        if (pa != null && !string.IsNullOrEmpty(pa.EmpID))
                        {
                            AlertResponse alertResponse = new AlertResponse();
                            AlertPreClearanceRequest ap = new AlertPreClearanceRequest();
                            var message = "You have raised preclearance request";
                            notify(message, "PreClearance Submitted", DateTime.Now, pa.ID, 0, false, false);
                            ap.TransactionDate = pa.TransactionDate;
                            ap.TokenNumber = pa.EmpID;
                            ap.Name = pa.EmpName;
                            ap.FromDate = pa.FromDate;
                            ap.ToDate = pa.ToDate;
                            ap.TotalOptionsAllowed = pa.TotalOptionsAllowed;
                            ap.Type = "Preclearance_Req";
                            alertResponse = SendAlertPreClearanceRequest(ap);
                        }
                    }
                    #endregion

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

        [HttpPost, ActionName("GetAllPreClearanceReq")] //Preclerance details Request
        public IHttpActionResult GetAllPreClearanceReq([FromBody]GetAllPreClearanceReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<GetAllPreClearanceDetailsRes>("proc_secreterial_GetAllPreClearanceReq  @PageStart, @TokenNumber,@InsiderType",
                  new SqlParameter("PageStart", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                   new SqlParameter("InsiderType", ((object)req.InsiderType) ?? DBNull.Value)
                   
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

        [HttpPost, ActionName("UpdatePreClearanceRequest")] //Preclerance details
        public IHttpActionResult UpdatePreClearanceRequest([FromBody]UpdatePreClearanceReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<UpdatePreClearanceRes>("proc_secreterial_preclearance_UpdateStatus  @TransctionId, @tokennumber," +
                    "@Status,@Remarks,@FromDate,@ToDate, @UpdatedBy",
                            new SqlParameter("TransctionId", ((object)req.TransactionId) ?? DBNull.Value),
                            new SqlParameter("tokennumber", ((object)req.TokenNumber) ?? DBNull.Value),
                            new SqlParameter("Status", ((object)req.StatusId) ?? DBNull.Value),
                            new SqlParameter("Remarks", ((object)req.Remarks) ?? DBNull.Value),
                            new SqlParameter("FromDate", ((object)req.fromdate) ?? DBNull.Value),
                            new SqlParameter("ToDate", ((object)req.todate) ?? DBNull.Value),
                            new SqlParameter("UpdatedBy", ((object)req.UpdatedBy) ?? "")
                            ).ToList();


                if (Result != null)
                {

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = Result[0].Status,
                        Message = "Success"
                    };

                    #region Preclearance Mailer start for reject

                    var pa = db.Database.SqlQuery<PreClearanceAlertDetail>("SP_GetPreClearanceAlertDetail @EmpToken, @TransactionId, @StatusId",
                                     new SqlParameter("EmpToken", ((object)req.TokenNumber) ?? DBNull.Value),
                                     new SqlParameter("TransactionId", ((object)req.TransactionId) ?? 0),
                                     new SqlParameter("StatusId", (object)req.StatusId ?? 0)).FirstOrDefault();

                    if (pa != null && !string.IsNullOrEmpty(pa.EmpID))
                    {
                        AlertResponse alertResponse = new AlertResponse();
                        AlertPreClearanceRequest ap = new AlertPreClearanceRequest();
                        var message = "Your preclearance request rejected";
                        notify(message, "PreClearance Rejected", DateTime.Now, pa.ID, 0, false, false);
                        ap.TransactionDate = pa.TransactionDate;
                        ap.TokenNumber = pa.EmpID;
                        ap.Name = pa.EmpName;
                        ap.FromDate = pa.FromDate;
                        ap.ToDate = pa.ToDate;
                        ap.TotalOptionsAllowed = pa.TotalOptionsAllowed;
                        ap.Type = req.StatusId == 3 ? "Preclearance_Reject" : "Preclearance_Approve";
                        alertResponse = SendAlertPreClearanceRequest(ap);
                    }

                    #endregion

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


        //
        [HttpPost, ActionName("GetSecreterialPreClearance")] //Preclerance details
        public IHttpActionResult GetSecreterialPreClearance([FromBody]GetSecreterialPreClearanceReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<GetSecreterialPreClearanceRes>("USP_Get_Secreterial_Preclearance  @PageNo,@TokenNumber,@InsiderType,@FormCType,@FromDate,@ToDate",
                  new SqlParameter("PageNo", ((object)req.PageNo) ?? 0),
                  new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                  new SqlParameter("InsiderType", ((object)req.InsiderType) ?? DBNull.Value),
                  new SqlParameter("FormCType", ((object)req.FormCType) ?? DBNull.Value),
                  new SqlParameter("FromDate", ((object)req.FromDate) ?? DBNull.Value),
                  new SqlParameter("ToDate", ((object)req.ToDate) ?? DBNull.Value)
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

        #endregion

        [HttpPost, ActionName("GetSecreterialPreClearanceAll")] //Preclerance details
        public IHttpActionResult GetSecreterialPreClearanceAll([FromBody]GetSecreterialPreClearanceReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<GetSecreterialPreClearanceRes>("USP_Get_Secreterial_Preclearance_All  @PageNo,@TokenNumber,@InsiderType,@FormCType,@FromDate,@ToDate",
                  new SqlParameter("PageNo", ((object)req.PageNo) ?? 0),
                  new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                  new SqlParameter("InsiderType", ((object)req.InsiderType) ?? DBNull.Value),
                  new SqlParameter("FormCType", ((object)req.FormCType) ?? DBNull.Value),
                  new SqlParameter("FromDate", ((object)req.FromDate) ?? DBNull.Value),
                  new SqlParameter("ToDate", ((object)req.ToDate) ?? DBNull.Value)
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

        [HttpPost, ActionName("GetPreClearanceReqAll")] //Preclerance details Request
        public IHttpActionResult GetAllPreClearanceReqAll([FromBody]GetAllPreClearanceReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Failed"));
                }
                var Result = db.Database.SqlQuery<GetAllPreClearanceDetailsRes>("proc_secreterial_GetPreClearanceReq_All  @PageStart, @TokenNumber,@InsiderType,@FromDate,@ToDate",
                  new SqlParameter("PageStart", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                   new SqlParameter("InsiderType", ((object)req.InsiderType) ?? DBNull.Value),
                   new SqlParameter("FromDate", ((object)req.FromDate) ?? DBNull.Value),
                   new SqlParameter("ToDate", ((object)req.ToDate) ?? DBNull.Value)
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
    }



}