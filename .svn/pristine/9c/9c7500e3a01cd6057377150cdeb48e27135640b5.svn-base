using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;


namespace SimplCommerce.Module.Faq.Models
{
    public class FaqCategory : EntityBase
    {
        private bool isDeleted;
        
        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(450)]
        public string Name { get; set; }

        [StringLength(450)]
        public string? MetaTitle { get; set; }

        [StringLength(450)]
        public string? MetaKeywords { get; set; }

        public string? MetaDescription { get; set; }

        public bool IsPublished { get; set; }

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

        public int Sort { get; set; }

        public long? CreatedById { get; set; }

        public User CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public User LatestUpdatedBy { get; set; }

    }
}
