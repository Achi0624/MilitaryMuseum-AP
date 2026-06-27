using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Case.Models
{
    public class CaseAttachFile : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long CS_CRId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int Role { get; set; }

        public string FileName { get; set; }

        public string? FilePath { get; set; }

        public long? CreatedById { get; set; }

        public DateTime CreatedOn { get; set; }

        public User? CreatedBy { get; set; }
    }
}
