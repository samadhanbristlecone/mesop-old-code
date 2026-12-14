using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class FormCData
    {
        public int CID { get; set; }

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
        public string Din { get; set; }
        public int IsActive { get; set; }
        //public string CreatedBy { get; set; }
        public string Modifiedby { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? SubmitDate { get; set; }
        public string SubmitPlace { get; set; }
        public string FormSignature { get; set; }

        public DateTime? AllocationDate { get; set; }
        public string AnnexureId { get; set; }


        public List<GetOptionDetails> GetOptionDetails { get; set; }
    }
   
    public class GetOptionDetails
    {
        public long? ExerciseOptions { get; set; }//
        public string ExerciseNumber { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int ID { get; set; }
        public double? ClosingPrice { get; set; }


        public int IsActive { get; set; }
        public string TransactionType { get; set; }

        public double? PriorAcquisnHeldSecurities { get; set; }
        public double? CalculatedPriorAcuquisnValue { get; set; }//
        public double? EnteredQuantity { get; set; }
        public double? EnteredSharePrice { get; set; }

        public string OnExchange { get; set; }


    }
    public class UpdateFormCData
    {

        public int FormCId { get; set; }
        public DateTime? SubmitDate { get; set; }
        public string SubmitPlace { get; set; }
        public string FormSignature { get; set; }
        public string Token { get; set; }
        public int IsActive { get; set; }
        public List<UpdateOptionDetails> UpdateOptionDetails { get; set; }
    }
    public class UpdateOptionDetails
    {
        public string TransactionType { get; set; }   
        public float? PriorAcquisnHeldSecurities { get; set; }//
        public float? CalculatedPriorAcuquisnValue { get; set; }
        //public float? EnteredQuantity { get; set; }
        //public float? EnteredSharePrice { get; set; }
        public string Token { get; set; }
        public int FormCId { get; set; }
        public int? ExerciseId { get; set; }
        public string OnExchange { get; set; }
        public int IsActive { get; set; }

    }
    public class FormCHeaderRequest
    {
        public int RoleID { get; set; }
        public string Token { get; set; }
    }

    public class FormCHeader
    {
        public int FormCID { get; set; }
        public string Token { get; set; }
        public string FormCReport { get; set; }
        public string ExerciseId { get; set; }
        public string FormStatus { get; set; }
        public DateTime? FormSubmittedDate { get; set; }
        public DateTime? QtrStartDate { get; set; }
        public DateTime? QtrEndDate { get; set; }
        public double ExerciseAmount { get; set; }
        public DateTime? FormCGeneratedDate { get; set; }
    }
    public class FormAToken
    {
        public string TokenNo { get; set; }

    }
    public class FormAHeader
    {
        public string EmployeeName { get; set; }
        public string OfficialEmailID { get; set; }
        public string PANno { get; set; }
        public string CommunicationAddress { get; set; }
        public string PhoneNo { get; set; }
        public string Empid { get; set; }
        public string CountryName { get; set; }
        public DateTime? DOB { get; set; }
        public string Designation { get; set; }
        public string EntityName { get; set; }

    }

    public class DesignatedOnprojectRequest
    {        
        public string Onproject { get; set; }
    }
    public class ChkDesignatedOnproject
    {
        
        public string TokenNo { get; set; }
        public bool? InsiderEmp { get; set; }
        public bool? Designated { get; set; }
        public bool? OnProject { get; set; }
       
    }

    public class DesignatedResponse
    {
        public string Message { get; set; }
        public string Errors { get; set; }
        //public string Custom { get; set; }
       // public List<DesignatedMapping_> UploadedRSUGrants { get; set; }
       // public List<DesignatedUploadedToken> InValidTokens { get; set; }
    }
    public class DesignatedUploadedToken
    {
        public string TokenNo { get; set; }
    }

    public class DesignatedMapping_
    {

        public string TokenNo { get; set; }

        public bool InsiderEmp { get; set; }

        public bool Designated { get; set; }

        public bool OnProject { get; set; }

        //public string PhoneNo { get; set; }

        //public string SchemeCode { get; set; }
        //public decimal? OptionsGranted { get; set; }
        //public decimal? OfferedPrice { get; set; }
        ////public decimal? ExercisePrice { get; set; }
        //public int? BonusShareAllocation { get; set; }
        //public DateTime? AllocationDate { get; set; }

        //public string GrantOptionId { get; set; }
        //public int? CancelledOptions { get; set; }

    }

}