using ESOPLDAP;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ESOP.Helper
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]

    public class BasicActionAttribute : ActionFilterAttribute
    {
        esopdbEntities db = new esopdbEntities();
        public override void OnActionExecuted(HttpActionExecutedContext actionContext)
        {
            try
            {
                JWT jwtObj = new JWT();
                System.Net.Http.Headers.HttpRequestHeaders headers = actionContext.Request.Headers;
                string UserName = "User";

                if (headers.Contains("UserName"))
                {
                    UserName = headers.GetValues("username").First();
                }

                
                IEnumerable<string> authkeys = null;
                headers.TryGetValues("Authorization", out authkeys);


                string token = jwtObj.createRefreshToken(UserName, "000", authkeys.First());
                actionContext.Response.Content.Headers.Add("authtoken", token);
                
                
            }
            catch (Exception ex)
            {
                actionContext.Response = new HttpResponseMessage(HttpStatusCode.Forbidden);
                return;
            }
            base.OnActionExecuted(actionContext);
    }
    
        public bool isAuthorized(HttpRequestMessage requestMessage, out string token, string userName, string deviceNumber)
        {
            string authstatus = "invalid";
            JWT jwtObj = new JWT();
            token = null;
            token = jwtObj.createNewToken(userName, deviceNumber);

            try
            {
                //               int token_ = null;
                // string token_ = userName;
                IEnumerable<string> authkeys = null;
                requestMessage.Headers.TryGetValues("Authorization", out authkeys);
                //             string DeviceNumber = requestMessage.Headers.GetValues("DeviceNumber").FirstOrDefault() != null ? requestMessage.Headers.GetValues("DeviceNumber").FirstOrDefault().ToString() : "";
                if (authkeys != null)
                {
                    if (authkeys.First() != null)
                    {


                        // authstatus = jwtObj.authenticateToken(authkeys.First(), out token,userName,deviceNumber);
                        authstatus = jwtObj.authenticateToken(token, out token, userName, deviceNumber);

                        if (token != null && token != "" && authstatus == "valid")
                        {
                            /*HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
                            httpResponseMessage.Headers.Add("token", token);
                            //    var emp = db.mas_employeedetails.Where(o => o.EId == token_ && o.IsActive == true).ToList().FirstOrDefault();
                            return true;*/

                            if (db.EmployeeMasters.Where(o => o.EmpID == userName).ToList().FirstOrDefault() == null)
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                authstatus = "invalid";
                return false;
            }
        }
    }
}