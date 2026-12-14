using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]

    public class TradingWindowMasterController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("InsertTradingWindow")]
        [HttpPost]
        public IHttpActionResult InsertTradingWindow([FromBody]Trading trade)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                TradingWindowMaster trademaster = new TradingWindowMaster();
                trademaster.Reason = trade.Reason;
                trademaster.FromDate = trade.FromDate;
                trademaster.ToDate = trade.ToDate;
                trademaster.IsActive = true;
                trademaster.CreatedBy = 1;
                trademaster.ModifiedBy = 0;
                trademaster.CreatedDate = DateTime.Now;
                trademaster.ModifiedDate = DateTime.Now;
                db.TradingWindowMasters.Add(trademaster);
                db.SaveChanges();

                 return Ok("Trading Window created successfully!!");            

            }

        }

        [ActionName("UpdateTradingWindow")]
        [HttpPost]
        public IHttpActionResult UpdateTradingWindow([FromBody]TradingU tradeU)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                TradingWindowMaster trademaster = new TradingWindowMaster();
                trademaster = db.TradingWindowMasters.Where(z => z.ID == tradeU.ID).SingleOrDefault();
                trademaster.FromDate = tradeU.FromDate;
                trademaster.ToDate = tradeU.ToDate;
                trademaster.Reason = tradeU.Reason;
                trademaster.IsActive = true;
                trademaster.CreatedBy = 1;
                trademaster.ModifiedBy = 0;
                trademaster.CreatedDate = DateTime.Now;
                trademaster.ModifiedDate = DateTime.Now;
                db.SaveChanges();

                return Ok("Trading Window updated successfully!!");

            }

        }

        [ActionName("GetTrade")]
        [HttpPost]
        public IHttpActionResult GetTrade([FromBody]GetTrade tradeget)
        {
            List<TradingU> tradeU = new List<TradingU>();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var trd = db.TradingWindowMasters.Where(z => z.IsActive == true).ToList();
              
                foreach (var n in trd)
                {
                    tradeU.Add(
                        new TradingU
                        {
                            ID=n.ID,
                            FromDate = Convert.ToDateTime(n.FromDate),
                            ToDate = Convert.ToDateTime(n.ToDate),
                            Reason =n.Reason,

                        });
                }

                return Ok(tradeU);
            }
        }

        [ActionName("DeleteTradingWindow")]
        [HttpPost]
        public IHttpActionResult DeleteTradingWindow([FromBody]GetTrade getT)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                TradingWindowMaster trademaster = new TradingWindowMaster();
                trademaster = db.TradingWindowMasters.Where(z => z.ID == getT.ID).SingleOrDefault();
                trademaster.IsActive = false;           
                db.SaveChanges();
               
                return Ok("TradingWindow has been deleted successfully!!");

            }

        }
    }
}