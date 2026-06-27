using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class ECSaleableQuantity : EntityBase
    {

        public long ProductId { get; set; }

        public long? ParentProductId { get; set; }

        public int SaleableQuantity { get; set; }

        public string BarCode { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }
}
