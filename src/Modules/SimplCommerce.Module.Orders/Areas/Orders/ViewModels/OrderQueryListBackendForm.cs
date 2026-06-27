using System;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class OrderQueryListBackendForm
    {
        public string OrderNo { get; set; }

        public string BarCode { get; set; }

        public string StoreNo { get; set; }

        public string PosStoreNo { get; set; }

        public string MilitaryNumber { get; set; }

        public string UserMobile { get; set; }

        public  string ProductName { get; set; }

        public string ProductBarCode { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public DateTime? PaymentStartTime { get; set; }

        public DateTime? PaymentEndTime { get; set; }


        public int OrderSource { get; set; } = -1;

        public int TransactionType { get; set; } = -1;

        public int OrderType { get; set; } = -1;

        public int OrderStatus { get; set; } = -1;

        public int PaymentMethod { get; set; } = -1;

        public int Identity { get; set; } = -1;

        public int ShippingMethod { get; set; } = -1;

        public int CurrentPage { get; set; } = 1;

        public int ItemsPerPage { get; set; } = 10;

        // ※ 目前是給會員明細頁使用
        public bool? IsOrderByCreateOn { get; set; }

        public int IsInstructor { get; set; }

        public int IsVip { get; set; }
    }
}
