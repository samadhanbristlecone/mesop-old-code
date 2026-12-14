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
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.DashboardBinding;
using static ESOP.Models.TrustBindingModel;


namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class ReportsController : ApiController
    {
        esopdbEntities db = new esopdbEntities();


        //[ActionName("OnlineExerciseDetails")]
        //[HttpPost]
        //public IHttpActionResult GetOnlineExerciseDetails([FromBody] BaseClass baseClass)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        List<ExerciseReport> exerciseReport = new List<ExerciseReport>();
        //        var exciseData = db.Database.SqlQuery<ExciseData>("sp_getExerciseDetailsReport").ToList();
        //        if (exciseData.Count > 0)
        //        {
        //            foreach (var item in exciseData)
        //            {
        //                ExerciseReport exercise = new ExerciseReport();
        //                exercise.GrantDate = item.GrantDate;
        //                exercise.SchemeTitle = item.SchemeName;
        //                exercise.GrantOptionId = item.GrantOptionId;
        //                exercise.OptionsGranted = item.OptionsGranted;
        //                exercise.ExercisePrice = item.ExercisePrice;
        //                exercise.ExerciseDate = item.ExerciseDate;
        //                exercise.GrantDate = item.GrantDate;
        //                exercise.PerquesitePaymentMethod = item.PerquesitePaymentMethod;
        //                exercise.ExercisePaymentMethod = item.ExercisePaymentMethod;
        //                exercise.ExerciseNumber = item.ExerciseNumber;
        //                exercise.IncomeTaxDetails = new IncomeTaxDetails();
        //                exercise.IncomeTaxDetails.PANNo = item.PANno;
        //                exercise.IncomeTaxDetails.ResidentialStatus = item.ResidentialStatus;
        //                exercise.IncomeTaxDetails.WardNo = item.WardNo;
        //                exercise.dematAccDetails = new DematAccDetails();
        //                exercise.dematAccDetails.ClientID = item.ClientID;
        //                exercise.dematAccDetails.DematAccountType = item.DematAccountType;
        //                exercise.dematAccDetails.DepositoryName = item.DepositoryName;
        //                exercise.dematAccDetails.DepositoryParticipantName = item.DepositoryParticipantName;
        //                exercise.dematAccDetails.DPIDNo = item.DPIDNo;
        //                var chequepayment = db.ExerciseChequePaymentLogs.Where(x => x.ExerciseID == item.Id).ToList();
        //                var onlinepayment = db.ExerciseOnlinePaymentLogs.Where(x => x.ExerciseID == item.Id).ToList();
        //                if (item.ExercisePaymentMethod == "Cheque")
        //                {
        //                    if (chequepayment.Count > 0)
        //                    {
        //                        var exercisecheque = chequepayment.Where(x => x.Mode == "Exercise").FirstOrDefault();
        //                        if (exercisecheque != null)
        //                        {
        //                            exercise.ExerciseChequePayment = new ChequePayment();
        //                            exercise.ExerciseChequePayment.AccountNumber = exercisecheque.AccountNo;
        //                            exercise.ExerciseChequePayment.BankName = exercisecheque.BankName;
        //                            exercise.ExerciseChequePayment.Branch = exercisecheque.Branch;
        //                            exercise.ExerciseChequePayment.ChequeDate = Convert.ToDateTime(exercisecheque.ChequeDate);
        //                            exercise.ExerciseChequePayment.InstrumentNumber = exercisecheque.InstrumentNumber;
        //                            exercise.ExerciseChequePayment.TypeAcc = exercisecheque.TypeAcc;

        //                        }
        //                    }
        //                }
        //                else if (item.ExercisePaymentMethod == "Online")
        //                {
        //                    if (onlinepayment.Count > 0)
        //                    {
        //                        var exerciseOnline = onlinepayment.Where(x => x.Mode == "Exercise").FirstOrDefault();

        //                        if (exerciseOnline != null)
        //                        {
        //                            exercise.ExerciseOnlinePayment = new OnlinePayment();
        //                            exercise.ExerciseOnlinePayment.BankName = exerciseOnline.BankName;
        //                            exercise.ExerciseOnlinePayment.StatusDate = Convert.ToDateTime(exerciseOnline.StatusDate);
        //                            exercise.ExerciseOnlinePayment.TransactionRefNumber = exerciseOnline.TransactionRefNumber;
        //                            exercise.ExerciseOnlinePayment.StatusMessage = exerciseOnline.StatusMessage;
        //                        }
        //                    }
        //                }
        //                if (item.PerquesitePaymentMethod == "Cheque")
        //                {
        //                    if (chequepayment.Count > 0)
        //                    {
        //                        var Perquesitecheque = chequepayment.Where(x => x.Mode == "Perquesite").FirstOrDefault();
        //                        if (Perquesitecheque != null)
        //                        {
        //                            exercise.PrequesiteChequePayment = new ChequePayment();
        //                            exercise.ExerciseChequePayment.AccountNumber = Perquesitecheque.AccountNo;
        //                            exercise.ExerciseChequePayment.BankName = Perquesitecheque.BankName;
        //                            exercise.ExerciseChequePayment.Branch = Perquesitecheque.Branch;
        //                            exercise.ExerciseChequePayment.ChequeDate = Convert.ToDateTime(Perquesitecheque.ChequeDate);
        //                            exercise.ExerciseChequePayment.InstrumentNumber = Perquesitecheque.InstrumentNumber;
        //                            exercise.ExerciseChequePayment.TypeAcc = Perquesitecheque.TypeAcc;
        //                        }
        //                    }
        //                }
        //                else if (item.PerquesitePaymentMethod == "Online")
        //                {
        //                    if (onlinepayment.Count > 0)
        //                    {
        //                        var PerquesiteOnline = onlinepayment.Where(x => x.Mode == "Perquesite").FirstOrDefault();
        //                        if (PerquesiteOnline != null)
        //                        {
        //                            exercise.PrequesiteOnlinePayment = new OnlinePayment();
        //                            exercise.ExerciseOnlinePayment.BankName = PerquesiteOnline.BankName;
        //                            exercise.ExerciseOnlinePayment.StatusDate = Convert.ToDateTime(PerquesiteOnline.StatusDate);
        //                            exercise.ExerciseOnlinePayment.TransactionRefNumber = PerquesiteOnline.TransactionRefNumber;
        //                            exercise.ExerciseOnlinePayment.StatusMessage = PerquesiteOnline.StatusMessage;
        //                        }
        //                    }
        //                }

        //                exerciseReport.Add(exercise);
        //            }

        //        }

        //        return Ok(exerciseReport);
        //    }
        //}



        [AllRolesAuthorization(new int[] { 4, 7 })]
        [ActionName("GetOptionsSummaryFY")]
        [HttpPost]
        public IHttpActionResult GetOptionsSummaryFY()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);//400
            }
            else
            {
                try
                {
                    //List<OptionSummaryFYData> response = new List<OptionSummaryFYData>();
                    SummaryFYResponse response = new SummaryFYResponse();
                    response.FYData = new List<OptionSummaryFYData>();
                    response.Summary = new List<OptionSummaryFYRawData>();

                    List<OptionSummaryFYRawData> das = new List<OptionSummaryFYRawData>();
                    das = db.Database.SqlQuery<OptionSummaryFYRawData>("Usp_GetOptionSummaryFY").ToList();
                    var FYs = das.Select(i => i.FyearID).Distinct();
                    foreach (var FY in FYs)
                    {
                        response.FYData.Add(new OptionSummaryFYData
                        {
                            FY = FY
                        });
                    }

                    foreach (OptionSummaryFYRawData d in das)
                    {
                        var item = (from e in response.FYData
                                    where e.FY == d.FyearID
                                    select e).First();
                        if (item.Schemes == null)
                        {
                            item.Schemes = new List<SchemeData>();
                        }
                        item.Schemes.Add(new SchemeData
                        {
                            SchemeId = d.SchemeId,
                            SchemeName = d.SchemeName,
                            GrantDate = d.GrantDate,
                            VestWiseGrant = d.VestWiseGrant,
                            PreBonusGrant = d.PreBonusGrant,
                            PreBonusLapsed = d.PreBonusLapsed,
                            PreBonusExercised = d.PreBonusExercised,
                            PreBonusForfeiture = d.PreBonusForfeiture,
                            PreBonusVestExer = d.PreBonusVestExer,
                            PreBonusUnvestOpt = d.PreBonusUnvestOpt,
                            CreatedbyBonus = d.CreatedbyBonus,
                            PostBonusLapsed = d.PostBonusLapsed,
                            PostBonusExer = d.PostBonusExer,
                            PostBonusForfeiture = d.PostBonusForfeiture,
                            PostBonusVestExer = d.PostBonusVestExer,
                            PostBonusUnvestOpt = d.PostBonusUnvestOpt,
                            FinancialYearCode = d.FinancialYearCode,
                            Cancelled = d.Cancelled,
                            CreationByBonus = d.CreationByBonus,

                            Total = d.Total + d.VestWiseGrant + d.PreBonusGrant + d.PreBonusLapsed + d.PreBonusExercised +
                            d.PreBonusForfeiture + d.PreBonusVestExer + d.PreBonusUnvestOpt + d.CreatedbyBonus + d.PostBonusLapsed + d.PostBonusExer +
                            d.PostBonusForfeiture + d.PostBonusVestExer + d.PostBonusUnvestOpt + d.Cancelled + d.CreationByBonus
                        });
                        item.OpenBalance = d.OpenBalance;
                        item.CloseBalance = d.CloseBalance;
                        item.FinancialYearCode = d.FinancialYearCode;
                    }
                    response.Summary = db.Database.SqlQuery<OptionSummaryFYRawData>("USP_FYOptionSumData").ToList();
                    return Ok(response);//200 http
                }
                catch (Exception ex)
                {
                    return InternalServerError();//500 httpcode
                }
            }
        }

        [ActionName("GetOnlineExercise")]
        [HttpPost]
        public IHttpActionResult GetOnlineExercise([FromBody] BaseClass baseClass)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<OnlineExcerciseReport> onlineExcerciseReportsList = new List<OnlineExcerciseReport>();
                var ExerciseReport = (from r in db.RSUGrantMappings
                                      join s in db.SchemeMasters on r.SchemeID equals s.SchemeID
                                      join ef in db.EmployeeExerciseForms on
new { r.TokenNumber, r.SchemeID } equals new { ef.TokenNumber, ef.SchemeID }
                                      select new
                                      {
                                          TokenNumber = r.TokenNumber,
                                          SchemeId = s.SchemeID,
                                          GrantDate = r.AllocationDate,
                                          SchemeName = s.SchemeName,
                                          OptionsGranted = r.OptionsGranted,
                                          GrantOptionId = r.GrantOptionId,
                                          ExercisePrice = s.ExercisePrice,
                                          ExerciseDate = ef.ExerciseDate,
                                          ExerciseNumber = ef.ExerciseNumber,
                                          PerquisiteTax = ef.PerquisiteTax
                                      }).ToList();
                if (ExerciseReport.Count > 0)
                {
                    foreach (var item in ExerciseReport)
                    {
                        OnlineExcerciseReport onlineExcerciseReport = new OnlineExcerciseReport();
                        onlineExcerciseReport.GrantDate = Convert.ToDateTime(item.GrantDate);
                        onlineExcerciseReport.ExerciseNumber = item.ExerciseNumber;
                        onlineExcerciseReport.ExerciseDate = Convert.ToDateTime(item.ExerciseDate);
                        onlineExcerciseReport.ExercisePrice = Convert.ToDecimal(item.ExercisePrice);
                        onlineExcerciseReport.GrantOptionId = item.GrantOptionId;
                        onlineExcerciseReport.OptionsGranted = Convert.ToDecimal(item.OptionsGranted);
                        onlineExcerciseReport.PerquisiteAmount = Convert.ToDecimal(item.PerquisiteTax);
                        onlineExcerciseReport.SchemeId = item.SchemeId;
                        onlineExcerciseReport.TokenNumber = item.TokenNumber;
                        onlineExcerciseReport.SchemeTitle = item.SchemeName;
                        onlineExcerciseReport.ExerciseDetails = new List<Vestingexcisable>();
                        var vestingOption = db.EmployeeExerciseForms.Where(x => x.TokenNumber == onlineExcerciseReport.TokenNumber && x.SchemeID == onlineExcerciseReport.SchemeId).Select(s => new
                        {
                            SchemeId = s.SchemeID,
                            TokenNumber = s.TokenNumber,
                            OptionsOpted = s.OptionsOpted,
                            MarketPrice = s.MarketPrice,
                            PerquisiteTax = s.PerquisiteTax,
                            ExerciseDate = s.ExerciseDate,
                            OfferedPrice = s.OfferedPrice,
                            approval = s.Approval
                        }).ToList();
                        foreach (var option in vestingOption)
                        {
                            Vestingexcisable vestingexcisable = new Vestingexcisable();
                            vestingexcisable.Approval = option.approval;
                            vestingexcisable.ExerciseDate = Convert.ToDateTime(option.ExerciseDate);
                            vestingexcisable.MarketPrice = Convert.ToDecimal(option.MarketPrice);
                            vestingexcisable.OfferedPrice = Convert.ToDecimal(option.OfferedPrice);
                            vestingexcisable.OptionsOpted = Convert.ToInt32(option.OptionsOpted);
                            vestingexcisable.PerquisiteTax = Convert.ToDecimal(option.PerquisiteTax);
                            vestingexcisable.SchemeID = Convert.ToInt32(option.SchemeId);
                            vestingexcisable.TokenNumber = option.TokenNumber;
                            onlineExcerciseReport.ExerciseDetails.Add(vestingexcisable);
                        }
                        onlineExcerciseReportsList.Add(onlineExcerciseReport);
                    }
                }
                return Ok(onlineExcerciseReportsList);
            }
        }

        [ActionName("GetReportUIMapping")]
        [HttpPost]
        public HttpResponseMessage GetReportUIMapping(HttpRequestMessage requestMessage, [FromBody] ReportUIMappingRequest request)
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
                    IEnumerable<string> test;
                    if (requestMessage.Headers.TryGetValues("UserName", out test))
                    {


                        var r = requestMessage.Headers.GetValues("UserName");

                        if (!string.IsNullOrEmpty(request.Status))
                        {
                            request.Role = 2;
                        }
                        List<ReportUIMappingResponse> response = new List<ReportUIMappingResponse>();
                        response = db.Database.SqlQuery<ReportUIMappingResponse>("sp_getReportUIMapping @Role, @Username",
                                           new SqlParameter("Role", request.Role),
                                           new SqlParameter("Username", r.ElementAt(0))).ToList();



                        var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                        //_response.Headers.Add("authtoken", authtoken);

                        return _response;


                    }

                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        /* PRODDeploy
        [ActionName("GetEmpSchemeSummary")]
        [HttpPost]
        public HttpResponseMessage GetEmpSchemeSummary([FromBody] EmpSchemeSummaryRequest request)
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
                    List<TrustGrantSummaryResponse> response = new List<TrustGrantSummaryResponse>();
                    //to be modified
                    response = db.Database.SqlQuery<TrustGrantSummaryResponse>("sp_getEmployeeGrantSummaryReport_new @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                        new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();

                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }
        */


      
        [ActionName("GetEmpSchemeSummary")]
        [HttpPost]
        public HttpResponseMessage GetEmpSchemeSummary([FromBody] EmpSchemeSummaryRequest request)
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
                    if(request.SchemeArray!=null)
                    {
                        if(request.SchemeArray.Count>0)
                        {
                            schemesearch = "";
                            foreach (string s in request.SchemeArray)
                            {
                                schemesearch += "'"+s +"'"+ ","; // "Test","Test":
                            }
                            schemesearch= schemesearch.Remove(schemesearch.Length - 1, 1);
                        }
                    }
                    List<TrustGrantSummaryResponseNew> response = new List<TrustGrantSummaryResponseNew>();
                    //to be modified
                    response = db.Database.SqlQuery<TrustGrantSummaryResponseNew>("sp_getEmployeeGrantSummaryReportLatestArray @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                        new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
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


        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11, 3, 4, 5, 6, 7 })]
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
                    //response = db.Database.SqlQuery<ExercisePlanningResponse>("usp_GetExercisePlanningReport @Token",
                    //                    new SqlParameter("@Token", ((object)request.EmpId) ?? DBNull.Value)).ToList();

                    response = db.Database.SqlQuery<ExercisePlanningResponse>("usp_GetExercisePlanningReport @pageStart, @Token",
new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
new SqlParameter("@Token", ((object)request.EmpId) ?? DBNull.Value)
).ToList();
                    if (response!=null)
                    {
                        if(response.Count>0)
                        {
                            int count = response.Count;
                            foreach(ExercisePlanningResponse item in response)
                            {
                                item.TotalRows = count;
                            }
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

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11, 3, 4, 5, 6, 7 })]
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
                    if(schemesearch=="''")
                    {
                        schemesearch = null;
                    }
                    List<TrustGrantSummaryResponseReportNew> response = new List<TrustGrantSummaryResponseReportNew>();
                    //to be modified
                    response = db.Database.SqlQuery<TrustGrantSummaryResponseReportNew>("sp_getEmployeeGrantSummaryReportNew @pageStart, @EmpID,  @searchVal",
                                        new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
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

        [AllRolesAuthorization(new int[] { 1,2,8,9,10,11,3,4,5,6,7 })]
        [ActionName("GetEmpOptionSummary")]
        [HttpPost]
        public HttpResponseMessage GetEmpOptionSummary([FromBody] EmpSchemeSummaryRequest request)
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
                    List<EmpOptionSummaryResponse1> response = new List<EmpOptionSummaryResponse1>();

                    response = db.Database.SqlQuery<EmpOptionSummaryResponse1>("sp_getEmpWiseOptionSummary @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                        new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value)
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

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11, 3, 4, 5, 6, 7 })]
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
                    List<EmpExerciseHistoryResponseNew> response = new List<EmpExerciseHistoryResponseNew>();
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
                    response = db.Database.SqlQuery<EmpExerciseHistoryResponseNew>("sp_getEmpExerciseHistoryReportNew @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                        new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)
                                       ).ToList();


                    var schemename = response.Select(m => m.SchemeName).Distinct().ToList();

                    var exerciseResult = new List<newEmpExerciseHistoryResponsenew>();

                    foreach (var item in schemename)
                    {
                        exerciseResult.Add(new newEmpExerciseHistoryResponsenew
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

        [ActionName("GetEmpVestingHistory")]
        [HttpPost]
        public HttpResponseMessage GetEmpVestingHistory([FromBody] EmpSchemeSummaryRequest request)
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
                    db.Database.CommandTimeout = 3 * 60;
                    List<TrustVestingWiseResponse> response = new List<TrustVestingWiseResponse>();
                    response = db.Database.SqlQuery<TrustVestingWiseResponse>("sp_getTrustVestingWiseReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value),
                                       new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                                       new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                                       new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
                                       new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
                                       new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();

                    var schemename = response.Select(m => m.schemeName).Distinct().ToList();
                    var vestingResult = new List<newEmpVestingHistoryResponse>();

                    foreach (var item in schemename)
                    {
                        vestingResult.Add(new newEmpVestingHistoryResponse
                        {
                            scm = item,
                            ExerciseReponse = response.Where(m => m.schemeName == item).ToList()
                        });
                    }
                    var result = new
                    {
                        ID = 1,
                        Message = "Success",
                        ResponseData = vestingResult,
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

        [AllRolesAuthorization(new int[] { 1 ,3 })]
        [ActionName("GetHREmpLapseReport")]
        [HttpPost]
        public HttpResponseMessage GetHREmpLapseReport([FromBody] EmpSchemeSummaryRequest request)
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
                    //
                    List<HREmpLapseReport> response = new List<HREmpLapseReport>();

                    db.Database.CommandTimeout = 3 * 60;
                    response = db.Database.SqlQuery<HREmpLapseReport>("sp_getHREmpLapseReportNew @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                      new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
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

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("HRCostCenterForFeitureReport")]
        [HttpPost]
        public HttpResponseMessage HRCostCenterForFeitureReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<HRCostCenterForFeitureResponse> response = new List<HRCostCenterForFeitureResponse>();
                    response = db.Database.SqlQuery<HRCostCenterForFeitureResponse>("sp_getHRCostCenterForfeitureReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal, @CostCenter",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value),
                                       new SqlParameter("CostCenter", ((object)request.CostCenter) ?? DBNull.Value)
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

        [AllRolesAuthorization(new int[] { 1})]
        [ActionName("HRCostCenterLapseReport")]
        [HttpPost]
        public HttpResponseMessage HRCostCenterLapseReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<HRCostCenterLapseResponse> response = new List<HRCostCenterLapseResponse>();
                    response = db.Database.SqlQuery<HRCostCenterLapseResponse>("sp_getHRCostCenterLapseReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal, @CostCenter",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value),
                                       new SqlParameter("CostCenter", ((object)request.CostCenter) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("HREmpForfeitureReport")]
        [HttpPost]
        public HttpResponseMessage HREmpForfeitureReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<HREmpForfeitureResponse> response = new List<HREmpForfeitureResponse>();
                    response = db.Database.SqlQuery<HREmpForfeitureResponse>("sp_getHREmpForfeitureReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1 ,3 })]
        [ActionName("HREmpStatus")]
        [HttpPost]
        public HttpResponseMessage HREmpStatus([FromBody] EmpSchemeSummaryRequest request)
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
                    List<HREmpStatus> response = new List<HREmpStatus>();
                    response = db.Database.SqlQuery<HREmpStatus>("sp_getHREmpStatus @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal, @EmpStatus",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value),
                                       new SqlParameter("EmpStatus", ((object)request.EmpStatus) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("HRGrantReport")]
        [HttpPost]
        public HttpResponseMessage HRGrantReport([FromBody] EmpSchemeSummaryRequest request)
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
                    //Changed Procedure

                    //List<HRGrantReport> response = new List<HRGrantReport>();
                    //response = db.Database.SqlQuery<HRGrantReport>("sp_getHRGrantReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                    //                   new SqlParameter("pageStart", request.PageNo),
                    //                   new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                    //                   new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                    //                   new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                    //                   new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
                    //                   ).ToList();
                    List<EmpOptionSummaryResponse> response = new List<EmpOptionSummaryResponse>();
                    request.EmpId = null; //not required
                    response = db.Database.SqlQuery<EmpOptionSummaryResponse>("sp_getEmpOptionSummaryNew @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal, @SchemeName",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();



                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("HROptionLapsedReport")]
        [HttpPost]
        public HttpResponseMessage HROptionLapsedReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<HROptionLapsedResponse> response = new List<HROptionLapsedResponse>();
                    response = db.Database.SqlQuery<HROptionLapsedResponse>("sp_getHROptionLapsedReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("HRRSUReport")]
        [HttpPost]
        public HttpResponseMessage HRRSUReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<HRRSUResponse> response = new List<HRRSUResponse>();
                    response = db.Database.SqlQuery<HRRSUResponse>("sp_getHRRSUReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] {1, 3 })]
        [ActionName("TrustVestingWiseReport")]
        [HttpPost]
        public HttpResponseMessage TrustVestingWiseReport([FromBody] EmpSchemeSummaryRequest request)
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
                    db.Database.CommandTimeout = 3 * 60;
                    request.EmpId = null;
                    List<TrustVestingWiseResponse> response = new List<TrustVestingWiseResponse>();
                    response = db.Database.SqlQuery<TrustVestingWiseResponse>("sp_getTrustVestingWiseReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value),
                                       new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                                       new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                                       new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
                                       new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
                                       new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1,3 })]
        [ActionName("TrustStockPriceReport")]
        [HttpPost]
        public HttpResponseMessage TrustStockPriceReport([FromBody] EmpSchemeSummaryRequest request)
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
                    int? i;
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "sp_getTrustStockPriceReport";
                    command.Parameters.Add(new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value));
                    db.Database.Connection.Open();
                    List<TrustStockPriceResponse> response = new List<TrustStockPriceResponse>();
                    using (var reader = command.ExecuteReader())
                    {
                        response  =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<TrustStockPriceResponse>(reader)
                                .ToList();
                        //reader.NextResult();
                        // i = ((IObjectContextAdapter)db)
                        //        .ObjectContext
                        //        .Translate<int>(reader)
                        //        .FirstOrDefault();
                    }
                    foreach(TrustStockPriceResponse tsp in response)
                    {
                        tsp.Serial = response[0].Serial;
                    }

                    



                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //Request.Content = new ByteArrayContent(response.ToArray());  

                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }


        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11, 3, 4, 5, 6, 7 })]
        [ActionName("EmpStockPriceReport")]
        [HttpPost]
        public HttpResponseMessage EmpStockPriceReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<TrustStockPriceResponse> response = new List<TrustStockPriceResponse>();
                    response = db.Database.SqlQuery<TrustStockPriceResponse>("sp_getTrustStockPriceReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
                                       ).ToList();

                    var newReponse = response.Select(m => new { m.Date, m.FMV,m.TradingVolumeNSE,m.TradingVolumeBSE, m.OpeningPriceNSE, m.ClosingPriceNSE, m.OpeningPriceBSE, m.ClosingPriceBSE, m.Serial }).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, newReponse);
                    //Request.Content = new ByteArrayContent(response.ToArray());  

                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("TrustSchemeWiseReport")]
        [HttpPost]
        public HttpResponseMessage TrustSchemeWiseReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<TrustSchemeWiseResponse> response = new List<TrustSchemeWiseResponse>();
                    response = db.Database.SqlQuery<TrustSchemeWiseResponse>("sp_getTrustSchemeWiseReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] {1, 3 })]
        [ActionName("TrustGrantSummaryReport")]
        [HttpPost]
        public HttpResponseMessage TrustGrantSummaryReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<TrustGrantSummaryResponse> response = new List<TrustGrantSummaryResponse>();
                    db.Database.CommandTimeout = 3 * 60;
                    response = db.Database.SqlQuery<TrustGrantSummaryResponse>("sp_getTrustGrantSummaryReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();


                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] {1, 3 })]
        [ActionName("TrustCancellationReport")]
        [HttpPost]
        public HttpResponseMessage TrustCancellationReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<TrustCancellationResponse> response = new List<TrustCancellationResponse>();
                    db.Database.CommandTimeout = 3 * 60;
                    response = db.Database.SqlQuery<TrustCancellationResponse>("sp_getTrustCancellationReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] {1, 3 })]
        [ActionName("TrustGrantConsolidateReport")]
        [HttpPost]
        public HttpResponseMessage TrustGrantConsolidateReport([FromBody] EmpSchemeSummaryRequest request)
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
                    List<TrustGrantConsolidateResponse> response = new List<TrustGrantConsolidateResponse>();
                    db.Database.CommandTimeout = 3 * 60;
                    response = db.Database.SqlQuery<TrustGrantConsolidateResponse>("sp_getTrustGrantConsolidateReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [ActionName("GetOptionsBalanceReport")]
        [HttpPost]
        public HttpResponseMessage GetOptionsBalanceReport([FromBody]EmpSchemeSummaryRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 3 * 60;
                    var result = db.Database.SqlQuery<OptionsBalanceReport>("USP_OptionsBalanceReport @pageStart,@EmpID,@grantStartDate,@grantEndDate, @searchVal",
                        new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)
                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [ActionName("GetExerciseHistory")]
        [HttpPost]
        public HttpResponseMessage GetExerciseHistory([FromBody]EmpSchemeSummaryRequest request)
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
                            //  schemesearch += "'" + s + "'" + ","; // "Test","Test":
                            schemesearch = s;
                        }
                        schemesearch = schemesearch.Remove(schemesearch.Length - 1, 1);
                    }
                }
                if (schemesearch == "''")
                {
                    schemesearch = null;
                }
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 10 * 60;
                    var result = db.Database.SqlQuery<Models.ExerciseHistoryNew>("USP_ExerciseHistoryLatest @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal, @CostCenter"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                        new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                        new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                        new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                        new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value),
                        new SqlParameter("CostCenter", ((object)request.CostCenter) ?? DBNull.Value)
                        ).ToList();
                    foreach(ExerciseHistoryNew item in result)
                    {
                        if(item.MultiplePerqPay==true)
                        {
                            List<MultiplePerqPay> payments = new List<MultiplePerqPay>();
                            payments = db.Database.SqlQuery<MultiplePerqPay>("usp_GetMultiplePerqPayments @ExId"
                        , new SqlParameter("ExId", ((object)item.Id) ?? DBNull.Value)
                        ).ToList();
                            if (payments != null)
                            {
                                if (payments.Count > 0)
                                {
                                    item.PTChequeNo = null;
                                    //item.PTChequeDate = null;
                                    item.PTBankName = null;
                                    item.PTBankBranch = null;
                                    item.PTBankAccountNo = null;
                                    item.PTChequeDateText = "";
                                    foreach (MultiplePerqPay pay in payments)
                                    {
                                        item.PTChequeNo += pay.PTChequeNo + "|";
                                        item.PTBankName += pay.PTBankName + "|";
                                        item.PTBankBranch += pay.PTBankBranch + "|";
                                        item.PTBankAccountNo += pay.PTBankAccountNo + "|";
                                        item.PTChequeDateText += pay.PTChequeDate != null ? pay.PTChequeDate.Value.ToString("dd/MM/yyyy")+"|" : "";
                                    }
                                    item.PTChequeNo = item.PTChequeNo.Remove(item.PTChequeNo.Length - 1, 1);
                                    item.PTBankName = item.PTBankName.Remove(item.PTBankName.Length - 1, 1);
                                    item.PTBankBranch = item.PTBankBranch.Remove(item.PTBankBranch.Length - 1, 1);
                                    item.PTBankAccountNo = item.PTBankAccountNo.Remove(item.PTBankAccountNo.Length - 1, 1);
                                    item.PTChequeDateText= item.PTChequeDateText.Remove(item.PTChequeDateText.Length - 1, 1);
                                }
                            }
                        }
                        else
                        {
                            item.PTChequeDateText += item.PTChequeDate != null ? item.PTChequeDate.Value.ToString("dd/MM/yyyy"):null;
                        }
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("TrustHROnlineTransactionReport")]
        [HttpPost]
        public HttpResponseMessage TrustHROnlineTransactionReport([FromBody]EmpSchemeSummaryRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 3 * 60;
                    request.EmpId = null;
                    var result = db.Database.SqlQuery<OnlineTransactionHistory>("sp_OnlineTransactionReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal,  @VestingStartDate, @VestingEndDate, @ExerciseStartDate, @ExerciseEndDate"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                        new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                        new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                        new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                        new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value),
                        new SqlParameter("VestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                        new SqlParameter("VestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                        new SqlParameter("ExerciseStartDate", ((object)request.ExerciseStartDate) ?? DBNull.Value),
                        new SqlParameter("ExerciseEndDate", ((object)request.ExerciseEndDate) ?? DBNull.Value)
                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //[ActionName("TrustHRLotWisePayrollReport")]
        //[HttpPost]
        //public HttpResponseMessage TrustHRLotWisePayrollReport([FromBody]EmpSchemeSummaryRequest request)
        //{
        //    try
        //    {
        //        using (var db = new esopdbEntities())
        //        {
        //            db.Database.CommandTimeout = 3 * 60;
        //            request.EmpId = null;
        //            var result = db.Database.SqlQuery<LotWisePayrollReport>("sp_TrustHRLotWisePayrollReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal, @Ismnm"
        //                , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
        //                new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
        //                new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
        //                new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
        //                new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value),
        //                new SqlParameter("Ismnm", ((object)request.Ismnm) ?? DBNull.Value)
        //                ).ToList();
        //            return Request.CreateResponse(HttpStatusCode.OK, result);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}
        [AllRolesAuthorization(new int[] {1, 3 })]
        [ActionName("GetLotList")]
        [HttpPost]
        public HttpResponseMessage GetLotList()
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    var result = db.Database.SqlQuery<LotItem>("usp_getAllLots"
                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [AllRolesAuthorization(new int[] { 1, 3 })]
        [ActionName("ExpiryOptionLogReport")]
        [HttpPost]
        public HttpResponseMessage ExpiryOptionLogReport([FromBody]ExpiryOptionLogReq request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 3 * 60;
                    //request.EmpId = null;
                    var result = db.Database.SqlQuery<ExpiryOptionLogResponse>("sp_ExpiryReportLogs @pageStart,@grantStartDate,@grantEndDate"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                        new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                        new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value)
                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [AllRolesAuthorization(new int[] { 1,3 })]
        [ActionName("TrustHRLotWisePayrollReport")]
        [HttpPost]
        public HttpResponseMessage TrustHRLotWisePayrollReport([FromBody]EmpSchemeSummaryRequestNew request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 3 * 60;
                    var result = db.Database.SqlQuery<LotWisePayrollReportNew>("sp_TrustHRLotWisePayrollReportNew @pageStart, @grantStartDate, @grantEndDate, @LotId, @LessThan100, @MoreThan1000, @SearchToken"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                        new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                        new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                        new SqlParameter("LotId", ((object)request.LotId) ?? DBNull.Value),
                        new SqlParameter("LessThan100", ((object)request.LessThan100) ?? DBNull.Value),
                        new SqlParameter("MoreThan1000", ((object)request.MoreThan1000) ?? DBNull.Value),
                        new SqlParameter("SearchToken", ((object)request.EmployeeId) ?? DBNull.Value)
                        ).ToList();
                    foreach (LotWisePayrollReportNew item in result)
                    {
                        if (item.MultiplePerqPay == true)
                        {
                            List<MultiplePerqPay> payments = new List<MultiplePerqPay>();
                            payments = db.Database.SqlQuery<MultiplePerqPay>("usp_GetMultiplePerqPayments @ExId"
                        , new SqlParameter("ExId", ((object)item.ExerciseID) ?? DBNull.Value)
                        ).ToList();
                            if (payments != null)
                            {
                                if (payments.Count > 0)
                                {
                                    item.PTChequeNo = null;
                                    //item.PTChequeDate = null;
                                    item.PTBankName = null;
                                    item.PTBankBranch = null;
                                    //item.PTBankAccountNo = null;
                                    item.PTChequeDateText = "";
                                    foreach (MultiplePerqPay pay in payments)
                                    {
                                        item.PTChequeNo += pay.PTChequeNo + "|";
                                        item.PTBankName += pay.PTBankName + "|";
                                        item.PTBankBranch += pay.PTBankBranch + "|";
                                        //item.PTBankAccountNo += pay.PTBankAccountNo + "|";
                                        item.PTChequeDateText += pay.PTChequeDate != null ? pay.PTChequeDate.Value.ToString("dd/MM/yyyy") + "|" : "";
                                    }
                                    item.PTChequeNo = item.PTChequeNo.Remove(item.PTChequeNo.Length - 1, 1);
                                    item.PTBankName = item.PTBankName.Remove(item.PTBankName.Length - 1, 1);
                                    item.PTBankBranch = item.PTBankBranch.Remove(item.PTBankBranch.Length - 1, 1);
                                    //item.PTBankAccountNo = item.PTBankAccountNo.Remove(item.PTBankAccountNo.Length - 1, 1);
                                    item.PTChequeDateText = item.PTChequeDateText.Remove(item.PTChequeDateText.Length - 1, 1);
                                }
                            }
                        }
                        else
                        {
                            item.PTChequeDateText += item.PTChequeDate != null ? item.PTChequeDate.Value.ToString("dd/MM/yyyy") : null;
                        }
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [AllRolesAuthorization(new int[] {1, 3 })]
        [ActionName("TrustHRNominationReport")]
        [HttpPost]
        public HttpResponseMessage TrustHRNominationReport([FromBody]EmpSchemeSummaryRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 3 * 60;
                    //request.EmpId = null;
                    var result = db.Database.SqlQuery<NominationReport>("sp_NominationReport @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                        new SqlParameter("EmpID", ((object)request.EmployeeId) ?? DBNull.Value),
                        new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                        new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                        new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)

                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        
        [ActionName("TrustSecretrialReports")]
        [HttpPost]
        public HttpResponseMessage TrustSecretrialReports([FromBody]EmpSchemeSummaryRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 3 * 60;
                    request.EmpId = null;
                    var result = db.Database.SqlQuery<SecetrialReport>("sp_SecretrialReportLotwise @pageStart, @EmpID, @grantStartDate, @grantEndDate, @searchVal"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                        new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                        new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                        new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                        new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)

                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [ActionName("DematDetailsValidation")]
        [HttpPost]
        public HttpResponseMessage GetDematDetailsValidation([FromBody]EmpSchemeSummaryRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    var result = db.Database.SqlQuery<DematDetailsValidationRes>("sp_getdematvalidation_report @pageStart, @EmpID, @Depository"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value)
                        , new SqlParameter("EmpID", ((object)request.EmployeeId) ?? DBNull.Value),
                        new SqlParameter("Depository", ((object)request.SchemeNo) ?? DBNull.Value)
                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [AllRolesAuthorization(new int[] {1,2,3,4,5,6,7,8,9,10,11 })]
        [ActionName("IndividualActionSummaryPDF")]
        [HttpPost]
        public IHttpActionResult IndividualActionSummary([FromBody]IndividualOptionSummaryPDFReq request)
        {
            try
            {
                using (var db = new esopdbEntities())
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

        [AllRolesAuthorization(new int[] { 5, 3 })]
        [ActionName("CircularReport")]
        [HttpPost]
        public HttpResponseMessage CircularReport([FromBody] CircularReportAcknowledgeReq request)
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
                    List<CircularReportAcknowledgeRes> response = new List<CircularReportAcknowledgeRes>();
                    response = db.Database.SqlQuery<CircularReportAcknowledgeRes>("sp_getCircularReport @pageStart, @EmpID, @AcknowledgedDate, @RequestedDate, @searchVal,@Status,@IsAckRequired,@DocName,@RequestedEndDate",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("AcknowledgedDate", ((object)request.AcknowledgedDate) ?? DBNull.Value),
                                       new SqlParameter("RequestedDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value),
                                       new SqlParameter("Status", ((object)request.EmpStatus) ?? DBNull.Value),
                                       new SqlParameter("IsAckRequired", ((object)request.IsAckRequired) ?? DBNull.Value),
                                       new SqlParameter("DocName", ((object)request.DocName) ?? DBNull.Value),
                                       new SqlParameter("RequestedEndDate", ((object)request.GrantEndDate) ?? DBNull.Value)
                                       ).ToList();

                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 5,3})]
        [ActionName("AuditReport")]
        [HttpPost]
        public HttpResponseMessage AuditReport([FromBody] AuditReport req)
        {
            if (!ModelState.IsValid)
            {
                var response = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response;
            }
            else
            {
                try
                {
                    string ReportName = "AuditReport_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() +
                        DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();

                    SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 10);
                    returnCode.Direction = ParameterDirection.Output;

                    List<AuditReport> response = new List<AuditReport>();
                    response = db.Database.SqlQuery<AuditReport>("SP_InsertAuditReportDetails @CodeoftheFrom, @CodeoftheTo, " +
                        "@TrdewindowCloseFrom, @TrdewindowCloseTo, @TrdewindowCloseFor, @TrdewindowCloseOn, @TrdewindowisCloseFrom, " +
                        "@TrdewindowisCloseTo, @FinancialResultFor, @FinancialQuarterend, @WindowClosurePeriodFrom, " +
                        "@WindowClosurePeriodTo, @WindowClosurePeriodFrom_B, @WindowClosurePeriodTo_B, @Signature, @Name, " +
                        "@Designation, @Date, @WindowClosurePeriodAnnexureFrom, " +
                        "@WindowClosurePeriodAnnexureTo, @RegulationviolationPeriodFrom, @RegulationviolationPeriodTo, " +
                        "@CreatedBy, @ReportName, @Output out ",
                                       new SqlParameter("CodeoftheFrom", ((object)req.CodeoftheFrom) ?? DBNull.Value),
                                       new SqlParameter("CodeoftheTo", ((object)req.CodeoftheTo) ?? DBNull.Value),
                                       new SqlParameter("TrdewindowCloseFrom", ((object)req.TrdewindowCloseFrom) ?? DBNull.Value),
                                       new SqlParameter("TrdewindowCloseTo", ((object)req.TrdewindowCloseTo) ?? DBNull.Value),
                                       new SqlParameter("TrdewindowCloseFor", ((object)req.TrdewindowCloseFor) ?? DBNull.Value),
                                       new SqlParameter("TrdewindowCloseOn", ((object)req.TrdewindowCloseOn) ?? DBNull.Value),
                                       new SqlParameter("TrdewindowisCloseFrom", ((object)req.TrdewindowisCloseFrom) ?? DBNull.Value),
                                       new SqlParameter("TrdewindowisCloseTo", ((object)req.TrdewindowisCloseTo) ?? DBNull.Value),
                                       new SqlParameter("FinancialResultFor", ((object)req.FinancialResultFor) ?? DBNull.Value),
                                       new SqlParameter("FinancialQuarterend", ((object)req.FinancialQuarterend) ?? DBNull.Value),
                                       new SqlParameter("WindowClosurePeriodFrom", ((object)req.WindowClosurePeriodFrom) ?? DBNull.Value),
                                       new SqlParameter("WindowClosurePeriodTo", ((object)req.WindowClosurePeriodTo) ?? DBNull.Value),
                                       new SqlParameter("WindowClosurePeriodFrom_B", ((object)req.WindowClosurePeriodFrom_B) ?? DBNull.Value),
                                       new SqlParameter("WindowClosurePeriodTo_B", ((object)req.WindowClosurePeriodTo_B) ?? DBNull.Value),
                                       new SqlParameter("Signature", ((object)req.Signature) ?? DBNull.Value),
                                       new SqlParameter("Name", ((object)req.Name) ?? DBNull.Value),
                                       new SqlParameter("Designation", ((object)req.Designation) ?? DBNull.Value),
                                       new SqlParameter("Date", ((object)req.Date) ?? DBNull.Value),
                                       new SqlParameter("WindowClosurePeriodAnnexureFrom", ((object)req.WindowClosurePeriodAnnexureFrom) ?? DBNull.Value),
                                       new SqlParameter("WindowClosurePeriodAnnexureTo", ((object)req.WindowClosurePeriodAnnexureTo) ?? DBNull.Value),
                                       new SqlParameter("RegulationviolationPeriodFrom", ((object)req.RegulationviolationPeriodFrom) ?? DBNull.Value),
                                       new SqlParameter("RegulationviolationPeriodTo", ((object)req.RegulationviolationPeriodTo) ?? DBNull.Value),
                                       new SqlParameter("CreatedBy", ((object)req.CreatedBy) ?? DBNull.Value),
                                       new SqlParameter("ReportName", ReportName),
                                       returnCode).ToList();

                    if (0 < (int)returnCode.Value)
                    {
                        int count = 0, count_B = 0;
                        int ReportID = (int)returnCode.Value;
                        List<AnnexurenonCompliancePeriodDeatail> result = new List<AnnexurenonCompliancePeriodDeatail>();
                        List<AnnexurenonCompliancePeriodDeatail_B> result_B = new List<AnnexurenonCompliancePeriodDeatail_B>();

                        foreach (AnnexurenonCompliancePeriodDeatail annx in req.AnnexurenonCompliancePeriodDeatail)
                        {

                            returnCode = new SqlParameter("@Output", SqlDbType.Int, 20);
                            returnCode.Direction = ParameterDirection.Output;

                            result = db.Database.SqlQuery<AnnexurenonCompliancePeriodDeatail>("SP_InsertNonComplainceAndAnnexureDetail " +
                                "@NameOFDesignation ,@Remark, @DesignatedPerson, @ImmideateRelative, @PanDp, @ImmediatePanDp, " +
                                "@DesignationDP, @FunctionalRoleDP, @CXOlevelPosition, @TransactionDet, @NameOfscrip, @NoOfsharesTraded, " +
                                "@TenLacCalenderQuarter, @InfoDirectorTrade, @InfoCompanyStock, @DetailSEBI, @ActionCompany, @ReasonRecorded, " +
                                "@DetailViolation, @Other, @CreatedBy, @ReportID, @Output out",

                                new SqlParameter("NameOFDesignation", ((object)req.NonComplianceCloWindPeriodDatails[count].NameOFDesignation) ?? DBNull.Value),
                                new SqlParameter("Remark", ((object)req.NonComplianceCloWindPeriodDatails[count].Remark) ?? DBNull.Value),

                                new SqlParameter("DesignatedPerson", ((object)annx.DesignatedPerson) ?? DBNull.Value),
                                new SqlParameter("ImmideateRelative", ((object)annx.ImmideateRelative) ?? DBNull.Value),
                                new SqlParameter("PanDp", ((object)annx.PanDp) ?? DBNull.Value),
                                new SqlParameter("ImmediatePanDp", ((object)annx.ImmediatePanDp) ?? DBNull.Value),
                                new SqlParameter("DesignationDP", ((object)annx.DesignationDP) ?? DBNull.Value),
                                new SqlParameter("FunctionalRoleDP", ((object)annx.FunctionalRoleDP) ?? DBNull.Value),
                                new SqlParameter("CXOlevelPosition", ((object)annx.CXOlevelPosition) ?? DBNull.Value),
                                new SqlParameter("TransactionDet", ((object)annx.TransactionDet) ?? DBNull.Value),
                                new SqlParameter("NameOfscrip", ((object)annx.NameOfscrip) ?? DBNull.Value),
                                new SqlParameter("NoOfsharesTraded", ((object)annx.NoOfsharesTraded) ?? DBNull.Value),
                                new SqlParameter("TenLacCalenderQuarter", ((object)annx.TenLacCalenderQuarter) ?? DBNull.Value),
                                new SqlParameter("InfoDirectorTrade", ((object)annx.InfoDirectorTrade) ?? DBNull.Value),
                                new SqlParameter("InfoCompanyStock", ((object)annx.InfoCompanyStock) ?? DBNull.Value),
                                new SqlParameter("DetailSEBI", ((object)annx.DetailSEBI) ?? DBNull.Value),
                                new SqlParameter("ActionCompany", ((object)annx.ActionCompany) ?? DBNull.Value),
                                new SqlParameter("ReasonRecorded", ((object)annx.ReasonRecorded) ?? DBNull.Value),
                                new SqlParameter("DetailViolation", ((object)annx.DetailViolation) ?? DBNull.Value),
                                new SqlParameter("Other", ((object)annx.Other) ?? DBNull.Value),
                                new SqlParameter("CreatedBy", ((object)req.CreatedBy) ?? DBNull.Value),
                                new SqlParameter("ReportID", ReportID),
                                returnCode).ToList();

                            var countVal = (int)returnCode.Value;
                            count = 0 < countVal ? (count + 1) : count;

                        }

                        foreach (AnnexurenonCompliancePeriodDeatail_B annx in req.AnnexurenonCompliancePeriodDeatail_B)
                        {

                            returnCode = new SqlParameter("@Output", SqlDbType.Int, 20);
                            returnCode.Direction = ParameterDirection.Output;

                            result_B = db.Database.SqlQuery<AnnexurenonCompliancePeriodDeatail_B>("SP_InsertNonComplainceAndAnnexureDetail_B " +
                                "@NameOFDesignation ,@Remark, @DesignatedPerson, @ImmideateRelative, @PanDp, @ImmediatePanDp, " +
                                "@DesignationDP, @FunctionalRoleDP, @CXOlevelPosition, @TransactionDet, @NameOfscrip, @NoOfsharesTraded, " +
                                "@TenLacCalenderQuarter, @InfoDirectorTrade, @InfoCompanyStock, @DetailSEBI, @ActionCompany, @ReasonRecorded, " +
                                "@DetailViolation, @Other, @CreatedBy, @ReportID, @Output out",

                                new SqlParameter("NameOFDesignation", ((object)req.NonComplianceCloWindPeriodDatails_B[count_B].NameOFDesignation_B) ?? DBNull.Value),
                                new SqlParameter("Remark", ((object)req.NonComplianceCloWindPeriodDatails_B[count_B].Remark_B) ?? DBNull.Value),

                                new SqlParameter("DesignatedPerson", ((object)annx.DesignatedPerson_B) ?? DBNull.Value),
                                new SqlParameter("ImmideateRelative", ((object)annx.ImmideateRelative_B) ?? DBNull.Value),
                                new SqlParameter("PanDp", ((object)annx.PanDp_B) ?? DBNull.Value),
                                new SqlParameter("ImmediatePanDp", ((object)annx.ImmediatePanDp_B) ?? DBNull.Value),
                                new SqlParameter("DesignationDP", ((object)annx.DesignationDP_B) ?? DBNull.Value),
                                new SqlParameter("FunctionalRoleDP", ((object)annx.FunctionalRoleDP_B) ?? DBNull.Value),
                                new SqlParameter("CXOlevelPosition", ((object)annx.CXOlevelPosition_B) ?? DBNull.Value),
                                new SqlParameter("TransactionDet", ((object)annx.TransactionDet_B) ?? DBNull.Value),
                                new SqlParameter("NameOfscrip", ((object)annx.NameOfscrip_B) ?? DBNull.Value),
                                new SqlParameter("NoOfsharesTraded", ((object)annx.NoOfsharesTraded_B) ?? DBNull.Value),
                                new SqlParameter("TenLacCalenderQuarter", ((object)annx.TenLacCalenderQuarter_B) ?? DBNull.Value),
                                new SqlParameter("InfoDirectorTrade", ((object)annx.InfoDirectorTrade_B) ?? DBNull.Value),
                                new SqlParameter("InfoCompanyStock", ((object)annx.InfoCompanyStock_B) ?? DBNull.Value),
                                new SqlParameter("DetailSEBI", ((object)annx.DetailSEBI_B) ?? DBNull.Value),
                                new SqlParameter("ActionCompany", ((object)annx.ActionCompany_B) ?? DBNull.Value),
                                new SqlParameter("ReasonRecorded", ((object)annx.ReasonRecorded_B) ?? DBNull.Value),
                                new SqlParameter("DetailViolation", ((object)annx.DetailViolation_B) ?? DBNull.Value),
                                new SqlParameter("Other", ((object)annx.Other_B) ?? DBNull.Value),
                                new SqlParameter("CreatedBy", ((object)req.CreatedBy) ?? DBNull.Value),
                                new SqlParameter("ReportID", ReportID),
                                returnCode).ToList();

                            var countVal = (int)returnCode.Value;
                            count_B = 0 < countVal ? (count_B + 1) : count_B;

                        }

                        if (0 < count || 0 < count_B)
                        {
                            var _response = Request.CreateResponse(HttpStatusCode.OK, "Data Inserted Successfully");
                            return _response;

                        }
                        else
                        {
                            var _response = Request.CreateResponse(HttpStatusCode.OK, "Data Not Inserted");
                            return _response;
                        }

                    }
                    else
                    {
                        var _response = Request.CreateResponse(HttpStatusCode.InternalServerError, response);
                        return _response;
                    }

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] {5, 3 })]
        [ActionName("GetAuditReport")]
        [HttpPost]
        public HttpResponseMessage GetAuditReport([FromBody] GetAuditReportInput request)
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
                    var _response = new ReportResponse();

                    var result = db.Database.SqlQuery<GetAuditReportInput>("SP_GetAuditReport @PageNo, @CreatedBy",
                                        new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                                        new SqlParameter("CreatedBy", ((object)request.CreatedBy) ?? DBNull.Value)
                                        ).FirstOrDefault();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = JsonConvert.DeserializeObject<List<AuditReport>>(result.ReportAudit_Resp);
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);

                        //var _response = Request.CreateResponse(HttpStatusCode.OK, JsonConvert.DeserializeObject<List<AuditReport>>(result.ReportAudit_Resp));
                        //return _response;
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] {5, 3 })]
        [ActionName("SEBIReport")]
        [HttpPost]
        public HttpResponseMessage SEBIReport([FromBody] SEBIReport req)
        {
            if (!ModelState.IsValid)
            {
                var response = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response;
            }
            else
            {
                try
                {
                    string ReportName = "SEBIReport_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() +
                        DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();

                    SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 10);
                    returnCode.Direction = ParameterDirection.Output;

                    List<SEBIReport> response = new List<SEBIReport>();
                    response = db.Database.SqlQuery<SEBIReport>("SP_InsertSEBIReportDetails @NameofCompany, @ListedComapny, " +
                        "@Intermediary, @Fiduciary, @DesignatedPerson, @PanDP, " +
                        "@DesignationDP, @FunctionalRoleDP, @CXOlevel, @TransactionDetail, " +
                        "@CalenderQuarter, @ViolationSEBI, @ReasonRecord, @FinancialYear, @RelevantInfo, @Date, " +
                        "@Place, @Pan, @Email, @MobileNo, @ReportingCapacity, @CreatedBy, @ReportName, @Output out ",
                                       new SqlParameter("NameofCompany", ((object)req.NameofCompany) ?? DBNull.Value),
                                       new SqlParameter("ListedComapny", ((object)req.ListedComapny) ?? DBNull.Value),
                                       new SqlParameter("Intermediary", ((object)req.Intermediary) ?? DBNull.Value),
                                       new SqlParameter("Fiduciary", ((object)req.Fiduciary) ?? DBNull.Value),
                                       new SqlParameter("DesignatedPerson", ((object)req.DesignatedPerson) ?? DBNull.Value),
                                       new SqlParameter("PanDP", ((object)req.PanDP) ?? DBNull.Value),
                                       new SqlParameter("DesignationDP", ((object)req.DesignationDP) ?? DBNull.Value),
                                       new SqlParameter("FunctionalRoleDP", ((object)req.FunctionalRoleDP) ?? DBNull.Value),
                                       new SqlParameter("CXOlevel", ((object)req.CXOlevel) ?? DBNull.Value),
                                       new SqlParameter("TransactionDetail", ((object)req.TransactionDetail) ?? DBNull.Value),
                                       new SqlParameter("CalenderQuarter", ((object)req.CalenderQuarter) ?? DBNull.Value),
                                       new SqlParameter("ViolationSEBI", ((object)req.ViolationSEBI) ?? DBNull.Value),
                                       new SqlParameter("ActionTakenBy", ((object)req.ActionTakenBy) ?? DBNull.Value),
                                       new SqlParameter("ReasonRecord", ((object)req.ReasonRecord) ?? DBNull.Value),
                                       new SqlParameter("FinancialYear", ((object)req.FinancialYear) ?? DBNull.Value),
                                       new SqlParameter("RelevantInfo", ((object)req.RelevantInfo) ?? DBNull.Value),
                                       new SqlParameter("Date", ((object)req.Date) ?? DBNull.Value),
                                       new SqlParameter("Place", ((object)req.Place) ?? DBNull.Value),
                                       new SqlParameter("Pan", ((object)req.Pan) ?? DBNull.Value),
                                       new SqlParameter("Email", ((object)req.Email) ?? DBNull.Value),
                                       new SqlParameter("MobileNo", ((object)req.MobileNo) ?? DBNull.Value),
                                       new SqlParameter("ReportingCapacity", ((object)req.ReportingCapacity) ?? DBNull.Value),
                                       new SqlParameter("CreatedBy", ((object)req.CreatedBy) ?? DBNull.Value),
                                       new SqlParameter("ReportName", ReportName),
                                       returnCode).ToList();

                    if (0 < (int)returnCode.Value)
                    {
                        var _response = Request.CreateResponse(HttpStatusCode.OK, "Data Inserted Successfully");
                        return _response;
                    }
                    else
                    {
                        var _response = Request.CreateResponse(HttpStatusCode.InternalServerError, response);
                        return _response;
                    }

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 5,3 })]
        [ActionName("GetSEBIReport")]
        [HttpPost]
        public HttpResponseMessage GetSEBIReport([FromBody] GetSEBIReportInput request)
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
                    var _response = new ReportResponse();

                    var result = db.Database.SqlQuery<SEBIReport>("SP_GetSEBIReport @PageNo, @CreatedBy",
                                        new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                                        new SqlParameter("CreatedBy", ((object)request.CreatedBy) ?? DBNull.Value)
                                        ).ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 5,3 })]
        [ActionName("FormAReport")]
        [HttpPost]
        public HttpResponseMessage FormAReport([FromBody] FormAReport req)
        {
            if (!ModelState.IsValid)
            {
                var response = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response;
            }
            if (req == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Request body is empty");
            }
            else
            {
                try
                {
                    string ReportName = "Form A_Report_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() +
                        DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();

                    SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 10);
                    returnCode.Direction = ParameterDirection.Output;

                    List<FormAReport> response = new List<FormAReport>();
                    response = db.Database.SqlQuery<FormAReport>("SP_InsertFormADetails @EmpName, @Email, @PAN_No, @EmpDOB, @DIN," +
                        " @Designation, @EmpCode, @CompName, @MobNo, @Address, @Signature, @CreatedBy, @ReportName,@FormAId,@IsActive, @Output out ",
                                       new SqlParameter("EmpName", ((object)req.EmpName) ?? DBNull.Value),
                                       new SqlParameter("Email", ((object)req.Email) ?? DBNull.Value),
                                       new SqlParameter("PAN_No", ((object)req.PAN_No) ?? DBNull.Value),
                                       new SqlParameter("EmpDOB", ((object)req.EmpDOB) ?? DBNull.Value),
                                       new SqlParameter("DIN", ((object)req.DIN) ?? DBNull.Value),
                                       new SqlParameter("Designation", ((object)req.Designation) ?? DBNull.Value),
                                       new SqlParameter("EmpCode", ((object)req.EmpCode) ?? DBNull.Value),
                                       new SqlParameter("CompName", ((object)req.CompName) ?? DBNull.Value),
                                       new SqlParameter("MobNo", ((object)req.MobNo) ?? DBNull.Value),
                                       new SqlParameter("Address", ((object)req.Address) ?? DBNull.Value),
                                       new SqlParameter("Signature", ((object)req.Signature) ?? DBNull.Value),
                                       new SqlParameter("CreatedBy", ((object)req.CreatedBy) ?? DBNull.Value),
                                       new SqlParameter("ReportName", ReportName),
                                       new SqlParameter("FormAId", req.FormAId),
                                       new SqlParameter("IsActive", req.IsActive),
                                       returnCode).ToList();

                   

                    if (0 < (int)returnCode.Value)
                    {
                        int ReportID = (int)returnCode.Value;

                        db.Database.ExecuteSqlCommand("SP_DeleteFormADetail @ReportID", new SqlParameter("ReportID", ReportID));

                        foreach (FormASecurityDetail sec in req.FormASecurityDetail)
                        {
                            SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                            output.Direction = ParameterDirection.Output;

                            var result = db.Database.SqlQuery<FormASecurityDetail>("SP_InsertFormASecurityDetail " +
                                 "@TypeOfSecurity ,@DPOrCLID, @SecPhy, @SecDemat, @SecTotal, @ReportID, @Output out",
                                 new SqlParameter("TypeOfSecurity", ((object)sec.TypeOfSecurity) ?? DBNull.Value),
                                 new SqlParameter("DPOrCLID", ((object)sec.DPOrCLID) ?? DBNull.Value),
                                 new SqlParameter("SecPhy", ((object)sec.SecPhy) ?? DBNull.Value),
                                 new SqlParameter("SecDemat", ((object)sec.SecDemat) ?? DBNull.Value),
                                 new SqlParameter("SecTotal", ((object)sec.SecTotal) ?? DBNull.Value),
                                 new SqlParameter("ReportID", ReportID),
                                 output).ToList();
                        }

                        foreach (FormAImmediateRelativeDetail imr in req.FormAImmediateRelativeDetail)
                        {
                            SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                            output.Direction = ParameterDirection.Output;

                            var result = db.Database.SqlQuery<FormAImmediateRelativeDetail>("SP_InsertFormAImmediateRelativeDetail " +
                                 " @Name, @MobNo, @PAN_No, @Relationship, @TypeOfSecurity ,@DPOrCLID, @SecPhy, @SecDemat, @SecTotal," +
                                 " @ReportID, @Output out",
                                 new SqlParameter("Name", ((object)imr.Name) ?? DBNull.Value),
                                 new SqlParameter("MobNo", ((object)imr.MobNo) ?? DBNull.Value),
                                 new SqlParameter("PAN_No", ((object)imr.PAN_No) ?? DBNull.Value),
                                 new SqlParameter("Relationship", ((object)imr.Relationship) ?? DBNull.Value),
                                 new SqlParameter("TypeOfSecurity", ((object)imr.TypeOfSecurity) ?? DBNull.Value),
                                 new SqlParameter("DPOrCLID", ((object)imr.DPOrCLID) ?? DBNull.Value),
                                 new SqlParameter("SecPhy", ((object)imr.SecPhy) ?? DBNull.Value),
                                 new SqlParameter("SecDemat", ((object)imr.SecDemat) ?? DBNull.Value),
                                 new SqlParameter("SecTotal", ((object)imr.SecTotal) ?? DBNull.Value),
                                 new SqlParameter("ReportID", ReportID),
                                 output).ToList();
                        }

                        foreach (FormATrustedRelativeDetail tr in req.FormATrustedRelativeDetail)
                        {
                            SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                            output.Direction = ParameterDirection.Output;

                            var result = db.Database.SqlQuery<FormATrustedRelativeDetail>("SP_InsertFormATrustedRelativeDetail " +
                                 " @Name, @MobNo, @PAN_No, @Relationship, @TypeOfSecurity ,@DPOrCLID, @SecPhy, @SecDemat, @SecTotal," +
                                 " @ReportID, @Output out",
                                 new SqlParameter("Name", ((object)tr.Name) ?? DBNull.Value),
                                 new SqlParameter("MobNo", ((object)tr.MobNo) ?? DBNull.Value),
                                 new SqlParameter("PAN_No", ((object)tr.PAN_No) ?? DBNull.Value),
                                 new SqlParameter("Relationship", ((object)tr.Relationship) ?? DBNull.Value),
                                 new SqlParameter("TypeOfSecurity", ((object)tr.TypeOfSecurity) ?? DBNull.Value),
                                 new SqlParameter("DPOrCLID", ((object)tr.DPOrCLID) ?? DBNull.Value),
                                 new SqlParameter("SecPhy", ((object)tr.SecPhy) ?? DBNull.Value),
                                 new SqlParameter("SecDemat", ((object)tr.SecDemat) ?? DBNull.Value),
                                 new SqlParameter("SecTotal", ((object)tr.SecTotal) ?? DBNull.Value),
                                 new SqlParameter("ReportID", ReportID),
                                 output).ToList();
                        }                       
                        foreach (FormAEducation ed in req.FormAEducation)
                        {
                            SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                            output.Direction = ParameterDirection.Output;

                            var result = db.Database.SqlQuery<FormAEducation>("SP_InsertFormAEducation " +
                                 " @InstName,  @ReportID, @Output out",
                                 new SqlParameter("InstName", ((object)ed.InstName) ?? DBNull.Value),
                                 //new SqlParameter("PastEmpName", ((object)ed.PastEmpName) ?? DBNull.Value),
                                 new SqlParameter("ReportID", ReportID),
                                 output).ToList();
                        }
                        foreach (FormAEmploymentDetail ed in req.FormAEmploymentDetail)
                        {
                            SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                            output.Direction = ParameterDirection.Output;

                            var result = db.Database.SqlQuery<FormAEmploymentDetail>("SP_InsertFormAEmploymentDetail " +
                                 " @PastEmpName, @ReportID, @Output out",
                                 //new SqlParameter("InstName", ((object)ed.InstName) ?? DBNull.Value),
                                 new SqlParameter("PastEmpName", ((object)ed.PastEmpName) ?? DBNull.Value),
                                 new SqlParameter("ReportID", ReportID),
                                 output).ToList();
                        }
                        //foreach (FormAEducationEmploymentDetail ed in req.FormAEducationEmploymentDetail)
                        //{
                        //    SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                        //    output.Direction = ParameterDirection.Output;

                        //    var result = db.Database.SqlQuery<FormAEducationEmploymentDetail>("SP_InsertFormAEducationEmploymentDetail " +
                        //         " @InstName, @PastEmpName, @ReportID, @Output out",
                        //         new SqlParameter("InstName", ((object)ed.InstName) ?? DBNull.Value),
                        //         new SqlParameter("PastEmpName", ((object)ed.PastEmpName) ?? DBNull.Value),
                        //         new SqlParameter("ReportID", ReportID),
                        //         output).ToList();
                        //}

                        if (0 < ReportID)
                        {

                            if (req.IsActive == 1)
                            {
                                EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                                      new SqlParameter("mailer", "FormASubmited")
                                      ).FirstOrDefault();

                                AllEmailsFormAUrl list = db.Database.SqlQuery<AllEmailsFormAUrl>("USP_FormASubmitMail @FormAID",
                                new SqlParameter("FormAID", req.FormAId)).FirstOrDefault();
                                //List<AllEmails> list = new List<AllEmails>();

                                //int emailcount = list.Count;
                                int successful = 0;
                                int failed = 0;
                                //string str = ConfigurationManager.AppSettings["FormAUrl"] + list.FormAID.ToString();

                                bool emailsent = Mailer.SendEmailAll(list.EmpID, list.EmployeeName, list.OfficialEmailId, data.EmailSubject.Replace("_TOKEN_", req.EmpCode), data.EmailContent.Replace("_NAME_", req.EmpName).Replace("_FormAID_", req.FormAId.ToString()).Replace("_TOKEN_", req.EmpCode).Replace("_DATE_", DateTime.Now.ToString("dd-MMM-yyyy")), data.Attachment, "FormASubmited");
                                if (emailsent)
                                {
                                    //Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");

                                    db.Database.ExecuteSqlCommand("USP_FormAUpdateMailURL @FormAID", new SqlParameter("FormAID", list.FormAID));

                                    successful++;
                                }
                                else
                                {
                                    //Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                                    failed++;
                                }
                            }

                            var _response = Request.CreateResponse(HttpStatusCode.OK, "Data Inserted Successfully");
                            return _response;
                        }
                        else
                        {
                            var _response = Request.CreateResponse(HttpStatusCode.OK, "Data Not Inserted");
                            return _response;
                        }

                    }
                    else
                    {
                        var _response = Request.CreateResponse(HttpStatusCode.InternalServerError, response);
                        return _response;
                    }

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }


        [ActionName("GetFormAReport")]
        [HttpPost]
        public HttpResponseMessage GetFormAReport([FromBody] GetFormAReportInput request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {//test
                    var _response = new ReportResponse();

                    //var result = db.Database.SqlQuery<GetFormAReportInput>("SP_GetFormAReport @PageNo, @CreatedBy",
                    //                    new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                    //                    new SqlParameter("CreatedBy", ((object)request.CreatedBy) ?? DBNull.Value)
                    //                    ).FirstOrDefault();

                    var result = db.Database.SqlQuery<GetFormAReportInput>("SP_GetFormAReport_New @PageNo, @CreatedBy",
                                       new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("CreatedBy", ((object)request.CreatedBy) ?? DBNull.Value)
                                       ).FirstOrDefault();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = JsonConvert.DeserializeObject<List<FormAReport>>(result.ReportFromA_Resp);
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }


        [AllRolesAuthorization(new int[] { 5,3 })]
        [ActionName("GetFormAReportFormAID")]
        [HttpPost]
        public HttpResponseMessage GetFormAReportFormAID([FromBody] GetFormAReportAidInput request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {//test
                    var _response = new ReportResponse();

                    var result = db.Database.SqlQuery<GetFormAReportAidInput>("SP_GetFormAReport_FormId @FormAID",
                                        new SqlParameter("FormAID", ((object)request.FormAID) ?? DBNull.Value)
                                        ).FirstOrDefault();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = JsonConvert.DeserializeObject<List<FormAReport>>(result.ReportFromA_Resp);
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        //[AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetFormEHeader")]
        [HttpPost]
        public HttpResponseMessage GetFormEHeader([FromBody] GetFormEHeaderInput request)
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
                    var _response = new ReportResponse();

                    //var result = db.Database.SqlQuery<FormEHeaderData>("USP_GetFormEHeader @RoleID,@TokenID",
                    //                    new SqlParameter("RoleID", ((object)request.RoleID) ?? DBNull.Value),
                    //                    new SqlParameter("TokenID", ((object)request.TokenID) ?? DBNull.Value)
                    //                    ).ToList();

                    
                    var result = db.Database.SqlQuery<FormEHeaderData>("USP_GetFormEHeader @RoleID,@TokenID,@PageNo,@StatusFilter,@FYFilter",
                    new SqlParameter("RoleID", ((object)request.RoleID) ?? DBNull.Value),
                    new SqlParameter("TokenID", ((object)request.TokenID) ?? DBNull.Value),
                    new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                    new SqlParameter("StatusFilter", ((object)request.StatusFilter) ?? DBNull.Value),
                    new SqlParameter("FYFilter", ((object)request.FYFilter) ?? DBNull.Value)
                    ).ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("FormEReport")]
        [HttpPost]

        public HttpResponseMessage FormEReport([FromBody] FormEinsReport req)
        {
            if (!ModelState.IsValid)
            {
                var response = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response;
            }
            if (req == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Request body is empty");
            }
            else
            {
                try
                {
                    string ReportName = "Form E_Report_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() +
                        DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();

                    SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 10);
                    returnCode.Direction = ParameterDirection.Output;

                    List<FormEinsReport> response = new List<FormEinsReport>();
                    response = db.Database.SqlQuery<FormEinsReport>("SP_InsertFormEDetails @EmpName, @Email, @PAN_No, @DIN," +
                        " @Designation, @EmpCode, @CompName, @Address, @Signature, @CreatedBy, @ReportName,@RegulatoryDeclaration,@ContraTradeDeclaration,@DiscloseDeclaration,@Remarks,@FormEID,@Output out ",
                                       new SqlParameter("EmpName", ((object)req.EmpName) ?? DBNull.Value),
                                       new SqlParameter("Email", ((object)req.Email) ?? DBNull.Value),
                                       new SqlParameter("PAN_No", ((object)req.PAN_No) ?? DBNull.Value),
                                       new SqlParameter("DIN", ((object)req.DIN) ?? DBNull.Value),
                                       new SqlParameter("Designation", ((object)req.Designation) ?? DBNull.Value),
                                       new SqlParameter("EmpCode", ((object)req.EmpCode) ?? DBNull.Value),
                                       new SqlParameter("CompName", ((object)req.CompName) ?? DBNull.Value),
                                       new SqlParameter("Address", ((object)req.Address) ?? DBNull.Value),
                                       new SqlParameter("Signature", ((object)req.Signature) ?? DBNull.Value),
                                       new SqlParameter("CreatedBy", ((object)req.CreatedBy) ?? DBNull.Value),
                                       new SqlParameter("ReportName", ReportName),
                                       new SqlParameter("RegulatoryDeclaration", (object)req.RegulatoryDeclaration),
                                       new SqlParameter("ContraTradeDeclaration", (object)req.ContraTradeDeclaration),
                                       new SqlParameter("DiscloseDeclaration", (object)req.DiscloseDeclaration),
                                       new SqlParameter("Remarks", req.Remarks),
                                       new SqlParameter("FormEID", (object)req.FormEID),
                                       returnCode).ToList();


                    db.Database.ExecuteSqlCommand("SP_UpdateFormEHeaderStatus @FormID,@IsActive,@ModifyBy",
                        new SqlParameter("FormID", req.FormEID),
                        new SqlParameter("IsActive", req.IsActive),
                        new SqlParameter("ModifyBy", req.EmpCode)
                        
                        );


                    if (!string.IsNullOrEmpty(returnCode.Value.ToString()) && 0 < (int)returnCode.Value)
                    {
                        int ReportID = (int)returnCode.Value;


                        foreach (FormEImmediateRelativeDetail imr in req.FormEImmediateRelativeDetail)
                        {
                            SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                            output.Direction = ParameterDirection.Output;

                            var result = db.Database.SqlQuery<FormAImmediateRelativeDetail>("SP_InsertFormEImmediateRelativeDetail " +
                                 " @Name, @MobNo, @Relationship, @SecApril ,@SecMarchBought, @SecMarchSold, @SecMarch, @DPOrCLID, @PAN_No, " +
                                 " @ReportID,@FormEID, @Output out",
                                 new SqlParameter("Name", ((object)imr.Name) ?? DBNull.Value),
                                 new SqlParameter("MobNo", ((object)imr.MobNo) ?? DBNull.Value),
                                 new SqlParameter("Relationship", ((object)imr.Relationship) ?? DBNull.Value),
                                 new SqlParameter("SecApril", ((object)imr.SecApril) ?? DBNull.Value),
                                 new SqlParameter("SecMarchBought", ((object)imr.SecMarchBought) ?? DBNull.Value),
                                 new SqlParameter("SecMarchSold", ((object)imr.SecMarchSold) ?? DBNull.Value),
                                 new SqlParameter("SecMarch", ((object)imr.SecMarch) ?? DBNull.Value),
                                 new SqlParameter("DPOrCLID", ((object)imr.DPOrCLID) ?? DBNull.Value),
                                 new SqlParameter("PAN_No", ((object)imr.PAN_No) ?? DBNull.Value),
                                 new SqlParameter("ReportID", ReportID),
                                 new SqlParameter("FormEID", (object)req.FormEID),
                                 output).ToList();
                        }

                        foreach (FormETrustedRelativeDetail tr in req.FormETrustedRelativeDetail)
                        {
                            SqlParameter output = new SqlParameter("@Output", SqlDbType.Int, 20);
                            output.Direction = ParameterDirection.Output;

                            var result = db.Database.SqlQuery<FormATrustedRelativeDetail>("SP_InsertFormETrustedRelativeDetail " +
                                 " @Name, @MobNo, @PAN_No, @Relationship, @TypeOfSecurity ,@DPOrCLID, @SecPhy, @SecDemat, @SecTotal," +
                                 " @ReportID,@FormEID, @Output out",
                                 new SqlParameter("Name", ((object)tr.Name) ?? DBNull.Value),
                                 new SqlParameter("MobNo", ((object)tr.MobNo) ?? DBNull.Value),
                                 new SqlParameter("PAN_No", ((object)tr.PAN_No) ?? DBNull.Value),
                                 new SqlParameter("Relationship", ((object)tr.Relationship) ?? DBNull.Value),
                                 new SqlParameter("TypeOfSecurity", ((object)tr.TypeOfSecurity) ?? DBNull.Value),
                                 new SqlParameter("DPOrCLID", ((object)tr.DPOrCLID) ?? DBNull.Value),
                                 new SqlParameter("SecPhy", ((object)tr.SecPhy) ?? DBNull.Value),
                                 new SqlParameter("SecDemat", ((object)tr.SecDemat) ?? DBNull.Value),
                                 new SqlParameter("SecTotal", ((object)tr.SecTotal) ?? DBNull.Value),
                                 new SqlParameter("ReportID", ReportID),
                                 new SqlParameter("FormEID", (object)req.FormEID),
                                 output).ToList();
                        }


                        if (0 < ReportID)
                        {

                            if (req.IsActive == 1)
                            {
                                EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                                      new SqlParameter("mailer", "FormESubmited")
                                      ).FirstOrDefault();

                                AllEmailsFormEUrl list = db.Database.SqlQuery<AllEmailsFormEUrl>("USP_FormESubmitMail @FormAID",
                                new SqlParameter("FormAID", req.FormEID)).FirstOrDefault();
                                //List<AllEmails> list = new List<AllEmails>();

                                //int emailcount = list.Count;
                                int successful = 0;
                                int failed = 0;
                                //string str = ConfigurationManager.AppSettings["FormAUrl"] + list.FormAID.ToString();

                                bool emailsent = Mailer.SendEmailAll(list.EmpID, list.EmployeeName, list.OfficialEmailId, data.EmailSubject.Replace("_TOKEN_", req.EmpCode), data.EmailContent.Replace("_NAME_", req.EmpName).Replace("_FormAID_", req.FormEID.ToString()).Replace("_TOKEN_", req.EmpCode).Replace("_DATE_", DateTime.Now.ToString("dd-MMM-yyyy")), data.Attachment, "FormESubmited");
                                if (emailsent)
                                {
                                    //Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");

                                    //db.Database.ExecuteSqlCommand("USP_FormAUpdateMailURL @FormAID", new SqlParameter("FormAID", list.FormAID));

                                    db.Database.ExecuteSqlCommand("USP_FormEUpdateMailURL @FormEID", new SqlParameter("FormEID", req.FormEID));

                                    successful++;
                                }
                                else
                                {
                                    //Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                                    failed++;
                                }
                            }




                            var _response = Request.CreateResponse(HttpStatusCode.OK, "Data Inserted Successfully");
                            return _response;

                        }
                        else
                        {
                            var _response = Request.CreateResponse(HttpStatusCode.OK, "Data Not Inserted");
                            return _response;
                        }

                    }
                    else
                    {
                        var _response = Request.CreateResponse(HttpStatusCode.InternalServerError, response);
                        return _response;
                    }

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        //[AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetFormEReport")]
        [HttpPost]
        public HttpResponseMessage GetFormEReport([FromBody] GetFormEReportInput request)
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
                    var _response = new ReportResponse();

                    //var result = db.Database.SqlQuery<GetFormEReportInput>("SP_GetFormEReport @PageNo, @CreatedBy,@FormEID",
                    //                    new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                    //                    new SqlParameter("CreatedBy", ((object)request.CreatedBy) ?? DBNull.Value),
                    //                    new SqlParameter("FormEID", ((object)request.FormEID) ?? DBNull.Value)
                    //                    ).FirstOrDefault();
                    var result = db.Database.SqlQuery<GetFormEReportInput>("SP_GetFormEReport  @TokenID,@FormEID",
                                        //new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                                        new SqlParameter("TokenID", ((object)request.TokenID) ?? DBNull.Value),
                                        new SqlParameter("FormEID", ((object)request.FormEID) ?? DBNull.Value)
                                        ).FirstOrDefault();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = JsonConvert.DeserializeObject<List<FormEReport>>(result.ReportFromE_Resp);
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetEmployeeAndDematAccDetail")]
        [HttpPost]
        public HttpResponseMessage GetEmployeeAndDematAccDetail([FromBody] GetEmpDematDetailInput request)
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
                    var _response = new ReportResponse();

                    var result = db.Database.SqlQuery<GetEmpDematDetail>("SP_GetEmployeeAndDematAccDetail @TokenID",
                                        new SqlParameter("TokenID", ((object)request.TokenID) ?? DBNull.Value)
                                        //,new SqlParameter("FormAId", ((object)request.FormAId) ?? DBNull.Value)
                                        ).ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }


        [ActionName("GetEmployeeAndDematAccDetailFormE")]
        [HttpPost]
        public HttpResponseMessage GetEmployeeAndDematAccDetailFormE([FromBody] GetEmpDematDetailInput request)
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
                    var _response = new ReportResponse();

                    var result = db.Database.SqlQuery<GetEmpDematDetailFormE>("SP_GetEmployeeAndDematAccDetailFormE @TokenID",
                                        new SqlParameter("TokenID", ((object)request.TokenID) ?? DBNull.Value)
                                        //,new SqlParameter("FormAId", ((object)request.FormAId) ?? DBNull.Value)
                                        ).ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }


        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetFormAHeader")]
        [HttpPost]
        public HttpResponseMessage GetFormAHeader([FromBody] GetFormAHeaderInput request)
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
                    var _response = new ReportResponse();

                    var result = db.Database.SqlQuery<FormAHeaderData>("USP_GetFormAHeader @RoleID,@TokenID",
                                        new SqlParameter("RoleID", ((object)request.RoleID) ?? DBNull.Value),
                                        new SqlParameter("TokenID", ((object)request.TokenID) ?? DBNull.Value)
                                        ).ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

            }
        }



        


        [HttpPost, ActionName("GetViolationSummaryReport")]
        public HttpResponseMessage GetViolationSummaryReport([FromBody]ViolationSummaryReportInput req)
        {
            try
            {
                var response = new KarvyResponse();
                if (req == null)
                {
                    response = new KarvyResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" };
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }

                using (var db = new esopdbEntities())
                {
                    List<ViolationSummaryReportRes> result = new List<ViolationSummaryReportRes>();
                    result = db.Database.SqlQuery<ViolationSummaryReportRes>("SP_GetViolationSummaryReport @PageNo, @EmpOrRelID, " +
                        " @FromDate, @ToDate, @ViolationType, @ViolationStatusID, @PAN_No",
                              new SqlParameter("PageNo", (object)req.PageNo ?? DBNull.Value),
                              new SqlParameter("EmpOrRelID", (object)req.EmpOrRelID ?? DBNull.Value),
                              new SqlParameter("FromDate", (object)req.FromDate ?? DBNull.Value),
                              new SqlParameter("ToDate", (object)req.ToDate ?? DBNull.Value),
                              new SqlParameter("ViolationType", (object)req.ViolationType ?? DBNull.Value),
                              new SqlParameter("ViolationStatusID", (object)req.ViolationStatusID ?? DBNull.Value),
                              new SqlParameter("PAN_No", (object)req.PAN_No ?? DBNull.Value)).ToList();

                    var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                    return _response;

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        #region Accounts Reports
        [AllRolesAuthorization(new int[] {  4, 7})]
        [HttpPost, ActionName("GetESOPAccountsSummary")]
        public HttpResponseMessage GetESOPAccountsSummary([FromBody]ViolationSummaryReportInput req)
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
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<ESOPAccountsSummary>("sp_getESOPSummaryAccounts @PageNo",
                                        new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value)).ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpPost, ActionName("GetESOPAccountsSummaryDetails")]
        public HttpResponseMessage GetESOPAccountsSummaryDetails([FromBody]EsopAccountSummaryReq req)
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
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<EsopSummaryDays>("sp_getESOPSummaryAccounts_Details_1 @PageNo,@P_Year,@P_Month",
                                        new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                                        new SqlParameter("P_Year", ((object)req.Year) ?? DBNull.Value),
                                        new SqlParameter("P_Month", ((object)req.Month) ?? DBNull.Value)).ToList();


                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpPost, ActionName("GetESOPAccountsSummaryDetailsMonth")]
        public HttpResponseMessage GetESOPAccountsSummaryDetailsMonth([FromBody]EsopAccountSummaryReq req)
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
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<EsopSummaryMonth>("sp_getESOPSummaryAccounts_Details_Month @PageNo,@P_Year",
                                        new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                                        new SqlParameter("P_Year", ((object)req.Year) ?? DBNull.Value)).ToList();


                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpPost, ActionName("GetESOPAccountsOutstanding")]
        public HttpResponseMessage GetESOPAccountsOutstanding([FromBody]ESOPAccountsOptionsTrackingRequest req)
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
                    int schemeid;
                    if (req.schemename == "")
                        req.schemename = null;
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 544000;
                    var result = db.Database.SqlQuery<ESOPAccountsOutstandingDtl>("sp_GetESOPAccountsOutstandingbySCMID @PageNo,@schemename",
                                        new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                                        new SqlParameter("schemename", ((object)req.schemename) ?? DBNull.Value)).ToList();

                    List<ESOPAccountsOutstandingDtl> lFilter = new List<ESOPAccountsOutstandingDtl>();
                    List<ESOPAccountsOutstandingResponse> lResponse = new List<ESOPAccountsOutstandingResponse>();
                    List<ESOPAccountsOutstandingResponse> response = new List<ESOPAccountsOutstandingResponse>();

                    var lst = (from s in result
                               select new { s.SchemeID, s.GrantDate }).Distinct().ToList();

                    var sresult = new List<ESOPAccountsOutstandingDtl>();

                    for (int i = 0; i < lst.Count; i++)
                    {
                        try
                        {
                            sresult = (from s in result
                                       where s.SchemeID == lst[i].SchemeID
                                       select s).ToList();

                            lResponse.Add(new ESOPAccountsOutstandingResponse
                            {
                                Details = sresult,
                                GrantName = sresult[0].GrantName,
                                GrantDate = sresult[0].GrantDate
                            });
                        }
                        catch(Exception e)
                        {

                        }
                        


                    }
                   
                    if (0 < result.Count)
                    {
                        _response.Count = lResponse.Count;
                        _response.ResponseData = lResponse;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError,"");

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpGet, ActionName("GetESOPAccountsSchemeDetails")]
        public HttpResponseMessage GetESOPAccountsSchemeDetails()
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
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<EsopAccountsSchemeMst>("sp_getESOPAccounts_SchemeMst").ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpPost, ActionName("GetESOPAccountsOptionTrackingMain")]
        public HttpResponseMessage GetESOPAccountsOptionTrackingMain([FromBody] ESOPAccountsOptionsTrackingRequest req)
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
                    ESOPAccountsOptionsTrackingResponse res = new ESOPAccountsOptionsTrackingResponse();
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    List<ESOPOptionsTrackingDay> FinalResult = new List<ESOPOptionsTrackingDay>();
                    if (req.schemename == "")
                    {
                        FinalResult = db.Database.SqlQuery<ESOPOptionsTrackingDay>("usp_GetESOPAccountALL").ToList();
                    }
                    else
                    {
                        FinalResult = db.Database.SqlQuery<ESOPOptionsTrackingDay>("sp_GetESOPAccounts_24112020 @PageNo, @schemename,@year,@month",
                                        //var result = db.Database.SqlQuery<ESOPOptionsTrackingDay>("sp_GetESOPAccountsOptionsTracking_Daywise @PageNo,@schemename,@year,@month",
                                        new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                                        new SqlParameter("schemename", ((object)req.schemename) ?? DBNull.Value),
                                        new SqlParameter("year", ((object)req.year) ?? DBNull.Value),
                                        new SqlParameter("month", ((object)req.month) ?? DBNull.Value)
                                        ).ToList();
                    }

                    //var result = db.Database.SqlQuery<ESOPOptionsTrackingDay>("sp_GetESOPAccounts_24112020 @PageNo, @schemename,@year,@month",
                    ////var result = db.Database.SqlQuery<ESOPOptionsTrackingDay>("sp_GetESOPAccountsOptionsTracking_Daywise @PageNo,@schemename,@year,@month",
                    //                   new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                    //                   new SqlParameter("schemename", ((object)req.schemename) ?? DBNull.Value),
                    //                   new SqlParameter("year", ((object)req.year) ?? DBNull.Value),
                    //                   new SqlParameter("month", ((object)req.month) ?? DBNull.Value)
                    //                   ).ToList();




                    if (0 < FinalResult.Count)
                    {
                        //res.GrantDate = result[0].GrantDate;
                        res.Details = FinalResult;
                        _response.Count = FinalResult.Count;
                        _response.ResponseData = res;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = FinalResult.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");



                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpPost, ActionName("GetESOPAccountsOptionTrackingQuarter")]
        public HttpResponseMessage GetESOPAccountsOptionTrackingQuarter([FromBody]ESOPAccountsOptionsTrackingRequest req)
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
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<ESOPOptionsTrackingQuarter>("sp_GetESOPAccountsOptionsTracking_Quarterwise @PageNo,@id,@schemename,@year,@month",
                                       new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                                       new SqlParameter("id", ((object)req.id) ?? DBNull.Value),
                                       new SqlParameter("schemename", ((object)req.schemename) ?? DBNull.Value),
                                       new SqlParameter("year", ((object)req.year) ?? DBNull.Value),
                                       new SqlParameter("month", ((object)req.month) ?? DBNull.Value)
                                       ).ToList();


                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpPost, ActionName("GetESOPAccountsOptionTrackingMonth")]
        public HttpResponseMessage GetESOPAccountsOptionTrackingMonth([FromBody]ESOPAccountsOptionsTrackingRequest req)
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
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<ESOPOptionsTrackingQuarter>("sp_GetESOPAccountsOptionsTracking_Monthwise @PageNo,@id,@schemename,@year",
                                       new SqlParameter("PageNo", ((object)req.PageNo) ?? DBNull.Value),
                                       new SqlParameter("id", ((object)req.id) ?? DBNull.Value),
                                       new SqlParameter("schemename", ((object)req.schemename) ?? DBNull.Value),
                                       new SqlParameter("year", ((object)req.year) ?? DBNull.Value)
                                       ).ToList();


                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 4, 7 })]
        [HttpGet, ActionName("GetESOPOptionTrackingYear")]
        public HttpResponseMessage GetESOPOptionTrackingYear()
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
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<ESOPAccountsOptionsTrackingRequest>("sp_getESOPAccounts_getYear").ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1,2, 3,4,5,6,7,8,9,10,11 })]
        [HttpPost, ActionName("GetGrantsList")]
        public IHttpActionResult GetGrantsList([FromBody] OptionsAboutToLapseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<GrantListNew> response = db.Database.SqlQuery<GrantListNew>("sp_GetGrantsList @Token", new SqlParameter("Token", request.Token)).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
        }
        #endregion

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetMMAnnualReport")]
        [HttpPost]
        public IHttpActionResult GetAnnualReport()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<AnnualReport> response = db.Database.SqlQuery<AnnualReport>("USP_AnnaulReportPath").ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetGrantLetters")]
        [HttpPost]
        public IHttpActionResult GetGrantLetters([FromBody]GrantLetterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<GrantLetterResponse> response = db.Database.SqlQuery<GrantLetterResponse>("USP_GetGrantLetters @Token",
                        new SqlParameter("Token", request.Token)
                        ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        //[START] Feedback sprint 3
        [AllRolesAuthorization(new int[] { 2, 8, 9, 10, 11, 1, 3, 4, 5, 6, 7 })]
        [ActionName("SubmitFeedback")]
        [HttpPost]
        public IHttpActionResult SubmitFeedback([FromBody] FeedbackRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<FeedbackResponse> response = new List<FeedbackResponse>();
                    response = db.Database.SqlQuery<FeedbackResponse>("usp_SubmitFeedback @TokenNumber,@Rating,@Comment,@Browser,@Device,@Screen", 
                       new SqlParameter ("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                       new SqlParameter("Rating", ((object)request.Rating) ?? DBNull.Value),
                       new SqlParameter("Comment", ((object)request.Comment) ?? DBNull.Value),
                       new SqlParameter("Screen", ((object)request.Screen) ?? DBNull.Value),
                       new SqlParameter("Browser", ((object)request.Browser) ?? DBNull.Value),
                       new SqlParameter("Device", ((object)request.Device) ?? DBNull.Value)).ToList();

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 2,8,9,10,11,1,3,4,5,6,7 })]
        [ActionName("GetFeedbackReport")]
        [HttpPost]
        public IHttpActionResult GetFeedbackReport([FromBody] FeedbackRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<FeedbackResponse> response = new List<FeedbackResponse>();
                    response = db.Database.SqlQuery<FeedbackResponse>("usp_GetFeedbackReport @PageNo, @StartDate,@EndDate ,@TokenNumber,@Rating",
                        new SqlParameter("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                        new SqlParameter("PageNo", ((object)request.PageNo) ?? DBNull.Value),
                          new SqlParameter("Rating", ((object)request.Rating) ?? DBNull.Value),
                        new SqlParameter("StartDate", ((object)request.StartDate) ?? DBNull.Value),
                        new SqlParameter("EndDate", ((object)request.EndDate) ?? DBNull.Value)
                        ).ToList();
                                       
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        //[END] Feedback sprint 3


        // [REPORTS] employee

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11, 3, 4, 5, 6, 7 })]
        [ActionName("GrantOptionStatusReport")]
        [HttpPost]
        public HttpResponseMessage GrantOptionStatusReport([FromBody] GrantOptionStatusReportRequest request)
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
                    
                    List<GrantOptionStatusReportResponse> response = new List<GrantOptionStatusReportResponse>();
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
                    response = db.Database.SqlQuery<GrantOptionStatusReportResponse>("uspGetGrantStatusReport @TokenNumber, @PageStart,  @searchVal",
                      new SqlParameter("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                      new SqlParameter("PageStart", ((object)request.PageStart) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)).ToList();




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

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11, 3, 4, 5, 6, 7 })]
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
                    List<LapsedCancelledOptionsReportResponse> response = new List<LapsedCancelledOptionsReportResponse>();
                    string schemesearch=null;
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
                    response = db.Database.SqlQuery<LapsedCancelledOptionsReportResponse>("usp_GetLapsedCancelledOptions @TokenNumber, @PageStart, @PageSize,  @searchVal",
                      new SqlParameter("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                      new SqlParameter("PageStart", ((object)request.PageStart) ?? DBNull.Value),
                      new SqlParameter("PageSize", ((object)request.PageSize) ?? DBNull.Value),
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


        [ActionName("ExerciseHistoryReport")]
        [HttpPost]
        public HttpResponseMessage ExerciseHistoryReport([FromBody] ExerciseHistoryRequest request)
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
                    List<ExerciseHistoryResponse> response = new List<ExerciseHistoryResponse>();
                    response = db.Database.SqlQuery<ExerciseHistoryResponse>("uspGetExerciseHistoryByToken @TokenNumber, @PageStart",
                      new SqlParameter("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                      new SqlParameter("PageStart", ((object)request.PageStart) ?? DBNull.Value)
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



        [ActionName("BonusReport")]
        [HttpPost]
        public HttpResponseMessage BonusReport([FromBody] BonusReportRequest request)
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
                    List<BonusReportResponse> response = new List<BonusReportResponse>();
                    string schemesearch=null;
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
                    response = db.Database.SqlQuery<BonusReportResponse>("[dbo].[uspGetBonusReport] @TokenNumber, @PageStart,  @searchVal",
                      new SqlParameter("TokenNumber", ((object)request.TokenNumber) ?? DBNull.Value),
                      new SqlParameter("PageStart", ((object)request.PageStart) ?? DBNull.Value),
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

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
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
                    List<GetVestedOptionsResponse> response = new List<GetVestedOptionsResponse>();
                    response = db.Database.SqlQuery<GetVestedOptionsResponse>("[dbo].[sp_getVestedOptionsHistoryVestingWiseReport]  @pageStart, @EmpID,@grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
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

                  foreach(GetVestedOptionsResponse item in response)
                    {
                        if(item.OptionVestedAndUnExercised==0)
                        {
                            item.ExpiringInDays = 0;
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


        [AllRolesAuthorization(new int[] { 1,2,3,4,5,6,7,8,9,10,11 })]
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

                    List<GetUnvestedOptionsResponse> response = new List<GetUnvestedOptionsResponse>();
                    response = db.Database.SqlQuery<GetUnvestedOptionsResponse>("[dbo].[sp_getUnvestedOptionsHistoryVestingWiseReport]  @pageStart, @EmpID,@grantStartDate, @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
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

                    foreach(GetUnvestedOptionsResponse item in response)
                    {
                        if(item.UnvestedOption==0)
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

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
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
                    List<GetNotExercisedOptionsResponse> response = new List<GetNotExercisedOptionsResponse>();
                    response = db.Database.SqlQuery<GetNotExercisedOptionsResponse>("[dbo].[sp_getNotExercisedOptionsHistoryVestingWiseReport]  @pageStart, @EmpID,@searchVal",
                        
                        // @grantEndDate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                   //    new SqlParameter("grantStartDate", ((object)request.grantStartDate) ?? DBNull.Value),
                                       //new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)schemesearch) ?? DBNull.Value)
                                       //new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                                       //new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                                       //new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
                                       //new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
                                       //new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
                                       //new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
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

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("ReportsContent")]
        [HttpPost]
        public IHttpActionResult ReportsContent([FromBody] ReportsContentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                ReportsContentResponse response = new ReportsContentResponse();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[uspReportsContent]";
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = request.TokenNumber;

                command.Parameters.Add(param);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                List<TotalVestedContent> vested = new List<TotalVestedContent>();
                vested = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<TotalVestedContent>(reader).ToList();

                reader.NextResult();

                List<TotalUnvestedContent> unvested = new List<TotalUnvestedContent>();
                unvested = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<TotalUnvestedContent>(reader).ToList();

                reader.NextResult();

                List<TotalNotExercisedContent> notexercised = new List<TotalNotExercisedContent>();
                notexercised = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<TotalNotExercisedContent>(reader).ToList();

                reader.NextResult();               

                List<TotalExercisedContent> exercised = new List<TotalExercisedContent>();
                exercised = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<TotalExercisedContent>(reader).ToList();                

                reader.NextResult();

                List<TotalLapsedContent> lapse = new List<TotalLapsedContent>();
                lapse = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<TotalLapsedContent>(reader).ToList();

                reader.NextResult();

                List<TotalBonusContent> bonus = new List<TotalBonusContent>();
                bonus = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<TotalBonusContent>(reader).ToList();

                response.totalvestedcontent = vested;
                response.totalunvestedcontent = unvested;
                response.totalnotexercisedcontent = notexercised;
                response.totalexercisedcontent = exercised;
                response.totallapsedcontent = lapse;
                response.totalbonuscontent = bonus;                

                return Ok(response);
               
            }
        }


        // [REPORTS] employee


        //[HR New]

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("TrustGrantSummaryReportNew")]
        [HttpPost]
        public HttpResponseMessage TrustGrantSummaryReportNew([FromBody] EmpSchemeSummaryRequest request)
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
                    List<TrustGrantSummaryResponse> response = new List<TrustGrantSummaryResponse>();
                    db.Database.CommandTimeout = 3 * 60;
                    response = db.Database.SqlQuery<TrustGrantSummaryResponse>("sp_getTrustGrantSummaryReportTest @pageStart, @EmpID, @grantStartDate, @grantEndDate,@grantdate, @searchVal",
                                       new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("grantdate", ((object)request.GrantDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();


                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }

        [AllRolesAuthorization(new int[] {1, 3 })]
        [ActionName("TrustVestingWiseReportNew")]
        [HttpPost]
        public HttpResponseMessage TrustVestingWiseReportNew([FromBody] EmpSchemeSummaryRequest request)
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
                    db.Database.CommandTimeout = 3 * 60;
                    request.EmpId = null;
                    List<TrustVestingWiseResponse> response = new List<TrustVestingWiseResponse>();
                    response = db.Database.SqlQuery<TrustVestingWiseResponse>("[dbo].[sp_getTrustVestingWiseReportTest] @pageStart, @EmpID, @grantStartDate, @grantEndDate,@grantdate, @searchVal,  @vestingStartDate,@vestingEndDate, @expiryStartDate,@expiryEndDate, @EmployeeId, @SchemeName",
                                         new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("grantStartDate", ((object)request.GrantStartDate) ?? DBNull.Value),
                                       new SqlParameter("grantEndDate", ((object)request.GrantEndDate) ?? DBNull.Value),
                                       new SqlParameter("grantdate", ((object)request.GrantDate) ?? DBNull.Value),
                                       new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value),
                                       new SqlParameter("vestingStartDate", ((object)request.VestedStartDate) ?? DBNull.Value),
                                       new SqlParameter("vestingEndDate", ((object)request.VestedEndDate) ?? DBNull.Value),
                                       new SqlParameter("expiryStartDate", ((object)request.ExpiryStartDate) ?? DBNull.Value),
                                       new SqlParameter("expiryEndDate", ((object)request.ExpiryEndDate) ?? DBNull.Value),
                                       new SqlParameter("EmployeeId", ((object)request.EmployeeId) ?? DBNull.Value),
                                       new SqlParameter("SchemeName", ((object)request.SchemeNo) ?? DBNull.Value)
                                       ).ToList();
                    var _response = Request.CreateResponse(HttpStatusCode.OK, response);
                    //_response.Headers.Add("authtoken", authtoken);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }

            }
        }


        [AllRolesAuthorization(new int[] { 2, 8, 9, 10, 11, 1, 3, 4, 5, 6, 7 })]
        [ActionName("GetVideoTraing")]
        [HttpPost]
        public IHttpActionResult GetVideoTraing()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<VideoTraning> response = db.Database.SqlQuery<VideoTraning>("USP_VideoTraining").ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [ActionName("GetTrustBeneficiaryApproval")]
        [HttpPost]
        public IHttpActionResult GetTrustBeneficiaryApproval([FromBody] GetApproval request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GetPen getPen = new GetPen();
                    List<GetPendingNew> getResponseP = new List<GetPendingNew>();
                    getResponseP = db.Database.SqlQuery<GetPendingNew>(
                                        "uspGetListPendingApproval_Beneficiary @PageNo,@Search,@BenStatus",
                                 new SqlParameter("@PageNo", (object)request.PageNo ?? DBNull.Value),
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value),
                                 new SqlParameter("@BenStatus", (object)request.BenStatus ?? DBNull.Value)
                                        ).ToList();

                    if (getResponseP.Count > 0)
                    {
                        getPen.getPendingNew = getResponseP;
                        getPen.Message = "Success";
                        getPen.Count = Convert.ToInt32(getResponseP[0].TotalRows);

                    }

                    else
                    {
                        getPen.getPendingNew = null;
                        getPen.Count = 0;
                        getPen.Message = "No record found";
                    }

                    return Ok(getPen);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }


        [ActionName("GetTrustBeneficiaryApprovalReports")]
        [HttpPost]
        public IHttpActionResult GetTrustBeneficiaryApprovalReports([FromBody] GetApproval request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GetPen getPen = new GetPen();
                    List<GetPendingNew> getResponseP = new List<GetPendingNew>();
                    getResponseP = db.Database.SqlQuery<GetPendingNew>(
                                        "uspGetListPendingApproval_BeneficiaryReports @Search,@BenStatus",
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value),
                                 new SqlParameter("@BenStatus", (object)request.BenStatus ?? DBNull.Value)
                                        ).ToList();

                    if (getResponseP.Count > 0)
                    {
                        getPen.getPendingNew = getResponseP;
                        getPen.Message = "Success";
                        // getPen.Count = Convert.ToInt32(getResponseP[0].TotalRows);

                    }

                    else
                    {
                        getPen.getPendingNew = null;
                        // getPen.Count = 0;
                        getPen.Message = "No record found";
                    }

                    return Ok(getPen);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }
    }
}


