using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GenieAPI.Models
{
    public class GenieDemat
    {
        public class DematAccount
        {
            public int? DepositoryID { get; set; }
            public int? DematID { get; set; }

            public string TokenID { get; set; }
            public Boolean? Status { get; set; }

            public string DematAccountType { get; set; }

            public string DepositoryParticipantName { get; set; }

            public string DPIDNo { get; set; }

            public string ClientID { get; set; }

            public string AccountNo { get; set; }
            public Boolean IsActive { get; set; }
            public int? ConfirmationStatus { get; set; }
            [Newtonsoft.Json.JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ConfirmationDate { get; set; }
            public bool? AccountStatusUpdated { get; set; }

            public string LastEntryStatus { get; set; }

            //public string UploadFile { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? StartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? EndDate { get; set; }
        }
            public class StockPrice
            {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? Date { get; set; }
                //public DateTime NSEUpd_Time { get; set; }
                //public DateTime BSEUpd_Time { get; set; }
                //public decimal? BSEHigh_Price { get; set; }
                //public decimal? BSELow_Price { get; set; }

                //public decimal? NSEHigh_Price { get; set; }
                //public decimal? NSELow_Price { get; set; }

                //public decimal? NSEOpening { get; set; }
                //public decimal? NSEClosing { get; set; }
                //public long? NSEVolume { get; set; }
                //public decimal? BSEOpening { get; set; }
                //public decimal? BSEClosing { get; set; }
                //public long? BSEVolume { get; set; }
                public decimal? FMV { get; set; }

            }
        public class Stock
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? updtime;
            public string Email { get; set; }
            public string NSEUpd_Time { get; set; }
            public string BSEUpd_Time { get; set; }
            public string BSEHigh_Price { get; set; }
            public string BSELow_Price { get; set; }
            public string resopening { get; set; }
            public string resclosing { get; set; }
            public string reshigh { get; set; }
            public string reslow { get; set; }
            public string exchange { get; set; }
            public double? FMV { get; set; }
           
        }
        public class NewBSEAPIResponse
        {
            public bool success { get; set; }
            public DatumBSE[] data { get; set; }
            public string message { get; set; }
        }
        public class DatumBSE
        {
            public string XCHNG { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime Upd_Time { get; set; }
            public float Open_Price { get; set; }
            public float High_Price { get; set; }
            public float Low_Price { get; set; }
            public float price { get; set; }
            public float bbuy_qty { get; set; }
            public float bbuy_price { get; set; }
            public float bsell_qty { get; set; }
            public float bsell_price { get; set; }
            public float Value { get; set; }
            public float OldPrice { get; set; }
            public float Pricediff { get; set; }
            public float change { get; set; }
            public float Trd_Qty { get; set; }
            public float Volume { get; set; }
            public float HI_52_WK { get; set; }
            public float LO_52_WK { get; set; }
            public DateTime H52DATE { get; set; }
            public DateTime L52DATE { get; set; }
            public float Trd_Value { get; set; }
            public string sc_group { get; set; }
            public string CompLname { get; set; }
            public string Sc_code { get; set; }
            public string ListInfo { get; set; }
            public float B52HighAdj { get; set; }
            public float b52LowAdj { get; set; }
            public string isin { get; set; }
            public string symbol { get; set; }
        }
        public class NewNSEAPIResponse
        {
            public bool success { get; set; }
            public DatumNSE[] data { get; set; }
            public string message { get; set; }
        }
        public class DatumNSE
        {
            public string XCHNG { get; set; }
            public DateTime Upd_Time { get; set; }
            public float open_Price { get; set; }
            public float High_Price { get; set; }
            public float Low_Price { get; set; }
            public float Price { get; set; }
            public int BBuy_Qty { get; set; }
            public float BBuy_Price { get; set; }
            public int BSell_Qty { get; set; }
            public float BSell_Price { get; set; }
            public float Total_Trade { get; set; }
            public float Value { get; set; }
            public float Volume { get; set; }
            public float Oldprice { get; set; }
            public float PriceDiff { get; set; }
            public float change { get; set; }
            public int Net_TrdQty { get; set; }
            public float HI_52_WK { get; set; }
            public float LO_52_WK { get; set; }
            public DateTime H52DATE { get; set; }
            public DateTime L52DATE { get; set; }
            public string sc_group { get; set; }
            public string CompLname { get; set; }
            public string Sc_code { get; set; }
            public string ListInfo { get; set; }
            public float B52HighAdj { get; set; }
            public float b52LowAdj { get; set; }
            public string isin { get; set; }
            public string symbol { get; set; }
        }
    }
}