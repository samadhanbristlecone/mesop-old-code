using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    
    //public class ESOPSummary
    //{
    //    public virtual EmployeeMaster empmaster { get; set; }
    //    public string SchemeName  { get; set; }
    //    public DateTime? VestingDate { get; set; }
    //    public int? GrantOptionID  { get; set; }
    //    public string ExercisePrice { get; set; }
    //    public string OptionsGranted { get; set; }
    //    public string OptionsExercised { get; set; }
    //    public string OptionsLapsed { get; set; }
    //    public string GrandTotal { get; set; }
    //}
   
    public class IndividualOptionsSummary {
        //Employee Details
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public string Grade { get; set; }
        public string Status { get; set; }
        public DateTime? DOSeperation { get; set; }

        public List<VestingHistory> vestingHistory { get; set; }        
     }
    public class GetSummaryList:BaseClass
    {
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpCode { get; set; }
       
    }
}