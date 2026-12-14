using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class ProfileModel : BaseClass
    {
        // [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string OldPIN { get; set; }
        //[RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string NewPIN { get; set; }
    }


    public class SetPin : BaseClass
    {
        public string PIN { get; set; }

    }

    public class SetPinResp : BaseClass
    {
        public string PIN { get; set; }
        public string LoginID { get; set; }
        public DateTime? CreatedDate { get; set; }

        public Boolean IsActive { get; set; }


    }

    public class updateProfilePicture :BaseClass
    {
        [Required]
        public int Id { get; set; }
        //[RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string profilepicture { get; set; }

    }
    public class ProfileData
    {
        public int Id{ get; set; }
        public string EmpId { get; set; }
        public string UserName { get; set; }
        public string EmpName { get; set; }
        public string Designation { get; set; }
        public string ProfilePicture { get; set; }
        public string EmailID { get; set; }
        public Boolean PINflag { get; set; }
        public bool IsMMEmployee { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public bool? MaritalStatus { get; set; }
        public bool? Designated { get; set; }
        public bool? OnProject { get; set; }
        public int? ResidentialStatus { get; set; }
        public bool? isActive { get; set; }
        public DateTime? DOB { get; set; }
        public string PhoneNo { get; set; }
        public string PermanentAddress { get; set; }
        public string CommunicationAddress { get; set; }
        public int? PermanentPincode { get; set; }
        public int? CommunicationPincode { get; set; }
        public bool? CommunicationFlag { get; set; }
        public int? SpouseForeignZipcode { get; set; }
        public bool? InsiderEmp { get; set; }
        public string SpouseName { get; set; }
        public string SpousePAN { get; set; }
        public string SpouseMobileNo { get; set; }
        public string AltMobile { get; set; }
        public string SpouseEmail { get; set; }
        public int? Nationality { get; set; }
        public int? SpouseCountry { get; set; }
        public int? CountryDeputedTo { get; set; }
        public string SpouseForeignAddress { get; set; }
        public int? ModeOfSeparation { get; set; }

    }

    public class fileUploadData :BaseClass 
    {
        public int? status { get; set; }
        public string statusMessage { get; set; }
        public string fileName { get; set; }
        public int? FileSize { get; internal set; }
    }

    public class GetProfile : BaseClass
    {
        [Required]
        public int Id { get; set; }
    }

    public class VerifyPin
    {
        public string UserName { get; set; }

        public string PhoneNo { get; set; }

        public string OldPIN { get; set; }

    }

}