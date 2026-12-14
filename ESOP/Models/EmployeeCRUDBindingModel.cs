using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{


    public class GetEmp {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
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
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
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
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Approval{ get; set; }
    }

    public class GetEmpResponse
    {
       public List<EmployeeMNew> lstEmp { get; set; }
       public int count { get; set; }
    }

    public class InsertEmployee
    {
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string FirstName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string MiddleName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string LastName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string FatherName { get; set; }
        public Boolean MaritalStatus { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Designation { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmailID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string OfficialEmailID { get; set; }
        public DateTime DOJ { get; set; }
        public int Grade { get; set; }
        public int Country { get; set; }
        public int Location { get; set; }
        public int Status { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public int? MOSeperation { get; set; }
        public DateTime DOSeperation { get; set; }
        public int ResidentialStatus { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PersonnelSubarea { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string ReasonOfTerminate { get; set; }
        public int SBU { get; set; }
        public int Entity { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string AccountNo { get; set; }
        public int Department { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PANno { get; set; }        
        public int DepositoryID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string ClientID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string CommunicationAddress { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PermanentAddress { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PhoneNo { get; set; }
        public Boolean InsiderEmp { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string DematAccountType { get; set; }
        public int CostCenter { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Designated { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string OnProject { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string BackoutterminationNo { get; set; }
        public int ConfirmationStatus { get; set; }
        public DateTime ConfirmationDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SpouseName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SpousePAN { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SpouseMobileNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string AltMobile { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SpouseEmail { get; set; }
        public int Nationality { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SpouseForeignAddress { get; set; }
        public int CountryDeputedTo { get; set; }
        public int SpouseCountry { get; set; }
        public DateTime LWD { get; set; }     
    }

    public class ExceptionCaseRequest
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpID { get; set; }
        public DateTime DateOfSeparation { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string exceptionCase { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PersonName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PersonEmailAddress { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PersonPANNo { get; set; }
    }

    
}