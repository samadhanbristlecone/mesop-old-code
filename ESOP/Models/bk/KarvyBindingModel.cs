using System;
using System.Collections.Generic;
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
        public string SearchVal { get; set; }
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
}