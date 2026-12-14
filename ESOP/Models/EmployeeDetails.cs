using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class MOSNew
    {
        public int Id { get; set; }
        public string Desc { get; set; }

    }

    public class EmployeeMNew
    {
            public int Id { get; set; }
            public string EmpID { get; set; }
            public string Password { get; set; }
            public string LoginID { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string EmpName { get; set; }
            public string FatherName { get; set; }
            public Nullable<bool> MaritalStatus { get; set; }
            public string Designation { get; set; }
            public string OfficialEmailID { get; set; }
            public string EmailID { get; set; }
            public Nullable<System.DateTime> DOB { get; set; }
            public Nullable<System.DateTime> DOJ { get; set; }
            public Nullable<int> Grade { get; set; }
            public Nullable<int> Country { get; set; }
            public Nullable<int> Location { get; set; }
            public Nullable<int> Status { get; set; }
            public Nullable<int> MOSeperation { get; set; }
            public Nullable<System.DateTime> DOSeperation { get; set; }
            public Nullable<System.DateTime> ExecutionDate { get; set; }
            public Nullable<int> ResidentialStatus { get; set; }
            public string PersonnelSubarea { get; set; }
            public string ReasonOfTerminate { get; set; }
            public Nullable<int> SBU { get; set; }
            public Nullable<int> Entity { get; set; }
            public Nullable<int> FinancialInstID { get; set; }
            public Nullable<int> BankAccTypeID { get; set; }
            public string AccountNo { get; set; }
            public Nullable<int> AccountType { get; set; }
            public Nullable<int> Department { get; set; }
            public string PANno { get; set; }
            public string AadharNo { get; set; }
            public string DepositoryParticipantName { get; set; }
            public Nullable<int> DepositoryID { get; set; }
            public string DPIDNo { get; set; }
            public string ClientID { get; set; }
            public Nullable<int> CommunicationPincode { get; set; }
            public string CommunicationAddress { get; set; }
            public Nullable<bool> CommunicationFlag { get; set; }
            public Nullable<int> PermanentPincode { get; set; }
            public string PermanentAddress { get; set; }
            public string PhoneNo { get; set; }
            public Nullable<bool> InsiderEmp { get; set; }
            public string DematAccountType { get; set; }
            public Nullable<int> CostCenter { get; set; }
            public Nullable<bool> OnProject { get; set; }
            public Nullable<bool> Designated { get; set; }
            public string ReportingManager { get; set; }
            public string ReportingManagerEmailID { get; set; }
            public Nullable<bool> BackoutterminationFlag { get; set; }
            public string BackoutterminationNo { get; set; }
            public Nullable<int> ConfirmationStatus { get; set; }
            public Nullable<System.DateTime> ConfirmationDate { get; set; }
            public string SpouseName { get; set; }
            public string SpousePAN { get; set; }
            public string SpouseMobileNo { get; set; }
            public string AltMobile { get; set; }
            public string SpouseEmail { get; set; }
            public Nullable<int> Nationality { get; set; }
            public Nullable<int> SpouseForeignZipCode { get; set; }
            public string SpouseForeignAddress { get; set; }
            public Nullable<int> CountryDeputedTo { get; set; }
            public Nullable<int> SpouseCountry { get; set; }
            public string NameDPRecord { get; set; }
            public Nullable<System.DateTime> LWD { get; set; }
            public Nullable<System.DateTime> CreatedDate { get; set; }
            public Nullable<int> CreatedBy { get; set; }
            public Nullable<System.DateTime> ModifiedDate { get; set; }
            public Nullable<int> ModifiedBy { get; set; }
            public Nullable<bool> IsActive { get; set; }
            public string ProfilePicture { get; set; }
            public string Approval { get; set; }
            public string ConfStatus { get; set; }
            public Nullable<System.DateTime> LastWorkingDay { get; set; }
            public string WardNo { get; set; }
            public Nullable<bool> IsM_MEmployee { get; set; }
            public string Income { get; set; }
            public Nullable<decimal> EmpIncome { get; set; }
            public string LoginToken { get; set; }
            public Nullable<System.DateTime> LastSignIn { get; set; }
            public string Pin { get; set; }
            public Nullable<int> LastUpdatedRole { get; set; }
            public Nullable<int> TaxGroup { get; set; }
            public Nullable<int> AttemptCount { get; set; }
            public Nullable<int> IsLocked { get; set; }
            public Nullable<bool> IsSeperatedByHR { get; set; }
            public Nullable<System.DateTime> SeperationExecutionDate { get; set; }
            public Nullable<bool> IsDefaultLogin { get; set; }

            public virtual ConfirmationStatusMaster ConfirmationStatusMaster { get; set; }
            public virtual CostCenterMaster CostCenterMaster { get; set; }
            public virtual CountryMaster CountryMaster { get; set; }
            public virtual CountryMaster CountryMaster1 { get; set; }
            public virtual DepartmentMaster DepartmentMaster { get; set; }
            public virtual DPMaster DPMaster { get; set; }
            public virtual RoleMaster RoleMaster { get; set; }
            public virtual EmployeeMaster EmployeeMaster1 { get; set; }
            public virtual EmployeeMaster EmployeeMaster2 { get; set; }
            public virtual EmployeeMaster EmployeeMaster11 { get; set; }
            public virtual EmployeeMaster EmployeeMaster3 { get; set; }
            public virtual EmployeeMaster EmployeeMaster12 { get; set; }
            public virtual EmployeeMaster EmployeeMaster4 { get; set; }
            public virtual EmployeeMaster EmployeeMaster13 { get; set; }
            public virtual EmployeeMaster EmployeeMaster5 { get; set; }
            public virtual EmployeeMaster EmployeeMaster14 { get; set; }
            public virtual EmployeeMaster EmployeeMaster6 { get; set; }
            public virtual EmployeeMaster EmployeeMaster15 { get; set; }
            public virtual EmployeeMaster EmployeeMaster7 { get; set; }
            public virtual EmployeeMaster EmployeeMaster16 { get; set; }
            public virtual EmployeeMaster EmployeeMaster8 { get; set; }
            public virtual EmployeeMaster EmployeeMaster17 { get; set; }
            public virtual EmployeeMaster EmployeeMaster9 { get; set; }
            public virtual EmployeeMaster EmployeeMaster18 { get; set; }
            public virtual EmployeeMaster EmployeeMaster10 { get; set; }
            public virtual EntityMaster EntityMaster { get; set; }
            public virtual GradeMaster GradeMaster { get; set; }
            public virtual LocationMaster LocationMaster { get; set; }
            public virtual ResidentialStatusMaster ResidentialStatusMaster { get; set; }
            public virtual SBUMaster SBUMaster { get; set; }
            public virtual StatusMaster StatusMaster { get; set; }
            public string ModeOfSepration { get; set; }
    }

    public class ApprDematAccStatus
    {
        public int? Status { get; set; }
        public DateTime? ConfirmDate { get; set; }
    }

    public class ModeOfSeperation
    {
        public int ID { get; set; }
        public string Mode { get; set; }
        public bool Selected { get; set; }
    }
    public class EmployeeDetails
    {
        public string EmpCode { get; set; }
        public int? Grade { get; set; }
        // public string GradeDesc { get; set; }
        public string EmpID { get; set; }
        public string Designation { get; set; }
        public int? Department { get; set; }
        // public string DepartmentName { get; set; }
        // public string DepartmentNumber { get; set; }
        // public string LocationName { get; set; }
        public int? Country { get; set; }
        //  public string CountryName { get; set; }
        public int? Location { get; set; }
        public int? SBU { get; set; }
        //  public string SBUDesc { get; set; }
        public DateTime? DOJ { get; set; }
        public DateTime? DOB { get; set; }
        public string ModeOfSeparation { get; set; }
        public DateTime? DOSeperation { get; set; }
        public int? Status { get; set; }
        // public string StatusDesc { get; set; }
        public string ReasonOfTerminate { get; set; }
        public string PersonnelSubArea { get; set; }

        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public Boolean? MaritalStatus { get; set; }
        public Boolean? Designated { get; set; }
        public Boolean? OnProject { get; set; }
        public Boolean? IsActive { get; set; }
        public int? ResidentialStatus { get; set; }
        // public string ResidentialStatusValue { get; set; }
        public int? BankAccTypeID { get; set; }
        public int? FinancialInstID { get; set; }
        public string PhoneNo { get; set; }
        public string PermanentAddress { get; set; }
        public string CommunicationAddress { get; set; }
        public string PermanentPincode { get; set; }
        public string CommunicationPincode { get; set; }
        public Boolean? CommunicationFlag { get; set; }
        public string EmailId { get; set; }
        public string OfficialEmailId { get; set; }
        public Boolean? InsiderEmp { get; set; }
        public string SpouseName { get; set; }
        public string SpousePAN { get; set; }
        public string SpouseMobileNo { get; set; }
        public string AltMobile { get; set; }
        public string SpouseEmail { get; set; }
        public int? Nationality { get; set; }
        public int? SpouseCountry { get; set; }
        public int? CountryDeputedTo { get; set; }
        public string SpouseForeignAddress { get; set; }
        public string SpouseForeignZipcode { get; set; }
        public string PANno { get; set; }
        public string AadharNo { get; set; }
        public int? DepositoryID { get; set; }
        public string DematAccountType { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string DPIDNo { get; set; }
        public string BackoutterminationNo { get; set; }
        public Boolean? BackoutterminationFlag { get; set; }
        public string ClientID { get; set; }
        public string AccountNo { get; set; }
        public int? Entity { get; set; }
        public string EntityName { get; set; }//(Current Company Name)
        public int? ConfirmationStatus { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? LWD { get; set; }
        // public string NameDPRecord { get; set; }
        // public string Costcenter { get; set; }
        public int? CostCenter { get; set; }
        public string Address { get; set; }
        public List<Nominee> nominees { get; set; }
        public bool? IsMMEmployee { get; set; }
        public bool? IsPinSet { get; set; }

        public class PersonalDetails
        {
        }
    }

    public class GetEmployeeVersion
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpCode { get; set; }
    }
    public class UpdateEmployeeDetails
    {
        public bool? OnlyInsert { get; set; }
        public string EmpCode { get; set; }
        public int? Grade { get; set; }
        //[RegularExpression("^([A-Za-z0-9 .,@:*'!_-((]+)$", ErrorMessage ="Invalid request")]
        public string Designation { get; set; }
        public int? Department { get; set; }
        public int? Location { get; set; }
        public int? Country { get; set; }
        public int? SBU { get; set; }
        public DateTime? DOJ { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? LWD { get; set; }
        public int? ModeOfSeparation { get; set; }
        public DateTime? DOSeperation { get; set; }
        public int? Status { get; set; }
        public string ReasonOfTerminate { get; set; }
        public string PersonnelSubArea { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public Boolean? MaritalStatus { get; set; }
        public Boolean? Designated { get; set; }
        public Boolean? OnProject { get; set; }
        public int? ResidentialStatus { get; set; }
        //public string ResidentialStatusValue { get; set; }  
        public int? BankAccTypeID { get; set; }
        public int? FinancialInstID { get; set; }
        public string PhoneNo { get; set; }
        //[RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string PermanentAddress { get; set; }
        //[RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string CommunicationAddress { get; set; }
        public string PermanentPincode { get; set; }
        public string CommunicationPincode { get; set; }
        public Boolean? CommunicationFlag { get; set; }
        public string EmailID { get; set; }
        public string OfficialEmailID { get; set; }
        public Boolean? InsiderEmp { get; set; }
        public string SpouseName { get; set; }
        public string SpousePAN { get; set; }
        public string SpouseMobileNo { get; set; }
        public string AltMobile { get; set; }
        public string SpouseEmail { get; set; }
        public int? Nationality { get; set; }
        public int? SpouseCountry { get; set; }
        public int? CountryDeputedTo { get; set; }
        public string SpouseForeignAddress { get; set; }
        public string SpouseForeignZipcode { get; set; }
        public string PANno { get; set; }
        public string AadharNo { get; set; }
        //  public int? DepositoryID { get; set; }
        // public string DematAccountType { get; set; }
        //  public string DepositoryParticipantName { get; set; }
        //  public string DPIDNo { get; set; }
        public string BackoutterminationNo { get; set; }
        public Boolean? BackoutterminationFlag { get; set; }
        //  public string ClientID { get; set; }
        //  public string AccountNo { get; set; }
        public int? Entity { get; set; }
        // public string EntityName { get; set; }//(Current Company Name)
        // public int? ConfirmationStatus { get; set; }
        // public DateTime? ConfirmationDate { get; set; }

        //public string NameDPRecord { get; set; }
        // public string Costcenter { get; set; }
        public int? CostCenter { get; set; }
        public string Address { get; set; }
        public List<Nominee> nominees { get; set; }
        public DematAccount dematAcc { get; set; }
        public bool? IsMMEmployee { get; set; }

        public int MOSId { get; set; }

        public int? seprationID { get; set; }
    }

    public class DematAccount
    {
        public int? DepositoryID { get; set; }
        public int? DematID { get; set; }
        
        public string TokenID { get; set; }
        public Boolean? Status { get; set; }
        
        public string DematAccountType { get; set; }
        
        public string DepositoryParticipantName { get; set; }
        
        public string DPIDNo { get; set; }
        
        public string ClientID { get; set; }
        
        public string AccountNo { get; set; }
        public Boolean IsActive { get; set; }
        public int? ConfirmationStatus { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public bool? AccountStatusUpdated { get; set; }
        
        public string LastEntryStatus { get; set; }
       
        public string UploadFile { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
    public class Nominee
    {
        public int? NomineeId { get; set; }
        public string NomineeName { get; set; }
        public Boolean MinorFlag { get; set; }
        
        public string GuardianName { get; set; }
        
        public string GuardianPAN { get; set; }
        
        public string GuardianAadhar { get; set; }
        public int? RelationWithEmployee { get; set; }
        // public string Relation { get; set; }
        public DateTime? NomineeDOB { get; set; }
        // public decimal NomineeAge { get; set; }
        
        public string NomineePAN { get; set; }
        
        public string NomineeMobile { get; set; }
        
        public string NomineeEmail { get; set; }
        public int? NomineeNationality { get; set; }
        
        public string NomineeAccNo { get; set; }
        
        public string NomineeAddress { get; set; }
        public int? NomineeCountry { get; set; }
        public decimal? PercentageOfShare { get; set; }
        
        public string EmployeeID { get; set; }
        
        public string IsPrimary { get; set; }
        public List<NominationGrantList> GrantList { get; set; }
    }

    public class NomineeNew
    {
        public int ID { get; set; }
        public string NomineeName { get; set; }
        public Boolean MinorFlag { get; set; }

        public string GuardianName { get; set; }

        public string GuardianPAN { get; set; }

        public string GuardianAadhar { get; set; }
        public string RelationWithEmployee { get; set; }
        // public string Relation { get; set; }
        public DateTime? NomineeDOB { get; set; }
        public int? NomineeAge { get; set; }

        public string NomineePAN { get; set; }

        public string NomineeMobile { get; set; }

        public string NomineeEmail { get; set; }
        public int? NomineeNationality { get; set; }

        public string NomineeAccNo { get; set; }

        public string NomineeAddress { get; set; }
        public int? NomineeCountry { get; set; }
        public decimal? PercentageOfShare { get; set; }

        public string EmployeeID { get; set; }

        public string IsPrimary { get; set; }
        public List<NominationGrantList> GrantList { get; set; }
    }

    public class NominationLog
    {
        public DateTime? GrantDate { get; set; }
        public string NomineeName { get; set; }
        public string NomineeRelation { get; set; }
        public DateTime? NomineeDOB { get; set; }
        public int? NomineeAge { get; set; }
        public double? PercentageOfShares { get; set; }
        public DateTime? ModifiedOn { get; set; }

        public string Status { get; set; }
    }

    public class EmpPersonalDetails
    {       
        public string EmpCode { get; set; }       
        public bool? MaritalStatus { get; set; }
        public string PermanentAddress { get; set; }      
        public string CommunicationAddress { get; set; }
        public int? PermanentPincode { get; set; }
        public int? CommunicationPincode { get; set; }
        public bool? CommunicationFlag { get; set; }
        public string EmailID { get; set; }      
        public string SpouseName { get; set; }
        public string SpousePAN { get; set; }
        public string SpouseMobileNo { get; set; }
        public string AltMobile { get; set; }
        public string PhoneNo { get; set; }
    }

    public class EmpDematDetails
    {
        public string TokenID { get; set; }
        public bool? isActive { get; set; }
        public bool? Status { get; set; }
        public string AccountNo { get; set; }
        public string ClientID { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public string DPIDNo { get; set; }
        public int? DepositoryID { get; set; }
        public int? ConfirmationStatus { get; set; }
        public string DepositoryParticipantName { get; set; }
        public string UploadFile { get; set; }        
        public int? DematID { get; set; }
        public string  DematAccountType { get; set; }
    }


    public class EmpNomineeDetails
    {
        public int? NomineeId { get; set; }
        public string NomineeName { get; set; }
        public Boolean MinorFlag { get; set; }

        public string GuardianName { get; set; }

        public string GuardianPAN { get; set; }

        public string GuardianAadhar { get; set; }
        public int? RelationWithEmployee { get; set; }
        // public string Relation { get; set; }
        public DateTime? NomineeDOB { get; set; }
        // public decimal NomineeAge { get; set; }

        public string NomineePAN { get; set; }

        public string NomineeMobile { get; set; }

        public string NomineeEmail { get; set; }
        public int? NomineeNationality { get; set; }

        public string NomineeAccNo { get; set; }

        public string NomineeAddress { get; set; }
        public int? NomineeCountry { get; set; }
        public decimal? PercentageOfShare { get; set; }

        public string EmployeeID { get; set; }

        public string IsPrimary { get; set; }
        public List<NominationGrantList> GrantList { get; set; }
    }


}