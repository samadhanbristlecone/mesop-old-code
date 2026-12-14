using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class PreClearanceGetModel
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string UserId { get; set; }
    }

    public class ApplyClearanceGetModel : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNumber { get; set; }
        public int NoOfShares { get; set; }
    }

    public class PreClearanceData
    {
        public string SharedAlloted { get; set; }
        public string SharesCleared { get; set; }
        public string PendingShares { get; set; } 
        public string BalanceNotApproved { get; set; }
    }

    public class UserDematDetails
    {
        public string PermanentAddress { get; set; }
        public string DepositoryName { get; set; }
        public string DPIDNo { get; set; }
        public string DepositoryParticipantsName { get; set; }
        public string ClientID { get; set; }
    }

    public class ConfirmClearanceModel
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNumber { get; set; }
        public int NoOfShares { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PermanentAddress { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string DepositoryName { get; set; }
        public int DPIDNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string DepositoryParticipantsName { get; set; }
        public int ClientID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string CreatedBy { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Message { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PDFBase64String { get; set; }
    }


    //public class PreClearancePDF
    //{
    //    public string Message { get; set; }
    //    public string PDFBase64String { get; set; }
    //}

    public class EmployeeBasicDetailsResp
    {

        public string EmpID { get; set; }
        public string Designation { get; set; }
        public string Country { get; set; }
        public string Location { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string ResidentialStatus { get; set; }
        public string PermanentAddress { get; set; }
        public string PermanentPincode { get; set; }
        public string CommunicationAddress { get; set; }
        public string CommunicationPincode { get; set; }
        public bool CommunicationFlag { get; set; }
        public string PANno { get; set; }
        public string Entity { get; set; }
        public string EntityName { get; set; }
        public string DIN { get; set; }
    }

}