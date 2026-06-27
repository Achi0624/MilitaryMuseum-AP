using System.Collections.Generic;
using System.Linq;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels
{
    public class CalculationCheckForm
    {
        public string ApiToken { get; set; }

        public int OrderType { get; set; }

        public int ShippingMethod { get; set; }

        public int ShippingFeeArea { get; set; }

        public bool IsUsedVoucher { get; set; }

        public List<long> ProductIdList { get; set; }
    }
}
