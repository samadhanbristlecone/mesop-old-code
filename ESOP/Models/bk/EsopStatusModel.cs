using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class EsopStatusModel
    {
    }
    public class EmployeeExerciseNew : BaseClass
    {
        public Boolean? IsHDFC { get; set; }
        public int ExerciseID { get; set; }
        public string TokenNumber { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal PerquisiteTax { get; set; }
        public decimal ExerciseAmount { get; set; }
        public decimal PerquisiteTaxPercent { get; set; }
        public bool? isPerquisiteTaxPaid { get; set; }
        public bool? isOfferedPricePaid { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public string Approval { get; set; }
        public string Remarks { get; set; }
        public decimal? BonusPercent { get; set; }
        public Boolean? ApplicationFormMode { get; set; }
        public string Action { get; set; }
        public List<ChequePaymentLog> ExerciseChequePaymentLog { get; set; }
        public OnlinePaymentLog ExerciseOnlinePaymentLog { get; set; }
        public List<ChequePaymentLog> PerquisiteChequePaymentLog { get; set; }
        public OnlinePaymentLog onlinePaymentLog { get; set; }
        public List<SchemeItem> Schemes { get; set; }
    }

    public class SchemeItem
    {
        public int SchemeId { get; set; }
        public decimal? ExercisePrice { get; set; }
        public int OptionsOpted { get; set; }
        public decimal PerquisiteTax { get; set; }
        public decimal ExerciseAmount { get; set; }
        public int? ExerciseItemId { get; set; }
    }

    public class PaymentMode
    {
        public string ExercisePaymentMethod { get; set; }
        public string PerquesitePaymentMethod { get; set; }
    }
}