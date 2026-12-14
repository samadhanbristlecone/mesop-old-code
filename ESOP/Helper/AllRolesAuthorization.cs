using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
namespace ESOP.Helper
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]

    public class AllRolesAuthorizationAttribute : AuthorizationFilterAttribute
    {
        esopdbEntities db = new esopdbEntities();
        //[start] vapt
        private readonly int[] allowedRoles;

        public AllRolesAuthorizationAttribute(int[] roles)
        {
            allowedRoles = roles;
        }


        //[end] vapt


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
                
                IEnumerable<string> authkeys = null;
                requestMessage.Headers.TryGetValues("Authorization", out authkeys);
             
                if (authkeys != null)
                {
                    if (authkeys.First() != null)
                    {
                        authstatus = jwtObj.authenticateTokenOnly(authkeys.First(), out token, userName, deviceNumber);
                       

                        // Call the stored procedure to validate the role
                        bool isValidRole = ValidateRole(allowedRoles,userName); // vapt

                        if (authstatus == "valid" && isValidRole == true) //2nd condition vapt
                        {                          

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

        /*  private bool ValidateRole(int role, string username)
          {
              // Call your stored procedure to validate the role based on the token and role parameter
              // Return true if the role is valid for the token, otherwise return false



              bool tc = db.Database.SqlQuery<bool>(
                                 "usp_IsApiallowed @RoleID,@EmpID",
                                 new SqlParameter("RoleID", role),
                                  new SqlParameter("EmpID", username)
                                 ).FirstOrDefault();
              if (tc)

              {
                  return true;
              }
              else
              {
                  return false;
              }

          } */


        private bool ValidateRole(int[] roles,string username)
        {
            try
            {
                int roleid= db.Database.SqlQuery<int>(
                                        "usp_IsApiallowed @EmpID",
                                        new SqlParameter("EmpID", username)// for sso unique id                                     
                                        ).FirstOrDefault();
               //fetch from proc above user role session or rolemapping

                // Check if the user has Role 1 or Role 3
                bool hasRole1 = roles.Contains(1);
                bool hasRole3 = roles.Contains(3);
                bool hasRole4 = roles.Contains(4);
                bool hasRole5 = roles.Contains(5);
                bool hasRole6 = roles.Contains(6);
                bool hasRole7 = roles.Contains(7);
                bool hasRole8 = roles.Contains(8);
                bool hasRole9 = roles.Contains(9);
                bool hasRole10 = roles.Contains(10);
                bool hasRole11 = roles.Contains(11);
                bool hasRole2 = roles.Contains(2);



                if (roleid == 1 && hasRole1)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 3 && hasRole3)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 4 && hasRole4)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 5 && hasRole5)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 6 && hasRole6)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 7 && hasRole7)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if ((roleid == 1 || roleid == 3 || roleid ==5) && (hasRole1 && hasRole3 && hasRole5))
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return false;
                }
                else if ((roleid == 1 || roleid == 3 || roleid ==5) || (hasRole1 || hasRole3 || hasRole5))
                {
                    // User with Role 1 or Role 3 can access APIs of Roles 8, 9, 10, 11, 2
                    bool hasAccessToOtherRoles = roles.Intersect(new[] { 8, 9, 10, 11, 2 }).Any();
                    return hasAccessToOtherRoles;
                } 

                else if (roleid == 8 && hasRole8)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 9 && hasRole9)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 10 && hasRole10)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 11 && hasRole11)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }

                else if (roleid == 2 && hasRole2)
                {
                    // User with Role 1 and Role 3 cannot access each other's APIs
                    return true;
                }


               
                else
                {
                    return false;

                }

            }
            catch (Exception)
            {
                throw;
            }

           
        }
        private DataTable CreateDataTableParameter(int[] values)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Value", typeof(int));

            foreach (int value in values)
            {
                dataTable.Rows.Add(value);
            }

            return dataTable;
        }

        #region commented vapt
        /* public override void OnAuthorization(HttpActionContext actionContext)
         {
             try
             {
                 System.Net.Http.Headers.HttpRequestHeaders headers = actionContext.Request.Headers;
                 string token = string.Empty;
                 if (headers.Contains("UserName"))
                 {
                     token = headers.GetValues("UserName").First();
                 }
                 if (token != null && token != "")
                 {
                     if (!isAuthorized((HttpRequestMessage)actionContext.Request, token, out token))
                     {
                         actionContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                         return;
                     }
                 }
                 else
                 {
                     actionContext.Response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                     return;
                 }
             }
             catch (Exception ex)
             {
                 actionContext.Response = new HttpResponseMessage(HttpStatusCode.Forbidden);
                 return;
             }
             base.OnAuthorization(actionContext);

         }
         public bool isAuthorized(HttpRequestMessage requestMessage, string tokenid, out string token)
         {
             string authstatus = "invalid";
             JWT jwtObj = new JWT();
             token = null;
             try
             {
                 string token_ = tokenid; IEnumerable<string> authkeys = null;
                 requestMessage.Headers.TryGetValues("Authorization", out authkeys);
                 if (authkeys != null)
                 {
                     if (authkeys.First() != null)
                     {
                         authstatus = jwtObj.authenticateTokenLegacy(authkeys.First().Substring(authkeys.First().LastIndexOf("Bearer ") + 7), tokenid, out token)
                         ;

                         // Call the stored procedure to validate the role
                         bool isValidRole = ValidateRole(allowedRoles); // vapt

                         if (token_ != null && token_ != "" && authstatus == "valid" && isValidRole == true )
                         {
                             if (db.EmployeeMasters.Where(o => o.EmpID == token_ && o.IsActive == true).ToList().FirstOrDefault() == null )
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

     */
        #endregion commented vapt 

    }
}