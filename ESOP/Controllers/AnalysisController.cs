using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.FMVBindingModel;

namespace ESOP.Controllers
{
   [BasicAuthantication]
   [BasicAction]
    [AllRolesAuthorization(new int[] { 1, 3, 2,4,5,6,7, 8, 9, 10, 11 })]
    public class AnalysisController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("GetTaxSimulatorDetails")]
        [HttpPost]
        public IHttpActionResult GetTaxSimulatorDetails([FromBody] TaxSimulatorDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    TaxSimulatorDetailsResponse response = new TaxSimulatorDetailsResponse();
                    response = db.Database.SqlQuery<TaxSimulatorDetailsResponse>("usp_GetTaxSimulatorDetails @PerqValue, @Token",
                             new SqlParameter("PerqValue", request.PerquisiteValue),
                             new SqlParameter("Token", request.Token)
                             ).FirstOrDefault();

                    return Ok(response);
                }
                catch(Exception ex)
                {
                    return InternalServerError();
                }

                    
            }

        }

        [ActionName("CalculateTaxSimulatorDetails")]
        [HttpPost]
        public IHttpActionResult CalculateTaxSimulatorDetails([FromBody] CalculateTaxSimulatorDetailsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    CalculateTaxSimulatorDetailsResponse response = new CalculateTaxSimulatorDetailsResponse();
                    response = db.Database.SqlQuery<CalculateTaxSimulatorDetailsResponse>("usp_CalculateTaxSimulatorDetails @PerqValue,@OtherIncome, @Token",
                             new SqlParameter("PerqValue", request.PerquisiteValue),
                             new SqlParameter("OtherIncome", request.OtherIncome),
                             new SqlParameter("Token", request.Token)
                             ).FirstOrDefault();

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }


            }

        }

        [ActionName("GetAnalysis")]
        [HttpPost]
        public IHttpActionResult GetAnalysis(HttpRequestMessage requestMessage, [FromBody] GetAnalysis getAnalysis)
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
                    if (r.ElementAt(0) != getAnalysis.EmpCode)
                    {
                        return BadRequest();
                    }
                    else
                    {
                        AnalysisModel analysisModel = new AnalysisModel();
                        analysisModel.AnalysisDetails = new List<AnalysisDetails>();
                        var rsumapping = db.RSUGrantMappings.Where(x => x.TokenNumber == getAnalysis.EmpCode).Select(x => new { GrantOptionId = x.GrantOptionId, OptionsGranted = x.OptionsGranted, schemeId = x.SchemeID }).ToList();
                        foreach (var item in rsumapping)
                        {
                            AnalysisDetails analysisDetails = new AnalysisDetails();
                            analysisDetails.GrantOptionId = item.GrantOptionId;
                            analysisDetails.OptionsGranted = Convert.ToDecimal(item.OptionsGranted);
                            analysisDetails.ExercisePrice = Convert.ToDecimal(db.SchemeMasters.Where(o => o.SchemeID == item.schemeId).FirstOrDefault().ExercisePrice);
                            analysisDetails.SchemeId = Convert.ToInt32(item.schemeId);

                            analysisDetails.VestingsSchedule = new List<Vesting>();
                            var VestingList = db.SchemeVestingMappings.Where(x => x.SchemeID == item.schemeId).Select(x => new { Months = x.Months, Percentage = x.Percentage, LapseDate = x.LapseDate }).ToList();
                            foreach (var vesting in VestingList)
                            {
                                Vesting vest = new Vesting();
                                vest.Percentage = Convert.ToDecimal(vesting.Percentage);
                                vest.Months = Convert.ToDecimal(vesting.Months);
                                vest.LapseDate = Convert.ToDateTime(vesting.LapseDate);
                                //vest.ExercisePrice = Convert.ToDecimal(vesting.ExercisePrice);
                                analysisDetails.VestingsSchedule.Add(vest);
                            }
                            analysisModel.AnalysisDetails.Add(analysisDetails);
                        }
                        var stock = db.StockDatas.OrderByDescending(x => x.Date).Select(x => new { date = x.Date, marketprice = x.Close }).FirstOrDefault();
                        //decimal _fmv = db.Database.SqlQuery<decimal>("USP_GET_MarketPrice").FirstOrDefault();
                        // var _fmvdetails = db.Database.SqlQuery<AnalysisModel>("USP_GET_MarketPrice").ToList();

                        var d = db.Database.SqlQuery<AnalysisModel>("USP_GET_MarketPriceDetails").ToList();
                        if (d != null)
                        {
                            analysisModel.IsCurrentDateAvl = d[0].IsCurrentDateAvl;
                            analysisModel.FMVDate = d[0].FMVDate;
                            analysisModel.MarketPrice = d[0].MarketPrice;
                        }
                        else
                        {
                            analysisModel.IsCurrentDateAvl = false;
                            analysisModel.FMVDate = null;
                            analysisModel.MarketPrice = '0';
                        }
                        List<ValueForFMVR> lst = new List<ValueForFMVR>();
                        ValueForFMVR responseFMV = new ValueForFMVR();
                        lst = db.Database.SqlQuery<ValueForFMVR>("usp_getFMV").ToList();
                        if (lst != null)
                        {
                            if (lst.Count > 0)
                            {
                                analysisModel.IsCurrentDateAvl = d[0].IsCurrentDateAvl;
                                if (lst[0].FMVDate != null)
                                {
                                    analysisModel.FMVDate = lst[0].FMVDate;
                                }
                                if (lst[0].FMV != null)
                                {
                                    analysisModel.MarketPrice = lst[0].FMV ?? analysisModel.MarketPrice;
                                }

                            }
                        }

                        //Shannan new fmv logic
                        //var d = db.Database.SqlQuery<AnalysisModel>("USP_GET_MarketPriceDetails").ToList();
                        //if (d != null)
                        //{
                        //    analysisModel.IsCurrentDateAvl = d[0].IsCurrentDateAvl;
                        //    analysisModel.FMVDate = d[0].FMVDate;
                        //    analysisModel.MarketPrice = d[0].MarketPrice;
                        //}
                        //else
                        //{
                        //    analysisModel.IsCurrentDateAvl = false;
                        //    analysisModel.FMVDate = null;
                        //    analysisModel.MarketPrice = '0';
                        //}



                        analysisModel.SellDate = stock.date;
                        //analysisModel.MarketPrice = stock.marketprice;
                        // analysisModel.MarketPrice = _fmv;

                        return Ok(analysisModel);
                    }
                }
                else
                {
                    return BadRequest();
                }
            }
        }

        [ActionName("GetAnalysisDetail")]
        [HttpPost]
        public IHttpActionResult GetAnalysisDetail([FromBody] List<GetAnalysisOption> getAnalysisOptionList)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<AnalysisNetGainNew> analysisNetGainsList = new List<AnalysisNetGainNew>();
                Converter c = new Converter();
                foreach (var item in getAnalysisOptionList)
                {
                    //Shannan to get static tax from DB with tax group
                    double taxrate = 31.2;
                    List<double> taxrates = db.Database.SqlQuery<double>("sp_getEmpTax @EmpId",
                         new SqlParameter("EmpId", item.TokenNumber)).ToList();
                    if (taxrates != null)
                    {
                        if (taxrates.Count > 0)
                        {
                            taxrate = taxrates[0];
                        }
                    }

                    AnalysisNetGainNew analysisNetGain = new AnalysisNetGainNew();
                    analysisNetGain.GrantOptionId = item.GrantOptionId;
                    analysisNetGain.UserName = item.UserName;
                    analysisNetGain.GainPreTax = 0;
                    analysisNetGain.Tax = 0;
                    //decimal MP = db.StockDatas.OrderByDescending(x => x.Date).Select(x => x.Close).FirstOrDefault();
                    decimal MP;
                    decimal BP;
                    decimal SP;

                    if (item.MarketPrice.HasValue)
                    {
                        //if (item.MarketPrice != 0)
                        //{
                        //    MP = item.MarketPrice.Value;
                        //}
                        //else
                        //{
                        // MP = db.StockDatas.OrderByDescending(x => x.Date).Select(x => x.Close).FirstOrDefault();
                        //string Prev_Day = DateTime.Now.ToString("yyyy-MM-dd"); 
                        //var p = db.FMVDetails.Where(x => Convert.ToString(x.CreatedDate) == Prev_Day).Select(x => x.FMV).Single();
                        FMVStatus objFMVStatus = new FMVStatus();

                        var _fmv = db.Database.SqlQuery<AnalysisModel>("USP_GET_MarketPriceDetails").ToList();
                        if (_fmv != null)
                        {
                            MP = _fmv[0].MarketPrice;
                            analysisNetGain.IsCurrentDateAvl = _fmv[0].IsCurrentDateAvl;
                            analysisNetGain.FMVDate = _fmv[0].FMVDate;
                        }
                        else
                        {
                            objFMVStatus.message = "Failed";
                            return Ok(objFMVStatus);
                        }
                        List<ValueForFMVR> lst = new List<ValueForFMVR>();
                        ValueForFMVR responseFMV = new ValueForFMVR();
                        lst = db.Database.SqlQuery<ValueForFMVR>("usp_getFMV").ToList();
                        if (lst != null)
                        {
                            if (lst.Count > 0)
                            {
                                analysisNetGain.IsCurrentDateAvl = _fmv[0].IsCurrentDateAvl;
                                if (lst[0].FMVDate != null)
                                {
                                    analysisNetGain.FMVDate = lst[0].FMVDate;
                                }
                                if (lst[0].FMV != null)
                                {
                                    analysisNetGain.MarketPrice = lst[0].FMV ?? analysisNetGain.MarketPrice;
                                    MP = analysisNetGain.MarketPrice;
                                }
                                if (lst[0].LastWorkingMarketClosing)
                                {
                                    analysisNetGain.IsCurrentDateAvl = false;
                                }
                                else
                                {
                                    analysisNetGain.IsCurrentDateAvl = true;
                                }
                            }
                        }
                        //}
                    }
                    else
                    {
                        MP = db.StockDatas.OrderByDescending(x => x.Date).Select(x => x.Close).FirstOrDefault();
                    }
                    // var b = db.EmployeeMasters.Where(z => z.EmpID == analysisNetGain.UserName).Select(z => z.EmpIncome).SingleOrDefault();
                    decimal EmpIncome = Convert.ToDecimal(db.EmployeeMasters.Where(x => x.LoginID == analysisNetGain.UserName).Select(x => x.EmpIncome).SingleOrDefault());
                    // decimal EmpIncome = Convert.ToDecimal(inc);
                    //SP = Math.Ceiling(item.NoOfOption * MP);
                    //BP = Math.Ceiling(item.ExercisePrice * (item.NoOfOption / (item.BonusPercent > 1 ? 2 : 1)));
                    SP = Math.Round(item.NoOfOption * MP, 0, MidpointRounding.AwayFromZero);
                    BP = Math.Round(item.ExercisePrice * item.NoOfOption, 0, MidpointRounding.AwayFromZero);
                    decimal PerquesiteValue = (SP - BP);

                    //Shannan to get static tax from DB with tax group
                    //decimal taxper = Convert.ToDecimal(0.0);
                    decimal taxper = Convert.ToDecimal(taxrate);

                    EmpIncome += PerquesiteValue;

                    //Shannan to get static tax from DB with tax group
                    //// if(income < 5000000)
                    //if (EmpIncome < 5000000)
                    //{
                    //    taxper = Convert.ToDecimal(31.2);
                    //}
                    ////else if (income > 5000000 && income < 10000000)
                    //else if (EmpIncome > 5000000 && EmpIncome < 10000000)
                    //{
                    //    taxper = Convert.ToDecimal(34.32);
                    //}
                    ////   if (income > 10000000)
                    //if (EmpIncome > 10000000)
                    //{
                    //    taxper = Convert.ToDecimal(35.88);
                    //}


                    decimal PerquesiteTax = (PerquesiteValue * taxper) / 100;
                    //analysisNetGain.PerquisiteValue = Math.Ceiling(PerquesiteValue);
                    //analysisNetGain.PerquesiteTax = Math.Ceiling(PerquesiteTax);
                    analysisNetGain.PerquisiteValue = Math.Round(PerquesiteValue, 0, MidpointRounding.AwayFromZero);
                    analysisNetGain.PerquesiteTax = Math.Round(PerquesiteTax, 0, MidpointRounding.AwayFromZero);
                    analysisNetGain.OptionPrice = BP;
                    //analysisNetGain.Expense = BP + Math.Ceiling(PerquesiteTax);
                    //analysisNetGain.NetProfit = Math.Ceiling(SP - analysisNetGain.Expense);
                    analysisNetGain.Expense = BP + Math.Round(PerquesiteTax, 0, MidpointRounding.AwayFromZero);
                    analysisNetGain.NetProfit = Math.Round(SP - analysisNetGain.Expense, 0, MidpointRounding.AwayFromZero);

                    //Shannan to get static tax from DB with tax group
                    analysisNetGain.Tax = taxper;
                    analysisNetGain.ExerciseAmount = item.NoOfOption * item.ExercisePrice;

                    #region CheckPreclearanceApplied

                    var dtChkPrClr = new SqlParameter("Ck_Preclr_Applied", SqlDbType.Structured);
                    dtChkPrClr.Value = c.ToDataTable_S(analysisNetGain);
                    dtChkPrClr.TypeName = "dbo.udt_Check_Preclearance_AppliedNew";

                    SqlParameter[] parameters =
               {
                    dtChkPrClr,
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Input,
                        ParameterName = "TokenNumber",
                        Value = ((object)item.TokenNumber) ?? DBNull.Value
                    },

                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Input,
                        ParameterName = "ExerciseId",
                        Value =  ((object)item.ExerciseID) ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.Decimal,
                        Precision=18,
                        Scale=2,
                        Direction = ParameterDirection.Input,
                        ParameterName = "ExercisePrice",
                        Value = item.ExercisePrice //?? DBNull.Value
                    }
                };
                    //@SchemeId, @ExerciseDate, @ExerciseItemId, @ExerciseOptions
                    //@Ck_Preclr_Applied,
                    var result = db.Database.SqlQuery<CheckPreclearanceApplied>("usp_Check_Preclearance_Applied @Ck_Preclr_Applied,@TokenNumber, @ExerciseId,@ExercisePrice",
                                        parameters
                                        ).FirstOrDefault();
                    analysisNetGain.PreClearanceStatus = result;
                    #endregion
                    analysisNetGainsList.Add(analysisNetGain);
                }
                return Ok(analysisNetGainsList);
            }

        }

        //[ActionName("GetAnalysisDetailNew")]
        //[HttpPost]
        //public IHttpActionResult GetAnalysisDetailNew([FromBody] List<GetAnalysisOption> getAnalysisOptionList)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        List<AnalysisNetGainNew> analysisNetGainsList = new List<AnalysisNetGainNew>();
        //        Converter c = new Converter();
        //        DateTime FMVDate;
        //        decimal MP;
        //        bool IsCurrentDateAvl=true;

        //        //bool ValueForNRI = false;

        //        //ValueForNRI = db.Database.SqlQuery<bool>("CheckNRI @TokenNumber",
        //        //   new SqlParameter("TokenNumber", (object)getAnalysisOptionList[0].TokenNumber ?? DBNull.Value)
        //        //                    ).FirstOrDefault();




        //        ValueForFMVRNew lst = db.Database.SqlQuery<ValueForFMVRNew>("usp_getFMV").FirstOrDefault();
        //        if (lst != null)
        //        {
        //            FMVDate = lst.FMVDate;
        //            MP = lst.FMV;
        //            if (lst.LastWorkingMarketClosing)
        //                IsCurrentDateAvl = false;

        //            decimal TotalPerquisiteValue = 0;
        //            //to calculate tax rate new
        //            foreach (var item in getAnalysisOptionList)
        //            {
        //                decimal BPT;
        //                decimal SPT;
        //                SPT = Math.Round(item.NoOfOption * MP, 0, MidpointRounding.AwayFromZero);
        //                BPT = Math.Round(item.ExercisePrice * item.NoOfOption, 0, MidpointRounding.AwayFromZero);
        //                item.PerquesiteValue = Math.Round(SPT - BPT, 0, MidpointRounding.AwayFromZero);
        //                item.OptionPrice = BPT;
        //                item.SellingPrice = SPT;
        //                TotalPerquisiteValue += item.PerquesiteValue ?? 0;
        //            }
        //            NewTaxRate newtaxrate = db.Database.SqlQuery<NewTaxRate>("sp_getEmpTaxNew @EmpId, @PV",
        //                     new SqlParameter("EmpId", getAnalysisOptionList[0].TokenNumber),
        //                     new SqlParameter("PV", TotalPerquisiteValue)
        //                     ).FirstOrDefault();
        //            if (newtaxrate != null)
        //            {
        //                foreach (var item in getAnalysisOptionList)
        //                {
        //                    //Shannan to get static tax from DB with tax group
        //                    double taxrate = newtaxrate.TaxRate ?? 31.2;

        //                    AnalysisNetGainNew analysisNetGain = new AnalysisNetGainNew();
        //                    analysisNetGain.GrantOptionId = item.GrantOptionId;
        //                    analysisNetGain.UserName = item.UserName;
        //                    analysisNetGain.GainPreTax = 0;
        //                    analysisNetGain.Tax = 0;

        //                    //Shannan to get static tax from DB with tax group
        //                    //decimal taxper = Convert.ToDecimal(0.0);

        //                    decimal taxper = Convert.ToDecimal(taxrate);
        //                    decimal PTR = item.PerquesiteValue ?? 0;
        //                    decimal PerquesiteTax = (PTR * taxper) / 100;

        //                    //if (ValueForNRI == true)
        //                    //{
        //                    //    taxper = 0;
        //                    //     PTR =  0;
        //                    //    PerquesiteTax = 0;
        //                    //}


        //                    //else
        //                    //{
        //                        taxper = Convert.ToDecimal(taxrate);
        //                         PTR = item.PerquesiteValue ?? 0;
        //                         PerquesiteTax = (PTR * taxper) / 100;
        //                  //  }
        //                   // analysisNetGain.PerquisiteValue = Math.Ceiling(PerquesiteValue);
        //                    analysisNetGain.PerquesiteTax = Math.Ceiling(PerquesiteTax);
        //                     analysisNetGain.PerquisiteValue = item.PerquesiteValue ?? 0;// commented by arya 20/5

        //                    analysisNetGain.PerquisiteValue = PTR;
        //                    analysisNetGain.PerquesiteTax = Math.Round(PerquesiteTax, 0, MidpointRounding.AwayFromZero);
        //                    analysisNetGain.OptionPrice = item.OptionPrice ?? 0;
        //                    if(newtaxrate.OldTaxRate!=null)
        //                    {
        //                        analysisNetGain.TaxRateChange = true;
        //                        analysisNetGain.TaxChangeMessage = newtaxrate.NewTaxMessage;
        //                    }
        //                    else
        //                    {
        //                        analysisNetGain.TaxChangeMessage = "";
        //                        analysisNetGain.TaxRateChange = false;
        //                    }
        //                    analysisNetGain.LastWorkingMarketClosing = lst.LastWorkingMarketClosing;


        //                    //analysisNetGain.Expense = BP + Math.Ceiling(PerquesiteTax);
        //                    //analysisNetGain.NetProfit = Math.Ceiling(SP - analysisNetGain.Expense);
        //                    analysisNetGain.Expense = item.OptionPrice ?? 0 + Math.Round(PerquesiteTax, 0, MidpointRounding.AwayFromZero);
        //                    analysisNetGain.NetProfit = Math.Round(item.SellingPrice ?? 0 - analysisNetGain.Expense, 0, MidpointRounding.AwayFromZero);
        //                    analysisNetGain.FMVDate = FMVDate;
        //                    analysisNetGain.IsCurrentDateAvl = IsCurrentDateAvl;
        //                    analysisNetGain.MarketPrice = MP;
        //                    //Shannan to get static tax from DB with tax group
        //                    analysisNetGain.Tax = taxper;
        //                    analysisNetGain.ExerciseAmount = item.NoOfOption * item.ExercisePrice;

        //                    #region CheckPreclearanceApplied
        //                    var dtChkPrClr = new SqlParameter("Ck_Preclr_Applied", SqlDbType.Structured);
        //                    dtChkPrClr.Value = c.ToDataTable_S(analysisNetGain);
        //                    dtChkPrClr.TypeName = "dbo.udt_Check_Preclearance_AppliedNew";

        //                    SqlParameter[] parameters =
        //               {
        //            dtChkPrClr,
        //            new SqlParameter
        //            {
        //                SqlDbType = SqlDbType.VarChar,
        //                Direction = ParameterDirection.Input,
        //                ParameterName = "TokenNumber",
        //                Value = ((object)item.TokenNumber) ?? DBNull.Value
        //            },

        //            new SqlParameter
        //            {
        //                SqlDbType = SqlDbType.Int,
        //                Direction = ParameterDirection.Input,
        //                ParameterName = "ExerciseId",
        //                Value =  ((object)item.ExerciseID) ?? DBNull.Value
        //            },
        //            new SqlParameter
        //            {
        //                SqlDbType = SqlDbType.Decimal,
        //                Precision=18,
        //                Scale=2,
        //                Direction = ParameterDirection.Input,
        //                ParameterName = "ExercisePrice",
        //                Value = item.ExercisePrice //?? DBNull.Value
        //            }
        //        };
        //                    //@SchemeId, @ExerciseDate, @ExerciseItemId, @ExerciseOptions
        //                    //@Ck_Preclr_Applied,
        //                    var result = db.Database.SqlQuery<CheckPreclearanceApplied>("usp_Check_Preclearance_Applied @Ck_Preclr_Applied,@TokenNumber, @ExerciseId,@ExercisePrice",
        //                                        parameters
        //                                        ).FirstOrDefault();
        //                    analysisNetGain.PreClearanceStatus = result;
        //                    #endregion
        //                    analysisNetGainsList.Add(analysisNetGain);
        //                }


        //            }

        //        }
        //        return Ok(analysisNetGainsList);
        //    }

        //}


        [ActionName("GetAnalysisDetailNew")]
        [HttpPost]
        public IHttpActionResult GetAnalysisDetailNew([FromBody] List<GetAnalysisOption> getAnalysisOptionList)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                List<AnalysisNetGainNew> analysisNetGainsList = new List<AnalysisNetGainNew>();
                Converter c = new Converter();
                DateTime FMVDate;
                decimal MP;
                bool IsCurrentDateAvl = true;

                ValueForFMVRNew lst = db.Database.SqlQuery<ValueForFMVRNew>("usp_getFMV").FirstOrDefault();
                if (lst != null)
                {
                    FMVDate = lst.FMVDate;
                    MP = lst.FMV;
                    if (lst.LastWorkingMarketClosing)
                        IsCurrentDateAvl = false;

                    decimal TotalPerquisiteValue = 0;
                    //to calculate tax rate new
                    foreach (var item in getAnalysisOptionList)
                    {
                        decimal BPT;
                        decimal SPT;
                        SPT = Math.Round(item.NoOfOption * MP, 0, MidpointRounding.AwayFromZero);
                        BPT = Math.Round(item.ExercisePrice * item.NoOfOption, 0, MidpointRounding.AwayFromZero);
                        item.PerquesiteValue = Math.Round(SPT - BPT, 0, MidpointRounding.AwayFromZero);
                        item.OptionPrice = BPT;
                        item.SellingPrice = SPT;
                        TotalPerquisiteValue += item.PerquesiteValue ?? 0;
                    }
                    NewTaxRate newtaxrate = db.Database.SqlQuery<NewTaxRate>("sp_getEmpTaxNew @EmpId, @PV",
                             new SqlParameter("EmpId", getAnalysisOptionList[0].TokenNumber),
                             new SqlParameter("PV", TotalPerquisiteValue)
                             ).FirstOrDefault();
                    if (newtaxrate != null)
                    {
                        foreach (var item in getAnalysisOptionList)
                        {
                            //Shannan to get static tax from DB with tax group
                            double taxrate = newtaxrate.TaxRate ?? 31.2;

                            AnalysisNetGainNew analysisNetGain = new AnalysisNetGainNew();
                            analysisNetGain.GrantOptionId = item.GrantOptionId;
                            analysisNetGain.UserName = item.UserName;
                            analysisNetGain.GainPreTax = 0;
                            analysisNetGain.Tax = 0;

                            //Shannan to get static tax from DB with tax group
                            //decimal taxper = Convert.ToDecimal(0.0);
                            decimal taxper = Convert.ToDecimal(taxrate);
                            decimal PTR = item.PerquesiteValue ?? 0;
                            decimal PerquesiteTax = (PTR * taxper) / 100;
                            //analysisNetGain.PerquisiteValue = Math.Ceiling(PerquesiteValue);
                            //analysisNetGain.PerquesiteTax = Math.Ceiling(PerquesiteTax);
                            analysisNetGain.PerquisiteValue = item.PerquesiteValue ?? 0;
                            analysisNetGain.PerquesiteTax = Math.Round(PerquesiteTax, 0, MidpointRounding.AwayFromZero);
                            analysisNetGain.OptionPrice = item.OptionPrice ?? 0;
                            if (newtaxrate.OldTaxRate != null)
                            {
                                analysisNetGain.TaxRateChange = true;
                                analysisNetGain.TaxChangeMessage = newtaxrate.NewTaxMessage;
                            }
                            else
                            {
                                analysisNetGain.TaxChangeMessage = "";
                                analysisNetGain.TaxRateChange = false;
                            }
                            analysisNetGain.LastWorkingMarketClosing = lst.LastWorkingMarketClosing;


                            //analysisNetGain.Expense = BP + Math.Ceiling(PerquesiteTax);
                            //analysisNetGain.NetProfit = Math.Ceiling(SP - analysisNetGain.Expense);
                            analysisNetGain.Expense = item.OptionPrice ?? 0 + Math.Round(PerquesiteTax, 0, MidpointRounding.AwayFromZero);
                            analysisNetGain.NetProfit = Math.Round(item.SellingPrice ?? 0 - analysisNetGain.Expense, 0, MidpointRounding.AwayFromZero);
                            analysisNetGain.FMVDate = FMVDate;
                            analysisNetGain.IsCurrentDateAvl = IsCurrentDateAvl;
                            analysisNetGain.MarketPrice = MP;
                            //Shannan to get static tax from DB with tax group
                            analysisNetGain.Tax = taxper;
                            analysisNetGain.ExerciseAmount = item.NoOfOption * item.ExercisePrice;

                            #region CheckPreclearanceApplied
                            var dtChkPrClr = new SqlParameter("Ck_Preclr_Applied", SqlDbType.Structured);
                            dtChkPrClr.Value = c.ToDataTable_S(analysisNetGain);
                            dtChkPrClr.TypeName = "dbo.udt_Check_Preclearance_AppliedNew";

                            SqlParameter[] parameters =
                       {
                    dtChkPrClr,
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Input,
                        ParameterName = "TokenNumber",
                        Value = ((object)item.TokenNumber) ?? DBNull.Value
                    },

                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Input,
                        ParameterName = "ExerciseId",
                        Value =  ((object)item.ExerciseID) ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        SqlDbType = SqlDbType.Decimal,
                        Precision=18,
                        Scale=2,
                        Direction = ParameterDirection.Input,
                        ParameterName = "ExercisePrice",
                        Value = item.ExercisePrice //?? DBNull.Value
                    }
                };
                            //@SchemeId, @ExerciseDate, @ExerciseItemId, @ExerciseOptions
                            //@Ck_Preclr_Applied,
                            var result = db.Database.SqlQuery<CheckPreclearanceApplied>("usp_Check_Preclearance_Applied @Ck_Preclr_Applied,@TokenNumber, @ExerciseId,@ExercisePrice",
                                                parameters
                                                ).FirstOrDefault();
                            analysisNetGain.PreClearanceStatus = result;
                            #endregion
                            analysisNetGainsList.Add(analysisNetGain);
                        }


                    }

                }
                return Ok(analysisNetGainsList);
            }

        }

        [ActionName("RecalculateExercise")]
        [HttpPost]
        public IHttpActionResult RecalculateExercise([FromBody] GetAnalysisOptionNew objGetAnalysisOption)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    RecalculateSchemewise recalculateSchemewise = new RecalculateSchemewise();
                    recalculateSchemewise.ExerciseCalculationDetails = new List<RecalculateSchemes>();
                    var _fmv = db.Database.SqlQuery<AnalysisModel>("USP_GET_FMVDatewiseNew @ExerciseId",
                                     new SqlParameter("ExerciseId", objGetAnalysisOption.ExerciseID)).FirstOrDefault();
                    if (_fmv != null)
                    {
                        ValueForFMVR valueForFMVR = new ValueForFMVR();
                        valueForFMVR = db.Database.SqlQuery<ValueForFMVR>("usp_getFMVByDate @date_",
                                       new SqlParameter("date_", _fmv.FMVDate)).FirstOrDefault();
                        if (valueForFMVR != null)
                        {
                            recalculateSchemewise.FMVDate = valueForFMVR.FMVDate;
                            recalculateSchemewise.MarketPrice = valueForFMVR.FMV;
                            if (valueForFMVR.LastWorkingMarketClosing)
                            {
                                recalculateSchemewise.IsCurrentDateAvl = false;
                                recalculateSchemewise.FMVDate = _fmv.FMVDate;
                            }
                            else
                            {
                                recalculateSchemewise.IsCurrentDateAvl = true;
                            }
                        }

                    }
                    if (recalculateSchemewise.IsCurrentDateAvl == true)
                    {
                        recalculateSchemewise.ExerciseCalculationDetails = db.Database.SqlQuery<RecalculateSchemes>("usp_RecalculateNewFMV @ExerciseID, @NewFMV",
                         new SqlParameter("ExerciseID", objGetAnalysisOption.ExerciseID),
                         new SqlParameter("NewFMV", recalculateSchemewise.MarketPrice)).ToList();
                    }

                    return Ok(recalculateSchemewise);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }

        }
    }
}
