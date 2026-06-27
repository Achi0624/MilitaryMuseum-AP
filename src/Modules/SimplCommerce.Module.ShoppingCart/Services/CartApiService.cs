using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Pricing.Services;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;
using SimplCommerce.Module.ShoppingCart.Models;

namespace SimplCommerce.Module.ShoppingCart.Services
{
    public class CartApiService : ICartApiService
    {
        private readonly bool _isProductPriceIncludeTax;
        private readonly ILogger _logger;
        private readonly IMediaService _mediaService;
        private readonly ICouponService _couponService;
        private readonly ICurrencyService _currencyService;
        private readonly IExternalApiService _externalApiService;
        private readonly IMemberService _memberService;
        private readonly IProductService _productService;
        private readonly IStringLocalizer _localizer;
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<CartItem> _cartItemRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductAllowedSaleType> _productAllowedSaleTypeRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<ProductPrice> _productPriceRepository;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly IRepository<UserProductAllowed> _userProductAllowedRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;



        public CartApiService(IRepository<Cart> cartRepository,
            IRepository<CartItem> cartItemRepository,
            ICouponService couponService,
            IMediaService mediaService,
            IConfiguration config,
            ICurrencyService currencyService,
            IStringLocalizerFactory stringLocalizerFactory,
            IRepository<Product> productRepository,
            IRepository<ProductPrice> productPriceRepository,
            ILoggerFactory loggerFactory,
            IMemberService memberService,
            IProductService productService,
            IExternalApiService externalApiService,
            IRepository<UserSubData> userSubDataRepository,
            IRepository<UserProductAllowed> userProductAllowedRepository,
            IRepository<ProductAllowedSaleType> productAllowedSaleTypeRepository,
            IRepository<ProductLink> productLinkRepository,
            IRepository<SystemValue> systemValueRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _couponService = couponService;
            _mediaService = mediaService;
            _currencyService = currencyService;
            _isProductPriceIncludeTax = config.GetValue<bool>("Catalog.IsProductPriceIncludeTax");
            _localizer = stringLocalizerFactory.Create(null);
            _productRepository = productRepository;
            _productPriceRepository = productPriceRepository;
            _logger = loggerFactory.CreateLogger<CartApiService>();
            _externalApiService = externalApiService;
            _memberService = memberService;
            _productService = productService;
            _userSubDataRepository = userSubDataRepository;
            _userProductAllowedRepository = userProductAllowedRepository;
            _productAllowedSaleTypeRepository = productAllowedSaleTypeRepository;
            _productLinkRepository = productLinkRepository;
            _systemValueRepository = systemValueRepository;
        }

        public IQueryable<Cart> Query()
        {
            return _cartRepository.Query();
        }

        public Task<Cart> GetActiveCart(long customerId)
        {
            return GetActiveCart(customerId, customerId);
        }

        public async Task<Cart> GetActiveCart(long customerId, long createdById)
        {
            return await _cartRepository.Query()
                .Include(x => x.Items).ThenInclude(x => x.Product)
                .Where(x => x.CustomerId == customerId && x.CreatedById == createdById && x.IsActive && x.OrderType == 1).FirstOrDefaultAsync();
        }

        public Task<Cart> GetActiveCartQuantity(long customerId)
        {
            return GetActiveCartQuantity(customerId, customerId);
        }

        public async Task<Cart> GetActiveCartQuantity(long customerId, long createdById)
        {
            return await _cartRepository.Query()
                .Include(x => x.Items).ThenInclude(x => x.Product)
                .Where(x => x.CustomerId == customerId && x.CreatedById == createdById && x.IsActive && x.OrderType == 2).FirstOrDefaultAsync();
        }

        public Task<Cart> GetActiveCartPre(long customerId)
        {
            return GetActiveCartPre(customerId, customerId);
        }

        public async Task<Cart> GetActiveCartPre(long customerId, long createdById)
        {
            return await _cartRepository.Query()
                .Include(x => x.Items).ThenInclude(x => x.Product)
                .Where(x => x.CustomerId == customerId && x.CreatedById == createdById && x.IsActive && x.OrderType == 3).FirstOrDefaultAsync();
        }

