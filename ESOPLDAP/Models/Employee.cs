using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPAlertService.Models
{
    public class Employee
    {
        public string Tokenid { get; set; }
        public string Employeename { get; set; }
        public string Mobilenumber { get; set; }
        public string Emailid { get; set; }
        public string Reqstatus { get; set; }
        public string ReqRemark { get; set; }
        public Employee()
        {
            this.Reqstatus = "";
            this.ReqRemark = "";
            this.Tokenid = "";
            this.Employeename = "";
            this.Mobilenumber = "";
            this.Emailid = "";
        }
        public Employee(string status , string remark = "" , string id = "", string name = "" , string mobile = "", string email = "")
        {
            this.Reqstatus = status;
            this.ReqRemark = remark;
            this.Tokenid = id;
            this.Employeename = name;
            this.Mobilenumber = mobile;
            this.Emailid = email;
        }
    }
}