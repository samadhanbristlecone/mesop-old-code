using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPLDAP.Models
{
    public class SAPIntegrationModel
    {
        public class SAPTaxItem
        {
            public string pernr { get; set; }
            public string exercise_num { get; set; }
            public string exercise_date { get; set; }
            public string date1 { get; set; }
            public string perq_value { get; set; }
            public string esop_adj { get; set; }
            public string esop_vol_tax { get; set; }
            public string esop_emp_name { get; set; }
            public string currency { get; set; }
        }
        public class PendingSAPTaxUpdation
        {
            public int? TotalRows { get; set; }
            public string Name { get; set; }
            public string TokenNumber { get; set; }
            public string Entity { get; set; }
            public string ExerciseNumber { get; set; }
            public decimal ExerciseAmount { get; set; }
            public decimal PerquisiteValue { get; set; }
            public decimal PerquisiteTax { get; set; }
            public DateTime ExerciseDate { get; set; }
        }

        public class SAPTaxItemResponse
        {
            public int pernr { get; set; }
            public string date1 { get; set; }
            public float perqValue { get; set; }
            public float esopAdj { get; set; }
            public string esopEmpName { get; set; }
            public string currency { get; set; }
            public string exerciseNum { get; set; }
            public string exercise_date { get; set; }
            public string sapStatusType { get; set; }
            public string sapStatusMesg { get; set; }
        }
        public class SAPEmpData
        {
            public string entity { get; set; }
            public string vorna { get; set; }

            public string zzmnm { get; set; }

            public string nachn { get; set; }

            public int pernr { get; set; }

            public string plstx { get; set; }

            public string doj { get; set; }

            public string ptext { get; set; }

            public string gblnd { get; set; }

            public string ftext { get; set; }

            public string status { get; set; }

            public string sepDate { get; set; }

            public string mgtxt { get; set; }

            public string butxt { get; set; }

            public string orgtx { get; set; }

            public string lwd { get; set; }

            public string ltext { get; set; }

            public string werks { get; set; }

            public string btext { get; set; }

            public string contNo { get; set; }

            public string offEmail { get; set; }

            public string altMob { get; set; }

            public string email { get; set; }

            public string panno { get; set; }

            public string permAdd { get; set; }

            public string commAdd { get; set; }

            public string land1 { get; set; }

            public string sname { get; set; }

            public string fname { get; set; }

            public string iemp { get; set; }

            public string sbu { get; set; }

            public string taxslab { get; set; }

            public string kostl { get; set; }
            public string landx50 { get; set; }
            public string taxincom { get; set; }
            public string ageCode { get; set; }
            public string regime { get; set; }
            public string dateOfBirth { get; set; }
            public string designation { get; set; }
        }

        public class PostTaxDeductedTillDateRequest
        {
            public int pernr { get; set; }
            public string wagetype { get; set; }
            public string year { get; set; }
            public double totalamount { get; set; }
            public int? latest_fpper { get; set; }
        }

        public class SAPResponse
        {
            public int ID { get; set; }
            public object ResponseData { get; set; }
            public string Message { get; set; }
        }
        public class SAPType
        {
            public string Type { get; set; }
        }

        public class SAPGetPaymentDeatils
        {
            public long? TotalNoOfOption { get; set; }
            public decimal? TotalAmount { get; set; }
            public decimal? ExercisePrice { get; set; }
            public string LotName { get; set; }
            public DateTime CreatedOn { get; set; }
            public string GLCode { get; set; }
        }
        public class SAPGetChequeDetails
        {
            public string CompanyCode { get; set; }
            public string DocumentType { get; set; }
            public DateTime DocumentDate { get; set; }
            public DateTime PostingDate { get; set; }
            public string CurrencyCode { get; set; }
            public string DocumentHeader { get; set; }
            public string ReferenceKey { get; set; }
            public string DebitCreditIndicator { get; set; }
            public string GeneralLedgerAccount { get; set; }
            public string AssignmentField { get; set; }
            public string ItemText { get; set; }
            public string ProfitCenter { get; set; }
            public string AmountInDocumentCurrency { get; set; }
            public string CostCenter { get; set; }
            public string Segment { get; set; }
        }
    }
}