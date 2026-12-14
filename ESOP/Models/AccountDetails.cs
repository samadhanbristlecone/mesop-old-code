using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class AccountDetails
    {
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string PANno { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string AadharNo { get; set; }
        // public int? DepositoryID { get; set; }
        // public string DematAccountType { get; set; }
        public int? BankAccTypeID { get; set; }
        public int? FinancialInstID { get; set; }
        // public string DepositoryParticipantsName { get; set; }
        // public string DPIDNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string BackoutterminationNo { get; set; }
        public Boolean? BackoutterminationFlag { get; set; }
        // public string ClientID { get; set; }
        // public string AccountNo { get; set; }
        public int Entity { get; set; }
        public string EntityName { get; set; } //(Current Company Name)
        // public string Entity { get; set; }//(Current Company Name)
        // public int? ConfirmationStatus { get; set; }
        // public DateTime ConfirmationDate { get; set; }        
        //public string NameDPRecord { get; set; }
        public int? CostCenter { get; set; }
        public List<Nominee> nominee { get; set; }
        public DematAccount dematAcc { get; set; }

    }

    public class UserDetails
    {
        public int ID { get; set; }
        public string EmpName { get; set; }
        public string EmpID { get; set; }
        public bool isSuccessful { get; set; }
        public bool isFirstTimeLogin { get; set; }
        public string SuccessMessage { get; set; }
        public string Designation { get; set; }
        public string LoginId { get; set; }
        public string ProfilePicture { get; internal set; }
        public List<iGetRole> GetRole { get; set; }

        public string Message { get; set; }
        //public bool IsAuthenticated { get; set; }
        public bool? isPinSet { get; set; }
    }

    public class iGetRole
    {
        public int RoleId { get; set; }
        public string Role { get; set; }

    }

    public class iLDAP
    {
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string Username { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string Password { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string DeviceNumber { get; set; }
    }

    public class DematAccountQuarterStatus
    {
        public List<QuarterStatusDate> QuarterStatusDates { get; set; }
    }

    public class QuarterStatusDate
    {
        public DateTime QuarterDate { get; set; }
        public List<DematAccountDetails> dematAccountDetails { get; set; }
    }

    public class DematAccountDetails
    {
        public long NoOfShares { get; set; }
        public DateTime CapturedDate { get; set; }
    }
    public class DematAcoount
    {
        public int DematId { get; set; }
        public string DematAccountNo { get; set; }
    }

    public class GrantDiscountTemp
    {
        public string Msg { get; set; }
        public int? TempId { get; set; }
    }

    public class GrantDiscountGenerateSAP
    {
        public int StatusId { get; set; }
        public int? GrantID { get; set; }
        public int? TempId { get; set; }
        public string TokenNo { get; set; }
    }

    public class GrantDiscountDetailsNew
    {
        public Grantdetails GrantDetails { get; set; }
        public List<Vestingwise> VestingWise { get; set; }
        public ArrayList FinancialYearWise { get; set; }
        public string TokenNo { get; set; }
        public int? TempId { get; set; }
    }

    public class SAPEntryRequest
    {
        public int? PageStart { get; set; }
        public int? StatusId { get; set; }
    }

    public class ARSAPEntryRequest
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public string TokenNo { get; set; }
    }

    public class SAPEntryRaw
    {
        public int? Count { get; set; }
        public int? Id { get; set; }
        public int? EntryId { get; set; }
        public string EntryType { get; set; }
        public string FinancialYear { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
        public string Month { get; set; }
        public int? Quarter { get; set; }
        public string Grant { get; set; }
        public int? Vesting { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public DateTime? TriggeredToSAPDate { get; set; }
    }

    public class GLCreditDebit
    {
        public string GLType { get; set; }
        public string GLCode { get; set; }
        public string ACName { get; set; }
        public double Amount { get; set; }
    }

    public class SAPEntries
    {
        public int? Id { get; set; }
        public int? EntryId { get; set; }
        public string EntryType { get; set; }
        public string FinancialYear { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
        public string Month { get; set; }
        public int? Quarter { get; set; }
        public string Grant { get; set; }
        public int? Vesting { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public DateTime? TriggeredToSAPDate { get; set; }
        public List<GLCreditDebit> GLEntries { get; set; }
    }

    public class SAPEntryResponse
    {
        public int? Count { get; set; }
        public List<SAPEntries> SAPEntries { get; set; }
    }

    public class GrantDiscountDetails
    {
        public Grantdetails GrantDetails { get; set; }
        public List<Vestingwise> VestingWise { get; set; }
        public ArrayList FinancialYearWise { get; set; }
        public string TokenNo { get; set; }
    }

    public class Grantdetails
    {
        public int? EntryId { get; set; }
        public int GrantID { get; set; }
        public string GrantName { get; set; }
        public DateTime GrantDate { get; set; }
        public int FinancialYearId { get; set; }
        public string Status { get; set; }
        public int? StatusId { get; set; }
    }

    public class GrantListResponse
    {
        public int Count { get; set; }
        public List<GrantList> Grants { get; set; }
    }

    public class LapseEntryListResponse
    {
        public int Count { get; set; }
        public List<LapseEntryList> LapseEntries { get; set; }
    }

    public class LapseEntryListResponseNew
    {
        public int Count { get; set; }
        public List<LapseEntryListNew> LapseEntries { get; set; }
    }

    public class ExerciseEntryListResponse
    {
        public int Count { get; set; }
        public List<ExerciseEntryList> ExerciseEntries { get; set; }
    }

    public class ExerciseEntryListResponseNew
    {
        public int Count { get; set; }
        public List<ExerciseEntryListNew> ExerciseEntries { get; set; }
    }

    public class ForfeitureEntryListResponseNew
    {
        public int Count { get; set; }
        public List<ForfeitureEntryListNew> ForfeitureEntries { get; set; }
    }

    public class ForfeitureEntryListResponse
    {
        public int Count { get; set; }
        public List<ForfeitureEntryList> ForfeitureEntries { get; set; }
    }

    public class GrantList
    {
        public int GrantID { get; set; }
        public string GrantName { get; set; }
        public DateTime GrantDate { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
    }

    public class LapseEntryList
    {
        public int? Id { get; set; }
        public long NoOfoptions { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
        public DateTime? RefDateFrom { get; set; }
        public DateTime? RefDateTo { get; set; }
    }

    public class LapseEntryListNew
    {
        public int? Id { get; set; }
        public int NoOfoptions { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
        public DateTime? RefDateFrom { get; set; }
        public DateTime? RefDateTo { get; set; }
        public int? QuarterId { get; set; }
        public int? Count { get; set; }
    }

    public class ExerciseEntryListNew
    {
        public int? Id { get; set; }
        public int NoOfoptions { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
        public int QuarterId { get; set; }
        public DateTime? RefDateFrom { get; set; }
        public DateTime? RefDateTo { get; set; }
        public int? Count { get; set; }
    }

    public class ExerciseEntryList
    {
        public int? Id { get; set; }
        public long NoOfoptions { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
        public int QuarterId { get; set; }
    }

    public class ForfeitureEntryList
    {
        public int? Id { get; set; }
        public long NoOfoptions { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
        public string Month { get; set; }
        public int? MonthId { get; set; }
    }

    public class AmortizationEntryListRequest
    {
        public int? PageStart { get; set; }
        public int? StatusId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
    }
    public class AmortizationEntryDetailsRequest
    {
        public int? Id { get; set; }
        public int? MonthId { get; set; }
        public int? FinancialYearId { get; set; }
    }

    public class AmortizationEntryListResponseNew
    {
        public int Count { get; set; }
        public List<AmortizationEntryListNew> AmortizationEntries { get; set; }
    }

    public class AmortizationEntryListNew
    {
        public int? Count { get; set; }
        public int? Id { get; set; }
        public double? Amount { get; set; }
        public long? NoOfoptions { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
        public string Month { get; set; }
        public int? MonthId { get; set; }
    }

    public class AmortizationResponse
    {
        public string TokenNo { get; set; }
        public int? StatusId { get; set; }
        public int? Id { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
        public double? Amount { get; set; }
        public List<AmortizationForfeitureDistribution> AmortizationForfeitureDistributionList { get; set; }
        public List<AmortizationGrantDistribution> AmortizationGrantDistributionList { get; set; }
    }

    public class AmortizationForfeitureDistribution
    {
        public int? AccountingEntryId { get; set; }
        public string GrantName { get; set; }
        public DateTime? GrantDate { get; set; }
        public double? ForfeitureCredit { get; set; }
        public int? VestingTranche { get; set; }
        public double? ApplicableDiscount { get; set; }
        public int? NoOfMonthsSurvived { get; set; }
        public int? FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
        public int? TotalNoOfMonthsSurvived { get; set; }
    }

    public class AmortizationGrantDistribution
    {
        public int? AccountingEntryId { get; set; }
        public string GrantName { get; set; }
        public DateTime? GrantDate { get; set; }
        public double? ContributoryAmount { get; set; }
        public int? ContributoryTranche { get; set; }
        public int? ApplicableMonths { get; set; }
        public double? ContributionTillMonth { get; set; }
        public int? TotalNoOfMonthsSurvived { get; set; }
    }

    public class AmortizationEntryDetails
    {
        public int? StatusId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
        public double? Amount { get; set; }
    }

    public class ForfeitureEntryListNew
    {
        public int? Count { get; set; }
        public int? Id { get; set; }
        public int NoOfoptions { get; set; }
        public string Status { get; set; }
        public string FinancialYear { get; set; }
        public int FinancialYearId { get; set; }
        public int StatusId { get; set; }
        public string Month { get; set; }
        public int? MonthId { get; set; }
    }

    public class Vestingwise
    {
        public int VestingTranche { get; set; }
        public DateTime VestingDate { get; set; }
        public int VestingMonths { get; set; }
        public long? NoOfOptions { get; set; }
        public double? FairValue { get; set; }
        public double? Discounts { get; set; }
    }

    public class TransferListResponse
    {
        public int Count { get; set; }
        public List<ForfeitureEntryListNew> TransferEntries { get; set; }
    }

    public class TransferEntryListRequest
    {
        public int? PageStart { get; set; }
        public int? StatusId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
    }

    public class TransferListSubmit
    {
        public string TokenNo { get; set; }
        public int? StatusId { get; set; }
        public int? Id { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
        public List<TrasferEntriesGrants> TransferEntries { get; set; }
    }

    public class TransferEntries
    {
        public int? GrantId { get; set; }
        public string GrantName { get; set; }
        public DateTime? GrantDate { get; set; }
        public int? FromSectorId { get; set; }
        public string FromSector { get; set; }
        public int? ToSectorId { get; set; }
        public string ToSector { get; set; }
        public int? OptionsTransferred { get; set; }
        public double? TotalCostTillMonth { get; set; }
        public int? TotalOptions { get; set; }
        public double? CostToTransfer { get; set; }
    }

    public class TrasferEntriesGrants
    {
        public int? GrantId { get; set; }
        public string GrantName { get; set; }
        public DateTime? GrantDate { get; set; }
        public List<TransferEntriesInGrant> TransferList { get; set; }
    }

    public class TransferEntriesInGrant
    {
        public int? FromSectorId { get; set; }
        public string FromSector { get; set; }
        public int? ToSectorId { get; set; }
        public string ToSector { get; set; }
        public int? OptionsTransferred { get; set; }
        public double? TotalCostTillMonth { get; set; }
        public int? TotalOptions { get; set; }
        public double? CostToTransfer { get; set; }
    }

    public class VestingwiseD
    {
        public int? VestingTranche { get; set; }
        public int? SchemeVestingId { get; set; }
        public DateTime? VestingDate { get; set; }
        public int? VestingMonths { get; set; }
        public long? NoOfOptions { get; set; }
        public double? FairValue { get; set; }
        public double? Discounts { get; set; }
    }

    public class FYWiseD
    {
        public string FinancialYear { get; set; }
        public int? SchemeVestingId { get; set; }
        public double? Discount { get; set; }
        public int FinancialYearId { get; set; }
    }

    public class LiabilityEntrySubmitRequest
    {
        public string TokenNo { get; set; }
        public List<OutstandingEntry> Entries { get; set; }
    }

    public class LapseEntryResponse
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public string TokenNo { get; set; }
        public int? QuarterId { get; set; }
        public int? FinancialYearId { get; set; }
        public List<LapseEntry> Entries { get; set; }
    }

    public class ForfeitureEntryResponse
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public string TokenNo { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
        public List<ForfeitureEntry> Entries { get; set; }
    }

    public class LapseEntry
    {
        public string GrantName { get; set; }
        public DateTime GrantDate { get; set; }
        public int Tranche { get; set; }
        public DateTime VestingDate { get; set; }
        public long NoOfOptions { get; set; }
        public double? FairValue { get; set; }
        public DateTime LapseDate { get; set; }
        public double? Amount { get; set; }
        public int? GrantId { get; set; }
    }

    public class ForfeitureEntry
    {
        public string GrantName { get; set; }
        public DateTime GrantDate { get; set; }
        public int Tranche { get; set; }
        public DateTime VestingDate { get; set; }
        public long NoOfOptions { get; set; }
        public double? FairValue { get; set; }
        public DateTime LaspseDate { get; set; }
        public double? Amount { get; set; }
        public int? GrantId { get; set; }
    }

    public class FYWise
    {
        public int Tranche { get; set; }
        public string FinancialYear { get; set; }
        public double? Discount { get; set; }
        public int FinancialYearId { get; set; }
    }

    public class GrantDiscountListRequest
    {
        public int? PageStart { get; set; }
        public int? StatusId { get; set; }
        public int? FinancialYearId { get; set; }
        public string SchemeName { get; set; }
    }

    public class LapseEntryListRequest
    {
        public int? PageStart { get; set; }
        public int? StatusId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? QuarterId { get; set; }
    }

    public class ExerciseEntryListRequest
    {
        public int? PageStart { get; set; }
        public int? StatusId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? QuarterId { get; set; }
    }

    public class ForfeitureEntryListRequest
    {
        public int? PageStart { get; set; }
        public int? StatusId { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
    }

    public class GrantDiscountDetailsRequest
    {
        public int SchemeId { get; set; }
    }

    public class LapseEntryDetailsRequest
    {
        public int? Id { get; set; }
        public int? FinancialYearId { get; set; }
        public int? QuarterId { get; set; }
    }

    public class ExerciseEntryDetailsRequest
    {
        public int? Id { get; set; }
        public int? FinancialYearId { get; set; }
        public int? QuarterId { get; set; }
    }

    public class ForfeitureEntryDetailsRequest
    {
        public int? Id { get; set; }
        public int? MonthId { get; set; }
        public int? FinancialYearId { get; set; }
    }

    public class GrantListFilters
    {
        public List<StatusItem> Statuses { get; set; }
        public List<FinancialYearItem> FinancialYears { get; set; }
    }

    public class StatusItem
    {
        public int StatusId { get; set; }
        public string Status { get; set; }
    }

    public class FinancialYearItem
    {
        public int FinancialYearId { get; set; }
        public string FinancialYear { get; set; }
    }

    public class ForfeitureGrantdetails
    {
        public int GrantID { get; set; }
        public string GrantName { get; set; }
        public DateTime GrantDate { get; set; }
    }

    public class ForfeitureVestingwise
    {
        public int VestingTranche { get; set; }
        public DateTime VestingDate { get; set; }
        public int VestingMonths { get; set; }
        public long? Options { get; set; }
        public double? FairValue { get; set; }
        public double? Discounts { get; set; }
        public int SchemeId { get; set; }
    }

    public class ForfeitureFYWise
    {
        public int VestingTranche { get; set; }
        public string FinancialYear { get; set; }
        public double? Discounts { get; set; }
        public int FinancialYearId { get; set; }
        public int SchemeId { get; set; }
    }

    public class ForfeitureResponse
    {
        public string TokenNo { get; set; }
        public int? StatusId { get; set; }
        public int? Id { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
        public List<ForfeitureEntries> ForfeitureEntries { get; set; }
    }

    public class ExerciseResponse
    {
        public string TokenNo { get; set; }
        public int? StatusId { get; set; }
        public int? Id { get; set; }
        public int? FinancialYearId { get; set; }
        public int? QuarterId { get; set; }
        public List<LapseEntry> Entries { get; set; }
    }

    public class ForfeitureEntryDetails
    {
        public int? StatusId { get; set; }
        public int? Id { get; set; }
        public int? FinancialYearId { get; set; }
        public int? MonthId { get; set; }
    }

    public class ForfeitureEntries
    {
        public int GrantID { get; set; }
        public string GrantName { get; set; }
        public DateTime GrantDate { get; set; }
        public List<ForfeitureVestingwise> VestingWise { get; set; }
        public ArrayList FinancialYearWise { get; set; }
    }

    public class GrantDetails
    {
        public string GrantName { get; set; }
        public int GrantId { get; set; }
        public DateTime GrantDate { get; set; }
    }


    public class ForfeitureDetails
    {
        public List<ForfeitureGrantdetails> GrantDetails { get; set; }
        public List<ForfeitureVestingwise> VestingWise { get; set; }        
    }

    public class newValuationHistoryRequest
    {
        public int? PageNo { get; set; }
        public int? id { get; set; }
        public string finYear { get; set; }
        public string expectedLife { get; set; }
        public double? fairValue { get; set; }
        public double? expectedVolatility { get; set; }
        public double? exercisePrice { get; set; }
        public double? expectedDividend { get; set; }
        public double? riskFreeRate { get; set; }
        public string tokenNo { get; set; }
    }

    public class GetValuationHistoryList
    {
        public int? id { get; set; }
        public string finYear { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public class DefferedEmpCompensation
    {
        public int? schemeID { get; set; }
        public string schemeName { get; set; }
        public DateTime? grantDate { get; set; }
        public int? balance { get; set; }
        public decimal? cost { get; set; }

    }

    public class GetFairValue
    {
        public string GrantName { get; set; }
        public string GrantDate { get; set; }
        public string NoofTranches { get; set; }
        public string Vesting1 { get; set; }
        public string Vesting2 { get; set; }
        public string Vesting3 { get; set; }
        public string Vesting4 { get; set; }
        public string Vesting5 { get; set; }

    }

    public class AccountingEntriesVestwise
    {
        public string SchemeId { get; set; }
        public int VestingTranche { get; set; }
        public DateTime? VestingDates { get; set; }
        public decimal? VestingMonths { get; set; }
        public double? NoOfOptions { get; set; }
        public double? FairValue { get; set; }
        public double? Discounts { get; set; }
    }

    public class AccountingEntriesDiscount
    {
        public string SchemeId { get; set; }
        public string Vesting { get; set; }
        public string VestingDate_01 { get; set; }
        public string VestingDate_02 { get; set; }
        public string VestingDate_03 { get; set; }
        public string VestingDate_04 { get; set; }
        public string VestingDate_05 { get; set; }
        public string Total { get; set; }
    }

    public class AccountingEntriesYear
    {
        public int? SchemeId { get; set; }
        public int? Id { get; set; }
        public string FinancialYear { get; set; }
    }

    public class AccountingEntriesScheme
    {
        public int? SchemeId { get; set; }
        public string SchemeName { get; set; }
        public double? FairValue { get; set; }
    }

    public class AccountingEntriesDetails
    {
        public int? SchemeId { get; set; }
        public string SchemeName { get; set; }
        public double? FairValue { get; set; }
        public List<AccountingEntriesVestwise> VestingWise { get; set; }
        public List<AccountingEntriesDiscount> Discount { get; set; }
        public List<AccountingEntriesYear> Years { get; set; }
    }

    public class AccountsSharesWithTrustResponse
    {
        public List<PreBonusSharesWithTrust> PreBonus { get; set; }
        public List<PostBonusSharesWithTrust> PostBonus { get; set; }
    }

    public class UpdateSharesWithTrust
    {
        public int? Id { get; set; }
        public double? PerShareIssuePrice { get; set; }
        public double? FaceValue { get; set; }
        public double? PremiumBonus { get; set; }
        public double? SecPrem { get; set; }
        public double? Balance { get; set; }
        public Int64? NoOfShares { get; set; }
        public Int64? Bonus { get; set; }
        public string TokenNumber { get; set; }
        public bool IsPostBonus { get; set; }
        public string Action { get; set; }

    }

    public class PreBonusSharesWithTrust
    {
        public int? Id { get; set; }
        public double? PerShareIssuePrice { get; set; }
        public double? FaceValue { get; set; }
        public double? PremiumBonus { get; set; }
        public double? SecPrem { get; set; }
        public double? Balance { get; set; }
        public Int64? NoOfShares { get; set; }
        public Int64? Bonus { get; set; }
    }

    public class PostBonusSharesWithTrust
    {
        public int? Id { get; set; }
        public double? PerShareIssuePrice { get; set; }
        public double? FaceValue { get; set; }
        public double? PremiumBonus { get; set; }
        public double? SecPrem { get; set; }
        public double? Balance { get; set; }
        public Int64? NoOfShares { get; set; }
    }

    public class AccountingEntriesSchemeDetails
    {
        public List<AccountingEntriesVestwise> Lapsed { get; set; }
        public List<AccountingEntriesVestwise> Exercised { get; set; }
        public List<AccountingEntriesVestwise> Forfeiture { get; set; }
    }
}