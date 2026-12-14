using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ESOP.Helper.Alerts;

namespace ESOP.Models
{
    public class EsopStatus
    {
        public List<SchemeMaster> schemeMasters { get; set; }
        public List<SchemeVestingMapping> schemeVestingMappings { get; set; }
        public List<_EmployeeExerciseForm> employeeExerciseForms { get; set; }
        public List<RSUGrantMapping> rsuGrantMappings { get; set; }
        public List<VestedOptionsResults> VestedOptionsResult { get; set; }

    }


    public class GetRecalculateExercisesRequest
    {
        public string Token { get; set; }
    }

    public class ExerciseOptionsByExerciseId
    { 
        public decimal FMV { get; set; }
        public string ExerciseNumber { get; set; }
        public long OptionsExercised { get; set; }
        public DateTime ExerciseDate { get; set; }
        public int ExerciseId { get; set; }

    }

    public class GetRecalculateExercisesResponse
    {
        public decimal FMV { get; set; }
        public string ExerciseNumber { get; set; }
        public long OptionsExercised { get; set; }
        public DateTime ExerciseDate { get; set; }
        public decimal TotalAmount { get; set; }

        public int ExerciseId { get; set; }
    }


    public class IndividualSchemeExerciseDetails
    {
       public decimal ExercisePrice { get; set; }            
         public long ExerciseOptions { get; set; }
    }


    // [START] GetExercisableVestings
    public class ExercisableVestingsRequest
    {
        public string TokenNumber { get; set; }
        public int SchemeId { get; set; }
        public int ExerciseOptions { get; set; }
    }


    public class ExercisableVestingsResponse
    {
        public int Id { get; set; }
        public int  EmployeeVestingOptionsId { get; set; }
        public int? ExercisableOptions { get; set; }
        public int? ExerciseOptions { get; set; }
        public DateTime GrantDate { get; set; }
        public DateTime VestingDate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }

    //[END] GetExercisableVestings

    public class LotData
    {
        public string ID { get; set; }
        public int Lotcount { get; set; }
        public object ResponseData { get; set; }

    }

    public class ExerciseListForLot
    {
        public int ExerciseId { get; set; }
        public int? ExerciseRequestID { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public string Entity { get; set; }
        public string SBU { get; set; }
        public string DPIDNo { get; set; }
        public string DPName { get; set; }
        public decimal? ExercisePrice { get; set; }
        public List<string> SchemeName { get; set; }
        public string EmpID { get; set; }
        public DateTime? DateofTransaction { get; set; }
        public string ModeofPayment { get; set; }
        public string Status { get; set; }
        public string EmpName { get; set; }
        public string ExerciseNumber { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public string MNMISIN { get; set; }
        public decimal? ExerciseAmount { get; set; }
        public long? OptionsOpted { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public string TypeofPayment { get; set; }
        public int? Serial { get; set; }
    }

    public class EsopStatus_Vesting
    {
        public List<VestedOptionsResults> VestedOptionsResult { get; set; }

    }
    public class GetEsopStatus : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
        public int SchemeID { get; set; }
    }

    public class GetEsopStatusNewE
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
    }
    public class GetEsopStatusNew
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
        public int TransactionId { get; set; }
    }

