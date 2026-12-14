using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSEStockJobNew
{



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
        public float BBuy_Qty { get; set; }
        public float BBuy_Price { get; set; }
        public float BSell_Qty { get; set; }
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

    public class NewBSEAPIResponse
    {
        public bool success { get; set; }
        public DatumBSE[] data { get; set; }
        public string message { get; set; }
    }

    public class DatumBSE
    {
        public string XCHNG { get; set; }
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


    public class Rootobject
    {
        public Price[] prices { get; set; }
        public bool isPending { get; set; }
        public int firstTradeDate { get; set; }
        public string id { get; set; }
        public Timezone timeZone { get; set; }
        public Eventsdata[] eventsData { get; set; }
    }

    public class Timezone
    {
        public int gmtOffset { get; set; }
    }

    public class Price
    {
        public long date { get; set; }
        public float? open { get; set; }
        public float? high { get; set; }
        public float? low { get; set; }
        public float? close { get; set; }
        public Int64? volume { get; set; }
        public float? adjclose { get; set; }
        public float amount { get; set; }
        public string type { get; set; }
        public float data { get; set; }
    }

    public class Eventsdata
    {
        public float amount { get; set; }
        public int date { get; set; }
        public string type { get; set; }
        public float data { get; set; }
    }

    //public class StockPrice
    //{
    //    public DateTime Date { get; set; }
    //    public double? NSEOpening { get; set; }
    //    public double? NSEClosing { get; set; }
    //    public long? NSEVolume { get; set; }
    //    public double? BSEOpening { get; set; }
    //    public double? BSEClosing { get; set; }
    //    public long? BSEVolume { get; set; }
    //    public double? FMV { get; set; }
    //}

    public class StockPrice
    {
        public DateTime Date { get; set; }
        public DateTime NSEUpd_Time { get; set; }
        public DateTime BSEUpd_Time { get; set; }
        public double? BSEHigh_Price { get; set; }
        public double? BSELow_Price { get; set; }

        public double? NSEHigh_Price { get; set; }
        public double? NSELow_Price { get; set; }

        public double? NSEOpening { get; set; }
        public double? NSEClosing { get; set; }
        public long? NSEVolume { get; set; }
        public double? BSEOpening { get; set; }
        public double? BSEClosing { get; set; }
        public long? BSEVolume { get; set; }
        public double? FMV { get; set; }
        public string Email { get; set; }
        public bool IsSent { get; set; }

    }


    public class FMVMailer
    {
        public string[] Email { get; set; }

        public bool IsSent { get; set; }

        public string Date { get; set; }

        public string Message { get; set; }
    }

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class response
    {

        private responseData dataField;

        private string typeField;

        /// <remarks/>
        public responseData data
        {
            get
            {
                return this.dataField;
            }
            set
            {
                this.dataField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class responseData
    {

        private responseDataCompany companyField;

        /// <remarks/>
        public responseDataCompany company
        {
            get
            {
                return this.companyField;
            }
            set
            {
                this.companyField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class responseDataCompany
    {

        private string compnameField;

        private responseDataCompanyQuote quoteField;

        /// <remarks/>
        public string compname
        {
            get
            {
                return this.compnameField;
            }
            set
            {
                this.compnameField = value;
            }
        }

        /// <remarks/>
        public responseDataCompanyQuote quote
        {
            get
            {
                return this.quoteField;
            }
            set
            {
                this.quoteField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class responseDataCompanyQuote
    {

        private decimal prevcloseField;

        private responseDataCompanyQuoteLtpdetails ltpdetailsField;

        private ushort hi_52_wkField;

        private string hi_52_wk_dateField;

        private decimal lo_52_wkField;

        private string lo_52_wk_dateField;

        private byte bbuy_qtyField;

        private byte bbuy_priceField;

        private ushort bsell_qtyField;

        private decimal bsell_priceField;

        /// <remarks/>
        public decimal prevclose
        {
            get
            {
                return this.prevcloseField;
            }
            set
            {
                this.prevcloseField = value;
            }
        }

        /// <remarks/>
        public responseDataCompanyQuoteLtpdetails ltpdetails
        {
            get
            {
                return this.ltpdetailsField;
            }
            set
            {
                this.ltpdetailsField = value;
            }
        }

        /// <remarks/>
        public ushort hi_52_wk
        {
            get
            {
                return this.hi_52_wkField;
            }
            set
            {
                this.hi_52_wkField = value;
            }
        }

        /// <remarks/>
        public string hi_52_wk_date
        {
            get
            {
                return this.hi_52_wk_dateField;
            }
            set
            {
                this.hi_52_wk_dateField = value;
            }
        }

        /// <remarks/>
        public decimal lo_52_wk
        {
            get
            {
                return this.lo_52_wkField;
            }
            set
            {
                this.lo_52_wkField = value;
            }
        }

        /// <remarks/>
        public string lo_52_wk_date
        {
            get
            {
                return this.lo_52_wk_dateField;
            }
            set
            {
                this.lo_52_wk_dateField = value;
            }
        }

        /// <remarks/>
        public byte bbuy_qty
        {
            get
            {
                return this.bbuy_qtyField;
            }
            set
            {
                this.bbuy_qtyField = value;
            }
        }

        /// <remarks/>
        public byte bbuy_price
        {
            get
            {
                return this.bbuy_priceField;
            }
            set
            {
                this.bbuy_priceField = value;
            }
        }

        /// <remarks/>
        public ushort bsell_qty
        {
            get
            {
                return this.bsell_qtyField;
            }
            set
            {
                this.bsell_qtyField = value;
            }
        }

        /// <remarks/>
        public decimal bsell_price
        {
            get
            {
                return this.bsell_priceField;
            }
            set
            {
                this.bsell_priceField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class responseDataCompanyQuoteLtpdetails
    {

        private decimal ltpField;

        private string datetimeField;

        private decimal dayabschangeField;

        private decimal perchangeField;

        private decimal openField;

        private decimal highField;

        private decimal lowField;

        private uint totalvolumeField;

        /// <remarks/>
        public decimal ltp
        {
            get
            {
                return this.ltpField;
            }
            set
            {
                this.ltpField = value;
            }
        }

        /// <remarks/>
        public string datetime
        {
            get
            {
                return this.datetimeField;
            }
            set
            {
                this.datetimeField = value;
            }
        }

        /// <remarks/>
        public decimal dayabschange
        {
            get
            {
                return this.dayabschangeField;
            }
            set
            {
                this.dayabschangeField = value;
            }
        }

        /// <remarks/>
        public decimal perchange
        {
            get
            {
                return this.perchangeField;
            }
            set
            {
                this.perchangeField = value;
            }
        }

        /// <remarks/>
        public decimal open
        {
            get
            {
                return this.openField;
            }
            set
            {
                this.openField = value;
            }
        }

        /// <remarks/>
        public decimal high
        {
            get
            {
                return this.highField;
            }
            set
            {
                this.highField = value;
            }
        }

        /// <remarks/>
        public decimal low
        {
            get
            {
                return this.lowField;
            }
            set
            {
                this.lowField = value;
            }
        }

        /// <remarks/>
        public uint totalvolume
        {
            get
            {
                return this.totalvolumeField;
            }
            set
            {
                this.totalvolumeField = value;
            }
        }
    }


    class NSEStock
    {
    }
}
