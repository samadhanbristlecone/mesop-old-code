using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class PayrollCompanyDetails
    {
        public int GradeID { get; set; }
       // public string Grade { get; set; }
       // public string EmpID { get; set; }       
        public string Designation { get; set; }
        public int Department { get; set; }
        public string OfficialEmailID{ get; set; }
       // public string DepartmentNumber { get; set; }
       // public string Location { get; set; }
        public int? Location { get; set; }
        public int SBUID { get; set; }
        //public string SBU { get; set; }
        public DateTime? DOJ { get; set; }
        public DateTime? LWD { get; set; }
        public List<ModeOfSeperation> ModeOfSeparation { get; set; }
        public DateTime? DOSeperation { get; set; }
       // public string Status { get; set; }
        public int? StatusID { get; set; }
        public string Reason { get; set; }
        public string PersonnelSubarea { get; set; }
    }
}