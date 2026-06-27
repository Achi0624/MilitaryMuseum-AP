using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class OrderScoreForm
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }

        public int OrderScore { get; set; }

        public string Reason { get; set; }
    }
}
