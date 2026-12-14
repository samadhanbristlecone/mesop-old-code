using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class MasterEmpModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string EmpID { get; set; }
        public string LoginID { get; internal set; }
    }
    public class EmpModel
    {
       [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Name { get; set; }       

    }
    public class MasterSchemeModel
    {
        public int Id { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SchemeName { get; set; }

    }
}