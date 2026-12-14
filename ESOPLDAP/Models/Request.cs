using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPAlertService.Models
{
    public class Request
    {
        public int AlertID { get; set; }
        public string User { get; set; } //User Id / Login Id who is initiating the alert
        public string Token { get; set; } // token number of employee to whom alert needs to be sent 
        public string SystemIP { get; set; }
        public string SystemName { get; set; }
        public string Information_1 { get; set; }
        public string Information_2 { get; set; }
        public string Information_3 { get; set; }
        public string Information_4 { get; set; }
        public string Information_5 { get; set; }
        public Request()
        {
            this.AlertID = 0;
            this.User = "";
            this.Token = "";
            this.SystemIP = "";
            this.SystemName = "";
            this.Information_1 = "";
            this.Information_2 = "";
            this.Information_3 = "";
            this.Information_4 = "";
            this.Information_5 = "";
        }
        public Request (int alrtid , string usr , string tken , string ip = "", string sysname = "", string info1 = "", string info2 = "", string info3 = "", string info4 = "", string info5 = "")
        {
            this.AlertID = alrtid;
            this.User = usr;
            this.Token = tken;
            this.SystemIP = ip;
            this.SystemName = sysname;
            this.Information_1 = info1;
            this.Information_2 = info2;
            this.Information_3 = info3;
            this.Information_4 = info4;
            this.Information_5 = info5;

        }
    }
}