using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class BaseClass
    {
       // [Required]
        public string UserName { get; set; }
        //[Required]
        public string DeviceNumber { get; set; }
    
        public Boolean IsMobile { get; set; }
       
        public Boolean IsWeb { get; set; }
    }
}