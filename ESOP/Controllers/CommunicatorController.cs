using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class CommunicatorController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("Compose")]
        [HttpPost]
        public IHttpActionResult Compose([FromBody]ComposeMail mail)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                MessageReceiver msgrecv = new MessageReceiver();
                if (mail.message != "" && mail.receiverID != "" && mail.senderID == mail.EmpID)
                {
                    if (mail.rootmsgID == 0)
                    {
                        Message msg = new Message();
                        // msg.Subject = mail.subject;
                        msg.SenderID = mail.EmpID;
                        msg.Message1 = mail.message;
                        // msg.ParentMessageID = mail.parentID;
                        msg.RootMessageID = mail.rootmsgID;
                        msg.IsActive = true;
                        msg.CreatedBy = 1;
                        msg.ModifiedBy = 0;
                        msg.CreatedDate = DateTime.Now;
                        msg.ModifiedDate = DateTime.Now;
                        db.Messages.Add(msg);
                        db.SaveChanges();
                        int id = msg.ID;


                        //for (int i = 0; i < mail.receiverID.Length; i++)
                        //{
                        msgrecv.ReceiverID = mail.receiverID;
                        msgrecv.MessageID = id;
                        msgrecv.IsActive = true;
                        msgrecv.CreatedBy = 1;
                        msgrecv.ModifiedBy = 0;
                        msgrecv.CreatedDate = DateTime.Now;
                        msgrecv.ModifiedDate = DateTime.Now;
                        db.MessageReceivers.Add(msgrecv);
                        db.SaveChanges();
                        //}
                        var result = db.Messages.Where(z => z.ID == id).SingleOrDefault();
                        // result.ParentMessageID = id;
                        result.RootMessageID = id;
                        //db.Messages.Add(result);
                        db.SaveChanges();
                    }
                    else
                    {
                        Message msg = new Message();
                        //msg.Subject = mail.subject;
                        msg.SenderID = mail.senderID;
                        msg.Message1 = mail.message;
                        msg.IsActive = true;
                        msg.CreatedBy = 1;
                        msg.ModifiedBy = 0;
                        msg.CreatedDate = DateTime.Now;
                        msg.ModifiedDate = DateTime.Now;
                        db.Messages.Add(msg);
                        db.SaveChanges();
                        int id = msg.ID;

                        //for (int i = 0; i < mail.receiverID.Length; i++)
                        //{
                        msgrecv.ReceiverID = mail.receiverID;
                        msgrecv.MessageID = id;
                        msgrecv.IsActive = true;
                        msgrecv.CreatedBy = 1;
                        msgrecv.ModifiedBy = 0;
                        msgrecv.CreatedDate = DateTime.Now;
                        msgrecv.ModifiedDate = DateTime.Now;
                        db.MessageReceivers.Add(msgrecv);
                        db.SaveChanges();
                        //}
                        var result = db.Messages.Where(z => z.ID == id).SingleOrDefault();
                        //result.ParentMessageID = id - 1;
                        result.RootMessageID = mail.rootmsgID;
                        //db.Messages.Add(result);
                        db.SaveChanges();
                    }
                    return Ok("Message has been successfully sent to EmployeeCode" + msgrecv.ReceiverID + "!!");
                }
                else
                {
                    return Unauthorized();
                }
            }
        }

        [ActionName("Inbox")]
        [HttpPost]
        public IHttpActionResult Inbox([FromBody]Inbox inbox)
        {
            //IEnumerable<GetAllEmployees> list;
            //List<EmployeeMaster> emplist = new List<EmployeeMaster>();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var emp = (from em in db.EmployeeMasters
                           join msg in db.Messages on em.EmpID equals msg.SenderID
                           join recv in db.MessageReceivers on msg.ID equals recv.MessageID
                           where (recv.ReceiverID == inbox.EmpID || msg.SenderID == inbox.EmpID)
                           orderby recv.CreatedDate descending
                           select new
                           {
                               em.EmpName,
                               msg.CreatedDate,
                               msg.RootMessageID,
                               em.EmpID,
                               msg.Message1
                           }).ToList();

                int iPageSize = 10;
                if (emp != null)
                {
                    var PagedData = emp.OrderByDescending(c => c.RootMessageID).ThenByDescending(a => a.CreatedDate).Skip((int.Parse(inbox.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    List<InboxList> lstInbox = PagedData.AsEnumerable().Select(
                        o => new InboxList
                        {
                            EmpID = o.EmpID,
                            RootMessageID = o.RootMessageID.Value,
                            EmpName = o.EmpName,
                            Message = o.Message1,
                            lstConversation = db.Messages.Where(a => a.RootMessageID == o.RootMessageID).OrderByDescending(b => b.CreatedDate).Take(3).ToList()
                        }
                        ).ToList();


                    return Ok(lstInbox);
                }
                else { return Ok("No message found!!!"); }
            }
        }

        [ActionName("Chat")]
        [HttpPost]
        public IHttpActionResult Chat([FromBody]ChatQuery chat)
        {
            //List<EmployeeMaster> emplist = new List<EmployeeMaster>();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<Chats> chats = new List<Chats>();

                chats = db.Database.SqlQuery<Chats>(
                    "sp_getIndividualChats @EmpCode, @ReceiverID, @lastMsgId, @msgCount",
                    new SqlParameter("EmpCode", chat.Empcode),
                    new SqlParameter("ReceiverID", chat.receiverID),
                    new SqlParameter("lastMsgId", chat.lastMsgId),
                    new SqlParameter("msgCount", chat.msgCount)
                    ).ToList();

                //var emp = (from em in db.EmployeeMasters
                //           join msg in db.Messages on em.EmpID equals msg.SenderID
                //           join recv in db.MessageReceivers on msg.ID equals recv.MessageID                               
                //           where (msg.SenderID == chat.Empcode && msg.RootMessageID == chat.rootmsgID && recv.ReceiverID==chat.receiverID)
                //           orderby recv.CreatedDate descending
                //           select new
                //           {
                //               em.EmpName,
                //               recv.ReceiverID,
                //               msg.CreatedDate,
                //               msg.RootMessageID,
                //               em.Id,
                //               msg.Message1
                //           }).ToList();

                //int iPageSize = 10;

                //var PagedData = emp.OrderByDescending(c => c.CreatedDate).Skip((int.Parse(chat.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();


                //List<InboxList> lstInbox = PagedData.AsEnumerable().Select(
                //    o => new InboxList
                //    {
                //        EmpID = o.Id,
                //        RootMessageID = o.RootMessageID.Value,
                //        EmpName = o.EmpName,
                //        Message = o.Message1,
                //        lstConversation = db.Messages.Where(a => a.RootMessageID == o.RootMessageID).OrderByDescending(b => b.CreatedDate).ToList()
                //    }
                //    ).ToList();

                return Ok(chats);
            }

        }
        [ActionName("GetEmployees")]
        [HttpPost]
        public IHttpActionResult GetEmployees([FromBody]GetEmployeeChat getEmployee)
        {
            IEnumerable<GetAllEmployees> list;

            //try
            //{
            List<EmployeeMaster> emplist_ = new List<EmployeeMaster>();
            List<EmployeeRecentChats> emplist;
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                if (!getEmployee.RecentChat)
                {
                    emplist_ = db.EmployeeMasters.Where(e => e.IsActive == true).ToList();
                    list = emplist_.AsEnumerable().Distinct().Select(z => new GetAllEmployees { EId = z.Id, Name = z.FirstName + " " + z.LastName, EmpCode = z.EmpID, Designation = z.Designation, profilepicture=z.ProfilePicture }).ToList();
                    int iPageSize = 10;

                    var PagedData = list.OrderByDescending(a => a.EId).Skip((int.Parse(getEmployee.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    List<GetAllEmployees> Emplst = PagedData.AsEnumerable().Select(o => new GetAllEmployees
                    {
                        EId = o.EId,
                        EmpCode = o.EmpCode,
                        Name = o.Name,                         
                        profilepicture = o.profilepicture,
                        Designation = o.Designation
                    }).ToList();
                    emplist = new List<EmployeeRecentChats>();
                    foreach(var emp in Emplst)
                    {
                        emplist.Add(new EmployeeRecentChats
                        {
                            EId=emp.EId,
                            EmpCode=emp.EmpCode,
                            profilepicture = emp.profilepicture != null ? System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + emp.profilepicture : "null" ,
                            Designation = emp.Designation,
                            Name=emp.Name
                        });
                    }
                } else
                {
                    emplist= db.Database.SqlQuery<EmployeeRecentChats>(
                            "sp_GetRecentChats @User",
                        new SqlParameter("User", getEmployee.EId)
                        ).ToList();
                }

                return Ok(emplist);
            }
            //}
            //catch (Exception ex)
            //{
            //    getEmployee.statusMessage="Error while fetching Employee list" + Environment.NewLine + "Error :" + ex.Message;
            //    return BadRequest();
            //}
        }

        [ActionName("SearchEmployee")]
        [HttpPost]
        public IHttpActionResult SearchEmployee([FromBody]SearchEmployee searchEmployee)
        {
            IEnumerable<GetAllEmployees> list;
            //try
            //{
            List<EmployeeMaster> emplist = new List<EmployeeMaster>();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                emplist = db.EmployeeMasters.Where(e => e.IsActive == true && (e.EmpName.StartsWith(searchEmployee.Name) || e.EmpID==searchEmployee.Name)).ToList();
                list = emplist.AsEnumerable().Distinct().Select(z => new GetAllEmployees { EId = z.Id, Name = z.EmpName, EmpCode = z.EmpID, Designation = z.Designation, profilepicture=z.ProfilePicture });
                if (emplist.Count() != 0)
                {
                    int iPageSize = 10;
                    var PagedData = list.OrderByDescending(c => c.EId).Skip((int.Parse(searchEmployee.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    List<GetAllEmployees> Emplst = PagedData.AsEnumerable().Select(o => new GetAllEmployees
                    {
                        EId = o.EId,
                        EmpCode = o.EmpCode,
                        Name = o.Name,
                        profilepicture = o.profilepicture != null ? System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + o.profilepicture : "null",
                        Designation = o.Designation
                    }).ToList();

                    return Ok(Emplst);
                }
                else {
                    return Ok("Employee not found!!!");
                }
            }
            //}
            //catch (Exception ex)
            //{
            //    searchEmployee.ErrorMessage = "Error while Searching Employee" + Environment.NewLine + "Error :" + ex.Message;
            //    return BadRequest();
            //}
        }

    }
}
