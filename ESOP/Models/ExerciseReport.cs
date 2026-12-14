using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class ExerciseReport
    {
        public DateTime GrantDate { get; set; }
        public string SchemeTitle { get; set; }
        public string GrantOptionId { get; set; }
        public decimal OptionsGranted { get; set; }
        public decimal ExercisePrice { get; set; }
        public DateTime ExerciseDate { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public string PerquesitePaymentMethod { get; set; }

        //public string Exercised { get; set; }
        //public string OptionExercised { get; set; }
        public string ExerciseNumber { get; set; }
        public IncomeTaxDetails IncomeTaxDetails { get; set; }
        public DematAccDetails dematAccDetails { get; set; }
        public ChequePayment ExerciseChequePayment { get; set; }
        public ChequePayment PrequesiteChequePayment { get; set; }
        public OnlinePayment ExerciseOnlinePayment { get; set; }
        public OnlinePayment PrequesiteOnlinePayment { get; set; }

    }

    public class IncomeTaxDetails
    {
        public string ResidentialStatus { get; set; }
        public string WardNo { get; set; }
        public string PANNo { get; set; }
    }

    public class DematAccDetails
    {
        public string DepositoryName { get; set; }
        public string DPIDNo { get; set; }
        public string DematAccountType { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string ClientID { get; set; }
    }

    public class ChequePayment
    {
        public string InstrumentNumber { get; set; }
        public DateTime ChequeDate { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string AccountNumber { get; set; }
        public string TypeAcc { get; set; }
    }

    public class OnlinePayment
    {
        public DateTime StatusDate { get; set; }
        public string StatusMessage { get; set; }
        public string TransactionRefNumber { get; set; }
        public string BankName { get; set; }

    }
    public class ExciseData
    {

        public int Id { get; set; }
        public DateTime GrantDate { get; set; }
        public string SchemeName { get; set; }
        public string GrantOptionId { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public decimal OptionsGranted { get; set; }
        public decimal ExercisePrice { get; set; }
        public DateTime ExerciseDate { get; set; }
        public string ExerciseNumber { get; set; }
        public string TokenNumber { get; set; }
        public string ResidentialStatus { get; set; }
        public string WardNo { get; set; }
        public string PANno { get; set; }
        public string DepositoryName { get; set; }
        public string DPIDNo { get; set; }
        public string DematAccountType { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string ClientID { get; set; }
    }


    public class OnlineExcerciseReport
    {
        public int SchemeId { get; set; }
        public string TokenNumber { get; set; }
        public DateTime GrantDate { get; set; }
        public string SchemeTitle { get; set; }
        public string GrantOptionId { get; set; }
        public decimal OptionsGranted { get; set; }
        public decimal ExercisePrice { get; set; }
        public DateTime ExerciseDate { get; set; }
        public string ExercisedShares { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal PerquisiteAmount { get; set; }
        public List<Vestingexcisable> ExerciseDetails { get; set; }

    }

    public class ExerciseFormRequest
    {
        public int ExerciseId { get; set; }
    }

    public class ExerciseFormResponse
    {
        public string Base64ExerciseNowForm { get; set; }
        public string Message { get; set; }
        public List<ExerciseFormMappingBindingModel> Forms { get; set; }
    }

    public class ExerciseFormMappingBindingModel
    {
        public int FormID { get; set; }
        public string FormName { get; set; }
        public string FileName { get; set; }
        public int? ExerciseID { get; set; }
    }

    public class ExerciseFormFields
    {
        public string TokenNumber { get; set; }
        public int OptionsOpted { get; set; }
        public decimal MarketPrice { get; set; }
        public decimal PerquisiteTax { get; set; }
        public bool isPerquisiteTaxPaid { get; set; }
        public bool isOfferedPricePaid { get; set; }
        public decimal InternetPaymentCharges { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public DateTime ExerciseDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal OfferedPrice { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public string Approval { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string EmailID { get; set; }
        public DateTime? LastWorkingDay { get; set; }
        public string SchemeName { get; set; }
        public decimal ExercisePrice { get; set; }
        public decimal OptionsGranted { get; set; }
        public DateTime AllocationDate { get; set; }
        public string CountryName { get; set; }
        public string ResidentialStatusValue { get; set; }
        public string LocationName { get; set; }
        public string PANno { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string DepositoryCode { get; set; }
        public string AccountTypeValue { get; set; }
        public string AccountNo { get; set; }
        public string DPIDNo { get; set; }
        public string DematAccountType { get; set; }
        public string NameDPRecord { get; set; }
    }

    public class ExerciseFormFieldsNew
    {
        public string TokenNumber { get; set; }
        public int? OptionsOpted { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public bool? isPerquisiteTaxPaid { get; set; }
        public bool? isOfferedPricePaid { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal? OfferedPrice { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public string Approval { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public string EmailID { get; set; }
        public DateTime? LastWorkingDay { get; set; }
        public string SchemeName { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? OptionsGranted { get; set; }
        public DateTime? AllocationDate { get; set; }
        public string CountryName { get; set; }
        public string ResidentialStatusValue { get; set; }
        public string LocationName { get; set; }
        public string PANno { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string DepositoryCode { get; set; }
        public string AccountTypeValue { get; set; }
        public string AccountNo { get; set; }
        public string DPIDNo { get; set; }
        public string DematAccountType { get; set; }
        public string NameDPRecord { get; set; }
    }

    public class ExercisableGrantOptionsList
    {
        public int SchemeId { get; set; }        
        public int? Exercisable { get; set; }
        public int? VestingExpiring90 { get; set; }
        public bool? IsBonus {get; set;}
        public int? ParentScheme { get; set; }
        public DateTime ExpiringDate { get; set; }        
        public int? MinimumOptions { get; set; }

    }

    public class ExercisableGrantOptionsListRequest
    {
        public string TokenNumber { get; set; }
    }


}