using ESOP.Helper;
using ESOP.Models;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.DashboardBinding;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
    public class StockController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("GetStockDash")]
        [HttpPost]
        public IHttpActionResult GetStockDash([FromBody] GetHR getHR)
        {
            Stock stResponse = new Stock();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                using (WebClient client = new WebClient())
                {
                    client.Credentials = new NetworkCredential("mahindra&mahindra", "M@#!ndR@");
                    //client.DownloadFile("https://feed.bseindia.com/live/latest.csv",
                    client.DownloadFile("https://feed.bseindia.com/live/latest.csv", System.Web.HttpContext.Current.Server.MapPath("~/StockFile/latest.csv"));
                }
                string csvPath = System.Web.HttpContext.Current.Server.MapPath("~/StockFile/latest.csv");

                string csvData = File.ReadAllText(csvPath);

                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {

                        if (row.Split(',')[0].Trim() == "500520")
                        {
                            var mnm = db.MnMStocks.Where(e => e.Date == DbFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();
                            if (mnm != null)
                            {
                                mnm.ScripCode = Convert.ToInt32(row.Split(',')[0].Trim());
                                mnm.OpenPrice = Convert.ToDecimal(row.Split(',')[1]);
                                mnm.CurrentClosePrice = Convert.ToDecimal(row.Split(',')[2]);
                                mnm.HighPrice = Convert.ToDecimal(row.Split(',')[3]);
                                mnm.LowPrice = Convert.ToDecimal(row.Split(',')[4]);
                                mnm.BidPrice = Convert.ToDecimal(row.Split(',')[5]);
                                mnm.OfferPrice = Convert.ToDecimal(row.Split(',')[6]);
                                mnm.BidQty = Convert.ToInt32(row.Split(',')[7]);
                                mnm.OfferQty = Convert.ToInt32(row.Split(',')[8]);
                                mnm.Volume = Convert.ToInt32(row.Split(',')[9]);
                                mnm.CreatedDate = DateTime.Now;
                                mnm.Date = DateTime.Today.Date;
                                db.SaveChanges();

                            }
                            else
                            {
                                MnMStock st = new MnMStock();
                                st.ScripCode = Convert.ToInt32(row.Split(',')[0].Trim());
                                st.OpenPrice = Convert.ToDecimal(row.Split(',')[1]);
                                st.CurrentClosePrice = Convert.ToDecimal(row.Split(',')[2]);
                                st.HighPrice = Convert.ToDecimal(row.Split(',')[3]);
                                st.LowPrice = Convert.ToDecimal(row.Split(',')[4]);
                                st.BidPrice = Convert.ToDecimal(row.Split(',')[5] == "" ? null : row.Split(',')[5]);
                                st.OfferPrice = Convert.ToDecimal(row.Split(',')[6] == "" ? null : row.Split(',')[6]);
                                st.BidQty = Convert.ToInt32(row.Split(',')[7] == "" ? null : row.Split(',')[7]);
                                st.OfferQty = Convert.ToInt32(row.Split(',')[8] == "" ? null : row.Split(',')[8]);
                                st.Volume = Convert.ToInt32(row.Split(',')[9]);
                                st.CreatedDate = DateTime.Now;
                                st.Date = DateTime.Today.Date;
                                st.IsActive = true;
                                db.MnMStocks.Add(st);
                                db.SaveChanges();
                            }
                            //Insert Notification
                            var ni = "Today's Open Price: " + Convert.ToDecimal(row.Split(',')[1]) + " and Closing Price: " + Convert.ToDecimal(row.Split(',')[2]) + "!!";

                            notify(ni, "Market Price", DateTime.Today.Date,0 , 0, true, false);
                     
                            //Notification nt = new Notification();
                            //nt.ForAll = true;
                            //nt.ForSpecficDate= DateTime.Today.Date;
                            //nt.Type = "Market Price";
                            //nt.Notification1 = "Today's Open Price: " +Convert.ToDecimal(row.Split(',')[1]) + " and Closing Price: " +Convert.ToDecimal(row.Split(',')[2]) +"!!";
                            //nt.CreatedDate = DateTime.Now;
                            //nt.CreatedBy = 1;
                            //nt.IsActive = true;
                            //nt.IsViewed = false;
                            //db.Notifications.Add(nt);
                            //db.SaveChanges();



                            stResponse.ScripCode = Convert.ToInt32(row.Split(',')[0].Trim());
                            stResponse.OpenPrice = Convert.ToDecimal(row.Split(',')[1]);
                            stResponse.CurrentClosePrice = Convert.ToDecimal(row.Split(',')[2]);
                            stResponse.HighPrice = Convert.ToDecimal(row.Split(',')[3]);
                            stResponse.LowPrice = Convert.ToDecimal(row.Split(',')[4]);
                            stResponse.BidPrice = Convert.ToDecimal(row.Split(',')[5] == "" ? null : row.Split(',')[5]);
                            stResponse.OfferPrice = Convert.ToDecimal(row.Split(',')[6] == "" ? null : row.Split(',')[6]);
                            stResponse.BidQty = Convert.ToInt32(row.Split(',')[7] == "" ? null : row.Split(',')[7]);
                            stResponse.OfferQty = Convert.ToInt32(row.Split(',')[8] == "" ? null : row.Split(',')[8]);
                            stResponse.Volume = Convert.ToInt32(row.Split(',')[9]);
                            stResponse.Date = DateTime.Today.Date;
                        }
                    }

                }
                return Ok(stResponse);
            }
        }


        private void notify(string notifi, string type, DateTime specficDate, int forUser, int forRole, bool forAll, bool IsViewed )
            {            
            var notif = db.Database.ExecuteSqlCommand(
   "sp_Notification @Notification,@Type,@ForSpecficDate,@ForUser,@ForRole,@ForAll," +
   "@IsViewed",
    new SqlParameter("Notification", notifi),
    new SqlParameter("Type", type),
    new SqlParameter("ForSpecficDate", specficDate),
   new SqlParameter("ForUser", forUser),
   new SqlParameter("ForRole", forRole),
    new SqlParameter("ForAll", forAll),
    new SqlParameter("IsViewed", IsViewed)
     );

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
                    List<StockDataNew> ListStockData = new List<StockDataNew>();
                    ListStockData = db.Database.SqlQuery<StockDataNew>(
            "sp_getMnMStockData @StartDate, @EndDate",
            new SqlParameter("StartDate", getStockData.StartDate),
            new SqlParameter("EndDate", getStockData.EndDate)
            ).ToList();
                  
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