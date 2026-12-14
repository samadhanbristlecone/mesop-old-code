using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class ResponseContent
    {

        public string Error { get; set; }
        public object ResponseData { get; set; }
        public bool Status { get; set; }

    }
    public class ResponseContentNew
    {

        public string Error { get; set; }
        public string Message { get; set; }
        public bool Status { get; set; }

    }
}