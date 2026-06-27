using System;
using System.Collections.Generic;
using System.Linq;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductDetailForm
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string Slug { get; set; }    

        public string ShortDescription { get; set; }

        public string MetaTitle { get; set; }

        public string MetaKeywords { get; set; }

        public string MetaDescription { get; set; }

        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        public decimal? SpecialPrice { get; set; }

        public CalculatedProductPrice CalculatedProductPrice { get; set; }    // price,oldPrice,percentOfSaving,priceString,oldPriceString

        public DateTimeOffset? SpecialPriceStart { get; set; }

        public DateTimeOffset? SpecialPriceEnd { get; set; }

        public string Description { get; set; }

        public string Specification { get; set; }

        public bool IsCallForPricing { get; set; }

        public bool IsAllowToOrder { get; set; }

        public bool StockTrackingIsEnabled { get; set; }

        public int StockQuantity { get; set; }

        public int ReviewsCount { get; set; }

        public double? RatingAverage { get; set; }

        public bool HasVariation => Variations.Any();

        public decimal? SalePrice { get; set; }

        public decimal? OriginalPrice { get; set; }

        public string BarCode { get; set; }

        public bool PriceIsPublished { get; set; }

        public string SpecImageName { get; set; }

        public long? MainMenuId { get; set; }

        public long? ParentId { get; set; }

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

        public int EcQuantity { get; set; }

        public DateTime? PreOrderShippingDate { get; set; }

        public decimal? BonusPrice { get; set; }

        /// <summary>
        /// 平均滿意度
        /// </summary>
        public decimal? ScoreAverage { get; set; }

        /// <summary>
        /// 商品評分次數
        /// </summary>
        public int? ScoreCount { get; set; }

        public IList<ProductDetailOption> PcAvailableOptions = new List<ProductDetailOption>();

        public IList<ProductDetailOption> AvailableOptions
        {
            get
            {
                var options = from opt in Variations.SelectMany(x => x.Options)
                              orderby opt.SortIndex
                              group opt by new
                              {
                                  opt.OptionId,
                                  opt.OptionName,
                                  opt.OptionType
                              }
                    into g
                              select new ProductDetailOption
                              {
                                  OptionId = g.Key.OptionId,
                                  OptionName = g.Key.OptionName,
                                  OptionType = g.Key.OptionType,
                                  Values = g.Select(x => x.Value).Distinct().ToList()
                              };

                return options.ToList();
            }
        }

        public IDictionary<string, ProductOptionDisplay> OptionDisplayValues { get; set; } = new Dictionary<string, ProductOptionDisplay>();

        public string ThumbnailImageUrl { get; set; }

        public IList<ProductFile> ProductFiles { get; set; } = new List<ProductFile>();

        public IList<ProductFileViewModel> ProductFileViewModels { get; set; } = new List<ProductFileViewModel>();

        public IList<ProductMediaVm> ProductImages { get; set; } = new List<ProductMediaVm>();

        public IList<ProductMediaVm> ProductDocuments { get; set; } = new List<ProductMediaVm>();

        public IList<ProductDetailVariation> Variations { get; set; } = new List<ProductDetailVariation>();

        public IList<ProductDetailAttribute> Attributes { get; set; } = new List<ProductDetailAttribute>();

        public IList<long> CategoryIds { get; set; } = new List<long>();

        public IList<ProductDetailCategory> Categories { get; set; } = new List<ProductDetailCategory>();

        public IList<ProductThumbnail> RelatedProducts { get; set; } = new List<ProductThumbnail>();

        public IList<ProductThumbnail> CrossSellProducts { get; set; } = new List<ProductThumbnail>();

        public Brand Brand { get; set; }

        public ProductBonus ProductBonus { get; set; }

    }
}
