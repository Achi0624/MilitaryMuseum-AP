using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseReplyApiForm
    {
        public string ApiToken { get; set; }

        public long CaseItemId { get; set; }

        public string Content { get; set; }

        [NotMapped]
        public IList<IFormFile> AttachFiles { get; protected set; } = new List<IFormFile>();
    }
}
