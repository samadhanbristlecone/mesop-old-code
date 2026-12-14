using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPAlertService.Models
{
    public class EmailRequest
    {
        public string ToEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Info1 { get; set; }
        public string Info2 { get; set; }
        public string Info3 { get; set; }
        public string Attachment { get; set; }
        public EmailRequest ()
        {
            this.ToEmail = "";
            this.Subject = "";
            this.Body = "";
            this.Info1 = "";
            this.Info2 = "";
            this.Info3 = "";
            this.Attachment = "";
        }
        public EmailRequest( string to, string sub, string bdy, string in1 = "", string in2 = "", string in3="", string att="")
        {
            this.ToEmail = to;
            this.Subject = sub;
            this.Body = bdy;
            this.Info1 = in1;
            this.Info2 = in2;
            this.Info3 = in3;
            this.Attachment = att;
        }

    }

    public class EmailRequestCC
    {
        public string ToEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Info1 { get; set; }
        public string Info2 { get; set; }
        public string Info3 { get; set; }
        public string Attachment { get; set; }
        public List<string> CC { get; set; }
        public EmailRequestCC()
        {
            this.ToEmail = "";
            this.Subject = "";
            this.Body = "";
            this.Info1 = "";
            this.Info2 = "";
            this.Info3 = "";
            this.Attachment = "";
            this.CC = null;
        }
        public EmailRequestCC(string to, string sub, string bdy, string in1 = "", string in2 = "", string in3 = "", string att = "", List<string> cc=null)
        {
            this.ToEmail = to;
            this.Subject = sub;
            this.Body = bdy;
            this.Info1 = in1;
            this.Info2 = in2;
            this.Info3 = in3;
            this.Attachment = att;
            this.CC = cc;
        }

    }
}