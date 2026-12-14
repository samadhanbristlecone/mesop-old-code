using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class InboxList
    {
        public int RootMessageID { get; set; }
        public string EmpName { get; set; }
        public string Message { get; set; }
        public string EmpID { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<Message> lstConversation { get; internal set; }
    }

    public class ComposeMail : BaseClass
    {
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string message { get; set; }
        // public string subject { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string senderID { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string receiverID { get; set; }
        // public string[] receiverID { get; set; }
        public int rootmsgID { get; set; }
        //public int parentID { get; set; }      

    }
    public class Inbox : BaseClass
    {
        [Required]
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpID { get; set; }
        public int PageNo { get; set; }
    }
    public class ChatModel : BaseClass
    {
        [Required]
        public string Empcode { get; set; }
        public string receiverID { get; set; }
        public int rootmsgID { get; set; }
        public int PageNo { get; set; }
    }
    public partial class GetEmployeeChat : BaseClass
    {
        public int EId { get; set; }
        //public string Name { get; set; }
        //public string EmpCode { get; set; }
        //public string Designation { get; set; }
        public int PageNo { get; set; }
        public bool RecentChat { get; set; }
    }

    public partial class EmployeeRecentChats
    {
        public int EId { get; set; }
        public string Name { get; set; }
        public string EmpCode { get; set; }
        public string Designation { get; set; }
        public string profilepicture { get; set; }
        public string Message { get; set; }
        public string SenderEmpCode { get; set; }
        public DateTime Timestamp { get; set; }

    }

    public partial class ChatMessage
    {
        
    }

    public partial class GetEmployee : BaseClass
    {
        public int EId { get; set; }
        //public string Name { get; set; }
        //public string EmpCode { get; set; }
        //public string Designation { get; set; }
        public int PageNo { get; set; }
    }


    public partial class GetAllEmployees
    {
        public int EId { get; set; }
        public string Name { get; set; }
        public string EmpCode { get; set; }
        public string Designation { get; set; }
        public string profilepicture { get; set; }

    }
    public partial class SearchEmployee
    {
        public int EId { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Name { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string EmpCode { get; set; }
        public int PageNo { get; set; }
        public int ErrorCode { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string ErrorMessage { get; set; }
    }

    public class Chats
    {
        public int MsgId { get; set; }
        public string EmpName { get; set; }
        public string ReceiverID { get; set; }
        public DateTime SentDate { get; set; }
        public string EmpId { get; set; }     
        public string Message { get; set; }
        
  
    }

    public class ChatQuery
    {
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string Empcode { get; set; }
        [RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$",ErrorMessage ="Invalid request")]
        public string receiverID { get; set; }
        public int? lastMsgId { get; set; }
        public int msgCount { get; set; }
		
    }
    
  
    }
    
       

