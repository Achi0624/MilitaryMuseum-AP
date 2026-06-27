using System;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Areas.Orders.ViewModels
{
    public class QueryPaymentRecordForm
    {
        public long UserId { get; set; }

        public int? OrderSource { get; set; }

        public bool? IsAdd { get; set; }

        public string OrderNo { get; set; }

        public int Page { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int ItemsPerPage { get; set; }
    }
}
