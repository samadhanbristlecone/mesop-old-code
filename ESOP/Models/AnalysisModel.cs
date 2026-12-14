using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class AnalysisModel
    {
        public List<AnalysisDetails> AnalysisDetails { get; set; }
        public decimal MarketPrice { get; set; }
        public DateTime SellDate { get; set; }
        public DateTime? FMVDate { get; set; }
        public bool IsCurrentDateAvl { get; set; }
       

        // public decimal FMV { get; set; }


    }

    public class GetAnalysisOptionNew
    {
        public int ExerciseID { get; set; }
    }

    public class RecalculateSchemewise
    {
        public bool? IsCurrentDateAvl { get; set; }
        public DateTime? FMVDate { get; set; }
        public decimal? MarketPrice { get; set; }
        public List<RecalculateSchemes> ExerciseCalculationDetails { get; set; }
    }

    public class RecalculateSchemes
    {
        public decimal? ExerciseAmount { get; set; }
        public string SchemeCode { get; set; }
        public decimal? Tax { get; set; }
        public decimal? PerquesiteTax { get; set; }
        public decimal? OptionPrice { get; set; }
        public decimal? NetProfit { get; set; }
        public int? OptionsOpted { get; set; }
        public decimal? PerquisiteValue { get; internal set; }
    }

    public class AnalysisDetails
    {
        public int SchemeId { get; set; }
        public string GrantOptionId { get; set; }
        public decimal ExercisePrice { get; set; }
        public decimal OptionsGranted { get; set; }
        public List<Vesting> VestingsSchedule { get; set; }
    }

    public class TaxSimulatorDetailsRequest
    {
        public decimal PerquisiteValue { get; set; }
        public string Token { get; set; }
    }
   
    public class TaxSimulatorDetailsResponse
    {
        public string RegimeSelected { get; set; }
        public double? TaxableIncomeBeforeESOP { get; set; }
        public double? ESOPPerquisiteValue { get; set; }
        public double? TotalTaxableIncome { get; set; }
        public double? TaxPayable { get; set; }
        public double? TaxDeductedSoFar { get; set; }
        public double? TaxRate { get; set; }
        public double? OldTaxRate { get; set; }
        public string TaxChange { get; set; }
    }

    public class CalculateTaxSimulatorDetailsRequest
    {
        public decimal PerquisiteValue { get; set; }
        public decimal OtherIncome { get; set; }
        public string Token { get; set; }
    }

    public class CalculateTaxSimulatorDetailsResponse
    {
        public string RegimeSelected { get; set; }
        public double? TaxableIncomeBeforeESOP { get; set; }
        public double? ESOPPerquisiteValue { get; set; }
        public double? TotalTaxableIncome { get; set; }
        public double? TaxPayable { get; set; }
        public double? TaxDeductedSoFar { get; set; }
        public double? TaxRate { get; set; }
        public double? OldTaxRate { get; set; }
        public string TaxChange { get; set; }
        public double? TaxOnESOP { get; set; }
        public double? BalanceTax { get; set; }
        public double? PerMonthTaxPayable { get; set; }
        public double? OtherIncome { get; set; }
    }

    public class NewTaxRate
    {
        public double? TaxRate { get; set; }
        public double? OldTaxRate { get; set; }
        public string NewTaxMessage { get; set; }
    }
    public class GetAnalysis :BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpCode { get; set; }
    }

    public class GetAnalysisOption : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string GrantOptionId { get; set; }
        public decimal ExercisePrice { get; set; }
        public int NoOfOption { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? PerquesiteValue { get; set; }
        public decimal? OptionPrice { get; set; }
        public decimal? SellingPrice { get; set; }
        public string ExerciseID { get; set; }
        public decimal? BonusPercent { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNumber { get; set; }
    }

    public class AnalysisNetGain
    {
        public string GrantOptionId { get; set; }
        public decimal GainPreTax { get; set; }
        public decimal Tax { get; set; }
         public decimal PerquesiteTax { get; set; }
        public decimal OptionPrice { get; set; }
        public Decimal NetProfit { get; set; }
        public decimal Expense { get; set; }
        public decimal PerquisiteValue { get; internal set; }
        public string UserName { get; set; }
        public bool IsCurrentDateAvl { get; set; }
        public DateTime? FMVDate { get; set; }
        public decimal MarketPrice { get; set; }
        public bool? LastWorkingMarketClosing { get; set; }

    }

    public class AnalysisNetGainNew
    {
        public string GrantOptionId { get; set; }
        public decimal ExerciseAmount { get; set; }
        public decimal GainPreTax { get; set; }
        public decimal Tax { get; set; }
        public decimal PerquesiteTax { get; set; }
        public decimal OptionPrice { get; set; }
        public Decimal NetProfit { get; set; }
        public decimal Expense { get; set; }
        public decimal PerquisiteValue { get; internal set; }
        public string UserName { get; set; }
        public bool IsCurrentDateAvl { get; set; }
        public DateTime? FMVDate { get; set; }
        public decimal MarketPrice { get; set; }
        public bool? LastWorkingMarketClosing { get; set; }
        public bool? TaxRateChange { get; set; }
        public string TaxChangeMessage { get; set; }
        public CheckPreclearanceApplied PreClearanceStatus { get; set; }
        

    }

    
    public class GetAnalysisDetail_MP
    {
        
        public decimal FMV { get; set; }
        

    }
    public class FMVStatus
    {
        public string message { get; set; }
       // public decimal? FMV { get; set; }
    }

    public class CheckPreclearanceApplied
    {
        public int? Status { get; set; }
        public string StatusDesc { get; set; }
        public int? MaximumOptions { get; set; }
        public string Remarks { get; set; }
        public bool? ProceedFurther { get; set; }
        public bool? EnableLink { get; set; }
    }
}