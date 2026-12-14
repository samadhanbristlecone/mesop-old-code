using GenieAPI.Helper;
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
using static GenieAPI.Models.ESOPExtension;

namespace GenieAPI.Controllers
{
    public class GenieController : ApiController
    {
        GenieEntities db = new GenieEntities();

        //public HttpResponseMessage GetVestedOptionsVestingWise([FromBody] EmpSchemeSummaryRequestReport request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
        //        return response_;
        //    }
        //    else
        //    {
        //        try
        //        {


        //            string schemesearch = "'" + request.SchemeNo + "'";
        //            if (request.SchemeArray != null)
        //            {
        //                if (request.SchemeArray.Count > 0)
        //                {
        //                    schemesearch = "";
        //                    foreach (string s in request.SchemeArray)
        //                    {
        //                        schemesearch += "'" + s + "'" + ","; // "Test","Test":
        //                    }
        //                    schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
        //                }
        //            }

        //            if (schemesearch == "''")
        //            {
        //                schemesearch = null;
        //            }
        //            List<GetVestedOptionsResponse> response = new List<GetVestedOptionsResponse>();
        //            response = db.Database.SqlQuery<GetVestedOptionsResponse>("[dbo].[sp_getVestedOptionsHistoryVestingWiseReport]  @pageStart, @EmpID,@grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
        //                               new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
        //                               new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
        //                               new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
        //                               new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
        //                               new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value),
        //                               new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
        //                               new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
        //                               new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
        //                               new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
        //                               new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
        //                               new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
        //                               ).ToList();

        //            foreach (GetVestedOptionsResponse item in response)
        //            {
        //                if (item.OptionVestedAndUnExercised == 0)
        //                {
        //                    item.ExpiringInDays = 0;
        //                }
        //            }
        //            var _response = Request.CreateResponse(HttpStatusCode.OK, response);
        //            //_response.Headers.Add("authtoken", authtoken);
        //            return _response;
        //        }
        //        catch (Exception ex)
        //        {
        //            var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

        //            return response__;
        //        }

