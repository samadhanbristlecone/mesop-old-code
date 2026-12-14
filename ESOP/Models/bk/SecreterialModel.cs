using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class SecreterialCreateBatchReq
    {
        public string batchID { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string updatedby { get; set; }
        public List<SecreterialBatchEmployeeReq> Emp { get; set; }
        public bool checkAll { get; set; }
        public string InsiderType { get; set; }
        public string TokenNumber { get; set; }
    }

    public class SecreterialCreateBatchEditReq
    {
        public string batchID { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string updatedby { get; set; }
        public List<SecreterialBatchEmployeeEditReq> Emp { get; set; }
        public bool checkAll { get; set; }
        public string InsiderType { get; set; }
        public string TokenNumber { get; set; }
    }

    public class SecreterialBatchEmployeeReq
    {
        public string empid { get; set; }
        public string check { get; set; }
    }

    public class SecreterialBatchEmployeeEditReq
    {
        public string empid { get; set; }
        public bool check { get; set; }
    }

    public class SecreterialEditBatchReqbyID
    {
        public int? PageNo { get; set; }
        public string batchID { get; set; }
    }

    public class SecreterialEditBatchResbyID
    {
        public int serial { get; set; }
        public string batchno { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public int empcnt { get; set; }
        public DateTime? createddate { get; set; }
        public string batchstatus { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        //public bool? islocked { get; set; }
    }

    public class SecreterialEditBatchResbyToken
    {
        public int serial { get; set; }
        public string batchno { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string employeename { get; set; }
        public string batchstatus { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string TokenNumber { get; set; }
        //public bool? islocked { get; set; }
    }

    public class GetBatchNoResp
    {
        public string BatchNo { get; set; }

    }
    public class GetEmpDataResp
    {
        public int serial { get; set; }
        public string empid { get; set; }
        public string employeetoken { get; set; }
        public string employeename { get; set; }
        public string designation { get; set; }
        public string designated { get; set; }
        public string onproject { get; set; }
        public string check { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }

    }
    public class GetEmpData
    {
        public int? PageNo { get; set; }
        public int? docid { get; set; }
        public string InsiderType { get; set; }
        public string TokenNumber { get; set; }
    }

    public class GetEditEmpData
    {
        public int? PageNo { get; set; }
        public string InsiderType { get; set; }
        public string TokenNumber { get; set; }
        public string batchID { get; set; }
    }

    public class GetEmpDataEditResponse
    {
        public List<GetEmpDataRespEdit> All { get; set; }
        public List<GetEmpDataRespSelectedEdit> Selected { get; set; }

    }

    public class GetEmpDataRespEdit
    {
        public int serial { get; set; }
        public string empid { get; set; }
        public string employeetoken { get; set; }
        public string employeename { get; set; }
        public string designation { get; set; }
        public string designated { get; set; }
        public string onproject { get; set; }
        public bool check { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }

    }

    public class GetEmpDataRespSelectedEdit
    {
        public int serial { get; set; }
        public string empid { get; set; }
        public string employeetoken { get; set; }
        public string employeename { get; set; }
        public string designation { get; set; }
        public string designated { get; set; }
        public string onproject { get; set; }
        public bool check { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
    }

    public class GetToken
    {
        public int? PageNo { get; set; }
        public string TokenNumber { get; set; }
    }

    public class GetImmediateRelativebyIDResp
    {
        public int serial { get; set; }
        public string empid { get; set; }
        public string employeename { get; set; }
        public string PANno { get; set; }
        public string RelativeName { get; set; }
        public string RelativeEmail { get; set; }
        public string RelativePAN { get; set; }
        public string Relation { get; set; }
        public string designated { get; set; }
        public string onproject { get; set; }
        public int? id { get; set; }
        public int? RelationID { get; set; }
    }
    public class GetImmediateRelativebyTokenResp
    {
        public int serial { get; set; }
        public string empid { get; set; }
        public string employeename { get; set; }
        public string PANno { get; set; }
        public string RelativeName { get; set; }
        public string RelativeEmail { get; set; }
        public string RelativePAN { get; set; }
        public string Relation { get; set; }
        public int? id { get; set; }
        public int? RelationID { get; set; }
    }

    public class InsertRelative
    {
        public int? RelationID { get; set; }
        public string RelativePAN { get; set; }
        public string RelativeEmail { get; set; }
        public string RelativeName { get; set; }
        public string EmployeeToken { get; set; }
    }

    public class secreterialbatchmaster
    {
        public int id { get; set; }
        public string batchno { get; set; }
        public DateTime fromdate { get; set; }
        public DateTime todate { get; set; }
        public string tokennumber { get; set; }
        public DateTime createddate { get; set; }
        public string createdby { get; set; }
        public int? status { get; set; }
        public bool isactive { get; set; }
    }

    public class documenttype
    {
        public int? docid { get; set; }
        public string doctype { get; set; }
    }

    public class getuploaddataReq
    {
        public int? PageNo { get; set; }
        public int? docid { get; set; }
        
    }

    public class getuploaddataRes
    {
        public int? id { get; set; }
        public int serial { get; set; }
        public int? docid { get; set; }
        public string docname { get; set; }
        public string docdesc { get; set; }
        public string url { get; set; }
        public DateTime? createddate { get; set; }
        public DateTime? modifieddate { get; set; }
        public string createdby { get; set; }
        public string documenttype { get; set; }

    }

    public class DeleteWindow
    {
        public string batchID { get; set; }
        public string TokenNumber { get; set; }
    }

    //public class LockUnlockStatusReq
        //{
        //    public bool? islocked { get; set; }
        //    public string TokenNumber { get; set; }
        //    public string batchID { get; set; }
        //}

    public class DeleteRelative
    {
        public int ID { get; set; }

    }
    public class EditRelative
    {
        public int ID { get; set; }
        public int? RelationID { get; set; }
        public string RelativePAN { get; set; }
        public string RelativeEmail { get; set; }
        public string RelativeName { get; set; }
        public string EmployeeToken { get; set; }
    }
    public class GetRelative
    {
        public int RelationID { get; set; }
        public string Relation { get; set; }
    }
    public class DeleteDocReq
    {
        public int? ID { get; set; }
        public string TokenNumber { get; set; }
    }
    public class getEmpResponse
    {
        public int? serial { get; set; }
        public string empid { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string emailid { get; set; }
        public string panno { get; set; }
        public string dpidno { get; set; }
        public string clientid { get; set; }
        public bool? onproject { get; set; }
        public bool? designated { get; set; }
    }

    public class getEmpDocResponse
    {
        public int? id { get; set; }
        public int? docid { get; set; }
        public int? empcircularid { get; set; }
        public int? serial { get; set; }
        public string doctype { get; set; }
        public string docname { get; set; }
        public string docdesc { get; set; }
        public DateTime? updateddate { get; set; }
        public string url { get; set; }
        public string email { get; set; }
        public bool? isackrequired { get; set; }
        public bool? acknowledged { get; set; }
    }

    public class DocAckReq
    {
        public int? ID { get; set; }
        public int? empcircularid { get; set; }
        public string TokenNumber { get; set; }
        public bool? isacknowledge { get; set; }
    }





}