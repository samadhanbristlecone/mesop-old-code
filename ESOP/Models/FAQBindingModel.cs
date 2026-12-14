using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class FAQBindingModel
    {
        public partial class GetFAQ
        {
            public int EId { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string statusMessage { get; set; }
           // public int PageNo { get; set; }
        }
        public partial class GetAllFAQ
        {
            public int Id { get; set; }
            public string Question { get; set; }
            public string Answer { get; set; }
        }
        public class CreateFAQ
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string Question { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string Answer { get; set; }           
            public int[] roleID { get; set; }           
            public int status { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string statusMessage { get; set; }
        }

    }
}