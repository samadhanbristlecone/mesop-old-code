using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Linq;
using System.Net;
using static ESOP.Helper.JWT;
using System.Dynamic;
using System.Collections;
using System.Data.Entity.Infrastructure;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using System.Data;
using System.Data.Common;

namespace ESOP.Controllers
{
   
    public class HomeController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("GetMaintenanceStatus")]
        [HttpPost]
        public IHttpActionResult GetMaintenanceStatus()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    MaintenanceStatusResponse response = new MaintenanceStatusResponse();
                    response = db.Database.SqlQuery<MaintenanceStatusResponse>("usp_GetMaintenanceStatus"
                             ).FirstOrDefault();

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }


            }

        }

        [ActionName("GetScreenMaster")]
        [HttpPost]
        public IHttpActionResult GetScreenMaster()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ScreenMaster> response = new List<ScreenMaster>();
                    response = db.Database.SqlQuery<ScreenMaster>("GetScreenMaster").ToList();

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }


            }

        }

        [ActionName("SubmitScreenCount")]
        [HttpPost]
        public IHttpActionResult SubmitScreenCount(ScreenMaster sm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ScreenMaster> das = new List<ScreenMaster>();
                    das = db.Database.SqlQuery<ScreenMaster>("SubmitScreenCount @roleId, @screenname, @TokenNumber",
                          new SqlParameter("@roleId",  sm.roleId ?? (object)DBNull.Value),
                          new SqlParameter("@screenname", sm.screenname ?? (object)DBNull.Value),
                           new SqlParameter("@TokenNumber", sm.TokenNumber ?? (object)DBNull.Value)
                          ).ToList();

                    return Ok("Success");
                }
                catch (Exception ex) 
                {
                    return InternalServerError(ex);
                }

            }
        }


        [ActionName("GetFYEndStatus")]
        [HttpPost]
        public IHttpActionResult GetFYEndStatus()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    FYEndWindowClosureResponse response = new FYEndWindowClosureResponse();
                    response = db.Database.SqlQuery<FYEndWindowClosureResponse>("usp_GetFYEndWindowClosureStatus"
                             ).FirstOrDefault();

                    return Ok(response);
                }
                catch (Exception)
                {
                    return InternalServerError();
                }


            }

        }
    }
}
