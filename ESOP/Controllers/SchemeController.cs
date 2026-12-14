using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    
    public class SchemeController : ApiController
    {
        esopdbEntities db = new esopdbEntities();


        [AllRolesAuthorization(new int[] { 1 })]
        [RateLimit (requestsLimit:1, intervalInSeconds:60)]
        [ActionName("SchemeCreation")]
        [HttpPost]
        public IHttpActionResult SchemeCreation([FromBody]Scheme scheme)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    //DateTime currentTime = DateTime.Now;
                    //DateTime currentTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                    //DateTime currentTime = new DateTime(2023, 06, 15, 16, 20, 00);

                  //  List<SchemeDate> data = new List<SchemeDate>();
                 //   data = db.Database.SqlQuery<SchemeDate>("USP_Latest_CreatedDate").ToList();
                  //  DateTime latestTime = data[0].CreatedDate.Value;

                    //bool isTimeLess = latestTime.AddMinutes(1) <= currentTime;

                    //if (isTimeLess)
                    //{

                        SchemeMaster Schmaster = new SchemeMaster();
                        //PRod deploy
                        //Schmaster.SchemeCode = scheme.SchemeName + "_" + DateTime.Now.ToString("yyyyMMdd");
                        Schmaster.SchemeCode = scheme.SchemeName.Replace(" ", "");
                        Schmaster.SchemeName = scheme.SchemeName;
                        Schmaster.VestingMonths = scheme.VestingMonths;
                        Schmaster.BonusPercent = scheme.BonusPercent;
                        Schmaster.SchemeValidFrom = scheme.SchemeValidFrom;
                        Schmaster.ExercisePrice = scheme.ExercisePrice;
                        Schmaster.FieldForDOSeparation = scheme.FieldForDOSeparation;
                        Schmaster.GrantDate = scheme.GrantDate;
                        Schmaster.IsActive = scheme.IsActive ?? true;
                        Schmaster.CreatedBy = 1;
                        Schmaster.ModifiedBy = 0;
                        Schmaster.CreatedDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                        //Schmaster.ModifiedDate = DateTime.Now;
                        Schmaster.ResidueOptionAdjustment = scheme.ResidueOptionAdjustment;
                        Schmaster.NoOfRSU = scheme.NoOfRSU;
                        Schmaster.MinimumOptions = scheme.MinimumOptions;
                        Schmaster.GrantType = scheme.GrantType;
                        Schmaster.isDiscard = false;
                        Schmaster.SchemeVestingDate = scheme.SchemeVestingDate;
                        db.SchemeMasters.Add(Schmaster);
                        db.SaveChanges();
                        int id = Schmaster.SchemeID;
                        if (id != 0)
                        {
                            List<SchemeVestingMapping> vestingMappings = new List<SchemeVestingMapping>();

                            foreach (var n in scheme.schemevesting)
                            {
                                db.SchemeVestingMappings.Add(
                                    new SchemeVestingMapping
                                    {
                                        SchemeID = id,
                                        Months = n.Months,
                                        LapseDate = n.LapseDate,
                                        VestingDate = n.VestingDate,
                                        Percentage = n.Percentage,
                                        CreatedBy = 1,
                                        ModifiedBy = 1,
                                        CreatedDate = DateTime.Now,
                                        ModifiedDate = DateTime.Now,
                                        IsActive = true,

                                    });

                                db.SaveChanges();
                            }

                        // Creation of EmailTemplate mapping with SchemeName
                        db.Database.ExecuteSqlCommand(
                                   "sp_Insert_Scheme_EmailTemplateMapping @SchemeName, @EmailTemplateID",
                                               new SqlParameter("SchemeName", scheme.SchemeName),
                                               new SqlParameter("EmailTemplateID", scheme.EmailTemplateID)
                                               );


                        return Ok("Scheme and vesting mapping has been successfully added !!");
                            //return Ok(StatusResponse);
                        }
                        else
                        {
                            return Ok("No Scheme created!!");
                        }
                    //}

                    //else
                    //{
                    //    return Ok(StatusResponse);
                    //}
                }
                catch (Exception ex)
                {

                }

            }
            return Ok();
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("UpdateScheme")]
        [HttpPost]
        public IHttpActionResult UpdateScheme([FromBody]SchemeU schemeU)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    SchemeMaster Schmaster = new SchemeMaster();
                    Schmaster = db.SchemeMasters.Where(z => z.SchemeID == schemeU.SchemeID).SingleOrDefault();
                    Schmaster.SchemeCode = Schmaster.SchemeCode.Trim();
                    Schmaster.SchemeName = schemeU.SchemeName;
                    Schmaster.VestingMonths = schemeU.VestingMonths;
                    Schmaster.BonusPercent = schemeU.BonusPercent;
                    Schmaster.SchemeValidFrom = schemeU.SchemeValidFrom;
                    Schmaster.ExercisePrice = schemeU.ExercisePrice;
                    Schmaster.FieldForDOSeparation = schemeU.FieldForDOSeparation;
                    Schmaster.IsActive = Convert.ToBoolean(schemeU.IsActive);
                    //Schmaster.CreatedBy = 1;
                    Schmaster.ModifiedBy = 1;
                    Schmaster.CreatedDate = DateTime.Now;
                    Schmaster.ModifiedDate = DateTime.Now;
                    Schmaster.GrantDate = schemeU.GrantDate;
                    Schmaster.ResidueOptionAdjustment = schemeU.ResidueOptionAdjustment;
                    Schmaster.NoOfRSU = schemeU.NoOfRSU;
                    Schmaster.MinimumOptions = schemeU.MinimumOptions;
                    Schmaster.GrantType = schemeU.GrantType;
                    db.SaveChanges();

                    db.Database.ExecuteSqlCommand("sp_deleteSchemeVestings @SchemeId", new SqlParameter("SchemeId", schemeU.SchemeID));

                    List<SchemeVestingMapping> vestingMappings = new List<SchemeVestingMapping>();

                    vestingMappings = db.SchemeVestingMappings.Where(r => r.SchemeID == schemeU.SchemeID).ToList();
                    db.SchemeVestingMappings.RemoveRange(vestingMappings);
                    db.SaveChanges();

                    foreach (var n in schemeU.schemevesting)
                    {
                        db.SchemeVestingMappings.Add(
                            new SchemeVestingMapping
                            {
                                SchemeID = schemeU.SchemeID,
                                Months = n.Months,
                                LapseDate = n.LapseDate,
                                VestingDate = n.VestingDate,
                                Percentage = n.Percentage,
                                CreatedBy = 1,
                                ModifiedBy = 1,
                                CreatedDate = DateTime.Now,
                                ModifiedDate = DateTime.Now,
                                IsActive = true,
                            });

                        db.SaveChanges();

                    }
                    return Ok("Scheme and vesting mapping updated successfully!!");
                }
                catch (Exception ex)
                {

                }

            }
            return Ok();

        }


        [AllRolesAuthorization(new int[] { 1,3,4,7 })]
        [ActionName("GetScheme_Bck")]
        [HttpPost]
        public IHttpActionResult GetScheme_Bck([FromBody]GetScheme schemeget)
        {
            List<SchemeU> lstSchemU = new List<SchemeU>();
            SchemeListResponse res = new SchemeListResponse();
            SchemeU schemeU = new SchemeU();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                //var schlst = db.SchemeMasters.Where(z => (schemeget.SchemeID==0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.Contains(schemeget.Search) || z.SchemeName.Contains(schemeget.Search)).ToList();

                //var schlst = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).ToList();
                int iPageSize = 10;
                var schlst = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).Skip((int.Parse(schemeget.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                if (schlst != null)
                {
                    foreach (SchemeMaster sch in schlst)
                    {
                        /* var RSU = (
                             from sc in db.SchemeMasters
                             join rsu in db.RSUGrantMappings on sc.SchemeID equals rsu.SchemeID
                             join sv in db.SchemeVestingMappings on sc.SchemeID equals sv.SchemeID
                             where (sc.SchemeID == rsu.SchemeID && rsu.SchemeID== sch.SchemeID)
                             select new { sc.SchemeID, rsu.OnHold}).ToList();
                         */
                        /*  var RSU = (from rsu in db.RSUGrantMappings
                              where rsu.SchemeID == sch.SchemeID
                              select new { rsu.SchemeID }).ToList();*/

                        var RSU = db.RSUGrantMappings.Where(s => (s.SchemeID == sch.SchemeID)).ToList();

                        schemeU = new SchemeU();
                        if (RSU.Count() != 0)
                        {
                            schemeU.Alloted = true;
                            schemeU.Status = "Active";
                            /*foreach (var i in RSU)
                            {
                                if (i.OnHold == "1")
                                {
                                    schemeU.Status = "OnHold";
                                }
                                else {
                                    schemeU.Status = "Active";
                                }
                            }*/
                            // Onhold & Active : 1st check onhold otherwise active

                        }
                        else
                        {
                            if (sch.IsActive == true)
                            {
                                schemeU.Status = "Open";
                            }
                            else
                            {
                                schemeU.Status = "Deactivated";
                            }
                            schemeU.Alloted = false;
                        }

                        schemeU.SchemeID = sch.SchemeID;
                        schemeU.SchemeName = sch.SchemeName;
                        schemeU.SchemeCode = sch.SchemeCode;
                        schemeU.VestingMonths = Convert.ToDecimal(sch.VestingMonths);
                        schemeU.SchemeType = Convert.ToDecimal(sch.VestingMonths / 12);
                        schemeU.BonusPercent = Convert.ToDecimal(sch.BonusPercent);
                        schemeU.SchemeValidFrom = sch.SchemeValidFrom;
                        schemeU.ExercisePrice = Convert.ToDecimal(sch.ExercisePrice);
                        schemeU.FieldForDOSeparation = sch.FieldForDOSeparation;
                        schemeU.GrantDate = sch.GrantDate;
                        schemeU.IsActive = sch.IsActive;
                        schemeU.NoOfRSU = sch.NoOfRSU ?? 0;
                        schemeU.ResidueOptionAdjustment = sch.ResidueOptionAdjustment;
                        schemeU.NoOfRSUBonusApplied = (sch.BonusPercent == null) ? 0 : (sch.BonusPercent * Convert.ToDecimal(sch.NoOfRSU));
                        schemeU.BonusDate = sch.BonusDate;
                        schemeU.BonusType = sch.BonusType;
                        schemeU.MinimumOptions = sch.MinimumOptions;
                        schemeU.GrantType = sch.GrantType;

                        var schVesting = db.SchemeVestingMappings.Where(e1 => e1.IsActive == true && e1.SchemeID == sch.SchemeID).ToList();
                        schemeU.schemevesting = new List<SchemeVestingInsertModel>();
                        foreach (var n in schVesting)
                        {
                            schemeU.schemevesting.Add(
                                new SchemeVestingInsertModel
                                {
                                    Months = Convert.ToDecimal(n.Months),
                                    Percentage = Convert.ToDecimal(n.Percentage),
                                    LapseDate = Convert.ToDateTime(n.LapseDate),
                                    VestingDate = Convert.ToDateTime(n.VestingDate)
                                });
                        }

                        SchemeBonus sb = new SchemeBonus();
                        sb = db.Database.SqlQuery<SchemeBonus>("sp_getSchemeBonus @EmpCode,@SchemeID",
                                new SqlParameter("EmpCode", schemeget.UserName), new SqlParameter("SchemeID", sch.SchemeID)
                                ).FirstOrDefault();

                        if (sb != null)
                        {
                            schemeU.OptionsGranted_B = sb.OptionsGranted_B;
                            schemeU.VestedOptions_B = sb.VestedOptions_B;
                            schemeU.Exercised_B = sb.Exercised_B;
                            schemeU.UnvestedOptions_B = sb.UnvestedOptions_B;
                            schemeU.Exerciseable_B = sb.Exerciseable_B;
                        }
                        else { schemeU.OptionsGranted_B = 0; }
                        lstSchemU.Add(schemeU);

                        /*  int iPageSize = 10;
                          var PagedData = lstSchemU.OrderByDescending(c => c.SchemeID).Skip((int.Parse(schemeget.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                          res.SchemeList = PagedData;
                          res.count = lstSchemU.Count;
                          */
                    }

                    var PagedData = lstSchemU.OrderByDescending(c => c.SchemeID).ToList();

                    res.SchemeList = PagedData;
                    res.count = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).Count();

                }

                return Ok(res);
            }
        }

        [AllRolesAuthorization(new int[] { 1, 3, 4, 7 })]
        [ActionName("GetScheme")]
        [HttpPost]
        public IHttpActionResult GetScheme([FromBody]GetScheme schemeget)
        {
            List<SchemeU> lstSchemU = new List<SchemeU>();
            SchemeListResponse res = new SchemeListResponse();
            SchemeU schemeU = new SchemeU();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                //var schlst = db.SchemeMasters.Where(z => (schemeget.SchemeID==0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.Contains(schemeget.Search) || z.SchemeName.Contains(schemeget.Search)).ToList();

                //var schlst = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).ToList();
                int iPageSize = 10;
                //var schlst = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).Skip((int.Parse(schemeget.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();


                List<SchemeU> sd = new List<SchemeU>();
                sd = db.Database.SqlQuery<SchemeU>("sp_getSchemeDetails_Bonus @EmpCode,@SchemeID,@PageNo,@Search",
                        new SqlParameter("EmpCode", schemeget.UserName), new SqlParameter("SchemeID", schemeget.SchemeID),
                        new SqlParameter("PageNo", schemeget.PageNo),
                        new SqlParameter("Search", schemeget.Search)
                        ).ToList();

                if (sd != null)
                {
                    foreach (SchemeU sch in sd)
                    {
                        schemeU = new SchemeU();
                        schemeU = sch;
                        var schVesting = db.SchemeVestingMappings.Where(e1 => e1.IsActive == true && e1.SchemeID == sch.SchemeID).ToList();
                        schemeU.schemevesting = new List<SchemeVestingInsertModel>();
                        foreach (var n in schVesting)
                        {
                            schemeU.schemevesting.Add(
                                new SchemeVestingInsertModel
                                {
                                    Months = Convert.ToDecimal(n.Months),
                                    Percentage = Convert.ToDecimal(n.Percentage),
                                    LapseDate = Convert.ToDateTime(n.LapseDate),
                                    VestingDate = Convert.ToDateTime(n.VestingDate)
                                });
                        }

                        SchemeBonus sb = new SchemeBonus();
                        sb = db.Database.SqlQuery<SchemeBonus>("sp_getSchemeBonus @EmpCode,@SchemeID",
                                new SqlParameter("EmpCode", schemeget.UserName), new SqlParameter("SchemeID", sch.SchemeID)
                                ).FirstOrDefault();

                        if (sb != null)
                        {
                            schemeU.OptionsGranted_B = sb.OptionsGranted_B;
                            schemeU.VestedOptions_B = sb.VestedOptions_B;
                            schemeU.Exercised_B = sb.Exercised_B;
                            schemeU.UnvestedOptions_B = sb.UnvestedOptions_B;
                            schemeU.Exerciseable_B = sb.Exerciseable_B;
                        }
                        else { schemeU.OptionsGranted_B = 0; }
                        lstSchemU.Add(schemeU);
                    }

                    var PagedData = lstSchemU.OrderByDescending(c => c.SchemeID).ToList();

                    res.SchemeList = PagedData;
                    res.count = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).Count();

                }

                return Ok(res);
            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetSchemeNew")]
        [HttpPost]
        public IHttpActionResult GetSchemeNew(HttpRequestMessage requestMessage, [FromBody]GetScheme schemeget)
        {
            List<SchemeU> lstSchemU = new List<SchemeU>();
            SchemeListResponse res = new SchemeListResponse();
            SchemeU schemeU = new SchemeU();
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
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserHR @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
                    {
                        int iPageSize = 10;//,counter=0; 


                        List<SchemeU> sd = new List<SchemeU>();
                        sd = db.Database.SqlQuery<SchemeU>("sp_getSchemeDetails_BonusNew @EmpCode,@SchemeID,@PageNo,@Search",
                                new SqlParameter("EmpCode", schemeget.UserName), new SqlParameter("SchemeID", schemeget.SchemeID),
                                new SqlParameter("PageNo", schemeget.PageNo),
                                new SqlParameter("Search", schemeget.Search)
                                ).ToList();

                        if (sd != null)
                        {
                            foreach (SchemeU sch in sd)
                            {
                                schemeU = new SchemeU();
                                schemeU = sch;
                                if (sch.isBonus == false)
                                {
                                    var schVesting = db.SchemeVestingMappings.Where(e1 => e1.IsActive == true && e1.SchemeID == sch.SchemeID).ToList();
                                    schemeU.schemevesting = new List<SchemeVestingInsertModel>();
                                    foreach (var n in schVesting)
                                    {
                                        schemeU.schemevesting.Add(
                                            new SchemeVestingInsertModel
                                            {
                                                Months = Convert.ToDecimal(n.Months),
                                                Percentage = Convert.ToDecimal(n.Percentage),
                                                LapseDate = Convert.ToDateTime(n.LapseDate),
                                                VestingDate = Convert.ToDateTime(n.VestingDate)
                                            });
                                    }
                                }
                                //counter=counter+1;
                                lstSchemU.Add(schemeU);
                            }

                            //var PagedData = lstSchemU.OrderByDescending(c => c.SchemeID).ToList();
                            var PagedData = lstSchemU.ToList();

                            res.SchemeList = PagedData;
                            res.count = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).Count();

                        }

                        return Ok(res);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }
        }


        [AllRolesAuthorization(new int[] { 1,2,3,4,5,6,7,8,9,10,11 })]
        [ActionName("GetSchemeName")]
        [HttpPost]
        public IHttpActionResult GetSchemeName(HttpRequestMessage requestMessage, [FromBody]SchemeNameList schemeget)
        {
            List<SchemeNameList> lstSchemU = new List<SchemeNameList>();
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
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserHRTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }

                    else
                    {
                        lstSchemU = db.Database.SqlQuery<SchemeNameList>("sp_getGrantSchemeName @SchemeID,@PageNo",
                        new SqlParameter("SchemeID", schemeget.SchemeID),
                        new SqlParameter("PageNo", schemeget.PageNo)
                        ).ToList();

                        return Ok(lstSchemU);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("DeleteScheme")]
        [HttpPost]
        public IHttpActionResult DeleteScheme([FromBody]GetScheme schemeU)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                SchemeMaster Schmaster = new SchemeMaster();
                Schmaster = db.SchemeMasters.Where(z => z.SchemeID == schemeU.SchemeID).SingleOrDefault();
                //db.SchemeMasters.Remove(Schmaster);
                Schmaster.IsActive = false;
                db.SaveChanges();

                List<SchemeVestingMapping> en = new List<SchemeVestingMapping>();
                en = db.SchemeVestingMappings.Where(r => r.SchemeID == schemeU.SchemeID).ToList();
                db.SchemeVestingMappings.RemoveRange(en);
                db.SaveChanges();

                return Ok("Scheme and vesting mapping with ScehemeID=" + schemeU.SchemeID + " has been deleted successfully!!");

            }

        }


        [AllRolesAuthorization(new int[] { 1})]
        [ActionName("AddBonus")]
        [HttpPost]
        public IHttpActionResult AddBonusCase([FromBody]BonusCaseRequestNew req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    db.Database.SqlQuery<ExerciseDetails>("sp_addBonusScheme @SchemeId, @BonusDate, @BonusRatio1, @BonusRatio2, @TokenNumber",
                               new SqlParameter("SchemeId", req.SchemeID),
                               new SqlParameter("BonusDate", req.BonusDate),
                               new SqlParameter("BonusRatio1", req.BonusRatio1),
                               new SqlParameter("BonusRatio2", req.BonusRatio2),
                               new SqlParameter("TokenNumber", req.TokenNumber)
                                ).ToList();
                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }

            }

        }

        //[ActionName("AddBonusOld")]
        //[HttpPost]
        //public IHttpActionResult AddBonusOld([FromBody]BonusCaseRequest req)
        //{
        //    if (!ModelState.IsValid)
        //    {

        //    }
        //    else
        //    {
        //        var scheme = db.SchemeMasters.Where(o => o.SchemeID == req.SchemeID).FirstOrDefault();

        //        scheme.BonusPercent = req.Bonus;
        //        scheme.BonusDate = req.BonusDate;
        //        scheme.BonusType = req.BonusType;
        //        db.SaveChanges();
        //    }

        //    return Ok();

        //}


        [AllRolesAuthorization(new int[] { 1})]
        [ActionName("ActiveScheme")]
        [HttpPost]
        public IHttpActionResult ActiveScheme([FromBody]GetScheme schemeU)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                SchemeMaster Schmaster = new SchemeMaster();
                Schmaster = db.SchemeMasters.Where(z => z.SchemeID == schemeU.SchemeID).SingleOrDefault();
                //db.SchemeMasters.Remove(Schmaster);
                if (Schmaster != null)
                {
                    Schmaster.IsActive = schemeU.IsActive;
                    db.SaveChanges();
                    return Ok("Scheme deleted successfully!!");
                }
                else
                {
                    return Ok("No record found!!");
                }
                /*List<SchemeVestingMapping> en = new List<SchemeVestingMapping>();
                en = db.SchemeVestingMappings.Where(r => r.SchemeID == schemeU.SchemeID).ToList();
                db.SchemeVestingMappings.RemoveRange(en);
                db.SaveChanges();*/



            }

        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("DiscardScheme")]
        [HttpPost]
        public IHttpActionResult DiscardScheme([FromBody]SchemeU schemeU)
        {
            ListResponse ListResponse = new ListResponse();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.VarChar, 200);
                    returnCode.Direction = ParameterDirection.Output;

                    var d = db.Database.SqlQuery<ListResponse>
                        ("usp_Discard_Schemes @TokenNumber,@isDiscard,@SchemeID",
                    new SqlParameter("TokenNumber", schemeU.UserName),
                    new SqlParameter("isDiscard", schemeU.IsDiscard),
                    new SqlParameter("SchemeID", schemeU.SchemeID)
                    ).ToList();

                    //var Result = (string)returnCode.Value;

                    //    ListResponse = new ListResponse()
                    //    {
                    //        ID = 1,
                    //        ResponseData = null,
                    //        Message = Result
                    //    };
                    return Ok(d);

                    //return Ok("Scheme and vesting mapping discarded successfully!!");
                }
                catch (Exception ex)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());
                }

            }
            //   return Ok();

        }


        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("AddMultiBonusCase")]
        [HttpPost]
        public IHttpActionResult AddMultiBonusCase([FromBody]MultiBonusRequest req)
        {
            if (!ModelState.IsValid)
            {

            }
            else
            {

                var sb = db.Database.SqlQuery<string>("sp_AddSchemeBonusOrSplitScheme @SchemeName,@BonusType,@BonusDate,@BonusRatio1,@BonusRatio2",
                         new SqlParameter("SchemeName", req.SchemeName),
                         new SqlParameter("BonusType", req.BonusType),
                         new SqlParameter("BonusDate", req.BonusDate),
                         new SqlParameter("BonusRatio1", req.BonusRatio1),
                         new SqlParameter("BonusRatio2", req.BonusRatio2)
                         ).FirstOrDefault();
                return Ok("Successfully inserted Bonus scheme");
            }

            return Ok();

        }


        [AllRolesAuthorization(new int[] {1, 4,7 })]
        [ActionName("GetSchemeFromId")]
        [HttpPost]
        public IHttpActionResult GetSchemeFromId([FromBody]GetScheme schemeget)
        {
            List<SchemeU> lstSchemU = new List<SchemeU>();
            SchemeListResponse res = new SchemeListResponse();
            SchemeU schemeU = new SchemeU();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                //var schlst = db.SchemeMasters.Where(z => (schemeget.SchemeID==0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.Contains(schemeget.Search) || z.SchemeName.Contains(schemeget.Search)).ToList();

                //var schlst = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).ToList();
                int iPageSize = 10;//,counter=0;
                                   //var schlst = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).Skip((int.Parse(schemeget.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();


                List<SchemeU> sd = new List<SchemeU>();
                sd = db.Database.SqlQuery<SchemeU>("sp_getSchemeDetails_Fromid @SchemeID",
                       new SqlParameter("SchemeID", schemeget.SchemeID)

                        ).ToList();

                if (sd != null)
                {
                    foreach (SchemeU sch in sd)
                    {
                        schemeU = new SchemeU();
                        schemeU = sch;
                        if (sch.isBonus == false)
                        {
                            var schVesting = db.SchemeVestingMappings.Where(e1 => e1.IsActive == true && e1.SchemeID == sch.SchemeID).ToList();
                            schemeU.schemevesting = new List<SchemeVestingInsertModel>();
                            foreach (var n in schVesting)
                            {
                                schemeU.schemevesting.Add(
                                    new SchemeVestingInsertModel
                                    {
                                        Months = Convert.ToDecimal(n.Months),
                                        Percentage = Convert.ToDecimal(n.Percentage),
                                        LapseDate = Convert.ToDateTime(n.LapseDate),
                                        VestingDate = Convert.ToDateTime(n.VestingDate)
                                    });
                            }
                        }
                        //counter=counter+1;
                        lstSchemU.Add(schemeU);
                    }

                    var PagedData = lstSchemU.OrderByDescending(c => c.SchemeID).ToList();

                    res.SchemeList = PagedData;
                    res.count = db.SchemeMasters.Where(z => (z.isDiscard == false)).ToList().Where(z => (schemeget.SchemeID == 0 || z.SchemeID == schemeget.SchemeID)).ToList().Where(z => z.SchemeCode.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower()) || z.SchemeName.ToLower().Contains(schemeget.Search == null ? "" : schemeget.Search.ToLower())).Count();

                }

                return Ok(res);
            }
        }
    }



}