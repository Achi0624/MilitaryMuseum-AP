using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class ProductPrice : EntityBase
    {
        public long ProductId { get; set; }

        public Product Product { get; set; }

        public decimal OriginalPrice { get; set; }
        
        public decimal SalePrice { get; set; }

        public decimal? SpecialPrice { get; set; }
        public bool IsPublished { get; set; }

        public DateTime EffectiveDate { get; set; }
    }
}
