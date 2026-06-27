using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class PreOrderForm
    {
        public long Id { get; set; }

        public string Barcode { get; set; }

        public string ProductName { get; set; }

        public DateTime PreOrderShippingDate { get; set; }

        public int Quantity { get; set; }
    }

    public class EditPreOrderForm
    {
        public long Id { get; set; }

        public int Quantity { get; set; }
    }

    public class QueryPreOrderForm
    {
        public string ProductBarCode { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int ItemsPerPage { get; set; } = 10;
    }

    public class ExportPreOrderData
    {
        public long Id { get; set; }

        public string BarCode { get; set; }

        public string ProductName { get; set; }

        public DateTime PreOrderShippingDate { get; set; }

        public int PreOrderQuantity { get; set; }

        public int IsFinal { get; set; }
    }
}
