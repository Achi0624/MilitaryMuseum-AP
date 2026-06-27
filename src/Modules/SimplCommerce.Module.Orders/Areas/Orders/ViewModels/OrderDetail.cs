using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class OrderDetail
    {
        public Order Order { get; set; }

        public PhysicalChannel.Models.PhysicalChannel PC { get; set; }

        public PhysicalChannel.Models.PhysicalChannel MPC { get; set; }

        public PhysicalChannel.Models.PhysicalChannel PosPC { get; set; }

        public List<OrderProductDetailInfo> OrderProductDetailList { get; set; } = new List<OrderProductDetailInfo>();

        public List<OrderLogisticsDetail> OrderLogisticsDetailList { get; set; } = new List<OrderLogisticsDetail>();

        public List<OrdersClothingSize> OrderClothingSizeList { get; set; } = new List<OrdersClothingSize>();

        public OrderAgent OrderAgent { get; set; }
    }

    public class OrderProductDetailInfo
    {
        public long OrderId { get; set; }

        public long ProductId { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public decimal SalePrice { get; set; }

        public int SaleQuantity { get; set; }

        public decimal DetailTotalPrice { get; set; }

        public decimal DetailTotalPayment { get; set; }

        public decimal DetailTotalMilitaryPoints { get; set; }

        public string ReturnReason { get; set; }

        public decimal? TotalEbtiPayment { get; set; }

        public decimal? TotalWhPayment { get; set; }

        public int DetailTotalBonus { get; set; }

        public decimal DetailTotalDiscountPrice { get; set; }

        public decimal DetailVoucherDiscountPrice { get; set; }

        public decimal DetailBonusDiscountPrice { get; set; }

        public bool? IsExchange { get; set; }

        public bool IsReturn { get; set; }

        public string OrderNo { get; set; }

        public string MeasurementsNote { get; set; }

        public int MeasureType { get; set; }

        public string OrderDetailNote { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public int LogisticsStatusCode { get; set; }
    }
}
