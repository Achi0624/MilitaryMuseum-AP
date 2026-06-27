using System.Collections.Generic;
using SimplCommerce.Module.Case.Models;

namespace SimplCommerce.Module.Case.Areas.Case .ViewModels
{
    public class CaseApiForm
    {
        public ReplyForm replyForm { get; set; }

        public List<AttachForm> attachFormList { get; set; } = new List<AttachForm> ();    
    }

    public class ReplyForm
    {
        public long ReplyId { get; set; }

        public int Role { get; set; }

        public string RoleName { get; set; }    

        public string Content { get; set; }

        public DateTime? CreatedOn { get; set; } 
    }

    public class AttachForm
    {
        public long AttachId { get; set; }

        public int Role { get; set; }

        public string RoleName { get; set; }

        public string FileName { get; set; }

        public string FileUrl { get; set; }

    }
    #region Notice
    public class GetEcCustomerNoticeViewModel
    {
        public string ApiToken { get; set; }
        public string CsNo { get; set; }
        public int NoticeType { get; set; }
        public long ReplyId { get; set; }
    }
    public class GetEcCustomerServiceReplyViewModel
    {
        //public string ApiToken { get; set; }
        public string CsNo { get; set; }
        public int NoticeType { get; set; }
        public DateTime NoticeTime { get; set; }
        public string Content { get; set; }
    }

    public class ResponeEcCustomerServiceReplyViewModel
    {  
        public int ResponseCode { get; set; }
        public string ResponseMsg { get; set; }
    }
    #endregion
}
