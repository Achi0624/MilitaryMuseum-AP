using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Tax.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class Product : Content
    {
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

        public Media ThumbnailImage { get; set; }

        public IList<ProductMedia> Medias { get; protected set; } = new List<ProductMedia>();

        public IList<ProductFile> ProductFiles { get; set; } = new List<ProductFile>();

        public IList<ProductLink> ProductLinks { get; protected set; } = new List<ProductLink>();

        public IList<ProductLink> LinkedProductLinks { get; protected set; } = new List<ProductLink>();

        public IList<ProductAttributeValue> AttributeValues { get; protected set; } = new List<ProductAttributeValue>();

        public IList<ProductOptionValue> OptionValues { get; protected set; } = new List<ProductOptionValue>();

        public IList<ProductCategory> Categories { get; protected set; } = new List<ProductCategory>();

        public IList<ProductPriceHistory> PriceHistories { get; protected set; } = new List<ProductPriceHistory>();

        public IList<ProductPrice> Prices { get; protected set; } = new List<ProductPrice>();

        public IList<ProductHistory> ProductHistories { get; protected set; } = new List<ProductHistory>();

        public IList<MenuProductCombination> MenuProductCombination { get; protected set; } = new List<MenuProductCombination>();

        public int ReviewsCount { get; set; }

        public double? RatingAverage { get; set; }

        public long? BrandId { get; set; }

        public Brand Brand { get; set; }

        public long? TaxClassId { get; set; }

        public TaxClass TaxClass { get; set; }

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

        public int? BonusType { get; set; }

        public int AllowedSaleType { get; set; }

        /// <summary>
        /// 平均滿意度
        /// </summary>
        public decimal? ScoreAverage { get; set; }

        /// <summary>
        /// 商品評分次數
        /// </summary>
        public int? ScoreCount { get; set; }

        public void AddCategory(ProductCategory category)
        {
            category.Product = this;
            Categories.Add(category);
        }

        public void AddMedia(ProductMedia media)
        {
            media.Product = this;
            Medias.Add(media);
        }

        public void AddAttributeValue(ProductAttributeValue attributeValue)
        {
            attributeValue.Product = this;
            AttributeValues.Add(attributeValue);
        }

        public void AddOptionValue(ProductOptionValue optionValue)
        {
            optionValue.Product = this;
            OptionValues.Add(optionValue);
        }

        public void AddProductLinks(ProductLink productLink)
        {
            productLink.Product = this;
            ProductLinks.Add(productLink);
        }

        public IList<ProductOptionCombination> OptionCombinations { get; protected set; } = new List<ProductOptionCombination>();

        public void AddOptionCombination(ProductOptionCombination combination)
        {
            combination.Product = this;
            OptionCombinations.Add(combination);
        }

        public void AddProductHistory(ProductHistory productHistory)
        {
            productHistory.Product = this;
            ProductHistories.Add(productHistory);
        }

        public Product Clone()
        {
            var product = new Product();
            product.Name = Name;
            product.MetaTitle = MetaTitle;
            product.MetaKeywords = MetaKeywords;
            product.MetaDescription = MetaDescription;
            product.ShortDescription = ShortDescription;
            product.Description = Description;
            product.Specification = Specification;
            product.IsPublished = IsPublished;
            product.Price = Price;
            product.OldPrice = OldPrice;
            product.SpecialPrice = SpecialPrice;
            product.SpecialPriceStart = SpecialPriceStart;
            product.SpecialPriceEnd = SpecialPriceEnd;
            product.HasOptions = HasOptions;
            product.IsVisibleIndividually = IsVisibleIndividually;
            product.IsFeatured = IsFeatured;
            product.IsAllowToOrder = IsAllowToOrder;
            product.IsCallForPricing = IsCallForPricing;
            product.StockQuantity = StockQuantity;
            product.BrandId = BrandId;
            product.VendorId = VendorId;
            product.TaxClassId = TaxClassId;
            product.StockTrackingIsEnabled = StockTrackingIsEnabled;
            product.Sku = Sku;
            product.Gtin = Gtin;
            product.NormalizedName = NormalizedName;
            product.DisplayOrder = DisplayOrder;
            product.TaxClassId = TaxClassId;
            product.Slug = Slug;
            product.SpecImageName = SpecImageName;
            product.ScoreAverage = ScoreAverage;
            product.ScoreCount = ScoreCount;

            foreach (var attribute in AttributeValues)
            {
                product.AddAttributeValue(new ProductAttributeValue
                {
                    AttributeId = attribute.AttributeId,
                    Value = attribute.Value
                });
            }

            foreach (var category in Categories)
            {
                product.AddCategory(new ProductCategory
                {
                    CategoryId = category.CategoryId
                });
            }

            return product;
        }
    }
}
