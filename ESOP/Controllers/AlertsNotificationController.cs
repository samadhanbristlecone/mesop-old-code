using ESOP.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Helper.Alerts;
using static ESOP.Models.DashboardBinding;



namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class AlertsNotificationController : ApiController
    {

       
        esopdbEntities db = new esopdbEntities();

        [AllRolesAuthorization(new int[] { 5, 6, 7, 2, 4, 8, 9, 10, 11, 1, 3 })]
        [ActionName("GetNotification")]
        [HttpPost]
        public IHttpActionResult GetNotification(HttpRequestMessage requestMessage, [FromBody] GetNotifi getHR)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {
                    var rp = requestMessage.Headers.GetValues("UserName");
                    if (rp.ElementAt(0) != getHR.TokenNumber)
                    {
                        return BadRequest();
                    }
                    else
                    {
                        List<Notify> n1 = new List<Notify>();
                        Notify n = new Notify();

                        if (getHR.From == null && getHR.To == null && (getHR.Type == null || getHR.Type == "") && (getHR.ExerciseNo == null || getHR.ExerciseNo == "") && getHR.TokenNumber != null)
                        {
                            var nUser = db.Notifications.OrderByDescending(x => x.ID).Where(m => m.ForAll == true && m.Type == "Market Price" && m.ForSpecficDate == DbFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();
                            Notify n2 = new Notify();
                            if (nUser.Type == "Market Price")
                            {

                                n2.Id = nUser.ID;
                                n2.Notification = nUser.Notification1;
                                n2.ForRole = nUser.ForRole;
                                n2.ForAll = nUser.ForAll;
                                n2.ForUser = nUser.ForUser;
                                n2.ForSpecficDate = Convert.ToDateTime(nUser.ForSpecficDate).AddHours(5).AddMinutes(30);
                                n2.IsViewed = Convert.ToBoolean(nUser.IsViewed);
                                n2.Type = nUser.Type;
                                n1.Add(n2);
                            }

                            var nUser1 = db.Notifications.OrderByDescending(x => x.ID).Where(m => m.ForAll == true && m.Type == "FMV" && m.ForSpecficDate == DbFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();
                            Notify n3 = new Notify();
                            if (nUser1 != null)
                            {

                                n3.Id = nUser1.ID;
                                n3.Notification = nUser1.Notification1;
                                n3.ForRole = nUser1.ForRole;
                                n3.ForAll = nUser1.ForAll;
                                n3.ForUser = nUser1.ForUser;
                                n3.ForSpecficDate = Convert.ToDateTime(nUser1.ForSpecficDate).AddHours(5).AddMinutes(30);
                                n3.IsViewed = Convert.ToBoolean(nUser1.IsViewed);
                                n3.Type = nUser1.Type;
                                n1.Add(n3);
                            }

                        }


                        var p = (from ro in db.RoleMappings join em in db.EmployeeMasters on ro.EmpID equals em.Id where (em.EmpID == getHR.TokenNumber && em.IsActive == true) select new { ro.RoleID, em.Id }).FirstOrDefault();

                        if (!string.IsNullOrEmpty(getHR.Status))
                        {
                            #region As a employee
                            if (p.RoleID == 2)// for employee
                            {
                                var nU = db.Notifications.OrderByDescending(x => x.ID).Where(e => e.ForUser == p.Id).Take(50).ToList();

                                if (nU != null && nU.Count > 0)
                                {

                                    if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                    {
                                        nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                    }
                                    if ((getHR.Type == null || getHR.Type == "") && (getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                    {
                                        nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                    }
                                    if ((getHR.Type != null && getHR.Type != "") && (getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                    {
                                        nU = nU.Where(r => r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                    }
                                    if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null || getHR.To == null))
                                    {
                                        nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type).Take(50).ToList();
                                    }

                                    if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null && getHR.To == null))
                                    {
                                        nU = nU.Where(r => r.Type == getHR.Type).Take(50).ToList();
                                    }
                                    if ((getHR.ExerciseNo != null || getHR.ExerciseNo != "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null && getHR.To == null))
                                    {
                                        nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo)).Take(50).ToList();
                                    }
                                    if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                    {
                                        nU = nU.Where(r => r.ForSpecficDate >= getHR.From && r.ForSpecficDate <= getHR.To.Value.AddDays(1)).Take(50).ToList();
                                    }
                                    if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null || getHR.To == null))
                                    {
                                        nU = nU.Take(50).ToList();
                                    }
                                    if (nU != null)
                                    {
                                        foreach (var i in nU)
                                        {
                                            n = new Notify();
                                            n.Id = i.ID;
                                            n.Notification = i.Notification1;
                                            n.ForRole = i.ForRole;
                                            n.ForAll = i.ForAll;
                                            n.ForUser = i.ForUser;
                                            n.ForSpecficDate = Convert.ToDateTime(i.ForSpecficDate).AddHours(5).AddMinutes(30);
                                            n.IsViewed = Convert.ToBoolean(i.IsViewed);
                                            n.Type = i.Type;
                                            n1.Add(n);
                                        }

                                    }
                                }
                            }
                            return Ok(n1);
                            #endregion
                        }
                        if (p.RoleID == 2)// for employee
                        {
                            var nU = db.Notifications.OrderByDescending(x => x.ID).Where(e => e.ForUser == p.Id).Take(50).ToList();

                            if (nU != null && nU.Count > 0)
                            {

                                if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.Type == null || getHR.Type == "") && (getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.Type != null && getHR.Type != "") && (getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null || getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type).Take(50).ToList();
                                }

                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null && getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Type == getHR.Type).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo != null || getHR.ExerciseNo != "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null && getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.ForSpecficDate >= getHR.From && r.ForSpecficDate <= getHR.To.Value.AddDays(1)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null || getHR.To == null))
                                {
                                    nU = nU.Take(50).ToList();
                                }
                                if (nU != null)
                                {
                                    foreach (var i in nU)
                                    {
                                        n = new Notify();
                                        n.Id = i.ID;
                                        n.Notification = i.Notification1;
                                        n.ForRole = i.ForRole;
                                        n.ForAll = i.ForAll;
                                        n.ForUser = i.ForUser;
                                        n.ForSpecficDate = Convert.ToDateTime(i.ForSpecficDate).AddHours(5).AddMinutes(30);
                                        n.IsViewed = Convert.ToBoolean(i.IsViewed);
                                        n.Type = i.Type;
                                        n1.Add(n);
                                    }

                                }
                            }
                        }
                        else if (p.RoleID == 3)//for trust
                        {

                            var nU = db.Notifications.OrderByDescending(x => x.ID).Where(e => e.ForRole == 3).Take(50).ToList();
                            if (nU != null && nU.Count > 0)
                            {
                                if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.Type == null || getHR.Type == "") && (getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.Type != null && getHR.Type != "") && (getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null || getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type).Take(50).ToList();
                                }

                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null && getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Type == getHR.Type).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo != null || getHR.ExerciseNo != "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null && getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.ForSpecficDate >= getHR.From && r.ForSpecficDate <= getHR.To.Value.AddDays(1)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null || getHR.To == null))
                                {
                                    nU = nU.Take(50).ToList();
                                }
                                if (nU != null)
                                {

                                    foreach (var i in nU)
                                    {
                                        n = new Notify();
                                        n.Id = i.ID;
                                        n.Notification = i.Notification1;
                                        n.ForRole = i.ForRole;
                                        n.ForAll = i.ForAll;
                                        n.ForUser = i.ForUser;
                                        n.ForSpecficDate = Convert.ToDateTime(i.ForSpecficDate).AddHours(5).AddMinutes(30);
                                        n.IsViewed = Convert.ToBoolean(i.IsViewed);
                                        n.Type = i.Type;
                                        n1.Add(n);
                                    }

                                }
                            }
                        }
                        else
                        {
                            var nU = db.Notifications.OrderByDescending(x => x.ID).Where(e => e.ForRole == 1).Take(50).ToList();


                            if (nU != null && nU.Count > 0)
                            {

                                if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.Type == null || getHR.Type == "") && (getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.Type != null && getHR.Type != "") && (getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.Type == getHR.Type && (r.CreatedDate >= getHR.From && r.CreatedDate <= getHR.To)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo != null && getHR.ExerciseNo != "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null || getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo) && r.Type == getHR.Type).Take(50).ToList();
                                }

                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type != null && getHR.Type != "") && (getHR.From == null && getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Type == getHR.Type).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo != null || getHR.ExerciseNo != "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null && getHR.To == null))
                                {
                                    nU = nU.Where(r => r.Notification1.Contains(getHR.ExerciseNo)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From != null && getHR.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture) && getHR.To != null && getHR.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture)))
                                {
                                    nU = nU.Where(r => r.ForSpecficDate >= getHR.From && r.ForSpecficDate <= getHR.To.Value.AddDays(1)).Take(50).ToList();
                                }
                                if ((getHR.ExerciseNo == null || getHR.ExerciseNo == "") && (getHR.Type == null || getHR.Type == "") && (getHR.From == null || getHR.To == null))
                                {
                                    nU = nU.Take(50).ToList();
                                }
                                if (nU != null)
                                {

                                    foreach (var i in nU)
                                    {
                                        n = new Notify();
                                        n.Id = i.ID;
                                        n.Notification = i.Notification1;
                                        n.ForRole = i.ForRole;
                                        n.ForAll = i.ForAll;
                                        n.ForUser = i.ForUser;
                                        n.ForSpecficDate = Convert.ToDateTime(i.ForSpecficDate).AddHours(5).AddMinutes(30);
                                        n.IsViewed = Convert.ToBoolean(i.IsViewed);
                                        n.Type = i.Type;
                                        n1.Add(n);
                                    }

                                }
                            }
                        }
                        return Ok(n1);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }
        }


        [AllRolesAuthorization(new int[] { 5, 6, 7, 2, 4, 8, 9, 10, 11, 1, 3 })]
        [ActionName("UpdateViewed")]
        [HttpPost]
        public IHttpActionResult UpdateViewed([FromBody]Viewed getViewed)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                Notification us = db.Notifications.FirstOrDefault(i => i.ID == getViewed.Id && i.IsViewed == false && i.IsActive == true);
                if (us != null)
                {
                    us.IsViewed = true;
                    db.SaveChanges();
                }

                return Ok("Notification viewed by user successfully!!!");
            }

        }


        [AllRolesAuthorization(new int[] { 5, 6, 7, 2, 4, 8, 9, 10, 11, 1, 3 })]
        [ActionName("GetPageAlert")]
        [HttpPost]
        public IHttpActionResult GetPageAlert([FromBody] PageAlertRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<PageAlertResponse> response = new List<PageAlertResponse>();
                    List<AlertDetails> alerts = new List<AlertDetails>();
                    alerts = db.Database.SqlQuery<AlertDetails>("usp_GetAlertsForPage @PageName",
            new SqlParameter("PageName", request.PageName)
            ).ToList();
                    foreach (AlertDetails alert in alerts)
                    {
                        List<Button> buttons = new List<Button>();
                        buttons = db.Database.SqlQuery<Button>("usp_GetButtonsForAlerts @PopupId",
            new SqlParameter("PopupId", alert.PopupId)
            ).ToList();
                        PageAlertResponse par = new PageAlertResponse();
                        par.Buttons = buttons;
                        par.Message = alert.Message;
                        par.PopupId = alert.PopupId;
                        par.Title = alert.Title;
                        response.Add(par);
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        [AllRolesAuthorization(new int[] { 5, 6, 7, 2, 4, 8, 9, 10, 11, 1, 3 })]
        [ActionName("AlertButtonClick")]
        [HttpPost]
        public IHttpActionResult AlertButtonClick([FromBody] AlertButtonClickRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    db.Database.ExecuteSqlCommand(
                                      "usp_PopupButtonClicked @TokenId, @Page, @ButtonId, @PopupId",
                                      new SqlParameter("TokenId", request.TokenNo),
                                                  new SqlParameter("Page", request.PageName),
                                                  new SqlParameter("ButtonId", request.ButtonSelected.Id),
                                                  new SqlParameter("PopupId", request.PopupId)
                                                  );
                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 5,6,7,2,4, 8, 9, 10, 11, 1, 3 })]
        [ActionName("CustomizeNotification")]
        [HttpPost]
        public IHttpActionResult CustomizeNotification([FromBody] CustomiseNotificationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<CustomiseNotificationResponse> result = new List<CustomiseNotificationResponse>();

                    result = db.Database.SqlQuery<CustomiseNotificationResponse>("SubmitCustomiseNotification @TokenNumber ,@FMV, @Exercisable,@VestingPeriod,@Expiry60days",
            new SqlParameter("TokenNumber", request.TokenNumber),
            new SqlParameter("FMV", ((object)request.FMV) ?? DBNull.Value),
                new SqlParameter("Exercisable", ((object)request.Exercisable) ?? DBNull.Value),
                                                    new SqlParameter("VestingPeriod", ((object)request.VestingPeriod) ?? DBNull.Value),
                                                   new SqlParameter("Expiry60days", ((object)request.Expiry60days) ?? DBNull.Value)
            ).ToList();

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
        }

        [AllRolesAuthorization(new int[] { 5, 6, 7, 2, 4, 8, 9, 10, 11, 1, 3 })]
        [ActionName("GetCustomizeNotification")]
        [HttpPost]
        public IHttpActionResult GetCustomizeNotification([FromBody] CustomiseNotificationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<CustomiseNotificationResponse> result = new List<CustomiseNotificationResponse>();
                    result = db.Database.SqlQuery<CustomiseNotificationResponse>("GetNotificationByToken @TokenNumber",
            new SqlParameter("TokenNumber", request.TokenNumber)
            ).ToList();
                    return Ok(result);
                }
                catch (Exception)
                {
                    return InternalServerError();
                }
            }
        }

        //[START] Auto Mailer for trust 


        [ActionName("GetUsers")]
        [HttpPost]
        public IHttpActionResult GetUsers([FromBody] PortalUsersRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {               
                List<PortalUsersResponse> response = new List<PortalUsersResponse>();
                response = db.Database.SqlQuery<PortalUsersResponse>("uspGetPortalUsers @ID",
        new SqlParameter("ID", request.ID)).ToList();

                return Ok(response);
            }

        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetOptionsType")]
        [HttpPost]
        public IHttpActionResult GetOptionsType()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
          

            else
            {
                List<OptionsType> response = new List<OptionsType>();
                response = db.Database.SqlQuery<OptionsType>("uspGetOptionsType").ToList();
                return Ok(response);
            }

           
        }



        [ActionName("GetEmailTemplate")]
        [HttpPost]
        public IHttpActionResult GetEmailTemplate()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<EmailTemplate> response = new List<EmailTemplate>();
                response = db.Database.SqlQuery<EmailTemplate>("uspGetEmailTemplate").ToList();

                return Ok(response);
            }

        }


        [ActionName("AddTemplate")]
        [HttpPost]
        public IHttpActionResult AddTemplate([FromBody] EmailTemplate request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var response = db.Database.SqlQuery<EmailTemplate>("uspAddTemplate @Type,@Save,@EmailContent,@EmailSubject,@Id",
                    new SqlParameter ("Type", ((object)request.Type ?? DBNull.Value)),
                    new SqlParameter("Save", ((object)request.Save ?? DBNull.Value)),
                    new SqlParameter("SendEmail", request.SendEmail),
                    new SqlParameter("EmailContent", ((object)request.EmailContent ?? DBNull.Value)),
                    new SqlParameter("EmailSubject", ((object)request.EmailSubject ?? DBNull.Value)),
                    new SqlParameter("Id", ((object)request.ID ?? DBNull.Value))).ToList();

                return Ok("Success");
            }

        }


        //[END] Auto Mailer for trust 

    }
}
