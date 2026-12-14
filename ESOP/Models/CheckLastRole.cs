using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class CheckLastRole
    {
        public Nullable<int> RoleId { get; set; }
        public string RoleName { get; set; }
    }
    public class InputRequestRole
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpId { get; set; }
        public int? RoleId { get; set; }
    }
}