using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class QueryECSaleableQuantityMovmentForm
    {
        public string ProductName { get; set; }

        public string Barcode { get; set; }

        public string MovmentNo { get; set; }

        public string OrderNo { get; set; }

        public bool? QuantityAdjustment { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int CurrentPage { get; set; }
    }

}
