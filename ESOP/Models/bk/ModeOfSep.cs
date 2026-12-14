using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class ModeOfSep
    {
        public class ListResponse
        {
            public int ID { get; set; }
            public object ResponseData { get; set; }
            public string Message { get; set; }

        }

        public class GetEmpDetReq
        {
            public string EmpCode { get; set; }
        }

        
       

        public class GetEmpDetailsModeOfSepration
        {
            public string EmpName { get; set; }
            public string ModeOfSeparation { get; set; }
            public string EmailID { get; set; }
            public string PhoneNo { get; set; }
            public string AltMobile { get; set; }


        }
        public class GetModeOfSepration
        {
            public int ID { get; set; }
            public string Mode{ get; set; } 
        }

        public class GetSchmeDetReq
        {
            public string EmpCode { get; set; }
        }


        public class GetSchemeDetailsModeOfSepration
        {
            //    public decimal OptionsGranted { get; set; }
            //    public decimal VestedOption { get; set; }
            //    public decimal UnvestedOption { get; set; }
            //    public string OptionsCancelled { get; set; }
            //    public string SchemeName { get; set; }
            //    public string SchemeCode { get; set; }
            public string TokenNumber { get; set; }
            public int SchemeID { get; set; }
            public decimal OptionsGranted { get; set; }
            public int VestedOption { get; set; }
            public decimal UnvestedOption { get; set; }
            public string OptionsCancelled { get; set; }
            public string SchemeName { get; set; }
            public string SchemeCode { get; set; }
            public int ExerCiSable { get; set; }
            public String OnHold { get; set; }


        }

        public class GetNominiDetReq
        {
            public string EmpCode { get; set; }
        }

        public class GetEmpNominiModeOfSep
        {
            public int ID { get; set; }
            public string NomineeName { get; set; }
            public string NomineeMobileNo { get; set; }
            public string NomineeAddress { get; set; }
            public DateTime NomineeDOB { get;set;}
            public int NomineeRelation { get; set; }
            public decimal PercentageOfShare { get; set; }
            public String IsPrimary { get; set; }
            public string NomineeEmailID { get; set; }

        }

        public class UpdateNomReq
        {
            //public string EmpCode { get; set; }
            public string NomineeName { get; set; }
            public string NomineeMobileNo { get; set; }
            public string NomineeEmailID { get; set; }
            public String IsPrimary { get; set; }
            public int ID { get; set;}

        }

        public class CancelReq
        {
            public string EmpCode { get; set; }
            public int SchemeID { get; set; }
          //  public int? CancelledOptions { get; set; }
            public int? CancelledOptionsUnVested { get; set;}
            public int? CancelledOptionsExerciseable { get; set; }
            //  public string OnHold { get; set; }
        }

        public class OnHoldReq
        {
            public string EmpCode { get; set; }
            public int SchemeID { get; set; }
            public string OnHold { get; set; }
        }

        public class UpdateMosReq
        {
            public string EmpCode { get; set; }
            public string MOSeperation { get; set; }
        }


    }
}