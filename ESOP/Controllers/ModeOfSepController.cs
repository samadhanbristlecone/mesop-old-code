using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using static ESOP.Models.ModeOfSep;
using System.Data.SqlClient;
using System.Data;
using ESOP.Helper;
using System.Data.Entity.Infrastructure;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1 })]
    public class ModeOfSepController : ApiController
    {

        esopdbEntities db = new esopdbEntities();


        //[HttpPost, ActionName("GetModeOfSepration")]
        //public IHttpActionResult GetModeOfSepration()
        //{
        //    var ListResponse = new ListResponse();
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse()
        //            {
        //                ID = 0,
        //                ResponseData = ModelState,
        //                Message = "Error"
        //            };

        //            return Ok(ListResponse);
        //        }


        //            var Result = db.Database.SqlQuery<GetModeOfSepration>("GetModeOfSepration").ToList();

        //        if (Result != null)
        //            {

        //                ListResponse = new ListResponse()
        //                {
        //                    ID = 1,
        //                    ResponseData = Result,
        //                    Message = "Success"
        //                };

        //            }

        //        return Ok(ListResponse);
        //    }

        //    catch (Exception ex)
        //    {
        //        ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

        //    }
        //}

        //#region GetEmpDetailsModeOfSepration Module
        //[HttpPost, ActionName("GetEmpDetailsModeOfSepration")]
        //public IHttpActionResult GetEmpDetailsModeOfSepration([FromBody]GetEmpDetReq req)
        //{
        //    var ListResponse = new ListResponse();
        //    try
        //    {
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }

        //        var Result = db.Database.SqlQuery<GetEmpDetailsModeOfSepration>("GetEmpDetailsModeOfSepration @EmpCode",
        //            new SqlParameter("EmpCode", req.EmpCode)).ToList();

        //        if (Result != null)
        //        {

        //            ListResponse = new ListResponse()
        //            {
        //                ID = 1,
        //                ResponseData = Result,
        //                Message = "Success"
        //            };
        //            return Ok(ListResponse);
        //        }
        //        else
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Data not found" }; return Ok(new ListResponse());
        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

        //    }
        //}

        //#endregion

        //#region GetSchemeDetailsModeOfSepration Module
        //[HttpPost, ActionName("GetSchemeDetailsModeOfSepration")]
        //public IHttpActionResult GetSchemeDetailsModeOfSepration([FromBody]GetSchmeDetReq req)
        //{
        //    var ListResponse = new ListResponse();
        //    try
        //    {
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }

        //        var Result = db.Database.SqlQuery<GetSchemeDetailsModeOfSepration>("GetSchemeDetailsModeOfSepration @EmpCode",
        //            new SqlParameter("EmpCode", req.EmpCode)).ToList();

        //        if (Result != null)
        //        {

        //            ListResponse = new ListResponse()
        //            {
        //                ID = 1,
        //                ResponseData = Result,
        //                Message = "Success"
        //            };
        //            return Ok(ListResponse);
        //        }
        //        else
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Data not found" }; return Ok(new ListResponse());
        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

        //    }

        //}
        //#endregion


        //#region GetEmpNominiModeOfSep Module
        //[HttpPost, ActionName("GetEmpNominiModeOfSep")]
        //public IHttpActionResult GetEmpNominiModeOfSep([FromBody]GetNominiDetReq req)
        //{
        //    var ListResponse = new ListResponse();
        //    try
        //    {
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }


        //        var Result = db.Database.SqlQuery<GetEmpNominiModeOfSep>("GetEmpNominiModeOfSep @EmpCode",
        //            new SqlParameter("EmpCode", req.EmpCode)).ToList();

        //        if (Result != null)
        //        {

        //            ListResponse = new ListResponse()
        //            {
        //                ID = 1,
        //                ResponseData = Result,
        //                Message = "Success"
        //            };
        //            return Ok(ListResponse);
        //        }
        //        else
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Data not found" }; return Ok(new ListResponse());
        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

        //    }
        //}
        //#endregion


        //#region UpdateEmpNominiModeOfSep 
        //[HttpPost, ActionName("UpdateEmpNominiModeOfSep")]
        //public IHttpActionResult UpdateEmpNominiModeOfSep([FromBody]UpdateNomReq req)
        //{
        //    var ListResponse = new ListResponse();

        //    try
        //    {
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }

        //        var ID = new SqlParameter { ParameterName = "ID", Value = req.ID };
        //        var NomineeName = new SqlParameter { ParameterName = "NomineeName", Value = req.NomineeName };
        //        var NomineeMobileNo = new SqlParameter { ParameterName = "NomineeMobileNo", Value = req.NomineeMobileNo };
        //        var NomineeEmailID = new SqlParameter { ParameterName = "NomineeEmailID", Value = req.NomineeEmailID };
        //        var IsPrimary = new SqlParameter { ParameterName = "IsPrimary", Value = req.IsPrimary };



        //        SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
        //        returnCode.Direction = ParameterDirection.Output;
        //        db.Database.ExecuteSqlCommand("UpdateEmpNominiModeOfSep @ID,@NomineeName,@NomineeMobileNo,@NomineeEmailID,@IsPrimary,@Output out", ID, NomineeName, NomineeMobileNo, NomineeEmailID, IsPrimary, returnCode);
        //        var Result = (int)returnCode.Value;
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


        //#region UpdateCancelModeOfSep 
        //[HttpPost, ActionName("UpdateCancelModeOfSep")]
        //public IHttpActionResult UpdateCancelModeOfSep([FromBody]CancelReq req)
        //{
        //    var ListResponse = new ListResponse();

        //    try
        //    {
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }

        //        var EmpCode = new SqlParameter { ParameterName = "EmpCode", Value = req.EmpCode };
        //        var SchemeID = new SqlParameter { ParameterName = "SchemeID", Value = req.SchemeID };
        //        var CancelledOptionsExerciseable = new SqlParameter { ParameterName = "CancelledOptionsExerciseable", Value = req.CancelledOptionsExerciseable };
        //        var CancelledOptionsUnVested = new SqlParameter { ParameterName = "CancelledOptionsUnVested", Value = req.CancelledOptionsUnVested };

        //        SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
        //        returnCode.Direction = ParameterDirection.Output;

        //        db.Database.ExecuteSqlCommand("Proc_UpdateCancelNew @EmpCode,@SchemeID,@CancelledOptionsUnVested,@CancelledOptionsExerciseable,@Output out",
        //             new SqlParameter("EmpCode", req.EmpCode),
        //             new SqlParameter("SchemeID", req.SchemeID),
        //             new SqlParameter("CancelledOptionsExerciseable", req.CancelledOptionsExerciseable),
        //             new SqlParameter("CancelledOptionsUnVested", req.CancelledOptionsUnVested)
        //        ,returnCode);

        //        //EmpCode, SchemeID, CancelledOptionsExerciseable, CancelledOptionsUnVested, returnCode);
        //        //@Output out
        //        var Result = (int)returnCode.Value;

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


        //#region UpdateCancelOnholdModeOfSep 
        //[HttpPost, ActionName("UpdateOnholdModeOfSep")]
        //public IHttpActionResult UpdateOnholdModeOfSep([FromBody]OnHoldReq req)
        //{
        //    var ListResponse = new ListResponse();

        //    try
        //    {
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }

        //        var EmpCode = new SqlParameter { ParameterName = "EmpCode", Value = req.EmpCode };
        //        var SchemeID = new SqlParameter { ParameterName = "SchemeID", Value = req.SchemeID };

        //        var OnHold = new SqlParameter { ParameterName = "OnHold", Value = req.OnHold };
        //        SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
        //        returnCode.Direction = ParameterDirection.Output;
        //        db.Database.ExecuteSqlCommand("Proc_UpdateOnHold @EmpCode,@SchemeID,@OnHold,@Output out", EmpCode, SchemeID, OnHold, returnCode);
        //        var Result = (int)returnCode.Value;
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


        //#region UpdateMoSepration 
        //[HttpPost, ActionName("UpdateMoSepration")]
        //public IHttpActionResult UpdateMoSepration([FromBody]UpdateMosReq req)
        //{
        //    var ListResponse = new ListResponse();

        //    try
        //    {
        //        if (req == null)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" }; return Ok(new ListResponse());
        //        }
        //        if (!ModelState.IsValid)
        //        {
        //            ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

        //        }

        //        var EmpCode = new SqlParameter { ParameterName = "EmpCode", Value = req.EmpCode };
        //        var MOSeperation = new SqlParameter { ParameterName = "MOSeperation", Value = req.MOSeperation };
        //        SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
        //        returnCode.Direction = ParameterDirection.Output;
        //        db.Database.ExecuteSqlCommand("Proc_UpdateMoSepration @EmpCode,@MOSeperation,@Output out", EmpCode, MOSeperation,returnCode);
        //        var Result = (int)returnCode.Value;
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



        //18/12/2019 : Anuradha
        [HttpPost, ActionName("GetModeOfSepration")]
        public IHttpActionResult GetModeOfSepration()
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = ModelState,
                        Message = "Error"
                    };

                    return Ok(ListResponse);
                }


                var Result = db.Database.SqlQuery<GetModeOfSepration>("GetModeOfSepration").ToList();

                if (Result != null)
                {

                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = Result,
                        Message = "Success"
                    };

                }

                return Ok(ListResponse);
            }

            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }


        #region GetSAPModeOfSepration Module
        [HttpPost, ActionName("GetSAPModeOfSepration")]
        public IHttpActionResult GetSAPModeOfSepration([FromBody]GetPageReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = ModelState,
                        Message = "Error"
                    };

                    return Ok(ListResponse);
                }


                GetModeOfSeprationList resp = new GetModeOfSeprationList();
                resp.getModeOfSeprationList = db.Database.SqlQuery<GetSAPModeOfSepration>("usp_GetSAPModeOfSepration @Search",
                    new SqlParameter("Search", req.Search)).ToList();

                if (resp.getModeOfSeprationList != null)
                {
                    int iPageSize = 10;
                    //var PagedData = resp.getModeOfSeprationList.OrderBy(c => c.Date).Skip((int.Parse(req.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    var PagedData = resp.getModeOfSeprationList
                .OrderByDescending(c => c.Date)
                .Skip((int.Parse(req.PageNo.ToString()) - 1) * iPageSize)
                .Take(iPageSize)
                .ToList();


                    // resp.Count = resp.getModeOfSeprationList[0].TotalRows;
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = PagedData,
                        Count = resp.getModeOfSeprationList.Count(),
                        Message = "Success"
                    };

                }

                return Ok(ListResponse);
            }

            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion

        #region GetESOPModeOfSepration Module
        [HttpPost, ActionName("GetESOPModeOfSepration")]
        public IHttpActionResult GetESOPModeOfSepration([FromBody]GetPageReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = ModelState,
                        Message = "Error"
                    };

                    return Ok(ListResponse);
                }

                ModeOfSeperationList resp = new ModeOfSeperationList();
                resp.modeOfSeperationList = db.Database.SqlQuery<GetESOPModeOfSepration>("usp_GetESOPModeOfSepration @Search",
                    new SqlParameter("Search", req.Search)).ToList();
                //var Result = db.Database.SqlQuery<GetESOPModeOfSepration>("usp_GetESOPModeOfSepration").ToList();

                if (resp.modeOfSeperationList != null)
                {
                    int iPageSize = 10;
                    //var PagedData = resp.modeOfSeperationList.OrderByDescending(c => c.ExecutionDate).Skip((int.Parse(req.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                    var PagedData = resp.modeOfSeperationList.OrderBy(c => c.SeparationDate).Skip((int.Parse(req.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();


                    // resp.Count = resp.modeOfSeperationList[0].TotalRows;
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = PagedData,
                        Count = resp.modeOfSeperationList.Count(),
                        Message = "Success"
                    };

                }

                return Ok(ListResponse);
            }

            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }

        #endregion


        #region GetPreviewModeOfSepration Module
        [HttpPost, ActionName("GetPreviewModeOfSepration")]
        public IHttpActionResult GetPreviewModeOfSepration([FromBody]GetPreviewReq req)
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
                if (req.TokenNumber != null && req.date != null)
                {


                    GetPrevieweOptions prev = new GetPrevieweOptions();
                    prev.getMoSepartion = db.Database.SqlQuery<GetMoSepartionNew>("usp_GetSAPModeOfSeprationTokenNo  @TokenNumber",
                         new SqlParameter("TokenNumber", req.TokenNumber)).ToList().FirstOrDefault();
                    var scheme = db.RSUGrantMappings.Where(x => x.TokenNumber == req.TokenNumber && x.IsActive == true).ToList();
                    var listSchemId = new List<GetSchemeID>();
                    var listUnvested = new List<GetSchemewiseUnvestedOptions>();
                    var listExercisable = new List<GetSchemewiseExercisableOptions>();
                    prev.SchemeList = listSchemId;
                    foreach (var i in scheme)
                    {
                        var list2 = (db.Database.SqlQuery<GetSchemewiseUnvestedOptions>("Usp_getSchemewiseUnvestedOptions @TokenNumber,@SchemeID, @Date",
                         new SqlParameter("TokenNumber", req.TokenNumber),
                         new SqlParameter("SchemeID", i.SchemeID),
                         new SqlParameter("Date", req.date)).ToList());

                        if (list2 != null)
                        {
                            foreach (GetSchemewiseUnvestedOptions suo in list2)
                            {
                                listUnvested.Add(suo);
                            }

                        }
                        var list = db.Database.SqlQuery<GetSchemewiseExercisableOptions>("Usp_getSchemewiseExercisableOptions @TokenNumber, @SchemeID, @Date",
                        new SqlParameter("TokenNumber", req.TokenNumber),
                        new SqlParameter("SchemeID", i.SchemeID),
                        new SqlParameter("Date", req.date)).ToList().FirstOrDefault();
                        if (list != null)
                        {
                            listExercisable.Add(list);
                        }

                        var list1 = (db.Database.SqlQuery<GetSchemeID>("Usp_getSchemesIDs @TokenNumber,@SchemeID, @Date",
                        new SqlParameter("TokenNumber", req.TokenNumber),
                        new SqlParameter("SchemeID", i.SchemeID),
                        new SqlParameter("Date", req.date)).ToList().FirstOrDefault());
                        if (list1 != null)
                        {
                            listSchemId.Add(list1);
                        }
                    }

                    foreach (var item in listSchemId)
                    {
                        if (item != null)
                        {
                            item.SchemeID = item.SchemeID;
                            item.SchemeName = item.SchemeName;
                            // item.SchemeCode = item.SchemeCode;                        
                            item.Unvested = listUnvested.Where(x => x.SchemeID == item.SchemeID).Sum(m => m.Options);
                            item.VestedExercisable = listExercisable.Where(x => x.SchemeID == item.SchemeID).Sum(m => m.Options);
                        }
                    }



                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = prev,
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

        #region ExecuteMoSepration 
        [HttpPost, ActionName("ExecuteMoSepration")]
        public IHttpActionResult ExecuteMoSepration([FromBody]ExecuteMOSReq req)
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
                foreach (var i in req.executeMOs)
                {
                    //if (i.ModeOfSeparation == 3 || i.ModeOfSeparation == 4 || i.ModeOfSeparation == 7)
                    //    if (i.ModeOfSeparation == 1 || i.ModeOfSeparation == 3 || i.ModeOfSeparation == 4 || i.ModeOfSeparation == 5 || i.ModeOfSeparation == 7 || i.ModeOfSeparation == 9 || i.ModeOfSeparation == 10 || i.ModeOfSeparation == 11)
                    // not cancel options for mode of separation =1
                    //  if (i.ModeOfSeparation == 3 || i.ModeOfSeparation == 4 || i.ModeOfSeparation == 5 || i.ModeOfSeparation == 7 || i.ModeOfSeparation == 9 || i.ModeOfSeparation == 10 || i.ModeOfSeparation == 11)

                    if (i.ModeOfSeparation == 3 || i.ModeOfSeparation == 4 || i.ModeOfSeparation == 5 || i.ModeOfSeparation == 9 || i.ModeOfSeparation == 10 || i.ModeOfSeparation == 11 || i.ModeOfSeparation ==7)

                    {
                        db.Database.ExecuteSqlCommand("Usp_CancelOptions @TokenNumber,@Unvested,@All,@Date,@ModeOfSeperation",
                        new SqlParameter("TokenNumber", i.EmployeeID),
                        new SqlParameter("Unvested", true),
                        new SqlParameter("All", false),
                        new SqlParameter("Date", i.SepartionDate),
                        new SqlParameter("ModeOfSeperation", i.ModeOfSeparation)
                        );
                    }

                    var EmployeeID = new SqlParameter { ParameterName = "EmployeeID", Value = i.EmployeeID };
                    var ModeOfSeparation = new SqlParameter { ParameterName = "ModeOfSeparation", Value = i.ModeOfSeparation };
                    var SepartionDate = new SqlParameter { ParameterName = "SepartionDate", Value = i.SepartionDate };
                    var OnHold = new SqlParameter { ParameterName = "OnHold", Value = i.OnHold ?? false };
                    var ExistingEntityId = new SqlParameter { ParameterName = "ExistingEntityId", Value = (object)i.ExistingEntityId ?? DBNull.Value };
                    var ExistingCostCenterId = new SqlParameter { ParameterName = "ExistingCostCenterId", Value = (object)i.ExistingCostCenterId ?? DBNull.Value };
                    var NewEntityId = new SqlParameter { ParameterName = "NewEntityId", Value = (object)i.NewEntityId ?? DBNull.Value };
                    var NewCostCenterId = new SqlParameter { ParameterName = "NewCostCenterId", Value = (object)i.NewCostCenterId ?? DBNull.Value };
                    var PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = string.IsNullOrEmpty(i.PhoneNo) ? "" : i.PhoneNo };
                    SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                    returnCode.Direction = ParameterDirection.Output;
                    db.Database.ExecuteSqlCommand("Proc_ExecuteMoSepration @EmployeeID,@ModeOfSeparation,@SepartionDate, @OnHold,@ExistingEntityId,@ExistingCostCenterId,@NewEntityId,@NewCostCenterId,@PhoneNo,@Output out", EmployeeID, ModeOfSeparation, SepartionDate, OnHold, ExistingEntityId, ExistingCostCenterId, NewEntityId, NewCostCenterId, PhoneNo, returnCode);
                    var Result = (int)returnCode.Value;
                    if (Result != 0)
                    {
                        ListResponse = new ListResponse()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "Success"
                        };


                    }

                }

                return Ok(ListResponse);
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }
        #endregion


        //

        #region GetEmpDetailsModeOfSepration Module
        [HttpPost, ActionName("GetEmpDetailsModeOfSepration")]
        public IHttpActionResult GetEmpDetailsModeOfSepration([FromBody]GetEmpDetReq req)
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

                var Result = db.Database.SqlQuery<GetEmpDetailsModeOfSepration>("GetEmpDetailsModeOfSepration @EmpCode",
                    new SqlParameter("EmpCode", req.EmpCode)).ToList();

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

        #region GetSchemeDetailsModeOfSepration Module
        [HttpPost, ActionName("GetSchemeDetailsModeOfSepration")]
        public IHttpActionResult GetSchemeDetailsModeOfSepration([FromBody]GetSchmeDetReq req)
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

                var Result = db.Database.SqlQuery<GetSchemeDetailsModeOfSepration>("GetSchemeDetailsModeOfSepration @EmpCode",
                    new SqlParameter("EmpCode", req.EmpCode)).ToList();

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


        #region GetEmpNominiModeOfSep Module
        [HttpPost, ActionName("GetEmpNominiModeOfSep")]
        public IHttpActionResult GetEmpNominiModeOfSep([FromBody]GetNominiDetReq req)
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


                var Result = db.Database.SqlQuery<GetEmpNominiModeOfSep>("GetEmpNominiModeOfSep @EmpCode",
                    new SqlParameter("EmpCode", req.EmpCode)).ToList();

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


        #region UpdateEmpNominiModeOfSep 
        [HttpPost, ActionName("UpdateEmpNominiModeOfSep")]
        public IHttpActionResult UpdateEmpNominiModeOfSep([FromBody]UpdateNomReq req)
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

                var ID = new SqlParameter { ParameterName = "ID", Value = req.ID };
                var NomineeName = new SqlParameter { ParameterName = "NomineeName", Value = req.NomineeName };
                var NomineeMobileNo = new SqlParameter { ParameterName = "NomineeMobileNo", Value = req.NomineeMobileNo };
                var NomineeEmailID = new SqlParameter { ParameterName = "NomineeEmailID", Value = req.NomineeEmailID };
                var IsPrimary = new SqlParameter { ParameterName = "IsPrimary", Value = req.IsPrimary };



                SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                returnCode.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("UpdateEmpNominiModeOfSep @ID,@NomineeName,@NomineeMobileNo,@NomineeEmailID,@IsPrimary,@Output out", ID, NomineeName, NomineeMobileNo, NomineeEmailID, IsPrimary, returnCode);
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


        #region UpdateCancelModeOfSep 
        [HttpPost, ActionName("UpdateCancelModeOfSep")]
        public IHttpActionResult UpdateCancelModeOfSep([FromBody]CancelReq req)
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

                var EmpCode = new SqlParameter { ParameterName = "EmpCode", Value = req.EmpCode };
                var SchemeID = new SqlParameter { ParameterName = "SchemeID", Value = req.SchemeID };
                var CancelledOptionsExerciseable = new SqlParameter { ParameterName = "CancelledOptionsExerciseable", Value = req.CancelledOptionsExerciseable };
                var CancelledOptionsUnVested = new SqlParameter { ParameterName = "CancelledOptionsUnVested", Value = req.CancelledOptionsUnVested };

                SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                returnCode.Direction = ParameterDirection.Output;

                db.Database.ExecuteSqlCommand("Proc_UpdateCancelNew @EmpCode,@SchemeID,@CancelledOptionsUnVested,@CancelledOptionsExerciseable,@Output out",
                     new SqlParameter("EmpCode", req.EmpCode),
                     new SqlParameter("SchemeID", req.SchemeID),
                     new SqlParameter("CancelledOptionsExerciseable", req.CancelledOptionsExerciseable),
                     new SqlParameter("CancelledOptionsUnVested", req.CancelledOptionsUnVested)
                , returnCode);

                //EmpCode, SchemeID, CancelledOptionsExerciseable, CancelledOptionsUnVested, returnCode);
                //@Output out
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


        #region UpdateCancelOnholdModeOfSep 
        [HttpPost, ActionName("UpdateOnholdModeOfSep")]
        public IHttpActionResult UpdateOnholdModeOfSep([FromBody]OnHoldReq req)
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

                var EmpCode = new SqlParameter { ParameterName = "EmpCode", Value = req.EmpCode };
                var SchemeID = new SqlParameter { ParameterName = "SchemeID", Value = req.SchemeID };

                var OnHold = new SqlParameter { ParameterName = "OnHold", Value = req.OnHold };
                SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                returnCode.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("Proc_UpdateOnHold @EmpCode,@SchemeID,@OnHold,@Output out", EmpCode, SchemeID, OnHold, returnCode);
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

        public IHttpActionResult UpdateOnholdModeOfSepAll([FromBody] OnHoldAllReq req)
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

                var EmpCode = new SqlParameter { ParameterName = "EmpCode", Value = req.EmpCode };

                var OnHold = new SqlParameter { ParameterName = "OnHold", Value = req.OnHold };
                SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                returnCode.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("Proc_UpdateOnHoldAll @EmpCode,@OnHold,@Output out", EmpCode, OnHold, returnCode);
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


        #region UpdateMoSepration 
        [HttpPost, ActionName("UpdateMoSepration")]
        public IHttpActionResult UpdateMoSepration([FromBody]UpdateMosReq req)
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

                var EmpCode = new SqlParameter { ParameterName = "EmpCode", Value = req.EmpCode };
                var MOSeperation = new SqlParameter { ParameterName = "MOSeperation", Value = req.MOSeperation };
                SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 200);
                returnCode.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("Proc_UpdateMoSepration @EmpCode,@MOSeperation,@Output out", EmpCode, MOSeperation, returnCode);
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

        [HttpPost]
        public IHttpActionResult GetEntitiesCostCenters([FromBody]ExecuteMOSReq req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    EntityCostCenterResponse response = new EntityCostCenterResponse();
                    response.entityList = new List<Entity>();
                    response.costCenterList = new List<CostCenter>();
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[usp_GetEntitiesCostCenters]";
                    db.Database.Connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        response.entityList =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<Entity>(reader)
                                .ToList();

                        reader.NextResult();

                        response.costCenterList =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<CostCenter>(reader)
                                .ToList();

                    }
                    db.Database.Connection.Close();

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        #region TransferMOSeparation
        [HttpPost, ActionName("ExecuteMOTransfer")]
        public IHttpActionResult ExecuteMOTransfer([FromBody] ExecuteMOS req)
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

                var EmployeeID = new SqlParameter { ParameterName = "EmployeeID", Value = req.EmployeeID };
             
                var SepartionDate = new SqlParameter { ParameterName = "SepartionDate", Value = req.SepartionDate };
              
                var ExistingEntityId = new SqlParameter { ParameterName = "ExistingEntityId", Value = (object)req.ExistingEntityId ?? DBNull.Value };
                var ExistingCostCenterId = new SqlParameter { ParameterName = "ExistingCostCenterId", Value = (object)req.ExistingCostCenterId ?? DBNull.Value };
                var NewEntityId = new SqlParameter { ParameterName = "NewEntityId", Value = (object)req.NewEntityId ?? DBNull.Value };
                var NewCostCenterId = new SqlParameter { ParameterName = "NewCostCenterId", Value = (object)req.NewCostCenterId ?? DBNull.Value };
                var PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = string.IsNullOrEmpty(req.PhoneNo) ? "" : req.PhoneNo };


                db.Database.ExecuteSqlCommand(
                                        "usp_ExecuteMOTransfer @EmployeeID,@ModeOfSeparation,@SepartionDate,@ExistingEntityId,@ExistingCostCenterId,@NewEntityId,@NewCostCenterId,@PhoneNo",
                                                    new SqlParameter("EmployeeID", ((object)req.EmployeeID) ?? DBNull.Value),
                       new SqlParameter("ModeOfSeparation", 8),
                       new SqlParameter("SepartionDate", ((object)req.SepartionDate) ?? DBNull.Value),
                       new SqlParameter("ExistingEntityId", ((object)req.ExistingEntityId) ?? DBNull.Value),
                       new SqlParameter("ExistingCostCenterId", ((object)req.ExistingCostCenterId) ?? DBNull.Value),
                       new SqlParameter("NewEntityId", ((object)req.NewEntityId) ?? DBNull.Value),
                       new SqlParameter("NewCostCenterId", ((object)req.NewCostCenterId) ?? DBNull.Value),
                       new SqlParameter("PhoneNo", ((object)req.PhoneNo) ?? DBNull.Value));

                
                ListResponse = new ListResponse()
                {
                    ID = 1,
                    ResponseData = null,
                    Message = "success"
                };
               

                return Ok(ListResponse);

            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new ListResponse());

            }
        }
        #endregion



    }
}