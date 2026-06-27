using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.Controllers
{
    [Area("Catalog")]
    [Route("api/public/catalog")]
    public class ProductApiPublicController : Controller
    {
        private readonly IProductService _productService;
        private int _pageSize;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IMediaService _mediaService;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Brand> _brandRepository;
        private readonly IProductPricingService _productPricingService;
        private readonly IContentLocalizationService _contentLocalizationService;
        private readonly IRepository<ProductPrice> _productPriceRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<Catalog_Menu> _catalogMenuRepository;
        private readonly ILogger _logger;
        private readonly IMemberService _menberservice;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<UserAttributeValue> _userAttributeRepo;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IExternalApiService _externalApiService;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly IRepository<UserProductAllowed> _userProductAllowedRepository;

        public ProductApiPublicController(IProductService productService,
            IRepository<Product> productRepository,
            IMediaService mediaService,
            IRepository<Category> categoryRepository,
            IRepository<Brand> brandRepository,
            IProductPricingService productPricingService,
            IContentLocalizationService contentLocalizationService,
            IConfiguration config,
            IRepository<ProductPrice> productPriceRepositiry,
            IRepository<Catalog_Menu> catalogMenuRepository,
            ILoggerFactory loggerFactory,
            IMemberService memberService,
            IRepository<User> userRepo,
            IRepository<UserAttributeValue> userAttributeRepo,
            IRepository<ProductAttributeValue> productAttributeValueRepository,
            IRepository<MilitaryProduct> militaryProductRepository,
            IRepository<ProductLink> productLinkRepository,
            IRepository<ECSaleableQuantity> eCSaleableQuantityRepository,
            IRepository<UserSubData> userSubDataRepository,
            IExternalApiService externalApiService,
            IRepository<UserProductAllowed> userProductAllowedRepository)
        {
            _productService = productService;
            _productRepository = productRepository;
            _mediaService = mediaService;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
            _productPricingService = productPricingService;
            _contentLocalizationService = contentLocalizationService;
            _pageSize = config.GetValue<int>("Catalog.ProductPageSize");
            _productPriceRepository = productPriceRepositiry;
            _catalogMenuRepository = catalogMenuRepository;
            _logger = loggerFactory.CreateLogger<ProductApiPublicController>();
            _menberservice = memberService;
            _userRepo = userRepo;
            _userAttributeRepo = userAttributeRepo;
            _productAttributeValueRepository = productAttributeValueRepository;
            _militaryProductRepository = militaryProductRepository;
            _productLinkRepository = productLinkRepository;
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _externalApiService = externalApiService;
            _userSubDataRepository = userSubDataRepository;
            _userProductAllowedRepository = userProductAllowedRepository;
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
                            _logger.LogInformation("館別查詢開始");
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

        /// <summary>
        /// 分類列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("category")]
        public IActionResult CategoryList()
        {
            try
            {
                var categories = _categoryRepository.Query().Where(x => !x.IsDeleted && x.IncludeInMenu).ToList();

                var categoryMenuItems = new List<CategoryMenuItem>();
                var topCategories = categories.Where(x => !x.ParentId.HasValue).OrderByDescending(x => x.DisplayOrder);
                foreach (var category in topCategories)
                {
                    var categoryMenuItem = Map(category);
                    categoryMenuItems.Add(categoryMenuItem);
                }
                string json = JsonConvert.SerializeObject(categoryMenuItems, Formatting.None,
                            new JsonSerializerSettings()
                            {
                                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                            });
                return Ok(json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "分類列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 分類商品列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("category/{id}")]
        public IActionResult CategoryToProductList(string id)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(id))
                {
                    long cId;
                    if (long.TryParse(id, out cId))
                    {
                        var category = _categoryRepository.Query().FirstOrDefault(x => x.Id == cId && x.IsPublished);
                        if (category == null)
                        {
                            success = false;
                            message = "查無此分類。";
                        }
                        else
                        {
                            var model = new ProductsByCategory
                            {
                                CategoryId = category.Id,
                                ParentCategorId = category.ParentId,
                                CategoryName = category.Name,
                                CategorySlug = category.Slug,
                                CategoryMetaTitle = category.MetaTitle,
                                CategoryMetaKeywords = category.MetaKeywords,
                                CategoryMetaDescription = category.MetaDescription
                            };

                            var query = _productRepository.Query().Where(x => x.Categories.Any(c => c.CategoryId == category.Id) && x.IsVisibleIndividually);

                            if (query.Count() == 0)
                            {
                                model.TotalProduct = 0;
                                message = $"總共有{model.TotalProduct}項搜尋結果。";
                            }
                            else
                            {
                                var products = query
                                    .Include(x => x.ThumbnailImage).OrderBy(x => x.Id)
                                    .Select(x => ProductThumbnail.FromProduct(x))
                                    .ToList();

                                List<CategoryProductForm> form = new List<CategoryProductForm>();
                                foreach (var product in products)
                                {
                                    //var price = _productPriceRepository.Query().Where(x => x.ProductId == product.Id && x.EffectiveDate <= DateTime.Now && x.IsPublished)
                                    //    .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.Id).FirstOrDefault();
                                    var p = _productRepository.Query().Where(x => x.Id == product.Id && x.IsPublished).FirstOrDefault();
                                    if (p != null)
                                    {
                                        var cp = new CategoryProductForm
                                        {
                                            ProductId = product.Id,
                                            ProductBarCode = product.BarCode,
                                            ProductName = product.Name,
                                            ThumbnailUrl = _mediaService.GetThumbnailUrl(product.ThumbnailImage),
                                            SalePrice = p.SalePrice == null ? p.Price : p.SalePrice.Value,
                                            OriginalPrice = p.OriginalPrice == null ? 0 : p.OriginalPrice.Value,
                                        };

                                        form.Add(cp);
                                    }
                                }
                                model.CategoryProducts = form;
                                model.TotalProduct = form.Count;

                                message = $"總共有{model.TotalProduct}項搜尋結果。";
                                res.Add("model", model);
                            }
                        }
                    }
                    else
                    {
                        success = false;
                        message = "格式錯誤。";
                    }
                }
                else
                {
                    success = false;
                    message = "請選擇分類。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "分類商品列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 商品搜尋
        /// </summary>
        /// <param name="query"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("product/query")]
        public IActionResult QueryProduct([FromBody] QueryProduct form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _menberservice.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                var attributeIds = _userAttributeRepo
                                     .Query()
                                     .Where(x => x.UserId == u.User.Id)
                                     .Select(x => x.AttributeId);
                var userSub = _userSubDataRepository.Query().Where(x => x.UserId == u.User.Id).FirstOrDefault();
                if (string.IsNullOrWhiteSpace(form.Query))
                {
                    message = "請填寫關鍵字搜尋。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                string query = form.Query;
                if (!string.IsNullOrWhiteSpace(query) && query.Length > 100)
                {
                    message = "關鍵字長度不可超過100字元。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (string.IsNullOrEmpty(message))
                {
                    List<int> userAllowedSaleType = _userProductAllowedRepository.Query().Where(x => x.MemberType == userSub.MemberType).Select(x => x.AllowedSaleType).ToList();
                    var productList = _productRepository.Query()
                        .Include(x => x.AttributeValues).ThenInclude(a => a.Attribute).ThenInclude(g => g.Group)
                        .Where(x => (x.Name.Contains(query.Trim()) || x.Slug.Contains(query.Trim()) || x.SpecificationSeo.Contains(query.Trim()) || x.MetaTitle.Contains(query.Trim()) || x.DescriptionSeo.Contains(query.Trim()) || x.BarCode.Contains(query.Trim())))
                        .Where(x => x.IsVisibleIndividually && x.IsPublished && userAllowedSaleType.Contains(x.AllowedSaleType))
                        .OrderBy(x => x.BarCode)
                        .ToList();

                    if (productList.Count == 0)
                    {
                        message = $"搜尋「{query.Trim()}」，總共有0項搜尋結果。";
                    }
                    else
                    {
                        List<CategoryProductForm> productForm = new List<CategoryProductForm>();
                        foreach (var product in productList)
                        {
                            // 限購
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
                            var cp = new CategoryProductForm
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
                            productForm.Add(cp);

                            #region 註解(軍眷不能看到A類)
                            //if (u.User.MemberType == 3)
                            //{
                            //    if (!CategoryNo.Equals("A"))
                            //    {
                            //        productForm.Add(cp);
                            //    }
                            //}
                            //else
                            //{
                            //    productForm.Add(cp);
                            //}
                            #endregion

                        }
                        message = $"搜尋「{query.Trim()}」，總共有{productForm.Count}項搜尋結果。";
                        res.Add("products", productForm);
                    }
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
        /// 查詢門市庫存
        /// </summary>
        /// <param name = "form" ></ param >
        /// < returns ></ returns >
        [HttpPost("pcQuantity/query")]
        public IActionResult GetProductStoreQuantity([FromBody] PcQuantityForm form)
        {
            PCQuntityResult result = new PCQuntityResult();
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (form.id != 0)
                {
                    result = _productService.GetPCSaleableQuantity(form.id);
                    res.Add("queryResult", result);
                    success = true;
                    message = "查詢成功。";
                }
                else
                {
                    res.Add("queryResult", result);
                    success = false;
                    message = "沒有商品Id。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢門市庫存發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢EC庫存
        /// </summary>
        /// <param name = "form" ></ param >
        /// < returns ></ returns >
        [HttpPost("ecQuantity/query")]
        public IActionResult GetProductEcQuantity([FromBody] ProductIdForm form)
        {
            ECSaleableQuantity result = new ECSaleableQuantity();
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (form.id != 0)
                {
                    result = _productService.GetECSaleableQuantity(form.id);
                    res.Add("ecQuantity", result);
                    success = true;
                    message = "查詢成功。";
                }
                else
                {
                    res.Add("ecQuantity", result);
                    success = false;
                    message = "沒有商品Id。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢EC庫存發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢EC庫存(含商品規格的庫存)
        /// </summary>
        /// <param name = "form" ></ param >
        /// < returns ></ returns >
        [HttpPost("ecQuantity/query/total")]
        public IActionResult GetProductTotalEcQuantity([FromBody] ProductIdForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (form.id != 0)
                {
                    var totalQuantity = _productService.GetECSaleableTotalQuantity(form.id);
                    res.Add("totalQuantity", totalQuantity);
                    success = true;
                    message = "查詢成功。";
                }
                else
                {
                    success = false;
                    message = "沒有商品Id。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢EC庫存發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢生產履歷
        /// </summary>
        /// <param name = "form" ></ param >
        /// < returns ></ returns >
        [HttpPost("productPdf")]
        public IActionResult GetProductPdf([FromBody] ProductIdForm form)
        {
            ProductHistoryData result = new ProductHistoryData();
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (form.id != 0)
                {
                    result = _productService.ProductHistory(form.id);
                    res.Add("pdf", result);
                    success = true;
                    message = "查詢成功。";
                }
                else
                {
                    res.Add("pdf", result);
                    success = false;
                    message = "沒有商品Id。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢生產履歷發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 館別列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("menu")]
        public IActionResult MenuList()
        {
            try
            {
                var menu = _catalogMenuRepository.Query().Where(x => x.IsPublished).OrderBy(x => x.MenuLevel).ThenBy(x => x.Id).ToList();
                var topMenu = menu.Where(x => !x.ParentMenuId.HasValue);

                List<MenuForm> form = new List<MenuForm>();
                foreach (var item in topMenu)
                {
                    var menuFormItem = MapMenu(item);
                    form.Add(menuFormItem);
                }
                form = form.OrderBy(x => x.MenuLevel).ThenBy(x => x.MenuId).ToList();
                string json = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });


                return Ok(json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "館別列表發生錯誤");
                return BadRequest();
            }
        }

        [HttpGet("getBreadcrumb/{id}")]
        public IActionResult GetBreadcrumb(string id)
        {
            bool success = true;
            string message = "";
            var res = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(id))
            {
                List<ProductsByMenu> list = new List<ProductsByMenu>();
                long cId;
                if (long.TryParse(id, out cId))
                {
                    var menu = _catalogMenuRepository.Query().FirstOrDefault(x => x.Id == cId && x.IsPublished);
                    if (menu == null)
                    {
                        success = false;
                        message = "查無此館別。";
                    }
                    else
                    {
                        ProductsByMenu productsMenu = new ProductsByMenu
                        {
                            MenuId = menu.Id,
                            ParentMenuId = menu.ParentMenuId,
                            MenuName = menu.MenuName
                        };
                        list.Add(productsMenu);

                        bool hasParent = menu.ParentMenuId == null ? false : true;
                        long pid = menu.ParentMenuId == null ? 0 : menu.ParentMenuId.Value;
                        while (hasParent)
                        {
                            var pmenu = _catalogMenuRepository.Query().FirstOrDefault(x => x.Id == pid && x.IsPublished);
                            if (pmenu != null)
                            {
                                ProductsByMenu ParentProductsMenu = new ProductsByMenu
                                {
                                    MenuId = pmenu.Id,
                                    ParentMenuId = pmenu.ParentMenuId,
                                    MenuName = pmenu.MenuName
                                };
                                list.Add(ParentProductsMenu);
                                hasParent = pmenu.ParentMenuId == null ? false : true;
                                pid = pmenu.ParentMenuId == null ? 0 : pmenu.ParentMenuId.Value;
                            }
                            else
                            {
                                hasParent = false;
                            }
                        }
                        list.Reverse();
                        res.Add("model", productsMenu);
                        res.Add("crumb", list);
                        message = "取得麵包屑結束。";
                    }
                }
                else
                {
                    success = false;
                    message = "格式錯誤。";
                }
            }
            else
            {
                success = false;
                message = "請選擇館別。";
            }
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        /// <summary>
        /// 館別商品列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("menu")]
        public IActionResult MenuToProductList([FromBody] MenuTokenForm form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var s = _menberservice.CheckToken(form.ApiToken);
                if (s.Success)
                {
                    if (!string.IsNullOrEmpty(form.MenuId))
                    {
                        long cId;
                        if (long.TryParse(form.MenuId, out cId))
                        {
                            var menu = _catalogMenuRepository.Query().FirstOrDefault(x => x.Id == cId && x.IsPublished);
                            if (menu == null)
                            {
                                success = false;
                                message = "館別資料更新中，請稍後。";
                            }
                            else
                            {
                                Dictionary<string, List<MenuProductForm>> result = _productService.GetProductsByMenu(cId, s.Token.UserId);
                                ProductsByMenu productsMenu = new ProductsByMenu
                                {
                                    MenuId = menu.Id,
                                    ParentMenuId = menu.ParentMenuId,
                                    MenuName = menu.MenuName,
                                    TotalProduct = result["form"].Count,
                                    Products = result["form"],
                                    TotalChildProduct = result["childForm"].Count,
                                    ChildProducts = result["childForm"]
                                };
                                var children = _catalogMenuRepository.Query().Where(x => x.ParentMenuId == cId && x.IsPublished == true).Select(x => new
                                {
                                    id = x.Id,
                                    menuName = x.MenuName,
                                    menuLevel = x.MenuLevel,
                                    imageName = x.ImageName,
                                    imageUrl = x.ImageUrl,
                                }).OrderBy(x => x.menuLevel).ToList();

                                int resCount = productsMenu.TotalProduct != 0 ? productsMenu.TotalProduct : productsMenu.TotalChildProduct != 0 ? productsMenu.TotalChildProduct : 0;
                                res.Add("model", productsMenu);
                                res.Add("children", children);
                                message = $"總共有{resCount}項搜尋結果。";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "格式錯誤。";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "請選擇館別。";
                    }
                }
                else
                {
                    success = false;
                    message = s.Message;
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "館別商品列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 館別商品列表
        /// </summary>
        /// <param name="form">查詢物件</param>
        /// <returns></returns>
        [HttpPost("menubypage")]
        public IActionResult MenuToProductListByPage([FromBody] MenuByPageTokenForm form)
        {
            string execDesc = "查詢館別商品列表(分頁)";
            try
            {
                _logger.LogInformation($"{execDesc}開始，參數 form: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var s = _menberservice.CheckToken(form.ApiToken);
                if (s.Success)
                {
                    if (!string.IsNullOrEmpty(form.MenuId))
                    {
                        long cId;
                        if (long.TryParse(form.MenuId, out cId))
                        {
                            var menu = _catalogMenuRepository.Query().FirstOrDefault(x => x.Id == cId && x.IsPublished);
                            if (menu == null)
                            {
                                success = false;
                                message = "館別資料更新中，請稍後。";
                            }
                            else
                            {
                                Dictionary<string, List<MenuProductForm>> result = _productService.GetProductsByMenuPage(cId, s.Token.UserId, form.CurrentPage, form.SortType, form.IsReturnToList);
                                ProductsByMenu productsMenu = new ProductsByMenu
                                {
                                    MenuId = menu.Id,
                                    ParentMenuId = menu.ParentMenuId,
                                    MenuName = menu.MenuName,
                                    TotalProduct = result["form"].Count,
                                    Products = result["form"],
                                    TotalChildProduct = result["childForm"].Count,
                                    ChildProducts = result["childForm"]
                                };
                                var children = _catalogMenuRepository.Query().Where(x => x.ParentMenuId == cId && x.IsPublished == true).Select(x => new
                                {
                                    id = x.Id,
                                    menuName = x.MenuName,
                                    menuLevel = x.MenuLevel,
                                    imageName = x.ImageName,
                                    imageUrl = x.ImageUrl,
                                }).OrderBy(x => x.menuLevel).ToList();

                                res.Add("model", productsMenu);
                                res.Add("children", children);
                                res.Add("nextPage", (result["form"].Count > 0 || result["childForm"].Count > 0 ? form.CurrentPage + 1 : form.CurrentPage));

                                message = $"總共有{productsMenu.TotalProduct}項搜尋結果。";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "格式錯誤。";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "請選擇館別。";
                    }
                }
                else
                {
                    success = false;
                    message = s.Message;
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "館別商品列表發生錯誤");
                return BadRequest();
            }
        }

        private CategoryMenuItem Map(Category category)
        {
            var categoryMenuItem = new CategoryMenuItem
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                TotalProduct = TotalProduct(category.Id),
                CategoryImage = _mediaService.GetThumbnailUrl(category.ThumbnailImage),
                IsMilitary = category.IsMilitary
            };

            var childCategories = category.Children;
            foreach (var childCategory in childCategories.OrderByDescending(x => x.DisplayOrder))
            {
                var childCategoryMenuItem = Map(childCategory);
                categoryMenuItem.AddChildItem(childCategoryMenuItem);
            }

            return categoryMenuItem;
        }

        private int TotalProduct(long id)
        {
            var category = _categoryRepository.Query().FirstOrDefault(x => x.Id == id);
            int totalProduct = 0;
            var product = _productRepository
                .Query()
                .Where(x => x.Categories.Any(c => c.CategoryId == category.Id) && x.IsPublished && x.IsVisibleIndividually);

            if (product.Count() == 0)
            {
                totalProduct = 0;
            }
            else
            {
                totalProduct = product.Count();
            }
            Debug.WriteLine("id" + id + "totalProduct" + totalProduct);
            return totalProduct;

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



    }
}
