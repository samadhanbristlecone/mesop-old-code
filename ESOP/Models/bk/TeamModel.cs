using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IPOINTS.Models
{
    public class TeamModel
    {
        public class GetTeamDashboardCountReq
        {
            public string EmpTokenNo { get; set; }
        }
        public class GetTeamDashboardCountResp
        {
            //public string Status { get; set; }
            //public int TotalCount { get; set; }

            public int NewRequest { get; set; }

            public int Pending { get; set; }
            public int Approved { get; set; }
            public int Rejected { get; set; }


        }
        public class GetLeaderBoardResp
        {
            public string TeamName { get; set; }
            public string IdeaDescription { get; set; }
            public string CategoryName { get; set; }
            public int TeamID { get; set; }
        }
        public class ListResponse
        {
            public int ID { get; set; }
            public object ResponseData { get; set; }
            public string Message { get; set; }

        }
        public class GetTeamleadIdeasReq
        {
            public string EmpTokenNo { get; set; }
        }
        public class GetTeamleadIdeasResp
        {
            public int? IdeaID { get; set; }
            public string IdeaDescription { get; set; }
            public string StatusID { get; set; }
            public string EmpTokenNo { get; set; }
            public int TeamID { get; set; }           
            public string TeamName { get; set; }
        }
    }
}