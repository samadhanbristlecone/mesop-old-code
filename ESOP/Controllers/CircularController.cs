using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ESOP.Models;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Reflection;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using static ESOP.Helper.Alerts;
using ESOP.Helper;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 5,8,9,10 })]
    public class CircularController : ApiController
    {
       
        esopdbEntities db = new esopdbEntities();

        [HttpPost, ActionName("GetDocuments")]
        public IHttpActionResult GetDocuments()
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.DocumentMasters.Where(a => a.IsActive == true).ToList();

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


        [HttpPost, ActionName("SelectCircular")]
        public IHttpActionResult SelectCircular([FromBody]GetTypeID req)
        {         
             List<SelectCircular> cirR= new List<SelectCircular>();            
           
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }              
                
                   var Result = db.Database.SqlQuery<SelectCircular>("USP_getCircular @CircularID",
                   new SqlParameter("CircularID", ((object)req.CircularID) ?? DBNull.Value)).ToList();

                if (Result != null)
                {
                    cirR = Result.AsEnumerable().Distinct().Select(e =>
             new SelectCircular
             { DocID = e.DocID, DocName = e.DocName, DocFile = e.DocFile, DocDescription = e.DocDescription, CreatedDate = e.CreatedDate                
             }).ToList();

              
            }

                return Ok(cirR);

        }

        [HttpPost, ActionName("SelectEmployee")]
        public IHttpActionResult SelectEmployee([FromBody]GetEmpData req)
        {
            var ListsResponse = new ListsResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListsResponse());

                }

                var Result = db.Database.SqlQuery<SelectEmpDataResp>("USP_secreterial_getemployeedata @pageStart, @tokenNumber, @insiderType",
                   new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("tokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                   new SqlParameter("insiderType", ((object)req.InsiderType) ?? DBNull.Value)).ToList();

                if (Result != null)
                {

                    ListsResponse = new ListsResponse()
                    {
                        ID = 1,
                        ResponseData = Result,
                        Message = "Success"
                    };
                    return Ok(ListsResponse);
                }
                else
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(ListsResponse);
                }

            }

            catch (Exception ex)
            {
                ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListsResponse());

            }
        }

        [ActionName("InsertEmployeeCircular")]
        [HttpPost]
        public IHttpActionResult InsertEmployeeCircular([FromBody]CircularRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    DataTable dtMain = new DataTable();
                    if (request.checkAll == false)
                    {
                        DataTable dtr = new DataTable();
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        dtMain.Columns.Add("DocID", typeof(int));
                        // dtMain.Columns.Add("DocType", typeof(string));
                        dtMain.Columns.Add("CircularName", typeof(string));
                        dtMain.Columns.Add("CreatedDate", typeof(DateTime));
                        dtMain.Columns.Add("Description", typeof(string));
                        dtMain.Columns.Add("Status", typeof(Boolean));
                        dtMain.Columns.Add("empid", typeof(string));
                        dtMain.Columns.Add("employeename", typeof(string));
                        dtMain.Columns.Add("EmailID", typeof(string));
                        dtMain.Columns.Add("IsActive", typeof(Boolean));
                        dtMain.Columns.Add("CreatedBy", typeof(string));
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dtMain.Rows.Add(
                                request.DocID != null ? request.DocID.DocID : null, request.CircularName, DateTime.Now,
                                request.DocID != null ? request.DocID.DocDescription : null, 0
                                , dt.Rows[i]["empid"], dt.Rows[i]["employeename"], dt.Rows[i]["EmailID"], 1, request.UserName
                            );
                        }
                    }
                    else
                    {
                        DataTable dtr = new DataTable();
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        dtMain.Columns.Add("DocID", typeof(int));
                        dtMain.Columns.Add("CircularName", typeof(string));
                        dtMain.Columns.Add("CreatedDate", typeof(DateTime));
                        dtMain.Columns.Add("Description", typeof(string));
                        dtMain.Columns.Add("Status", typeof(Boolean));
                        dtMain.Columns.Add("empid", typeof(string));
                        dtMain.Columns.Add("employeename", typeof(string));
                        dtMain.Columns.Add("EmailID", typeof(string));
                        dtMain.Columns.Add("IsActive", typeof(Boolean));
                        dtMain.Columns.Add("CreatedBy", typeof(string));

                        var Result = db.Database.SqlQuery<GetEmpDataResp>("proc_secreterial_getemployeedata @pageStart, @tokenNumber, @insiderType",
                                     new SqlParameter("pageStart", DBNull.Value),
                                     new SqlParameter("tokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                                     new SqlParameter("insiderType", ((object)request.InsiderType) ?? DBNull.Value)).ToList();

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            var Filter = Result.Where(x => x.empid == Convert.ToString(dt.Rows[i]["empid"])).FirstOrDefault();
                            Result.Remove(Filter);
                        }
                        DataTable dtInsert = converter.ToDataTable(Result);

                        for (int i = 0; i < dtInsert.Rows.Count; i++)
                        {
                            dtMain.Rows.Add(
                               request.DocID != null ? request.DocID.DocID : null, request.CircularName, DateTime.Now,
                                request.DocID != null ? request.DocID.DocDescription : null, 0
                                , dtInsert.Rows[i]["empid"], dtInsert.Rows[i]["employeename"], dtInsert.Rows[i]["email"], 1, request.UserName
                           );
                        }
                    }

                    db.Database.CommandTimeout = 3 * 60;

                    var parameter = new SqlParameter("@Product", SqlDbType.Structured);
                    parameter.TypeName = "dbo.SecreterialCirculartype";
                    parameter.Value = dtMain;

                    var parameter1 = new SqlParameter("@AckStatus", SqlDbType.Bit);
                    parameter1.Value = ((object)request.AckStatus) ?? DBNull.Value;

                    db.Database.Connection.Open();
                    db.Database.ExecuteSqlCommand("exec USP_Circular_InsertDetails @Product,@AckStatus", parameter, parameter1);

                    #region Trigger mail for code of conduct
                    if (request.Doctype == 3)
                    {
                        for (int i = 0; i < dtMain.Rows.Count; i++)
                        {
                            AlertResponse alertResponse = new AlertResponse();
                            var empid = dtMain.Rows[i]["empid"].ToString();
                            var empname = dtMain.Rows[i]["employeename"].ToString();
                            var id = db.EmployeeMasters.Where(x => x.EmpID == empid).FirstOrDefault().Id;
                            var message = "Code of conduct agreement : " + empid + "-" + empname;
                            notify(message, "Code of conduct", DateTime.Now, id, 0, false, false);
                            alertResponse = SendDefaultAlert(empid, "CodeOfConduct");
                        }
                    }
                    #endregion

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

        private void notify(string notifi, string type, DateTime specficDate, int forUser, int forRole, bool forAll, bool IsViewed)
        {
            using (var db = new esopdbEntities())
            {
                var notification = db.Database.ExecuteSqlCommand("sp_Notification @Notification,@Type,@ForSpecficDate,@ForUser,@ForRole,@ForAll,@IsViewed",
                         new SqlParameter("Notification", notifi),
                         new SqlParameter("Type", type),
                         new SqlParameter("ForSpecficDate", specficDate),
                         new SqlParameter("ForUser", forUser),
                         new SqlParameter("ForRole", forRole),
                         new SqlParameter("ForAll", forAll),
                         new SqlParameter("IsViewed", IsViewed));
            }
        }

        [ActionName("EditEmployeeCircular")]
        [HttpPost]
        public IHttpActionResult EditEmployeeCircular([FromBody]CircularRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    DataTable dtMain = new DataTable();
                    if (request.checkAll == false)
                    {
                        DataTable dtr = new DataTable();
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        dtMain.Columns.Add("DocID", typeof(int));
                        // dtMain.Columns.Add("DocType", typeof(string));
                        dtMain.Columns.Add("CircularName", typeof(string));
                        dtMain.Columns.Add("CreatedDate", typeof(DateTime));
                        dtMain.Columns.Add("Description", typeof(string));
                        dtMain.Columns.Add("Status", typeof(Boolean));
                        dtMain.Columns.Add("EmpToken", typeof(string));
                        dtMain.Columns.Add("EmpName", typeof(string));
                        dtMain.Columns.Add("EmpEmail", typeof(string));
                        dtMain.Columns.Add("IsActive", typeof(Boolean));
                        dtMain.Columns.Add("CreatedBy", typeof(int));
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dtMain.Rows.Add(
                                request.DocID != null ? request.DocID.DocID : null, request.DocID != null ? request.DocID.DocFile : "NA",DateTime.Now,
                                request.DocID != null ? request.DocID.DocDescription : null, 0
                                , dt.Rows[i]["empid"], dt.Rows[i]["employeename"], dt.Rows[i]["email"], 1, request.UserName
                            );
                        }
                    }
                    else
                    {
                        DataTable dtr = new DataTable();
                        ListtoDataTableConverter converter = new ListtoDataTableConverter();
                        DataTable dt = converter.ToDataTable(request.Emp);
                        dtMain.Columns.Add("DocID", typeof(int));
                        dtMain.Columns.Add("CircularName", typeof(string));
                        dtMain.Columns.Add("CreatedDate", typeof(DateTime));
                        dtMain.Columns.Add("Description", typeof(string));
                        dtMain.Columns.Add("Status", typeof(Boolean));
                        dtMain.Columns.Add("EmpToken", typeof(string));
                        dtMain.Columns.Add("EmpName", typeof(string));
                        dtMain.Columns.Add("EmpEmail", typeof(string));
                        dtMain.Columns.Add("IsActive", typeof(Boolean));
                        dtMain.Columns.Add("CreatedBy", typeof(int));

                        var Result = db.Database.SqlQuery<GetEmpDataResp>("proc_secreterial_getemployeedata @pageStart, @tokenNumber, @insiderType",
                                     new SqlParameter("pageStart", DBNull.Value),
                                     new SqlParameter("tokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                                     new SqlParameter("insiderType", ((object)request.InsiderType) ?? DBNull.Value)).ToList();

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            var Filter = Result.Where(x => x.empid == Convert.ToString(dt.Rows[i]["empid"])).FirstOrDefault();
                            Result.Remove(Filter);
                        }
                        DataTable dtInsert = converter.ToDataTable(Result);

                        for (int i = 0; i < dtInsert.Rows.Count; i++)
                        {
                            dtMain.Rows.Add(
                                request.DocID != null ? request.DocID.DocID : null, request.DocID != null ? request.DocID.DocFile : "NA",  DateTime.Now,
                                request.DocID != null ? request.DocID.DocDescription : null, 0
                                , dtInsert.Rows[i]["empid"], dtInsert.Rows[i]["employeename"], dtInsert.Rows[i]["email"], 1, request.UserName
                            );
                        }
                    }

                    db.Database.CommandTimeout = 3 * 60;

                    var parameter = new SqlParameter("@Product", SqlDbType.Structured);
                    parameter.TypeName = "dbo.SecreterialCirculartype";
                    parameter.Value = dtMain;
                    var parameter1 = new SqlParameter("@DocId", SqlDbType.Int);
                    parameter1.Value = request.DocID.DocID;
                    var parameter2 = new SqlParameter("@AckStatus", SqlDbType.Bit);
                    parameter2.Value = ((object)request.AckStatus) ?? DBNull.Value;

                    db.Database.Connection.Open();
                    db.Database.ExecuteSqlCommand("exec proc_secreterial_EditCircular @Product, @DocId, @AckStatus", parameter, parameter1, parameter2);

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

        [HttpPost, ActionName("SelectedEmployeeByDocId")]
        public IHttpActionResult SelectedEmployeeByDocId([FromBody]EditCirculareRequest req)
        {
            var ListsResponse = new ListsResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListsResponse());

                }

                //var Result = db.Database.SqlQuery<SelectedCircularEmp>("proc_secreterial_getemployeebyDocId @pageStart,@DocId",
                //   new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                //   new SqlParameter("DocId", ((object)req.DocId) ?? DBNull.Value)).ToList();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[proc_secreterial_getemployeebyDocId]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@pageStart";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = req.PageNo;

                DbParameter param1 = command.CreateParameter();
                param1.ParameterName = "@DocId";
                param1.DbType = DbType.Int32;
                param1.Direction = ParameterDirection.Input;
                param1.Value = ((object)req.DocId) ?? DBNull.Value;

                DbParameter param2 = command.CreateParameter();
                param2.ParameterName = "@TokenNumber";
                param2.DbType = DbType.String;
                param2.Direction = ParameterDirection.Input;
                param2.Value = ((object)req.TokenNumber) ?? DBNull.Value;

                DbParameter param3 = command.CreateParameter();
                param3.ParameterName = "@InsiderType";
                param3.DbType = DbType.String;
                param3.Direction = ParameterDirection.Input;
                param3.Value = ((object)req.InsiderType) ?? DBNull.Value;

                DbParameter param4 = command.CreateParameter();
                param4.ParameterName = "@CreatedDate";
                param4.DbType = DbType.DateTime;
                param4.Direction = ParameterDirection.Input;
                param4.Value = ((object)req.CreatedDate) ?? DBNull.Value;

                command.Parameters.Add(param);
                command.Parameters.Add(param1);
                command.Parameters.Add(param2);
                command.Parameters.Add(param3);
                command.Parameters.Add(param4);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                var allEmps = new List<AllEmp>();
                allEmps = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<AllEmp>(reader).ToList();
                reader.NextResult();

                var selectedEmp = new List<SelectedCircularEmp>();
                selectedEmp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<SelectedCircularEmp>(reader).ToList();

                var editResponses = new GetCircularEditResponse();
                editResponses.All = allEmps;
                editResponses.Selected = selectedEmp;
                editResponses.DocID = selectedEmp.FirstOrDefault().docid;
                editResponses.DocTypeID = selectedEmp.FirstOrDefault().doctypeid;
                editResponses.AckStatus = selectedEmp.FirstOrDefault().isAcknoweldgeAble;
                ListsResponse = new ListsResponse()
                {
                    ID = 1,
                    ResponseData = editResponses,
                    Message = "Success"
                };
                return Ok(ListsResponse);


            }

            catch (Exception ex)
            {
                ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListsResponse());

            }
        }

        [HttpPost, ActionName("GetCircularByEmpId")]
        public IHttpActionResult GetCircularByEmpId([FromBody]GetCircularByEmpId req)
        {
            var ListsResponse = new ListsResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListsResponse());

                }
                var Result = db.Database.SqlQuery<GetCircularDetailsByEmp>("proc_secreterial_GetCircularByEmpId @pageStart, @TokenNumber",
                   new SqlParameter("pageStart", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value)).ToList();

                if (Result != null)
                {
                    if (Result.Count==0)
                    {
                        ListsResponse = new ListsResponse()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "Data not found"
                        };
                    }
                    else
                    {
                        ListsResponse = new ListsResponse()
                        {
                            ID = 1,
                            ResponseData = Result,
                            Message = "Success"
                        };
                    }
                    return Ok(ListsResponse);
                }
                else
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(ListsResponse);
                }


            }

            catch (Exception ex)
            {
                ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListsResponse());

            }
        }

        [HttpPost, ActionName("UpdateAckStatusByEmpId")]
        public IHttpActionResult UpdateAckStatusByEmpId([FromBody]UpdateAckStatusReq req)
        {
            var ListsResponse = new ListsResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListsResponse());

                }
                var Result = db.Database.SqlQuery<string>("proc_secreterial_UpdateAckStatus @TokenNumber, @DocId",
                   new SqlParameter("TokenNumber", ((object)req.TokenNumber) ?? DBNull.Value),
                   new SqlParameter("DocId", ((object)req.DocId) ?? DBNull.Value)).ToList();

                if (Result != null)
                {

                    ListsResponse = new ListsResponse()
                    {
                        ID = 1,
                        ResponseData = "Successfully updated.",
                        Message = "Success"
                    };
                    return Ok(ListsResponse);
                }
                else
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(ListsResponse);
                }


            }

            catch (Exception ex)
            {
                ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListsResponse());

            }
        }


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

        }

        [HttpPost, ActionName("GetCircularData")]
        public IHttpActionResult GetCircularData([FromBody]GetCircularData req)
        {
            var ListsResponse = new ListsResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListsResponse());

                }

                var Result = db.Database.SqlQuery<GetCircularDataResp>("USP_GetCircularData @PageNo,@CircularID,@FromDate,@ToDate",
                   new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("CircularID", ((object)req.CircularID) ?? DBNull.Value),
                   new SqlParameter("FromDate", ((object)req.FromDate) ?? DBNull.Value),
                   new SqlParameter("ToDate", ((object)req.ToDate) ?? DBNull.Value)
                   ).ToList();

                if (Result != null)
                {

                    ListsResponse = new ListsResponse()
                    {
                        ID = 1,
                        ResponseData = Result,
                        Message = "Success"
                    };
                    return Ok(ListsResponse);
                }
                else
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(ListsResponse);
                }

            }

            catch (Exception ex)
            {
                ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListsResponse());

            }
        }

        [HttpPost, ActionName("GetCircularHistory")]
        public IHttpActionResult GetCircularHistory([FromBody]GetCircularHist req)
        {
            var ListsResponse = new ListsResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListsResponse());

                }

                var Result = db.Database.SqlQuery<GetCircularHistResp>("USP_GetCircularHistory @PageNo,@CircularID,@CircularName, @CreatedDate, @Status",
                   new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                   new SqlParameter("CircularID", ((object)req.CircularID) ?? DBNull.Value),
                   new SqlParameter("CircularName", ((object)req.CircularName) ?? DBNull.Value),
                   new SqlParameter("CreatedDate", ((object)req.CreatedDate) ?? DBNull.Value),
                   new SqlParameter("Status", ((object)req.Status) ?? DBNull.Value)
                   ).ToList();

                if (Result != null)
                {

                    ListsResponse = new ListsResponse()
                    {
                        ID = 1,
                        ResponseData = Result,
                        Message = "Success"
                    };
                    return Ok(ListsResponse);
                }
                else
                {
                    ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(ListsResponse);
                }

            }

            catch (Exception ex)
            {
                ListsResponse = new ListsResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListsResponse());

            }
        }

        //[HttpPost, ActionName("EmpAcknowlegdement")]
        //public IHttpActionResult EmpAcknowlegdement(EmpAck req)
        //{
        //    string response = string.Empty;
        //    var ListResponse = new ListResponse();
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        try
        //        {
        //            var d = db.SecreterialCirculars.Where(e => e.CircularID == req.CircularID && e.EmpToken==req.TokenNo).SingleOrDefault();
        //            if (d != null)
        //            {
        //                d.Status = true;
        //                db.SaveChanges();
        //            }
        //            ListResponse = new ListResponse()
        //            {
        //                ID = 1,
        //                ResponseData = null,
        //                Message = "Success"
        //            };
        //            return Ok(ListResponse);
        //        }

        //        catch (Exception ex)
        //        {
        //            ListResponse = new ListResponse()
        //            {
        //                ID = 0,
        //                ResponseData = null,
        //                Message = "Failed"
        //            };
        //            return Content(HttpStatusCode.InternalServerError, ListResponse);
        //        }
        //    }

        //}



        
    }
}