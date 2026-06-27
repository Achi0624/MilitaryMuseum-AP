using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using FirebaseAdmin.Messaging;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using NPOI.XWPF.UserModel;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
using ICell = NPOI.SS.UserModel.ICell;


namespace SimplCommerce.Module.Catalog.Services
{
    public class ProductService : IProductService
    {
        private const string ProductEntityTypeId = "Product";

        private readonly ILogger _logger;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductPrice> _productPriceRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;
        private readonly IRepository<ProductOptionValue> _productOptionValueRepository;
        private readonly IRepository<ProductOption> _productOptionRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<PCSaleableQuantity> _pCSaleableQuantityRepository;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IRepository<ProductHistory> _productHistoryRepository;
        private readonly IRepository<ProductFile> _productFileRepository;
        private readonly IRepository<ProductCategory> _productCategoryRepository;
        private readonly IRepository<ProductMedia> _productMediaRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _channelRepository;
        private readonly IEntityService _entityService;
        private readonly IMediaService _mediaService;
        private readonly IMediator _mediator;
        private readonly IProductPricingService _productPricingService;
        private readonly IContentLocalizationService _contentLocalizationService;
        private readonly IRepository<MenuCategoryCombination> _menuCategoryRepo;
        private readonly IRepository<MenuProductCombination> _menuProductRepo;
        private readonly IRepository<Catalog_Menu> _menuRepo;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<UserAttributeValue> _userAttributeRepo;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly IRepository<UserAttributeValue> _userAttributeValueRepository;
        private readonly IRepository<ProductBonus> _productBonusRepository;
        private readonly IRepository<EcPreOrderQuantity> _ecPreOrderQuantityRepository;
        private readonly IExternalApiService _externalApiService;
        private readonly IRepository<UserProductAllowed> _userProductAllowedRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<ProductRecord> _productRecordRepository;
        private readonly IRepository<SystemOperationLog> _systemOperationLogRepository;

        public ProductService(ILoggerFactory loggerFactory,
            IRepository<Product> productRepository, IEntityService entityService,
            IRepository<ProductPrice> productPriceRepository,
            IMediaService mediaService,
            IMediator mediator,
            IProductPricingService productPricingService,
            IContentLocalizationService contentLocalizationService,
            IRepository<ProductLink> productLinkRepository,
            IRepository<PCSaleableQuantity> pCSaleableQuantityRepository,
            IRepository<ECSaleableQuantity> eCSaleableQuantityRepository,
            IRepository<PhysicalChannel.Models.PhysicalChannel> channelRepository,
            IRepository<ProductOptionCombination> productOptionCombinationRepository,
            IRepository<ProductOptionValue> productOptionValueRepository,
            IRepository<ProductOption> productOptionRepository,
            IRepository<ProductHistory> productHistoryRepository,
            IRepository<ProductFile> productFileRepository,
            IRepository<ProductAttribute> productAttributeRepository,
            IRepository<ProductAttributeValue> productAttributeValueRepository,
            IRepository<ProductCategory> productCategoryRepository,
            IRepository<ProductMedia> productMediaRepository,
            IRepository<Category> categoryRepository,
            IRepository<MenuCategoryCombination> menuCategoryRepo,
            IRepository<MenuProductCombination> menuProductRepo,
            IRepository<Catalog_Menu> menuRepo,
            IRepository<User> userRepo,
            IRepository<UserAttributeValue> userAttributeRepo,
            IRepository<MilitaryProduct> militaryProductRepository,
            IRepository<UserSubData> userSubDataRepository,
            IRepository<UserAttributeValue> userAttributeValueRepository,
            IRepository<ProductBonus> productBonusRepository,
            IRepository<EcPreOrderQuantity> ecPreOrderQuantityRepository,
            IExternalApiService externalApiService, 
            IRepository<UserProductAllowed> userProductAllowedRepository, 
            IWorkContext workContext,
            IRepository<ProductRecord> productRecordRepository,
             IRepository<SystemOperationLog> systemOperationLogRepository
            )
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _productRepository = productRepository;
            _productPriceRepository = productPriceRepository;
            _entityService = entityService;
            _mediaService = mediaService;
            _mediator = mediator;
            _productPricingService = productPricingService;
            _contentLocalizationService = contentLocalizationService;
            _productLinkRepository = productLinkRepository;
            _pCSaleableQuantityRepository = pCSaleableQuantityRepository;
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _channelRepository = channelRepository;
            _productOptionCombinationRepository = productOptionCombinationRepository;
            _productOptionValueRepository = productOptionValueRepository;
            _productOptionRepository = productOptionRepository;
            _productHistoryRepository = productHistoryRepository;
            _productFileRepository = productFileRepository;
            _productAttributeRepository = productAttributeRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _productCategoryRepository = productCategoryRepository;
            _productMediaRepository = productMediaRepository;
            _categoryRepository = categoryRepository;
            _menuCategoryRepo = menuCategoryRepo;
            _menuProductRepo = menuProductRepo;
            _menuRepo = menuRepo;
            _userRepo = userRepo;
            _userAttributeRepo = userAttributeRepo;
            _militaryProductRepository = militaryProductRepository;
            _userSubDataRepository = userSubDataRepository;
            _userAttributeValueRepository = userAttributeValueRepository;
            _externalApiService = externalApiService;
            _productBonusRepository = productBonusRepository;
            _ecPreOrderQuantityRepository = ecPreOrderQuantityRepository;
            _userProductAllowedRepository = userProductAllowedRepository;
            _workContext = workContext;
            _productRecordRepository = productRecordRepository;
            _systemOperationLogRepository = systemOperationLogRepository;
        }

        public void Create(Product product)
        {
            using (var transaction = _productRepository.BeginTransaction())
            {
                product.Slug = _entityService.ToSafeSlug(product.Slug, product.Id, ProductEntityTypeId);
                _productRepository.Add(product);
                _productRepository.SaveChanges();

                _entityService.Add(product.Name, product.Slug, product.Id, ProductEntityTypeId);
                _productRepository.SaveChanges();

                transaction.Commit();
            }
        }

        public void Update(Product product)
        {
            var slug = _entityService.Get(product.Id, ProductEntityTypeId);
            if (product.IsVisibleIndividually)
            {
                product.Slug = _entityService.ToSafeSlug(product.Slug, product.Id, ProductEntityTypeId);
                if (slug != null)
                {
                    _entityService.Update(product.Name, product.Slug, product.Id, ProductEntityTypeId);
                }
                else
                {
                    _entityService.Add(product.Name, product.Slug, product.Id, ProductEntityTypeId);
                }
            }
            else
            {
                if (slug != null)
                {
                    _entityService.Remove(product.Id, ProductEntityTypeId);
                }
            }
            _productRepository.SaveChanges();
        }

        public async Task Delete(Product product)
        {
            product.IsDeleted = true;
            await _entityService.Remove(product.Id, ProductEntityTypeId);
            _productRepository.SaveChanges();
        }

        public async Task<ProductDetailForm> ProductDetail(long id)
        {
            string execDesc = "查詢商品明細";
            _logger.LogInformation($"{execDesc}開始，商品編號:{id}");

            //查詢商品DB
            var p = await _productRepository.Query()
               .Include(x => x.ProductLinks).ThenInclude(p => p.LinkedProduct).ThenInclude(m => m.ThumbnailImage)
               .Include(x => x.OptionValues).ThenInclude(o => o.Option)
               .Include(x => x.AttributeValues).ThenInclude(a => a.Attribute).ThenInclude(g => g.Group)
               .Include(x => x.Categories).ThenInclude(c => c.Category)
               .Where(x => x.Id == id && x.IsPublished).FirstOrDefaultAsync();

            if (p == null)
            {
                _logger.LogWarning($"{execDesc}失敗，查無對應商品編號:{id}之商品");
                return null;
            }

            #region 軍方商品主檔
            int? militaryLimit = null;
            if (!string.IsNullOrEmpty(p.SN))
            {
                var militaryProduct = await _militaryProductRepository.Query()
                    .Where(x => x.SN.Equals(p.SN))
                    .Select(x => x.MilitaryPointsYealyQuantity)
                    .FirstOrDefaultAsync();

                if (militaryProduct != null)
                {
                    militaryLimit = militaryProduct;
                }
            }
            #endregion

            #region 檢查是否有主商品
            //查詢是否有主商品
            long parentId = id;
            var pLink = await _productLinkRepository.Query()
                .Where(x => x.LinkedProductId == id && x.IsDisplay == true)
                .FirstOrDefaultAsync();
            if (pLink != null)
            {
                parentId = pLink.ProductId;
            }
            #endregion

            #region 查詢商品圖檔
            //查詢商品圖檔
            var productFileList = await _productFileRepository.Query().Where(x => x.ProductId == id).ToListAsync();
            var productFileViewModelList = productFileList
                .Select(x => new ProductFileViewModel
                {
                    ProductId = x.ProductId,
                    FileDisplayPlace = x.FileDisplayPlace,
                    FileName = _mediaService.GetMediaUrl(x.FileName),
                    Sort = x.Sort,
                }).ToList();
            #endregion

            //查詢商品EC庫存
            var ecQuantity = await _eCSaleableQuantityRepository.Query().Where(x => x.ProductId == id).FirstOrDefaultAsync();

            //查詢BonusType 
            var productBonus = await _productBonusRepository.Query().Where(x => x.BonusType == p.BonusType).FirstOrDefaultAsync();
            decimal? actualPrice = _externalApiService.GetActualPrice(p);
            var bonusPrice = productBonus != null ? (int)Math.Round(actualPrice.Value * (productBonus.DiscountPercentage / 100), MidpointRounding.AwayFromZero) : 0;

            ProductDetailForm model = new ProductDetailForm
            {
                Id = p.Id,
                ParentId = parentId,
                Name = p.Name,
                Brand = p.Brand,
                Slug = p.Slug,
                CalculatedProductPrice = _productPricingService.CalculateProductPrice(p),
                SpecialPriceStart = p.SpecialPriceStart,
                SpecialPriceEnd = p.SpecialPriceEnd,
                IsCallForPricing = p.IsCallForPricing,
                IsAllowToOrder = p.IsAllowToOrder,
                StockTrackingIsEnabled = p.StockTrackingIsEnabled,
                StockQuantity = p.StockQuantity,
                ShortDescription = p.ShortDescription,
                MetaTitle = p.MetaTitle,
                MetaKeywords = p.MetaKeywords,
                MetaDescription = p.MetaDescription,
                Description = p.Description,
                Specification = p.Specification,
                ThumbnailImageUrl = _mediaService.GetThumbnailUrl(p.ThumbnailImage),
                ReviewsCount = p.ReviewsCount,
                RatingAverage = p.RatingAverage,
                SalePrice = actualPrice,
                OriginalPrice = p.OriginalPrice,
                SpecialPrice = p.SpecialPrice,
                BarCode = p.BarCode,
                PriceIsPublished = p.IsPublished,
                SpecImageName = p.SpecImageName,
                MainMenuId = p.MainMenuId,
                IsRankProduct = p.IsRankProduct,
                YearlyMilitaryPointsPermissionQuantity = p.YearlyMilitaryPointsPermissionQuantity,
                IsAllowReturn = p.IsAllowReturn,
                IsPreOrder = p.IsPreOrder,
                IsMeasurements = p.IsMeasurements,
                IsMilitaryTagsPrint = p.IsMilitaryTagsPrint,
                IsIndividualPurchase = p.IsIndividualPurchase,
                IsAutoRemove = p.IsAutoRemove,
                IsMaleRestriction = p.IsMaleRestriction,
                IsFemaleRestriction = p.IsFemaleRestriction,
                IsRankRestriction = p.IsRankRestriction,
                MilitaryPointsYealyQuantity = militaryLimit,
                ProductFiles = productFileList,
                ProductFileViewModels = productFileViewModelList,
                EcQuantity = ecQuantity?.SaleableQuantity ?? 0,
                PreOrderShippingDate = p.PreOrderShippingDate,
                BonusPrice = bonusPrice,
                ProductBonus = productBonus,
                ScoreCount = p.ScoreCount != null ? p.ScoreCount : 0,
                ScoreAverage = p.ScoreAverage != null ? p.ScoreAverage : 0,
                
            };
            _logger.LogInformation($"{execDesc}確認點，model:{JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            #region 查詢商品分類
            //查詢商品分類
            List<long> categoryIds = new List<long>();
            List<ProductDetailCategory> categories = new List<ProductDetailCategory>();
            var productCategoryList = await _productCategoryRepository.Query()
                .Where(x => x.ProductId == p.Id)
                .Select(x => x.CategoryId)
                .ToListAsync();
            foreach (var productCategory in productCategoryList)
            {
                var category = await _categoryRepository.Query()
                    .Where(x => x.Id == productCategory)
                    .Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.Slug
                    })
                    .FirstOrDefaultAsync();
                categoryIds.Add(category.Id);
                ProductDetailCategory pdc = new ProductDetailCategory();
                pdc.Id = category.Id;
                pdc.Name = category.Name;
                pdc.Slug = category.Slug;
                categories.Add(pdc);
            }

