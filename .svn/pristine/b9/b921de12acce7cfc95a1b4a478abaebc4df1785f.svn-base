using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Helpers;
using SimplCommerce.Infrastructure.Web.SmartTable;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.Controllers
{
    [Area("Catalog")]
    [Route("api/products")]
    public class ProductApiController : Controller
    {
        private readonly IMediaService _mediaService;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<ProductCategory> _productCategoryRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<ProductOptionValue> _productOptionValueRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IProductService _productService;
        private readonly IRepository<ProductMedia> _productMediaRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<MenuCategoryCombination> _menuCategoryRepo;
        private readonly IRepository<MenuProductCombination> _menuProductRepo;
        private readonly IRepository<Catalog_Menu> _catalogMenuRepository;
        private readonly ILogger _logger;
        private readonly IRepository<ProductFile> _productFileRepository;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<ProductOption> _productOptionRepository;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;
        private readonly IRepository<EcPreOrderQuantity> _ecPreOrderQuantityRepository;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IRepository<ProductAllowedSaleType> _productAllowedSaleTypeRepository;
        private readonly ICatalogService _catalogService;


        public ProductApiController(
            IRepository<Product> productRepository,
            IMediaService mediaService,
            IProductService productService,
            IRepository<ProductLink> productLinkRepository,
            IRepository<ProductCategory> productCategoryRepository,
            IRepository<ProductOptionValue> productOptionValueRepository,
            IRepository<ProductAttributeValue> productAttributeValueRepository,
            IRepository<ProductMedia> productMediaRepository,
            IWorkContext workContext,
            IRepository<MenuCategoryCombination> menuCategoryRepo,
            IRepository<MenuProductCombination> menuProductRepo,
            IRepository<Catalog_Menu> catalogMenuRepository,
            IRepository<ProductFile> productFileRepository,
            ILoggerFactory loggerFactory,
            IRepository<ECSaleableQuantity> eCSaleableQuantityRepository,
            IRepository<MilitaryProduct> militaryProductRepository,
            IRepository<Category> categoryRepository,
            IRepository<ProductOption> productOptionRepository,
            IRepository<ProductOptionCombination> productOptionCombinationRepository,
            IRepository<EcPreOrderQuantity> ecPreOrderQuantityRepository,
            IApiLogService apiLogServiceRepository,
            IRepository<ProductAllowedSaleType> productAllowedSaleTypeRepository,
            ICatalogService catalogService
            )
        {
            _productRepository = productRepository;
            _mediaService = mediaService;
            _productService = productService;
            _productLinkRepository = productLinkRepository;
            _productCategoryRepository = productCategoryRepository;
            _productOptionValueRepository = productOptionValueRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _productMediaRepository = productMediaRepository;
            _workContext = workContext;
            _menuCategoryRepo = menuCategoryRepo;
            _menuProductRepo = menuProductRepo;
            _catalogMenuRepository = catalogMenuRepository;
            _productFileRepository = productFileRepository;
            _logger = loggerFactory.CreateLogger<ProductApiPublicController>();
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _militaryProductRepository = militaryProductRepository;
            _categoryRepository = categoryRepository;
            _productOptionRepository = productOptionRepository;
            _productOptionCombinationRepository = productOptionCombinationRepository;
            _ecPreOrderQuantityRepository = ecPreOrderQuantityRepository;
            _apiLogServiceRepository = apiLogServiceRepository;
            _productAllowedSaleTypeRepository = productAllowedSaleTypeRepository;
            _catalogService = catalogService;
        }

        [HttpGet("quick-search")]
        public async Task<IActionResult> QuickSearch(string name)
        {
            var query = _productRepository.Query()
                .Where(x => !x.IsDeleted && !x.HasOptions && x.IsAllowToOrder);

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(x => x.Name.Contains(name));
            }

            var products = await query.Take(5).Select(x => new
            {
                x.Id,
                x.Name
            }).ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            /*
             public Task<IActionResult> Get(long id)
         {
             var product = _productService.ProductDetail(id, false);

             if (product == null)
             {
                 return Task.FromResult<IActionResult>(NotFound());
             }
             return Task.FromResult<IActionResult>(Json(product));
            */

            var productQuery = _productRepository.Query()
             .Include(x => x.ThumbnailImage)
             .Include(x => x.Medias).ThenInclude(m => m.Media)
             .Include(x => x.OptionCombinations).ThenInclude(o => o.Option)
             .Include(x => x.ProductLinks).ThenInclude(p => p.LinkedProduct).ThenInclude(m => m.ThumbnailImage)
             .Include(x => x.OptionValues).ThenInclude(o => o.Option)
             .Include(x => x.AttributeValues).ThenInclude(a => a.Attribute).ThenInclude(g => g.Group)
             .Include(x => x.Categories)
             .Include(x => x.ProductHistories); //20230810 生產履歷

            var product = productQuery.FirstOrDefault(x => x.Id == id);
            var productFileList = await _productFileRepository.Query().Where(x => x.ProductId == id).ToListAsync();
            var productFileViewModelList = productFileList
                .Select(x => new ProductFileViewModel
                {
                    FileId = x.Id,
                    ProductId = x.ProductId,
                    FileDisplayPlace = x.FileDisplayPlace,
                    FileName = _mediaService.GetMediaUrl(x.FileName),
                    Sort = x.Sort,
                }).ToList();
            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin") && product.VendorId != currentUser.VendorId)
            {
                return BadRequest(new { error = "You don't have permission to manage this product" });
            }

            var parentProductId = product.OptionCombinations.FirstOrDefault(x => x.IsDisplay == true)?.ParentProductId;
            var parentProductMetaTitle = string.Empty;
            var parentProductBarCode = string.Empty;

            if (parentProductId != null)
            {
                var parentProductData = productQuery.FirstOrDefault(x => x.Id == parentProductId);
                parentProductMetaTitle = parentProductData?.MetaTitle;
                parentProductBarCode = parentProductData?.BarCode;
            }

            var categoryQuery = _categoryRepository.Query();
            var secondaryCtegory = categoryQuery.Where(x => x.ErpCode == product.ERPCode).FirstOrDefault();
            var secondaryCategoryDescription = $"{secondaryCtegory?.ErpCategoryNo} {secondaryCtegory?.Name}";
            var primaryCategory = categoryQuery.Where(x => x.ErpCategoryNo == secondaryCtegory.ParentErpCategoryNo).FirstOrDefault();
            var primaryCategoryDescription = $"{primaryCategory?.ErpCategoryNo} {primaryCategory?.Name}";

            var catalogMenuQuery = _catalogMenuRepository.Query();
            var mainMenuName = catalogMenuQuery.FirstOrDefault(x => x.Id == product.MainMenuId).MenuName;

            var eCSaleableQuantityQuery = _eCSaleableQuantityRepository.Query();
            var productSaleableQuantity = eCSaleableQuantityQuery.FirstOrDefault(x => x.ProductId == id)?.SaleableQuantity;

            string appMenu = "";
            var menuProductCombinationQuery = await _menuProductRepo.Query().Where(x => x.ProductId == product.Id).Select(x => x.MenuId).ToListAsync();
            var mpcMenuList = catalogMenuQuery.Where(x => menuProductCombinationQuery.Contains(x.Id)).ToList();
            appMenu = string.Join(", ", mpcMenuList.Select(item => $"{item.Id} {item.MenuName}"));

            string allowedSaleTypeString = "";
            allowedSaleTypeString = _productAllowedSaleTypeRepository.Query().Where(x => x.AllowedSaleType == product.AllowedSaleType).Select(x => x.Name).FirstOrDefault();

            //var preOrderShippingDate = await _ecPreOrderQuantityRepository.Query()
            //    .Where(x => x.ProductId == id
            //        && x.PreOrderQuantity > 0
            //        && x.PreOrderShippingDate > DateTime.Now
            //        && (x.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL || x.IsFinal == EcPreOrderIsFinalStatus.NOT_FINAL))
            //    .Select(x => x.PreOrderShippingDate)
            //    .FirstOrDefaultAsync();

            var productVm = new ProductVm
            {
                Id = product.Id,
                Name = product.Name,
                Slug = product.Slug,
                MetaTitle = product.MetaTitle,
                MetaKeywords = product.MetaKeywords,
                MetaDescription = product.MetaDescription,
                Sku = product.Sku,
                Gtin = product.Gtin,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                Specification = product.Specification,
                OriginalPrice = product.OriginalPrice,
                SalePrice = product.SalePrice,
                SpecialPrice = product.SpecialPrice,
                SpecialPriceStart = product.SpecialPriceStart,
                SpecialPriceEnd = product.SpecialPriceEnd,
                IsFeatured = product.IsFeatured,
                IsPublished = product.IsPublished,
                IsCallForPricing = product.IsCallForPricing,
                IsAllowToOrder = product.IsAllowToOrder,
                CategoryIds = product.Categories.Select(x => x.CategoryId).ToList(),
                ThumbnailImageUrl = _mediaService.GetThumbnailUrl(product.ThumbnailImage),
                BrandId = product.BrandId,
                TaxClassId = product.TaxClassId,
                StockTrackingIsEnabled = product.StockTrackingIsEnabled,
                BarCode = product.BarCode,
                ParentProductId = parentProductId,
                ParentProductBarCode = parentProductBarCode,
                ParentProductMetaTitle = parentProductMetaTitle,
                ErpCode = product.ERPCode,
                SecondaryCategoryDescription = secondaryCategoryDescription,
                PrimaryCategoryDescription = primaryCategoryDescription,
                SN = product.SN,
                MainMenuId = product.MainMenuId,
                MainMenuName = mainMenuName,
                IsAllowReturn = product.IsAllowReturn,
                PreOrderShippingDate = product.PreOrderShippingDate,
                IsMeasurements = product.IsMeasurements,
                IsMilitary = primaryCategory.IsMilitary,
                IsMilitaryTagsPrint = product.IsMilitaryTagsPrint,
                MeasureType = product.MeasrueType,
                IsIndividualPurchase = product.IsIndividualPurchase,
                IsAutoRemove = product.IsAutoRemove,
                IsPreOrder = product.IsPreOrder,
                IsMaleRestriction = product.IsMaleRestriction,
                IsFemaleRestriction = product.IsFemaleRestriction,
                IsRankRestriction = product.IsRankRestriction,
                MilitaryPointsYealyQuantity = product.MilitaryPointsYealyQuantity,
                DescriptionSeo = product.DescriptionSeo,
                SpecificationSeo = product.SpecificationSeo,
                ShoppingNote = product.ShoppingNote,
                DeliveryNote = product.DeliveryNote,
                ProductFiles = productFileList,
                ProductFileViewModels = productFileViewModelList,
                ProductSaleableQuantity = productSaleableQuantity,
                HasOptions = product.HasOptions,
                AppMenu = appMenu,
                AllowedSaleType = allowedSaleTypeString

                //MaterialNumber = product.ProductHistories.FirstOrDefault(x => x.ProductId == product.Id)?.MaterialNumber //20230810 生產履歷
            };

            foreach (var productMedia in product.Medias.Where(x => x.Media.MediaType == MediaType.Image))
            {
                productVm.ProductImages.Add(new ProductMediaVm
                {
                    Id = productMedia.Id,
                    MediaUrl = _mediaService.GetThumbnailUrl(productMedia.Media)
                });
            }

            foreach (var productMedia in product.Medias.Where(x => x.Media.MediaType == MediaType.File))
            {
                productVm.ProductDocuments.Add(new ProductMediaVm
                {
                    Id = productMedia.Id,
                    Caption = productMedia.Media.Caption,
                    MediaUrl = _mediaService.GetMediaUrl(productMedia.Media)
                });
            }

            #region 生產履歷

            //var productHistory = product.ProductHistories.FirstOrDefault(x => x.ProductId == product.Id);

            //productVm.ProductHistoryDocuments.Add(
            //        new ProductHistoryDocumentVm
            //        {
            //            Id = productHistory.Id,
            //            MaterialNumber = productHistory.MaterialNumber,
            //            DocumentUrl = _mediaService.GetMediaUrl(productHistory.Document)
            //        }
            //    );

            //於 ProductController 底下新增一個 Action ProductHistoryDocument，並傳入 MaterialNumber 為參數
            //如 10.10.0.200:44388/Catalog/Product/ProductHistoryDocument/N3A1132071010C0000
            //回傳一個檔案 N3A1132071010C0000.pdf

            //string MaterialNumber = product.ProductHistories.FirstOrDefault(x => x.ProductId == product.Id).MaterialNumber;
            //productVm.HistoryDocumentsUrl = Path.Combine("/Catalog/Product/ProductHistoryDocument", $"{MaterialNumber}");

            #endregion 生產履歷

            // 規格選項分頁裡面的選項列表，根據 [Catalog_ProductOption] table 做排序，將 value 值的 Json 取 Key 做 string join
            productVm.Options = product.OptionValues
                .OrderBy(x => x.Option.Sort)
                .Select((x, index) => new ProductOptionVm
                {
                    SeqNumber = (index + 1),
                    Name = x.Option.Name,
                    OptionType = x.Option.OptionType,
                    StringJoinKey = string.Join(", ", JsonConvert.DeserializeObject<IList<ProductOptionValueVm>>(x.Value).Select(x => x.Key))
                })
                .ToList();

            var optionCombinationsQuery = _productOptionCombinationRepository.Query();
            var optionCombinationsGroup = optionCombinationsQuery.Include(x => x.Option)
                   .Include(x => x.Product).ThenInclude(product => product.ProductFiles)
                   .Where(x => x.ParentProductId == parentProductId && x.IsDisplay == true)
                   .OrderBy(x => x.Option.Sort)
                   .ThenBy(x => x.SortIndex)
                   .AsEnumerable()
                   .GroupBy(x => x.ProductId);

            productVm.SubProductInfoVmList = optionCombinationsGroup
                .Select((x, index) =>
                {
                    var firstProduct = x.First().Product;
                    var saleableQuantityItem = eCSaleableQuantityQuery.FirstOrDefault(y => y.ProductId == x.Key);
                    var productFile = firstProduct.ProductFiles.FirstOrDefault(y => y.FileDisplayPlace == 1);

                    return new SubProductInfoVm
                    {
                        SeqNumber = (index + 1),
                        ProductId = x.Key,
                        BarCode = firstProduct.BarCode,
                        ProductName = firstProduct.Name,
                        OptionValue = string.Join(", ", x.Select(y => y.Value)),
                        OriginalPrice = firstProduct.OriginalPrice,
                        SalePrice = firstProduct.SalePrice,
                        SpecialPrice = firstProduct.SpecialPrice,
                        ProductSaleableQuantity = saleableQuantityItem != null ? saleableQuantityItem.SaleableQuantity : 0,
                        IsPublished = firstProduct.IsPublished,
                        ImageUrl = productFile?.FileName
                    };
                })
                .ToList();
            //foreach (var variation in product.ProductLinks.Where(x => x.LinkType == ProductLinkType.Super).Select(x => x.LinkedProduct).Where(x => !x.IsDeleted).OrderBy(x => x.Id))
            //{
            //    productVm.Variations.Add(new ProductVariationVm
            //    {
            //        Id = variation.Id,
            //        Name = variation.Name,
            //        Sku = variation.Sku,
            //        Gtin = variation.Gtin,
            //        Price = variation.Price,
            //        OldPrice = variation.OldPrice,
            //        NormalizedName = variation.NormalizedName,
            //        ThumbnailImageUrl = _mediaService.GetMediaUrl(variation.ThumbnailImage),
            //        ImageUrls = GetProductImageUrls(variation.Id).ToList(),
            //        OptionCombinations = variation.OptionCombinations.Where(x => x.IsDisplay == true).Select(x => new ProductOptionCombinationVm
            //        {
            //            OptionId = x.OptionId,
            //            OptionName = x.Option.Name,
            //            Value = x.Value,
            //            SortIndex = x.SortIndex
            //        }).OrderBy(x => x.SortIndex).ToList()
            //    });
            //}

            //foreach (var relatedProduct in product.ProductLinks.Where(x => x.LinkType == ProductLinkType.Related).Select(x => x.LinkedProduct).Where(x => !x.IsDeleted).OrderBy(x => x.Id))
            //{
            //    productVm.RelatedProducts.Add(new ProductLinkVm
            //    {
            //        Id = relatedProduct.Id,
            //        Name = relatedProduct.Name,
            //        IsPublished = relatedProduct.IsPublished
            //    });
            //}

            //foreach (var crossSellProduct in product.ProductLinks.Where(x => x.LinkType == ProductLinkType.CrossSell).Select(x => x.LinkedProduct).Where(x => !x.IsDeleted).OrderBy(x => x.Id))
            //{
            //    productVm.CrossSellProducts.Add(new ProductLinkVm
            //    {
            //        Id = crossSellProduct.Id,
            //        Name = crossSellProduct.Name,
            //        IsPublished = crossSellProduct.IsPublished
            //    });
            //}

            //productVm.Attributes = product.AttributeValues.Select(x => new ProductAttributeVm
            //{
            //    AttributeValueId = x.Id,
            //    Id = x.AttributeId,
            //    Name = x.Attribute.Name,
            //    GroupName = x.Attribute.Group.Name,
            //    Value = x.Value
            //}).ToList();

            return Json(productVm);
        }

        [HttpPost("grid")]
        public async Task<IActionResult> List([FromBody] SmartTableParam param)
        {
            var query = _productRepository.Query().Where(x => !x.IsDeleted);
            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin"))
            {
                query = query.Where(x => x.VendorId == currentUser.VendorId);
            }

            if (param.Search.PredicateObject != null)
            {
                dynamic search = param.Search.PredicateObject;
                if (search.Name != null)
                {
                    string name = search.Name;
                    query = query.Where(x => x.Name.Contains(name));
                }

                if (search.HasOptions != null)
                {
                    bool hasOptions = search.HasOptions;
                    query = query.Where(x => x.HasOptions == hasOptions);
                }

                if (search.IsVisibleIndividually != null)
                {
                    bool isVisibleIndividually = search.IsVisibleIndividually;
                    query = query.Where(x => x.IsVisibleIndividually == isVisibleIndividually);
                }

                if (search.IsPublished != null)
                {
                    bool isPublished = search.IsPublished;
                    query = query.Where(x => x.IsPublished == isPublished);
                }

                if (search.CreatedOn != null)
                {
                    if (search.CreatedOn.before != null)
                    {
                        DateTimeOffset before = search.CreatedOn.before;
                        query = query.Where(x => x.CreatedOn <= before);
                    }

                    if (search.CreatedOn.after != null)
                    {
                        DateTimeOffset after = search.CreatedOn.after;
                        query = query.Where(x => x.CreatedOn >= after);
                    }
                }
            }

            var gridData = query.ToSmartTableResult(
                param,
                x => new ProductListItem
                {
                    Id = x.Id,
                    Name = x.Name,
                    HasOptions = x.HasOptions,
                    IsVisibleIndividually = x.IsVisibleIndividually,
                    IsFeatured = x.IsFeatured,
                    IsAllowToOrder = x.IsAllowToOrder,
                    IsCallForPricing = x.IsCallForPricing,
                    StockQuantity = x.StockQuantity,
                    CreatedOn = x.CreatedOn,
                    IsPublished = x.IsPublished
                });

            return Json(gridData);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProductForm model)
        {
            MapUploadedFile(model);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var currentUser = await _workContext.GetCurrentUser();

            var product = new Product
            {
                Name = model.Product.Name,
                Slug = model.Product.Slug,
                MetaTitle = model.Product.MetaTitle,
                MetaKeywords = model.Product.MetaKeywords,
                MetaDescription = model.Product.MetaDescription,
                Sku = model.Product.Sku,
                Gtin = model.Product.Gtin,
                ShortDescription = model.Product.ShortDescription,
                Description = model.Product.Description,
                Specification = model.Product.Specification,
                SalePrice = model.Product.SalePrice,
                OldPrice = model.Product.OriginalPrice,
                SpecialPrice = model.Product.SpecialPrice,
                SpecialPriceStart = model.Product.SpecialPriceStart,
                SpecialPriceEnd = model.Product.SpecialPriceEnd,
                IsPublished = model.Product.IsPublished,
                IsFeatured = model.Product.IsFeatured,
                IsCallForPricing = model.Product.IsCallForPricing,
                IsAllowToOrder = model.Product.IsAllowToOrder,
                BrandId = model.Product.BrandId,
                TaxClassId = model.Product.TaxClassId,
                StockTrackingIsEnabled = model.Product.StockTrackingIsEnabled,
                HasOptions = model.Product.Variations.Any() ? true : false,
                IsVisibleIndividually = true,
                CreatedBy = currentUser,
                LatestUpdatedBy = currentUser,
            };

            if (!User.IsInRole("admin"))
            {
                product.VendorId = currentUser.VendorId;
            }

            var optionIndex = 0;
            foreach (var option in model.Product.Options)
            {
                product.AddOptionValue(new ProductOptionValue
                {
                    OptionId = option.Id,
                    DisplayType = option.DisplayType,
                    Value = JsonConvert.SerializeObject(option.Values, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    SortIndex = optionIndex
                });

                optionIndex++;
            }

            foreach (var attribute in model.Product.Attributes)
            {
                var attributeValue = new ProductAttributeValue
                {
                    AttributeId = attribute.Id,
                    Value = attribute.Value
                };

                product.AddAttributeValue(attributeValue);
            }

            foreach (var categoryId in model.Product.CategoryIds)
            {
                var productCategory = new ProductCategory
                {
                    CategoryId = categoryId
                };
                product.AddCategory(productCategory);
            }

            #region 添加 ProductHistory

            var Doc = model.ProductHistoryDocuments.FirstOrDefault();
            var DocName = await SaveFile(Doc);

            var ProductHistory = new ProductHistory
            {
                Product = product,
                MaterialNumber = model.Product.MaterialNumber,
                Document = DocName
            };

            product.AddProductHistory(ProductHistory);

            #endregion 添加 ProductHistory

            await SaveProductMedias(model, product);

            await MapProductVariationVmToProduct(currentUser, model, product);
            MapProductLinkVmToProduct(model, product);

            var productPriceHistory = CreatePriceHistory(currentUser, product);
            product.PriceHistories.Add(productPriceHistory);

            _productService.Create(product);
            return CreatedAtAction(nameof(Get), new { id = product.Id }, null);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, ProductForm model)
        {
            MapUploadedFile(model);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // TODO 生產履歷 productHistoryDocuments
            var product = _productRepository.Query()
                .Include(x => x.ThumbnailImage)
                .Include(x => x.Medias).ThenInclude(m => m.Media)
                .Include(x => x.ProductLinks).ThenInclude(x => x.LinkedProduct).ThenInclude(p => p.ThumbnailImage)
                .Include(x => x.OptionValues).ThenInclude(o => o.Option)
                .Include(x => x.AttributeValues).ThenInclude(a => a.Attribute).ThenInclude(g => g.Group)
                .Include(x => x.Categories)
                .FirstOrDefault(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin") && product.VendorId != currentUser.VendorId)
            {
                return BadRequest(new { error = "You don't have permission to manage this product" });
            }

            var isPriceChanged = false;
            if (product.Price != model.Product.SalePrice ||
                product.OldPrice != model.Product.OriginalPrice ||
                product.SpecialPrice != model.Product.SpecialPrice ||
                product.SpecialPriceStart != model.Product.SpecialPriceStart ||
                product.SpecialPriceEnd != model.Product.SpecialPriceEnd)
            {
                isPriceChanged = true;
            }

            product.Name = model.Product.Name;
            product.Slug = model.Product.Slug;
            product.MetaTitle = model.Product.MetaTitle;
            product.MetaKeywords = model.Product.MetaKeywords;
            product.MetaDescription = model.Product.MetaDescription;
            product.Sku = model.Product.Sku;
            product.Gtin = model.Product.Gtin;
            product.ShortDescription = model.Product.ShortDescription;
            product.Description = model.Product.Description;
            product.Specification = model.Product.Specification;
            product.SalePrice = model.Product.SalePrice;
            product.OldPrice = model.Product.OriginalPrice;
            product.SpecialPrice = model.Product.SpecialPrice;
            product.SpecialPriceStart = model.Product.SpecialPriceStart;
            product.SpecialPriceEnd = model.Product.SpecialPriceEnd;
            product.BrandId = model.Product.BrandId;
            product.TaxClassId = model.Product.TaxClassId;
            product.IsFeatured = model.Product.IsFeatured;
            product.IsPublished = model.Product.IsPublished;
            product.IsCallForPricing = model.Product.IsCallForPricing;
            product.IsAllowToOrder = model.Product.IsAllowToOrder;
            product.StockTrackingIsEnabled = model.Product.StockTrackingIsEnabled;
            product.LatestUpdatedBy = currentUser;

            if (isPriceChanged)
            {
                var productPriceHistory = CreatePriceHistory(currentUser, product);
                product.PriceHistories.Add(productPriceHistory);
            }

            await SaveProductMedias(model, product);

            foreach (var productMediaId in model.Product.DeletedMediaIds)
            {
                var productMedia = product.Medias.First(x => x.Id == productMediaId);
                _productMediaRepository.Remove(productMedia);
                await _mediaService.DeleteMediaAsync(productMedia.Media);
            }

            AddOrDeleteProductOption(model, product);
            AddOrDeleteProductAttribute(model, product);
            AddOrDeleteCategories(model, product);
            await AddOrDeleteProductVariation(currentUser, model, product);
            AddOrDeleteProductLinks(model, product);

            _productService.Update(product);

            return Accepted();
        }

        [HttpPost("change-status/{id}")]
        public async Task<IActionResult> ChangeStatus(long id)
        {
            var product = _productRepository.Query().FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin") && product.VendorId != currentUser.VendorId)
            {
                return BadRequest(new { error = "You don't have permission to manage this product" });
            }

            product.IsPublished = !product.IsPublished;
            await _productRepository.SaveChangesAsync();

            return Accepted();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var product = _productRepository.Query().FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin") && product.VendorId != currentUser.VendorId)
            {
                return BadRequest(new { error = "You don't have permission to manage this product" });
            }

            await _productService.Delete(product);

            return NoContent();
        }

        private IEnumerable<string> GetProductImageUrls(long productId)
        {
            var imageUrls = _productMediaRepository.Query()
                .Where(x => x.ProductId == productId)
                .OrderByDescending(x => x.Id)
                .Select(x => x.Media)
                .ToList()
                .Select(x => _mediaService.GetMediaUrl(x));

            return imageUrls;
        }

        private async Task MapProductVariationVmToProduct(User loginUser, ProductForm model, Product product)
        {
            foreach (var variationVm in model.Product.Variations)
            {
                var productLink = new ProductLink
                {
                    LinkType = ProductLinkType.Super,
                    Product = product,
                    LinkedProduct = product.Clone()
                };

                productLink.LinkedProduct.CreatedById = loginUser.Id;
                productLink.LinkedProduct.LatestUpdatedById = loginUser.Id;
                productLink.LinkedProduct.Name = variationVm.Name;
                productLink.LinkedProduct.Slug = variationVm.Name.ToUrlFriendly();
                productLink.LinkedProduct.Sku = variationVm.Sku;
                productLink.LinkedProduct.Gtin = variationVm.Gtin;
                productLink.LinkedProduct.Price = variationVm.Price;
                productLink.LinkedProduct.OldPrice = variationVm.OldPrice;
                productLink.LinkedProduct.NormalizedName = variationVm.NormalizedName;
                productLink.LinkedProduct.HasOptions = false;
                productLink.LinkedProduct.IsVisibleIndividually = false;

                if (product.ThumbnailImage != null)
                {
                    productLink.LinkedProduct.ThumbnailImage = new Media { FileName = product.ThumbnailImage.FileName };
                }

                await MapProductVariantImageFromVm(variationVm, productLink.LinkedProduct);

                foreach (var combinationVm in variationVm.OptionCombinations)
                {
                    productLink.LinkedProduct.AddOptionCombination(new ProductOptionCombination
                    {
                        OptionId = combinationVm.OptionId,
                        Value = combinationVm.Value,
                        SortIndex = combinationVm.SortIndex
                    });
                }

                var productPriceHistory = CreatePriceHistory(loginUser, productLink.LinkedProduct);
                product.PriceHistories.Add(productPriceHistory);

                product.AddProductLinks(productLink);
            }
        }

        private async Task MapProductVariantImageFromVm(ProductVariationVm variationVm, Product product)
        {
            if (variationVm.ThumbnailImage != null)
            {
                var thumbnailImageFileName = await SaveFile(variationVm.ThumbnailImage);
                if (product.ThumbnailImage != null)
                {
                    product.ThumbnailImage.FileName = thumbnailImageFileName;
                }
                else
                {
                    product.ThumbnailImage = new Media { FileName = thumbnailImageFileName };
                }
            }

            foreach (var image in variationVm.NewImages)
            {
                var fileName = await SaveFile(image);
                var productMedia = new ProductMedia
                {
                    Product = product,
                    Media = new Media { FileName = fileName, MediaType = MediaType.Image }
                };

                product.AddMedia(productMedia);
            }
        }

        private static ProductPriceHistory CreatePriceHistory(User loginUser, Product product)
        {
            return new ProductPriceHistory
            {
                CreatedBy = loginUser,
                Product = product,
                Price = product.Price,
                OldPrice = product.OldPrice,
                SpecialPrice = product.SpecialPrice,
                SpecialPriceStart = product.SpecialPriceStart,
                SpecialPriceEnd = product.SpecialPriceEnd
            };
        }

        private static void MapProductLinkVmToProduct(ProductForm model, Product product)
        {
            foreach (var relatedProductVm in model.Product.RelatedProducts)
            {
                var productLink = new ProductLink
                {
                    LinkType = ProductLinkType.Related,
                    Product = product,
                    LinkedProductId = relatedProductVm.Id
                };

                product.AddProductLinks(productLink);
            }

            foreach (var crossSellProductVm in model.Product.CrossSellProducts)
            {
                var productLink = new ProductLink
                {
                    LinkType = ProductLinkType.CrossSell,
                    Product = product,
                    LinkedProductId = crossSellProductVm.Id
                };

                product.AddProductLinks(productLink);
            }
        }

        private void AddOrDeleteCategories(ProductForm model, Product product)
        {
            foreach (var categoryId in model.Product.CategoryIds)
            {
                if (product.Categories.Any(x => x.CategoryId == categoryId))
                {
                    continue;
                }

                var productCategory = new ProductCategory
                {
                    CategoryId = categoryId
                };
                product.AddCategory(productCategory);
            }

            var deletedProductCategories =
                product.Categories.Where(productCategory => !model.Product.CategoryIds.Contains(productCategory.CategoryId))
                    .ToList();

            foreach (var deletedProductCategory in deletedProductCategories)
            {
                deletedProductCategory.Product = null;
                product.Categories.Remove(deletedProductCategory);
                _productCategoryRepository.Remove(deletedProductCategory);
            }
        }

        private void AddOrDeleteProductOption(ProductForm model, Product product)
        {
            var optionIndex = 0;
            foreach (var optionVm in model.Product.Options)
            {
                var optionValue = product.OptionValues.FirstOrDefault(x => x.OptionId == optionVm.Id);
                if (optionValue == null)
                {
                    product.AddOptionValue(new ProductOptionValue
                    {
                        OptionId = optionVm.Id,
                        DisplayType = optionVm.DisplayType,
                        Value = JsonConvert.SerializeObject(optionVm.Values, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        SortIndex = optionIndex
                    });
                }
                else
                {
                    optionValue.Value = JsonConvert.SerializeObject(optionVm.Values, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    optionValue.DisplayType = optionVm.DisplayType;
                    optionValue.SortIndex = optionIndex;
                }

                optionIndex++;
            }

            var deletedProductOptionValues = product.OptionValues.Where(x => model.Product.Options.All(vm => vm.Id != x.OptionId)).ToList();

            foreach (var productOptionValue in deletedProductOptionValues)
            {
                product.OptionValues.Remove(productOptionValue);
                _productOptionValueRepository.Remove(productOptionValue);
            }
        }

        private async Task AddOrDeleteProductVariation(User loginUser, ProductForm model, Product product)
        {
            foreach (var productVariationVm in model.Product.Variations)
            {
                var productLink = product.ProductLinks.Where(x => x.LinkType == ProductLinkType.Super).FirstOrDefault(x => x.LinkedProduct.Name == productVariationVm.Name);
                if (productLink == null)
                {
                    productLink = new ProductLink
                    {
                        LinkType = ProductLinkType.Super,
                        Product = product,
                        LinkedProduct = product.Clone()
                    };

                    productLink.LinkedProduct.CreatedById = loginUser.Id;
                    productLink.LinkedProduct.LatestUpdatedById = loginUser.Id;
                    productLink.LinkedProduct.Name = productVariationVm.Name;
                    productLink.LinkedProduct.Slug = StringHelper.ToUrlFriendly(productVariationVm.Name);
                    productLink.LinkedProduct.Sku = productVariationVm.Sku;
                    productLink.LinkedProduct.Gtin = productVariationVm.Gtin;
                    productLink.LinkedProduct.Price = productVariationVm.Price;
                    productLink.LinkedProduct.OldPrice = productVariationVm.OldPrice;
                    productLink.LinkedProduct.NormalizedName = productVariationVm.NormalizedName;
                    productLink.LinkedProduct.HasOptions = false;
                    productLink.LinkedProduct.IsVisibleIndividually = false;
                    if (product.ThumbnailImage != null)
                    {
                        productLink.LinkedProduct.ThumbnailImage = new Media { FileName = product.ThumbnailImage.FileName };
                    }

                    await MapProductVariantImageFromVm(productVariationVm, productLink.LinkedProduct);

                    foreach (var combinationVm in productVariationVm.OptionCombinations)
                    {
                        productLink.LinkedProduct.AddOptionCombination(new ProductOptionCombination
                        {
                            OptionId = combinationVm.OptionId,
                            Value = combinationVm.Value,
                            SortIndex = combinationVm.SortIndex
                        });
                    }

                    var productPriceHistory = CreatePriceHistory(loginUser, productLink.LinkedProduct);
                    productLink.LinkedProduct.PriceHistories.Add(productPriceHistory);

                    product.AddProductLinks(productLink);
                }
                else
                {
                    var isPriceChanged = false;
                    if (productLink.LinkedProduct.Price != productVariationVm.Price ||
                        productLink.LinkedProduct.OldPrice != productVariationVm.OldPrice)
                    {
                        isPriceChanged = true;
                    }

                    productLink.LinkedProduct.LatestUpdatedById = loginUser.Id;
                    productLink.LinkedProduct.LatestUpdatedOn = DateTimeOffset.Now;
                    productLink.LinkedProduct.Sku = productVariationVm.Sku;
                    productLink.LinkedProduct.Gtin = productVariationVm.Gtin;
                    productLink.LinkedProduct.Price = productVariationVm.Price;
                    productLink.LinkedProduct.OldPrice = productVariationVm.OldPrice;
                    productLink.LinkedProduct.IsDeleted = false;
                    productLink.LinkedProduct.StockTrackingIsEnabled = product.StockTrackingIsEnabled;

                    await MapProductVariantImageFromVm(productVariationVm, productLink.LinkedProduct);

                    if (isPriceChanged)
                    {
                        var productPriceHistory = CreatePriceHistory(loginUser, productLink.LinkedProduct);
                        productLink.LinkedProduct.PriceHistories.Add(productPriceHistory);
                    }
                }
            }

            foreach (var productLink in product.ProductLinks.Where(x => x.LinkType == ProductLinkType.Super))
            {
                if (model.Product.Variations.All(x => x.Name != productLink.LinkedProduct.Name))
                {
                    _productLinkRepository.Remove(productLink);
                    productLink.LinkedProduct.IsDeleted = true;
                }
            }
        }

        // Due to some issue with EF Core, we have to use _productLinkRepository in this case.
        private void AddOrDeleteProductLinks(ProductForm model, Product product)
        {
            foreach (var relatedProductVm in model.Product.RelatedProducts)
            {
                var productLink = product.ProductLinks.Where(x => x.LinkType == ProductLinkType.Related).FirstOrDefault(x => x.LinkedProductId == relatedProductVm.Id);
                if (productLink == null)
                {
                    productLink = new ProductLink
                    {
                        LinkType = ProductLinkType.Related,
                        Product = product,
                        LinkedProductId = relatedProductVm.Id,
                    };

                    _productLinkRepository.Add(productLink);
                }
            }

            foreach (var productLink in product.ProductLinks.Where(x => x.LinkType == ProductLinkType.Related))
            {
                if (model.Product.RelatedProducts.All(x => x.Id != productLink.LinkedProductId))
                {
                    _productLinkRepository.Remove(productLink);
                }
            }

            foreach (var crossSellProductVm in model.Product.CrossSellProducts)
            {
                var productLink = product.ProductLinks.Where(x => x.LinkType == ProductLinkType.CrossSell).FirstOrDefault(x => x.LinkedProductId == crossSellProductVm.Id);
                if (productLink == null)
                {
                    productLink = new ProductLink
                    {
                        LinkType = ProductLinkType.CrossSell,
                        Product = product,
                        LinkedProductId = crossSellProductVm.Id,
                    };

                    _productLinkRepository.Add(productLink);
                }
            }

            foreach (var productLink in product.ProductLinks.Where(x => x.LinkType == ProductLinkType.CrossSell))
            {
                if (model.Product.CrossSellProducts.All(x => x.Id != productLink.LinkedProductId))
                {
                    _productLinkRepository.Remove(productLink);
                }
            }
        }

        private void AddOrDeleteProductAttribute(ProductForm model, Product product)
        {
            foreach (var productAttributeVm in model.Product.Attributes)
            {
                var productAttrValue =
                    product.AttributeValues.FirstOrDefault(x => x.AttributeId == productAttributeVm.Id);
                if (productAttrValue == null)
                {
                    productAttrValue = new ProductAttributeValue
                    {
                        AttributeId = productAttributeVm.Id,
                        Value = productAttributeVm.Value
                    };
                    product.AddAttributeValue(productAttrValue);
                }
                else
                {
                    productAttrValue.Value = productAttributeVm.Value;
                }
            }

            var deletedAttrValues =
                product.AttributeValues.Where(attrValue => model.Product.Attributes.All(x => x.Id != attrValue.AttributeId))
                    .ToList();

            foreach (var deletedAttrValue in deletedAttrValues)
            {
                deletedAttrValue.Product = null;
                product.AttributeValues.Remove(deletedAttrValue);
                _productAttributeValueRepository.Remove(deletedAttrValue);
            }
        }

        private void MapUploadedFile(ProductForm model)
        {
            // Currently model binder cannot map the collection of file productImages[0], productImages[1]
            foreach (var file in Request.Form.Files)
            {
                if (file.Name.Contains("productImages"))
                {
                    model.ProductImages.Add(file);
                }
                else if (file.Name.Contains("productDocuments"))
                {
                    model.ProductDocuments.Add(file);
                }
                else if (file.Name.Contains("product[variations]"))
                {
                    var key = file.Name.Replace("product", "");
                    var keyParts = key.Split(new char[] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
                    var variantIndex = int.Parse(keyParts[1]);
                    if (key.Contains("newImages"))
                    {
                        model.Product.Variations[variantIndex].NewImages.Add(file);
                    }
                    else
                    {
                        model.Product.Variations[variantIndex].ThumbnailImage = file;
                    }
                }
                else if (file.Name.Contains("productHistoryDocuments"))
                {
                    model.ProductHistoryDocuments.Add(file);
                }
            }
        }

        private async Task SaveProductMedias(ProductForm model, Product product)
        {
            if (model.ThumbnailImage != null)
            {
                var fileName = await SaveFile(model.ThumbnailImage);
                if (product.ThumbnailImage != null)
                {
                    product.ThumbnailImage.FileName = fileName;
                }
                else
                {
                    product.ThumbnailImage = new Media { FileName = fileName };
                }
            }

            foreach (var file in model.ProductImages)
            {
                var fileName = await SaveFile(file);
                var productMedia = new ProductMedia
                {
                    Product = product,
                    Media = new Media { FileName = fileName, MediaType = MediaType.Image }
                };
                product.AddMedia(productMedia);
            }

            foreach (var file in model.ProductDocuments)
            {
                var fileName = await SaveFile(file);
                var productMedia = new ProductMedia
                {
                    Product = product,
                    Media = new Media { FileName = fileName, MediaType = MediaType.File, Caption = file.FileName }
                };
                product.AddMedia(productMedia);
            }
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            var originalFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Value.Trim('"');
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
            await _mediaService.SaveMediaAsync(file.OpenReadStream(), fileName, file.ContentType);
            return fileName;
        }

        /// <summary>
        /// 商品搜尋
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpPost("product/query")]
        public IActionResult QueryProduct([FromBody] SearchProductBackendForm form)
        {
            try
            {
                int pagesize = 10;
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrWhiteSpace(form.query) && form.query.Length > 100)
                {
                    message = "關鍵字長度不可超過100字元。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (string.IsNullOrEmpty(message))
                {
                    List<long> productIdList = new List<long>();
                    if (form.menuId != null)
                    {
                        var menuProductList = _menuProductRepo.Query().Where(x => form.menuId == null || x.MenuId == form.menuId).ToList();
                        foreach (MenuProductCombination menuProduct in menuProductList)
                        {
                            productIdList.Add(menuProduct.ProductId);
                        }
                    }

                    var productList = _productRepository.Query()
                        .Include(x => x.AttributeValues).ThenInclude(a => a.Attribute).ThenInclude(g => g.Group)
                        .Where(x => (string.IsNullOrEmpty(form.query.Trim()) || (x.Name.Contains(form.query.Trim()) || x.Slug.Contains(form.query.Trim()) || x.SpecificationSeo.Contains(form.query.Trim()) || x.DescriptionSeo.Contains(form.query.Trim())))
                        && (form.isPublished == null || x.IsPublished == form.isPublished)
                        && (form.isDeleted == null || x.IsDeleted == form.isDeleted)
                        && (form.isFeatured == null || x.IsFeatured == form.isFeatured)
                        && (form.isAllowReturn == null || x.IsAllowReturn == form.isAllowReturn)
                        && (form.isPreOrder == null || x.IsPreOrder == form.isPreOrder)
                        && (form.isMeasurements == null || x.IsMeasurements == form.isMeasurements)
                        && (form.isMaleRestriction == null || x.IsMaleRestriction == form.isMaleRestriction)
                        && (form.isFemaleRestriction == null || x.IsFemaleRestriction == form.isFemaleRestriction)
                        && (form.isRankRestriction == null || x.IsRankRestriction == form.isRankRestriction)
                        && (form.menuId == null || productIdList.Contains(x.Id))
                        )
                        .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Id).Skip((form.page - 1) * pagesize).Take(pagesize).ToList();

                    res.Add("products", productList);
                    success = true;
                    //if (!productList.Any())
                    //{
                    //    message = $"總共有0項搜尋結果。";
                    //}
                    //else
                    //{
                    //    var products = productList
                    //    .Select(x => ProductThumbnail.FromProduct(x))
                    //    .ToList();

                    //    List<CategoryProductForm> cpform = new List<CategoryProductForm>();
                    //    foreach (var product in products)
                    //    {
                    //        //var price = _productPriceRepository.Query().Where(x => x.ProductId == product.Id && x.EffectiveDate <= DateTime.Now && x.IsPublished)
                    //        //    .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.Id).FirstOrDefault();
                    //        var p = _productRepository.Query().Where(x => x.Id == product.Id && x.IsPublished).FirstOrDefault();
                    //        if (p != null)
                    //        {
                    //            var cp = new CategoryProductForm
                    //            {
                    //                ProductId = product.Id,
                    //                ProductBarCode = product.BarCode,
                    //                ProductName = product.Name,
                    //                ThumbnailUrl = _mediaService.GetProductThumbnailUrl(product.Id),
                    //                SalePrice = p.SalePrice == null ? p.Price : p.SalePrice.Value,
                    //                OriginalPrice = p.OriginalPrice == null ? 0 : p.OriginalPrice.Value,
                    //                MilitaryPointsYealyQuantity = p.MilitaryPointsYealyQuantity
                    //            };

                    //            cpform.Add(cp);
                    //        }
                    //    }
                    //    message = $"總共有{cpform.Count}項搜尋結果。";
                    //    res.Add("products", form);
                    //}
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "商品搜尋發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 商品明細
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("product/{id}")]
        public async Task<IActionResult> GetProductDetail(string id)
        {
            try
            {
                bool success = true;
                var message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(id))
                {
                    long pId;
                    if (long.TryParse(id, out pId))
                    {
                        var product = await _productService.ProductDetail(pId);

                        if (product == null || !product.PriceIsPublished)
                        {
                            success = false;
                            message = "查詢不到商品";
                        }
                        else
                        {
                            // 查館別
                            var menu = _catalogMenuRepository.Query().Where(x => x.Id == product.MainMenuId && x.IsPublished).FirstOrDefault();
                            if (menu != null)
                            {
                                var parentId = menu.ParentMenuId == null ? 0 : menu.ParentMenuId;
                                var menuId = menu.Id;

                                while (parentId != 0)
                                {
                                    var m = _catalogMenuRepository.Query().Where(x => x.Id == parentId && x.IsPublished).FirstOrDefault();
                                    if (m == null || parentId == 0)
                                    {
                                        break;
                                    }
                                    parentId = m.ParentMenuId == null ? 0 : m.ParentMenuId;
                                    menuId = m.Id;
                                }
                                var topmenu = _catalogMenuRepository.Query().Where(x => x.Id == menuId).FirstOrDefault();
                                if (topmenu != null)
                                {
                                    var menuFormItem = MapMenu(topmenu);
                                    string json = JsonConvert.SerializeObject(menuFormItem, Formatting.None, new JsonSerializerSettings()
                                    {
                                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                                    });
                                    JObject j = JObject.Parse(json);
                                    res.Add("menu", j);
                                }
                                else
                                {
                                    MenuForm m = new MenuForm
                                    {
                                        MenuId = menu.Id,
                                        MenuLevel = menu.MenuLevel,
                                        MenuName = menu.MenuName,
                                        ParentMenuId = menu.ParentMenuId,
                                    };
                                    res.Add("menu", m);
                                }
                            }
                            res.Add("product", product);
                        }
                    }
                    else
                    {
                        success = false;
                        message = "格式錯誤";
                    }
                }
                else
                {
                    success = false;
                    message = "請選擇商品。";
                }

                res.Add("message", message);
                res.Add("success", success);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "商品明細發生錯誤");
                return BadRequest();
            }
        }

        private MenuForm MapMenu(Catalog_Menu menu)
        {
            var MenuForm = new MenuForm
            {
                MenuId = menu.Id,
                MenuName = menu.MenuName,
                MenuLevel = menu.MenuLevel,
                ParentMenuId = menu.ParentMenuId
            };

            var childMenus = menu.Children;
            foreach (var childMenu in childMenus)
            {
                var childMenuItem = MapMenu(childMenu);
                MenuForm.AddChildItem(childMenuItem);
            }

            return MenuForm;
        }

        [HttpPost("product/queryList")]
        public async Task<IActionResult> ProductQueryList([FromBody] ProductQueryForm form)
        {
            try
            {
                var success = false;
                var message = string.Empty;
                var res = new Dictionary<string, object>();

                var childCategoryList = _categoryRepository.Query()
                    .Where(x => x.ParentId.ToString() == form.MainCategory)
                    .Select(x => x.ErpCode)
                    .ToList();

                var productList = _productRepository.Query()
                    .Include(c => c.MenuProductCombination)
                    .ThenInclude(p => p.Menu)
                    .Where(x => !x.IsDeleted &&
                    (form.Name == null || x.Name.Contains(form.Name)) &&
                    ((string.IsNullOrEmpty(form.BarCode) || x.BarCode.Contains(form.BarCode)) &&
                    (form.HasOptions == null || x.HasOptions == form.HasOptions) &&
                    (form.IsVisibleIndividually == null || x.IsVisibleIndividually == form.IsVisibleIndividually) &&
                    (form.IsPublished == null || x.IsPublished == form.IsPublished) &&
                    (string.IsNullOrEmpty(form.MilitaryNumber) || x.SN.Contains(form.MilitaryNumber)) &&
                    (form.EndTime == null || x.CreatedOn <= form.EndTime.Value.AddDays(1)) &&
                    (form.StartTime == null || x.CreatedOn >= form.StartTime) &&
                    (string.IsNullOrEmpty(form.MainCategory) || childCategoryList.Contains(x.ERPCode)) &&
                    (string.IsNullOrEmpty(form.MediumCategory) || x.ERPCode == form.MediumCategory) &&
                    (string.IsNullOrEmpty(form.AllowedSaleType) || x.AllowedSaleType.ToString() == form.AllowedSaleType)
                ));

                // 每頁顯示的記錄數
                var pageSize = form.ItemsPerPage;
                // 計算總記錄數
                var totalRecords = productList.Count();
                // 計算總頁數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                // 計算要跳過的記錄數量
                var recordsToSkip = (form.page - 1) * pageSize;
                // 執行分頁查詢
                var pageData = productList.Skip(recordsToSkip).Take(pageSize).ToList();

                var gridData = pageData.Select(x => new ProductListItem
                {
                    Id = x.Id,
                    Name = x.Name,
                    HasOptions = x.HasOptions,
                    IsVisibleIndividually = x.IsVisibleIndividually,
                    StockQuantity = _eCSaleableQuantityRepository.Query().FirstOrDefault(q => q.ProductId == x.Id)?.SaleableQuantity ?? 0,
                    CreatedOn = x.CreatedOn,
                    IsPublished = x.IsPublished,
                    BarCode = x.BarCode,
                    SN = x.SN,
                    IsAutoRemove = x.IsAutoRemove,
                    MediumCategory = _categoryRepository.Query().FirstOrDefault(c => c.ErpCode == x.ERPCode)?.Name ?? null,
                    MainCategory = _categoryRepository.Query().FirstOrDefault(c =>
                        c.Id == _categoryRepository.Query().FirstOrDefault(mc => mc.ErpCode == x.ERPCode).ParentId)?.Name ?? null,
                    ErpCode = x.ERPCode
                }).ToList();

                res.Add("products", gridData);
                res.Add("totalPages", totalPages);
                res.Add("totalRecords", totalRecords);
                res.Add("currentPage", form.page);
                success = true;

                res.Add("success", success);
                res.Add("message", message);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "商品搜尋發生錯誤");

                // Return a BadRequest result
                return BadRequest();
            }
        }

        /// <summary>
        /// 全部產品清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("all-product-list")]
        public async Task<IActionResult> GetAllProductList()
        {
            try
            {
                var productQuery = _productRepository.Query()
                        .Select(x => new
                        {
                            id = x.Id,
                            name = x.Name,
                            metaTitle = x.MetaTitle,
                            barCode = x.BarCode,
                            isPublished = x.IsPublished,
                            isVisibleIndividually = x.IsVisibleIndividually
                        });

                var productList = await productQuery.OrderByDescending(x => x.id).ToListAsync();

                return Ok(productList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{MethodBase.GetCurrentMethod().Name} 發生錯誤");

                throw;
            }
        }

        /// <summary>
        /// 全部商品分類清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("getCategoryList")]
        public async Task<IActionResult> GetCategoryList()
        {
            try
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                string message = "";
                bool success = false;
                var categoryList = await _categoryRepository.Query()
                    .Select(x => new
                    {
                        x.Id,
                        x.ParentId,
                        x.Name,
                        x.ErpCode,
                        x.ErpCategoryNo,
                        x.ParentErpCategoryNo,
                    })
                    .OrderBy(x => x.ErpCategoryNo)
                    .ToListAsync();
                if (categoryList.Any())
                {
                    message = "查詢成功";
                    success = true;
                    res.Add("data", categoryList);
                }
                else
                {
                    message = "查無類別清單";
                }
                res.Add("message", message);
                res.Add("success", success);


                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢全部商品分類清單，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 更新商品圖檔
        /// </summary>
        /// <returns></returns>
        [HttpPost("EditProductFile")]
        public async Task<IActionResult> EditProductFile([FromForm] ProductFileEditForm form)
        {
            string exeDesc = "更新商品圖檔";
            _logger.LogInformation($"{exeDesc}開始，FileId:{form.FileId}");

            try
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                string message = "更新完成";
                bool success = true;

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>();

                #region 檢查
                if (form?.ProductFile == null)
                {
                    message = "請上傳圖檔";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);

                    _logger.LogInformation($"{exeDesc}結束，Message:{message}");
                    return Json(res);
                }

                var file = await _productFileRepository.Query().FirstOrDefaultAsync(x => x.Id == form.FileId);
                if (file == null)
                {
                    message = "查無圖檔資訊";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);

                    _logger.LogInformation($"{exeDesc}結束，Message:{message}");
                    return Json(res);
                }

                var product = await _productRepository.Query().FirstOrDefaultAsync(x => x.Id == file.ProductId);
                if (product == null)
                {
                    message = "查無商品資訊";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);

                    _logger.LogInformation($"{exeDesc}結束，Message:{message}");
                    return Json(res);
                }
                #endregion

                #region 儲存圖檔
                string firstFolderName = "user-content\\";
                string folderName = "prodimage\\";
                string fileName = await _productService.SaveFile(form.ProductFile, firstFolderName + folderName + product.BarCode);
                string fileUrl = firstFolderName + folderName + product.BarCode + "\\" + fileName;
                #endregion

                #region 更新資料庫
                beforeData.Add("FileName", file.FileName);
                file.FileName = folderName + product.BarCode + "\\" + fileName;
                afterData.Add("FileName", file.FileName);
                await _productFileRepository.SaveChangesAsync();
                #endregion

                #region 系統操作紀錄
                operationData.Add("FileId", file.Id);
                operationData.Add("ProductID", file.ProductId);
                operationData.Add("FileDisplayPlace", file.FileDisplayPlace);

                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.PRODUCT,
                    OperationTable = DataBaseConstants.CATALOG_PRODUCTFILE,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = now
                };

                //儲存
                _apiLogServiceRepository.AddOperationLog(sol);
                #endregion

                res.Add("message", message);
                res.Add("success", success);
                res.Add("fileUrl", fileUrl);

                _logger.LogInformation($"{exeDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 新增商品圖檔
        /// </summary>
        /// <returns></returns>
        [HttpPost("AddProductFile")]
        public async Task<IActionResult> AddProductFile([FromForm] ProductFileAddForm form)
        {
            string exeDesc = "新增商品圖檔";
            _logger.LogInformation($"{exeDesc}開始，ProductId:{form.ProductId}");

            try
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                string message = "新增完成";
                bool success = true;

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>();

                #region 檢查
                if (form?.ProductFile == null)
                {
                    message = "請上傳圖檔";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);

                    _logger.LogInformation($"{exeDesc}結束，Message:{message}");
                    return Json(res);
                }

                var product = await _productRepository.Query().FirstOrDefaultAsync(x => x.Id == form.ProductId);
                if (product == null)
                {
                    message = "查無商品資訊";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);

                    _logger.LogInformation($"{exeDesc}結束，Message:{message}");
                    return Json(res);
                }
                #endregion

                #region 儲存圖檔
                string firstFolderName = "user-content\\";
                string folderName = "prodimage\\";
                string fileName = await _productService.SaveFile(form.ProductFile, firstFolderName + folderName + product.BarCode);
                string fileUrl = firstFolderName + folderName + product.BarCode + "\\" + fileName;
                #endregion

                #region 更新資料庫
                ProductFile file = new ProductFile
                {
                    ProductId = form.ProductId,
                    FileDisplayPlace = form.FileDisplayPlace,
                    FileName = folderName + product.BarCode + "\\" + fileName,
                };

                var tempFile = await _productFileRepository.Query().Where(x => x.ProductId == form.ProductId && x.FileDisplayPlace == form.FileDisplayPlace).OrderByDescending(x => x.Sort).FirstOrDefaultAsync();
                file.Sort = tempFile != null ? tempFile.Sort + 1 : 1;

                _productFileRepository.Add(file);
                await _productFileRepository.SaveChangesAsync();
                #endregion

                #region 系統操作紀錄
                operationData.Add("ProductID", file.ProductId);
                operationData.Add("FileDisplayPlace", file.FileDisplayPlace);

                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.ADD,
                    FunctionId = FunctionConstants.PRODUCT,
                    OperationTable = DataBaseConstants.CATALOG_PRODUCTFILE,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    UserIp = userIp,
                    OperationTime = now
                };

                //儲存
                _apiLogServiceRepository.AddOperationLog(sol);
                #endregion

                res.Add("message", message);
                res.Add("success", success);
                res.Add("fileUrl", fileUrl);

                _logger.LogInformation($"{exeDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 刪除商品圖檔
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("DeleteProductFile/{fileId}")]
        public async Task<IActionResult> DeleteProductFile(long fileId)
        {
            string exeDesc = "更新商品圖檔";
            _logger.LogInformation($"{exeDesc}開始");

            try
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                string message = "更新完成";
                bool success = true;

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var operationData = new Dictionary<string, object>();

                #region 檢查
                var file = await _productFileRepository.Query().FirstOrDefaultAsync(x => x.Id == fileId);
                if (file == null)
                {
                    message = "查無圖檔資訊";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);

                    _logger.LogInformation($"{exeDesc}結束，Message:{message}");
                    return Json(res);
                }

                var product = await _productRepository.Query().FirstOrDefaultAsync(x => x.Id == file.ProductId);
                if (product == null)
                {
                    message = "查無商品資訊";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);

                    _logger.LogInformation($"{exeDesc}結束，Message:{message}");
                    return Json(res);
                }

                operationData.Add("FileId", file.Id);
                operationData.Add("ProductID", file.ProductId);
                operationData.Add("FileDisplayPlace", file.FileDisplayPlace);
                #endregion

                #region 更新資料庫
                _productFileRepository.Remove(file);
                await _productFileRepository.SaveChangesAsync();
                #endregion

                #region 系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.DELETE,
                    FunctionId = FunctionConstants.PRODUCT,
                    OperationTable = DataBaseConstants.CATALOG_PRODUCTFILE,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    UserIp = userIp,
                    OperationTime = now
                };

                //儲存
                _apiLogServiceRepository.AddOperationLog(sol);
                #endregion

                res.Add("message", message);
                res.Add("success", success);

                _logger.LogInformation($"{exeDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 商品允售類別清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("productAllowedSaletypeList")]
        public IActionResult GetProductAllowedSaleTypeList()
        {
            try
            {
                Dictionary<string, object> res = new Dictionary<string, object>();
                string message = "";
                bool success = false;
                var productAllowedSaleTypeList = _productAllowedSaleTypeRepository.Query().Select(x => new
                {
                    x.AllowedSaleType,
                    x.Name
                }).ToList();
                if (productAllowedSaleTypeList.Any())
                {
                    message = "查詢成功";
                    success = true;
                    res.Add("data", productAllowedSaleTypeList);
                }
                else
                {
                    message = "查無類別清單";
                }
                res.Add("message", message);
                res.Add("success", success);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢商品允售類別清單，發生錯誤");
                return BadRequest();
            }

        }

        #region 匯入商品金額異動
        /// <summary>
        /// 後臺商品金額異動範例下載
        /// </summary>
        /// <returns></returns>
        [HttpPost("importEditPriceFileExample")]
        public IActionResult SampleFile()
        {
            string execDesc = "後臺商品金額異動範例下載";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "1" },
                        { "BarCode", "0123456" },
                        { "OriginalPrice", 1000 },
                        { "SalePrice", 900 },
                        { "SpecialPrice", 800 }
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "2" },
                        { "BarCode", "1234567" },
                        { "OriginalPrice", 1500 },
                        { "SalePrice", 1200 },
                        { "SpecialPrice", 0 }
                    }
                };
                XSSFWorkbook errorWorkbook = new XSSFWorkbook();
                ISheet sampleShet = errorWorkbook.CreateSheet("商品金額異動");

                ICellStyle cellStyle = errorWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                int rowIndex = 0;
                int col = 0;
                IRow firstrow = sampleShet.CreateRow(rowIndex);

                ICell title01 = firstrow.CreateCell(col);
                title01.SetCellValue("項次");
                title01.CellStyle = cellStyle;
                ICell title02 = firstrow.CreateCell(++col);
                title02.SetCellValue("貨號\n(請輸入完整，包含0)");
                title02.CellStyle = cellStyle;
                sampleShet.SetColumnWidth(1, 25 * 256);
                ICell title03 = firstrow.CreateCell(2);
                title03.SetCellValue("原價(元)");
                title03.CellStyle = cellStyle;
                sampleShet.SetColumnWidth(2, 15 * 256);
                ICell title04 = firstrow.CreateCell(3);
                title04.SetCellValue("售價(元)");
                title04.CellStyle = cellStyle;
                sampleShet.SetColumnWidth(3, 15 * 256);
                ICell title05 = firstrow.CreateCell(4);
                title05.SetCellValue("特價(元)\n(商品不進行促銷，請輸入0)");
                title05.CellStyle = cellStyle;
                sampleShet.SetColumnWidth(4, 30 * 256);

                rowIndex++;
                int maxColumns = 0;
                foreach (var s in sample)
                {
                    IRow sampleRow = sampleShet.CreateRow(rowIndex);

                    ICell ItemNo = sampleRow.CreateCell(0);
                    ItemNo.SetCellValue(s["ItemNo"].ToString());
                    ItemNo.CellStyle = cellStyle;

                    ICell ProductBarcode = sampleRow.CreateCell(1);
                    ProductBarcode.SetCellValue(s["BarCode"].ToString());
                    ProductBarcode.CellStyle = cellStyle;

                    ICell OriginalPrice = sampleRow.CreateCell(2);
                    OriginalPrice.SetCellValue((int)s["OriginalPrice"]);
                    OriginalPrice.CellStyle = cellStyle;

                    ICell SalePrice = sampleRow.CreateCell(3);
                    SalePrice.SetCellValue((int)s["SalePrice"]);
                    SalePrice.CellStyle = cellStyle;

                    ICell SpecialPrice = sampleRow.CreateCell(4);
                    SpecialPrice.SetCellValue((int)s["SpecialPrice"]);
                    SpecialPrice.CellStyle = cellStyle;


                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, sampleRow.LastCellNum);
                }

                for (int i = 0; i < maxColumns; i++)
                {
                    sampleShet.SetColumnWidth(maxColumns, 20 * 256);
                }
                MemoryStream ms = new MemoryStream();
                errorWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EC後台-{execDesc}-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 上傳商品金額異動檔案
        /// </summary>
        /// <param name = "file" ></ param >
        /// < returns ></ returns >
        [HttpPost("importPriceExcel")]
        public async Task<IActionResult> ImportPriceExcelAsync(UploadData form)
        {
            string execDesc = "上傳商品金額異動檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                return await _productService.ImportPriceExcelAsync(form.File);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }
        #endregion

        #region 匯入商品館別異動
        /// <summary>
        /// 後臺商品金額異動範例下載
        /// </summary>
        /// <returns></returns>
        [HttpPost("importEditMenuFileExample")]
        public IActionResult MenuSampleFile()
        {
            string execDesc = "後臺商品主館別異動範例下載";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                List<Dictionary<string, object>> sample = new List<Dictionary<string, object>>
                {
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "1" },
                        { "ProductBarcode", "0123456" },
                        { "MainMenuId", 45 }
                    },
                    new Dictionary<string, object>
                    {
                        { "ItemNo", "2" },
                        { "ProductBarcode", "1234567" },
                        { "MainMenuId", 71 }
                    }
                };
                XSSFWorkbook menuWorkbook = new XSSFWorkbook();
                ISheet sampleSheet = menuWorkbook.CreateSheet("商品主館別異動");
                ISheet menuSheet = menuWorkbook.CreateSheet("最下層館別列表");

                ICellStyle cellStyle = menuWorkbook.CreateCellStyle();
                cellStyle.BorderTop = BorderStyle.Thin;
                cellStyle.BorderBottom = BorderStyle.Thin;
                cellStyle.BorderLeft = BorderStyle.Thin;
                cellStyle.BorderRight = BorderStyle.Thin;
                cellStyle.WrapText = true;
                cellStyle.VerticalAlignment = VerticalAlignment.Center;

                #region 商品主館別異動
                int rowIndex = 0;
                int col = 0;
                IRow firstrow = sampleSheet.CreateRow(rowIndex);

                ICell title01 = firstrow.CreateCell(col);
                title01.SetCellValue("項次");
                title01.CellStyle = cellStyle;
                ICell title02 = firstrow.CreateCell(++col);
                title02.SetCellValue("貨號\n(請輸入完整，包含0)");
                title02.CellStyle = cellStyle;
                sampleSheet.SetColumnWidth(1, 25 * 256);
                ICell title03 = firstrow.CreateCell(2);
                title03.SetCellValue("主館別ID");
                title03.CellStyle = cellStyle;
                sampleSheet.SetColumnWidth(2, 15 * 256);
                

                rowIndex++;
                int maxColumns = 0;
                foreach (var s in sample)
                {
                    IRow sampleRow = sampleSheet.CreateRow(rowIndex);

                    ICell ItemNo = sampleRow.CreateCell(0);
                    ItemNo.SetCellValue(s["ItemNo"].ToString());
                    ItemNo.CellStyle = cellStyle;

                    ICell ProductBarcode = sampleRow.CreateCell(1);
                    ProductBarcode.SetCellValue(s["ProductBarcode"].ToString());
                    ProductBarcode.CellStyle = cellStyle;

                    ICell OriginalPrice = sampleRow.CreateCell(2);
                    OriginalPrice.SetCellValue((int)s["MainMenuId"]);
                    OriginalPrice.CellStyle = cellStyle;

                    rowIndex++;
                    maxColumns = Math.Max(maxColumns, sampleRow.LastCellNum);
                }

                for (int i = 0; i < maxColumns; i++)
                {
                    sampleSheet.SetColumnWidth(maxColumns, 20 * 256);
                }
                #endregion

                var menuList = _catalogMenuRepository.Query();
                var middleMenuList = menuList.Where(x => x.ParentMenuId != null).Select(x => x.Id).ToList();
                var lowMenuList = menuList.Where(x => x.ParentMenuId != null && middleMenuList.Contains(x.ParentMenuId.Value)).ToList();
                List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();

                foreach (var menu in lowMenuList)
                {
                    Dictionary<string, object> menuDict = new Dictionary<string, object>();
                    List<ProductsByMenu> menulist = new List<ProductsByMenu>();

                    bool hasParent = menu.ParentMenuId == null ? false : true;
                    long pid = menu.ParentMenuId == null ? 0 : menu.ParentMenuId.Value;
                    while (hasParent)
                    {
                        var pmenu = _catalogMenuRepository.Query().FirstOrDefault(x => x.Id == pid);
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
                    menuDict.Add("MenuID", menu.Id);
                    menuDict.Add("MenuName", menu.MenuName);
                    menuDict.Add("ParentMenuName", menuNameString);

                    list.Add(menuDict);
                }

                int menuRowIndex = default;
                int menuCol = 0;
                IRow menuFirstRow = menuSheet.CreateRow(menuRowIndex);

                ICell menuTitle01 = menuFirstRow.CreateCell(menuCol);
                menuTitle01.SetCellValue("館別ID");
                menuTitle01.CellStyle = cellStyle;
                menuSheet.SetColumnWidth(0, 10 * 256);
                ICell menuTitle02 = menuFirstRow.CreateCell(++menuCol);
                menuTitle02.SetCellValue("館別名稱");
                menuTitle02.CellStyle = cellStyle;
                menuSheet.SetColumnWidth(1, 20 * 256);
                ICell menuTitle03 = menuFirstRow.CreateCell(++menuCol);
                menuTitle03.SetCellValue("上層館別名稱");
                menuTitle03.CellStyle = cellStyle;
                menuSheet.SetColumnWidth(2, 35 * 256);

                menuRowIndex++;
                int menuMaxColumns = 0;
                foreach (var s in list)
                {
                    IRow menuRow = menuSheet.CreateRow(menuRowIndex);

                    ICell MenuId = menuRow.CreateCell(0);
                    MenuId.SetCellValue(s["MenuID"].ToString());
                    MenuId.CellStyle = cellStyle;

                    ICell MenuName = menuRow.CreateCell(1);
                    MenuName.SetCellValue(s["MenuName"].ToString());
                    MenuName.CellStyle = cellStyle;

                    ICell ParentMenuName = menuRow.CreateCell(2);
                    ParentMenuName.SetCellValue(s["ParentMenuName"].ToString());
                    ParentMenuName.CellStyle = cellStyle;

                    menuRowIndex++;
                    menuMaxColumns = Math.Max(menuMaxColumns, menuRow.LastCellNum);
                }

                for (int i = 0; i < menuMaxColumns; i++)
                {
                    menuSheet.SetColumnWidth(menuMaxColumns, 20 * 256);
                }


                MemoryStream ms = new MemoryStream();
                menuWorkbook.Write(ms);
                return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EC後台-{execDesc}-匯入格式.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 上傳商品館別異動檔案
        /// </summary>
        /// <param name = "file" ></ param >
        /// < returns ></ returns >
        [HttpPost("importMenuExcel")]
        public async Task<IActionResult> importMenuExcelAsync(UploadData form)
        {
            string execDesc = "上傳商品金額異動檔案";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                _logger.LogInformation($"{execDesc}call service");
                return await _productService.ImportMenuExcelAsync(form.File);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        [HttpGet("lowerMenuList")]
        public IActionResult GetLowerMenuList()
        {
            string execDesc = "查最下層館別";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                _logger.LogInformation($"{execDesc}call service");
                var result = _productService.GetLowerMenu();
                return Json(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }
        #endregion
        [HttpPost("updateProductMainMenuId")]
        public async Task<IActionResult> UpdateProductMainMenuId([FromBody]UpdateProductMenuId form)
        {
            string execDesc = "後臺-更新商品主館別";
            _logger.LogInformation($"{execDesc}-開始");
            try
            {
                string barcode = form.BarCode;
                long menuId = form.MenuId;
                if (string.IsNullOrEmpty(barcode))
                {
                    return Json(new
                    {
                        success = false,
                        message = "貨號不可為空"
                    });
                }
                else
                {
                    var product = _productRepository.Query().Where(x => x.BarCode == barcode).FirstOrDefault();
                    if (product == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "查詢不到商品"
                        });
                    }
                    else
                    {
                        if (menuId > 0)
                        {
                            var menuList = _catalogMenuRepository.Query();
                            var middleMenuList = menuList.Where(x => x.ParentMenuId != null).Select(x => x.Id).ToList();
                            var lowMenuList = menuList.Where(x => x.ParentMenuId != null && middleMenuList.Contains(x.ParentMenuId.Value)).Select(x => x.Id).ToList();

                            if (!lowMenuList.Contains(menuId))
                            {
                                return Json(new
                                {
                                    success = false,
                                    message = $"查詢不到主館別ID[{menuId}]"
                                });
                            }
                        }
                        else
                        {
                            return Json(new
                            {
                                success = false,
                                message = $"查詢不到主館別ID[{menuId}]"
                            });
                        }
                    }
                }
                var result = await _productService.UpdateProductMainMenuIdBackend(form);
                return Json(result);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}，發生錯誤");
                return Json(new
                {
                    success = false,
                    message = $"{execDesc}，發生錯誤"
                });
            }
        }

        [HttpPost("exportProductList")]
        public async Task<IActionResult> ExportProductList([FromBody] ProductQueryForm form)
        {
            try
            {
                var success = false;
                var message = string.Empty;
                var res = new Dictionary<string, object>();

                var childCategoryList = await _categoryRepository.Query()
                    .Where(x => x.ParentId.ToString() == form.MainCategory)
                    .Select(x => x.ErpCode)
                    .ToListAsync();

                var productList = await _productRepository.Query()
                    .Include(c => c.MenuProductCombination)
                    .ThenInclude(p => p.Menu)
                    .Where(x => !x.IsDeleted &&
                        (form.Name == null || x.Name.Contains(form.Name)) &&
                        ((string.IsNullOrEmpty(form.BarCode) || x.BarCode.Contains(form.BarCode)) &&
                        (form.HasOptions == null || x.HasOptions == form.HasOptions) &&
                        (form.IsVisibleIndividually == null || x.IsVisibleIndividually == form.IsVisibleIndividually) &&
                        (form.IsPublished == null || x.IsPublished == form.IsPublished) &&
                        (string.IsNullOrEmpty(form.MilitaryNumber) || x.SN.Contains(form.MilitaryNumber)) &&
                        (form.EndTime == null || x.CreatedOn <= form.EndTime.Value.AddDays(1)) &&
                        (form.StartTime == null || x.CreatedOn >= form.StartTime) &&
                        (string.IsNullOrEmpty(form.MainCategory) || childCategoryList.Contains(x.ERPCode)) &&
                        (string.IsNullOrEmpty(form.MediumCategory) || x.ERPCode == form.MediumCategory) &&
                        (string.IsNullOrEmpty(form.AllowedSaleType) || x.AllowedSaleType.ToString() == form.AllowedSaleType)))
                    .ToListAsync();

                var result = (from pl in productList
                             join ecQuantity in _eCSaleableQuantityRepository.Query() on pl.Id equals ecQuantity.ProductId
                             select new ExportProductForm
                             {
                                 Name = pl.Name,
                                 Barcode = pl.BarCode,
                                 SaleableQuantity = ecQuantity.SaleableQuantity
                             }).ToList();

                if (result != null && result.Count > 0)
                {
                    var workbook = await _productService.ExportProductList(result);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);

                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "商品資料匯出.xlsx");
                }
                else
                {
                    _logger.LogWarning("要匯出的檔案為空");
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "商品資料匯出發生錯誤");

                // Return a BadRequest result
                return BadRequest();
            }
        }
    }
}
