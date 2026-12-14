using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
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
        // public string EntityName { get; set; }//(Current Company Name)
        public int? ConfirmationStatus { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? LWD { get; set; }
        // public string NameDPRecord { get; set; }
        // public string Costcenter { get; set; }
        public int? CostCenter { get; set; }
        public string Address { get; set; }
        public List<Nominee> nominees { get; set; }
    }

    public class GetEmployeeVersion
    {
        public string EmpCode { get; set; }
    }
    public class UpdateEmployeeDetails
    {
        public bool? OnlyInsert { get; set; }
        public string EmpCode { get; set; }
        public int? Grade { get; set; }
        public string Designation { get; set; }
        public int? Department { get; set; }
        public int? Location { get; set; }
        public int? Country { get; set; }
        public int? SBU { get; set; }
        public DateTime? DOJ { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? LWD { get; set; }
        public string ModeOfSeparation { get; set; }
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
        public string PermanentAddress { get; set; }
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
        public bool IsMMEmployee { get; set; }

        public int MOSId { get; set; }

        public int? seprationID { get; set; }
    }

    public class DematAccount
    {
        public int? DepositoryID { get; set; }
        public int? DematID { get; set; }
        public string TokenID { get; set; }
        public Boolean Status { get; set; }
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
    }
    public class Nominee
    {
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
    }


}