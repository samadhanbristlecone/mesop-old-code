using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class Scheme : BaseClass
    {
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")]
        public string SchemeName { get; set; }
        public decimal VestingMonths { get; set; }
        public decimal BonusPercent { get; set; }
        public decimal ExercisePrice { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")]
        public string SchemeValidFrom { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")]
        public string FieldForDOSeparation { get; set; }
        public List<SchemeVestingInsertModel> schemevesting { get; set; }
        public DateTime? GrantDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")]
        public string ResidueOptionAdjustment { get; set; }
        public int? NoOfRSU { get; set; }
        public int? MinimumOptions { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")]
        public string GrantType { get; set; }
        public DateTime? SchemeVestingDate { get; set; }
        public bool? IsActive { get; set; }
        // public Boolean IsActive { get; set; }

        public int EmailTemplateID { get; set; }

    }


    public class BonusCaseRequestNew
    {
        public int SchemeID { get; set; }
        public int BonusRatio1 { get; set; }
        public int BonusRatio2 { get; set; }
        public DateTime BonusDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string BonusType { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNumber { get; set; }
    }

    public class SchemeVestingInsertModel
    {
       // public int SchemeID { get; set; }
        public decimal Months { get; set; }
        public decimal Percentage { get; set; }       
        public DateTime LapseDate { get; set; }
        public DateTime VestingDate { get; set; }
    }
    public class SchemeListResponse
    {

        public object SchemeList { get; set; }
        public int count { get; set; }
    }
    public class GetScheme : BaseClass
    {
        [Required]
        public int SchemeID { get; set; }
        public Boolean IsActive { get; set; }
        public int PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Search { get; set; }
    }
    public class SchemeU : BaseClass
    {
        public bool Alloted { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Status { get; set; }
        public Boolean OnHold { get; set; }
        [Required]
        public int SchemeID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeCode { get; set; }
        public decimal? VestingMonths { get; set; }
        public decimal? SchemeType { get; set; }
        public decimal? BonusPercent { get; set; }
        public decimal? ExercisePrice { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeValidFrom { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string FieldForDOSeparation { get; set; }
        public Boolean? IsActive { get; set; }
        public List<SchemeVestingInsertModel> schemevesting { get; set; }
        public DateTime? GrantDate { get; set; }
        public int NoOfRSU { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string ResidueOptionAdjustment { get; set; }
        public decimal? NoOfRSUBonusApplied { get; set; }
        public DateTime? BonusDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string BonusType { get; set; }
        public int? MinimumOptions { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string GrantType { get; set; }
        public Boolean? IsDiscard { get; set; }

        public decimal? OptionsGranted_B { get; set; }
        public int? VestedOptions_B { get; set; }
        public int? Exercised_B { get; set; }
        public decimal? UnvestedOptions_B { get; set; }
        public decimal? Exerciseable_B { get; set; }
        public DateTime? SchemeVestingDate { get; set; }
        public bool? isBonus { get; set; }
        public int? BonusRatio1 { get; set; }
        public int? BonusRatio2 { get; set; }
    }
    public class SchemeBonus
    {
        public decimal? OptionsGranted_B { get; set; }
        public int? VestedOptions_B { get; set; }
        public int? Exercised_B { get; set; }
        public decimal? UnvestedOptions_B { get; set; }
        public decimal? Exerciseable_B { get; set; }
    }
    public class MultiBonusRequest
    {
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeName { get; set; }
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string BonusType { get; set; }
        [Required]
        public Nullable<DateTime> BonusDate { get; set; }
        [Required]
        public Nullable<int> BonusRatio1 { get; set; }
        [Required]
        public Nullable<int> BonusRatio2 { get; set; }
    }

    public class SchemeNameList
    {
        public int SchemeID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeCode { get; set; }
        public DateTime? GrantDate { get; set; }
        public int NoOfRSU { get; set; }
        public decimal ExercisePrice { get; set; }
        public int PageNo { get; set; }
        public bool? IsActive { get; set; }

        public int? GrantCategoryId { get; set; }
        public string GrantCategoryType { get; set; }
    }

    public class SchemeDate
    {
        public DateTime? CreatedDate { get; set; }
    }
}