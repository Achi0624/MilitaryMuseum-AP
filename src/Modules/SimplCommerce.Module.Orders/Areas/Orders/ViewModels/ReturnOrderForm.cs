using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class ReturnOrderForm
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }

        public string ReturnMobile { get; set; }

        public string ReturnPhone { get; set; }

        public string ReturnName { get; set; }

        public string ReturnAddress { get; set; }

        public List<OrderReturnProductDetail> ProductDetailList { get; set; }

        public bool? isAgreeInvoiceHandling { get; set; }
    }

    public class RepairOrderForm
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }

        public string ReturnMobile { get; set; }

        public string ReturnPhone { get; set; }

        public string ReturnName { get; set; }

        public string ReturnAddress { get; set; }

        public int? PC_RSId { get; set; }

        public DateTime ReturnDate { get; set; }

        public List<OrderReturnProductDetail> ProductDetailList { get; set; }
    }

    public class BackendReturnOrderForm
    {
        public string OrderNo { get; set; }

        public string ExChangeOrderNo { get; set; }

        public string ReturnMobile { get; set; }

        public string ReturnPhone { get; set; }

        public string ReturnName { get; set; }

        public string ReturnAddress { get; set; }

        public string ReturnReason { get; set; }

        public List<BackendOrderReturnProductDetail> ProductDetailList { get; set; }
    }

    public class BackendOrderReturnProductDetail
    {
        public long ProductId { get; set; }

        public int Quantity { get; set; }

    }
}
