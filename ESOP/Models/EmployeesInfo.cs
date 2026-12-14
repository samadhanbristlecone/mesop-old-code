using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class EmployeesInfo
    {
        public string EmployeeNo { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNo { get; set; }
        public string EmployeeEmail { get; set; }
        public string Country { get; set; }
        public string ResidentialStatus { get; set; }
        public string Location { get; set; }
        public string PAN { get; set; }
        public Nullable<decimal> OptionOpted { get; set; }
        public Nullable<decimal> MarketPrice { get; set; }
        public Nullable<decimal> PerquisiteTax { get; set; }
        public Nullable<DateTime> ExerciseDate { get; set; }
        public string ExerciseNumber { get; set; }
        public Nullable<decimal> OfferedPrice { get; set; }
        public string SchemeName { get; set; }
        public string DepositoryParticipant { get; set; }
        public string DepositoryName { get; set; }
        public string BankAccountType { get; set; }
        public string AccountNo { get; set; }
        public string DPID { get; set; }
        public string DematAccountType { get; set; }
        public string NameAsInDPRecords { get; set; }
        public string ClientId { get; set; }
        public  string Nationality { get; set; }
        public List<SchemeDetailsNew> ListSchemes { get; set; }
        public Nullable<DateTime> LastWorkingDay { get; set; }
        public List<Exercise_Perquesite_Mode> List_Exercise_Perquesite_Mode { get; set; }
         

    }

    public class EmployeesInfoNew
    {
        public string EmployeeNo { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePhoneNo { get; set; }
        public string EmployeeEmail { get; set; }
        public string Country { get; set; }
        public string ResidentialStatus { get; set; }
        public string Location { get; set; }
        public string PAN { get; set; }
        public Nullable<decimal> OptionOpted { get; set; }
        public Nullable<decimal> MarketPrice { get; set; }
        public Nullable<decimal> PerquisiteTax { get; set; }
        public Nullable<DateTime> ExerciseDate { get; set; }
        public string ExerciseNumber { get; set; }
        public Nullable<decimal> OfferedPrice { get; set; }
        public string SchemeName { get; set; }
        public string DepositoryParticipant { get; set; }
        public string DepositoryName { get; set; }
        public string BankAccountType { get; set; }
        public string AccountNo { get; set; }
        public string DPID { get; set; }
        public string DematAccountType { get; set; }
        public string NameAsInDPRecords { get; set; }
        public string ClientId { get; set; }
        public string Nationality { get; set; }
        public string FirstHolderPAN { get; set; }
        public string FirstHolderDPName { get; set; }
        public string SecondHolderPAN { get; set; }
        public string SecondHolderDPName { get; set; }
        public string ThirdHolderPAN { get; set; }
        public string ThirdHolderDPName { get; set; }
        public List<SchemeDetailsNew> ListSchemes { get; set; }
        public Nullable<DateTime> LastWorkingDay { get; set; }
        public List<Exercise_Perquesite_Mode> List_Exercise_Perquesite_Mode { get; set; }
        public string ExerciseBeneficiaryAccount { get; set; }
        public string PrequisiteBeneficiaryAccount { get; set; }
        public string PrequisiteBeneficiaryEntityName { get; set; }
        public string PrequisiteBeneficiaryAccountNumber { get; set; }
        public string ExerciseBeneficiaryAccountNumber { get; set; }
        public string PrequisiteBeneficiaryIFSCCode { get; set; }
        public string ExerciseBeneficiaryIFSCCode { get; set; }
        public string PrequisiteBeneficiaryMICRCode { get; set; }
        public string ExerciseBeneficiaryMICRCode { get; set; }
        public string PrequisiteBeneficiaryBankName { get; set; }
        public string ExerciseBeneficiaryBankName { get; set; }

    }

    public class BeneficiaryInfo
    {
        public string BeneficiaryAccountName { get; set; }
        public string PaymentType { get; set; }
        public string BeneficiaryEntityName { get; set; }
        public string BeneficiaryAccountNumber { get;   set; }
        public string BeneficiaryIFSCCode { get; set; }
        public string BeneficiaryMICRCode { get; set; }
        public string BankName { get; set; }
    }
    public class SchemeDetails
    {
        public Nullable<int> SchemeID { get; set; }
        public string SchemeName { get; set; }
        public Nullable<DateTime> GrantDate { get; set; }
        public Nullable<decimal> ExercisePrice { get; set; }
        public Nullable<decimal> OptionsGranted { get; set; }
        public Nullable<int> OptionsExercised { get; set; }
        public Nullable<int> ExerciseAmountPayable { get; set; }
        // public Nullable<DateTime> FMVAsOnDateOfExercise { get; set; }
        public Nullable<decimal> FMVAsOnDateOfExercise { get; set; }
        public Nullable<decimal> PerquisiteTax { get; set; }
        public Nullable<decimal> PerquisiteTaxPayable { get; set; }
        public Nullable<decimal> BonusPercent { get; set; }
        public Nullable<DateTime> BonusDate { get; set; }

        public Nullable<decimal> ExercisePrice_B { get; set; }
        public Nullable<decimal> OptionsGranted_B { get; set; }
        public Nullable<decimal> OptionsExercised_B { get; set; }
        public Nullable<decimal> ExerciseAmountPayable_B { get; set; }
        public Nullable<decimal> PerquisiteTax_B { get; set; }
        public Nullable<decimal> PerquisiteTaxPayable_B { get; set; }
    }

    public class SchemeDetailsNew
    {
        public Nullable<int> SchemeID { get; set; }
        public string SchemeName { get; set; }
        public Nullable<DateTime> GrantDate { get; set; }
        public Nullable<decimal> ExercisePrice { get; set; }
        public Nullable<decimal> OptionsGranted { get; set; }
        public Nullable<long> OptionsExercised { get; set; }
        public Nullable<int> ExerciseAmountPayable { get; set; }
        // public Nullable<DateTime> FMVAsOnDateOfExercise { get; set; }
        public Nullable<decimal> FMVAsOnDateOfExercise { get; set; }
        public Nullable<decimal> PerquisiteTax { get; set; }
        public Nullable<decimal> PerquisiteTaxPayable { get; set; }
        public Nullable<decimal> BonusPercent { get; set; }
        public Nullable<DateTime> BonusDate { get; set; }

        public Nullable<decimal> ExercisePrice_B { get; set; }
        public Nullable<decimal> OptionsGranted_B { get; set; }
        public Nullable<decimal> OptionsExercised_B { get; set; }
        public Nullable<decimal> ExerciseAmountPayable_B { get; set; }
        public Nullable<decimal> PerquisiteTax_B { get; set; }
        public Nullable<decimal> PerquisiteTaxPayable_B { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public string PerquesitePaymentMethod { get; set; }

    }

    public class Exercise_Perquesite_Mode
    {
        public string Mode { get; set; }
        public string InstrumentType { get; set; }
        public string InstrumentNumber { get; set; }
        public string BankName { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string ChequeImage { get; set; }
        public string Amount { get; set; }
        public string AccountNo { get; set; }
        public string AmountInWords { get; set; }
        public string Branch { get; set; }
        public string TypeAcc { get; set; }
        public string IFSCCode { get; set; }
        public bool IsHDFC { get; set; }
        public string Approval { get; set; }
        public string Status { get; set; }
        public bool? isUTR { get; set; }
        public string Remarks { get; set; } // for resubmission remarks

    }



    public class EmployeeInput
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
        public string ExerciseNo { get; set; }
    }

    public class NominationGrantList
    {
        public int SchemeId { get; set; }
        public DateTime GrantDate { get; set; }
        public string SchemeName { get; set; }
        public bool? IsMapped { get; set; }
        public double? PercentMapped { get; set; }
        public double? OverallPercentMapped { get; set; }
        public double? PercentAvailable { get; set; }
        public string Status { get; set; }
        public bool? IsChanged { get; set; }
        public int? UnexercisedUnvested { get; set; }
    }
    public class NominationGrantRequest
    {
        public string TokenNumber { get; set; }
    }
    
    public class NominationChangedEmployees
    {
        public string TokenNumber { get; set; }
        public string Name { get; set; }
    }

    public class UpdateNominationStatusRequest
    {
        public string TokenNumber { get; set; }
        public List<NomineeNew> NomineeList { get; set; }
    }

    public class BeneficiaryRequest
    {
        public int DematID { get; set; }
        public string FirstHolderPAN { get; set; }
        public string SecondHolderDPName { get; set; }
        public string SecondHolderPAN { get; set; }
        public string ThirdHolderDPName { get; set; }
        public string ThirdHolderPAN { get; set; }
        public string CMLDoc { get; set; }
        public string CMLDocDate { get; set; }
    }

    public class AnnexureUploadReq
    {
        public DateTime GrantDate { get; set; }
    }

    public class AnnexureReq
    {
        public int Roleid { get; set; }
        public string TokenNumber { get; set; }
    }

    public class AnnexurePDFRequest
    {
        public string AnnexureYear { get; set; }
        public DateTime GrantDate { get; set; }
        public string DocName { get; set; }
        public string SchemeName { get; set; }

    }

    public class AnnexurePDFResponse
    {
        public string AnnexureYear { get; set; }
        public DateTime GrantDate { get; set; }
        public string SchemeName { get; set; }
        //public byte[] AnnualReport { get; set; }
        //public byte[] DisclosureDoc { get; set; }
        //public byte[] FAQ { get; set; }
        //public byte[] UnauditedReport { get; set; }
    }

    public class AnnexureIndividualPDFResponse
    {
        //public string AnnexureYear { get; set; }
        //public DateTime GrantDate { get; set; }
        public byte[] AnnualReport { get; set; }
        public byte[] DisclosureDoc { get; set; }
        public byte[] FAQ { get; set; }
        public byte[] UnauditedReport { get; set; }
    }

    public class BeneficiaryResponse
    {
        public string Result { get; set; }
    }
    public class beneficiarylogreq
    {
        public string TokenID { get; set; }
        public string DematID { get; set; }
        public int? Status { get; set; }
        public string RejectReason { get; set; }
    }
    public class beneficiarylogres
    {
        public int? DematID { get; set; }
        public string FirstHolderSAPPAN { get; set; }
        public string FirstHolderDPName { get; set; }
        public string FirstHolderPAN { get; set; }
        public string SecondHolderDPName { get; set; }
        public string SecondHolderPAN { get; set; }
        public string ThirdHolderDPName { get; set; }
        public string ThirdHolderPAN { get; set; }
        public string CMLDoc { get; set; }
        public string CMLDocDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ConfirmationStatus { get; set; }
        public string RejectReason { get; set; }
        public string DematStatus { get; set; }
    }
    public class dppAn
    {
        public string FirstHolderDPName { get; set; }
        public string FirstHolderPAN { get; set; }
    }

}