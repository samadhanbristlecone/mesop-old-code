using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPAlertService.Models
{
    public class SMSRequest
    {
        public string To_Mobile { get; set; }
        public string Send_Msg { get; set; }

        public SMSRequest()
        {
            this.To_Mobile = "";
            this.Send_Msg = "";
        }
        public SMSRequest(string mob , string msg)
        {
            this.To_Mobile = mob;
            this.Send_Msg = msg;
        }

        
    }
}