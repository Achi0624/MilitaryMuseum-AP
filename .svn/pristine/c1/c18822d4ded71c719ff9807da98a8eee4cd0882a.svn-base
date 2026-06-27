using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductVm
    {
        public ProductVm()
        {
            IsPublished = true;
            IsCallForPricing = false;
            IsAllowToOrder = true;
            SalePrice = 0;
        }

        public long Id { get; set; }

        public decimal? SalePrice { get; set; }

        public decimal? OriginalPrice { get; set; }

        public decimal? SpecialPrice { get; set; }

        public DateTimeOffset? SpecialPriceStart { get; set; }

        public DateTimeOffset? SpecialPriceEnd { get; set; }

        public bool IsCallForPricing { get; set; }

        public bool IsAllowToOrder { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Slug { get; set; }

        public string MetaTitle { get; set; }

        public string MetaKeywords { get; set; }

        public string MetaDescription { get; set; }

        public string Sku { get; set; }

        public string Gtin { get; set; }

        public string ShortDescription { get; set; }

        public string Description { get; set; }

        public string Specification { get; set; }

        public bool IsPublished { get; set; }

        public bool IsFeatured { get; set; }

        public bool StockTrackingIsEnabled { get; set; }

        public string AllowedSaleType { get; set; }

        public IList<long> CategoryIds { get; set; } = new List<long>();

        public IList<ProductAttributeVm> Attributes { get; set; } = new List<ProductAttributeVm>();

        public IList<ProductOptionVm> Options { get; set; } = new List<ProductOptionVm>();

        public IList<ProductVariationVm> Variations { get; set; } = new List<ProductVariationVm>();

        public string ThumbnailImageUrl { get; set; }

        public IList<ProductMediaVm> ProductImages { get; set; } = new List<ProductMediaVm>();

        public IList<ProductMediaVm> ProductDocuments { get; set; } = new List<ProductMediaVm>();

        public IList<long> DeletedMediaIds { get; set; } = new List<long>();

        public long? BrandId { get; set; }

        public long? TaxClassId { get; set; }

        public List<ProductLinkVm> RelatedProducts { get; set; } = new List<ProductLinkVm>();

        public List<ProductLinkVm> CrossSellProducts { get; set; } = new List<ProductLinkVm>();

        // 生產履歷
        public string MaterialNumber { get; set; }

        // 生產履歷，ProductMediaVm 對應 Core_Media，但可能不會採用 ProductMediaVm
        public string HistoryDocumentsUrl { get; set; }
        public string BarCode {  get; set; }
        public string ParentProductBarCode {  get; set; }
        public string ErpCode {  get; set; }
        public string SN {  get; set; }
        public long? MainMenuId { get; set; }
        public bool? IsAllowReturn { get; set; } 
        public DateTime? PreOrderShippingDate { get; set; }
        public bool? IsMeasurements { get; set; }
        public bool? IsMilitaryTagsPrint { get; set; }
        public int MeasureType { get;set; }
        public bool? IsIndividualPurchase { get;set; }
        public bool? IsAutoRemove {  get; set; }
        public bool? IsMaleRestriction {  get; set; }
        public bool? IsFemaleRestriction {  get; set; }
        public bool? IsRankRestriction { get;set; }
        public int? MilitaryPointsYealyQuantity {  get; set; }
        public string DescriptionSeo {  get; set; }
        public string SpecificationSeo {  get; set; }
        public string ShoppingNote {  get; set; }
        public string DeliveryNote {  get; set; }
        public IList<ProductFile> ProductFiles { get; set; } = new List<ProductFile>();

        public IList<ProductFileViewModel> ProductFileViewModels { get; set; } = new List<ProductFileViewModel>();
        public string ParentProductMetaTitle { get; set; }
        public string SecondaryCategoryDescription { get; set; }
        public string PrimaryCategoryDescription { get; set; }
        public string MainMenuName { get; set; }
        public long? ParentProductId { get; set; }
        public int? ProductSaleableQuantity { get; set; }
        public bool? IsPreOrder { get; set; }
        public bool HasOptions { get; set; }
        public bool IsMilitary { get; set; }
        public string AppMenu { get; set; }
        
        public IList<SubProductInfoVm> SubProductInfoVmList { get; set; } = new List<SubProductInfoVm>();
    }
}
