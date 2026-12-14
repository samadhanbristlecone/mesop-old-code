using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOPExtension.Models.EsopExtensionModel;
using ESOPExtension.Helper;
using System.Web.Http.Cors;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using System.Globalization;
using System.Data.SqlTypes;
using System.Net.Http.Headers;
using System.Data.SqlClient;

namespace ESOPExtension.Controllers
{
    public class EsopAuthController : ApiController
    {
        Entities db = new Entities();
        [EsopAuthorization]
        [ActionName("CheckUserAuth")]
        [EnableCors(origins: "*", headers: "*", methods: "*", exposedHeaders: "*")]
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
