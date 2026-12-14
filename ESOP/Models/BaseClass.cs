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
        //[RegularExpression("^([A-Za-z0-9 .,:*'!@_-]+)$",ErrorMessage ="Invalid request")]
        //[RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string UserName { get; set; }
        //[Required]
        //[RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$",ErrorMessage ="Invalid request")]
        [RegularExpression("^([A-Za-z0-9 .,:*'!@_-]+)$",ErrorMessage ="Invalid request")]
        public string DeviceNumber { get; set; }
    
        public Boolean IsMobile { get; set; }
       
        public Boolean IsWeb { get; set; }
    }
}