using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Tax.Models;
using SimplCommerce.Infrastructure.Models;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace SimplCommerce.Module.Catalog.Models
{
    public class ProductRecord : EntityBase
    {
        public string Name { get; set; }

        public string Slug { get; set; }

        public string MetaTitle { get; set; }

        public string MetaKeywords { get; set; }

        public string MetaDescription { get; set; }

        public bool IsPublished { get; set; }

        public DateTimeOffset? PublishedOn { get; set; }

        public bool IsDeleted { get; set; }

        public long CreatedById { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public DateTimeOffset LatestUpdatedOn { get; set; }

        public long LatestUpdatedById { get; set; }

        [StringLength(450)]
        public string ShortDescription { get; set; }

        public string Description { get; set; }

        public string Specification { get; set; }

        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        public decimal? SalePrice { get; set; }

        public decimal? OriginalPrice { get; set; }

        public decimal? SpecialPrice { get; set; }

        public DateTimeOffset? SpecialPriceStart { get; set; }

        public DateTimeOffset? SpecialPriceEnd { get; set; }

        public bool HasOptions { get; set; }

        public bool IsVisibleIndividually { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsCallForPricing { get; set; }

        public bool IsAllowToOrder { get; set; }

        public bool StockTrackingIsEnabled { get; set; }

        public int StockQuantity { get; set; }

        [StringLength(450)]
        public string Sku { get; set; }

        [StringLength(450)]
        public string Gtin { get; set; }

        [StringLength(450)]
        public string NormalizedName { get; set; }

        public int DisplayOrder { get; set; }

        public long? VendorId { get; set; }

        public int ReviewsCount { get; set; }

        public double? RatingAverage { get; set; }

        public long? BrandId { get; set; }

        public long? TaxClassId { get; set; }

        [StringLength(32)]
        public string BarCode { get; set; }

        [StringLength(2000)]
        public string ReturnNote { get; set; }

        [StringLength(2000)]
        public string DeliveryNote { get; set; }

        [StringLength(450)] 
        public string SpecImageName { get; set; }

        public bool? IsRankProduct { get; set; }

        public int? YearlyMilitaryPointsPermissionQuantity { get; set; }

        public bool? IsAllowReturn { get; set; }

        public bool? IsPreOrder { get; set; }

        public bool? IsMeasurements { get; set; }

        public bool? IsMilitaryTagsPrint { get; set; }

        public bool? IsIndividualPurchase { get; set; }

        public bool? IsAutoRemove { get; set; }

        public bool? IsMaleRestriction { get; set; }

        public bool? IsFemaleRestriction { get; set; }

        public bool? IsRankRestriction { get; set; }

        public int? MilitaryPointsYealyQuantity { get; set; }

        public string ShoppingNote { get; set; }

        public long? MainMenuId { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public int MeasrueType { get; set; }

        public string DescriptionSeo { get; set; }

        public string SpecificationSeo { get; set; }

        public string SN { get; set; }

        public string ERPCode { get; set; }

        public int? SpecificationCount { get; set; }

        public string UpdateType { get; set; }

        public string UpdateBy { get; set; }

        public DateTimeOffset UpdateTime { get; set;}

        public int AllowedSaleType { get; set; }

    }
}
