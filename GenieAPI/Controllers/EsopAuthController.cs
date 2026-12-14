using GenieAPI.Helper;
using Microsoft.AspNetCore.Cors;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static GenieAPI.Models.ESOPExtension;

namespace GenieAPI.Controllers
{
    public class EsopAuthController : ApiController
    {
        GenieEntities db = new GenieEntities();
        [EsopAuthorization]
        [ActionName("CheckUserAuth")]
        //[EnableCors(origins: "*", headers: "*", methods: "*", exposedHeaders: "*")]
        [HttpPost]
        public IHttpActionResult CheckUserAuth([FromBody] EsopAuthReq request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                { 
                    
                    List<EsopAuthResponse> response = db.Database.SqlQuery<EsopAuthResponse>("getesopuser @TokenNumber",
                    new SqlParameter("TokenNumber", request.TokenNumber)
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
