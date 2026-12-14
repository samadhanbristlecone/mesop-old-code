using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public  class StockDataNew
    {
        public int Id { get; set; }
        public System.DateTime Date { get; set; }
        public decimal Open { get; set; }
        public decimal Close { get; set; }
        public decimal Low { get; set; }
        public decimal High { get; set; }
        
    }

    public class StockDataJson
    {
        public Dataset dataset { get; set; }
    }

    public class Dataset
    {
        public int id { get; set; }
        public string dataset_code { get; set; }
        public string database_code { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public DateTime refreshed_at { get; set; }
        public string newest_available_date { get; set; }
        public string oldest_available_date { get; set; }
        public string[] column_names { get; set; }
        public string frequency { get; set; }
        public string type { get; set; }
        public bool premium { get; set; }
        public object limit { get; set; }
        public object transform { get; set; }
        public object column_index { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public object[][] data { get; set; }
        public object collapse { get; set; }
        public object order { get; set; }
        public int database_id { get; set; }
    }

    public class TodayStockData
    {
        public DateTime Date { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Last { get; set; }
        public decimal Close { get; set; }
        public decimal TotalTradeQuantity { get; set; }
        public decimal Turnover { get; set; }

    }
    public class StockDataResult
    {
        public DateTime Date { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public decimal Last { get; set; }
        public decimal TotalTradeQuantity { get; set; }       

    }

    public class GetStockData : BaseClass
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

}