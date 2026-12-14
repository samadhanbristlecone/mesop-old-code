
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ESOP.Models
{

    public class EmployeeBindingModel
    {
        public IDictionary<string, Object>  profileFieldsDesc { get; set; }
        //[JsonIgnore]
        //public IList<Entry> jss { get; set; }
        public PersonalDetails personalDetails { get; set; }
        public PayrollCompanyDetails payrollCompanyDetails { get; set; }
        public AccountDetails accountDetails { get; set; }

        public List<FinancialInstM> FImaster { get; set; }
        public List<BankAccType> bankaccmaster { get; set; }

        public List<CountryM> countrymaster { get; set; }
        public List<LocationM> locationmaster { get; set; }
        public List<StatusM> statusmaster { get; set; }
        public List<GradeM> gradeMaster { get; set; }
        public List<EntityM> entitymaster { get; set; }
        public List<DepartmentM> departmentmaster { get; set; }
        public List<DepositoryM> depositorymaster { get; set; }
        public List<CostCenterM> costcentermaster { get; set; }
        public List<DepositoryNameM> depositoryNamemaster { get; set; }
        public List<ConfirmationStatusM> confstatusmaster { get; set; }
        public List<RelationMaster> relationmaster { get; set; }
        public List<ResidentialStatusM> residentialmaster { get; set; }
        public List<SBUMaster> sbumaster { get; set; }
        public class GetPayroll 
        {
            [Required]
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
            public string EmpCode { get; set; }
            public int ID { get; set; }
           
        }
    }
    public class GetCostEntity
    {
        public List<EntityM> entitymaster { get; set; }

        public List<CostCenterM> costcentermaster { get; set; }
    }
    public class GetEmpTransfer
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string OldTokenNo { get; set; }
       
    }
    public class GetEmpTokenNo
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string TokenNo { get; set; }

    }
    public class GetStatusTokenNo
    {
        
        public string TokenNo { get; set; }
        
        public string Status { get; set; } // 1, 0 and ALL

    }
    public class InsertEmpTransfer
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string OldTokenNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string NewTokenNo { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string NewCompany { get; set; }
        public int CostCenter { get; set; }
        public int Entity { get; set; }
    }

    public class EmployeeUpdateRequest
    {
        public string AltMobile { get; set; }
        public string EmailID { get; set; }
        public string OfficialEmailID { get; set; }
        public string PhoneNo { get; set; }
        public int? ResidentialStatus { get; set; }
        public string TokenID { get; set; }
        public string CommunicationAddress { get; set; }
    }
}