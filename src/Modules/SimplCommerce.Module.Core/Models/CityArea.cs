using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class CityArea : EntityBase
    {
        public long Parent { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public string Value { get; set; }

        public int ShippingFeeArea { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
