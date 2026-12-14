using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{

    public class TradingWindowClosureSchedule
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
    public class TradeModel
    {
        public string Name { get; set; }
    }
       
        public class InsertTradeReq
        {
        public int? Serial { get; set; }
        public int? PageNo { get; set; }
            public string TokenNumber { get; set; }
            public string UserName { get; set; }
            public string DeviceNumber { get; set; }
            public bool IsMobile { get; set; }
            public bool IsWeb { get; set; }
            public int? Trade_Id { get; set; }
        [JsonProperty(PropertyName = "nooptions")]
        public long? NoOfSharesTraded { get; set; }
        [JsonProperty(PropertyName = "tradedate")]
        public DateTime? Trade_Transactiondate { get; set; }
        [JsonProperty(PropertyName = "tranvalue")]
        public long? TransactionValue { get; set; }
        [JsonProperty(PropertyName = "typeoftrade")]
        public string Doctype { get; set; }
            public string DocName { get; set; }
        public string DocURL { get; set; }
        public int? status { get; set; }
            public bool isactive { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public string SecreterialRemarks { get; set; }
            public DateTime? Createddate { get; set; }
            public string CreatedBy { get; set; }
            public string ModifiedBy { get; set; }
            public DateTime? ModifiedDate { get; set; }
            public string appliedfor { get; set; }
        [JsonProperty(PropertyName = "relname")]
        public string GiftReceiverName { get; set; }
        [JsonProperty(PropertyName = "relrelation")]
        public string GiftReceiverRelationShip { get; set; }
        [JsonProperty(PropertyName = "cltid")]
        public string AtoATransfer_ClientID { get; set; }
        [JsonProperty(PropertyName = "cltdpid")]
        public string AtoATransfer_DPID { get; set; }
        [JsonProperty(PropertyName = "relpan")]
        public string PanCard { get; set; }
        public string EmployeeName { get; set; }
    }

    public class InsertTradeRes
    {
        public string Status { get; set; }
    }

}