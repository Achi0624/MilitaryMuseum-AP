using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class OrderQueryListForm
    {
        public string ApiToken { get; set; }

        public string OrderStatus { get; set; }

        public DateTime? OrderTime { get; set; }

        public string ProductOrOrder { get; set; }

        public bool isDefault { get; set; }
    }
}
