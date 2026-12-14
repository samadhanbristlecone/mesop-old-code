using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class DashboardBinding
    {
        public class GetHR : BaseClass
        {
            [Required]
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenNumber { get; set; }
            public int PageNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string SearchValue { get; set; }

            // public DateTime todayMonth { get; set; }
        }
        public class GetNotifi
        {
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenNumber { get; set; }
            // public string SearchValue { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string Type { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string ExerciseNo { get; set; }
            public DateTime? From { get; set; }
            public DateTime? To { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string Status { get; set; }
        }
        public class Viewed
        {
            //public string TokenNumber { get; set; }           
            public int Id { get; set; }
            public bool IsViewed { get; set; }
        }
        public class Notify
        {
            public int Id { get; set; }
            public string Notification { get; set; }
            public string Type { get; set; }
            public int? ForUser { get; set; }
            public int? ForRole { get; set; }
            public bool? ForAll { get; set; }
            public bool IsViewed { get; set; }
            public DateTime ForSpecficDate { get; set; }
            public DateTime CreatedDate { get; set; }
        }
        public class Stock
        {
            public int ScripCode { get; set; }
            public decimal OpenPrice { get; set; }
            public decimal CurrentClosePrice { get; set; }
            public decimal HighPrice { get; set; }
            public decimal LowPrice { get; set; }
            public decimal BidPrice { get; set; }
            public decimal OfferPrice { get; set; }
            public int BidQty { get; set; }
            public int OfferQty { get; set; }
            public long Volume { get; set; }
            public DateTime Date { get; set; }
        }
        public class GetOpenGrant
        {
            public List<SchemeMaster> sche { get; set; }
            public int Count { get; set; }

        }
        public class EmployeeList
        {
            public string EmpID { get; set; }
            public string EmpName { get; set; }
            public string Designation { get; set; }
            public string OfficialEmailID { get; set; }
            public string EmailID { get; set; }
            public DateTime? DOJ { get; set; }
            public string Reason { get; set; }
            public string Name { get; set; }
            public int? MOSID { get; set; }

        }
        public class GetOnhold
        {
            public List<EmployeeList> emp { get; set; }
            public List<OnHoldHRDash> holdEmp { get; set; }
            public List<TransferCaseDashBoard> transferEmp { get; set; }
            public int Count { get; set; }

        }

        public class GetOnHoldNew
        {
            public List<EmployeeList> emp { get; set; }
            public List<OnHoldHRDashNew> holdEmp { get; set; }
            public List<TransferCaseDashBoard> transferEmp { get; set; }
            public int Count { get; set; }
        }
        public class GetESOPValues
        {
            public int SchemeID { get; set; }
            public string TokenNo { get; set; }
            public string EmpName { get; set; }
            public long vestedOptions { get; set; }
            public long unvestedOptions { get; set; }
            public long ExercisedOptions { get; set; }
            public long ExerciseableOptions { get; set; }
            public long LapsedOptions { get; set; }
            public long ForfietedOptions { get; set; }
            public long AboutToLapseOptions { get; set; }
        }

        public class DashboardData_Req
        {
            public int PageNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string Role { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string Mode { get; set; }
        }


        public class ExerciseListDashboard
        {
            public int? RequestID { get; set; }
            public string SchemeName { get; set; }
            public string EmployeeName { get; set; }
            public DateTime? RequestDate { get; set; }
            public decimal? ExercisePrice { get; set; }
        }

        public class SchmemeStatus_Req
        {
            public int? SchemeID { get; set; }
            // public int? PageNo { get; set; }

        }

        public class SchmemeStatus
        {
            public List<SchmemeStatusList_Resp> SchmemeStatusList_Resp { get; set; }
            public string Message { get; set; }
            public int? Count { get; set; }
        }
        public class SchmemeStatusList_Resp
        {

            public int? SchemeID { get; set; }
            public string SchemeCode { get; set; }
            public string SchemeName { get; set; }
            public decimal? VestingMonths { get; set; }
            public decimal? ExercisePrice { get; set; }
            public decimal? BonusPercent { get; set; }
            public string SchemeValidFrom { get; set; }
            public string FieldForDOSeparation { get; set; }
            public DateTime? GrantDate { get; set; }
            public string ResidueOptionAdjustment { get; set; }
            public int? NoOfRSU { get; set; }
            public int? TotalOptions { get; set; }
            public int? OptionVested { get; set; }
            public int? Exercised { get; set; }
            public int? Exercisable { get; set; }
            public int? OptionLapsed { get; set; }
            public int? OptionUnvested { get; set; }
            public int? OptionCancelled { get; set; }
            public int? OptionGranted { get; set; }
        }

        public class PaymentPending_ExerciseList_Req
        {
            public int? PageNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string SearchValue { get; set; }

        }

        public class PaymentPending_ExerciseList
        {
            public List<PaymentPending_ExerciseList_Resp> PaymentPending_ExerciseList_Resp { get; set; }
            public string Message { get; set; }
            public int? Count { get; set; }
        }

        public class PaymentPending_ExerciseList_Resp
        {

            public int? ID { get; set; }
            public string TokenNumber { get; set; }

            public string EmpName { get; set; }
            public string ExerciseNumber { get; set; }
            //public string SchemeName { get; set; }
            // "SchemeCode",
            public DateTime? ExerciseDate { get; set; }
            public int? OptionsOpted { get; set; }
            public decimal? MarketPrice { get; set; }
            public decimal? ExercisePrice { get; set; }
            public decimal? PerquisiteTax { get; set; }
            public string AccountNo { get; set; }
            public string DPIDNo { get; set; }
            public string DPName { get; set; }
            public string ClientID { get; set; }
            public int? Entity { get; set; }
            public int? SBU { get; set; }

            public int? SchemeID { get; set; }
            // public int? OptionsOpted { get; set; }
            // public decimal? MarketPrice { get; set; }
            // public decimal? PerquisiteTax { get; set; }
            public bool? isPerquisiteTaxPaid { get; set; }
            public bool? isOfferedPricePaid { get; set; }
            public decimal? InternetPaymentCharges { get; set; }
            public string ExercisePaymentMethod { get; set; }
            //  public DateTime? ExerciseDate { get; set; }
            public DateTime? CreatedDate { get; set; }
            // public string ExerciseNumber { get; set; }
            //public decimal? OfferedPrice { get; set; }
            public string PerquesitePaymentMethod { get; set; }
            public string Approval { get; set; }
            public string Remarks { get; set; }
            public string GrantOptionId { get; set; }

        }

        public class OnHoldHRDash
        {
            public int SchemeID { get; set; }
            public string SchemeCode { get; set; }
            public string SchemeName { get; set; }
            public int? RSUID { get; set; }
            public string TokenNumber { get; set; }
            public string EmpName { get; set; }
            public string OnHold { get; set; }
            public bool IsM_MEmployee { get; set; }
        }

        public class OnHoldHRDashNew
        {
            public string TokenNumber { get; set; }
            public string EmpName { get; set; }
            public string OnHold { get; set; }
            public bool IsM_MEmployee { get; set; }
        }

        public class TransferCaseDashBoard
        {
            public string TokenNumber { get; set; }
            public string EmpName { get; set; }
            public string CostCenterName { get; set; }
            public string EntityName { get; set; }
            public decimal? OptionVested { get; set; }
            public decimal? OptionUnvested { get; set; }
            public string TransferDate { get; set; }
            public bool IsM_MEmployee { get; set; }
        }

        public class AlertButtonClickRequest
        {
            public string TokenNo { get; set; }
            public string PageName { get; set; }
            public int PopupId { get; set; }
            public Button ButtonSelected { get; set; }
        }

        public class PageAlertRequest
        {
            public string PageName { get; set; }
        }

        public class PageAlertResponse
        {
            public string Title { get; set; }
            public string Message { get; set; }
            public int PopupId { get; set; }
            public List<Button> Buttons { get; set; }
        }

        public class AlertDetails
        {
            public string Title { get; set; }
            public string Message { get; set; }
            public int PopupId { get; set; }
        }

        public class Button
        {
            public int Id { get; set; }
            public string Text { get; set; }
            public string Action { get; set; }
        }

        public class OptionsAboutToLapseRequest
        {
            public string Token { get; set; }
        }

        public class DashboardOptionsListRequest
        {
            public string Token { get; set; }
            public string ListType { get; set; }
        }

        public class GrantedList
        {
            public DateTime GrantDate { get; set; }
            public DateTime VestingDate { get; set; }
            public DateTime ExpiryDate { get; set; }
            public int NoOfOptions { get; set; }
        }

        public class ExercisableList
        {
            public DateTime GrantDate { get; set; }
            public DateTime VestingDate { get; set; }

            [JsonProperty(PropertyName = "ExpiryDate(LastDateToExercise)")]
            public DateTime ExpiryDate { get; set; }
            public int NoOfOptions { get; set; }
            public int ExpiringIn { get; set; }
            public int SchemeId { get; set; }
        }
        public class ExercisedList
        {
            public DateTime GrantDate { get; set; }
            public DateTime VestingDate { get; set; }

            [JsonProperty(PropertyName = "ExpiryDate(LastDateToExercise)")]
            public DateTime ExpiryDate { get; set; }
            public int NoOfOptions { get; set; }
            public DateTime ExercisedDate { get; set; }
        }

        public class UnvestedList
        {
            public DateTime GrantDate { get; set; }
            public DateTime VestingDate { get; set; }
            public DateTime ExpiryDate { get; set; }
            public int NoOfOptions { get; set; }
            public int VestingIn { get; set; }
        }

        public class LapsedList
        {
            public DateTime GrantDate { get; set; }
            public DateTime VestingDate { get; set; }

            [JsonProperty(PropertyName = "Lapsed/CancelledDate")]
            public DateTime ActionDate { get; set; }
            public int NoOfOptions { get; set; }
            public string Action { get; set; }
        }

        public class OptionsAboutToLapse
        {
            public DateTime GrantDate { get; set; }
            public DateTime VestingDate { get; set; }
            public DateTime LastDateToExercise { get; set; }
            public int NoOfOptions { get; set; }
            public int ExpiringIn { get; set; }
            public int SchemeId { get; set; }
        }

        public class CustomiseNotificationRequest
        { 
            public string TokenNumber { get; set; }
            public bool? FMV { get; set; }
            public bool? Exercisable { get; set; }
            public bool? VestingPeriod { get; set; }
            public bool? Expiry60days { get; set; }
        }

        public class CustomiseNotificationResponse
        {           
            public bool? DailyFMV { get; set; }
            public bool? MonthlyExercisable { get; set; }
            public bool? VestingPeriod { get; set; }
            public bool? Expiryin60Days { get; set; }
        }

        //[START] Auto Mailer for trust 


        public class PortalUsersRequest
        {
            public int ID { get; set; }
        }

        public class PortalUsersResponse
        {
            public string EmpID { get; set; }
            public string EmpName { get; set; }
            public string OfficialEmailID { get; set; }          

        }

        public class OptionsType
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public bool isActive { get; set; }
        }

        public class EmailTemplate
        {
            public int? ID { get; set; }
            public string Type { get; set; }
            public string EmailContent { get; set; }
            public string EmailSubject { get; set; }
            public bool isActive { get; set; }
            public bool SendEmail { get; set; }
            public bool Save { get; set; }
        }



      
        //[END] Auto Mailer for trust 
    }
}