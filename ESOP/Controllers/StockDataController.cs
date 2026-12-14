using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System.Collections;
using System.Data.SqlClient;
using System.Data.Entity;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1,2,3,4,5,6,7,8,9,10,11 })]
    public class StockDataController : ApiController
    {
        esopdbEntities db = new esopdbEntities();


        [HttpPost]
        public IHttpActionResult GetTodayStockResult([FromBody]BaseClass baseClass)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    StockDataResult stockResp = new StockDataResult();
                    var stock = db.MnMStocks.Where(x => DbFunctions.TruncateTime(x.CreatedDate) == DbFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();
                    if (stock != null)
                    {
                        stockResp.Open = Convert.ToDecimal(stock.OpenPrice);
                        stockResp.High = Convert.ToDecimal(stock.HighPrice);
                        stockResp.Low = Convert.ToDecimal(stock.LowPrice);
                        stockResp.Close = Convert.ToDecimal(stock.CurrentClosePrice);
                        stockResp.TotalTradeQuantity = Convert.ToDecimal(stock.Volume);
                        stockResp.Last = Convert.ToDecimal(stock.BidPrice);
                        stockResp.Date = Convert.ToDateTime(stock.CreatedDate);
                    }
                    return Ok(stockResp);
                }
                //try
                //{
                //    StringBuilder SBURL = new StringBuilder();
                //    SBURL.Append("https://www.moneycontrol.com/india/stockpricequote/auto-cars-jeeps/mahindramahindra/MM");
                //    string URL = SBURL.ToString();


                //    WebClient wc = new WebClient();
                //    string strHTML = wc.DownloadString(URL);
                //    HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                //    doc.LoadHtml(strHTML);
                //    TodayStockData stockData = new TodayStockData();
                //    stockData.Date = DateTime.Now;
                //    stockData.Open = Convert.ToDecimal(doc.DocumentNode.SelectNodes("//div[contains(@id,'b_open')]")[0].InnerText);
                //    stockData.High = Convert.ToDecimal(doc.DocumentNode.SelectNodes("//span[contains(@id,'b_high_sh')]")[0].InnerText);
                //    stockData.Low = Convert.ToDecimal(doc.DocumentNode.SelectNodes("//span[contains(@id,'b_low_sh')]")[0].InnerText);
                //    stockData.Last = Convert.ToDecimal(doc.DocumentNode.SelectNodes("//span[contains(@id,'Bse_Prc_tick')]")[0].InnerText);
                //    stockData.Close = Convert.ToDecimal(doc.DocumentNode.SelectNodes("//div[contains(@id,'b_prevclose')]")[0].InnerText);
                //    stockData.TotalTradeQuantity = Convert.ToDecimal(doc.DocumentNode.SelectNodes("//span[contains(@id,'bse_volume')]")[0].InnerText);
                //    stockData.Turnover = Convert.ToDecimal(0);

                //    return Ok(stockData);
                //}
                //catch (Exception ex)
                //{
                //    return InternalServerError();
                //}
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }

            }

        }


        public int SaveStockDate()
        {
            string StockDataApiKey = System.Configuration.ConfigurationManager.AppSettings["StockDataApiKey"];
            //   string StockDataApiKey = "hCFjN1KoW4Uy_VRA7rXs";
            StringBuilder SBURL = new StringBuilder();
            string StartDate;
            DateTime d1 = DateTime.Now.Date.AddDays(-4);
            if (d1.DayOfWeek == DayOfWeek.Sunday)
            {
                StartDate = DateTime.Now.Date.AddDays(-3).ToString("yyyy-MM-dd");
            }
            else if (d1.DayOfWeek == DayOfWeek.Saturday)
            {
                StartDate = DateTime.Now.Date.AddDays(-2).ToString("yyyy-MM-dd");
            }
            else
            {
                StartDate = DateTime.Now.Date.AddDays(-4).ToString("yyyy-MM-dd");
            }

            SBURL.Append("https://www.quandl.com/api/v3/datasets/NSE/MM.json?api_key=").Append(StockDataApiKey).Append("&start_date=").Append(StartDate).Append("&end_date=").Append(StartDate);
            string URL = SBURL.ToString();

            WebClient wc = new WebClient();
            string strJSON = wc.DownloadString(URL);
            StockDataJson obj = new StockDataJson();
            obj = JsonConvert.DeserializeObject<StockDataJson>(strJSON);
            StockData stockData = new StockData();
            if (obj.dataset.data.Length > 0)
            {
                stockData.Date = Convert.ToDateTime(obj.dataset.data[0][0]);
                stockData.Open = Convert.ToDecimal(obj.dataset.data[0][1]);
                stockData.High = Convert.ToDecimal(obj.dataset.data[0][2]);
                stockData.Low = Convert.ToDecimal(obj.dataset.data[0][3]);
                stockData.Last = Convert.ToDecimal(obj.dataset.data[0][4]);
                stockData.Close = Convert.ToDecimal(obj.dataset.data[0][5]);
                stockData.TotalTradedQuantity = Convert.ToDecimal(obj.dataset.data[0][6]);
                stockData.Turnover = Convert.ToDecimal(obj.dataset.data[0][7]);
                stockData.CreatedDate = DateTime.Now;
                stockData.ModifiedDate = DateTime.Now;
                stockData.CreatedBy = 1;
                stockData.ModifiedBy = 1;


                esopdbEntities entities = new esopdbEntities();
                entities.StockDatas.Add(stockData);
                entities.SaveChanges();

            }


            return 1;

        }


        [ActionName("GetStockData")]
        [HttpPost]
        public IHttpActionResult GetStockData([FromBody] GetStockData getStockData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    //string StockDataApiKey = System.Configuration.ConfigurationManager.AppSettings["StockDataApiKey"];
                    ////   string StockDataApiKey = "hCFjN1KoW4Uy_VRA7rXs";
                    //StringBuilder SBURL = new StringBuilder();
                    //string StartDate;
                    //DateTime d1 = DateTime.Now.Date.AddDays(-4);
                    //if (d1.DayOfWeek == DayOfWeek.Sunday)
                    //{
                    //    StartDate = DateTime.Now.Date.AddDays(-3).ToString("yyyy-MM-dd");
                    //}
                    //else if (d1.DayOfWeek == DayOfWeek.Saturday)
                    //{
                    //    StartDate = DateTime.Now.Date.AddDays(-2).ToString("yyyy-MM-dd");
                    //}
                    //else
                    //{
                    //    StartDate = DateTime.Now.Date.AddDays(-4).ToString("yyyy-MM-dd");
                    //}

                    //SBURL.Append("https://www.quandl.com/api/v3/datasets/NSE/MM.json?api_key=").Append(StockDataApiKey).Append("&start_date=").Append(getStockData.StartDate.ToString("yyyy-MM-dd")).Append("&end_date=").Append(getStockData.EndDate.ToString("yyyy-MM-dd"));
                    //string URL = SBURL.ToString();
                    //ServicePointManager.Expect100Continue = true;
                    //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                    //ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    //WebClient wc = new WebClient();
                    //string strJSON = wc.DownloadString(URL);
                    //StockDataJson obj = new StockDataJson();
                    //obj = JsonConvert.DeserializeObject<StockDataJson>(strJSON);
                    List<StockDataNew> ListStockData = new List<StockDataNew>();
                    ListStockData = db.Database.SqlQuery<StockDataNew>(
            "sp_getStockData @StartDate, @EndDate",
            new SqlParameter("StartDate", getStockData.StartDate),
            new SqlParameter("EndDate", getStockData.EndDate)
            ).ToList();
                    //List<StockData> ListStockData = new List<StockData>();
                    //for (int i = 0; i < obj.dataset.data.Count(); i++)
                    //{
                    //    ListStockData.Add(new StockData
                    //    {
                    //        Date = Convert.ToDateTime(obj.dataset.data[i][0]),
                    //        Open = Convert.ToDecimal(obj.dataset.data[i][1]),
                    //        High = Convert.ToDecimal(obj.dataset.data[i][2]),
                    //        Low = Convert.ToDecimal(obj.dataset.data[i][3]),
                    //        Last = Convert.ToDecimal(obj.dataset.data[i][4]),
                    //        Close = Convert.ToDecimal(obj.dataset.data[i][5]),
                    //        TotalTradedQuantity = Convert.ToDecimal(obj.dataset.data[i][6]),
                    //        Turnover = Convert.ToDecimal(obj.dataset.data[i][7]),
                    //        CreatedDate = DateTime.Now,
                    //        ModifiedDate = DateTime.Now,
                    //        CreatedBy = 1,
                    //        ModifiedBy = 1

                    //    });

                    //}
                    //ListStockData = ListStockData.OrderBy(x => x.Date).ToList();





                    //    List<StockData> ListStockData = db.StockDatas.Where(x => x.Date >= getStockData.StartDate && x.Date <= getStockData.EndDate).OrderBy(x => x.Date).ToList<StockData>();
                    //if (ListStockData != null)
                    //{
                    //    return Ok(ListStockData);
                    //}
                    return Ok(ListStockData);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }

            }


        }

    }
}
