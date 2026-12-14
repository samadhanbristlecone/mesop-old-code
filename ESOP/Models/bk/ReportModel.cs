using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class EmpSchemeSummaryRequest
    {
        public int? PageNo { get; set; }
        public string EmpId { get; set; }
        public DateTime? GrantStartDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        public string SearchVal { get; set; }
        public DateTime? VestedStartDate { get; set; }
        public DateTime? VestedEndDate { get; set; }
        public DateTime? ExpiryStartDate { get; set; }
        public DateTime? ExpiryEndDate { get; set; }
        public DateTime? ExerciseStartDate { get; set; }
        public DateTime? ExerciseEndDate { get; set; }
        public string DeviceNumber { get; set; }
        public bool? IsMobile { get; set; }
        public bool? IsWeb { get; set; }
        public string SchemeNo { get; set; }
        public string EmployeeId { get; set; }
        public bool? isExcel { get; set; }
        public string CostCenter { get; set; }
        public bool? Ismnm { get; set; }     
    }

    public class ReportUIMappingRequest
    {
        public int Role { get; set; }
        public string Status { get; set; }
    }

    public class ReportUIMappingResponse
    {
        public string ReportName { get; set; }
        public string URL { get; set; }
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
        public string DOB { get; set; }
        public string CountryName { get; set; }
        public string LocationName { get; set; }
        public string PersonnelSubarea { get; set; }
        public string SBU { get; set; }
        public string DepartmentName { get; set; }
        public bool? InsiderEmp { get; set; }
        public string CostCenterName { get; set; }
        public DateTime? LWD { get; set; }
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
        public string GrantDate { get; set; }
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
        public string TokenNumber { get; set; }
    }

    #region New Exercise Employee Report 
    public class newEmpExerciseHistoryResponse
    {
        public string scm { get; set; }
        public List<EmpExerciseHistoryResponse> ExerciseReponse { get; set; }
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
}