using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class PreClearanceGetModel 
    {
        public string UserId { get; set; }
    }

    public class ApplyClearanceGetModel : BaseClass
    {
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
        public string TokenNumber { get; set; }
        public int NoOfShares { get; set; }
        public string PermanentAddress { get; set; }
        public string DepositoryName { get; set; }
        public int DPIDNo { get; set; }
        public string DepositoryParticipantsName { get; set; }
        public int ClientID { get; set; }
        public string CreatedBy { get; set; }

        public string Message { get; set; }
        public string PDFBase64String { get; set; }
    }


    //public class PreClearancePDF
    //{
    //    public string Message { get; set; }
    //    public string PDFBase64String { get; set; }
    //}

    
}