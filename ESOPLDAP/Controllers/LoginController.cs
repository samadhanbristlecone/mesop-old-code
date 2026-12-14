using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.IO;
using System.Web.Security;
using System.Collections;
using System.Data.SqlClient;
using ESOP.Models;
using System.Data.Entity;
//using ESOP.Helper;
using System.Configuration;
using ESOPLDAP;
using System.Data;
using System.Net;
using ESOPLDAP.Models;
using static MMFSEConnectWebApi.Models.Helper;
using ESOP.Helper;
using System.Net.Http;
using ESOPLDAP.Helper;
using System.Net.Http.Headers;
using static ESOP.Models.SMS;
using System.Threading.Tasks;
using Newtonsoft.Json;

using System.Drawing;
using System.Drawing.Imaging;
using System.Web.Http;
using System.Web;


namespace ESOP.Controllers
{
    //----------------------captcha----------------------------------------
    public class CaptchaGenerator
    {
        public string GenerateCaptcha()
        {
            string captchaText = GenerateRandomText();
            //Bitmap captchaImage = GenerateImage(captchaText);            
            //string base64Image = ConvertImageToBase64(captchaImage);
            //return base64Image;
            return captchaText;
        }

        public string ConvertCaptcha(string text)
        {
            Bitmap captchaImage = GenerateImage(text);            
            string base64Image = ConvertImageToBase64(captchaImage);
            return base64Image;
        }

        private string GenerateRandomText()
        {
            // Generate a random alphanumeric string for the CAPTCHA text
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            string captchaText = new string(Enumerable.Repeat(chars, 6)
              .Select(s => s[random.Next(s.Length)]).ToArray());
            return captchaText;
        }

        private Bitmap GenerateImage(string text)
        {
            // Generate the CAPTCHA image with the provided text
            Bitmap image = new Bitmap(200, 100);
            Graphics graphics = Graphics.FromImage(image);
            Font font = new Font("Arial", 24, FontStyle.Bold);

            graphics.FillRectangle(Brushes.White, 0, 0, image.Width, image.Height);
            graphics.DrawString(text, font, Brushes.Black, 10, 40);
            graphics.Flush();

            return image;
        }

        private string ConvertImageToBase64(Bitmap image)
        {
            // Convert the CAPTCHA image to a base64 string
            using (MemoryStream stream = new MemoryStream())
            {
                image.Save(stream, ImageFormat.Png);
                byte[] imageBytes = stream.ToArray();
                return Convert.ToBase64String(imageBytes);
            }
        }
    }

        //-----------------------------------------------------------------

    public class LoginController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        private readonly object auth;

        private CaptchaGenerator captchaGenerator = new CaptchaGenerator();

        private string GetExpectedCaptchaValueFromDb(string phoneno)
        {
            List<LoginCaptcha> data = new List<LoginCaptcha>();
            data = db.Database.SqlQuery<LoginCaptcha>("USP_Get_ExpectedCaptcha @PhoneNo", new SqlParameter("PhoneNo", phoneno)).ToList();
            string expectedCaptcha = data[0].Captcha;
            return expectedCaptcha;
        }

        //----------------------captcha----------------------------------------


        [ActionName("GetCaptcha")]
        [HttpPost]
        public IHttpActionResult GetCaptcha([FromBody] LoginWithOTP_Req req)
        {
            string captchatext = captchaGenerator.GenerateCaptcha();
            //string phoneEncrypt = passwordEncryptDecrypt.EncryptStringAES(req.PhoneNo);
            string phone = passwordEncryptDecrypt.DecryptStringAES(req.PhoneNo);
            //string phone = req.PhoneNo;

            var _phone = new SqlParameter { ParameterName = "PhoneNo", Value = phone };
            var _captcha = new SqlParameter { ParameterName = "Captcha", Value = captchatext };
            var result = db.Database.SqlQuery<LoginCaptcha>("USP_Insert_Captcha @PhoneNo,@Captcha", _phone, _captcha).ToList();

            string captchaImage = captchaGenerator.ConvertCaptcha(captchatext);
            return Ok(passwordEncryptDecrypt.EncryptStringAES(captchaImage));

        }

