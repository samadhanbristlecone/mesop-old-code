using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class FMVBindingModel
    {
        public class ValueForNSEBSE
        {
            public decimal? NSEOpening { get; set; }
            public decimal? NSEClosing { get; set; }
            public Int64? NSEVolume { get; set; }
            public decimal? BSEOpening { get; set; }
            public decimal? BSEClosing { get; set; }
            public Int64? BSEVolume { get; set; }
            public decimal? FMV { get; set; }
            public DateTime? Date { get; set; }

        }

        public class ValueForFMV :BaseClass
        {
            public decimal? OpeningPrice { get; set; }
            public decimal? ClosingPrice { get; set; }
            //public decimal? FMV { get; set; }
            public int CreatedBy { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
            public string type { get; set; }
            public DateTime? FMVDate { get; set; }
        }
        public class GetFMVData : BaseClass
        {
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
        }
        public class ValueForFMVRNew
        {
            public decimal? OpeningPrice { get; set; }
            public decimal? ClosingPrice { get; set; }
            public decimal FMV { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string type { get; set; }
            public DateTime FMVDate { get; set; }
            public bool LastWorkingMarketClosing { get; set; }
            public decimal? LastFMV { get; set; }
        }
        public class ValueForFMVR
        {
            public decimal? OpeningPrice { get; set; }
            public decimal? ClosingPrice { get; set; }
            public decimal? FMV { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
            public string type { get; set; }
            public DateTime? FMVDate { get; set; }
            public bool LastWorkingMarketClosing { get; set; }
            public decimal? LastFMV { get; set; }
        }
        public class FMVresponse
        {
            public string message { get; set; }
            public decimal? FMV { get; set; }
        }

        public class GetFMVD : BaseClass
        {
            //public DateTime todaysDate { get; set; }
        }

        public class GetAllFmvList
        {
            public decimal? OpeningPrice { get; set; }
            public decimal? ClosingPrice { get; set; }
            public decimal? FMV { get; set; }
            public int CreatedBy { get; set; }
            public string type { get; set; }
            public DateTime? FMVDate { get; set; }
        }

        public class ListResponse
        {
            public int ID { get; set; }
            public object ResponseData { get; set; }
            public string Message { get; set; }
            public int Count { get; set; }
        }
    }
}