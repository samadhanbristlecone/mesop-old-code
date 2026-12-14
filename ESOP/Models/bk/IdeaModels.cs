using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IPOINTS.Models
{
    public class IdeaModels
    {


        public class GetIdeasReq
        {
            public string EmpTokenNo { get; set; }

        }
        public class RejectIdea
        {//IdeaId,EmpId,reason - if reject, Status, TLID
            public string EmpID { get; set; }
            public int? IdeaID { get; set; }
            public string Reason { get; set; }
            public string Status { get; set; }
            public int? TLID { get; set; }
        }
        public class GetLoginCred
        {
            public string MobileNo { get; set; }
            public string OTP { get; set; }
        }

        public class IdeasData
        {

            public string IdeaDescription { get; set; }
        }
        public class LoginData
        {
            public string TokenNo { get; set; }
            public string Role { get; set; }
            public int RoleID { get; set; }
        }
        public class LoginData1
        {
            public string TL { get; set; }
            public string TLID { get; set; }
        }
        public class LoginModel
        {
            public LoginData loginData { get; set; }
            public LoginData1 loginData1 { get; set; }
        }

        public class IdeaReq
        {
            public string IdeaDescription { get; set; }
            public string StatusID { get; set; }
            public string EmpTokenNo { get; set; }
            //public string CreatedBy { get; set; }
            public string DocumentsPath { get; set; }
            public string IMG { get; set; }
            public string Approver { get; set; }
            public long? ModifyIdeaId { get; set; }
            
            //public long? ideaId { get; set; }

            public int? CategoryId { get; set; }

            public string Column1 { get; set; }

            public string Column2 { get; set; }

            public string Column3 { get; set; }

            public string Column4 { get; set; }
                                 
        }


        public class ListResponse
        {
            public int ID { get; set; }
            public object ResponseData { get; set; }
            public string Message { get; set; }
            
        }

        public class InsertDocumentsModel
        {
            public int? IdeaID { get; set; }
            public string DocumentsPath { get; set; }

        }

        public class GetEmpProfileReq
        {
            public string EmpID { get; set; }

        }

        public class EmployeeProfileData
        {
            public string EmpID { get; set; }
            public string DepartmentID { get; set; }
            public string MobileNo { get; set; }
            public string EmailId { get; set; }
            public int TeamID { get; set; }
            public string EmployeeName { get; set; }
            public string PlantName { get; set; }
            public string TeamLeader { get; set; }

        }


       /* public class GetIdeasStatusReq
        {
            public string EmpID { get; set; }
            public string StatusID { get; set; }
        }
        */

        public class GetIdeasRequ
        {
            public string StatusID { get; set; }
            public string EmpTokenNo { get; set; }

        }



        public class GetIdeas
        {
            public int? IdeaID { get; set; }
            public string IdeaDescription { get; set; }
            public string StatusID { get; set; }
            public string EmpTokenNo { get; set; }
            public int? TeamID { get; set; }
            public int? PillarsID { get; set; }
            public int? CategoryID { get; set; }

        }
        
        public class GetIdeasList
        {
            public DateTime? Date { get; set; }
            public string EmpName { get; set; }
            public string PlantName { get; set; }
            public string Departmentname { get; set; }
            public string CategoryName { get; set; }
            public string Status { get; set; }
            public string IdeaDescription { get; set; } 
            public Int64? IdeaID { get; set; }
            public string EmpID { get; set; }
            public string IdeaType { get; set; }
        }


        public class GetAllTeamMemberReq
        {
        //    public int TeamID { get; set; }
            public int?  TeamID { get; set; }
            public int? EmpID { get; set; }
        }

        public class GetAllTeamMember
        {

            //public string EmpID { get; set; }
            //public string Designation { get; set; }
            //public string MobileNo { get; set; }
            //public string EmailId { get; set; }
            //public int TeamID { get; set; }
            //public string Department { get; set; }
            //public string ProfilePicture { get; set; }
            public string EmpID { get; set; }
            public int? TeamID { get; set; }
            public string Designation { get; set; }
            public string MobileNo { get; set; }
            public string EmailId { get; set; }
            public int? DepartmentID { get; set; }

            public int? PlantID { get; set; }
            public string PlantName { get; set; }
            public string TeamName { get; set; }
            public string EmpName { get; set; }




        }

        public class GetWorkerDashboardCountReq
        {
            public string EmpTokenNo { get; set; }             
        }

        public class GetWorkerDashboardCount
        {
            //public string Status { get; set; }
            //public int TotalCount { get; set; }

            public int Submited { get; set; }
            public int Approved { get; set; }
            public int Rejected { get; set; }
        }

        public class InsertPage
        {
            public int TLID { get; set;  }
            public int PageNo { get; set; }

        }

        public class InsertTeam
        {
            public string TeamName { get; set; }
            public int CreatedBy { get; set; }

        }

        public class UpdateCategories
        {
            public long? ideaId { get; set; }

            public int? CategoryId { get; set; }

            public string Column1 { get; set; }

            public string Column2 { get; set; }

            public string Column3 { get; set; }

            public string Column4 { get; set; }
        }

        public class UpdateIdeaReq
        {
            public string EmpId { get; set; }
            public string Flag { get; set; }
            public string StatusID { get; set; }
            public string IdeaDescription { get; set; }
            public List<IdeaListID> IdeaId { get; set; }
            public string DocumentsPath { get; set; }
            public string ExtValidatorId { get; set; }
            public string RejectRemark { get; set; }
        }




        public class IdeaListID
        {
            public int? IdeaID { get; set; }
        }

        public class GetIdeasStatusReq
        {
            public string EmpID { get; set; }
            public string StatusID { get; set; }

            public long PageNo { get; set; }

            public DateTime? FromDate { get; set; }

            public DateTime? Todate { get; set; }

            public int CategoryID { get; set; }

            public string CategoryName { get; set; }

            public string Descript { get; set; }

            public string DashboardCount { get; set; }




        }

        public class GetIdeasByStatus
        {
            public long? IdeaID { get; set; }
            public string IdeaDescription { get; set; }
            public string StatusID { get; set; }
            public string EmpTokenNo { get; set; }

            public string empname { get; set; }

            public string PlantName { get; set; }

            public string DepartmentName { get; set; }

            public DateTime? CreatedOn { get; set; }

            public string DocumentPath { get; set; }

            public int? CategoryID { get; set; }

            public string CategoryName { get; set; }


            public int TotalCount { get; set; }

            //public int TeamID { get; set; }
            //public int PillarsID { get; set; }
            //public int CategoryID { get; set; }
            //public string TeamName { get; set; }



        }

        public class GetCategory
        {
            public int CategoryID { get; set; }

            public string CategoryName { get; set; }
        }

        public class GetValidator
        {
            public string EmpID { get; set; }

            public string EmpName { get; set; }
        }

        

        public class GetIntValidator
        {
            public string IntValidatorName { get; set; }
        }

        public class GetDocReq
        {
            public int? IdeaID { get; set; }

        }

        public class GetDocRsp
        {
            public long ID { get; set; }

            public string DocumentPath { get; set; }

        }

        public class RemoveDocuments
        {
            public int ID { get; set; }
        }


    }
}