using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels
{
    public class LinePayCreateOrderForm
    {
        public string ApiToken { get; set; }
        public string OrderNo { get; set; }
        public string VerifyDevice { get; set; }

        public bool Validate()
        {
            return !String.IsNullOrEmpty(ApiToken) && !String.IsNullOrEmpty(OrderNo) && !String.IsNullOrEmpty(VerifyDevice);
        }
    }
}
