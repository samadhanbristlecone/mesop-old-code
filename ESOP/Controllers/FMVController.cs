using ESOP.Helper;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.FMVBindingModel;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class FMVController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("GetNSEBSE")]
        [HttpPost]
        public IHttpActionResult GetNSEBSE([FromBody]GetFMVD getFMV)
        {
            ValueForFMVR responseFMV = new ValueForFMVR();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                ValueForNSEBSE lst = new ValueForNSEBSE();
                lst = db.Database.SqlQuery<ValueForNSEBSE>("usp_getNSEBSE").ToList().FirstOrDefault();
                if (lst != null)
                { }
                return Ok(lst);


            }

        }

        [ActionName("InsertFMV")]
        [HttpPost]
        public IHttpActionResult InsertFMV([FromBody]ValueForFMV fmv)
        {

            FMVresponse res = new FMVresponse();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }
            else
            { 
               // FMVDetail fmvD  = new FMVDetail();
                //fmvD.OpeningPrice = fmv.OpeningPrice; 
                //fmvD.ClosingPrice = fmv.ClosingPrice;
               // fmvD.FMV = ((fmv.OpeningPrice) + (fmv.ClosingPrice)) / 2;
                //fmvD.CreatedBy = fmv.CreatedBy;
                //fmvD.CreatedDate = DateTime.Now;
                //fmvD.ModifiedBy = 1;
                //fmvD.ModifiedDate = DateTime.Now; 
                //fmvD.Type = fmv.type;
                //fmvD.IsActive = true;
                //db.FMVDetails.Add(fmvD);
                //db.SaveChanges();
                decimal? fmv_cal = ((fmv.OpeningPrice) + (fmv.ClosingPrice)) / 2;

                db.Database.SqlQuery<ValueForFMV>("USP_Insert_FMVDetails @OpeningPrice,@ClosingPrice,@FMV,@CreatedBy,@Type,@FMVDate",
                            new SqlParameter("OpeningPrice", Convert.ToDecimal(fmv.OpeningPrice)),
                            new SqlParameter("ClosingPrice", Convert.ToDecimal(fmv.ClosingPrice)),
                            new SqlParameter("FMV", Convert.ToDecimal(fmv_cal)),
                            new SqlParameter("CreatedBy", fmv.CreatedBy), 
                            new SqlParameter("Type", fmv.type),
                            new SqlParameter("FMVDate", fmv.FMVDate)
                             ).ToList();

                //Insert Notification
                var ni = "Today's FMV: " + Convert.ToDecimal(fmv_cal) + "!!";

                notify(ni, "FMV", Convert.ToDateTime(fmv.FMVDate), 0, 0, true, false);

                res.FMV = fmv_cal;
                res.message = "Success";
                return Ok(res);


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

        [ActionName("GetFMV")]
        [HttpPost]
        public IHttpActionResult GetFMV([FromBody]GetFMVD getFMV)
        {
            ValueForFMVR responseFMV = new ValueForFMVR();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<ValueForFMVR> lst = new List<ValueForFMVR>();
                lst= db.Database.SqlQuery<ValueForFMVR>("usp_getFMVForDashborad").ToList();
                if(lst !=null)
                {
                    if(lst.Count>0)
                    {
                        responseFMV = lst[0];
                        responseFMV.type = "NSE";
                    }
                }
                //Shannan new FMV logic
                //var gFMV = db.FMVDetails.Where(a => DbFunctions.TruncateTime(a.CreatedDate) == DbFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();
                //if(gFMV!= null)
                //    {

                //    responseFMV.OpeningPrice = gFMV.OpeningPrice;
                //    responseFMV.ClosingPrice = gFMV.ClosingPrice;
                //    responseFMV.FMV = gFMV.FMV;
                //    responseFMV.type = gFMV.Type;
                //    responseFMV.FMVDate = gFMV.FMVDate;


                //}



                return Ok(responseFMV);
            }

        }

        [HttpPost, ActionName("GetAllFmvList")]
        public IHttpActionResult GetAllFmvList([FromBody] GetFMVData getFMV)
        {
            var ListResponse = new ListResponse();
            try
            {
                var Data = db.Database.SqlQuery<GetAllFmvList>("USP_Get_GetAllFmvDetails @StartDate, @EndDate",
            new SqlParameter("StartDate", getFMV.StartDate),
            new SqlParameter("EndDate", getFMV.EndDate)
            ).ToList();

                if (Data != null && Data.Count > 0)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = Data,
                        Count = Data.Count(),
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
                        Count = Data.Count(),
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
    }
}