using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class AccountDetails
    {
        public string PANno { get; set; }
        public string AadharNo { get; set; }
       // public int? DepositoryID { get; set; }
       // public string DematAccountType { get; set; }
        public int? BankAccTypeID { get; set; }
        public int? FinancialInstID { get; set; }
       // public string DepositoryParticipantsName { get; set; }
       // public string DPIDNo { get; set; }
        public string BackoutterminationNo { get; set; }
        public Boolean? BackoutterminationFlag { get; set; }
       // public string ClientID { get; set; }
       // public string AccountNo { get; set; }
        public int Entity { get; set; }
       // public string Entity { get; set; }//(Current Company Name)
       // public int? ConfirmationStatus { get; set; }
       // public DateTime ConfirmationDate { get; set; }        
        //public string NameDPRecord { get; set; }
        public int? CostCenter { get; set; }
        public List<Nominee> nominee { get; set; }
        public DematAccount dematAcc { get; set; }

    }

    public class UserDetails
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
        public List<iGetRole> GetRole { get; set; }

        public string Message { get; set; }
        //public bool IsAuthenticated { get; set; }
    }

    public class iGetRole
    {
        public int RoleId { get; set; }
        public string Role { get; set; }

    }

    public class iLDAP
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string DeviceNumber { get; set; }
    }

}