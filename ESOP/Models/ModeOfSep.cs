using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ESOP.Models
{
    public class ModeOfSep
    {
        public class ListResponse
        {
            public int ID { get; set; }
            public object ResponseData { get; set; }
            public string Message { get; set; }
            public int Count { get; set; }
        }

        public class GetEmpDetReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }
        }


        public class GetPreviewReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string TokenNumber { get; set; }
            public DateTime date { get; set; }
        }
        public class GetPageReq
        {
            public string Search { get; set; }
            public int PageNo { get; set; }
        }

        public class GetEmpDetailsModeOfSepration
        {
            public string EmpName { get; set; }
            public string ModeOfSeparation { get; set; }
            public string EmailID { get; set; }
            public string PhoneNo { get; set; }
            public string AltMobile { get; set; }


        }

        public class GetModeOfSeprationList
        {
            public int Count { get; set; }
            public List<GetSAPModeOfSepration> getModeOfSeprationList { get; set; }
        }
        public class GetModeOfSepration
        {
            public int ID { get; set; }
            public string Mode { get; set; }

        }
        public class GetPrevieweOptions
        {
            public List<GetSchemeID> SchemeList { get; set; }

            public GetMoSepartionNew getMoSepartion { get; set; }
        }
        public class GetMoSepartion
        {
            public string EmployeeID { get; set; }
            public string EmpName { get; set; }
            public string Entity { get; set; }
            public string ModeOfSeparation { get; set; }
            public DateTime? SeparationDate { get; set; }
            public Boolean? OnHold { get; set; }
            public bool? IsSeperatedByHR { get; set; }
        }

        public class GetMoSepartionNew
        {
            public string EmployeeID { get; set; }
            public string EmpName { get; set; }
            public string Entity { get; set; }
            public int? EntityId { get; set; }
            public int? CostCenterId { get; set; }
            public int? ModeOfSeparation { get; set; }
            public DateTime? SeparationDate { get; set; }
            public Boolean? OnHold { get; set; }
            public bool? IsSeperatedByHR { get; set; }
            public string PhoneNo { get; set; }
        }

        public class GetSchemewiseExercisableOptions
        {
            public int? SchemeID { get; set; }
            //    public string SchemeCode { get; set; }
            //    public string SchemeName { get; set; }
            public Int32? Options { get; set; }
        }
        public class GetSchemeID
        {
            public Int32? SchemeID { get; set; }
            public string SchemeCode { get; set; }
            public string SchemeName { get; set; }
            // public Int32? Options { get; set; }
            public int? Unvested { get; set; }
            public int? VestedExercisable { get; set; }
        }
        public class GetSchemewiseUnvestedOptions
        {
            public int? SchemeID { get; set; }
            // public string SchemeCode { get; set; }
            // public string SchemeName { get; set; }
            public Int32? Options { get; set; }
            // public List<GetSchemewiseExercisableOptions> exercisableOptions { get; set; }
        }
        public class GetSAPModeOfSepration
        {
            public string EmployeeID { get; set; }
            public string EmpName { get; set; }
            public string Entity { get; set; }
            public string SAP { get; set; }
            public Int32 MESOP { get; set; }
            public DateTime? Date { get; set; }
            public Boolean? OnHold { get; set; }
            public Int32 EsopSeparationID { get; set; }
            public bool? IsSeperatedByHR { get; set; }
            // public int TotalRows { get; set; }
        }

        public class ModeOfSeperationList
        {
            public List<GetESOPModeOfSepration> modeOfSeperationList { get; set; }
            public int Count { get; set; }
        }
        public class GetESOPModeOfSepration
        {
            public string EmployeeID { get; set; }
            public string EmpName { get; set; }
            public string Entity { get; set; }
            public string ModeOfSeparation { get; set; }
            public DateTime? SeparationDate { get; set; }
            public DateTime? ExecutionDate { get; set; }
            public bool? IsSeperatedByHR { get; set; }
            //public int TotalRows { get; set; }
        }
        public class GetSchmeDetReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }
        }


        public class GetSchemeDetailsModeOfSepration
        {
            //    public decimal OptionsGranted { get; set; }
            //    public decimal VestedOption { get; set; }
            //    public decimal UnvestedOption { get; set; }
            //    public string OptionsCancelled { get; set; }
            //    public string SchemeName { get; set; }
            //    public string SchemeCode { get; set; }
            public string TokenNumber { get; set; }
            public int SchemeID { get; set; }
            public decimal OptionsGranted { get; set; }
            public int VestedOption { get; set; }
            public decimal UnvestedOption { get; set; }
            public string OptionsCancelled { get; set; }
            public string SchemeName { get; set; }
            public string SchemeCode { get; set; }
            public int ExerCiSable { get; set; }
            public String OnHold { get; set; }


        }

        public class GetNominiDetReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }
        }

        public class GetEmpNominiModeOfSep
        {
            public int ID { get; set; }
            public string NomineeName { get; set; }
            public string NomineeMobileNo { get; set; }
            public string NomineeAddress { get; set; }
            public DateTime NomineeDOB { get; set; }
            public int NomineeRelation { get; set; }
            public decimal PercentageOfShare { get; set; }
            public String IsPrimary { get; set; }
            public string NomineeEmailID { get; set; }

        }

        public class UpdateNomReq
        {
            //public string EmpCode { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string NomineeName { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string NomineeMobileNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string NomineeEmailID { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public String IsPrimary { get; set; }
            public int ID { get; set; }

        }

        public class CancelReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }
            public int SchemeID { get; set; }
            //  public int? CancelledOptions { get; set; }
            public int? CancelledOptionsUnVested { get; set; }
            public int? CancelledOptionsExerciseable { get; set; }
            //  public string OnHold { get; set; }
        }

        public class OnHoldAllReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }
            public bool OnHold { get; set; }
        }
        public class OnHoldReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }
            public int? SchemeID { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string OnHold { get; set; }
        }

        public class UpdateMosReq
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string MOSeperation { get; set; }
        }

        public class UpdateMOS
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmpCode { get; set; }

        }
        public class ExecuteMOS
        {
            [RegularExpression("^([A-Za-z0-9 .,:*'!@#$%&*()/_-]+)$")]
            public string EmployeeID { get; set; }
            public int ModeOfSeparation { get; set; }
            public DateTime SepartionDate { get; set; }
            public Boolean? OnHold { get; set; }
            public int? ExistingEntityId { get; set; }
            public int? ExistingCostCenterId { get; set; }
            public int? NewEntityId { get; set; }
            public int? NewCostCenterId { get; set; }
            public string PhoneNo { get; set; }
        }
        public class ExecuteMOSReq
        {
            public List<ExecuteMOS> executeMOs { get; set; }
        }
        public class UpdateMOSReq
        {
            public List<UpdateMOS> getUpdateMOS { get; set; }

        }

        //public class ListResponse
        //{
        //    public int ID { get; set; }
        //    public object ResponseData { get; set; }
        //    public string Message { get; set; }

        //}

        //public class GetEmpDetReq
        //{
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string EmpCode { get; set; }
        //}




        //public class GetEmpDetailsModeOfSepration
        //{
        //    public string EmpName { get; set; }
        //    public string ModeOfSeparation { get; set; }
        //    public string EmailID { get; set; }
        //    public string PhoneNo { get; set; }
        //    public string AltMobile { get; set; }


        //}
        //public class GetModeOfSepration
        //{
        //    public int ID { get; set; }
        //    public string Mode{ get; set; } 
        //}

        //public class GetSchmeDetReq
        //{
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string EmpCode { get; set; }
        //}


        //public class GetSchemeDetailsModeOfSepration
        //{
        //    //    public decimal OptionsGranted { get; set; }
        //    //    public decimal VestedOption { get; set; }
        //    //    public decimal UnvestedOption { get; set; }
        //    //    public string OptionsCancelled { get; set; }
        //    //    public string SchemeName { get; set; }
        //    //    public string SchemeCode { get; set; }
        //    public string TokenNumber { get; set; }
        //    public int SchemeID { get; set; }
        //    public decimal OptionsGranted { get; set; }
        //    public int VestedOption { get; set; }
        //    public decimal UnvestedOption { get; set; }
        //    public string OptionsCancelled { get; set; }
        //    public string SchemeName { get; set; }
        //    public string SchemeCode { get; set; }
        //    public int ExerCiSable { get; set; }
        //    public String OnHold { get; set; }


        //}

        //public class GetNominiDetReq
        //{
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string EmpCode { get; set; }
        //}

        //public class GetEmpNominiModeOfSep
        //{
        //    public int ID { get; set; }
        //    public string NomineeName { get; set; }
        //    public string NomineeMobileNo { get; set; }
        //    public string NomineeAddress { get; set; }
        //    public DateTime NomineeDOB { get;set;}
        //    public int NomineeRelation { get; set; }
        //    public decimal PercentageOfShare { get; set; }
        //    public String IsPrimary { get; set; }
        //    public string NomineeEmailID { get; set; }

        //}

        //public class UpdateNomReq
        //{
        //    //public string EmpCode { get; set; }
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string NomineeName { get; set; }
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string NomineeMobileNo { get; set; }
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string NomineeEmailID { get; set; }
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public String IsPrimary { get; set; }
        //    public int ID { get; set;}

        //}

        //public class CancelReq
        //{
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string EmpCode { get; set; }
        //    public int SchemeID { get; set; }
        //  //  public int? CancelledOptions { get; set; }
        //    public int? CancelledOptionsUnVested { get; set;}
        //    public int? CancelledOptionsExerciseable { get; set; }
        //    //  public string OnHold { get; set; }
        //}

        //public class OnHoldReq
        //{
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string EmpCode { get; set; }
        //    public int SchemeID { get; set; }
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string OnHold { get; set; }
        //}

        //public class UpdateMosReq
        //{
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string EmpCode { get; set; }
        //    [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        //    public string MOSeperation { get; set; }
        //}
        public class EntityCostCenterResponse
        {
            public List<Entity> entityList { get; set; }
            public List<CostCenter> costCenterList { get; set; }
        }

        public class Entity
        {
            public string EntityName { get; set; }
            public int EntityId { get; set; }
        }

        public class CostCenter
        {
            public string CostCenterName { get; set; }
            public int CostCenterId { get; set; }
        }
    }
}