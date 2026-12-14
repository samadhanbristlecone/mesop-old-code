using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class TrustBindingModel
    {

        public class VestingReq
        {
            public int LotId { get; set; }
            public int? PageNo { get; set; }

        }

        public class VestingDetails
        {
            public string EmpID { get; set; }
            public string Name { get; set; }
            public string CommunicationAddress { get; set; }
            public string ITPAN { get; set; }
            public Int64 ExerciseOptions { get; set; }
            public Decimal Consideration { get; set; }
            //public DateTime VestingDate { get; set; }
            public Decimal ExercisePrice { get; set; }
            public DateTime ApprovedDate { get; set; }
            public int Schemeid { get; set; }
            public DateTime Grantdate { get; set; }
            public int SchemevestingID { get; set; }
            public int ID { get; set; }
            public string ResidentialStatus { get; set; }
            public string LotNo { get; set; }
            public string EntityName { get; set; }
            public string MobileNumber { get; set; }
            public string EmailAddress { get; set; }

            public int GrantLedger1 { get; set; }
            public int GrantLedger2 { get; set; }
            public int GrantLedger3 { get; set; }
            public int GrantLedger4 { get; set; }
            public int GrantLedger5 { get; set; }
            


            //public Dictionary<string, object> VestingDates { get; set; }

            //public DateTime  GrantDate { get; set; }
            //public string LotName { get; set; }
            //public int SchemeID { get; set; }

        }


        public class PendingPaymentExercisesRequest
        {
            public int? PageNo { get; set; }
            public string Search { get; set; }

        }

        public class EmpEmailExerciseDetails
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public int? Options { get; set; }
            public string Token { get; set; }
            public DateTime ExerciseDate { get; set; }
        }

        public class CancelPendingPaymentExercisesRequest
        {
            public string Token { get; set; }
            public List<string> ExerciseNumbers { get; set; }
        }

        public class MoveExercisesToLotRequest
        {
            public string Token { get; set; }
            public int LotId { get; set; }
            public List<string> ExerciseNumbers { get; set; }
        }

        public class PendingPaymentExercises
        {
            public int? TotalRows { get; set; }
            public string Name { get; set; }
            public string Token { get; set; }
            public string ExerciseNumber { get; set; }
            public DateTime ExerciseDate { get; set; }
            public int ExerciseOptions { get; set; }
            public int DaysPast { get; set; }
            public string Status { get; set; }

        }

        public class LotAllotedExercises
        {
            public int? TotalRows { get; set; }
            public string Name { get; set; }
            public string Token { get; set; }
            public string ExerciseNumber { get; set; }
            public DateTime ExerciseDate { get; set; }
            public int ExerciseOptions { get; set; }
            public int DaysPast { get; set; }
            public string Status { get; set; }
            public string Lot { get; set; }

        }

        public class OpenLot
        {
            public int LotId { get; set; }
            public string LotName { get; set; }
        }

        public class PaymentDoneExercises
        {
            public int? TotalRows { get; set; }
            public string Name { get; set; }
            public string Token { get; set; }
            public string ExerciseNumber { get; set; }
            public DateTime ExerciseDate { get; set; }
            public int ExerciseOptions { get; set; }
            public int DaysPast { get; set; }
            public string Status { get; set; }
            public bool BankDetailsIncomplete { get; set; }

        }
        public class ReversedPaymentExercises
        {
            public int? TotalRows { get; set; }
            public string Name { get; set; }
            public string Token { get; set; }
            public string ExerciseNumber { get; set; }
            public DateTime ExerciseDate { get; set; }
            public int ExerciseOptions { get; set; }
            public string Status { get; set; }
            public DateTime ReversedDate { get; set; }

        }
        public class GetPending : BaseClass
        {
            public Boolean? Status { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenID { get; set; }
            public int DematID { get; set; }
            public int ID { get; set; }
            //public string UploadFile { get; set; }
            public DateTime CreatedDate { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string DematAccountType { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string AccountNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string ClientID { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string DepositoryParticipantsName { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string DPIDNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string Remarks { get; set; }
        }


        public class GetProfile
        {
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenNo { get; set; }

        }
        public class GetPendingNew : BaseClass
        {
            public Boolean? Status { get; set; }
            public string TokenID { get; set; }
            public int DematID { get; set; }
            public int ID { get; set; }
            //public string UploadFile { get; set; }
            //public DateTime CreatedDate { get; set; }
            public DateTime? CreatedDate { get; set; }
            public string DepositoryAccountType { get; set; }
            public string AccountNo { get; set; }
            public string ClientID { get; set; }
            public string DepositoryParticipantsName { get; set; }
            public string DepositoryName { get; set; }
            public string DPIDNo { get; set; }
            public string Remarks { get; set; }
            public string DematAccountType { get; set; }
            public string CMLDocDate { get; set; }
            public string UserName { get; set; }
            public string FirstHolderName { get; set; }
            public string FirstHolderPAN { get; set; }
            public string SecondHolderName { get; set; }
            public string SecondHolderPAN { get; set; }
            public string ThirdHolderName { get; set; }
            public string ThirdHolderPAN { get; set; }
            public string ConfirmationStatus { get; set; }
            public string CMLDoc { get; set; }
            public string DematAccountID { get; set; }
            public DateTime? DematCreatedDate { get; set; }
            public int? TotalRows { get; set; }
            public DateTime? ModifiedDate { get; set; }

        }

        public class GetPen
        {
            public List<GetPendingNew> getPendingNew { get; set; }
            public int Count { get; set; }
            public string Message { get; set; }

        }
        public class GetPendingResponse
        {
            public Boolean? Status { get; set; }
            public string TokenID { get; set; }
            public int DematID { get; set; }
            public string Message { get; set; }
        }

        public class GetProfileResponse
        {
            public List<TrustProfile> trustProfiles { get; set; }
            public List<Trustee> trustees { get; set; }
            public List<Contacts> contacts { get; set; }
            public List<Signatory> signatories { get; set; }
            public List<Demat> demats { get; set; }
            public List<Client> clients { get; set; }
            public List<Entity> entities { get; set; }
        }
        public class Entity
        {
            public string EntityShortName { get; set; }
            public string BankName { get; set; }
            public string BankBranch { get; set; }
            public string BankAccountNo { get; set; }
            public string IFSC { get; set; }
            public string ISIN { get; set; }
            public string SecurityType { get; set; }
            public string SecurityName { get; set; }
            public string CorporateActionTypeBonusRatio { get; set; }
            public DateTime? CorporateActionTypeBonusDate { get; set; }
            public string CorporateActionTypeSplitRatio { get; set; }
            public DateTime? CorporateActionTypeSplitDate { get; set; }
        }
        public class TrustProfile
        {
            public string TrustName { get; set; }
            public DateTime DateOfIncorporation { get; set; }
            public string PAN { get; set; }
            public string TAN { get; set; }
            public string RegisteredAddress { get; set; }
            public string CorrespondenceAddress { get; set; }
            public string BankName { get; set; }
            public string BankBranch { get; set; }
            public string BankAcType { get; set; }
            public string BankAcNo { get; set; }
            public string BankMICRCode { get; set; }
            public string BankIFSCCode { get; set; }
            public string SWIFTCode { get; set; }
            public string BankModeOfOperation { get; set; }
            public string RegisteredPinCode { get; set; }
            public string CorrespondenceAddressPinCode { get; set; }
            //Demat-First Holding Name
            //Demat-Mode of operation
            //Depository Name
            //Depository Participant (DP) Name
            //Depository Participant (DP) ID
            //Client/BO ID-1
            //Client/BO ID-2
            //Client/BO ID-3
            //Client/BO ID-4
            //Client/BO ID-1-Shares Op.Balance On 16-Oct-2019
            //Client/BO ID-2-Shares Op.Balance On 16-Oct-2019
            //Client/BO ID-3-Shares Op.Balance On 16-Oct-2019
            //Client/BO ID-4-Shares Op.Balance On 16-Oct-2019

        }
        public class Trustee
        {
            public string TrusteeName { get; set; }

        }
        public class Signatory
        {
            public string SignatoryName { get; set; }
        }

        public class Demat
        {
            public string DepositoryName { get; set; }
            public string DepositoryParticipantsName { get; set; }
            public string DPIDNo { get; set; }
            public string DematModeOfOperation { get; set; }

        }

        public class Client
        {
            public string ClientID { get; set; }
            public Nullable<long> NoOfOptions { get; set; }
            public Nullable<DateTime> CreatedDate { get; set; }
        }
        public class Contacts
        {
            public string ContactPerson1Name { get; set; }
            public string CP1Email { get; set; }
            public string CP1Phone { get; set; }
            public string ContactPerson2Name { get; set; }
            public string CP2Email { get; set; }
            public string CP2Phone { get; set; }
        }

        public class StaticFMV
        {
            public decimal FMV { get; set; }
        }

        public class GetApproval : BaseClass
        {
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenID { get; set; }
            //public int PageNo { get; set; }
            public int? PageNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string Status { get; set; }
            public string Search { get; set; }
            public int? BenStatus { get; set; }
        }


        public class DetDematDetails : BaseClass
        {
            public int DematID { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenID { get; set; }
        }
        public class GetApprove : BaseClass
        {

        }

        public class GetResponse
        {
            public string Message { get; set; }

        }

        public class GetDemat
        {
            public string DematAccountType { get; set; }
            public string AccountNo { get; set; }
            public string UploadFile { get; set; }
            public string Remarks { get; set; }
            public string ClientID { get; set; }
            public int? DepositoryID { get; set; }
            public string DepositoryParticipantsName { get; set; }
            public int? DepositoryParticipantsNameId { get; set; }
            public string DPIDNo { get; set; }
            public int? ConfirmationStatus { get; set; }
            public DateTime? ConfirmationDate { get; set; }
            public Boolean? Status { get; set; }
            public string TokenID { get; set; }
            public int? DematID { get; set; }
            public int? ID { get; set; }
            public Boolean IsActive { get; set; }
            public DateTime? CreatedDate { get; set; }
            public string DepositoryName { get; set; }
            public string ISINno { get; set; }
            public int? NoOfOptions { get; set; }
        }

        public class GetDematIn : BaseClass
        {
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string DematAccountType { get; set; }

            public string AccountNo { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string ClientID { get; set; }
            public int? DepositoryID { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public int? DepositoryParticipantsName { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string DPIDNo { get; set; }
            public int ConfirmationStatus { get; set; }
            public DateTime? ConfirmationDate { get; set; }
            public Boolean? Status { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string TokenID { get; set; }
            public int? DematID { get; set; }
            // public int ID { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string UploadFile { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string Remarks { get; set; }
            public Boolean? IsActive { get; set; }
            [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$", ErrorMessage = "Invalid request")]
            public string ISINno { get; set; }
            public int? NoOfOptions { get; set; }

        }

        // [start]

        public class VestingDetailsDet
        {
            public string Empid { get; set; }
            public string Name { get; set; }
            public string CommunicationAddress { get; set; }
            public string ITPAN { get; set; }
            public decimal? Consideration { get; set; }
            public decimal? ExercisePrice { get; set; }
            public DateTime? DateOfCredit { get; set; }
            public int SchemeID { get; set; }
            public int Total { get; set; }
            public int NoOfSharesExercised { get; set; } 
            public int? GrantLedger1 { get; set; }
            public int? GrantLedger2 { get; set; }
            public int? GrantLedger3 { get; set; }
            public int? GrantLedger4 { get; set; }
            public int? GrantLedger5 { get; set; }

           // public List<VestingDetailsDet> Data { get; set; }

        }

        public class Scheme
        {
            public int? SchemeId { get; set; }
            public List<string> VestingDates { get; set; }
            public List<VestingDetailsDet> Data { get; set; }
            public Sum Sum { get; set; }
            public Sum TotalSum { get; set; }

            //public List<Scheme2> Data { get; set; }
            //public List<Scheme3> Sum { get; set; }
            //public List<Scheme4> TotalSum { get; set; }
        }

        //public class Scheme2
        //{
        //    public List<VestingDetailsDet> DataSchemeVise { get; set; }
        //}
        //public class Scheme3
        //{
        //    public List<Sum> SumOfValues { get; set; }
        //}
        //public class Scheme4
        //{
        //    public List<Sum> TotalSumOfValues { get; set; }
        //}


        public class Sum
        {
            public decimal? Consideration { get; set; }
            public int Total { get; set; }
            public int NoOfSharesExercised { get; set; }
            public int? GrantLedger1 { get; set; }
            public int? GrantLedger2 { get; set; }
            public int? GrantLedger3 { get; set; }
            public int? GrantLedger4 { get; set; }
            public int? GrantLedger5 { get; set; }
        }

        //[end]

    }
}