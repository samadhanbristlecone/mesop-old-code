using System;
using System.Collections.Generic;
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
        public string EmpId { get; set; }
        public int? RoleId { get; set; }
    }
}