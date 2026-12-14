using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ESOP.Models
{
    public partial class LoginDetail
    {
        // [Required]
        public string userName { get; set; }
        // [Required]
        public string password { get; set; }
        public string deviceNumber { get; set; }
        public string deviceName { get; set; }
        public string devicePushId { get; set; }
        public string PIN { get; set; }
        public bool isWeb { get; set; }
        public bool isMobile { get; set; }
    }

    public class loginresponse
    {
        public int ID { get; set; }
        public string EmpName { get; set; }
        public string EmpID { get; set; }
        public bool isSuccessful { get; set; }
        public bool isFirstTimeLogin { get; set; }
        public string SuccessMessage { get; set; }
        public string Designation { get; set; }
        public string LoginId { get; set; }
        public string ProfilePicture { get; internal set; }
        public List<GetRole> GetRole { get; set; }
    }
    public class GetRole
    {
        public int RoleId { get; set; }
        public string Role { get; set; }

    }

    public class Payload
    {
        public string sub { get; set; }
        public string iss { get; set; }
        public string device { get; set; }
        public int exp { get; set; }
    }

    public class LoginWithOTP_Req
    {
        // public string UserName { get; set; }
        public string PhoneNo { get; set; }       

    }

    public class LoginWithOTP_Resp
    {
        public bool IsActive { get; set; }
        public bool IsMnMEmployee { get; set; }
        public string PhoneNo { get; set; }
        public string UserName { get; set; }
    }
    public class StatusResponse
    {
        public int? ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int? OTPID { get; set; }
        public string ErrorMsg { get; set; }

    }

    public class StatusResponseNew
    {
        public int? ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int? OTPID { get; set; }

    }

    public class VerifyOTP_Req
    {
        public string OTPNo { get; set; }
        //public string UserName { get; set; }
        public string PhoneNo { get; set; }
        public string DeviceNumber { get; set; }

        public string Version { get; set; }

        public string Browser { get; set; }

        public string Platform { get; set; }

        public string manufacturer { get; set; }

        public string model { get; set; }

        public string operatingSystem { get; set; }

        public string osVersion { get; set; }

        public string BrowserVersion { get; set; }

    }
    public class LoginWithPin_Req
    {
        public string PhoneNo { get; set; }
        //public string TokenNo { get; set; }
        public string UserName { get; set; }
        public string PIN { get; set; }
        public bool isWeb { get; set; }
        public bool isMobile { get; set; }
        public string DeviceNumber { get; set; }

        public string Version { get; set; }

        public string Browser { get; set; }

        public string Platform { get; set; }

        public string manufacturer { get; set; }

        public string model { get; set; }

        public string operatingSystem { get; set; }

        public string osVersion { get; set; }

        public string BrowserVersion { get; set; }

        public string Captcha { get; set; }
    }

    public class VerifyPhoneNo_Req
    {
        public string PhoneNo { get; set; }

    }

    public class VerifyPhoneNo_Resp
    {
        public int? ID { get; set; }
       
        public string Message { get; set; }

    }

    public class LoginCaptcha
    {
        public string PhoneNo { get; set; }

        public string Captcha { get; set; }
    }
    
}
