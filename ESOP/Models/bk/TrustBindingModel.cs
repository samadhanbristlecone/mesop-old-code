using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class TrustBindingModel
    {
        public class GetPending : BaseClass
        {
            public Boolean? Status { get; set; }
            public string TokenID { get; set; }
            public int DematID { get; set; }
            public int ID { get; set; }
            //public string UploadFile { get; set; }
            public DateTime CreatedDate { get; set; }
            public string DematAccountType { get; set; }
            public string AccountNo { get; set; }
            public string ClientID { get; set; }
            public string DepositoryParticipantsName { get; set; }
            public string DPIDNo { get; set; }
            public string Remarks { get; set; }
        }


        public class GetProfile
        {
            public string TokenNo { get; set; }

        }
        public class GetPendingNew : BaseClass
        {
            public Boolean? Status { get; set; }
            public string TokenID { get; set; }
            public int DematID { get; set; }
            public int ID { get; set; }
            //public string UploadFile { get; set; }
            public DateTime CreatedDate { get; set; }
            public string DepositoryAccountType { get; set; }
            public string AccountNo { get; set; }
            public string ClientID { get; set; }
            public string DepositoryParticipantsName { get; set; }
            public string DepositoryName { get; set; }
            public string DPIDNo { get; set; }
            public string Remarks { get; set; }
            public string DematAccountType { get; set; }
        }

        public class GetPen
        {
            public List<GetPendingNew> getPendingNew { get; set; }
            public int Count { get; set; }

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
            public Nullable<int> NoOfOptions { get; set; }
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

        public class GetApproval : BaseClass
        {
            public string TokenID { get; set; }
            public int PageNo { get; set; }
            public string Status { get; set; }
        }


        public class DetDematDetails : BaseClass
        {
            public int DematID { get; set; }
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
            public string DematAccountType { get; set; }
            public string AccountNo { get; set; }
            public string ClientID { get; set; }
            public int? DepositoryID { get; set; }
            public string DepositoryParticipantsName { get; set; }
            public string DPIDNo { get; set; }
            public int ConfirmationStatus { get; set; }
            public DateTime? ConfirmationDate { get; set; }
            public Boolean? Status { get; set; }
            public string TokenID { get; set; }
            public int DematID { get; set; }
            // public int ID { get; set; }
            public string UploadFile { get; set; }
            public string Remarks { get; set; }
            public Boolean IsActive { get; set; }
            public string ISINno { get; set; }
            public int NoOfOptions { get; set; }

        }

    }
}