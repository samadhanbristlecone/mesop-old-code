using GenieAPI.Helper;
using Microsoft.AspNetCore.Cors;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static GenieAPI.Models.ESOPExtension;
using static GenieAPI.Models.GenieDemat;

namespace GenieAPI.Controllers 
{ 
    public class DematController : ApiController
    {
        readonly static string NEWBSEAPIURL = "http://mahindraandmahindra.cmots.com/MnM/api/GetQuoteDetails/BSE";
        readonly static string NEWNSEAPIURL = "http://mahindraandmahindra.cmots.com/MnM/api/GetQuoteDetails/NSE";


        GenieEntities db = new GenieEntities();
        // GET: Demat
        [EsopAuthorization]
        [ActionName("GetActiveDematAccountbyToken")]
        [HttpPost]
        public IHttpActionResult GetActiveDematAccountbyToken(HttpRequestMessage requestMessage, [FromBody] RequestExercisePlanning request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                try
                {
                    List<Models.GenieDemat.DematAccount> nomineelist = new List<Models.GenieDemat.DematAccount>();
                    nomineelist = db.Database.SqlQuery<Models.GenieDemat.DematAccount>(
                                                        "usp_GetActiveDematAccount @TokenNumber",
                                                        new SqlParameter("TokenNumber", request.EmpId)
                                                        ).ToList();

                    return Ok(nomineelist);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }

        }

