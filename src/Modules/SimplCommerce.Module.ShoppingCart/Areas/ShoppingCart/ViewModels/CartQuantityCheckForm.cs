using System.Collections.Generic;
using System.Linq;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels
{
    public class CartQuantityCheckForm
    {
        public string ApiToken { get; set; }

        public int OrderType { get; set; }
    }

    public class CartSelectedProductForm
    {
        public List<SelectedProduct> ProductIdList { get; set; }

        public int OrderType { get; set; } = 0;

        public string ApiToken { get; set; }
    }

    public class SelectedProduct
    {
        public long ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
