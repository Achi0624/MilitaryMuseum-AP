using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Orders.Models
{
    public class OrderProductDetail : EntityBase
    {
        public long DetailSortNo { get; set; }

        public long? OriginalOPDId { get; set; }

        public long OrderId { get; set; }

        public Order Order { get; set; }

        public bool IsReturn { get; set; }

        public long ProductId { get; set; }

        [StringLength(32)]
        public string ProductBarCode { get; set; }

        [StringLength(450)]
        public string ProductName { get; set; }

        public decimal SalePrice { get; set; }

        public int SaleQuantity { get; set; }

        public decimal DetailTotalPrice { get; set; }

        public decimal DetailTotalPayment { get; set; }

        public decimal DetailTotalMilitaryPoints { get; set; }

        [StringLength(1000)]
        public string MeasurementsNote { get; set; }

        public int LogisticsStatusCode { get;set; }

        public DateTime? ShippingTime { get; set; }

        public DateTime? StoreArrivalTime { get; set; }

        public DateTime? PickupTime { get; set; }

        public DateTime? ReturnPickupTime { get; set; }
        
        public DateTime? ReturnWarhouseTime { get; set; }
        
        public DateTime? ReturnConfirmTime { get; set; }

        [StringLength(450)]
        public string ProductBatchNumber { get; set; }

        [StringLength(100)]
        public string LogisticsTrackingNumber { get; set; }

        public bool? IsExchange { get; set; }

        [StringLength(1000)]
        public string ReturnReason { get; set; }

        public decimal? TotalEbtiPayment { get; set; }

        public decimal? TotalWhPayment { get; set; }

        [StringLength(1000)]
        public string OrderDetailNote { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public int? LastLogisticsStatusCode { get; set; }

        public DateTime? PickingTime { get; set; }
    }
}
