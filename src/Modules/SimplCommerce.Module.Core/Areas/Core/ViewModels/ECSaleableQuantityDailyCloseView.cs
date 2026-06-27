using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class ECSaleableQuantityDailyCloseView
    {
        public string ProductName { get; set; }

        public int SaleableQuantity { get; set; }

        public string BarCode { get; set; }

        public DateTime? DailyCloseDate { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }

}