    //[START] exercise date filter
    public class GetEsopStatusByDate
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
        public int TransactionId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
       
    }

    //[END] exercise date filter

    public class AccountStatusRes
    {

        public Boolean AccountStatus { get; set; }
        public string message { get; set; }
    }
    public class GetEmployeeExerciseForm : BaseClass
    {
        [Required]
        public int ID { get; set; }
    }

    public class ExerciseListResponse
    {

        public object ExerciseList { get; set; }
        public int count { get; set; }
    }

    public class EmployeeExerciseF
    {
        public string GrantOptionId { get; set; }
        public int SchemeID { get; set; }
        public decimal OptionsGranted { get; set; }
        public int TotalOptions { get; set; }
        public int VestedOptions { get; set; }
        public int ExercisePrice { get; set; }
        public int BonusPercent { get; set; }
        public bool Status { get; set; }
        public DateTime LapseDate { get; set; }
        public int Exercised { get; set; }
        public int Exerciseable { get; set; }
        public DateTime AllocationDate { get; set; }
        public int CancelledOptions { get; set; }
        public string SchemeCode { get; set; }
        public string SchemeName { get; set; }
        public int VestingMonths { get; set; }
        public string SchemeValidFrom { get; set; }
        public string FieldForDOSeparation { get; set; }
        public DateTime GrantDate { get; set; }
        public DateTime BonusDate { get; set; }
        public string ResidueOptionAdjustment { get; set; }
    }
    public class EmployeeExercise : BaseClass
    {
        public int ExerciseID { get; set; }
        public int SchemeID { get; set; }
        public string TokenNumber { get; set; }
        public decimal ExercisePrice { get; set; }
        public int OptionsOpted { get; set; }
        public decimal PerquisiteTax { get; set; }
        public bool isPerquisiteTaxPaid { get; set; }
        public bool isOfferedPricePaid { get; set; }
        public decimal InternetPaymentCharges { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public DateTime ExerciseDate { get; set; }
        public ChequePaymentLog ExerciseChequePaymentLog { get; set; }
        public OnlinePaymentLog ExerciseOnlinePaymentLog { get; set; }
        public ChequePaymentLog chequePaymentLog { get; set; }
        public OnlinePaymentLog onlinePaymentLog { get; set; }
        public string Approval { get; set; }
        public string Remarks { get; set; }
    }

    public class PayInRequest : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string PaymentType { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string BankType { get; set; }
        // [RegularExpression("^([A-Za-z0-9 .,@:*'!_-&]+)$",ErrorMessage ="Invalid request")]
        public string EmployeeType { get; set; }
        public int? PageStart { get; set; }
        public int LotId { get; set; }
    }

    public class Lot
    {
        public int LotId { get; set; }
        public string LotName { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string Status { get; set; }
        public bool? IsClosable { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool IsPayInGenerated { get; set; }
    }

    public class GetLotDetailsRequest : BaseClass
    {
        public int LotId { get; set; }
        public int? PageStart { get; set; }
    }
    public class CloseLotsRequest : BaseClass
    {
        public List<int> Lots { get; set; }
    }

    public class SAPUpdationRequest
    {
        public int PageNo { get; set; }
        public string Search { get; set; }
    }


    public class SAPTaxItem
    {
        public string pernr { get; set; }
        public string exercise_num { get; set; }
        public string exercise_date { get; set; }
        public string date1 { get; set; }
        public string perq_value { get; set; }
        public string esop_adj { get; set; }
        public string esop_vol_tax { get; set; }
        public string esop_emp_name { get; set; }
        public string currency { get; set; }
    }

    public class SAPTaxItemResponse
    {
        public int pernr { get; set; }
        public string date1 { get; set; }
        public float perqValue { get; set; }
        public float esopAdj { get; set; }
        public string esopEmpName { get; set; }
        public string currency { get; set; }
        public string exerciseNum { get; set; }
        public string exercise_date { get; set; }
        public string sapStatusType { get; set; }
        public string sapStatusMesg { get; set; }
    }


    public class PendingSAPTaxUpdation
    {
        public int? TotalRows { get; set; }
        public string Name { get; set; }
        public string TokenNumber { get; set; }
        public string Entity { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal ExerciseAmount { get; set; }
        public decimal PerquisiteValue { get; set; }
        public decimal PerquisiteTax { get; set; }
        public DateTime ExerciseDate { get; set; }
    }

    public class SAPTaxUpdation
    {
        public int? TotalRows { get; set; }
        public string Name { get; set; }
        public string TokenNumber { get; set; }
        public string Entity { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal ExerciseAmount { get; set; }
        public decimal PerquisiteValue { get; set; }
        public decimal PerquisiteTax { get; set; }
        public DateTime ExerciseDate { get; set; }
        public DateTime PushedDate { get; set; }
        public string Status { get; set; }
    }
    public class GetLotListRequest : BaseClass
    {
        public int? PageStart { get; set; }
    }

    public class GetLotsRequest : BaseClass
    {
        public string Status { get; set; }
        public string LotName { get; set; }
    }

    public class CreateLotRequest : BaseClass
    {
        public List<int> ExerciseIds { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string LotName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public class CreateLotResponse
    {
        public List<LotError> Errors { get; set; }
        public string Message { get; set; }
    }

    public class LotError
    {
        public int ExerciseId { get; set; }
        public string Error { get; set; }
    }

    public class GetExerciseListForLotRequest : BaseClass
    {
        public DateTime? startDate { get; set; }
        public DateTime? endDate { get; set; }
        public int? PageStart { get; set; }
    }

    //[START] DownloadForm

    public class DownloadForm
    {
        public List<string> ExerciseNumber { get; set; } 
        public int? LotID { get; set; }       
    }   

    //[END] DownloadForm

    public class PayInListResponse
    {
        public List<PayInListEx> payInListEx { get; set; }
        public List<PayInListPT> payInListPT { get; set; }
    }

    public class PayInList
    {
        public string Amount { get; set; }
        public string ChequeNumber { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string AccountNo { get; set; }
    }

    public class PayInListPT
    {
        [JsonProperty(PropertyName = "Sr No.")]
        public int? SrNo { get; set; }

        [JsonProperty(PropertyName = "Tax Amount Received(Rs.)")]
        public string Amount { get; set; }

        [JsonProperty(PropertyName = "Cheque/DD/PO Number")]
        public string ChequeNumber { get; set; }

        [JsonProperty(PropertyName = "Chq./DD/PO Date")]
        public DateTime? ChequeDate { get; set; }

        [JsonProperty(PropertyName = "Bank Name")]
        public string BankName { get; set; }

        public string Branch { get; set; }

        [JsonProperty(PropertyName = "Account Number")]
        public string AccountNo { get; set; }

        [JsonProperty(PropertyName = "Tax confirmation mail dated")]
        public DateTime? PT { get; set; }

        public string Entity { get; set; }

        [JsonProperty(PropertyName = "Employee ID")]
        public string EmployeeID { get; set; }

        [JsonProperty(PropertyName = "Employee Name")]
        public string EmployeeName { get; set; }
    }

    public class PayInListEx
    {
        [JsonProperty(PropertyName = "Sr No.")]
        public int? SrNo { get; set; }

        [JsonProperty(PropertyName = "Exercise Amount Received (Rs.)")]
        public string Amount { get; set; }

        [JsonProperty(PropertyName = "Cheque/DD/PO Number")]
        public string ChequeNumber { get; set; }

        [JsonProperty(PropertyName = "Chq./DD/PO Date")]
        public DateTime? ChequeDate { get; set; }

        [JsonProperty(PropertyName = "Bank Name")]
        public string BankName { get; set; }

        public string Branch { get; set; }

        [JsonProperty(PropertyName = "Account Number")]
        public string AccountNo { get; set; }

        public string Entity { get; set; }

        [JsonProperty(PropertyName = "Employee ID")]
        public string EmployeeID { get; set; }

        [JsonProperty(PropertyName = "Employee Name")]
        public string EmployeeName { get; set; }
    }

    public class ExerciseTransactionResponse
    {
        public int? ExId { get; set; }
        public string ExNo { get; set; }
    }
    public class EmployeeExercise_ : BaseClass
    {
        public Boolean IsHDFC { get; set; }
        public int ExerciseID { get; set; }
        public int? SchemeID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
        public decimal? ExercisePrice { get; set; }
        public int? OptionsOpted { get; set; }
        public decimal PerquisiteTax { get; set; }
        public bool isPerquisiteTaxPaid { get; set; }
        public bool isOfferedPricePaid { get; set; }
        public decimal InternetPaymentCharges { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string ExercisePaymentMethod { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string PerquesitePaymentMethod { get; set; }
        public DateTime ExerciseDate { get; set; }
        public List<ChequePaymentLog> ExerciseChequePaymentLog { get; set; }
        public OnlinePaymentLog ExerciseOnlinePaymentLog { get; set; }
        public List<ChequePaymentLog> PerquisiteChequePaymentLog { get; set; }
        public OnlinePaymentLog onlinePaymentLog { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Approval { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Remarks { get; set; }
        public decimal? BonusPercent { get; set; }
        public Boolean ApplicationFormMode { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Action { get; set; }
    }
    public class GetEmployeeExercise : BaseClass
    {
        public string TokenNumber { get; set; }
    }


    public class ExerciseList : BaseClass
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string ExerciseNumber { get; set; }
        public int PageNo { get; set; }
    }

    public class ExerciseNowResponse
    {
        public int ExerciseID { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal? OfferedPrice { get; set; }
        public string Message { get; set; }
    }

    public class ChequePaymentLog
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string IFSCCode { get; set; }
        [RegularExpression("^([A-Za-z0-9 .@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string InstrumentNumber { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Status { get; set; }
        public DateTime ChequeDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string BankName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Branch { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string AccountNumber { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TypeAcc { get; set; }

        public string ChequeImage { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string InstrumentType { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string AmountInWords { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Amount { get; set; }
        public Boolean IsHDFC { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Mode { get; set; }

        public bool? isUTR { get; set; }
    }
    public class OnlinePaymentLog
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string BankName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TransactionReferenceNumber { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Status { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string StatusMessage { get; set; }
        public DateTime StatusDate { get; set; }
    }

    public class Vestingexcisable
    {
        public int SchemeID { get; set; }
        public string TokenNumber { get; set; }
        public int OptionsOpted { get; set; }
        public decimal PerquisiteTax { get; set; }
        public DateTime ExerciseDate { get; set; }
        public decimal OfferedPrice { get; set; }
        public decimal MarketPrice { get; set; }
        public string Approval { get; set; }
        public string Remarks { get; set; }
    }

    public class Vesting
    {
        public decimal Months { get; set; }
        public decimal Percentage { get; set; }
        public DateTime LapseDate { get; set; }
        public DateTime? VestingDate { get; set; }
    }

    public class VestingHistory
    {
        public int SchemeID { get; set; }
        public string TokenNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public string SchemeName { get; set; }
        public string GrantOptionId { get; set; }
        public decimal ExercisePrice { get; set; }
        public decimal OptionsGranted { get; set; }
        public int CancelledOptions { get; set; }

        public int? Vested { get; set; }
        public decimal? Unvested { get; set; }
        public int? Exercised { get; set; }
        public int? Exerciseable { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public decimal? OptionLapsed { get; set; }
        public decimal? OptionsGranted_B { get; set; }
        public decimal? VestedOptions_B { get; set; }
        public decimal? Exerciseable_B { get; set; }
        public decimal? Exercised_B { get; set; }
        public decimal? UnvestedOptions_B { get; set; }
        public List<Vesting> VestingsSchedule { get; set; }
        public List<Vestingexcisable> ExerciseDetails { get; set; }

    }

    public class ExerciseListGet
    {
        public int? ExerciseID { get; set; }
        public string Approval { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public string ExerciseNumber { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public string GrantOptionId { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public bool? isOfferedPricePaid { get; set; }
        public bool? isPerquisiteTaxPaid { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? OfferedPrice { get; set; }
        public int? OptionsOpted { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public string Remarks { get; set; }
        public int? SchemeID { get; set; }
        public string TokenNumber { get; set; }

        public string EmpName { get; set; }
        public string EmpID { get; set; }
        public int? Entity { get; set; }
        public int? SBU { get; set; }
        public string DPIDNo { get; set; }
        public string ClientID { get; set; }
        public string AccountNo { get; set; }
        public string DPName { get; set; }
        public string SchemeName { get; set; }
        public string SchemeCode { get; set; }
        public decimal? ExercisePrice { get; set; }
        public List<FileNamesList> objFileNamesList { get; set; }
    }



    public class PayementListGet : PaymentDetails
    {
        public DateTime? ExerciseDate { get; set; }
        public string GrantOptionId { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public bool? isOfferedPricePaid { get; set; }
        public bool? isPerquisiteTaxPaid { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? OfferedPrice { get; set; }
        public int? OptionsOpted { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public string Entity { get; set; }
        public string SBU { get; set; }
        public string DPIDNo { get; set; }
        public string ClientID { get; set; }
        public string AccountNo { get; set; }
        public string DPName { get; set; }
        public decimal? ExercisePrice { get; set; }


        public int? ExerciseRequestID { get; set; }
        public int? SchemeId { get; set; }
        public string SchemeCode { get; set; }
        public string SchemeName { get; set; }
        public string ExerciseNumber { get; set; }
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public DateTime? DateofTransaction { get; set; }
        public string TypeofPayment { get; set; }
        public decimal Amount { get; set; }
        public string ModeofPayment { get; set; }
        public string Status { get; set; }
        public object objPaymentresp { get; set; }
        public string Remarks { get; set; }
        public Boolean ApplicationFormMode { get; set; }

    }

    public class PaymentListAcknowledge
    {
        public int PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string TokenNumber { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string Status { get; set; }
    }

    public class PayementListGetNew : PaymentDetails
    {
        public DateTime? ExerciseDate { get; set; }
        public string GrantOptionId { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public bool? isOfferedPricePaid { get; set; }
        public bool? isPerquisiteTaxPaid { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? OfferedPrice { get; set; }
        public long? OptionsOpted { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public string Entity { get; set; }
        public string SBU { get; set; }
        public string DPIDNo { get; set; }
        public string ClientID { get; set; }
        public string AccountNo { get; set; }
        public string DPName { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? ExerciseAmount { get; set; }
        public string MNMISIN { get; set; }

        public int? ExerciseRequestID { get; set; }
        public int? SchemeId { get; set; }
        public List<string> SchemeName { get; set; }
        public string SchemeCode { get; set; }
        public string ExerciseNumber { get; set; }
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public DateTime? DateofTransaction { get; set; }
        public string TypeofPayment { get; set; }
        public decimal Amount { get; set; }
        public string ModeofPayment { get; set; }
        public string Status { get; set; }
        public object objPaymentresp { get; set; }
        public string Remarks { get; set; }
        public Boolean ApplicationFormMode { get; set; }

    }
}

public class PaymentList : BaseClass
{
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string TokenNumber { get; set; }
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string ExerciseNumber { get; set; }
    public int PageNo { get; set; }
}
public class PaymentListResponse
{
    public string Message { get; set; }
    public object ResponseData { get; set; }

    public int count { get; set; }
    public string LastLotNumber { get; set; }
}
public class PaymentDetails
{
    public string Mode { get; set; }
    public string BankName { get; set; }
    public string InstrumentNumber { get; set; }
    public string InstrumentType { get; set; }
    public DateTime? ChequeDate { get; set; }
    public string ChequeImage { get; set; }
    public decimal Amount { get; set; }
    public string IFSCCode { get; set; }
    public string Branch { get; set; }
    public string AccountNumber { get; set; }
    public string TypeAcc { get; set; }
    public string AmountInWords { get; set; }


}

public class PaymentDetailsPG
{
    public string TransactionId { get; set; }
    public double? Amount { get; set; }
    public double? TransactionFee { get; set; }
    public string BankName { get; set; }
    public string PaymentMode { get; set; }
    public string PaymentStatus { get; set; }
    public DateTime? TransactionDate { get; set; }
    public bool IsCurrent { get; set; }
    public double? ExerciseAmount { get; set; }
    public double? PerquesiteTax { get; set; }
    //public string Approval { get; set; }
    public string ExerciseSubTransactionId { get; set; }
    public string ExercisePaymentId { get; set; }
    public string PerquesiteSubTransactionId { get; set; }
    public string PerquesitePaymentId { get; set; }
    public string BankReferenceNumber { get; set; }
    public bool? IsNRI { get; set; }
    public string AccountNo { get; set; }
    public string Branch { get; set; }
    public bool? BankDetailsExist { get; set; }
    public string Error { get; set; }

}

public class PaymentDetailsNew
{
    public string EmployeeName { get; set; }
    public string TokenNo { get; set; }
    public string Mode { get; set; }
    public string BankName { get; set; }
    public string InstrumentNumber { get; set; }
    public string InstrumentType { get; set; }
    public DateTime? ChequeDate { get; set; }
    public string ChequeImage { get; set; }
    public string Amount { get; set; }
    public string IFSCCode { get; set; }
    public string Branch { get; set; }
    public string AccountNumber { get; set; }
    public string TypeAcc { get; set; }
    public string AmountInWords { get; set; }
    public bool IsHDFC { get; set; }
    public bool? isUTR { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public decimal? PerquisiteTax { get; set; }
    public decimal? OfferedPrice { get; set; }
    public string Particulars { get; set; }
    public int? OptionsOpted { get; set; }

}

public class PaymentListFilterNew
{
    public int PageNo { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string TokenNumber { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string SearchVal { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string toDate { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string FromDate { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string Status { get; set; }
}

public class PaymentListFilter
{
    public string TokenNumber { get; set; }
    public string EmployeeID { get; set; }
    public string ModePayment { get; set; }
    public decimal Amount { get; set; }
    public string TypePayment { get; set; }
    //public int? ExerciseNo { get; set; }
    public string ExerciseNo { get; set; }
    public string toDate { get; set; }
    public int PageNo { get; set; }
    public string FromDate { get; set; }
    public string SchemeCode { get; set; }
    public string SearchKey { get; set; }


}

public class AddPaymentGatewayExerciseRequest
{
    public string TransactionId { get; set; }
}

public class SubmitBankDetailsRequest
{
    public string TransactionId { get; set; }
    public string BankName { get; set; }
    public string Branch { get; set; }
    public string AccountNo { get; set; }
}
public class PaymentExerciseDeatils
{
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string ExerciseNo { get; set; }

}

public class PaymentExerciseDeatilsExId
{
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public int ExerciseId { get; set; }

}

public class SubmitPaymentListStatus
{
    public string TokenNumber { get; set; }
    public string EmployeeID { get; set; }
    public int? ExerciseRequestID { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
}

public class SubmitPaymentListStatusResponse
{
    public string ID { get; set; }
    public int? ExerciseID { get; set; }
    public string Message { get; set; }
}

public class SubmitPaymentListStatusResponseNew
{
    public string ID { get; set; }
    public int? ExerciseID { get; set; }
    public string Message { get; set; }
    public AlertResponse alertResponse { get; set; }
}

public class ExerciseCertificateDetailsRequest
{
    public string Token { get; set; }
}

public class VestingAndExerciseDetails
{
    public DateTime GrantDate { get; set; }
    public DateTime VestingDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int OptionsVestedAndExercisable { get; set; }
    public int UnvestedOptions { get; set; }
    public int LapsedOptions { get; set; }
    public int CancelledOptions { get; set; }

}


public class ExerciseDetails
{
    public DateTime GrantDate { get; set; }
    public DateTime ExerciseDate { get; set; }
    public double ExercisePrice { get; set; }
    public int ExercisedQuantity { get; set; }
    public double PerquisiteFMV { get; set; }
    public double PerquisiteValue { get; set; }
    public double PerquisitePayable { get; set; }
}

public class ExerciseCertificateDetails
{
    public IndividualOptionSummaryEmployeeDetails EmployeeDetails { get; set; }
    public List<VestingAndExerciseDetails> VestingAndExerciseDetails { get; set; }
    public List<ExerciseDetails> ExerciseDetails { get; set; }
}
public class SubmitPaymentListStatus_req
{
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string TokenNumber { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string EmployeeID { get; set; }
    // public int? ExerciseRequestID { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string Status { get; set; }
    //public string Remarks { get; set; }
    public List<ExerciseLists> ExerciseList { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string ExercisedStatus { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string PerquisiteStatus { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string ExercisedRemarks { get; set; }
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string PerquisiteRemarks { get; set; }
}

public class ExerciseLists
{
    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
    public string EmployeeID { get; set; }
    public int? ExerciseRequestID { get; set; }
}
public class VestedOptionsResults
{
    public int? LedgerId { get; set; }

    public string GrantOptionId { get; set; }
    public int? SchemeID { get; set; }
    public decimal? Percentage { get; set; }
    public decimal? OptionsGranted { get; set; }
    public decimal? OptionsGranted_B { get; set; }
    public int? TotalOptions { get; set; }
    public int? VestedOptions { get; set; }
    public int? VestedOptions_B { get; set; }
    public decimal? ExercisePrice { get; set; }
    public decimal? BonusPercent { get; set; }
    public Boolean Status { get; set; }
    public DateTime? VestingDate { get; set; }
    public DateTime? LapseDate { get; set; }
    public int? Exercised { get; set; }
    public int? Exercised_B { get; set; }
    public int? Exerciseable { get; set; }
    public int? Exerciseable_B { get; set; }
    public DateTime? AllocationDate { get; set; }
    public int? CancelledOptions { get; set; }
    public string SchemeCode { get; set; }
    public string SchemeName { get; set; }
    public decimal? VestingMonths { get; set; }
    public string SchemeValidFrom { get; set; }
    public string FieldForDOSeparation { get; set; }
    public DateTime? GrantDate { get; set; }
    public DateTime? BonusDate { get; set; }
    public string ResidueOptionAdjustment { get; set; }
    public decimal? UnvestedOptions { get; set; }
    public decimal? UnvestedOptions_B { get; set; }
    public string OnHoldStatus { get; set; }
    public int? MinimumOptions { get; set; }
    public string GrantType { get; set; }
    public int? CancelledOptionsExerciseable { get; set; }
    public decimal? OptionsLapsed { get; set; }
    public decimal? OptionsLapsed_B { get; set; }
}

public class ExercisePaymentDetails
{
    public int? ExerciseID { get; set; }
    public string Mode { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
}

public class getVestDetails
{
    public int? Vested { get; set; }
    public decimal? Unvested { get; set; }
    public int? Exercised { get; set; }
    public int? Exerciseable { get; set; }
    public decimal? BonusPercent { get; set; }
    public decimal? OptionsGranted { get; set; }
    public string FirstName { get; set; }
    public string Lastname { get; set; }
    public decimal? OptionLapsed { get; set; }

    public decimal? OptionsGranted_B { get; set; }
    public decimal? VestedOptions_B { get; set; }
    public decimal? Exerciseable_B { get; set; }
    public decimal? Exercised_B { get; set; }
    public decimal? UnvestedOptions_B { get; set; }

}

public class _EmployeeExerciseForm
{
    public int? ID { get; set; }
    public Nullable<int> SchemeID { get; set; }
    public string TokenNumber { get; set; }
    public Nullable<int> OptionsOpted { get; set; }
    public Nullable<decimal> MarketPrice { get; set; }
    public Nullable<decimal> PerquisiteTax { get; set; }
    public Nullable<bool> isPerquisiteTaxPaid { get; set; }
    public Nullable<bool> isOfferedPricePaid { get; set; }
    public Nullable<decimal> InternetPaymentCharges { get; set; }
    public string ExercisePaymentMethod { get; set; }
    public Nullable<System.DateTime> ExerciseDate { get; set; }
    public Nullable<int> CreatedBy { get; set; }
    public Nullable<int> ModifiedBy { get; set; }
    public Nullable<System.DateTime> CreatedDate { get; set; }
    public Nullable<System.DateTime> ModifiedDate { get; set; }
    public Nullable<bool> IsActive { get; set; }
    public string ExerciseNumber { get; set; }
    public Nullable<decimal> OfferedPrice { get; set; }
    public string PerquesitePaymentMethod { get; set; }
    public string Approval { get; set; }
    public string Remarks { get; set; }
    public string GrantOptionId { get; set; }
    public string ApprovedBy { get; set; }
    public Nullable<System.DateTime> ApprovedDate { get; set; }
    // public string FileName { get; set; }
    public List<FileNamesList> FileNamesList { get; set; }
    public List<ExercisePaymentDetails> exercisePayments { get; set; }
}

public class EEF_EH_Combined
{
    public int? ID { get; set; }
    public string TokenNumber { get; set; }
    public Nullable<decimal> MarketPrice { get; set; }
    public Nullable<decimal> PerquisiteTax { get; set; }
    public Nullable<decimal> PerquisiteTaxPercent { get; set; }
    public Nullable<bool> isPerquisiteTaxPaid { get; set; }
    public Nullable<bool> isOfferedPricePaid { get; set; }
    public Nullable<decimal> InternetPaymentCharges { get; set; }
    public string ExercisePaymentMethod { get; set; }
    public Nullable<System.DateTime> ExerciseDate { get; set; }
    public Nullable<int> CreatedBy { get; set; }
    public Nullable<int> ModifiedBy { get; set; }
    public Nullable<System.DateTime> CreatedDate { get; set; }
    public Nullable<System.DateTime> ModifiedDate { get; set; }
    public Nullable<bool> IsActive { get; set; }
    public string ExerciseNumber { get; set; }
    public string PerquesitePaymentMethod { get; set; }
    public string Approval { get; set; }
    public string Remarks { get; set; }
    public Nullable<decimal> ExerciseAmount { get; set; }
    public string ApprovedBy { get; set; }
    public long OptionsOpted { get; set; }
    public Nullable<System.DateTime> ApprovedDate { get; set; }
    // public string FileName { get; set; }

    public decimal? OfferedPrice { get; set; }
    public int SchemeId { get; set; }
    public string SchemeName { get; set; }
    public decimal PerquesiteTax { get; set; }
    public string GrantOptionId { get; set; }
    public string SchemeCode { get; set; }
    public int? ExerciseItemId { get; set; }
    public decimal? PerquisiteValue { get; set; }
    public decimal? NetProfit { get; set; }
    public DateTime? ShareTransferDate { get; set; }
    public DateTime? PaymentDate { get; set; }
    public int? ShareValuation { get; set; }

    public DateTime? GrantDate { get; set; }
}

public class EmployeeExerciseFormNew
{
    public int? ID { get; set; }
    public string TokenNumber { get; set; }
    public Nullable<decimal> MarketPrice { get; set; }
    public Nullable<decimal> PerquisiteTax { get; set; }
    public Nullable<decimal> PerquisiteTaxPercent { get; set; }
    public Nullable<bool> isPerquisiteTaxPaid { get; set; }
    public Nullable<bool> isOfferedPricePaid { get; set; }
    public Nullable<decimal> InternetPaymentCharges { get; set; }
    public string ExercisePaymentMethod { get; set; }
    public Nullable<System.DateTime> ExerciseDate { get; set; }
    public Nullable<int> CreatedBy { get; set; }
    public Nullable<int> ModifiedBy { get; set; }
    public Nullable<System.DateTime> CreatedDate { get; set; }
    public Nullable<System.DateTime> ModifiedDate { get; set; }
    public Nullable<bool> IsActive { get; set; }
    public string ExerciseNumber { get; set; }
    public string PerquesitePaymentMethod { get; set; }
    public string Approval { get; set; }
    public string Remarks { get; set; }
    public Nullable<decimal> ExerciseAmount { get; set; }
    public string ApprovedBy { get; set; }
    public long OptionsOpted { get; set; }
    public Nullable<System.DateTime> ApprovedDate { get; set; }
    // public string FileName { get; set; }
    //public List<FileNamesList> FileNamesList { get; set; }
    public List<ExerciseFormMappingBindingModel> FileNamesList { get; set; }
    public List<ExercisePaymentDetails> exercisePayments { get; set; }
    public List<SchemeItem> schemeItems { get; set; }
    public decimal? OfferedPrice { get; set; }
    public bool? HasPGTransactionPending { get; set; }
    public bool? HasPGTransactionFailure { get; set; }
    public DateTime?  ShareTransferDate { get; set; }
    public DateTime? PaymentDate { get; set; }
    public int?  ShareValuation { get; set; }
    public DateTime? LastPaymentDate { get; set; }
    //public bool? TransactionIDExists { get; set; }

}

public class SchemeItem
{
    public int SchemeId { get; set; }
    public string SchemeName { get; set; }
    public long OptionsOpted { get; set; }
    public decimal PerquesiteTax { get; set; }
    public decimal ExerciseAmount { get; set; }
    public string GrantOptionId { get; set; }
    public string SchemeCode { get; set; }
    public int? ExerciseItemId { get; set; }
    public decimal? PerquisiteValue { get; set; }
    public decimal? NetProfit { get; set; }

    public DateTime? GrantDate { get; set; } 
}

public class FileNamesList
{
    public int? ExerciseID { get; set; }
    public string FileName { get; set; }
    public int? FormID { get; set; }

}

public class getexerciseid
{
    public int? ExerciseID { get; set; }
}

#region  multi bonus
public class BonusOptions_Multi
{
    public int? LedgerId { get; set; }
    public string GrantOptionId { get; set; }
    public int? SchemeID { get; set; }
    public decimal? Percentage { get; set; }
    public decimal? OptionsGranted { get; set; }
    public int? TotalOptions { get; set; }
    public int? VestedOptions { get; set; }
    public decimal? ExercisePrice { get; set; }
    public decimal? BonusPercent { get; set; }
    public bool? Status { get; set; }
    public DateTime? VestingDate { get; set; }
    public DateTime? LapseDate { get; set; }
    public int? Exercised { get; set; }
    public int? Exerciseable { get; set; }
    public DateTime? AllocationDate { get; set; }
    public int? CancelledOptions { get; set; }
    public string SchemeCode { get; set; }
    public string SchemeName { get; set; }
    public decimal? VestingMonths { get; set; }
    public string SchemeValidFrom { get; set; }
    public string FieldForDOSeparation { get; set; }
    public DateTime? GrantDate { get; set; }
    public DateTime? BonusDate { get; set; }
    public string ResidueOptionAdjustment { get; set; }
    public decimal? UnvestedOptions { get; set; }
    public string OnHoldStatus { get; set; }
    public int? MinimumOptions { get; set; }
    public string GrantType { get; set; }
    public int? CancelledOptionsExerciseable { get; set; }
    public decimal? OptionsLapsed { get; set; }
    public bool? isBonus { get; set; }

    public int? VestingExpiring90 { get; set; }
}

public class BonusOptions_MultiExpiry
{
    public int? LedgerId { get; set; }
    public string GrantOptionId { get; set; }
    public int? SchemeID { get; set; }
    public decimal? Percentage { get; set; }
    public decimal? OptionsGranted { get; set; }
    public int? TotalOptions { get; set; }
    public int? VestedOptions { get; set; }
    public decimal? ExercisePrice { get; set; }
    public decimal? BonusPercent { get; set; }
    public bool? Status { get; set; }
    public DateTime? VestingDate { get; set; }
    public DateTime? LapseDate { get; set; }
    public int? Exercised { get; set; }
    public int? Exerciseable { get; set; }
    public DateTime? AllocationDate { get; set; }
    public int? CancelledOptions { get; set; }
    public string SchemeCode { get; set; }
    public string SchemeName { get; set; }
    public decimal? VestingMonths { get; set; }
    public string SchemeValidFrom { get; set; }
    public string FieldForDOSeparation { get; set; }
    public DateTime? GrantDate { get; set; }
    public DateTime? BonusDate { get; set; }
    public string ResidueOptionAdjustment { get; set; }
    public decimal? UnvestedOptions { get; set; }
    public string OnHoldStatus { get; set; }
    public int? MinimumOptions { get; set; }
    public string GrantType { get; set; }
    public int? CancelledOptionsExerciseable { get; set; }
    public decimal? OptionsLapsed { get; set; }
    public bool? isBonus { get; set; }

    public int? VestingExpiring90 { get; set; }
    public DateTime? ExpiringDate { get; set; }
    public bool? VestingExpiring30 { get; set; }

}
public class VestedOptionsResult_Multi
{
    public int? LedgerId { get; set; }
    public string GrantOptionId { get; set; }
    public int? SchemeID { get; set; }
    public decimal? Percentage { get; set; }
    public decimal? OptionsGranted { get; set; }
    public int? TotalOptions { get; set; }
    public int? VestedOptions { get; set; }
    public decimal? ExercisePrice { get; set; }
    public decimal? BonusPercent { get; set; }
    public bool? Status { get; set; }
    public DateTime? VestingDate { get; set; }
    public DateTime? LapseDate { get; set; }
    public int? Exercised { get; set; }
    public int? Exerciseable { get; set; }
    public DateTime? AllocationDate { get; set; }
    public int? CancelledOptions { get; set; }
    public string SchemeCode { get; set; }
    public string SchemeName { get; set; }
    public decimal? VestingMonths { get; set; }
    public string SchemeValidFrom { get; set; }
    public string FieldForDOSeparation { get; set; }
    public DateTime? GrantDate { get; set; }
    public DateTime? BonusDate { get; set; }
    public string ResidueOptionAdjustment { get; set; }
    public decimal? UnvestedOptions { get; set; }
    public string OnHoldStatus { get; set; }
    public int? MinimumOptions { get; set; }
    public string GrantType { get; set; }
    public int? CancelledOptionsExerciseable { get; set; }
    public decimal? OptionsLapsed { get; set; }
    public bool? isBonus { get; set; }
    public List<BonusOptions_Multi> BonusOptions { get; set; }
    public int? OptionsAllow { get; set; }
    public int? MaximumOptions { get; set; }
    public int? VestingExpiring90 { get; set; }
}

public class VestedOptionsResult_MultiExpiry
{
    public int? LedgerId { get; set; }
    public string GrantOptionId { get; set; }
    public int? SchemeID { get; set; }
    public decimal? Percentage { get; set; }
    public decimal? OptionsGranted { get; set; }
    public int? TotalOptions { get; set; }
    public int? VestedOptions { get; set; }
    public decimal? ExercisePrice { get; set; }
    public decimal? BonusPercent { get; set; }
    public bool? Status { get; set; }
    public DateTime? VestingDate { get; set; }
    public DateTime? LapseDate { get; set; }
    public int? Exercised { get; set; }
    public int? Exerciseable { get; set; }
    public DateTime? AllocationDate { get; set; }
    public int? CancelledOptions { get; set; }
    public string SchemeCode { get; set; }
    public string SchemeName { get; set; }
    public decimal? VestingMonths { get; set; }
    public string SchemeValidFrom { get; set; }
    public string FieldForDOSeparation { get; set; }
    public DateTime? GrantDate { get; set; }
    public DateTime? BonusDate { get; set; }
    public string ResidueOptionAdjustment { get; set; }
    public decimal? UnvestedOptions { get; set; }
    public string OnHoldStatus { get; set; }
    public int? MinimumOptions { get; set; }
    public string GrantType { get; set; }
    public int? CancelledOptionsExerciseable { get; set; }
    public decimal? OptionsLapsed { get; set; }
    public bool? isBonus { get; set; }
    public List<BonusOptions_MultiExpiry> BonusOptions { get; set; }
    public int? OptionsAllow { get; set; }
    public int? MaximumOptions { get; set; }
    public int? VestingExpiring90 { get; set; }
    public DateTime? ExpiringDate { get; set; }
    public bool? VestingExpiring30 { get; set; }


}
#endregion