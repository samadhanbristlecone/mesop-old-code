using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Runtime.Serialization;
//using System.Web;



namespace ESOP.Models
{
    public class Account
    {
        public string Date { get; set; }

        public string indicator { get; set; }

        public string SrNo { get; set; }

        public string CompanyCode { get; set; }

        public string DocumentType { get; set; }

        public string DocumentDate { get; set; }

        public string PostingDate { get; set; }

        public string CurrencyCode { get; set; }

        public string DocumentHeaderText { get; set; }

        public string ReferenceKey { get; set; }

        public string Username { get; set; }

        public string TransactionCode { get; set; }

        public string DebitCredit_Indicator { get; set; }

        public string GeneralLedger_Account { get; set; }

        public string AssignmentField { get; set; }

        public string ItemText { get; set; }

        public string ProfitCenter { get; set; }

        public string Amount_in_currency { get; set; }

        public string CostCenter { get; set; }

        public string ReversalPostingDate { get; set; }

    }

    public class AccountRequest
    {
        [JsonProperty("Date")]
        public string Date { get; set; }

        [JsonProperty("Indicator")]
        public string Indicator { get; set; }
    }

    public class Accountdata_request
    {
        public string request { get; set; }
    }

}