            model.Categories = categories;
            model.CategoryIds = categoryIds;
            #endregion

            #region 商品屬性
            //查詢商品屬性
            List<ProductDetailAttribute> attributes = new List<ProductDetailAttribute>();
            var attributeValues = await _productAttributeValueRepository.Query().Where(x => x.ProductId == p.Id).ToListAsync();
            foreach (var attributeValue in attributeValues)
            {
                var attribute = await _productAttributeRepository.Query().Where(x => x.Id == attributeValue.AttributeId).FirstOrDefaultAsync();
                ProductDetailAttribute attr = new ProductDetailAttribute();
                attr.AttributeId = attributeValue.AttributeId;
                attr.Name = attributeValue.Attribute.Name;
                attr.Value = attributeValue.Value;
                attr.AttributeNo = attribute.AttributeNo;
                attributes.Add(attr);
            }
            model.Attributes = attributes;
            #endregion

            List<ProductDetailVariationOption> optionList = new List<ProductDetailVariationOption>();
            var optionValue = _productOptionValueRepository.Query()
                                .Where(x => x.ProductId == id)
                                .FirstOrDefault();

            if (optionValue != null)
            {
                List<ProductOptionJson> productOptions = JsonConvert.DeserializeObject<List<ProductOptionJson>>(optionValue.Value);
                var optionCombinations = _productOptionCombinationRepository.Query()
                    .Include(x => x.Option)
                    .Where(x => x.ParentProductId == id && x.IsDisplay == true)
                    .OrderBy(x => x.SortIndex).ToList();

                foreach (var combination in optionCombinations)
                {
                    bool isValueInOptions = productOptions.Any(option => option.Key == combination.Value);

                    // 條件：1. 規格有在 optionValue 裡面
                    if (isValueInOptions)
                    {
                        ProductDetailVariationOption item = new ProductDetailVariationOption
                        {
                            OptionId = combination.OptionId,
                            OptionName = combination.Option.Name,
                            OptionType = combination.Option.OptionType,
                            Value = combination.Value,
                            SortIndex = combination.SortIndex
                        };
                        optionList.Add(item);
                    }
                }

                // 修正最後的程式碼
                model.PcAvailableOptions = optionList
                    .GroupBy(x => new { x.OptionId, x.OptionName, x.OptionType })
                    .Select(g => new ProductDetailOption
                    {
                        OptionId = g.Key.OptionId,
                        OptionName = g.Key.OptionName,
                        OptionType = g.Key.OptionType,
                        Values = g.Select(x => x.Value).Distinct().ToList()
                    })
                    .ToList();
            }

            #region 查詢預購庫存及預計出貨日期
            //查詢預購庫存及預計出貨日期
            /*var ecPreOrderQuantityList = await _ecPreOrderQuantityRepository.Query()
                .Where(x => x.ProductId == p.Id
                    && x.PreOrderQuantity > 0
                    && x.PreOrderShippingDate > DateTime.Now
                    && (x.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL || x.IsFinal == EcPreOrderIsFinalStatus.NOT_FINAL))
                .OrderBy(x => x.PreOrderShippingDate)
                .FirstOrDefaultAsync();
            if (ecPreOrderQuantityList != null)
            {
                model.PreOrderShippingDate = ecPreOrderQuantityList.PreOrderShippingDate;
            }*/
            #endregion

            MapProductVariantToProductVm(p, model);
            MapRelatedProductToProductVm(p, model);
            MapProductOptionToProductVm(p, model);
            _logger.LogInformation($"{execDesc}確認點，model:{JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            return model;
        }

        public ProductHistoryData ProductHistory(long id)
        {
            var p = _productHistoryRepository.Query()
               .Where(x => x.ProductId == id)
              .FirstOrDefault();

            if (p == null)
            {
                return null;
            }

            var pdf = new ProductHistoryData
            {
                ProductId = p.ProductId,

                MaterialNumber = p.MaterialNumber,

                Document = p.Document
            };
            return pdf;
        }

        private void MapProductOptionToProductVm(Product product, ProductDetailForm model)
        {
            foreach (var item in product.OptionValues)
            {
                var optionValues = JsonConvert.DeserializeObject<IList<ProductOptionValueVm>>(item.Value);
                foreach (var value in optionValues)
                {
                    if (!model.OptionDisplayValues.ContainsKey(value.Key))
                    {
                        model.OptionDisplayValues.Add(value.Key, new ProductOptionDisplay { DisplayType = item.DisplayType, Value = value.Display, OptionId = item.OptionId });
                    }
                }
            }
        }

        private void MapProductVariantToProductVm(Product product, ProductDetailForm model)
        {
            if (!product.ProductLinks.Any(x => x.LinkType == ProductLinkType.Super))
            {
                return;
            }

            var variations = _productRepository
                .Query()
                .Include(x => x.OptionCombinations).ThenInclude(o => o.Option)
                .Include(x => x.Medias).ThenInclude(m => m.Media)
                .Where(x => x.LinkedProductLinks.Any(link => link.ProductId == product.Id && link.LinkType == ProductLinkType.Super && link.IsDisplay == true))
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Id)
                .ToList();

            var ecQuantityLIst = _eCSaleableQuantityRepository.Query().Where(x => x.ParentProductId == product.Id).ToList();

