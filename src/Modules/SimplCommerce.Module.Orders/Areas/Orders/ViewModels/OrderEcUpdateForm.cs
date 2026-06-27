using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class OrderEcUpdateForm
    {
        public long ProductId { get; set; }

        public int SaleableQuantity { get; set; }
    }

    public class OrderEcPreUpdateForm
    {
        public long ProductId { get; set; }

        public int SaleableQuantity { get; set; }

        public DateTime PreOrderShippingDate { get; set; }
    }
}
