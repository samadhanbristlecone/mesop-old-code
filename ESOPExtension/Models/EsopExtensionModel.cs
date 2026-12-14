using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPExtension.Models
{
    public class EsopExtensionModel
    {
        public class EsopAuthReq
        {
          
            public string TokenNumber { get; set; }
            
        }

        public class EsopAuthResponse
        {
            
            public bool IsEsopUser { get; set; }
        }
    }
}