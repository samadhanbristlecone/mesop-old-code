using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static ESOP.Helper.Alerts;
using System.Net.Mail;
namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] {3,4,5,6,7 })]
    public class DISlipController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        string DISlipUploads = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("DISlipUploads");

        [HttpPost, ActionName("GenerateAnnexureForSelectedTokenNos")]
        public IHttpActionResult GenerateAnnexureForSelectedTokenNos(GenerateAnnextureReqList req)
        {
            //ExerciseDetailsType objExerciseDetailsType = new ExerciseDetailsType();
            List<string> lstType = new List<string>();
            string response = string.Empty;
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    req.ExerciseList = new List<GenerateAnnextureExer>();
                    var result_type = db.Database.SqlQuery<ExerciseDetailsType>("sp_getExerciseDetailsType").ToList();
                    if (result_type != null && result_type.Count > 0)
                    {
                        foreach (var i in result_type)
                        {
                            string number = string.Empty;
                            string Type = string.Empty;
                            string Timestamp = string.Empty;
                            Timestamp = DateTime.Now.ToString("yyyyMMddHHmmssf");
                            number = i.Type + '_' + Timestamp;
                            Type = i.Type;

                            AnnexureMaster AM = (new AnnexureMaster
                            {
                                AnnexureCode = number,
                                Type = Type,
                                IsActive = true,
                                CreatedBy = req.TokenNo,
                                CreatedOn = DateTime.Now
                            });
                            db.AnnexureMasters.Add(AM);
                            db.SaveChanges();
                            int _id = AM.Id;

                            //  var result = db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexure @id,@Type").ToList();
                            foreach (var l in req.ExerciseList)
                            {
                                db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexureList @id,@Type,@CreatedBy,@ExerciseID",
                                     new SqlParameter("id", _id),
                                   new SqlParameter("Type", Type),
                                   new SqlParameter("@CreatedBy", req.TokenNo),
                                   new SqlParameter("@ExerciseId", l.ExerciseID)
                                    ).ToList();

                                // lstType.Add(number);

                                //For trust to employee : { { Trust} } has been { { action} } for exercise request number { { exercise request number} }
                                // acknowledged payment b details/approved details/rejected details/resubmitted details 
                                // created annexure/created DI Slip
                                var empN = (from aem in db.AnnexureExerciseMappings
                                            join eef in db.EmployeeExerciseForms on aem.ExerciseId equals eef.ID
                                            join em in db.EmployeeMasters on eef.TokenNumber equals em.EmpID
                                            where (aem.AnnexureId == _id)
                                            //select new { em.Id, eef.ExerciseNumber }).SingleOrDefault();
                                            select new { em.Id, eef.ExerciseNumber }).ToList();

                                foreach (var item in empN)
                                {
                                    var message = "Trust has been created annexure for request number " + item.ExerciseNumber + " !!";
                                    notify(message, "U", DateTime.Now, item.Id, 0, false, false);
                                }

                            }

                        }
                        ListResponse = new ListResponse()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "Success"
                        };
                        return Ok(ListResponse);

                    }

                    else
                    {
                        ListResponse = new ListResponse()
                        {
                            ID = 0,
                            ResponseData = null,
                            Message = "Failed"
                        };
                        return Ok(ListResponse);
                    }
                }


            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }

        }


        [HttpPost, ActionName("GetDepositoryNameList")]
        public IHttpActionResult GetDepositoryNameList(HttpRequestMessage requestMessage)
        {
            try
            {
                IEnumerable<string> test;
                //if (requestMessage.Headers.TryGetValues("UserName", out test))
                //{


                //    var r = requestMessage.Headers.GetValues("UserName");
                //    if (!db.Database.SqlQuery<bool>(
                //                 "usp_checkUserTrust @Username",
                //                 new SqlParameter("@Username", r.ElementAt(0))
                //                 ).FirstOrDefault())
                //    {
                //        return BadRequest();
                //    }

                //    else
                //    {
                //var Data1 = from DPMaster1 in db.DPMasters
                //           join DepositoryMasters1 in db.DepositoryMasters on DPMaster1.DepositoryName equals DepositoryMasters1.ID

                //           select new
                //           {
                //               DPMaster1.ID,
                //               DPMaster1.DepositoryID,
                //               DPMaster1.DPName,
                //               DepositoryMasters1.AccountTypeValue,
                //               DepositoryMastersID = DepositoryMasters1.ID,
                //           };
                //var Data =
                //     (from dd in db.DematAccountDetails
                //      join dm in db.DematAccountMappings on dd.ID equals dm.DematID
                //      join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
                //      join rol in db.RoleMappings on em.Id equals rol.EmpID
                //      join dmm in db.DepositoryMasters on dd.DepositoryID equals dmm.ID
                //      join dp in db.DPMasters on dd.DepositoryID equals dp.ID
                //      where (dm.DematID == dd.ID && rol.RoleID == 3 && dmm.ID == e.ID)

                //      select new
                //      {
                //          dd.ClientID,
                //      }).ToList();

                //if (Data != null)
                //{

                //    foreach (var o in Data)
                //    {
                //        cl.Add(new Client
                //        {
                //            ClientID = o.ClientID,

                //        });

                //    }
                // cl = Data.AsEnumerable().Select(o => new Client { ClientID = o.ClientID }).ToList();

                //}
                List<GetDemat> getDematResponseP = new List<GetDemat>();
                List<Client> cl = new List<Client>();
                var Data1 = db.Database.SqlQuery<GetDemat>("Usp_GetDepositoryNameList").ToList();


                foreach (var e in Data1)
                {

                    var Data = db.Database.SqlQuery<Client>("usp_GetClientByDepositoryID @DepositoryID",
                   new SqlParameter("@DepositoryID", e.ID)).ToList();
                    if (Data != null)
                    {
                        if (Data.Count > 0)
                        {
                            e.Client = new List<Client>();
                            e.Client = Data;
                        }
                    }

                }
                //getDematResponseP = Data1.AsEnumerable().Select(p => new GetDemat
                //{
                //    DepositoryID = p.DepositoryID,
                //    ID = p.ID,
                //    DPName = p.DPName,
                //    DepositoryMastersID = p.DepositoryMastersID,
                //    Client=
                //}).ToList();



                return Ok(Data1);

                //}

                //}

                //else
                //{
                //    return BadRequest();
                //}
            }
            catch (Exception ex)
            {
                return InternalServerError();
            }

        }

        [HttpPost, ActionName("GetAnnextureListView")]
        public IHttpActionResult GetAnnextureListView(HttpRequestMessage requestMessage, [FromBody] AnnextureListDIslip req)
        {
            var ListResponse = new ListResponse();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r_ = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r_.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }

                    else
                    {
                        var Data = db.Database.SqlQuery<AnnextureListView>("Usp_getAnnextureListView @CreatedDiSlip",
                    new SqlParameter("CreatedDiSlip", req.CreatedDiSlip)).ToList();

                        if (Data != null && Data.Count > 0)
                        {

                            if (req.SearchValue != null && req.SearchValue != "")
                            {
                                Data = Data.Where(r => r.AnnexureCode.Contains(req.SearchValue)).ToList();
                            }
                            if (req.From != null && req.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture))
                            {
                                Data = Data.Where(r => r.CreatedDate >= req.From).ToList();
                            }
                            if (req.To != null && req.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture))
                            {
                                Data = Data.Where(r => r.CreatedDate <= req.To).ToList();
                            }

                            ListResponse = new ListResponse()
                            {
                                ID = 1,
                                ResponseData = Data,
                                Message = "Success"
                            };
                            return Ok(ListResponse);
                        }
                        else

                        {
                            ListResponse = new ListResponse()
                            {
                                ID = 0,
                                ResponseData = null,
                                Message = "Success"
                            };
                            return Ok(ListResponse);


                        }
                    }

                }

                else
                {
                    return BadRequest();
                }

            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        [HttpPost, ActionName("GenerateAnnexure")]
        public IHttpActionResult GenerateAnnexure(HttpRequestMessage requestMessage, [FromBody] GenerateAnnextureReq req)
        {
            //ExerciseDetailsType objExerciseDetailsType = new ExerciseDetailsType();
            List<string> lstType = new List<string>();
            string response = string.Empty;
            var ListResponse = new ListResponse();
            try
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


                        var r = requestMessage.Headers.GetValues("UserName");
                        if (!db.Database.SqlQuery<bool>(
                                     "usp_checkUserTrust @Username",
                                     new SqlParameter("@Username", r.ElementAt(0))
                                     ).FirstOrDefault())
                        {
                            return BadRequest();
                        }

                        else
                        {
                            var result_type = db.Database.SqlQuery<ExerciseDetailsType>("sp_getExerciseDetailsType").ToList();

                            if (result_type != null && result_type.Count > 0)
                            {
                                foreach (var i in result_type)
                                {
                                    string number = string.Empty;
                                    string Type = string.Empty;
                                    string Timestamp = string.Empty;
                                    Timestamp = DateTime.Now.ToString("yyyyMMddHHmmssf");


                                    number = i.Type + '_' + Timestamp;
                                    Type = i.Type;

                                    AnnexureMaster AM = (new AnnexureMaster
                                    {
                                        AnnexureCode = number,
                                        Type = Type,
                                        IsActive = true,
                                        CreatedBy = req.TokenNo,
                                        CreatedOn = DateTime.Now
                                    });
                                    db.AnnexureMasters.Add(AM);
                                    db.SaveChanges();
                                    int _id = AM.Id;

                                    //  var result = db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexure @id,@Type").ToList();
                                    db.Database.SqlQuery<ExerciseDetails>("sp_getExerciseDetailsforGenerateAnnexure @id,@Type,@CreatedBy",
                                         new SqlParameter("id", _id),
                                       new SqlParameter("Type", Type),
                                       new SqlParameter("@CreatedBy", req.TokenNo)
                                        ).ToList();

                                    // lstType.Add(number);

                                    //For trust to employee : { { Trust} } has been { { action} } for exercise request number { { exercise request number} }
                                    // acknowledged payment b details/approved details/rejected details/resubmitted details 
                                    // created annexure/created DI Slip
                                    var empN = (from aem in db.AnnexureExerciseMappings
                                                join eef in db.EmployeeExerciseForms on aem.ExerciseId equals eef.ID
                                                join em in db.EmployeeMasters on eef.TokenNumber equals em.EmpID
                                                where (aem.AnnexureId == _id)
                                                //select new { em.Id, eef.ExerciseNumber }).SingleOrDefault();
                                                select new { em.Id, eef.ExerciseNumber }).ToList();

                                    foreach (var item in empN)
                                    {
                                        var message = "Trust has been created annexure for request number " + item.ExerciseNumber + " !!";
                                        notify(message, "U", DateTime.Now, item.Id, 0, false, false);
                                    }



                                }
                                ListResponse = new ListResponse()
                                {
                                    ID = 1,
                                    ResponseData = null,
                                    Message = "Success"
                                };
                                return Ok(ListResponse);
                            }
                            else
                            {
                                ListResponse = new ListResponse()
                                {
                                    ID = 0,
                                    ResponseData = null,
                                    Message = "Failed"
                                };
                                return Ok(ListResponse);
                            }
                        }
                    }

                    else
                    {
                        return BadRequest();
                    }
                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }

        }


        private void notify(string notifi, string type, DateTime specficDate, int forUser, int forRole, bool forAll, bool IsViewed)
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

        [HttpPost, ActionName("GetAnnextureDetailedView")]
        public IHttpActionResult GetAnnextureDetailedView(AnnextureDetailedViewReq req)
        {
            var ListResponse = new ListResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    var result = db.Database.SqlQuery<AnnextureDetailedViewResp>("Usp_getAnnextureDetailedView @AnnexureId",
                     new SqlParameter("AnnexureId", req.AnnexureId)).ToList();

                    if (result != null && result.Count > 0)
                    {
                        List<long> optionsCount;
                        foreach (AnnextureDetailedViewResp advr in result)
                        {
                            advr.SchemeName = db.Database.SqlQuery<string>("usp_getExercisedSchemes @ExerciseId",
                     new SqlParameter("ExerciseId", advr.ExerciseID)).ToList();
                            optionsCount = null;
                            optionsCount = db.Database.SqlQuery<long>("usp_getExercisedOptions @ExerciseId",
                     new SqlParameter("ExerciseId", advr.ExerciseID)).ToList();
                            if (optionsCount != null)
                            {
                                if (optionsCount.Count > 0)
                                {
                                    advr.OptionsOpted = optionsCount[0];
                                }
                            }
                        }

                        ListResponse = new ListResponse()
                        {
                            ID = 1,
                            ResponseData = result,
                            Message = "Success"

                        };
                        return Ok(ListResponse);
                    }
                    else
                    {
                        ListResponse = new ListResponse()
                        {
                            ID = 0,
                            ResponseData = null,
                            Message = "Success"
                        };
                        return Ok(ListResponse);
                    }

                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }

        }


        [ActionName("AddDISlip")]
        [HttpPost]
        public IHttpActionResult AddDISlip(HttpRequestMessage requestMessage, [FromBody] DISlipReq reqjson)
        {
            var ListResponse = new ListResponse();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    IEnumerable<string> test;
                    if (requestMessage.Headers.TryGetValues("UserName", out test))
                    {


                        var r = requestMessage.Headers.GetValues("UserName");
                        if (!db.Database.SqlQuery<bool>(
                                     "usp_checkUserTrust @Username",
                                     new SqlParameter("@Username", r.ElementAt(0))
                                     ).FirstOrDefault())
                        {
                            return BadRequest();
                        }

                        else
                        {
                            var disc = (from dis in db.DIslips
                                        where (dis.SerialNo == reqjson.SerialNo)
                                        select new { dis.Id }).ToList();
                            if (disc.Count > 0)
                            {
                                ListResponse = new ListResponse()
                                {
                                    ID = 0,
                                    ResponseData = null,
                                    Message = "DI Slip Serial No. already exists."

                                };
                                return Ok(ListResponse);
                            }
                            //DISlipReq reqjson = JsonConvert.DeserializeObject<DISlipReq>(HttpContext.Current.Request.Params["reqjson"]);
                            /* if (HttpContext.Current.Request.Files.Count > 0)
                             {
                                 string parentDirectory = ConfigurationManager.AppSettings["DISlip"];
                                 if (!Directory.Exists(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory)))
                                 {
                                     Directory.CreateDirectory(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory));
                                 }
                                 foreach (string key in HttpContext.Current.Request.Files)
                                 {
                                     HttpPostedFile f = HttpContext.Current.Request.Files[key];
                                     string FileName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                                     var FileExtension = Path.GetExtension(f.FileName).Substring(1);
                                     var Fname = FileName + "." + FileExtension;
                                     f.SaveAs(System.Web.Hosting.HostingEnvironment.MapPath("~/" + parentDirectory + "/") + Fname);
                                     reqjson.DISlipFormURL = ConfigurationManager.AppSettings["DISlip"] + "/" + parentDirectory + "/" + Fname;
                                 }
                             }*/

                            Random strRandomNo = new Random();
                            string strrno = strRandomNo.Next(100000, 999999).ToString();

                            DIslip d = (new DIslip
                            {
                                //AccountNo = reqjson.AccountNo,
                                DISlipDate = reqjson.DISlipDate,
                                DISlipFormURL = reqjson.DISlipFormURL,
                                DPMasterID = reqjson.DPMasterID,
                                DepositoryId = reqjson.DepositoryMasterID,
                                AnnexureId = reqjson.AnnexureID,
                                CounterDPId = reqjson.CounterDPID,//ClientID 10/08
                                CounterClientId = reqjson.CounterClientID,
                                SerialNo = reqjson.SerialNo,
                                CreatedDate = DateTime.Now,
                                Status = "Submitted",
                                AllocationDate = reqjson.AllocationDate,
                                Instruction = reqjson.Instruction,
                                //ExecutionDate = reqjson.ExecutionDate,
                                //ExerciseID = reqjson.ExerciseID,
                                //FirstHolder = reqjson.FirstHolder,
                                //MarketTradeCMName = reqjson.MarketTradeCMName,
                                //MarketTradeINCMBPId = reqjson.MarketTradeINCMBPId,
                                //MarketTradeMarketType = reqjson.MarketTradeMarketType,
                                //MarketTradeSettlementNo = reqjson.MarketTradeSettlementNo,
                                //OffMarketTradeClientId = reqjson.OffMarketTradeClientId,
                                //OffMarketTradeConsideration = reqjson.OffMarketTradeConsideration,
                                //OffMarketTradeDPName = reqjson.OffMarketTradeDPName,
                                //OffMarketTradeINDPId = reqjson.OffMarketTradeINDPId,
                                //OffMarketTradeReason = reqjson.OffMarketTradeReason,
                                //SecondHolder = reqjson.SecondHolder,
                                //TFIdNo = reqjson.TFIdNo,
                                //ThirdHolder = reqjson.ThirdHolder,
                                //TotalISINs = reqjson.TotalISINs,
                                IsActive = true,

                                DISlip_RequestNo = strrno

                            });
                            db.DIslips.Add(d);
                            db.SaveChanges();
                            int id = d.Id;
                            //For trust to employee : { { Trust} } has been { { action} } for exercise request number { { exercise request number} }
                            // acknowledged payment b details/approved details/rejected details/resubmitted details 
                            // created annexure/created DI Slip

                            int AnnId = Convert.ToInt32(d.AnnexureId);
                            var empN = (from aem in db.AnnexureExerciseMappings
                                        join eef in db.EmployeeExerciseForms on aem.ExerciseId equals eef.ID
                                        join em in db.EmployeeMasters on eef.TokenNumber equals em.EmpID
                                        where (aem.AnnexureId == AnnId)
                                        //select new { em.Id, eef.ExerciseNumber }).SingleOrDefault();
                                        select new { em.Id, eef.ExerciseNumber }).ToList();

                            foreach (var item in empN)
                            {
                                var message = "Trust has been created DI Slip  for request number " + item.ExerciseNumber + " !!";
                                notify(message, "L", DateTime.Now, item.Id, 0, false, false);

                            }

                            foreach (ISINData isind in reqjson.ISINs)
                            {
                                ISIN i = (new ISIN
                                {
                                    ISIN1 = isind.ISIN,
                                    SecurityName = isind.SecurityName,
                                    Quantity = isind.Quantity,
                                    QuantityInWords = isind.QuantityInWords,
                                    IsActive = true
                                });
                                db.ISINs.Add(i);
                                db.SaveChanges();
                                int _id = i.Id;
                                DISlipISINMapping map = (new DISlipISINMapping
                                {
                                    ISINId = _id,
                                    DISlipId = id,
                                    IsActive = true
                                });
                                db.DISlipISINMappings.Add(map);
                                db.SaveChanges();


                            }


                            db.Database.SqlQuery<AddDISlip_statusUpdation>("Usp_Update_ExerciseStatus @AnnexureID",
                                   new SqlParameter("AnnexureID", reqjson.AnnexureID)
                                    ).ToList();


                            //db.Database.SqlQuery<AddDISlip_statusUpdation>("Usp_Update_Above1000Exercise @AnnexureID",
                            //      new SqlParameter("AnnexureID", reqjson.AnnexureID)
                            //       ).ToList();




                            //EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                            //             new SqlParameter("mailer", "FormCAbove1000")
                            //             ).FirstOrDefault();
                            //EmailData data1 = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                            //             new SqlParameter("mailer", "FormCBelow1000")
                            //             ).FirstOrDefault();

                            ////var list = db.Database.SqlQuery<AllEmailsFormCOptions>("USP_FormCOptionTransferMail").ToList();
                            //List<AllEmailsFormCOptions> list = db.Database.SqlQuery<AllEmailsFormCOptions>("USP_FormCOptionTransferMail").ToList();

                            //int emailcount = list.Count;
                            //int successful = 0;
                            //int failed = 0;

                            //for (int i = 0; i < emailcount; i++)
                            //{
                            //    if (list[i].NoOfExerciseOptions >= 1000)
                            //    {
                            //        bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmployeeName, list[i].OfficialEmailId, data.EmailSubject.Replace("_Allocationdate_", list[i].Allocationdate.ToString("dd-MMM-yyyy")), data.EmailContent.Replace("_Date_", DateTime.Now.ToString("dd-MMM-yyyy")).Replace("_Date2_", list[i].Allocationdate.AddDays(2).ToString("dd-MMM-yyyy")).Replace("_TOKEN_", list[i].EmpID).Replace("_NAME_", list[i].EmployeeName).Replace("_Allocationdate_", list[i].Allocationdate.ToString("dd-MMM-yyyy")).Replace("_NoOfExerciseOptions_", list[i].NoOfExerciseOptions.ToString()), data.Attachment, "FormCAbove1000");
                            //        if (emailsent)
                            //        {
                            //            db.Database.ExecuteSqlCommand("USP_FormCOptionUpdate @FormAID", new SqlParameter("FormAID", list[i].FAID));
                            //            successful++;
                            //        }
                            //        else
                            //        {

                            //            failed++;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        bool emailsent = Mailer.SendEmailAll(list[i].EmpID, list[i].EmployeeName, list[i].OfficialEmailId, data1.EmailSubject, data1.EmailContent.Replace("_DATE_", DateTime.Now.ToString("dd-MMM-yyyy")).Replace("_TOKEN_", list[i].EmpID).Replace("_NAME_", list[i].EmployeeName), data1.Attachment, "FormCBelow1000");
                            //        if (emailsent)
                            //        {
                            //            db.Database.ExecuteSqlCommand("USP_FormCOptionUpdate @FormAID", new SqlParameter("FormAID", list[i].FAID));
                            //            successful++;
                            //        }
                            //        else
                            //        {

                            //            failed++;
                            //        }
                             //   }
                           // }



                            ListResponse = new ListResponse()
                            {
                                ID = 1,
                                ResponseData = null,
                                Message = "Record saved successfully"
                            };
                            return Ok(ListResponse);
                        }

                    }

                    else
                    {
                        return BadRequest();
                    }
                }
                catch (Exception ex)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Some error occurred while processign the request" + " " + ex.Message
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }

            }

        }



        [ActionName("UploadDISlip")]
        [HttpPost]
        public IHttpActionResult UploadDISlip([FromBody] DISlipUpload reqUp)
        {
            var ListResponse = new ListResponse();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    bool filevalidity = true;

                    if (reqUp.UploadFile != null)
                    {
                        if (reqUp.UploadFile != "")
                        {
                            byte[] bytes = Convert.FromBase64String(reqUp.UploadFile);
                            string hex = BitConverter.ToString(bytes);
                            string magicCheck = hex.Substring(0, 35);

                            if (magicCheck == "FF-D8-FF-E0-00-10-4A-46-49-46-00-01" || magicCheck.Substring(0, 14) == "25-50-44-46-2D" || magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" || magicCheck.Substring(0, 14) == "25-50-44-46-2d" || magicCheck.Substring(0, 11) == "FF-D8-FF-DB" || magicCheck.Substring(0, 11) == "FF-D8-FF-EE" || magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
                            {
                                filevalidity = true;
                            }
                            else
                            {
                                filevalidity = false;
                            }
                        }
                    }

                    if (!filevalidity)
                    {
                        return BadRequest("Invalid File Type");
                    }
                    else
                    {
                        string file = DISlipUploads + reqUp.UploadFile;
                        if (File.Exists(file))
                        {
                            System.IO.Directory.Move(file, DISlipUploads + reqUp.UploadFile);
                        }
                        var di = db.DIslips.Where(e => e.Id == reqUp.DISlipID).SingleOrDefault();
                        if (di != null)
                        {
                            di.Status = "Close"; // Status value on DIslip insertion : "Submitted" and when document uploaded it with be "Close"  
                            di.UploadFile = reqUp.UploadFile;
                            //DIslip d = (new DIslip
                            //{
                            //   Status = "Close", // Status value on DIslip insertion : "Submitted" and when document uploaded it with be "Close"                 
                            //    UploadFile = file

                            //});



                        }
                        db.SaveChanges();
                        ListResponse = new ListResponse()
                        {
                            ID = 1,
                            ResponseData = null,
                            Message = "Record saved successfully"
                        };
                        return Ok(ListResponse);
                    }
                }
                catch (Exception ex)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Some error occurred while processign the request" + " " + ex.Message
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }

            }

        }
        [HttpPost, ActionName("GetDISlipList")]
        public IHttpActionResult GetDISlipList(HttpRequestMessage requestMessage, [FromBody] GetDISlip pg)
        {
            var ListResponse = new ListResponse();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }

                    else
                    {
                        var Data = db.Database.SqlQuery<DISlipList>("USP_getDISlipList @search, @FromDate, @ToDate, @Status",
                    new SqlParameter("search", pg.Search),
                    new SqlParameter("FromDate", ((object)pg.FromDate) ?? DBNull.Value),
                    new SqlParameter("ToDate", ((object)pg.ToDate) ?? DBNull.Value),
                    new SqlParameter("Status", ((object)pg.Distatus) ?? DBNull.Value)
                    ).ToList();

                        if (Data != null && Data.Count > 0)
                        {
                            int iPageSize = 10;
                            var paged = Data.OrderByDescending(x => x.CreatedDate).Skip((int.Parse(pg.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                            ListResponse.ID = 1;
                            ListResponse.ResponseData = paged;
                            ListResponse.Message = "Success";
                            ListResponse.Count = Data.Count();
                            return Ok(ListResponse);
                        }

                        else
                        {
                            ListResponse.ID = 0;
                            ListResponse.ResponseData = null;
                            ListResponse.Message = "Failed";
                            ListResponse.Count = 0;
                            return Ok(ListResponse);

                        }
                    }

                }

                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }


        [HttpPost, ActionName("Get_PendingAnnextureList")]
        public IHttpActionResult Get_PendingAnnextureList(HttpRequestMessage requestMessage, [FromBody] AnnexurePendingReq request)
        {

            AnnextureList objAnnextureList = new AnnextureList();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }

                    else
                    {
                        objAnnextureList.PendingAnnextureList = new List<PendingAnnextureList>();
                        objAnnextureList.PendingAnnextureList = db.Database.SqlQuery<PendingAnnextureList>("USP_AnnexurePending @SearchValue",
                            new SqlParameter("SearchValue", request.SearchValue)
                            ).ToList();

                        if (objAnnextureList.PendingAnnextureList.Count > 0)
                        {
                            int iPageSize = 100;
                            var paged = objAnnextureList.PendingAnnextureList.OrderByDescending(x => x.AnnexureDate).Skip((int.Parse(request.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                            objAnnextureList.PendingAnnextureList = paged.AsEnumerable().ToList();
                            objAnnextureList.Message = "Success";
                            objAnnextureList.Count = objAnnextureList.PendingAnnextureList.Count();
                            return Ok(objAnnextureList);
                        }
                        else
                        {
                            objAnnextureList.Count = 0;
                            objAnnextureList.Message = "No Record Found!!!";
                            return Ok(objAnnextureList);
                        }
                    }

                }

                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                objAnnextureList.Message = "Error occurred.";
                return Content(HttpStatusCode.InternalServerError, objAnnextureList);
            }
        }

        [HttpPost, ActionName("ExerciseStatusUpdation")]
        public IHttpActionResult ExerciseStatusUpdation([FromBody] ExerciseApprovRejectList_req request)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    AlertResponse ar = new AlertResponse();
                    MRiseDetResponse mRiseDetResponse = new MRiseDetResponse();
                    if (request.ExerciseApprovRejectListData.Count > 0 && request.ExerciseApprovRejectListData != null)
                    {
                        string _remarks = string.Empty;
                        _remarks = request.Remarks;
                        bool minusCount = false;
                        bool JExists = false;
                        if (request.ExerciseApprovRejectListData[0].Status.Trim() == "J")
                        {
                            JExists = true;
                        }
                        foreach (ExerciseApprovRejectListData AppRejList in request.ExerciseApprovRejectListData)
                        {
                            if (AppRejList.Status.Trim() == "J")
                            {
                                minusCount = true;
                                ar = SendAlert(AppRejList.ExerciseId ?? 0, "ShareTransferJ");

                            }
                            db.Database.SqlQuery<ExerciseApprovRejectListData>("sp_Update_ExerciseApproveRejectStatus @ExerciseId,@Status,@Remarks",
                                new SqlParameter("ExerciseId", AppRejList.ExerciseId),
                              new SqlParameter("Status", AppRejList.Status),
                              new SqlParameter("Remarks", _remarks ?? SqlString.Null)
                               ).ToList();

                            //if (AppRejList.Status.Trim() == "J")
                            //{
                            //    bool FormcRequired = db.Database.SqlQuery<bool>("sp_FormCCheck @ExerciseId",
                            //   new SqlParameter("ExerciseId", AppRejList.ExerciseId)
                            //  ).FirstOrDefault();


                            //if (FormcRequired)
                            //{






                            //}
                            //    }


                            // [Start] Mrise

                          //  if (AppRejList.Status.Trim() == "J")
                          //  {
                          //      bool sendMRise = true;
                          //      AlertInfo ai = new AlertInfo();
                          //      ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertDetails @ExerciseId, @Type",
                          //new SqlParameter("ExerciseId", AppRejList.ExerciseId),
                          //new SqlParameter("Type", "ShareTransferJ")).FirstOrDefault();

                          //      mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity,@TokenNumber",
                          //    new SqlParameter("Activity", "MESOP Transfer To Demat"),
                          //    new SqlParameter("TokenNumber", ai.TokenNumber)
                          //    ).FirstOrDefault();

                          //      if (mRiseDetResponse.isMnM == true)
                          //      {
                          //          string content = mRiseDetResponse.Content.Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", DateTime.Now.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", Convert.ToString(ai.Options)).Replace("_TRANSFERDATE_", Convert.ToString(ai.TransferDate));
                          //          bool mrise = MriseAuth.GetServiceResponse(ai.TokenNumber, Convert.ToInt32(AppRejList.ExerciseId), mRiseDetResponse.Identifier, content);

                          //      }

                          //  }

                            // [End] MRise


                            if (AppRejList.Status.Trim() == "K")
                            {
                                db.Database.ExecuteSqlCommand(
                       "usp_reverseOptionsK @ExerciseId",
                       new SqlParameter("ExerciseId", AppRejList.ExerciseId));
                                ar = SendAlert(AppRejList.ExerciseId ?? 0, "ShareTransferK");

                                //[start] mrise
                                
                        //        string Token = db.Database.SqlQuery<string>("usp_GetTokenNumberFromId @ExerciseId",
                        //new SqlParameter("ExerciseId", AppRejList.ExerciseId)
                        //).FirstOrDefault();
                        //        if (Token != null)
                        //        {
                        //            MRiseDetResponse mRiseDetResponsen = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity, @TokenNumber",
                        //new SqlParameter("Activity", "MESOP Share Transfer Rejection"),
                        //new SqlParameter("TokenNumber", Token ?? (object)DBNull.Value)
                        //).FirstOrDefault();
                        //            if (mRiseDetResponsen.isMnM == true)
                        //            {
                        //                string exnum = db.Database.SqlQuery<string>("usp_GetExerciseNumberFromId @ExerciseId",
                        //       new SqlParameter("ExerciseId", AppRejList.ExerciseId)
                        //       ).FirstOrDefault();
                        //                if (exnum != null)
                        //                {
                        //                    int options = db.Database.SqlQuery<int>("usp_GetTotalOptionsFromId @ExerciseId",
                        //new SqlParameter("ExerciseId", AppRejList.ExerciseId)
                        //).FirstOrDefault();

                        //                    mRiseDetResponsen.Content = mRiseDetResponsen.Content.Replace("_OPTIONS_", options.ToString()).Replace("_REMARKS_", AppRejList.Remarks);
                        //                    bool mrise = MriseAuth.GetServiceResponse(Token, Convert.ToInt32(exnum), mRiseDetResponsen.Identifier, mRiseDetResponsen.Content);
                        //                }
                        //            }
                                   
                        //        }

                                //[end] mrise

                            }
                            if (JExists)
                            {
                                db.Database.ExecuteSqlCommand(
                               "usp_GetOptionsCountFromAnnexureNew @ExId",
                               new SqlParameter("ExId", AppRejList.ExerciseId));
                            }
                        }

                        return Ok("Success");
                    }
                    else
                    {
                        return Ok("No Record Found!!!");
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        static bool IsEmailValid(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        [ActionName("GetEmployeeInfo_Test")]
        [HttpPost]
        public IHttpActionResult GetEmployeeInfo_Test([FromBody] EmployeeInput employeeInput)
        {
            try
            {
                using (var db = new esopdbEntities())
                {

                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[USP_GetEmployeeInfo]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;
                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@ExerciseID";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = employeeInput.ExerciseNo;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var employeesInfos = new List<EmployeesInfo>();
                    employeesInfos = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<EmployeesInfo>(reader).ToList();

                    SMS objsms = new SMS();
                    // objsms.SMSSend_LDAPServer("8108821077", "Use 123456 as OTP to verify your identity. Do not share OTP with anyone. Mahindra Integrated Business Solutions.");
                    //reader.NextResult();
                    //var schemeDetails = new List<SchemeDetails>();
                    //schemeDetails = ((IObjectContextAdapter)db)
                    //.ObjectContext
                    //.Translate<SchemeDetails>(reader).ToList();

                    //employeesInfos.FirstOrDefault().ListSchemes = schemeDetails;
                    //var result = db.Database.SqlQuery<EmployeesInfo>("USP_GetEmployeeInfo @ExcerciseNo",
                    //new SqlParameter("ExcerciseNo", employeeInput.ExerciseNo)).ToList();
                    if (employeesInfos.Count() > 0)
                    {
                        var response = new
                        {
                            ID = 1,
                            Message = "Success",
                            ResponseData = employeesInfos,
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            ID = 2,
                            Message = "Failed",
                            ResponseData = "",
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ex)
            {
                return InternalServerError();
            }

        }

        [HttpPost, ActionName("Get_InstructionSlipAnnexureList")]
        public IHttpActionResult Get_InstructionSlipAnnexureList(HttpRequestMessage requestMessage, [FromBody] Get_InstructionSlipAnnexureList_req req)
        {
            var ListResponse = new ListResponse();
            try
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r = requestMessage.Headers.GetValues("UserName");
                    if (!db.Database.SqlQuery<bool>(
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }

                    else
                    {
                        var Data = db.Database.SqlQuery<Get_InstructionSlipAnnexureList_resp>("Usp_Get_InstructionSlipAnnexureList @AnnexureId",
                    new SqlParameter("AnnexureId", req.AnnexureID)).ToList();

                        if (Data != null && Data.Count > 0)
                        {

                            ListResponse = new ListResponse()
                            {
                                ID = 1,
                                ResponseData = Data,
                                Message = "Success"
                            };
                            return Ok(ListResponse);
                        }
                        else

                        {
                            ListResponse = new ListResponse()
                            {
                                ID = 0,
                                ResponseData = null,
                                Message = "Success"
                            };
                            return Ok(ListResponse);


                        }
                    }

                }

                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                ListResponse = new ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        [HttpPost, ActionName("Add_InstructionSlipAnnexureList")]
        public IHttpActionResult Add_InstructionSlipAnnexureList(HttpRequestMessage requestMessage, [FromBody] Add_InstructionSlipAnnexureList_req req)
        {
            string response = string.Empty;
            var ListResponse = new ListResponse();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    IEnumerable<string> test;
                    if (requestMessage.Headers.TryGetValues("UserName", out test))
                    {


                        var r = requestMessage.Headers.GetValues("UserName");
                        if (!db.Database.SqlQuery<bool>(
                                     "usp_checkUserTrust @Username",
                                     new SqlParameter("@Username", r.ElementAt(0))
                                     ).FirstOrDefault())
                        {
                            return BadRequest();
                        }

                        else
                        {
                            db.Database.SqlQuery<Add_InstructionSlipAnnexureList_req>("Usp_Insert_InstructionSlipAnnexureList @AnnexureID,@SlipSrNo,@SourceDPID,@SourceClientID,@ExecutionDate,@CreatedBy",
                                     new SqlParameter("AnnexureID", req.AnnexureID),
                                   new SqlParameter("SlipSrNo", DBNull.Value),//req.SlipSrNo),
                                   new SqlParameter("SourceDPID", req.SourceDPID),
                                   new SqlParameter("SourceClientID", req.SourceClientID),
                                   new SqlParameter("ExecutionDate", req.ExecutionDate),
                                   new SqlParameter("CreatedBy", req.CreatedBy)).ToList();

                            ListResponse = new ListResponse()
                            {
                                ID = 1,
                                ResponseData = null,
                                Message = "Success"
                            };
                            return Ok(ListResponse);
                        }

                    }

                    else
                    {
                        return BadRequest();
                    }
                }

                catch (Exception ex)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Failed"
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }
            }

        }

    }
}