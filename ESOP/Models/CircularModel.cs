using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public int? CircularID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
    public class GetCircularHist
    {
        public int? PageNo { get; set; }
        public int? CircularID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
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
        public int? DocId { get; set; }
        public int? DocTypeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public Boolean Status { get; set; }
        public string Description { get; set; }
        public int? EmpCount { get; set; }
        //public string AckStatus { get; set; }
    }
    public class EmpAck
    {
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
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
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string CircularName { get; set; }
        public DateTime? CreatedDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string Description { get; set; }
        public Boolean Status { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string EmpToken { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string EmpName { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string EmpEmail { get; set; }
        public Boolean IsActive { get; set; }
        public int CreatedBy { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
        public string check { get; set; }
    }


    public class DocDetails
    {
        public int? DocID { get; set; }
        public string DocName { get; set; }
        public string DocFile { get; set; }
        public string DocDescription { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class Emp
    {
        public int serial { get; set; }
        public string empid { get; set; }
        public object employeename { get; set; }
        public string circularname { get; set; }
        public string email { get; set; }
        public object EmailID { get; set; }
        public string designated { get; set; }
        public string onproject { get; set; }
        public object PANno { get; set; }
        public object DPMasterID { get; set; }
        public object CounterClientId { get; set; }
        public bool @checked { get; set; }
    }

    public class CircularRequest
    {
        public string updatedby { get; set; }
        public string DeviceNumber { get; set; }
        public string UserName { get; set; }
        public int Doctype { get; set; }
        public DocDetails DocID { get; set; }
        public string CircularName { get; set; }
        public List<Emp> Emp { get; set; }
        public bool checkAll { get; set; }
        public object TokenNumber { get; set; }
        public object InsiderType { get; set; }
        public bool? AckStatus { get; set; }
    }
    public class AllEmp
    { 
        public int? serial { get; set; }
        public string empid { get; set; }
        public string employeename { get; set; }
        public string email { get; set; }
        public bool? insideremp { get; set; }
        public bool? onproject { get; set; }
        public bool? check { get; set; }
    }
    public class SelectedCircularEmp
    {
        public int? serial { get; set; }
        public int? docid { get; set; }
        public int? doctypeid { get; set; }
        public bool? isAcknoweldgeAble { get; set; }
        public string circularname { get; set; }
        public string empid { get; set; }
        public string employeename { get; set; }
        public string email { get; set; }
        public bool? check { get; set; }
    }
    public class GetCircularEditResponse
    {
        public List<AllEmp> All { get; set; }
        public List<SelectedCircularEmp> Selected { get; set; }
        public int? DocID { get; set; }
        public int? DocTypeID { get; set; }
        public bool? AckStatus { get; set; }
    }
    public class GetCircularByEmpId
    {
        public int? PageNo { get; set; }
        public string TokenNumber { get; set; }
    }
    public class GetCircularDetailsByEmp
    {
        public int? DocTypeID { get; set; }
        public string DocType { get; set; }
        public int? DocID { get; set; }
        public string DocFile { get; set; }
        public string Description { get; set; }
        public bool? Status { get; set; }
        public bool? IsAckRequired { get; set; }
        public int? Serial { get; set; }
    }

    public class UpdateAckStatusReq
    {
        [Required(ErrorMessage ="Please enter TokenNumber")]
        public string TokenNumber { get; set; }
        [Required(ErrorMessage = "Please enter DocID")]
        public int DocId { get; set; }
    }
}