using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.CaseCategory.Models
{
    public class CaseCategory : EntityBase
    {
        // Id 屬性於 EntityBaseWithTypedId

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(450)]
        public string Name { get; set; }

        public int CsType { get; set; }
        
        public bool IsPublished { get; set; }

        public bool IsDeleted { get; set; }

        public long CreatedById { get; set; }

        public DateTime CreatedOn { get; set; }

        public long LatestUpdatedById { get; set; }

        public DateTime LatestUpdatedOn { get; set; }

        public User CreatedBy { get; set; }

        public User LatestUpdatedBy { get; set; }
    }
}
