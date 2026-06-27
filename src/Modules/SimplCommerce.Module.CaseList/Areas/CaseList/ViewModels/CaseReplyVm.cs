using System.Collections.Generic;
using SimplCommerce.Module.CaseList.Models;

namespace SimplCommerce.Module.CaseList.Areas.CaseList.ViewModels
{
    public class CaseReplyVm
    {
        public CaseReply reply { get; set; }
        
        public List<attachFileVm> attachList { get; set; } = new List<attachFileVm>();
    }

    public class attachFileVm
    {
        public CaseAttachFile attach { get; set; }

        public string fileUrl { get; set; }
    }
}
