using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductHistoryData
    {
        public long ProductId { get; set; }

        public string MaterialNumber { get; set; }

        public string Document { get; set; }

    }
}
