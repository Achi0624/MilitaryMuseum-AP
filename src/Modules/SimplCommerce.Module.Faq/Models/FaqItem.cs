using System.ComponentModel.DataAnnotations;
using System;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Faq.Models
{
    public class FaqItem : EntityBase
    {
        private bool isDeleted;

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(450)]
        public string Name { get; set; }

        public string Content { get; set; }

        public long CategoryId { get; set; }

        public FaqCategory Category { get; set; }

        public bool IsPublished { get; set; }

        public DateTime? PublishedOn { get; set; }

        public bool IsDeleted
        {
            get
            {
                return isDeleted;
            }

            set
            {
                isDeleted = value;
                if (value)
                {
                    IsPublished = false;
                }
            }
        }


        public long? CreatedById { get; set; }

        public User CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public User LatestUpdatedBy { get; set; }

        public int Sort { get; set; }
    }
    
}
