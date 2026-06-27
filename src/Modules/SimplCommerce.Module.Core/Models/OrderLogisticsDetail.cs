using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class OrderLogisticsDetail: EntityBase
    {
        public long OrderId { get; set; }
        
        public int LogisticsStatusCode { get; set; }

        public DateTime LogisticsTime { get; set; }

        public string LogisticsTrackingNumber { get; set; }

        public string DeliverySignatureImage { get; set; }

        public string PartDeliveryReason { get; set; }
    }
}
