using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseForm
    {
        public string ApiToken { get; set; }

        public string? CustomerName { get; set; }
        
        public string? Sex { get;set; }

        public string? Identity { get;set; }

        public string? CellPhone { get; set; }


        public string CS_CCId { get; set; }

        public string? Email { get; set; }

        public string? County { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Content { get; set; }

        public string SessId { get; set; }

        public string CheckCode { get; set; }

        public string RelatedOrderNo { get; set; }

        //一筆 CS_CaseReply 又對應多筆 CS_CaseAttachFile
        [NotMapped]
        public IList<IFormFile> AttachFiles { get; protected set; } = new List<IFormFile>();

    }

    public class CaseToken
    {
        public string ApiToken { get; set; }

        public string CaseItemId { get; set; }
    }
}
