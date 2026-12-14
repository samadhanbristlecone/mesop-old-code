using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOP.Content
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 4, 7 })]
    public class ESOPSummaryController : ApiController
    {
        [ActionName("GetESOPSummaryList")]
        [HttpPost]
        public IHttpActionResult GetESOPSummaryList([FromBody]GetSummaryList getSummaryList)
        {
            esopdbEntities db = new esopdbEntities();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {   
                List<VestingHistory> VestingHistoryList = new List<VestingHistory>();
                var qw = db.RSUGrantMappings.Join(db.SchemeMasters, r => r.SchemeID, s => s.SchemeID, (r, s) => new
                {
                    schemeId = r.SchemeID,
                    //bhojtest
                    TokenNumber = r.TokenNumber,                    
                    GrantDate = r.AllocationDate,
                    SchemeName = s.SchemeName, 
                    ExercisePrice=s.ExercisePrice,
                    GrantOptionId = r.GrantOptionId,
                    CancelledOptions=r.CancelledOptions,
                    OptionsGranted = r.OptionsGranted
                }).Where(o=>o.TokenNumber.Contains(getSummaryList.EmpCode)).ToList();
                foreach (var item in qw)
                {
                    VestingHistory vs = new VestingHistory();
                    vs.GrantDate = Convert.ToDateTime(item.GrantDate);
                    vs.GrantOptionId = item.GrantOptionId;
                    vs.OptionsGranted = Convert.ToDecimal(item.OptionsGranted);
                    vs.ExercisePrice = Convert.ToDecimal(item.ExercisePrice);
                    vs.SchemeName = item.SchemeName;                    
                    vs.SchemeID = Convert.ToInt32(item.schemeId);
                    vs.TokenNumber = item.TokenNumber;
                    vs.CancelledOptions =Convert.ToInt32(item.CancelledOptions);

                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[usp_GetEsopSummaryList]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@TokenNumber";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = item.TokenNumber;

                    DbParameter param1 = command.CreateParameter();
                    param1.ParameterName = "@SchemeId";
                    param1.DbType = DbType.Int32;
                    param1.Direction = ParameterDirection.Input;
                    param1.Value = Convert.ToInt32(item.schemeId);

                    DbParameter param2 = command.CreateParameter();
                    param2.ParameterName = "@OptionsGranted";
                    param2.DbType = DbType.Decimal;
                    param2.Direction = ParameterDirection.Input;
                    param2.Value = Convert.ToDecimal(item.OptionsGranted);

                    command.Parameters.Add(param);
                    command.Parameters.Add(param1);
                    command.Parameters.Add(param2);

                    if (db.Database.Connection.State != ConnectionState.Open)
                    {
                        db.Database.Connection.Open();
                    }
                    var reader = command.ExecuteReader();

                    List<getVestDetails> getVD = new List<getVestDetails>();
                    getVD = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<getVestDetails>(reader).ToList();

                    //getVD=getVD.Select(o => { o.Unvested = (o.BonusPercent == null || o.BonusPercent == 0 ? 1 : o.BonusPercent) * (o.OptionsGranted - o.Exercised) - o.Vested; return o; }).ToList();
                    vs.Unvested = getVD[0].Unvested;
                    vs.Vested = getVD[0].Vested;

                    vs.Exercised = getVD[0].Exercised;

                    vs.Exerciseable = getVD[0].Exerciseable;
                   vs.FirstName= getVD[0].FirstName;
                    vs.Lastname = getVD[0].Lastname;
                    vs.OptionLapsed = getVD[0].OptionLapsed;

                   vs.OptionsGranted_B = getVD[0].OptionsGranted_B;
                    vs.VestedOptions_B = getVD[0].VestedOptions_B;
                    vs.Exerciseable_B = getVD[0].Exerciseable_B;
                    vs.Exercised_B = getVD[0].Exercised_B;
                    vs.UnvestedOptions_B = getVD[0].UnvestedOptions_B;

                    vs.VestingsSchedule = new List<Vesting>();
                    var schemeVesting = db.SchemeVestingMappings.Where(x => x.SchemeID == vs.SchemeID).Select(s => new { Months = s.Months, Percentage = s.Percentage, LapseDate=s.LapseDate,VestingDate=s.VestingDate }).ToList();
                    foreach (var scheme in schemeVesting)
                    {
                        Vesting vesting = new Vesting();
                        vesting.Months = Convert.ToDecimal(scheme.Months);
                        vesting.Percentage = Convert.ToDecimal(scheme.Percentage);
                        vesting.LapseDate = scheme.LapseDate.Value;
                        vesting.VestingDate = scheme.VestingDate.Value;//item.GrantDate;
                        vs.VestingsSchedule.Add(vesting);
                    }

                    VestingHistoryList.Add(vs);
                    vs.ExerciseDetails = new List<Vestingexcisable>();
                    var vestingOption = db.EmployeeExerciseForms.Where(x => x.TokenNumber == vs.TokenNumber && x.SchemeID == vs.SchemeID).Select(s => new
                    {
                        SchemeId = s.SchemeID,
                        TokenNumber = s.TokenNumber,
                        OptionsOpted = s.OptionsOpted,
                        MarketPrice = s.MarketPrice,
                        PerquisiteTax = s.PerquisiteTax,
                        ExerciseDate = s.ExerciseDate,
                        OfferedPrice = s.OfferedPrice,
                        approval = s.Approval,
                        remarks=s.Remarks
                    }).ToList();
                    foreach (var option in vestingOption)
                    {
                        Vestingexcisable vestingexcisable = new Vestingexcisable();
                        vestingexcisable.Approval = option.approval;
                        vestingexcisable.Remarks = option.remarks;
                        vestingexcisable.ExerciseDate = Convert.ToDateTime(option.ExerciseDate);
                        vestingexcisable.MarketPrice = Convert.ToDecimal(option.MarketPrice);
                        vestingexcisable.OfferedPrice = Convert.ToDecimal(option.OfferedPrice);
                        vestingexcisable.OptionsOpted = Convert.ToInt32(option.OptionsOpted);
                        vestingexcisable.PerquisiteTax = Convert.ToDecimal(option.PerquisiteTax);
                        vestingexcisable.SchemeID = Convert.ToInt32(option.SchemeId);
                        vestingexcisable.TokenNumber = option.TokenNumber;
                        vs.ExerciseDetails.Add(vestingexcisable);
                    }
                }
                return Ok(VestingHistoryList);
            }           
        }

        esopdbEntities db = new esopdbEntities();
        [ActionName("GetIndividualOptions")]
        [HttpPost]
        public IHttpActionResult GetIndividualOptions([FromBody] GetSummaryList getSummary)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                IndividualOptionsSummary individual = new IndividualOptionsSummary();
                var d = db.EmployeeMasters.Where(z => z.EmpID == getSummary.EmpCode).Select(s => new {
                    empID = s.EmpID,
                    empName = s.EmpName,
                    grade = s.Grade,
                    status = s.Status,
                    DoSeperation = s.DOSeperation
                }).SingleOrDefault();

                var gr = db.GradeMasters.Where(x => x.GradeID == d.grade).Select(gg => new { gradeDesc = gg.GradeDesc }).SingleOrDefault();
                var st = db.StatusMasters.Where(x => x.StatusID == d.status).Select(ss => new { statusDesc = ss.StatusDesc }).SingleOrDefault();
                if (d != null && gr !=null && st!=null)
                {
                    {
                        individual.EmpID = d.empID;
                        individual.EmpName = d.empName;
                        individual.Grade = gr.gradeDesc != null ? gr.gradeDesc.ToString() : " ";
                        individual.Status = st.statusDesc != null ? st.statusDesc.ToString() : " ";
                        individual.DOSeperation = d.DoSeperation;
                    }
                    var qw = db.RSUGrantMappings.Join(db.SchemeMasters, r => r.SchemeID, s => s.SchemeID, (r, s) => new
                    {
                        TokenNumber = r.TokenNumber,
                        schemeId = r.SchemeID,
                        GrantDate = r.AllocationDate,
                        SchemeName = s.SchemeName,
                        ExercisePrice = s.ExercisePrice,
                        GrantOptionId = r.GrantOptionId,
                        OptionsGranted = r.OptionsGranted
                    }).Where(o => o.TokenNumber == getSummary.EmpCode).ToList();
                    individual.vestingHistory = new List<VestingHistory>();
                    foreach (var item in qw)
                    {
                        VestingHistory vs = new VestingHistory();
                        vs.GrantDate = Convert.ToDateTime(item.GrantDate);
                        vs.GrantOptionId = item.GrantOptionId;
                        vs.OptionsGranted = Convert.ToDecimal(item.OptionsGranted);
                        vs.ExercisePrice = Convert.ToDecimal(item.ExercisePrice);
                        vs.SchemeName = item.SchemeName;
                        vs.SchemeID = Convert.ToInt32(item.schemeId);
                        vs.TokenNumber = item.TokenNumber;
                        vs.VestingsSchedule = new List<Vesting>();
                        var schemeVesting = db.SchemeVestingMappings.Where(x => x.SchemeID == vs.SchemeID).Select(s => new { Months = s.Months, Percentage = s.Percentage, LapseDate = s.LapseDate }).ToList();
                        foreach (var scheme in schemeVesting)
                        {
                            Vesting vesting = new Vesting();
                            vesting.Months = Convert.ToDecimal(scheme.Months);
                            vesting.Percentage = Convert.ToDecimal(scheme.Percentage);
                            vesting.LapseDate = Convert.ToDateTime(scheme.LapseDate);
                            vs.VestingsSchedule.Add(vesting);
                        }

                        vs.ExerciseDetails = new List<Vestingexcisable>();
                        var vestingOption = db.EmployeeExerciseForms.Where(x => x.TokenNumber == vs.TokenNumber && x.SchemeID == vs.SchemeID).Select(s => new
                        {
                            SchemeId = s.SchemeID,
                            TokenNumber = s.TokenNumber,
                            OptionsOpted = s.OptionsOpted,
                            MarketPrice = s.MarketPrice,
                            PerquisiteTax = s.PerquisiteTax,
                            ExerciseDate = s.ExerciseDate,
                            OfferedPrice = s.OfferedPrice,
                            approval = s.Approval,
                            remarks = s.Remarks
                        }).ToList();
                        foreach (var option in vestingOption)
                        {
                            Vestingexcisable vestingexcisable = new Vestingexcisable();
                            vestingexcisable.Approval = option.approval;
                            vestingexcisable.Remarks = option.remarks;
                            vestingexcisable.ExerciseDate = Convert.ToDateTime(option.ExerciseDate);
                            vestingexcisable.MarketPrice = Convert.ToDecimal(option.MarketPrice);
                            vestingexcisable.OfferedPrice = Convert.ToDecimal(option.OfferedPrice);
                            vestingexcisable.OptionsOpted = Convert.ToInt32(option.OptionsOpted);
                            vestingexcisable.PerquisiteTax = Convert.ToDecimal(option.PerquisiteTax);
                            vestingexcisable.SchemeID = Convert.ToInt32(option.SchemeId);
                            vestingexcisable.TokenNumber = option.TokenNumber;
                            vs.ExerciseDetails.Add(vestingexcisable);
                        }

                        individual.vestingHistory.Add(vs);
                    }

                    return Ok(individual);
                }
                else {
                    return Ok("No Record Found!!");
                }
            }
        }
    }
}