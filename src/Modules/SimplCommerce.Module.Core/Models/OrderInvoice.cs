using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Orders.Models
{
    public class OrderInvoice : EntityBase
    {
        public long OrderId { get; set; }

        public int InvoiceStatus { get; set; }

        public string InvoiceNo { get; set; }
        
        public string InvoiceDate { get; set; }

        public decimal? SalesAmount { get; set; }

        public string RandomNumber { get; set; }

        public string AllowNo { get; set; }

        public string AllowanceTempDate { get; set; }

        public string TempExpireDate { get; set; }

        public string AllowanceDate { get; set; }

        public int? RemainAllowanceAmt { get; set; }

        public string InvalidReason { get; set; }

        public DateTime? InvalidDate { get; set; }

        public string InvoiceRequestJson { get; set; }

        public string InvoicResponseJson { get; set; }

        public string RequestData { get; set; }

        public string ResponseData { get; set; }

        public DateTime? CreatedOn { get; set; }

        public string ReturnOrderNo { get; set; }
    }
}
