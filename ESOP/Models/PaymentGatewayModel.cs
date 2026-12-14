using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class PaymentGatewayModel
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Amount { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public string ProductInfo { get; set; }
        public string Email { get; set; }
    }

    public class requesturl
    {
        [Required(ErrorMessage ="Enter Exercise Number/Exercise Id")]
        public string ExerciseNumber { get; set; }
        //[Required(ErrorMessage ="Enter Exercise or Perqisite Tax Type(E/P)")]
        //public string TaxType { get; set; }

        public string Token { get; set; }
        //[Required]
        //public string TaxAmount { get; set; }
        public List<GetExerccise> Requrl { get; set; }
    }
    public class GetPaymnetDetails
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public double Amount { get; set; }
    }
    public class GetExerccise
    {
        [Required]
        public string ExerciseNumber { get; set; }
        [Required]
       public double ExerciseAmount { get; set; }
        [Required]
        public string Surl { get; set; }
        [Required]
        public string Furl { get; set; }
        [Required]
        public string SendUrl { get; set; }
        [Required]
        public string TransactionId { get; set; }
        [Required]
        public string productInfo  { get; set; }
        [Required]
        public string EmployeeName { get; set; }
        [Required]
        public string EmployeeEmail { get; set; }
        [Required]
        public string HashKey { get; set; }
        [Required]
        public string PaymentType { get; set; }
        [Required]
        public string MobileNo { get; set; }

        //[Required]
        //public string ClientId { get; set; }
        //[Required]
        //public string EmployeeAddress { get; set; }
        //[Required]
        //public string EmployeeEmail { get; set; }
        //[Required]
        //public string EmployeeName { get; set; }
        //[Required]
        //public string EmployeePhoneNo { get; set; }
        //[Required]
        //public string ExerciseAmount { get; set; }
        //[Required]
        //public string ExerciseNumber { get; set; }
        //[Required]
        //public string NameAsInDPRecords { get; set; }
        //[Required]
        //public string PerquisiteTax { get; set; }  

    }

   
   
 }