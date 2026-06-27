using System.Collections.Generic;
using System.Linq;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels
{
    public class PriceCheckForm
    {
        public string ApiToken { get; set; }

        public IList<CartProduct> ProductList { get; set; } = new List<CartProduct>();


    }
}
