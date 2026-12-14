using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class RsuGrantModel : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNumber { get; set; }
        public int SchemeId { get; set; }
        public decimal OptionsGranted { get; set; }
        public decimal OfferedPrice { get; set; }
        public decimal ExercisePrice { get; set; }
        public int BonusShareAllocation { get; set; }
        public DateTime AllocationDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string GrantOptionId { get; set; }
        public int CancelledOptions { get; set; }
    }

    public class UserTokenNew
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")]
        public string TokenNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")]
        public string SchemeName { get; set; }
        //public int SchemeID { get; set; }
        public int PageNo { get; set; }
        public bool? isActive { get; set; }
    }

    public class RsuGrant : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNumber { get; set; }
        public int SchemeId { get; set; }
        public decimal OptionsGranted { get; set; }
        public decimal OfferedPrice { get; set; }        
        public int BonusShareAllocation { get; set; }
        public DateTime AllocationDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string GrantOptionId { get; set; }
        public int CancelledOptions { get; set; }
    }

    public class Search :BaseClass
    {
        //[Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SearchString { get; set; }
        public int GrantID { get; set; }
        public int PageNo { get; set; }
    }

    public class SearchGrantReport : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpId { get; set; }
        public int SchemeId { get; set; }
        public DateTime FromGrant { get; set; }
        public DateTime ToGrant { get; set; }
        public int PageNo { get; set; }
    }
    public class GetRsuList : BaseClass
    {
        public int SchemeID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SearchString { get; set; }
        public int PageNo { get; set; }
    }
    public class DeleteRsu : BaseClass
    {
        public int Id { get; set; }
        public Boolean IsActive { get; set; }
    }

    public class UserToken
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNo { get; set; }
        public int SchemeID { get; set; }
        public int PageNo { get; set; }
        public bool? isActive { get; set; }
    }

    public class UserTokenNewC
    {
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string TokenNo { get; set; }
        public int SchemeID { get; set; }
        public int PageNo { get; set; }
        public bool? isActive { get; set; }
    }
    public class GrantReport
    {
       public int SchemeId { get; set; }
        public string SchemeName { get; set; }
       public string GrantOptionId { get; set; }
       public string EmpId { get; set; }
       public string EmpName { get; set; }
        public DateTime AllocationDate { get; set; }
        public decimal ExercisePrice { get; set; }
       public string StatusDesc { get; set; }
       public int OptionsGranted { get; set; }
       public decimal CancelledOptions { get; set; }
       public string SBUDesc { get; set; }
       public string EntityDesc { get; set; }
       public int AccountNo { get; set; }
        public int OptionVested { get; set; }
       public int OptionUnvested { get; set; }
       public int OptionExercised { get; set; }
       public int OptionLapsed { get; set; }
       public int ExercisableOption { get; set; }

    }

    public class RSUGrantMappings
    {
        public List<RSUGrantMapping> RSUGrants { get; set; }
    }

    public class RoleSummaryRequest
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNumber { get; set; }
        public int RoleId { get; set; }
        public int? SchemeId { get; set; } 
    }

    public class RoleSummaryResponse
    {
        public int? TotalOptions { get; set; }
        public int? Exercisable { get; set; }
        public int? Unvested { get; set; }
        public int? Exercised { get; set; }
        public int? Lapsed { get; set; }
        public int? Cancelled { get; set; }
    }

    public class SubmitRSUGrantsRequest
    {
        public List<RSUGrantMapping_> RSUGrants { get; set; }
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Username { get; set; }
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeCode { get; set; }
    }

    public class RSUGrantResponse
    {
        public string Message { get; set; }
        public string Errors { get; set; }
        //public string Custom { get; set; }
        public List<RSUGrantMapping_> UploadedRSUGrants { get; set; }
        public List<RSUGrantUploadedToken> InValidTokens { get; set; }
    }

    public class UserRSUGrants
    {
        public List<RSUGrant> RSUGrant { get; set; }
        public string Message {get;set;}
        public int Count { get; set; }
    }

    public class RSUGrantMapping_
    {
        
        public string TokenNo { get; set; }
        
        public string FirstName { get; set; }
        
        public string LastName { get; set; }
        
        public string Email { get; set; }
        
        public string PhoneNo { get; set; }
        
        public string SchemeCode { get; set; }
        public decimal? OptionsGranted { get; set; }
        public decimal? OfferedPrice { get; set; }
        //public decimal? ExercisePrice { get; set; }
        public int? BonusShareAllocation { get; set; }
        public DateTime? AllocationDate { get; set; }
        
        public string GrantOptionId { get; set; }
        public int? CancelledOptions { get; set; }
        
    }
    //public class RSUGrant
    //{
    //    public int ID { get; set; }
    //    public string TokenNo { get; set; }
    //    public string FirstName { get; set; }
    //    public string LastName { get; set; }
    //    public string Email { get; set; }
    //    public string PhoneNo { get; set; }
    //    public string SchemeCode { get; set; }
    //    public string SchemeName { get; set; }
    //    public int SchemeID { get; set; }
    //    public decimal? OptionsGranted { get; set; }
    //    public decimal? OfferedPrice { get; set; }
    //    public Boolean? IsActive { get; set; }
    //    public int? BonusShareAllocation { get; set; }
    //    public DateTime? AllocationDate { get; set; }
    //    public string GrantOptionId { get; set; }
    //    public int? CancelledOptions { get; set; }
    //    public DateTime? ModifiedDate { get; set; }

    //    public decimal SchemeType { get; set; }
    //    public DateTime? GrantDate { get; set; }
    //    public decimal? ExercisePrice { get; set; }
    //    public decimal? BonusPercent { get; set; }
    //    public decimal? OptionVested{ get; set; }
    //    public decimal? OptionUnvested{ get; set; }
    //    public decimal? OptionExercised{ get; set; }
    //    public decimal? OptionLapsed{ get; set; }
    //    public decimal? ExerciseableOption { get; set; }
    //    public string Status { get; set; }
    //    public string EmpStatus { get; set; }
    //    public string GrantType { get; set; }

    //    public decimal? OptionsGranted_B { get; set; }
    //    public int? VestedOptions_B { get; set; }
    //    public int? Exercised_B { get; set; }
    //    public decimal? UnvestedOptions_B { get; set; }
    //    public decimal? Exerciseable_B { get; set; }
    //    public int? CancelledOptionsExerciseable { get; set; }
    //    public bool? isBonus { get; set; }
    //}

    public class RSUGrant
    {
        public int ID { get; set; }
        public string TokenNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string SchemeCode { get; set; }
        public string SchemeName { get; set; }
        public int SchemeID { get; set; }
        public decimal? OptionsGranted { get; set; }
        public decimal? OfferedPrice { get; set; }
        public Boolean? IsActive { get; set; }
        public int? BonusShareAllocation { get; set; }
        public DateTime? AllocationDate { get; set; }
        public string GrantOptionId { get; set; }
        public int? CancelledOptions { get; set; }
        public DateTime? ModifiedDate { get; set; }



        public decimal SchemeType { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? BonusPercent { get; set; }
        public decimal? OptionVested { get; set; }
        public decimal? OptionUnvested { get; set; }
        public decimal? OptionExercised { get; set; }
        public decimal? OptionLapsed { get; set; }
        public decimal? ExerciseableOption { get; set; }
        public string Status { get; set; }
        public string EmpStatus { get; set; }
        public string GrantType { get; set; }



        public decimal? OptionsGranted_B { get; set; }
        public int? VestedOptions_B { get; set; }
        public int? Exercised_B { get; set; }
        public decimal? UnvestedOptions_B { get; set; }
        public decimal? Exerciseable_B { get; set; }
        public int? CancelledOptionsExerciseable { get; set; }
        public bool? isBonus { get; set; }
        public int Counts { get; set; }
        public int? BonusRatio1 { get; set; }
        public int? BonusRatio2 { get; set; }
    }

    public class RSUGrantUploadedToken
    {
        public string TokenNo { get; set; }
    }

    public class AdditionalShare
    {
        public string DematAccounts { get; set; }
        public Int64 NoofShares { get; set; }
        public float PersharePrice { get; set; }
        public string Optiondate { get; set; }
    }

    public class ResponseResult
    {
        public string Responseoutput { get; set; }
    }


    public class ShareStatus
    {
        public string DematAccounts { get; set; }
        public string NoofShares { get; set; }
    }


    public class OutstandingEntry
    {
        public string Account { get; set; }
        public double? Amount { get; set; }
        public string GLCode { get; set; }
        public string GLType { get; set; }
        public int? FYId { get; set; }
        public string FinancialYear { get; set; }
        public int? Quarter { get; set; }
        public string Status { get; set; }
    }

    public class ShareStatusDate
    {
        public string CapturedDate { get; set; }

        public string SelectedFY { get; set; }
    }
    public class ListResponsData
    {
        public string CapturedDate { get; set; }
        public object ResponseData { get; set; }
        public List<string> ListOfQtr { get; set; }
    }

    public class TranLogDetails
    {
        public Int64 NoofShares { get; set; }
        public string PerSharePrice { get; set; }
        public string AccountType { get; set; }
        public string DematAccount { get; set; }
        public string Date { get; set; }
    }

    public class AccountResponse
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
        public string CCStatus { get; set; }
    }


    public class OverallBalanceRes
    {
        public long OpeningBalance { get; set; }
        public decimal OpeningCost { get; set; }
        public long ExercisedShares { get; set; }
        public decimal ExercisedCost { get; set; }
        public long MarketPurchaseBalanceShares { get; set; }
        public decimal MarketPurchaseBalanceCost { get; set; }
        public long MarketPurchaseExercisedShares { get; set; }
        public decimal MarketPurchaseExercisedCost { get; set; }
        public long AllotedOfTrustShares { get; set; }
        public decimal AllotedOfTrustCost { get; set; }
        public long IssuedByMnMShares { get; set; }
        public decimal IssuedByMnMCost { get; set; }
        public long BonusShares { get; set; }
        public decimal BonusCost { get; set; }
        public long ClosingShares { get; set; }
        public decimal ClosingCost { get; set; }
        public string FY { get; set; }
        public string UpdatedTillQuarter { get; set; }
    }

    public class AccountStatusOfSharesByVolAndValueRes
    {
        public List<AccountStatusOfSharesByVolume> AccountStatusOfSharesByVolume {get;set;}
        public List<AccountStatusOfSharesByValue> AccountStatusOfSharesByValue { get; set; }
    }
    

    public class AccountStatusOfSharesByVolume
    {
        public decimal PricePerShare { get; set; }
        public int FaceValue { get; set; }
        public decimal PremiumPlusBonus { get; set; }
        public decimal SecPremium { get; set; }
        public decimal BalanceVolume { get; set; }
        public long NoOfShares { get; set; }
        public long ExercisedShares { get; set; }
    }

    public class AccountResponseNew
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
        public string CCStatus { get; set; }
        public string FY { get; set; }
        public string UpdatedTillQuarter { get; set; }
    }

    public class AccountStatusOfSharesByValue
    {
        public long ExercisedShares { get; set; }
        public decimal BalanceValue { get; set; }
        public decimal DrPremium { get; set; }
        public decimal CrPremium { get; set; }
        public decimal Bonus { get; set; }
        public string ExercisedSharesFY { get; set; }
    }

    public class AccountStatusLiabilityRes
    {
        public decimal Vested { get; set; }
        public decimal VestedAmount { get; set; }
        public decimal Unvested { get; set; }
        public decimal UnvestedAmount { get; set; }
        public decimal NonCurrGrant { get; set; }
        public decimal NonCurrGrantAmount { get; set; }
        public decimal NonCurrNonGrant { get; set; }
        public decimal NonCurrNonGrantAmount { get; set; }
        public List<BreakupDetail> VestedBreakupDetail { get; set; }
        public List<BreakupDetail> UnvestedBreakupDetail { get; set; }
        public List<BreakupDetail> NonCurrGrantBreakupDetail { get; set; }
        public List<BreakupDetail> NonCurrNonGrantVestedBreakupDetail { get; set; }
    }

    public class BreakupDetail
    {
        public int SrNo { get; set; }
        public decimal NoOfOptions { get; set; }
        public decimal PricePerShare { get; set; }
        public decimal Amount { get; set; }
    }
    

    public class ChargeCalcIndividualRes
    {
        public List<ChargeCalcIndividualSectorRes> ChargeCalcIndividualSectorRes { get; set; }
        public List<List<ChargeCalcIndividualGrantRes>> ChargeCalcIndividualGrantRes { get; set; }
    }

    public class ChargeCalcIndividualSectorRes
    {
        public int SrNo { get; set; }
        public int SecID { get; set; }
        public string Sector { get; set; }
    }

    public class ChargeCalcIndividualGrantRes
    {
        public long NoOfOptions { get; set; }
        public string Sector { get; set; }
        public int SecID { get; set; }
        public int SchemeID { get; set; }
        public string SchemeName { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal Amount { get; set; }
    }

    public class ChargeCalcGroupRes
    {
        public List<ChargeCalcGroupSectorRes> ChargeCalcGroupSectorRes { get; set; }
        public List<List<ChargeCalcGroupGrantRes>> ChargeCalcGroupGrantRes { get; set; }
    }

    public class ChargeCalcGroupSectorRes
    {
        public int SrNo { get; set; }
        public int SecID { get; set; }
        public string Sector { get; set; }
    }

    public class ChargeCalcGroupGrantRes
    {
        public long NoOfOptions { get; set; }
        public string Sector { get; set; }
        public int SecID { get; set; }
        public int SchemeID { get; set; }
        public string SchemeName { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal Amount { get; set; }
    }

    public class CostCenterReq
    {
        public int SelectedMonth { get; set; }
        public string SelectedFY { get; set; }
        public string SearchByCCOrMonth { get; set; }
        public string CreatedBy { get; set; }
        public string HRConfirmedBy { get; set; }
        public string AccountConfirmedBy { get; set; }
        public string AmountApprovedBy { get; set; }
    }

    public class CostCenterCalDetailsHRRes
    {
        public int SrNo { get; set; }
        public string CostCenter { get; set; }
        public long NoOfOptions { get; set; }
        public string SectorByHR { get; set; }
    }

    public class CostCenterCalDetailsMonthwiseHRRes
    {
        public string Month { get; set; }
        public long NoOfOptions { get; set; }
        public string Status { get; set; }
    }

    public class CostCenterCalHRRes
    {
        public string CostCenter { get; set; }
        public long NoOfOptions { get; set; }
        public string HoldingMonth { get; set; }
        public string SectorByHR { get; set; }
        public string SchemeName { get; set; }
        public DateTime? GrantDate { get; set; }
    }

    public class CostCenterCalAccountRes
    {
        public string CostCenter { get; set; }
        public long NoOfOptions { get; set; }
        public string HoldingMonth { get; set; }
        public string SectorByHR { get; set; }
        public string SectorByCC { get; set; }
        public string SectorOrGroup { get; set; }
    }

    public class ChargeDistributionCalculateResponse
    {
        public List<ChargeDistributionCalIndividualAndGroupRes> ChargeDistributionCalIndividualRes { get; set; }
        public List<ChargeDistributionCalIndividualAndGroupRes> ChargeDistributionCalGroupRes { get; set; }
    }

    public class ChargeDistributionCalIndividualAndGroupRes
    {
        public int SrNo { get; set; }
        public string SectorByAcc { get; set; }
        public long NoOfOptions { get; set; }
        public decimal Amount { get; set; }
    }

    public class ChargeDistributionRes
    {
        public int SrNo { get; set; }
        public string SectorByAcc { get; set; }
        public long NoOfOptions { get; set; }
        public decimal Amount { get; set; }
        public string FY { get; set; }
        public string Month { get; set; }
        public int FYId { get; set; }
        public int MonthId { get; set; }
    }

    public class GetFinancialYearsRes
    {
        public int Id { get; set; }
        public string FinancialYear { get; set; }
        public string FinancialYearCode { get; set; }
    }


}