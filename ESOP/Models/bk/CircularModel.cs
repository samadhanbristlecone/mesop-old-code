using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class SelectCircular
    {
        public int DocID { get; set; }
        public string DocName { get; set; }
        public string DocFile { get; set; }
        public string DocDescription { get; set; }
        public DateTime CreatedDate  { get; set; }
}
    public class GetType
    {
        public int CircularID { get; set; }
    }
    public class SelectEmpDataResp
    {
        public int serial { get; set; }
        public string empid { get; set; }       
        public string employeename { get; set; }
        public string EmailID { get; set; }
        public string designated { get; set; }
        public string onproject { get; set; }
        public string PANno { get; set; }
        public string DPMasterID { get; set; }
        public string CounterClientId { get; set; }
    }
    public class GetCircularData
    {
        public int? PageNo { get; set; }        
        public int CircularID { get; set; }
    }
    public class GetCircularHist
    {
        public int? PageNo { get; set; }
        public int? CircularID { get; set; }
        public string CircularName { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<Boolean> Status { get; set; }
    }
    public class ListsResponse
    {
        public List<CircularResponse> cir { get; set; }
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
    }
    public class Responses
    {
        public CircularResponse cirRes{ get; set; }
        
    }
    public class GetTypeID
    {
        public int CircularID { get; set; }

    }
    public class CircularResponse
    {
        public int DocTypeID { get; set; }
        public string DocType { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<SelectCircular> documents { get; set; }
    }
    public class GetCircularHistResp
    { 
        public int serial { get; set; }
        public string empid { get; set; }
        public string employeename { get; set; }
        public string EmailID { get; set; }
        public string AcknowledgedStatus { get; set; }
    }

    public class GetCircularDataResp
    {
        public int serial { get; set; }
        public int CircularID { get; set; }
        public string CircularName { get; set; }
        public DateTime CreatedDate { get; set; }
        public Boolean Status { get; set; }
        public string Description { get; set; }
    }
    public class EmpAck
    {
        public string TokenNo { get; set; }
       // public Boolean Status { get; set; }
        public int CircularID { get; set; }
       
    }
    public class CreateBatchReq
    {        
        public List<BatchEmployeeReq> Emp { get; set; }
    }
    public class BatchEmployeeReq
    {
        public int DocID { get; set; }
       // public string DocType { get; set; }
        public string CircularName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Description { get; set; }
        public Boolean Status { get; set; }
        public string EmpToken { get; set; }
        public string EmpName { get; set; }
        public string EmpEmail { get; set; }
        public Boolean IsActive { get; set; }
        public int CreatedBy { get; set; }
        
        public string check { get; set; }
    }


}