
using ESOP.Models;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Runtime.InteropServices;
using System.Net.Http;
using static ESOP.Helper.Alerts;
using System.Text.RegularExpressions;
using ESOP.Helper;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
   
    public class RsuGrantController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        public MRiseDetResponse MriseNotification { get; private set; }


        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("getRoleSummary")]
        [HttpPost]
        public IHttpActionResult getRoleSummary(HttpRequestMessage requestMessage, [FromBody]RoleSummaryRequest request)
        {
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
                        if (r.ElementAt(0) != request.TokenNumber)
                        {
                            return BadRequest();
                        }

                        else
                        {
                            RoleSummaryResponse rr = new RoleSummaryResponse();
                            if (request.RoleId == 1 || request.RoleId == 3)
                            {
                                List<RoleSummaryResponse> response = new List<RoleSummaryResponse>();
                                response = db.Database.SqlQuery<RoleSummaryResponse>("usp_getAllOptionsSummary @SchemeId, @DateNow",
                                        new SqlParameter("SchemeId", request.SchemeId ?? (object)DBNull.Value), new SqlParameter("DateNow", (object)DBNull.Value)
                                        ).ToList();
                                if (response != null)
                                {
                                    if (response.Count > 0)
                                    {
                                        rr = response[0];
                                        if (rr.Exercisable < 0)
                                        {
                                            rr.Exercisable = 0;
                                        }
                                        if (rr.Cancelled < 0)
                                        {
                                            rr.Cancelled = 0;
                                        }
                                        if (rr.Exercised < 0)
                                        {
                                            rr.Exercised = 0;
                                        }
                                        if (rr.Lapsed < 0)
                                        {
                                            rr.Lapsed = 0;
                                        }
                                        if (rr.TotalOptions < 0)
                                        {
                                            rr.TotalOptions = 0;
                                        }
                                        if (rr.Unvested < 0)
                                        {
                                            rr.Unvested = 0;
                                        }
                                    }
                                }
                            }
                            else
                            {

                                List<RoleSummaryResponse> response = new List<RoleSummaryResponse>();
                                response = db.Database.SqlQuery<RoleSummaryResponse>("Usp_getRoleSummary @TokenNumber, @RoleId",
                                        new SqlParameter("TokenNumber", request.TokenNumber), new SqlParameter("RoleId", request.RoleId)
                                        ).ToList();
                                if (response != null)
                                {
                                    if (response.Count > 0)
                                    {
                                        rr = response[0];
                                        if (rr.Exercisable < 0)
                                        {
                                            rr.Exercisable = 0;
                                        }
                                        if (rr.Cancelled < 0)
                                        {
                                            rr.Cancelled = 0;
                                        }
                                        if (rr.Exercised < 0)
                                        {
                                            rr.Exercised = 0;
                                        }
                                        if (rr.Lapsed < 0)
                                        {
                                            rr.Lapsed = 0;
                                        }
                                        if (rr.TotalOptions < 0)
                                        {
                                            rr.TotalOptions = 0;
                                        }
                                        if (rr.Unvested < 0)
                                        {
                                            rr.Unvested = 0;
                                        }
                                    }
                                }
                            }
                            return Ok(rr);
                        }

                    }

                    else
                    {
                        return BadRequest();
                    }
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

 
        [ActionName("Save")]
        [HttpPost]
        public IHttpActionResult SaveDetails([FromBody]RsuGrantModel rsuGrantModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                RSUGrantMapping rSUGrant = db.RSUGrantMappings.Where(x => x.TokenNumber == rsuGrantModel.TokenNumber && x.SchemeID == rsuGrantModel.SchemeId).FirstOrDefault();
                if (rSUGrant != null)
                {
                    //rSUGrant.ExercisePrice = rsuGrantModel.ExercisePrice;
                    rSUGrant.OptionsGranted = rsuGrantModel.OptionsGranted;
                    db.SaveChanges();
                }
                else
                {

                    RSUGrantMapping rSUGrantMapping = new RSUGrantMapping();
                    rSUGrantMapping.AllocationDate = rsuGrantModel.AllocationDate;
                    rSUGrantMapping.BonusShareAllocation = rsuGrantModel.BonusShareAllocation;
                    rSUGrantMapping.CancelledOptions = rsuGrantModel.CancelledOptions;
                    rSUGrantMapping.CreatedBy = 1;
                    rSUGrantMapping.CreatedDate = DateTime.Now;
                    //rSUGrantMapping.ExercisePrice = rsuGrantModel.ExercisePrice;
                    rSUGrantMapping.GrantOptionId = rsuGrantModel.GrantOptionId;
                    rSUGrantMapping.IsActive = true;
                    rSUGrantMapping.ModifiedBy = 1;
                    rSUGrantMapping.ModifiedDate = DateTime.Now;
                    rSUGrantMapping.OfferedPrice = rsuGrantModel.OfferedPrice;
                    rSUGrantMapping.OptionsGranted = rsuGrantModel.OptionsGranted;
                    rSUGrantMapping.SchemeID = rsuGrantModel.SchemeId;
                    rSUGrantMapping.TokenNumber = rsuGrantModel.TokenNumber;
                    db.RSUGrantMappings.Add(rSUGrantMapping);
                    db.SaveChanges();

                }

                return Ok("RsuGrant details successfully added!!!");
            }
        }

      
        [ActionName("Get")]
        [HttpPost]
        public IHttpActionResult GetDetails([FromBody]GetRsuList getRsuList)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<RSUGrantMapping> rSUGrantMappingsList = new List<RSUGrantMapping>();
                int iPageSize = 10;

                var paged = db.RSUGrantMappings.OrderByDescending(x => x.ID).Skip((int.Parse(getRsuList.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                rSUGrantMappingsList = paged.AsEnumerable().ToList();

                return Ok(rSUGrantMappingsList);
            }

        }


        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("Delete")]
        [HttpDelete]
        public IHttpActionResult DeleteRsu([FromBody]DeleteRsu deleteRsu)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var rsu = db.RSUGrantMappings.Where(x => x.ID == deleteRsu.Id).FirstOrDefault();
                if (rsu != null)
                {
                    rsu.IsActive = deleteRsu.IsActive;
                    db.SaveChanges();
                    return Ok("Deleted Successfully");
                }
                else
                {
                    return Ok("No record found!!");
                }
            }
        }


        [AllRolesAuthorization(new int[] { 1,3 })]
        public IHttpActionResult Search([FromBody]Search search)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<RSUGrantMapping> rSUGrantMappings = db.Database.SqlQuery<RSUGrantMapping>("sp_search @SearchString",
                    new SqlParameter("EmpCode", search.SearchString)
                    ).ToList();
                if (rSUGrantMappings.Count > 0)
                {
                    int iPageSize = 10;
                    var paged = rSUGrantMappings.OrderByDescending(x => x.ID).Skip((int.Parse(search.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    List<RSUGrantMapping> rSUGrantMappingsList = paged.AsEnumerable().ToList();
                    return Ok(rSUGrantMappingsList);
                }
                return null;
            }
        }


        public IHttpActionResult GrantReport([FromBody]SearchGrantReport searchGrantReport)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<GrantReport> GrantReport = db.Database.SqlQuery<GrantReport>("sp_Grant @EmpId,@SchemeId,@FromGrant,@ToGrant",
                    new SqlParameter("EmpId", searchGrantReport.EmpId),
                    new SqlParameter("SchemeId", searchGrantReport.SchemeId),
                    new SqlParameter("FromGrant", searchGrantReport.FromGrant),
                    new SqlParameter("ToGrant", searchGrantReport.ToGrant)
                    ).ToList();
                if (GrantReport.Count > 0)
                {
                    int iPageSize = 10;
                    var paged = GrantReport.OrderByDescending(x => x.AllocationDate).Skip((int.Parse(searchGrantReport.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    List<GrantReport> GrantList = paged.AsEnumerable().ToList();
                    return Ok(GrantList);
                }
                return null;
            }
        }

       
        public IHttpActionResult SubmitRSUGrants([FromBody]SubmitRSUGrantsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                if (request.RSUGrants != null)
                {
                    if (request.RSUGrants.Count > 0)
                    {
                        try
                        {
                            foreach (var rsugrant in request.RSUGrants)
                            {
                                //response.Custom = "sql";
                                db.Database.ExecuteSqlCommand(
                       "sp_InsertUpdateRSUGrantMapping @TokenNo, @FirstName, @LastName, @Email, @PhoneNo, @SchemeCode, @OptionsGranted, @OfferedPrice, @BonusShareAllocation, @AllocationDate, @CancelledOptions, @Username",
                       new SqlParameter("TokenNo", rsugrant.TokenNo),
                       new SqlParameter("FirstName", DbNullable(rsugrant.FirstName)),
                       new SqlParameter("LastName", DbNullable(rsugrant.LastName)),
                       new SqlParameter("Email", DbNullable(rsugrant.Email)),
                       new SqlParameter("PhoneNo", DbNullable(rsugrant.PhoneNo)),
                       new SqlParameter("SchemeCode", request.SchemeCode),
                       new SqlParameter("OptionsGranted", rsugrant.OptionsGranted),
                       new SqlParameter("OfferedPrice", rsugrant.OfferedPrice == null ? 0 : rsugrant.OfferedPrice),
                       new SqlParameter("BonusShareAllocation", rsugrant.BonusShareAllocation == null ? 0 : rsugrant.BonusShareAllocation),
                       new SqlParameter("AllocationDate", SqlDateTime.Null),
                       new SqlParameter("CancelledOptions", rsugrant.CancelledOptions == null ? 0 : rsugrant.CancelledOptions),
                       new SqlParameter("Username", request.Username)

                       );
                                var empN = db.EmployeeMasters.Where(x => x.EmpID == rsugrant.TokenNo).SingleOrDefault();
                                if (empN != null)
                                {
                                    var message = "You have been allocated grant with Scheme Code : " + request.SchemeCode + "  and with " + rsugrant.OptionsGranted + " options!!";
                                    notify(message, "RSU Allocated", DateTime.Now, empN.Id, 0, false, false);
                                }
                            }

                            return Ok("Success");
                        }
                        catch (Exception ex)
                        {
                            return InternalServerError();
                        }

                    }
                    else
                    {
                        return Ok("No RSU grants found.");
                    }
                }
                else
                {
                    return Ok("No RSU grants found.");
                }
            }
        }


        [AllRolesAuthorization(new int[] { 1 })]
        public IHttpActionResult SubmitRSUGrantsNew([FromBody]SubmitRSUGrantsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                if (request.RSUGrants != null)
                {
                    if (request.RSUGrants.Count > 0)
                    {
                        try
                        {
                            foreach (var rsugrant in request.RSUGrants)
                            {

                                db.Database.ExecuteSqlCommand(
                                "sp_InsertUpdateRSUGrantMappingNewRSU @TokenNo, @FirstName, @LastName, @Email, @PhoneNo, @SchemeCode, @OptionsGranted, @OfferedPrice, @BonusShareAllocation, @AllocationDate, @CancelledOptions, @Username",
                                new SqlParameter("TokenNo", rsugrant.TokenNo),
                                new SqlParameter("FirstName", DbNullable(rsugrant.FirstName)),
                                new SqlParameter("LastName", DbNullable(rsugrant.LastName)),
                                new SqlParameter("Email", DbNullable(rsugrant.Email)),
                                new SqlParameter("PhoneNo", DbNullable(rsugrant.PhoneNo)),
                                new SqlParameter("SchemeCode", request.SchemeCode),
                                new SqlParameter("OptionsGranted", rsugrant.OptionsGranted),
                                new SqlParameter("OfferedPrice", rsugrant.OfferedPrice == null ? 0 : rsugrant.OfferedPrice),
                                new SqlParameter("BonusShareAllocation", rsugrant.BonusShareAllocation == null ? 0 : rsugrant.BonusShareAllocation),
                                new SqlParameter("AllocationDate", SqlDateTime.Null),
                                new SqlParameter("CancelledOptions", rsugrant.CancelledOptions == null ? 0 : rsugrant.CancelledOptions),
                                new SqlParameter("Username", request.Username)

                                );
                                var empN = db.EmployeeMasters.Where(x => x.EmpID == rsugrant.TokenNo).SingleOrDefault();
                                if (empN != null)
                                {
                                    AlertResponse alertResponse = new AlertResponse();
                                    AlertGrantAllotment aga = new AlertGrantAllotment();
                                    var message = "You have been allocated grant with Scheme Code : " + request.SchemeCode + "  and with " + rsugrant.OptionsGranted + " options!!";
                                    notify(message, "RSU Allocated", DateTime.Now, empN.Id, 0, false, false);
                                    aga.Options = rsugrant.OptionsGranted??0;
                                    aga.SchemeCode = request.SchemeCode;
                                    aga.TokenNumber = rsugrant.TokenNo;
                                    //alertResponse = SendAlertGrantAllotment(aga, "GrantAllot");
                                    aga.GrantDate = db.SchemeMasters.Where(x => x.SchemeCode == request.SchemeCode).Select(x => x.GrantDate).Single();
                                    //alertResponse = SendAlertGrantAllotment(aga, "EmpGrantAllot");
                                    alertResponse = SendAlertGrantAllotment(aga, request.SchemeCode);

                                    var emp = db.secreterial_batchmaster.Where(x => x.tokennumber == rsugrant.TokenNo && x.isactive == true &&
                                    x.fromdate <= DateTime.Today.Date && x.todate >= DateTime.Today.Date).SingleOrDefault();
                                    if(emp != null)
                                    {
                                        alertResponse = new AlertResponse();
                                        message = "You have been allocated grant with Scheme Code : " + request.SchemeCode + "  and with " + rsugrant.OptionsGranted + " options and window is closed";
                                        notify(message, "RSU Allocated Window Closed", DateTime.Now, empN.Id, 0, false, false);
                                        alertResponse = SendDefaultAlert(rsugrant.TokenNo, "GrantAllotWindowClosed");


                                        //[Start] Mrise
                                                                                
                                        //MRiseDetResponse mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity, @TokenNumber",
                                        //new SqlParameter("Activity", "MESOP RSUGrants"),
                                        //new SqlParameter("TokenNumber", emp.tokennumber)
                                        //).FirstOrDefault();
                                        //if (mRiseDetResponse.isMnM == true)
                                        //{
                                        //    string content = MriseNotification.Content.Replace("_StrScheme_", request.SchemeCode).Replace("_StrOptionGranted_", rsugrant.OptionsGranted.ToString()); ;

                                        //    bool mrise = MriseAuth.GetServiceResponse(emp.tokennumber, int.Parse(rsugrant.OptionsGranted.ToString()), mRiseDetResponse.Identifier, content);

                                        //}

                                        //else
                                        //{

                                        //}

                                       

                                       // string str = "You have been allocated grant with Scheme Code : _StrScheme_  and with _StrOptionGranted_ options and window is closed";
                                        //MriseNotification = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity",
                                        //new SqlParameter("Activity", "MESOP RSUGrants")).FirstOrDefault();
                                       // string content = MriseNotification.Content;
                                       //  sendMRise = MriseAuth.GetServiceResponse(emp.tokennumber, int.Parse(rsugrant.OptionsGranted.ToString()), "MESOP RSUGrants", content.Replace("_StrScheme_", request.SchemeCode).Replace("_StrOptionGranted_", rsugrant.OptionsGranted.ToString()));

                                        //[End] Mrise

                                    }

                                }
                            }

                            return Ok("Success");
                        }
                        catch (Exception ex)
                        {
                            return InternalServerError();
                        }

                    }
                    else
                    {
                        return Ok("No RSU grants found.");
                    }
                }
                else
                {
                    return Ok("No RSU grants found.");
                }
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
        public static SqlString DbNullable(string t)
        {
            if (t == null)
            {
                return SqlString.Null;
            }
            else
            {
                return t;
            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetUserRSUGrants")]
        [HttpPost]
        public IHttpActionResult GetUserRSUGrants([FromBody]UserToken request)
        {
            UserRSUGrants response = new UserRSUGrants();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    response.RSUGrant = new List<RSUGrant>();
                    response.RSUGrant = db.Database.SqlQuery<RSUGrant>("sp_getUserRSUGrants @EmpCode,@SchemeID,@PageNo",
                            new SqlParameter("EmpCode", request.TokenNo), new SqlParameter("SchemeID", request.SchemeID), new SqlParameter("PageNo", request.PageNo)
                            ).Where(o => (o.IsActive == request.isActive || !request.isActive.HasValue)).ToList();

                    response.RSUGrant = response.RSUGrant.Select(o => { o.OptionUnvested = (o.BonusPercent == null || o.BonusPercent == 0 ? 1 : o.BonusPercent) * (o.OptionsGranted - o.OptionExercised) - o.OptionVested; return o; }).ToList();//db.Database.SqlQuery<VestedOptionsResults>("usp_GetEsopStatus @TokenNumber",

                    if (response.RSUGrant.Count > 0)
                    {
                        //int iPageSize = 10;
                        //var paged = response.RSUGrant.OrderByDescending(x => x.ModifiedDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                        //response.RSUGrant = paged.AsEnumerable().ToList();
                        response.Message = "Success";
                        if (request.SchemeID == 0)
                        {
                            var c = (from sm in db.SchemeMasters
                                     join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
                                     select rgm
                                     ).ToList();
                            response.Count = c.Count; //db.SchemeMasters.Count();
                        }
                        else
                        {
                            var c = (from sm in db.SchemeMasters
                                     join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
                                     where sm.SchemeID == request.SchemeID
                                     select rgm
                                     ).ToList();
                            response.Count = c.Count;
                        }
                        //response.RSUGrant.Count();
                        return Ok(response);
                    }
                    else
                    {
                        response.Count = 0;
                        response.Message = "No Record Found!!!";
                        return Ok(response);
                    }
                }
                catch (Exception ex)
                {
                    response.Message = "Error occurred.";
                }
            }
            return Ok(response);
        }

        //[ActionName("GetUserRSUGrantsNewVeryOld")]
        //[HttpPost]
        //public IHttpActionResult GetUserRSUGrantsNew([FromBody]UserTokenNew request)
        //{
        //    UserRSUGrants response = new UserRSUGrants();
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        try
        //        {
        //            response.RSUGrant = new List<RSUGrant>();
        //            response.RSUGrant = db.Database.SqlQuery<RSUGrant>("sp_getUserRSUGrantsNew @EmpCode,@SchemeName,@PageNo",
        //                    new SqlParameter("EmpCode", request.TokenNo ?? (object)DBNull.Value), new SqlParameter("SchemeName", request.SchemeName), new SqlParameter("PageNo", request.PageNo)
        //                    ).Where(o => (o.IsActive == request.isActive || !request.isActive.HasValue)).ToList();

        //            //response.RSUGrant = response.RSUGrant.Select(o => { o.OptionUnvested = (o.BonusPercent == null || o.BonusPercent == 0 ? 1 : o.BonusPercent) * (o.OptionsGranted - o.OptionExercised) - o.OptionVested; return o; }).ToList();//db.Database.SqlQuery<VestedOptionsResults>("usp_GetEsopStatus @TokenNumber",

        //            if (response.RSUGrant.Count > 0)
        //            {
        //                //int iPageSize = 10;
        //                //var paged = response.RSUGrant.OrderByDescending(x => x.ModifiedDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
        //                //response.RSUGrant = paged.AsEnumerable().ToList();
        //                response.Message = "Success";
        //                //if (request.SchemeID == 0)
        //                if (request.SchemeName != null)
        //                {
        //                    //    var c = (from sm in db.SchemeMasters
        //                    //             join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
        //                    //             select rgm
        //                    //             ).ToList();
        //                    //    response.Count = c.Count; //db.SchemeMasters.Count();
        //                    //}
        //                    //else
        //                    //{
        //                    var c = (from sm in db.SchemeMasters
        //                             join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
        //                             where sm.SchemeName == request.SchemeName
        //                             select rgm
        //                             ).ToList();
        //                    response.Count = c.Count;
        //                }
        //                response.RSUGrant.Count();
        //                return Ok(response);
        //            }
        //            else
        //            {
        //                response.Count = 0;
        //                response.Message = "No Record Found!!!";
        //                return Ok(response);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            response.Message = "Error occurred.";
        //        }
        //    }
        //    return Ok(response);
        //}


        //[ActionName("GetUserRSUGrantsNew")]
        //[HttpPost]
        //public IHttpActionResult GetUserRSUGrantsNew([FromBody]UserTokenNewC request)
        //{
        //    UserRSUGrants response = new UserRSUGrants();
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        try
        //        {
        //            response.RSUGrant = new List<RSUGrant>();
        //            response.RSUGrant = db.Database.SqlQuery<RSUGrant>("sp_getUserRSUGrantsNew @EmpCode,@SchemeID,@PageNo",
        //                    new SqlParameter("EmpCode", request.TokenNo), new SqlParameter("SchemeID", request.SchemeID), new SqlParameter("PageNo", request.PageNo)
        //                    ).Where(o => (o.IsActive == request.isActive || !request.isActive.HasValue)).ToList();



        //            response.RSUGrant = response.RSUGrant.Select(o => { o.OptionUnvested = (o.BonusPercent == null || o.BonusPercent == 0 ? 1 : o.BonusPercent) * (o.OptionsGranted - o.OptionExercised) - o.OptionVested; return o; }).ToList();//db.Database.SqlQuery<VestedOptionsResults>("usp_GetEsopStatus @TokenNumber",



        //            if (response.RSUGrant.Count > 0)
        //            {
        //                int iPageSize = 10;
        //                var paged = response.RSUGrant.OrderByDescending(x => x.ModifiedDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
        //                response.RSUGrant = paged.AsEnumerable().ToList();
        //                response.Message = "Success";
        //                if (request.SchemeID == 0)
        //                {
        //                    var c = (from sm in db.SchemeMasters
        //                             join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
        //                             select rgm
        //                             ).ToList();
        //                    response.Count = c.Count; //db.SchemeMasters.Count();
        //                }
        //                else
        //                {
        //                    var c = (from sm in db.SchemeMasters
        //                             join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
        //                             where sm.SchemeID == request.SchemeID
        //                             select rgm
        //                             ).ToList();
        //                    response.Count = c.Count;
        //                }
        //                response.RSUGrant.Count();
        //                return Ok(response);
        //            }
        //            else
        //            {
        //                response.Count = 0;
        //                response.Message = "No Record Found!!!";
        //                return Ok(response);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            response.Message = "Error occurred.";
        //        }
        //    }
        //    return Ok(response);
        //}

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetUserRSUGrantsNew")]
        [HttpPost]
        public IHttpActionResult GetUserRSUGrantsNew([FromBody]UserToken request)
        {
            UserRSUGrants response = new UserRSUGrants();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    response.RSUGrant = new List<RSUGrant>();
                    response.RSUGrant = db.Database.SqlQuery<RSUGrant>("sp_getUserRSUGrantsNew @EmpCode,@SchemeID,@PageNo,@IsActive",
                            new SqlParameter("EmpCode", request.TokenNo), new SqlParameter("SchemeID", request.SchemeID), new SqlParameter("PageNo", request.PageNo), new SqlParameter("IsActive",(object)request.isActive??DBNull.Value)
                            ).ToList();



                    //response.RSUGrant = response.RSUGrant.Select(o => { o.OptionUnvested = (o.BonusPercent == null || o.BonusPercent == 0 ? 1 : o.BonusPercent) * (o.OptionsGranted - o.OptionExercised) - o.OptionVested; return o; }).ToList();//db.Database.SqlQuery<VestedOptionsResults>("usp_GetEsopStatus @TokenNumber",



                    if (response.RSUGrant.Count > 0)
                    {
                        //int iPageSize = 10;
                        //var paged = response.RSUGrant.OrderByDescending(x => x.ModifiedDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                        //response.RSUGrant = paged.AsEnumerable().ToList();
                        response.Message = "Success";
                        response.Count = response.RSUGrant[0].Counts;
                        //if (request.SchemeID == 0)
                        //{
                        //    var c = (from sm in db.SchemeMasters
                        //             join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
                        //             select rgm
                        //             ).ToList();
                        //    response.Count = c.Count; //db.SchemeMasters.Count();
                        //}
                        //else
                        //{
                        //    var c = (from sm in db.SchemeMasters
                        //             join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
                        //             where sm.SchemeID == request.SchemeID
                        //             select rgm
                        //             ).ToList();
                        //    response.Count = c.Count;
                        //}
                        //response.RSUGrant.Count();
                        return Ok(response);
                    }
                    else
                    {
                        response.Count = 0;
                        response.Message = "No Record Found!!!";
                        return Ok(response);
                    }
                }
                catch (Exception ex)
                {
                    response.Message = "Error occurred.";
                }
            }
            return Ok(response);
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("EditRsu")]
        [HttpPost]
        public IHttpActionResult EditRsu([FromBody]RsuGrant rsuGrant)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                RSUGrantMapping rSUGrant = db.RSUGrantMappings.Where(x => x.TokenNumber == rsuGrant.TokenNumber && x.SchemeID == rsuGrant.SchemeId).FirstOrDefault();

                if (rSUGrant != null)
                {
                    rSUGrant.AllocationDate = rsuGrant.AllocationDate;
                    rSUGrant.BonusShareAllocation = rsuGrant.BonusShareAllocation;
                    rSUGrant.CancelledOptions = rsuGrant.CancelledOptions;
                    rSUGrant.OptionsGranted = rsuGrant.OptionsGranted;
                    rSUGrant.ModifiedDate = DateTime.Now;
                    rSUGrant.OfferedPrice = rsuGrant.OfferedPrice;
                    rSUGrant.OptionsGranted = rsuGrant.OptionsGranted;
                    db.SaveChanges();
                    return Ok("RsuGrant details updated successfully!!!");
                }
                else
                {
                    return Ok("Either Token no. or SchemeID is not valid!!!");
                }

            }
        }

        [DllImport(@"urlmon.dll", CharSet = CharSet.Auto)]
        private extern static System.UInt32 FindMimeFromData(System.UInt32 pBC,
[MarshalAs(UnmanagedType.LPStr)] System.String pwzUrl,
[MarshalAs(UnmanagedType.LPArray)] byte[] pBuffer,
System.UInt32 cbSize, [MarshalAs(UnmanagedType.LPStr)] System.String pwzMimeProposed,
System.UInt32 dwMimeFlags,
out System.UInt32 ppwzMimeOut,
System.UInt32 dwReserverd);


        [AllRolesAuthorization(new int[] { 1 })]
        public IHttpActionResult BulkExcelUpload()
        {
            //[FromBody]SubmitRSUGrantsRequest req
            RSUGrantResponse response = new RSUGrantResponse();
            int fileCount = 0;
            //if (HttpContext.Current.Request.Params["Username"] != null)
            //{
            //string username = HttpContext.Current.Request.Params["Username"];
            string SchemeCode = "";
            if (HttpContext.Current.Request.Params["SchemeCode"] != null)
            {
                SchemeCode = HttpContext.Current.Request.Params["SchemeCode"];
            }
            try
            {
                /*StreamReader reader = new StreamReader(HttpContext.Current.Request.InputStream);
                string requestFromPost = reader.ReadToEnd();

                foreach (string key in HttpContext.Current.Request.Form.AllKeys)
                {
                    string value = HttpContext.Current.Request.Form[key];
                }
                */
                if (HttpContext.Current.Request.Files.Count > 0)
                {

                    foreach (var f in HttpContext.Current.Request.Files)
                    {
                        fileCount++;
                    }
                    var httpPostedFile = HttpContext.Current.Request.Files[0];
                    if (httpPostedFile != null)
                    {
                        //System.UInt32 mimetype;
                        //byte[] document = new byte[httpPostedFile.ContentLength];
                        //httpPostedFile.InputStream.Read(document, 0, httpPostedFile.ContentLength);
                        //FindMimeFromData(0, null, document, 256, null, 0, out mimetype, 0);
                        //System.IntPtr mimeTypePtr = new IntPtr(mimetype);
                        //string mime = Marshal.PtrToStringUni(mimeTypePtr);
                        //Marshal.FreeCoTaskMem(mimeTypePtr);

                        if (httpPostedFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || httpPostedFile.ContentType == "application/vnd.ms-excel")
                        //if (mime == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || mime == "application/vnd.ms-excel")
                        {
                            BinaryReader br = new BinaryReader(httpPostedFile.InputStream);
                            byte[] chkbytes = br.ReadBytes(0x10);
                            string data_as_hex = BitConverter.ToString(chkbytes);
                            string magicCheck = data_as_hex.Substring(0, 23);
                            if (magicCheck == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
                            {
                                string FileName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                                var FileExtension = Path.GetExtension(httpPostedFile.FileName).Substring(1);
                                var Fname = FileName + "." + FileExtension;
                                var FullFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/RSUGrantBulk/") + Fname;
                                httpPostedFile.SaveAs(FullFilePath);


                                if (File.Exists(FullFilePath))
                                {
                                    IExcelDataReader excelReader;
                                    DataSet result;
                                    using (FileStream stream = File.Open(FullFilePath, FileMode.Open, FileAccess.Read))
                                    {
                                        if (FileExtension == "xls")
                                        {
                                            excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
                                        }
                                        else
                                        {
                                            excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                                        }
                                        result = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                                        {
                                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                            {
                                                UseHeaderRow = true
                                            }
                                        });
                                    }
                                    if (File.Exists(FullFilePath))
                                    {
                                        File.Delete(FullFilePath);
                                    }
                                    if (result.Tables.Count > 0)
                                    {
                                        if (result.Tables[0].Rows.Count > 0)
                                        {

                                            bool invalid = false;
                                            DataTable dt1 = new DataTable();
                                            DataTable firstTable = new DataTable();
                                            firstTable.Columns.Add("TokenNo", System.Type.GetType("System.String"));
                                            firstTable.Columns.Add("OptionsGranted", System.Type.GetType("System.Int32"));
                                            foreach (DataRow dr in result.Tables[0].Rows)
                                            {
                                                DataRow dr_ = firstTable.NewRow();

                                                double val;
                                                if (double.TryParse(dr[0].ToString(), out val))
                                                {
                                                    dr_["TokenNo"] = val.ToString();
                                                }
                                                else
                                                {
                                                    dr_["TokenNo"] = dr[0].ToString();
                                                }
                                                dr_["OptionsGranted"] = dr[1];
                                                Regex r = new Regex("^[a-zA-Z0-9]*$");
                                                if (!r.IsMatch(dr_["TokenNo"].ToString()))
                                                {
                                                    invalid = true;
                                                    response.Message = "Token No. should be alphanumeric.";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                    response.Errors = "Token No. should be alphanumeric.";
                                                    
                                                    break;
                                                }
                                                else
                                                {
                                                    if(dr_["TokenNo"].ToString().Trim()=="")
                                                    {
                                                        invalid = true;
                                                        response.Message = "Token number can't be blank, please check data and re-upload";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "Token number can't be blank, please check data and re-upload";
                                                        break;
                                                    }
                                                }

                                                long tu;
                                                if (!long.TryParse(dr_["OptionsGranted"].ToString(), out tu))
                                                {
                                                    invalid = true;
                                                    if(dr_["OptionsGranted"].ToString().Trim()=="")
                                                    {
                                                        response.Message = "Options Granted can't be blank, please check data and re-upload";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "Options Granted can't be blank, please check data and re-upload";
                                                    }
                                                    else
                                                    {
                                                        response.Message = "No. of Options should be numeric.";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "No.of Options should be numeric.";
                                                    }
                                                    

                                                    break;
                                                }

                                                firstTable.Rows.Add(dr_);


                                            }

                                            if(invalid)
                                            {
                                                return Ok(response);

                                            }

                                            //for (int i = 0; i < firstTable.Rows.Count; i++)
                                            //{
                                            //    var temp = firstTable.Rows[i].ItemArray[0].ToString();

                                            //    if (System.Text.RegularExpressions.Regex.IsMatch(temp, "A-", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || System.Text.RegularExpressions.Regex.IsMatch(temp, "N6", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                                            //    {
                                            //        firstTable.Rows.RemoveAt(i);
                                            //        i--;
                                            //    }
                                            //}



                                            /*List<RSUGrantUploadedToken> listUploadedToken = firstTable.AsEnumerable().Select(row => new RSUGrantUploadedToken
                                            {
                                                                // assuming column 0's type is Nullable<long>
                                                TokenNo = String.IsNullOrEmpty(row.Field<string>(0))
                                                                    ? "not found"
                                                                    : row.Field<string>(0),
                                                            }).ToList();*/


                                            var dtToken = new SqlParameter("udf_BulkUpload", SqlDbType.Structured);
                                            dtToken.Value = firstTable;
                                            dtToken.TypeName = "dbo.BulkUploadToken";

                                            var getInValidTokens = db.Database.SqlQuery<RSUGrantUploadedToken>("Usp_BulkUploadTokens @udf_BulkUpload",
                                                    dtToken).ToList();


                                            // var getValidTokens = db.EmployeeMasters.Where(E => listUploadedToken.Select(c=>c.TokenNo).Contains(E.EmpID)).AsEnumerable().Select(x => x.EmpID).ToList();
                                            //from e in db.EmployeeMasters where listUploadedToken.Any(T => T.TokenNo == e.EmpID) select e;
                                            //db.EmployeeMasters.Where(E => listUploadedToken.Any(T => T.TokenNo == E.EmpID)).AsEnumerable().Select(x => x.EmpID).ToList();
                                            /*                                        HashSet<string> ValidTokens = new HashSet<string>(getValidTokens.Select(s => s.));

                                                                                    var UnMatchedTokens = listUploadedToken.Where(m => !ValidTokens.Contains(m.TokenNo)).ToList();
                                                                                    //List<RSUGrantUploadedToken> InvalidTokens=
                                                                                    */
                                            if (getInValidTokens.Count > 0)
                                            {
                                                response.Errors = "Few Uploaded tokens are not exist in masters.";
                                                response.Message = "Please upload valid tokenid";
                                                response.InValidTokens = getInValidTokens;
                                                return Ok(response);
                                            }

                                            var checkSchemeAlreadyExist = (from sm in db.SchemeMasters
                                                                           join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
                                                                           where sm.SchemeCode == SchemeCode
                                                                           select rgm
                                                                   ).ToList();

                                            if (checkSchemeAlreadyExist.Count > 0)
                                            {
                                                //Scheme Already mapped to user
                                                response.Errors = "Selected schemeCode is already assigned to user's";
                                                response.Message = "Please select different SchemeCode";
                                                return Ok(response);
                                            }

                                            var duplicates = firstTable.AsEnumerable().GroupBy(r => r[0]).Where(gr => gr.Count() > 1).ToList();
                                            Console.WriteLine("Duplicate found: {0}", duplicates.Any());


                                            if (duplicates.Count < 1)
                                            {

                                                bool exists = true;

                                                exists = firstTable.Select().ToList().Exists(row => row["OptionsGranted"].ToString().ToUpper() == "0");

                                                if (exists == false)
                                                {


                                                    //DataTable dt1 = new DataTable();
                                                    //DataTable firstTable = result.Tables[0];
                                                    int sum = Convert.ToInt32(firstTable.Compute("SUM(OptionsGranted)", string.Empty));

                                                    string SchemeID = SchemeCode;//firstTable.Rows[0][5].ToString();


                                                    /*var noofrsu = (from a in db.RSUGrantMappings
                                                                   join b in db.SchemeMasters on a.SchemeID equals b.SchemeID
                                                                   where (a.SchemeID.ToString() == SchemeID.ToString())
                                                                   select new { b.NoOfRSU ,b.BonusPercent}
                                                                   ).ToList();



                                                    var h = (noofrsu[0].BonusPercent==null || noofrsu[0].BonusPercent == 0? noofrsu[0].NoOfRSU: noofrsu[0].BonusPercent * noofrsu[0].NoOfRSU).ToString();
                                                    */

                                                    var noofrsu = (from b in db.SchemeMasters
                                                                   where (b.SchemeCode.ToString() == SchemeID.ToString())
                                                                   select new { b.NoOfRSU, b.BonusPercent }
                                                                   ).ToList();

                                                    var h = "";
                                                    if (noofrsu == null)
                                                    { h = "0"; }
                                                    else
                                                    {
                                                        h = (noofrsu[0].BonusPercent == null || noofrsu[0].BonusPercent == 0 ? noofrsu[0].NoOfRSU : noofrsu[0].BonusPercent * noofrsu[0].NoOfRSU).ToString();
                                                    }

                                                    if (sum.ToString() == h.ToString())
                                                    {


                                                        bool correctFormat = true;
                                                        int num = 1;
                                                        foreach (DataColumn c in result.Tables[0].Columns)
                                                        {
                                                            if (num == 1)
                                                            {
                                                                if (c.ColumnName.ToLower() != "tokenno")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            /*if (num == 2)
                                                            {
                                                                if (c.ColumnName.ToLower() != "firstname")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            if (num == 3)
                                                            {
                                                                if (c.ColumnName.ToLower() != "lastname")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            if (num == 4)
                                                            {
                                                                if (c.ColumnName.ToLower() != "email")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            if (num == 5)
                                                            {
                                                                if (c.ColumnName.ToLower() != "phoneno")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            else if (num == 6)
                                                            {
                                                                if (c.ColumnName.ToLower() != "schemecode")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }*/
                                                            else if (num == 2)
                                                            {
                                                                if (c.ColumnName.ToLower() != "optionsgranted")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            /*
                                                            else if (num == 8)
                                                            {
                                                                if (c.ColumnName.ToLower() != "offeredprice")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            else if (num == 9)
                                                            {
                                                                if (c.ColumnName.ToLower() != "bonusshareallocation")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            else if (num == 10)
                                                            {
                                                                if (c.ColumnName.ToLower() != "allocationdate")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }
                                                            else if (num == 11)
                                                            {
                                                                if (c.ColumnName.ToLower() != "cancelledoptions")
                                                                {
                                                                    correctFormat = false;
                                                                    break;
                                                                }
                                                            }*/
                                                            num++;
                                                        }
                                                        if (correctFormat)
                                                        {
                                                            List<RSUGrantMapping_> rsugrants = new List<RSUGrantMapping_>();
                                                            foreach (DataRow r in result.Tables[0].Rows)
                                                            {
                                                                RSUGrantMapping_ rsugrant = new RSUGrantMapping_();
                                                                bool rowerror = false;
                                                                foreach (DataColumn c in result.Tables[0].Columns)
                                                                {
                                                                    if (c.ColumnName.ToLower() == "tokenno")
                                                                    {
                                                                        if (r[c].ToString() != "")
                                                                        {
                                                                            rsugrant.TokenNo = r[c].ToString();

                                                                            var getNames = db.EmployeeMasters.Where(e => e.EmpID == rsugrant.TokenNo).
                                                                                Select(f => new
                                                                                {
                                                                                    f.FirstName,
                                                                                    f.LastName
                                                                                }).FirstOrDefault();//.ToList();
                                                                            rsugrant.FirstName = getNames.FirstName ?? "NA";//db.EmployeeMasters.Where(e => e.EmpID == r[c].ToString()).Select(f => f.FirstName).SingleOrDefault();
                                                                            rsugrant.LastName = getNames.LastName ?? "NA";//db.EmployeeMasters.Where(e => e.EmpID == r[c].ToString()).Select(f => f.LastName).SingleOrDefault();
                                                                        }
                                                                        else
                                                                        {
                                                                            rowerror = true;
                                                                            response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                        }

                                                                    }
                                                                    /* else if (c.ColumnName.ToLower() == "firstname")
                                                                     {
                                                                         if (r[c].ToString() != "")
                                                                         {
                                                                             rsugrant.FirstName = r[c].ToString();
                                                                         }
                                                                         else
                                                                         {
                                                                             rowerror = true;
                                                                             response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                         }
                                                                     }
                                                                     else if (c.ColumnName.ToLower() == "lastname")
                                                                     {
                                                                         if (r[c].ToString() != "")
                                                                         {
                                                                             rsugrant.LastName = r[c].ToString();
                                                                         }
                                                                         else
                                                                         {
                                                                             rowerror = true;
                                                                             response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                         }
                                                                     }
                                                                     else if (c.ColumnName.ToLower() == "email")
                                                                     {
                                                                         if (r[c].ToString() != "")
                                                                         {
                                                                             rsugrant.Email = r[c].ToString();
                                                                         }
                                                                         else
                                                                         {
                                                                             rowerror = true;
                                                                             response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                         }
                                                                     }
                                                                     else if (c.ColumnName.ToLower() == "phoneno")
                                                                     {
                                                                         if (r[c].ToString() != "")
                                                                         {
                                                                             rsugrant.PhoneNo = r[c].ToString();
                                                                         }
                                                                         else
                                                                         {
                                                                             rowerror = true;
                                                                             response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                         }
                                                                     }
                                                                     else if (c.ColumnName.ToLower() == "schemecode")
                                                                     {
                                                                         if (r[c].ToString() != "")
                                                                         {
                                                                             rsugrant.SchemeCode = r[c].ToString();
                                                                         }
                                                                         else
                                                                         {
                                                                             rowerror = true;
                                                                             response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                         }
                                                                     }*/
                                                                    else if (c.ColumnName.ToLower() == "optionsgranted")
                                                                    {
                                                                        decimal number;
                                                                        if (r[c].ToString() == "")
                                                                        {
                                                                            rowerror = true;
                                                                            response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                        }
                                                                        else if (decimal.TryParse(r[c].ToString(), out number))
                                                                        {
                                                                            rsugrant.OptionsGranted = decimal.Parse(r[c].ToString());
                                                                        }
                                                                        else
                                                                        {
                                                                            rowerror = true;
                                                                            response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                        }
                                                                    }/*
                                                                else if (c.ColumnName.ToLower() == "offeredprice")
                                                                {
                                                                    decimal number;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (decimal.TryParse(r[c].ToString(), out number))
                                                                    {
                                                                        rsugrant.OfferedPrice = decimal.Parse(r[c].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "bonusshareallocation")
                                                                {
                                                                    int number;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (int.TryParse(r[c].ToString(), out number))
                                                                    {
                                                                        rsugrant.BonusShareAllocation = int.Parse(r[c].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "allocationdate")
                                                                {
                                                                    DateTime dt;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (DateTime.TryParseExact(r[c].ToString(), "M/d/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                                                    {
                                                                        rsugrant.AllocationDate = DateTime.ParseExact(r[c].ToString(), "M/d/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None);
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "cancelledoptions")
                                                                {
                                                                    int number;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (int.TryParse(r[c].ToString(), out number))
                                                                    {
                                                                        rsugrant.CancelledOptions = int.Parse(r[c].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }*/
                                                                }
                                                                if (!rowerror)
                                                                {
                                                                    rsugrants.Add(rsugrant);                                                                    
                                                                }
                                                            }
                                                            if (rsugrants.Count > 0)
                                                            {
                                                                response.UploadedRSUGrants = new List<RSUGrantMapping_>();
                                                                response.UploadedRSUGrants = rsugrants;

                                                                if (response.Errors == null)
                                                                {
                                                                    response.Message = "Success";//.. Total File Uploaded is "+ HttpContext.Current.Request.Files.Count.ToString() + " C: "+fileCount.ToString() ;
                                                                }
                                                                else
                                                                {
                                                                    response.Message = "Success. Rows with errors weren't added/updated.";
                                                                }
                                                            }
                                                            else
                                                            {
                                                                response.Message = "Error(s) found.";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            response.Message = "Please upload file with valid columns";
                                                            response.Errors = "Incorrect excel column format.";
                                                        }
                                                    }
                                                    else
                                                    {

                                                        response.Message = "Error found.";
                                                        response.Errors = "Uploaded sum of OptionsGranted should not be greater/lesser than " + h.ToString();
                                                    }

                                                }
                                                else
                                                {

                                                    response.Message = "OptionsGranted value should be greater than zero";
                                                    response.Errors = "OptionsGranted record cannot be zero.";
                                                }

                                            }
                                            else
                                            {

                                                response.Message = "Please upload unique token number only";
                                                response.Errors = "Duplicate token number Found.";
                                            }
                                        }
                                        else
                                        {
                                            response.Message = "Error found.";
                                            response.Errors = "Excel file is empty.";
                                        }
                                    }
                                    else
                                    {
                                        response.Message = "Please upload file with atleast 1 record";
                                        response.Errors = "Excel file is empty.";
                                    }
                                }
                                else
                                {
                                    response.Message = "File upload failed.";
                                    response.Errors = "Something went wrong. Please try again.";
                                }
                            }
                            else
                            {
                                response.Message = "---";
                                //response.Message = mime + "     Please upload excel file only";
                                response.Errors = "Please upload excel file only";
                            }
                        }
                        else
                        {
                            response.Message = "Please upload excel file only";
                            //response.Message = mime + "     Please upload excel file only";
                            response.Errors = "Please upload excel file only";
                        }
                    }
                }
                else
                {
                    response.Message = "Please upload a file " + fileCount.ToString();
                    response.Errors = "No file found.";
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Invalid input present in excel file, please correct data and re-upload.";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                response.Errors = "Invalid input present in excel file, please correct data and re-upload."; //ex.Message;//
                //response.Custom = "exception catch";
                return Ok(response);
            }

            //}
            //else
            //{

            //    return BadRequest();
            //}
        }


        [AllRolesAuthorization(new int[] { 1 })]
        public IHttpActionResult BulkExcelUploadTest()
        {
            RSUGrantResponse response = new RSUGrantResponse();
            int fileCount = 0;
            //if (HttpContext.Current.Request.Params["Username"] != null)
            //{
            //string username = HttpContext.Current.Request.Params["Username"];

            try
            {
                /*StreamReader reader = new StreamReader(HttpContext.Current.Request.InputStream);
                string requestFromPost = reader.ReadToEnd();

                foreach (string key in HttpContext.Current.Request.Form.AllKeys)
                {
                    string value = HttpContext.Current.Request.Form[key];
                }
                */
                if (HttpContext.Current.Request.Files.Count > 0)
                {

                    foreach (var f in HttpContext.Current.Request.Files)
                    {
                        fileCount++;
                    }
                    var httpPostedFile = HttpContext.Current.Request.Files[0];
                    if (httpPostedFile != null)
                    {
                        if (httpPostedFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || httpPostedFile.ContentType == "application/vnd.ms-excel")
                        {
                            string FileName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                            var FileExtension = Path.GetExtension(httpPostedFile.FileName).Substring(1);
                            var Fname = FileName + "." + FileExtension;
                            var FullFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/RSUGrantBulk/") + Fname;
                            httpPostedFile.SaveAs(FullFilePath);


                            if (File.Exists(FullFilePath))
                            {
                                IExcelDataReader excelReader;
                                DataSet result;
                                using (FileStream stream = File.Open(FullFilePath, FileMode.Open, FileAccess.Read))
                                {
                                    if (FileExtension == "xls")
                                    {
                                        excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
                                    }
                                    else
                                    {
                                        excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                                    }
                                    result = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                                    {
                                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                        {
                                            UseHeaderRow = true
                                        }
                                    });
                                }
                                if (File.Exists(FullFilePath))
                                {
                                    File.Delete(FullFilePath);
                                }
                                if (result.Tables.Count > 0)
                                {
                                    if (result.Tables[0].Rows.Count > 0)
                                    {


                                        DataTable dt1 = new DataTable();
                                        DataTable firstTable = result.Tables[0];


                                        for (int i = 0; i < firstTable.Rows.Count; i++)
                                        {
                                            var temp = firstTable.Rows[i].ItemArray[0].ToString();

                                            if (System.Text.RegularExpressions.Regex.IsMatch(temp, "A-", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || System.Text.RegularExpressions.Regex.IsMatch(temp, "N6", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                                            {
                                                firstTable.Rows.RemoveAt(i);
                                                i--;
                                            }
                                        }



                                        var duplicates = firstTable.AsEnumerable().GroupBy(r => r[0]).Where(gr => gr.Count() > 1).ToList();
                                        Console.WriteLine("Duplicate found: {0}", duplicates.Any());



                                        if (duplicates.Count < 1)
                                        {

                                            bool exists = true;

                                            exists = firstTable.Select().ToList().Exists(row => row["OptionsGranted"].ToString().ToUpper() == "0");

                                            if (exists == false)
                                            {


                                                //DataTable dt1 = new DataTable();
                                                //DataTable firstTable = result.Tables[0];
                                                int sum = Convert.ToInt32(firstTable.Compute("SUM(OptionsGranted)", string.Empty));

                                                string SchemeID = firstTable.Rows[0][5].ToString();


                                                /*var noofrsu = (from a in db.RSUGrantMappings
                                                               join b in db.SchemeMasters on a.SchemeID equals b.SchemeID
                                                               where (a.SchemeID.ToString() == SchemeID.ToString())
                                                               select new { b.NoOfRSU ,b.BonusPercent}
                                                               ).ToList();



                                                var h = (noofrsu[0].BonusPercent==null || noofrsu[0].BonusPercent == 0? noofrsu[0].NoOfRSU: noofrsu[0].BonusPercent * noofrsu[0].NoOfRSU).ToString();
                                                */

                                                var noofrsu = (from b in db.SchemeMasters
                                                               where (b.SchemeCode.ToString() == SchemeID.ToString())
                                                               select new { b.NoOfRSU, b.BonusPercent }
                                                               ).ToList();

                                                var h = "";
                                                if (noofrsu == null)
                                                { h = "0"; }
                                                else
                                                {
                                                    h = (noofrsu[0].BonusPercent == null || noofrsu[0].BonusPercent == 0 ? noofrsu[0].NoOfRSU : noofrsu[0].BonusPercent * noofrsu[0].NoOfRSU).ToString();
                                                }

                                                if (sum.ToString() == h.ToString())
                                                {


                                                    bool correctFormat = true;
                                                    int num = 1;
                                                    foreach (DataColumn c in result.Tables[0].Columns)
                                                    {
                                                        if (num == 1)
                                                        {
                                                            if (c.ColumnName.ToLower() != "tokenno")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        if (num == 2)
                                                        {
                                                            if (c.ColumnName.ToLower() != "firstname")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        if (num == 3)
                                                        {
                                                            if (c.ColumnName.ToLower() != "lastname")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        if (num == 4)
                                                        {
                                                            if (c.ColumnName.ToLower() != "email")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        if (num == 5)
                                                        {
                                                            if (c.ColumnName.ToLower() != "phoneno")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        else if (num == 6)
                                                        {
                                                            if (c.ColumnName.ToLower() != "schemecode")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        else if (num == 7)
                                                        {
                                                            if (c.ColumnName.ToLower() != "optionsgranted")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        else if (num == 8)
                                                        {
                                                            if (c.ColumnName.ToLower() != "offeredprice")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        else if (num == 9)
                                                        {
                                                            if (c.ColumnName.ToLower() != "bonusshareallocation")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        else if (num == 10)
                                                        {
                                                            if (c.ColumnName.ToLower() != "allocationdate")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        else if (num == 11)
                                                        {
                                                            if (c.ColumnName.ToLower() != "cancelledoptions")
                                                            {
                                                                correctFormat = false;
                                                                break;
                                                            }
                                                        }
                                                        num++;
                                                    }
                                                    if (correctFormat)
                                                    {
                                                        List<RSUGrantMapping_> rsugrants = new List<RSUGrantMapping_>();
                                                        foreach (DataRow r in result.Tables[0].Rows)
                                                        {
                                                            RSUGrantMapping_ rsugrant = new RSUGrantMapping_();
                                                            bool rowerror = false;
                                                            foreach (DataColumn c in result.Tables[0].Columns)
                                                            {
                                                                if (c.ColumnName.ToLower() == "tokenno")
                                                                {
                                                                    if (r[c].ToString() != "")
                                                                    {
                                                                        rsugrant.TokenNo = r[c].ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }

                                                                }
                                                                else if (c.ColumnName.ToLower() == "firstname")
                                                                {
                                                                    if (r[c].ToString() != "")
                                                                    {
                                                                        rsugrant.FirstName = r[c].ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "lastname")
                                                                {
                                                                    if (r[c].ToString() != "")
                                                                    {
                                                                        rsugrant.LastName = r[c].ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "email")
                                                                {
                                                                    if (r[c].ToString() != "")
                                                                    {
                                                                        rsugrant.Email = r[c].ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "phoneno")
                                                                {
                                                                    if (r[c].ToString() != "")
                                                                    {
                                                                        rsugrant.PhoneNo = r[c].ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "schemecode")
                                                                {
                                                                    if (r[c].ToString() != "")
                                                                    {
                                                                        rsugrant.SchemeCode = r[c].ToString();
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "optionsgranted")
                                                                {
                                                                    decimal number;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (decimal.TryParse(r[c].ToString(), out number))
                                                                    {
                                                                        rsugrant.OptionsGranted = decimal.Parse(r[c].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "offeredprice")
                                                                {
                                                                    decimal number;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (decimal.TryParse(r[c].ToString(), out number))
                                                                    {
                                                                        rsugrant.OfferedPrice = decimal.Parse(r[c].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "bonusshareallocation")
                                                                {
                                                                    int number;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (int.TryParse(r[c].ToString(), out number))
                                                                    {
                                                                        rsugrant.BonusShareAllocation = int.Parse(r[c].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "allocationdate")
                                                                {
                                                                    DateTime dt;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (DateTime.TryParseExact(r[c].ToString(), "M/d/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                                                    {
                                                                        rsugrant.AllocationDate = DateTime.ParseExact(r[c].ToString(), "M/d/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None);
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                                else if (c.ColumnName.ToLower() == "cancelledoptions")
                                                                {
                                                                    int number;
                                                                    if (r[c].ToString() == "")
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is empty.\r\n";
                                                                    }
                                                                    else if (int.TryParse(r[c].ToString(), out number))
                                                                    {
                                                                        rsugrant.CancelledOptions = int.Parse(r[c].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        rowerror = true;
                                                                        response.Errors += "- Row " + result.Tables[0].Rows.IndexOf(r) + " " + c.ColumnName + " is invalid.\r\n";
                                                                    }
                                                                }
                                                            }
                                                            if (!rowerror)
                                                            {
                                                                rsugrants.Add(rsugrant);
                                                            }
                                                        }
                                                        if (rsugrants.Count > 0)
                                                        {
                                                            response.UploadedRSUGrants = new List<RSUGrantMapping_>();
                                                            response.UploadedRSUGrants = rsugrants;

                                                            if (response.Errors == null)
                                                            {
                                                                response.Message = "Success.. Total File Uploaded is " + HttpContext.Current.Request.Files.Count.ToString() + " C: " + fileCount.ToString();
                                                            }
                                                            else
                                                            {
                                                                response.Message = "Success. Rows with errors weren't added/updated.";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            response.Message = "Error(s) found.";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        response.Message = "Error found.";
                                                        response.Errors = "Incorrect Excel format.";
                                                    }
                                                }
                                                else
                                                {

                                                    response.Message = "Error found.";
                                                    response.Errors = "SUM(OptionsGranted) Not Equal.";
                                                }

                                            }
                                            else
                                            {

                                                response.Message = "Error found.";
                                                response.Errors = "OptionsGranted Record Found Zero.";
                                            }

                                        }
                                        else
                                        {

                                            response.Message = "Error found.";
                                            response.Errors = "Duplicate Record Found.";
                                        }
                                    }
                                    else
                                    {
                                        response.Message = "Error found.";
                                        response.Errors = "Excel file is empty.";
                                    }
                                }
                                else
                                {
                                    response.Message = "Error found.";
                                    response.Errors = "Excel file is empty.";
                                }
                            }
                            else
                            {
                                response.Message = "Error found.";
                                response.Errors = "Something went wrong. Please try again.";
                            }
                        }
                        else
                        {
                            response.Message = "Error found.";
                            response.Errors = "Incorrect file format.";
                        }
                    }
                }
                else
                {
                    response.Message = "Error found. " + fileCount.ToString();
                    response.Errors = "No file found.";
                }
            }
            catch (Exception ex)
            {
                response.Message = "Error found. " + HttpContext.Current.Request.Files.Count.ToString() + " count" + fileCount.ToString();
                response.Errors = ex.Message;
                //response.Custom = "exception catch";
            }
            return Ok(response);
            //}
            //else
            //{

            //    return BadRequest();
            //}
        }
    }
}
