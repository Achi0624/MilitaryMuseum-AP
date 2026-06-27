using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class QueryPCSaleableQuantityForm
    {
        public string ProductName { get; set; }

        public string Barcode { get; set; }

        public string StoreNo { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int CurrentPage { get; set; }

    }

}
