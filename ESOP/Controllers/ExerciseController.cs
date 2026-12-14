using ESOP.Models;
using HtmlAgilityPack;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Http;
using ESOP.Helper;
using System.Web.Configuration;
using static ESOP.Models.FMVBindingModel;
using System.Net.Http;
using static ESOP.Helper.Alerts;
using System.Data.Entity.Infrastructure;
using System.Text;
using System.Configuration;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Data;
using System.Data.Common;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class ExerciseController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 11 })]
        [ActionName("SubmitSAPTaxUpdation")]
        [HttpPost]
        public IHttpActionResult SubmitSAPTaxUpdation([FromBody] List<PendingSAPTaxUpdation> request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    string RespMessage = "";
                    List<SAPTaxItemResponse> SAPResponse = new List<SAPTaxItemResponse>();
                    TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
                    List<SAPTaxItem> items = new List<SAPTaxItem>();
                    foreach (PendingSAPTaxUpdation psitem in request)
                    {
                        items.Add(new SAPTaxItem
                        {
                            currency = "INR",
                            date1 = indianTime.ToString("yyyyMMdd"),
                            esop_adj = String.Format("{0:0.00}", psitem.PerquisiteTax),
                            esop_emp_name = psitem.Name,
                            esop_vol_tax = "",
                            pernr = psitem.TokenNumber,
                            perq_value = String.Format("{0:0.00}", psitem.PerquisiteValue),
                            exercise_num = psitem.ExerciseNumber,
                            exercise_date = psitem.ExerciseDate.ToString("yyyyMMdd")
                        });
                    }
                    HttpClient client = new HttpClient();
                    var creds = ConfigurationManager.AppSettings["SAPTaxUpdationAPIUsername"] + ":" + ConfigurationManager.AppSettings["SAPTaxUpdationAPIPassword"];
                    var bcreds = System.Text.Encoding.ASCII.GetBytes(creds);
                    var base64Creds = Convert.ToBase64String(bcreds);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
        base64Creds);
                    client.BaseAddress = new Uri(ConfigurationManager.AppSettings["SAPTaxUpdationAPI"].Replace("&amp;", "&"));
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var postTask = client.PostAsJsonAsync("", items);
                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<SAPTaxItemResponse>>();
                        readTask.Wait();
                        SAPResponse = readTask.Result;
                        int scount = 0;
                        int fcount = 0;
                        if (SAPResponse != null)
                        {
                            foreach (SAPTaxItemResponse item in SAPResponse)
                            {
                                if (item.sapStatusType == "S")
                                {
                                    //int? resps = 1;
                                    int? resps = db.Database.SqlQuery<int>(
                                                        "usp_UpdateSAPTaxUpdation @ExNo",
                                                 new SqlParameter("@ExNo", item.exerciseNum)
                                                        ).FirstOrDefault();
                                    if (resps != null)
                                    {
                                        if (resps == 0)
                                        {
                                            fcount++;
                                        }
                                        else
                                        {
                                            scount++;
                                        }
                                    }
                                    else
                                    {
                                        fcount++;
                                    }
                                }
                                else
                                {
                                    fcount++;
                                }
                            }
                        }
                        if (scount > 0)
                        {
                            RespMessage = scount.ToString() + " items pushed to SAP successfully. ";
                        }
                        if (fcount > 0)
                        {
                            RespMessage += "Pushing of " + fcount.ToString() + " items to SAP failed.";
                        }
                    }
                    else
                    {
                        RespMessage = "Something went wrong, please try again later.";
                    }

                    return Ok(RespMessage);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 11 })]
        [ActionName("GetPendingSAPTaxUpdation")]
        [HttpPost]
        public IHttpActionResult GetPendingSAPTaxUpdation([FromBody] SAPUpdationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<PendingSAPTaxUpdation> pstu = new List<PendingSAPTaxUpdation>();
                    pstu = db.Database.SqlQuery<PendingSAPTaxUpdation>(
                                        "usp_GetPendingSAPTaxUpdation @PageNo, @Search",
                                 new SqlParameter("@PageNo", request.PageNo),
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

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11 })]
        [ActionName("GetCompletedSAPTaxUpdation")]
        [HttpPost]
        public IHttpActionResult GetCompletedSAPTaxUpdation([FromBody] SAPUpdationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<SAPTaxUpdation> pstu = new List<SAPTaxUpdation>();
                    pstu = db.Database.SqlQuery<SAPTaxUpdation>(
                                        "usp_GetCompletedSAPTaxUpdation @PageNo, @Search",
                                 new SqlParameter("@PageNo", request.PageNo),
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

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("CloseLots")]
        [HttpPost]
        public IHttpActionResult CloseLots([FromBody] CloseLotsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                foreach (int l in request.Lots)
                {
                    db.Database.ExecuteSqlCommand(
                                      "usp_CloseLot @LotId",
                                      new SqlParameter("LotId", l)
                                      );
                }

                return Ok("Success");
            }
        }

        //[ActionName("GetLots")]
        //[HttpPost]
        //public IHttpActionResult GetLots([FromBody]GetLotListRequest request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        List<Lot> response = new List<Lot>();
        //        response = db.Database.SqlQuery<Lot>(
        //                        "usp_GetLots @pageStart",
        //                        new SqlParameter("pageStart", request.PageStart)
        //                        ).ToList();
        //        if (response != null)
        //        {
        //            if (response.Count > 0)
        //            {
        //                foreach (Lot l in response)
        //                {
        //                    List<bool> lc = db.Database.SqlQuery<bool>(
        //                                "usp_IsLotClosable @LotId",
        //                                new SqlParameter("LotId", l.LotId)
        //                                ).ToList();
        //                    if (lc != null)
        //                    {
        //                        if (lc.Count > 0)
        //                        {
        //                            l.IsClosable = lc[0];
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        return Ok(response);
        //    }
        //}

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetLots")]
        [HttpPost]
        public IHttpActionResult GetLots(HttpRequestMessage requestMessage, [FromBody] GetLotListRequest request)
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
                        List<Lot> response = new List<Lot>();
                        int count = 0;

                        response = db.Database.SqlQuery<Lot>(
                                        "usp_GetLots @pageStart",
                                        new SqlParameter("pageStart", request.PageStart)
                                        ).ToList();
                        if (response != null)
                        {
                            if (response.Count > 0)
                            {
                                foreach (Lot l in response)
                                {
                                    List<bool> lc = db.Database.SqlQuery<bool>(
                                                "usp_IsLotClosable @LotId",
                                                new SqlParameter("LotId", l.LotId)
                                                ).ToList();
                                    if (lc != null)
                                    {
                                        if (lc.Count > 0)
                                        {
                                            l.IsClosable = lc[0];
                                            // count = lc.Count;
                                        }
                                    }
                                }
                            }
                        }
                        var pcount = db.Database.SqlQuery<int>("usp_LotDeatils").ToList();
                        LotData lotdatacount = new LotData();
                        count = pcount.SingleOrDefault();
                        lotdatacount.ID = "1";
                        lotdatacount.ResponseData = response;
                        lotdatacount.Lotcount = count;


                        return Ok(lotdatacount);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetLotDetails")]
        [HttpPost]
        public IHttpActionResult GetLotDetails([FromBody] GetLotDetailsRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ExerciseListForLot> response = new List<ExerciseListForLot>();
                    response = db.Database.SqlQuery<ExerciseListForLot>(
                                    "usp_getLotDetails @LotId, @pageStart",
                                    new SqlParameter("LotId", request.LotId),
                                    new SqlParameter("pageStart", request.PageStart)
                                    ).ToList();
                    List<long?> optionsCount;
                    foreach (ExerciseListForLot elfl in response)
                    {

                        elfl.SchemeName = db.Database.SqlQuery<string>("usp_getExercisedSchemes @ExerciseId",
                         new SqlParameter("ExerciseId", elfl.ExerciseId)).ToList();
                        optionsCount = null;
                        optionsCount = db.Database.SqlQuery<long?>("usp_getExercisedOptions @ExerciseId",
                 new SqlParameter("ExerciseId", elfl.ExerciseId)).ToList();
                        if (optionsCount != null)
                        {
                            if (optionsCount.Count > 0)
                            {
                                elfl.OptionsOpted = optionsCount[0];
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

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("CreateLot")]
        [HttpPost]
        public IHttpActionResult CreateLot([FromBody] CreateLotRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                int lotNumber = 0;
                bool lotExists = false;
                CreateLotResponse response = new CreateLotResponse();
                List<int> exists = db.Database.SqlQuery<int>(
                                "usp_checkLotExists @LotName, @EmpId, @FromDate, @ToDate",
                                new SqlParameter("LotName", request.LotName),
                                new SqlParameter("EmpId", request.UserName),
                                new SqlParameter("FromDate", request.FromDate),
                                new SqlParameter("ToDate", request.ToDate)
                                ).ToList();
                if (exists != null)
                {
                    if (exists.Count > 0)
                    {
                        if (exists[0] == 0)
                        {
                            lotExists = true;
                            response.Message = "Lot already exists.";
                        }
                        else
                        {
                            lotNumber = exists[0];
                        }
                    }
                }
                if (!lotExists)
                {
                    response.Message = "Lot created successfully.";
                    foreach (int e in request.ExerciseIds)
                    {
                        List<int> lotCreate = db.Database.SqlQuery<int>(
                                "usp_createLot @ExerciseId, @LotId, @EmpId",
                                new SqlParameter("ExerciseId", e),
                                new SqlParameter("LotId", lotNumber),
                                new SqlParameter("EmpId", request.UserName)
                                ).ToList();
                        if (lotCreate != null)
                        {
                            if (lotCreate.Count > 0)
                            {
                                if (lotCreate[0] == 0)
                                {
                                    if (response.Errors == null)
                                    {
                                        response.Errors = new List<LotError>();
                                    }
                                    response.Errors.Add(new LotError
                                    {
                                        Error = "Exercise Id is already assigned to a lot.",
                                        ExerciseId = e
                                    });
                                }
                            }
                        }
                    }
                    if (response.Errors != null)
                    {
                        if (response.Errors.Count == request.ExerciseIds.Count)
                        {
                            db.Database.ExecuteSqlCommand(
                                       "usp_deleteLot @LotId",
                                       new SqlParameter("LotId", lotNumber)
                                       );
                            response.Message = "Lot creation failed.";
                        }
                    }
                }
                return Ok(response);
            }
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetExerciseListForLot")]
        [HttpPost]
        public IHttpActionResult GetExerciseListForLot([FromBody] GetExerciseListForLotRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<ExerciseListForLot> response = new List<ExerciseListForLot>();
                response = db.Database.SqlQuery<ExerciseListForLot>(
                                "usp_getExerciseListForLot @pageStart",
                                //new SqlParameter("StartDate", request.startDate),
                                //new SqlParameter("EndDate", request.endDate),
                                new SqlParameter("pageStart", request.PageStart)
                                ).ToList();
                return Ok(response);
            }
        }


        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetPayInList")]
        [HttpPost]
        public IHttpActionResult GetPayInList(HttpRequestMessage requestMessage, [FromBody] PayInRequest request)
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
                        if (request.PageStart == null)
                        {
                            request.PageStart = 0;
                        }
                        var counterpt = 1;
                        var counterex = 1;
                        PayInListResponse response = new PayInListResponse();
                        bool et = true;
                        bool bt = true;
                        if (request.EmployeeType != "M&M")
                        {
                            et = false;
                        }
                        if (request.BankType != "HDFC")
                        {
                            bt = false;
                        }

                        if (request.PaymentType == null)
                        {
                            response.payInListPT = new List<PayInListPT>();
                            response.payInListPT = db.Database.SqlQuery<PayInListPT>(
                                        "usp_getPayInList @PaymentType, @BankType, @EmployeeType, @pageStart, @LotId",
                                        new SqlParameter("PaymentType", "Perquesite"),
                                        new SqlParameter("BankType", bt),
                                        new SqlParameter("EmployeeType", et),
                                        new SqlParameter("pageStart", request.PageStart),
                                        new SqlParameter("LotId", request.LotId)
                                        ).ToList();
                            foreach (var x in response.payInListPT) x.SrNo = counterpt++;

                            response.payInListEx = new List<PayInListEx>();
                            response.payInListEx = db.Database.SqlQuery<PayInListEx>(
                                        "usp_getPayInListNew @BankType, @EmployeeType, @pageStart, @LotId",
                                        //new SqlParameter("PaymentType", "Exercise"),
                                        new SqlParameter("BankType", bt),
                                        new SqlParameter("EmployeeType", et),
                                        new SqlParameter("pageStart", request.PageStart),
                                        new SqlParameter("LotId", request.LotId)
                                        ).ToList();
                            foreach (var x in response.payInListEx) x.SrNo = counterex++;
                        }
                        else if (request.PaymentType == "Perquesite")
                        {
                            response.payInListPT = new List<PayInListPT>();
                            response.payInListPT = db.Database.SqlQuery<PayInListPT>(
                                    "usp_getPayInList @PaymentType, @BankType, @EmployeeType, @pageStart, @LotId",
                                    new SqlParameter("PaymentType", "Perquesite"),
                                    new SqlParameter("BankType", bt),
                                    new SqlParameter("EmployeeType", et),
                                    new SqlParameter("pageStart", request.PageStart),
                                    new SqlParameter("LotId", request.LotId)
                                    ).ToList();
                            foreach (var x in response.payInListPT) x.SrNo = counterpt++;
                        }
                        else if (request.PaymentType == "Exercise")
                        {
                            response.payInListEx = new List<PayInListEx>();
                            //db.Database.CommandTimeout =5*60;
                            response.payInListEx = db.Database.SqlQuery<PayInListEx>(
                                        "usp_getPayInListNew @BankType, @EmployeeType, @pageStart, @LotId",
                                        //new SqlParameter("PaymentType", "Exercise"),
                                        new SqlParameter("BankType", bt),
                                        new SqlParameter("EmployeeType", et),
                                        new SqlParameter("pageStart", request.PageStart),
                                        new SqlParameter("LotId", request.LotId)
                                        ).ToList();
                            foreach (var x in response.payInListEx) x.SrNo = counterex++;
                        }
                        else
                        {
                            response.payInListPT = new List<PayInListPT>();
                            response.payInListPT = db.Database.SqlQuery<PayInListPT>(
                                        "usp_getPayInList @PaymentType, @BankType, @EmployeeType, @pageStart, @LotId",
                                        new SqlParameter("PaymentType", "Perquesite"),
                                        new SqlParameter("BankType", bt),
                                        new SqlParameter("EmployeeType", et),
                                        new SqlParameter("pageStart", request.PageStart),
                                        new SqlParameter("LotId", request.LotId)
                                        ).ToList();
                            foreach (var x in response.payInListPT) x.SrNo = counterpt++;
                            response.payInListEx = new List<PayInListEx>();
                            response.payInListEx = db.Database.SqlQuery<PayInListEx>(
                                        "usp_getPayInListNew @BankType, @EmployeeType, @pageStart, @LotId",
                                        //new SqlParameter("PaymentType", "Exercise"),
                                        new SqlParameter("BankType", bt),
                                        new SqlParameter("EmployeeType", et),
                                        new SqlParameter("pageStart", request.PageStart),
                                        new SqlParameter("LotId", request.LotId)
                                        ).ToList();
                            foreach (var x in response.payInListEx) x.SrNo = counterex++;
                        }

                        return Ok(response);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1,2,3,4,5,6,7,8,9,10,11 })]
        [ActionName("ExerciseForm")]
        [HttpPost]
        public IHttpActionResult SaveEmployeeExercise([FromBody] EmployeeExercise_ employeeExercise)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                int exerciseID = employeeExercise.ExerciseID;
                EmployeeExerciseForm employee = new EmployeeExerciseForm();

                if (employeeExercise.ExerciseID != 0)
                {
                    employee = db.EmployeeExerciseForms.Where(x => x.ID == employeeExercise.ExerciseID).FirstOrDefault();
                }
                decimal MP = Convert.ToDecimal(getMarketPriceByDate());
                List<ValueForFMVR> lst = db.Database.SqlQuery<ValueForFMVR>("usp_getFMVByDate @date_", new SqlParameter("date_", employee.ExerciseDate ?? DateTime.Now)).ToList();
                if (lst != null)
                {
                    if (lst.Count > 0)
                    {
                        MP = lst[0].FMV ?? MP;
                    }
                }

                decimal taxper = Convert.ToDecimal(0.0);
                //double taxrate = 31.2;
                List<double> taxrates = db.Database.SqlQuery<double>("sp_getEmpTax @EmpId",
                     new SqlParameter("EmpId", employee.TokenNumber ?? employeeExercise.TokenNumber)).ToList();
                if (taxrates != null)
                {
                    if (taxrates.Count > 0)
                    {
                        taxper = Convert.ToDecimal(taxrates[0]);
                    }
                }




                //employee.PerquisiteTax = taxper;
                //employee.PerquisiteTax = employeeExercise.PerquisiteTax;

                employee.Approval = employeeExercise.Approval;
                //employee.SchemeID = employeeExercise.SchemeID;

                employee.ApplicationFormMode = employee.ApplicationFormMode;
                //employee.ModifiedDate = DateTime.Now;
                int created = getCreatedBy(employeeExercise.TokenNumber);
                //employee.ModifiedBy = created;
                employee.IsActive = true;

                //commented by Shannan 18/10/2019
                //int counter = 0;
                //int year = Convert.ToInt32(DateTime.Now.Year);
                //// employee.ExerciseNumber = employeeExercise.ExerciseID != 0 ? getExerciseNumber(employeeExercise.ExerciseID) : "EN" + "_" + number;
                //// Added exercise no as 2019000001 year wise 
                //var e = db.EmployeeExerciseForms.OrderByDescending(x => x.CreatedDate).FirstOrDefault().ExerciseNumber;
                //string er = e.ToString();
                //string e1 = er.Substring(er.Length - 10, 4);// for next year Exercise No
                //string ee = er.Substring(er.Length - 6, 6);

                //if (e1 == year.ToString())
                //{
                //    counter = Convert.ToInt32(ee);
                //}
                //else
                //{
                //    counter = 0;
                //}

                //string s = "";
                //if (counter < 1000000)
                //{
                //    counter++;
                //    s = counter.ToString().PadLeft(6, '0');
                //    employee.ExerciseNumber = employeeExercise.ExerciseID != 0 ? getExerciseNumber(employeeExercise.ExerciseID) : year + "" + s;
                //}
                //else
                //{
                //    s = counter++.ToString();
                //    employee.ExerciseNumber = employeeExercise.ExerciseID != 0 ? getExerciseNumber(employeeExercise.ExerciseID) : year + "" + s;
                //}
                //commented by Shannan 18/10/2019






                //shannan new logic
                ValueForFMVR responseFMV = new ValueForFMVR();









                decimal EmpIncome = Convert.ToDecimal(db.EmployeeMasters.Where(x => x.LoginID == employeeExercise.UserName).Select(x => x.EmpIncome).SingleOrDefault());

                //if ((income + EmpIncome) < 5000000)
                //{
                //    taxper = Convert.ToDecimal(31.2);
                //}
                //else if ((income + EmpIncome) > 5000000 && (income + EmpIncome) < 10000000)
                //{
                //    taxper = Convert.ToDecimal(34.32);
                //}
                //if ((income + EmpIncome) > 10000000)
                //{
                //    taxper = Convert.ToDecimal(35.88);
                //}


                //decimal exercisePrice = 0;
                employeeExercise.Action = "";
                if (employeeExercise.ExerciseID == 0)
                {
                    //exercisePrice = getExercisePrice(employeeExercise.SchemeID ?? 0);
                    //decimal BP = exercisePrice * employeeExercise.OptionsOpted ?? 0;
                    //decimal SP = employeeExercise.OptionsOpted * MP;
                    //decimal income = SP - BP;
                    //decimal PerquesiteTax = (income * taxper) / 100;

                    //employee.OfferedPrice = exercisePrice;

                    //shannan
                    // employee.PerquisiteTax = (income * taxper) / 100;
                    employee.PerquisiteTax = employeeExercise.PerquisiteTax;
                    employee.PerquisiteTaxPercent = taxper;
                    employee.ExerciseDate = DateTime.Now;
                    employee.CreatedBy = created;
                    employee.CreatedDate = DateTime.Now;
                    employee.InternetPaymentCharges = employeeExercise.InternetPaymentCharges;
                    employee.isOfferedPricePaid = employeeExercise.isOfferedPricePaid;
                    employee.isPerquisiteTaxPaid = employeeExercise.isPerquisiteTaxPaid;
                    employee.MarketPrice = MP;
                    employee.OptionsOpted = employeeExercise.OptionsOpted;
                    employee.TokenNumber = employeeExercise.TokenNumber;
                    List<string> exerciseNos = db.Database.SqlQuery<string>("usp_getExerciseNumber").ToList();
                    if (exerciseNos != null)
                    {
                        if (exerciseNos.Count > 0)
                        {
                            employee.ExerciseNumber = exerciseNos[0];
                            db.EmployeeExerciseForms.Add(employee);
                            db.SaveChanges();
                            exerciseID = employee.ID;
                        }
                    }


                }
                else
                {
                    employee.ExercisePaymentMethod = employeeExercise.ExercisePaymentMethod;
                    employee.PerquesitePaymentMethod = employeeExercise.PerquesitePaymentMethod;
                    employee.ModifiedBy = created;
                    employee.ModifiedDate = DateTime.Now;
                    employee.ID = exerciseID;
                    db.SaveChanges();

                }
                //db.SaveChanges();




                //int id = employee.ID-1;
                int id = employee.ID;
                int exer_id = 0;
                if (employeeExercise.ExerciseID != 0)
                {

                    var Data = db.Database.SqlQuery<getexerciseid>("Usp_Get_ExerciseID @ExerciseID",
                    new SqlParameter("@ExerciseID", id)).ToList();

                    if (Data == null || Data.Count == 0)
                    {
                        employeeExercise.Action = "Insert";
                    }
                    else
                    {
                        employeeExercise.Action = "Update";
                    }
                }


                // if (employee.ExercisePaymentMethod == "Cheque")
                if (employee.ExercisePaymentMethod == "Offline")
                {
                    //List<ExerciseChequePaymentLog> exercisechequepaymentlog = new List<ExerciseChequePaymentLog>();
                    if (employeeExercise.ExerciseChequePaymentLog != null)
                    {
                        foreach (ChequePaymentLog cpl in employeeExercise.ExerciseChequePaymentLog)
                        {
                            if (employeeExercise.Action == "Insert")
                            {
                                ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();
                                _cpl.IFSCCode = cpl.IFSCCode;
                                _cpl.InstrumentNumber = cpl.InstrumentNumber;
                                _cpl.IsActive = true;
                                _cpl.ModifiedBy = created;
                                _cpl.ModifiedDate = DateTime.Now;
                                _cpl.ExerciseID = id;
                                _cpl.Status = cpl.Status;
                                _cpl.ChequeDate = cpl.ChequeDate;
                                _cpl.CreatedBy = created;
                                _cpl.CreatedDate = DateTime.Now;
                                _cpl.BankName = cpl.BankName;
                                _cpl.Branch = cpl.Branch;
                                _cpl.AccountNo = cpl.AccountNumber;
                                _cpl.TypeAcc = cpl.TypeAcc;
                                _cpl.Mode = "Exercise";
                                _cpl.ChequeImage = cpl.ChequeImage;
                                _cpl.InstrumentType = cpl.InstrumentType;
                                _cpl.AmountInWords = cpl.AmountInWords;
                                _cpl.Amount = cpl.Amount;
                                //HDFC 10/08 Anuradha
                                _cpl.IsHDFC = cpl.IsHDFC;

                                db.ExerciseChequePaymentLogs.Add(_cpl);
                                db.SaveChanges();
                            }
                            else if (employeeExercise.Action == "Update")
                            {
                                foreach (ChequePaymentLog cpl1 in employeeExercise.ExerciseChequePaymentLog)
                                {
                                    ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();

                                    var paymentUpdate = db.Database.ExecuteSqlCommand(
                                          "usp_Update_PaymentMethod @IFSCCode,@InstrumentNumber,@IsActive ,@ModifiedBy,@ModifiedDate ,@ExerciseID ," +
                                          "@Status,@ChequeDate,@BankName,@Branch ,@AccountNo , @TypeAcc, @Mode, @ChequeImage, @InstrumentType, @AmountInWords, @Amount, @IsHDFC",
                                          new SqlParameter("IFSCCode", cpl1.IFSCCode ?? (object)DBNull.Value),
                                          new SqlParameter("InstrumentNumber", cpl1.InstrumentNumber ?? (object)DBNull.Value),
                                          new SqlParameter("IsActive", true),
                                          new SqlParameter("ModifiedBy", created),
                                          new SqlParameter("ModifiedDate", DateTime.Now),
                                          new SqlParameter("ExerciseID", id),
                                          new SqlParameter("Status", cpl1.Status ?? (object)DBNull.Value),
                                          new SqlParameter("ChequeDate", cpl1.ChequeDate),
                                          new SqlParameter("BankName", cpl1.BankName ?? (object)DBNull.Value),
                                          new SqlParameter("Branch", cpl1.Branch ?? (object)DBNull.Value),
                                          new SqlParameter("AccountNo", cpl1.AccountNumber ?? (object)DBNull.Value),
                                          new SqlParameter("TypeAcc", cpl1.TypeAcc ?? (object)DBNull.Value),
                                          new SqlParameter("Mode", cpl1.Mode ?? (object)DBNull.Value),
                                          new SqlParameter("ChequeImage", cpl1.ChequeImage ?? (object)DBNull.Value),
                                          new SqlParameter("InstrumentType", cpl1.InstrumentType ?? (object)DBNull.Value),
                                          new SqlParameter("AmountInWords", cpl1.AmountInWords ?? (object)DBNull.Value),
                                          new SqlParameter("Amount", cpl1.Amount ?? (object)DBNull.Value),
                                          new SqlParameter("IsHDFC", cpl1.IsHDFC)
                                            );
                                }
                            }
                        }
                    }

                }
                else if (employee.ExercisePaymentMethod == "Online")
                {

                    ExerciseOnlinePaymentLog exerciseOnlinePaymentLog = new ExerciseOnlinePaymentLog();
                    exerciseOnlinePaymentLog.BankName = employeeExercise.ExerciseOnlinePaymentLog.BankName;
                    exerciseOnlinePaymentLog.CreatedBy = created;
                    exerciseOnlinePaymentLog.CreatedDate = DateTime.Now;
                    exerciseOnlinePaymentLog.ExerciseID = id;
                    exerciseOnlinePaymentLog.IsActive = true;
                    exerciseOnlinePaymentLog.ModifiedBy = created;
                    exerciseOnlinePaymentLog.ModifiedDate = DateTime.Now;
                    exerciseOnlinePaymentLog.Status = employeeExercise.ExerciseOnlinePaymentLog.Status;
                    exerciseOnlinePaymentLog.StatusDate = employeeExercise.ExerciseOnlinePaymentLog.StatusDate;
                    exerciseOnlinePaymentLog.StatusMessage = employeeExercise.ExerciseOnlinePaymentLog.StatusMessage;
                    exerciseOnlinePaymentLog.TransactionRefNumber = employeeExercise.ExerciseOnlinePaymentLog.TransactionReferenceNumber;
                    exerciseOnlinePaymentLog.Mode = "Exercise";
                    db.ExerciseOnlinePaymentLogs.Add(exerciseOnlinePaymentLog);
                    db.SaveChanges();
                }
                //if (employee.PerquesitePaymentMethod == "Cheque")
                if (employee.PerquesitePaymentMethod == "Offline")

                {
                    if (employeeExercise.PerquisiteChequePaymentLog != null)
                    {
                        foreach (ChequePaymentLog cpl in employeeExercise.PerquisiteChequePaymentLog)
                        {
                            if (employeeExercise.Action == "Insert")
                            {
                                ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();
                                _cpl.IFSCCode = cpl.IFSCCode;
                                _cpl.InstrumentNumber = cpl.InstrumentNumber;
                                _cpl.IsActive = true;
                                _cpl.ModifiedBy = created;
                                _cpl.ModifiedDate = DateTime.Now;
                                _cpl.ExerciseID = id;
                                _cpl.Status = cpl.Status;
                                _cpl.ChequeDate = cpl.ChequeDate;
                                _cpl.CreatedBy = created;
                                _cpl.CreatedDate = DateTime.Now;
                                _cpl.BankName = cpl.BankName;
                                _cpl.Branch = cpl.Branch;
                                _cpl.AccountNo = cpl.AccountNumber;
                                _cpl.TypeAcc = cpl.TypeAcc;
                                _cpl.Mode = "Perquesite";
                                _cpl.ChequeImage = cpl.ChequeImage;
                                _cpl.InstrumentType = cpl.InstrumentType;
                                _cpl.AmountInWords = cpl.AmountInWords;
                                _cpl.Amount = cpl.Amount;

                                //HDFC 10/08 Anuradha
                                _cpl.IsHDFC = cpl.IsHDFC;

                                db.ExerciseChequePaymentLogs.Add(_cpl);
                                db.SaveChanges();
                            }
                            else if (employeeExercise.Action == "Update")
                            {
                                foreach (ChequePaymentLog cpl1 in employeeExercise.PerquisiteChequePaymentLog)
                                {
                                    ExerciseChequePaymentLog _cpl1 = new ExerciseChequePaymentLog();

                                    var paymentUpdate = db.Database.ExecuteSqlCommand(
                                         "usp_Update_PaymentMethod @IFSCCode,@InstrumentNumber,@IsActive ,@ModifiedBy,@ModifiedDate ,@ExerciseID ," +
                                         "@Status,@ChequeDate,@BankName,@Branch ,@AccountNo , @TypeAcc, @Mode, @ChequeImage, @InstrumentType, @AmountInWords, @Amount, @IsHDFC",
                                         new SqlParameter("IFSCCode", cpl1.IFSCCode ?? (object)DBNull.Value),
                                         new SqlParameter("InstrumentNumber", cpl1.InstrumentNumber ?? (object)DBNull.Value),
                                         new SqlParameter("IsActive", true),
                                         new SqlParameter("ModifiedBy", created),
                                         new SqlParameter("ModifiedDate", DateTime.Now),
                                         new SqlParameter("ExerciseID", id),
                                         new SqlParameter("Status", cpl1.Status ?? (object)DBNull.Value),
                                         new SqlParameter("ChequeDate", cpl1.ChequeDate),
                                         new SqlParameter("BankName", cpl1.BankName ?? (object)DBNull.Value),
                                         new SqlParameter("Branch", cpl1.Branch ?? (object)DBNull.Value),
                                         new SqlParameter("AccountNo", cpl1.AccountNumber ?? (object)DBNull.Value),
                                         new SqlParameter("TypeAcc", cpl1.TypeAcc ?? (object)DBNull.Value),
                                         new SqlParameter("Mode", cpl1.Mode ?? (object)DBNull.Value),
                                         new SqlParameter("ChequeImage", cpl1.ChequeImage ?? (object)DBNull.Value),
                                         new SqlParameter("InstrumentType", cpl1.InstrumentType ?? (object)DBNull.Value),
                                         new SqlParameter("AmountInWords", cpl1.AmountInWords ?? (object)DBNull.Value),
                                         new SqlParameter("Amount", cpl1.Amount ?? (object)DBNull.Value),
                                         new SqlParameter("IsHDFC", cpl1.IsHDFC)
                                           );
                                }
                            }
                        }
                    }
                }
                else if (employee.PerquesitePaymentMethod == "Online")
                {
                    ExerciseOnlinePaymentLog perOnlinePaymentLog = new ExerciseOnlinePaymentLog();
                    perOnlinePaymentLog.BankName = employeeExercise.onlinePaymentLog.BankName;
                    perOnlinePaymentLog.CreatedBy = created;
                    perOnlinePaymentLog.CreatedDate = DateTime.Now;
                    perOnlinePaymentLog.ExerciseID = id;
                    perOnlinePaymentLog.IsActive = true;
                    perOnlinePaymentLog.ModifiedBy = created;
                    perOnlinePaymentLog.ModifiedDate = DateTime.Now;
                    perOnlinePaymentLog.Status = employeeExercise.onlinePaymentLog.Status;
                    perOnlinePaymentLog.StatusDate = employeeExercise.onlinePaymentLog.StatusDate;
                    perOnlinePaymentLog.StatusMessage = employeeExercise.onlinePaymentLog.StatusMessage;
                    perOnlinePaymentLog.TransactionRefNumber = employeeExercise.onlinePaymentLog.TransactionReferenceNumber;
                    perOnlinePaymentLog.Mode = "Perquesite";
                    db.ExerciseOnlinePaymentLogs.Add(perOnlinePaymentLog);
                    db.SaveChanges();
                }

                //Insert Notification

                if (employeeExercise.Approval == "D")
                {
                    var empN = db.EmployeeMasters.Where(x => x.EmpID == employeeExercise.TokenNumber).SingleOrDefault();

                    var updatepay = db.Database.ExecuteSqlCommand(
                                 "Usp_Update_Exer_perq_Status @ExerciseID",
                                  new SqlParameter("ExerciseID", employeeExercise.ExerciseID)
                                   );


                    var message = " " + empN.EmpName + " has been submitted offline payment details for request number " + employee.ExerciseNumber + " !!";
                    //for employee to trust : { { Employee Name } } has been submitted offline payment details for request number { { Exercise Request Number} }              
                    notify(message, "D", DateTime.Now, 0, 3, false, false);

                }
                else if (employeeExercise.Approval == "C")
                {
                    db.Database.ExecuteSqlCommand(
                                                                  "Usp_CancelExercise @ExId",
                                                               new SqlParameter("ExId", employeeExercise.ExerciseID)
                                                                 );

                }

                //}
                //else
                //{
                //    EmployeeExerciseForm employee = db.EmployeeExerciseForms.Where(e => e.ID == employeeExercise.ExerciseID).FirstOrDefault();
                //    if (employee != null)
                //    {
                //        employee.InternetPaymentCharges = employeeExercise.InternetPaymentCharges;
                //        employee.isOfferedPricePaid = employeeExercise.isOfferedPricePaid;
                //        employee.isPerquisiteTaxPaid = employeeExercise.isPerquisiteTaxPaid;
                //        employee.MarketPrice = db.StockDatas.OrderByDescending(x => x.Id).Select(x => x.Close).FirstOrDefault();
                //        employee.OfferedPrice = employeeExercise.ExercisePrice;
                //        employee.OptionsOpted = employeeExercise.OptionsOpted;
                //        employee.ExercisePaymentMethod = employeeExercise.ExercisePaymentMethod;
                //        employee.PerquesitePaymentMethod = employeeExercise.PerquesitePaymentMethod;
                //        employee.PerquisiteTax = employeeExercise.PerquisiteTax;
                //        employee.Approval = employeeExercise.Approval;
                //        employee.SchemeID = employeeExercise.SchemeID;
                //        employee.TokenNumber = employeeExercise.TokenNumber;
                //        employee.ModifiedDate = DateTime.Now;

                //        decimal exercisePrice = db.SchemeMasters.Where(o => o.SchemeID == employeeExercise.SchemeID).FirstOrDefault().ExercisePrice.Value;

                //        decimal BP = exercisePrice * employeeExercise.OptionsOpted;
                //        decimal MP = db.StockDatas.OrderByDescending(x => x.Date).Select(x => x.Close).FirstOrDefault();

                //        decimal SP = employeeExercise.OptionsOpted * MP;
                //        decimal income = SP - BP;
                //        decimal taxper = Convert.ToDecimal(0.0);
                //        if (income < 5000000)
                //        {
                //            taxper = Convert.ToDecimal(31.2);
                //        }
                //        else if (income > 5000000 && income < 10000000)
                //        {
                //            taxper = Convert.ToDecimal(34.32);
                //        }
                //        if (income > 10000000)
                //        {
                //            taxper = Convert.ToDecimal(35.88);
                //        }
                //        decimal PerquesiteTax = (income * taxper) / 100;

                //        employee.OfferedPrice = exercisePrice;
                //        employee.PerquisiteTax = PerquesiteTax;


                //        int created = db.EmployeeMasters.Where(o => o.EmpID == employeeExercise.TokenNumber).Select(x => x.Id).FirstOrDefault();
                //        employee.ModifiedBy = created;
                //        employee.IsActive = true;
                //        string number = DateTime.Now.ToString("ddMMyyyyhhMMss");
                //        employee.ExerciseNumber = "EN" + "_" + number;
                //        if (employee.Approval == "R")
                //        {
                //            employee.ExerciseDate = DateTime.Now;
                //        }
                //        if (employeeExercise.Approval == "P")
                //        {
                //            employeeExercise.Remarks = "Pending with Trust";
                //        }

                //        employee.ModifiedBy = created;
                //        employee.ModifiedDate = DateTime.Now;
                //        exerciseID = employee.ID;
                //        db.SaveChanges();
                //    }
                //}

                ExerciseNowResponse res = new ExerciseNowResponse();
                res.ExerciseID = exerciseID;
                res.ExerciseNumber = employee.ExerciseNumber;
                //res.OfferedPrice = exercisePrice;
                res.Message = "Record saved successfully";
                return Ok(res);
            }

        }

        //[ActionName("SubmitExerciseForm")]
        //[HttpPost]
        //public IHttpActionResult SubmitEmployeeExercise([FromBody]EmployeeExerciseNew employeeExercise)
        //{

        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        bool filevalidity = true;
        //        if (employeeExercise.PerquisiteChequePaymentLog != null)
        //        {
        //            if (employeeExercise.PerquisiteChequePaymentLog[0].ChequeImage != null)
        //            {
        //                if (employeeExercise.PerquisiteChequePaymentLog[0].ChequeImage != "")
        //                {
        //                    byte[] bytes = Convert.FromBase64String(employeeExercise.PerquisiteChequePaymentLog[0].ChequeImage);
        //                    string hex = BitConverter.ToString(bytes);
        //                    string magicCheck = hex.Substring(0, 35);

        //                    if (magicCheck == "FF-D8-FF-E0-00-10-4A-46-49-46-00-01" || magicCheck.Substring(0, 14) == "25-50-44-46-2D" || magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" || magicCheck.Substring(0, 14) == "25-50-44-46-2d" || magicCheck.Substring(0, 11) == "FF-D8-FF-DB" || magicCheck.Substring(0, 11) == "FF-D8-FF-EE" || magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
        //                    {
        //                        filevalidity = true;
        //                    }
        //                    else
        //                    {
        //                        filevalidity = false;
        //                    }
        //                }
        //            }
        //        }

        //        if (filevalidity)
        //        {
        //            if (employeeExercise.ExerciseChequePaymentLog != null)
        //            {
        //                if (employeeExercise.ExerciseChequePaymentLog[0].ChequeImage != null)
        //                {
        //                    if (employeeExercise.ExerciseChequePaymentLog[0].ChequeImage != "")
        //                    {
        //                        byte[] bytes = Convert.FromBase64String(employeeExercise.ExerciseChequePaymentLog[0].ChequeImage);
        //                        string hex = BitConverter.ToString(bytes);
        //                        string magicCheck = hex.Substring(0, 35);

        //                        if (magicCheck == "FF-D8-FF-E0-00-10-4A-46-49-46-00-01" || magicCheck.Substring(0, 14) == "25-50-44-46-2D" || magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" || magicCheck.Substring(0, 14) == "25-50-44-46-2d" || magicCheck.Substring(0, 11) == "FF-D8-FF-DB" || magicCheck.Substring(0, 11) == "FF-D8-FF-EE" || magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
        //                        {
        //                            filevalidity = true;
        //                        }
        //                        else
        //                        {

        //                            filevalidity = false;
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        if (!filevalidity)
        //        {
        //            return BadRequest("Invalid File Type");
        //        }
        //        else
        //        {

        //            decimal TPerquisiteTax = Convert.ToDecimal(0.0);
        //            decimal TExeriseAmount = Convert.ToDecimal(0.0);
        //            decimal taxper = Convert.ToDecimal(0.0);
        //            int exerciseID = employeeExercise.ExerciseID;



        //            List<double> taxrates = db.Database.SqlQuery<double>("sp_getEmpTax @EmpId",
        //                 new SqlParameter("EmpId", employeeExercise.TokenNumber)).ToList();
        //            if (taxrates != null)
        //            {
        //                if (taxrates.Count > 0)
        //                {
        //                    taxper = Convert.ToDecimal(taxrates[0]);
        //                }
        //            }
        //            EmployeeExerciseForm employee = new EmployeeExerciseForm();

        //            if (employeeExercise.ExerciseID != 0)
        //            {
        //                employee = db.EmployeeExerciseForms.Where(x => x.ID == employeeExercise.ExerciseID).FirstOrDefault();
        //            }
        //            decimal MP = Convert.ToDecimal(getMarketPriceByDate());
        //            List<ValueForFMVR> lst = db.Database.SqlQuery<ValueForFMVR>("usp_getFMVByDate @date_", new SqlParameter("date_", employee.ExerciseDate ?? DateTime.UtcNow.AddMinutes(330))).ToList();
        //            if (lst != null)
        //            {
        //                if (lst.Count > 0)
        //                {
        //                    MP = lst[0].FMV ?? MP;
        //                }
        //            }
        //            //foreach (SchemeItem item in employeeExercise.Schemes)
        //            //{
        //            //    decimal IExercisePrice = item.ExercisePrice ?? getExercisePrice(item.SchemeId);
        //            //    decimal ISP = item.OptionsOpted * MP;
        //            //    decimal IBP = IExercisePrice * item.OptionsOpted;
        //            //    decimal IIncome = ISP - IBP;
        //            //    item.PerquisiteTax = (IIncome * taxper) / 100;
        //            //    //TPerquisiteTax += item.PerquisiteTax;
        //            //    //TExeriseAmount += item.ExerciseAmount;
        //            //}

        //            //decimal exercisePrice = getExercisePrice(employeeExercise.SchemeID);

        //            employee.Approval = employeeExercise.Approval;
        //            //employee.SchemeID = employeeExercise.SchemeID;

        //            employee.ApplicationFormMode = employee.ApplicationFormMode;
        //            //employee.ModifiedDate = DateTime.Now;
        //            int created = getCreatedBy(employeeExercise.TokenNumber);
        //            //employee.ModifiedBy = created;
        //            employee.IsActive = true;


        //            //employee.ExerciseAmount = TExeriseAmount;
        //            //employee.PerquisiteTax = TPerquisiteTax;

        //            //shannan new logic
        //            ValueForFMVR responseFMV = new ValueForFMVR();

        //            decimal EmpIncome = Convert.ToDecimal(db.EmployeeMasters.Where(x => x.LoginID == employeeExercise.UserName).Select(x => x.EmpIncome).SingleOrDefault());


        //            //decimal PerquesiteTax = (income * taxper) / 100;

        //            //employee.OfferedPrice = exercisePrice;

        //            //shannan
        //            // employee.PerquisiteTax = PerquesiteTax;
        //            //employee.PerquisiteTax = PerquesiteTax;
        //            employeeExercise.Action = "";
        //            DateTime currentDateTime = DateTime.UtcNow.AddMinutes(330);
        //            List<int> result;
        //            ExerciseNowResponse res = new ExerciseNowResponse();
        //            if (employeeExercise.ExerciseID == 0)
        //            {
        //                List<string> exerciseNos = db.Database.SqlQuery<string>("usp_getExerciseNumber").ToList();
        //                if (exerciseNos != null)
        //                {
        //                    if (exerciseNos.Count > 0)
        //                    {
        //                        employee.PerquisiteTax = employeeExercise.PerquisiteTax;
        //                        employee.PerquisiteTaxPercent = taxper;
        //                        if (employeeExercise.Approval == "Q" || employeeExercise.Approval == "I")
        //                        {

        //                            List<bool> ExerciseDateExists = db.Database.SqlQuery<bool>("usp_checkExerciseDateExists @ExerciseId",
        //                             new SqlParameter("ExerciseId", exerciseID)
        //                             ).ToList();
        //                            if (ExerciseDateExists != null)
        //                            {
        //                                if (ExerciseDateExists.Count > 0)
        //                                {
        //                                    if (!ExerciseDateExists[0])
        //                                    {
        //                                        employee.ExerciseDate = currentDateTime;
        //                                    }
        //                                }
        //                            }

        //                        }
        //                        employee.CreatedBy = created;
        //                        employee.CreatedDate = currentDateTime;
        //                        employee.InternetPaymentCharges = employeeExercise.InternetPaymentCharges;
        //                        employee.isOfferedPricePaid = employeeExercise.isOfferedPricePaid;
        //                        employee.isPerquisiteTaxPaid = employeeExercise.isPerquisiteTaxPaid;
        //                        employee.MarketPrice = MP;
        //                        employee.TokenNumber = employeeExercise.TokenNumber;
        //                        employee.ExerciseAmount = employeeExercise.ExerciseAmount;
        //                        employee.PerquisiteTax = employeeExercise.PerquisiteTax;
        //                        employee.ExerciseNumber = exerciseNos[0];
        //                        db.EmployeeExerciseForms.Add(employee);
        //                        db.SaveChanges();
        //                        exerciseID = employee.ID;
        //                        foreach (Models.SchemeItem item in employeeExercise.Schemes)
        //                        {
        //                            result = db.Database.SqlQuery<int>("usp_InsertExerciseItem @TokenNumber, @SchemeId, @ExerciseDate, @ExerciseItemId, @ExerciseId, @ExerciseOptions, @PerquisiteTax, @ExerciseAmount, @ExercisePrice",
        //                                new SqlParameter("TokenNumber", employeeExercise.TokenNumber),
        //                                new SqlParameter("SchemeId", item.SchemeId),
        //                                new SqlParameter("ExerciseDate", currentDateTime),
        //                                //new SqlParameter("ExerciseDate", TimeZoneInfo.ConvertTimeFromUtc(DateTime.Now,TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"))),
        //                                new SqlParameter("ExerciseItemId", DBNull.Value),
        //                                new SqlParameter("ExerciseId", exerciseID),
        //                                new SqlParameter("ExerciseOptions", item.OptionsOpted),
        //                                new SqlParameter("PerquisiteTax", item.PerquisiteTax),
        //                                new SqlParameter("ExerciseAmount", item.ExerciseAmount),
        //                                new SqlParameter("ExercisePrice", item.ExercisePrice)
        //                                ).ToList();
        //                            if (result != null)
        //                            {
        //                                if (result.Count > 0)
        //                                {
        //                                    if (result[0] == 8 || result[0] == 9)
        //                                    {
        //                                        res.Message = "Scheme not alloted or insuffcient options to exercise";
        //                                        return Ok(res);
        //                                    }
        //                                }
        //                            }
        //                            if (employee.Approval == "I" || employee.Approval == "Q")
        //                            {
        //                                db.Database.ExecuteSqlCommand(
        //                                   "usp_ActivateExerciseItems @ExerciseId",
        //                                               new SqlParameter("ExerciseId", exerciseID)
        //                                               );
        //                            }
        //                        }
        //                    }
        //                }


        //            }

        //            else
        //            {
        //                if (employeeExercise.Approval == "Q" || employeeExercise.Approval == "I")
        //                {

        //                    List<bool> ExerciseDateExists = db.Database.SqlQuery<bool>("usp_checkExerciseDateExists @ExerciseId",
        //                     new SqlParameter("ExerciseId", exerciseID)
        //                     ).ToList();
        //                    if (ExerciseDateExists != null)
        //                    {
        //                        if (ExerciseDateExists.Count > 0)
        //                        {
        //                            if (!ExerciseDateExists[0])
        //                            {
        //                                employee.ExerciseDate = currentDateTime;
        //                            }
        //                        }
        //                    }

        //                }
        //                if (employeeExercise.Approval.Trim() == "D")
        //                {
        //                    employee.ExercisePaymentMethod = employeeExercise.ExercisePaymentMethod;
        //                    employee.PerquesitePaymentMethod = employeeExercise.PerquesitePaymentMethod;
        //                }
        //                else
        //                {
        //                    List<PaymentMode> pm = db.Database.SqlQuery<PaymentMode>("usp_getPaymentModes @ExerciseId",
        //                     new SqlParameter("ExerciseId", exerciseID)
        //                     ).ToList();
        //                    if (pm != null)
        //                    {
        //                        if (pm.Count > 0)
        //                        {
        //                            employee.ExercisePaymentMethod = pm[0].ExercisePaymentMethod;
        //                            employee.PerquesitePaymentMethod = pm[0].PerquesitePaymentMethod;
        //                        }
        //                    }
        //                }
        //                employee.ModifiedBy = created;
        //                employee.ModifiedDate = currentDateTime;
        //                employee.ID = exerciseID;
        //                db.SaveChanges();
        //                db.Database.ExecuteSqlCommand(
        //                                               "usp_ActivateExerciseItems @ExerciseId",
        //                                               new SqlParameter("ExerciseId", exerciseID)
        //                                               );

        //                //                    foreach (SchemeItem item in employeeExercise.Schemes)
        //                //                    {
        //                //                        result = db.Database.SqlQuery<int>("usp_InsertExerciseItem @TokenNumber, @SchemeId, @ExerciseDate, @ExerciseItemId, @ExerciseId, @ExerciseOptions, @PerquisiteTax, @ExerciseAmount, @ExercisePrice",
        //                //                            new SqlParameter("TokenNumber", employeeExercise.TokenNumber),
        //                //                            new SqlParameter("SchemeId", item.SchemeId),
        //                //                            new SqlParameter("ExerciseDate", TimeZoneInfo.ConvertTimeFromUtc(DateTime.Now,
        //                //TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"))),
        //                //                            new SqlParameter("ExerciseItemId", item.ExerciseItemId),
        //                //                            new SqlParameter("ExerciseId", exerciseID),
        //                //                            new SqlParameter("ExerciseOptions", item.OptionsOpted),
        //                //                            new SqlParameter("PerquisiteTax", item.PerquisiteTax),
        //                //                            new SqlParameter("ExerciseAmount", item.ExerciseAmount),
        //                //                            new SqlParameter("ExercisePrice", item.ExercisePrice)
        //                //                            ).ToList();
        //                //                        if (employee.Approval == "I" || employee.Approval == "Q")
        //                //                        {
        //                //                            db.Database.ExecuteSqlCommand(
        //                //                               "usp_ActivateExerciseItem @ExerciseItemId",
        //                //                               new SqlParameter("ExerciseItemId", item.ExerciseItemId)
        //                //                               );
        //                //                        }
        //                //                    }
        //            }



        //            int id = employee.ID;
        //            int exer_id = 0;
        //            if (employeeExercise.ExerciseID != 0)
        //            {

        //                var Data = db.Database.SqlQuery<getexerciseid>("Usp_Get_ExerciseID @ExerciseID",
        //                new SqlParameter("@ExerciseID", id)).ToList();

        //                if (Data == null || Data.Count == 0)
        //                {
        //                    employeeExercise.Action = "Insert";
        //                }
        //                else
        //                {
        //                    employeeExercise.Action = "Update";
        //                }
        //            }


        //            // if (employee.ExercisePaymentMethod == "Cheque")
        //            if (employee.ExercisePaymentMethod == "Offline")
        //            {
        //                //List<ExerciseChequePaymentLog> exercisechequepaymentlog = new List<ExerciseChequePaymentLog>();
        //                if (employeeExercise.ExerciseChequePaymentLog != null)
        //                {
        //                    foreach (ChequePaymentLog cpl in employeeExercise.ExerciseChequePaymentLog)
        //                    {
        //                        if (employeeExercise.Action == "Insert")
        //                        {
        //                            ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();
        //                            _cpl.IFSCCode = cpl.IFSCCode;
        //                            _cpl.InstrumentNumber = cpl.InstrumentNumber;
        //                            _cpl.IsActive = true;
        //                            _cpl.ModifiedBy = created;
        //                            _cpl.ModifiedDate = DateTime.Now;
        //                            _cpl.ExerciseID = id;
        //                            _cpl.Status = cpl.Status;
        //                            _cpl.ChequeDate = cpl.ChequeDate;
        //                            _cpl.CreatedBy = created;
        //                            _cpl.CreatedDate = DateTime.Now;
        //                            _cpl.BankName = cpl.BankName;
        //                            _cpl.Branch = cpl.Branch;
        //                            _cpl.AccountNo = cpl.AccountNumber;
        //                            _cpl.TypeAcc = cpl.TypeAcc;
        //                            _cpl.Mode = "Exercise";
        //                            _cpl.ChequeImage = cpl.ChequeImage;
        //                            _cpl.InstrumentType = cpl.InstrumentType;
        //                            _cpl.AmountInWords = cpl.AmountInWords;
        //                            _cpl.Amount = cpl.Amount;
        //                            //HDFC 10/08 Anuradha
        //                            _cpl.IsHDFC = cpl.IsHDFC;

        //                            db.ExerciseChequePaymentLogs.Add(_cpl);
        //                            db.SaveChanges();
        //                        }
        //                        else if (employeeExercise.Action == "Update")
        //                        {
        //                            foreach (ChequePaymentLog cpl1 in employeeExercise.ExerciseChequePaymentLog)
        //                            {
        //                                ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();

        //                                var paymentUpdate = db.Database.ExecuteSqlCommand(
        //                                      "usp_Update_PaymentMethod @IFSCCode,@InstrumentNumber,@IsActive ,@ModifiedBy,@ModifiedDate ,@ExerciseID ," +
        //                                      "@Status,@ChequeDate,@BankName,@Branch ,@AccountNo , @TypeAcc, @Mode, @ChequeImage, @InstrumentType, @AmountInWords, @Amount, @IsHDFC",
        //                                      new SqlParameter("IFSCCode", cpl1.IFSCCode ?? (object)DBNull.Value),
        //                                      new SqlParameter("InstrumentNumber", cpl1.InstrumentNumber ?? (object)DBNull.Value),
        //                                      new SqlParameter("IsActive", true),
        //                                      new SqlParameter("ModifiedBy", created),
        //                                      new SqlParameter("ModifiedDate", DateTime.Now),
        //                                      new SqlParameter("ExerciseID", id),
        //                                      new SqlParameter("Status", cpl1.Status ?? (object)DBNull.Value),
        //                                      new SqlParameter("ChequeDate", cpl1.ChequeDate),
        //                                      new SqlParameter("BankName", cpl1.BankName ?? (object)DBNull.Value),
        //                                      new SqlParameter("Branch", cpl1.Branch ?? (object)DBNull.Value),
        //                                      new SqlParameter("AccountNo", cpl1.AccountNumber ?? (object)DBNull.Value),
        //                                      new SqlParameter("TypeAcc", cpl1.TypeAcc ?? (object)DBNull.Value),
        //                                      new SqlParameter("Mode", cpl1.Mode ?? (object)DBNull.Value),
        //                                      new SqlParameter("ChequeImage", cpl1.ChequeImage ?? (object)DBNull.Value),
        //                                      new SqlParameter("InstrumentType", cpl1.InstrumentType ?? (object)DBNull.Value),
        //                                      new SqlParameter("AmountInWords", cpl1.AmountInWords ?? (object)DBNull.Value),
        //                                      new SqlParameter("Amount", cpl1.Amount ?? (object)DBNull.Value),
        //                                      new SqlParameter("IsHDFC", cpl1.IsHDFC)
        //                                        );
        //                            }
        //                        }
        //                    }
        //                }

        //            }
        //            else if (employee.ExercisePaymentMethod == "Online")
        //            {

        //                ExerciseOnlinePaymentLog exerciseOnlinePaymentLog = new ExerciseOnlinePaymentLog();
        //                exerciseOnlinePaymentLog.BankName = employeeExercise.ExerciseOnlinePaymentLog.BankName;
        //                exerciseOnlinePaymentLog.CreatedBy = created;
        //                exerciseOnlinePaymentLog.CreatedDate = DateTime.Now;
        //                exerciseOnlinePaymentLog.ExerciseID = id;
        //                exerciseOnlinePaymentLog.IsActive = true;
        //                exerciseOnlinePaymentLog.ModifiedBy = created;
        //                exerciseOnlinePaymentLog.ModifiedDate = DateTime.Now;
        //                exerciseOnlinePaymentLog.Status = employeeExercise.ExerciseOnlinePaymentLog.Status;
        //                exerciseOnlinePaymentLog.StatusDate = employeeExercise.ExerciseOnlinePaymentLog.StatusDate;
        //                exerciseOnlinePaymentLog.StatusMessage = employeeExercise.ExerciseOnlinePaymentLog.StatusMessage;
        //                exerciseOnlinePaymentLog.TransactionRefNumber = employeeExercise.ExerciseOnlinePaymentLog.TransactionReferenceNumber;
        //                exerciseOnlinePaymentLog.Mode = "Exercise";
        //                db.ExerciseOnlinePaymentLogs.Add(exerciseOnlinePaymentLog);
        //                db.SaveChanges();
        //            }
        //            //if (employee.PerquesitePaymentMethod == "Cheque")
        //            if (employee.PerquesitePaymentMethod == "Offline")

        //            {
        //                if (employeeExercise.PerquisiteChequePaymentLog != null)
        //                {
        //                    foreach (ChequePaymentLog cpl in employeeExercise.PerquisiteChequePaymentLog)
        //                    {
        //                        if (employeeExercise.Action == "Insert")
        //                        {
        //                            ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();
        //                            _cpl.IFSCCode = cpl.IFSCCode;
        //                            _cpl.InstrumentNumber = cpl.InstrumentNumber;
        //                            _cpl.IsActive = true;
        //                            _cpl.ModifiedBy = created;
        //                            _cpl.ModifiedDate = DateTime.Now;
        //                            _cpl.ExerciseID = id;
        //                            _cpl.Status = cpl.Status;
        //                            _cpl.ChequeDate = cpl.ChequeDate;
        //                            _cpl.CreatedBy = created;
        //                            _cpl.CreatedDate = DateTime.Now;
        //                            _cpl.BankName = cpl.BankName;
        //                            _cpl.Branch = cpl.Branch;
        //                            _cpl.AccountNo = cpl.AccountNumber;
        //                            _cpl.TypeAcc = cpl.TypeAcc;
        //                            _cpl.Mode = "Perquesite";
        //                            _cpl.ChequeImage = cpl.ChequeImage;
        //                            _cpl.InstrumentType = cpl.InstrumentType;
        //                            _cpl.AmountInWords = cpl.AmountInWords;
        //                            _cpl.Amount = cpl.Amount;

        //                            //HDFC 10/08 Anuradha
        //                            _cpl.IsHDFC = cpl.IsHDFC;

        //                            db.ExerciseChequePaymentLogs.Add(_cpl);
        //                            db.SaveChanges();
        //                        }
        //                        else if (employeeExercise.Action == "Update")
        //                        {
        //                            foreach (ChequePaymentLog cpl1 in employeeExercise.PerquisiteChequePaymentLog)
        //                            {
        //                                ExerciseChequePaymentLog _cpl1 = new ExerciseChequePaymentLog();

        //                                var paymentUpdate = db.Database.ExecuteSqlCommand(
        //                                     "usp_Update_PaymentMethod @IFSCCode,@InstrumentNumber,@IsActive ,@ModifiedBy,@ModifiedDate ,@ExerciseID ," +
        //                                     "@Status,@ChequeDate,@BankName,@Branch ,@AccountNo , @TypeAcc, @Mode, @ChequeImage, @InstrumentType, @AmountInWords, @Amount, @IsHDFC",
        //                                     new SqlParameter("IFSCCode", cpl1.IFSCCode ?? (object)DBNull.Value),
        //                                     new SqlParameter("InstrumentNumber", cpl1.InstrumentNumber ?? (object)DBNull.Value),
        //                                     new SqlParameter("IsActive", true),
        //                                     new SqlParameter("ModifiedBy", created),
        //                                     new SqlParameter("ModifiedDate", DateTime.Now),
        //                                     new SqlParameter("ExerciseID", id),
        //                                     new SqlParameter("Status", cpl1.Status ?? (object)DBNull.Value),
        //                                     new SqlParameter("ChequeDate", cpl1.ChequeDate),
        //                                     new SqlParameter("BankName", cpl1.BankName ?? (object)DBNull.Value),
        //                                     new SqlParameter("Branch", cpl1.Branch ?? (object)DBNull.Value),
        //                                     new SqlParameter("AccountNo", cpl1.AccountNumber ?? (object)DBNull.Value),
        //                                     new SqlParameter("TypeAcc", cpl1.TypeAcc ?? (object)DBNull.Value),
        //                                     new SqlParameter("Mode", cpl1.Mode ?? (object)DBNull.Value),
        //                                     new SqlParameter("ChequeImage", cpl1.ChequeImage ?? (object)DBNull.Value),
        //                                     new SqlParameter("InstrumentType", cpl1.InstrumentType ?? (object)DBNull.Value),
        //                                     new SqlParameter("AmountInWords", cpl1.AmountInWords ?? (object)DBNull.Value),
        //                                     new SqlParameter("Amount", cpl1.Amount ?? (object)DBNull.Value),
        //                                     new SqlParameter("IsHDFC", cpl1.IsHDFC)
        //                                       );
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            else if (employee.PerquesitePaymentMethod == "Online")
        //            {
        //                ExerciseOnlinePaymentLog perOnlinePaymentLog = new ExerciseOnlinePaymentLog();
        //                perOnlinePaymentLog.BankName = employeeExercise.onlinePaymentLog.BankName;
        //                perOnlinePaymentLog.CreatedBy = created;
        //                perOnlinePaymentLog.CreatedDate = DateTime.Now;
        //                perOnlinePaymentLog.ExerciseID = id;
        //                perOnlinePaymentLog.IsActive = true;
        //                perOnlinePaymentLog.ModifiedBy = created;
        //                perOnlinePaymentLog.ModifiedDate = DateTime.Now;
        //                perOnlinePaymentLog.Status = employeeExercise.onlinePaymentLog.Status;
        //                perOnlinePaymentLog.StatusDate = employeeExercise.onlinePaymentLog.StatusDate;
        //                perOnlinePaymentLog.StatusMessage = employeeExercise.onlinePaymentLog.StatusMessage;
        //                perOnlinePaymentLog.TransactionRefNumber = employeeExercise.onlinePaymentLog.TransactionReferenceNumber;
        //                perOnlinePaymentLog.Mode = "Perquesite";
        //                db.ExerciseOnlinePaymentLogs.Add(perOnlinePaymentLog);
        //                db.SaveChanges();
        //            }

        //            //Insert Notification

        //            if (employeeExercise.Approval == "D")
        //            {
        //                var empN = db.EmployeeMasters.Where(x => x.EmpID == employeeExercise.TokenNumber).SingleOrDefault();

        //                var updatepay = db.Database.ExecuteSqlCommand(
        //                             "Usp_Update_Exer_perq_Status @ExerciseID",
        //                              new SqlParameter("ExerciseID", employeeExercise.ExerciseID)
        //                               );


        //                var message = " " + empN.EmpName + " has been submitted offline payment details for request number " + employee.ExerciseNumber + " !!";

        //                notify(message, "D", DateTime.Now, 0, 3, false, false);

        //            }




        //            res.ExerciseID = exerciseID;
        //            res.ExerciseNumber = employee.ExerciseNumber;
        //            //res.OfferedPrice = exercisePrice;
        //            res.Message = "Record saved successfully";
        //            return Ok(res);
        //        }
        //    }

        //}

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("SubmitExerciseForm")]
        [HttpPost]
        public IHttpActionResult SubmitEmployeeExercise([FromBody] EmployeeExerciseNew employeeExercise)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    decimal TPerquisiteTax = Convert.ToDecimal(0.0);
                    decimal TExeriseAmount = Convert.ToDecimal(0.0);
                    double taxraw = 0;
                    decimal taxper = Convert.ToDecimal(0.0);
                    int exerciseID = employeeExercise.ExerciseID;

                    if (employeeExercise.Schemes != null)
                    {
                        TPerquisiteTax = employeeExercise.Schemes.Sum(x => x.PerquisiteValue) ?? 0;
                        NewTaxRate newtaxrate = db.Database.SqlQuery<NewTaxRate>("sp_getEmpTaxNew @EmpId, @PV",
                                 new SqlParameter("EmpId", employeeExercise.TokenNumber),
                                 new SqlParameter("PV", TPerquisiteTax)
                                 ).FirstOrDefault();
                        if (newtaxrate != null)
                        {
                            taxraw = newtaxrate.TaxRate ?? 31.2;
                        }
                        taxper = Convert.ToDecimal(taxraw);
                    }
                    else
                    {
                        decimal? extax = db.Database.SqlQuery<decimal?>("usp_GetExTaxRate @ExId",
                                 new SqlParameter("ExId", exerciseID)
                                 ).FirstOrDefault();
                        taxper = extax ?? Convert.ToDecimal(31.2);
                    }



                    //List<double> taxrates = db.Database.SqlQuery<double>("sp_getEmpTax @EmpId",
                    // new SqlParameter("EmpId", employeeExercise.TokenNumber)).ToList();
                    //if (taxrates != null)
                    //{
                    //    if (taxrates.Count > 0)
                    //    {
                    //        taxper = Convert.ToDecimal(taxrates[0]);
                    //    }
                    //}
                    EmployeeExerciseForm employee = new EmployeeExerciseForm();

                    if (employeeExercise.ExerciseID != 0)
                    {
                        employee = db.EmployeeExerciseForms.Where(x => x.ID == employeeExercise.ExerciseID).FirstOrDefault();
                        if (employee.Approval.Trim() == "S")
                        {
                            if (!db.Database.SqlQuery<bool>("usp_checkSavedExercise @ExNo", new SqlParameter("ExNo", employee.ExerciseNumber)).FirstOrDefault())
                            {
                                ExerciseNowResponse ress = new ExerciseNowResponse();
                                ress.Message = "Scheme not alloted or insuffcient options to exercise";
                                return Ok(ress);
                            }
                        }

                    }


                    decimal MP = Convert.ToDecimal(getMarketPriceByDate());
                    List<ValueForFMVR> lst = db.Database.SqlQuery<ValueForFMVR>("usp_getFMVByDate @date_", new SqlParameter("date_", employee.ExerciseDate ?? DateTime.UtcNow.AddMinutes(330))).ToList();
                    if (lst != null)
                    {
                        if (lst.Count > 0)
                        {
                            MP = lst[0].FMV ?? MP;
                        }
                    }

                    employee.Approval = employeeExercise.Approval;

                    employee.ApplicationFormMode = employee.ApplicationFormMode;
                    int created = getCreatedBy(employeeExercise.TokenNumber);
                    employee.IsActive = true;


                    //shannan new logic
                    ValueForFMVR responseFMV = new ValueForFMVR();

                    decimal EmpIncome = Convert.ToDecimal(db.EmployeeMasters.Where(x => x.LoginID == employeeExercise.UserName).Select(x => x.EmpIncome).SingleOrDefault());


                    employeeExercise.Action = "";
                    DateTime currentDateTime = DateTime.UtcNow.AddMinutes(330);
                    List<int> result;
                    ExerciseNowResponse res = new ExerciseNowResponse();
                    if (employeeExercise.ExerciseID == 0)
                    {
                        List<string> exerciseNos = db.Database.SqlQuery<string>("usp_getExerciseNumber").ToList();
                        if (exerciseNos != null)
                        {
                            if (exerciseNos.Count > 0)
                            {
                                employee.PerquisiteTax = employeeExercise.PerquisiteTax;
                                employee.PerquisiteTaxPercent = taxper;
                                if (employeeExercise.Approval == "Q" || employeeExercise.Approval == "I" || employeeExercise.Approval == "S")
                                {

                                    List<bool> ExerciseDateExists = db.Database.SqlQuery<bool>("usp_checkExerciseDateExists @ExerciseId",
                                     new SqlParameter("ExerciseId", exerciseID)
                                     ).ToList();
                                    if (ExerciseDateExists != null)
                                    {
                                        if (ExerciseDateExists.Count > 0)
                                        {
                                            if (!ExerciseDateExists[0])
                                            {
                                                employee.ExerciseDate = currentDateTime;
                                            }
                                        }
                                    }

                                }
                                employee.CreatedBy = created;
                                employee.CreatedDate = currentDateTime;
                                employee.InternetPaymentCharges = employeeExercise.InternetPaymentCharges;
                                employee.isOfferedPricePaid = employeeExercise.isOfferedPricePaid;
                                employee.isPerquisiteTaxPaid = employeeExercise.isPerquisiteTaxPaid;
                                employee.MarketPrice = MP;
                                employee.TokenNumber = employeeExercise.TokenNumber;
                                employee.ExerciseAmount = employeeExercise.ExerciseAmount;
                                employee.PerquisiteTax = employeeExercise.PerquisiteTax;
                                employee.ExerciseNumber = exerciseNos[0];

                                //new check for duplication of exercise number
                                ExerciseTransactionResponse etr = db.Database.SqlQuery<ExerciseTransactionResponse>("usp_CreateExerciseTransaction @TokenNumber,@Approval,@ApplicationFormMode,@PerquisiteTax,@PerquisiteTaxPercent,@ExerciseDate,@CreatedBy,@CreatedDate,@InternetPaymentCharges,@isOfferedPricePaid,@isPerquisiteTaxPaid,@MarketPrice,@OptionsOpted,@ExerciseNumber, @ExerciseAmount",
                                new SqlParameter("TokenNumber", employee.TokenNumber),
                                new SqlParameter("Approval", employee.Approval),
                                new SqlParameter("ApplicationFormMode", employee.ApplicationFormMode),
                                new SqlParameter("PerquisiteTax", employee.PerquisiteTax),
                                new SqlParameter("PerquisiteTaxPercent", employee.PerquisiteTaxPercent),
                                new SqlParameter("ExerciseDate", employee.ExerciseDate),
                                new SqlParameter("CreatedBy", employee.CreatedBy),
                                new SqlParameter("CreatedDate", employee.CreatedDate),
                                new SqlParameter("InternetPaymentCharges", (object)employee.InternetPaymentCharges ?? DBNull.Value),
                                new SqlParameter("isOfferedPricePaid", (object)employee.isOfferedPricePaid ?? DBNull.Value),
                                new SqlParameter("isPerquisiteTaxPaid", (object)employee.isPerquisiteTaxPaid ?? DBNull.Value),
                                new SqlParameter("MarketPrice", employee.MarketPrice),
                                new SqlParameter("OptionsOpted", (object)employee.OptionsOpted ?? DBNull.Value),
                                new SqlParameter("ExerciseNumber", employee.ExerciseNumber),
                                new SqlParameter("ExerciseAmount", (object)employee.ExerciseAmount ?? DBNull.Value)
                                ).FirstOrDefault();
                                if (etr != null)
                                {
                                    if (etr.ExId != null)
                                    {
                                        exerciseID = etr.ExId ?? 0;
                                        employee.ExerciseNumber = etr.ExNo;
                                    }
                                    else
                                    {
                                        return InternalServerError();
                                    }
                                }
                                else
                                {
                                    return InternalServerError();
                                }
                                //db.EmployeeExerciseForms.Add(employee);
                                //db.SaveChanges();
                                //exerciseID = employee.ID;
                                foreach (Models.SchemeItem item in employeeExercise.Schemes)
                                {
                                    result = db.Database.SqlQuery<int>("usp_InsertExerciseItem @TokenNumber, @SchemeId, @ExerciseDate, @ExerciseItemId, @ExerciseId, @ExerciseOptions, @PerquisiteTax, @ExerciseAmount, @ExercisePrice, @PerquisiteValue",
                                        new SqlParameter("TokenNumber", employeeExercise.TokenNumber),
                                        new SqlParameter("SchemeId", item.SchemeId),
                                        new SqlParameter("ExerciseDate", currentDateTime),
                                        new SqlParameter("ExerciseItemId", DBNull.Value),
                                        new SqlParameter("ExerciseId", exerciseID),
                                        new SqlParameter("ExerciseOptions", item.OptionsOpted),
                                        new SqlParameter("PerquisiteTax", item.PerquisiteTax),
                                        new SqlParameter("ExerciseAmount", item.ExerciseAmount),
                                        new SqlParameter("ExercisePrice", item.ExercisePrice),
                                        new SqlParameter("PerquisiteValue", item.PerquisiteValue)
                                        ).ToList();
                                    if (result != null)
                                    {
                                        if (result.Count > 0)
                                        {
                                            if (result[0] == 8 || result[0] == 9)
                                            {
                                                res.Message = "Scheme not alloted or insuffcient options to exercise";
                                                return Ok(res);
                                            }
                                        }
                                    }

                                }
                                if (employee.Approval == "I" || employee.Approval == "Q")
                                {
                                    db.Database.ExecuteSqlCommand(
                                       "usp_ActivateExerciseItems @ExerciseId",
                                                   new SqlParameter("ExerciseId", exerciseID)
                                                   );
                                }
                            }
                        }


                    }

                    else
                    {
                        if (employeeExercise.Approval == "Q" || employeeExercise.Approval == "I")
                        {

                            List<bool> ExerciseDateExists = db.Database.SqlQuery<bool>("usp_checkExerciseDateExists @ExerciseId",
                             new SqlParameter("ExerciseId", exerciseID)
                             ).ToList();
                            if (ExerciseDateExists != null)
                            {
                                if (ExerciseDateExists.Count > 0)
                                {
                                    if (!ExerciseDateExists[0])
                                    {
                                        employee.ExerciseDate = currentDateTime;
                                    }
                                }
                            }

                        }
                        if (employeeExercise.Approval.Trim() == "D")
                        {
                            employee.ExercisePaymentMethod = employeeExercise.ExercisePaymentMethod;
                            employee.PerquesitePaymentMethod = employeeExercise.PerquesitePaymentMethod;
                        }
                        else
                        {
                            List<PaymentMode> pm = db.Database.SqlQuery<PaymentMode>("usp_getPaymentModes @ExerciseId",
                             new SqlParameter("ExerciseId", exerciseID)
                             ).ToList();
                            if (pm != null)
                            {
                                if (pm.Count > 0)
                                {
                                    employee.ExercisePaymentMethod = pm[0].ExercisePaymentMethod;
                                    employee.PerquesitePaymentMethod = pm[0].PerquesitePaymentMethod;
                                }
                            }
                        }
                        employee.ModifiedBy = created;
                        employee.ModifiedDate = currentDateTime;
                        employee.ID = exerciseID;
                        db.SaveChanges();

                        db.Database.ExecuteSqlCommand(
                                                       "usp_ActivateExerciseItems @ExerciseId",
                                                       new SqlParameter("ExerciseId", exerciseID)
                                                       );


                    }



                    int id = employee.ID;
                    if (employeeExercise.ExerciseID != 0)
                    {

                        var Data = db.Database.SqlQuery<getexerciseid>("Usp_Get_ExerciseID @ExerciseID",
                        new SqlParameter("@ExerciseID", id)).ToList();

                        if (Data == null || Data.Count == 0)
                        {
                            employeeExercise.Action = "Insert";
                        }
                        else
                        {
                            employeeExercise.Action = "Update";
                        }
                    }


                    // if (employee.ExercisePaymentMethod == "Cheque")
                    if (employee.ExercisePaymentMethod == "Offline")
                    {
                        //List<ExerciseChequePaymentLog> exercisechequepaymentlog = new List<ExerciseChequePaymentLog>();
                        if (employeeExercise.ExerciseChequePaymentLog != null)
                        {
                            foreach (ChequePaymentLog cpl in employeeExercise.ExerciseChequePaymentLog)
                            {
                                if (employeeExercise.Action == "Insert")
                                {
                                    ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();
                                    _cpl.IFSCCode = cpl.IFSCCode;
                                    _cpl.InstrumentNumber = cpl.InstrumentNumber;
                                    _cpl.IsActive = true;
                                    _cpl.ModifiedBy = created;
                                    _cpl.ModifiedDate = DateTime.Now;
                                    _cpl.ExerciseID = id;
                                    _cpl.Status = cpl.Status;
                                    _cpl.ChequeDate = cpl.ChequeDate;
                                    _cpl.CreatedBy = created;
                                    _cpl.CreatedDate = DateTime.Now;
                                    _cpl.BankName = cpl.BankName;
                                    _cpl.Branch = cpl.Branch;
                                    _cpl.AccountNo = cpl.AccountNumber;
                                    _cpl.TypeAcc = cpl.TypeAcc;
                                    _cpl.Mode = "Exercise";
                                    _cpl.ChequeImage = cpl.ChequeImage;
                                    _cpl.InstrumentType = cpl.InstrumentType;
                                    _cpl.AmountInWords = cpl.AmountInWords;
                                    _cpl.Amount = cpl.Amount;
                                    //HDFC 10/08 Anuradha
                                    _cpl.IsHDFC = cpl.IsHDFC;
                                    _cpl.isUTR = cpl.isUTR;
                                    db.ExerciseChequePaymentLogs.Add(_cpl);
                                    db.SaveChanges();
                                }
                                else if (employeeExercise.Action == "Update")
                                {
                                    foreach (ChequePaymentLog cpl1 in employeeExercise.ExerciseChequePaymentLog)
                                    {
                                        ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();

                                        var paymentUpdate = db.Database.ExecuteSqlCommand(
                                              "usp_Update_PaymentMethod @IFSCCode,@InstrumentNumber,@IsActive ,@ModifiedBy,@ModifiedDate ,@ExerciseID ," +
                                              "@Status,@ChequeDate,@BankName,@Branch ,@AccountNo , @TypeAcc, @Mode, @ChequeImage, @InstrumentType, @AmountInWords, @Amount, @IsHDFC, @isUTR",
                                              new SqlParameter("IFSCCode", cpl1.IFSCCode ?? (object)DBNull.Value),
                                              new SqlParameter("InstrumentNumber", cpl1.InstrumentNumber ?? (object)DBNull.Value),
                                              new SqlParameter("IsActive", true),
                                              new SqlParameter("ModifiedBy", created),
                                              new SqlParameter("ModifiedDate", DateTime.Now),
                                              new SqlParameter("ExerciseID", id),
                                              new SqlParameter("Status", cpl1.Status ?? (object)DBNull.Value),
                                              new SqlParameter("ChequeDate", cpl1.ChequeDate),
                                              new SqlParameter("BankName", cpl1.BankName ?? (object)DBNull.Value),
                                              new SqlParameter("Branch", cpl1.Branch ?? (object)DBNull.Value),
                                              new SqlParameter("AccountNo", cpl1.AccountNumber ?? (object)DBNull.Value),
                                              new SqlParameter("TypeAcc", cpl1.TypeAcc ?? (object)DBNull.Value),
                                              new SqlParameter("Mode", "Exercise"),
                                              new SqlParameter("ChequeImage", cpl1.ChequeImage ?? (object)DBNull.Value),
                                              new SqlParameter("InstrumentType", cpl1.InstrumentType ?? (object)DBNull.Value),
                                              new SqlParameter("AmountInWords", cpl1.AmountInWords ?? (object)DBNull.Value),
                                              new SqlParameter("Amount", cpl1.Amount ?? (object)DBNull.Value),
                                              new SqlParameter("IsHDFC", cpl1.IsHDFC),
                                              new SqlParameter("isUTR", cpl1.isUTR)
                                                );
                                    }
                                }
                            }
                        }

                    }
                    else if (employee.ExercisePaymentMethod == "Online")
                    {

                        ExerciseOnlinePaymentLog exerciseOnlinePaymentLog = new ExerciseOnlinePaymentLog();
                        exerciseOnlinePaymentLog.BankName = employeeExercise.ExerciseOnlinePaymentLog.BankName;
                        exerciseOnlinePaymentLog.CreatedBy = created;
                        exerciseOnlinePaymentLog.CreatedDate = DateTime.Now;
                        exerciseOnlinePaymentLog.ExerciseID = id;
                        exerciseOnlinePaymentLog.IsActive = true;
                        exerciseOnlinePaymentLog.ModifiedBy = created;
                        exerciseOnlinePaymentLog.ModifiedDate = DateTime.Now;
                        exerciseOnlinePaymentLog.Status = employeeExercise.ExerciseOnlinePaymentLog.Status;
                        exerciseOnlinePaymentLog.StatusDate = employeeExercise.ExerciseOnlinePaymentLog.StatusDate;
                        exerciseOnlinePaymentLog.StatusMessage = employeeExercise.ExerciseOnlinePaymentLog.StatusMessage;
                        exerciseOnlinePaymentLog.TransactionRefNumber = employeeExercise.ExerciseOnlinePaymentLog.TransactionReferenceNumber;
                        exerciseOnlinePaymentLog.Mode = "Exercise";
                        db.ExerciseOnlinePaymentLogs.Add(exerciseOnlinePaymentLog);
                        db.SaveChanges();
                    }
                    //if (employee.PerquesitePaymentMethod == "Cheque")
                    if (employee.PerquesitePaymentMethod == "Offline")

                    {
                        if (employeeExercise.PerquisiteChequePaymentLog != null)
                        {
                            if (employeeExercise.Action == "Update")
                            {
                                db.Database.ExecuteSqlCommand(
                                         "usp_RemoveExistingPerquisitePayments @ExerciseID",
                                          new SqlParameter("ExerciseID", employeeExercise.ExerciseID)
                                           );
                            }
                            foreach (ChequePaymentLog cpl in employeeExercise.PerquisiteChequePaymentLog)
                            {
                                //if (employeeExercise.Action == "Insert")
                                //{
                                ExerciseChequePaymentLog _cpl = new ExerciseChequePaymentLog();
                                _cpl.IFSCCode = cpl.IFSCCode;
                                _cpl.InstrumentNumber = cpl.InstrumentNumber;
                                _cpl.IsActive = true;
                                _cpl.ModifiedBy = created;
                                _cpl.ModifiedDate = DateTime.Now;
                                _cpl.ExerciseID = id;
                                _cpl.Status = cpl.Status;
                                _cpl.ChequeDate = cpl.ChequeDate;
                                _cpl.CreatedBy = created;
                                _cpl.CreatedDate = DateTime.Now;
                                _cpl.BankName = cpl.BankName;
                                _cpl.Branch = cpl.Branch;
                                _cpl.AccountNo = cpl.AccountNumber;
                                _cpl.TypeAcc = cpl.TypeAcc;
                                _cpl.Mode = "Perquesite";
                                _cpl.ChequeImage = cpl.ChequeImage;
                                _cpl.InstrumentType = cpl.InstrumentType;
                                _cpl.AmountInWords = cpl.AmountInWords;
                                _cpl.Amount = cpl.Amount;
                                _cpl.isUTR = cpl.isUTR;
                                //HDFC 10/08 Anuradha
                                _cpl.IsHDFC = cpl.IsHDFC;

                                db.ExerciseChequePaymentLogs.Add(_cpl);
                                db.SaveChanges();
                                //}
                                //else if (employeeExercise.Action == "Update")
                                //{

                                //    foreach (ChequePaymentLog cpl1 in employeeExercise.PerquisiteChequePaymentLog)
                                //    {
                                //        ExerciseChequePaymentLog _cpl1 = new ExerciseChequePaymentLog();

                                //        var paymentUpdate = db.Database.ExecuteSqlCommand(
                                //             "usp_Update_PaymentMethod @IFSCCode,@InstrumentNumber,@IsActive ,@ModifiedBy,@ModifiedDate ,@ExerciseID ," +
                                //             "@Status,@ChequeDate,@BankName,@Branch ,@AccountNo , @TypeAcc, @Mode, @ChequeImage, @InstrumentType, @AmountInWords, @Amount, @IsHDFC, @isUTR",
                                //             new SqlParameter("IFSCCode", cpl1.IFSCCode ?? (object)DBNull.Value),
                                //             new SqlParameter("InstrumentNumber", cpl1.InstrumentNumber ?? (object)DBNull.Value),
                                //             new SqlParameter("IsActive", true),
                                //             new SqlParameter("ModifiedBy", created),
                                //             new SqlParameter("ModifiedDate", DateTime.Now),
                                //             new SqlParameter("ExerciseID", id),
                                //             new SqlParameter("Status", cpl1.Status ?? (object)DBNull.Value),
                                //             new SqlParameter("ChequeDate", cpl1.ChequeDate),
                                //             new SqlParameter("BankName", cpl1.BankName ?? (object)DBNull.Value),
                                //             new SqlParameter("Branch", cpl1.Branch ?? (object)DBNull.Value),
                                //             new SqlParameter("AccountNo", cpl1.AccountNumber ?? (object)DBNull.Value),
                                //             new SqlParameter("TypeAcc", cpl1.TypeAcc ?? (object)DBNull.Value),
                                //             new SqlParameter("Mode", "Perquesite"),
                                //             new SqlParameter("ChequeImage", cpl1.ChequeImage ?? (object)DBNull.Value),
                                //             new SqlParameter("InstrumentType", cpl1.InstrumentType ?? (object)DBNull.Value),
                                //             new SqlParameter("AmountInWords", cpl1.AmountInWords ?? (object)DBNull.Value),
                                //             new SqlParameter("Amount", cpl1.Amount ?? (object)DBNull.Value),
                                //             new SqlParameter("IsHDFC", cpl1.IsHDFC),
                                //              new SqlParameter("isUTR", cpl1.isUTR)
                                //               );
                                //    }
                                //}
                            }
                        }
                    }
                    else if (employee.PerquesitePaymentMethod == "Online")
                    {
                        ExerciseOnlinePaymentLog perOnlinePaymentLog = new ExerciseOnlinePaymentLog();
                        perOnlinePaymentLog.BankName = employeeExercise.onlinePaymentLog.BankName;
                        perOnlinePaymentLog.CreatedBy = created;
                        perOnlinePaymentLog.CreatedDate = DateTime.Now;
                        perOnlinePaymentLog.ExerciseID = id;
                        perOnlinePaymentLog.IsActive = true;
                        perOnlinePaymentLog.ModifiedBy = created;
                        perOnlinePaymentLog.ModifiedDate = DateTime.Now;
                        perOnlinePaymentLog.Status = employeeExercise.onlinePaymentLog.Status;
                        perOnlinePaymentLog.StatusDate = employeeExercise.onlinePaymentLog.StatusDate;
                        perOnlinePaymentLog.StatusMessage = employeeExercise.onlinePaymentLog.StatusMessage;
                        perOnlinePaymentLog.TransactionRefNumber = employeeExercise.onlinePaymentLog.TransactionReferenceNumber;
                        perOnlinePaymentLog.Mode = "Perquesite";
                        db.ExerciseOnlinePaymentLogs.Add(perOnlinePaymentLog);
                        db.SaveChanges();
                    }

                    //Insert Notification

                    if (employeeExercise.Approval == "D")
                    {
                        var empN = db.EmployeeMasters.Where(x => x.EmpID == employeeExercise.TokenNumber).SingleOrDefault();

                        var updatepay = db.Database.ExecuteSqlCommand(
                                     "Usp_Update_Exer_perq_Status @ExerciseID",
                                      new SqlParameter("ExerciseID", employeeExercise.ExerciseID)
                                       );


                        var message = " " + empN.EmpName + " has been submitted offline payment details for request number " + employee.ExerciseNumber + " !!";

                        notify(message, "D", DateTime.Now, 0, 3, false, false);

                        //[start]mrise
                    //    bool sendMrise = db.Database.SqlQuery<bool>(
                    //                          "usp_CheckMrisePaymentPending @TokenNumber, @ExerciseId",
                    //                          new SqlParameter("TokenNumber", employeeExercise.TokenNumber ?? (object)DBNull.Value),
                    //                          new SqlParameter("ExerciseId", employeeExercise.ExerciseID)
                    //                            ).FirstOrDefault();
                    //    if (sendMrise == true)
                    //    {
                            
                    //        MRiseDetResponse mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity, @TokenNumber",
                    //new SqlParameter("Activity", "MESOP Pending Payment Complete"),
                    //new SqlParameter("TokenNumber", employeeExercise.TokenNumber ?? (object)DBNull.Value)
                    //).FirstOrDefault();
                    //        if (mRiseDetResponse.isMnM == true)
                    //        {
                    //            string exnum = db.Database.SqlQuery<string>("usp_GetExerciseNumberFromId @ExerciseId",
                    //   new SqlParameter("ExerciseId", employeeExercise.ExerciseID)
                    //   ).FirstOrDefault();
                    //            if (exnum != null)
                    //            {
                    //                mRiseDetResponse.Content = mRiseDetResponse.Content.Replace("_ExerciseNumber_", exnum);
                    //                bool mrise = MriseAuth.GetServiceResponse(employeeExercise.TokenNumber, Convert.ToInt32(exnum), mRiseDetResponse.Identifier, mRiseDetResponse.Content);
                    //            }
                    //        }

                    //        else
                    //        {
                               
                    //        }
                            
                    //    }

                        //[end]mrise
                    }
                    else if (employeeExercise.Approval == "P")
                    {
                        AlertResponse ar = SendDefaultAlert(employeeExercise.TokenNumber, "CovidTransferDelay");

                    }
                    else if (employeeExercise.Approval == "O")
                    {
                        var updatepay = db.Database.ExecuteSqlCommand(
                                     "Usp_Update_Exer_perq_Status @ExerciseID",
                                      new SqlParameter("ExerciseID", employeeExercise.ExerciseID)
                                       );
                    }



                    res.ExerciseID = exerciseID;
                    res.ExerciseNumber = employee.ExerciseNumber;
                    //res.OfferedPrice = exercisePrice;
                    res.Message = "Record saved successfully";
                    return Ok(res);
                }
                catch (Exception ex)
                {
                    return Ok(ex.Message + " : " + ex.InnerException);
                }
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

        public decimal getMarketPrice()
        {
            // return Convert.ToDecimal(db.MnMStocks.OrderByDescending(x => x.ID).Select(x => x.CurrentClosePrice).FirstOrDefault());
            return db.Database.SqlQuery<decimal>("USP_GET_MarketPrice").FirstOrDefault();
        }

        public decimal getMarketPriceByDate()
        {
            return Convert.ToDecimal(db.MnMStocks.OrderByDescending(x => x.Date).Select(x => x.CurrentClosePrice).FirstOrDefault());
        }

        public decimal getExercisePrice(int SchemeID)
        {
            return db.SchemeMasters.Where(o => o.SchemeID == SchemeID).FirstOrDefault().ExercisePrice.Value;
        }

        public int getCreatedBy(string TokenNumber)
        { return db.EmployeeMasters.Where(o => o.EmpID == TokenNumber).Select(x => x.Id).FirstOrDefault(); }

        public string getExerciseNumber(int ExerciseID)
        { return db.EmployeeExerciseForms.Where(o => o.ID == ExerciseID).Select(x => x.ExerciseNumber).FirstOrDefault(); }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetExerciseList")]
        [HttpPost]
        public IHttpActionResult GetExerciseList(HttpRequestMessage requestMessage, [FromBody] ExerciseList getexercise)
        {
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
                            ExerciseListResponse res = new ExerciseListResponse();
                            List<ExerciseListGet> elg = new List<ExerciseListGet>();
                            var exerciseallList = (from em in db.EmployeeMasters
                                                   join eef in db.EmployeeExerciseForms on em.EmpID equals eef.TokenNumber
                                                   join dpm in db.DPMasters on em.DPIDNo equals dpm.DepositoryID
                                                   join sm in db.SchemeMasters on eef.SchemeID equals sm.SchemeID
                                                   select new
                                                   {
                                                       eef.ID,
                                                       eef.Approval,
                                                       eef.ExerciseDate,
                                                       eef.ExerciseNumber,
                                                       eef.ExercisePaymentMethod,
                                                       eef.GrantOptionId,
                                                       eef.InternetPaymentCharges,
                                                       eef.isOfferedPricePaid,
                                                       eef.isPerquisiteTaxPaid,
                                                       eef.MarketPrice,
                                                       eef.OfferedPrice,
                                                       eef.OptionsOpted,
                                                       eef.PerquesitePaymentMethod,
                                                       eef.PerquisiteTax,
                                                       eef.Remarks,
                                                       eef.SchemeID,
                                                       eef.TokenNumber,
                                                       em.EmpName,
                                                       em.EmpID,
                                                       em.Entity,
                                                       em.SBU,
                                                       em.DPIDNo,
                                                       em.ClientID,
                                                       em.AccountNo,
                                                       dpm.DPName,
                                                       sm.SchemeName,
                                                       sm.SchemeCode,
                                                       sm.ExercisePrice
                                                   }).ToList();
                            if (exerciseallList != null)
                            {
                                ExerciseListGet objExerciseListGet = new ExerciseListGet();

                                foreach (var o in exerciseallList)
                                {

                                    objExerciseListGet.objFileNamesList = new List<FileNamesList>();
                                    objExerciseListGet.objFileNamesList = db.Database.SqlQuery<FileNamesList>("usp_Get_FileName @ExerciseID",
                                         new SqlParameter("ExerciseID", o.ID)
                                         ).ToList();
                                    elg.Add(new ExerciseListGet
                                    {
                                        ExerciseID = o.ID,
                                        //Approval = o.Approval.Trim(),
                                        Approval = o.Approval,
                                        ExerciseDate = o.ExerciseDate,
                                        ExerciseNumber = o.ExerciseNumber,
                                        ExercisePaymentMethod = o.ExercisePaymentMethod,
                                        GrantOptionId = o.GrantOptionId,
                                        InternetPaymentCharges = o.InternetPaymentCharges,
                                        isOfferedPricePaid = o.isOfferedPricePaid,
                                        isPerquisiteTaxPaid = o.isPerquisiteTaxPaid,
                                        MarketPrice = o.MarketPrice,
                                        OfferedPrice = o.OfferedPrice,
                                        OptionsOpted = o.OptionsOpted,
                                        PerquesitePaymentMethod = o.PerquesitePaymentMethod,
                                        PerquisiteTax = o.PerquisiteTax,
                                        Remarks = o.Remarks,
                                        SchemeID = o.SchemeID,
                                        TokenNumber = o.TokenNumber,
                                        EmpName = o.EmpName,
                                        EmpID = o.EmpID,
                                        Entity = o.Entity,
                                        SBU = o.SBU,
                                        DPIDNo = o.DPIDNo,
                                        ClientID = o.ClientID,
                                        AccountNo = o.AccountNo,
                                        DPName = o.DPName,
                                        SchemeName = o.SchemeName,
                                        SchemeCode = o.SchemeCode,
                                        ExercisePrice = o.ExercisePrice,
                                        objFileNamesList = objExerciseListGet.objFileNamesList

                                    });


                                }
                                if (getexercise.ExerciseNumber != null && getexercise.ExerciseNumber != "")
                                {
                                    //Emp filter added - Shannan 30/08/2019
                                    elg = elg.Where(r => r.ExerciseNumber.Contains(getexercise.ExerciseNumber.Trim()) || r.EmpID.Contains(getexercise.ExerciseNumber.Trim())).ToList();
                                }
                                if (getexercise.From != null && getexercise.From > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture))
                                {
                                    elg = elg.Where(r => r.ExerciseDate >= getexercise.From).ToList();
                                }
                                if (getexercise.To != null && getexercise.To > DateTime.ParseExact("01-01-2010", "dd-MM-yyyy", CultureInfo.InvariantCulture))
                                {
                                    elg = elg.Where(r => r.ExerciseDate <= getexercise.To.AddDays(1)).ToList();
                                }
                                if (elg.Count > 0)
                                {
                                    int iPageSize = 10;
                                    var PagedData = elg.OrderByDescending(c => c.ExerciseDate).Skip((int.Parse(getexercise.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                                    res.ExerciseList = PagedData;
                                    res.count = elg.Count;
                                }
                                else
                                {
                                    res.ExerciseList = null;
                                    res.count = 0;
                                }
                            }

                            else
                            {
                                res.ExerciseList = null;
                                res.count = 0;
                            }
                            return Ok(res);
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
                //return InternalServerError(ex.InnerException);
                return InternalServerError();

            }

        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetExerciseForm")]
        [HttpPost]
        public IHttpActionResult GetEmployeeExercise([FromBody] ExerciseFormRequest req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                ExerciseFormResponse response = new ExerciseFormResponse();
                try
                {
                    response.Forms = db.Database.SqlQuery<ExerciseFormMappingBindingModel>("exec usp_GetExerciseFormsByExerciseID @ExerciseID", new SqlParameter("ExerciseID", req.ExerciseId)).ToList();

                    response.Message = "Success";

                    //List<ExerciseFormFieldsNew> fields = db.Database.SqlQuery<ExerciseFormFieldsNew>("sp_getExerciseNowFormDetails @ExerciseId",
                    //new SqlParameter("ExerciseId", req.ExerciseId)
                    //).ToList();
                    //if (fields.Count > 0)
                    //{
                    //    var path = System.Web.Hosting.HostingEnvironment.MapPath("~/ExerciseForm/t.html");

                    //    var doc = new HtmlDocument();
                    //    doc.Load(path);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'TokenNumber')]")[0].InnerHtml = TidyTrim(fields[0].TokenNumber);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'OptionsOpted')]")[0].InnerHtml = TidyTrim(fields[0].OptionsOpted);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'MarketPrice')]")[0].InnerHtml = TidyTrim(fields[0].MarketPrice);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'PerquisiteTax')]")[0].InnerHtml = TidyTrim(fields[0].PerquisiteTax);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'ExerciseDate')]")[0].InnerHtml = TidyTrim(fields[0].ExerciseDate);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'ExerciseNumber')]")[0].InnerHtml = TidyTrim(fields[0].ExerciseNumber);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'OfferedPrice')]")[0].InnerHtml = TidyTrim(fields[0].OfferedPrice);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'Name')]")[0].InnerHtml = TidyTrim(fields[0].Name);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'Address')]")[0].InnerHtml = TidyTrim(fields[0].Address);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'PhoneNo')]")[0].InnerHtml = TidyTrim(fields[0].PhoneNo);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'EmailID')]")[0].InnerHtml = TidyTrim(fields[0].EmailID);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'LastWorkingDay')]")[0].InnerHtml = TidyTrim(fields[0].LastWorkingDay);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'SchemeName')]")[0].InnerHtml = TidyTrim(fields[0].SchemeName);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'CountryName')]")[0].InnerHtml = TidyTrim(fields[0].CountryName);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'ResidentialStatusValue')]")[0].InnerHtml = TidyTrim(fields[0].ResidentialStatusValue);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'LocationName')]")[0].InnerHtml = TidyTrim(fields[0].LocationName);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'PANno')]")[0].InnerHtml = TidyTrim(fields[0].PANno);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'DepositoryParticipantName')]")[0].InnerHtml = TidyTrim(fields[0].DepositoryParticipantName);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'DepositoryCode')]")[0].InnerHtml = TidyTrim(fields[0].DepositoryCode);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'AccountTypeValue')]")[0].InnerHtml = TidyTrim(fields[0].AccountTypeValue);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'AccountNo')]")[0].InnerHtml = TidyTrim(fields[0].AccountNo);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'DPIDNo')]")[0].InnerHtml = TidyTrim(fields[0].DPIDNo);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'DematAccountType')]")[0].InnerHtml = TidyTrim(fields[0].DematAccountType);
                    //    doc.DocumentNode.SelectNodes("//span[contains(@id,'NameDPRecord')]")[0].InnerHtml = TidyTrim(fields[0].NameDPRecord);
                    //    var body = doc.DocumentNode.SelectNodes("//body");
                    //    using (MemoryStream memoryStream = new MemoryStream())
                    //    {
                    //        StringReader sr = new StringReader(body[0].InnerHtml);
                    //        Document document = new Document(PageSize.A4);
                    //        PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
                    //        document.Open();
                    //        XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
                    //        document.Close();
                    //        writer.Close();
                    //        var bytes = memoryStream.ToArray();
                    //        response.Base64ExerciseNowForm = Convert.ToBase64String(bytes);
                    //        //response.Forms = db.ExerciseFormMappings.Where(o => o.ExerciseID == req.ExerciseId).ToList().Select(
                    //        //    a => new ExerciseFormMapping
                    //        //    {
                    //        //        FileName = ConfigurationManager.AppSettings["FormFileURL"].ToString() + a.FileName,
                    //        //        FormID=a.FormID,
                    //        //        ExerciseID=a.ExerciseID
                    //        //    }
                    //        //    ).ToList();



                    //    }

                    //}
                    //else
                    //{
                    //    response.Message = "Invalid Exercise Id.";
                    //}


                }
                catch (Exception ex)
                {
                    response.Message = ex.Message;
                }
                return Ok(response);
            }

        }

        public static string TidyTrim(object obj)
        {
            return (obj ?? string.Empty).ToString().Trim();
        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetPaymentList")]
        [HttpPost]
        public IHttpActionResult GetPaymentList([FromBody] PaymentList getpaymentlist)
        {
            try
            {
                // var d = db.Database.SqlQuery<PayementListGet>("usp_getPaymentListDetails").ToList();
                List<PayementListGet> paylist = new List<PayementListGet>();
                PaymentListResponse objPaymentListResponse = new PaymentListResponse();

                var d = db.Database.SqlQuery<PayementListGet>("usp_getPaymentListDetails @TokenNumber",
                    new SqlParameter("TokenNumber", getpaymentlist.TokenNumber)).ToList();



                if (d != null)
                {
                    var pd = new List<PaymentDetails>();
                    foreach (var o in d)
                    {
                        pd.Add(new PaymentDetails
                        {
                            Mode = o.Mode,
                            BankName = o.BankName,
                            InstrumentNumber = o.InstrumentNumber,
                            InstrumentType = o.InstrumentType,
                            ChequeDate = o.ChequeDate,
                            ChequeImage = o.ChequeImage
                        });

                        if (!paylist.Any(item => item.ExerciseRequestID == o.ExerciseRequestID))
                        {

                            //foreach (var o1 in d)
                            //{
                            //    if (o1.ExerciseRequestID == o.ExerciseRequestID)
                            //    {

                            //    }
                            //}

                            paylist.Add(new PayementListGet
                            {
                                ExerciseRequestID = o.ExerciseRequestID,
                                SchemeId = o.SchemeId,
                                EmpID = o.EmpID,
                                DateofTransaction = o.DateofTransaction,
                                TypeofPayment = o.TypeofPayment,
                                Amount = o.Amount,
                                ModeofPayment = o.ModeofPayment,
                                Status = o.Status,
                                objPaymentresp = pd,
                            });

                        }
                        else
                        { pd = new List<PaymentDetails>(); }
                    }

                    if (paylist.Count > 0)
                    {
                        int iPageSize = 10;
                        var PagedData = paylist.OrderByDescending(c => c.DateofTransaction).Skip((int.Parse(getpaymentlist.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                        objPaymentListResponse.ResponseData = PagedData;
                        objPaymentListResponse.count = paylist.Count;
                        objPaymentListResponse.Message = "Success";
                    }
                    else
                    {
                        objPaymentListResponse.ResponseData = null;
                        objPaymentListResponse.count = 0;
                        objPaymentListResponse.Message = "Data not found";
                    }
                }
                else
                {
                    objPaymentListResponse.ResponseData = null;
                    objPaymentListResponse.count = 0;
                    objPaymentListResponse.Message = "Data not found";

                }
                return Ok(objPaymentListResponse);

            }
            catch (Exception ex)
            {
                var ListResp = new PaymentListResponse()
                {
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + ex.Message
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetPaymentListFilters")]
        [HttpPost]
        public IHttpActionResult GetPaymentListFilters(HttpRequestMessage requestMessage, [FromBody] PaymentListFilterNew getpaymentlistFilter)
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
                        // var d = db.Database.SqlQuery<PayementListGet>("usp_getPaymentListDetails").ToList();
                        List<PayementListGetNew> paylist = new List<PayementListGetNew>();
                        PaymentListResponse objPaymentListResponse = new PaymentListResponse();
                        var lotResult = db.Database.SqlQuery<string>("select top 1 LotName as LastLotNumber from LotMaster order by CreatedOn desc").FirstOrDefault();
                        objPaymentListResponse.LastLotNumber = lotResult;

                        var d = db.Database.SqlQuery<PayementListGetNew>("usp_getPaymentListDetails_FilterNew @TokenNumber,@ToDate,@FromDate,@SeacrhVal,@Status",
                            new SqlParameter("TokenNumber", getpaymentlistFilter.TokenNumber),
                            new SqlParameter("ToDate", DbNullable(getpaymentlistFilter.toDate)),
                            new SqlParameter("FromDate", DbNullable(getpaymentlistFilter.FromDate)),
                            new SqlParameter("SeacrhVal", DbNullable(getpaymentlistFilter.SearchVal)),
                            new SqlParameter("Status", DbNullable(getpaymentlistFilter.Status))
                            ).ToList();

                        List<PayementListGetNew> PagedData = new List<PayementListGetNew>();
                        if (d != null)
                        {
                            //if (getpaymentlistFilter.PageNo>0)
                            //{
                            //    int iPageSize = 10;
                            //    PagedData = d.Skip((int.Parse(getpaymentlistFilter.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();

                            //}
                            //else
                            //{
                            PagedData = d;
                            //}

                            var pd = new List<PaymentDetails>();

                            foreach (var o in PagedData)
                            {
                                o.SchemeName = db.Database.SqlQuery<string>("usp_getExercisedSchemes @ExerciseId",
                             new SqlParameter("ExerciseId", o.ExerciseRequestID)).ToList();
                                List<long?> optionsCount = db.Database.SqlQuery<long?>("usp_getExercisedOptions @ExerciseId",
                             new SqlParameter("ExerciseId", o.ExerciseRequestID)).ToList();
                                if (optionsCount != null)
                                {
                                    if (optionsCount.Count > 0)
                                    {
                                        o.OptionsOpted = optionsCount[0];
                                    }
                                }

                                pd.Add(new PaymentDetails
                                {
                                    Mode = o.ModeofPayment,
                                    BankName = o.BankName,
                                    InstrumentNumber = o.InstrumentNumber,
                                    InstrumentType = o.InstrumentType,
                                    ChequeDate = o.ChequeDate,
                                    ChequeImage = o.ChequeImage,

                                });

                                if (!paylist.Any(item => item.ExerciseRequestID == o.ExerciseRequestID))
                                {
                                    paylist.Add(new PayementListGetNew
                                    {
                                        ExerciseRequestID = o.ExerciseRequestID,
                                        SchemeId = o.SchemeId,
                                        EmpID = o.EmpID,
                                        EmpName = o.EmpName,
                                        ExerciseNumber = o.ExerciseNumber,
                                        SchemeCode = o.SchemeCode,
                                        SchemeName = o.SchemeName,
                                        DateofTransaction = o.DateofTransaction,
                                        TypeofPayment = o.TypeofPayment,
                                        Amount = o.Amount,
                                        ModeofPayment = o.ModeofPayment,
                                        Status = o.Status,
                                        objPaymentresp = pd,
                                        Remarks = o.Remarks,
                                        ExerciseDate = o.ExerciseDate.Value.Date,
                                        GrantOptionId = o.GrantOptionId,
                                        InternetPaymentCharges = o.InternetPaymentCharges,
                                        isOfferedPricePaid = o.isOfferedPricePaid,
                                        isPerquisiteTaxPaid = o.isPerquisiteTaxPaid,
                                        MarketPrice = o.MarketPrice,
                                        OfferedPrice = o.OfferedPrice,
                                        OptionsOpted = o.OptionsOpted,
                                        PerquesitePaymentMethod = o.PerquesitePaymentMethod,
                                        PerquisiteTax = o.PerquisiteTax,
                                        Entity = o.Entity,
                                        SBU = o.SBU,
                                        DPIDNo = o.DPIDNo,
                                        ClientID = o.ClientID,
                                        AccountNo = o.AccountNo,
                                        DPName = o.DPName,
                                        ExercisePrice = o.ExercisePrice,
                                        ApplicationFormMode = o.ApplicationFormMode,
                                        ExerciseAmount = o.ExerciseAmount,
                                        MNMISIN = o.MNMISIN
                                    });
                                }
                                else
                                {
                                    pd = new List<PaymentDetails>();
                                }
                            }


                            if (paylist.Count > 0)
                            {

                                //var PagedData = paylist.OrderByDescending(c => c.DateofTransaction).Skip((int.Parse(getpaymentlistFilter.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                                objPaymentListResponse.ResponseData = paylist;
                                objPaymentListResponse.count = paylist.Count;
                                objPaymentListResponse.Message = "Success";
                            }
                            else
                            {
                                objPaymentListResponse.ResponseData = null;
                                objPaymentListResponse.count = 0;
                                objPaymentListResponse.Message = "Data not found";
                            }
                        }
                        else
                        {
                            objPaymentListResponse.ResponseData = null;
                            objPaymentListResponse.count = 0;
                            objPaymentListResponse.Message = "Data not found";

                        }
                        return Ok(objPaymentListResponse);
                    }

                }

                else
                {
                    return BadRequest();
                }

            }
            catch (Exception ex)
            {
                var ListResp = new PaymentListResponse()
                {
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + ex.Message
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        [AllRolesAuthorization(new int[] { 1,2,3,4,5,6,7,8,9,10,11 })]
        [ActionName("GetPaymentGatewayListDetails")]
        [HttpPost]
        public IHttpActionResult GetPaymentGatewayListDetails([FromBody] PaymentExerciseDeatils getPaymentByID)
        {
            try
            {
                // var d = db.Database.SqlQuery<PayementListGet>("usp_getPaymentListDetails").ToList();
                List<PaymentDetailsPG> paylist = new List<PaymentDetailsPG>();
                PaymentListResponse objPaymentListResponse = new PaymentListResponse();

                var d = db.Database.SqlQuery<PaymentDetailsPG>("usp_getPaymentDetailsPG @ExerciseNo",
                    new SqlParameter("ExerciseNo", DbNullable(getPaymentByID.ExerciseNo))).ToList();

                //var pd = new List<PaymentDetails>();
                //if (d != null)
                //{

                //foreach (var o in d)
                //{
                //    pd.Add(new PaymentDetails
                //    {
                //        Mode = o.Mode,
                //        BankName = o.BankName,
                //        InstrumentNumber = o.InstrumentNumber,
                //        InstrumentType = o.InstrumentType,
                //        ChequeDate = o.ChequeDate,
                //        ChequeImage = o.ChequeImage
                //    });
                //    #region Commented
                //    //        if (!paylist.Any(item => item.ExerciseRequestID == o.ExerciseRequestID))
                //    //        {
                //    //            paylist.Add(new PayementListGet
                //    //            {
                //    //                ExerciseRequestID = o.ExerciseRequestID,
                //    //                SchemeId = o.SchemeId,
                //    //                EmpID = o.EmpID,
                //    //                EmpName = o.EmpName,
                //    //                ExerciseNumber = o.ExerciseNumber,
                //    //                SchemeCode = o.SchemeCode,
                //    //                SchemeName = o.SchemeName,
                //    //                DateofTransaction = o.DateofTransaction,
                //    //                TypeofPayment = o.TypeofPayment,
                //    //                Amount = o.Amount,
                //    //                ModeofPayment = o.ModeofPayment,
                //    //                Status = o.Status,
                //    //                objPaymentresp = pd,
                //    //                Remarks = o.Remarks,
                //    //                ExerciseDate = o.ExerciseDate.Value.Date,
                //    //                GrantOptionId = o.GrantOptionId,
                //    //                InternetPaymentCharges = o.InternetPaymentCharges,
                //    //                isOfferedPricePaid = o.isOfferedPricePaid,
                //    //                isPerquisiteTaxPaid = o.isPerquisiteTaxPaid,
                //    //                MarketPrice = o.MarketPrice,
                //    //                OfferedPrice = o.OfferedPrice,
                //    //                OptionsOpted = o.OptionsOpted,
                //    //                PerquesitePaymentMethod = o.PerquesitePaymentMethod,
                //    //                PerquisiteTax = o.PerquisiteTax,
                //    //                Entity = o.Entity,
                //    //                SBU = o.SBU,
                //    //                DPIDNo = o.DPIDNo,
                //    //                ClientID = o.ClientID,
                //    //                AccountNo = o.AccountNo,
                //    //                DPName = o.DPName,
                //    //                ExercisePrice = o.ExercisePrice
                //    //            });
                //    //        }
                //    //        else
                //    //        {
                //    //            pd = new List<PaymentDetails>();
                //    //        }
                //    //    }

                //    //    if (paylist.Count > 0)
                //    //    {
                //    //        int iPageSize = 10;
                //    //        var PagedData = paylist.OrderByDescending(c => c.DateofTransaction).Skip((int.Parse(getpaymentlistFilter.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                //    //        objPaymentListResponse.ResponseData = PagedData;
                //    //        objPaymentListResponse.count = paylist.Count;
                //    //        objPaymentListResponse.Message = "Success";
                //    //    }
                //    //    else
                //    //    {
                //    //        objPaymentListResponse.ResponseData = null;
                //    //        objPaymentListResponse.count = 0;
                //    //        objPaymentListResponse.Message = "Data not found";
                //    //    }
                //    //}
                //    //else
                //    //{
                //    //    objPaymentListResponse.ResponseData = null;
                //    //    objPaymentListResponse.count = 0;
                //    //    objPaymentListResponse.Message = "Data not found";

                //    //}
                //    #endregion
                //}
                //}
                return Ok(d);


            }
            catch (Exception ex)
            {
                var ListResp = new PaymentListResponse()
                {
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + ex.Message
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        public string Generatehash512(string text)
        {

            byte[] message = Encoding.UTF8.GetBytes(text);

            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] hashValue;
            SHA512Managed hashString = new SHA512Managed();
            string hex = "";
            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;

        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("AddPaymentGatewayExercise")]
        [HttpPost]
        public IHttpActionResult AddPaymentGatewayExercise([FromBody] AddPaymentGatewayExerciseRequest request)
        {
            try
            {
                //bool transNotComplete = db.Database.SqlQuery<bool>("usp_checkTransactionClosedHalfway @TransactionId",
                //    new SqlParameter("TransactionId", (object)request.TransactionId ?? DBNull.Value)).FirstOrDefault();
                //if (transNotComplete)
                //{
                //    string hashString123 = ConfigurationManager.AppSettings["Key"] + "|verify_payment|" + request.TransactionId + "|" + ConfigurationManager.AppSettings["Salt"];

                //    Newtonsoft.Json.Linq.JObject json;
                //    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                //    string url = ConfigurationManager.AppSettings["VerifyAPIUrl"] + "postservice.php?form=2";
                //    string paramsall = "key=" + ConfigurationManager.AppSettings["Key"] + "&command=verify_payment&var1=" + request.TransactionId + "&hash=" + Generatehash512(hashString123);
                //    using (System.Net.WebClient wc = new System.Net.WebClient())
                //    {
                //        wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                //        string HtmlResult = wc.UploadString(url, paramsall);
                //        json = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                //    }
                //    if (json != null)
                //    {
                //        if (json["status"] != null)
                //        {
                //            if (Int32.Parse(json["status"].ToString()) == 1)
                //            {
                //                if (json["transaction_details"] != null)
                //                {
                //                    if (json["transaction_details"][request.TransactionId] != null)
                //                    {
                //                        bool srespv = db.Database.SqlQuery<bool>(
                //                            "SP_Update_PayTransVerifyMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@Amount,@Error,@User,@AdditionalCharges,@Mihpayid,@CardNo",
                //                            new SqlParameter("TransactionId", (object)request.TransactionId ?? DBNull.Value),
                //                            new SqlParameter("status", (object)json["transaction_details"][request.TransactionId]["status"].ToString() ?? DBNull.Value),
                //                            new SqlParameter("bankcode", (object)json["transaction_details"][request.TransactionId]["bankcode"].ToString() ?? DBNull.Value),
                //                            new SqlParameter("PG_TYPE", (object)json["transaction_details"][request.TransactionId]["PG_TYPE"].ToString() ?? DBNull.Value),
                //                            new SqlParameter("bank_ref_num", (object)json["transaction_details"][request.TransactionId]["bank_ref_num"].ToString() ?? DBNull.Value),
                //                            new SqlParameter("unmappedstatus", (object)json["transaction_details"][request.TransactionId]["unmappedstatus"].ToString() ?? DBNull.Value),
                //                            new SqlParameter("Mode", (object)json["transaction_details"][request.TransactionId]["mode"].ToString() ?? DBNull.Value),
                //                            //new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                //                            //new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                //                            new SqlParameter("Amount", (object)double.Parse(json["transaction_details"][request.TransactionId]["amt"].ToString()) ?? DBNull.Value),
                //                            new SqlParameter("Error", (object)json["transaction_details"][request.TransactionId]["error_code"].ToString() ?? DBNull.Value),
                //                            new SqlParameter("User", "PayUVerify"),
                //            new SqlParameter("AdditionalCharges", json["transaction_details"][request.TransactionId]["additional_charges"].ToString() == "" ? DBNull.Value : (object)double.Parse(json["transaction_details"][request.TransactionId]["additional_charges"].ToString())),
                //            new SqlParameter("Mihpayid", (object)json["transaction_details"][request.TransactionId]["mihpayid"].ToString() ?? DBNull.Value),
                //    new SqlParameter("CardNo", (object)json["transaction_details"][request.TransactionId]["card_no"].ToString() ?? DBNull.Value)
                //                            ).FirstOrDefault();


                //                        //Entities db = new Entities();
                //                        db.Database.ExecuteSqlCommand(
                //                        "SP_ConfirmPayment @TransactionId,@status",
                //                        new SqlParameter("TransactionId", (object)request.TransactionId ?? DBNull.Value),
                //                        new SqlParameter("status", (object)json["transaction_details"][request.TransactionId]["status"].ToString() ?? DBNull.Value)

                //                        );
                //                    }
                //                }
                //            }
                //            else
                //            {

                //            }
                //        }
                //    }
                //}

                db.Database.ExecuteSqlCommand(
                "usp_AddPGDetails @TransactionId",
                new SqlParameter("TransactionId", (object)request.TransactionId ?? DBNull.Value));

                var d = db.Database.SqlQuery<PaymentDetailsPG>("usp_getPaymentDetailsPGTrans @TransId",
                    new SqlParameter("TransId", (object)request.TransactionId ?? DBNull.Value)).ToList();
                return Ok(d);


            }
            catch (Exception ex)
            {
                //var ListResp = new PaymentListResponse()
                //{
                //    ResponseData = null,
                //    Message = "Some error occurred while processing the request" + ex.Message
                //};

                return InternalServerError();
            }

        }

        [ActionName("GetPaymentGatewayListDetailsExId")]
        [HttpPost]
        public IHttpActionResult GetPaymentGatewayListDetailsExId([FromBody] PaymentExerciseDeatilsExId getPaymentByID)
        {
            try
            {
                // var d = db.Database.SqlQuery<PayementListGet>("usp_getPaymentListDetails").ToList();
                List<PaymentDetailsPG> paylist = new List<PaymentDetailsPG>();
                PaymentListResponse objPaymentListResponse = new PaymentListResponse();

                var d = db.Database.SqlQuery<PaymentDetailsPG>("usp_getPaymentDetailsPGExId @ExerciseNo",
                    new SqlParameter("ExerciseId", getPaymentByID.ExerciseId)).ToList();

                //var pd = new List<PaymentDetails>();
                //if (d != null)
                //{

                //foreach (var o in d)
                //{
                //    pd.Add(new PaymentDetails
                //    {
                //        Mode = o.Mode,
                //        BankName = o.BankName,
                //        InstrumentNumber = o.InstrumentNumber,
                //        InstrumentType = o.InstrumentType,
                //        ChequeDate = o.ChequeDate,
                //        ChequeImage = o.ChequeImage
                //    });
                //    #region Commented
                //    //        if (!paylist.Any(item => item.ExerciseRequestID == o.ExerciseRequestID))
                //    //        {
                //    //            paylist.Add(new PayementListGet
                //    //            {
                //    //                ExerciseRequestID = o.ExerciseRequestID,
                //    //                SchemeId = o.SchemeId,
                //    //                EmpID = o.EmpID,
                //    //                EmpName = o.EmpName,
                //    //                ExerciseNumber = o.ExerciseNumber,
                //    //                SchemeCode = o.SchemeCode,
                //    //                SchemeName = o.SchemeName,
                //    //                DateofTransaction = o.DateofTransaction,
                //    //                TypeofPayment = o.TypeofPayment,
                //    //                Amount = o.Amount,
                //    //                ModeofPayment = o.ModeofPayment,
                //    //                Status = o.Status,
                //    //                objPaymentresp = pd,
                //    //                Remarks = o.Remarks,
                //    //                ExerciseDate = o.ExerciseDate.Value.Date,
                //    //                GrantOptionId = o.GrantOptionId,
                //    //                InternetPaymentCharges = o.InternetPaymentCharges,
                //    //                isOfferedPricePaid = o.isOfferedPricePaid,
                //    //                isPerquisiteTaxPaid = o.isPerquisiteTaxPaid,
                //    //                MarketPrice = o.MarketPrice,
                //    //                OfferedPrice = o.OfferedPrice,
                //    //                OptionsOpted = o.OptionsOpted,
                //    //                PerquesitePaymentMethod = o.PerquesitePaymentMethod,
                //    //                PerquisiteTax = o.PerquisiteTax,
                //    //                Entity = o.Entity,
                //    //                SBU = o.SBU,
                //    //                DPIDNo = o.DPIDNo,
                //    //                ClientID = o.ClientID,
                //    //                AccountNo = o.AccountNo,
                //    //                DPName = o.DPName,
                //    //                ExercisePrice = o.ExercisePrice
                //    //            });
                //    //        }
                //    //        else
                //    //        {
                //    //            pd = new List<PaymentDetails>();
                //    //        }
                //    //    }

                //    //    if (paylist.Count > 0)
                //    //    {
                //    //        int iPageSize = 10;
                //    //        var PagedData = paylist.OrderByDescending(c => c.DateofTransaction).Skip((int.Parse(getpaymentlistFilter.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                //    //        objPaymentListResponse.ResponseData = PagedData;
                //    //        objPaymentListResponse.count = paylist.Count;
                //    //        objPaymentListResponse.Message = "Success";
                //    //    }
                //    //    else
                //    //    {
                //    //        objPaymentListResponse.ResponseData = null;
                //    //        objPaymentListResponse.count = 0;
                //    //        objPaymentListResponse.Message = "Data not found";
                //    //    }
                //    //}
                //    //else
                //    //{
                //    //    objPaymentListResponse.ResponseData = null;
                //    //    objPaymentListResponse.count = 0;
                //    //    objPaymentListResponse.Message = "Data not found";

                //    //}
                //    #endregion
                //}
                //}
                return Ok(d);


            }
            catch (Exception ex)
            {
                var ListResp = new PaymentListResponse()
                {
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + ex.Message
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetPaymentListDetails")]
        [HttpPost]
        public IHttpActionResult GetPaymentListDetails([FromBody] PaymentExerciseDeatils getPaymentByID)
        {
            try
            {
                // var d = db.Database.SqlQuery<PayementListGet>("usp_getPaymentListDetails").ToList();
                List<PaymentDetailsNew> paylist = new List<PaymentDetailsNew>();
                PaymentListResponse objPaymentListResponse = new PaymentListResponse();

                var d = db.Database.SqlQuery<PaymentDetailsNew>("usp_getPaymentDetails @ExerciseNo",
                    new SqlParameter("ExerciseNo", DbNullable(getPaymentByID.ExerciseNo))).ToList();

                //var pd = new List<PaymentDetails>();
                if (d != null)
                {

                    //foreach (var o in d)
                    //{
                    //    pd.Add(new PaymentDetails
                    //    {
                    //        Mode = o.Mode,
                    //        BankName = o.BankName,
                    //        InstrumentNumber = o.InstrumentNumber,
                    //        InstrumentType = o.InstrumentType,
                    //        ChequeDate = o.ChequeDate,
                    //        ChequeImage = o.ChequeImage
                    //    });
                    //    #region Commented
                    //    //        if (!paylist.Any(item => item.ExerciseRequestID == o.ExerciseRequestID))
                    //    //        {
                    //    //            paylist.Add(new PayementListGet
                    //    //            {
                    //    //                ExerciseRequestID = o.ExerciseRequestID,
                    //    //                SchemeId = o.SchemeId,
                    //    //                EmpID = o.EmpID,
                    //    //                EmpName = o.EmpName,
                    //    //                ExerciseNumber = o.ExerciseNumber,
                    //    //                SchemeCode = o.SchemeCode,
                    //    //                SchemeName = o.SchemeName,
                    //    //                DateofTransaction = o.DateofTransaction,
                    //    //                TypeofPayment = o.TypeofPayment,
                    //    //                Amount = o.Amount,
                    //    //                ModeofPayment = o.ModeofPayment,
                    //    //                Status = o.Status,
                    //    //                objPaymentresp = pd,
                    //    //                Remarks = o.Remarks,
                    //    //                ExerciseDate = o.ExerciseDate.Value.Date,
                    //    //                GrantOptionId = o.GrantOptionId,
                    //    //                InternetPaymentCharges = o.InternetPaymentCharges,
                    //    //                isOfferedPricePaid = o.isOfferedPricePaid,
                    //    //                isPerquisiteTaxPaid = o.isPerquisiteTaxPaid,
                    //    //                MarketPrice = o.MarketPrice,
                    //    //                OfferedPrice = o.OfferedPrice,
                    //    //                OptionsOpted = o.OptionsOpted,
                    //    //                PerquesitePaymentMethod = o.PerquesitePaymentMethod,
                    //    //                PerquisiteTax = o.PerquisiteTax,
                    //    //                Entity = o.Entity,
                    //    //                SBU = o.SBU,
                    //    //                DPIDNo = o.DPIDNo,
                    //    //                ClientID = o.ClientID,
                    //    //                AccountNo = o.AccountNo,
                    //    //                DPName = o.DPName,
                    //    //                ExercisePrice = o.ExercisePrice
                    //    //            });
                    //    //        }
                    //    //        else
                    //    //        {
                    //    //            pd = new List<PaymentDetails>();
                    //    //        }
                    //    //    }

                    //    //    if (paylist.Count > 0)
                    //    //    {
                    //    //        int iPageSize = 10;
                    //    //        var PagedData = paylist.OrderByDescending(c => c.DateofTransaction).Skip((int.Parse(getpaymentlistFilter.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                    //    //        objPaymentListResponse.ResponseData = PagedData;
                    //    //        objPaymentListResponse.count = paylist.Count;
                    //    //        objPaymentListResponse.Message = "Success";
                    //    //    }
                    //    //    else
                    //    //    {
                    //    //        objPaymentListResponse.ResponseData = null;
                    //    //        objPaymentListResponse.count = 0;
                    //    //        objPaymentListResponse.Message = "Data not found";
                    //    //    }
                    //    //}
                    //    //else
                    //    //{
                    //    //    objPaymentListResponse.ResponseData = null;
                    //    //    objPaymentListResponse.count = 0;
                    //    //    objPaymentListResponse.Message = "Data not found";

                    //    //}
                    //    #endregion
                    //}
                }
                return Ok(d);


            }
            catch (Exception ex)
            {
                var ListResp = new PaymentListResponse()
                {
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + ex.Message
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("SubmitBankDetails")]
        [HttpPost]
        public IHttpActionResult SubmitBankDetails([FromBody] SubmitBankDetailsRequest request)
        {
            try
            {

                bool d = db.Database.SqlQuery<bool>("usp_SubmitBankDetails @TransactionId, @BankName, @AccountNo, @Branch",
                    new SqlParameter("TransactionId", (object)request.TransactionId ?? DBNull.Value),
                    new SqlParameter("BankName", (object)request.BankName ?? DBNull.Value),
                    new SqlParameter("AccountNo", (object)request.AccountNo ?? DBNull.Value),
                    new SqlParameter("Branch", (object)request.Branch ?? DBNull.Value)
                    ).FirstOrDefault();

                if (d)
                {
                    return Ok("Success");
                }
                else
                {
                    return Ok("Failed");
                }



            }
            catch (Exception ex)
            {


                return InternalServerError();
            }

        }

        //[ActionName("SubmitPaymentListStatus")]
        //[HttpPost]
        //public IHttpActionResult SubmitPaymentListStatus([FromBody]SubmitPaymentListStatus getpaymentlistFilter)
        //{
        //    try
        //    {
        //        SubmitPaymentListStatusResponse res = new SubmitPaymentListStatusResponse();

        //        var d = db.Database.SqlQuery<SubmitPaymentListStatusResponse>("usp_SubmitPaymentListStatus @TokenNumber,@EmployeeID,@ExerciseRequestID,@Status,@Remarks",
        //            new SqlParameter("TokenNumber", getpaymentlistFilter.TokenNumber),
        //            new SqlParameter("EmployeeID", getpaymentlistFilter.EmployeeID),
        //            new SqlParameter("ExerciseRequestID", getpaymentlistFilter.ExerciseRequestID != null ? getpaymentlistFilter.ExerciseRequestID : 0),
        //            new SqlParameter("Status", getpaymentlistFilter.Status),
        //            new SqlParameter("Remarks", DbNullable(getpaymentlistFilter.Remarks))
        //            ).ToList();

        //        //Insert Notification for status  'E':'Acknowledge ','R': "Rejected", 'O': "Re-Submission",'A': 'Approved'

        //        //For trust to employee : { { Trust} } has been { { action} } for exercise request number { { exercise request number} }
        //        // acknowledged payment b details/approved details/rejected details/resubmitted details 
        //        // created annexure/created DI Slip
        //        var exe = db.EmployeeExerciseForms.Where(e => e.ID == getpaymentlistFilter.ExerciseRequestID).SingleOrDefault();
        //        var empN = db.EmployeeMasters.Where(x => x.EmpID == getpaymentlistFilter.EmployeeID).SingleOrDefault();
        //        if (getpaymentlistFilter.Status == "E")
        //        {                   
        //            var message = "Trust has been acknowledged payment details for request number " + exe.ExerciseNumber + " !!";
        //            notify(message, "E", DateTime.Now, empN.Id, 0, false, false);
        //        }
        //        if (getpaymentlistFilter.Status == "R")
        //        {                   
        //            var message = "Trust has been rejected payment for request number " + exe.ExerciseNumber + " Reason : " +getpaymentlistFilter.Remarks+" !!";
        //            notify(message, "R", DateTime.Now, empN.Id, 0, false, false);                    
        //        }
        //        if (getpaymentlistFilter.Status == "O")
        //        {
        //            var message = "Please Re-Submit you request.Trust has been rejected payment for request number " + exe.ExerciseNumber + " Reason : " + getpaymentlistFilter.Remarks + " !!";
        //            notify(message, "O", DateTime.Now, empN.Id, 0, false, false);
        //        }

        //        if (getpaymentlistFilter.Status == "A")
        //        {
        //            var message = "Trust has been approved payment for request number " + exe.ExerciseNumber + " !!";
        //            notify(message, "A", DateTime.Now, empN.Id, 0, false, false);
        //        }
        //        res.ExerciseID = d[0].ExerciseID;//getpaymentlistFilter.ExerciseRequestID;
        //        res.Message = d[0].Message;//getpaymentlistFilter.Status + "ed Successfully";
        //        return Ok(res);

        //    }
        //    catch (Exception ex)
        //    {
        //        var ListResp = new PaymentListResponse()
        //        {
        //            ResponseData = null,
        //            Message = "Some error occurred while processing the request" + ex.Message
        //        };

        //        return Content(HttpStatusCode.InternalServerError, ListResp);
        //    }

        //} 

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("SubmitPaymentListStatus")]
        [HttpPost]
        public IHttpActionResult SubmitPaymentListStatus([FromBody] SubmitPaymentListStatus_req getpaymentlistFilter)
        {
            try
            {
                var ListResp = new SubmitPaymentListStatusResponseNew();
                string msg = string.Empty;
                AlertInfo ai = new AlertInfo();
                MRiseDetResponse mRiseDetResponse = new MRiseDetResponse();
                bool sendMRise = true;
                // List<SubmitPaymentListStatus_Resp> objresp = new List<SubmitPaymentListStatus_Resp>();
                //SubmitPaymentListStatus_Resp objresp = new SubmitPaymentListStatus_Resp();

                //    objresp.objSubmitPaymentListStatusResponse = new List<SubmitPaymentListStatusResponse>();

                foreach (var item in getpaymentlistFilter.ExerciseList)
                {
                    var d = db.Database.SqlQuery<SubmitPaymentListStatusResponse>("usp_SubmitPaymentListStatus @TokenNumber,@EmployeeID,@ExerciseRequestID,@Status,@ExercisedStatus,@PerquisiteStatus,@ExerciseRemarks,@PerquisiteRemarks",
                   new SqlParameter("TokenNumber", getpaymentlistFilter.TokenNumber),
                   new SqlParameter("EmployeeID", item.EmployeeID),
                   new SqlParameter("ExerciseRequestID", item.ExerciseRequestID != null ? item.ExerciseRequestID : 0),
                   new SqlParameter("Status", getpaymentlistFilter.Status),
                   new SqlParameter("ExercisedStatus", DbNullable(getpaymentlistFilter.ExercisedStatus)),
                   new SqlParameter("PerquisiteStatus", DbNullable(getpaymentlistFilter.PerquisiteStatus)),
                   new SqlParameter("ExerciseRemarks", DbNullable(getpaymentlistFilter.ExercisedRemarks)),
                   new SqlParameter("PerquisiteRemarks", DbNullable(getpaymentlistFilter.PerquisiteRemarks))

                   ).ToList();

                    var exe = db.EmployeeExerciseForms.Where(e => e.ID == item.ExerciseRequestID).SingleOrDefault();
                    var empN = db.EmployeeMasters.Where(x => x.EmpID == item.EmployeeID).SingleOrDefault();
                    if (getpaymentlistFilter.Status == "E")
                    {
                        var message = "Trust has been acknowledged payment details for request number " + exe.ExerciseNumber + " !!";
                        notify(message, "E", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferE");


                        // [Start] Mrise

                    //    ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertDetails @ExerciseId, @Type",
                    //                 new SqlParameter("ExerciseId", item.ExerciseRequestID),
                    //                 new SqlParameter("Type", "ShareTransferE")).FirstOrDefault();



                    //    mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity,@TokenNumber",
                    //new SqlParameter("Activity", "MESOP Application Form In Order"),
                    //          new SqlParameter("TokenNumber", ai.TokenNumber)).FirstOrDefault();

                    //    if (mRiseDetResponse != null)
                    //    {
                    //        if (mRiseDetResponse.isMnM == true)
                    //        {

                    //            string content = mRiseDetResponse.Content.Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", DateTime.Now.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", Convert.ToString(ai.Options));
                    //            bool mrise = MriseAuth.GetServiceResponse(getpaymentlistFilter.TokenNumber,
                    //           Convert.ToInt32(item.ExerciseRequestID), mRiseDetResponse.Identifier, content);

                    //        }
                    //    }
                       
                        //[End] MRise

                    }
                    if (getpaymentlistFilter.Status.Trim() == "R")
                    {
                        db.Database.ExecuteSqlCommand(
                       "usp_reverseOptions @ExerciseId",
                       new SqlParameter("ExerciseId", item.ExerciseRequestID ?? 0));

                        var message = "Trust has been rejected payment for request number " + exe.ExerciseNumber + " Reason : " + getpaymentlistFilter.ExercisedRemarks + " !!";
                        notify(message, "R", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferR");
                    }
                    if (getpaymentlistFilter.Status == "O")
                    {
                        var message = "Please Re-Submit you request.Trust has been rejected payment for request number " + exe.ExerciseNumber + " Reason : " + getpaymentlistFilter.ExercisedRemarks + " !!";
                        notify(message, "O", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferO");

                        // [Start] Mrise

                    //    ai = db.Database.SqlQuery<AlertInfo>("usp_getAlertDetails @ExerciseId, @Type",
                    //                 new SqlParameter("ExerciseId", exe.ID),
                    //                 new SqlParameter("Type", "ShareTransferO")).FirstOrDefault();

                    //    mRiseDetResponse = db.Database.SqlQuery<MRiseDetResponse>("[dbo].[GetMRiseDet] @Activity,@TokenNumber",
                    //new SqlParameter("Activity", "MESOP Application Form Discrepancy"),
                    //          new SqlParameter("TokenNumber", ai.TokenNumber)).FirstOrDefault();

                    //    if (mRiseDetResponse != null)
                    //    {
                    //       if (mRiseDetResponse.isMnM == true)
                    //        {
                    //            string content = mRiseDetResponse.Content.Replace("_FORMNO_", ai.FromNo).Replace("_FORMDATE_", DateTime.Now.ToString("dd-MM-yyyy")).Replace("_OPTIONS_", Convert.ToString(ai.Options));
                    //            bool mrise = MriseAuth.GetServiceResponse(getpaymentlistFilter.TokenNumber, Convert.ToInt32(item.ExerciseRequestID), mRiseDetResponse.Identifier, content);

                    //        }
                    //    }

                        //[End] MRise
                    }

                    if (getpaymentlistFilter.Status == "A")
                    {
                        var message = "Trust has been approved payment for request number " + exe.ExerciseNumber + " !!";
                        notify(message, "A", DateTime.Now, empN.Id, 0, false, false);
                        ListResp.alertResponse = SendAlert(exe.ID, "ShareTransferA");
                    }

                    msg = d[0].Message;
                }

                ListResp.ID = "1";
                ListResp.Message = msg;
                return Ok(ListResp);



            }
            catch (Exception ex)
            {
                var ListResp = new SubmitPaymentListStatusResponse()
                {
                    ID = "0",
                    Message = "Failed"
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        public static SqlString DbNullable(string t)
        {
            if (t == null)
            {
                return SqlString.Null;
            }
            else
            {
                return t;
            }
        }

        [HttpPost, ActionName("Get_Form_C")]
        public IHttpActionResult Get_Form_C()
        {
            var ListResponse = new Models.ListResponse();
            try
            {
                string FilePath = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("FormC_Path");
                string FileName = WebConfigurationManager.AppSettings["FormC_Name"];
                string path = System.Web.Hosting.HostingEnvironment.MapPath("~/" + FilePath + "/" + FileName);

                if (path != null)
                {
                    ListResponse.ID = 1;
                    ListResponse.ResponseData = path;
                    ListResponse.Message = "Success";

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
            catch (Exception ex)
            {
                ListResponse = new Models.ListResponse()
                {
                    ID = 0,
                    ResponseData = null,
                    Message = "Some error occurred while processign the request" + " " + ex.Message
                };
                return Content(HttpStatusCode.InternalServerError, ListResponse);
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetExerciseCertificateDetails")]
        [HttpPost]
        public IHttpActionResult GetExerciseCertificateDetails([FromBody] ExerciseCertificateDetailsRequest request)
        {
            try
            {
                ExerciseCertificateDetails ecd = new ExerciseCertificateDetails();
                var command = db.Database.Connection.CreateCommand();
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.CommandText = "[dbo].[usp_GetExercisableLapsedCancelled]";
                command.Parameters.Add(new SqlParameter("Token", request.Token));
                db.Database.Connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    ecd.EmployeeDetails = ((IObjectContextAdapter)db)
                            .ObjectContext
                            .Translate<IndividualOptionSummaryEmployeeDetails>(reader)
                            .FirstOrDefault();
                    reader.NextResult();

                    ecd.VestingAndExerciseDetails =
                        ((IObjectContextAdapter)db)
                            .ObjectContext
                            .Translate<VestingAndExerciseDetails>(reader)
                            .ToList();

                    reader.NextResult();

                    ecd.ExerciseDetails =
                        ((IObjectContextAdapter)db)
                            .ObjectContext
                            .Translate<ExerciseDetails>(reader)
                            .ToList();


                }
                db.Database.Connection.Close();
                return Ok(ecd);

            }
            catch (Exception ex)
            {

                return InternalServerError();
            }

        }

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("GetPaymentListAcknowledge")]
        [HttpPost]
        public IHttpActionResult GetPaymentListAcknowledge([FromBody] PaymentListAcknowledge getpaymentlistFilter)
        {
            try
            {
                List<PayementListGetNew> paylist = new List<PayementListGetNew>();
                PaymentListResponse objPaymentListResponse = new PaymentListResponse();
                var lotResult = db.Database.SqlQuery<string>("select top 1 LotName as LastLotNumber from LotMaster order by CreatedOn desc").FirstOrDefault();
                objPaymentListResponse.LastLotNumber = lotResult;

                var d = db.Database.SqlQuery<PayementListGetNew>("usp_getPaymentListDetails_Acknowledge @TokenNumber,@Status",
                    new SqlParameter("TokenNumber", getpaymentlistFilter.TokenNumber),
                    new SqlParameter("Status", getpaymentlistFilter.Status)
                    ).ToList();


                if (d != null)
                {
                    var pd = new List<PaymentDetails>();
                    foreach (var o in d)
                    {
                        o.SchemeName = db.Database.SqlQuery<string>("usp_getExercisedSchemes @ExerciseId",
                     new SqlParameter("ExerciseId", o.ExerciseRequestID)).ToList();
                        List<long?> optionsCount = db.Database.SqlQuery<long?>("usp_getExercisedOptions @ExerciseId",
                     new SqlParameter("ExerciseId", o.ExerciseRequestID)).ToList();
                        if (optionsCount != null)
                        {
                            if (optionsCount.Count > 0)
                            {
                                o.OptionsOpted = optionsCount[0];
                            }
                        }

                        pd.Add(new PaymentDetails
                        {
                            Mode = o.Mode,
                            BankName = o.BankName,
                            InstrumentNumber = o.InstrumentNumber,
                            InstrumentType = o.InstrumentType,
                            ChequeDate = o.ChequeDate,
                            ChequeImage = o.ChequeImage,

                        });

                        if (!paylist.Any(item => item.ExerciseRequestID == o.ExerciseRequestID))
                        {
                            paylist.Add(new PayementListGetNew
                            {
                                ExerciseRequestID = o.ExerciseRequestID,
                                SchemeId = o.SchemeId,
                                EmpID = o.EmpID,
                                EmpName = o.EmpName,
                                ExerciseNumber = o.ExerciseNumber,
                                SchemeCode = o.SchemeCode,
                                SchemeName = o.SchemeName,
                                DateofTransaction = o.DateofTransaction,
                                TypeofPayment = o.TypeofPayment,
                                Amount = o.Amount,
                                ModeofPayment = o.ModeofPayment,
                                Status = o.Status,
                                objPaymentresp = pd,
                                Remarks = o.Remarks,
                                ExerciseDate = o.ExerciseDate.Value.Date,
                                GrantOptionId = o.GrantOptionId,
                                InternetPaymentCharges = o.InternetPaymentCharges,
                                isOfferedPricePaid = o.isOfferedPricePaid,
                                isPerquisiteTaxPaid = o.isPerquisiteTaxPaid,
                                MarketPrice = o.MarketPrice,
                                OfferedPrice = o.OfferedPrice,
                                OptionsOpted = o.OptionsOpted,
                                PerquesitePaymentMethod = o.PerquesitePaymentMethod,
                                PerquisiteTax = o.PerquisiteTax,
                                Entity = o.Entity,
                                SBU = o.SBU,
                                DPIDNo = o.DPIDNo,
                                ClientID = o.ClientID,
                                AccountNo = o.AccountNo,
                                DPName = o.DPName,
                                ExercisePrice = o.ExercisePrice,
                                ApplicationFormMode = o.ApplicationFormMode,
                                ExerciseAmount = o.ExerciseAmount,
                                MNMISIN = o.MNMISIN
                            });
                        }
                        else
                        {
                            pd = new List<PaymentDetails>();
                        }
                    }


                    if (paylist.Count > 0)
                    {
                        int iPageSize = 10;
                        var PagedData = paylist.OrderByDescending(c => c.DateofTransaction).Skip((int.Parse(getpaymentlistFilter.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                        objPaymentListResponse.ResponseData = paylist;
                        objPaymentListResponse.count = paylist.Count;
                        objPaymentListResponse.Message = "Success";
                    }
                    else
                    {
                        objPaymentListResponse.ResponseData = null;
                        objPaymentListResponse.count = 0;
                        objPaymentListResponse.Message = "Data not found";
                    }
                }
                else
                {
                    objPaymentListResponse.ResponseData = null;
                    objPaymentListResponse.count = 0;
                    objPaymentListResponse.Message = "Data not found";

                }
                return Ok(objPaymentListResponse);

            }
            catch (Exception ex)
            {
                var ListResp = new PaymentListResponse()
                {
                    ResponseData = null,
                    Message = "Some error occurred while processing the request" + ex.Message
                };

                return Content(HttpStatusCode.InternalServerError, ListResp);
            }

        }

        //Sprint 2 grant list

        [HttpPost, ActionName("GetExerciseGrantOptionsList")]
        public IHttpActionResult GetExerciseGrantOptionsList([FromBody] ExercisableGrantOptionsListRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<ExercisableGrantOptionsList> response = db.Database.SqlQuery<ExercisableGrantOptionsList>("usp_ExercisableGrantList @TokenNumber",
                             new SqlParameter("TokenNumber", request.TokenNumber)).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        //Sprint 2 grant list

        //[START] DownloadForm

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [HttpPost, ActionName("DownloadApplicationForm")]
        public IHttpActionResult DownloadApplicationForm(HttpRequestMessage requestMessage,
           [FromBody] DownloadForm req)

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
                        try
                        {
                            using (var db = new esopdbEntities())
                            {


                                var command = db.Database.Connection.CreateCommand();

                                foreach (string exno in req.ExerciseNumber)
                                {
                                    command.CommandText = "[dbo].[USP_GetEmployeeInfoWithBeneficiary]";// + req.year+","+ req.month+","+ req.tokenid;
                                    command.CommandType = CommandType.StoredProcedure;
                                    DbParameter param = command.CreateParameter();
                                    param.ParameterName = "@ExerciseID";
                                    param.DbType = DbType.String;
                                    param.Direction = ParameterDirection.Input;
                                    param.Value = req.ExerciseNumber;

                                    command.Parameters.Add(param);

                                    db.Database.Connection.Open();
                                    var reader = command.ExecuteReader();

                                    var employeesInfos = new List<EmployeesInfoNew>();
                                    employeesInfos = ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<EmployeesInfoNew>(reader).ToList();

                                    reader.NextResult();
                                    var schemeDetails = new List<SchemeDetailsNew>();
                                    schemeDetails = ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<SchemeDetailsNew>(reader).ToList();

                                    reader.NextResult();
                                    var exerciseMode = new List<Exercise_Perquesite_Mode>();
                                    exerciseMode = ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<Exercise_Perquesite_Mode>(reader).ToList();

                                    reader.NextResult();
                                    var beneficiaryInfo = new List<BeneficiaryInfo>();
                                    beneficiaryInfo = ((IObjectContextAdapter)db)
                                    .ObjectContext
                                    .Translate<BeneficiaryInfo>(reader).ToList();
                                    if (beneficiaryInfo != null)
                                    {
                                        if (beneficiaryInfo.Count == 2)
                                        {
                                            employeesInfos[0].ExerciseBeneficiaryAccount = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryAccountName).FirstOrDefault();
                                            employeesInfos[0].PrequisiteBeneficiaryAccount = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryAccountName).FirstOrDefault();
                                            employeesInfos[0].PrequisiteBeneficiaryEntityName = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryEntityName).FirstOrDefault();
                                            employeesInfos[0].ExerciseBeneficiaryAccountNumber = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryAccountNumber).FirstOrDefault();
                                            employeesInfos[0].PrequisiteBeneficiaryAccountNumber = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryAccountNumber).FirstOrDefault();
                                            employeesInfos[0].ExerciseBeneficiaryIFSCCode = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryIFSCCode).FirstOrDefault();
                                            employeesInfos[0].PrequisiteBeneficiaryIFSCCode = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryIFSCCode).FirstOrDefault();
                                            employeesInfos[0].ExerciseBeneficiaryMICRCode = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryMICRCode).FirstOrDefault();
                                            employeesInfos[0].PrequisiteBeneficiaryMICRCode = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryMICRCode).FirstOrDefault();
                                            employeesInfos[0].ExerciseBeneficiaryBankName = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BankName).FirstOrDefault();
                                            employeesInfos[0].PrequisiteBeneficiaryBankName = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BankName).FirstOrDefault();
                                        }
                                    }

                                    employeesInfos.FirstOrDefault().ListSchemes = schemeDetails;
                                    employeesInfos.FirstOrDefault().List_Exercise_Perquesite_Mode = exerciseMode;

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
                                        //   return Ok(response);
                                    }
                                    else
                                    {
                                        var response = new
                                        {
                                            ID = 2,
                                            Message = "Failed",
                                            ResponseData = "",
                                        };
                                        // return Ok(response);
                                    }
                                }


                            }
                        }
                        catch (Exception ex)
                        {
                            return InternalServerError(ex);
                        }

                        // return Ok(response);


                    }


                }
                else
                {
                    return BadRequest();
                }


                return Ok("Success");
            }

        }
        //[END] DownloadForm

    }
}

