using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPAlertService.Models
{
    public class Response
    {
        public string Module { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public Data[] Data { get; set; }
        public Response()
        {
            this.Module = "";
            this.Status = "";
            this.Message = "";
            this.Data = null;
        }
        public Response(string mod, string st, string msg, Data[] dt = null)
        {
            this.Module = mod;
            this.Status = st;
            this.Message = msg;
            this.Data = dt;
        }
    }

    public class AlertResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
    }

    public class Rootobject
    {
        public string status { get; set; }
        public Datum[] data { get; set; }
        public string message { get; set; }
    }

    public class Datum
    {
        public string id { get; set; }
        public string customid { get; set; }
        public string customid1 { get; set; }
        public string customid2 { get; set; }
        public string mobile { get; set; }
        public string status { get; set; }
    }


    public class Data
    {
        public string id;
        public string customid;
        public string customid1;
        public string customid2;
        public string mobile;
        public string status;

    }
}