        public Task<Cart> GetActiveCartCommon(long customerId)
        {
            return GetActiveCartCommon(customerId, customerId);
        }

        public async Task<Cart> GetActiveCartCommon(long customerId, long createdById)
        {
            return await _cartRepository.Query()
                .Include(x => x.Items).ThenInclude(x => x.Product)
                .Where(x => x.CustomerId == customerId && x.CreatedById == createdById && x.IsActive && x.OrderType == 4).FirstOrDefaultAsync();
        }

        public Task<Cart> GetActiveCartCommonQuantity(long customerId)
        {
            return GetActiveCartCommonQuantity(customerId, customerId);
        }

        public async Task<Cart> GetActiveCartCommonQuantity(long customerId, long createdById)
        {
            return await _cartRepository.Query()
                .Include(x => x.Items).ThenInclude(x => x.Product)
                .Where(x => x.CustomerId == customerId && x.CreatedById == createdById && x.IsActive && x.OrderType == 5).FirstOrDefaultAsync();
        }

        public Task<Cart> GetActiveCartCommonPre(long customerId)
        {
            return GetActiveCartCommonPre(customerId, customerId);
        }

        public async Task<Cart> GetActiveCartCommonPre(long customerId, long createdById)
        {
            return await _cartRepository.Query()
                .Include(x => x.Items).ThenInclude(x => x.Product)
                .Where(x => x.CustomerId == customerId && x.CreatedById == createdById && x.IsActive && x.OrderType == 6).FirstOrDefaultAsync();
        }

        public List<Cart> GetActiveCartList(long customerId)
        {
            return GetActiveCartList(customerId, customerId);
        }

        public List<Cart> GetActiveCartList(long customerId, long createdById)
        {
            return _cartRepository.Query()
                .Include(x => x.Items)
                .Where(x => x.CustomerId == customerId && x.CreatedById == createdById && x.IsActive).ToList();
        }

        public async Task<AddToCartResult> AddToCart(long customerId, long productId, int quantity, int orderType)
        {
            return await AddToCart(customerId, customerId, productId, quantity, orderType);
        }

        public async Task<AddToCartResult> AddToCart(long customerId, long createdById, long productId, int quantity, int orderType)
        {
            var addToCartResult = new AddToCartResult { Success = false };

            if (quantity <= 0)
            {
                addToCartResult.ErrorMessage = _localizer["The quantity must be larger than zero"].Value;
                addToCartResult.ErrorCode = "wrong-quantity";
                return addToCartResult;
            }
            Cart? cart = new Cart();
            if (orderType == 1)
            {
                cart = await GetActiveCart(customerId, createdById);
            } 
            else if (orderType == 2) 
            {
                cart = await GetActiveCartQuantity(customerId, createdById);
            }
            else if (orderType == 3)
            {
                cart = await GetActiveCartPre(customerId, createdById);
            }
            else if (orderType == 4)
            {
                cart = await GetActiveCartCommon(customerId, createdById);
            }
            else if (orderType == 5)
            {
                cart = await GetActiveCartCommonQuantity(customerId, createdById);
            }
            else if (orderType == 6)
            {
                cart = await GetActiveCartCommonPre(customerId, createdById);
            }
            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId,
                    CreatedById = createdById,
                    CreatedOn = DateTimeOffset.Now,
                    LatestUpdatedOn = DateTimeOffset.Now,
                    IsActive = true,
                    ShippingMethod = 1,
                    OrderType = orderType
                };

