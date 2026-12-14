using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;


namespace ESOP.Controllers
{


    [BasicAuthantication]
    public class LogoutController : ApiController
    {

        esopdbEntities db = new esopdbEntities();

        public IHttpActionResult Logout([FromBody] LogoutModel logout)
        {
            //AuthenticationManager.SignOut();
            //return Ok();
            bool result = false;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    /* for tsting
                    var req = Request;
                    IEnumerable<string> authkeys = null;
                    req.Headers.TryGetValues("Authorization", out authkeys);
                    string json = Jose.JWT.Decode(authkeys.First().Remove(0, 7), Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]));
                    byte[] bytes = Convert.FromBase64String(json);
                    Payload payload = JsonConvert.DeserializeObject<Payload>(Encoding.UTF8.GetString(bytes)); */

                    //FormsAuthentication.SignOut();
                    //  result = ExpireToken(logout.Username, payload.device);  for tsting
                    result = ExpireToken(logout.Username);
                    if (result == true)
                    {
                        return Ok();
                    }

                    else
                    {
                        return Unauthorized();
                    }
                    // AuthenticationManager.Unregister();
                    //HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    //return new ObjectResult("Success");

                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
            //    HttpResponseMessage logoutResponse = client.PostAsync("/api/values/logout", null).Result;

            //    string logoutResult = logoutResponse.Content.
            //ReadAsStringAsync().Result;

            //    logoutResult = JsonConvert.
            //DeserializeObject<string>(logoutResult);

            //    ViewData["message"] = logoutResult;

            //    return View();

        }

        //  public bool ExpireToken(string empid, string device) for tsting
        public bool ExpireToken(string empid)
        {
            //EmployeeMaster login = db.EmployeeMasters.Where(r => r.LoginID == empid)
            //.ToList().FirstOrDefault();
            //if (login != null)
            //{



            LogoutModel response = db.Database.SqlQuery<LogoutModel>("sp_updatessoid @TokenId, @DeviceId",
                 new SqlParameter("TokenId", empid),
                 new SqlParameter("DeviceID", null ?? (object)DBNull.Value)).FirstOrDefault();

            db.Database.ExecuteSqlCommand(
                                           "Submitusercount @TokenNumber, @AuthToken, @Version, @Manufacturer, @Platform, @Mode,@Model,@OS,@OSVersion, @Browser,@BrowserVersion",
                                                       new SqlParameter("@TokenNumber", empid),
                                                       new SqlParameter("@AuthToken", null ?? (object)DBNull.Value),
                                                       new SqlParameter("@Version",null ?? (object)DBNull.Value),
                                                       new SqlParameter("@Manufacturer", null ?? (object)DBNull.Value),
                                                       new SqlParameter("@Platform", null ?? (object)DBNull.Value),
                                                       new SqlParameter("@Mode", "0" ?? (object)DBNull.Value),
                                                       new SqlParameter("@Model", null ?? (object)DBNull.Value),
                                                       new SqlParameter("@OS", null ?? (object)DBNull.Value),
                                                       new SqlParameter("@OSVersion", null ?? (object)DBNull.Value),
                                                       new SqlParameter("@Browser", null ?? (object)DBNull.Value),
                                                       new SqlParameter("@BrowserVersion", null ?? (object)DBNull.Value)


                                                       );


            if (response != null)
            {
                if (response.Message == "1")
                {
                    return true;
                }

                else
                {
                    return false;
                }
            }
            //else
            //{
            //    return false;
            //}

            //  }
            else
            {
                return false;
            }
        }


    }

    public class LogoutModel
    {
        public string Username { get; set; }
        public string Message { get; set; }


    }
}
