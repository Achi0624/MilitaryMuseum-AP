using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class OrderStatisticsForm
    {
        public string? OrderNo { get; set; }
        public string? BarCode { get; set; }
        public DateTime? CreatedOnStart { get; set; }
        public DateTime? CreatedOnEnd { get; set; }
        public string? OrderSource { get; set; }
        public string? PosStoreNo { get; set; }
        public string? TransactionType { get; set; }
        public string? OrderType { get; set; }
        public string? OrderStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ShippingMethod { get; set; }
        public int? OrderScoreStart { get; set; }
        public int? OrderScoreEnd { get; set; }
    }

}
