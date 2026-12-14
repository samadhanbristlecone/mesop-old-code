using System;
using System.Collections.Generic;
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
    }

    

    public class EmployeeInput
    {
        public string ExerciseNo { get; set; }
    }
}