                _cartRepository.Add(cart);
            }
            else
            {
                bool lockedOnCheckout = (bool)(cart.LockedOnCheckout == null ? false : cart.LockedOnCheckout);
                if (lockedOnCheckout)
                {
                    addToCartResult.ErrorMessage = _localizer["Cart is locked for checkout. Please complete the checkout first."].Value;
                    addToCartResult.ErrorCode = "cart-locked";
                    return addToCartResult;
                }

                cart = await _cartRepository.Query().Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == cart.Id);
            }

            var cartItem = cart.Items.FirstOrDefault(x => x.ProductId == productId);
            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    Cart = cart,
                    ProductId = productId,
                    Quantity = quantity,
                    CreatedOn = DateTimeOffset.Now
                };

                cart.Items.Add(cartItem);
            }
            else
            {
                cartItem.Quantity = cartItem.Quantity + quantity;
            }

            await _cartRepository.SaveChangesAsync();
            await _cartItemRepository.SaveChangesAsync();


            addToCartResult.Success = true;
            return addToCartResult;
        }

        public async Task<AddToCartResult> UpdateToCart(long customerId, long productId, int quantity, int orderType)
        {
            return await UpdateToCart(customerId, customerId, productId, quantity, orderType);
        }
        public async Task<AddToCartResult> UpdateToCart(long customerId, long createdById, long productId, int quantity, int orderType)
        {
            var addToCartResult = new AddToCartResult { Success = false };

            if (quantity <= 0)
            {
                addToCartResult.ErrorMessage = _localizer["The quantity must be larger than zero"].Value;
                addToCartResult.ErrorCode = "wrong-quantity";
                return addToCartResult;
            }
            Cart? cart = new Cart();
            if (orderType == 1)
            {
                cart = await GetActiveCart(customerId, createdById);
            }
            else if (orderType == 2)
            {
                cart = await GetActiveCartQuantity(customerId, createdById);
            }
            else if (orderType == 3)
            {
                cart = await GetActiveCartPre(customerId, createdById);
            }
            else if (orderType == 4)
            {
                cart = await GetActiveCartCommon(customerId, createdById);
            }
            else if (orderType == 5)
            {
                cart = await GetActiveCartCommonQuantity(customerId, createdById);
            }
            else if (orderType == 6)
            {
                cart = await GetActiveCartCommonPre(customerId, createdById);
            }
            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId,
                    CreatedById = createdById,
                    CreatedOn = DateTimeOffset.Now,
                    LatestUpdatedOn = DateTimeOffset.Now,
                    IsActive = true,
                    ShippingMethod = 1,
                    OrderType = orderType
                };

                _cartRepository.Add(cart);
            }
            else
            {
                bool lockedOnCheckout = (bool)(cart.LockedOnCheckout == null ? false : cart.LockedOnCheckout);
                if (lockedOnCheckout)
                {
                    addToCartResult.ErrorMessage = _localizer["Cart is locked for checkout. Please complete the checkout first."].Value;
                    addToCartResult.ErrorCode = "cart-locked";
                    return addToCartResult;
                }

                cart = await _cartRepository.Query().Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == cart.Id);
            }

            var cartItem = cart.Items.FirstOrDefault(x => x.ProductId == productId);
            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    Cart = cart,
                    ProductId = productId,
                    Quantity = quantity,
                    CreatedOn = DateTimeOffset.Now
                };

                cart.Items.Add(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
            }

            await _cartRepository.SaveChangesAsync();
            await _cartItemRepository.SaveChangesAsync();

            addToCartResult.Success = true;
            return addToCartResult;
        }

        public async Task<CartVm> GetActiveCartDetails(long customerId, int orderType)
        {
            return await GetActiveCartDetails(customerId, customerId, orderType);
        }

        // TODO separate getting product thumbnail, varation options from here
        public async Task<CartVm> GetActiveCartDetails(long customerId, long createdById, int orderType)
        {
            Cart? cart = new Cart();
            if (orderType == 1)
            {
                cart = await GetActiveCart(customerId, createdById);
            }
            else if (orderType == 2)
            {
                cart = await GetActiveCartQuantity(customerId, createdById);
            }
            else if (orderType == 3)
            {
                cart = await GetActiveCartPre(customerId, createdById);
            }
            else if (orderType == 4)
            {
                cart = await GetActiveCartCommon(customerId, createdById);
            }
            else if (orderType == 5)
            {
                cart = await GetActiveCartCommonQuantity(customerId, createdById);
            }
            else if (orderType == 6)
            {
                cart = await GetActiveCartCommonPre(customerId, createdById);
            }
            if (cart == null)
            {
                return null;
            }

            var cartVm = new CartVm(_currencyService)
            {
                Id = cart.Id,
                CouponCode = cart.CouponCode,
                IsProductPriceIncludeTax = (bool)cart.IsProductPriceIncludeTax,
                TaxAmount = cart.TaxAmount,
                ShippingAmount = cart.ShippingAmount,
                OrderNote = cart.OrderNote,
                LockedOnCheckout = (bool)(cart.LockedOnCheckout == null ? false : cart.LockedOnCheckout)
            };

            cartVm.Items = _cartItemRepository
                .Query()
                .Include(x => x.Product).ThenInclude(p => p.ThumbnailImage)
                .Include(x => x.Product).ThenInclude(p => p.OptionCombinations).ThenInclude(o => o.Option)
                .Where(x => x.CartId == cart.Id).ToList()
                .Select(x => new ShoppingCartItemVm(_currencyService)
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    ProductPrice = x.Product.Price,
                    ProductStockQuantity = x.Product.StockQuantity,
                    ProductStockTrackingIsEnabled = x.Product.StockTrackingIsEnabled,
                    IsProductAvailabeToOrder = x.Product.IsAllowToOrder && x.Product.IsPublished && !x.Product.IsDeleted,
                    ProductImage = _mediaService.GetThumbnailUrl(x.Product.ThumbnailImage),
                    Quantity = x.Quantity,
                    VariationOptions = ShoppingCartItemVm.GetVariationOption(x.Product)
                }).ToList();

            cartVm.SubTotal = cartVm.Items.Sum(x => x.Quantity * x.ProductPrice);
            if (!string.IsNullOrWhiteSpace(cartVm.CouponCode))
            {
                var cartInfoForCoupon = new CartInfoForCoupon
                {
                    Items = cartVm.Items.Select(x => new CartItemForCoupon { ProductId = x.ProductId, Quantity = x.Quantity }).ToList()
                };
                var couponValidationResult = await _couponService.Validate(customerId, cartVm.CouponCode, cartInfoForCoupon);
                if (couponValidationResult.Succeeded)
                {
                    cartVm.Discount = couponValidationResult.DiscountAmount;
                }
                else
                {
                    cartVm.CouponValidationErrorMessage = couponValidationResult.ErrorMessage;
                }
            }

            return cartVm;
        }

        public async Task<CouponValidationResult> ApplyCoupon(long cartId, string couponCode)
        {
            var cart = _cartRepository.Query().Include(x => x.Items).FirstOrDefault(x => x.Id == cartId);

            var cartInfoForCoupon = new CartInfoForCoupon
            {
                Items = cart.Items.Select(x => new CartItemForCoupon { ProductId = x.ProductId, Quantity = x.Quantity }).ToList()
            };
            var couponValidationResult = await _couponService.Validate(cart.CustomerId, couponCode, cartInfoForCoupon);
            if (couponValidationResult.Succeeded)
            {
                cart.CouponCode = couponCode;
                cart.CouponRuleName = couponValidationResult.CouponRuleName;
                _cartItemRepository.SaveChanges();
            }

            return couponValidationResult;
        }

        public async Task MigrateCart(long fromUserId, long toUserId)
        {
            var cartFrom = await GetActiveCart(fromUserId);
            if (cartFrom != null && cartFrom.Items.Any())
            {
                var cartTo = await GetActiveCart(toUserId);
                if (cartTo == null)
                {
                    cartTo = new Cart
                    {
                        CustomerId = toUserId,
                        CreatedById = toUserId,
                        IsProductPriceIncludeTax = cartFrom.IsProductPriceIncludeTax
                    };

                    _cartRepository.Add(cartTo);
                }

                foreach (var fromItem in cartFrom.Items)
                {
                    var toItem = cartTo.Items.FirstOrDefault(x => x.ProductId == fromItem.ProductId);
                    if (toItem == null)
                    {
                        toItem = new CartItem
                        {
                            Cart = cartTo,
                            ProductId = fromItem.ProductId,
                            Quantity = fromItem.Quantity,
                            CreatedOn = DateTimeOffset.Now
                        };
                        cartTo.Items.Add(toItem);
                    }
                    else
                    {
                        toItem.Quantity = toItem.Quantity + fromItem.Quantity;
                    }
                }

               await _cartRepository.SaveChangesAsync();
            }
        }

        public async Task UnlockCart(Cart cart)
        {
            if(cart == null)
            {
                throw new ArgumentNullException(nameof(cart));
            }

            bool lockedOnCheckout = (bool)(cart.LockedOnCheckout == null ? false : cart.LockedOnCheckout);
            if (lockedOnCheckout)
            {
                cart.LockedOnCheckout = false;
                await _cartRepository.SaveChangesAsync();
            }
        }

        public async Task<CartForm> GetCartDetails(long customerId, int orderType)
        {
            Cart? cart = new Cart();
            if (orderType == 1)
            {
                cart = await GetActiveCart(customerId);
            }
            else if (orderType == 2)
            {
                cart = await GetActiveCartQuantity(customerId);
            }
            else if (orderType == 3)
            {
                cart = await GetActiveCartPre(customerId);
            }
            else if (orderType == 4)
            {
                cart = await GetActiveCartCommon(customerId);
            }
            else if (orderType == 5)
            {
                cart = await GetActiveCartCommonQuantity(customerId);
            }
            else if (orderType == 6)
            {
                cart = await GetActiveCartCommonPre(customerId);
            }
            if (cart == null)
            {
                return null;
            }

            var cartForm = new CartForm
            {
                Id = cart.Id,
                LockedOnCheckout = cart.LockedOnCheckout
            };

            cartForm.Items = _cartItemRepository
                .Query()
                .Include(x => x.Product).ThenInclude(a => a.AttributeValues).ThenInclude(a => a.Attribute)
                .Where(x => x.CartId == cart.Id).ToList()
                .Select(x => new CartItemsForm
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    ProductStockQuantity = x.Product.StockQuantity,
                    ProductImage = _mediaService.GetProductThumbnailUrl(x.Product.Id),
                    ProductSalePrice = string.Empty,
                    ProductOriginalPrice = string.Empty,
                    Quantity = x.Quantity,
                    CreatedOn = x.CreatedOn,
                    ProductAttribute = x.Product.AttributeValues,
                    MeasrueType = x.Product.MeasrueType,
                    IsPublished = x.Product.IsPublished,
                    PreOrderShippingDate = x.Product.PreOrderShippingDate
                }).ToList();

            foreach (var item in cartForm.Items)
            {
                var p = _productRepository.Query().Where(x => x.Id == item.ProductId && x.IsPublished).FirstOrDefault();
                if (p != null)
                {
                    item.ProductSalePrice = (_externalApiService.GetActualPrice(p) ?? default).ToString();
                    item.ProductOriginalPrice = (p.OriginalPrice ?? default).ToString();
                }
            }
            cartForm.Items = cartForm.Items.Where(Items => Items.ProductSalePrice != null && Items.ProductOriginalPrice != null).OrderByDescending(item => item.CreatedOn).ToList();
            return cartForm;
        }

        public async Task DeleteFromCart(long cartId, long productId)
        {
            CartItem item = _cartItemRepository.Query().Where(x => x.CartId == cartId && x.ProductId == productId).FirstOrDefault();
            if (item != null)
            {
                _cartItemRepository.Remove(item);
                _cartItemRepository.SaveChanges();
            }
            else
            {
                _logger.LogWarning("CartItem is null");
            }
        }

        public async Task<CartItem> GetProductInCart(long cartId, long productId)
        {
            CartItem item = _cartItemRepository.Query().Where(x => x.CartId == cartId && x.ProductId == productId).FirstOrDefault();
            return item;
        }

        public List<CartItem> CheckCartItemList(long cartId)
        {
            List<CartItem> itemList = _cartItemRepository.Query().Where(x => x.CartId == cartId).ToList();
            return itemList;
        }

        public CartForm GetCartItemList(long cartId)
        {
            var cartForm = new CartForm();

            cartForm.Items = _cartItemRepository
                .Query()
                .Include(x => x.Product).ThenInclude(p => p.ThumbnailImage)
                .Include(x => x.Product).ThenInclude(a => a.AttributeValues).ThenInclude(a => a.Attribute)
                .Where(x => x.CartId == cartId).ToList()
                .Select(x => new CartItemsForm
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    ProductStockQuantity = x.Product.StockQuantity,
                    ProductImage = _mediaService.GetThumbnailUrl(x.Product.ThumbnailImage),
                    Quantity = x.Quantity,
                    CreatedOn = x.CreatedOn,
                    ProductAttribute = x.Product.AttributeValues
                }).ToList();
            return cartForm;
        }

        public CartForm GetCartSelectedItemList(long cartId, List<long> productIdList)
        {
            var cartForm = new CartForm();

            cartForm.Items = _cartItemRepository
                .Query()
                .Include(x => x.Product).ThenInclude(p => p.ThumbnailImage)
                .Include(x => x.Product).ThenInclude(a => a.AttributeValues).ThenInclude(a => a.Attribute)
                .Where(x => x.CartId == cartId && productIdList.Contains(x.ProductId)).ToList()
                .Select(x => new CartItemsForm
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    ProductStockQuantity = x.Product.StockQuantity,
                    ProductImage = _mediaService.GetThumbnailUrl(x.Product.ThumbnailImage),
                    Quantity = x.Quantity,
                    CreatedOn = x.CreatedOn,
                    ProductAttribute = x.Product.AttributeValues
                }).ToList();
            return cartForm;
        }

        public List<Cart> GetActiveCartList(long customerId, int orderType)
        {
            throw new NotImplementedException();
        }

        public List<Cart> GetActiveCartList(long customerId, long createdById, int orderType)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public async Task<bool>  UpdateProductPreOrderShippingDate (Product p)
        {
            try
            {
                if (!p.IsPreOrder.HasValue) { return false; }
                if (p.IsPreOrder.HasValue && !p.IsPreOrder.Value) { return false; }
                if(p.PreOrderShippingDate.HasValue && p.PreOrderShippingDate.Value > DateTime.Now) { return false; }

                // 備份商品資料
                await _externalApiService.BackupProduct(p, LogInfoConstants.TYPE_API, LogInfoConstants.QUANTITY_CHECK);

                // 更新日期
                p.LatestUpdatedOn = DateTimeOffset.Now;
                p.PreOrderShippingDate = DateTime.Now.Date.AddDays(180);
                await _productRepository.SaveChangesAsync();

                return true;
            }
            catch(Exception e)
            {
                _logger.LogError(e,"更新商品預計出貨日期發生錯誤");
                return false;
            }
        }

        /// <summary>
        /// 檢查購物車商品屬性
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> AttributeCheck(AttributeCheckForm form)
        {
            string execDesc = "檢查購物車商品屬性(Service)";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            bool success = false;
            string message = "";
            var res = new Dictionary<string, object>();

            try
            {
                string otherMessage = "";
                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return res;
                }
                var userSub = _userSubDataRepository.Query().Where(x => x.UserId == u.User.Id).FirstOrDefault();
                List<int> userAllowedSaleType = _userProductAllowedRepository.Query().Where(x => x.MemberType == userSub.MemberType).Select(x => x.AllowedSaleType).ToList();
                var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                    .ToDictionary(
                        x => int.TryParse(x.Value, out int type) ? type : 0,
                        x => x.Name
                    );
                string memberTypeName = memberTypeDict.ContainsKey(userSub.MemberType.HasValue ? userSub.MemberType.Value : 0) ? memberTypeDict[userSub.MemberType.Value] : "";
                bool hasOther = false;//判斷是否為異性商品
                bool isMale = false;
                bool isFemale = false;
                bool isMilitary = false;
                List<UserAttributeValue> userAttributeList = _memberService.GetUserAttribute(u.User.Id);
                foreach (var uattr in userAttributeList)
                {
                    ProductAttribute pa = _productService.GetProductAttribute(uattr.AttributeId);
                    if (!string.IsNullOrEmpty(pa.AttributeNo))
                    {
                        if (pa.AttributeNo.Equals("MilitaryRestricted"))
                        {
                            isMilitary = true;
                        }
                        if (pa.AttributeNo.Equals("MaleRestricted"))
                        {
                            isMale = true;
                        }
                        if (pa.AttributeNo.Equals("FemaleRestricted"))
                        {
                            isFemale = true;
                        }
                    }
                }
                foreach (var productId in form.ProductList)
                {
                    // 檢查user身分與商品允售類別是否相符
                    var product = await _productRepository.Query().Where(x => x.Id == productId).FirstOrDefaultAsync();


                    #region 檢查是否為A類商品(註解)
                    //MilitaryProduct militaryProduct = null;
                    //if (!string.IsNullOrEmpty(product.SN))
                    //{
                    //    militaryProduct = _militaryProductRepository.Query().Where(x => x.SN.Equals(product.SN)).FirstOrDefault();
                    //}
                    //string CategoryNo = string.Empty;
                    //if (militaryProduct != null)
                    //{
                    //    CategoryNo = militaryProduct.CategoryNo;
                    //}

                    //if (u.User.MemberType == 3)
                    //{
                    //    if (CategoryNo.Equals("A"))
                    //    {
                    //        message += product.Name + "為軍眷不可購買的軍品。\n";
                    //        continue;
                    //    }
                    //}
                    #endregion

                    long checkProductId = productId;
                    var link = _productLinkRepository.Query().Where(x => x.LinkedProductId == productId && x.IsDisplay == true).FirstOrDefault();
                    if (link != null)
                    {
                        checkProductId = link.ProductId;
                    }
                    bool isMaleProduct = false;
                    bool isFemaleProduct = false;
                    //ProductDetailForm p = await _productService.ProductDetail(checkProductId);
                    var p = await _productRepository.Query().Where(x => x.Id == checkProductId).FirstOrDefaultAsync();
                    Dictionary<int, string> allowedSaleType = _productAllowedSaleTypeRepository.Query().ToDictionary(x => x.AllowedSaleType, x => x.Name);
                    List<ProductAttributeValue> productAttributeList = _productService.GetProductAttributeList(checkProductId);
                    List<bool> bools = new List<bool>();
                    List<string> names = new List<string>();
                    if (!userAllowedSaleType.Contains(p.AllowedSaleType))
                    {
                        string allowedTypeName = allowedSaleType.ContainsKey(p.AllowedSaleType) ? allowedSaleType[p.AllowedSaleType] : "";
                        message += $"[{p.Name}]為{allowedTypeName}，您的身份為{memberTypeName}，無法購買。\n";
                    }
                    foreach (var productAttribute in productAttributeList)
                    {
                        ProductAttribute pa = _productService.GetProductAttribute(productAttribute.AttributeId);
                        if (pa != null)
                        {
                            if (pa.IsPurchaseRestriction == true)
                            {
                                if (!string.IsNullOrEmpty(pa.AttributeNo))
                                {
                                    if (pa.AttributeNo.Equals("MilitaryRestricted"))
                                    {
                                        if (!isMilitary)
                                        {
                                            message += p.Name + "未滿足購買條件：" + pa.Name + "。\n";
                                        }
                                    }
                                    if (pa.AttributeNo.Equals("MaleRestricted"))
                                    {
                                        isMaleProduct = true;
                                    }
                                    if (pa.AttributeNo.Equals("FemaleRestricted"))
                                    {
                                        isFemaleProduct = true;
                                    }
                                }
                            }
                        }
                    }

                    //不限男女的商品不用檢查是否異性
                    if (!(isMaleProduct == false && isFemaleProduct == false))
                    {
                        if (isMale != isMaleProduct || isFemale != isFemaleProduct)
                        {
                            hasOther = true;
                            otherMessage += p.Name + "為異性的限購商品，需自費購買。\n";
                        }
                    }
                }

                if (string.IsNullOrEmpty(message))
                {
                    success = true;
                    message = "購物車商品屬性檢查成功。";
                    if (hasOther)
                    {
                        message = otherMessage;
                        res.Add("hasOther", true);
                    }
                    else
                    {
                        res.Add("hasOther", false);
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                message = "系統發生錯誤，請稍後再試";
                success = false;
                res.Add("success", success);
                res.Add("message", message);

                return res;
            }
        }
    }
}
