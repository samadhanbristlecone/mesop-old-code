using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPLDAP.Models
{
    public class UserDetails
    {
        public int? ID { get; set; }
        public string EmpName { get; set; }
        public string EmpID { get; set; }
        public bool? isSuccessful { get; set; }
        public bool? isFirstTimeLogin { get; set; }
        public string SuccessMessage { get; set; }
        public string Designation { get; set; }
        public string LoginId { get; set; }
        public string ProfilePicture { get; internal set; }
        public List<GetRole> GetRole { get; set; }
        public string Message { get; set; }
        public bool? isPinSet { get; set; }
        public string ErrorMsg { get; set; }
        public bool? IsDefault { get; set; }
        public bool? IsNRI { get; set; }
        public bool? IsITAvailable { get; set; }
        public bool? IsPGAvailable { get; set; }
        public bool? IsDesignated { get; set; }        
        public bool? IsDematAllowed { get; set; } //FOR demat pop up on dashboard sprint 2
        public bool? IsTradingWindowClosureActive { get; set; }
        public string TradingWindowClosureText { get; set; }
        public bool? IsBenAvailable { get; set; }
        public string BenAvailableText { get; set; }
    }

    public class GetRole
    {
        public int RoleId { get; set; }
        public string Role { get; set; }

    }

}