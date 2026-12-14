using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class RsuGrantModel : BaseClass
    {
        public string TokenNumber { get; set; }
        public int SchemeId { get; set; }
        public decimal OptionsGranted { get; set; }
        public decimal OfferedPrice { get; set; }
        public decimal ExercisePrice { get; set; }
        public int BonusShareAllocation { get; set; }
        public DateTime AllocationDate { get; set; }
        public string GrantOptionId { get; set; }
        public int CancelledOptions { get; set; }
    }
   
    public class RsuGrant : BaseClass
    {
        public string TokenNumber { get; set; }
        public int SchemeId { get; set; }
        public decimal OptionsGranted { get; set; }
        public decimal OfferedPrice { get; set; }        
        public int BonusShareAllocation { get; set; }
        public DateTime AllocationDate { get; set; }
        public string GrantOptionId { get; set; }
        public int CancelledOptions { get; set; }
    }

    public class Search :BaseClass
    {
        //[Required]
        public string SearchString { get; set; }
        public int GrantID { get; set; }
        public int PageNo { get; set; }
    }

    public class SearchGrantReport : BaseClass
    {

        public string EmpId { get; set; }
        public int SchemeId { get; set; }
        public DateTime FromGrant { get; set; }
        public DateTime ToGrant { get; set; }
        public int PageNo { get; set; }
    }
    public class GetRsuList : BaseClass
    {
        public int SchemeID { get; set; }
        public string SearchString { get; set; }
        public int PageNo { get; set; }
    }
    public class DeleteRsu : BaseClass
    {
        public int Id { get; set; }
        public Boolean IsActive { get; set; }
    }

    public class UserToken
    {
        public string TokenNo { get; set; }
        public int SchemeID { get; set; }
        public int PageNo { get; set; }
        public bool? isActive { get; set; }
    }
    public class GrantReport
    {
       public int SchemeId { get; set; }
        public string SchemeName { get; set; }
       public string GrantOptionId { get; set; }
       public string EmpId { get; set; }
       public string EmpName { get; set; }
        public DateTime AllocationDate { get; set; }
        public decimal ExercisePrice { get; set; }
       public string StatusDesc { get; set; }
       public int OptionsGranted { get; set; }
       public decimal CancelledOptions { get; set; }
       public string SBUDesc { get; set; }
       public string EntityDesc { get; set; }
       public int AccountNo { get; set; }
        public int OptionVested { get; set; }
       public int OptionUnvested { get; set; }
       public int OptionExercised { get; set; }
       public int OptionLapsed { get; set; }
       public int ExercisableOption { get; set; }

    }

    public class RSUGrantMappings
    {
        public List<RSUGrantMapping> RSUGrants { get; set; }
    }

    public class RoleSummaryRequest
    {
        public string TokenNumber { get; set; }
        public int RoleId { get; set; }
        public int? SchemeId { get; set; } 
    }

    public class RoleSummaryResponse
    {
        public int? TotalOptions { get; set; }
        public int? Exercisable { get; set; }
        public int? Unvested { get; set; }
        public int? Exercised { get; set; }
        public int? Lapsed { get; set; }
        public int? Cancelled { get; set; }
    }

    public class SubmitRSUGrantsRequest
    {
        public List<RSUGrantMapping_> RSUGrants { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string SchemeCode { get; set; }
    }

    public class RSUGrantResponse
    {
        public string Message { get; set; }
        public string Errors { get; set; }
        //public string Custom { get; set; }
        public List<RSUGrantMapping_> UploadedRSUGrants { get; set; }
        public List<RSUGrantUploadedToken> InValidTokens { get; set; }
    }

    public class UserRSUGrants
    {
        public List<RSUGrant> RSUGrant { get; set; }
        public string Message {get;set;}
        public int Count { get; set; }
    }

    public class RSUGrantMapping_
    {       
        public string TokenNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string SchemeCode { get; set; }
        public decimal? OptionsGranted { get; set; }
        public decimal? OfferedPrice { get; set; }
        //public decimal? ExercisePrice { get; set; }
        public int? BonusShareAllocation { get; set; }
        public DateTime? AllocationDate { get; set; }
        public string GrantOptionId { get; set; }
        public int? CancelledOptions { get; set; }
        
    }
    public class RSUGrant
    {
        public int ID { get; set; }
        public string TokenNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string SchemeCode { get; set; }
        public string SchemeName { get; set; }
        public int SchemeID { get; set; }
        public decimal? OptionsGranted { get; set; }
        public decimal? OfferedPrice { get; set; }
        public Boolean? IsActive { get; set; }
        public int? BonusShareAllocation { get; set; }
        public DateTime? AllocationDate { get; set; }
        public string GrantOptionId { get; set; }
        public int? CancelledOptions { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public decimal SchemeType { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal? ExercisePrice { get; set; }
        public decimal? BonusPercent { get; set; }
        public decimal? OptionVested{ get; set; }
        public decimal? OptionUnvested{ get; set; }
        public decimal? OptionExercised{ get; set; }
        public decimal? OptionLapsed{ get; set; }
        public decimal? ExerciseableOption { get; set; }
        public string Status { get; set; }
        public string EmpStatus { get; set; }
        public string GrantType { get; set; }

        public decimal? OptionsGranted_B { get; set; }
        public int? VestedOptions_B { get; set; }
        public int? Exercised_B { get; set; }
        public decimal? UnvestedOptions_B { get; set; }
        public decimal? Exerciseable_B { get; set; }
        public int? CancelledOptionsExerciseable { get; set; }
        public bool? isBonus { get; set; }
    }

    public class RSUGrantUploadedToken
    {
        public string TokenNo { get; set; }
    }
}