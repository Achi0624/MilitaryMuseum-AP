using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.ShoppingCart.Models
{
    public class Cart : EntityBase
    {
        public Cart()
        {
            CreatedOn = DateTimeOffset.Now;
            LatestUpdatedOn = DateTimeOffset.Now;
            IsActive = true;
        }

        public long CustomerId { get; set; }

        public User Customer { get; set; }

        public long CreatedById { get; set; }

        public User CreatedBy { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public DateTimeOffset LatestUpdatedOn { get; set; }

        public bool IsActive { get; set; }

        public bool? LockedOnCheckout { get; set; }

        [StringLength(450)]
        public string CouponCode { get; set; } = string.Empty;

        [StringLength(450)]
        public string CouponRuleName { get; set; } = string.Empty;

        public int ShippingMethod { get; set; }

        public bool? IsProductPriceIncludeTax { get; set; }

        public decimal? ShippingAmount { get; set; }

        public decimal? TaxAmount { get; set; }

        public IList<CartItem> Items { get; set; } = new List<CartItem>();

        /// <summary>
        /// Json serialized of shipping form
        /// </summary>
        public string ShippingData { get; set; } = string.Empty;

        [StringLength(1000)]
        public string OrderNote { get; set; } = string.Empty;

        public int OrderType { get; set; }
    }
}
