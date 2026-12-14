using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class PersonalDetails
    {

        public string ModeOfSeparation { get; set; }
        public string EmpCode { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public Boolean MaritalStatus { get; set; }
        public Boolean Designated { get; set; }
        public Boolean OnProject { get; set; }
        public int? ResidentialStatus { get; set; }
        public DateTime? DOB { get; set; }
        // public string ResidentialStatusValue { get; set; } 
        public Boolean? IsActive { get; set; }
        public string PhoneNo { get; set; }
        public string PermanentAddress { get; set; }
        public string CommunicationAddress { get; set; }
        public string PermanentPincode { get; set; }
        public string CommunicationPincode { get; set; }
        public Boolean CommunicationFlag { get; set; }
        public string EmailID { get; set; }
        public Boolean InsiderEmp { get; set; }
        public string SpouseName { get; set; }
        public string SpousePAN { get; set; }
        public string SpouseMobileNo { get; set; }
        public string AltMobile { get; set; }
        public string SpouseEmail { get; set; }
        public int? Nationality { get; set; }
        public int? SpouseCountry { get; set; }
        public int? CountryDeputedTo { get; set; }
        public string SpouseForeignAddress { get; set; }
        public string SpouseForeignZipcode { get; set; }
        public Boolean? IsMMEmployee { get; set; }
        public bool? IsPinSet { get; set; }
    }
}