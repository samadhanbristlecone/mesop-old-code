using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System.IO;
using System.Data;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class LoginController : ApiController
    {
        private const string LocalLoginProvider = "Local";
        private ApplicationUserManager _userManager;
        esopdbEntities db = new esopdbEntities();

        public LoginController()
        {
            return;
        }

        public LoginController(ApplicationUserManager userManager,
            ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
        {
            UserManager = userManager;
            AccessTokenFormat = accessTokenFormat;
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        public ISecureDataFormat<AuthenticationTicket> AccessTokenFormat { get; private set; }

        // GET api/Account/UserInfo
        [HostAuthentication(DefaultAuthenticationTypes.ExternalBearer)]
        [Route("UserInfo")]
        public UserInfoViewModel GetUserInfo()
        {
            ExternalLoginData externalLogin = ExternalLoginData.FromIdentity(User.Identity as ClaimsIdentity);

            return new UserInfoViewModel
            {
                Email = User.Identity.GetUserName(),
                HasRegistered = externalLogin == null,
                LoginProvider = externalLogin != null ? externalLogin.LoginProvider : null
            };
        }

        [ActionName("Login")]
        [HttpPost]
        public IHttpActionResult Login([FromBody]LoginDetail logindetails)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    loginresponse response = new loginresponse();
                    UserDeviceList mobile = new UserDeviceList();
                   // UserBrowserList browser = new UserBrowserList();
                    EmployeeMaster login = db.EmployeeMasters.Where(r => r.LoginID == logindetails.userName && r.Password == logindetails.password).ToList().FirstOrDefault();

                    if (login != null)
                    {
                        //var id = login.LoginID;
                        //var LoginID = db.EmployeeMasters.Where(z => z.LoginID == id).SingleOrDefault();
                        //Rolewise--start
                        var ID = login.Id;
                        var role = (from rm in db.RoleMappings
                                    join r in db.RoleMasters on rm.RoleID equals r.ID
                                    where (rm.EmpID == ID)
                                    select new
                                    {
                                        rm.RoleID,
                                        r.RoleName
                                    }).Distinct().ToList();

                        List<GetRole> getrole = new List<GetRole>();
                        if (role != null)
                        {
                            getrole = role.AsEnumerable().Select(
                               o => new GetRole
                               {
                                   Role = o.RoleName,
                                   RoleId = Convert.ToInt32(o.RoleID)
                               }
                               ).ToList();
                        }
                        response.GetRole = getrole;
                        //end
                        response.ID = login.Id;
                        response.EmpID = login.EmpID;
                        response.EmpName = login.EmpName;
                        response.Designation = login.Designation;
                        response.isSuccessful = true;
                        response.LoginId = login.LoginID;
                        response.ProfilePicture = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + login.ProfilePicture;

                        if (login != null)
                        {
                            //login.LastLogin = DateTime.Now;
                            if (logindetails.isWeb == false && logindetails.isMobile == true)
                            {
                                var result = db.UserDeviceLists.Where(z => z.UserName == logindetails.userName && z.DeviceNumber != logindetails.deviceNumber).ToList();
                                var result1 = db.UserDeviceLists.Where(z => z.UserName == logindetails.userName && z.DeviceNumber == logindetails.deviceNumber).FirstOrDefault();
                                if (result.Count > 0)
                                {
                                    foreach (var u in result)
                                    {
                                        u.IsLoggedIn = false;
                                        u.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                    }

                                    if (result1 == null)
                                    {

                                        mobile.DeviceName = logindetails.deviceName;
                                        mobile.DeviceNumber = logindetails.deviceNumber;
                                        mobile.DevicePushID = logindetails.devicePushId;
                                        mobile.UserName = logindetails.userName;
                                        mobile.PIN = logindetails.PIN;
                                        mobile.IsMobile = true;
                                        mobile.IsLoggedIn = true;
                                        mobile.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = true;
                                        mobile.IsActive = true;
                                        mobile.CreatedBy = 1;
                                        mobile.ModifiedBy = 0;
                                        mobile.CreatedDate = DateTime.Now;
                                        mobile.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(mobile);
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.ModifiedDate = DateTime.Now;
                                        //firsttime login
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    if (result1 == null)
                                    {
                                        mobile.DeviceName = logindetails.deviceName;
                                        mobile.DeviceNumber = logindetails.deviceNumber;
                                        mobile.DevicePushID = logindetails.devicePushId;
                                        mobile.UserName = logindetails.userName;
                                        mobile.PIN = logindetails.PIN;
                                        mobile.IsLoggedIn = true;
                                        mobile.IsMobile = true;
                                        //firsttime login
                                        mobile.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = true;
                                        mobile.IsActive = true;
                                        mobile.CreatedBy = 1;
                                        mobile.ModifiedBy = 0;
                                        mobile.CreatedDate = DateTime.Now;
                                        mobile.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(mobile);
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.ModifiedDate = DateTime.Now;
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        db.SaveChanges();
                                    }
                                }
                            }

                            else
                            {
                                var result = db.UserDeviceLists.Where(z => z.UserName == logindetails.userName && z.DeviceNumber != logindetails.deviceNumber).ToList();
                                var result1 = db.UserDeviceLists.Where(z => z.UserName == logindetails.userName && z.DeviceNumber == logindetails.deviceNumber).FirstOrDefault();
                                if (result.Count > 0)
                                {
                                    foreach (var u in result)
                                    {
                                        u.IsLoggedIn = false;
                                        u.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;

                                    }

                                    if (result1 == null)
                                    {

                                        mobile.DeviceName = logindetails.deviceName;
                                        mobile.DeviceNumber = logindetails.deviceNumber;
                                        mobile.DevicePushID = logindetails.devicePushId;
                                        mobile.UserName = logindetails.userName;
                                        mobile.PIN = logindetails.PIN;
                                        mobile.IsMobile = false;
                                        mobile.IsLoggedIn = true;
                                        mobile.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = true;
                                        mobile.IsActive = true;
                                        mobile.CreatedBy = 1;
                                        mobile.ModifiedBy = 0;
                                        mobile.CreatedDate = DateTime.Now;
                                        mobile.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(mobile);
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.ModifiedDate = DateTime.Now;
                                        //firsttime login
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        db.SaveChanges();
                                    }

                                }
                                else
                                {
                                    if (result1 == null)
                                    {
                                        mobile.DeviceName = logindetails.deviceName;
                                        mobile.DeviceNumber = logindetails.deviceNumber;
                                        mobile.DevicePushID = logindetails.devicePushId;
                                        mobile.UserName = logindetails.userName;
                                        mobile.PIN = logindetails.PIN;
                                        mobile.IsLoggedIn = true;
                                        mobile.IsMobile = false;
                                        //firsttime login
                                        mobile.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = true;
                                        mobile.CreatedBy = 1;
                                        mobile.ModifiedBy = 0;
                                        mobile.CreatedDate = DateTime.Now;
                                        mobile.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(mobile);
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.ModifiedDate = DateTime.Now;
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        db.SaveChanges();
                                    }
                                }
                            }
                        }
                        response.SuccessMessage = "Employee named " + response.EmpName + " EmployeeID " + response.EmpID + " FirstTimeLoggin with same device " + response.isFirstTimeLogin + " successfully logged in!!!";
                        return Ok(response);
                    }
                    else
                    {
                        return Unauthorized();
                    }
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }

            }
        }

        [ActionName("LoginWithPin")]
        [HttpPost]
        public IHttpActionResult LoginWithPin([FromBody]LoginDetail loginDetails)
        {
            loginresponse response = new loginresponse();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {

                if (loginDetails.isWeb == false && loginDetails.isMobile == true)
                {
                    UserDeviceList devicelist = db.UserDeviceLists.Where(o => o.DeviceNumber == loginDetails.deviceNumber && o.UserName== loginDetails.TokenNo && o.PIN == loginDetails.PIN && o.IsLoggedIn == true).FirstOrDefault();
                    if (devicelist != null)
                    {
                        var LoginID = db.EmployeeMasters.Where(z => z.LoginID == devicelist.UserName).SingleOrDefault();
                        if (LoginID != null)
                        {
                            //Rolewise--start
                            var ID = LoginID.Id;
                            var role = (from rm in db.RoleMappings
                                        join r in db.RoleMasters on rm.RoleID equals r.ID
                                        where (rm.EmpID == ID)
                                        select new
                                        {
                                            rm.RoleID,
                                            r.RoleName
                                        }).Distinct().ToList();

                            List<GetRole> getrole = new List<GetRole>();
                            if (role != null)
                            {
                                getrole = role.AsEnumerable().Select(
                                   o => new GetRole
                                   {
                                       Role = o.RoleName,
                                       RoleId = Convert.ToInt32(o.RoleID)
                                   }
                                   ).ToList();
                            }
                            response.GetRole = getrole;
                            //end
                            var login = db.EmployeeMasters.Where(l => l.LoginID == devicelist.UserName).SingleOrDefault();
                            if (login != null)
                            {
                                response.ID = LoginID.Id;
                                response.EmpID = LoginID.EmpID;
                                response.EmpName = LoginID.EmpName;
                                response.Designation = LoginID.Designation;
                                response.isSuccessful = true;
                                response.LoginId = login.LoginID;
                                response.ProfilePicture = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + LoginID.ProfilePicture;
                                //login.LastLogin = DateTime.Now;

                                var result = db.UserDeviceLists.Where(z => z.UserName == devicelist.UserName && z.DeviceNumber != loginDetails.deviceNumber).ToList();
                                var result1 = db.UserDeviceLists.Where(z => z.UserName == devicelist.UserName && z.DeviceNumber == loginDetails.deviceNumber).FirstOrDefault();
                                if (result.Count > 0)
                                {
                                    foreach (var u in result)
                                    {
                                        u.IsLoggedIn = false;
                                        u.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                    }

                                    if (result1 == null)
                                    {
                                        UserDeviceList mobile = new UserDeviceList();
                                        mobile.DeviceName = loginDetails.deviceName;
                                        mobile.DeviceNumber = loginDetails.deviceNumber;
                                        mobile.DevicePushID = loginDetails.devicePushId;
                                        mobile.UserName = loginDetails.userName;
                                        mobile.PIN = loginDetails.PIN;
                                        mobile.IsLoggedIn = true;
                                        mobile.IsMobile = true;
                                        //firsttime login
                                        mobile.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = true;
                                        mobile.IsActive = true;
                                        mobile.CreatedBy = 1;
                                        mobile.ModifiedBy = 0;
                                        mobile.CreatedDate = DateTime.Now;
                                        mobile.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(mobile);
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        result1.ModifiedDate = DateTime.Now;
                                    }
                                    db.SaveChanges();
                                }
                                else
                                {

                                    if (result1 == null)
                                    {
                                        UserDeviceList mobile = new UserDeviceList();
                                        mobile.DeviceName = loginDetails.deviceName;
                                        mobile.DeviceNumber = loginDetails.deviceNumber;
                                        mobile.DevicePushID = loginDetails.devicePushId;
                                        mobile.UserName = loginDetails.userName;
                                        mobile.PIN = loginDetails.PIN;
                                        mobile.IsLoggedIn = true;
                                        mobile.IsMobile = true;
                                        //firsttime login
                                        mobile.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = false;
                                        mobile.IsActive = true;
                                        mobile.CreatedBy = 1;
                                        mobile.ModifiedBy = 0;
                                        mobile.CreatedDate = DateTime.Now;
                                        mobile.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(mobile);

                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        result1.ModifiedDate = DateTime.Now;
                                    }
                                    db.SaveChanges();
                                }
                            }
                        }
                    }
                }
                else if (loginDetails.isWeb == true && loginDetails.isMobile == false)
                {

                    UserDeviceList browserlist = db.UserDeviceLists.Where(o => o.DeviceNumber == loginDetails.deviceNumber && o.UserName==loginDetails.TokenNo && o.PIN == loginDetails.PIN && o.IsLoggedIn == true).FirstOrDefault();
                    if (browserlist != null)
                    {
                        var LoginID = db.EmployeeMasters.Where(z => z.LoginID == browserlist.UserName).SingleOrDefault();
                        if (LoginID != null)
                        {
                            //Rolewise--start
                            var ID = LoginID.Id;
                            var role = (from rm in db.RoleMappings
                                        join r in db.RoleMasters on rm.RoleID equals r.ID
                                        where (rm.EmpID == ID)
                                        select new
                                        {
                                            rm.RoleID,
                                            r.RoleName
                                        }).Distinct().ToList();

                            List<GetRole> getrole = new List<GetRole>();
                            if (role != null)
                            {
                                getrole = role.AsEnumerable().Select(
                                   o => new GetRole
                                   {
                                       Role = o.RoleName,
                                       RoleId = Convert.ToInt32(o.RoleID)
                                   }
                                   ).ToList();
                            }
                            response.GetRole = getrole;
                            //end
                            var login = db.EmployeeMasters.Where(l => l.LoginID == browserlist.UserName).SingleOrDefault();
                            if (login != null)
                            {
                                response.ID = LoginID.Id;
                                response.EmpID = LoginID.EmpID;
                                response.EmpName = LoginID.EmpName;
                                response.Designation = LoginID.Designation;
                                response.isSuccessful = true;
                                response.LoginId = login.LoginID;
                                response.ProfilePicture = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + LoginID.ProfilePicture;
                               // login.LastLogin = DateTime.Now;

                                var result = db.UserDeviceLists.Where(z => z.UserName == browserlist.UserName && z.DeviceNumber != loginDetails.deviceNumber).ToList();
                                var result1 = db.UserDeviceLists.Where(z => z.UserName == browserlist.UserName && z.DeviceNumber == loginDetails.deviceNumber).FirstOrDefault();
                                if (result.Count > 0)
                                {
                                    foreach (var u in result)
                                    {
                                        u.IsLoggedIn = false;
                                        u.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                    }

                                    if (result1 == null)
                                    {
                                        UserDeviceList browser = new UserDeviceList();
                                        browser.DeviceName = loginDetails.deviceName;
                                        browser.DeviceNumber = loginDetails.deviceNumber;
                                        browser.DevicePushID = loginDetails.devicePushId;
                                        browser.UserName = loginDetails.userName;
                                        browser.PIN = loginDetails.PIN;
                                        browser.IsLoggedIn = true;
                                        browser.IsMobile = false;
                                        //firsttime login
                                        browser.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = true;
                                        browser.IsActive = true;
                                        browser.CreatedBy = 1;
                                        browser.ModifiedBy = 0;
                                        browser.CreatedDate = DateTime.Now;
                                        browser.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(browser);
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        result1.ModifiedDate = DateTime.Now;
                                    }
                                    db.SaveChanges();
                                }
                                else
                                {

                                    if (result1 == null)
                                    {
                                        UserDeviceList browser = new UserDeviceList();
                                        browser.DeviceName = loginDetails.deviceName;
                                        browser.DeviceNumber = loginDetails.deviceNumber;
                                        browser.DevicePushID = loginDetails.devicePushId;
                                        browser.UserName = loginDetails.userName;
                                        browser.PIN = loginDetails.PIN;
                                        browser.IsLoggedIn = true;
                                        browser.IsMobile = false;
                                        //firsttime login
                                        browser.FirstTimeLogin = true;
                                        response.isFirstTimeLogin = false;
                                        browser.IsActive = true;
                                        browser.CreatedBy = 1;
                                        browser.ModifiedBy = 0;
                                        browser.CreatedDate = DateTime.Now;
                                        browser.ModifiedDate = DateTime.Now;
                                        db.UserDeviceLists.Add(browser);

                                    }
                                    else
                                    {
                                        result1.IsLoggedIn = true;
                                        result1.FirstTimeLogin = false;
                                        response.isFirstTimeLogin = false;
                                        result1.ModifiedDate = DateTime.Now;
                                    }
                                    db.SaveChanges();
                                }
                                response.SuccessMessage = "Employee named " + response.EmpName + " EmployeeID " + response.EmpID + " FirstTimeLoggin with same device " + response.isFirstTimeLogin + " successfully logged in!!!";
                                return Ok(response);
                            }

                        }
                    }
                }

                else
                {
                    return Unauthorized();
                }

            }

            return Unauthorized();

        }

        [ActionName("LoginWithDevice")]
        [HttpPost]
        public IHttpActionResult LoginWithDevice([FromBody]BaseClass baseClass)
        {
            loginresponse response = new loginresponse();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                if (baseClass.IsMobile)
                {
                    UserDeviceList mobilelist = db.UserDeviceLists.Where(o => o.DeviceNumber == baseClass.DeviceNumber && o.UserName == baseClass.UserName && o.IsActive == true).FirstOrDefault();
                    if (mobilelist != null)
                    {
                        EmployeeMaster login = db.EmployeeMasters.Where(a => a.LoginID == mobilelist.UserName && a.IsActive == true).FirstOrDefault();
                        if (login != null)
                        {
                            var LoginID = db.EmployeeMasters.Where(z => z.LoginID == login.LoginID).SingleOrDefault();
                            //Rolewise--start
                            var ID = LoginID.Id;
                            var role = (from rm in db.RoleMappings
                                        join r in db.RoleMasters on rm.RoleID equals r.ID
                                        where (rm.EmpID == ID)
                                        select new
                                        {
                                            rm.RoleID,
                                            r.RoleName
                                        }).Distinct().ToList();

                            List<GetRole> getrole = new List<GetRole>();
                            if (role != null)
                            {
                                getrole = role.AsEnumerable().Select(
                                   o => new GetRole
                                   {
                                       Role = o.RoleName,
                                       RoleId = Convert.ToInt32(o.RoleID)
                                   }
                                   ).ToList();
                            }
                            response.GetRole = getrole;
                            //end

                            response.ID = LoginID.Id;
                            response.EmpID = LoginID.EmpID;
                            response.EmpName = LoginID.EmpName;
                            response.Designation = LoginID.Designation;
                            response.isSuccessful = true;
                            response.LoginId = login.LoginID;
                            response.ProfilePicture = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + LoginID.ProfilePicture;
                            if (LoginID != null)
                            {
                                //login.LastLogin = DateTime.Now;
                                db.SaveChanges();
                            }
                        }
                        else
                        {
                            return Unauthorized();
                        }
                    }
                    else
                    {
                        return Unauthorized();
                    }
                }
                else if (baseClass.IsWeb)
                {
                    var result = db.UserDeviceLists.Where(z => z.UserName == baseClass.UserName && z.DeviceNumber == baseClass.DeviceNumber && z.IsActive == true).FirstOrDefault();
                    if (result != null)
                    {
                        EmployeeMaster login = db.EmployeeMasters.Where(a => a.LoginID == result.UserName && a.IsActive == true).First();
                        if (login != null)
                        {
                            var LoginID = db.EmployeeMasters.Where(z => z.LoginID == login.LoginID).SingleOrDefault();
                            //Rolewise--start
                            var ID = LoginID.Id;
                            var role = (from rm in db.RoleMappings
                                        join r in db.RoleMasters on rm.RoleID equals r.ID
                                        where (rm.EmpID == ID)
                                        select new
                                        {
                                            rm.RoleID,
                                            r.RoleName
                                        }).Distinct().ToList();

                            List<GetRole> getrole = new List<GetRole>();
                            if (role != null)
                            {
                                getrole = role.AsEnumerable().Select(
                                   o => new GetRole
                                   {
                                       Role = o.RoleName,
                                       RoleId = Convert.ToInt32(o.RoleID)
                                   }
                                   ).ToList();
                            }
                            response.GetRole = getrole;
                            //end
                            response.ID = LoginID.Id;
                            response.EmpID = LoginID.EmpID;
                            response.EmpName = LoginID.EmpName;
                            response.Designation = LoginID.Designation;
                            response.isSuccessful = true;
                            response.ProfilePicture = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + LoginID.ProfilePicture;
                            if (LoginID != null)
                            {
                               // login.LastLogin = DateTime.Now;
                                db.SaveChanges();
                            }
                        }
                        else
                        {
                            return Unauthorized();
                        }
                    }
                    else
                    {
                        return Unauthorized();
                    }
                }
                else
                {
                    return Unauthorized();
                }

                response.SuccessMessage = "Employee named " + response.EmpName + " EmployeeID " + response.EmpID + " successfully logged in!!!";
                return Ok(response);
            }


        }

        [ActionName("LoginWithOTP")]
        [HttpPost]
        public IHttpActionResult LoginWithOTP([FromBody] LoginWithOTP_Req req)
        {
            SMS sms = new SMS();
            
            var StatusResponse = new StatusResponse();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {                    
                    
                    var Data = db.Database.SqlQuery<LoginWithOTP_Resp>("USP_Get_LoginDetails @PhoneNo",
                     new SqlParameter("PhoneNo", req.PhoneNo)).ToList();

                    if (Data != null && Data.Count > 0)
                    {
                        bool Isactive = false; bool IsMnMEmployee = false; string PhoneNo = string.Empty; string UserName = string.Empty;

                        Isactive = Data[0].IsActive;
                        IsMnMEmployee = Data[0].IsMnMEmployee;
                        PhoneNo = Data[0].PhoneNo;
                        UserName = Data[0].UserName;


                        if (IsMnMEmployee==true)
                        {
                            StatusResponse = new StatusResponse()
                            {
                                ID = 1,
                                ResponseData = Data,
                                Message = "Success"
                            };
                            return Ok(StatusResponse);
                        }
                        else
                        {
                         
                            Random strRandomNo = new Random();
                            string strrno = strRandomNo.Next(100000, 999999).ToString();
                            // string strmsg1 = "Dear Sir/Madam, Your One Time Password (OTP) for ESOP is - " + strrno.Trim();

                            string strmsg = "Use " + strrno.Trim() + " as OTP to verify your identity. Do not share OTP with anyone. Mahindra Integrated Business Solutions";


                            var _OTPno = new SqlParameter { ParameterName = "OTPno", Value = strrno };
                            var _PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = PhoneNo };
                            var _UserName = new SqlParameter { ParameterName = "UserName", Value = UserName };

                            
                            db.Database.ExecuteSqlCommand("USP_Insert_OTP @OTPno,@PhoneNo,@UserName", _OTPno, _PhoneNo, _UserName);

                            sms.SMSSend(PhoneNo, strmsg);
                             
                            StatusResponse = new StatusResponse()
                            {
                                ID = 1,
                                ResponseData = Data,
                                Message = "Success"                                
                            };
                            return Ok(StatusResponse);


                        }
                    }
                    else
                    {
                        StatusResponse = new StatusResponse()
                        {
                            ID = 0,
                            ResponseData = Data,
                            Message = "Mobile number does not exist"
                        };
                        return Ok(StatusResponse);
                    }
                     
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
           
        }

        [ActionName("VerifyOTP")]
        [HttpPost]
        public IHttpActionResult VerifyOTP([FromBody] VerifyOTP_Req req)
        {
            var ListResponse = new ListResponse();
            try
            {
                var _OTPno = new SqlParameter { ParameterName = "OTPno", Value = req.OTPNo };
                var _UserName = new SqlParameter { ParameterName = "UserName", Value = req.UserName };

                SqlParameter returnCode = new SqlParameter("@Result", SqlDbType.VarChar, 200);
                returnCode.Direction = ParameterDirection.Output;

                db.Database.ExecuteSqlCommand("USP_VerifyOTP @OTPno,@UserName,@Result out", _OTPno, _UserName, returnCode);
                string Status = Convert.ToString(returnCode.Value);

                if (Status == "Success")
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = null,
                        Message = "Valid OTP"
                    };
                    return Ok(ListResponse);
                }
                else
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Invalid OTP"
                    };
                    return Ok(ListResponse);


                }

            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        //public string SendSMS(string PhoneNo, string strBody)
        //{
        //    try
        //    {
        //       // MOLSMS.MOLSMS objsms = new MOLSMS.MOLSMS();
        //        string userName = ConfigurationManager.AppSettings["SMSUsername"].ToString();  // MahaOnline will provide
        //        string passWord = ConfigurationManager.AppSettings["SMSPassword"].ToString();  // MahaOnline will provide
        //        string msgBody = strBody;
        //       // string mobileNo = strMobileNo;
        //        string smsId = "0";
        //        string vendorId = ConfigurationManager.AppSettings["SMSvendorId"].ToString();
        //        string senderName = "MAHGOV";   // It can change as per department requirement like AADHAR, MAHRTO and etc. 
        //       // string t_result = objsms.SendSMS(userName, passWord, msgBody, mobileNo, smsId, vendorId, senderName);
        //        return t_result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        //[start] role session        

                public static bool? CheckUserSession(string EmpID, int RoleID, string SessionID)
                {
                    try
                    {
                        Entities db = new Entities();
                        bool i = false;
                        i = db.Database.SqlQuery<bool>(
                                        "uspGetRoleSession @EmpID,@RoleID,@SessionID",
                                                                     new SqlParameter("@EmpID", EmpID),
                                                                     new SqlParameter("@RoleID", RoleID),
                                                                       new SqlParameter("@SessionID", SessionID ?? (object)DBNull.Value)).SingleOrDefault();
                if (i)
                {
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


        //[end] role session



        private class ExternalLoginData
        {
            public string LoginProvider { get; set; }
            public string ProviderKey { get; set; }
            public string UserName { get; set; }

            public IList<Claim> GetClaims()
            {
                IList<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.NameIdentifier, ProviderKey, null, LoginProvider));

                if (UserName != null)
                {
                    claims.Add(new Claim(ClaimTypes.Name, UserName, null, LoginProvider));
                }

                return claims;
            }

            public static ExternalLoginData FromIdentity(ClaimsIdentity identity)
            {
                if (identity == null)
                {
                    return null;
                }

                Claim providerKeyClaim = identity.FindFirst(ClaimTypes.NameIdentifier);

                if (providerKeyClaim == null || String.IsNullOrEmpty(providerKeyClaim.Issuer)
                    || String.IsNullOrEmpty(providerKeyClaim.Value))
                {
                    return null;
                }

                if (providerKeyClaim.Issuer == ClaimsIdentity.DefaultIssuer)
                {
                    return null;
                }

                return new ExternalLoginData
                {
                    LoginProvider = providerKeyClaim.Issuer,
                    ProviderKey = providerKeyClaim.Value,
                    UserName = identity.FindFirstValue(ClaimTypes.Name)
                };
            }
        }
    }
}
