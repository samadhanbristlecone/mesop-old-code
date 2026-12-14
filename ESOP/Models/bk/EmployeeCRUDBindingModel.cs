using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{


    public class GetEmp {
        
        public string EmpID { get; set; }
        /// <summary>
        /// P - Pending, A - Approved, R - Rejected, Blank - For all records
        /// </summary>
         public int Status { get; set; } //active 1, resigned 2, retired 3
        //public string Status { get; set; } //active , resigned , retired 
       // public string FirstName { get; set; }
       // public bool? Designated { get; set; }
        public bool? IsM_MEmployee { get; set; } // true: for NonM_M and False for M_M
        public int PageNo { get; set; }
    }

    public class GetEmp1
    {

        public string EmpID { get; set; }
        /// <summary>
        /// P - Pending, A - Approved, R - Rejected, Blank - For all records
        /// </summary>
        public int Status { get; set; } //active 1, resigned 2, retired 3
                                        //public string Status { get; set; } //active , resigned , retired 
                                        // public string FirstName { get; set; }
                                        // public bool? Designated { get; set; }
        public bool? isActive { get; set; }
        public int PageNo { get; set; }
    }
    public class GetEmps
    {
        public int ID { get; set; }
        public string Approval{ get; set; }
    }

    public class GetEmpResponse
    {
       public List<EmployeeMaster> lstEmp { get; set; }
       public int count { get; set; }
    }

    public class InsertEmployee
    {
        [Required]
        public string EmpID { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EmpName { get; set; }        
        public string FatherName { get; set; }
        public Boolean MaritalStatus { get; set; }
        public string Designation { get; set; }
        public string EmailID { get; set; }
        public string OfficialEmailID { get; set; }
        public DateTime DOJ { get; set; }
        public int Grade { get; set; }
        public int Country { get; set; }
        public int Location { get; set; }
        public int Status { get; set; }
        public string MOSeperation { get; set; }
        public DateTime DOSeperation { get; set; }
        public int ResidentialStatus { get; set; }
        public string PersonnelSubarea { get; set; }
        public string ReasonOfTerminate { get; set; }
        public int SBU { get; set; }
        public int Entity { get; set; }
        public string AccountNo { get; set; }
        public int Department { get; set; }
        public string PANno { get; set; }        
        public int DepositoryID { get; set; }
        public string ClientID { get; set; }
        public string CommunicationAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string PhoneNo { get; set; }
        public Boolean InsiderEmp { get; set; }
        public string DematAccountType { get; set; }
        public int CostCenter { get; set; }
        public string Designated { get; set; }
        public string OnProject { get; set; }
        public string BackoutterminationNo { get; set; }
        public int ConfirmationStatus { get; set; }
        public DateTime ConfirmationDate { get; set; }
        public string SpouseName { get; set; }
        public string SpousePAN { get; set; }
        public string SpouseMobileNo { get; set; }
        public string AltMobile { get; set; }
        public string SpouseEmail { get; set; }
        public int Nationality { get; set; }
        public string SpouseForeignAddress { get; set; }
        public int CountryDeputedTo { get; set; }
        public int SpouseCountry { get; set; }
        public DateTime LWD { get; set; }     
    }

    public class ExceptionCaseRequest
    {
        public string EmpID { get; set; }
        public DateTime DateOfSeparation { get; set; }
        public string exceptionCase { get; set; }
        public string PersonName { get; set; }
        public string PersonEmailAddress { get; set; }
        public string PersonPANNo { get; set; }
    }

    
}