        [ActionName("GetFMV")]
        [HttpPost] 
        public IHttpActionResult GetFMV(HttpRequestMessage requestMessage)
        {
            StockPrice stockPrice = new StockPrice();


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                try
                {
                    List<Models.GenieDemat.StockPrice> fmv = new List<Models.GenieDemat.StockPrice>();
                    fmv = db.Database.SqlQuery<Models.GenieDemat.StockPrice>("uspGetWeeklyFMVGenie").ToList();

                    return Ok(fmv);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
            //Stock spa = new Stock();
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            //else
            //{
            //    stockPrice = GetStockPriceNewAPI(stockPrice, "N");
            //    stockPrice = GetStockPriceNewAPI(stockPrice, "B");
            //    if (stockPrice.BSEVolume != null && stockPrice.NSEVolume != null)
            //    {
            //        if (stockPrice.NSEVolume >= stockPrice.BSEVolume)
            //        {
            //            stockPrice.FMV = getFMV(stockPrice.NSEOpening ?? 0, stockPrice.NSEClosing ?? 0);
            //            spa.FMV= getFMV(stockPrice.NSEOpening ?? 0, stockPrice.NSEClosing ?? 0);
            //        }
            //        else
            //        {
            //            stockPrice.FMV = getFMV(stockPrice.BSEOpening ?? 0, stockPrice.BSEClosing ?? 0);
            //            spa.FMV = getFMV(stockPrice.NSEOpening ?? 0, stockPrice.NSEClosing ?? 0);
            //        }
            //    }


            //    if (stockPrice != null)
            //    {
            //        if (stockPrice.BSEVolume != null && stockPrice.NSEVolume != null)
            //        {
            //            if (stockPrice.NSEVolume >= stockPrice.BSEVolume)
            //            {
            //                spa.exchange = stockPrice.NSEVolume.ToString() + " (NSE)";
            //                spa.updtime = stockPrice.Date;
            //                spa.resopening = extracttwodecimal(Convert.ToString(stockPrice.NSEOpening));
            //                spa.resclosing = extracttwodecimal(Convert.ToString(stockPrice.NSEClosing));
            //                spa.reshigh = extracttwodecimal(Convert.ToString(stockPrice.NSEHigh_Price));
            //                spa.reslow = extracttwodecimal(Convert.ToString(stockPrice.NSELow_Price));
            //                Console.WriteLine(stockPrice.NSEVolume + "NSE" + stockPrice.NSEOpening + stockPrice.NSEClosing + stockPrice.NSEHigh_Price + stockPrice.NSELow_Price);
            //                return Ok(spa);
            //            }
            //            else
            //            {
            //                spa.exchange = stockPrice.BSEVolume.ToString() + " (BSE)";
            //                spa.updtime = stockPrice.Date;
            //                spa.resopening = extracttwodecimal(Convert.ToString(stockPrice.BSEOpening));
            //                spa.resclosing = extracttwodecimal(Convert.ToString(stockPrice.BSEClosing));
            //                spa.reshigh = extracttwodecimal(Convert.ToString(stockPrice.BSEHigh_Price));
            //                spa.reslow = extracttwodecimal(Convert.ToString(stockPrice.BSELow_Price));
            //                Console.WriteLine(stockPrice.BSEVolume + "BSE" + stockPrice.BSEOpening + stockPrice.BSEClosing + stockPrice.BSEHigh_Price + stockPrice.BSELow_Price);
            //                return Ok(spa);
            //            }
            //        }
            //        else
            //        {
            //            return InternalServerError();
            //        }
            //    }
            //    else
            //    {
            //        return InternalServerError();
            //    }
            //}

        }

        //public static string extracttwodecimal(string value) 
        //{

        //    value = Convert.ToDecimal(value).ToString("0.00");

        //    return value;

        //}

        //public static StockPrice GetStockPriceNewAPI(StockPrice stockPrice, string type)
        //{

        //    HttpClient client = new HttpClient();

        //    Uri url;
        //    if (type == "N")
        //    {
        //        NewNSEAPIResponse authResponse = new NewNSEAPIResponse();
        //        url = new Uri(NEWNSEAPIURL);
        //        var request = new HttpRequestMessage
        //        {
        //            Method = HttpMethod.Get,
        //            RequestUri = url
        //        };
        //        var postTask = client.SendAsync(request);
        //        postTask.Wait();
        //        var result = postTask.Result;



        //        if (result.IsSuccessStatusCode)
        //        {
        //            var readTask = result.Content.ReadAsAsync<NewNSEAPIResponse>();
        //            readTask.Wait();
        //            authResponse = readTask.Result;
        //        }



        //        if (authResponse != null)
        //        {
        //            if (authResponse.success)
        //            {
        //                stockPrice.Date = authResponse.data[0].Upd_Time.Date;
        //                stockPrice.NSEClosing = authResponse.data[0].Price;
        //                stockPrice.NSEOpening = authResponse.data[0].open_Price;
        //                stockPrice.NSEVolume = authResponse.data[0].Net_TrdQty;
        //                stockPrice.NSEHigh_Price = authResponse.data[0].High_Price;
        //                stockPrice.NSELow_Price = authResponse.data[0].Low_Price;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        NewBSEAPIResponse authResponse = new NewBSEAPIResponse();
        //        url = new Uri(NEWBSEAPIURL);
        //        var request = new HttpRequestMessage
        //        {
        //            Method = HttpMethod.Get,
        //            RequestUri = url
        //        };
        //        var postTask = client.SendAsync(request);
        //        postTask.Wait();
        //        var result = postTask.Result;

        //        if (result.IsSuccessStatusCode)
        //        {
        //            var readTask = result.Content.ReadAsAsync<NewBSEAPIResponse>();
        //            readTask.Wait();
        //            authResponse = readTask.Result;
        //        }
        //        if (authResponse != null)
        //        {
        //            if (authResponse.success)
        //            {
        //                if (stockPrice.Date == authResponse.data[0].Upd_Time.Date)
        //                {
        //                    stockPrice.BSEClosing = authResponse.data[0].price;
        //                    stockPrice.BSEOpening = authResponse.data[0].Open_Price;
        //                    stockPrice.BSEVolume = (long)authResponse.data[0].Trd_Qty;
        //                    stockPrice.BSEHigh_Price = authResponse.data[0].High_Price;
        //                    stockPrice.BSELow_Price = authResponse.data[0].Low_Price;
        //                }
        //            }
        //        }
        //    }

        //    return stockPrice;
        //}

        //public static double getFMV(double Opening, double Closing)
        //{
        //    return Math.Round((Opening + Closing) / 2, 2, MidpointRounding.AwayFromZero);
        //}
    }
}