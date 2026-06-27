using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels
{
    public class CartForm
    {
        public long Id { get; set; }

        public bool? LockedOnCheckout { get; set; }

        public IList<CartItemsForm> Items { get; set; } = new List<CartItemsForm>();

    }
    public class CartItemsForm
    {
        public long Id { get; set; }

        public long ProductId { get; set; }

        public string ProductName { get; set; }

        public string ProductImage { get; set; }

        public string ProductSalePrice { get; set; }
        
        public string ProductOriginalPrice { get; set; }

        public int ProductStockQuantity { get; set; }
       
        public int Quantity { get; set; }

        public int MeasrueType { get; set; }
        
        public bool IsPublished { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }


        public IList<ProductAttributeValue> ProductAttribute { get; set; } = new List<ProductAttributeValue>();


    }
}
