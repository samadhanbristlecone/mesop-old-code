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

    public class BasicAuthanticationAPIAttribute : AuthorizationFilterAttribute
    {
        esopdbEntities db = new esopdbEntities();
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            try
            {

                //dynamic request = JsonConvert.DeserializeObject(actionContext.Request.Content.ReadAsStringAsync().Result);
                //string u = request["UserName"];
                System.Net.Http.Headers.HttpRequestHeaders headers = actionContext.Request.Headers;
                string UserName = string.Empty;
                string TokenNo = string.Empty;
                string DeviceNumber = string.Empty;

                if (headers.Contains("UserName"))
                {
                    UserName = headers.GetValues("username").First();
                }
                //if (headers.Contains("TokenNo"))
                //{
                //    UserName = headers.GetValues("TokenNo").First();
                //}
                //if (headers.Contains("DeviceNumber"))
                //{
                //    DeviceNumber = headers.GetValues("DeviceNumber").First();
                //}
                // UserName = "";// request["UserName"]?? request["userName"]?? request["EmpId"]??"";
                // DeviceNumber = "";// request["DeviceNumber"]??"";
                string token = null;
                // string vb = actionContext.Request.Headers.Authorization.Scheme;


                if (!isAuthorized((HttpRequestMessage)actionContext.Request, out token, UserName, DeviceNumber))
                {
                    actionContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                    return;
                }
                else
                {
                    //var _response = actionContext.Request.CreateResponse(HttpStatusCode.OK, "Success");
                    //_response.Headers.Add("authtoken", token);
                    //actionContext.Response = new HttpResponseMessage(HttpStatusCode.OK);
                    //actionContext.Response.Headers.Add("authtoken", "Bearer: "+token);
                    //actionContext.Response.Content.Headers.Add("authtoken", token);
                }

            }
            catch (Exception ex)
            {
                actionContext.Response = new HttpResponseMessage(HttpStatusCode.Forbidden);
                return;
            }
            base.OnAuthorization(actionContext);

        }

        public bool isAuthorized(HttpRequestMessage requestMessage, out string token, string userName, string deviceNumber)
        {
            string authstatus = "invalid";
            JWT jwtObj = new JWT();
            token = null;
            //token = jwtObj.createNewToken(userName, deviceNumber);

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


                        authstatus = jwtObj.authenticateTokenOnly(authkeys.First(), out token, userName, deviceNumber);
                        //authstatus = jwtObj.authenticateToken(token, out token, userName, deviceNumber);

                        if (authstatus == "valid")
                        {
                            /*HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
                            httpResponseMessage.Headers.Add("token", token);
                            //    var emp = db.mas_employeedetails.Where(o => o.EId == token_ && o.IsActive == true).ToList().FirstOrDefault();
                            return true;*/


                            return true;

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