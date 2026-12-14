using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class AccountModel
    {
        public string Name { get; set; }
    }

    public class MaintenanceStatusResponse
    {
        public bool IsUnderMaintenance { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsClosable { get; set; }
    }

    public class FYEndWindowClosureResponse
    {
        public bool IsFYEnd { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsClosable { get; set; }
    }

    public class LDAP
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Name { get; set; }
    }

    public class ScreenMaster
    {
        public int? ID { get; set; }

        public int? roleId { get; set; }

        public string screenname { get; set; }

        public bool? IsActive { get; set; }

        public string TokenNumber { get; set; }

        public string ScreenID { get; set; }

    }
}