using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class ProductsByMenu
    {
        public long MenuId { get; set; }

        public long? ParentMenuId { get; set; }

        public string MenuName { get; set; }

        public int TotalProduct { get; set; }

        public int TotalChildProduct { get; set; }
        public int MilitaryPointsYealyQuantity { get; set; }

        public IList<MenuProductForm> Products { get; set; } = new List<MenuProductForm>();

        public IList<MenuProductForm> ChildProducts { get; set; } = new List<MenuProductForm>();

    }

    public class MenuProductForm
    {
        public long ProductId { get; set; }

        public string ThumbnailUrl { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public string MetaTitle { get; set; }

        public decimal SalePrice { get; set; }

        public decimal OriginalPrice { get; set; }

        public int? MilitaryPointsYealyQuantity { get; set; }

    }

    public class LowerMenu
    {
        public long MenuId { get; set; }

        public string MenuName { get; set; }
    }

    public class UpdateProductMenuId
    {
        public long MenuId { get; set; }

        public string BarCode { get; set; }
    }

}
