using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Infrastructure.Models;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Case.Models
{
    public class CaseReply : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long CS_CId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int Role { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Content { get; set; }

        public long? CreatedById { get; set; }

        public DateTime CreatedOn { get; set; }

        public User? CreatedBy { get; set; }
    }
}
