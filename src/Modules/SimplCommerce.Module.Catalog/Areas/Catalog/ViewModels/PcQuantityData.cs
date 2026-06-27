using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class PCQuntityResult
    {
        public string? ProductName { get; set; }

        public string? ProductMetaTtitle { get; set; }

        public List<PcQuantityData> PCQuantityList { get; set; }
    }

    public class PcQuantityData
    {
        public long id { get; set; }

        public long PC_Id { get; set; }

        public string? PC_Name { get; set; }

        public long ProductId { get; set; }

        public int SaleableQuantity { get; set; }

        public string? StoreNo { get; set; }

        public string? BarCode { get; set; }

        public long? LatestAPI_Id { get; set; }

        public DateTimeOffset? LatestUpdatedOn { get; set; }

    }
}
