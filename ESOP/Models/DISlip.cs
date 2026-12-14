using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ESOP.Models
{
    public class DISlipReq
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string DISlipFormURL { get; set; }
        public List<ISINData> ISINs { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string DPMasterID { get; set; }
        public int? DepositoryMasterID { get; set; }
        public DateTime? DISlipDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SerialNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string AnnexureID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string CounterDPID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string CounterClientID { get; set; }
        public DateTime? AllocationDate { get; set; } 
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Instruction { get; set; }
    }

    public class DISlipUpload : BaseClass
    {
        public int DISlipID { get; set; }
       
        public string UploadFile { get; set; }
    }

    public class ISINData
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string ISIN { get; set; }
       // [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SecurityName { get; set; }
        public int? Quantity { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string QuantityInWords { get; set; }
    }

    public class ExerciseDetails
    {
        public int? ExerciseId { get; set; }
        public int? DepositoryID { get; set; }
        public string TokenNumber { get; set; }
        public string Type { get; set; }
    }

    public class ExerciseDetailsType
    {
        public string Type { get; set; }
        public string AnnexureCode { get; set; }
    }

    public class AnnextureListView
    {
        public int? AnnexureId { get; set; }
        public string AnnexureCode { get; set; }
        public string Type { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? TotalNoOfShares { get; set; }
        public int? TotalNoOfRequest { get; set; }
        public string SourceDPID { get; set; }
        public string SourceClientID { get; set; }
    }

    public class ListResponse
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
    }

    public class ListResponseNew
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
        public int Count { get; set; }
        public bool Status { get; set; }
    }


    public class GetDemat
    {
        public int ID { get; set; }
        public string DepositoryID { get; set; }
        public string DPName { get; set; }
        public int DepositoryMastersID { get; set; }
        public List<Client> Client { get; set; }
    }

    public class Client
    {
        public string ClientID { get; set; }
        public long? NoOfShares { get; set; }
    }

    public class GenerateAnnextureReq
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNo { get; set; }
    }

    public class AnnextureListDIslip
    {
        public int CreatedDiSlip { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SearchValue { get; set; }
    }

    public class GetDISlip
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Search { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Distatus { get; set; }
    }

    public class AnnextureDetailedViewReq
    {
        public int? AnnexureId { get; set; }
    }

    public class AnnextureDetailedViewResp
    {
        public DateTime? PaymentDate { get; set; }
        public int? AnnexureID { get; set; }
        public string AnnexureCategory { get; set; }
        public DateTime? AnnexureCreatedDate { get; set; }
        public int? ExerciseRequestID { get; set; }
        public string EmpID { get; set; }
        public string ModeofPayment { get; set; }
        public string AnnexureCode { get; set; }
        public int? ExerciseID { get; set; }
        public int? SchemeID { get; set; }
        public string TokenNumber { get; set; }
        public long? OptionsOpted { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public bool? isPerquisiteTaxPaid { get; set; }
        public bool? isOfferedPricePaid { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal? ExerciseAmount { get; set; }
        public string EmpName { get; set; }
        public int? Entity { get; set; }
        public int? SBU { get; set; }
        public string DPIDNo { get; set; }
        public string ClientID { get; set; }
        public string AccountNo { get; set; }
        public string DPName { get; set; }
        public List<string> SchemeName { get; set; }
        public string SchemeCode { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsActive { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal? ExercisePrice { get; set; }
        public string PerquesitePaymentMethod { get; set; }
        public string Remarks { get; set; }
        public string GrantOptionId { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string AnnexureStatus { get; set; }
        public int? LotId { get; set; }
        public string LotName { get; set; }
    }

    public class DISlipList
    {
        public int? ID { get; set; }
        public string DPID { get; set; }
        public int? DepositoryMasterID { get; set; }
        public string ClientID { get; set; }
        public string AnnexureId { get; set; }
        public string SerialNo { get; set; }
        public DateTime? AllocationDate { get; set; }
        public DateTime? DISlipCreationDate { get; set; }
        public string DISlip_RequestNo { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string AnnexureCode { get; set; }
        public string AnnexureCategory { get; set; }
        public DateTime? AnnexureCreatedDate { get; set; }
        public DateTime? AnnexureApprovedDate { get; set; }
        public string AnnexureApprovedBy { get; set; }
        public string Instruction { get; set; }
        public string ISIN { get; set; }
        public string SecurityName { get; set; }
        public int? Quantity { get; set; }
        public string QuantityInWords { get; set; }
    }

    public class AnnexurePendingReq
    {
        public int? PageNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SearchValue { get; set; }
    }

    public class AnnextureList
    {
        public List<PendingAnnextureList> PendingAnnextureList { get; set; }
        public string Message { get; set; }
        public int? Count { get; set; }
    }

    public class PendingAnnextureList
    {
        public string AnnexureCode { get; set; }
        public string Type { get; set; }
        public DateTime? AnnexureDate { get; set; }
        public string CreatedBy { get; set; }
        public int? Id { get; set; }
        public int? ExerciseId { get; set; }
        public int? AnnexureId { get; set; }
    }

    public class ExerciseApprovRejectList_req
    {
        public List<ExerciseApprovRejectListData> ExerciseApprovRejectListData { get; set; }
        
        public string Remarks { get; set; }
        public int AnnexureId { get; set; }
    }

    public class ExerciseApprovRejectListData
    {
        public int? ExerciseId { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Status { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Remarks { get; set; }
    }

    public class AddDISlip_statusUpdation
    {
        public string AnnexureID { get; set; }
    }

    public class DepositoryMasterResp
    {
        public int? DPMasterID { get; set; }
        public string DepositoryID { get; set; }
        public int? DepositoryName { get; set; }
        public string AccountTypeValue { get; set; }
        public string DPName { get; set; }
    }

    public class GetUploadedFile_Req
    {
        public int? ExerciseID { get; set; }        
    }

    public class GetUploadedFile_Resp
    {
        public string FileName { get; set; }
        public int? FormID { get; set; }
        public int? ExerciseID { get; set; }
    }

    public class Get_InstructionSlipAnnexureList_req
    {
        public int? AnnexureID { get; set; }
    }

    public class Get_InstructionSlipAnnexureList_resp
    {
        public string ISIN { get; set; }
        public string SecurityName { get; set; }
        public string SourceClientName { get; set; }
        public string TokenNumber { get; set; }
        public int? Quantity { get; set; }
        public string TargetDPAccount { get; set; }
        public string TargetDPId { get; set; }
        public string SlipSrNo { get; set; }
        public string SourceDPID { get; set; }
        public string SourceClientID { get; set; }
        public DateTime? ExecutionDate { get; set; }
    }

    public class Add_InstructionSlipAnnexureList_req
    {
        public int?  AnnexureID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SlipSrNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SourceDPID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string SourceClientID { get; set; }
        public DateTime ExecutionDate { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string CreatedBy { get; set; }
    }

    public class GenerateAnnextureReqList
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNo { get; set; }
        public List<GenerateAnnextureExer> ExerciseList { get; set; }
    }
    public class GenerateAnnextureExer
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string ExerciseID { get; set; }
    }

}