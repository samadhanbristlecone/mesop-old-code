using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Http;
using static IPOINTS.Models.TeamModel;

namespace ESOP.Controllers
{
    public class TeamController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        #region GetLeaderBoard

        [HttpPost, ActionName("GetLeaderBoard")]
        public IHttpActionResult GetLeaderBoard()
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetLeaderBoardResp>("USP_GET_LeaderBoard").ToList();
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
        [HttpPost, ActionName("GetTeamDashboardCount")]
        public IHttpActionResult GetTeamDashboardCount([FromBody]GetTeamDashboardCountReq req)
        {
            var ListResponse = new ListResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    ListResponse = new ListResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new ListResponse());

                }

                var Result = db.Database.SqlQuery<GetTeamDashboardCountResp>("GetWMTLDashboardCount  @EmpID",
                    new SqlParameter("EmpID", req.EmpTokenNo)).ToList();   //USP_GET_TeamDashboardCounts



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

        #region GetIdeas
        [HttpPost, ActionName("GetTeamleadIdeas")]
        public IHttpActionResult GetTeamleadIdeas([FromBody]GetTeamleadIdeasReq req)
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
 
                
                var Result = db.Database.SqlQuery<GetTeamleadIdeasResp>("USP_GET_TeamleadIDEA @EmpTokenNo",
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


    }
}