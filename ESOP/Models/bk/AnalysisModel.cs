using System;
using System.Collections.Generic;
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

    public class AnalysisDetails
    {
        public int SchemeId { get; set; }
        public string GrantOptionId { get; set; }
        public decimal ExercisePrice { get; set; }
        public decimal OptionsGranted { get; set; }
        public List<Vesting> VestingsSchedule { get; set; }
    }

    public class GetAnalysis :BaseClass
    {
        public string EmpCode { get; set; }
    }

    public class GetAnalysisOption : BaseClass
    {
        public string GrantOptionId { get; set; }
        public decimal ExercisePrice { get; set; }
        public int NoOfOption { get; set; }
        public decimal? MarketPrice { get; set; }        
        public string ExerciseID { get; set; }
        public decimal? BonusPercent { get; set; }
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


}