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
//using Microsoft.AspNet.Identity.Owin;
//using Microsoft.Owin.Security;

namespace ESOP.Controllers
{
    public class Response
    {
        public string Message { get; set; }
    }

    [RoutePrefix("api/Account")]    
    public class AccountController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("ByPassLogin")]
        [HttpPost]
        public IHttpActionResult ByPassLogin([FromBody]iLDAP m)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                //string authtoken = null;
                UserDetails userDetails = new UserDetails();
                string Usernm = string.Empty;
                Usernm = passwordEncryptDecrypt.DecryptStringAES(m.Username);
                var inv = db.EmployeeMasters.Where(x => x.EmpID == Usernm).SingleOrDefault();
                if (passwordEncryptDecrypt.DecryptStringAES(m.Password) == "pass@123")
                {

                    List<UserDetails> uds = new List<UserDetails>();
                    uds = db.Database.SqlQuery<UserDetails>(
                                "sp_getUserDetails @TokenId",
                                new SqlParameter("TokenId", Usernm)
                                ).ToList();
                    if (uds != null)
                    {
                        if (uds.Count > 0)
                        {
                            DateTime startTime = Convert.ToDateTime(inv.ModifiedDate);
                            DateTime endTime = DateTime.Now;
                            TimeSpan cantlogin = TimeSpan.FromMinutes(15);
                            if (endTime.Subtract(startTime) <= cantlogin && inv.IsLocked == '1')
                            {
                                TimeSpan ts = (cantlogin.Subtract(endTime.Subtract(startTime)));
                                userDetails.Message = "Your account has been locked due to multiple wrong attempts! Please try again after " + ts.ToString("mm\\:ss") + " minutes.";
                            }
                            else
                            {
                                inv.IsLocked = 0;
                                inv.AttemptCount = 0;
                                db.SaveChanges();
                                userDetails = uds[0];
                                List<iGetRole> rs = new List<iGetRole>();
                                rs = db.Database.SqlQuery<iGetRole>(
                                            "sp_getUserRoles @TokenId",
                                            new SqlParameter("TokenId", Usernm)
                                            ).ToList();
                                if (rs != null)
                                {
                                    userDetails.GetRole = rs;
                                }
                                userDetails.isSuccessful = true;
                                //JWT jwtObj = new JWT();
                                //authtoken = jwtObj.createToken(m.Username, m.DeviceNumber);
                            }




                        }
                    }
                }
                else
                {



                    if (inv != null)
                    {
                        if (inv.AttemptCount == 4)
                        {
                            inv.IsLocked = 1;
                            inv.ModifiedDate = DateTime.Now;
                            var count = inv.AttemptCount + 1;
                            inv.AttemptCount = count;
                            db.SaveChanges();
                            userDetails.Message = "Your account is LOCKED. Please try after 15 minutes!";
                        }
                        else if (inv.AttemptCount > 4)
                        {
                            DateTime startTime = Convert.ToDateTime(inv.ModifiedDate);
                            DateTime endTime = DateTime.Now;
                            TimeSpan cantlogin = TimeSpan.FromMinutes(15);
                            if (endTime.Subtract(startTime) <= cantlogin)
                            {
                                TimeSpan ts = (cantlogin.Subtract(endTime.Subtract(startTime)));
                                userDetails.Message = "Your account has been locked due to multiple wrong attempts! Please try again after " + ts.ToString("mm\\:ss") + " minutes.";
                            }
                            else
                            {
                                inv.IsLocked = 0;
                                inv.AttemptCount = 1;
                                db.SaveChanges();
                                var at = Convert.ToInt16(5 - Convert.ToInt16(inv.AttemptCount));
                                userDetails.Message = "Invalid Credentials! " + at + " attempts left until account is LOCKED.";
                            }




                        }
                        else
                        {
                            var count = 0;
                            if (inv.AttemptCount == null)
                            { inv.AttemptCount = 0; }
                            else
                            {
                                count = Convert.ToInt16(inv.AttemptCount + 1);
                                inv.AttemptCount = count;
                            }
                            var at = Convert.ToInt16(5 - count);
                            inv.ModifiedDate = DateTime.Now;
                            db.SaveChanges();
                            userDetails.Message = "Invalid Credentials! " + at + " attempts left until account is LOCKED.";
                            userDetails.isSuccessful = false;
                        }
                    }
                }
                //userDetails.isSuccessful = false;



                // var _response = Request.CreateResponse(HttpStatusCode.OK, userDetails);
                //Action<HttpResponseMessage> response = respMsg;
                // response(_response);
                return Ok(userDetails);
            }
        }

        [ActionName("LDAPTest")]
        [HttpPost]
        public IHttpActionResult LDAPTest([FromBody]LDAP m)
        {
            string t = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    Response authResponse = new Response();
                    HttpClient client = new HttpClient();
                    client.BaseAddress = new Uri("http://104.211.76.95:5000/LDAP/api/LDAP/");
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var postTask = client.PostAsJsonAsync("LDAPTest", m);
                    postTask.Wait();
                    var result = postTask.Result;

                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<Response>();
                        readTask.Wait();
                        authResponse = readTask.Result;
                    }


                    //DirectoryEntry entry = new DirectoryEntry("LDAP://10.175.10.134:389", "bhatkande.vaibhav@mahindra.com", "M@y@2019");//may@2019

                    //    var obj = entry.NativeObject;
                    //    t = "ok";
                    //    DirectorySearcher search = new DirectorySearcher(entry);
                    t = authResponse.Message;
                }
                catch (Exception ex)
                {
                    t = "error - " + ex.ToString();
                }
                return Ok(t);
            }
        }


    }
}
