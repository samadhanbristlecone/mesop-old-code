using ESOP;
using IPOINTS.Models;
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
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using static IPOINTS.Models.IdeaModels;

namespace IPOINTS.Controllers
{

    //[RoutePrefix("api/Idea")]
    public class IdeaController : ApiController
    {
        // GET: Idea
        //IPointsEntities db = new IPointsEntities();
        esopdbEntities db = new esopdbEntities();

        #region Login
        [HttpPost, ActionName("Login")]
        public IHttpActionResult Login([FromBody]GetLoginCred req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }
                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[USP_GET_Login]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new SqlParameter("MobileNo", req.MobileNo));
                command.Parameters.Add(new SqlParameter("OTP", req.OTP));

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                List<LoginData> Log = new List<LoginData>();
                Log = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<LoginData>(reader).ToList();

                reader.NextResult();

                List<LoginData1> Log1 = new List<LoginData1>();
                Log1 = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<LoginData1>(reader).ToList();

                LoginModel m = new LoginModel();
                m.loginData = Log.FirstOrDefault();
                m.loginData1 = Log1.FirstOrDefault();
                //var Result = db.Database.SqlQuery<LoginData>("USP_GET_Login @MobileNo, @OTP",
                //    new SqlParameter("MobileNo", req.MobileNo),
                //    new SqlParameter("OTP", req.OTP)).FirstOrDefault();

