using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class CheckLastRoleController : ApiController
    {
        [HttpPost]
        [ActionName("GetLastRole")]
        public HttpResponseMessage GetLastRole(InputRequestRole request)
        {
            try
            {
                List<CheckLastRole> response = new List<CheckLastRole>();
                using (esopdbEntities db = new esopdbEntities())
                {
                    response = db.Database.SqlQuery<CheckLastRole>("USP_GetLastUpdateRole  @EmpID",
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value)
                                       ).ToList();
                }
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

        [HttpPost]
        [ActionName("UpdateRole")]
        public HttpResponseMessage UpdateRole(InputRequestRole request)
        {
            try
            {
                List<CheckLastRole> response = new List<CheckLastRole>();
                using (esopdbEntities db = new esopdbEntities())
                {
                    response = db.Database.SqlQuery<CheckLastRole>("USP_UpdateLastRole  @EmpID, @RoleId",
                                       new SqlParameter("EmpID", ((object)request.EmpId) ?? DBNull.Value),
                                       new SqlParameter("RoleId", ((object)request.RoleId) ?? DBNull.Value)
                                       ).ToList();
                }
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
}
