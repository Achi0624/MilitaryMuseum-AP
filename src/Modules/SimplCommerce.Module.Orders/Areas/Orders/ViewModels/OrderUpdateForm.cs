using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class OrderUpdateForm
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }

        public int PaymentMethod { get; set; }

        public int? InvoiceType { get; set; }

        public string InvoiceTitle { get; set; }

        public string InvoiceMobileCarrierNumber { get; set; }

        public string InvoiceUniformNumbers { get; set; }

        public string InvoiceDonate { get; set; }

        public bool IsUsedVoucher { get; set; }
    }

    public class RepairOrderUpdateForm
    {
        public string ApiToken { get; set;}

        public string OrderNo { get; set; }
    }

    public class UpadateMeasureTime
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }

        public string StoreNo { get; set; }


        public int? PC_RSId { get; set; }

        public DateTime? selectDateROC { get; set; }
    }

    public class ChangePaymentMethodForm
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }

        public int PaymentMethod { get; set; }
    }
}