            foreach (var variation in variations)
            {
                var variationVm = new ProductDetailVariation
                {
                    Id = variation.Id,
                    Name = variation.Name,
                    NormalizedName = variation.NormalizedName,
                    Sku = variation.Sku,
                    Gtin = variation.Gtin,
                    Price = variation.SalePrice == null ? variation.Price : variation.SalePrice.Value,
                    OldPrice = variation.OriginalPrice,
                    IsAllowToOrder = variation.IsAllowToOrder,
                    IsCallForPricing = variation.IsCallForPricing,
                    IsPublished = variation.IsPublished,
                    StockTrackingIsEnabled = variation.StockTrackingIsEnabled,
                    StockQuantity = ecQuantityLIst.Where(x => x.ProductId == variation.Id).Select(x => x.SaleableQuantity).FirstOrDefault(),
                    CalculatedProductPrice = _productPricingService.CalculateProductPrice(variation),
                    ThumbnailImageUrl = _mediaService.GetMediaUrl(variation.ThumbnailImage),
                    Images = variation.Medias.Where(x => x.Media.MediaType == Core.Models.MediaType.Image).Select(productMedia => new MediaViewModel
                    {
                        Url = _mediaService.GetMediaUrl(productMedia.Media),
                        ThumbnailUrl = _mediaService.GetThumbnailUrl(productMedia.Media)
                    }).ToList(),
                    OptionCombinations = variation.OptionCombinations.Where(x => x.IsDisplay == true).Select(x => new ProductOptionCombinationVm
                    {
                        OptionId = x.OptionId,
                        OptionName = x.Option.Name,
                        Value = x.Value,
                        SortIndex = x.SortIndex,
                        OptionType = x.Option.OptionType
                    }).OrderBy(x => x.SortIndex).ToList()
                };

                //_logger.LogInformation($"product detail flag1, variationVm: {JsonConvert.SerializeObject(variationVm)}");
                //var price = _productPriceRepository.Query()
                //   .Where(x => x.ProductId == variation.Id && x.IsPublished && x.EffectiveDate <= DateTime.Now)
                //   .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.Id)
                //   .FirstOrDefault();
                //var p = _productRepository.Query().Where(x => x.Id == product.Id && x.IsPublished).FirstOrDefault();
                //if (p != null)
                //{
                variationVm.SalePrice = product.SalePrice == null ? product.Price.ToString() : product.SalePrice.ToString();
                variationVm.OriginalPrice = product.OriginalPrice == null ? "0" : product.OriginalPrice.ToString();
                //}

                var optionValue = _productOptionValueRepository.Query()
                    .Where(x => x.ProductId == product.Id)
                    .FirstOrDefault();

                if (optionValue != null)
                {
                    List<ProductOptionJson> productOptions = JsonConvert.DeserializeObject<List<ProductOptionJson>>(optionValue.Value);
                    var optionCombinations = variation.OptionCombinations.Where(x => x.IsDisplay == true).OrderBy(x => x.SortIndex);
                    //_logger.LogInformation($"product detail flag3, optionCombinations: {JsonConvert.SerializeObject(variationVm)}");
                    foreach (var combination in optionCombinations)
                    {
                        bool isValueInOptions = productOptions.Any(option => option.Key == combination.Value);
                        var subProduct = _productRepository.Query().Where(x => x.Id == combination.ProductId).FirstOrDefault();
                        ECSaleableQuantity ecQuantity = _eCSaleableQuantityRepository.Query().Where(x => x.ProductId == combination.ProductId).FirstOrDefault();

                        if (ecQuantity == null)
                        {
                            ecQuantity = new ECSaleableQuantity();
                            ecQuantity.SaleableQuantity = 0;
                        }

                        //條件：1.規格有在optionValue 裡面 2.商品是上架的 3. 庫存<=0 且 isPreOrder=False 要排除
                        if (subProduct != null)
                        {
                            if (isValueInOptions && subProduct.IsPublished && (ecQuantity.SaleableQuantity > 0 || (bool)subProduct.IsPreOrder))
                            {
                                variationVm.Options.Add(new ProductDetailVariationOption
                                {
                                    OptionId = combination.OptionId,
                                    OptionName = combination.Option.Name,
                                    OptionType = combination.Option.OptionType,
                                    Value = combination.Value,
                                    SortIndex = combination.SortIndex
                                });
                            }
                        }
                    }
                }

                //_logger.LogInformation($"product detail flag2, variationVm: {JsonConvert.SerializeObject(variationVm)}");
                if (variationVm.SalePrice != null && variationVm.OriginalPrice != null)
                {
                    model.Variations.Add(variationVm);
                }
            }
        }

        private void MapRelatedProductToProductVm(Product product, ProductDetailForm model)
        {
            var publishedProductLinks = product.ProductLinks.Where(x => !x.LinkedProduct.IsDeleted && (x.LinkType == ProductLinkType.Related || x.LinkType == ProductLinkType.CrossSell) && x.IsDisplay == true);
            foreach (var productLink in publishedProductLinks)
            {
                var linkedProduct = productLink.LinkedProduct;
                var productThumbnail = ProductThumbnail.FromProduct(linkedProduct);
                productThumbnail.Name = _contentLocalizationService.GetLocalizedProperty(nameof(Product), productThumbnail.Id, nameof(product.Name), productThumbnail.Name);
                productThumbnail.ThumbnailUrl = _mediaService.GetThumbnailUrl(linkedProduct.ThumbnailImage);
                productThumbnail.CalculatedProductPrice = _productPricingService.CalculateProductPrice(linkedProduct);

                //var price = _productPriceRepository.Query()
                //.Where(x => x.ProductId == linkedProduct.Id && x.IsPublished && x.EffectiveDate <= DateTime.Now)
                //  .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.Id)
                //  .FirstOrDefault();
                var p = _productRepository.Query().Where(x => x.Id == product.Id && x.IsPublished).FirstOrDefault();
                if (p != null)
                {
                    productThumbnail.SalePrice = p.SalePrice == null ? p.Price.ToString() : p.SalePrice.ToString();
                    productThumbnail.OriginalPrice = p.OriginalPrice == null ? "0" : p.OriginalPrice.ToString();
                }
                if (productThumbnail.SalePrice != null && productThumbnail.OriginalPrice != null)
                {
                    if (productLink.LinkType == ProductLinkType.Related)
                    {
                        model.RelatedProducts.Add(productThumbnail);
                    }

                    if (productLink.LinkType == ProductLinkType.CrossSell)
                    {
                        model.CrossSellProducts.Add(productThumbnail);
                    }
                }
            }
        }

        public PCQuntityResult GetPCSaleableQuantity(long productId)
        {
            PCQuntityResult result = new PCQuntityResult();
            Product product = _productRepository.Query().Where(x => x.Id == productId).FirstOrDefault();
            if (product != null)
            {
                List<PCSaleableQuantity> pCSaleableQuantityList = new List<PCSaleableQuantity>();
                List<PcQuantityData> pcQuantityDataList = new List<PcQuantityData>();

                //直接以productId查詢Saleable_PCSaleableQuantity實體通路可銷售量且只有查詢有做銷售的門市
                pCSaleableQuantityList = _pCSaleableQuantityRepository.Query().Where(x => x.ProductId == productId && x.PC.ServiceItem1).OrderBy(x => x.PC_Id).ToList();
                foreach (var item in pCSaleableQuantityList)
                {
                    if (item.SaleableQuantity > 0)
                    {
                        var physicalChannel = _channelRepository.Query().Where(x => x.Id == item.PC_Id).FirstOrDefault();
                        PcQuantityData data = new PcQuantityData
                        {
                            id = item.PC_Id,
                            ProductId = item.ProductId,
                            PC_Id = item.PC_Id,
                            PC_Name = physicalChannel.PC_Name,
                            SaleableQuantity = item.SaleableQuantity,
                            StoreNo = item.StoreNo,
                            LatestAPI_Id = item.LatestAPI_Id,
                            LatestUpdatedOn = item.LatestUpdatedOn,
                            BarCode = item.BarCode
                        };

                        pcQuantityDataList.Add(data);
                    }
                }

                result.ProductName = product.Name;
                result.ProductMetaTtitle = product.MetaTitle;
                result.PCQuantityList = pcQuantityDataList;
            }


            return result;
        }

        public ECSaleableQuantity GetECSaleableQuantity(long productId)
        {

            //直接以productId查詢EC可銷售量
            ECSaleableQuantity ecQuantity = _eCSaleableQuantityRepository.Query()
            .Where(x => x.ProductId == productId)
            .FirstOrDefault();
            return ecQuantity;
        }

        public int GetECSaleableTotalQuantity(long productId)
        {
            _logger.LogInformation($"GetECSaleableTotalQuantity, 確認 {productId}");
            var totalQuantity = 0;
            //var ecQuantityList = _eCSaleableQuantityRepository.Query().Where(x => x.ParentProductId == productId).ToList();

            var optionValue = _productOptionValueRepository.Query()
                                .Where(x => x.ProductId == productId)
                                .FirstOrDefault();
            if (optionValue != null)
            {
                List<ProductOptionJson> productOptions = JsonConvert.DeserializeObject<List<ProductOptionJson>>(optionValue.Value);
                var ecQuantityList = (from ec in _eCSaleableQuantityRepository.Query()
                                      join pod in _productOptionCombinationRepository.Query() on ec.ProductId equals pod.ProductId
                                      where pod != null && pod.ParentProductId == productId && pod.IsDisplay == true
                                      select new
                                      {
                                          ec.Id,
                                          ec.SaleableQuantity,
                                          ec.ProductId,
                                          pod.Value
                                      }).Distinct().ToList();
                _logger.LogInformation(JsonConvert.SerializeObject(ecQuantityList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }));

                foreach (var item in ecQuantityList)
                {
                    _logger.LogInformation($"GetECSaleableTotalQuantity, 確認2 {item.ProductId}");
                    var product = _productRepository.Query().Where(x => x.Id == item.ProductId && x.IsPublished).FirstOrDefault();
                    bool isValueInOptions = productOptions.Any(option => option.Key == item.Value);
                    if (product != null && isValueInOptions)
                    {
                        totalQuantity += item.SaleableQuantity;
                    }
                }
            }



            return totalQuantity;
        }

        public ECSaleableQuantity GetProductInCartECSaleableQuantity(long productId)
        {
            Product product = _productRepository.Query().Where(x => x.Id == productId).FirstOrDefault();
            List<ProductOptionCombination> optionCombinations = new List<ProductOptionCombination>();
            List<ECSaleableQuantity> ecQuantityList = new List<ECSaleableQuantity>();

            //直接以productId查詢EC可銷售量
            ECSaleableQuantity ec = _eCSaleableQuantityRepository.Query()
            .Where(x => x.ProductId == productId)
            .FirstOrDefault();

            return ec;
        }

        public List<ProductAttributeValue> GetProductAttributeList(long productId)
        {
            List<ProductAttributeValue> productAttributeValueList = _productAttributeValueRepository.Query().Where(x => x.ProductId == productId).ToList();

            return productAttributeValueList;
        }

        public ProductAttribute GetProductAttribute(long attributeId)
        {
            ProductAttribute productAttribute = _productAttributeRepository.Query().Where(x => x.Id == attributeId).FirstOrDefault();

            return productAttribute;
        }

        public Dictionary<string, List<MenuProductForm>> GetProductsByMenu(long menuId, long userid)
        {
            string execDesc = "查詢館別商品";
            _logger.LogInformation($"{execDesc}開始，參數 menuId: {menuId}");

            var res = new Dictionary<string, List<MenuProductForm>>();
            List<MenuProductForm> form = new List<MenuProductForm>();
            List<MenuProductForm> childForm = new List<MenuProductForm>();
            //判別user的屬性
            var usersex = _userSubDataRepository.Query().Where(x => x.UserId == userid).FirstOrDefault();
            var menu = _menuRepo.Query().Where(x => x.IsPublished).OrderBy(x => x.MenuRank).ThenBy(x => x.MenuLevel).ToList();
            var topMenu = menu.Where(x => x.Id == menuId).ToList();
            MenuForm menuform = null;
            foreach (var item in topMenu)
            {
                menuform = MenuList(item, new HashSet<long>());
                break;
            }
            menuform.MenuList.Add(menuId);
            menuform.ChildItems = menuform.ChildItems.OrderBy(x => x.MenuRank).ThenBy(x => x.MenuLevel).ToList();
            //_logger.LogInformation($"{execDesc}check point，menuform: {JsonConvert.SerializeObject(menuform)}");

            if (menuform != null)
            {
                HashSet<long> productIdList = new HashSet<long>();
                HashSet<long> cproductIdList = new HashSet<long>();

                // 館別商品
                var menuProductList = _menuProductRepo.Query().Include(x => x.Menu).Where(x => menuform.MenuList.Contains(x.MenuId)).OrderBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                // 子館別商品
                var childMenuProductList = _menuProductRepo
                    .Query()
                    .Include(x => x.Menu)
                    .Where(x => menuform.ChildMenuList.Contains(x.MenuId))
                    .OrderBy(x => x.Menu.MenuRank)
                    .ThenBy(x => x.Menu.ParentMenu.MenuLevel)
                    .ThenBy(x => x.Menu.MenuLevel)
                    .ThenBy(x => x.Sort)
                    .ToList();

                _logger.LogInformation($"menuProductList: {menuProductList}");
                //_logger.LogInformation("menuProductList: " + string.Join(", ", menuProductList.Select(item => $"MenuId: {item.MenuId}, MenuName: {item.Menu.MenuName}")));
                _logger.LogInformation($"childMenuProductList: {childMenuProductList}");
                //_logger.LogInformation("childMenuProductList: " + string.Join(", ", childMenuProductList.Select(item => $"ProductId: {item.ProductId}, menuName: {item.Menu.MenuName}, menuId: {item.Menu.Id}, menuRank: {item.Menu.MenuRank}, menuLevel: {item.Menu.MenuLevel}, Sort: {item.Sort}\n")));
                _logger.LogInformation($"{execDesc}check point，productList count: {menuProductList.Count()}");
                List<long> pIdList = menuProductList.Select(item => item.ProductId).ToList();
                List<long> childPIdList = new List<long>();
                foreach (var childMenuProduct in childMenuProductList)
                {
                    if (!childPIdList.Contains(childMenuProduct.ProductId))
                    {
                        childPIdList.Add(childMenuProduct.ProductId);
                    }
                }
                List<Product> qProductList = new List<Product>();
                foreach (long pid in pIdList)
                {
                    var qProduct = _productRepository.Query().Where(x => x.Id == pid && x.IsVisibleIndividually && x.IsPublished).FirstOrDefault();
                    if (qProduct != null)
                    {
                        qProductList.Add(qProduct);
                    }
                }
                List<Product> cProductList = new List<Product>();
                foreach (long pid in childPIdList)
                {
                    var cProduct = _productRepository.Query().Where(x => x.Id == pid && x.IsVisibleIndividually && x.IsPublished).FirstOrDefault();
                    if (cProduct != null)
                    {
                        cProductList.Add(cProduct);
                    }
                }
                _logger.LogInformation($"{execDesc}check point，qProductList count: {qProductList.Count()}");
                if (qProductList.Count() > 0)
                {
                    foreach (var product in qProductList)
                    {
                        if (productIdList.Add(product.Id))
                        {
                            MilitaryProduct militaryProduct = null;
                            if (!string.IsNullOrEmpty(product.SN))
                            {
                                militaryProduct = _militaryProductRepository.Query().Where(x => x.SN.Equals(product.SN)).FirstOrDefault();
                            }
                            int? militaryLimit = null;
                            string CategoryNo = string.Empty;
                            if (militaryProduct != null)
                            {
                                militaryLimit = militaryProduct.MilitaryPointsYealyQuantity;
                                CategoryNo = militaryProduct.CategoryNo;
                            }

                            var mp = new MenuProductForm
                            {
                                ProductId = product.Id,
                                ProductBarCode = product.BarCode,
                                ProductName = product.Name,
                                MetaTitle = product.MetaTitle,
                                ThumbnailUrl = _mediaService.GetProductThumbnailUrl(product.Id),
                                SalePrice = (_externalApiService.GetActualPrice(product) ?? default),
                                OriginalPrice = (product.OriginalPrice ?? default),
                                MilitaryPointsYealyQuantity = militaryLimit
                            };

                            if (usersex.MemberType == 3)
                            {
                                if (!CategoryNo.Equals("A"))
                                {
                                    form.Add(mp);
                                }
                            }
                            else
                            {
                                form.Add(mp);
                            }
                        }
                    }
                }
                if (cProductList.Count() > 0)
                {
                    foreach (var product in cProductList)
                    {
                        if (cproductIdList.Add(product.Id))
                        {
                            MilitaryProduct militaryProduct = null;
                            if (!string.IsNullOrEmpty(product.SN))
                            {
                                militaryProduct = _militaryProductRepository.Query().Where(x => x.SN.Equals(product.SN)).FirstOrDefault();
                            }
                            int? militaryLimit = null;
                            string CategoryNo = string.Empty;
                            if (militaryProduct != null)
                            {
                                militaryLimit = militaryProduct.MilitaryPointsYealyQuantity;
                                CategoryNo = militaryProduct.CategoryNo;
                            }

                            var mp = new MenuProductForm
                            {
                                ProductId = product.Id,
                                ProductBarCode = product.BarCode,
                                ProductName = product.Name,
                                MetaTitle = product.MetaTitle,
                                ThumbnailUrl = _mediaService.GetProductThumbnailUrl(product.Id),
                                SalePrice = (_externalApiService.GetActualPrice(product) ?? default),
                                OriginalPrice = (product.OriginalPrice ?? default),
                                MilitaryPointsYealyQuantity = militaryLimit
                            };

                            if (usersex.MemberType == 3)
                            {
                                if (!CategoryNo.Equals("A"))
                                {
                                    childForm.Add(mp);
                                }
                            }
                            else
                            {
                                childForm.Add(mp);
                            }
                        }
                    }
                }
                res.Add("form", form);
                res.Add("childForm", childForm);
                return res;
            }
            else
            {
                return res;
            }
        }

        public Dictionary<string, List<MenuProductForm>> GetProductsByMenuPage(long menuId, long userid, int currentPage, int sortType, bool isQueryAll = false)
        {
            string execDesc = "查詢館別分頁商品";
            int pageSize = SimplConstants.PAGE_SIZE;      //一頁幾筆
            int skipCount = Math.Max((currentPage - 1), 0) * pageSize;      //過濾前面筆數
            _logger.LogInformation($"{execDesc}開始，參數 menuId: {menuId}, currentPage:{currentPage}, isQueryAll:{isQueryAll}");

            var res = new Dictionary<string, List<MenuProductForm>>();
            List<MenuProductForm> form = new List<MenuProductForm>();
            List<MenuProductForm> childForm = new List<MenuProductForm>();

            //查詢使用者相關屬性
            var usersex = _userSubDataRepository.Query().Where(x => x.UserId == userid).FirstOrDefault();
            List<int> userAllowedSaleType = _userProductAllowedRepository.Query().Where(x => x.MemberType == usersex.MemberType).Select(x => x.AllowedSaleType).ToList();

            var menu = _menuRepo.Query().Where(x => x.IsPublished).OrderBy(x => x.MenuRank).ThenBy(x => x.MenuLevel).ToList().Where(x => x.Id == menuId).FirstOrDefault();
            if (menu != null)
            {
                MenuForm menuform = null;
                menuform = MenuList(menu, new HashSet<long>());
                menuform.MenuList.Add(menuId);
                menuform.ChildItems = menuform.ChildItems.OrderBy(x => x.MenuRank).ThenBy(x => x.MenuLevel).ToList();
                //_logger.LogInformation($"{execDesc}check point，menuform: {JsonConvert.SerializeObject(menuform, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                if (menuform != null)
                {
                    HashSet<long> productIdList = new HashSet<long>();
                    HashSet<long> cproductIdList = new HashSet<long>();

                    // 館別商品
                    var menuProductList = _menuProductRepo.Query()
                        .Include(x => x.Menu)
                        .Include(x => x.Product)
                        .Where(x => menuform.MenuList.Contains(x.MenuId))
                        .OrderBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort)
                        .ToList();

                    // 子館別商品
                    var childMenuProductList = _menuProductRepo.Query()
                        .Include(x => x.Menu)
                        .Include(x => x.Product)
                        .Where(x => menuform.ChildMenuList.Contains(x.MenuId))
                        .OrderBy(x => x.Menu.MenuRank).ThenBy(x => x.Menu.ParentMenu.MenuLevel).ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort)
                        .ToList();

                    switch (sortType)
                    {
                        case 1:
                            //價格(高到低)
                            menuProductList = menuProductList.OrderByDescending(x => (_externalApiService.GetActualPrice(x.Product) ?? default))
                                .ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            childMenuProductList = childMenuProductList.OrderByDescending(x => (_externalApiService.GetActualPrice(x.Product) ?? default))
                                .ThenBy(x => x.Menu.MenuRank).ThenBy(x => x.Menu.ParentMenu.MenuLevel).ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            break;
                        case 2:
                            //價格(低到高)
                            menuProductList = menuProductList.OrderBy(x => (_externalApiService.GetActualPrice(x.Product) ?? default))
                                .ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            childMenuProductList = childMenuProductList.OrderBy(x => (_externalApiService.GetActualPrice(x.Product) ?? default))
                                .ThenBy(x => x.Menu.MenuRank).ThenBy(x => x.Menu.ParentMenu.MenuLevel).ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            break;
                        case 3:
                            //名稱
                            menuProductList = menuProductList.OrderBy(x => x.Product.MetaTitle)
                                .ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            childMenuProductList = childMenuProductList.OrderBy(x => x.Product.MetaTitle)
                                .ThenBy(x => x.Menu.MenuRank).ThenBy(x => x.Menu.ParentMenu.MenuLevel).ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            break;
                        case 4:
                            //名稱
                            menuProductList = menuProductList.OrderByDescending(x => x.Product.MetaTitle)
                                .ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            childMenuProductList = childMenuProductList.OrderByDescending(x => x.Product.MetaTitle)
                                .ThenBy(x => x.Menu.MenuRank).ThenBy(x => x.Menu.ParentMenu.MenuLevel).ThenBy(x => x.Menu.MenuLevel).ThenBy(x => x.Sort).ToList();
                            break;
                    }

                    List<long> pIdList = menuProductList.Select(item => item.ProductId).Distinct().ToList();
                    _logger.LogInformation($"{execDesc}check point, pIdList count: {pIdList.Count()}, list:{JsonConvert.SerializeObject(pIdList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    List<long> childPIdList = childMenuProductList.Select(item => item.ProductId).Distinct().ToList();
                    _logger.LogInformation($"{execDesc}check point, childPIdList count: {childPIdList.Count()}, list:{JsonConvert.SerializeObject(childPIdList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    //依照商品與館別關聯(MenuProductCombination)內的排序查詢商品
                    List<Product> qProductList = new List<Product>();
                    foreach (long pid in pIdList)
                    {
                        var qProduct = _productRepository.Query().Where(x => x.Id == pid && x.IsVisibleIndividually && x.IsPublished && userAllowedSaleType.Contains(x.AllowedSaleType)).FirstOrDefault();
                        if (qProduct != null)
                        {
                            qProductList.Add(qProduct);
                        }
                    }
                    //處理館別商品屬性與轉換物件
                    if (qProductList.Count() > 0)
                    {
                        //判斷是否有資料
                        if (skipCount < qProductList.Count())
                        {
                            qProductList = isQueryAll ? qProductList.Take(currentPage * pageSize).ToList() : qProductList.Skip(skipCount).Take(pageSize).ToList();
                            foreach (var product in qProductList)
                            {
                                if (productIdList.Add(product.Id))
                                {
                                    MilitaryProduct militaryProduct = null;
                                    if (!string.IsNullOrEmpty(product.SN))
                                    {
                                        militaryProduct = _militaryProductRepository.Query().Where(x => x.SN.Equals(product.SN)).FirstOrDefault();
                                    }
                                    int? militaryLimit = null;
                                    //string CategoryNo = string.Empty;
                                    if (militaryProduct != null)
                                    {
                                        militaryLimit = militaryProduct.MilitaryPointsYealyQuantity;
                                        //CategoryNo = militaryProduct.CategoryNo;
                                    }

                                    var mp = new MenuProductForm
                                    {
                                        ProductId = product.Id,
                                        ProductBarCode = product.BarCode,
                                        ProductName = product.Name,
                                        MetaTitle = product.MetaTitle,
                                        ThumbnailUrl = _mediaService.GetProductThumbnailUrl(product.Id),
                                        SalePrice = (_externalApiService.GetActualPrice(product) ?? default),
                                        OriginalPrice = (product.OriginalPrice ?? default),
                                        MilitaryPointsYealyQuantity = militaryLimit
                                    };
                                    form.Add(mp);

                                    #region 註解(軍眷不能看到A類)
                                    //if (usersex.MemberType == 3)
                                    //{
                                    //    if (!CategoryNo.Equals("A"))
                                    //    {
                                    //        form.Add(mp);
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    form.Add(mp);
                                    //}
                                    #endregion
                                }
                            }
                        }
                    }

                    //依照商品與館別關聯(MenuProductCombination)內的排序查詢商品
                    List<Product> cProductList = new List<Product>();
                    foreach (long pid in childPIdList)
                    {
                        var cProduct = _productRepository.Query().Where(x => x.Id == pid && x.IsVisibleIndividually && x.IsPublished && userAllowedSaleType.Contains(x.AllowedSaleType)).FirstOrDefault();
                        if (cProduct != null)
                        {
                            cProductList.Add(cProduct);
                        }
                    }

                    //處理子館別商品屬性與轉換物件
                    if (cProductList.Count() > 0)
                    {
                        //判斷是否有資料
                        if (skipCount < cProductList.Count())
                        {
                            cProductList = isQueryAll ? cProductList.Take(currentPage * pageSize).ToList() : cProductList.Skip(skipCount).Take(pageSize).ToList();
                            foreach (var product in cProductList)
                            {
                                if (cproductIdList.Add(product.Id))
                                {
                                    MilitaryProduct militaryProduct = null;
                                    if (!string.IsNullOrEmpty(product.SN))
                                    {
                                        militaryProduct = _militaryProductRepository.Query().Where(x => x.SN.Equals(product.SN)).FirstOrDefault();
                                    }
                                    int? militaryLimit = null;
                                    //string CategoryNo = string.Empty;
                                    if (militaryProduct != null)
                                    {
                                        militaryLimit = militaryProduct.MilitaryPointsYealyQuantity;
                                        //CategoryNo = militaryProduct.CategoryNo;
                                    }

                                    var mp = new MenuProductForm
                                    {
                                        ProductId = product.Id,
                                        ProductBarCode = product.BarCode,
                                        ProductName = product.Name,
                                        MetaTitle = product.MetaTitle,
                                        ThumbnailUrl = _mediaService.GetProductThumbnailUrl(product.Id),
                                        SalePrice = (_externalApiService.GetActualPrice(product) ?? default),
                                        OriginalPrice = (product.OriginalPrice ?? default),
                                        MilitaryPointsYealyQuantity = militaryLimit
                                    };
                                    childForm.Add(mp);

                                    #region 註解(軍眷不能看到A類)
                                    //if (usersex.MemberType == 3)
                                    //{
                                    //    if (!CategoryNo.Equals("A"))
                                    //    {
                                    //        childForm.Add(mp);
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    childForm.Add(mp);
                                    //}
                                    #endregion
                                }
                            }
                        }
                    }

                    res.Add("form", form);
                    res.Add("childForm", childForm);
                    return res;
                }
                else
                {
                    return res;
                }
            }
            else
            {
                return res;
            }
        }

        private MenuForm MenuList(Catalog_Menu menu, HashSet<long> childMenuIdList)
        {
            //_logger.LogInformation($"MenuList start, menuID:{menu.Id}, parentID:{menu.ParentMenuId}, menuName: {menu.MenuName}, RANK: {menu.MenuRank}, level: {menu.MenuLevel}");
            HashSet<long> menuIdList = new HashSet<long>();
            var MenuForm = new MenuForm
            {
                MenuId = menu.Id,
                MenuName = menu.MenuName,
                MenuRank = menu.MenuRank,
                MenuLevel = menu.MenuLevel,
                ParentMenuId = menu.ParentMenuId
            };

            var childMenus = menu.Children.Where(x => x.IsPublished).OrderBy(x => x.MenuRank).ThenBy(x => x.MenuLevel).ThenBy(x => x.Id).ToList();
            foreach (var childMenu in childMenus)
            {
                var childMenuItem = MenuList(childMenu, childMenuIdList);
                childMenuIdList.Add(childMenuItem.MenuId);
                MenuForm.AddChildItem(childMenuItem);
            }
            MenuForm.MenuList = menuIdList;
            MenuForm.ChildMenuList = childMenuIdList;
            return MenuForm;
        }

        /// <summary>
        /// 自動下架商品，不處理上架
        /// </summary>
        /// <returns></returns>
        public async Task<bool> AutoChangePublished()
        {
            string execDesc = "自動下架商品";
            _logger.LogInformation($"{execDesc}開始");
            bool success = false;
            //查詢商品
            var pList = await _productRepository.Query().Where(x => x.IsAutoRemove == true && x.IsPreOrder == false && x.IsVisibleIndividually == true).ToListAsync();
            _logger.LogInformation($"{execDesc}確認點，符合需要判斷自動下架條件共{pList.Count()}筆");
            List<Product> updateTargetList = new List<Product>();
            foreach (Product p in pList)
            {
                List<ProductOptionCombination> linkList = await _productOptionCombinationRepository.Query().Where(x => x.ParentProductId == p.Id && x.IsDisplay == true).ToListAsync();
                if (linkList.Count() == 0)
                {
                    //_logger.LogInformation($"BarCode：{p.BarCode}是子商品/非規格品");
                    ECSaleableQuantity ec = await _eCSaleableQuantityRepository.Query().Where(x => x.ProductId == p.Id).FirstOrDefaultAsync();
                    if (p.IsPublished && (ec == null || (ec != null && ec.SaleableQuantity <= 0)))
                    {
                        _logger.LogInformation($"BarCode：{p.BarCode}沒有庫存，原本為上架改為下架");
                        await _externalApiService.BackupProduct(p, LogInfoConstants.TYPE_API, LogInfoConstants.AUTO_CHANGE_PUBLISHED);
                        p.IsPublished = false;
                        updateTargetList.Add(p);
                    }
                }
                else
                {
                    //_logger.LogInformation($"BarCode：{p.BarCode}是父商品");
                    bool hasPuiblished = false;
                    foreach (ProductOptionCombination link in linkList)
                    {
                        if (link.ProductId != p.Id)
                        {
                            var childProduct = await _productRepository.Query().Where(x => x.Id == link.ProductId).FirstOrDefaultAsync();
                            if (childProduct != null)
                            {
                                if (childProduct.IsAutoRemove == true && childProduct.IsPreOrder == false)
                                {
                                    //_logger.LogInformation($"BarCode：{childProduct.BarCode}是{p.BarCode}的子商品");
                                    ECSaleableQuantity ec = await _eCSaleableQuantityRepository.Query().Where(x => x.ProductId == childProduct.Id).FirstOrDefaultAsync();
                                    if (childProduct.IsPublished)
                                    {
                                        if (ec == null || (ec != null && ec.SaleableQuantity <= 0))
                                        {
                                            _logger.LogInformation($"BarCode：{childProduct.BarCode}沒有庫存，原本為上架改為下架");
                                            await _externalApiService.BackupProduct(childProduct, LogInfoConstants.TYPE_API, LogInfoConstants.AUTO_CHANGE_PUBLISHED);
                                            childProduct.IsPublished = false;
                                            updateTargetList.Add(childProduct);
                                        }
                                        else
                                        {
                                            //有任何子商品不符合自動下架條件，則不處理父商品的下架
                                            hasPuiblished = true;
                                        }
                                    }
                                }
                                else
                                {
                                    //有任何子商品不符合自動下架條件，則不處理父商品的下架
                                    hasPuiblished = true;
                                }
                            }
                        }
                    }

                    if (hasPuiblished)
                    {
                        //_logger.LogInformation($"BarCode：{p.BarCode}有所屬的子商品狀態為上架，所以主商品上架狀態不變動");
                    }
                    else
                    {
                        List<long> idList = linkList.Select(x => x.ProductId).ToList();
                        List<ECSaleableQuantity> ecList = await _eCSaleableQuantityRepository.Query().Where(x => idList.Contains(x.ProductId)).ToListAsync();
                        int totalQuantity = 0;
                        foreach (ECSaleableQuantity ec in ecList)
                        {
                            totalQuantity = totalQuantity + ec.SaleableQuantity;
                        }

                        if (p.IsPublished && totalQuantity <= 0)
                        {
                            _logger.LogInformation($"BarCode：{p.BarCode}沒有庫存，原本為上架改為下架");
                            await _externalApiService.BackupProduct(p, LogInfoConstants.TYPE_API, LogInfoConstants.AUTO_CHANGE_PUBLISHED);
                            p.IsPublished = false;
                            updateTargetList.Add(p);
                        }
                    }
                }
            }

            if (updateTargetList.Count() != 0)
            {
                List<string> targetBarcodeList = updateTargetList.Select(x => x.BarCode).ToList();
                var result = String.Join(", ", targetBarcodeList.ToArray());
                _logger.LogInformation($"{execDesc}結束，自動下架共{updateTargetList.Count()}筆商品，下架商品編號:{result}。");
                await _productRepository.SaveChangesAsync();
            }
            else
            {
                _logger.LogInformation($"{execDesc}結束，此次無自動下架商品。");
            }
            success = true;
            await AutoChangeMenuPublish();
            return success;
        }

        /// <summary>
        /// 館別-自動上下架
        /// </summary>
        /// <returns></returns>
        public async Task AutoChangeMenuPublish()
        {
            try
            {
                _logger.LogInformation("館別 - 自動上下架 開始");
                var menuList = _menuRepo.Query().ToList();
                var pList = _productRepository.Query();
                var mpcList = _menuProductRepo.Query();

                //1.查詢不是最頂層的館別
                //var middleMenuList = menuList.Where(x => x.ParentMenuId != null)
                //                             .Select(x => x.Id)
                //                             .ToList();

                //2.查詢最底層的館別
                var lowMenuList = menuList.Where(cm1 => !menuList.Any(cm2 => cm2.ParentMenuId == cm1.Id)).ToList();


                //將要上架的館別放進一個updateMenuList
                List<Catalog_Menu> updateMenuList = new List<Catalog_Menu>(); //存放要update 成1的menu
                foreach (var menuId in lowMenuList)
                {
                    //先查詢MenuProductConbination得到對應的商品LIST
                    var mpc = mpcList.Where(x => x.MenuId == menuId.Id).Select(x => x.ProductId).ToList(); //查詢mpc
                    var pCount = 0;
                    //mpc 得到的pId list 判斷 pId是否符合條件，是pCount ++
                    foreach (var pId in mpc)
                    {
                        var p = pList.Where(x => x.Id == pId).FirstOrDefault();
                        if (p.IsPublished && p.IsVisibleIndividually)
                        {
                            pCount++;
                        }
                    }
                    //_logger.LogInformation($"menuId: {menuId.Id}:{pCount}");

                    //pCount > 0 表示該Menu要上架
                    if (pCount > 0)
                    {
                        updateMenuList.Add(menuId);

                        //從下往上找父層館別也要上架
                        var parentMenuId = menuId.ParentMenuId;
                        while (parentMenuId != null)
                        {
                            var parentMenu = menuList.Where(x => x.Id == parentMenuId).FirstOrDefault();//找爸爸

                            if (parentMenu != null)
                            {
                                // 檢查是否已經在 updateMenuList 中
                                if (!updateMenuList.Any(x => x.Id == parentMenu.Id))
                                {
                                    // 將父層目錄加入 updateMenuList
                                    updateMenuList.Add(parentMenu);
                                }

                                // 更新 parentMenuId 為父層目錄的 ParentMenuId，以便繼續往上查詢
                                parentMenuId = parentMenu.ParentMenuId;
                            }
                            else
                            {
                                // 若找不到父層目錄，結束查詢
                                parentMenuId = null;
                            }
                        }
                    }
                }
                _logger.LogInformation($"updateMenuList, count: {updateMenuList.Count}");
                List<string> onList = new List<string>();
                List<string> offList = new List<string>();
                //_logger.LogInformation($"總共更新{updateMenuList.Count}筆館別，更新開始");
                //在來將每個館別去對應updateMenuList 判斷是否上下架
                foreach (var menu in menuList)
                {
                    //判斷 menu 是否有在 udpateMenuList 裡面，有 更新isPublish = 1 ，沒有 isPublish = 0
                    if (updateMenuList.Contains(menu))
                    {
                        //如果原本是下架的館別要改上架
                        if (!menu.IsPublished)
                        {
                            _logger.LogInformation($"更新前；館別ID:{menu.Id}, 館別名稱:{menu.MenuName}, 是否上架:{menu.IsPublished}, 上次更新時間:{menu.LatestUpdatedOn}");
                            menu.IsPublished = true;
                            menu.LatestUpdatedOn = DateTime.Now;
                            menu.LatestUpdatedById = 10;
                            _logger.LogInformation($"更新後；館別ID:{menu.Id}, 館別名稱:{menu.MenuName}, 是否上架:{menu.IsPublished}, 上次更新時間:{menu.LatestUpdatedOn}");
                            onList.Add(menu.Id.ToString());
                        }
                    }
                    else
                    {
                        //如果原本是上架的館別要下架
                        if (menu.IsPublished)
                        {
                            _logger.LogInformation($"更新前；館別ID:{menu.Id}, 館別名稱:{menu.MenuName}, 是否上架:{menu.IsPublished}, 上次更新時間:{menu.LatestUpdatedOn}");
                            menu.IsPublished = false;
                            menu.LatestUpdatedOn = DateTime.Now;
                            menu.LatestUpdatedById = 10;
                            _logger.LogInformation($"更新後；館別ID:{menu.Id}, 館別名稱:{menu.MenuName}, 是否上架:{menu.IsPublished}, 上次更新時間:{menu.LatestUpdatedOn}");
                            offList.Add(menu.Id.ToString());
                        }
                    }
                    //_logger.LogInformation($"ID: {menu.Id}, isPublished: {menu.IsPublished}");
                }
                _logger.LogInformation($"自動上架館別，共{onList.Count}筆，上架編號編號：{String.Join(", ", onList.ToArray())}");
                _logger.LogInformation($"自動下架館別，共{offList.Count}筆，下架編號編號：{String.Join(", ", offList.ToArray())}");
                _logger.LogInformation("館別 - 自動上下架 結束");
                _menuRepo.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ex:{ex}");
            }
        }

        public async Task<string> SaveFile(IFormFile file, string folderName)
        {
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
            string newFileName = GetNewFileName(file);
            await _mediaService.SaveMediaAsync(file.OpenReadStream(), newFileName, file.ContentType, folderName);
            return newFileName;
        }

        public string GetNewFileName(IFormFile file)
        {
            // 解析原始檔案名稱
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');

            // 取得副檔名
            var fileExtension = System.IO.Path.GetExtension(originalFileName);

            // 去除副檔名的原始檔案名稱
            var fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(originalFileName);

            // 取得當前時間並格式化為所需的時間戳記
            var timeStamp = DateTime.Now.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);

            // 結合原始檔案名稱與時間戳記
            var newFileName = $"{fileNameWithoutExtension}_{timeStamp}{fileExtension}";

            return newFileName;
        }

        #region 匯入商品金額異動
        /// <summary>
        /// 匯入商品金額異動檔案
        /// </summary>
        public async Task<IActionResult> ImportPriceExcelAsync(IFormFile file)
        {
            string execDesc = "匯入商品金額異動";
            _logger.LogInformation($"{execDesc}開始");

            if (file == null || file.Length == 0)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "無上傳的檔案",
                });
            }

            DateTime now = DateTime.Now;
            var user = _workContext.GetCurrentUser();
            long userId = user.Result.Id;
            string userIp = _workContext.GetUserIp();

            NPOI.SS.UserModel.DataFormatter formatter = new NPOI.SS.UserModel.DataFormatter(CultureInfo.InvariantCulture);

            List<Dictionary<string, object>> beforeData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> afterData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> operationData = new List<Dictionary<string, object>>();
            List<ImportPriceData> priceDataList = new List<ImportPriceData>();
            var productList = _productRepository.Query();
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream); //上傳文件copy到stream
                stream.Position = 0; //重置stream的位置

                //創建 Excel 
                XSSFWorkbook workbook;
                try
                {
                    workbook = new XSSFWorkbook(stream);
                }
                catch (Exception ex)
                {
                    _logger.LogError("創建 Excel 發生錯誤", ex);
                    return new JsonResult(new
                    {
                        success = false,
                        message = $"{execDesc} 發生錯誤，ex:{ex}"
                    });
                }

                Dictionary<string, string> errMsg = new Dictionary<string, string>(); //建一個錯誤的dic
                errMsg.Add($"貨號", "錯誤原因");

                var sheet = workbook.GetSheetAt(0); //取得第一個工作表
                var rowCount = sheet.PhysicalNumberOfRows; //取得Excel總行數
                _logger.LogInformation($"{execDesc} 確認點，總共{rowCount}行");

                Dictionary<int, string> columnDict = new() {
                    { 0, "項次" }, { 1, "貨號" }, { 2, "原價" }, { 3, "售價" }, { 4, "特價" }
                };
                Dictionary<int, string> jsonDict = new() {
                    { 0, "ItemNo" }, { 1, "BarCode" }, { 2, "OriginalPrice" }, { 3, "SalePrice" }, { 4, "SpecialPrice" }
                };

                #region 上傳資料檢查
                for (int row = 1; row < rowCount; row++)
                {
                    var currentRow = sheet.GetRow(row); //取得行資料
                    if (currentRow == null) continue;
                    Dictionary<string, object> objDict = new();

                    var cellCount = 5;//一共5個欄位
                    for (int col = 1; col < cellCount; col++)
                    {
                        if (!columnDict.ContainsKey(col)) { continue; }
                        ICell cell = currentRow.GetCell(col);
                        string propName = jsonDict[col];
                        switch (cell.CellType)
                        {
                            case CellType.Blank:
                            case CellType.String:
                                string str = cell.StringCellValue.Trim();
                                objDict.Add(propName, str);
                                break;

                            case CellType.Numeric:
                                double num = cell.NumericCellValue;
                                objDict.Add(propName, (decimal)num);
                                //_logger.LogInformation($"{execDesc}確認點，num:{num}");
                                break;
                        }
                    }

                    ImportPriceData objImportDetail = JsonConvert.DeserializeObject<ImportPriceData>(JsonConvert.SerializeObject(objDict, Formatting.None));

                    string barcode = objImportDetail.BarCode;
                    if (string.IsNullOrEmpty(objImportDetail.BarCode))
                    {
                        errMsg.Add($"{barcode}", $"貨號必須有值");
                    }
                    else
                    {
                        var p = productList.Where(x => x.BarCode == barcode).FirstOrDefault();
                        if (p == null)
                        {
                            _logger.LogWarning($"此貨號不在資料庫中，BarCode:{barcode}");
                            errMsg.Add($"{barcode}", $"此貨號不在資料庫中");
                        }

                        #region 原價檢查
                        if (objImportDetail.OriginalPrice.HasValue)
                        {
                            decimal originalPrice = objImportDetail.OriginalPrice.Value;
                            if (originalPrice < 0)
                            {
                                _logger.LogWarning("原價小於0");
                                if (errMsg.TryGetValue($"{barcode}", out string error))
                                {
                                    errMsg[$"{barcode}"] = error + $"，原價必須大於/等於0";
                                }
                                else
                                {
                                    errMsg.Add($"{barcode}", $"原價必須大於/等於0");
                                }
                            }

                        }
                        else
                        {
                            if (errMsg.TryGetValue($"{barcode}", out string error))
                            {
                                errMsg[$"{barcode}"] = error + $"，原價必須有值";
                            }
                            else
                            {
                                errMsg.Add($"{barcode}", $"原價必須有值");
                            }
                        }
                        #endregion

                        #region 售價檢查
                        if (objImportDetail.SalePrice.HasValue)
                        {
                            decimal salePrice = objImportDetail.SalePrice.Value;
                            if (salePrice < 0)
                            {
                                _logger.LogWarning("售價小於0");
                                if (errMsg.TryGetValue($"{barcode}", out string error))
                                {
                                    errMsg[$"{barcode}"] = error + $"，售價必須大於/等於0";
                                }
                                else
                                {
                                    errMsg.Add($"{barcode}", $"售價必須大於/等於0");
                                }
                            }
                        }
                        else
                        {
                            if (errMsg.TryGetValue($"{barcode}", out string error))
                            {
                                errMsg[$"{barcode}"] = error + $"，售價必須有值";
                            }
                            else
                            {
                                errMsg.Add($"{barcode}", $"售價必須有值");
                            }
                        }
                        #endregion

                        #region 特價檢查
                        if (objImportDetail.SalePrice.HasValue)
                        {
                            decimal specialPrice = objImportDetail.SpecialPrice.Value;
                            if (specialPrice < 0)
                            {
                                _logger.LogWarning("售價小於0");
                                if (errMsg.TryGetValue($"{barcode}", out string error))
                                {
                                    errMsg[$"{barcode}"] = error + $"，特價必須大於/等於0";
                                }
                                else
                                {
                                    errMsg.Add($"{barcode}", $"特價必須大於/等於0");
                                }
                            }
                        }
                        else
                        {
                            if (errMsg.TryGetValue($"{barcode}", out string error))
                            {
                                errMsg[$"{barcode}"] = error + $"，特價必須有值";
                            }
                            else
                            {
                                errMsg.Add($"{barcode}", $"特價必須有值");
                            }
                        }
                        #endregion

                        priceDataList.Add(objImportDetail);
                    }
                }
                #endregion

                #region 有錯誤訊息回傳明細excel
                if (errMsg.Count > 1)
                {
                    //有錯誤訊息就不insert資料進DB，return 一個錯誤的excel明細
                    using (XSSFWorkbook errorWorkbook = createErrorExcel(errMsg))
                    {
                        using (var excelDatas = new MemoryStream())
                        {
                            errorWorkbook.Write(excelDatas);
                            return new FileContentResult(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                            {
                                FileDownloadName = "Errors.xlsx"
                            };
                        }
                    }
                }
                #endregion
            }

            try
            {
                _logger.LogInformation($"{execDesc}確認點，資料寫入DB開始時間:{DateTime.Now}");
                #region 資料寫入DB
                using (var transaction = _productRepository.BeginTransaction())
                {
                    foreach(var importData in priceDataList)
                    {
                        string productBarcode = importData.BarCode;
                        var productData = productList.Where(x => x.BarCode == productBarcode).FirstOrDefault();
                        if (productData != null) 
                        {
                            #region 系統操作紀錄(operationData, beforeData)
                            // operationData
                            var tempOperationData = new Dictionary<string, object>
                            {
                                { "BarCode", productData.BarCode }
                            };
                            operationData.Add(tempOperationData);

                            // beforeData
                            var tempBeforeData = new Dictionary<string, object>
                                {
                                    { "BarCode", productData.BarCode  },
                                    { "OriginalPrice",  productData.OriginalPrice},
                                    { "SalePrice", productData.SalePrice},
                                    { "SpecialPrice", productData.SpecialPrice}
                                };
                            beforeData.Add(tempBeforeData);
                            #endregion

                            // 備份商品資料
                            await _externalApiService.BackupProduct(productData, LogInfoConstants.BACKGROUND, LogInfoConstants.UPDATE_PRODUCTPRICE);

                            productData.OriginalPrice = importData.OriginalPrice;
                            productData.SalePrice = importData.SalePrice;
                            productData.SpecialPrice = importData.SpecialPrice;
                            
                            // 系統操作紀錄afterData
                            var tempAfterData = new Dictionary<string, object>
                               {
                                    { "BarCode", productBarcode },
                                    { "OriginalPrice",  importData.OriginalPrice},
                                    { "SalePrice", importData.SalePrice},
                                    { "SpecialPrice", importData.SpecialPrice}
                                }; 
                            afterData.Add(tempAfterData);
                        }
                    }

                    #region 系統操作紀錄
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = userId,
                        OperationType = OperationType.IMPORT,
                        FunctionId = FunctionConstants.PRODUCT,
                        OperationTable = $"{DataBaseConstants.CATALOG_PRODUCT}",
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = priceDataList.Count,
                        OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        UserIp = userIp,
                        OperationTime = now
                    };

                    _systemOperationLogRepository.Add(sol);
                    _systemOperationLogRepository.SaveChanges();
                    #endregion

                    transaction.Commit();
                }
                #endregion

                _logger.LogInformation($"{execDesc}結束");
                return new JsonResult(new
                {
                    success = true,
                    message = "上傳成功"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生異常");
                return new JsonResult(new
                {
                    success = true,
                    message = $"{execDesc}失敗，發生異常"
                }); 
            }
        }

        private XSSFWorkbook createErrorExcel(Dictionary<string, string> errorData)
        {
            XSSFWorkbook errorWorkbook = new XSSFWorkbook();
            ISheet errorSheet = errorWorkbook.CreateSheet("Errors");
            errorSheet.SetColumnWidth(0, 50 * 256);
            errorSheet.SetColumnWidth(1, 35 * 256);

            int rowIndex = 0;
            foreach (var kvp in errorData)
            {
                IRow errorRow = errorSheet.CreateRow(rowIndex);
                errorRow.CreateCell(0).SetCellValue(kvp.Key);
                errorRow.CreateCell(1).SetCellValue(kvp.Value);
                rowIndex++;
            }

            return errorWorkbook;
        }

        #endregion

        public async Task<IActionResult> ImportMenuExcelAsync(IFormFile file)
        {
            string execDesc = "匯入商品館別異動";
            _logger.LogInformation($"{execDesc}開始");

            if (file == null || file.Length == 0)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "無上傳的檔案",
                });
            }

            DateTime now = DateTime.Now;
            var user = _workContext.GetCurrentUser();
            long userId = user.Result.Id;
            string userIp = _workContext.GetUserIp();

            List<Dictionary<string, object>> beforeData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> afterData = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> operationData = new List<Dictionary<string, object>>();
            List<ImportMainMenuData> menuDataList = new List<ImportMainMenuData>();
            List<MenuProductCombination> mpcList = new List<MenuProductCombination>();
            List<Dictionary<string, object>> mpcOperationData = new List<Dictionary<string, object>>();
            var menuList = _menuRepo.Query();
            var middleMenuList = menuList.Where(x => x.ParentMenuId != null).Select(x => x.Id).ToList();
            var lowMenuList = menuList.Where(x => x.ParentMenuId != null && middleMenuList.Contains(x.ParentMenuId.Value)).ToList();
            var productList = _productRepository.Query();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream); //上傳文件copy到stream
                stream.Position = 0; //重置stream的位置

                //創建 Excel 
                XSSFWorkbook workbook;
                try
                {
                    workbook = new XSSFWorkbook(stream);
                }
                catch (Exception ex)
                {
                    _logger.LogError("創建 Excel 發生錯誤", ex);
                    return new JsonResult(new
                    {
                        success = false,
                        message = $"{execDesc} 發生錯誤，ex:{ex}"
                    });
                }

                Dictionary<string, string> errMsg = new Dictionary<string, string>(); //建一個錯誤的dic
                errMsg.Add($"貨號", "錯誤原因");

                var sheet = workbook.GetSheetAt(0); //取得第一個工作表
                var rowCount = sheet.PhysicalNumberOfRows; //取得Excel總行數
                _logger.LogInformation($"{execDesc} 確認點，總共{rowCount}行");

                Dictionary<int, string> columnDict = new() {
                    { 0, "項次" }, { 1, "貨號" }, { 2, "主館別ID" }
                };
                Dictionary<int, string> jsonDict = new() {
                    { 0, "ItemNo" }, { 1, "BarCode" }, { 2, "MainMenuId" }
                };

                #region 上傳資料檢查
                for (int row = 1; row < rowCount; row++)
                {
                    var currentRow = sheet.GetRow(row); //取得行資料
                    if (currentRow == null) continue;
                    Dictionary<string, object> objDict = new();

                    var cellCount = 3;//一共5個欄位
                    for (int col = 1; col < cellCount; col++)
                    {
                        if (!columnDict.ContainsKey(col)) { continue; }
                        ICell cell = currentRow.GetCell(col);
                        string propName = jsonDict[col];
                        switch (cell.CellType)
                        {
                            case CellType.Blank:
                            case CellType.String:
                                string str = cell.StringCellValue.Trim();
                                objDict.Add(propName, str);
                                break;

                            case CellType.Numeric:
                                double num = cell.NumericCellValue;
                                objDict.Add(propName, (long)num);
                                //_logger.LogInformation($"{execDesc}確認點，num:{num}");
                                break;
                        }
                    }

                    ImportMainMenuData objImportDetail = JsonConvert.DeserializeObject<ImportMainMenuData>(JsonConvert.SerializeObject(objDict, Formatting.None));

                    string barcode = objImportDetail.BarCode;
                    if (string.IsNullOrEmpty(objImportDetail.BarCode))
                    {
                        errMsg.Add($"{barcode}", $"貨號必須有值");
                    }
                    else
                    {
                        var p = productList.Where(x => x.BarCode == barcode).FirstOrDefault();
                        if (p == null)
                        {
                            _logger.LogWarning($"此貨號不在資料庫中，BarCode:{barcode}");
                            errMsg.Add($"{barcode}", $"此貨號不在資料庫中");
                        }

                        if (menuDataList.Where(x => x.BarCode == barcode).Any())
                        {
                            if (errMsg.TryGetValue($"{barcode}", out string error))
                            {
                                errMsg[$"{barcode}"] = error + $"，此貨號於檔案內已重複";
                            }
                            else
                            {
                                errMsg.Add($"{barcode}", $"此貨號於檔案內已重複");
                            }
                        }

                        long mainMenu = objImportDetail.MainMenuId;
                        var m = lowMenuList.Where(x => x.Id == mainMenu).FirstOrDefault();
                        if (m == null)
                        {
                            if (errMsg.TryGetValue($"{barcode}", out string error))
                            {
                                errMsg[$"{barcode}"] = error + $"，主館別ID[{mainMenu}]非最下層館別";
                            }
                            else
                            {
                                errMsg.Add($"{barcode}", $"主館別ID[{mainMenu}]非最下層館別");
                            }
                        }
                    }
                    menuDataList.Add(objImportDetail);
                }
                #endregion

                #region 有錯誤訊息回傳明細excel
                if (errMsg.Count > 1)
                {
                    //有錯誤訊息就不insert資料進DB，return 一個錯誤的excel明細
                    using (XSSFWorkbook errorWorkbook = createErrorExcel(errMsg))
                    {
                        using (var excelDatas = new MemoryStream())
                        {
                            errorWorkbook.Write(excelDatas);
                            return new FileContentResult(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                            {
                                FileDownloadName = "Errors.xlsx"
                            };
                        }
                    }
                }
                #endregion
            }
            try
            {
                _logger.LogInformation($"{execDesc}確認點，資料寫入DB開始時間:{DateTime.Now}");
                #region 資料寫入DB
                using (var transaction = _productRepository.BeginTransaction())
                {
                    foreach (var importData in menuDataList)
                    {
                        string productBarcode = importData.BarCode;
                        long menuId = importData.MainMenuId;
                        var productData = productList.Where(x => x.BarCode == productBarcode).FirstOrDefault();
                        if (productData != null)
                        {
                            #region 系統操作紀錄(operationData, beforeData)
                            // operationData
                            var tempOperationData = new Dictionary<string, object>
                            {
                                { "BarCode", productData.BarCode }
                            };
                            operationData.Add(tempOperationData);

                            // beforeData
                            var tempBeforeData = new Dictionary<string, object>
                                {
                                    { "BarCode", productData.BarCode  },
                                    { "MainMenuId",  productData.MainMenuId}
                                };
                            beforeData.Add(tempBeforeData);
                            #endregion

                            // 備份商品資料
                            await _externalApiService.BackupProduct(productData, LogInfoConstants.BACKGROUND, LogInfoConstants.UPDATE_PRODUCTMAINMENU);

                            productData.MainMenuId = menuId;
                            productData.LatestUpdatedOn = now;
                            productData.LatestUpdatedById = userId;

                            var mpc = _menuProductRepo.Query().Where(x => x.MenuId == menuId).OrderBy(x => x.Sort).ToList();
                            var pIdList = mpc.Select(x => x.ProductId).ToList();
                            if (!pIdList.Contains(productData.Id))
                            {
                                MenuProductCombination menuProduct = new MenuProductCombination
                                 {
                                     ProductId = productData.Id,
                                     MenuId = menuId,
                                     Sort = (mpc.Count == 0 ? 1 : mpc.Max(x => x.Sort) + 1),
                                     CreatedById = userId,
                                     CreatedOn = now,
                                     LatestUpdatedById = userId,
                                     LatestUpdatedOn = now
                                 };
                                mpcList.Add(menuProduct);
                                Dictionary<string, object> mpcOperation = new Dictionary<string, object>
                                {
                                    { "MenuId", menuId },
                                    { "ProductId", productData.Id }
                                };
                                mpcOperationData.Add(mpcOperation);
                            }
                            

                            // 系統操作紀錄afterData
                            var tempAfterData = new Dictionary<string, object>
                               {
                                    { "BarCode", productBarcode },
                                    { "MainMenuId",  importData.MainMenuId}
                                };
                            afterData.Add(tempAfterData);
                        }
                    }

                    #region 系統操作紀錄
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = userId,
                        OperationType = OperationType.IMPORT,
                        FunctionId = FunctionConstants.PRODUCT,
                        OperationTable = DataBaseConstants.CATALOG_PRODUCT,
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = menuDataList.Count,
                        OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        UserIp = userIp,
                        OperationTime = now
                    };

                    // 補menuproductioncombination系統操作紀錄
                    if(mpcOperationData.Count > 0)
                    {
                        SystemOperationLog mpcSol = new SystemOperationLog
                        {
                            SystemType = 2,
                            UserId = userId,
                            OperationType = OperationType.ADD,
                            FunctionId = FunctionConstants.PRODUCT,
                            OperationTable = DataBaseConstants.CATALOG_MENUPRODUCTCOMBINATION,
                            OperationData = JsonConvert.SerializeObject(mpcOperationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            OperationDataCount = mpcOperationData.Count,
                            UserIp = userIp,
                            OperationTime = now
                        };
                        _systemOperationLogRepository.Add(mpcSol);
                    }
                    

                    _menuProductRepo.AddRange(mpcList);
                    _systemOperationLogRepository.Add(sol);
                    
                    _systemOperationLogRepository.SaveChanges();
                    #endregion

                    transaction.Commit();
                }
                #endregion

                _logger.LogInformation($"{execDesc}結束");
                return new JsonResult(new
                {
                    success = true,
                    message = "上傳成功"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生異常");
                return new JsonResult(new
                {
                    success = true,
                    message = $"{execDesc}失敗，發生異常"
                });
            }
        }
        public List<LowerMenu> GetLowerMenu()
        {
            var menuList = _menuRepo.Query();
            var middleMenuList = menuList.Where(x => x.ParentMenuId != null).Select(x => x.Id).ToList();
            var lowMenuList = menuList.Where(x => x.ParentMenuId != null && middleMenuList.Contains(x.ParentMenuId.Value)).ToList();
            List<LowerMenu> list = new List<LowerMenu>();

            foreach (var menu in lowMenuList)
            {
                Dictionary<string, object> menuDict = new Dictionary<string, object>();
                List<ProductsByMenu> menulist = new List<ProductsByMenu>();

                bool hasParent = menu.ParentMenuId == null ? false : true;
                long pid = menu.ParentMenuId == null ? 0 : menu.ParentMenuId.Value;
                while (hasParent)
                {
                    var pmenu = _menuRepo.Query().FirstOrDefault(x => x.Id == pid);
                    if (pmenu != null)
                    {

                        ProductsByMenu ParentProductsMenu = new ProductsByMenu
                        {
                            MenuId = pmenu.Id,
                            ParentMenuId = pmenu.ParentMenuId,
                            MenuName = pmenu.MenuName
                        };
                        menulist.Add(ParentProductsMenu);
                        hasParent = pmenu.ParentMenuId == null ? false : true;
                        pid = pmenu.ParentMenuId == null ? 0 : pmenu.ParentMenuId.Value;
                    }
                    else
                    {
                        hasParent = false;
                    }
                }
                menulist.Reverse();
                
                string menuNameString = string.Join(">>", menulist.Select(m => m.MenuName));
                string wholeMenuName = $"{menu.Id}-{menu.MenuName}({menuNameString})";
                LowerMenu lowerMenu = new LowerMenu
                {
                    MenuId = menu.Id,
                    MenuName = wholeMenuName
                };

                list.Add(lowerMenu);
            }
            return list;
        }

        public async Task<Dictionary<string, object>> UpdateProductMainMenuIdBackend(UpdateProductMenuId form)
        {
            Dictionary<string, object> res = new Dictionary<string, object>();
            bool success = false;
            string message = string.Empty;
            string execDesc = "後臺-更新商品主館別";
            _logger.LogInformation($"{execDesc}[SERVICE]開始");
            try
            {
                DateTime now = DateTime.Now;
                var user = _workContext.GetCurrentUser();
                long userId = user.Result.Id;
                string userIp = _workContext.GetUserIp();
                string barcode = form.BarCode;
                long menuId = form.MenuId;
                Dictionary<string, object> beforeData = new Dictionary<string, object>();
                Dictionary<string, object> afterData = new Dictionary<string, object>();
                Dictionary<string, object> operationData = new Dictionary<string, object>();
                Dictionary<string, object> mpcOperationData = new Dictionary<string, object>();

                var menuList = _menuRepo.Query();
                var middleMenuList = menuList.Where(x => x.ParentMenuId != null).Select(x => x.Id).ToList();
                var lowMenuList = menuList.Where(x => x.ParentMenuId != null && middleMenuList.Contains(x.ParentMenuId.Value)).Select(x => x.Id).ToList();
                var product = _productRepository.Query().Where(x => x.BarCode == barcode).FirstOrDefault();

                if (product == null)
                {
                    success = false;
                    message = $"貨號[{barcode}]查詢不到商品";
                }
                else
                {
                    if (!lowMenuList.Contains(menuId))
                    {
                        success = false;
                        message = $"館別ID[{menuId}]非最下層館別";
                    }
                    else
                    {
                        #region 系統操作紀錄(operationData, beforeData)
                        // operationData
                        operationData.Add("BarCode", product.BarCode);

                        // beforeData
                        beforeData.Add("BarCode", product.BarCode);
                        beforeData.Add("MainMenuId", product.MainMenuId);
                        #endregion
                        await _externalApiService.BackupProduct(product, LogInfoConstants.BACKGROUND, LogInfoConstants.UPDATE_PRODUCTMAINMENU);

                        product.LatestUpdatedOn = now;
                        product.LatestUpdatedById = userId;
                        product.MainMenuId = menuId;

                        var mpc = _menuProductRepo.Query().Where(x => x.MenuId == menuId).OrderBy(x => x.Sort).ToList();
                        var pIdList = mpc.Select(x => x.ProductId).ToList();
                        if (!pIdList.Contains(product.Id))
                        {
                            MenuProductCombination menuProduct = new MenuProductCombination
                            {
                                ProductId = product.Id,
                                MenuId = menuId,
                                Sort = (mpc.Count == 0 ? 1 : mpc.Max(x => x.Sort) + 1),
                                CreatedById = userId,
                                CreatedOn = now,
                                LatestUpdatedById = userId,
                                LatestUpdatedOn = now
                            };
                            _menuProductRepo.Add(menuProduct);
                            Dictionary<string, object> mpcOperation = new Dictionary<string, object>
                            {
                                { "MenuId", menuId },
                                { "ProductId", product.Id }
                            };
                            SystemOperationLog mpcSol = new SystemOperationLog
                            {
                                SystemType = 2,
                                UserId = userId,
                                OperationType = OperationType.ADD,
                                FunctionId = FunctionConstants.PRODUCT,
                                OperationTable = DataBaseConstants.CATALOG_MENUPRODUCTCOMBINATION,
                                OperationData = JsonConvert.SerializeObject(mpcOperation, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                OperationDataCount = 1,
                                UserIp = userIp,
                                OperationTime = now
                            };
                            _systemOperationLogRepository.Add(mpcSol);

                        }

                        afterData.Add("BarCode", product.BarCode);
                        afterData.Add("MainMenuId", menuId);
                        SystemOperationLog sol = new SystemOperationLog
                        {
                            SystemType = 2,
                            UserId = userId,
                            OperationType = OperationType.MODIFY,
                            FunctionId = FunctionConstants.PRODUCT,
                            OperationTable = DataBaseConstants.CATALOG_PRODUCT,
                            OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            OperationDataCount = 1,
                            OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            UserIp = userIp,
                            OperationTime = now
                        };
                        _systemOperationLogRepository.Add(sol);
                        _systemOperationLogRepository.SaveChanges();

                        success = true;
                        message = "主館別已更新";
                    }
                }

            }
            catch(Exception ex)
            {
                _logger.LogInformation($"{execDesc}[SEVICE]，發生錯誤");
                message = $"{execDesc}，發生錯誤";
            }
            
            res.Add("success", success);
            res.Add("message", message);
            return res;
        }

        public async Task<IWorkbook> ExportProductList(List<ExportProductForm> productList)
        {
            string exeDesc = "商品資料匯出Excel";
            _logger.LogInformation($"{exeDesc} 開始");

            #region excel 宣告設定
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet productSheet = workbook.CreateSheet("商品資料匯出");
            // Font
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";
            // FontBold
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = false;
            fontBold.FontHeightInPoints = 14;
            fontBold.FontName = "標楷體";
            // Border
            ICellStyle styleBorder = workbook.CreateCellStyle();
            styleBorder.BorderTop = BorderStyle.Thin;
            styleBorder.BorderRight = BorderStyle.Thin;
            styleBorder.BorderBottom = BorderStyle.Thin;
            styleBorder.BorderLeft = BorderStyle.Thin;
            // Style
            ICellStyle style = workbook.CreateCellStyle();
            style.CloneStyleFrom(styleBorder);
            style.SetFont(font);
            style.VerticalAlignment = VerticalAlignment.Center;
            // StyleTitle
            ICellStyle styleTitle = workbook.CreateCellStyle();
            styleTitle.CloneStyleFrom(style);
            styleTitle.SetFont(fontBold);
            styleTitle.Alignment = HorizontalAlignment.Center;
            // StyleCenter
            ICellStyle styleCenter = workbook.CreateCellStyle();
            styleCenter.CloneStyleFrom(style);
            styleCenter.Alignment = HorizontalAlignment.Center;

            IRow productRow;
            ICell productCell;
            int productRowIndex = default;
            productRow = productSheet.CreateRow(productRowIndex++);
            #endregion

            //_logger.LogInformation($"{exeDesc} 確認點，填入標頭以及設定欄位寬度");
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { 0, "商品名稱" }, { 1, "商品條碼" }, { 2, "EC庫存" } })
            {
                int key = dict.Key;
                productCell = productRow.CreateCell(dict.Key);
                productCell.SetCellValue(dict.Value);
                productCell.CellStyle = styleTitle;
            }
            int[] width = { 35, 15, 15 };
            for (int c = 0; c <= 2; c++)
            {
                productSheet.SetColumnWidth(c, width[c] * 256);
            }
            
            //_logger.LogInformation($"{exeDesc} 確認點，填入資料");
            Dictionary<int, string> productListDict;
            foreach (var product in productList)
            {
                productListDict = new() {
                            { 0, product.Name ?? string.Empty},
                            { 1, product.Barcode ?? string.Empty },
                            { 2, product.SaleableQuantity.ToString() ?? string.Empty }
                        };
                productRow = productSheet.CreateRow(productRowIndex++);
                foreach (KeyValuePair<int, string> dict in productListDict)
                {
                    int key = dict.Key;
                    productCell = productRow.CreateCell(key);
                    productCell.SetCellValue(dict.Value);
                    productCell.CellStyle = (style);
                }
            }
            _logger.LogInformation($"{exeDesc} 確認點，填入完畢，回傳");
            return workbook;
        }
    }
}
