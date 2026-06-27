using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class MenuProductCombination : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long MenuId { get; set; }

        public Catalog_Menu Menu { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public long ProductId { get; set; }

        public Product Product { get; set; }

        public int Sort { get; set; }

        public long? CreatedById { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }
}
