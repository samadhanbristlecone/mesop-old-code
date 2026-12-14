using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndividualSummaryReportMailer
{
    class PropClass
    {
    }

    public class Rootobject
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public Responsedata ResponseData { get; set; }
    }

    public class Responsedata
    {
        public Empdetailspdfreport[] EmpDetailsPDFReport { get; set; }
        public Schemedetail[] SchemeDetails { get; set; }
    }
    public class GetFormCData
    {
        // public int ExerciseId { get; set; }        
        public string EmployeeName { get; set; }
        public string OfficialEmailID { get; set; }
        public string PANno { get; set; }
        public string CommunicationAddress { get; set; }
        public string PhoneNo { get; set; }
        public string Empid { get; set; }
        public string ExerciseNumber { get; set; }
        public DateTime? DOB { get; set; }
        public string Designation { get; set; }
        public int FormCId { get; set; }
        public double FormCAmount { get; set; }
        public DateTime? FormCStDate { get; set; }
        public DateTime? FormCEndDate { get; set; }

        public bool IsActive { get; set; }
        //public string CreatedBy { get; set; }
        public string Modifiedby { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? SubmitDate { get; set; }
        public string SubmitPlace { get; set; }
        public string FormSignature { get; set; }


        public List<GetOptionDetails> GetOptionDetails { get; set; }
    }

    public class GetOptionDetails
    {
        public long? ExerciseOptions { get; set; }//
        public string ExerciseNumber { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int ID { get; set; }
        public double? ClosingPrice { get; set; }


        public bool IsActive { get; set; }
        public string TransactionType { get; set; }

        public double? PriorAcquisnHeldSecurities { get; set; }
        public double? CalculatedPriorAcuquisnValue { get; set; }//
        public double? EnteredQuantity { get; set; }
        public double? EnteredSharePrice { get; set; }

        public string OnExchange { get; set; }


    }

    public class Empdetailspdfreport
    {
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Grade { get; set; }
        public string Status { get; set; }
    }

    public class Schemedetail
    {
        public int SchemeID { get; set; }
        public string SchemeName { get; set; }
        public string OptionNumber { get; set; }
        public DateTime GrantDate { get; set; }
        public string RegistrationID { get; set; }
        public int GrantQty { get; set; }
        public string VestingType { get; set; }
        public string Frequency { get; set; }
        public string FrequencyPeriod { get; set; }
        public Vestingdetail[] VestingDetails { get; set; }
        public Exercisedetail[] ExerciseDetails { get; set; }
    }

    public class Vestingdetail
    {
        public int SchemeID { get; set; }
        public DateTime VestingDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int OptionsVested { get; set; }
        public int UnvastedOptions { get; set; }
        public int LapsedOptions { get; set; }
        public int CancelledOptions { get; set; }
    }

    public class Exercisedetail
    {
        public int SchemeID { get; set; }
        public DateTime ExerciseDate { get; set; }
        public string ExercisePrice { get; set; }
        public int ExerciseQty { get; set; }
        public float PerquisitePayable { get; set; }
        public float PerquisiteValue { get; set; }
        public string PerqFMV { get; set; }
    }

}
