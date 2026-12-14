using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace ESOP.Models
{
    public class SummaryFYResponse
    {
        public List<OptionSummaryFYData> FYData { get; set; }
        public List<OptionSummaryFYRawData> Summary { get; set; }
    }

    public class GrantListNew
    {
        public string SchemeName { get; set; }//
        public DateTime GrantDate { get; set; }
    }

    public class AnnualReport
    {
        public string FYYEAR { get; set; }
        public string ReportPath { get; set; }
    }

    public class GrantLetterRequest
    {
        public string Token { get; set; }

    }
    public class GrantLetterResponse
    {
        //public string Token { get; set; }
        public string GrantYear { get; set; }
        public string Path { get; set; }
    }

    //public class VideoTraning
    //{
    //    public string VideoName { get; set; }
    //    public string VideoPath { get; set; }
    //}
    public class OptionSummaryFYRawData
    {
        public int SchemeId { get; set; }
        public string SchemeName { get; set; }
        public DateTime? GrantDate { get; set; }
        public Int64? OpenBalance { get; set; }
        public Int64? CloseBalance { get; set; }
        public int FyearID { get; set; }
        public long? VestWiseGrant { get; set; }
        public long? PreBonusGrant { get; set; }
        public long? PreBonusLapsed { get; set; }
        public long? PreBonusExercised { get; set; }
        public long? PreBonusForfeiture { get; set; }
        public long? PreBonusVestExer { get; set; }
        public long? PreBonusUnvestOpt { get; set; }
        public long? CreatedbyBonus { get; set; }
        public long? PostBonusLapsed { get; set; }
        public long? PostBonusExer { get; set; }
        public long? PostBonusForfeiture { get; set; }
        public long? PostBonusVestExer { get; set; }
        public long? PostBonusUnvestOpt { get; set; }

        public long? Cancelled { get; set; }
        public long? CreationByBonus { get; set; }
        public long? Total { get; set; }
        public string FinancialYearCode { get; set; }



    }






    public class OptionSummaryFYData
    {
        public int FY { get; set; }
        public long? OpenBalance { get; set; }
        public long? CloseBalance { get; set; }
        public List<SchemeData> Schemes { get; set; }
        public string FinancialYearCode { get; set; }
    }




    public class SchemeData
    {
        public int SchemeId { get; set; }
        public string SchemeName { get; set; }
        public DateTime? GrantDate { get; set; }
        public long? VestWiseGrant { get; set; }
        public long? PreBonusGrant { get; set; }
        public long? PreBonusLapsed { get; set; }
        public long? PreBonusExercised { get; set; }
        public long? PreBonusForfeiture { get; set; }
        public long? PreBonusVestExer { get; set; }
        public long? PreBonusUnvestOpt { get; set; }
        public long? CreatedbyBonus { get; set; }
        public long? PostBonusLapsed { get; set; }
        public long? PostBonusExer { get; set; }
        public long? PostBonusForfeiture { get; set; }
        public long? PostBonusVestExer { get; set; }
        public long? PostBonusUnvestOpt { get; set; }
        public long? Cancelled { get; set; }
        public long? CreationByBonus { get; set; }
        public string FinancialYearCode { get; set; }
        public long? Total { get; set; }
    }

    public class ExpiryOptionLogReq
    {
        public int? PageNo { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
    }

    public class ExpiryOptionLogResponse
    {
        public int Serial { get; set; }
        public string Token { get; set; }
        public string Type { get; set; }
        public string Email { get; set; }
        public string ResponseMessage { get; set; }
        public DateTime? SentDate { get; set; }
        
    }


    public class EmpSchemeSummaryRequest
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmpId { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
       // [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public DateTime? GrantDate { get; set; }
        
        public string SearchVal { get; set; }
        public DateTime? VestedStartDate { get; set; }
        public DateTime? VestedEndDate { get; set; }
        public DateTime? ExpiryStartDate { get; set; }
        public DateTime? ExpiryEndDate { get; set; }
        public DateTime? ExerciseStartDate { get; set; }
        public DateTime? ExerciseEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string DeviceNumber { get; set; }
        public bool? IsMobile { get; set; }
        public bool? IsWeb { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SchemeNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmployeeId { get; set; }
        public bool? isExcel { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string CostCenter { get; set; }
        public bool? Ismnm { get; set; }
        public bool? EmpStatus { get; set; }
        public List<string> SchemeArray { get; set; }
    }

    public class EmpSchemeSummaryRequestReport
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmpId { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SearchVal { get; set; }
        public DateTime? VestedStartDate { get; set; }
        public DateTime? VestedEndDate { get; set; }
        public DateTime? ExpiryStartDate { get; set; }
        public DateTime? ExpiryEndDate { get; set; }
        public DateTime? ExerciseStartDate { get; set; }
        public DateTime? ExerciseEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string DeviceNumber { get; set; }
        public bool? IsMobile { get; set; }
        public bool? IsWeb { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SchemeNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmployeeId { get; set; }
        public bool? isExcel { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string CostCenter { get; set; }
        public bool? Ismnm { get; set; }
        public bool? EmpStatus { get; set; }
        public List<string> SchemeArray { get; set; }
    }

    public class EmpSchemeSummaryRequestNew
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        public int? LotId { get; set; }
        public string EmployeeId { get; set; }
        public bool? LessThan100 { get; set; }
        public bool? MoreThan1000 { get; set; }
    }

    public class ReportUIMappingRequest
    {
        public int Role { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Status { get; set; }
    }

    public class ReportUIMappingResponse
    {
        public string ReportName { get; set; }
        public string URL { get; set; }
        public string Category { get; set; }
    }

    public class EmpSchemeSummaryResponse
    {
        public int? Serial { get; set; }
        public string GrantOptionID { get; set; }
        public string GrantName { get; set; }
        public decimal? OptionsGranted { get; set; }
        public int? VestedOption { get; set; }
        public decimal? UnvestedOption { get; set; }
        public decimal? OptionsGrantedAsBonus { get; set; }
        public Nullable<int> ExercisedOptions { get; set; }
        public Nullable<int> OptionsCancelled { get; set; }
        public Nullable<decimal> OptionsLapsed { get; set; }
        public bool Status { get; set; }
    }

    public class HREmpLapseReport
    {
        public int? Serial { get; set; }
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        //public int? SchemeID { get; set; }
        public string GrantName { get; set; }
        public string GrantOptionId { get; set; }
        public string GrantDate { get; set; }
        public string ExpiryDate { get; set; }
        public decimal? OptionsLapsed { get; set; }
        [JsonProperty(PropertyName = "EmployeeStatus")]
        public string Status { get; set; }
    }

    public class HRCostCenterForFeitureResponse
    {
        public int? Serial { get; set; }
        //public int? CostCenterID { get; set; }
        public string CostCenterName { get; set; }
        public string Sector { get; set; }
        public decimal? NoOfOptionForForfeiture { get; set; }
        public int? FY { get; set; }
        public string Month { get; set; }
    }

    public class HRCostCenterLapseResponse
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string CostCenterCode { get; set; }
        public string CostCenterName { get; set; }
        public string GrantDate { get; set; }
        public decimal? OptionsLapsed { get; set; }
        public string Sector { get; set; }
    }

    public class HREmpForfeitureResponse
    {
        public int? Serial { get; set; }
        public decimal? TotalAllotted { get; set; }
        public int? FY { get; set; }
        public string ForfeitureMonth { get; set; }
        public int? NoOfExecutive { get; set; }
        public decimal? OptionsForFeiture { get; set; }
        public string GrantID { get; set; }
        public string AsonDateTotalForfeiture { get; set; }
    }

    public class HREmpStatus
    {
        //public int? Serial { get; set; }
        //public string EmpID { get; set; }
        //public string FullName { get; set; }
        //public string Designation { get; set; }
        //public string EmailID { get; set; }
        //public string DOB { get; set; }
        //public string DOJ { get; set; }
        //public string GradeCode { get; set; }
        //public string CountryName { get; set; }
        //public string LocationName { get; set; }
        //public string StatusCode { get; set; }
        //public string MOSeperation { get; set; }
        //public string DOSeperation { get; set; }
        //public string ResidentialStatusValue { get; set; }
        //public string PersonnelSubarea { get; set; }
        //public string ReasonOfTerminate { get; set; }
        //public string SBU { get; set; }
        //public string EntityName { get; set; }
        //public string DepartmentName { get; set; }
        //public string PANno { get; set; }
        //public string PhoneNo { get; set; }
        //public bool? InsiderEmp { get; set; }
        //public string CostCenterName { get; set; }
        //public bool? Designated { get; set; }
        //public DateTime? LWD { get; set; }
        //public bool? IsActive { get; set; }


        public int? Serial { get; set; }
        public string EmpID { get; set; }
        public string FullName { get; set; }
        public string GradeCode { get; set; }
        public string DOJ { get; set; }
        public string EmployeeStatus { get; set; }
        public string EntityName { get; set; }
        public string DOSeperation { get; set; }
        public string MOSeperation { get; set; }
        public string ReasonOfTerminate { get; set; }
        public string ResidentialStatusValue { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string AlternateContactNo { get; set; }
        public string PANno { get; set; }
        public string OfficialEmailId { get; set; }
        public string PersonalEmailId { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string DepositoryName { get; set; }
        public string DPIDNo { get; set; }
        public string ClientNo { get; set; }
        public string DematAccountType { get; set; }
        public bool? Designated { get; set; }
        public string Designation { get; set; }
        public string CountryName { get; set; }
        public string LocationName { get; set; }
        public string PersonnelSubarea { get; set; }
        public string SBU { get; set; }
        public string DepartmentName { get; set; }
        public bool? InsiderEmp { get; set; }
        public string CostCenterName { get; set; }
        public DateTime? LWD { get; set; }
        public string DOB { get; set; }
        public string DematAccountID { get; set; }
        public string FirstHolderDPName { get; set; }
        public string FirstHolderPAN { get; set; }
        public string SecondHolderDPName { get; set; }
        public string SecondHolderPAN { get; set; }
        public string ThirdHolderDPName { get; set; }
        public string ThirdHolderPAN { get; set; }
        //public bool? IsActive { get; set; }

    }

    public class HRGrantReport
    {
        public int? Serial { get; set; }
        public string GrantID { get; set; }
        public string GrantCode { get; set; }
        public string GrantName { get; set; }
        public decimal? TotalGrantAmount { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsActive { get; set; }
    }
    public class HROptionLapsedResponse
    {
        public int? Serial { get; set; }
        public decimal? TotalAllotted { get; set; }
        public int? FY { get; set; }
        public string LapseMonth { get; set; }
        public int? NoOfExecutive { get; set; }
        public int? OptionsLapsed { get; set; }
        public string GrantID { get; set; }
        public DateTime? AsOnDateTotalLapsed { get; set; }
    }

    public class HRRSUResponse
    {
        public int? Serial { get; set; }
        public string TokenNumber { get; set; }
        public string SchemeName { get; set; }
        public decimal? OptionsGranted { get; set; }
        public decimal? OfferedPrice { get; set; }
        public int? BonusShareAllocation { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public bool? IsActive { get; set; }
        public string AllocationDate { get; set; }
        public string GrantOptionId { get; set; }
        public int? CancelledOptions { get; set; }
    }

    public class TrustVestingWiseResponse
    {
        public int? Serial { get; set; }
        public string schemeName { get; set; }
        public string EmpID { get; set; }
        public string EmployeeName { get; set; }
        [JsonProperty(PropertyName = "EmployeeStatus")]
        public string Status { get; set; }
        public DateTime? GrantDate { get; set; }
        public string GrantRegistrationId { get; set; }
        public string GrantOptionId { get; set; }
        //public string VestingSequence { get; set; }
        public int? OptionsGranted { get; set; }
        public string VestingType { get; set; }
        public DateTime? VestingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public int? VestedOption { get; set; }
        public int? PendingForApproval { get; set; }
        public int? UnvestedOption { get; set; }
        public int? ExercisedOptions { get; set; }
        public int? CancelledOptions { get; set; }
        public int? OptionsLapsed { get; set; }
        public int? UnvestedCancelled { get; set; }
        public int? VestedCancelled { get; set; }
    }

    public class TrustStockPriceResponse
    {
        public int? Serial { get; set; }
        //public int? ID { get; set; }
        public DateTime? Date { get; set; }
        public decimal? OpeningPriceNSE { get; set; }
        public decimal? ClosingPriceNSE { get; set; }
        public long? TradingVolumeNSE { get; set; }
        public decimal? OpeningPriceBSE { get; set; }
        public decimal? ClosingPriceBSE { get; set; }
        public long? TradingVolumeBSE { get; set; }
        public decimal? FMV { get; set; }
        //public long? Volume { get; set; }
        //public int? ScriptCode { get; set; }
        //public decimal? BidPrice { get; set; }
        //public decimal? OfferPrice { get; set; }
        //public int? BidQuantity { get; set; }
        //public int? OfferQuantity { get; set; }
    }

    public class ExercisePlanningResponse
    {
        public int? TotalRows { get; set; }
        public string FinancialYear { get; set; }
        public int? OpeningBalance { get; set; }
        public int? VestingInFY { get; set; }
        public int? VestedExercisableInFY { get; set; }
        public int? LapsingInFY { get; set; }
        public int? MaxCarryForward { get; set; }
        public int? ExercisedInFY { get; set; }
        public int? LapsedInFY { get; set; }
        public int? CancelledInFY { get; set; }

    }

    public class TrustGrantSummaryResponseNew
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public DateTime? GrantDate { get; set; }
        public string Status { get; set; }
        public decimal? OptionsGranted { get; set; }

        public DateTime VestingStartDate { get; set; }

        public DateTime VestingEndDate { get; set; }
        public int NoOfVestings { get; set; }
    }


    public class TrustGrantSummaryResponseReportNew
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public DateTime? GrantDate { get; set; }
        public string Status { get; set; }
        public decimal? OptionsGranted { get; set; }
        public DateTime VestingStartDate { get; set; }
        public DateTime VestingEndDate { get; set; }
        public int NoOfVestings { get; set; }

        public int? Unvested { get; set; }
        public int? Exercised { get; set; }
        public int? NonExercised { get; set; }
        public int? Vested { get; set; }
    }

    public class TrustGrantSummaryResponse
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string GrantRegistrationId { get; set; }
        //public int? SchemeID { get; set; }
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public string GrantOptionID { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public string Status { get; set; }
        public decimal? OptionsGranted { get; set; }
        public int? OptionsVested { get; set; }
        public decimal? OptionsUnvested { get; set; }
        public int? OptionsExercised { get; set; }
        public int? OptionsCancelled { get; set; }
        public decimal? OptionsLapsed { get; set; }
        public string SBU { get; set; }
        public string Entity { get; set; }
        public string AccountNo { get; set; }
    }

    public class TrustGrantConsolidateResponse
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string GrantRegistrationId { get; set; }
        public string GrantDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public int? OptionsGranted { get; set; }
        public int? OptionsVested { get; set; }
        public int? OptionsUnvested { get; set; }
        public int? OptionsExercised { get; set; }
        public int? OptionsCancelled { get; set; }
        public int? OptionsLapsed { get; set; }
    }

    public class TrustCancellationResponse
    {
        //public int? Serial { get; set; }
        //public int? SchemeID { get; set; }
        //public string SchemeName { get; set; }
        //public string EmpID { get; set; }
        //public string EmployeeName { get; set; }
        //public string GrantOptionId { get; set; }
        //public string GrantDate { get; set; }
        //public string Status { get; set; }
        //public string VestingDate { get; set; }
        //public string ExpiryDate { get; set; }
        //public string CancellationDate { get; set; }
        //public int? OptionsCancelled { get; set; }
        //public string ReasonForCancellation { get; set; }
        //public string OptionsCancelledAsVestedUnVested { get; set; }

        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string EmpID { get; set; }
        public string EmployeeName { get; set; }
        public string GrantRegistrationId { get; set; }
        public string GrantOptionId { get; set; }
        public DateTime GrantDate { get; set; }
        [JsonProperty(PropertyName = "EmployeeStatus")]
        public string Status { get; set; }
        public DateTime VestingDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime CancellationDate { get; set; }
        public string OptionsCancelled { get; set; }
        public string ReasonForCancellation { get; set; }
        public string OptionsCancelledAsVestedUnVested { get; set; }
    }


    public class TrustSchemeWiseResponse
    {
        //public int? Serial { get; set; }
        //public int? ID { get; set; }
        //public decimal? OptionsGranted { get; set; }
        //public int? VestedOption { get; set; }
        //public int? UnvestedOption { get; set; }
        //public string ExercisedOptions { get; set; }
        //public string OptionsCancelled { get; set; }
        //public string OptionsLapsed { get; set; }
        //public string Approval { get; set; }

        public int? Serial { get; set; }
        //public string GrantOptionID { get; set; }
        public string GrantName { get; set; }
        public int? OptionsGranted { get; set; }
        public int? VestedOption { get; set; }
        public int? UnvestedOption { get; set; }
        // public decimal? OptionsGrantedAsBonus { get; set; }
        public Nullable<int> ExercisedOptions { get; set; }
        public Nullable<int> OptionsCancelled { get; set; }
        public Nullable<decimal> OptionsLapsed { get; set; }
        //public string Status { get; set; }
    }

    public class EmpOptionSummaryResponse1
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string GrantDate { get; set; }
        public string GrantOptionId { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? OptionsGranted { get; set; }
        public int? VestedOption { get; set; }
        public decimal? UnvestedOption { get; set; }
        public int? ExercisedOptions { get; set; }
        public int? OptionsCancelled { get; set; }
        public decimal? OptionsLapsed { get; set; }
        public string VestingSchedule { get; set; }
    }


    public class EmpOptionSummaryResponse
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string GrantDate { get; set; }
        public string GrantOptionId { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? OptionsGranted { get; set; }
        public decimal? VestedOption { get; set; }
        public decimal? UnvestedOption { get; set; }
        public int? OptionsExercised { get; set; }
        public int? OptionsCancelled { get; set; }
        public decimal? OptionsLapsed { get; set; }
        public string VestingSchedule { get; set; }
    }

    public class EmpExerciseHistoryResponse
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string GrantOptionID { get; set; }
        public string GrantDate { get; set; }
        public int? ExercisedOptions { get; set; }
        public decimal? OptionsGranted { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? ExerciseAmountPaid { get; set; }
        public string AllocationDate { get; set; }
        public decimal? FMV { get; set; }
        public decimal? PerquisiteValue { get; set; }
        public decimal? PerquisiteTaxPayable { get; set; }
        //public bool? PerquisiteTaxPaid { get; set; }
        //public bool? isPerquisiteTaxPaid { get; set; }
        public string VestingDate { get; set; }
        public string GrantVestPeriodID { get; set; }
        public string ExerciseNo { get; set; }
        public int? ExerciseID { get; set; }
        public string LotNo { get; set; }
        public decimal? MarketPrice { get; set; }
        public string PaymentMode { get; set; }
        public string Status { get; set; }
    }

    public class EmpExerciseHistoryResponseNew
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string GrantOptionID { get; set; }
        public DateTime? GrantDate { get; set; }
        public DateTime? ShareTransferredDate { get; set; }
        public int? ExercisedOptions { get; set; }
        public decimal? OptionsGranted { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? ExerciseAmountPaid { get; set; }
        public string AllocationDate { get; set; }
        public decimal? FMV { get; set; }
        public decimal? PerquisiteValue { get; set; }
        public decimal? PerquisiteTaxPayable { get; set; }
        //public bool? PerquisiteTaxPaid { get; set; }
        //public bool? isPerquisiteTaxPaid { get; set; }
        public string VestingDate { get; set; }
        public string GrantVestPeriodID { get; set; }
        public string ExerciseNo { get; set; }
        public int? ExerciseID { get; set; }
        public string LotNo { get; set; }
        public decimal? MarketPrice { get; set; }
        public string PaymentMode { get; set; }
        public string Status { get; set; }
    }

    public class EmpVestingHistoryResponse
    {
        public int? Serial { get; set; }
        public string SchemeName { get; set; }
        public string GrantOptionID { get; set; }
        public string GrantDate { get; set; }
        public int? VestingSequence { get; set; }
        public int? OptionsGranted { get; set; }
        public int? VestingType { get; set; }
        public string VestingDate { get; set; }
        public string ExpiryDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public int? VestedOption { get; set; }
        public int? UnvestedOption { get; set; }
        //public string ExercisedPrice { get; set; }
        public int? OptionsCancelled { get; set; }
        public int? OptionsLapsed { get; set; }
        public int? UnvestedCancelled { get; set; }
        public int? VestedCancelled { get; set; }
        public Nullable<bool> Status { get; set; }
    }
    public class OptionsBalanceReport
    {
        public int? Serial { get; set; }
        public int SchemeID { get; set; }
        public string SchemeName { get; set; }
        public Nullable<int> NoOfOptionsGranted { get; set; }
        public Nullable<int> TotalOptionExercised { get; set; }
        public Nullable<int> TotalOptionCancelled { get; set; }
        public Nullable<decimal> TotalOptionLapsed { get; set; }
    }
    public class ExerciseHistory
    {
        public Nullable<int> Serial { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string CountryName { get; set; }
        public string SchemeName { get; set; }
        public Nullable<int> SchemeID { get; set; }
        public Nullable<DateTime> GrantDate { get; set; }
        public Nullable<int> OptionsExercised { get; set; }
        public Nullable<int> BonusShareAllocation { get; set; }
        public Nullable<DateTime> ExerciseDate { get; set; }
        public Nullable<decimal> ExercisePrice { get; set; }
        public Nullable<decimal> ExerciseAmount { get; set; }
        public Nullable<DateTime> DateOfAllocation { get; set; }
        public Nullable<decimal> FMVPrice { get; set; }
        public Nullable<decimal> PerquisiteTax { get; set; }
        public Nullable<decimal> PerquisiteValue { get; set; }
        public string ModeOfPayment { get; set; }
        public Nullable<int> ExerciseID { get; set; }
        public string VestingSequence { get; set; }
        public Nullable<DateTime> VestingDate { get; set; }
        public Nullable<DateTime> DateOfJoining { get; set; }
        public Nullable<DateTime> DateOfSeperation { get; set; }
        public string DepartmentName { get; set; }
        public string Designation { get; set; }
        public string Entity { get; set; }
        public string Grade { get; set; }
        public Nullable<bool> InsiderEmployee { get; set; }
        public string ReasonOfSeparation { get; set; }
        public string SBU { get; set; }
        public bool? ResidentialStatus { get; set; }
        public string DPName { get; set; }
        public string DPIDNo { get; set; }
        public string ClientID { get; set; }
        public string AccountNo { get; set; }
        public string Address { get; set; }
        public string EmailID { get; set; }
        public string PhoneNo { get; set; }
        public string PanNo { get; set; }
        public string LocationName { get; set; }

    }


    public class ExerciseHistoryNew
    {
        public Nullable<int> Serial { get; set; }
        public string SchemeName { get; set; }
        public string SchemeCode { get; set; }
        public string GrantRegistrationId { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public Nullable<DateTime> GrantDate { get; set; }
        public string GrantOptionId { get; set; }
        public string ExerciseNumber { get; set; }
        public Nullable<int> ExerciseID { get; set; }
        public Nullable<int> Id { get; set; }
        public Nullable<DateTime> VestingDate { get; set; }
        public Nullable<int> GrantLedgerId { get; set; }
        public Nullable<DateTime> ExerciseDate { get; set; }
        public Nullable<DateTime> DateOfAllocation { get; set; }
        public Nullable<decimal> ExercisePrice { get; set; }
        public Nullable<decimal> OfferedPrice { get; set; }
        public Nullable<int> OptionsExercised { get; set; }
        public Nullable<decimal> FMV { get; set; }
        public Nullable<decimal> ExerciseAmount { get; set; }
        public string ExPaymentMode { get; set; }
        [JsonProperty(PropertyName = "ExChequeNo/DDNo/UTRNo")]
        public string ExChequeNo { get; set; }
        [JsonProperty(PropertyName = "ExChequeDate/DDDate/UTRDate")]
        public Nullable<DateTime> ExChequeDate { get; set; }
        public string ExBankName { get; set; }
        public string ExBankBranch { get; set; }
        public string ExBankAccountNo { get; set; }
        public Nullable<decimal> PerquisiteValue { get; set; }
        public Nullable<decimal> PerquisiteTax { get; set; }
        public string PTPaymentMode { get; set; }
        [JsonProperty(PropertyName = "PTChequeNo/DDNo/UTRNo")]
        public string PTChequeNo { get; set; }
        [JsonProperty(PropertyName = "PTChequeDate/DDDate/UTRDate")]
        public Nullable<DateTime> PTChequeDate { get; set; }
        public string PTBankName { get; set; }
        public string PTBankBranch { get; set; }
        public string PTBankAccountNo { get; set; }
        public string Status { get; set; }
        public string DepositoryName { get; set; }
        public string DPID { get; set; }
        public string ClientID { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string DematID { get; set; }
        public string FirstHolderDPName { get; set; }
        public string FirstHolderPAN { get; set; }
        public string SecondHolderDPName { get; set; }
        public string SecondHolderPAN { get; set; }
        public string ThirdHolderDPName { get; set; }
        public string ThirdHolderPAN { get; set; }
        public Nullable<DateTime> DateOfJoining { get; set; }
        public Nullable<DateTime> DateOfSeperation { get; set; }
        public string DepartmentName { get; set; }
        public string Designation { get; set; }
        public string Entity { get; set; }
        public string SBU { get; set; }
        public string Address { get; set; }
        public string EmailID { get; set; }
        public string PhoneNo { get; set; }
        public string PanNo { get; set; }
        public string LocationName { get; set; }
        public string ResidentialStatus { get; set; }
        public string ReasonOfSeparation { get; set; }
        public string InsiderEmployee { get; set; }
        public string Grade { get; set; }
        public string CountryName { get; set; }
        public bool? MultiplePerqPay { get; set; }

        [JsonProperty(PropertyName = "PTChequeDT/DDDT/UTRDT")]
        public string PTChequeDateText { get; set; }
    }

    public class MultiplePerqPay
    {
        public string PTChequeNo { get; set; }
        public Nullable<DateTime> PTChequeDate { get; set; }
        public string PTBankName { get; set; }
        public string PTBankBranch { get; set; }
        public string PTBankAccountNo { get; set; }
    }



    public class OnlineTransactionHistory
    {
        public int? Serial { get; set; }
        public int? ExerciseID { get; set; }
        public string ExerciseNumber { get; set; }
        public string EmpId { get; set; }
        public string EmpName { get; set; }
        public string CountryName { get; set; }
        public string SchemeName { get; set; }
        public string SchemeCode { get; set; }
        public string GrantDate { get; set; }
        public string GrantOptionId { get; set; }
        public int? OptionsExercised { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? AmountPaid { get; set; }
        public string ExerciseDate { get; set; }
        public decimal? FMV { get; set; }
        public decimal? PerquisiteValue { get; set; }
        public decimal? PerquisiteTaxPayable { get; set; }
        public int? EquivalentShares { get; set; }
        public int? GrantVestPeriodId { get; set; }
        public string NameDPRecord { get; set; }
        public string VestingDate { get; set; }
        public string PaymentMode { get; set; }
        public string LotNumber { get; set; }
        public string ValidationStatus { get; set; }
        public string ReversalReason { get; set; }
        public string ExerciseFormReceived { get; set; }
        public string ReceivedDate { get; set; }
        public string PaymentDepositedStatus { get; set; }
        public string PaymentDepositedDate { get; set; }
        public string PaymentConfirmedStatus { get; set; }
        public string PaymentConfirmDate { get; set; }
        public string NameAsDepositoryParticipantRecords { get; set; }
        public string NameOfDepository { get; set; }
        public string DematAcType { get; set; }
        public string NameOfDepostioryParticipant { get; set; }
        public int? DepositoryID { get; set; }
        public string ClientId { get; set; }
        public string PAN { get; set; }
        public string ResidentialStatus { get; set; }
        public string Nationality { get; set; }
        public string Location { get; set; }
        public string PhoneNo { get; set; }
        public string EmailID { get; set; }
        public string EmployeeAddress { get; set; }
        public string ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public string BankNameDrawn { get; set; }
        public string TypeOfBankAcc { get; set; }
        public string BankBranchAddress { get; set; }
        public string BankAccountNo { get; set; }
        public string ChequeNo_PerquisiteTax { get; set; }
        public string ChequeDate_PerqusiteTax { get; set; }
        public string BankNameDrawn_PerqusiteTax { get; set; }
        public string TypeOfBankAcc_PerqusiteTax { get; set; }
        public string BankBranchAddress_PerqusiteTax { get; set; }
        public string BankAccountNo_PerqusiteTax { get; set; }
        public string DOJ { get; set; }
        public string DOSeperation { get; set; }
        public string Designation { get; set; }
        public string EntityName { get; set; }
        public string GradeDesc { get; set; }
        public bool? InsiderEmp { get; set; }
        public string ReasonOfTerminate { get; set; }
        public string SBUDesc { get; set; }

    }

    public class LotWisePayrollReport
    {
        public int? Serial { get; set; }
        public int? VDSrNo { get; set; }
        public string VestingDate { get; set; }
        public string EmployeeID { get; set; }
        public string Name { get; set; }
        public string PanNo { get; set; }
        public int? OptionsGranted { get; set; }
        public int? GsrAsOnDate { get; set; }
        public decimal? BonusOptions { get; set; }
        public int? OptionsExercisable { get; set; }
        public int? OptionsExercised { get; set; }
        public string OptionsShortExercised { get; set; }
        public decimal? OfferedPrice { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? ExerciseAmountReceivable { get; set; }
        public decimal? ExerciseAmountReceived { get; set; }
        public string Chq_DD_PO_No { get; set; }
        public string ChqNo_DD_PO_Date { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public decimal? FMV { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public decimal? PerquisiteTaxReceiveable { get; set; }
        public decimal? PerquisiteTaxReceiveable_ED { get; set; }
        public string check { get; set; }
        public decimal? PerquisiteTaxReceived { get; set; }
        public string PTRcdExcess { get; set; }
        public string PT_Chq_DD_PO_No { get; set; }
        public string PT_Chq_DD_PO_Date { get; set; }
        public string PT_BankName { get; set; }
        public string PT_Branch { get; set; }
        public string DepositoryName { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string DepositoryID { get; set; }
        public string ClientID { get; set; }
        public string Location { get; set; }
        public bool? ApplicationFormMode { get; set; }
        public string Company { get; set; }

    }

    public class LotWisePayrollReportNew
    {
        public int? Serial { get; set; }
        public string LotNo { get; set; }
        public string SchemeName { get; set; }
        public string GrantRegistrationId { get; set; }
        public string TokenNumber { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? GrantDate { get; set; }
        public string GrantOptionId { get; set; }
        public string ExerciseNumber { get; set; }
        public int? ExerciseID { get; set; }
        public DateTime? VestingDate1 { get; set; }
        public DateTime? VestingDate2 { get; set; }
        public DateTime? VestingDate3 { get; set; }
        public DateTime? VestingDate4 { get; set; }
        public DateTime? VestingDate5 { get; set; }
        public int? VestingNo { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? OfferedPrice { get; set; }
        public int? OptionsExercised { get; set; }
        public decimal? FMV { get; set; }
        public decimal? ExerciseAmount { get; set; }
        public string ExPaymentMode { get; set; }
        [JsonProperty("ExChequeNo/DDNo/UTRNo")]
        public string ExChequeNo { get; set; }
        [JsonProperty("ExChequeDate/DDDate/UTRDate")]
        public DateTime? ExChequeDate { get; set; }
        public string ExBankName { get; set; }
        public string ExBankBranch { get; set; }
        public decimal? PerquisiteValue { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public string PTPaymentMode { get; set; }
        [JsonProperty("PTChequeNo/DDNo/UTRNo")]
        public string PTChequeNo { get; set; }
        [JsonProperty("PTChequeDate/DDDate/UTRDate")]
        public DateTime? PTChequeDate { get; set; }
        public string PTBankName { get; set; }
        public string PTBankBranch { get; set; }
        public string Status { get; set; }
        public DateTime? DateOfCredit { get; set; }
        public string Remark { get; set; }
        public string DepositoryName { get; set; }
        public string DPID { get; set; }
        public string ClientID { get; set; }
        public string DepositoryParticipantName { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string DepartmentName { get; set; }
        public string Designation { get; set; }
        public string Entity { get; set; }
        public string SBU { get; set; }
        public string MNMISIN { get; set; }
        public string PermanentAddress { get; set; }
        public string CommunicationAddress { get; set; }
        public string EmailID { get; set; }
        public string PhoneNo { get; set; }
        public string PanNo { get; set; }
        public string LocationName { get; set; }
        public string ResidentialStatus { get; set; }
        public string InsiderEmployee { get; set; }
        public string Grade { get; set; }
        public string Country { get; set; }
        public bool? MultiplePerqPay { get; set; }

        [JsonProperty(PropertyName = "PTChequeDT/DDDT/UTRDT")]
        public string PTChequeDateText { get; set; }

        public string DematID { get; set; }
        public string FirstHolderDPName { get; set; }
        public string FirstHolderPAN { get; set; }
        public string SecondHolderDPName { get; set; }
        public string SecondHolderPAN { get; set; }
        public string ThirdHolderDPName { get; set; }
        public string ThirdHolderPAN { get; set; }

    }

    public class LotItem
    {
        public int LotId { get; set; }
        public string LotNumber { get; set; }
    }

    public class NominationReport
    {
        public int? Serial { get; set; }
        public string EmpId { get; set; }
        public string EmpName { get; set; }
        public string NomineeName { get; set; }
        public string NomineeAddress { get; set; }
        public string NomineeDOB { get; set; }
        public decimal? PercentageOfShare { get; set; }
        public string GuardianName { get; set; }
        public string GuardianAddress { get; set; }
        public string ApprovalStatus { get; set; }
        public string DateOfSubmissionOfForm { get; set; }
    }

    public class SecetrialReport
    {
        public int? Serial { get; set; }
        public string EmpId { get; set; }
        public string EmpName { get; set; }
        public string NomineeName { get; set; }
        public string CommunicationAddress { get; set; }
        public string ITPAN { get; set; }
        public int? OptionsOpted { get; set; }
        public string ResidentialStatus { get; set; }
        public string LotNo { get; set; }
        public string Group { get; set; }
        public string MobileNumber { get; set; }
        public string EmailID { get; set; }
    }
    public class IndividualOptionSummaryPDFRes
    {
        public List<IndividualOptionSummaryEmployeeDetails> EmpDetailsPDFReport { get; set; }
        public List<IndividualOptionSummarySchemeDetails> SchemeDetails { get; set; }
    }

    public class IndividualOptionSummaryEmployeeDetails
    {
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Grade { get; set; }
        public string Status { get; set; }
    }

    public class IndividualOptionSummarySchemeDetails
    {
        public int? SchemeID { get; set; }
        public string SchemeName { get; set; }
        public string OptionNumber { get; set; }
        public DateTime GrantDate { get; set; }
        public string RegistrationID { get; set; }
        public int GrantQty { get; set; }
        public string VestingType { get; set; }
        public string Frequency { get; set; }
        public string FrequencyPeriod { get; set; }
        public List<IndividualOptionSummaryVestingDetails> VestingDetails { get; set; }
        public List<IndividualOptionsSummaryExerciseDetails> ExerciseDetails { get; set; }

    }

    public class IndividualOptionSummaryVestingDetails
    {
        public int? SchemeID { get; set; }
        public DateTime VestingDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int OptionsVested { get; set; }
        public int UnvastedOptions { get; set; }
        public int LapsedOptions { get; set; }
        public int CancelledOptions { get; set; }
    }

    public class IndividualOptionsSummaryExerciseDetails
    {
        public int? SchemeID { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public string ExercisePrice { get; set; }
        public int? ExerciseQty { get; set; }
        public decimal? PerquisitePayable { get; set; }
        public decimal? PerquisiteValue { get; set; }
        public string PerqFMV { get; set; }
    }

    public class DematDetailsValidationRequest
    {
        public int? PageNo { get; set; }
        public DateTime? ExerciseFrmDate { get; set; }
        public DateTime? ExerciseToDate { get; set; }
    }

    public class DematDetailsValidationRes
    {
        public int? Serial { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string DepositoryID { get; set; }
        public string ClientID { get; set; }
    }


    public class IndividualOptionSummaryPDFReq
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
    }

    #region New Exercise Employee Report 
    public class newEmpExerciseHistoryResponse
    {
        public string scm { get; set; }
        public List<EmpExerciseHistoryResponse> ExerciseReponse { get; set; }
    }

    public class newEmpExerciseHistoryResponsenew
    {
        public string scm { get; set; }
        public List<EmpExerciseHistoryResponseNew> ExerciseReponse { get; set; }
    }

    public class newEmpVestingHistoryResponse
    {
        public string scm { get; set; }
        public List<TrustVestingWiseResponse> ExerciseReponse { get; set; }
    }

    public class empVestingHistoryNew
    {
        public string SchemeID { get; set; }
        public string SchemeName { get; set; }
        public string GrantDate { get; set; }
        public string GrantOptionID { get; set; }
        public int? OptionsGranted { get; set; }
        public int? VestingSequence { get; set; }
        public int? VestingType { get; set; }
        public string VestingDate { get; set; }
        public string ExpiryDate { get; set; }
        public int? VestedOption { get; set; }
        public int? PendingForApproval { get; set; }
        public decimal? ExercisePrice { get; set; }
        public int? VestingFrequency { get; set; }
    }
    #endregion

    public class CircularReportAcknowledgeRes
    {
        public int? Serial { get; set; }
        public string EmpId { get; set; }
        public string EmpName { get; set; }
        public int? DocTypeID { get; set; }
        public string DocType { get; set; }
        public int? DocID { get; set; }
        public string DocFile { get; set; }
        public string Description { get; set; }
        public bool? AcknowledgeStatus { get; set; }
        public bool? IsAckRequired { get; set; }
        public DateTime? AcknowledgedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string DocName { get; set; }
    }

    public class CircularReportAcknowledgeReq
    {
        public int? PageNo { get; set; }
        public string EmpId { get; set; }
        public DateTime? AcknowledgedDate { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public string SearchVal { get; set; }
        public bool? EmpStatus { get; set; }
        public bool? IsAckRequired { get; set; }
        public string DocName { get; set; }
        public string EmployeeId { get; set; }
        public DateTime? GrantEndDate { get; set; }
        public string DeviceNumber { get; set; }
        public bool? IsMobile { get; set; }
        public bool? IsWeb { get; set; }

    }

    public class GetAuditReportInput
    {
        public int PageNo { get; set; }
        public string CreatedBy { get; set; }

        public string ReportAudit_Resp { get; set; }

        public int Count { get; set; }

    }

    public class ReportResponse
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
    }

    public partial class AuditReport
    {
        public int Serial { get; set; }

        [JsonProperty("CodeoftheFrom")]
        public DateTime? CodeoftheFrom { get; set; }

        [JsonProperty("CodeoftheTo")]
        public DateTime? CodeoftheTo { get; set; }

        [JsonProperty("TrdewindowCloseFrom")]
        public DateTime? TrdewindowCloseFrom { get; set; }

        [JsonProperty("TrdewindowCloseTo")]
        public DateTime? TrdewindowCloseTo { get; set; }

        [JsonProperty("TrdewindowCloseFor")]
        public string TrdewindowCloseFor { get; set; }

        [JsonProperty("TrdewindowCloseOn")]
        public string TrdewindowCloseOn { get; set; }

        [JsonProperty("TrdewindowisCloseFrom")]
        public DateTime? TrdewindowisCloseFrom { get; set; }

        [JsonProperty("TrdewindowisCloseTo")]
        public DateTime? TrdewindowisCloseTo { get; set; }

        [JsonProperty("FinancialResultFor")]
        public string FinancialResultFor { get; set; }

        [JsonProperty("FinancialQuarterend")]
        public string FinancialQuarterend { get; set; }

        [JsonProperty("WindowClosurePeriodFrom")]
        public DateTime? WindowClosurePeriodFrom { get; set; }

        [JsonProperty("WindowClosurePeriodTo")]
        public DateTime? WindowClosurePeriodTo { get; set; }

        [JsonProperty("WindowClosurePeriodFrom_B")]
        public DateTime? WindowClosurePeriodFrom_B { get; set; }

        [JsonProperty("WindowClosurePeriodTo_B")]
        public DateTime? WindowClosurePeriodTo_B { get; set; }

        [JsonProperty("NonComplianceCloWindPeriodDatails")]
        public NonComplianceCloWindPeriodDatails[] NonComplianceCloWindPeriodDatails { get; set; }

        [JsonProperty("NonComplianceCloWindPeriodDatails_B")]
        public NonComplianceCloWindPeriodDatails_B[] NonComplianceCloWindPeriodDatails_B { get; set; }

        [JsonProperty("Signature")]
        public string Signature { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Designation")]
        public string Designation { get; set; }

        [JsonProperty("Date")]
        public DateTime? Date { get; set; }

        [JsonProperty("WindowClosurePeriodAnnexureFrom")]
        public DateTime? WindowClosurePeriodAnnexureFrom { get; set; }

        [JsonProperty("WindowClosurePeriodAnnexureTo")]
        public DateTime? WindowClosurePeriodAnnexureTo { get; set; }

        [JsonProperty("AnnexurenonCompliancePeriodDeatail")]
        public AnnexurenonCompliancePeriodDeatail[] AnnexurenonCompliancePeriodDeatail { get; set; }

        [JsonProperty("AnnexurenonCompliancePeriodDeatail_B")]
        public AnnexurenonCompliancePeriodDeatail_B[] AnnexurenonCompliancePeriodDeatail_B { get; set; }

        [JsonProperty("RegulationviolationPeriodFrom")]
        public DateTime? RegulationviolationPeriodFrom { get; set; }

        [JsonProperty("RegulationviolationPeriodTo")]
        public DateTime? RegulationviolationPeriodTo { get; set; }

        [JsonProperty("CreatedBy")]
        public string CreatedBy { get; set; }

        [JsonProperty("ReportName")]
        public string ReportName { get; set; }

        [JsonProperty("CreatedOn")]
        public DateTime? CreatedOn { get; set; }
    }

    public partial class AnnexurenonCompliancePeriodDeatail
    {
        [JsonProperty("DesignatedPerson")]
        public string DesignatedPerson { get; set; }

        [JsonProperty("ImmideateRelative")]
        public string ImmideateRelative { get; set; }

        [JsonProperty("PanDp")]
        public string PanDp { get; set; }

        [JsonProperty("ImmediatePanDp")]
        public string ImmediatePanDp { get; set; }

        [JsonProperty("DesignationDP")]
        public string DesignationDP { get; set; }

        [JsonProperty("FunctionalRoleDP")]
        public string FunctionalRoleDP { get; set; }

        [JsonProperty("CXOlevelPosition")]
        public string CXOlevelPosition { get; set; }

        [JsonProperty("TransactionDet")]
        public string TransactionDet { get; set; }

        [JsonProperty("NameOfscrip")]
        public string NameOfscrip { get; set; }

        [JsonProperty("NoOfsharesTraded")]
        public string NoOfsharesTraded { get; set; }

        [JsonProperty("TenLacCalenderQuarter")]
        public string TenLacCalenderQuarter { get; set; }

        [JsonProperty("InfoDirectorTrade")]
        public string InfoDirectorTrade { get; set; }

        [JsonProperty("InfoCompanyStock")]
        public string InfoCompanyStock { get; set; }

        [JsonProperty("DetailSEBI")]
        public string DetailSEBI { get; set; }

        [JsonProperty("ActionCompany")]
        public string ActionCompany { get; set; }

        [JsonProperty("ReasonRecorded")]
        public string ReasonRecorded { get; set; }

        [JsonProperty("DetailViolation")]
        public string DetailViolation { get; set; }

        [JsonProperty("Other")]
        public string Other { get; set; }
    }

    public partial class AnnexurenonCompliancePeriodDeatail_B
    {
        [JsonProperty("DesignatedPerson_B")]
        public string DesignatedPerson_B { get; set; }

        [JsonProperty("ImmideateRelative_B")]
        public string ImmideateRelative_B { get; set; }

        [JsonProperty("PanDp_B")]
        public string PanDp_B { get; set; }

        [JsonProperty("ImmediatePanDp_B")]
        public string ImmediatePanDp_B { get; set; }

        [JsonProperty("DesignationDP_B")]
        public string DesignationDP_B { get; set; }

        [JsonProperty("FunctionalRoleDP_B")]
        public string FunctionalRoleDP_B { get; set; }

        [JsonProperty("CXOlevelPosition_B")]
        public string CXOlevelPosition_B { get; set; }

        [JsonProperty("TransactionDet_B")]
        public string TransactionDet_B { get; set; }

        [JsonProperty("NameOfscrip_B")]
        public string NameOfscrip_B { get; set; }

        [JsonProperty("NoOfsharesTraded_B")]
        public string NoOfsharesTraded_B { get; set; }

        [JsonProperty("TenLacCalenderQuarter_B")]
        public string TenLacCalenderQuarter_B { get; set; }

        [JsonProperty("InfoDirectorTrade_B")]
        public string InfoDirectorTrade_B { get; set; }

        [JsonProperty("InfoCompanyStock_B")]
        public string InfoCompanyStock_B { get; set; }

        [JsonProperty("DetailSEBI_B")]
        public string DetailSEBI_B { get; set; }

        [JsonProperty("ActionCompany_B")]
        public string ActionCompany_B { get; set; }

        [JsonProperty("ReasonRecorded_B")]
        public string ReasonRecorded_B { get; set; }

        [JsonProperty("DetailViolation_B")]
        public string DetailViolation_B { get; set; }

        [JsonProperty("Other_B")]
        public string Other_B { get; set; }
    }

    public partial class NonComplianceCloWindPeriodDatails
    {
        [JsonProperty("NameOFDesignation")]
        public string NameOFDesignation { get; set; }

        [JsonProperty("Remark")]
        public string Remark { get; set; }
    }
    public partial class NonComplianceCloWindPeriodDatails_B
    {
        [JsonProperty("NameOFDesignation_B")]
        public string NameOFDesignation_B { get; set; }

        [JsonProperty("Remark_B")]
        public string Remark_B { get; set; }
    }


    public class SEBIReport
    {
        public int Serial { get; set; }
        public string NameofCompany { get; set; }
        public Boolean? ListedComapny { get; set; }
        public Boolean? Intermediary { get; set; }
        public Boolean? Fiduciary { get; set; }
        public string DesignatedPerson { get; set; }
        public string PanDP { get; set; }
        public string DesignationDP { get; set; }
        public string FunctionalRoleDP { get; set; }
        public string CXOlevel { get; set; }
        public string TransactionDetail { get; set; }
        public DateTime? CalenderQuarter { get; set; }
        public string ViolationSEBI { get; set; }
        public string ActionTakenBy { get; set; }
        public string ReasonRecord { get; set; }
        public string FinancialYear { get; set; }
        public string RelevantInfo { get; set; }
        public DateTime? Date { get; set; }
        public string Place { get; set; }
        public string Pan { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string ReportingCapacity { get; set; }
        public string CreatedBy { get; set; }
        public string ReportName { get; set; }
        public DateTime? CreatedOn { get; set; }
    }


    public class GetSEBIReportInput
    {
        public int PageNo { get; set; }
        public string CreatedBy { get; set; }

    }

   

    public partial class FormAReport
    {
        public int Serial { get; set; }
        public string EmpName { get; set; }
        public string Email { get; set; }
        public string PAN_No { get; set; }
        public DateTime? EmpDOB { get; set; }
        public string DIN { get; set; }
        public string Designation { get; set; }
        public string EmpCode { get; set; }
        public string CompName { get; set; }
        public string MobNo { get; set; }
        public string Address { get; set; }
        public FormASecurityDetail[] FormASecurityDetail { get; set; }
        public FormAImmediateRelativeDetail[] FormAImmediateRelativeDetail { get; set; }
        public FormATrustedRelativeDetail[] FormATrustedRelativeDetail { get; set; }
        //public FormAEducationEmploymentDetail[] FormAEducationEmploymentDetail { get; set; }
        public FormAEducation[] FormAEducation { get; set; }
        public FormAEmploymentDetail[] FormAEmploymentDetail { get; set; }
        public string Signature { get; set; }
        public string CreatedBy { get; set; }
        public string ReportName { get; set; }
        public int FormAId { get; set; }
        public DateTime? CreatedOn { get; set; }

        public int? IsActive { get; set; }

        public fa[] fa { get; set; }
    }
    public partial class fa
    {
        public DateTime? FormCCreatedDate { get; set; }
        public DateTime? FormCSubmittedDate { get; set; }
        public DateTime? FormCLastDesignatedDate { get; set; }
        public DateTime? FormExpiryDate { get; set; }
        public bool IsActive { get; set; }

    }

    public class GetFormAHeaderInput
    {
        public int RoleID { get; set; }
        public string TokenID { get; set; }

    }
    public class GetFormEHeaderInput
    {
        public int? RoleID { get; set; }
        public string TokenID { get; set; }
        public int? PageNo { get; set; }
        public int? StatusFilter { get; set; }
        public string FYFilter { get; set; }
    }
    public partial class FormAHeaderData
    {
        public int FormAID { get; set; }
        public string TokenId { get; set; }
        public DateTime? FormACreatedDate { get; set; }
        public DateTime? FormASubmittedDate { get; set; }
        public DateTime? FormExpiryDate { get; set; }
        public DateTime? FormALastDesignatedDate { get; set; }
        public string FormStatus { get; set; }
        public string ReportName { get; set; }

    }
    public partial class FormEHeaderData
    {
        public string FormEID { get; set; }
        public string TokenNumber { get; set; }
        public DateTime? FormECreatedDate { get; set; }
        public DateTime? FormESubmittedDate { get; set; }
        public DateTime? FormEExpiryDate { get; set; }
        //public DateTime? FormALastDesignatedDate { get; set; }
        public string FormStatus { get; set; }
        public string ReportName { get; set; }
        public string PrevFromEId { get; set; }
        public int? TotalCount { get; set; }


    }


    public partial class FormASecurityDetail
    {
        public string TypeOfSecurity { get; set; }
        public string DPOrCLID { get; set; }
        public string SecPhy { get; set; }
        public string SecDemat { get; set; }
        public string SecTotal { get; set; }
    }
    public partial class FormAImmediateRelativeDetail
    {
        public string Name { get; set; }
        public string MobNo { get; set; }
        public string PAN_No { get; set; }
        public string Relationship { get; set; }
        public string TypeOfSecurity { get; set; }
        public string DPOrCLID { get; set; }
        public string SecPhy { get; set; }
        public string SecDemat { get; set; }
        public string SecTotal { get; set; }
    }

    public partial class FormATrustedRelativeDetail
    {
        public string Name { get; set; }
        public string MobNo { get; set; }
        public string PAN_No { get; set; }
        public string Relationship { get; set; }
        public string TypeOfSecurity { get; set; }
        public string DPOrCLID { get; set; }
        public string SecPhy { get; set; }
        public string SecDemat { get; set; }
        public string SecTotal { get; set; }
    }
    public partial class FormAEducationEmploymentDetail
    {
        public string InstName { get; set; }
        public string PastEmpName { get; set; }
    }
    public partial class FormAEducation
    {
        public string InstName { get; set; }
        //public string PastEmpName { get; set; }
    }

     public partial class FormAEmploymentDetail
    {
        //public string InstName { get; set; }
        public string PastEmpName { get; set; }
    }
    public class GetFormAReportInput
    {
        public int PageNo { get; set; }
        public string CreatedBy { get; set; }
        public string ReportFromA_Resp { get; set; }
        public int Count { get; set; }
    }

    public class GetFormAReportAidInput
    {
        public int FormAID { get; set; }
        //public string CreatedBy { get; set; }
        public string ReportFromA_Resp { get; set; }
        public int Count { get; set; }
    }


    public class FormEReport
    {
        public int Serial { get; set; }
        public string EmpName { get; set; }
        public string Email { get; set; }
        public string PAN_No { get; set; }
        public string Designation { get; set; }
        public string DIN { get; set; }
        public string EmpCode { get; set; }
        public string CompName { get; set; }
        public string Address { get; set; }
        public FormEImmediateRelativeDetail[] FormEImmediateRelativeDetail { get; set; }
        public FormETrustedRelativeDetail[] FormETrustedRelativeDetail { get; set; }
        public string Signature { get; set; }
        public string CreatedBy { get; set; }
        public string ReportName { get; set; }
        public bool RegulatoryDeclaration { get; set; }
        public bool ContraTradeDeclaration { get; set; }
        public bool DiscloseDeclaration { get; set; }
        public string Remarks { get; set; }
        public string FormEID { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int IsActive { get; set; }
    }

    public partial class FormEinsReport
    {
       // //public int Serial { get; set; }
        public string EmpName { get; set; }
        public string Email { get; set; }
        public string PAN_No { get; set; }
        //public DateTime? EmpDOB { get; set; }
        public string DIN { get; set; }
        public string Designation { get; set; }
        public string EmpCode { get; set; }
        public string CompName { get; set; }
        // //public string MobNo { get; set; }
         public string Address { get; set; }
        // ////public FormASecurityDetail[] FormASecurityDetail { get; set; }
        public FormEImmediateRelativeDetail[] FormEImmediateRelativeDetail { get; set; }
        public FormETrustedRelativeDetail[] FormETrustedRelativeDetail { get; set; }
        // ////public FormAEducationEmploymentDetail[] FormAEducationEmploymentDetail { get; set; }
        public string Signature { get; set; }
        public string CreatedBy { get; set; }
        // public string ReportName { get; set; }
        public bool RegulatoryDeclaration { get; set; }
        public bool ContraTradeDeclaration { get; set; }
        public bool DiscloseDeclaration { get; set; }
        public string Remarks { get; set; }
        public string FormEID { get; set; }
        // //public DateTime? CreatedOn { get; set; }
         public int IsActive { get; set; }
        //// public fe[] fe { get; set; }
    }

    public partial class fe
    {
        //public DateTime? FormCCreatedDate { get; set; }
        public DateTime? FormCSubmittedDate { get; set; }
        //public DateTime? FormCLastDesignatedDate { get; set; }
        public DateTime? FormExpiryDate { get; set; }
        public bool IsActive { get; set; }

    }

    public class FormEImmediateRelativeDetail
    {
        public string Name { get; set; }
        public string MobNo { get; set; }
        public string Relationship { get; set; }
        public string SecApril { get; set; }
        public string SecMarchBought { get; set; }
        public string SecMarchSold { get; set; }
        public string SecMarch { get; set; }
        public string DPOrCLID { get; set; }
        public string PAN_No { get; set; }
    }

    public class FormETrustedRelativeDetail
    {
        public string Name { get; set; }
        public string MobNo { get; set; }
        public string PAN_No { get; set; }
        public string Relationship { get; set; }
        public string TypeOfSecurity { get; set; }
        public string DPOrCLID { get; set; }
        public string SecPhy { get; set; }
        public string SecDemat { get; set; }
        public string SecTotal { get; set; }
    }

    public class GetFormEReportInput
    {
        //public int PageNo { get; set; }
        public string TokenID { get; set; }
        public string ReportFromE_Resp { get; set; }
        public int Count { get; set; }
        public string FormEID { get; set; }
    }

    public class GetEmpDematDetailInput
    {
        public string TokenID { get; set; }
        //public int FormAId { get; set; }
    }

    public class GetEmpDematDetail
    {
        public string EmpName { get; set; }
        public string Email { get; set; }
        public string PAN_No { get; set; }
        public DateTime? DOB { get; set; }
        public string DIN { get; set; }
        public string Designation { get; set; }
        public string EmpID { get; set; }
        public string CompanyName { get; set; }
        public string PhoneNo { get; set; }
        public string Address { get; set; }
    }

    public class GetEmpDematDetailFormE
    {
        public string EmpName { get; set; }
        public string Email { get; set; }
        public string PAN_No { get; set; }
        public DateTime? DOB { get; set; }
        public string DIN { get; set; }
        public string Designation { get; set; }
        public string EmpID { get; set; }
        public string CompanyName { get; set; }
        public string PhoneNo { get; set; }
        public string Address { get; set; }
    }

    public class ViolationSummaryReportInput
    {
        public int PageNo { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string EmpOrRelID { get; set; }
        public string PAN_No { get; set; }
        public string ViolationType { get; set; }
        public int ViolationStatusID { get; set; }
    }

    public class ViolationSummaryReportRes
    {
        public int Serial { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public string EmpID { get; set; }
        public string PAN_No { get; set; }
        public string ViolationType { get; set; }
        public string ViolationStatusName { get; set; }
        public string EmpName { get; set; }
        public string RelPAN { get; set; }
        public string RelName { get; set; }

    }

    public class ESOPAccountsSummary
    {
        public int PageNo { get; set; }
        public string value { get; set; }
        public int? Year2001 { get; set; }
        public int? Year2002 { get; set; }
        public int? Year2003 { get; set; }
        public int? Year2004 { get; set; }
        public int? Year2005 { get; set; }
        public int? Year2006 { get; set; }
        public int? Year2007 { get; set; }
        public int? Year2008 { get; set; }
        public int? Year2009 { get; set; }
        public int? Year2010 { get; set; }
        public int? Year2011 { get; set; }
        public int? Year2012 { get; set; }
        public int? Year2013 { get; set; }
        public int? Year2014 { get; set; }
        public int? Year2015 { get; set; }
        public int? Year2016 { get; set; }
        public int? Year2017 { get; set; }
        public int? Year2018 { get; set; }
        public int? Year2019 { get; set; }
        public int? Year2020 { get; set; }
    }

    public class EsopAccountSummaryReq
    {
        public int? PageNo { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public int? Day { get; set; }
    }

    public class EsopSummaryDays
    {
        public int? D1 { get; set; }
        public int? D2 { get; set; }
        public int? D3 { get; set; }
        public int? D4 { get; set; }
        public int? D5 { get; set; }
        public int? D6 { get; set; }
        public int? D7 { get; set; }
        public int? D8 { get; set; }
        public int? D9 { get; set; }
        public int? D10 { get; set; }
        public int? D11 { get; set; }
        public int? D12 { get; set; }
        public int? D13 { get; set; }
        public int? D14 { get; set; }
        public int? D15 { get; set; }
        public int? D16 { get; set; }
        public int? D17 { get; set; }
        public int? D18 { get; set; }
        public int? D19 { get; set; }
        public int? D20 { get; set; }
        public int? D21 { get; set; }
        public int? D22 { get; set; }
        public int? D23 { get; set; }
        public int? D24 { get; set; }
        public int? D25 { get; set; }
        public int? D26 { get; set; }
        public int? D27 { get; set; }
        public int? D28 { get; set; }
        public int? D29 { get; set; }
        public int? D30 { get; set; }
        public int? D31 { get; set; }
        public string value { get; set; }
    }
    public class EsopSummaryMonth
    {
        public int? January { get; set; }
        public int? February { get; set; }
        public int? March { get; set; }
        public int? April { get; set; }
        public int? May { get; set; }
        public int? June { get; set; }
        public int? July { get; set; }
        public int? August { get; set; }
        public int? September { get; set; }
        public int? October { get; set; }
        public int? November { get; set; }
        public int? December { get; set; }
        public string value { get; set; }
    }
    public class ESOPAccountsOutstandingDtl
    {
        public int SchemeID { get; set; }
        public string GrantName { get; set; }
        public DateTime? GrantDate { get; set; }
        public string value { get; set; }
        public string Vesting1 { get; set; }
        public string Vesting2 { get; set; }
        public string Vesting3 { get; set; }
        public string Vesting4 { get; set; }
        public string Vesting5 { get; set; }
        public string Total { get; set; }
    }

    public class ESOPAccountsOutstandingResponse
    {
        public List<ESOPAccountsOutstandingDtl> Details { get; set; }
        public string GrantName { get; set; }
        public DateTime? GrantDate { get; set; }

    }
    public class EsopAccountsSchemeMst
    {
        public int? schemeid { get; set; }
        public string schemename { get; set; }
    }

    public class ESOPOptionsTrackingDay
    {
        public int id { get; set; }
        public string SchemeName { get; set; }
        public DateTime? GrantDate { get; set; }
        public string value { get; set; }
        public string Vesting1 { get; set; }
        public string Vesting2 { get; set; }
        public string Vesting3 { get; set; }
        public string Vesting4 { get; set; }
        public string Vesting5 { get; set; }
        public string Total { get; set; }
    }

    public class ESOPOptionsTrackingQuarter
    {
        public int id { get; set; }
        public string value { get; set; }
        public string Vesting1 { get; set; }
        public string Vesting2 { get; set; }
        public string Vesting3 { get; set; }
        public string Vesting4 { get; set; }
        public string Vesting5 { get; set; }
        public string Total { get; set; }
    }

    public class ESOPAccountsOptionsTrackingResponse
    {
        public List<ESOPOptionsTrackingDay> Details { get; set; }
        public DateTime? GrantDate { get; set; }
    }

    public class ESOPAccountsOptionsTrackingRequest
    {
        public int? PageNo { get; set; }
        public int? id { get; set; }
        public string schemename { get; set; }
        public int? year { get; set; }
        public int? month { get; set; }
    }


    public class FeedbackRequest
    {
        public string TokenNumber { get; set; }
        public int? Rating { get; set; }
        public string Comment { get; set; }
        public string Browser { get; set; }
        public string Device { get; set; }
        public string Screen { get; set; }
        public int? PageNo { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class FeedbackResponse
    {
        public string TokenNumber { get; set; }
        public int? Rating { get; set; }
        public string Comment { get; set; }
        public string RatingInWords { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string Browser { get; set; }
        public string Device { get; set; }
        public string Screen { get; set; }
        public int? Result { get; set; }
        public int? TotalRows { get; set; }
    }

    public class GrantOptionStatusReportRequest
    {
        public string TokenNumber { get; set; }

        public int PageStart { get; set; }
        public List<string> SchemeArray { get; set; }
    }


    public class GrantOptionStatusReportResponse
    {
        public DateTime GrantDate { get; set; }
        public decimal? NoOfOptions { get; set; }
        public long? NoOfExercisedOptions { get; set; }
        public int? NoOfOptionsVestedNotExercised { get; set; }
        public int? NoOfOptionsUnvested { get; set; }
        public int? NoOfLapsedOptions { get; set; }
        public int? NoOfOptionsUnexercised { get; set; }
        public int? TotalRows { get; set; }
        public int? NoOfOptionsVested { get; set; }
        public int? NoOfOptionsCancelled { get; set; }
    }

    public class LapsedCancelledOptionsReportRequest
    {
        public string TokenNumber { get; set; }
        public int? PageStart { get; set; }
        public int? PageSize { get; set; }
        public List<string> SchemeArray { get; set; }

    }

    public class LapsedCancelledOptionsReportResponse
    {
        public DateTime GrantDate { get; set; }
        public DateTime VestingDate { get; set; }
        public DateTime LapsedCancelledDate { get; set; }
        public int NoOfOptions { get; set; }
        public string Status { get; set; }
        public int TotalRows { get; set; }
    }

    public class ExerciseHistoryRequest
    {
        public string TokenNumber { get; set; }
        public int PageStart { get; set; }
    }

    public class ExerciseHistoryResponse
    {
        public string ExerciseID { get; set; }

        public DateTime ExerciseDate { get; set; }

        public int ID { get; set; }

        public int TotalRows { get; set; }

    }


    public class BonusReportRequest
    {
        public string TokenNumber { get; set; }
        public int PageStart { get; set; }
        public List<string> SchemeArray { get; set; }
    }

    public class BonusReportResponse
    {
        public DateTime GrantDate { get; set; }

        public decimal? NoOfOptions { get; set; }

        public decimal? GrantExercisePrice { get; set; }

        public DateTime BonusDate { get; set; }

        public decimal? NoOfBonusOptions { get; set; }

        public decimal? BonusExercisePrice { get; set; }

        public int TotalRows { get; set; }
    }



    public class GetVestedOptionsRequest
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmpId { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SearchVal { get; set; }
        public DateTime? VestedStartDate { get; set; }
        public DateTime? VestedEndDate { get; set; }
        public DateTime? ExpiryStartDate { get; set; }
        public DateTime? ExpiryEndDate { get; set; }
        public DateTime? ExerciseStartDate { get; set; }
        public DateTime? ExerciseEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string DeviceNumber { get; set; }
        public bool? IsMobile { get; set; }
        public bool? IsWeb { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SchemeNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmployeeId { get; set; }
        public bool? isExcel { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string CostCenter { get; set; }
        public bool? Ismnm { get; set; }
        public bool? EmpStatus { get; set; }
        public List<string> SchemeArray { get; set; }
    }


    public class GetVestedOptionsResponse
    {
        public DateTime? GrantDate { get; set; }
        public DateTime? VestingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public int? VestedOption { get; set; }
        public int? ExpiringInDays { get; set; }
        public int? TotalRows { get; set; }
        public int? OptionVestedAndUnExercised { get; set; }
    }


    public class GetUnvestedOptionsRequest
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmpId { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SearchVal { get; set; }
        public DateTime? VestedStartDate { get; set; }
        public DateTime? VestedEndDate { get; set; }
        public DateTime? ExpiryStartDate { get; set; }
        public DateTime? ExpiryEndDate { get; set; }
        public DateTime? ExerciseStartDate { get; set; }
        public DateTime? ExerciseEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string DeviceNumber { get; set; }
        public bool? IsMobile { get; set; }
        public bool? IsWeb { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string SchemeNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmployeeId { get; set; }
        public bool? isExcel { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string CostCenter { get; set; }
        public bool? Ismnm { get; set; }
        public bool? EmpStatus { get; set; }
        public List<string> SchemeArray { get; set; }
    }

    public class GetUnvestedOptionsResponse
    {
        public DateTime? GrantDate { get; set; }
        public DateTime? VestingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        [JsonProperty("UnvestedOptions")]
        public int? UnvestedOption { get; set; }
        public int? VestingInDays { get; set; }
        public int? TotalRows { get; set; }
    }

    public class RequestExercisePlanning
    {
        public int? PageNo { get; set; }
        public string EmpId { get; set; }

    }


        public class GetNotExercisedOptionsRequest
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmpId { get; set; }
        //  public string grantStartDate { get; set; }
        public string SchemeNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public List<string> SchemeArray { get; set; }
    }

    public class GetNotExercisedOptionsResponse
    {
        public DateTime? GrantDate { get; set; }
        [JsonProperty("OptionsGrantedUOR")]
        public int? NoOfOptions { get; set; }
        public int? UnvestedOption { get; set; }
        public int? TotalBalance { get; set; }
        public int? VestedExercisableOptions { get; set; }
        public int? Lapsed { get; set; }
        public int? TotalRows { get; set; }
        public int? OptionsCancelled { get; set; }
        public int? ExercisedOptions { get; set; }
        public int? OptionsUnexercisedUnvested { get; set; }
        public DateTime? VestingDate { get; set; }
    }

    public class ReportsContentRequest
    {
        public string TokenNumber { get; set; }
    }

    public class ReportsContentResponse
    {
        public List<TotalVestedContent> totalvestedcontent { get; set; }
        public List<TotalUnvestedContent> totalunvestedcontent { get; set; }
        public List<TotalNotExercisedContent> totalnotexercisedcontent { get; set; }
        public List<TotalExercisedContent> totalexercisedcontent { get; set; }
        public List<TotalLapsedContent> totallapsedcontent { get; set; }
        public List<TotalBonusContent> totalbonuscontent { get; set; }
    }

    public class TotalVestedContent
    {
        public int? TotalVestedOptions { get; set; }
        public int? TotalUnexercisedOptions { get; set; }
    }

    public class TotalUnvestedContent
    {
        public int? TotalUnvestedOptions { get; set; }
    }

    public class TotalNotExercisedContent
    {
        public int? TotalUnexercisedOptions { get; set; }

        public int? VestedExercisable { get; set; }

        public int? UnvestedOptions { get; set; }
    }

    public class TotalExercisedContent
    {
        public int? TotalExercisedOptions { get; set; }
    } 
     
    public class TotalLapsedContent
    {
        public int? TotalLapsedOptions { get; set; }
    }

    public class TotalBonusContent
    {
        public int? TotalBonusOptions { get; set; }
    }


    public class TrustSummaryRequest
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string EmpId { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public DateTime? GrantDate { get; set; }
        public string SearchVal { get; set; }       
        public List<string> SchemeArray { get; set; }
    }

    public class VideoTraning
    {
        public string VideoName { get; set; }
        public string VideoPath { get; set; }
    }

}