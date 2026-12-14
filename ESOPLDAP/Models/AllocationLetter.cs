using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPLDAP.Models
{
    public class AllocationLetter
    {
        public DateTime SchemeDate { get; set; }
        public decimal Options { get; set; }
        public int Vestings { get; set; }

        //public string DocVersion { get; set; }
        //public string Guid { get; set; }
    }
    public class AlloactaionVesting
    {
        public decimal Options { get; set; }
        public int Vestings { get; set; }
    }
    public class AlloactaionVestingNew
    {
        public decimal? Options { get; set; }
        public int? Vestings { get; set; }
    }
    public class AllocationLetterRequest
    {
        public string Token { get; set; }
    }
    public class AllocationLetterRequestDate
    {
        public string Token { get; set; }
        public DateTime SchemeDate { get; set; }
    }
}