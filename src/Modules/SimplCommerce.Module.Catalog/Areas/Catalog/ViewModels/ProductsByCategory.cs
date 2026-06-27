using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductsByCategory
    {
        public long CategoryId { get; set; }

        public long? ParentCategorId { get; set; }

        public string CategoryName { get; set; }

        public string CategorySlug { get; set; }

        public string CategoryMetaTitle { get; set; }

        public string CategoryMetaKeywords { get; set; }

        public string CategoryMetaDescription { get; set; }

        public int TotalProduct { get; set; }

        public IList<ProductThumbnail> Products { get; set; } = new List<ProductThumbnail>();

        public IList<CategoryProductForm> CategoryProducts { get; set; } = new List<CategoryProductForm>();

        public FilterOption FilterOption { get; set; }

        public SearchOption CurrentSearchOption { get; set; }

        public IList<SelectListItem> AvailableSortOptions => new List<SelectListItem>
        {
            new SelectListItem { Text = "Price: Low to High", Value = "price-asc" },
            new SelectListItem { Text = "Price: High to Low", Value = "price-desc" }
        };
    }

    public class CategoryProductForm
    {
        public long ProductId { get; set; }

        public string ThumbnailUrl { get; set; }

        public string ProductBarCode { get; set; }

        public string ProductName { get; set; }

        public string MetaTitle { get; set; }

        public decimal SalePrice { get; set; }

        public decimal OriginalPrice { get; set; }

        public int? MilitaryPointsYealyQuantity { get;set; }

    }
}
