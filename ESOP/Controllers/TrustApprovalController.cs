using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static ESOP.Helper.Alerts;
using static ESOP.Models.TrustBindingModel;
using System.Configuration;
using System.Web.Script.Serialization;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 3 })]
    public class TrustApprovalController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        string DematUploads = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("DematUploads");


        [ActionName("SecretarialReport")]
        [HttpPost]
        public IHttpActionResult SecretarialReport([FromBody]VestingReq param)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                try
                {
                    List<VestingDetails> vest = new List<VestingDetails>();
                    vest = db.Database.SqlQuery<VestingDetails>("SecretarialReportTrustByLotID @LotID",
                        new SqlParameter("LotID", ((object)param.LotId) ?? DBNull.Value)).ToList();

                    return Ok(vest);

                    //List<Dictionary<string, object>> vestData = new List<Dictionary<string, object>>();

                    //var result = db.Database.SqlQuery<Dictionary<string, object>>("SecretarialReportTrust @pageStart, @LotID",
                    //    new SqlParameter("pageStart", ((object)param.PageNo) ?? DBNull.Value),
                    //    new SqlParameter("LotID", ((object)param.LotId) ?? DBNull.Value)).ToList();

                    //vestData.AddRange(result);

                    //return Ok(vestData);

                    //string conString = ConfigurationManager.ConnectionStrings["esopdbEntities"].ConnectionString;
                    //string storedProcedureName = "SecretarialReportTrust";


                    //using (SqlConnection connection = new SqlConnection(conString))
                    //{
                    //    connection.Open();

                    //    using (SqlCommand command = new SqlCommand(storedProcedureName, connection))
                    //    {
                    //        command.CommandType = CommandType.StoredProcedure;
                    //        command.Parameters.Add(new SqlParameter("@pageStart", SqlDbType.Int)
                    //        {
                    //            Value = param.PageNo
                    //        });
                    //        command.Parameters.Add(new SqlParameter("@LotId", SqlDbType.Int)
                    //        {
                    //            Value = param.LotId
                    //        });

                    //        using (SqlDataReader reader = command.ExecuteReader())
                    //        {
                    //            VestingDetails vestdata = new VestingDetails();
                    //            if (reader.Read())
                    //            {
                    //                for (int i = 0; i < reader.FieldCount; i++)
                    //                {
                    //                    string columnName = reader.GetName(i);
                    //                    object value = reader.GetValue(i);

                    //                    vestdata.VestingDates.Add(columnName, value);
                    //                }
                    //            }
                    //            connection.Close();
                    //            return Ok(vestdata);
                    //        }

                    //        //if (vest.Count >= 1)
                    //        //{
                    //        //    foreach(var v in vest)
                    //        //    {
                    //        //        List<VestingDetails> vestDate = new List<VestingDetails>();
                    //        //        vestDate = db.Database.SqlQuery<VestingDetails>("uspGetVestingDate @SchemeID",
                    //        //            new SqlParameter("SchemeId", v.SchemeID)).ToList();
                    //        //    }
                    //        //}
                    //    }
                    //}

                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }

            }
        }


        [ActionName("SecretarialReportTrustByEmpId")]
        [HttpPost]
        public IHttpActionResult SecretarialReportTrustByEmpId([FromBody]VestingReq param)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                try
                {
                    List<VestingDetails> vest = new List<VestingDetails>();
                    vest = db.Database.SqlQuery<VestingDetails>("SecretarialReportTrustByEmpId @pageStart, @LotID",
                        new SqlParameter("pageStart", ((object)param.PageNo) ?? DBNull.Value),
                        new SqlParameter("LotID", ((object)param.LotId) ?? DBNull.Value)).ToList();
                  
                    return Ok(vest);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }

            }
        }


        //[start] 
   

   
        [ActionName("SecretarialReportByLot")]
        [HttpPost]
        public IHttpActionResult SecretarialReportByLot([FromBody]VestingReq param)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<VestingDetailsDet> vest = new List<VestingDetailsDet>();
                    vest = db.Database.SqlQuery<VestingDetailsDet>("SecretarialReportTrustByLotID @LotID",
                        new SqlParameter("LotID", ((object)param.LotId) ?? DBNull.Value)).ToList();

                    List<VestingDetailsDet> distinctSchemeID = new List<VestingDetailsDet>();
                    distinctSchemeID = db.Database.SqlQuery<VestingDetailsDet>("DistinctSchemeIdByLotID @LotID",
                        new SqlParameter("LotId", ((object)param.LotId) ?? DBNull.Value)).ToList();


                    var jsonData = new List<TrustBindingModel.Scheme>();                  


                    foreach (var item in distinctSchemeID)
                    {
                        var scheme = new TrustBindingModel.Scheme
                        {
                            SchemeId = item.SchemeID,
                            //                    VestingDates = new Dictionary<int, List<DateTime>>
                            //{
                            //    { item.SchemeID, GetVestingDates(item.SchemeID) } // Populate the dictionary
                            //},

                            VestingDates = GetVestingDates(item.SchemeID),
                            //VestingDates = GetVestingDates(item.SchemeID).Select(date => new List<DateTime> { date }).ToList(),

                            Data = GetDataBySchemeID(item.SchemeID, vest),

                            Sum = GetSumBySchemeID(item.SchemeID, vest),

                            TotalSum = GetTotalSum(vest)

                            //Data = new List<VestingDetailsDet>
                            //{
                            //    new VestingDetailsDet
                            //    {
                            //        Empid = item.Empid,
                            //        Name = item.Name,
                            //        CommunicationAddress = item.CommunicationAddress,
                            //        ITPAN = item.ITPAN,
                            //        GrantLedger1 = item.GrantLedger1,
                            //        GrantLedger2 = item.GrantLedger2,
                            //        GrantLedger3 = item.GrantLedger3,
                            //        GrantLedger4= item.GrantLedger4,
                            //        GrantLedger5= item.GrantLedger5,
                            //        Total = item.Total,
                            //        NoOfSharesExercised= item.NoOfSharesExercised,
                            //        ExercisePrice=item.ExercisePrice,
                            //        Consideration=item.Consideration,
                            //        DateOfCredit=item.DateOfCredit                              

                            //    }
                            //}
                        };

                        jsonData.Add(scheme);
                    }

                    //var serializer = new JavaScriptSerializer();
                    //var serializedData = serializer.Serialize(jsonData);

                    return Ok(jsonData);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }


        public List<VestingDetailsDet> GetDataBySchemeID(int schemeid, List<VestingDetailsDet> vest)
        {
            //List<VestingDetailsDet> vest = new List<VestingDetailsDet>();
            //vest = db.Database.SqlQuery<VestingDetailsDet>("SecretarialReportTrustByLotID @LotID",
            //    new SqlParameter("LotID", ((object)LotId) ?? DBNull.Value)).ToList();
            
            var jsondata = new List<VestingDetailsDet>();
            
            foreach (var item in vest)
            {

                if (item.SchemeID == schemeid)
                {
                    var SchemeData = new VestingDetailsDet
                    {
                        Empid = item.Empid,
                        Name = item.Name,
                        CommunicationAddress = item.CommunicationAddress,
                        ITPAN = item.ITPAN,
                        GrantLedger1 = item.GrantLedger1,
                        GrantLedger2 = item.GrantLedger2,
                        GrantLedger3 = item.GrantLedger3,
                        GrantLedger4= item.GrantLedger4,
                        GrantLedger5= item.GrantLedger5,
                        Total = item.Total,
                        NoOfSharesExercised= item.NoOfSharesExercised,
                        ExercisePrice=item.ExercisePrice,
                        Consideration=item.Consideration,
                        DateOfCredit=item.DateOfCredit                    
                    };

                    jsondata.Add(SchemeData);
                                        
                }
            }
            
            return (jsondata);
        }

        public Sum GetSumBySchemeID(int schemeid, List<VestingDetailsDet> vest)
        {
            //List<VestingDetailsDet> vest = new List<VestingDetailsDet>();
            //vest = db.Database.SqlQuery<VestingDetailsDet>("SecretarialReportTrustByLotID @LotID",
            //    new SqlParameter("LotID", ((object)LotId) ?? DBNull.Value)).ToList();

            //var jsondata = new List<Sum>();

            decimal? consideration = 0;
            int total = 0;
            int totalSharesExercised = 0;
            int? g1 = 0;
            int? g2 = 0;
            int? g3 = 0;
            int? g4 = 0;
            int? g5 = 0;

            foreach (var item in vest)
            {
                if (item.SchemeID == schemeid)
                {
                    consideration += item.Consideration;
                    total += item.Total;
                    totalSharesExercised += item.NoOfSharesExercised;
                    g1 += item.GrantLedger1;
                    g2 += item.GrantLedger2;
                    g3 += item.GrantLedger3;
                    g4 += item.GrantLedger4;
                    g5 += item.GrantLedger5;
                }

            }

            var sumOfData = new Sum
            {
                Consideration =  consideration,
                Total = total,
                NoOfSharesExercised = totalSharesExercised,
                GrantLedger1 = g1,
                GrantLedger2 = g2,
                GrantLedger3 = g3,
                GrantLedger4 = g4,
                GrantLedger5 = g5,                   
            };

            //jsondata.Add(sumOfData);

          
            
            return (sumOfData);
        }

        public Sum GetTotalSum(List<VestingDetailsDet> vest)
        {
            //var jsondata = new List<Sum>();

            decimal? consideration = 0;
            int total = 0;
            int totalSharesExercised = 0;
            int? g1 = 0;
            int? g2 = 0;
            int? g3 = 0;
            int? g4 = 0;
            int? g5 = 0;

            foreach (var item in vest)
            {                
                consideration += item.Consideration;
                total += item.Total;
                totalSharesExercised += item.NoOfSharesExercised;
                g1 += item.GrantLedger1;
                g2 += item.GrantLedger2;
                g3 += item.GrantLedger3;
                g4 += item.GrantLedger4;
                g5 += item.GrantLedger5;                

            }

            var sumOfData = new Sum
            {
                Consideration = consideration,
                Total = total,
                NoOfSharesExercised = totalSharesExercised,
                GrantLedger1 = g1,
                GrantLedger2 = g2,
                GrantLedger3 = g3,
                GrantLedger4 = g4,
                GrantLedger5 = g5,
            };

            //jsondata.Add(sumOfData);

            return (sumOfData);
        }


        // Helper method to get vesting dates from the item
        //private List<DateTime> GetVestingDates(int schemeid)
        //{
        //    var vestingDates = db.Database.SqlQuery<DateTime>("uspGetVestingDate @SchemeID",
        //                    new SqlParameter("SchemeID", schemeid)).ToList();
        //    return vestingDates;
        //}


        //private List<string> GetVestingDates(int schemeid)
        //{
        //    var vestingDates = db.Database.SqlQuery<DateTime>("uspGetVestingDate @SchemeID",
        //                    new SqlParameter("SchemeID", schemeid)).ToList();

        //    List<string> formattedDates = vestingDates.Select(date => date.ToString("yyyy-MM-ddTHH:mm:ss")).ToList();
        //    return formattedDates;
        //}


        //private List<string> GetVestingDates(int schemeid)
        //{
        //    var vestingDates = db.Database.SqlQuery<DateTime>("uspGetVestingDate @SchemeID",
        //                    new SqlParameter("SchemeID", schemeid)).ToList();

        //    List<string> formattedDates = vestingDates.Select(date => date.ToString("yyyy-MM-ddTHH:mm:ss")).ToList();
        //    return formattedDates;
        //}

        //private List<DateTime> GetVestingDates(int schemeid)
        //{
        //    var vestingDates = db.Database.SqlQuery<DateTime>("uspGetVestingDate @SchemeID",
        //                    new SqlParameter("SchemeID", schemeid)).ToList();

        //    return vestingDates;
        //}

        private List<string> GetVestingDates(int schemeid)
        {
            var vestingDates = db.Database.SqlQuery<DateTime>("uspGetVestingDate @SchemeID",
                                    new SqlParameter("SchemeID", schemeid)).ToList();

            List<string> formattedDates = vestingDates.Select(date => date.ToString("yyyy-MM-ddTHH:mm:ss")).ToList();
            return formattedDates;
        }



        public class VestingDateResult
        {
            public int SchemeId { get; set; }
            public DateTime VestingDate { get; set; }
        }
        
        //[end]




        [ActionName("SetStaticFMV")]
        [HttpPost]
        public IHttpActionResult SetStaticFMV([FromBody] StaticFMV getApprove)
        {
            db.Database.ExecuteSqlCommand(
                                 "usp_InsertStaticFMV @FMV",
                                 new SqlParameter("@FMV", getApprove.FMV)
                                 );
            return Ok();
        }

        [ActionName("GetPendingPaymentExercises")]
        [HttpPost]
        public IHttpActionResult GetPendingPaymentExercises([FromBody] PendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<PendingPaymentExercises> pstu = new List<PendingPaymentExercises>();
                    pstu = db.Database.SqlQuery<PendingPaymentExercises>(
                                        "usp_GetPendingPaymentExercises @PageNo, @Search",
                                 new SqlParameter("@PageNo", request.PageNo),
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value)
                                        ).ToList();
                    return Ok(pstu);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }

        [ActionName("GetApplicationAcknowledgedExercises")]
        [HttpPost]
        public IHttpActionResult GetApplicationAcknowledgedExercises([FromBody] PendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<PendingPaymentExercises> pstu = new List<PendingPaymentExercises>();
                    pstu = db.Database.SqlQuery<PendingPaymentExercises>(
                                        "usp_GetApplicationAcknowledgedExercisesMoveToLot @PageNo, @Search",
                                 new SqlParameter("@PageNo", request.PageNo),
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value)
                                        ).ToList();
                    return Ok(pstu);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }

        [ActionName("GetLotAllotedExercises")]
        [HttpPost]
        public IHttpActionResult GetLotAllotedExercises([FromBody] PendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<LotAllotedExercises> pstu = new List<LotAllotedExercises>();
                    pstu = db.Database.SqlQuery<LotAllotedExercises>(
                                        "usp_LotAllotedExercises @PageNo, @Search",
                                 new SqlParameter("@PageNo", request.PageNo),
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value)
                                        ).ToList();
                    return Ok(pstu);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }

        [ActionName("GetOpenLots")]
        [HttpPost]
        public IHttpActionResult GetOpenLots()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<OpenLot> pstu = new List<OpenLot>();
                    pstu = db.Database.SqlQuery<OpenLot>(
                                        "usp_GetOpenLots"
                                        ).ToList();
                    return Ok(pstu);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }

        [ActionName("GetPaymentDoneExercises")]
        [HttpPost]
        public IHttpActionResult GetPaymentDoneExercises([FromBody] PendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<PaymentDoneExercises> pstu = new List<PaymentDoneExercises>();
                    pstu = db.Database.SqlQuery<PaymentDoneExercises>(
                                        "usp_GetPendingPaymentExercises @PageNo, @Search",
                                 new SqlParameter("@PageNo", request.PageNo),
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value)
                                        ).ToList();
                    return Ok(pstu);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }

        [ActionName("SubmitApplicationPaymentDoneExercises")]
        [HttpPost]
        public IHttpActionResult SubmitApplicationPaymentDoneExercises([FromBody] CancelPendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    foreach (string exnum in request.ExerciseNumbers)
                    {
                        db.Database.ExecuteSqlCommand(
                                       "usp_SubmitApplicationPaymentDoneExercise @ExNo, @User",
                                       new SqlParameter("ExNo", exnum),
                                       new SqlParameter("User", request.Token)
                                       );
                    }
                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [ActionName("RemoveExercisesFromLot")]
        [HttpPost]
        public IHttpActionResult RemoveExercisesFromLot([FromBody] CancelPendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    foreach (string exnum in request.ExerciseNumbers)
                    {
                        db.Database.ExecuteSqlCommand(
                                       "usp_RemoveExerciseFromLot @ExNo, @User",
                                       new SqlParameter("ExNo", exnum),
                                       new SqlParameter("User", request.Token)
                                       );
                    }
                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [ActionName("MoveExercisesToLot")]
        [HttpPost]
        public IHttpActionResult MoveExercisesToLot([FromBody] MoveExercisesToLotRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    foreach (string exnum in request.ExerciseNumbers)
                    {
                        db.Database.ExecuteSqlCommand(
                                       "usp_MoveExerciseToLot @ExNo, @User, @LotId",
                                       new SqlParameter("ExNo", exnum),
                                       new SqlParameter("User", request.Token),
                                       new SqlParameter("LotId", request.LotId)
                                       );
                    }
                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [ActionName("GetReversedExercises")]
        [HttpPost]
        public IHttpActionResult GetReversedExercises([FromBody] PendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ReversedPaymentExercises> pstu = new List<ReversedPaymentExercises>();
                    pstu = db.Database.SqlQuery<ReversedPaymentExercises>(
                                        "usp_GetReversedExercises @PageNo, @Search",
                                 new SqlParameter("@PageNo", (object)request.PageNo ?? DBNull.Value),
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value)
                                        ).ToList();
                    return Ok(pstu);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [ActionName("CancelPendingPaymentExercises")]
        [HttpPost]
        public IHttpActionResult CancelPendingPaymentExercises([FromBody] CancelPendingPaymentExercisesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                                        new SqlParameter("mailer", "OptionsReversal")
                                        ).FirstOrDefault();
                    foreach (string exnum in request.ExerciseNumbers)
                    {
                        db.Database.ExecuteSqlCommand(
                                       "usp_CancelExerciseTransaction @ExNo, @User",
                                       new SqlParameter("ExNo", exnum),
                                       new SqlParameter("User", request.Token)
                                       );
                        if (data != null)
                        {
                            EmpEmailExerciseDetails ai = new EmpEmailExerciseDetails();
                            ai = db.Database.SqlQuery<EmpEmailExerciseDetails>("usp_GetEmpEmailExerciseDetails @ExerciseNo",
                                         new SqlParameter("ExerciseNo", exnum)).FirstOrDefault();
                            if (ai != null)
                            {
                                try
                                {
                                    bool emailsent = Mailer.SendEmailAll(ai.Token, ai.Name, ai.Email, data.EmailSubject.Replace("_EXERCISENUMBER_", exnum), data.EmailContent.Replace("_NAME_", ai.Name).Replace("_NOOFOPTIONS_", ai.Options.ToString()).Replace("_EXERCISEDATE_", ai.ExerciseDate.ToString("dd/MM/yyyy")), data.Attachment, "OptionsReversal");
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }
                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        //[ActionName("GetListPendingApproval")]
        //[HttpPost]
        //public IHttpActionResult GetListPendingApproval(HttpRequestMessage requestMessage, [FromBody]GetApproval getApprove)
        //{
        //    List<GetPendingNew> getResponseP = new List<GetPendingNew>();
        //    GetPen getPen = new GetPen();


        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        IEnumerable<string> test;
        //        if (requestMessage.Headers.TryGetValues("UserName", out test))
        //        {


        //            var r = requestMessage.Headers.GetValues("UserName");
        //            if (!db.Database.SqlQuery<bool>(
        //                         "usp_checkUserTrust @Username",
        //                         new SqlParameter("@Username", r.ElementAt(0))
        //                         ).FirstOrDefault())
        //            {
        //                return BadRequest();
        //            }

        //            else
        //            {
        //                if (getApprove.Status == "approve")
        //                {
        //                    var pending = (from dd in db.DematAccountDetails
        //                                   join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                                   join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                                   join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                                   where (dm.Status == true && dm.DematID == dd.ID && dm.IsActive == true)
        //                                   orderby dd.CreatedDate descending
        //                                   select new { dm.Status, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, depm.AccountTypeValue }).ToList();

        //                    if (pending != null)
        //                    {
        //                        int iPageSize = 10;
        //                        var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                            * iPageSize).Take(iPageSize).ToList();
        //                        getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                        {
        //                            Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                            TokenID = o.TokenID,
        //                            DematID = Convert.ToInt32(o.DematID),
        //                            // UploadFile = o.UploadFile,
        //                            CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                            DematAccountType = o.DematAccountType,
        //                            AccountNo = o.AccountNo,
        //                            ClientID = o.ClientID,
        //                            DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                            DepositoryName = o.DPName,
        //                            Remarks = o.Remarks,
        //                            DepositoryAccountType = o.AccountTypeValue
        //                        }).ToList();
        //                    }
        //                    getPen.getPendingNew = getResponseP;
        //                    getPen.Count = pending.Count();
        //                }
        //                else if (getApprove.Status == "pending")
        //                {
        //                    var pending = (from dd in db.DematAccountDetails
        //                                   join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                                   join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                                   join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                                   where (dm.Status == null && dm.DematID == dd.ID && dm.IsActive == true)
        //                                   orderby dd.CreatedDate descending
        //                                   select new { dm.Status, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, depm.AccountTypeValue }).ToList();

        //                    if (pending != null)
        //                    {
        //                        int iPageSize = 10;
        //                        var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                            * iPageSize).Take(iPageSize).ToList();
        //                        getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                        {
        //                            Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                            TokenID = o.TokenID,
        //                            DematID = Convert.ToInt32(o.DematID),
        //                            //UploadFile = o.UploadFile,
        //                            CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                            DematAccountType = o.DematAccountType,
        //                            AccountNo = o.AccountNo,
        //                            ClientID = o.ClientID,
        //                            DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                            DepositoryName = o.DPName,
        //                            Remarks = o.Remarks,
        //                            DepositoryAccountType = o.AccountTypeValue
        //                        }).ToList();
        //                    }
        //                    getPen.getPendingNew = getResponseP;
        //                    getPen.Count = pending.Count();
        //                }
        //                else if (getApprove.Status == "reject")
        //                {
        //                    var pending = (from dd in db.DematAccountDetails
        //                                   join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                                   join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                                   join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                                   where (dm.Status == false && dm.DematID == dd.ID && dm.IsActive == true)
        //                                   orderby dd.CreatedDate descending
        //                                   select new { dm.Status, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, depm.AccountTypeValue }).ToList();

        //                    if (pending != null)
        //                    {
        //                        int iPageSize = 10;
        //                        var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                            * iPageSize).Take(iPageSize).ToList();
        //                        getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                        {
        //                            Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                            TokenID = o.TokenID,
        //                            DematID = Convert.ToInt32(o.DematID),
        //                            // UploadFile = o.UploadFile,
        //                            CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                            DematAccountType = o.DematAccountType,
        //                            AccountNo = o.AccountNo,
        //                            ClientID = o.ClientID,
        //                            DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                            DepositoryName = o.DPName,
        //                            Remarks = o.Remarks,
        //                            DepositoryAccountType = o.AccountTypeValue
        //                        }).ToList();
        //                    }
        //                    getPen.getPendingNew = getResponseP;
        //                    getPen.Count = pending.Count();
        //                }
        //                else
        //                {
        //                    var pending = (from dd in db.DematAccountDetails
        //                                   join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                                   join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                                   join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                                   where (dm.DematID == dd.ID && dm.IsActive == true)
        //                                   orderby dd.CreatedDate descending
        //                                   select new { dm.Status, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, depm.AccountTypeValue }).ToList();

        //                    if (pending != null)
        //                    {
        //                        int iPageSize = 10;
        //                        var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                            * iPageSize).Take(iPageSize).ToList();
        //                        getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                        {
        //                            Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                            TokenID = o.TokenID,
        //                            DematID = Convert.ToInt32(o.DematID),
        //                            // UploadFile = o.UploadFile,
        //                            CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                            DematAccountType = o.DematAccountType,
        //                            AccountNo = o.AccountNo,
        //                            ClientID = o.ClientID,
        //                            DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                            DepositoryName = o.DPName,
        //                            Remarks = o.Remarks,
        //                            DepositoryAccountType = o.AccountTypeValue
        //                        }).ToList();
        //                    }
        //                    getPen.getPendingNew = getResponseP;
        //                    getPen.Count = pending.Count();
        //                }

        //                return Ok(getPen);
        //                // return Ok(pending); 
        //            }
        //        }

        //        else
        //        {
        //            return BadRequest();
        //        }
        //    }

        //}

        //[ActionName("GetListPendingApproval")]
        //[HttpPost]
        //public IHttpActionResult GetListPendingApproval([FromBody] GetApproval getApprove)
        //{
        //    List<GetPendingNew> getResponseP = new List<GetPendingNew>();
        //    GetPen getPen = new GetPen();


        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        if (getApprove.Status == "approve" && getApprove.Search != null)
        //        {


        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.Status == true && dm.DematID == dd.ID && dm.IsActive == true
        //                           && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter                                  )
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dd.DPIDNo, dm.Remarks, depm.AccountTypeValue }).ToList();




        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    // UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();

        //        }

        //        else if (getApprove.Status == "approve")
        //        {
        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.Status == true && dm.DematID == dd.ID && dm.IsActive == true)
        //                           //   && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter                                  )
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dd.DPIDNo, dm.Remarks, depm.AccountTypeValue }).ToList();




        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    // UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();
        //        }
        //        else if (getApprove.Status == "pending" && getApprove.Search != null)
        //        {
        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.Status == null && dm.DematID == dd.ID && dm.IsActive == true
        //                           && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter   
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, dd.DPIDNo, depm.AccountTypeValue }).ToList();

        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    //UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();
        //        }

        //        else if (getApprove.Status == "pending")
        //        {

        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.Status == null && dm.DematID == dd.ID && dm.IsActive == true)
        //                          // && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter   
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, dd.DPIDNo, depm.AccountTypeValue }).ToList();

        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    //UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();
        //        }


        //        else if (getApprove.Status == "reject" && getApprove.Search != null)
        //        {
        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.Status == false && dm.DematID == dd.ID && dm.IsActive == true
        //                           && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter   
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dd.DPIDNo, dm.Remarks, depm.AccountTypeValue }).ToList();

        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    // UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();
        //        }

        //        else if (getApprove.Status == "reject")
        //            {

        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.Status == false && dm.DematID == dd.ID && dm.IsActive == true)
        //                          // && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter   
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dd.DPIDNo, dm.Remarks, depm.AccountTypeValue }).ToList();

        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    // UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();
        //        }
        //        else if (getApprove.Status == null && getApprove.Search != null)
        //        {
        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.DematID == dd.ID && dm.IsActive == true
        //                          && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter   
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, dd.DPIDNo, depm.AccountTypeValue }).ToList();

        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    // UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();
        //        }


        //        else
        //        {
        //            var pending = (from dd in db.DematAccountDetails
        //                           join dm in db.DematAccountMappings on dd.ID equals dm.DematID
        //                           join dp in db.DPMasters on dd.DepositoryID equals dp.ID
        //                           join depm in db.DepositoryMasters on dd.DepositoryID equals depm.ID
        //                           join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
        //                           where (dm.DematID == dd.ID && dm.IsActive == true)
        //                       //   && (dm.TokenID == getApprove.Search))//|| em.EmpName == getApprove.Search)) // for empnamefilter   
        //                           orderby dd.CreatedDate descending
        //                           select new { dm.Status, em.EmpName, dm.TokenID, dm.DematID, dm.CreatedDate, dd.DematAccountType, dd.AccountNo, dd.ClientID, dd.DepositoryParticipantsName, dp.DPName, dm.Remarks, dd.DPIDNo, depm.AccountTypeValue }).ToList();

        //            if (pending != null)
        //            {
        //                int iPageSize = 10;
        //                var PagedData = pending.OrderByDescending(a => a.CreatedDate).Skip((int.Parse(getApprove.PageNo.ToString()))
        //                    * iPageSize).Take(iPageSize).ToList();
        //                getResponseP = PagedData.AsEnumerable().Select(o => new GetPendingNew
        //                {
        //                    Status = o.Status == null ? (Boolean?)null : Convert.ToBoolean(o.Status),
        //                    UserName = o.EmpName,
        //                    TokenID = o.TokenID,
        //                    DematID = Convert.ToInt32(o.DematID),
        //                    // UploadFile = o.UploadFile,
        //                    CreatedDate = Convert.ToDateTime(o.CreatedDate),
        //                    DematAccountType = o.DematAccountType,
        //                    AccountNo = o.AccountNo,
        //                    ClientID = o.ClientID,
        //                    DepositoryParticipantsName = o.DepositoryParticipantsName,
        //                    DepositoryName = o.DPName,
        //                    Remarks = o.Remarks,
        //                    DepositoryAccountType = o.AccountTypeValue,
        //                    DPIDNo = o.DPIDNo
        //                }).ToList();
        //            }
        //            getPen.getPendingNew = getResponseP;
        //            getPen.Count = pending.Count();
        //        }
        //        return Ok(getPen);
        //        // return Ok(pending); 

        //    }

        //}

        [ActionName("GetListPendingApproval")]
        [HttpPost]
        public IHttpActionResult GetListPendingApproval([FromBody] GetApproval getApprove)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GetPen getPen = new GetPen();
                    List<GetPendingNew> getResponseP = new List<GetPendingNew>();
                    getResponseP = db.Database.SqlQuery<GetPendingNew>(
                                        "uspGetListPendingApproval @PageNo,@Search,@TokenID,@Status",
                                 new SqlParameter("@PageNo", getApprove.PageNo),
                                 new SqlParameter("@Search", (object)getApprove.Search ?? DBNull.Value),
                                 new SqlParameter("@TokenID", (object)getApprove.TokenID ?? DBNull.Value),
                                 new SqlParameter("@Status", (object)getApprove.Status ?? DBNull.Value)
                                        ).ToList();

                    if (getResponseP.Count > 0)
                    {
                        getPen.getPendingNew = getResponseP;
                        getPen.Message = "Success";
                        getPen.Count = Convert.ToInt32(getResponseP[0].TotalRows);

                    }

                    else
                    {
                        getPen.getPendingNew = null;
                        getPen.Count = 0;
                        getPen.Message = "No record found";
                    }

                    return Ok(getPen);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }


        [ActionName("GetListItemDetailsV2")]
        [HttpPost]
        public IHttpActionResult GetListItemDetailsV2([FromBody] DetDematDetails getApprove)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                ESOP.Models.TrustBindingModel.GetDemat getDematResponse = new ESOP.Models.TrustBindingModel.GetDemat();
                var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.TokenID == getApprove.TokenID) orderby dm.ModifiedDate descending select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.ID, dd.UploadFile, dm.Remarks }).ToList();
                if (p.Count > 0)
                {
                    getDematResponse.ConfirmationStatus = Convert.ToInt32(p[0].ConfirmationStatus);
                    getDematResponse.ConfirmationDate = p[0].ConfirmationDate;
                    getDematResponse.AccountNo = p[0].AccountNo;
                    getDematResponse.ClientID = p[0].ClientID;
                    getDematResponse.DematAccountType = p[0].DematAccountType;
                    getDematResponse.DepositoryID = p[0].DepositoryID;
                    getDematResponse.DepositoryParticipantsName = p[0].DepositoryParticipantsName;
                    getDematResponse.DPIDNo = p[0].DPIDNo;
                    getDematResponse.Status = p[0].Status == null ? (Boolean?)null : Convert.ToBoolean(p[0].Status);
                    getDematResponse.TokenID = p[0].TokenID;
                    getDematResponse.DematID = Convert.ToInt32(p[0].DematID);
                    getDematResponse.ID = Convert.ToInt32(p[0].ID);
                    getDematResponse.UploadFile = p[0].UploadFile;
                    getDematResponse.Remarks = p[0].Remarks;
                }

                return Ok(getDematResponse);
            }

        }

        [ActionName("GetListItemDetails")]
        [HttpPost]
        //public IHttpActionResult GetListItemDetails([FromBody]GetApproval getApprove)
        public IHttpActionResult GetListItemDetails([FromBody] DetDematDetails getApprove)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                ESOP.Models.TrustBindingModel.GetDemat getDematResponse = new ESOP.Models.TrustBindingModel.GetDemat();
                //var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.Status == null && dm.DematID == dd.ID && dm.TokenID == getApprove.TokenID) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.ID }).ToList();
                var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dd.ID == getApprove.DematID) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.ID, dd.UploadFile, dm.Remarks }).ToList();


                if (p.Count > 0)
                {
                    getDematResponse.ConfirmationStatus = Convert.ToInt32(p[0].ConfirmationStatus);
                    getDematResponse.ConfirmationDate = p[0].ConfirmationDate;
                    getDematResponse.AccountNo = p[0].AccountNo;
                    getDematResponse.ClientID = p[0].ClientID;
                    getDematResponse.DematAccountType = p[0].DematAccountType;
                    getDematResponse.DepositoryID = p[0].DepositoryID;
                    getDematResponse.DepositoryParticipantsName = p[0].DepositoryParticipantsName;
                    getDematResponse.DPIDNo = p[0].DPIDNo;
                    getDematResponse.Status = p[0].Status == null ? (Boolean?)null : Convert.ToBoolean(p[0].Status);
                    getDematResponse.TokenID = p[0].TokenID;
                    getDematResponse.DematID = Convert.ToInt32(p[0].DematID);
                    getDematResponse.ID = Convert.ToInt32(p[0].ID);
                    getDematResponse.UploadFile = p[0].UploadFile;
                    getDematResponse.Remarks = p[0].Remarks;
                }

                return Ok(getDematResponse);
            }

        }


        [ActionName("GetTrustApproval")]
        [HttpPost]
        public IHttpActionResult GetTrustApproval([FromBody] GetPending getP)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                GetPendingResponse getResponse = new GetPendingResponse();

                var p = db.DematAccountMappings.Where(a => a.IsActive == true && a.ID == getP.ID &&
                a.DematID == getP.DematID && a.TokenID == getP.TokenID).SingleOrDefault();
                if (p != null)
                {
                    p.Status = getP.Status;
                    p.Remarks = getP.Remarks;
                    if (getP.Status == true)
                    {
                        var previousDemat = db.DematAccountMappings.Where(x => x.TokenID == getP.TokenID && x.DematID != getP.DematID && x.ID != getP.ID && x.IsActive == true && x.Status == true).FirstOrDefault();
                        if (previousDemat != null)
                        {
                            previousDemat.IsActive = false;
                        }
                    }
                    db.SaveChanges();
                    getResponse.Status = Convert.ToBoolean(p.Status);
                    getResponse.TokenID = p.TokenID;
                    getResponse.DematID = Convert.ToInt32(p.DematID);
                    getResponse.Message = "Trust Successfully " + Convert.ToBoolean(p.Status) + " Demat account of employee Id " + p.TokenID + "!!";
                }

                return Ok(getResponse);
            }
        }

        [ActionName("GetAllDematAccounts")]
        [HttpPost]
        public IHttpActionResult GetAllDematAccounts(HttpRequestMessage requestMessage, [FromBody] GetApprove getApprove)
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
                        List<ESOP.Models.TrustBindingModel.GetDemat> getDematResponseP = new List<ESOP.Models.TrustBindingModel.GetDemat>();
                        ESOP.Models.TrustBindingModel.GetDemat getDematResponse = new ESOP.Models.TrustBindingModel.GetDemat();
                        //var p1 = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID
                        //         join em in db.EmployeeMasters on dm.TokenID equals em.EmpID
                        //         join rol in db.RoleMappings on em.Id equals rol.EmpID
                        //         join dmm in db.DepositoryMasters on dd.DepositoryID equals dmm.ID
                        //         join dp in db.DPMasters on dd.DepositoryID equals dp.ID
                        //         where (dm.DematID == dd.ID && rol.RoleID==3 )
                        //         select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dp.DPName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.ID, dd.IsActive, dd.UploadFile , dd.CreatedDate, dm.Remarks, dmm.AccountTypeValue, dd.ISINno, dd.NoOfOptions }).ToList();
                        getDematResponseP = db.Database.SqlQuery<ESOP.Models.TrustBindingModel.GetDemat>("usp_GetTrustDemats").ToList();
                        //if (p1.Count > 0)
                        //{
                        //    getDematResponseP = p1.AsEnumerable().OrderByDescending(x => x.ID).Select(p => new GetDemat
                        //    {
                        //        ConfirmationStatus = Convert.ToInt32(p.ConfirmationStatus),
                        //        ConfirmationDate = p.ConfirmationDate,
                        //        AccountNo = p.AccountNo,
                        //        ClientID = p.ClientID,
                        //        DematAccountType = p.DematAccountType,
                        //        DepositoryID = p.DepositoryID,
                        //        DepositoryParticipantsName = p.DPName,
                        //        DPIDNo = p.DPIDNo,
                        //        Status = p.Status == null ? (Boolean?)null : Convert.ToBoolean(p.Status),
                        //        TokenID = p.TokenID,
                        //        DematID = Convert.ToInt32(p.DematID),
                        //        ID = Convert.ToInt32(p.ID),
                        //        IsActive = Convert.ToBoolean(p.IsActive),
                        //        UploadFile = p.UploadFile,
                        //        CreatedDate = p.CreatedDate,
                        //        Remarks = p.Remarks,
                        //        DepositoryName = p.AccountTypeValue,
                        //        ISINno =p.ISINno,
                        //        NoOfOptions=p.NoOfOptions
                        //    }).ToList();


                        //}


                        return Ok(getDematResponseP);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }

        }
        [ActionName("InsertTrustDemat")]
        [HttpPost]
        public IHttpActionResult InsertTrustDemat([FromBody] GetDematIn getD)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                GetResponse getResponse = new GetResponse();
                if (getD.DematID == 0)
                    getD.DematID = null;
                db.Database.ExecuteSqlCommand(
                                       "usp_InsertUpdateTrustDemats @Id, @DepositoryId, @ClientId, @NoOfOptions, @DematAccountType, @IsActive",
                                       new SqlParameter("Id", getD.DematID ?? (object)DBNull.Value),
                                       new SqlParameter("DepositoryId", getD.DepositoryParticipantsName ?? (object)DBNull.Value),
                                       new SqlParameter("ClientId", getD.ClientID ?? (object)DBNull.Value),
                                       new SqlParameter("NoOfOptions", getD.NoOfOptions ?? (object)DBNull.Value),
                                       new SqlParameter("DematAccountType", getD.DematAccountType ?? (object)DBNull.Value),
                                       new SqlParameter("IsActive", getD.IsActive ?? (object)DBNull.Value)
                                       );

                //var p1 = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dd.ID == getD.DematID) select new { dm.Status, dm.TokenID, dm.DematID, dd.DPIDNo, dd.DematAccountType, dd.DepositoryID, dd.DepositoryParticipantsName, dd.AccountNo, dd.ClientID, dd.ConfirmationDate, dd.ConfirmationStatus, dd.UploadFile }).SingleOrDefault();

                //if (p1 != null)
                //{
                //    var da = db.DematAccountDetails.Where(s => s.ID == getD.DematID).SingleOrDefault();
                //    if (da != null)
                //    {
                //        da.AccountNo = getD.AccountNo;
                //        da.ClientID = getD.ClientID;
                //        da.ConfirmationDate = getD.ConfirmationDate;
                //        da.ConfirmationStatus = getD.ConfirmationStatus;
                //        da.ModifiedBy = 1;
                //        da.ModifiedDate = DateTime.Now;
                //        da.DPIDNo = getD.DPIDNo;
                //        da.DematAccountType = getD.DematAccountType;
                //        da.DepositoryID = getD.DepositoryID;
                //        da.DepositoryParticipantsName = getD.DepositoryParticipantsName;
                //        da.IsActive = getD.IsActive;
                //        da.CreatedDate = DateTime.Now;
                //        da.ISINno = getD.ISINno;
                //        da.NoOfOptions = getD.NoOfOptions;

                //        string file = DematUploads + getD.UploadFile;
                //        if (File.Exists(file))
                //        {
                //            System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + getD.UploadFile);
                //        }

                //        //HttpResponseMessage result = null;
                //        //var httpRequest = HttpContext.Current.Request;
                //        //if (httpRequest.Files.Count > 0)
                //        //{
                //        //    var docfiles = new List<string>();
                //        //    foreach (string file in httpRequest.Files)
                //        //    {
                //        //        var postedFile = httpRequest.Files[file];
                //        //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                //        //        postedFile.SaveAs(filePath);
                //        //        docfiles.Add(filePath);

                //        //    }
                //        //}
                //        da.UploadFile = file;
                //        db.SaveChanges();
                //    }

                //    getResponse.Message = "Demat Account details updated.";
                //}
                //else
                //{
                //    DematAccountDetail da = new DematAccountDetail();
                //    da.AccountNo = getD.AccountNo;
                //    da.ClientID = getD.ClientID;
                //    da.ConfirmationDate = getD.ConfirmationDate;
                //    da.ConfirmationStatus = getD.ConfirmationStatus;
                //    da.ModifiedBy = 1;
                //    da.ModifiedDate = DateTime.Now;
                //    da.DPIDNo = getD.DPIDNo;
                //    da.DematAccountType = getD.DematAccountType;
                //    da.DepositoryID = getD.DepositoryID;
                //    da.DepositoryParticipantsName = getD.DepositoryParticipantsName;
                //    da.IsActive = getD.IsActive;
                //    da.CreatedDate = DateTime.Now;
                //    da.ISINno = getD.ISINno;
                //    da.NoOfOptions = getD.NoOfOptions;

                //    string file = DematUploads + getD.UploadFile;
                //    if (File.Exists(file))
                //    {
                //        System.IO.Directory.Move(file, DematUploads + getD.UploadFile);
                //    }

                //    //HttpResponseMessage result = null;
                //    //var httpRequest = HttpContext.Current.Request;
                //    //if (httpRequest.Files.Count > 0)
                //    //{
                //    //    var docfiles = new List<string>();
                //    //    foreach (string file in httpRequest.Files)
                //    //    {
                //    //        var postedFile = httpRequest.Files[file];
                //    //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                //    //        postedFile.SaveAs(filePath);
                //    //        docfiles.Add(filePath);

                //    //    }
                //    //}
                //    da.UploadFile = getD.UploadFile;
                //    db.DematAccountDetails.Add(da);
                //    db.SaveChanges();

                //    int Id = da.ID;

                //    DematAccountMapping dam = new DematAccountMapping();
                //    dam.DematID = Id;
                //    dam.Status = true;
                //    dam.Remarks = getD.Remarks;
                //    dam.TokenID = getD.TokenID;
                //    dam.ModifiedDate = DateTime.Now;
                //    dam.CreatedDate = DateTime.Now;
                //    dam.ModifiedBy = 1;
                //    dam.IsActive = true;
                //    db.DematAccountMappings.Add(dam);
                //    db.SaveChanges();

                //    getResponse.Message = "trust successfully added Demat account!!";
                //}
                if (getD.DematID != null)
                {
                    getResponse.Message = "Updated successfully.";
                }
                else
                {
                    getResponse.Message = "Added successfully.";
                }
                return Ok(getResponse);
            }
        }

        [ActionName("TrustGrantWiseOptionsReport")]
        [HttpPost]
        public HttpResponseMessage TrustGrantWiseOptionsReport([FromBody]EmpSchemeSummaryRequest request)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 3 * 60;
                    //request.EmpId = null;
                    var result = db.Database.SqlQuery<TrustVestingWiseResponse>("sp_getNotExercisedOptionsHistoryVestingWiseReport_Trust @pageStart, @searchVal"
                        , new SqlParameter("pageStart", ((object)request.PageNo) ?? DBNull.Value),
                        new SqlParameter("searchVal", ((object)request.SearchVal) ?? DBNull.Value)

                        ).ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}