        //    }
        //}
        [EsopAuthorization]
        [HttpPost]
        [ActionName("GetVestedOptionsVestingWise")]
        public HttpResponseMessage GetVestedOptionsVestingWise([FromBody] EmpSchemeSummaryRequestReport request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {


                    string schemesearch = "'" + request.SchemeNo + "'";
                    if (request.SchemeArray != null)
                    {
                        if (request.SchemeArray.Count > 0)
                        {
                            schemesearch = "";
                            foreach (string s in request.SchemeArray)
                            {
                                schemesearch += "'" + s + "'" + ","; // "Test","Test":
                            }
                            schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
                        }
                    }

                    if (schemesearch == "''")
                    {
                        schemesearch = null;
                    }
                    List<GetVestedOptionsResponseGenie> response = new List<GetVestedOptionsResponseGenie>();
                    response = db.Database.SqlQuery<GetVestedOptionsResponseGenie>("[dbo].[sp_getVestedOptionsHistoryVestingWiseReport_Genie]  @EmpID,@grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value),
                                       new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                                       new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                                       new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
                                       new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
                                       new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();

                    foreach (GetVestedOptionsResponseGenie item in response)
                    {
                        if (item.OptionVestedAndUnExercised == 0)
                        {
                            item.ExpiringInDays = 0;
                        }
                        if (item.GrantDate !=null)
                        {
                            var datenow = item.GrantDate;
                            var dateAndTime = DateTime.Now;
                      

                        }
                    }
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }




        [HttpPost]
        [ActionName("GetUnvestedOptionsVestingWise")]
        public HttpResponseMessage GetUnvestedOptionsVestingWise([FromBody] EmpSchemeSummaryRequestReport request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    string schemesearch = "'" + request.SchemeNo + "'";
                    if (request.SchemeArray != null)
                    {
                        if (request.SchemeArray.Count > 0)
                        {
                            schemesearch = "";
                            foreach (string s in request.SchemeArray)
                            {
                                schemesearch += "'" + s + "'" + ","; // "Test","Test":
                            }
                            schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
                        }
                    }
                    if (schemesearch == "''")
                    {
                        schemesearch = null;
                    }

                    //List<GetUnvestedOptionsResponse> response = new List<GetUnvestedOptionsResponse>();
                    //response = db.Database.SqlQuery<GetUnvestedOptionsResponse>("[dbo].[sp_getUnvestedOptionsHistoryVestingWiseReport]  @pageStart, @EmpID,@grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                    //                   new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                    //                   new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                    //                   new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                    //                   new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                    //                   new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value),
                    //                   new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                    //                   new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                    //                   new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
                    //                   new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
                    //                   new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
                    //                   new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
                    //                   ).ToList();

                    List<GetUnvestedOptionsResponseGenie> response = new List<GetUnvestedOptionsResponseGenie>();
                    response = db.Database.SqlQuery<GetUnvestedOptionsResponseGenie>("[dbo].[sp_getUnvestedOptionsHistoryVestingWiseReport_Genie]  @EmpID,@grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value),
                                       new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                                       new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                                       new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
                                       new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
                                       new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();

                    foreach (GetUnvestedOptionsResponseGenie item in response)
                    {
                        if (item.UnvestedOption == 0)
                        {
                            item.VestingInDays = 0;
                        }
                    }
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [ActionName("IndividualActionSummaryPDF")]
        [HttpPost]
        public IHttpActionResult IndividualActionSummary([FromBody]IndividualOptionSummaryPDFReq request)
        {
            try
            {
                using (var db = new GenieEntities())
                {
                    db.Database.CommandTimeout = 10 * 60;
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[sp_getindividualoption_report]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;
                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@TokenNumber";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = request.TokenNumber;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var employeeDetails = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<IndividualOptionSummaryEmployeeDetails>(reader).ToList();
                    reader.NextResult();

                    var schemeDetails = new List<IndividualOptionSummarySchemeDetails>();
                    schemeDetails = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<IndividualOptionSummarySchemeDetails>(reader).ToList();
                    reader.NextResult();

                    var vestingDetails = new List<IndividualOptionSummaryVestingDetails>();
                    vestingDetails = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<IndividualOptionSummaryVestingDetails>(reader).ToList();
                    reader.NextResult();


                    var exerciseDetails = new List<IndividualOptionsSummaryExerciseDetails>();
                    exerciseDetails = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<IndividualOptionsSummaryExerciseDetails>(reader).ToList();
                    reader.NextResult();


                    var result = new IndividualOptionSummaryPDFRes();
                    var schemeResult = new List<IndividualOptionSummarySchemeDetails>();
                    schemeResult = schemeDetails;
                    for (int i = 0; i < schemeDetails.Count; i++)
                    {
                        schemeResult[i].VestingDetails = vestingDetails.Where(m => m.SchemeID == schemeDetails[i].SchemeID).ToList();
                        schemeResult[i].ExerciseDetails = exerciseDetails.Where(m => m.SchemeID == schemeDetails[i].SchemeID).ToList();
                    }
                    result.EmpDetailsPDFReport = employeeDetails;
                    result.SchemeDetails = schemeResult;

                    var response = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = result,
                    };
                    return Ok(response);

                    #region Comments
                    //IndividualOptionSummaryPDFRes resp = new IndividualOptionSummaryPDFRes();

                    //if (dt.Rows.Count > 0)
                    //{
                    //    DataTable dtEmployee = new DataTable();
                    //    dtEmployee.Columns.Add("EmployeeID");
                    //    dtEmployee.Columns.Add("EmployeeName");
                    //    dtEmployee.Columns.Add("Grade");
                    //    dtEmployee.Columns.Add("Status");
                    //    dtEmployee.Rows.Add(dt.Rows[0]["EmployeeID"].ToString(), dt.Rows[0]["EmployeeName"].ToString(), dt.Rows[0]["Grade"].ToString(), dt.Rows[0]["Status"].ToString());

                    //    List<IndividualOptionSummaryEmployeeDetails> empList = new List<IndividualOptionSummaryEmployeeDetails>();
                    //    empList = (from DataRow dr in dtEmployee.Rows
                    //               select new IndividualOptionSummaryEmployeeDetails()
                    //               {
                    //                   EmployeeID = Convert.ToString(dr["EmployeeID"]),
                    //                   EmployeeName = Convert.ToString(dr["EmployeeName"]),
                    //                   Grade = Convert.ToString(dr["Grade"].ToString()),
                    //                   Status = Convert.ToString(dr["Status"].ToString())
                    //               }).ToList();
                    //    resp.EmpDetailsPDFReport = empList;

                    //    List<IndividualOptionSummaryVestingDetails> vestingList = new List<IndividualOptionSummaryVestingDetails>();
                    //    List<IndividualOptionsSummaryExerciseDetails> exerciseList = new List<IndividualOptionsSummaryExerciseDetails>();
                    //    List<IndividualOptionSummarySchemeDetails> schemeList = new List<IndividualOptionSummarySchemeDetails>();

                    //    DataTable dtvest = new DataTable();
                    //    dtvest.Columns.Add("VestingDate");
                    //    dtvest.Columns.Add("ExpiryDate");
                    //    dtvest.Columns.Add("OptionsVested");
                    //    dtvest.Columns.Add("UnvastedOptions");
                    //    dtvest.Columns.Add("LapsedOptions");
                    //    dtvest.Columns.Add("CancelledOptions");

                    //    DataTable dtSchemelist = new DataTable();
                    //    dtSchemelist.Columns.Add("SchemeName");
                    //    for (int i = 0; i < dt.Rows.Count; i++)
                    //    {
                    //        dtSchemelist.Rows.Add(dt.Rows[i]["SchemeName"].ToString());
                    //    }

                    //    DataTable dtUniqueScheme = dtSchemelist.DefaultView.ToTable( /*distinct*/ true);
                    //    for (int i = 0; i < dtUniqueScheme.Rows.Count; i++)
                    //    {
                    //        DataView dv1 = dt.DefaultView;
                    //        dv1.RowFilter = " SchemeName = '" + dtUniqueScheme.Rows[i]["SchemeName"] + "'";
                    //        DataTable dtSchemeStatus = dv1.ToTable();
                    //        for (int j = 0; j < dtSchemeStatus.Rows.Count; j++)
                    //        {
                    //            vestingList.Add(new IndividualOptionSummaryVestingDetails()
                    //            {
                    //                VestingDate = Convert.ToDateTime(dtSchemeStatus.Rows[j]["VestingDate"]),
                    //                ExpiryDate = Convert.ToDateTime(dtSchemeStatus.Rows[j]["ExpiryDate"]),
                    //                OptionsVested = Convert.ToInt32(dtSchemeStatus.Rows[j]["OptionsVested"]),
                    //                UnvastedOptions = Convert.ToInt32(dtSchemeStatus.Rows[j]["UnvastedOptions"]),
                    //                LapsedOptions = Convert.ToInt32(dtSchemeStatus.Rows[j]["LapsedOptions"]),
                    //                CancelledOptions = Convert.ToInt32(dtSchemeStatus.Rows[j]["CancelledOptions"])
                    //            });

                    //            exerciseList.Add(new IndividualOptionsSummaryExerciseDetails
                    //            {
                    //                ExerciseDate = Convert.ToDateTime(dtSchemeStatus.Rows[j]["ExerciseDate"]),
                    //                ExercisePrice = Convert.ToInt32(dtSchemeStatus.Rows[j]["ExercisePrice"]),
                    //                ExerciseQty = Convert.ToInt32(dtSchemeStatus.Rows[j]["ExerciseQty"]),
                    //                PerquisitePayable = Convert.ToDecimal(dtSchemeStatus.Rows[j]["PerquisitePayable"]),
                    //                PerquisiteValue = Convert.ToDecimal(dtSchemeStatus.Rows[j]["PerquisiteValue"]),
                    //                PerqFMV = Convert.ToDecimal(dtSchemeStatus.Rows[j]["PerqFMV"])
                    //            });

                    //            dtvest.Rows.Add(
                    //                Convert.ToDateTime(dtSchemeStatus.Rows[j]["VestingDate"]),
                    //                Convert.ToDateTime(dtSchemeStatus.Rows[j]["ExpiryDate"]),
                    //                Convert.ToInt32(dtSchemeStatus.Rows[j]["OptionsVested"]),
                    //                Convert.ToInt32(dtSchemeStatus.Rows[j]["UnvastedOptions"]),
                    //                Convert.ToInt32(dtSchemeStatus.Rows[j]["LapsedOptions"]),
                    //                Convert.ToInt32(dtSchemeStatus.Rows[j]["CancelledOptions"])
                    //                );




                    //            if (j == dtSchemeStatus.Rows.Count - 1)
                    //            {
                    //                dtvest = dtvest.DefaultView.ToTable( /*distinct*/ true);
                    //                vestingList = (from DataRow dr in dtvest.Rows
                    //                               select new IndividualOptionSummaryVestingDetails()
                    //                               {
                    //                                   VestingDate = Convert.ToDateTime(dr["VestingDate"]),
                    //                                   ExpiryDate = Convert.ToDateTime(dr["ExpiryDate"]),
                    //                                   OptionsVested = Convert.ToInt32(dr["OptionsVested"]),
                    //                                   UnvastedOptions = Convert.ToInt32(dr["UnvastedOptions"]),
                    //                                   LapsedOptions = Convert.ToInt32(dr["LapsedOptions"]),
                    //                                   CancelledOptions = Convert.ToInt32(dr["CancelledOptions"])
                    //                               }).ToList();

                    //                schemeList.Add(
                    //                        new IndividualOptionSummarySchemeDetails
                    //                        {
                    //                            SchemeName = Convert.ToString(dtSchemeStatus.Rows[j]["SchemeName"]),
                    //                            OptionNumber = Convert.ToString(dtSchemeStatus.Rows[j]["OptionNumber"]),
                    //                            GrantDate = Convert.ToDateTime(dtSchemeStatus.Rows[j]["GrantDate"]),
                    //                            RegistrationID = Convert.ToString(dtSchemeStatus.Rows[j]["RegistrationID"]),
                    //                            GrantQty = Convert.ToInt32(dtSchemeStatus.Rows[j]["GrantQty"]),
                    //                            VestingType = Convert.ToString(dtSchemeStatus.Rows[j]["VestingType"]),
                    //                            Frequency = Convert.ToInt32(dtSchemeStatus.Rows[j]["Frequency"]),
                    //                            ExerciseDetails = new List<IndividualOptionsSummaryExerciseDetails>(exerciseList),
                    //                            VestingDetails = new List<IndividualOptionSummaryVestingDetails>(vestingList)
                    //                        });

                    //                dtvest.Rows.Clear();
                    //                exerciseList.Clear();
                    //                vestingList.Clear();
                    //            }
                    //        }
                    //    }
                    //    resp.SchemeDetails = schemeList;
                    //    var response = new
                    //    {
                    //        ID = 1,
                    //        Message = "Success",
                    //        ResponseData = resp,
                    //    };
                    //    return Ok(response);
                    //}
                    //else
                    //{
                    //    var Errresponse = new
                    //    {
                    //        ID = 2,
                    //        Message = "No Data Found",
                    //        ResponseData = "",
                    //    };
                    //    return Ok(Errresponse);
                    //}
                    #endregion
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
                return Ok(Errresponse);
            }
        }

        [ActionName("GetExercisePlanning")]
        [HttpPost]
        public HttpResponseMessage GetExercisePlanning([FromBody] RequestExercisePlanning request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    List<ExercisePlanningResponse> response = new List<ExercisePlanningResponse>();
                    //to be modified
                    response = db.Database.SqlQuery<ExercisePlanningResponse>("usp_GetExercisePlanningReport_Genie @Token",
                                        new SqlParameter("@Token", ((object)request.EmpId) ?? DBNull.Value)
                                       ).ToList(); 
                    //if (response != null)
                    //{
                    //    if (response.Count > 0)
                    //    {
                    //        int count = response.Count;
                    //        foreach (ExercisePlanningResponse item in response)
                    //        {
                    //            item.TotalRows = count;
                    //        }
                    //    }
                    //}

                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [ActionName("GetEmpExerciseHistory")]
        [HttpPost]
        public HttpResponseMessage GetEmpExerciseHistory([FromBody] EmpSchemeSummaryRequest request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    List<EmpExerciseHistoryResponseNewGenie> response = new List<EmpExerciseHistoryResponseNewGenie>();
                    string schemesearch = null;
                    if (request.SchemeArray != null)
                    {
                        if (request.SchemeArray.Count > 0)
                        {
                            schemesearch = "";
                            foreach (string s in request.SchemeArray)
                            {
                                schemesearch += "'" + s + "'" + ",";
                            }
                            schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
                        }
                    }
                    if (schemesearch == "''")
                    {
                        schemesearch = null;
                    }
                    //response = db.Database.SqlQuery<EmpExerciseHistoryResponseNew>("sp_getEmpExerciseHistoryReportNew @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                    //                    new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                    //                   new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                    //                   new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                    //                   new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                    //                   new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)
                    //                   ).ToList();


                    //var schemename = response.Select(m => m.SchemeName).Distinct().ToList();

                    //var exerciseResult = new List<newEmpExerciseHistoryResponsenew>();

                    //foreach (var item in schemename)
                    //{
                    //    exerciseResult.Add(new newEmpExerciseHistoryResponsenew
                    //    {
                    //        scm = item,
                    //        ExerciseReponse = response.Where(m => m.SchemeName == item).ToList()
                    //    });
                    //}

                    response = db.Database.SqlQuery<EmpExerciseHistoryResponseNewGenie>("sp_getEmpExerciseHistoryReportNew_Genie @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)
                                       ).ToList();


                    var schemename = response.Select(m => m.SchemeName).Distinct().ToList();

                    var exerciseResult = new List<newEmpExerciseHistoryResponsenewGenie>();

                    foreach (var item in schemename)
                    {
                        exerciseResult.Add(new newEmpExerciseHistoryResponsenewGenie
                        {
                            scm = item,
                            ExerciseReponse = response.Where(m => m.SchemeName == item).ToList()
                        });
                    }
                    var result = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = exerciseResult,
                    };
                    var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [HttpPost]
        [ActionName("GetNotExercisedOptionsVestingWise")]
        public HttpResponseMessage GetNotExercisedOptionsVestingWise([FromBody] EmpSchemeSummaryRequestReport request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {

                    string schemesearch = "'" + request.SchemeNo + "'";
                    if (request.SchemeArray != null)
                    {
                        if (request.SchemeArray.Count > 0)
                        {
                            schemesearch = "";
                            foreach (string s in request.SchemeArray)
                            {
                                schemesearch += "'" + s + "'" + ","; // "Test","Test":
                            }
                            schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
                        }
                    }
                    if (schemesearch == "''")
                    {
                        schemesearch = null;
                    }
                    //List<GetNotExercisedOptionsResponse> response = new List<GetNotExercisedOptionsResponse>();
                    //response = db.Database.SqlQuery<GetNotExercisedOptionsResponse>("[dbo].[sp_getNotExercisedOptionsHistoryVestingWiseReport]  @pageStart, @EmpID,@searchVal",                                      
                    //                   new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                    //                   new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),                                      
                    //                   new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)                                      
                    //                   ).ToList();


                    //var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    ////_response.Headers.Add("authtoken", authtoken);
                    //return _response;

                    List<GetNotExercisedOptionsResponseGenie> response = new List<GetNotExercisedOptionsResponseGenie>();
                    response = db.Database.SqlQuery<GetNotExercisedOptionsResponseGenie>("[dbo].[sp_getNotExercisedOptionsHistoryVestingWiseReport_Genie]  @EmpID,@searchVal",
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)
                                       ).ToList();


                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }


        [ActionName("GetEmpSchemeSummaryReportNew")]//
        [HttpPost]
        public HttpResponseMessage GetEmpSchemeSummaryReportNew([FromBody] EmpSchemeSummaryRequestReport request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    string schemesearch = "'" + request.SchemeNo + "'";
                    if (request.SchemeArray != null)
                    {
                        if (request.SchemeArray.Count > 0)
                        {
                            schemesearch = "";
                            foreach (string s in request.SchemeArray)
                            {
                                schemesearch += "'" + s + "'" + ",";
                            }
                            schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
                        }
                    }
                    if (schemesearch == "''")
                    {
                        schemesearch = null;
                    }
                    List<TrustGrantSummaryResponseReportNew> response = new List<TrustGrantSummaryResponseReportNew>();
                    //to be modified
                    response = db.Database.SqlQuery<TrustGrantSummaryResponseReportNew>("[sp_getEmployeeGrantSummaryReportNew_Genie] @EmpID,  @searchVal",
                                       
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("searchVal", (object)schemesearch ?? DBNull.Value)
                                       ).ToList();

                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [ActionName("LapsedCancelledOptionsReport")]
        [HttpPost]
        public HttpResponseMessage LapsedCancelledOptionsReport([FromBody] LapsedCancelledOptionsReportRequest request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_; 
            }
            else
            {
                try
                {
                    List<LapsedCancelledOptionsReportResponseGenie> response = new List<LapsedCancelledOptionsReportResponseGenie>();
                    string schemesearch = null;
                    if (request.SchemeArray != null)
                    {
                        if (request.SchemeArray.Count > 0)
                        {
                            schemesearch = "";
                            foreach (string s in request.SchemeArray)
                            {
                                schemesearch += "'" + s + "'" + ",";
                            }
                            schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
                        }
                    }
                    if (schemesearch == "''")
                    {
                        schemesearch = null;
                    }
                    //response = db.Database.SqlQuery<LapsedCancelledOptionsReportResponse>("usp_GetLapsedCancelledOptions @TokenNumber, @PageStart, @PageSize,  @searchVal",
                    //  new SqlParameter("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                    //  new SqlParameter("PageStart", ((object)request.PageStart) ?? DBNull.Value),
                    //  new SqlParameter("PageSize", ((object)request.PageSize) ?? DBNull.Value),
                    //                   new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)
                    //  ).ToList();




                    //var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    ////_response.Headers.Add("authtoken", authtoken);
                    //return _response;

                    response = db.Database.SqlQuery<LapsedCancelledOptionsReportResponseGenie>("usp_GetLapsedCancelledOptions_Genie @TokenNumber,  @searchVal",
                     new SqlParameter("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                                      new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)
                     ).ToList();




                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }



    }
}
