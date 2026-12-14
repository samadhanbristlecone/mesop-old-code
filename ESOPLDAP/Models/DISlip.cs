using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class DISlipReq
    {
        // public int ExerciseID { get; set; }
        // public string TFIdNo { get; set; }
        // public string AccountNo { get; set; }
        //// public DateTime? DISlipDate { get; set; }
        // public string MarketTradeINCMBPId { get; set; }
        // public string MarketTradeCMName { get; set; }
        // public string MarketTradeMarketType { get; set; }
        // public string MarketTradeSettlementNo { get; set; }
        // public string OffMarketTradeINDPId { get; set; }
        // public string OffMarketTradeDPName { get; set; }
        // public string OffMarketTradeClientId { get; set; }
        // public string OffMarketTradeReason { get; set; }
        // public string OffMarketTradeConsideration { get; set; }
        // public int TotalISINs { get; set; }
        // public DateTime? ExecutionDate { get; set; }
        // public string FirstHolder { get; set; }
        // public string SecondHolder { get; set; }
        // public string ThirdHolder { get; set; }
        public string DISlipFormURL { get; set; }
        public List<ISINData> ISINs { get; set; }

        public string DPMasterID { get; set; }
        public int? DepositoryMasterID { get; set; }
        public DateTime? DISlipDate { get; set; }
        public string SerialNo { get; set; }
        public string AnnexureID { get; set; }
        public string CounterDPID { get; set; }
        public string CounterClientID { get; set; }





    }

    public class ISINData
    {
        public string ISIN { get; set; }
        public string SecurityName { get; set; }
        public int? Quantity { get; set; }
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


    }

    public class ListResponse
    {
        public int ID { get; set; }
        public object ResponseData { get; set; }
        public string Message { get; set; }
       

    }

    public class GenerateAnnextureReq
    {
        public string TokenNo { get; set; }

    }

    public class AnnextureDetailedViewReq
    {
        public int? AnnexureId { get; set; }

    }

    public class AnnextureDetailedViewResp
    {
        public string AnnexureCode { get; set; }
        public int? ID { get; set; }
        public int? SchemeID { get; set; }
        public string TokenNumber { get; set; }
        public int? OptionsOpted { get; set; }
        public decimal? MarketPrice { get; set; }
        public decimal? PerquisiteTax { get; set; }
        public bool isPerquisiteTaxPaid { get; set; }
        public bool isOfferedPricePaid { get; set; }
        public decimal? InternetPaymentCharges { get; set; }
        public string ExercisePaymentMethod { get; set; }
        public DateTime? ExerciseDate { get; set; }

        public DateTime? CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public string ExerciseNumber { get; set; }
        public decimal? OfferedPrice { get; set; }
        public string PerquesitePaymentMethod { get; set; }

        public string Remarks { get; set; }
        public string GrantOptionId { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string AnnexureStatus { get; set; }

    }

    public class DISlipList
    {
        public int? ID { get; set; }
        public string SerialNo { get; set; }
        public string DPMasterID { get; set; }
        public string DPName { get; set; }
        public int? DepositoryId { get; set; }
        public string AccountTypeValue { get; set; }
        public DateTime? DISlipDate { get; set; }
        public string DISlipFormURL { get; set; }
        public string CounterDPId { get; set; }
        public string CounterClientId { get; set; }
        // public bool AnnexureAttach { get; set; }
        public string AnnexureId { get; set; }
        public string AnnexureCode { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string AnnexureStatus { get; set; }



    }
    public class AnnexurePendingReq
    {
        //public string TokenNumber { get; set; }
        public int? PageNo { get; set; }
       
    }
    public class AnnextureList
    {
        public List<PendingAnnextureList> PendingAnnextureList { get; set; }
        public string Message { get; set; }
        public int? Count { get; set; }
    }
    public class PendingAnnextureList
    {
        public int? Id { get; set; }
        public int? ExerciseId { get; set; }
        public int? AnnexureId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? AnnexureDate { get; set; }
        public string Type { get; set; }
               
    }
    public class ExerciseApprovRejectList_req
    {
        public List<ExerciseApprovRejectListData> ExerciseApprovRejectListData { get; set; }
    }
    public class ExerciseApprovRejectListData
    {
        public int? ExerciseId { get; set; }
        public string Status { get; set; }
    }


}