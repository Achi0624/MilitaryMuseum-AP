using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class MeasureCheckForm
    {
        public long OrderId { get; set; }

        public int MeasurementsDataConfirmStatus { get; set; }
    }
}