        //---------------------------------------------------------------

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
                    string IsLive = ConfigurationManager.AppSettings["IsLive"];
                    if (IsLive == "Yes")
                    {
                        string a = passwordEncryptDecrypt.EncryptStringAES(req.PhoneNo);
                        try
                        {
                            req.PhoneNo = passwordEncryptDecrypt.DecryptStringAES(req.PhoneNo);
                        }
                        catch (Exception ex)
                        {
                            StatusResponse = new StatusResponse()
                            {
                                ID = 0,
                                ResponseData = null,
                                Message = "Authentication failed",
                                ErrorMsg = ex.Message + " : " + ex.InnerException
                            };
                            return Ok(StatusResponse);
                        }
                    }

                    List<LoginWithOTP_Resp> Data = new List<LoginWithOTP_Resp>();
                    Data = db.Database.SqlQuery<LoginWithOTP_Resp>("USP_Get_LoginDetails @PhoneNo",
                    new SqlParameter("PhoneNo", req.PhoneNo)).ToList();


                    if (Data != null && Data.Count > 0)
                    {
                        bool Isactive = false; bool IsMnMEmployee = false; string PhoneNo = string.Empty; string UserName = string.Empty;


                        Isactive = Data[0].IsActive;
                        IsMnMEmployee = Data[0].IsMnMEmployee;
                        PhoneNo = Data[0].PhoneNo;
                        UserName = Data[0].UserName;

                        if (IsMnMEmployee == true)
                        {
                            Data[0].PhoneNo = passwordEncryptDecrypt.EncryptStringAES(Data[0].PhoneNo);
                            Data[0].UserName = passwordEncryptDecrypt.EncryptStringAES(Data[0].UserName);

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

                            string strmsg = "Use " + strrno.Trim() + " as OTP to verify your identity and Do not share OTP with anyone. MM-ESOP";

                            var _OTPno = new SqlParameter { ParameterName = "OTPno", Value = strrno };
                            var _PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = PhoneNo };
                            var _UserName = new SqlParameter { ParameterName = "UserName", Value = UserName };

                            //SqlParameter returnCode = new SqlParameter("@Result", SqlDbType.BigInt, 0);
                            //returnCode.Direction = ParameterDirection.Output;

                            // db.Database.ExecuteSqlCommand("USP_Insert_OTP @OTPno,@PhoneNo,@UserName,@Result out", _OTPno, _PhoneNo, _UserName, returnCode);
                            // int _OTPID = Convert.ToInt32(returnCode.Value);


                            bool result = db.Database.SqlQuery<bool>("USP_Insert_OTP @OTPno,@PhoneNo,@UserName", _OTPno, _PhoneNo, _UserName).FirstOrDefault();

                            if (result)
                            {
                                // sms.SMSSend(PhoneNo, strmsg);
                                //sms.HeloSMSAPi(PhoneNo, strmsg);
                                sms.HeloSMSAPi2(PhoneNo, strmsg);
                                string token = Data[0].UserName;
                                Data[0].PhoneNo = passwordEncryptDecrypt.EncryptStringAES(Data[0].PhoneNo);
                                Data[0].UserName = passwordEncryptDecrypt.EncryptStringAES(Data[0].UserName);

                                EmailDetails emailDetails = db.Database.SqlQuery<EmailDetails>("usp_getOTPSMS @TokenId",
                                    new SqlParameter("TokenId", token)).FirstOrDefault();

                                StatusResponse = new StatusResponse();
                                if (emailDetails.EmailExists)
                                {
                                    AlertInfo alertInfo = new AlertInfo();
                                    alertInfo.Email = emailDetails.EmailId;
                                    alertInfo.EmailContent = emailDetails.EmailContent.Replace("_OTP_", strrno.Trim());
                                    alertInfo.EmailSubject = emailDetails.EmailSubject;
                                    alertInfo.SendEmail = true;
                                    alertInfo.TokenNumber = token;
                                    sms.SendEmail(alertInfo, "OTP");
                                    //StatusResponse.Message = "OTP is sent to your Registered mobile number and Registered Personal Email ID: " + emailDetails.EmailId+ ".|If the Email ID is incorrect, kindly register your Email ID by sending it to mesophelpdesk@mahindra.com.";
                                }
                                //else
                                //{
                                StatusResponse.Message = "OTP is sent to your Registered mobile number and Registered Personal Email ID.|If your Email ID is incorrect or not registered with M-ESOP, kindly send a request Help Desk ( <a href='mailto:mesophelpdesk@mahindra.com'>mesophelpdesk@mahindra.com</a> ).";
                                //}
                                StatusResponse.ID = 1;
                                StatusResponse.ResponseData = Data;


                            }
                            else
                            {
                                StatusResponse = new StatusResponse()
                                {
                                    ID = 1,
                                    ResponseData = null,
                                    Message = "OTP already sent, kindly wait for a minute before requesting again.",
                                    //OTPID = _OTPID
                                };

                            }



                            return Ok(StatusResponse);


                        }
                    }
                    else
                    {
                        StatusResponse = new StatusResponse()
                        {
                            ID = 0,
                            ResponseData = null,
                            Message = "Mobile number does not exist"
                        };
                        return Ok(StatusResponse);
                    }

                    // return Ok(StatusResponse);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }

                //return Ok();
            }

        }




        [ActionName("VerifyOTP")]
        [HttpPost]
        //public IHttpActionResult VerifyOTP([FromBody] VerifyOTP_Req req)
        public IHttpActionResult VerifyOTP([FromBody] VerifyOTP_Req req)

        {
            var ListResponse = new ListResponse();
            UserDetails userDetails = new UserDetails();
            string authtoken = null;
            try
            {

                string IsLive = ConfigurationManager.AppSettings["IsLive"];
                if (IsLive == "Yes")
                {
                    try
                    {
                        req.OTPNo = passwordEncryptDecrypt.DecryptStringAES(req.OTPNo);
                        req.PhoneNo = passwordEncryptDecrypt.DecryptStringAES(req.PhoneNo);
                    }
                    catch (Exception ex)
                    {
                        userDetails.Message = "Authentication failed";
                        userDetails.ErrorMsg = ex.Message + " : " + ex.InnerException;
                        userDetails.isSuccessful = false;
                    }
                }
                var _OTPno = new SqlParameter { ParameterName = "OTPno", Value = req.OTPNo };
                var _PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = req.PhoneNo };

                SqlParameter returnCode = new SqlParameter("@Result", SqlDbType.VarChar, 200);
                returnCode.Direction = ParameterDirection.Output;

                SqlParameter isPinSet = new SqlParameter("@Flag", SqlDbType.Bit, 200);
                isPinSet.Direction = ParameterDirection.Output;

                db.Database.ExecuteSqlCommand("USP_VerifyOTP @OTPno,@PhoneNo,@Result out,@Flag out", _OTPno, _PhoneNo, returnCode, isPinSet);
                string Status = Convert.ToString(returnCode.Value);
                bool pinSet = Convert.ToBoolean(isPinSet.Value);
                string[] st = Status.Split(',');
                string UserName = st[1];
                if (st[0] == "Success")
                {
                    //ListResponse = new ListResponse()
                    //{
                    //    ID = 1,
                    //    ResponseData = null,
                    //    Message = "Valid OTP"
                    //};
                    //return Ok(ListResponse);

                    List<UserDetails> uds = new List<UserDetails>();
                    uds = db.Database.SqlQuery<UserDetails>(
                                "sp_getUserDetails @TokenId",
                                new SqlParameter("TokenId", UserName)
                                ).ToList();
                    if (uds != null)
                    {
                        if (uds.Count > 0)
                        {
                            userDetails = uds[0];
                        }
                    }
                    List<ESOPLDAP.Models.GetRole> rs = new List<ESOPLDAP.Models.GetRole>();
                    rs = db.Database.SqlQuery<ESOPLDAP.Models.GetRole>(
                                "sp_getUserRoles @TokenId",
                                new SqlParameter("TokenId", UserName)
                                ).ToList();
                    if (rs != null)
                    {
                        userDetails.GetRole = rs;
                    }


                    userDetails.isSuccessful = true;
                    JWT jwtObj = new JWT();
                    authtoken = jwtObj.createToken(UserName, req.DeviceNumber);


                    // [start] role based auth

                    db.Database.ExecuteSqlCommand(
                                         "uspsubmitrolesession @EmpID,@RoleID,@SessionID",
                                                     new SqlParameter("@EmpID", UserName),
                                                     new SqlParameter("@RoleID", rs[0].RoleId),
                                                       new SqlParameter("@SessionID", authtoken ?? (object)DBNull.Value));


                    //[end] role based auth

                    //[START] Analytics

                    var guid = Convert.ToString(Guid.NewGuid());
                  


                    db.Database.ExecuteSqlCommand(
                                                "SubmitUserCount @TokenNumber, @AuthToken, @Version, @Manufacturer, @Platform, @Mode,@Model,@OS,@OSVersion, @Browser,@BrowserVersion",
                                                            new SqlParameter("@TokenNumber", UserName),
                                                            new SqlParameter("@AuthToken", guid ?? (object)DBNull.Value),
                                                            new SqlParameter("@Version", req.Version ?? (object)DBNull.Value),
                                                            new SqlParameter("@Browser", req.Browser ?? (object)DBNull.Value),
                                                            new SqlParameter("@Platform", req.Platform ?? (object)DBNull.Value),
                                                            new SqlParameter("@Mode", "1" ?? (object)DBNull.Value),
                                                            new SqlParameter("@Manufacturer", req.manufacturer ?? (object)DBNull.Value),
                                                            new SqlParameter("@Model", req.model ?? (object)DBNull.Value),
                                                            new SqlParameter("@OS", req.operatingSystem ?? (object)DBNull.Value),
                                                            new SqlParameter("@OSVersion", req.osVersion ?? (object)DBNull.Value),
                                                            new SqlParameter("@BrowserVersion", req.BrowserVersion ?? (object)DBNull.Value)
                                                            );

                    //[END] Analytics
                }
                else
                {
                    userDetails.isSuccessful = false;
                }

            }
            catch (Exception ex)
            {
                userDetails.isSuccessful = false;
                userDetails.ErrorMsg = ex.Message + " : " + ex.InnerException;
            }

            var _response = Request.CreateResponse(HttpStatusCode.OK, userDetails);
            Action<HttpResponseMessage> response = respMsg;
            response(_response);
            return new CustomResult(Content(HttpStatusCode.OK, userDetails), response, authtoken);

        }

        void respMsg(HttpResponseMessage i)
        {
            Console.WriteLine(i);
        }

        [ActionName("LoginWithPin")]
        [HttpPost]
        public IHttpActionResult LoginWithPin([FromBody] LoginWithPin_Req req)
        {
            UserDetails userDetails = new UserDetails();
            string authtoken = null;
            try
            {
                string IsLive = ConfigurationManager.AppSettings["IsLive"];
                if (IsLive == "Yes")
                {
                    try
                    {
                        if (req.Captcha != null)
                        {
                            //string decryptedPhone = req.PhoneNo;
                            string decryptedPhone = passwordEncryptDecrypt.DecryptStringAES(req.PhoneNo);
                            string decryptedCaptcha = passwordEncryptDecrypt.DecryptStringAES(req.Captcha);
                            //string decryptedCaptcha = req.Captcha;
                            bool isCaptchaValid = decryptedCaptcha.Equals(GetExpectedCaptchaValueFromDb(decryptedPhone), StringComparison.OrdinalIgnoreCase);

                            if (isCaptchaValid)
                            {

                                if (req.PhoneNo != null)
                                {
                                    req.PhoneNo = passwordEncryptDecrypt.DecryptStringAES(req.PhoneNo);
                                }
                                else
                                {
                                    req.PhoneNo = "abc";
                                }

                                if (req.UserName != null)
                                {
                                    req.UserName = passwordEncryptDecrypt.DecryptStringAES(req.UserName);
                                }
                                else
                                {
                                    req.UserName = "";
                                }

                                //[VAPT]
                                req.PIN = passwordEncryptDecrypt.DecryptStringAES(req.PIN);
                                string pin = req.PIN;
                                int pinLength = pin.Length;
                                if (pinLength == 6)
                                {
                                    
                                }

                                else
                                {
                                    userDetails.Message = "Invalid Details";
                                }

                                //[VAPT]
                               
                            }
                            else
                            {
                                userDetails.Message = "Invalid Details";
                            }
                        }

                        else
                        {
                            userDetails.Message = "Enter Captcha";
                        }
                    }
                    catch (Exception ex)
                    {
                        userDetails.Message = "Authentication failed";
                        userDetails.ErrorMsg = ex.Message + " : " + ex.InnerException;
                    }
                }



                var _Pin = new SqlParameter { ParameterName = "Pin", Value = req.PIN };
                var _PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = req.PhoneNo };
                var _UserName = new SqlParameter { ParameterName = "UserName", Value = req.UserName };
                SqlParameter returnCode = new SqlParameter("@Result", SqlDbType.VarChar, 200);
                returnCode.Direction = ParameterDirection.Output;
                var inv = db.EmployeeMasters.Where(x => x.EmpID == req.UserName || x.PhoneNo == req.PhoneNo).SingleOrDefault();
                //db.Database.ExecuteSqlCommand("USP_VerifyPin @Pin,@PhoneNo,@UserName @Result out", _Pin, _PhoneNo, _UserName, returnCode);
                db.Database.ExecuteSqlCommand("USP_VerifyPin @Pin,@PhoneNo,@UserName,@Result out", _Pin, _PhoneNo, _UserName, returnCode);
                string Status = Convert.ToString(returnCode.Value);
                string[] st = Status.Split(',');

                if (st[0] == "Valid Pin")
                {
                    DateTime startTime = Convert.ToDateTime(inv.ModifiedDate);
                    DateTime endTime = DateTime.Now;
                    TimeSpan cantlogin = TimeSpan.FromMinutes(15);
                    TimeSpan tim = endTime.Subtract(startTime);
                    if (tim <= cantlogin && Convert.ToString(inv.IsLocked) == "1")
                    {
                        TimeSpan ts = (cantlogin.Subtract(endTime.Subtract(startTime)));
                        userDetails.Message = "Your account has been locked due to multiple wrong attempts! Please try again after " + ts.ToString("mm\\:ss") + " minutes.";
                    }
                    else
                    {
                        inv.IsLocked = 0;
                        inv.AttemptCount = 0;
                        db.SaveChanges();

                        string UserName = st[1];
                        List<UserDetails> uds = new List<UserDetails>();
                        uds = db.Database.SqlQuery<UserDetails>(
                                    "sp_getUserDetails @TokenId",
                                    new SqlParameter("TokenId", UserName)
                                    ).ToList();
                        if (uds != null)
                        {
                            if (uds.Count > 0)
                            {
                                userDetails = uds[0];
                            }
                        }
                        List<ESOPLDAP.Models.GetRole> rs = new List<ESOPLDAP.Models.GetRole>();
                        rs = db.Database.SqlQuery<ESOPLDAP.Models.GetRole>(
                                    "sp_getUserRoles @TokenId",
                                    new SqlParameter("TokenId", UserName)
                                    ).ToList();
                        if (rs != null)
                        {
                            userDetails.GetRole = rs;
                        }
                        userDetails.isSuccessful = true;

                        JWT jwtObj = new JWT();
                        authtoken = jwtObj.createToken(UserName, req.DeviceNumber);

                        // [start] role based auth

                        db.Database.ExecuteSqlCommand(
                                             "uspsubmitrolesession @EmpID,@RoleID,@SessionID",
                                                         new SqlParameter("@EmpID", UserName),
                                                         new SqlParameter("@RoleID", rs[0].RoleId),
                                                           new SqlParameter("@SessionID", authtoken ?? (object)DBNull.Value));


                        //[end] role based auth


                        //[START] Analytics

                        var guid = Convert.ToString(Guid.NewGuid());

                        db.Database.ExecuteSqlCommand(
                                            "SubmitUserCount @TokenNumber, @AuthToken, @Version, @Manufacturer, @Platform, @Mode,@Model,@OS,@OSVersion, @Browser,@BrowserVersion",
                                                        new SqlParameter("@TokenNumber", UserName),
                                                        new SqlParameter("@AuthToken", guid ?? (object)DBNull.Value),
                                                        new SqlParameter("@Version", req.Version ?? (object)DBNull.Value),
                                                        new SqlParameter("@Manufacturer", req.manufacturer?? (object)DBNull.Value),
                                                        new SqlParameter("@Platform",req.Platform ?? (object)DBNull.Value),
                                                        new SqlParameter("@Mode", "1" ?? (object)DBNull.Value),                                                        
                                                        new SqlParameter("@Model", req.model ?? (object)DBNull.Value),
                                                        new SqlParameter("@OS", req.operatingSystem ?? (object)DBNull.Value),
                                                        new SqlParameter("@OSVersion", req.osVersion ?? (object)DBNull.Value),
                                                        new SqlParameter("@Browser", req.Browser ?? (object)DBNull.Value),
                                                        new SqlParameter("@BrowserVersion", req.BrowserVersion ?? (object)DBNull.Value)
                                                        );
                        //[END] Analytics

                    }

                }
                else if (st[0] == "Invalid Pin")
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
                                userDetails.Message = "Invalid PIN! " + at + " attempts left until account is LOCKED."; //--Invalid Pin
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
                            userDetails.Message = "Invalid PIN! " + at + " attempts left until account is LOCKED."; // ---Invalid Pin
                        }
                    }
                    userDetails.isSuccessful = false;

                }
                else if (st[0] == "")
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
                                userDetails.Message = "Invalid PIN! " + at + " attempts left until account is LOCKED.";//---Invalid Pin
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
                            userDetails.Message = "Mobile number does not exist! " + at + " attempts left until account is LOCKED."; //----Mobile number does not exist!
                        }
                    }
                    userDetails.isSuccessful = false;

                }


            }
            catch (Exception ex)
            {
                userDetails.isSuccessful = false;
                //userDetails.ErrorMsg = ex.Message + " : " + ex.InnerException;

                userDetails.ErrorMsg = userDetails.Message;
            }
            //return Ok(userDetails);
            var _response = Request.CreateResponse(HttpStatusCode.OK, userDetails);
            Action<HttpResponseMessage> response = respMsg;
            response(_response);
            return new CustomResult(Content(HttpStatusCode.OK, userDetails), response, authtoken);
        }

        [ActionName("VerifyPhoneNo")]
        [HttpPost]
        public IHttpActionResult VerifyPhoneNo([FromBody] VerifyPhoneNo_Req req)
        {
            SMS sms = new SMS();

            var StatusResponse = new VerifyPhoneNo_Resp();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    string IsLive = ConfigurationManager.AppSettings["IsLive"];
                    if (IsLive == "Yes")
                    {
                        try
                        {
                            req.PhoneNo = passwordEncryptDecrypt.DecryptStringAES(req.PhoneNo);
                        }
                        catch (Exception ex)
                        {
                            StatusResponse = new VerifyPhoneNo_Resp()
                            {
                                ID = 1,
                                Message = "Authentication failed"
                            };
                        }
                    }

                    var _PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = req.PhoneNo };
                    //var _PhoneNo = new SqlParameter { ParameterName = "PhoneNo", Value = req.PhoneNo };

                    SqlParameter returnCode = new SqlParameter("@Result", SqlDbType.VarChar, 200);
                    returnCode.Direction = ParameterDirection.Output;

                    db.Database.ExecuteSqlCommand("USP_Get_VerifyPhoneNo @PhoneNo,@Result out", _PhoneNo, returnCode);
                    string Status = Convert.ToString(returnCode.Value);
                    string[] st = Status.Split(',');
                    // string UserName = st[1];

                    if (st[0] == "Pin not set")
                    {
                        StatusResponse = new VerifyPhoneNo_Resp()
                        {
                            ID = 1,
                            Message = "Pin not set"
                        };

                    }

                    else if (st[0] == "Pin exists")
                    {
                        StatusResponse = new VerifyPhoneNo_Resp()
                        {
                            ID = 2,

                            Message = "Pin exists"
                        };
                        

                    }

                    else if (st[0] == "Mobile does not exists")
                    {
                        StatusResponse = new VerifyPhoneNo_Resp()
                        {
                            ID = 3,

                            Message = "Mobile number does not exist"
                        };

                    }
                    return Ok(StatusResponse);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }

        }


        [HttpPost]
        public async Task<string> SendSMS()
    {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://app.helo.ai/sms/submit");
            request.Headers.Add("apikey", "b003707a64c373ae0ffcf71605c2c707");
            var content = new StringContent("{\r\n    \"msg_type\":1,\r\n\"unicode\":false,\r\n\"list\":[\r\n    {\r\n    \"d\":\"9987088651\",\r\n    \"s\":\"ESOPMM\",\r\n    \"m\":\"Use 669864 as OTP to verify your identity. Do not share OTP with anyone. M-ESOP\",\"dlt_templateid\":\"1207161789850637354\"\r\n    }\r\n        ]\r\n}", null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();
            return responseContent;
        }

    }
}
