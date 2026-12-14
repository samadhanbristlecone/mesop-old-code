using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GenieAPI.Models
{
    public class ESOPExtension
    {
        public class EsopAuthReq
        {

            public string TokenNumber { get; set; }

        }

        public class EsopAuthResponse
        {

            public bool IsEsopUser { get; set; }
        }

        public class EmpSchemeSummaryRequestReport
        {
            public int? PageNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string EmpId { get; set; }

            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantEndDate { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string SearchVal { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestedStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestedEndDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExpiryStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExpiryEndDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExerciseStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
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
        public class GetVestedOptionsResponseGenie
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestingDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExpiryDate { get; set; }
            public decimal? ExercisePrice { get; set; }
            public int? VestedOption { get; set; }
            public int? ExpiringInDays { get; set; }
            public int? OptionVestedAndUnExercised { get; set; }
            public string SchemeCode { get; set; }
            public int? SchemeID { get; set; }
        }
        public class GetUnvestedOptionsResponseGenie
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestingDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExpiryDate { get; set; }

            public decimal? ExercisePrice { get; set; }
            [JsonProperty("UnvestedOptions")]
            public int? UnvestedOption { get; set; }
            public int? VestingInDays { get; set; }
        }
        public class GetNotExercisedOptionsResponseGenie
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            [JsonProperty("OptionsGrantedUOR")]
            public int? NoOfOptions { get; set; }
            public int? UnvestedOption { get; set; }
            public int? TotalBalance { get; set; }
            public int? VestedExercisableOptions { get; set; }
            public int? Lapsed { get; set; }
            public int? OptionsCancelled { get; set; }
            public int? ExercisedOptions { get; set; }
            public int? OptionsUnexercisedUnvested { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestingDate { get; set; }
        }
        public class LapsedCancelledOptionsReportResponseGenie
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime VestingDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime LapsedCancelledDate { get; set; }
            public int NoOfOptions { get; set; }
            public string Status { get; set; }
        }
        public class EmpExerciseHistoryResponseNewGenie
        {
            public string SchemeName { get; set; }
            public string GrantOptionID { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ShareTransferredDate { get; set; }
            public int? ExercisedOptions { get; set; }
            public decimal? OptionsGranted { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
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
        public class TrustGrantSummaryResponseReportNew
        {
            //public int? Serial { get; set; }
            public string SchemeName { get; set; }
            public string EmpID { get; set; }
            public string EmpName { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            public string Status { get; set; }
            public decimal? OptionsGranted { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime VestingStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime VestingEndDate { get; set; }
            public int NoOfVestings { get; set; }

            public int? Unvested { get; set; }
            public int? Exercised { get; set; }
            public int? NonExercised { get; set; }
            public int? Vested { get; set; }
        }

        public class TrustGrantSummaryResponseNew
        {
            
                public int SchemeID { get; set; }
            public string SchemeName { get; set; }
            public string EmpID { get; set; }
            public string EmpName { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            public string Status { get; set; }
            public decimal? OptionsGranted { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime VestingStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime VestingEndDate { get; set; }
            public int NoOfVestings { get; set; }
        }
        public class newEmpExerciseHistoryResponsenewGenie
        {
            public string scm { get; set; }
            public List<EmpExerciseHistoryResponseNewGenie> ExerciseReponse { get; set; }
        }
        public class GetVestedOptionsResponse
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestingDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExpiryDate { get; set; }
            public decimal? ExercisePrice { get; set; }
            public int? VestedOption { get; set; } 
            public int? ExpiringInDays { get; set; }
            public int? TotalRows { get; set; }
            public int? OptionVestedAndUnExercised { get; set; }
        }

        public class GetUnvestedOptionsResponse
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestingDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExpiryDate { get; set; }
            public decimal? ExercisePrice { get; set; }
            [JsonProperty("UnvestedOptions")]
            public int? UnvestedOption { get; set; }
            public int? VestingInDays { get; set; }
            public int? TotalRows { get; set; }
        }

        public class IndividualOptionSummaryPDFReq
        {
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenNumber { get; set; }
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
            [JsonConverter(typeof(CustomDateTimeConverter))]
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
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime VestingDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime ExpiryDate { get; set; }
            public int OptionsVested { get; set; }
            public int UnvastedOptions { get; set; }
            public int LapsedOptions { get; set; }
            public int CancelledOptions { get; set; }
        }

        public class IndividualOptionsSummaryExerciseDetails
        {
            public int? SchemeID { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExerciseDate { get; set; }
            public string ExercisePrice { get; set; }
            public int? ExerciseQty { get; set; }
            public decimal? PerquisitePayable { get; set; }
            public decimal? PerquisiteValue { get; set; }
            public string PerqFMV { get; set; }
        }

        public class IndividualOptionSummaryPDFRes
        {
            public List<IndividualOptionSummaryEmployeeDetails> EmpDetailsPDFReport { get; set; }
            public List<IndividualOptionSummarySchemeDetails> SchemeDetails { get; set; }
        }

        public class RequestExercisePlanning
        {

            public string EmpId { get; set; }
        }

        public class ExercisePlanningResponse
        {
            //public int? TotalRows { get; set; }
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

        public class EmpSchemeSummaryRequest
        {
            public int? PageNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string EmpId { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantEndDate { get; set; }
            // [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }

            public string SearchVal { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestedStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestedEndDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExpiryStartDate { get; set; }
            public DateTime? ExpiryEndDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ExerciseStartDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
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

        public class EmpExerciseHistoryResponseNew
        {
            public int? Serial { get; set; }
            public string SchemeName { get; set; }
            public string GrantOptionID { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? ShareTransferredDate { get; set; }
            public int? ExercisedOptions { get; set; }
            public decimal? OptionsGranted { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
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

        public class newEmpExerciseHistoryResponsenew
        {
            public string scm { get; set; }
            public List<EmpExerciseHistoryResponseNew> ExerciseReponse { get; set; }
        }

        public class GetNotExercisedOptionsResponse
        {
            [JsonConverter(typeof(CustomDateTimeConverter))]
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
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime? VestingDate { get; set; }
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
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime GrantDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime VestingDate { get; set; }
            [JsonConverter(typeof(CustomDateTimeConverter))]
            public DateTime LapsedCancelledDate { get; set; }
            public int NoOfOptions { get; set; }
            public string Status { get; set; }
            public int TotalRows { get; set; }
        }
    }
}