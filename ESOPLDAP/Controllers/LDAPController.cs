using ESOP.Helper;
using ESOPLDAP.Helper;
using ESOPLDAP.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static MMFSEConnectWebApi.Models.Helper;

namespace ESOPLDAP.Controllers
{

    public class LDAP
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string DeviceNumber { get; set; }
    }

    public class SSO
    {
        public string Username { get; set; }

        public string Version { get; set; }

        public string Browser { get; set; }

        public string Platform { get; set; }

        public string manufacturer { get; set; }

        public string model { get; set; }

        public string operatingSystem { get; set; }

        public string osVersion { get; set; }

        public string BrowserVersion { get; set; }
    }

    public class Response
    {
        public bool IsAuthenticated { get; set; }
    }

   
    public class LDAPController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("LDAPAuthOld")]
        [HttpPost]
        public IHttpActionResult LDAPAuthOld([FromBody]LDAP m)
        {
            //string t = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                UserDetails userDetails = new UserDetails();
                UserDetails logindetails = new UserDetails();
                string authtoken = null;


                string IsLive = ConfigurationManager.AppSettings["IsLive_MnM"];
                m.Username = passwordEncryptDecrypt.DecryptStringAES(m.Username);
                m.Password = passwordEncryptDecrypt.DecryptStringAES(m.Password);
                var inv = db.EmployeeMasters.Where(x => x.EmpID == m.Username).SingleOrDefault();
                if (IsLive == "Yes")
                {
                    try
                    {
                        //m.Username =m.Username;
                        //m.Password = m.Password;

                        //m.Username = passwordEncryptDecrypt.DecryptStringAES(m.Username);
                        //m.Password = passwordEncryptDecrypt.DecryptStringAES(m.Password);
                        //var inv = db.EmployeeMasters.Where(x => x.EmpID == m.Username).SingleOrDefault();

                    }
                    catch (Exception ex)
                    {
                        userDetails.Message = "Authentication failed";
                        userDetails.ErrorMsg = ex.Message + " : " + ex.InnerException;
                    }
                }
                List<UserDetails> getDefaultloginUsers = new List<UserDetails>();
                getDefaultloginUsers = db.Database.SqlQuery<UserDetails>(
                            "sp_get_DefaultLoginDetails @TokenId,@Password",
                            new SqlParameter("TokenId", m.Username),
                            new SqlParameter("Password", m.Password)

                            ).ToList();

                if (getDefaultloginUsers.Count > 0)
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
                        logindetails = getDefaultloginUsers[0];
                        inv.IsLocked = 0;
                        inv.AttemptCount = 0;
                        db.SaveChanges();
                        List<GetRole> rs = new List<GetRole>();
                        rs = db.Database.SqlQuery<GetRole>(
                                    "sp_getDefaultUserRoles @TokenId",
                                    new SqlParameter("TokenId", m.Username)
                                    ).ToList();
                        if (rs != null)
                        {
                            logindetails.GetRole = rs;
                        }
                        logindetails.isSuccessful = true;
                        logindetails.SuccessMessage = "Success";
                        logindetails.Message = "Success";
                        JWT jwtObj = new JWT();

                        authtoken = jwtObj.createToken(m.Username, "000");

                        //return Ok(logindetails);
                        var _response1 = Request.CreateResponse(HttpStatusCode.OK, logindetails);
                        Action<HttpResponseMessage> response2 = respMsg;
                        response2(_response1);
                        return new CustomResult(Content(HttpStatusCode.OK, logindetails), response2, authtoken);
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
                            userDetails.Message = "Your account is LOCKED. Please try after 15 minutes!";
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
                        }
                    }
                }

                DirectoryEntry entry = new DirectoryEntry("LDAP://10.2.156.35:389", m.Username, m.Password);//
                try
                {
                    var obj = entry.NativeObject;

                    DirectorySearcher search = new DirectorySearcher(entry);
                    search.Filter = "(SAMAccountName=" + m.Username + ")";
                    SearchResult result = search.FindOne();
                    if (result == null)
                    {
                        userDetails.isSuccessful = false;
                    }
                    else
                    {
                        List<UserDetails> uds = new List<UserDetails>();
                        uds = db.Database.SqlQuery<UserDetails>(
                                    "sp_getUserDetails @TokenId",
                                    new SqlParameter("TokenId", m.Username)
                                    ).ToList();
                        if (uds != null)
                        {
                            if (uds.Count > 0)
                            {
                                userDetails = uds[0];
                                List<GetRole> rs = new List<GetRole>();
                                rs = db.Database.SqlQuery<GetRole>(
                                            "sp_getUserRoles @TokenId",
                                            new SqlParameter("TokenId", m.Username)
                                            ).ToList();
                                if (rs != null)
                                {
                                    userDetails.GetRole = rs;
                                }
                                userDetails.isSuccessful = true;
                                JWT jwtObj = new JWT();
                                authtoken = jwtObj.createToken(m.Username, m.DeviceNumber);

                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    userDetails.isSuccessful = false;
                    userDetails.Message = ex.Message + " : " + ex.InnerException;
                    userDetails.ErrorMsg = ex.Message + " : " + ex.InnerException;
                }
                // return Ok(userDetails);
                var _response = Request.CreateResponse(HttpStatusCode.OK, userDetails);
                Action<HttpResponseMessage> response = respMsg;
                response(_response);
                return new CustomResult(Content(HttpStatusCode.OK, userDetails), response, authtoken);

            }
        }

        [ActionName("LDAPAuth")]
        [HttpPost]
        public IHttpActionResult LDAPAuth([FromBody]LDAP m)
        {
            //string t = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                UserDetails userDetails = new UserDetails();
                UserDetails logindetails = new UserDetails();
                string authtoken = null;

                m.Username = passwordEncryptDecrypt.DecryptStringAES(m.Username);
                m.Password = passwordEncryptDecrypt.DecryptStringAES(m.Password);


                var inv = db.EmployeeMasters.Where(x => x.EmpID == m.Username && x.IsActive == true && x.IsM_MEmployee == true).SingleOrDefault();
                if (inv == null)
                {
                    userDetails.Message = "User does not exist";
                    userDetails.isSuccessful = false;
                    return Ok(userDetails);
                }
                DateTime startTime = Convert.ToDateTime(inv.ModifiedDate);
                DateTime endTime = DateTime.Now;
                TimeSpan cantlogin = TimeSpan.FromMinutes(15);
                if (endTime.Subtract(startTime) <= cantlogin && inv.IsLocked == '1')
                {
                    TimeSpan ts = (cantlogin.Subtract(endTime.Subtract(startTime)));
                    userDetails.Message = "Your account has been locked due to multiple wrong attempts! Please try again after " + ts.ToString("mm\\:ss") + " minutes.";
                    userDetails.isSuccessful = false;
                    return Ok(userDetails);
                }


                UserDetails getDefaultloginUsers = new UserDetails();
                getDefaultloginUsers = db.Database.SqlQuery<UserDetails>(
                            "sp_get_DefaultLoginDetailsNew @TokenId,@Password",
                            new SqlParameter("TokenId", m.Username),
                            new SqlParameter("Password", m.Password)

                            ).FirstOrDefault();

                if (getDefaultloginUsers != null)
                {
                    if (getDefaultloginUsers.IsDefault == true)
                    {
                        inv.IsLocked = 0;
                        inv.AttemptCount = 0;
                        db.SaveChanges();
                        logindetails = getDefaultloginUsers;
                        List<GetRole> rs = new List<GetRole>();
                        rs = db.Database.SqlQuery<GetRole>(
                                    "sp_getDefaultUserRoles @TokenId",
                                    new SqlParameter("TokenId", m.Username)
                                    ).ToList();
                        if (rs != null)
                        {
                            logindetails.GetRole = rs;
                        }
                        logindetails.isSuccessful = true;
                        logindetails.SuccessMessage = "Success";
                        logindetails.Message = "Success";
                        JWT jwtObj = new JWT();

                        authtoken = jwtObj.createToken(m.Username, "000");

                        //return Ok(logindetails);
                        var _response1 = Request.CreateResponse(HttpStatusCode.OK, logindetails);
                        Action<HttpResponseMessage> response2 = respMsg;
                        response2(_response1);
                        return new CustomResult(Content(HttpStatusCode.OK, logindetails), response2, authtoken);
                    }
                    else
                    {
                        DirectoryEntry entry = new DirectoryEntry("LDAP://10.2.156.35:389", m.Username, m.Password);//
                        try
                        {
                            var obj = entry.NativeObject;

                            DirectorySearcher search = new DirectorySearcher(entry);
                            search.Filter = "(SAMAccountName=" + m.Username + ")";
                            SearchResult result = search.FindOne();
                            if (result == null)
                            {

                                userDetails.isSuccessful = false;
                                if (inv != null)
                                {
                                    if (inv.AttemptCount == 4)
                                    {
                                        inv.IsLocked = 1;
                                        inv.ModifiedDate = DateTime.Now;
                                        var count = inv.AttemptCount + 1;
                                        inv.AttemptCount = count;
                                        db.SaveChanges();
                                        userDetails.Message = "Your account is LOCKED. Please try after 15 minutes!";
                                    }
                                    else if (inv.AttemptCount > 4)
                                    {
                                        DateTime startTime_ = Convert.ToDateTime(inv.ModifiedDate);
                                        DateTime endTime_ = DateTime.Now;
                                        TimeSpan cantlogin_ = TimeSpan.FromMinutes(15);
                                        if (endTime_.Subtract(startTime_) <= cantlogin_)
                                        {
                                            TimeSpan ts = (cantlogin_.Subtract(endTime_.Subtract(startTime_)));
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
                                    }
                                }
                            }
                            else
                            {
                                List<UserDetails> uds = new List<UserDetails>();
                                uds = db.Database.SqlQuery<UserDetails>(
                                            "sp_getUserDetails @TokenId",
                                            new SqlParameter("TokenId", m.Username)
                                            ).ToList();
                                if (uds != null)
                                {
                                    if (uds.Count > 0)
                                    {
                                        inv.IsLocked = 0;
                                        inv.AttemptCount = 0;
                                        db.SaveChanges();
                                        userDetails = uds[0];
                                        List<GetRole> rs = new List<GetRole>();
                                        rs = db.Database.SqlQuery<GetRole>(
                                                    "sp_getUserRoles @TokenId",
                                                    new SqlParameter("TokenId", m.Username)
                                                    ).ToList();
                                        if (rs != null)
                                        {
                                            userDetails.GetRole = rs;
                                        }
                                        userDetails.isSuccessful = true;
                                        JWT jwtObj = new JWT();
                                        authtoken = jwtObj.createToken(m.Username, m.DeviceNumber);

                                    }
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            userDetails.isSuccessful = false;
                            userDetails.Message = ex.Message + " : " + ex.InnerException;
                            userDetails.ErrorMsg = ex.Message + " : " + ex.InnerException;
                            if (inv != null)
                            {
                                if (inv.AttemptCount == 4)
                                {
                                    inv.IsLocked = 1;
                                    inv.ModifiedDate = DateTime.Now;
                                    var count = inv.AttemptCount + 1;
                                    inv.AttemptCount = count;
                                    db.SaveChanges();
                                    userDetails.Message = "Your account is LOCKED. Please try after 15 minutes!";
                                }
                                else if (inv.AttemptCount > 4)
                                {
                                    DateTime startTime_ = Convert.ToDateTime(inv.ModifiedDate);
                                    DateTime endTime_ = DateTime.Now;
                                    TimeSpan cantlogin_ = TimeSpan.FromMinutes(15);
                                    if (endTime_.Subtract(startTime_) <= cantlogin_)
                                    {
                                        TimeSpan ts = (cantlogin_.Subtract(endTime_.Subtract(startTime_)));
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
                                }
                            }
                        }
                    }


                }
                else
                {
                    userDetails.isSuccessful = false;
                    if (inv != null)
                    {
                        if (inv.AttemptCount == 4)
                        {
                            inv.IsLocked = 1;
                            inv.ModifiedDate = DateTime.Now;
                            var count = inv.AttemptCount + 1;
                            inv.AttemptCount = count;
                            db.SaveChanges();
                            userDetails.Message = "Your account is LOCKED. Please try after 15 minutes!";
                        }
                        else if (inv.AttemptCount > 4)
                        {
                            DateTime startTime_ = Convert.ToDateTime(inv.ModifiedDate);
                            DateTime endTime_ = DateTime.Now;
                            TimeSpan cantlogin_ = TimeSpan.FromMinutes(15);
                            if (endTime_.Subtract(startTime_) <= cantlogin_)
                            {
                                TimeSpan ts = (cantlogin_.Subtract(endTime_.Subtract(startTime_)));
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
                        }
                    }
                }


                // return Ok(userDetails);
                var _response = Request.CreateResponse(HttpStatusCode.OK, userDetails);
                Action<HttpResponseMessage> response = respMsg;
                response(_response);
                return new CustomResult(Content(HttpStatusCode.OK, userDetails), response, authtoken);

            }
        }

        [ActionName("SSOAuth")]
        [HttpPost]
        public IHttpActionResult SSOAuth([FromBody]SSO m)
        {
            //string t = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                UserDetails userDetails = new UserDetails();
                try
                {
                    UserDetails logindetails = new UserDetails();
                    string authtoken = null;

                    m.Username = passwordEncryptDecrypt.DecryptStringAES(m.Username);
                    //m.Password = passwordEncryptDecrypt.DecryptStringAES(m.Password);


                    var inv = db.EmployeeMasters.Where(x => x.EmpID == m.Username && x.IsActive == true && x.IsM_MEmployee == true).SingleOrDefault();
                    if (inv == null)
                    {
                        userDetails.Message = "User does not exist";
                        userDetails.isSuccessful = false;
                        return Ok(userDetails);
                    }
                    //DateTime startTime = Convert.ToDateTime(inv.ModifiedDate);
                    //DateTime endTime = DateTime.Now;
                    //TimeSpan cantlogin = TimeSpan.FromMinutes(15);
                    //if (endTime.Subtract(startTime) <= cantlogin && inv.IsLocked == '1')
                    //{
                    //    TimeSpan ts = (cantlogin.Subtract(endTime.Subtract(startTime)));
                    //    userDetails.Message = "Your account has been locked due to multiple wrong attempts! Please try again after " + ts.ToString("mm\\:ss") + " minutes.";
                    //    userDetails.isSuccessful = false;
                    //    return Ok(userDetails);
                    //}


                    UserDetails getDefaultloginUsers = new UserDetails();
                    getDefaultloginUsers = db.Database.SqlQuery<UserDetails>(
                                "sp_get_SSOLoginDetails @TokenId",
                                new SqlParameter("TokenId", m.Username)

                                ).FirstOrDefault();

                    if (getDefaultloginUsers != null)
                    {

                        inv.IsLocked = 0;
                        inv.AttemptCount = 0;
                        db.SaveChanges();
                        logindetails = getDefaultloginUsers;
                        List<GetRole> rs = new List<GetRole>();
                        rs = db.Database.SqlQuery<GetRole>(
                                    "sp_getDefaultUserRoles @TokenId",
                                    new SqlParameter("TokenId", m.Username)
                                    ).ToList();
                        if (rs != null)
                        {
                            logindetails.GetRole = rs;
                        }
                        logindetails.isSuccessful = true;
                        logindetails.SuccessMessage = "Success";
                        logindetails.Message = "Success";
                        JWT jwtObj = new JWT();

                        authtoken = jwtObj.createToken(m.Username, "000");

                        // [start] role based auth

                        db.Database.ExecuteSqlCommand(
                                             "uspsubmitrolesession @EmpID,@RoleID,@SessionID",
                                                         new SqlParameter("@EmpID", m.Username),
                                                         new SqlParameter("@RoleID", rs[0].RoleId ),
                                                           new SqlParameter("@SessionID", authtoken ?? (object)DBNull.Value));


                      //[end] role based auth


                      //[START] Analytics

                      var guid = Convert.ToString(Guid.NewGuid());



                        db.Database.ExecuteSqlCommand(
                                               "SubmitUserCount @TokenNumber, @AuthToken, @Version, @Manufacturer, @Platform, @Mode,@Model,@OS,@OSVersion, @Browser,@BrowserVersion",
                                                           new SqlParameter("@TokenNumber", m.Username),
                                                           new SqlParameter("@AuthToken", guid ?? (object)DBNull.Value),
                                                           new SqlParameter("@Version", m.Version ?? (object)DBNull.Value),
                                                           new SqlParameter("@Manufacturer", m.manufacturer ?? (object)DBNull.Value),
                                                           new SqlParameter("@Platform", m.Platform ?? (object)DBNull.Value),
                                                           new SqlParameter("@Mode", "1" ?? (object)DBNull.Value),                                                           
                                                           new SqlParameter("@Model", m.model ?? (object)DBNull.Value),
                                                           new SqlParameter("@OS", m.operatingSystem ?? (object)DBNull.Value),
                                                           new SqlParameter("@OSVersion", m.osVersion ?? (object)DBNull.Value),
                                                           new SqlParameter("@Browser", m.Browser ?? (object)DBNull.Value),
                                                           new SqlParameter("@BrowserVersion", m.BrowserVersion ?? (object)DBNull.Value)
                                                           );

                        //[END] Analytics


                        //return Ok(logindetails);
                        var _response1 = Request.CreateResponse(HttpStatusCode.OK, logindetails);
                        Action<HttpResponseMessage> response2 = respMsg;
                        response2(_response1);
                        return new CustomResult(Content(HttpStatusCode.OK, logindetails), response2, authtoken );



                    }
                    else
                    {
                        userDetails.Message = "User does not exist";
                        userDetails.isSuccessful = false;
                        return Ok(userDetails);
                    }



                }
                catch (Exception ex)
                {
                    userDetails.Message = "Invalid Request";
                    userDetails.isSuccessful = false;
                    return Ok(userDetails);
                }

            }
        }

        void respMsg(HttpResponseMessage i)
        {
            Console.WriteLine(i);
        }
    }
}
