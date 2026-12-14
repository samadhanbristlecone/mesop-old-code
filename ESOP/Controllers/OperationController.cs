using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ESOP.Helper;
using ESOP.Models;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Configuration;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1, 4, 7 })]
    public class OperationController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("FairValueDetails")]
        [HttpPost]
        public IHttpActionResult FairValueDetails()
        {
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}
            //else
            //{
            //    EsopStatus esop = new EsopStatus();

            //    var command = db.Database.Connection.CreateCommand();
            //    command.CommandText = "[dbo].[FairValues]";// + req.year+","+ req.month+","+ req.tokenid;
            //    command.CommandType = CommandType.StoredProcedure;

            //    db.Database.Connection.Open();

            //    var reader = command.ExecuteReader();

            //    List<Fairvalues> RGMResp = new List<Fairvalues>();
            //    RGMResp = ((IObjectContextAdapter)db)
            //    .ObjectContext
            //    .Translate<Fairvalues>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

            //    if (RGMResp.Count != 0)
            //    {
            //        RGMResp = RGMResp.ToList();
            //        return Ok(RGMResp);
            //    }

            //    else
            //        return Ok("Schemes DoesNot Exist");
            //}
            SqlConnection connection = null;
            connection = new SqlConnection("Data Source=esopdbsrvdr01.database.windows.net;Initial Catalog=esopdb-DR01 ; uid=dbadmin; pwd=SkDPAevaJ4BBSsJ3");
            SqlConnection con = connection;
            SqlCommand cmd;
            SqlDataAdapter da;
            DataSet ds;
            DataTable dt;



            con.Open();
            cmd = new SqlCommand("FairValues", con);


            cmd.CommandType = CommandType.StoredProcedure;
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            dt = ds.Tables[0];

            if (dt.Rows.Count != 0)
            {

                return Ok(dt);
            }
            else
                return Ok("Schemes DoesNot Exist");

        }

        [ActionName("CurrentQtr")]
        [HttpPost]
        public IHttpActionResult CurrentQtr()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    var cmd = db.Database.Connection.CreateCommand();
                    cmd.CommandText = "[dbo].[Usp_GetDematStatusDate]";
                    cmd.CommandType = CommandType.StoredProcedure;

                    db.Database.Connection.Open();

                    var reader = cmd.ExecuteReader();

                    List<string> ListOfEndOfQtrDate = new List<string>();
                    ListOfEndOfQtrDate = ((IObjectContextAdapter)db).ObjectContext.Translate<string>(reader).ToList();
                    ListResponsData response = new ListResponsData();

                    if (ListOfEndOfQtrDate.Count != 0)
                    {
                        response.CapturedDate = ListOfEndOfQtrDate.FirstOrDefault(); //Latest Quater for selection and display
                        response.ListOfQtr = ListOfEndOfQtrDate; //List of Quater for dropdown
                        return Ok(response);
                    }

                    else
                        return Ok("Data not found");
                }
            }
            catch (Exception ex) {
                return InternalServerError(ex);
            }
        }


        [ActionName("AccountStatus")]
        [HttpPost]
        public IHttpActionResult AccountStatus([FromBody] ShareStatusDate req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[Usp_GetDematStatus]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedQtr";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = req.CapturedDate;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();

                    var reader = command.ExecuteReader();

                    List<ShareStatus> RGMResp = new List<ShareStatus>();
                    RGMResp = ((IObjectContextAdapter)db).ObjectContext.Translate<ShareStatus>(reader).ToList();

                    ListResponsData response = new ListResponsData();
                    if (RGMResp.Count != 0)
                    {
                        response.CapturedDate = req.CapturedDate; //Latest Quater for selection and display
                        response.ResponseData = RGMResp;
                        return Ok(response);
                    }

                    else
                        return Ok("Accounts and Shares DoesNot Exist");
                }
            }
            catch (Exception ex)
            {
                return ResponseMessage(Request.CreateErrorResponse(HttpStatusCode.InternalServerError,"Failed, Details:" , null));
            }

        }



        [ActionName("TransactionLog")]
        [HttpPost]
        public IHttpActionResult TransactionLog([FromBody] ShareStatusDate req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[Usp_Sharetranlog]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedQtr";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = req.CapturedDate;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();

                    var reader = command.ExecuteReader();

                    List<TranLogDetails> RGMResp = new List<TranLogDetails>();

                    RGMResp = ((IObjectContextAdapter)db).ObjectContext.Translate<TranLogDetails>(reader).ToList();

                    if (RGMResp.Count != 0)
                    {
                        return Ok(RGMResp);
                    }

                    else
                        return Ok("Schemes DoesNot Exist");
                }
            }catch(Exception ex)
            {
                return InternalServerError();
            }
        }


        [ActionName("Addadditionalshare")]
        [HttpPost]
        public IHttpActionResult Addadditionalshare([FromBody] AdditionalShare addshare)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[usp_Addadditionalshares]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@DematAccounts";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = addshare.DematAccounts;
                    //param.Value = "1202510000007157";

                    DbParameter param1 = command.CreateParameter();
                    param1.ParameterName = "@NoofShares";
                    param1.DbType = DbType.Int64;
                    param1.Direction = ParameterDirection.Input;
                    param1.Value = addshare.NoofShares;
                    //param1.Value = 275255;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@PersharePrice";
                    param2.DbType = DbType.Double;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = addshare.PersharePrice;
                    //param2.Value = 10.2;

                    //param3.Value = DateTime.Now.Date;
                    command.Parameters.Add(param);
                    command.Parameters.Add(param1);
                    command.Parameters.Add(param2);

                    db.Database.Connection.Open();

                    var reader = command.ExecuteReader();

                    List<ResponseResult> RGMResp = new List<ResponseResult>();
                    RGMResp = ((IObjectContextAdapter)db).ObjectContext.Translate<ResponseResult>(reader).ToList();

                    if (0 < RGMResp.Count)
                    {
                        return Ok(RGMResp);
                    }
                    else
                    {
                        return Ok("Schemes DoesNot Exist");
                    }
                }
            }
            catch (Exception ex)
            {
                return InternalServerError();
            }
        }


        [ActionName("OverallFYAccountBalance")]
        [HttpPost]
        public HttpResponseMessage OverallFYAccountBalance([FromBody] ShareStatusDate req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    //var result = db.Database.SqlQuery<OverallBalanceRes>("SP_OverallFYAccountBalance @SelectedFY",
                    //new SqlParameter("SelectedFY", (object)req.SelectedFY ?? DBNull.Value)).ToList();

                    var result = db.Database.SqlQuery<OverallBalanceRes>("SP_OverallFYAccountBalanceNew").ToList();

                    var _response = new AccountResponseNew();
                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        _response.UpdatedTillQuarter = result[0].UpdatedTillQuarter;
                        _response.FY = result[0].FY;
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }

        [ActionName("GetCurrentOutstandingEntries")]
        [HttpPost]
        public HttpResponseMessage GetCurrentOutstandingEntries()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    //var result = db.Database.SqlQuery<OverallBalanceRes>("SP_OverallFYAccountBalance @SelectedFY",
                    //new SqlParameter("SelectedFY", (object)req.SelectedFY ?? DBNull.Value)).ToList();

                    var result = db.Database.SqlQuery<OutstandingEntry>("usp_GetCurrentOutstandingEntries").ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("AccountStatusOfSharesByVolAndValue")]
        [HttpPost]
        public HttpResponseMessage AccountStatusOfSharesByVolAndValue([FromBody] ShareStatusDate req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_AccountStatusOfSharesByVolAndValue]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedFY";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = req.SelectedFY;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    AccountStatusOfSharesByVolAndValueRes results = new AccountStatusOfSharesByVolAndValueRes();
                    var byVolume = new List<AccountStatusOfSharesByVolume>();
                    byVolume = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountStatusOfSharesByVolume>(reader).ToList();
                    reader.NextResult();
                    var byValue = new List<AccountStatusOfSharesByValue>();
                    byValue = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountStatusOfSharesByValue>(reader).ToList();

                    results.AccountStatusOfSharesByValue = new List<AccountStatusOfSharesByValue>(byValue);
                    results.AccountStatusOfSharesByVolume = new List<AccountStatusOfSharesByVolume>();

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = results;
                        _response.Message = "Successful";
                        
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError,"");
            }
        }

        [ActionName("AccountStatusLiability")]
        [HttpPost]
        public HttpResponseMessage AccountStatusLiability([FromBody] ShareStatusDate req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_AccountStatusOfShareLiabiltyNew]";
                    command.CommandType = CommandType.StoredProcedure;

                    //DbParameter param = command.CreateParameter();
                    //param.ParameterName = "@SelectedFY";
                    //param.DbType = DbType.String;
                    //param.Direction = ParameterDirection.Input;
                    //param.Value = req.SelectedFY;

                    //command.Parameters.Add(param);

                    var newcommand = db.Database.Connection.CreateCommand();
                    newcommand.CommandText = "[dbo].[SP_LiabilityBreakupDetailsNew]";
                    newcommand.CommandType = CommandType.StoredProcedure;

                    //DbParameter param2 = newcommand.CreateParameter();
                    //param2.ParameterName = "@SelectedFY";
                    //param2.DbType = DbType.String;
                    //param2.Direction = ParameterDirection.Input;
                    //param2.Value = req.SelectedFY;

                    //newcommand.Parameters.Add(param2);
                    
                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();
                    var newreader = newcommand.ExecuteReader();

                    var result = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountStatusLiabilityRes>(reader).FirstOrDefault();

                    if (newreader != null) //Shares Breakup Details
                    {
                        result.VestedBreakupDetail = ((IObjectContextAdapter)db).ObjectContext.Translate<BreakupDetail>(newreader).ToList();
                        newreader.NextResult();
                        result.UnvestedBreakupDetail = ((IObjectContextAdapter)db).ObjectContext.Translate<BreakupDetail>(newreader).ToList();
                        newreader.NextResult();
                        result.NonCurrGrantBreakupDetail = ((IObjectContextAdapter)db).ObjectContext.Translate<BreakupDetail>(newreader).ToList();
                        newreader.NextResult();
                        result.NonCurrNonGrantVestedBreakupDetail = ((IObjectContextAdapter)db).ObjectContext.Translate<BreakupDetail>(newreader).ToList();
                    }

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }



        #region HR Side CostCenter

       
        [ActionName("GetFinancialYears")]
        [HttpPost]
        public HttpResponseMessage GetFinancialYears()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[usp_GetFinancialYears]";
                    command.CommandType = CommandType.StoredProcedure;

                    db.Database.Connection.Open();

                    var reader = command.ExecuteReader();

                    var result = new List<GetFinancialYearsRes>();
                    if (reader != null)
                    {
                        result = ((IObjectContextAdapter)db).ObjectContext.Translate<GetFinancialYearsRes>(reader).ToList();
                    }

                    var _response = new AccountResponse();
                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("GetCostCenterCalculateDetailsHR")]
        [HttpPost]
        public HttpResponseMessage GetCostCenterCalculateDetailsHR([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    db.Database.CommandTimeout = 144000;
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandTimeout = 144000;
                    command.CommandText = "[dbo].[SP_GetOrInsertCostCenterDetails_HR]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedMonth";
                    param.DbType = DbType.Int32;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedMonth ?? DBNull.Value;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedFY";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedFY ?? DBNull.Value;

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var result = new List<CostCenterCalDetailsHRRes>();
                    var _response = new AccountResponse();

                    if (reader != null)
                    {
                        _response.CCStatus = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountResponse>(reader).FirstOrDefault().CCStatus;
                        reader.NextResult();
                        result = ((IObjectContextAdapter)db).ObjectContext.Translate<CostCenterCalDetailsHRRes>(reader).ToList();
                    }

                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.ID = 2;
                        _response.ResponseData = null;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("InsertCostCenterCalculateDetailsHR")]
        [HttpPost]
        public HttpResponseMessage InsertCostCenterCalculateDetailsHR([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetOrInsertCostCenterDetails_HR]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedMonth ?? DBNull.Value;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedFY";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedFY ?? DBNull.Value;

                    DbParameter param3 = command.CreateParameter();
                    param3.ParameterName = "@CreatedBy";
                    param3.DbType = DbType.String;
                    param3.Direction = ParameterDirection.Input;
                    param3.Value = (object)req.CreatedBy ?? DBNull.Value;

                    DbParameter param4 = command.CreateParameter();
                    param4.ParameterName = "@IsInsert";
                    param4.DbType = DbType.Boolean;
                    param4.Direction = ParameterDirection.Input;
                    param4.Value = Convert.ToBoolean(true);

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);
                    command.Parameters.Add(param3);
                    command.Parameters.Add(param4);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountResponse>(reader).FirstOrDefault().Message;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("ConfirmCostCenterCalculateDetailsMonthwiseHR")]
        [HttpPost]
        public HttpResponseMessage ConfirmCostCenterCalculateDetailsMonthwiseHR([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    db.Database.CommandTimeout = 144000;
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandTimeout = 144000;
                    command.CommandText = "[dbo].[SP_ConfirmCostCenterDetailsMonthwise_HR]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedMonth ?? DBNull.Value;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedFY";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedFY ?? DBNull.Value;

                    DbParameter param3 = command.CreateParameter();
                    param3.ParameterName = "@HRConfirmedBy";
                    param3.DbType = DbType.String;
                    param3.Direction = ParameterDirection.Input;
                    param3.Value = (object)req.HRConfirmedBy ?? DBNull.Value;

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);
                    command.Parameters.Add(param3);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountResponse>(reader).FirstOrDefault().Message;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("GetCostCenterCalculateDetailsMonthwiseHR")]
        [HttpPost]
        public HttpResponseMessage GetCostCenterCalculateDetailsMonthwiseHR([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetCostCenterDetailsMonthWise_HR]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedFY";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedFY ?? DBNull.Value;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var result = new List<CostCenterCalDetailsMonthwiseHRRes>();
                    if (reader != null)
                    {
                        result = ((IObjectContextAdapter)db).ObjectContext.Translate<CostCenterCalDetailsMonthwiseHRRes>(reader).ToList();
                    }

                    var _response = new AccountResponse();
                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        #endregion HR Side CostCenter


        #region Account Side CostCenter

        [ActionName("GetCostCenterCalHR")]
        [HttpPost]
        public HttpResponseMessage GetCostCenterCalHR([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetOrInsertCostCenterHR]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedMonth ?? DBNull.Value;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedFY";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedFY ?? DBNull.Value;

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var result = new List<CostCenterCalHRRes>();
                    var _response = new AccountResponse();

                    if (reader != null)
                    {
                        _response.CCStatus = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountResponse>(reader).SingleOrDefault().CCStatus;
                        reader.NextResult();
                        result = ((IObjectContextAdapter)db).ObjectContext.Translate<CostCenterCalHRRes>(reader).ToList();
                    }

                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("InsertCostCenterCalHR")]
        [HttpPost]
        public HttpResponseMessage InsertCostCenterCalHR([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetOrInsertCostCenterHR]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedMonth ?? DBNull.Value;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedFY";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedFY ?? DBNull.Value;

                    DbParameter param3 = command.CreateParameter();
                    param3.ParameterName = "@AccountConfirmedBy";
                    param3.DbType = DbType.String;
                    param3.Direction = ParameterDirection.Input;
                    param3.Value = (object)req.AccountConfirmedBy ?? DBNull.Value;

                    DbParameter param4 = command.CreateParameter();
                    param4.ParameterName = "@IsInsert";
                    param4.DbType = DbType.Boolean;
                    param4.Direction = ParameterDirection.Input;
                    param4.Value = Convert.ToBoolean(true);

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);
                    command.Parameters.Add(param3);
                    command.Parameters.Add(param4);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountResponse>(reader).FirstOrDefault().Message;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("GetCostCenterHR")]
        [HttpPost]
        public HttpResponseMessage GetCostCenterHR([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetCostCenterHR]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SearchByCCOrMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SearchByCCOrMonth ?? DBNull.Value;

                    command.Parameters.Add(param);
                    db.Database.Connection.Open();

                    var reader = command.ExecuteReader();

                    var result = new List<CostCenterCalHRRes>();
                    if (reader != null)
                    {
                        result = ((IObjectContextAdapter)db).ObjectContext.Translate<CostCenterCalHRRes>(reader).ToList();
                    }

                    var _response = new AccountResponse();
                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("GetCostCenterAccount")]
        [HttpPost]
        public HttpResponseMessage GetCostCenterAccount([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetCostCenterAccount]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SearchByCCOrMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SearchByCCOrMonth ?? DBNull.Value;

                    command.Parameters.Add(param);
                    db.Database.Connection.Open();

                    var reader = command.ExecuteReader();

                    var result = new List<CostCenterCalAccountRes>();
                    if (reader != null)
                    {
                        result = ((IObjectContextAdapter)db).ObjectContext.Translate<CostCenterCalAccountRes>(reader).ToList();
                    }

                    var _response = new AccountResponse();
                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("GetChargeDistributionCalculate")]
        [HttpPost]
        public HttpResponseMessage GetChargeDistributionCalculate([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetOrInsertChargeDistributionCalculate]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedMonth ?? DBNull.Value;


                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedFY";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedFY ?? DBNull.Value;

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var result = new ChargeDistributionCalculateResponse();
                    var _response = new AccountResponse();

                    if (reader != null)
                    {
                        _response.CCStatus = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountResponse>(reader).FirstOrDefault().CCStatus;
                        reader.NextResult();
                        result.ChargeDistributionCalIndividualRes = ((IObjectContextAdapter)db).ObjectContext.Translate<ChargeDistributionCalIndividualAndGroupRes>(reader).ToList();
                        reader.NextResult();
                        result.ChargeDistributionCalGroupRes = ((IObjectContextAdapter)db).ObjectContext.Translate<ChargeDistributionCalIndividualAndGroupRes>(reader).ToList();
                    }

                    if (0 < result.ChargeDistributionCalIndividualRes.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("InsertChargeDistributionCalculate")]
        [HttpPost]
        public HttpResponseMessage InsertChargeDistributionCalculate([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetOrInsertChargeDistributionCalculate]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedMonth";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedMonth ?? DBNull.Value;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedFY";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedFY ?? DBNull.Value;

                    DbParameter param3 = command.CreateParameter();
                    param3.ParameterName = "@AmountApprovedBy";
                    param3.DbType = DbType.String;
                    param3.Direction = ParameterDirection.Input;
                    param3.Value = (object)req.AmountApprovedBy ?? DBNull.Value;

                    DbParameter param4 = command.CreateParameter();
                    param4.ParameterName = "@IsInsert";
                    param4.DbType = DbType.Boolean;
                    param4.Direction = ParameterDirection.Input;
                    param4.Value = Convert.ToBoolean(true);

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);
                    command.Parameters.Add(param3);
                    command.Parameters.Add(param4);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = ((IObjectContextAdapter)db).ObjectContext.Translate<AccountResponse>(reader).FirstOrDefault().Message;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("GetChargeDistribution")]
        [HttpPost]
        public HttpResponseMessage GetChargeDistribution([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetChargeDistribution]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedFY";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedFY ?? DBNull.Value;

                    command.Parameters.Add(param);
                    db.Database.Connection.Open();

                    var reader = command.ExecuteReader();

                    var result = new List<ChargeDistributionRes>();
                    if (reader != null)
                    {
                        result = ((IObjectContextAdapter)db).ObjectContext.Translate<ChargeDistributionRes>(reader).ToList();
                    }

                    var _response = new AccountResponse();
                    if (0 < result.Count)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        #region ChargeCalculation Individual and Group

        [ActionName("ChargeCalculationIndividual")]
        [HttpPost]
        public HttpResponseMessage ChargeCalculationIndividual([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetChargeCalculation_Individual]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedFY";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = (object)req.SelectedFY ?? DBNull.Value; 

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedMonth";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = (object)req.SelectedMonth ?? DBNull.Value;

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var result = new ChargeCalcIndividualRes();

                    if (reader != null) //Shares Breakup Details
                    {
                        result.ChargeCalcIndividualSectorRes = ((IObjectContextAdapter)db).ObjectContext
                            .Translate<ChargeCalcIndividualSectorRes>(reader).ToList();

                        result.ChargeCalcIndividualGrantRes = new List<List<ChargeCalcIndividualGrantRes>>();
                        while (reader.NextResult())
                        {
                            result.ChargeCalcIndividualGrantRes.Add(((IObjectContextAdapter)db).ObjectContext
                                .Translate<ChargeCalcIndividualGrantRes>(reader).ToList());
                        }
                    }

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }


        [ActionName("ChargeCalculationGroup")]
        [HttpPost]
        public HttpResponseMessage ChargeCalculationGroup([FromBody] CostCenterReq req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[SP_GetChargeCalculation_Group]";
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@SelectedFY";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = req.SelectedFY;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@SelectedMonth";
                    param2.DbType = DbType.String;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = req.SelectedMonth;

                    command.Parameters.Add(param);
                    command.Parameters.Add(param2);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var result = new ChargeCalcGroupRes();

                    if (reader != null) //Shares Breakup Details
                    {
                        result.ChargeCalcGroupSectorRes = ((IObjectContextAdapter)db).ObjectContext
                            .Translate<ChargeCalcGroupSectorRes>(reader).ToList();
                        result.ChargeCalcGroupGrantRes = new List<List<ChargeCalcGroupGrantRes>>();
                        while (reader.NextResult())
                        {
                            result.ChargeCalcGroupGrantRes.Add(((IObjectContextAdapter)db).ObjectContext
                            .Translate<ChargeCalcGroupGrantRes>(reader).ToList());
                        }
                    }

                    var _response = new AccountResponse();
                    if (reader != null)
                    {
                        _response.ID = 1;
                        _response.ResponseData = result;
                        _response.Message = "Successful";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "Data Not Found");
                    }

                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
            }
        }

        #endregion ChargeCalculation Individual and Group


        #endregion Account Side CostCenter

                          

    }
}
