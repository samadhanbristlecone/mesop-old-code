using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class FAQBindingModel
    {
        public partial class GetFAQ
        {
            public int EId { get; set; }           
            public string statusMessage { get; set; }
            public int PageNo { get; set; }
        }
        public partial class GetAllFAQ
        {
            public int Id { get; set; }
            public string Question { get; set; }
            public string Answer { get; set; }
        }
        public class CreateFAQ
        {
            public string Question { get; set; }
            public string Answer { get; set; }           
            public int[] roleID { get; set; }           
            public int status { get; set; }
            public string statusMessage { get; set; }
        }

    }
}