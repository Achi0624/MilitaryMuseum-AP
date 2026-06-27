using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class CreateReturnOrderForm
    {
        public string ApiToken { get; set; }

        public string OrderNo { get; set; }

        public string ReturnReason { get; set; }

        public string ReturnAddress { get; set; }

        public string ReturnMobile { get; set; }

        public string ReturnName { get; set; }

        public string OrderNote { get; set; }

        public decimal TotalPayment { get; set; }

        public decimal TotalMilitaryPoints { get; set; }

        public decimal ReturnTotalProductAmount { get; set; }

        public int ReturnMethod { get; set; }

        public DateTime ReturnTime { get; set; }

        public List<OrderProductDetail> ProductDetailList { get; set; }
    }

    public class BgErpReturnEcOrder
    {
        public string StoreNo { get; set; }

        public string OriginalOrderNo { get; set; }

        public string EcOrderReturnNo { get; set; }

        public string OrderNote { get; set; }

        public string ReturnName { get; set; }

        public string ReturnMobile { get; set; }

        public string ReturnAddress { get; set; }

        public List<ErpReturnOrderProductList> EcOrderReturnProductDetailList { get; set; }

    }
}
