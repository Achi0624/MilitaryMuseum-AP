using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class PCSaleableQuantityView
    {
        public string ProductName { get; set; }

        public int SaleableQuantity { get; set; }

        public string BarCode { get; set; }

        public string StoreNo { get; set; }

        public string PCName { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }
    }

}
