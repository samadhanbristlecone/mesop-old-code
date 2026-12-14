using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class EsopDash
    {
        public List<SchemeMaster> schemeMasters { get; set; }
        public List<SchemeVestingMapping> schemeVestingMappings { get; set; }
        public List<EmployeeExerciseForm> employeeExerciseForms { get; set; }
        public List<RSUGrantMapping> rsuGrantMappings { get; set; }

    }

    public class GetTokenNo : BaseClass
    {
        [Required]
        public string TokenNumber { get; set; }
    }

}