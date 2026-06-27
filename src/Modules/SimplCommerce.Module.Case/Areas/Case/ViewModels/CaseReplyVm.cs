using System.Collections.Generic;
using SimplCommerce.Module.Case.Models;

namespace SimplCommerce.Module.Case.Areas.Case .ViewModels
{
    public class CaseReplyVm
    {
        public Core.Models.CaseReply reply { get; set; }
        
        public List<attachFileVm> attachList { get; set; } = new List<attachFileVm>();
    }

    public class attachFileVm
    {
        public CaseAttachFile attach { get; set; }

        public string fileUrl { get; set; }
    }
}
