using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimplCommerce.Module.CaseList.Areas.CaseList.ViewModels
{
    public class CaseReplyFrom 
    {
        public long? Id { get; set; }

        public long CS_CId { get; set; }

        public int Role { get; set; }

        public string Content { get; set; }

        public long CreatedById { get; set; }

        public DateTime CreatedOn { get; set; }

        public User CreatedBy { get; set; }

        //一筆 CS_CaseReply 又對應多筆 CS_CaseAttachFile
        [NotMapped]
        public IList<IFormFile> AttachFiles { get; protected set; } = new List<IFormFile>();

        //public CaseItem CaseItem { get; protected set; } = new CaseItem();
    }
}
