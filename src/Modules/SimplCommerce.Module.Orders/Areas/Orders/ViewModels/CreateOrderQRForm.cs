using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class CreateOrderQRForm
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }
    }
}
