using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{ 
    public class EcOrderLogisticsStatusChange
    {
        public string EcOrderNo { get; set; }
        public int LogisticsStatusCode { get; set; }
        public DateTime LogisticsStatusChangeTime { get; set; }
        public string LogisticsTrackingNumber { get; set; }
        public string DeliverySignatureImage { get; set; }
        public string PartDeliveryReason { get; set; }
        public List<DeliveryProductDetail> DeliveryProductDetailList { get; set; }
    }

    public class DeliveryProductDetail
    {
        public string ProductBarCode { get; set; }
        public string ProductName { get; set; }
        public int DeliveryQuantity { get; set; }
        public string ProductBatchNumber { get; set; }
    }

    public class LogisticsStatus
    {
        public string Message { get; set; }

        public int? Code { get; set; }

        public bool? HasStatusCode { get; set; }
    }

    public class CheckEcOrderLogisticsStatusChangeReturn
    {
        public int ResponseCode { get; set; }

        public int LogisticsStatusChangeDataCount { get; set; }

        public List<EcOrderLogisticsStatusChange> LogisticsStatusChangeList { get; set; }
    }

    public class CheckEcOrderLogisticsStatusChange
    {
        public DateTime LogisticsStatusChangeTimeStart { get; set; }
        public DateTime LogisticsStatusChangeTimeEnd { get; set; }
    }

    public class LinePayJson
    {
        public int amount { get; set; }

        public string currenncy { get; set; }
    }
}
