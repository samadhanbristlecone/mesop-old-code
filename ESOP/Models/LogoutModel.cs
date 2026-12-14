using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace ESOP.Models
{
    public class LogoutModel
    {
        [Key]

        public string Username { get; set; }
        public string Message { get; set; }


    }
}