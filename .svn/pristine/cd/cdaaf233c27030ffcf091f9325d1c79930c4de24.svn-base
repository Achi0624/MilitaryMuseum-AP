using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class UserRemark : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long UserId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Content { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public string Type { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime CreatedOn { get; set; }

        public long? CreatedById { get; set; }

        public User? CreatedBy { get; set; }

    }
}
