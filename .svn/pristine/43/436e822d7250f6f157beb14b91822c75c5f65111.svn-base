using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class ShippingFee : EntityBase
    {
        public long Id { get; set; }

        public int TransactionType { get; set; }

        public int ShippingMethod { get; set; }

        public int ShippingFeeArea { get; set; }

        public decimal TotalProductAmountStart { get; set; }

        public decimal TotalProductAmountEnd { get; set; }

        public decimal ShippingFeeOriginalPrice { get; set; }

        public string? Remark { get; set; }

        public long? CreatedById { get; set; }

        public DateTimeOffset? CreatedOn { get; set; }

        public DateTimeOffset? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }
    }
}
