using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels
{
    public class CartListForm
    {
        public long CartId { get; set; }

        public IList<CartItemForm> CartItems { get; set; } = new List<CartItemForm>();
       
    }
    public class CartItemForm
    {
        public long productId { get; set; }

        public string productName { get; set; }

        public string ProductImage { get; set; }

        public string ProductSalePrice { get; set; }

        public string ProductOriginalPrice { get; set; }

        public int ProductQuantity { get; set; }

        public long parentId { get;set; }

        public int MeasrueType { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public IList<ProductAttributeForm> ProductAttribute { get; set; } = new List<ProductAttributeForm>();

        public int? MilitaryPointsYealyQuantity { get; set; }

        public bool IsPublished { get; set; }
        
    }


}
