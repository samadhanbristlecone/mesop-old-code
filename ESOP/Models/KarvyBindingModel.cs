using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class KarvyBindingModel
    {
        public class KarvyResponse
        {
            public string Message { get; set; }
            public string Errors { get; set; }
            //public string Custom { get; set; }
            public List<KarvyComparisionReport> KarvyComparisionReports { get; set; }
            //public List<KarvyHoldingReport> KarvyHoldingReports { get; set; }
        }
        public class Karvyreq
        {
            public string UploadExcel { get; set; }

        }


    }
    public class KarvyInput
    {
        public int PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SearchVal { get; set; }
        public string ViolationAmount { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string EmpOrPanNo { get; set; }
        public string SearchType { get; set; }
    }

    public class KarvyResponse
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
    }
    public class KarvyTxn
    {
        public int ID { get; set; }
        public Nullable<int> ComarisionID { get; set; }
        public Nullable<System.DateTime> TransactionDate { get; set; }
        public string TransactionAmount { get; set; }
        public string Bought { get; set; }
        public string Sold { get; set; }
    }
    public class KarvyReport
    {
        public int Serial { get; set; }
        public int ID { get; set; }
        public string DPID { get; set; }
        public string CLID { get; set; }
        public string Name { get; set; }
        public string JT1 { get; set; }
        public string JT2 { get; set; }
        public string MCode { get; set; }
        public string PAN_No { get; set; }
        public Nullable<System.DateTime> TransactionDate { get; set; }
        public string TransactionAmount { get; set; }
        public Nullable<System.DateTime> TransactionEndDate { get; set; }
        public string TransactionEndAmount { get; set; }
        public string Bought { get; set; }
        public string Sold { get; set; }
        public string Holding { get; set; }
        public Boolean? DeclarationDone { get; set; }
    }
    public class KarvyData
    {
        public int ID { get; set; }
        public string DPID { get; set; }
        public string CLID { get; set; }
        public string Name { get; set; }
        public string JT1 { get; set; }
        public string JT2 { get; set; }
        public string MCode { get; set; }
        public string PAN_No { get; set; }
        public List<KarvyTxn> karvyTxns { get; set; }
    }
    public class DematAccount_Req
    {

        public string TokenNo { get; set; }
    }
    public class DematAccount_Resp
    {
        public string TokenNo { get; set; }
        public string DematAccountType { get; set; }
        public string AccountNo { get; set; }
        public string DepositoryParticipantsName { get; set; }
    }

    public class KarvyAskForDeclarationInput
    {
        public List<KarvyAskForDeclarationInputFinal> AskForDeclarationInput { get; set; }
        public string Remark { get; set; }
        public string CreatedBy { get; set; }
        public string ViolationType { get; set; }
        public int ViolationStatusID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class KarvyAskForDeclarationInputFinal
    {
        public int Serial { get; set; }
        public int ID { get; set; }
        public string DPID { get; set; }
        public string CLID { get; set; }
        public string Name { get; set; }
        public string JT1 { get; set; }
        public string JT2 { get; set; }
        public string MCode { get; set; }
        public string PAN_No { get; set; }
        public Nullable<DateTime> TransactionDate { get; set; }
        public string TransactionAmount { get; set; }
        public Nullable<DateTime> TransactionEndDate { get; set; }
        public string Bought { get; set; }
        public string Sold { get; set; }

    }

    public class ViolationSummaryInput
    {
        public int PageNo { get; set; }
        public string EmpID { get; set; }
    }

    public class ViolationSummary
    {
        public int Serial { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public string EmpID { get; set; }
        public string PAN_No { get; set; }
        public string ViolationType { get; set; }
        public int ViolationStatusID { get; set; }
        public string ViolationStatusName { get; set; }
        public int RID { get; set; }
        public string EmpName { get; set; }
        public string RelPAN { get; set; }
        public string RelName { get; set; }
        public string RelID { get; set; }

    }

    public class UpdateViolationStatusInput
    {       
        public string CreatedBy { get; set; }
        public string Remark { get; set; }
        public int ViolationStatusID { get; set; }       
        public string PAN_No { get; set; }
        public int RID { get; set; }
        public string DocumentFileName { get; set; }
    }

    public class ViolationSummaryDetailsInput
    {
        public int PageNo { get; set; }
        public int RID { get; set; }
    }

    public class ViolationSummaryDetails
    {
        public int Serial { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public int ViolationStatusID { get; set; }
        public string ViolationStatusName { get; set; }
        public string Remark { get; set; }
        public string PAN_No { get; set; }
        public string DocumentFileName { get; set; }
    }

    public class ClosingValueReq
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public Decimal ClosingValue { get; set; }
    }

    public class KarvyDataUpload
    {
        public string DPID { get; set; }
        public string CLID { get; set; }
        public string Name { get; set; }
        public string JT1 { get; set; }
        public string JT2 { get; set; }
        public string MCode { get; set; }
        public string PAN_No { get; set; }
        public DateTime? TransactionDate { get; set; }
        //public string TransactionAmount { get; set; }
        public string Holding { get; set; }
    }

    public class KarvyDataUploadInput
    {
        public string ClosingValue { get; set; }
        public KarvyDataUpload[] KarvyDataToUpload { get; set; }
    }

    public class ViolationAlertDetail
    {
        public int ID { get; set; }
        public string EmpID { get; set; }
        public string TransactionAmount { get; set; }
        public string Bought { get; set; }
        public string Sold { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string EmpName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class KarvyXLIndx
    {
        public const int DPID = 0, CLID = 1, NAME = 2, JT1 = 3, JT2 = 4, MCODE = 5, PAN_NO = 6, HOLDING = 7, TRANSACTION_DATE = 8;
    }


}