                if (m != null)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = m,
                        Message = "Success"
                    };
                    return Ok(ListResponse);
                }
                else
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Data not found" }; return Ok(new ListResponse());
                }

            }

            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        #region RejectIdea Module
        [HttpPost, ActionName("RejectIdeaByID")]
        public IHttpActionResult RejectIdeaByID([FromBody]RejectIdea req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }
                var EmpID = new SqlParameter { ParameterName = "EmpID", Value = req.EmpID };
                var IdeaID = new SqlParameter { ParameterName = "IdeaID", Value = req.IdeaID };
                var Reason = new SqlParameter { ParameterName = "Reason", Value = req.Reason };
                var Status = new SqlParameter { ParameterName = "Status", Value = req.Status };
                var TLID = new SqlParameter { ParameterName = "TLID", Value = req.TLID };

                db.Database.ExecuteSqlCommand("USP_REJECT_IDEA @EmpID, @IdeaID, @Reason, @Status, @TLID", EmpID, IdeaID, Reason, Status, TLID);
                ListResponse = new ListResponse()
                {
                    ID = 1,
                    ResponseData = 1,
                    Message = "Success"
                };
                return Ok(ListResponse);


            }

            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion


        #region GetIdeaList
        [HttpPost, ActionName("GetIdeaList")]
        public IHttpActionResult GetIdeaList([FromBody]InsertPage req)
        {

            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetIdeasList>("USP_GET_IdeaList @TLID",
                    new SqlParameter("TLID", req.TLID)).ToList();


                if (Result != null)
                {
                    int iPageSize = 10;
                    var paged = Result.OrderByDescending(x => x.Date).Skip((int.Parse(req.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = paged,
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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        #region GetIdeasByEmpTokenNo Module
        [HttpPost, ActionName("GetIdeasByEmpTokenNo")]
        public IHttpActionResult GetIdeasByEmpTokenNo([FromBody]GetIdeasReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<IdeasData>("USP_GET_IDEA @EmpTokenNo",
                    new SqlParameter("EmpTokenNo", req.EmpTokenNo)).ToList();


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
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Data not found" }; return Ok(new ListResponse());
                }

            }

            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        //#region InsertIdeas Module
        //[HttpPost, ActionName("InsertIdeas")]
        //public IHttpActionResult InsertIdeas()
        //{
        //    var ListResponse = new ListResponse();
        //    try
        //    {

        //        IdeaReq req = JsonConvert.DeserializeObject<IdeaReq>(HttpContext.Current.Request.Params["reqjson"]);
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }

        //        var IdeaDescription = new SqlParameter { ParameterName = "IdeaDescription", Value = req.IdeaDescription };
        //        var StatusID = new SqlParameter { ParameterName = "StatusID", Value = req.StatusID };
        //        var EmpTokenNo = new SqlParameter { ParameterName = "EmpTokenNo", Value = req.EmpTokenNo };
        //        var Approver = new SqlParameter { ParameterName = "Approver", Value = req.Approver };

        //        SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
        //        returnCode.Direction = ParameterDirection.Output;
        //        db.Database.ExecuteSqlCommand("USP_INSERT_IDEA @IdeaDescription,@StatusID,@EmpTokenNo,@Approver,@Output out", IdeaDescription, StatusID, EmpTokenNo, Approver, returnCode);
        //        var Result = (int)returnCode.Value;

        //        db.Database.SqlQuery<InsertDocumentsModel>("USP_INSERT_Documents @IdeaID,@DocumentPath",
        //                        new SqlParameter("IdeaID", Result),
        //                      new SqlParameter("DocumentPath", req.IMG)
        //                       ).ToList();


        //        //IdeaReq reqjson = JsonConvert.DeserializeObject<IdeaReq>(HttpContext.Current.Request.Params["reqjson"]);


        //        //if (HttpContext.Current.Request.Files.Count > 0)
        //        //{
        //        //    string parentDirectory = ConfigurationManager.AppSettings["Ideas"];
        //        //    if (!Directory.Exists(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory)))
        //        //    {
        //        //        Directory.CreateDirectory(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory));
        //        //    }
        //        //    foreach (string key in HttpContext.Current.Request.Files)
        //        //    {
        //        //        HttpPostedFile f = HttpContext.Current.Request.Files[key];
        //        //        string FileName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
        //        //        var FileExtension = Path.GetExtension(f.FileName).Substring(1);
        //        //        var Fname = FileName + "." + FileExtension;
        //        //        f.SaveAs(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory + "/") + Fname);
        //        //        req.DocumentsPath = ConfigurationManager.AppSettings["Ideas"] + "/" + parentDirectory + "/" + Fname;

        //        //        db.Database.SqlQuery<InsertDocumentsModel>("USP_INSERT_Documents @IdeaID,@DocumentPath",
        //        //                new SqlParameter("IdeaID", Result),
        //        //              new SqlParameter("DocumentPath", req.DocumentsPath)
        //        //               ).ToList();



        //        //    }
        //        //}

        //        if (Result != 0)
        //        {
        //            ListResponse = new ListResponse()
        //            {
        //                ID = 1,
        //                ResponseData = null,
        //                Message = "Success"
        //            };
        //            return Ok(ListResponse);

        //        }
        //        else
        //        {
        //            ListResponse = new ListResponse()
        //            {
        //                ID = 0,
        //                ResponseData = null,
        //                Message = "Failed"
        //            };
        //            return Ok(ListResponse);
        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

        //    }
        //}

        //#endregion

        #region Insert Idea
        [HttpPost, ActionName("InsertIdeas")]
        public IHttpActionResult InsertIdeas()
        {
            var ListResponse = new ListResponse();
            try
            {
                IdeaReq req = JsonConvert.DeserializeObject<IdeaReq>(HttpContext.Current.Request.Params["reqjson"]);
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var IdeaDescription = new SqlParameter { ParameterName = "IdeaDescription", Value = req.IdeaDescription };
                var StatusID = new SqlParameter { ParameterName = "StatusID", Value = req.StatusID };
                var EmpTokenNo = new SqlParameter { ParameterName = "EmpTokenNo", Value = req.EmpTokenNo };
                var Approver = new SqlParameter { ParameterName = "Approver", Value = req.Approver };
                var ModifyIdeaId = new SqlParameter { ParameterName = "ModifyIdeaId", Value = req.ModifyIdeaId };


                //var IMG = new SqlParameter { ParameterName = "IMG", Value = req.IMG };
                SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                SqlParameter returnCode1 = new SqlParameter("@IdeaCreator", SqlDbType.Int, 200);

                returnCode.Direction = ParameterDirection.Output;
                returnCode1.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("USP_INSERT_IDEA @IdeaDescription,@StatusID,@EmpTokenNo,@Approver,@ModifyIdeaId, @Output out,@IdeaCreator out", IdeaDescription, StatusID, EmpTokenNo, Approver, ModifyIdeaId, returnCode, returnCode1);
                var Result = (int)returnCode.Value;
                var IdeaCreator = (int)returnCode1.Value;

                if (IdeaCreator == 2 && req.ModifyIdeaId == 0)
                {
                    var Result1 = db.Database.SqlQuery<GetIntValidator>("UpdateCategory @CategoryId,@ideaId,@Column1,@Column2,@Column3,@Column4",
                    new SqlParameter("CategoryId", req.CategoryId),
                    new SqlParameter("ideaId", Result),
                    new SqlParameter("Column1", req.Column1),
                    new SqlParameter("Column2", req.Column2),
                    new SqlParameter("Column3", req.Column3),
                    new SqlParameter("Column4", req.Column4)
                    ).ToList();

                }


                if (HttpContext.Current.Request.Files.Count > 0)
                {
                    
                    string parentDirectory = ConfigurationManager.AppSettings["IdeasDocuments"];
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

                        // req.DocumentsPath = ConfigurationManager.AppSettings["IdeasDocuments"] + "/" + parentDirectory + "/" + Fname;
                        req.DocumentsPath = Fname;

                        db.Database.SqlQuery<InsertDocumentsModel>("USP_INSERT_Documents @IdeaID,@DocumentPath",
                                new SqlParameter("IdeaID", Result),
                              new SqlParameter("DocumentPath", req.DocumentsPath)
                               ).ToList();



                    }
                }


                if (Result != 0)
                {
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
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }
        #endregion


        #region GetEmpProfileByEmpId Module

        [HttpPost, ActionName("GetEmpProfileByEmpId")]
        public IHttpActionResult GetEmpProfileByEmpId([FromBody]GetEmpProfileReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<EmployeeProfileData>("USP_GET_EMPLOYEEPROFILE @EmpID",
                    new SqlParameter("EmpID", req.EmpID)).ToList();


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
                ListResponse = new ListResponse()
                { ID = 0, ResponseData = null, Message = ex.Message };
                return Ok(new ListResponse());

            }
        }

        #endregion
        /*
        #region GetIdeasByStatus
        [HttpPost, ActionName("GetIdeasByStatus")]
        public IHttpActionResult GetIdeasByStatus([FromBody]GetIdeasStatusReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetIdeasByStatus>("GetWMTLDashboardList @StatusID,@EmpID",
                    new SqlParameter("StatusID", req.StatusID),
                     new SqlParameter("EmpID", req.EmpID)).OrderByDescending(c => c.IdeaID).ToList();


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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());


            }
        }

        #endregion
        */
        #region GetIdeas
        [HttpPost, ActionName("GetIdeas")]
        public IHttpActionResult GetIdeas([FromBody]GetIdeasRequ req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }


                //var StatusID = new SqlParameter { ParameterName = "StatusID", Value = req.StatusID != null ? req.StatusID : (object)DBNull.Value };
                //var EmpTokenNo = new SqlParameter { ParameterName = "EmpTokenNo", Value = req.EmpTokenNo != null ? req.EmpTokenNo : (object)DBNull.Value };

                var EmpTokenNo = new SqlParameter { ParameterName = "EmpTokenNo", Value = req.EmpTokenNo };
                var StatusID = new SqlParameter { ParameterName = "StatusID", Value = req.StatusID };



                var Result = db.Database.SqlQuery<GetIdeas>("USP_GET_IDEA @EmpTokenNo,@StatusID",
                    new SqlParameter("EmpTokenNo", req.EmpTokenNo),
                    new SqlParameter("StatusID", req.StatusID)).ToList();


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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());


            }
        }

        #endregion

        #region GetAllIdeaList
        [HttpPost, ActionName("GetAllIdeaList")]
        public IHttpActionResult GetAllIdeaList()
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetIdeasByStatus>("USP_GET_AllIdeaList").ToList();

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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        #region GetWorkerDashboardCount
        [HttpPost, ActionName("GetWorkerDashboardCount")]
        public IHttpActionResult GetWorkerDashboardCount([FromBody]GetWorkerDashboardCountReq req)
        {

            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetWorkerDashboardCount>("GetWMTLDashboardCount  @EmpID",
                    new SqlParameter("EmpID", req.EmpTokenNo)).ToList();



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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        #region GetAllTeamMember
        [HttpPost, ActionName("GetAllTeamMember")]
        public IHttpActionResult GetAllTeamMember([FromBody]GetAllTeamMemberReq req)
        {

            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }


                ///var TeamID = new SqlParameter { ParameterName = "TeamID", Value = req.TeamID };
                ///var TeamID = new SqlParameter { ParameterName = "TeamID", Value = req.TeamID };
                //if (req.TeamID == null)
                //{
                //  TeamID =;
                //}

                //var Result = db.Database.SqlQuery<GetAllTeamMember>("USP_GET_AllTeamMembers @TeamID",
                //    new SqlParameter("TeamID", req.TeamID)).ToList();



                var TeamID = new SqlParameter { ParameterName = "TeamID", Value = req.TeamID };
                var EmpID = new SqlParameter { ParameterName = "EmpID", Value = req.EmpID };
                var Result = db.Database.SqlQuery<GetAllTeamMember>("USP_GET_AllTeamMembersData @TeamID,@EmpID",
                    new SqlParameter("TeamID", Convert.ToInt32(req.TeamID)),
                    new SqlParameter("EmpID", Convert.ToInt32(req.EmpID))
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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        #region InsertTeamMember 
        [HttpPost, ActionName("InsertTeamMember")]
        public IHttpActionResult InsertTeamMember([FromBody]InsertTeam req)
        {
            var ListResponse = new ListResponse();

            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var TeamName = new SqlParameter { ParameterName = "TeamName", Value = req.TeamName };
                var CreatedBy = new SqlParameter { ParameterName = "CreatedBy", Value = req.CreatedBy };

                SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                returnCode.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("USP_InsertTeamMember @TeamName,@CreatedBy,@Output out", TeamName, CreatedBy, returnCode);
                var Result = (int)returnCode.Value;
                if (Result != 0)
                {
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
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }
        #endregion

        [HttpPost, ActionName("UpdateIdeas")]
        public IHttpActionResult UpdateIdeas([FromBody]UpdateIdeaReq req)
        {
            var ListResponse = new ListResponse();
            try
            {

                //IdeaReq req = JsonConvert.DeserializeObject<IdeaReq>(HttpContext.Current.Request.Params["reqjson"]);
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                if (req.Flag == "TS")
                {
                    req.IdeaDescription = "";



                }
                else if (req.Flag == "TD")
                {
                    req.StatusID = "";

                }



                var output = 0;

                foreach (var i in req.IdeaId)
                {
                    var Result = db.Database.SqlQuery<UpdateIdeaReq>("USP_UPDATE_IDEASTATUS @IdeaID,@StatusID,@Flag,@IdeaDescription,@EmpId,@ExtValidatorId,@RejectRemark",
                                     new SqlParameter("IdeaID", i.IdeaID),
                                     new SqlParameter("StatusID", req.StatusID),
                                     new SqlParameter("Flag", req.Flag),
                                     new SqlParameter("IdeaDescription", req.IdeaDescription),
                                     new SqlParameter("EmpId", req.EmpId),
                                     new SqlParameter("ExtValidatorId", req.ExtValidatorId),
                                     new SqlParameter("RejectRemark", req.RejectRemark)
                                ).ToList();

                    if (Result != null)
                    {
                        output = 1;
                    }

                }




                if (output != 0)
                {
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

            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }


        #region UpdateCategories Module
        [HttpPost, ActionName("UpdateCategories")]
        public IHttpActionResult UpdateCategories([FromBody]UpdateCategories req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }


                var Result = db.Database.SqlQuery<GetIntValidator>("UpdateCategory @CategoryId,@ideaId,@Column1,@Column2,@Column3,@Column4",
                    new SqlParameter("CategoryId", req.CategoryId),
                    new SqlParameter("ideaId", req.ideaId),
                    new SqlParameter("Column1", req.Column1),
                    new SqlParameter("Column2", req.Column2),
                    new SqlParameter("Column3", req.Column3),
                    new SqlParameter("Column4", req.Column4)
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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion


        #region GetIdeasByStatus
        [HttpPost, ActionName("GetIdeasByStatus")]
        public IHttpActionResult GetIdeasByStatus([FromBody]GetIdeasStatusReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }



                if (req.Descript == null)
                {
                    req.Descript = "";
                }

                if (req.DashboardCount == null)
                {
                    req.DashboardCount = "";
                }

                var Result = db.Database.SqlQuery<GetIdeasByStatus>("GetWMTLDashboardList @StatusID,@EmpID,@PageNo,@Fromdate,@Todate,@Category,@DashboardCount,@Descript",
                    new SqlParameter("StatusID", req.StatusID),
                     new SqlParameter("EmpID", req.EmpID),
                     new SqlParameter("PageNo", req.PageNo),
                     new SqlParameter("FromDate", ((object)req.FromDate) ?? DBNull.Value),
                     new SqlParameter("Todate", ((object)req.Todate) ?? DBNull.Value),
                     new SqlParameter("Category", req.CategoryID),
                     new SqlParameter("DashboardCount", req.DashboardCount),
                     new SqlParameter("Descript", req.Descript)

                     ).OrderByDescending(i => i.IdeaID).ToList();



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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());


            }
        }

        #endregion

        #region GetCategories
        [HttpPost, ActionName("GetCategoriesList")]
        public IHttpActionResult GetCategoriesList()
        {

            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetCategory>("GetCategories").ToList();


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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion


        #region GetExternalValidator
        [HttpPost, ActionName("GetExternalValidatorList")]
        public IHttpActionResult GetExternalValidatorList()
        {

            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetValidator>("GetExternalValidator").ToList();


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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        #region GetDocByIdeaID

        [HttpPost, ActionName("GetDocByIdeaID")]
        public IHttpActionResult GetDocByIdeaID([FromBody]GetDocReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                string path = string.Empty;
                var Result = db.Database.SqlQuery<GetDocRsp>("Proc_getDoc @IdeaID",
                    new SqlParameter("IdeaID", req.IdeaID)
                    ).ToList();

                string FilePath = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("IdeaDocsURL");
                //string FileName = WebConfigurationManager.AppSettings["FormC_Name"];
                if (Result !=null && Result.Count > 0)
                {
                    //path = System.Web.Hosting.HostingEnvironment.MapPath("~/" + FilePath + "/" + Result[0].DocumentPath);
                    path = FilePath  + Result[0].DocumentPath;

                }
                else
                {
                     path = null;
                }



                if (Result != null)
                {

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = path,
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
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());


            }
        }


        #endregion

        [HttpPost, ActionName("AddDoc")]
        public IHttpActionResult AddDoc()
        {
            InsertDocumentsModel req = JsonConvert.DeserializeObject<InsertDocumentsModel>(HttpContext.Current.Request.Params["reqjson"]);
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var output = 0;
                if (HttpContext.Current.Request.Files.Count > 0)
                {
                    string parentDirectory = ConfigurationManager.AppSettings["Ideas"];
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
                        req.DocumentsPath = ConfigurationManager.AppSettings["Ideas"] + "/" + parentDirectory + "/" + Fname;

                        var result = db.Database.SqlQuery<InsertDocumentsModel>("USP_INSERT_Documents @IdeaID,@DocumentPath",
                                  new SqlParameter("IdeaID", req.IdeaID),
                                new SqlParameter("DocumentPath", req.DocumentsPath)
                                 ).ToList();

                        if (result != null)
                        {
                            output = 1;
                        }

                    }
                }

                if (output != 0)
                {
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
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }

        }

        [HttpPost, ActionName("RemoveDoc")]
        public IHttpActionResult RemoveDoc([FromBody]RemoveDocuments req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (req == null)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
                }
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }


                var Result = db.Database.SqlQuery<UpdateIdeaReq>("Proc_DocRemove @ID",
                                         new SqlParameter("ID", req.ID)
                                    ).ToList();


                if (Result != null)
                {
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
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }




        private void notify(string notifi, string type, DateTime specficDate, int forUser, int forRole, bool forAll, bool IsViewed)
        {
            var notif = db.Database.ExecuteSqlCommand(
                       "USP_Insert_Notification @Notification,@Type,@ForSpecficDate,@ForUser,@ForRole,@ForAll," +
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