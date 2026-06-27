using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class Category : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(450)]
        public string Name { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(450)]
        public string Slug { get; set; }

        [StringLength(450)]
        public string MetaTitle { get; set; }

        [StringLength(450)]
        public string MetaKeywords { get; set; }

        public string MetaDescription { get; set; }

        public string Description { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsPublished { get; set; }

        public bool IncludeInMenu { get; set; }

        public bool IsDeleted { get; set; }

        public long? ParentId { get; set; }

        public Category Parent { get; set; }

        public IList<Category> Children { get; protected set; } = new List<Category>();

        public Media ThumbnailImage { get; set; }

        [StringLength(32)]
        public string ErpCategoryNo { get; set; }
        [StringLength(32)]
        public string ParentErpCategoryNo { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public bool IsMilitary { get; set; }

        public long? CreatedById { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long? LastUpdatedById { get; set; }

        public DateTime? LastUpdatedOn { get; set; }

        public User CreatedBy { get; set; }

        public User LastUpdatedBy { get; set; }

        [StringLength(32)]
        public string ErpCode { get; set; }

    }
}
