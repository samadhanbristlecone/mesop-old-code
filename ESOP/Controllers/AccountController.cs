using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Linq;
using System.Net;
using static ESOP.Helper.JWT;
using System.Dynamic;
using System.Collections;
using System.Data.Entity.Infrastructure;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using System.Data;
using System.Data.Common;
//using Microsoft.AspNet.Identity.Owin;
//using Microsoft.Owin.Security;

namespace ESOP.Controllers
{
    public class Response
    {
        public string Message { get; set; }
    }

    [RoutePrefix("api/Account")]
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 4, 7 })]
    public class AccountController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("GetDematAccountQuarterStatus")]
        [HttpPost]
        public IHttpActionResult GetDematAccountQuarterStatus()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    DematAccountQuarterStatus dematAccountQuarterStatus = new DematAccountQuarterStatus();
                    dematAccountQuarterStatus.QuarterStatusDates = new List<QuarterStatusDate>();
                    List<DematAcoount> dematAccounts = db.Database.SqlQuery<DematAcoount>("usp_GetTrustDematAccounts").ToList();
                    dynamic expando;
                    ArrayList response = new ArrayList();
                    for (int i = 0; i < dematAccounts.Count(); i++)
                    {
                        expando = new ExpandoObject();
                        var dictionary = (IDictionary<string, object>)expando;
                        dictionary.Add("Demat Accounts", dematAccounts[i].DematAccountNo);
                        List<DematAccountDetails> das = new List<DematAccountDetails>();
                        das = db.Database.SqlQuery<DematAccountDetails>("usp_GetTrustDematBalanceByDematId @DematId",
                         new SqlParameter("DematId", dematAccounts[i].DematId)).ToList();
                        foreach (DematAccountDetails s in das)
                        {
                            dictionary.Add(s.CapturedDate.ToString("MMM y"), s.NoOfShares);
                        }
                        dictionary.Add("Movement", das[0].NoOfShares - das[1].NoOfShares);
                        response.Add(expando);
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [ActionName("GetLatestDematAccountStatus")]
        [HttpPost]
        public IHttpActionResult GetLatestDematAccountStatus()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    DematAccountQuarterStatus dematAccountQuarterStatus = new DematAccountQuarterStatus();
                    dematAccountQuarterStatus.QuarterStatusDates = new List<QuarterStatusDate>();
                    List<DematAcoount> dematAccounts = db.Database.SqlQuery<DematAcoount>("usp_GetTrustDematAccounts").ToList();
                    dynamic expando;
                    ArrayList response = new ArrayList();
                    for (int i = 0; i < dematAccounts.Count(); i++)
                    {
                        expando = new ExpandoObject();
                        var dictionary = (IDictionary<string, object>)expando;
                        dictionary.Add("Demat Accounts", dematAccounts[i].DematAccountNo);
                        List<DematAccountDetails> das = new List<DematAccountDetails>();
                        das = db.Database.SqlQuery<DematAccountDetails>("GetLatestDematAccountStatus @DematId",
                         new SqlParameter("DematId", dematAccounts[i].DematId)).ToList();
                        foreach (DematAccountDetails s in das)
                        {
                            dictionary.Add(s.CapturedDate.ToString("MMM y"), s.NoOfShares);
                        }
                        response.Add(expando);
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [ActionName("ByPassLogin")]
        [HttpPost]
        public IHttpActionResult ByPassLogin([FromBody] iLDAP m)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                //string authtoken = null;
                UserDetails userDetails = new UserDetails();
                if (passwordEncryptDecrypt.DecryptStringAES(m.Password) == "pass@123")
                {
                    string Usernm = string.Empty;
                    Usernm = passwordEncryptDecrypt.DecryptStringAES(m.Username);
                    List<UserDetails> uds = new List<UserDetails>();
                    uds = db.Database.SqlQuery<UserDetails>(
                                "sp_getUserDetails @TokenId",
                                new SqlParameter("TokenId", Usernm)
                                ).ToList();
                    if (uds != null)
                    {
                        if (uds.Count > 0)
                        {
                            userDetails = uds[0];
                            List<iGetRole> rs = new List<iGetRole>();
                            rs = db.Database.SqlQuery<iGetRole>(
                                        "sp_getUserRoles @TokenId",
                                        new SqlParameter("TokenId", Usernm)
                                        ).ToList();
                            if (rs != null)
                            {
                                userDetails.GetRole = rs;
                            }
                            userDetails.isSuccessful = true;
                            //JWT jwtObj = new JWT();
                            //authtoken = jwtObj.createToken(m.Username, m.DeviceNumber);

                        }
                    }
                }
                else
                {
                    userDetails.isSuccessful = false;
                }
                // var _response = Request.CreateResponse(HttpStatusCode.OK, userDetails);
                //Action<HttpResponseMessage> response = respMsg;
                // response(_response);
                return Ok(userDetails);
            }
        }

        [ActionName("LDAPTest")]
        [HttpPost]
        public IHttpActionResult LDAPTest([FromBody] LDAP m)
        {
            string t = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    Response authResponse = new Response();
                    HttpClient client = new HttpClient();
                    //client.BaseAddress = new Uri("http://104.211.76.95:5000/LDAP/api/LDAP/");

                    client.BaseAddress = new Uri("http://10.231.0.118:5000/LDAP/api/LDAP/");
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var postTask = client.PostAsJsonAsync("LDAPTest", m);
                    postTask.Wait();
                    var result = postTask.Result;

                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<Response>();
                        readTask.Wait();
                        authResponse = readTask.Result;
                    }


                    //DirectoryEntry entry = new DirectoryEntry("LDAP://10.175.10.134:389", "bhatkande.vaibhav@mahindra.com", "M@y@2019");//may@2019

                    //    var obj = entry.NativeObject;
                    //    t = "ok";
                    //    DirectorySearcher search = new DirectorySearcher(entry);
                    t = authResponse.Message;
                }
                catch (Exception ex)
                {
                    t = "error - " + ex.ToString();
                }
                return Ok(t);
            }
        }

        #region Grant Discount
        [HttpPost]
        public IHttpActionResult GetGrantDiscountDetails([FromBody] GrantDiscountDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GrantDiscountDetails gdd = new GrantDiscountDetails();
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[usp_GetGrantDiscountDetails]";
                    command.Parameters.Add(new SqlParameter("SchemeId", request.SchemeId));
                    List<FYWise> fyw;
                    db.Database.Connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        gdd.GrantDetails =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<Grantdetails>(reader)
                                .FirstOrDefault();

                        reader.NextResult();

                        gdd.VestingWise =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<Vestingwise>(reader)
                                .ToList();

                        reader.NextResult();

                        fyw = ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<FYWise>(reader)
                                .ToList();
                    }
                    db.Database.Connection.Close();
                    if (fyw.Count > 0)
                    {
                        gdd.FinancialYearWise = new ArrayList();
                        dynamic e;
                        List<int> tranches = fyw.Select(o => o.Tranche).AsParallel().Distinct().ToList();
                        tranches.Sort();
                        foreach (int t in tranches)
                        {
                            e = new ExpandoObject();
                            double? total = 0;
                            var dictionary = (IDictionary<string, object>)e;
                            dictionary.Add("Tranche", t);
                            foreach (FYWise f in fyw.OrderBy(o => o.FinancialYearId))
                            {
                                if (f.Tranche == t)
                                {
                                    dictionary.Add(f.FinancialYear, f.Discount);
                                    if (f.Discount != null)
                                        total += f.Discount ?? 0;
                                }
                            }
                            if (total == 0)
                                total = null;
                            dictionary.Add("Total", total);
                            gdd.FinancialYearWise.Add(e);
                        }
                    }

                    return Ok(gdd);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetGrantDiscountList([FromBody] GrantDiscountListRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GrantListResponse response = new GrantListResponse();
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[usp_GetGrantDiscountList]";
                    command.Parameters.Add(new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("SchemeName", ((object)request.SchemeName) ?? DBNull.Value));
                    db.Database.Connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        response.Grants =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<GrantList>(reader)
                                .ToList();
                        reader.NextResult();
                        response.Count = ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<int>(reader)
                                .FirstOrDefault();
                    }

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetGrantDiscountListMasters()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GrantListFilters gdd = new GrantListFilters();
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[usp_GetAccStatusFYMasters]";
                    db.Database.Connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        gdd.Statuses =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<StatusItem>(reader)
                                .ToList();

                        reader.NextResult();

                        gdd.FinancialYears =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<FinancialYearItem>(reader)
                                .ToList();

                    }
                    db.Database.Connection.Close();

                    return Ok(gdd);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult SubmitGrantDiscount([FromBody] GrantDiscountDetails request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int entryid = 0;
                    //if (request.GrantDetails.StatusId == 2)
                    //{
                    if (request.GrantDetails.EntryId == null || request.GrantDetails.StatusId == 2)
                    {
                        if (request.GrantDetails.EntryId == null)
                        {
                            //   entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId",
                            //new SqlParameter("GLEntryId", 1),
                            //new SqlParameter("StatusId", request.GrantDetails.StatusId),
                            //new SqlParameter("EmpId", request.TokenNo),
                            //new SqlParameter("EntryId", (object)request.GrantDetails.EntryId ?? DBNull.Value)
                            //).FirstOrDefault();

                            entryid = db.Database.SqlQuery<int>("usp_CreateTempGrantDiscountEntry @SchemeId",
                         new SqlParameter("SchemeId", request.GrantDetails.GrantID)
                         ).FirstOrDefault();
                        }
                        else
                        {
                            entryid = request.GrantDetails.EntryId ?? 0;
                        }



                        foreach (Vestingwise vw in request.VestingWise)
                        {
                            db.Database.ExecuteSqlCommand(
                                       "usp_SubmitGrantDiscountLatest @GLEntryId, @StatusId, @EmpId, @Tranche, @NoOfOptions, @FairValue, @SchemeId",
                                       new SqlParameter("GLEntryId", entryid),
                                                   //new SqlParameter("StatusId", 2),
                                                   new SqlParameter("StatusId", request.GrantDetails.StatusId),
                                                   new SqlParameter("EmpId", request.TokenNo),
                                                   new SqlParameter("Tranche", vw.VestingTranche),
                                                   new SqlParameter("NoOfOptions", vw.NoOfOptions),
                                                   new SqlParameter("FairValue", vw.FairValue),
                                                   new SqlParameter("SchemeId", request.GrantDetails.GrantID)
                                                   );
                        }
                    }
                    else
                    {
                        //entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId",
                        // new SqlParameter("GLEntryId", 1),
                        // new SqlParameter("StatusId", request.GrantDetails.StatusId),
                        // new SqlParameter("EmpId", request.TokenNo),
                        // new SqlParameter("EntryId", request.GrantDetails.EntryId)
                        // ).FirstOrDefault();
                    }


                    GrantDiscountDetailsNew gdd = new GrantDiscountDetailsNew();
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.CommandText = "[dbo].[usp_GetGrantDiscountDetailsTemp]";
                    command.Parameters.Add(new SqlParameter("TempId", entryid));
                    List<FYWise> fyw;
                    db.Database.Connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        gdd.GrantDetails =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<Grantdetails>(reader)
                                .FirstOrDefault();

                        reader.NextResult();

                        gdd.VestingWise =
                            ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<Vestingwise>(reader)
                                .ToList();

                        reader.NextResult();

                        fyw = ((IObjectContextAdapter)db)
                                .ObjectContext
                                .Translate<FYWise>(reader)
                                .ToList();
                    }
                    db.Database.Connection.Close();
                    if (fyw.Count > 0)
                    {
                        gdd.FinancialYearWise = new ArrayList();
                        dynamic e;
                        List<int> tranches = fyw.Select(o => o.Tranche).AsParallel().Distinct().ToList();
                        tranches.Sort();
                        foreach (int t in tranches)
                        {
                            e = new ExpandoObject();
                            double? total = 0;
                            var dictionary = (IDictionary<string, object>)e;
                            dictionary.Add("Tranche", t);
                            foreach (FYWise f in fyw.OrderBy(o => o.FinancialYearId))
                            {
                                if (f.Tranche == t)
                                {
                                    dictionary.Add(f.FinancialYear, f.Discount);
                                    if (f.Discount != null)
                                        total += f.Discount ?? 0;
                                }
                            }
                            if (total == 0)
                                total = null;
                            dictionary.Add("Total", total);
                            gdd.FinancialYearWise.Add(e);
                        }
                    }
                    gdd.TempId = entryid;
                    return Ok(gdd);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GrantDiscountGenerateSAP([FromBody] GrantDiscountGenerateSAP request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GrantDiscountTemp gdt = new GrantDiscountTemp();
                    int entryid = 0;
                    entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntryGrant @GLEntryId, @StatusId, @EmpId, @EntryId, @SchemeId",
                            new SqlParameter("GLEntryId", 1),
                            new SqlParameter("StatusId", request.StatusId),
                            new SqlParameter("EmpId", request.TokenNo),
                            new SqlParameter("EntryId", DBNull.Value),
                            new SqlParameter("SchemeId", request.GrantID)
                            ).FirstOrDefault();

                    db.Database.ExecuteSqlCommand(
                                       "usp_SubmitGrantDiscountFinal @GLEntryId, @TempId, @StatusId, @EmpId, @SchemeId",
                                       new SqlParameter("GLEntryId", entryid),
                                                   new SqlParameter("TempId", request.TempId),
                                                   new SqlParameter("StatusId", request.StatusId),
                                                   new SqlParameter("EmpId", request.TokenNo),
                                                   new SqlParameter("SchemeId", request.GrantID)
                                                   );

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }
        #endregion

        #region Lapse Entries
        [HttpPost]
        public IHttpActionResult SubmitLapseEntry([FromBody] LapseEntryResponse request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int entryid;
                    if (request.Id == null)
                    {


                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId,@FinancialYearId, @MonthId,@QuarterId",
                     new SqlParameter("GLEntryId", 8),
                     new SqlParameter("StatusId", request.StatusId),
                     new SqlParameter("EmpId", request.TokenNo),
                     new SqlParameter("EntryId", DBNull.Value),
                     new SqlParameter("FinancialYearId", (object)request.FinancialYearId ?? DBNull.Value),
                     new SqlParameter("MonthId", DBNull.Value),
                     new SqlParameter("QuarterId", (object)request.QuarterId ?? DBNull.Value)
                     ).FirstOrDefault();



                        foreach (LapseEntry vw in request.Entries)
                        {
                            db.Database.ExecuteSqlCommand(
                                       "usp_SubmitLapseEntry @AccountingEntryId, @GrantId, @Options, @Tranche,@Amount, @User",
                                       new SqlParameter("AccountingEntryId", entryid),
                                                   new SqlParameter("GrantId", vw.GrantId),
                                                   new SqlParameter("Options", vw.NoOfOptions),
                                                   new SqlParameter("Tranche", vw.Tranche),
                                                   new SqlParameter("Amount", vw.Amount),
                                                   new SqlParameter("User", request.TokenNo)
                                                   );
                        }
                    }
                    else
                    {
                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId",
                         new SqlParameter("GLEntryId", 8),
                         new SqlParameter("StatusId", request.StatusId),
                         new SqlParameter("EmpId", request.TokenNo),
                         new SqlParameter("EntryId", request.Id)
                         ).FirstOrDefault();
                    }

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetLapseEntryList([FromBody] LapseEntryListRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    //LapseEntryListResponse response = new LapseEntryListResponse();
                    //var command = db.Database.Connection.CreateCommand();
                    //command.CommandType = System.Data.CommandType.StoredProcedure;
                    //command.CommandText = "[dbo].[usp_GetLapseEntryList]";
                    //command.Parameters.Add(new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value));
                    //db.Database.Connection.Open();
                    //using (var reader = command.ExecuteReader())
                    //{
                    //    response.LapseEntries =
                    //        ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<LapseEntryList>(reader)
                    //            .ToList();
                    //    reader.NextResult();
                    //    response.Count = ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<int>(reader)
                    //            .FirstOrDefault();
                    //}
                    //if (request.PageStart == 1 && (request.StatusId == 4 || request.StatusId == null) && (request.FinancialYearId == 21 || request.FinancialYearId == 22 || request.FinancialYearId == null))
                    //{
                    //    List<LapseEntryList> i = db.Database.SqlQuery<LapseEntryList>("usp_GetPendingLapseEntry").ToList();
                    //    if (i.Count > 0)
                    //    {
                    //        response.LapseEntries.Insert(0, i[0]);
                    //        response.Count += 1;
                    //    }


                    //}

                    LapseEntryListResponseNew response = new LapseEntryListResponseNew();
                    response.LapseEntries = new List<LapseEntryListNew>();
                    response.LapseEntries = db.Database.SqlQuery<LapseEntryListNew>("usp_GetLapseEntryListLatest @pageStart, @StatusId, @FinancialYearId, @QuarterId",
                                       new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value),
                                       new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value),
                                       new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value),
                                       new SqlParameter("QuarterId", ((object)request.QuarterId) ?? DBNull.Value)
                                       ).ToList();
                    if (response.LapseEntries.Count > 0)
                    {
                        response.Count = response.LapseEntries[0].Count ?? 0;
                    }
                    else
                    {
                        response.Count = 0;
                    }

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetLapseEntryDetails([FromBody] LapseEntryDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    LapseEntryResponse response = new LapseEntryResponse();
                    if (request.Id == null)
                    {
                        response.Entries = db.Database.SqlQuery<LapseEntry>("usp_CalculateLapseEntryLatest @QuarterId, @FinancialYearId",
                            new SqlParameter("QuarterId", request.QuarterId ?? 2),
                            new SqlParameter("FinancialYearId", request.FinancialYearId ?? 22)
                            ).ToList();
                    }
                    else
                    {
                        response.Entries = db.Database.SqlQuery<LapseEntry>("usp_GetPendingLapseEntryDetails @Id",
                             new SqlParameter("Id", (object)request.Id ?? DBNull.Value)
                             ).ToList();
                        response.Id = request.Id;
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        #endregion

        #region Forfeiture Entries
        [HttpPost]
        public IHttpActionResult GetForfeitureEntryList([FromBody] ForfeitureEntryListRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    //var command = db.Database.Connection.CreateCommand();
                    //command.CommandType = System.Data.CommandType.StoredProcedure;
                    //command.CommandText = "[dbo].[usp_GetForfeitureEntryList]";
                    //command.Parameters.Add(new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("MonthId", ((object)request.MonthId) ?? DBNull.Value));
                    //db.Database.Connection.Open();
                    //response.ForfeitureEntries = new List<ForfeitureEntryList>();
                    //using (var reader = command.ExecuteReader())
                    //{
                    //    response.ForfeitureEntries =
                    //        ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<ForfeitureEntryList>(reader)
                    //            .ToList();
                    //    reader.NextResult();
                    //    response.Count = ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<int>(reader)
                    //            .FirstOrDefault();
                    //}
                    //if ((request.PageStart == 1 || request.PageStart == null) && (request.StatusId == 4 || request.StatusId == null) && (request.FinancialYearId == 21 || request.FinancialYearId == 22 || request.FinancialYearId == null) && (request.MonthId == null))
                    //{
                    //    List<ForfeitureEntryList> i = db.Database.SqlQuery<ForfeitureEntryList>("usp_GetPendingForfeitureEntry").ToList();
                    //    if (i.Count > 0)
                    //    {
                    //        //response.ForfeitureEntries.Insert(0, i[0]);
                    //        //response.Count += 1;
                    //        foreach (ForfeitureEntryList k in i)
                    //        {
                    //            response.ForfeitureEntries.Add(k);
                    //        }
                    //        //response.ForfeitureEntries = i;
                    //        response.Count += i.Count;
                    //    }


                    //}

                    ForfeitureEntryListResponseNew response = new ForfeitureEntryListResponseNew();
                    response.ForfeitureEntries = new List<ForfeitureEntryListNew>();
                    response.ForfeitureEntries = db.Database.SqlQuery<ForfeitureEntryListNew>("usp_GetForfeitureEntryListLatest @pageStart, @StatusId, @FinancialYearId, @MonthId",
                                       new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value),
                                       new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value),
                                       new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value),
                                       new SqlParameter("MonthId", ((object)request.MonthId) ?? DBNull.Value)
                                       ).ToList();
                    if (response.ForfeitureEntries.Count > 0)
                    {
                        response.Count = response.ForfeitureEntries[0].Count ?? 0;
                    }
                    else
                    {
                        response.Count = 0;
                    }

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        public IHttpActionResult SubmitForfeitureEntry([FromBody] ForfeitureResponse request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int entryid;
                    if (request.Id == null)
                    {


                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId, @FinancialYearId, @MonthId",
                     new SqlParameter("GLEntryId", 3),
                     new SqlParameter("StatusId", request.StatusId),
                     new SqlParameter("EmpId", request.TokenNo),
                     new SqlParameter("EntryId", DBNull.Value),
                     new SqlParameter("FinancialYearId", (object)request.FinancialYearId ?? DBNull.Value),
                     new SqlParameter("MonthId", (object)request.MonthId ?? DBNull.Value)

                     ).FirstOrDefault();

                        foreach (ForfeitureEntries entry in request.ForfeitureEntries)
                        {
                            foreach (ForfeitureVestingwise fvw in entry.VestingWise)
                            {
                                db.Database.ExecuteSqlCommand(
                                       "usp_SubmitForfeitureVestwiseEntry @GLEntryId, @EmpId, @Tranche, @NoOfOptions,@FairValue, @Discount,@SchemeId, @VestingMonths, @VestingDate",
                                       new SqlParameter("GLEntryId", entryid),
                                                   new SqlParameter("EmpId", request.TokenNo),
                                                   new SqlParameter("Tranche", fvw.VestingTranche),
                                                   new SqlParameter("NoOfOptions", fvw.Options),
                                                   new SqlParameter("FairValue", (object)fvw.FairValue ?? DBNull.Value),
                                                   new SqlParameter("Discount", fvw.Discounts),
                                                   new SqlParameter("SchemeId", entry.GrantID),
                                                   new SqlParameter("VestingMonths", fvw.VestingMonths),
                                                   new SqlParameter("VestingDate", fvw.VestingDate)
                                                   );
                            }
                        }
                    }
                    else
                    {
                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId",
                         new SqlParameter("GLEntryId", 3),
                         new SqlParameter("StatusId", request.StatusId),
                         new SqlParameter("EmpId", request.TokenNo),
                         new SqlParameter("EntryId", request.Id)
                         ).FirstOrDefault();
                    }

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetForfeitureEntryDetails([FromBody] ForfeitureEntryDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    ForfeitureResponse response = new ForfeitureResponse();
                    response.ForfeitureEntries = new List<ForfeitureEntries>();
                    if (request.Id == null)
                    {
                        ForfeitureDetails gdd = new ForfeitureDetails();
                        var command = db.Database.Connection.CreateCommand();
                        command.CommandTimeout = 144000;
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[usp_CalculateForfeitureEntry]";
                        command.Parameters.Add(new SqlParameter("MonthId", request.MonthId));
                        command.Parameters.Add(new SqlParameter("FinancialYearId", request.FinancialYearId));
                        List<ForfeitureFYWise> fyw;
                        db.Database.Connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            gdd.GrantDetails =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<ForfeitureGrantdetails>(reader)
                                    .ToList();

                            reader.NextResult();

                            gdd.VestingWise =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<ForfeitureVestingwise>(reader)
                                    .ToList();

                            reader.NextResult();

                            fyw = ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<ForfeitureFYWise>(reader)
                                    .ToList();
                        }
                        db.Database.Connection.Close();

                        foreach (ForfeitureGrantdetails g in gdd.GrantDetails)
                        {
                            if (g.GrantID == 260)
                            {
                                string t = "t";
                            }
                            ForfeitureEntries r = new ForfeitureEntries();
                            r.GrantID = g.GrantID;
                            r.GrantDate = g.GrantDate;
                            r.GrantName = g.GrantName;
                            var vestwise = gdd.VestingWise.Where(v => v.SchemeId == r.GrantID);
                            r.VestingWise = new List<ForfeitureVestingwise>();
                            r.VestingWise = vestwise.ToList();
                            var fywise = fyw.Where(v => v.SchemeId == r.GrantID);
                            r.FinancialYearWise = new ArrayList();
                            List<int> tranches = r.VestingWise.Select(o => o.VestingTranche).AsParallel().Distinct().ToList();
                            dynamic e;
                            tranches.Sort();
                            foreach (int t in tranches)
                            {
                                e = new ExpandoObject();
                                double? total = 0;
                                var dictionary = (IDictionary<string, object>)e;
                                dictionary.Add("Tranche", t);
                                foreach (var f in fywise.OrderBy(o => o.FinancialYearId))
                                {
                                    if (f.VestingTranche == t)
                                    {
                                        if (dictionary.ContainsKey(f.FinancialYear))
                                        {
                                            dictionary[f.FinancialYear] = (double)dictionary[f.FinancialYear] + f.Discounts;
                                        }
                                        else
                                        {
                                            dictionary.Add(f.FinancialYear, f.Discounts);
                                        }
                                        if (f.Discounts != null)
                                            total += f.Discounts ?? 0;
                                    }
                                }
                                if (total == 0)
                                    total = null;
                                dictionary.Add("Total", total);
                                r.FinancialYearWise.Add(e);
                            }
                            response.ForfeitureEntries.Add(r);
                        }
                        response.StatusId = 4;
                        response.FinancialYearId = request.FinancialYearId;
                        response.MonthId = request.MonthId;
                    }
                    else
                    {
                        ForfeitureEntryDetails fed = new ForfeitureEntryDetails();
                        List<ForfeitureVestingwise> fvl = new List<ForfeitureVestingwise>();
                        List<ForfeitureFYWise> ffy = new List<ForfeitureFYWise>();
                        var command = db.Database.Connection.CreateCommand();
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[usp_GetForfeitureEntryDetails]";
                        command.CommandTimeout = 144000;
                        command.Parameters.Add(new SqlParameter("Id", (object)request.Id ?? DBNull.Value));
                        db.Database.Connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            fed =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<ForfeitureEntryDetails>(reader)
                                    .FirstOrDefault();

                            reader.NextResult();

                            fvl =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<ForfeitureVestingwise>(reader)
                                    .ToList();

                            reader.NextResult();

                            ffy = ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<ForfeitureFYWise>(reader)
                                    .ToList();
                        }
                        db.Database.Connection.Close();

                        List<int> grants = fvl.Select(o => o.SchemeId).AsParallel().Distinct().ToList();
                        foreach (int g in grants)
                        {
                            GrantDetails gd = new GrantDetails();
                            gd = db.Database.SqlQuery<GrantDetails>("usp_GetGrantDetails @SchemeId",
                             new SqlParameter("SchemeId", g)
                             ).FirstOrDefault();
                            ForfeitureEntries fe = new ForfeitureEntries();
                            fe.GrantID = gd.GrantId;
                            fe.GrantName = gd.GrantName;
                            fe.GrantDate = gd.GrantDate;
                            var vwg = fvl.Where(v => v.SchemeId == fe.GrantID);
                            fe.VestingWise = vwg.ToList();

                            var fywise = ffy.Where(v => v.SchemeId == fe.GrantID);
                            fe.FinancialYearWise = new ArrayList();
                            List<int> tranches = fe.VestingWise.Select(o => o.VestingTranche).AsParallel().Distinct().ToList();
                            dynamic e;
                            tranches.Sort();
                            foreach (int t in tranches)
                            {
                                e = new ExpandoObject();
                                double? total = 0;
                                var dictionary = (IDictionary<string, object>)e;
                                dictionary.Add("Tranche", t);
                                foreach (var f in fywise.OrderBy(o => o.FinancialYearId))
                                {
                                    if (f.VestingTranche == t)
                                    {
                                        if (dictionary.ContainsKey(f.FinancialYear))
                                        {
                                            dictionary[f.FinancialYear] = (double)dictionary[f.FinancialYear] + f.Discounts;
                                        }
                                        else
                                        {
                                            dictionary.Add(f.FinancialYear, f.Discounts);
                                        }
                                        if (f.Discounts != null)
                                            total += f.Discounts ?? 0;
                                    }
                                }
                                if (total == 0)
                                    total = null;
                                dictionary.Add("Total", total);
                                fe.FinancialYearWise.Add(e);
                            }
                            response.ForfeitureEntries.Add(fe);
                        }


                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }
        #endregion

        #region Exercise Entries
        [HttpPost]
        public IHttpActionResult SubmitExerciseEntry([FromBody] ExerciseResponse request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int entryid;
                    if (request.Id == null)
                    {


                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId, @FinancialYearId,@MonthId,@QuarterId",
                     new SqlParameter("GLEntryId", 7),
                     new SqlParameter("StatusId", request.StatusId),
                     new SqlParameter("EmpId", request.TokenNo),
                     new SqlParameter("EntryId", DBNull.Value),
                     new SqlParameter("FinancialYearId", request.FinancialYearId),
                     new SqlParameter("MonthId", DBNull.Value),
                     new SqlParameter("QuarterId", request.QuarterId)
                     ).FirstOrDefault();



                        foreach (LapseEntry vw in request.Entries)
                        {
                            db.Database.ExecuteSqlCommand(
                                       "usp_SubmitExerciseEntry @AccountingEntryId, @GrantId, @Options, @Tranche,@Amount, @User",
                                       new SqlParameter("AccountingEntryId", entryid),
                                                   new SqlParameter("GrantId", vw.GrantId),
                                                   new SqlParameter("Options", vw.NoOfOptions),
                                                   new SqlParameter("Tranche", vw.Tranche),
                                                   new SqlParameter("Amount", vw.Amount),
                                                   new SqlParameter("User", request.TokenNo)
                                                   );
                        }
                    }
                    else
                    {
                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId",
                         new SqlParameter("GLEntryId", 7),
                         new SqlParameter("StatusId", request.StatusId),
                         new SqlParameter("EmpId", request.TokenNo),
                         new SqlParameter("EntryId", request.Id)
                         ).FirstOrDefault();
                    }

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetExerciseEntryList([FromBody] ExerciseEntryListRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    //ExerciseEntryListResponse response = new ExerciseEntryListResponse();
                    //response.ExerciseEntries = new List<ExerciseEntryList>();
                    //var command = db.Database.Connection.CreateCommand();
                    //command.CommandType = System.Data.CommandType.StoredProcedure;
                    //command.CommandText = "[dbo].[usp_GetExerciseEntryList]";
                    //command.Parameters.Add(new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value));
                    //db.Database.Connection.Open();
                    //using (var reader = command.ExecuteReader())
                    //{
                    //    response.ExerciseEntries =
                    //        ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<ExerciseEntryList>(reader)
                    //            .ToList();
                    //    reader.NextResult();
                    //    response.Count = ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<int>(reader)
                    //            .FirstOrDefault();
                    //}

                    //if (request.PageStart == 1 && (request.StatusId == 4 || request.StatusId == null) && (request.FinancialYearId == 21 || request.FinancialYearId == 22 || request.FinancialYearId == null))
                    //{
                    //    List<ExerciseEntryList> i = db.Database.SqlQuery<ExerciseEntryList>("usp_GetPendingExerciseEntry").ToList();
                    //    if (i.Count > 0)
                    //    {
                    //        foreach (ExerciseEntryList eel in i)
                    //        {
                    //            response.ExerciseEntries.Add(eel);
                    //            response.Count += 1;
                    //        }

                    //    }


                    //}
                    ExerciseEntryListResponseNew response = new ExerciseEntryListResponseNew();
                    response.ExerciseEntries = new List<ExerciseEntryListNew>();
                    response.ExerciseEntries = db.Database.SqlQuery<ExerciseEntryListNew>("usp_GetExerciseEntryListLatest @pageStart, @StatusId, @FinancialYearId, @QuarterId",
                                       new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value),
                                       new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value),
                                       new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value),
                                       new SqlParameter("QuarterId", ((object)request.QuarterId) ?? DBNull.Value)
                                       ).ToList();
                    if (response.ExerciseEntries.Count > 0)
                    {
                        response.Count = response.ExerciseEntries[0].Count ?? 0;
                    }
                    else
                    {
                        response.Count = 0;
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetExerciseEntryDetails([FromBody] ExerciseEntryDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    LapseEntryResponse response = new LapseEntryResponse();
                    if (request.Id == null)
                    {
                        response.Entries = db.Database.SqlQuery<LapseEntry>("usp_CalculateExerciseEntryLatest @QuarterId, @FinancialYearId",
                            new SqlParameter("QuarterId", request.QuarterId ?? 3),
                            new SqlParameter("FinancialYearId", request.FinancialYearId ?? 21)
                            ).ToList();
                    }
                    else
                    {
                        response.Entries = db.Database.SqlQuery<LapseEntry>("usp_GetPendingExerciseEntryDetails @Id",
                             new SqlParameter("Id", (object)request.Id ?? DBNull.Value)
                             ).ToList();
                        response.Id = request.Id;
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        #endregion

        #region Amortization Entries
        [HttpPost]
        public IHttpActionResult GetAmortizationEntryList([FromBody] AmortizationEntryListRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    //AmortizationEntryListResponse response = new AmortizationEntryListResponse();
                    //var command = db.Database.Connection.CreateCommand();
                    //command.CommandType = System.Data.CommandType.StoredProcedure;
                    //command.CommandText = "[dbo].[usp_GetAmortisationEntryList]";
                    //command.Parameters.Add(new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value));
                    //command.Parameters.Add(new SqlParameter("MonthId", ((object)request.MonthId) ?? DBNull.Value));
                    //db.Database.Connection.Open();
                    //response.AmortizationEntries = new List<AmortizationEntryList>();
                    //using (var reader = command.ExecuteReader())
                    //{
                    //    response.AmortizationEntries =
                    //        ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<AmortizationEntryList>(reader)
                    //            .ToList();
                    //    reader.NextResult();
                    //    response.Count = ((IObjectContextAdapter)db)
                    //            .ObjectContext
                    //            .Translate<int>(reader)
                    //            .FirstOrDefault();
                    //}
                    //if ((request.PageStart == 1 || request.PageStart == null) && (request.StatusId == 4 || request.StatusId == null) && (request.FinancialYearId == 21 || request.FinancialYearId == 22 || request.FinancialYearId == null) && (request.MonthId == null))
                    //{
                    //    List<AmortizationEntryList> i = db.Database.SqlQuery<AmortizationEntryList>("usp_GetPendingAmortisationEntry").ToList();
                    //    if (i.Count > 0)
                    //    {
                    //        //response.ForfeitureEntries.Insert(0, i[0]);
                    //        //response.Count += 1;
                    //        foreach (AmortizationEntryList k in i)
                    //        {
                    //            response.AmortizationEntries.Add(k);
                    //        }
                    //        //response.ForfeitureEntries = i;
                    //        response.Count += i.Count;
                    //    }


                    //}
                    ////foreach (AmortizationEntryList i in response.AmortizationEntries)
                    ////{
                    ////    i.Amount = i.NoOfoptions * 3;
                    ////    i.NoOfoptions = null;
                    ////}

                    AmortizationEntryListResponseNew response = new AmortizationEntryListResponseNew();
                    response.AmortizationEntries = new List<AmortizationEntryListNew>();
                    response.AmortizationEntries = db.Database.SqlQuery<AmortizationEntryListNew>("usp_GetAmortisationEntryListLatest @pageStart, @StatusId, @FinancialYearId, @MonthId",
                                       new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value),
                                       new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value),
                                       new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value),
                                       new SqlParameter("MonthId", ((object)request.MonthId) ?? DBNull.Value)
                                       ).ToList();
                    if (response.AmortizationEntries.Count > 0)
                    {
                        foreach (AmortizationEntryListNew a in response.AmortizationEntries)
                        {
                            a.Amount = Math.Round(a.Amount ?? 0, 2);
                        }
                        response.Count = response.AmortizationEntries[0].Count ?? 0;
                    }
                    else
                    {
                        response.Count = 0;
                    }

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult SubmitAmortizationEntry([FromBody] AmortizationResponse request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int entryid;
                    if (request.Id == null)
                    {


                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntryAmort @GLEntryId, @StatusId, @EmpId, @EntryId, @FinancialYearId, @MonthId, @QuarterId,@Amount",
                     new SqlParameter("GLEntryId", 2),
                     new SqlParameter("StatusId", request.StatusId),
                     new SqlParameter("EmpId", request.TokenNo),
                     new SqlParameter("EntryId", DBNull.Value),
                     new SqlParameter("FinancialYearId", request.FinancialYearId),
                     new SqlParameter("MonthId", request.MonthId),
                    new SqlParameter("QuarterId", DBNull.Value),
                    new SqlParameter("Amount", request.Amount)
                     ).FirstOrDefault();

                        foreach (AmortizationForfeitureDistribution entry in request.AmortizationForfeitureDistributionList)
                        {
                            db.Database.ExecuteSqlCommand(
                                   "usp_SubmitAmortizationForfeitureDistribution @AccountingEntryId, @EmpId, @GrantName, @GrantDate, @ForfeitureCredit, @VestingTranche, @ApplicableDiscount, @NoOfMonthsSurvived, @FinancialYearId, @FinancialYear, @TotalNoOfMonthsSurvived",
                                   new SqlParameter("AccountingEntryId", entryid),
                                               new SqlParameter("EmpId", request.TokenNo),
                                               new SqlParameter("GrantName", entry.GrantName),
                                               new SqlParameter("GrantDate", entry.GrantDate),
                                               new SqlParameter("ForfeitureCredit", entry.ForfeitureCredit),
                                               new SqlParameter("VestingTranche", entry.VestingTranche),
                                               new SqlParameter("ApplicableDiscount", entry.ApplicableDiscount),
                                               new SqlParameter("NoOfMonthsSurvived", entry.NoOfMonthsSurvived),
                                               new SqlParameter("FinancialYearId", entry.FinancialYearId),
                                               new SqlParameter("FinancialYear", entry.FinancialYear),
                                               new SqlParameter("TotalNoOfMonthsSurvived", entry.TotalNoOfMonthsSurvived)
                                               );
                        }

                        foreach (AmortizationGrantDistribution entry in request.AmortizationGrantDistributionList)
                        {
                            db.Database.ExecuteSqlCommand(
                                   "usp_SubmitAmortizationGrantDistribution @AccountingEntryId, @EmpId, @GrantName, @GrantDate, @ContributoryAmount, @ContributoryTranche, @ApplicableMonths, @ContributionTillMonth, @TotalNoOfMonthsSurvived",
                                   new SqlParameter("AccountingEntryId", entryid),
                                               new SqlParameter("EmpId", request.TokenNo),
                                               new SqlParameter("GrantName", entry.GrantName),
                                               new SqlParameter("GrantDate", entry.GrantDate),
                                               new SqlParameter("ContributoryAmount", entry.ContributoryAmount),
                                               new SqlParameter("ContributoryTranche", entry.ContributoryTranche),
                                               new SqlParameter("ApplicableMonths", entry.ApplicableMonths),
                                               new SqlParameter("ContributionTillMonth", entry.ContributionTillMonth),                                              
                                               new SqlParameter("TotalNoOfMonthsSurvived", entry.TotalNoOfMonthsSurvived)
                                               );
                        }
                    }
                    else
                    {
                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntryAmort @GLEntryId, @StatusId, @EmpId, @EntryId",
                         new SqlParameter("GLEntryId", 2),
                         new SqlParameter("StatusId", request.StatusId),
                         new SqlParameter("EmpId", request.TokenNo),
                         new SqlParameter("EntryId", request.Id)
                         ).FirstOrDefault();
                    }

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetAmortizationEntryDetails([FromBody] AmortizationEntryDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    AmortizationResponse response = new AmortizationResponse();
                    response.AmortizationGrantDistributionList = new List<AmortizationGrantDistribution>();
                    response.AmortizationForfeitureDistributionList = new List<AmortizationForfeitureDistribution>();
                    if (request.Id == null)
                    {
                        ForfeitureDetails gdd = new ForfeitureDetails();
                        var command = db.Database.Connection.CreateCommand();
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[usp_CalculateAmortizationEntry]";
                        command.Parameters.Add(new SqlParameter("MonthId", request.MonthId));
                        command.Parameters.Add(new SqlParameter("FinancialYearId", request.FinancialYearId));
                        db.Database.Connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            response.AmortizationGrantDistributionList =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<AmortizationGrantDistribution>(reader)
                                    .ToList();

                            reader.NextResult();

                            response.AmortizationForfeitureDistributionList =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<AmortizationForfeitureDistribution>(reader)
                                    .ToList();

                            reader.NextResult();

                            response.Amount = Math.Round(((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<double>(reader)
                                    .FirstOrDefault(), 2);
                        }
                        db.Database.Connection.Close();


                        response.StatusId = 4;
                        response.FinancialYearId = request.FinancialYearId;
                        response.MonthId = request.MonthId;
                    }
                    else
                    {
                        var command = db.Database.Connection.CreateCommand();
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "[dbo].[usp_GetAmortizationEntryDetails]";
                        command.Parameters.Add(new SqlParameter("AccountingEntryId", (object)request.Id ?? DBNull.Value));
                        db.Database.Connection.Open();
                        AmortizationEntryDetails details = new AmortizationEntryDetails();
                        using (var reader = command.ExecuteReader())
                        {

                            details = ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<AmortizationEntryDetails>(reader)
                                    .FirstOrDefault();

                            reader.NextResult();

                            response.AmortizationGrantDistributionList =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<AmortizationGrantDistribution>(reader)
                                    .ToList();

                            reader.NextResult();

                            response.AmortizationForfeitureDistributionList =
                                ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<AmortizationForfeitureDistribution>(reader)
                                    .ToList();
                        }
                        if (details != null)
                        {
                            response.Amount = details.Amount;
                            response.StatusId = details.StatusId;
                            response.FinancialYearId = details.FinancialYearId;
                            response.MonthId = details.MonthId;
                        }
                        db.Database.Connection.Close();




                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        #endregion

        #region Transfer Entries
        [HttpPost]
        public IHttpActionResult GetTransferEntryList([FromBody] TransferEntryListRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    TransferListResponse response = new TransferListResponse();
                    response.TransferEntries = new List<ForfeitureEntryListNew>();
                    response.TransferEntries = db.Database.SqlQuery<ForfeitureEntryListNew>("usp_GetTransferEntryList @pageStart, @StatusId, @FinancialYearId, @MonthId",
                                       new SqlParameter("pageStart", ((object)request.PageStart) ?? DBNull.Value),
                                       new SqlParameter("StatusId", ((object)request.StatusId) ?? DBNull.Value),
                                       new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value),
                                       new SqlParameter("MonthId", ((object)request.MonthId) ?? DBNull.Value)
                                       ).ToList();
                    if (response.TransferEntries.Count > 0)
                    {
                        response.Count = response.TransferEntries[0].Count ?? 0;
                    }
                    else
                    {
                        response.Count = 0;
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult SubmitTransferEntry([FromBody] TransferListSubmit request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    int entryid;
                    if (request.Id == null)
                    {


                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId, @FinancialYearId, @MonthId, @QuarterId",
                     new SqlParameter("GLEntryId", 6),
                     new SqlParameter("StatusId", request.StatusId),
                     new SqlParameter("EmpId", request.TokenNo),
                     new SqlParameter("EntryId", DBNull.Value),
                     new SqlParameter("FinancialYearId", request.FinancialYearId),
                     new SqlParameter("MonthId", request.MonthId),
                    new SqlParameter("QuarterId", DBNull.Value)
                     ).FirstOrDefault();

                        foreach (TrasferEntriesGrants entry in request.TransferEntries)
                        {
                            foreach (TransferEntriesInGrant fvw in entry.TransferList)
                            {
                                db.Database.ExecuteSqlCommand(
                                       "usp_SubmitTransferEntry @GLEntryId, @EmpId, @GrantId,  @FromSectorId, @ToSectorId, @OptionsTransferred, @TotalCostTillMonth, @TotalOptions, @CostToTransfer",
                                       new SqlParameter("GLEntryId", entryid),
                                                   new SqlParameter("EmpId", request.TokenNo),
                                                   new SqlParameter("GrantId", entry.GrantId),
                                                   new SqlParameter("FromSectorId", fvw.FromSectorId),
                                                   new SqlParameter("ToSectorId", fvw.ToSectorId),
                                                   new SqlParameter("OptionsTransferred", fvw.OptionsTransferred),
                                                   new SqlParameter("TotalCostTillMonth", fvw.TotalCostTillMonth),
                                                   new SqlParameter("TotalOptions", fvw.TotalOptions),
                                                   new SqlParameter("CostToTransfer", fvw.CostToTransfer)
                                                   );
                            }
                        }
                    }
                    else
                    {
                        entryid = db.Database.SqlQuery<int>("usp_CreateAccountingEntry @GLEntryId, @StatusId, @EmpId, @EntryId",
                         new SqlParameter("GLEntryId", 6),
                         new SqlParameter("StatusId", request.StatusId),
                         new SqlParameter("EmpId", request.TokenNo),
                         new SqlParameter("EntryId", request.Id)
                         ).FirstOrDefault();
                    }

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult GetTransferEntryDetails([FromBody] ForfeitureEntryDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<TrasferEntriesGrants> response = new List<TrasferEntriesGrants>();
                    if (request.Id == null)
                    {
                        List<TransferEntries> gdd = new List<TransferEntries>();
                        gdd = db.Database.SqlQuery<TransferEntries>("usp_CalculateTransferEntry @MonthId, @FinancialYearId",
                                           new SqlParameter("MonthId", ((object)request.MonthId) ?? DBNull.Value),
                                           new SqlParameter("FinancialYearId", ((object)request.FinancialYearId) ?? DBNull.Value)
                                           ).ToList();

                        if (gdd.Count > 0)
                        {
                            var grants = gdd.Select(o => o.GrantId).AsParallel().Distinct().ToList();
                            foreach (int gid in grants)
                            {
                                var gidentries = gdd.Where(t => t.GrantId == gid);
                                TrasferEntriesGrants teg = new TrasferEntriesGrants();
                                teg.GrantId = gid;
                                teg.GrantName = gidentries.Select(i => i.GrantName).FirstOrDefault();
                                teg.GrantDate = gidentries.Select(i => i.GrantDate).FirstOrDefault();
                                teg.TransferList = new List<TransferEntriesInGrant>();
                                foreach (var entry in gidentries)
                                {
                                    teg.TransferList.Add(new TransferEntriesInGrant
                                    {
                                        CostToTransfer = entry.CostToTransfer,
                                        FromSector = entry.FromSector,
                                        FromSectorId = entry.FromSectorId,
                                        OptionsTransferred = entry.OptionsTransferred,
                                        ToSector = entry.ToSector,
                                        ToSectorId = entry.ToSectorId,
                                        TotalCostTillMonth = entry.TotalCostTillMonth,
                                        TotalOptions = entry.TotalOptions
                                    });
                                }
                                response.Add(teg);
                            }
                        }
                    }
                    else
                    {
                        List<TransferEntries> gdd = new List<TransferEntries>();
                        gdd = db.Database.SqlQuery<TransferEntries>("usp_GetTransferEntryDetails @Id",
                                           new SqlParameter("Id", ((object)request.Id) ?? DBNull.Value)
                                           ).ToList();

                        if (gdd.Count > 0)
                        {
                            var grants = gdd.Select(o => o.GrantId).AsParallel().Distinct().ToList();
                            foreach (int gid in grants)
                            {
                                var gidentries = gdd.Where(t => t.GrantId == gid);
                                TrasferEntriesGrants teg = new TrasferEntriesGrants();
                                teg.GrantId = gid;
                                teg.GrantName = gidentries.Select(i => i.GrantName).FirstOrDefault();
                                teg.GrantDate = gidentries.Select(i => i.GrantDate).FirstOrDefault();
                                teg.TransferList = new List<TransferEntriesInGrant>();
                                foreach (var entry in gidentries)
                                {
                                    teg.TransferList.Add(new TransferEntriesInGrant
                                    {
                                        CostToTransfer = entry.CostToTransfer,
                                        FromSector = entry.FromSector,
                                        FromSectorId = entry.FromSectorId,
                                        OptionsTransferred = entry.OptionsTransferred,
                                        ToSector = entry.ToSector,
                                        ToSectorId = entry.ToSectorId,
                                        TotalCostTillMonth = entry.TotalCostTillMonth,
                                        TotalOptions = entry.TotalOptions
                                    });
                                }
                                response.Add(teg);
                            }
                        }
                    }
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }
        #endregion

        #region Valuation
        [HttpPost]
        public IHttpActionResult createNewValuation([FromBody] newValuationHistoryRequest req)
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
                                       "sp_CreateESOPAccountsValuation @FinYear,@ExpectedLife,@ExercisePrice,@FairValue,@ExpectedVolatility,@ExpectedDividend,@RiskFreeRate,@CreatedBy",
                                       new SqlParameter("FinYear", req.finYear),
                                                   new SqlParameter("ExpectedLife", req.expectedLife),
                                                   new SqlParameter("ExercisePrice", req.exercisePrice),
                                                   new SqlParameter("FairValue", req.fairValue),
                                                   new SqlParameter("ExpectedVolatility", req.expectedVolatility),
                                                   new SqlParameter("ExpectedDividend", req.expectedDividend),
                                                   new SqlParameter("RiskFreeRate", req.riskFreeRate),
                                                   new SqlParameter("CreatedBy", req.tokenNo)
                                                   );

                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
                return Ok();
            }

        }

        [HttpPost]
        public IHttpActionResult getValuationList([FromBody] newValuationHistoryRequest req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<GetValuationHistoryList> result = new List<GetValuationHistoryList>();
                try
                {
                    result = db.Database.SqlQuery<GetValuationHistoryList>(
                                       "sp_getESOPAccountsValuationList @PageNo",
                                        new SqlParameter("PageNo", req.PageNo)).ToList();

                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
                return Ok(result);
            }

        }

        [HttpPost]
        public IHttpActionResult getValuationListDetailsbyID([FromBody] newValuationHistoryRequest req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<newValuationHistoryRequest> result = new List<newValuationHistoryRequest>();
                try
                {
                    result = db.Database.SqlQuery<newValuationHistoryRequest>(
                                       "sp_getESOPAccountsValuationDetailsbyID @PageNo,@id",
                                        new SqlParameter("PageNo", req.PageNo),
                                        new SqlParameter("id", req.id)).ToList();

                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
                return Ok(result);
            }

        }

        [HttpGet]
        public IHttpActionResult getFinYearValuation()
        {
            List<newValuationHistoryRequest> result = new List<newValuationHistoryRequest>();
            try
            {
                result = db.Database.SqlQuery<newValuationHistoryRequest>(
                                   "sp_getValuationFinYear").ToList();
            }
            catch (Exception ex)
            {
                return InternalServerError();
            }
            return Ok(result);
        }
        #endregion

        #region SAPEntries

        [HttpPost]
        public IHttpActionResult GetSAPEntries([FromBody] SAPEntryRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    SAPEntryResponse saperespone = new SAPEntryResponse();
                    List<SAPEntryRaw> saper = new List<SAPEntryRaw>();
                    saper = db.Database.SqlQuery<SAPEntryRaw>("usp_GetSAPEntries @pageStart, @StatusId",
                            new SqlParameter("pageStart", (object)request.PageStart ?? DBNull.Value),
                            new SqlParameter("StatusId", (object)request.StatusId ?? DBNull.Value)
                            ).ToList();
                    if (saper.Count > 0)
                    {
                        saperespone.Count = saper[0].Count;
                        saperespone.SAPEntries = new List<SAPEntries>();

                        foreach (SAPEntryRaw ser in saper)
                        {
                            SAPEntries sape = new SAPEntries
                            {
                                EntryId = ser.EntryId,
                                EntryType = ser.EntryType,
                                FinancialYear = ser.FinancialYear,
                                FinancialYearId = ser.FinancialYearId,
                                Grant = ser.Grant,
                                Id = ser.Id,
                                Month = ser.Month,
                                MonthId = ser.MonthId,
                                Quarter = ser.Quarter,
                                Status = ser.Status,
                                StatusId = ser.StatusId,
                                TriggeredToSAPDate = ser.TriggeredToSAPDate,
                                Vesting = ser.Vesting
                            };

                            List<GLCreditDebit> glcd = new List<GLCreditDebit>();
                            glcd = db.Database.SqlQuery<GLCreditDebit>("usp_GetGLCreditDebit @Id, @EntryId",
                            new SqlParameter("Id", ser.Id),
                            new SqlParameter("EntryId", ser.EntryId)
                            ).ToList();
                            if (glcd.Count > 0)
                            {
                                sape.GLEntries = glcd;
                            }

                            saperespone.SAPEntries.Add(sape);
                        }
                    }

                    return Ok(saperespone);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [HttpPost]
        public IHttpActionResult ApproveRejectSAPEntry([FromBody] ARSAPEntryRequest request)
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
                                       "usp_ApproveRejectSAPEntry @Id, @StatusId, @TokenNo",
                                       new SqlParameter("Id", request.Id),
                                                   new SqlParameter("StatusId", request.StatusId),
                                                   new SqlParameter("TokenNo", request.TokenNo)
                                                   );

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        #endregion

        #region DefferedEmployeeCompensation
        [HttpPost]
        public HttpResponseMessage getDeferredEmpCalulation([FromBody] newValuationHistoryRequest req)
        {
            DataSet dsa = new DataSet();
            dsa.Tables.Add("SchemeDetails");
            dsa.Tables.Add("Forfeiture");
            dsa.Tables.Add("Amortisation");
            dsa.Tables.Add("Diffrence");
            var conn = db.Database.Connection;
            var connectionState = conn.State;
            List<dynamic> _res = new List<dynamic>();

            try
            {
                if (connectionState != ConnectionState.Open) conn.Open();
                db.Database.CommandTimeout = 144000;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandTimeout = 144000;
                    cmd.CommandText = "sp_GetDeferredEmpCompensation";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@PageNo", 1));
                    using (var reader = cmd.ExecuteReader())
                    {
                        dsa.Tables[0].Load(reader);
                        dsa.Tables[1].Load(reader);
                        dsa.Tables[2].Load(reader);
                        dsa.Tables[3].Load(reader);
                    }
                }
                List<dynamic> dsr = DataTableExtension.ToDynamicList(dsa.Tables[0], "Scheme");
                List<dynamic> dsr1 = DataTableExtension.ToDynamicList(dsa.Tables[1], "Forfeiture");
                List<dynamic> dsr2 = DataTableExtension.ToDynamicList(dsa.Tables[2], "Amortisation");
                List<dynamic> dsr3 = DataTableExtension.ToDynamicList(dsa.Tables[3], "Diffrence");


                _res.Add(dsr);
                _res.Add(dsr1);
                _res.Add(dsr2);
                _res.Add(dsr3);
            }
            catch (Exception ex)
            {
                // error handling
                throw;
            }
            finally
            {
                if (connectionState != ConnectionState.Closed) conn.Close();
            }
            var _response = new ReportResponse();

            _response.ResponseData = _res;

            return Request.CreateResponse<dynamic>(HttpStatusCode.OK, _res);
        }

        #region "Convert DataTable to List<dynamic>"
        public static class DataTableExtension
        {
            /// <summary>
            ///  Convert a database data table to a runtime dynamic definied type collection (dynamic class' name as table name).
            /// </summary>
            /// <param name="dt"></param>
            /// <param name="className"></param>
            /// <returns></returns>
            public static List<dynamic> ToDynamicList(DataTable dt, string className)
            {
                return ToDynamicList(ToDictionary(dt), getNewObject(dt.Columns, className));
            }

            private static List<Dictionary<string, object>> ToDictionary(DataTable dt)
            {
                var columns = dt.Columns.Cast<DataColumn>();
                var Temp = dt.AsEnumerable().Select(dataRow => columns.Select(column =>
                                     new { Column = column.ColumnName, Value = dataRow[column] })
                                 .ToDictionary(data => data.Column, data => data.Value)).ToList();
                return Temp.ToList();
            }

            private static List<dynamic> ToDynamicList(List<Dictionary<string, object>> list, Type TypeObj)
            {
                dynamic temp = new List<dynamic>();
                foreach (Dictionary<string, object> step in list)
                {
                    object Obj = Activator.CreateInstance(TypeObj);

                    PropertyInfo[] properties = Obj.GetType().GetProperties();

                    Dictionary<string, object> DictList = (Dictionary<string, object>)step;

                    foreach (KeyValuePair<string, object> keyValuePair in DictList)
                    {
                        foreach (PropertyInfo property in properties)
                        {
                            if (property.Name == keyValuePair.Key)
                            {
                                if (keyValuePair.Value != null && keyValuePair.Value.GetType() != typeof(System.DBNull))
                                {
                                    if (keyValuePair.Value.GetType() == typeof(System.Guid))
                                    {
                                        property.SetValue(Obj, keyValuePair.Value, null);
                                    }
                                    else
                                    {
                                        property.SetValue(Obj, keyValuePair.Value, null);
                                    }
                                }
                                break;
                            }
                        }
                    }
                    temp.Add(Obj);
                }
                return temp;
            }

            private static Type getNewObject(DataColumnCollection columns, string className)
            {
                AssemblyName assemblyName = new AssemblyName();
                assemblyName.Name = "YourAssembly";
                System.Reflection.Emit.AssemblyBuilder assemblyBuilder = Thread.GetDomain().DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
                ModuleBuilder module = assemblyBuilder.DefineDynamicModule("YourDynamicModule");
                TypeBuilder typeBuilder = module.DefineType(className, TypeAttributes.Public);

                foreach (DataColumn column in columns)
                {
                    string propertyName = column.ColumnName;
                    FieldBuilder field = typeBuilder.DefineField(propertyName, column.DataType, FieldAttributes.Public);
                    PropertyBuilder property = typeBuilder.DefineProperty(propertyName, System.Reflection.PropertyAttributes.None, column.DataType, new Type[] { column.DataType });
                    MethodAttributes GetSetAttr = MethodAttributes.Public | MethodAttributes.HideBySig;
                    MethodBuilder currGetPropMthdBldr = typeBuilder.DefineMethod("get_value", GetSetAttr, column.DataType, new Type[] { column.DataType }); // Type.EmptyTypes);
                    ILGenerator currGetIL = currGetPropMthdBldr.GetILGenerator();
                    currGetIL.Emit(OpCodes.Ldarg_0);
                    currGetIL.Emit(OpCodes.Ldfld, field);
                    currGetIL.Emit(OpCodes.Ret);
                    MethodBuilder currSetPropMthdBldr = typeBuilder.DefineMethod("set_value", GetSetAttr, null, new Type[] { column.DataType });
                    ILGenerator currSetIL = currSetPropMthdBldr.GetILGenerator();
                    currSetIL.Emit(OpCodes.Ldarg_0);
                    currSetIL.Emit(OpCodes.Ldarg_1);
                    currSetIL.Emit(OpCodes.Stfld, field);
                    currSetIL.Emit(OpCodes.Ret);
                    property.SetGetMethod(currGetPropMthdBldr);
                    property.SetSetMethod(currSetPropMthdBldr);
                }
                Type obj = typeBuilder.CreateType();
                return obj;
            }
        }
        #endregion
        #endregion

        #region FairValue
        [HttpPost, ActionName("getFairValue")]
        public HttpResponseMessage getFairValue()
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    var _response = new ReportResponse();
                    db.Database.CommandTimeout = 144000;
                    var result = db.Database.SqlQuery<GetFairValue>("FairValues").ToList();

                    if (0 < result.Count)
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = result;
                        _response.ID = 1;
                        _response.Message = "Success";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                    else
                    {
                        _response.Count = result.Count;
                        _response.ResponseData = null;
                        _response.ID = 2;
                        _response.Message = "Data Not Found";
                        return Request.CreateResponse(HttpStatusCode.OK, _response);
                    }
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);

                    return response__;
                }
            }
        }
        #endregion

        #region AccountingEntriesDetails
        [HttpPost]
        public IHttpActionResult getAccountingEntriesDetails()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var sresult = new List<AccountingEntriesDetails>();
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 144000;
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "USP_AccountingEntriesSummary";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var accountingVestwise = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<AccountingEntriesVestwise>(reader).ToList();
                    reader.NextResult();

                    var accountingDiscount = new List<AccountingEntriesDiscount>();
                    accountingDiscount = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<AccountingEntriesDiscount>(reader).ToList();
                    reader.NextResult();

                    var accountingYear = new List<AccountingEntriesYear>();
                    accountingYear = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<AccountingEntriesYear>(reader).ToList();
                    reader.NextResult();

                    var accountingScheme = new List<AccountingEntriesScheme>();
                    accountingScheme = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<AccountingEntriesScheme>(reader).ToList();
                    reader.NextResult();

                    var sVestingresult = new List<AccountingEntriesVestwise>();
                    var sDiscountresult = new List<AccountingEntriesDiscount>();
                    var sYearresult = new List<AccountingEntriesYear>();

                    for (int i = 0; i < accountingScheme.Count; i++)
                    {

                        sVestingresult = (from s in accountingVestwise
                                          where s.SchemeId == accountingScheme[i].SchemeId.ToString()
                                          select s).ToList();

                        sDiscountresult = (from s in accountingDiscount
                                           where s.SchemeId == accountingScheme[i].SchemeId.ToString()
                                           select s).ToList();

                        sYearresult = (from s in accountingYear
                                       where s.SchemeId.ToString() == accountingScheme[i].SchemeId.ToString()
                                       select s).ToList();

                        sresult.Add(new AccountingEntriesDetails
                        {
                            SchemeId = accountingScheme[i].SchemeId,
                            FairValue = accountingScheme[i].FairValue,
                            SchemeName = accountingScheme[i].SchemeName,
                            VestingWise = sVestingresult,
                            Discount = sDiscountresult,
                            Years = sYearresult
                        });
                    }
                }


                return Ok(sresult);
            }

        }

        [HttpPost]
        public IHttpActionResult getAccountingEntriesSchemeDetails([FromBody] AccountingEntriesYear req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var sresult = new List<AccountingEntriesSchemeDetails>();
                using (var db = new esopdbEntities())
                {
                    db.Database.CommandTimeout = 144000;
                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "USP_AccountingEntriesSummary_details";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@Schemeid";
                    param2.DbType = DbType.Int32;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = ((object)req.SchemeId) ?? DBNull.Value;
                    command.Parameters.Add(param2);

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@id";
                    param.DbType = DbType.Int32;
                    param.Direction = ParameterDirection.Input;
                    param.Value = ((object)req.Id) ?? DBNull.Value;
                    command.Parameters.Add(param);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var rLapsed = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<AccountingEntriesVestwise>(reader).ToList();
                    reader.NextResult();

                    var rExercised = new List<AccountingEntriesVestwise>();
                    rExercised = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<AccountingEntriesVestwise>(reader).ToList();
                    reader.NextResult();

                    var rForfeiture = new List<AccountingEntriesVestwise>();
                    rForfeiture = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<AccountingEntriesVestwise>(reader).ToList();
                    reader.NextResult();

                    sresult.Add(new AccountingEntriesSchemeDetails
                    {
                        Exercised = rExercised,
                        Lapsed = rLapsed,
                        Forfeiture = rForfeiture

                    });
                }


                return Ok(sresult);
            }

        }

        #endregion

        [HttpPost]
        public IHttpActionResult GetAccountsSharesWithTrust()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    var sresult = new AccountsSharesWithTrustResponse();
                    using (var db = new esopdbEntities())
                    {
                        var command = db.Database.Connection.CreateCommand();
                        command.CommandText = "usp_GetAccountsSharesWithTrust";// + req.year+","+ req.month+","+ req.tokenid;
                        command.CommandType = CommandType.StoredProcedure;

                        db.Database.Connection.Open();
                        var reader = command.ExecuteReader();

                        var PreBonusSharesWithTrust = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<PreBonusSharesWithTrust>(reader).ToList();
                        reader.NextResult();

                        var PostBonusSharesWithTrust = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<PostBonusSharesWithTrust>(reader).ToList();
                        sresult.PreBonus = new List<PreBonusSharesWithTrust>();
                        sresult.PreBonus = PreBonusSharesWithTrust;
                        sresult.PostBonus = new List<PostBonusSharesWithTrust>();
                        sresult.PostBonus = PostBonusSharesWithTrust;
                    }


                    return Ok(sresult);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }

        }

        [HttpPost]
        public IHttpActionResult UpdateAccountsSharesWithTrust([FromBody] UpdateSharesWithTrust request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    if (request.Action != null)
                    {
                        if (request.Action != "")
                            db.Database.ExecuteSqlCommand(
                               "usp_UpdateAccountsSharesWithTrust @Id,@PerShareIssuePrice,@FaceValue,@PremiumBonus,@SecPrem,@Balance,@NoOfShares,@Bonus,@Action,@IsPostBonus,@User",
                               new SqlParameter("Id", (object)request.Id ?? DBNull.Value),
                                           new SqlParameter("PerShareIssuePrice", (object)request.PerShareIssuePrice ?? DBNull.Value),
                                           new SqlParameter("FaceValue", (object)request.FaceValue ?? DBNull.Value),
                                           new SqlParameter("PremiumBonus", (object)request.PremiumBonus ?? DBNull.Value),
                                           new SqlParameter("SecPrem", (object)request.SecPrem ?? DBNull.Value),
                                           new SqlParameter("Balance", (object)request.Balance ?? DBNull.Value),
                                           new SqlParameter("NoOfShares", (object)request.NoOfShares ?? DBNull.Value),
                                           new SqlParameter("Bonus", (object)request.Bonus ?? DBNull.Value),
                                           new SqlParameter("Action", (object)request.Action ?? DBNull.Value),
                                           new SqlParameter("IsPostBonus", (object)request.IsPostBonus ?? true),
                                           new SqlParameter("User", (object)request.TokenNumber ?? DBNull.Value)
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

        #region Current Non-Current
        [ActionName("GetCurrentCurrNonCurrEntries")]
        [HttpPost]
        public HttpResponseMessage GetCurrentCurrNonCurrEntries()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Data Not Found");
                }
                else
                {
                    //var result = db.Database.SqlQuery<OverallBalanceRes>("SP_OverallFYAccountBalance @SelectedFY",
                    //new SqlParameter("SelectedFY", (object)req.SelectedFY ?? DBNull.Value)).ToList();

                    var result = db.Database.SqlQuery<OutstandingEntry>("usp_GetCurrentCurrNonCurrEntries").ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public IHttpActionResult SubmitCurrNonCurrEntry([FromBody] LiabilityEntrySubmitRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    if (request.Entries.Count > 0)
                    {
                        int entryid = 0;


                        entryid = db.Database.SqlQuery<int>("usp_SubmitCurrNonCureEntry @FYId,@Quarter, @User",
                     new SqlParameter("FYId", request.Entries[0].FYId),
                     new SqlParameter("Quarter", request.Entries[0].Quarter),
                     new SqlParameter("User", request.TokenNo)
                     ).FirstOrDefault();


                        if (entryid != 0)
                        {
                            foreach (OutstandingEntry vw in request.Entries)
                            {
                                db.Database.ExecuteSqlCommand(
                                           "usp_SubmitCurrNonCurrItems @EntryId,@Account,@Amount,@User",
                                           new SqlParameter("EntryId", entryid),
                                                       new SqlParameter("Account", vw.Account),
                                                       new SqlParameter("Amount", vw.Amount),
                                                       new SqlParameter("User", request.TokenNo)
                                                       );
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

        [HttpPost]
        public IHttpActionResult GetCurrNonCurrEntries()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<OutstandingEntry> saperespone = new List<OutstandingEntry>();

                    saperespone = db.Database.SqlQuery<OutstandingEntry>("usp_GetCurrNonCurrEntries"
                            ).ToList();


                    return Ok(saperespone);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }
        #endregion

        #region Liability Entry
        [HttpPost]
        public IHttpActionResult SubmitLiabilityEntry([FromBody] LiabilityEntrySubmitRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    if(request.Entries.Count>0)
                    {
                        int entryid=0;


                        entryid = db.Database.SqlQuery<int>("usp_SubmitLiabilityEntry @FYId,@Quarter, @User",
                     new SqlParameter("FYId", request.Entries[0].FYId),
                     new SqlParameter("Quarter", request.Entries[0].Quarter),
                     new SqlParameter("User", request.TokenNo)
                     ).FirstOrDefault();


                        if(entryid!=0)
                        {
                            foreach (OutstandingEntry vw in request.Entries)
                            {
                                db.Database.ExecuteSqlCommand(
                                           "usp_SubmitLiabilityItems @EntryId,@Account,@Amount,@User",
                                           new SqlParameter("EntryId", entryid),
                                                       new SqlParameter("Account", vw.Account),
                                                       new SqlParameter("Amount", vw.Amount),
                                                       new SqlParameter("User", request.TokenNo)
                                                       );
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

        [HttpPost]
        public IHttpActionResult GetLiabilityEntries()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<OutstandingEntry> saperespone = new List<OutstandingEntry>();

                    saperespone = db.Database.SqlQuery<OutstandingEntry>("usp_GetLiabilityEntries"
                            ).ToList();
                    

                    return Ok(saperespone);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }
        #endregion
    }
}

