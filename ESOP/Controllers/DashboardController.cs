using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.DashboardBinding;

namespace ESOP.Controllers
{
   [BasicAuthantication]
   [BasicAction]
 
    public class DashboardController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetOpenGrantHRDash")]
        [HttpPost]
        public IHttpActionResult GetOpenGrantHRDash([FromBody] GetHR getHR)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                GetOpenGrant response = new GetOpenGrant();
                var p = (from ro in db.RoleMappings join em in db.EmployeeMasters on ro.EmpID equals em.Id where (em.EmpID == getHR.TokenNumber && em.IsActive == true) select new { ro.RoleID }).FirstOrDefault();
                if (p.RoleID == 1)
                {
                    DateTime todayDate = DateTime.Now;
                    var scheme = (
                                    from sc in db.SchemeMasters
                                    join sv in db.SchemeVestingMappings on sc.SchemeID equals sv.SchemeID
                                    where (sc.SchemeID == sv.SchemeID && sc.IsActive == true)
                                    select new { sc.SchemeID, sc.SchemeCode, sc.SchemeName, sc.SchemeValidFrom, sc.NoOfRSU, sc.ExercisePrice, sc.FieldForDOSeparation, sc.ResidueOptionAdjustment, sc.VestingMonths, sc.BonusDate, sc.BonusPercent, sc.GrantDate }).ToList();

                    var RSU = (
                            from sc in db.SchemeMasters
                            join rsu in db.RSUGrantMappings on sc.SchemeID equals rsu.SchemeID
                            join sv in db.SchemeVestingMappings on sc.SchemeID equals sv.SchemeID
                            where (sc.SchemeID == rsu.SchemeID && sc.IsActive == true)
                            select new { sc.SchemeID, sc.SchemeCode, sc.SchemeName, sc.SchemeValidFrom, sc.NoOfRSU, sc.ExercisePrice, sc.FieldForDOSeparation, sc.ResidueOptionAdjustment, sc.VestingMonths, sc.BonusDate, sc.BonusPercent, sc.GrantDate }).ToList();

                    var result = scheme.Except(scheme.Where(o => RSU.Select(s => s.SchemeID).ToList().Contains(o.SchemeID))).ToList();

                    //  var z= result.Where(x => x.SchemeName.Contains(getHR.SearchValue) ||  x.SchemeID.ToString().Contains(getHR.SearchValue) );
                    var z = result.Where(x => x.SchemeName.ToLower().Contains(getHR.SearchValue.ToLower()) || x.SchemeCode.ToLower().Contains(getHR.SearchValue.ToLower()));




                    int iPageSize = 10;
                    var PagedData = z.OrderByDescending(a => a.SchemeID).Skip((int.Parse(getHR.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    response.Count = z.Count();
                    //response.sche = PagedData.AsEnumerable().Select(o => new SchemeMaster
                    //{
                    //    SchemeID = o.SchemeID,
                    //    SchemeCode = o.SchemeCode,
                    //    SchemeName = o.SchemeName,
                    //    SchemeValidFrom = o.SchemeValidFrom,
                    //    ExercisePrice = o.ExercisePrice,
                    //    FieldForDOSeparation = o.FieldForDOSeparation,
                    //    NoOfRSU = o.NoOfRSU,
                    //    ResidueOptionAdjustment = o.ResidueOptionAdjustment,
                    //    VestingMonths = o.VestingMonths,
                    //    BonusDate = o.BonusDate,
                    //    BonusPercent = o.BonusPercent,
                    //    GrantDate = o.GrantDate
                    //}).ToList();
                    List<SchemeMaster> lsm = new List<SchemeMaster>();
                    lsm = PagedData.AsEnumerable().Select(o => new SchemeMaster
                    {
                        SchemeID = o.SchemeID,
                        SchemeCode = o.SchemeCode,
                        SchemeName = o.SchemeName,
                        SchemeValidFrom = o.SchemeValidFrom,
                        ExercisePrice = o.ExercisePrice,
                        FieldForDOSeparation = o.FieldForDOSeparation,
                        NoOfRSU = o.NoOfRSU,
                        ResidueOptionAdjustment = o.ResidueOptionAdjustment,
                        VestingMonths = o.VestingMonths,
                        BonusDate = o.BonusDate,
                        BonusPercent = o.BonusPercent,
                        GrantDate = o.GrantDate
                    }).ToList();
                    foreach (SchemeMaster sm in lsm)
                    {
                        sm.SchemeVestingDate = db.Database.SqlQuery<DateTime>("usp_GetFirstVesting @SchemId",
                             new SqlParameter("SchemId", sm.SchemeID)
                             ).FirstOrDefault();
                    }
                    response.sche = lsm;
                }
                return Ok(response);
            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetOnHoldHRDash")]
        [HttpPost]
        public IHttpActionResult GetOnHoldHRDash([FromBody] GetHR getHR)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {

                GetOnHoldNew response = new GetOnHoldNew();
                var p = (from ro in db.RoleMappings join em in db.EmployeeMasters on ro.EmpID equals em.Id where (em.EmpID == getHR.TokenNumber && em.IsActive == true) select new { ro.RoleID }).FirstOrDefault();
                if (p.RoleID == 1)
                {
                    //DateTime todayDate = DateTime.Now;
                    ////var hold = (object)null;
                    //var hold = (from mos in db.UserMOSMappings
                    //            join em in db.EmployeeMasters on mos.UserId equals em.Id
                    //            join ms in db.ModeOfSeperations on mos.MOSId equals ms.ID
                    //            where (mos.IsActive == true)                                
                    //            select new {em.Id, em.EmpID, em.EmpName, em.Designation, em.OfficialEmailID, em.EmailID, em.DOJ, ms.Name
                    //            }).ToList();

                    // response.RSUGrant = new List<EmployeeList>();

                    /*SHANNAN
                    var hold = db.Database.SqlQuery<OnHoldHRDash>("USP_GET_OnHoldHRDash @SearchValue",
                             new SqlParameter("SearchValue", getHR.SearchValue)
                             ).ToList();
                    int iPageSize = 10;
                    var PagedData = hold.OrderByDescending(a => a.EmpName).Skip((int.Parse(getHR.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    response.Count = hold.Count();
                    response.holdEmp = PagedData.AsEnumerable().Select(o => new OnHoldHRDash
                    {
                        SchemeID = o.SchemeID,
                        SchemeCode = o.SchemeCode,
                        EmpName = o.EmpName,
                        OnHold = o.OnHold,
                        RSUID = o.RSUID,
                        SchemeName = o.SchemeName,
                        TokenNumber = o.TokenNumber
                    }).ToList();*/

                    var hold = db.Database.SqlQuery<OnHoldHRDashNew>("USP_GET_OnHoldHRDashNew @SearchValue",
                             new SqlParameter("SearchValue", getHR.SearchValue)
                             ).ToList();
                    int iPageSize = 10;
                    var PagedData = hold.OrderByDescending(a => a.EmpName).Skip((int.Parse(getHR.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    response.Count = hold.Count();
                    response.holdEmp = PagedData.AsEnumerable().Select(o => new OnHoldHRDashNew
                    {
                        EmpName = o.EmpName,
                        OnHold = o.OnHold,
                        TokenNumber = o.TokenNumber
                    }).ToList();

                }
                return Ok(response);
            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetTranferHRDash")]
        [HttpPost]
        public IHttpActionResult GetTranferHRDash([FromBody] GetHR getHR)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                GetOnhold response = new GetOnhold();
                List<EmployeeList> list = new List<EmployeeList>();
                var p = (from ro in db.RoleMappings join em in db.EmployeeMasters on ro.EmpID equals em.Id where (em.EmpID == getHR.TokenNumber && em.IsActive == true) select new { ro.RoleID }).FirstOrDefault();
                if (p.RoleID == 1)
                {
                    DateTime todayDate = DateTime.Now;

                    //var hold = (
                    //    from mos in db.UserMOSMappings
                    //    join em in db.EmployeeMasters on mos.UserId equals em.Id
                    //    join ms in db.ModeOfSeperations on mos.MOSId equals ms.ID
                    //    where (mos.IsActive == true && mos.MOSId==8)
                    //    select new { em.Id, em.EmpID, em.EmpName, em.Designation, em.OfficialEmailID, em.EmailID,em.DOJ, ms.Name }).ToList();

                    var hold = db.Database.SqlQuery<TransferCaseDashBoard>("USP_GET_TranferHRDash @SearchValue",
                            new SqlParameter("SearchValue", getHR.SearchValue)
                            ).ToList();

                    int iPageSize = 10;
                    var PagedData = hold.OrderByDescending(c => c.EmpName).Skip((int.Parse(getHR.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    response.Count = hold.Count();
                    response.transferEmp = PagedData.AsEnumerable().Select(o => new TransferCaseDashBoard
                    {
                        EmpName = o.EmpName,
                        CostCenterName = o.CostCenterName,
                        EntityName = o.EntityName,
                        OptionUnvested = o.OptionUnvested,
                        OptionVested = o.OptionVested,
                        TokenNumber = o.TokenNumber,
                        TransferDate = o.TransferDate
                    }).ToList();
                }
                return Ok(response);
            }
        }

        [HttpPost, ActionName("Dashboard_ExerciseList")]
        public IHttpActionResult Dashboard_ExerciseList([FromBody] DashboardData_Req req)
        {
            var ListResponse = new ListResponse();
            try
            {
                var ProductionDetails = db.Database.SqlQuery<ExerciseListDashboard>("USP_Dashboard_ExerciseList @Role,@Mode",
                    new SqlParameter("Role", req.Role),
                    new SqlParameter("Mode", req.Mode)
                    ).ToList();

                if (ProductionDetails != null && ProductionDetails.Count > 0)
                {

                    int iPageSize = 100;
                    var paged = ProductionDetails.OrderByDescending(x => x).Skip((int.Parse(req.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    //response.RSUGrant = paged.AsEnumerable().ToList();
                    //response.Message = "Success";
                    //response.Count = response.RSUGrant.Count();
                    //return Ok(response);


                    //ListResponse = new ListResponse()
                    //{
                    //    ID = 1,
                    //    ResponseData = Data,
                    //    Message = "Success"
                    //};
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

        [AllRolesAuthorization(new int[] { 1 })]
        [HttpPost, ActionName("Get_SchmemeStatusList")]
        public IHttpActionResult Get_SchmemeStatusList([FromBody] SchmemeStatus_Req request)
        {

            SchmemeStatus obj = new SchmemeStatus();
            try
            {
                obj.SchmemeStatusList_Resp = new List<SchmemeStatusList_Resp>();
                obj.SchmemeStatusList_Resp = db.Database.SqlQuery<SchmemeStatusList_Resp>("USP_Get_SchmemeStatusList @SchemeID",
                    new SqlParameter("SchemeID", request.SchemeID)
                    ).ToList();

                if (obj.SchmemeStatusList_Resp.Count > 0)
                {
                    //int iPageSize = 1000;
                    // var paged = obj.SchmemeStatusList_Resp.OrderByDescending(x => x.GrantDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    // obj.SchmemeStatusList_Resp = paged.AsEnumerable().ToList();
                    obj.SchmemeStatusList_Resp = obj.SchmemeStatusList_Resp;
                    obj.Message = "Success";
                    obj.Count = obj.SchmemeStatusList_Resp.Count();
                    return Ok(obj);
                }
                else
                {
                    obj.Count = 0;
                    obj.Message = "No Record Found!!!";
                    return Ok(obj);
                }
            }
            catch (Exception ex)
            {
                obj.Message = "Error occurred.";
                return Content(HttpStatusCode.InternalServerError, obj);
            }
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [HttpPost, ActionName("Get_PaymentPending_ExerciseList")]
        public IHttpActionResult Get_PaymentPending_ExerciseList(HttpRequestMessage requestMessage, [FromBody] PaymentPending_ExerciseList_Req request)
        {

            PaymentPending_ExerciseList obj = new PaymentPending_ExerciseList();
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
                        obj.PaymentPending_ExerciseList_Resp = new List<PaymentPending_ExerciseList_Resp>();
                        obj.PaymentPending_ExerciseList_Resp = db.Database.SqlQuery<PaymentPending_ExerciseList_Resp>("USP_Get_PaymentPending_ExerciseList @SearchValue",
                            new SqlParameter("SearchValue", (object)request.SearchValue ?? DBNull.Value)
                            ).ToList();

                        if (obj.PaymentPending_ExerciseList_Resp.Count > 0)
                        {
                            int iPageSize = 10;
                            var paged = obj.PaymentPending_ExerciseList_Resp.OrderByDescending(x => x.ExerciseDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                            obj.PaymentPending_ExerciseList_Resp = paged.AsEnumerable().ToList();
                            obj.Message = "Success";
                            obj.Count = obj.PaymentPending_ExerciseList_Resp.Count();
                            return Ok(obj);
                        }
                        else
                        {
                            obj.Count = 0;
                            obj.Message = "No Record Found!!!";
                            return Ok(obj);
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
                obj.Message = "Error occurred.";
                return Content(HttpStatusCode.InternalServerError, obj);
            }
        }


        [AllRolesAuthorization(new int[] { 3,4,5,6,7 })]
        [HttpPost, ActionName("GetDepositoryMaster")]
        public IHttpActionResult GetDepositoryMaster()
        {
            var ListResponse = new ListResponse();
            try
            {
                var Data = db.Database.SqlQuery<DepositoryMasterResp>("usp_Get_DepositoryMaster").ToList();

                if (Data != null && Data.Count > 0)
                {
                    ListResponse.ID = 1;
                    ListResponse.ResponseData = Data;
                    ListResponse.Message = "Success";
                    return Ok(ListResponse);
                }
                else
                {
                    ListResponse.ID = 0;
                    ListResponse.ResponseData = null;
                    ListResponse.Message = "Failed";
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

        [AllRolesAuthorization(new int[] { 1,8,9,10,11,2 ,3})]
        [HttpPost, ActionName("OptionsAboutToLapse")]
        public IHttpActionResult OptionsAboutToLapse([FromBody] OptionsAboutToLapseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<OptionsAboutToLapse> response= db.Database.SqlQuery<OptionsAboutToLapse>("usp_GetLapsingIn30Days @Token",
                             new SqlParameter("Token", request.Token)
                             ).ToList();
                    return Ok(response);
                }
                catch(Exception ex)
                {
                    return InternalServerError();
                }                
            }
        }

        [AllRolesAuthorization(new int[] { 1, 8, 9, 10, 11, 2,3 })]
        [HttpPost, ActionName("GetDashboardGrantedOptionsList")]
        public IHttpActionResult GetDashboardGrantedOptionsList([FromBody] OptionsAboutToLapseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {                    
                    List<GrantedList> response = db.Database.SqlQuery<GrantedList>("usp_GetDashboardOptionsList @Token, @Type",
                             new SqlParameter("Token", request.Token),
                             new SqlParameter("Type", "Granted")
                             ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 8, 9, 10, 11, 2,3 })]
        [HttpPost, ActionName("GetDashboardExercisableOptionsList")]
        public IHttpActionResult GetDashboardExercisableOptionsList([FromBody] OptionsAboutToLapseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ExercisableList> response = db.Database.SqlQuery<ExercisableList>("usp_GetDashboardOptionsList @Token, @Type",
                             new SqlParameter("Token", request.Token),
                             new SqlParameter("Type", "Exercisable")
                             ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 8, 9, 10, 11, 2 ,3})]
        [HttpPost, ActionName("GetDashboardExercisedOptionsList")]
        public IHttpActionResult GetDashboardExercisedOptionsList([FromBody] OptionsAboutToLapseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ExercisedList> response = db.Database.SqlQuery<ExercisedList>("usp_GetDashboardOptionsList @Token, @Type",
                             new SqlParameter("Token", request.Token),
                             new SqlParameter("Type", "Exercised")
                             ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 8, 9, 10, 11, 2,3 })]
        [HttpPost, ActionName("GetDashboardUnvestedOptionsList")]
        public IHttpActionResult GetDashboardUnvestedOptionsList([FromBody] OptionsAboutToLapseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<UnvestedList> response = db.Database.SqlQuery<UnvestedList>("usp_GetDashboardOptionsList @Token, @Type",
                             new SqlParameter("Token", request.Token),
                             new SqlParameter("Type", "Unvested")
                             ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 8, 9, 10, 11, 2 ,3})]
        [HttpPost, ActionName("GetDashboardLapsedOptionsList")]
        public IHttpActionResult GetDashboardLapsedOptionsList([FromBody] OptionsAboutToLapseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<LapsedList> response = db.Database.SqlQuery<LapsedList>("usp_GetDashboardOptionsList @Token, @Type",
                             new SqlParameter("Token", request.Token),
                             new SqlParameter("Type", "Lapsed")
                             ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

    }
}
