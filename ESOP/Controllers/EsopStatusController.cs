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

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1, 3, 2, 4, 5, 6, 7, 8, 9, 10, 11 })]
    public class EsopStatusController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("GetAccountStatus")]
        [HttpPost]
        public IHttpActionResult GetAccountStatus([FromBody] GetEsopStatus getaccStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                AccountStatusRes accRes = new AccountStatusRes();
                //var acc = db.DematAccountMappings.Where(x => x.TokenID == getaccStatus.TokenNumber && x.Status==true ).OrderByDescending(c=>c.ModifiedDate).FirstOrDefault();

                var acc = (from dd in db.DematAccountDetails
                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
                           where (dm.DematID == dd.ID && dm.TokenID == getaccStatus.TokenNumber && dm.IsActive == true && dd.DematAccountType != null && dd.DepositoryID != null && dd.DepositoryParticipantsName != null && dd.DPIDNo != null && dd.ClientID != null & dd.AccountNo != null)
                           orderby dd.ID descending
                           select new { dm.Status, dd.ID }).FirstOrDefault();

                if (acc == null)
                {
                    accRes.AccountStatus = false;
                    accRes.message = "Please first add demat account details!!";
                }
                else
                {
                    if (acc.Status == true)

                    {
                        accRes.AccountStatus = true;
                    }
                    else
                    {
                        accRes.AccountStatus = false;
                        accRes.message = "Your Demat account is not active, Kindly check with trust!!";
                    }
                }

                return Ok(accRes);
            }

        }

        /*PRODDeploy
        [ActionName("GetExerciseSummary")]
        [HttpPost]
        public IHttpActionResult GetExerciseSummary(HttpRequestMessage requestMessage, [FromBody] GetEsopStatusNew getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r = requestMessage.Headers.GetValues("UserName");
                    if (r.ElementAt(0) != getEsopStatus.TokenNumber)
                    {
                        return BadRequest();
                    }

                    else
                    {
                        List<EmployeeExerciseFormNew> EEFFinal = new List<EmployeeExerciseFormNew>();
                        List<EmployeeExerciseFormNew> EEFResp = new List<EmployeeExerciseFormNew>();
                        EEFResp = db.Database.SqlQuery<EmployeeExerciseFormNew>("usp_GetExerciseSummary @TokenNumber",
                             new SqlParameter("TokenNumber", getEsopStatus.TokenNumber)).ToList();
                        if (EEFResp != null)
                        {
                            if (EEFResp.Count > 0)
                            {
                                var query = EEFResp.GroupBy(x => x.ExerciseNumber)
              .Where(g => g.Count() > 1)
              .Select(y => y.Key)
              .ToList();
                                foreach (var t in query)
                                {
                                    EEFResp.RemoveAll(x => x.ExerciseNumber == t);
                                }
                                if (EEFResp.Count > 0)
                                {


                                    foreach (EmployeeExerciseFormNew eef in EEFResp)
                                    {
                                        eef.schemeItems = new List<SchemeItem>();
                                        eef.schemeItems = db.Database.SqlQuery<SchemeItem>("usp_GetExerciseSummarySchemes @ExerciseId",
                                 new SqlParameter("ExerciseId", eef.ID)).ToList();
                                        eef.OptionsOpted = eef.schemeItems.Sum(item => item.OptionsOpted);

                                        //eef.FileNamesList = new List<FileNamesList>();
                                        //eef.FileNamesList = db.Database.SqlQuery<FileNamesList>("usp_Get_FileName @ExerciseID",
                                        //        new SqlParameter("ExerciseID", eef.ID)
                                        //        ).ToList();
                                        eef.FileNamesList = new List<ExerciseFormMappingBindingModel>();
                                        eef.FileNamesList = db.Database.SqlQuery<ExerciseFormMappingBindingModel>("exec usp_GetExerciseFormsByExerciseID @ExerciseID", new SqlParameter("ExerciseID", eef.ID)).ToList();
                                    }

                                }
                                if (query.Count > 0)
                                {
                                    foreach (var exno in query)
                                    {
                                        List<EEF_EH_Combined> item = db.Database.SqlQuery<EEF_EH_Combined>("usp_GetExerciseDetailsSameExNo @ExNo",
                                     new SqlParameter("ExNo", exno)).ToList();
                                        if (item.Count > 0)
                                        {
                                            foreach (EEF_EH_Combined eefeh in item)
                                            {
                                                List<ExerciseFormMappingBindingModel> fnl= db.Database.SqlQuery<ExerciseFormMappingBindingModel>("exec usp_GetExerciseFormsByExerciseID @ExerciseID", new SqlParameter("ExerciseID", eefeh.ID)).ToList();
                                                
                                                SchemeItem si = new SchemeItem
                                                {
                                                    ExerciseAmount = eefeh.ExerciseAmount ?? 0,
                                                    GrantOptionId = eefeh.GrantOptionId,
                                                    NetProfit = eefeh.NetProfit,
                                                    OptionsOpted = eefeh.OptionsOpted,
                                                    PerquesiteTax = eefeh.PerquesiteTax,
                                                    PerquisiteValue = eefeh.PerquisiteValue,
                                                    SchemeCode = eefeh.SchemeCode,
                                                    SchemeId = eefeh.SchemeId,
                                                    SchemeName = eefeh.SchemeName
                                                };
                                                EmployeeExerciseFormNew eefw = new EmployeeExerciseFormNew
                                                {
                                                    Approval = eefeh.Approval.Trim(),
                                                    ApprovedBy = eefeh.ApprovedBy,
                                                    ApprovedDate = eefeh.ApprovedDate,
                                                    CreatedBy = eefeh.CreatedBy,
                                                    CreatedDate = eefeh.CreatedDate,
                                                    ExerciseAmount = eefeh.ExerciseAmount,
                                                    ExerciseDate = eefeh.ExerciseDate,
                                                    ExerciseNumber = eefeh.ExerciseNumber,
                                                    ExercisePaymentMethod = eefeh.ExercisePaymentMethod,
                                                    ID = eefeh.ID,
                                                    InternetPaymentCharges = eefeh.InternetPaymentCharges,
                                                    IsActive = eefeh.IsActive,
                                                    isOfferedPricePaid = eefeh.isOfferedPricePaid,
                                                    isPerquisiteTaxPaid = eefeh.isPerquisiteTaxPaid,
                                                    MarketPrice = eefeh.MarketPrice,
                                                    ModifiedBy = eefeh.ModifiedBy,
                                                    ModifiedDate = eefeh.ModifiedDate,
                                                    OfferedPrice = eefeh.OfferedPrice,
                                                    OptionsOpted = eefeh.OptionsOpted,
                                                    PerquesitePaymentMethod = eefeh.PerquesitePaymentMethod,
                                                    PerquisiteTax = eefeh.PerquisiteTax,
                                                    PerquisiteTaxPercent = eefeh.PerquisiteTaxPercent,
                                                    Remarks = eefeh.Remarks,
                                                    TokenNumber = eefeh.TokenNumber
                                                };
                                                eefw.FileNamesList = new List<ExerciseFormMappingBindingModel>();
                                                foreach(ExerciseFormMappingBindingModel efmbm in fnl)
                                                {
                                                    eefw.FileNamesList.Add(efmbm);
                                                }                                                
                                                eefw.schemeItems = new List<SchemeItem>();
                                                eefw.schemeItems.Add(si);
                                                EEFResp.Add(eefw);
                                            }

                                        }
                                    }
                                }

                            }
                        }
                        if (EEFResp.Count > 0)
                        {
                            EEFFinal = EEFResp.OrderByDescending(x => x.ExerciseDate).ToList();
                        }
                        return Ok(EEFFinal);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }

        }*/

        [ActionName("GetExerciseSummary")]
        [HttpPost]
        public IHttpActionResult GetExerciseSummary(HttpRequestMessage requestMessage, [FromBody] GetEsopStatusNew getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {

                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r = requestMessage.Headers.GetValues("UserName");
                    if (r.ElementAt(0) != getEsopStatus.TokenNumber)
                    {
                        return BadRequest();
                    }

                    else
                    {
                        try
                        {
                            List<EmployeeExerciseFormNew> EEFFinal = new List<EmployeeExerciseFormNew>();
                            List<EmployeeExerciseFormNew> EEFResp = new List<EmployeeExerciseFormNew>();
                            EEFResp = db.Database.SqlQuery<EmployeeExerciseFormNew>("usp_GetExerciseSummaryPGNew @TokenNumber",
                                 new SqlParameter("TokenNumber", getEsopStatus.TokenNumber)).ToList();
                            if (EEFResp != null)
                            {
                                if (EEFResp.Count > 0)
                                {
                                    var query = EEFResp.GroupBy(x => x.ExerciseNumber)
                  .Where(g => g.Count() > 1)
                  .Select(y => y.Key)
                  .ToList();
                                    foreach (var t in query)
                                    {
                                        EEFResp.RemoveAll(x => x.ExerciseNumber == t);
                                    }
                                    if (EEFResp.Count > 0)
                                    {


                                        foreach (EmployeeExerciseFormNew eef in EEFResp)
                                        {
                                            eef.schemeItems = new List<SchemeItem>();
                                            eef.schemeItems = db.Database.SqlQuery<SchemeItem>("usp_GetExerciseSummarySchemes @ExerciseId",
                                     new SqlParameter("ExerciseId", eef.ID)).ToList();
                                            eef.OptionsOpted = eef.schemeItems.Sum(item => item.OptionsOpted);

                                            //eef.FileNamesList = new List<FileNamesList>();
                                            //eef.FileNamesList = db.Database.SqlQuery<FileNamesList>("usp_Get_FileName @ExerciseID",
                                            //        new SqlParameter("ExerciseID", eef.ID)
                                            //        ).ToList();
                                            eef.FileNamesList = new List<ExerciseFormMappingBindingModel>();
                                            eef.FileNamesList = db.Database.SqlQuery<ExerciseFormMappingBindingModel>("exec usp_GetExerciseFormsByExerciseID @ExerciseID", new SqlParameter("ExerciseID", eef.ID)).ToList();
                                        }

                                    }
                                    if (query.Count > 0)
                                    {
                                        foreach (var exno in query)
                                        {
                                            List<EEF_EH_Combined> item = db.Database.SqlQuery<EEF_EH_Combined>("usp_GetExerciseDetailsSameExNo @ExNo",
                                         new SqlParameter("ExNo", exno)).ToList();
                                            if (item.Count > 0)
                                            {
                                                foreach (EEF_EH_Combined eefeh in item)
                                                {
                                                    List<ExerciseFormMappingBindingModel> fnl = db.Database.SqlQuery<ExerciseFormMappingBindingModel>("exec usp_GetExerciseFormsByExerciseID @ExerciseID", new SqlParameter("ExerciseID", eefeh.ID)).ToList();

                                                    SchemeItem si = new SchemeItem
                                                    {
                                                        ExerciseAmount = eefeh.ExerciseAmount ?? 0,
                                                        GrantOptionId = eefeh.GrantOptionId,
                                                        NetProfit = eefeh.NetProfit,
                                                        OptionsOpted = eefeh.OptionsOpted,
                                                        PerquesiteTax = eefeh.PerquesiteTax,
                                                        PerquisiteValue = eefeh.PerquisiteValue,
                                                        SchemeCode = eefeh.SchemeCode,
                                                        SchemeId = eefeh.SchemeId,
                                                        SchemeName = eefeh.SchemeName,
                                                        GrantDate = eefeh.GrantDate
                                                       
                                                        
                                                    };
                                                    EmployeeExerciseFormNew eefw = new EmployeeExerciseFormNew
                                                    {
                                                        Approval = eefeh.Approval.Trim(),
                                                        ApprovedBy = eefeh.ApprovedBy,
                                                        ApprovedDate = eefeh.ApprovedDate,
                                                        CreatedBy = eefeh.CreatedBy,
                                                        CreatedDate = eefeh.CreatedDate,
                                                        ExerciseAmount = eefeh.ExerciseAmount,
                                                        ExerciseDate = eefeh.ExerciseDate,
                                                        ExerciseNumber = eefeh.ExerciseNumber,
                                                        ExercisePaymentMethod = eefeh.ExercisePaymentMethod,
                                                        ID = eefeh.ID,
                                                        InternetPaymentCharges = eefeh.InternetPaymentCharges,
                                                        IsActive = eefeh.IsActive,
                                                        isOfferedPricePaid = eefeh.isOfferedPricePaid,
                                                        isPerquisiteTaxPaid = eefeh.isPerquisiteTaxPaid,
                                                        MarketPrice = eefeh.MarketPrice,
                                                        ModifiedBy = eefeh.ModifiedBy,
                                                        ModifiedDate = eefeh.ModifiedDate,
                                                        OfferedPrice = eefeh.OfferedPrice,
                                                        OptionsOpted = eefeh.OptionsOpted,
                                                        PerquesitePaymentMethod = eefeh.PerquesitePaymentMethod,
                                                        PerquisiteTax = eefeh.PerquisiteTax,
                                                        PerquisiteTaxPercent = eefeh.PerquisiteTaxPercent,
                                                        Remarks = eefeh.Remarks,
                                                        TokenNumber = eefeh.TokenNumber,
                                                        ShareTransferDate = eefeh.ShareTransferDate,
                                                        PaymentDate = eefeh.PaymentDate,
                                                        ShareValuation = eefeh.ShareValuation,
                                                        


                                                    };
                                                    eefw.FileNamesList = new List<ExerciseFormMappingBindingModel>();
                                                    foreach (ExerciseFormMappingBindingModel efmbm in fnl)
                                                    {
                                                        eefw.FileNamesList.Add(efmbm);
                                                    }
                                                    eefw.schemeItems = new List<SchemeItem>();
                                                    eefw.schemeItems.Add(si);
                                                    EEFResp.Add(eefw);
                                                }

                                            }
                                        }
                                    }

                                }
                            }
                            if (EEFResp.Count > 0)
                            {
                                EEFFinal = EEFResp.OrderByDescending(x => x.ExerciseDate).ToList();
                            }
                            return Ok(EEFFinal);
                        }
                        catch (Exception ex)
                        {
                            return InternalServerError(ex.InnerException);
                        }
                    }
                }

                else
                {
                    return BadRequest();
                }
            }

        }

        [ActionName("GetEsopStatus")]
        [HttpPost]
        public IHttpActionResult GetEsopStatus([FromBody] GetEsopStatus getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EsopStatus esop = new EsopStatus();

                var command = db.Database.Connection.CreateCommand();
                command.CommandTimeout = 144000;
                command.CommandText = "[dbo].[usp_GetEsopStatus]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = getEsopStatus.TokenNumber;

                command.Parameters.Add(param);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                List<RSUGrantMapping> RGMResp = new List<RSUGrantMapping>();
                RGMResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<RSUGrantMapping>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (RGMResp.Count != 0)
                {
                    RGMResp = RGMResp.OrderByDescending(m => m.SchemeID).ToList();
                }

                reader.NextResult();

                List<SchemeMaster> SM_Resp = new List<SchemeMaster>();
                SM_Resp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<SchemeMaster>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                reader.NextResult();

                List<SchemeVestingMapping> SVMResp = new List<SchemeVestingMapping>();
                SVMResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<SchemeVestingMapping>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                reader.NextResult();

                //List<EmployeeExerciseForm> EEFResp = new List<EmployeeExerciseForm>();
                //EEFResp = ((IObjectContextAdapter)db)
                //.ObjectContext
                //.Translate<EmployeeExerciseForm>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                List<_EmployeeExerciseForm> EEFResp = new List<_EmployeeExerciseForm>();
                EEFResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<_EmployeeExerciseForm>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (EEFResp != null)
                {

                    EEFResp = EEFResp.OrderByDescending(v => v.ModifiedDate).ToList();
                    for (int i = 0; i < EEFResp.Count(); i++)
                    {
                        _EmployeeExerciseForm obj = new _EmployeeExerciseForm();
                        obj.FileNamesList = new List<FileNamesList>();
                        obj.FileNamesList = db.Database.SqlQuery<FileNamesList>("usp_Get_FileName @ExerciseID",
                                new SqlParameter("ExerciseID", EEFResp[i].ID)
                                ).ToList();

                        EEFResp[i].FileNamesList = new List<FileNamesList>();
                        EEFResp[i].FileNamesList = obj.FileNamesList;

                    }
                }

                reader.NextResult();

                List<VestedOptionsResults> VOResp = new List<VestedOptionsResults>();
                VOResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<VestedOptionsResults>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                reader.NextResult();

                var exercisePayment = new List<ExercisePaymentDetails>();
                exercisePayment = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<ExercisePaymentDetails>(reader).ToList();

                //if (esop.exercisePayments != null)
                //{
                //    esop.exercisePayments = exercisePayment; //Exercise payments details with payment status.. added by vivek
                //}
                if (exercisePayment != null)
                {
                    foreach (var item in EEFResp)
                    {
                        item.exercisePayments = exercisePayment.Where(m => m.ExerciseID == item.ID).ToList();
                    }
                }

                esop.rsuGrantMappings = RGMResp;//db.RSUGrantMappings.Where(x => x.TokenNumber == getEsopStatus.TokenNumber).ToList();
                if (esop.rsuGrantMappings != null)
                {
                    esop.schemeMasters = SM_Resp;// db.SchemeMasters.Join(db.RSUGrantMappings, s => s.SchemeID, r => r.SchemeID, (s, r) => new { s, r }).Where(r => r.r.TokenNumber == getEsopStatus.TokenNumber).Select(x => x.s).ToList();
                    esop.schemeVestingMappings = SVMResp;//db.SchemeVestingMappings.Join(db.RSUGrantMappings, s => s.SchemeID, r => r.SchemeID, (s, r) => new { s, r }).Where(r => r.r.TokenNumber == getEsopStatus.TokenNumber).Select(x => x.s).OrderBy(s => s.Months).OrderBy(o => new { o.SchemeVestingID ,o.SchemeID, o.Months }).ToList();
                    esop.employeeExerciseForms = EEFResp;//db.EmployeeExerciseForms.Where(x => x.TokenNumber == getEsopStatus.TokenNumber && x.Approval != "C").ToList();

                    esop.VestedOptionsResult = VOResp.ToList(); //VOResp.Select(o => { o.UnvestedOptions = (o.BonusPercent == null || o.BonusPercent == 0 ? 1 : o.BonusPercent) * (o.OptionsGranted - o.Exercised) - o.VestedOptions - o.CancelledOptions; return o; }).ToList();//db.Database.SqlQuery<VestedOptionsResults>("usp_GetEsopStatus @TokenNumber",
                                                                //new SqlParameter("TokenNumber", getEsopStatus.TokenNumber)).ToList();

                    return Ok(esop);
                }
                else
                    return Ok("Token Number DoesNot Exist");
            }
        }


        [ActionName("GetEsopStatus_Vesting")]
        [HttpPost]
        public IHttpActionResult GetEsopStatus_Vesting([FromBody] GetEsopStatus getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EsopStatus_Vesting esop = new EsopStatus_Vesting();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[usp_GetEsopStatus_Vesting]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = getEsopStatus.TokenNumber;

                DbParameter param1 = command.CreateParameter();
                param1.ParameterName = "@SchemeID";
                param1.DbType = DbType.Int32;
                param1.Direction = ParameterDirection.Input;
                param1.Value = getEsopStatus.SchemeID;


                command.Parameters.Add(param);
                command.Parameters.Add(param1);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                //reader.NextResult();

                List<VestedOptionsResults> VOResp = new List<VestedOptionsResults>();
                VOResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<VestedOptionsResults>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (VOResp != null)
                {
                    esop.VestedOptionsResult = VOResp.ToList();
                    return Ok(esop);
                }
                else
                    return Ok("Schemes DoesNot Exist");
            }
        }


        [ActionName("GetEsopStatus_VestingNew")]
        [HttpPost]
        public IHttpActionResult GetEsopStatus_VestingNew([FromBody] GetEsopStatus getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EsopStatus_Vesting esop = new EsopStatus_Vesting();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[usp_GetEsopStatus_VestingNew]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = getEsopStatus.TokenNumber;

                DbParameter param1 = command.CreateParameter();
                param1.ParameterName = "@SchemeID";
                param1.DbType = DbType.Int32;
                param1.Direction = ParameterDirection.Input;
                param1.Value = getEsopStatus.SchemeID;


                command.Parameters.Add(param);
                command.Parameters.Add(param1);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                //reader.NextResult();

                List<VestedOptionsResults> VOResp = new List<VestedOptionsResults>();
                VOResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<VestedOptionsResults>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (VOResp != null)
                {
                    esop.VestedOptionsResult = VOResp.ToList();
                    return Ok(esop);
                }
                else
                    return Ok("Schemes DoesNot Exist");
            }
        }

        [ActionName("DeleteEmployeeExerciseForm")]
        [HttpPost]
        public IHttpActionResult DeleteEmployeeExerciseForm([FromBody] GetEmployeeExerciseForm getEmployeeExerciseForm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EmployeeExerciseForm Schmaster = new EmployeeExerciseForm();
                if (getEmployeeExerciseForm.ID != 0)
                {
                    Schmaster = db.EmployeeExerciseForms.Where(z => z.ID == getEmployeeExerciseForm.ID).SingleOrDefault();
                    db.EmployeeExerciseForms.Remove(Schmaster);
                    db.SaveChanges();
                    return Ok("This Exercise has been deleted Successfully!!");
                }
                else
                {
                    return Ok("Wrong exercise ID");
                }
            }
        }

        [ActionName("GetVesingHistory")]
        [HttpPost]
        public IHttpActionResult GetVesingHistory([FromBody] BaseClass baseClass)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<VestingHistory> VestingHistoryList = new List<VestingHistory>();
                var qw = db.RSUGrantMappings.Join(db.SchemeMasters, r => r.SchemeID, s => s.SchemeID, (r, s) => new
                {
                    TokenNumber = r.TokenNumber,
                    schemeId = r.SchemeID,
                    GrantDate = r.AllocationDate,
                    SchemeName = s.SchemeName,
                    ExercisePrice = s.ExercisePrice,
                    GrantOptionId = r.GrantOptionId,
                    OptionsGranted = r.OptionsGranted
                }).ToList();
                foreach (var item in qw)
                {
                    VestingHistory vestingHistory = new VestingHistory();
                    vestingHistory.GrantDate = Convert.ToDateTime(item.GrantDate);
                    vestingHistory.GrantOptionId = item.GrantOptionId;
                    vestingHistory.OptionsGranted = Convert.ToDecimal(item.OptionsGranted);
                    vestingHistory.SchemeName = item.SchemeName;
                    vestingHistory.ExercisePrice = Convert.ToDecimal(item.ExercisePrice);
                    vestingHistory.SchemeID = Convert.ToInt32(item.schemeId);
                    vestingHistory.TokenNumber = item.TokenNumber;
                    vestingHistory.VestingsSchedule = new List<Vesting>();
                    var schemeVesting = db.SchemeVestingMappings.Where(x => x.SchemeID == vestingHistory.SchemeID).Select(s => new { Months = s.Months, Percentage = s.Percentage, LapseDate = s.LapseDate }).ToList();
                    foreach (var scheme in schemeVesting)
                    {
                        Vesting vesting = new Vesting();
                        vesting.Months = Convert.ToDecimal(scheme.Months);
                        vesting.Percentage = Convert.ToDecimal(scheme.Percentage);
                        vesting.LapseDate = Convert.ToDateTime(scheme.LapseDate);
                        vestingHistory.VestingsSchedule.Add(vesting);
                    }
                    vestingHistory.ExerciseDetails = new List<Vestingexcisable>();
                    var vestingOption = db.EmployeeExerciseForms.Where(x => x.TokenNumber == vestingHistory.TokenNumber && x.SchemeID == vestingHistory.SchemeID).Select(s => new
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
                        vestingHistory.ExerciseDetails.Add(vestingexcisable);
                    }
                    VestingHistoryList.Add(vestingHistory);
                }

                return Ok(VestingHistoryList);
            }
        }

        [ActionName("GetEsopStatus_New")]
        [HttpPost]
        public IHttpActionResult GetEsopStatus_New([FromBody] GetEsopStatus getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EsopStatus esop = new EsopStatus();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[usp_GetEsopStatus_multi_New]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = getEsopStatus.TokenNumber;

                command.Parameters.Add(param);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();


                List<VestedOptionsResult_Multi> VOResp = new List<VestedOptionsResult_Multi>();
                VOResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<VestedOptionsResult_Multi>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (VOResp.Count != 0)
                {
                    VOResp = VOResp.OrderByDescending(m => m.GrantDate).ToList();
                }

                reader.NextResult();
                //return Ok();

                var listVestedOption = new List<VestedOptionsResult_Multi>();
                var listBonusOptions = new List<BonusOptions_Multi>();
                foreach (var item in VOResp)
                {
                    if (item.isBonus == true)
                    {

                        var obj = new BonusOptions_Multi()
                        {
                            SchemeID = item.SchemeID,
                            SchemeCode = item.SchemeCode,
                            SchemeName = item.SchemeName,
                            AllocationDate = item.AllocationDate,
                            BonusDate = item.BonusDate,
                            BonusPercent = item.BonusPercent,
                            CancelledOptions = item.CancelledOptions,
                            CancelledOptionsExerciseable = item.CancelledOptionsExerciseable,
                            Exerciseable = item.Exerciseable,
                            Exercised = item.Exercised,
                            ExercisePrice = item.ExercisePrice,
                            FieldForDOSeparation = item.FieldForDOSeparation,
                            GrantDate = item.GrantDate,
                            GrantOptionId = item.GrantOptionId,
                            GrantType = item.GrantType,
                            isBonus = item.isBonus,
                            LapseDate = item.LapseDate,
                            LedgerId = item.LedgerId,
                            MinimumOptions = item.MinimumOptions,
                            OnHoldStatus = item.OnHoldStatus,
                            OptionsGranted = item.OptionsGranted,
                            OptionsLapsed = item.OptionsLapsed,
                            Percentage = item.Percentage,
                            ResidueOptionAdjustment = item.ResidueOptionAdjustment,
                            SchemeValidFrom = item.SchemeValidFrom,
                            Status = item.Status,
                            TotalOptions = item.TotalOptions,
                            UnvestedOptions = item.UnvestedOptions,
                            VestedOptions = item.VestedOptions,
                            VestingDate = item.VestingDate,
                            VestingMonths = item.VestingMonths,
                            VestingExpiring90 = item.VestingExpiring90
                        };
                        listBonusOptions.Add(obj);
                    }
                    else
                    {
                        listVestedOption.Add(item);
                    }
                }

                foreach (var item in listVestedOption)
                {
                    item.BonusOptions = listBonusOptions.Where(m => m.SchemeName == item.SchemeName).ToList();
                }
                listVestedOption = listVestedOption.OrderByDescending(x => x.AllocationDate)
           .ToList();
                return Ok(listVestedOption);

            }

        }

        [ActionName("GetEsopStatusWithExpiry")]
        [HttpPost]
        public IHttpActionResult GetEsopStatusWithExpiry([FromBody] GetEsopStatus getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EsopStatus esop = new EsopStatus();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[usp_GetEsopStatus_MultiExpiry]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = getEsopStatus.TokenNumber;

                command.Parameters.Add(param);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();


                List<VestedOptionsResult_MultiExpiry> VOResp = new List<VestedOptionsResult_MultiExpiry>();
                VOResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<VestedOptionsResult_MultiExpiry>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (VOResp.Count != 0)
                {
                    VOResp = VOResp.OrderByDescending(m => m.GrantDate).ToList();
                }

                reader.NextResult();
                //return Ok();

                var listVestedOption = new List<VestedOptionsResult_MultiExpiry>();
                var listBonusOptions = new List<BonusOptions_MultiExpiry>();
                foreach (var item in VOResp)
                {
                    if (item.isBonus == true)
                    {

                        var obj = new BonusOptions_MultiExpiry()
                        {
                            SchemeID = item.SchemeID,
                            SchemeCode = item.SchemeCode,
                            SchemeName = item.SchemeName,
                            AllocationDate = item.AllocationDate,
                            BonusDate = item.BonusDate,
                            BonusPercent = item.BonusPercent,
                            CancelledOptions = item.CancelledOptions,
                            CancelledOptionsExerciseable = item.CancelledOptionsExerciseable,
                            Exerciseable = item.Exerciseable,
                            Exercised = item.Exercised,
                            ExercisePrice = item.ExercisePrice,
                            FieldForDOSeparation = item.FieldForDOSeparation,
                            GrantDate = item.GrantDate,
                            GrantOptionId = item.GrantOptionId,
                            GrantType = item.GrantType,
                            isBonus = item.isBonus,
                            LapseDate = item.LapseDate,
                            LedgerId = item.LedgerId,
                            MinimumOptions = item.MinimumOptions,
                            OnHoldStatus = item.OnHoldStatus,
                            OptionsGranted = item.OptionsGranted,
                            OptionsLapsed = item.OptionsLapsed,
                            Percentage = item.Percentage,
                            ResidueOptionAdjustment = item.ResidueOptionAdjustment,
                            SchemeValidFrom = item.SchemeValidFrom,
                            Status = item.Status,
                            TotalOptions = item.TotalOptions,
                            UnvestedOptions = item.UnvestedOptions,
                            VestedOptions = item.VestedOptions,
                            VestingDate = item.VestingDate,
                            VestingMonths = item.VestingMonths,
                            VestingExpiring90 = item.VestingExpiring90,
                            ExpiringDate=item.ExpiringDate,
                            VestingExpiring30 = item.VestingExpiring30
                        };
                        listBonusOptions.Add(obj);
                    }
                    else
                    {
                        listVestedOption.Add(item);
                    }
                }

                foreach (var item in listVestedOption)
                {
                    item.BonusOptions = listBonusOptions.Where(m => m.SchemeName == item.SchemeName).ToList();
                }
                listVestedOption = listVestedOption.OrderByDescending(x => x.AllocationDate)
           .ToList();
                return Ok(listVestedOption);

            }

        }

        [ActionName("GetEsopPreClrStatus_New")]
        [HttpPost]
        public IHttpActionResult GetEsopPreClrStatus_New([FromBody] GetEsopStatusNew getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EsopStatus esop = new EsopStatus();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[usp_GetEsopStatusPreClr_multi_New]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = getEsopStatus.TokenNumber;

                DbParameter param2 = command.CreateParameter();
                param2.ParameterName = "@TransactionId";
                param2.DbType = DbType.Int32;
                param2.Direction = ParameterDirection.Input;
                param2.Value = getEsopStatus.TransactionId;

                command.Parameters.Add(param);
                command.Parameters.Add(param2);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();


                List<VestedOptionsResult_Multi> VOResp = new List<VestedOptionsResult_Multi>();
                VOResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<VestedOptionsResult_Multi>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (VOResp.Count != 0)
                {
                    VOResp = VOResp.OrderByDescending(m => m.GrantDate).ToList();
                }

                reader.NextResult();
                //return Ok();

                var listVestedOption = new List<VestedOptionsResult_Multi>();
                var listBonusOptions = new List<BonusOptions_Multi>();
                foreach (var item in VOResp)
                {
                    if (item.isBonus == true)
                    {

                        var obj = new BonusOptions_Multi()
                        {
                            SchemeID = item.SchemeID,
                            SchemeCode = item.SchemeCode,
                            SchemeName = item.SchemeName,
                            AllocationDate = item.AllocationDate,
                            BonusDate = item.BonusDate,
                            BonusPercent = item.BonusPercent,
                            CancelledOptions = item.CancelledOptions,
                            CancelledOptionsExerciseable = item.CancelledOptionsExerciseable,
                            Exerciseable = item.Exerciseable,
                            Exercised = item.Exercised,
                            ExercisePrice = item.ExercisePrice,
                            FieldForDOSeparation = item.FieldForDOSeparation,
                            GrantDate = item.GrantDate,
                            GrantOptionId = item.GrantOptionId,
                            GrantType = item.GrantType,
                            isBonus = item.isBonus,
                            LapseDate = item.LapseDate,
                            LedgerId = item.LedgerId,
                            MinimumOptions = item.MinimumOptions,
                            OnHoldStatus = item.OnHoldStatus,
                            OptionsGranted = item.OptionsGranted,
                            OptionsLapsed = item.OptionsLapsed,
                            Percentage = item.Percentage,
                            ResidueOptionAdjustment = item.ResidueOptionAdjustment,
                            SchemeValidFrom = item.SchemeValidFrom,
                            Status = item.Status,
                            TotalOptions = item.TotalOptions,
                            UnvestedOptions = item.UnvestedOptions,
                            VestedOptions = item.VestedOptions,
                            VestingDate = item.VestingDate,
                            VestingMonths = item.VestingMonths
                        };
                        listBonusOptions.Add(obj);
                    }
                    else
                    {
                        listVestedOption.Add(item);
                    }
                }

                foreach (var item in listVestedOption)
                {
                    item.BonusOptions = listBonusOptions.Where(m => m.SchemeName == item.SchemeName).ToList();
                }
                listVestedOption = listVestedOption.OrderByDescending(x => x.AllocationDate)
           .ToList();
                return Ok(listVestedOption);

            }

        }



        [ActionName("GetRecalculateExercises")]
        [HttpPost]
        public IHttpActionResult GetRecalculateExercises([FromBody] GetRecalculateExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ExerciseOptionsByExerciseId> exeroptions = new List<ExerciseOptionsByExerciseId>();

                    List<GetRecalculateExercisesResponse> response = new List<GetRecalculateExercisesResponse>();

                    exeroptions = db.Database.SqlQuery<ExerciseOptionsByExerciseId>(
                        "GetExerciseOptionsByExerciseId @Token ",
                        new SqlParameter("@Token", request.Token)
                    ).ToList();


                    if (exeroptions != null)
                    {

                        foreach (ExerciseOptionsByExerciseId item in exeroptions)
                        {
                            decimal MP = item.FMV;
                            decimal TotalPerquisiteValue = 0;
                            decimal TotalExerciseAmount = 0;

                            List<IndividualSchemeExerciseDetails> exerprice = new List<IndividualSchemeExerciseDetails>();

                            exerprice = db.Database.SqlQuery<IndividualSchemeExerciseDetails>(
                            "GetIndividualSchemeExerciseDetails @ExerciseNo ",
                            new SqlParameter("@ExerciseNo", item.ExerciseNumber)
                            ).ToList();

                            foreach (IndividualSchemeExerciseDetails list in exerprice)
                            {
                                decimal? PerquesiteValue = 0;

                                decimal BPT;
                                decimal SPT;
                                SPT = Math.Round(list.ExerciseOptions * MP, 0, MidpointRounding.AwayFromZero);
                                BPT = Math.Round(list.ExercisePrice * list.ExerciseOptions, 0, MidpointRounding.AwayFromZero);
                                PerquesiteValue = Math.Round(SPT - BPT, 0, MidpointRounding.AwayFromZero);                                
                                TotalPerquisiteValue += PerquesiteValue ?? 0;
                                TotalExerciseAmount += BPT;
                            }

                            NewTaxRate newtaxrate = db.Database.SqlQuery<NewTaxRate>("sp_getEmpTaxNew @EmpId, @PV",
                            new SqlParameter("EmpId", request.Token),
                            new SqlParameter("PV", TotalPerquisiteValue)
                            ).FirstOrDefault();

                            double taxrate = 31.2;

                            if (newtaxrate != null)
                            {
                              if (newtaxrate.TaxRate >= 31.2 )
                                {
                                    taxrate = newtaxrate.TaxRate ?? 31.2;
                                }
                            }

                            decimal taxper = Convert.ToDecimal(taxrate);
                            decimal PTR = TotalPerquisiteValue;

                            decimal PerquesiteTax = Math.Round((PTR * taxper) / 100, 0, MidpointRounding.AwayFromZero);

                            response.Add(new GetRecalculateExercisesResponse
                            {
                                ExerciseDate = item.ExerciseDate,
                                ExerciseNumber = item.ExerciseNumber,
                                FMV = item.FMV,
                                TotalAmount = TotalExerciseAmount + PerquesiteTax,
                                OptionsExercised = item.OptionsExercised,
                                ExerciseId = item.ExerciseId
                                
                            }) ; 
                        }
                    }

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        //[START] exercise date filter 

        [ActionName("GetExerciseSummaryByDate")]
        [HttpPost]
        public IHttpActionResult GetExerciseSummaryByDate(HttpRequestMessage requestMessage, [FromBody] GetEsopStatusByDate getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {

                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r = requestMessage.Headers.GetValues("UserName");
                    if (r.ElementAt(0) != getEsopStatus.TokenNumber)
                    {
                        return BadRequest();
                    }

                    else
                    {
                        try
                        {
                            List<EmployeeExerciseFormNew> EEFFinal = new List<EmployeeExerciseFormNew>();
                            List<EmployeeExerciseFormNew> EEFResp = new List<EmployeeExerciseFormNew>();
                             EEFResp = db.Database.SqlQuery<EmployeeExerciseFormNew>("usp_GetExerciseSummaryPGNewByDate @TokenNumber, @StartDate, @EndDate",
                                 new SqlParameter("TokenNumber", ((object)getEsopStatus.TokenNumber) ?? DBNull.Value),
                                 new SqlParameter("StartDate", getEsopStatus.StartDate),
                                 new SqlParameter("EndDate", getEsopStatus.EndDate)).ToList();
                            if (EEFResp != null)
                            {
                                if (EEFResp.Count > 0)
                                {
                                    var query = EEFResp.GroupBy(x => x.ExerciseNumber)
                  .Where(g => g.Count() > 1)
                  .Select(y => y.Key)
                  .ToList();
                                    foreach (var t in query)
                                    {
                                        EEFResp.RemoveAll(x => x.ExerciseNumber == t);
                                    }
                                    if (EEFResp.Count > 0)
                                    {


                                        foreach (EmployeeExerciseFormNew eef in EEFResp)
                                        {
                                            eef.schemeItems = new List<SchemeItem>();
                                            eef.schemeItems = db.Database.SqlQuery<SchemeItem>("usp_GetExerciseSummarySchemes @ExerciseId",
                                     new SqlParameter("ExerciseId", eef.ID)).ToList();
                                            eef.OptionsOpted = eef.schemeItems.Sum(item => item.OptionsOpted);

                                            //eef.FileNamesList = new List<FileNamesList>();
                                            //eef.FileNamesList = db.Database.SqlQuery<FileNamesList>("usp_Get_FileName @ExerciseID",
                                            //        new SqlParameter("ExerciseID", eef.ID)
                                            //        ).ToList();
                                            eef.FileNamesList = new List<ExerciseFormMappingBindingModel>();
                                            eef.FileNamesList = db.Database.SqlQuery<ExerciseFormMappingBindingModel>("exec usp_GetExerciseFormsByExerciseID @ExerciseID", new SqlParameter("ExerciseID", eef.ID)).ToList();
                                        }

                                    }
                                    if (query.Count > 0)
                                    {
                                        foreach (var exno in query)
                                        {
                                            List<EEF_EH_Combined> item = db.Database.SqlQuery<EEF_EH_Combined>("usp_GetExerciseDetailsSameExNo @ExNo",
                                         new SqlParameter("ExNo", exno)).ToList();
                                            if (item.Count > 0)
                                            {
                                                foreach (EEF_EH_Combined eefeh in item)
                                                {
                                                    List<ExerciseFormMappingBindingModel> fnl = db.Database.SqlQuery<ExerciseFormMappingBindingModel>("exec usp_GetExerciseFormsByExerciseID @ExerciseID", new SqlParameter("ExerciseID", eefeh.ID)).ToList();

                                                    SchemeItem si = new SchemeItem
                                                    {
                                                        ExerciseAmount = eefeh.ExerciseAmount ?? 0,
                                                        GrantOptionId = eefeh.GrantOptionId,
                                                        NetProfit = eefeh.NetProfit,
                                                        OptionsOpted = eefeh.OptionsOpted,
                                                        PerquesiteTax = eefeh.PerquesiteTax,
                                                        PerquisiteValue = eefeh.PerquisiteValue,
                                                        SchemeCode = eefeh.SchemeCode,
                                                        SchemeId = eefeh.SchemeId,
                                                        SchemeName = eefeh.SchemeName
                                                    };
                                                    EmployeeExerciseFormNew eefw = new EmployeeExerciseFormNew
                                                    {
                                                        Approval = eefeh.Approval.Trim(),
                                                        ApprovedBy = eefeh.ApprovedBy,
                                                        ApprovedDate = eefeh.ApprovedDate,
                                                        CreatedBy = eefeh.CreatedBy,
                                                        CreatedDate = eefeh.CreatedDate,
                                                        ExerciseAmount = eefeh.ExerciseAmount,
                                                        ExerciseDate = eefeh.ExerciseDate,
                                                        ExerciseNumber = eefeh.ExerciseNumber,
                                                        ExercisePaymentMethod = eefeh.ExercisePaymentMethod,
                                                        ID = eefeh.ID,
                                                        InternetPaymentCharges = eefeh.InternetPaymentCharges,
                                                        IsActive = eefeh.IsActive,
                                                        isOfferedPricePaid = eefeh.isOfferedPricePaid,
                                                        isPerquisiteTaxPaid = eefeh.isPerquisiteTaxPaid,
                                                        MarketPrice = eefeh.MarketPrice,
                                                        ModifiedBy = eefeh.ModifiedBy,
                                                        ModifiedDate = eefeh.ModifiedDate,
                                                        OfferedPrice = eefeh.OfferedPrice,
                                                        OptionsOpted = eefeh.OptionsOpted,
                                                        PerquesitePaymentMethod = eefeh.PerquesitePaymentMethod,
                                                        PerquisiteTax = eefeh.PerquisiteTax,
                                                        PerquisiteTaxPercent = eefeh.PerquisiteTaxPercent,
                                                        Remarks = eefeh.Remarks,
                                                        TokenNumber = eefeh.TokenNumber
                                                    };
                                                    eefw.FileNamesList = new List<ExerciseFormMappingBindingModel>();
                                                    foreach (ExerciseFormMappingBindingModel efmbm in fnl)
                                                    {
                                                        eefw.FileNamesList.Add(efmbm);
                                                    }
                                                    eefw.schemeItems = new List<SchemeItem>();
                                                    eefw.schemeItems.Add(si);
                                                    EEFResp.Add(eefw);
                                                }

                                            }
                                        }
                                    }

                                }
                            }
                            if (EEFResp.Count > 0)
                            {
                                EEFFinal = EEFResp.OrderByDescending(x => x.ExerciseDate).ToList();
                            }
                            return Ok(EEFFinal);
                        }
                        catch (Exception ex)
                        {
                            return InternalServerError(ex.InnerException);
                        }
                    }
                }

                else
                {
                    return BadRequest();
                }
            }

        }

        //[END] exercise date filter 


        //[START] exercise now 

        [ActionName("GetEsopStatusNew")]
        [HttpPost]
        public IHttpActionResult GetEsopStatusNew([FromBody] GetEsopStatus getEsopStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EsopStatus esop = new EsopStatus();

                var command = db.Database.Connection.CreateCommand();
                command.CommandText = "[dbo].[usp_GetEsopStatusNew]";// + req.year+","+ req.month+","+ req.tokenid;
                command.CommandType = CommandType.StoredProcedure;

                DbParameter param = command.CreateParameter();
                param.ParameterName = "@TokenNumber";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = getEsopStatus.TokenNumber;

                command.Parameters.Add(param);

                db.Database.Connection.Open();
                var reader = command.ExecuteReader();

                List<RSUGrantMapping> RGMResp = new List<RSUGrantMapping>();
                RGMResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<RSUGrantMapping>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (RGMResp.Count != 0)
                {
                    RGMResp = RGMResp.OrderByDescending(m => m.SchemeID).ToList();
                }

                reader.NextResult();

                List<SchemeMaster> SM_Resp = new List<SchemeMaster>();
                SM_Resp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<SchemeMaster>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                reader.NextResult();

                List<SchemeVestingMapping> SVMResp = new List<SchemeVestingMapping>();
                SVMResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<SchemeVestingMapping>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                reader.NextResult();

                //List<EmployeeExerciseForm> EEFResp = new List<EmployeeExerciseForm>();
                //EEFResp = ((IObjectContextAdapter)db)
                //.ObjectContext
                //.Translate<EmployeeExerciseForm>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                List<_EmployeeExerciseForm> EEFResp = new List<_EmployeeExerciseForm>();
                EEFResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<_EmployeeExerciseForm>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                if (EEFResp != null)
                {

                    EEFResp = EEFResp.OrderByDescending(v => v.ModifiedDate).ToList();
                    for (int i = 0; i < EEFResp.Count(); i++)
                    {
                        _EmployeeExerciseForm obj = new _EmployeeExerciseForm();
                        obj.FileNamesList = new List<FileNamesList>();
                        obj.FileNamesList = db.Database.SqlQuery<FileNamesList>("usp_Get_FileName @ExerciseID",
                                new SqlParameter("ExerciseID", EEFResp[i].ID)
                                ).ToList();

                        EEFResp[i].FileNamesList = new List<FileNamesList>();
                        EEFResp[i].FileNamesList = obj.FileNamesList;

                    }
                }

                reader.NextResult();

                List<VestedOptionsResults> VOResp = new List<VestedOptionsResults>();
                VOResp = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<VestedOptionsResults>(reader).ToList();//, "Blogs", MergeOption.AppendOnly);

                reader.NextResult();

                var exercisePayment = new List<ExercisePaymentDetails>();
                exercisePayment = ((IObjectContextAdapter)db)
                .ObjectContext
                .Translate<ExercisePaymentDetails>(reader).ToList();

                //if (esop.exercisePayments != null)
                //{
                //    esop.exercisePayments = exercisePayment; //Exercise payments details with payment status.. added by vivek
                //}
                if (exercisePayment != null)
                {
                    foreach (var item in EEFResp)
                    {
                        item.exercisePayments = exercisePayment.Where(m => m.ExerciseID == item.ID).ToList();
                    }
                }

                esop.rsuGrantMappings = RGMResp;//db.RSUGrantMappings.Where(x => x.TokenNumber == getEsopStatus.TokenNumber).ToList();
                if (esop.rsuGrantMappings != null)
                {
                    esop.schemeMasters = SM_Resp;// db.SchemeMasters.Join(db.RSUGrantMappings, s => s.SchemeID, r => r.SchemeID, (s, r) => new { s, r }).Where(r => r.r.TokenNumber == getEsopStatus.TokenNumber).Select(x => x.s).ToList();
                    esop.schemeVestingMappings = SVMResp;//db.SchemeVestingMappings.Join(db.RSUGrantMappings, s => s.SchemeID, r => r.SchemeID, (s, r) => new { s, r }).Where(r => r.r.TokenNumber == getEsopStatus.TokenNumber).Select(x => x.s).OrderBy(s => s.Months).OrderBy(o => new { o.SchemeVestingID ,o.SchemeID, o.Months }).ToList();
                    esop.employeeExerciseForms = EEFResp;//db.EmployeeExerciseForms.Where(x => x.TokenNumber == getEsopStatus.TokenNumber && x.Approval != "C").ToList();

                    esop.VestedOptionsResult = VOResp.ToList(); //VOResp.Select(o => { o.UnvestedOptions = (o.BonusPercent == null || o.BonusPercent == 0 ? 1 : o.BonusPercent) * (o.OptionsGranted - o.Exercised) - o.VestedOptions - o.CancelledOptions; return o; }).ToList();//db.Database.SqlQuery<VestedOptionsResults>("usp_GetEsopStatus @TokenNumber",
                                                                //new SqlParameter("TokenNumber", getEsopStatus.TokenNumber)).ToList();

                    return Ok(esop);
                }
                else
                    return Ok("Token Number DoesNot Exist");
            }
        }

        //[END]exercise now 

        //[start] Sprint 2 exercisable vesting

        [HttpPost, ActionName("GetExercisableVestings")]
        public IHttpActionResult GetExercisableVestings([FromBody] ExercisableVestingsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                        List<ExercisableVestingsResponse> response = db.Database.SqlQuery<ExercisableVestingsResponse>("uspGetExercisableVestings @TokenNumber, @SchemeId, @ExerciseOptions",
                        new SqlParameter("TokenNumber", request.TokenNumber),
                        new SqlParameter("SchemeId", request.SchemeId),
                        new SqlParameter("ExerciseOptions", request.ExerciseOptions)).ToList();
                        return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }


        //[end] Sprint 2 exercisable vesting

    }
}
