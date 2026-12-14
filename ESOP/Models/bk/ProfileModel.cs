using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class ProfileModel : BaseClass
    {
        public string OldPIN { get; set; }
        public string NewPIN { get; set; }
    }

    public class SetPin :BaseClass
    {
        public string PIN { get; set; }
        
    }

    public class updateProfilePicture :BaseClass
    {
        [Required]
        public int Id { get; set; }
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

}