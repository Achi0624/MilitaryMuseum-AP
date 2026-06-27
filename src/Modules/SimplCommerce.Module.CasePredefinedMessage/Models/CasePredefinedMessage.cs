using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.CasePredefinedMessage.Models
{
    public class CasePredefinedMessage : EntityBase
    {
        public CasePredefinedMessage()
        {
            CreatedOn = DateTime.Now;
            LatestUpdatedOn = DateTime.Now;
        }
        public long CategoryId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(450)]
        public string Content { get; set; }

        public bool IsDeleted { get; set; }

        public long? CreatedById { get; set; }
        public DateTime CreatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }
        public DateTime LatestUpdatedOn { get; set; }

        public User CreatedBy { get; set; }
        public User LatestUpdatedBy { get; set; }
    }
}
