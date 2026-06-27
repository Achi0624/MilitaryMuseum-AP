using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;
using SimplCommerce.Module.ShoppingCart.Models;
using SimplCommerce.Module.ShoppingCart.Services;

namespace SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.Controllers
{
    [Area("ShoppingCart")]
    [Route("api/public/shoppingCart")]
    public class CartApiPublicController : Controller
    {
        private readonly IRepository<CartItem> _cartItemRepository;
        private readonly ICartApiService _cartService;
        private readonly IMemberService _memberService;
        private readonly IProductService _productService;
        private readonly IExternalApiService _externalApiService;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ShippingFee> _shippingFeeRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<InvoiceDonation> _invoiceDonationRepository;
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;
        private readonly IRepository<UserAttributeValue> _userAttributeValueRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<OrderPurchaseQuantity> _orderPurchaseQuantityRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<ProductBonus> _productBonusRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly IRepository<UserProductAllowed> _userProductAllowedRepository;
        private readonly ILogger _logger;

        public CartApiPublicController(
            IRepository<CartItem> cartItemRepository,
            ICartApiService cartService,
            IMemberService memberService,
            IProductService productService,
            IExternalApiService externalApiService,
            IRepository<Product> productRepository,
            IRepository<ShippingFee> shippingFeeRepository,
            IRepository<ProductLink> productLinkRepository,
            IRepository<InvoiceDonation> invoiceDonationRepository,
            IRepository<Cart> cartRepository,
            IRepository<ProductOptionCombination> productOptionCombinationRepository,
            IRepository<UserAttributeValue> userAttributeValueRepository,
            IRepository<ProductAttribute> productAttributeRepository,
            IRepository<ProductAttributeValue> productAttributeValueRepository,
            IRepository<OrderPurchaseQuantity> orderPurchaseQuantityRepository,
            IRepository<MilitaryProduct> militaryProductRepository,
            IRepository<ProductBonus> productBonusRepository,
            IRepository<SystemValue> systemValueRepository,
            IRepository<UserSubData> userSubDataRepository,
            IRepository<UserProductAllowed> userProductAllowedRepository,
            ILoggerFactory loggerFactory)
        {
            _cartItemRepository = cartItemRepository;
            _cartService = cartService;
            _memberService = memberService;
            _productService = productService;
            _externalApiService = externalApiService;
            _productRepository = productRepository;
            _shippingFeeRepository = shippingFeeRepository;
            _productLinkRepository = productLinkRepository;
            _invoiceDonationRepository = invoiceDonationRepository;
            _cartRepository = cartRepository;
            _productOptionCombinationRepository = productOptionCombinationRepository;
            _userAttributeValueRepository = userAttributeValueRepository;
            _productAttributeRepository = productAttributeRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _orderPurchaseQuantityRepository = orderPurchaseQuantityRepository;
            _militaryProductRepository = militaryProductRepository;
            _productBonusRepository = productBonusRepository;
            _systemValueRepository = systemValueRepository;
            _userSubDataRepository = userSubDataRepository;
            _userProductAllowedRepository = userProductAllowedRepository;
            _logger = loggerFactory.CreateLogger<CartApiPublicController>();
        }

        /// <summary>
        /// 加入購物車
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("addCartItem")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartModel model)
        {
            string execDesc = "加入購物車";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(model.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    var userSub = _userSubDataRepository.Query().Where(x => x.UserId == u.User.Id).FirstOrDefault();
                    List<int> userAllowedSaleType = _userProductAllowedRepository.Query().Where(x => x.MemberType == userSub.MemberType).Select(x => x.AllowedSaleType).ToList();
                    if (model.ProductId == 0)
                    {
                        success = false;
                        message = "請選擇商品。";
                    }
                    else
                    {
                        var product = _productRepository.Query().Where(x => x.Id == model.ProductId && x.IsPublished).FirstOrDefault();
                        if (product != null)
                        {
                            long? parentProductId = (await _productOptionCombinationRepository.Query().Where(x => x.ProductId == product.Id).FirstOrDefaultAsync())?.ParentProductId;
                            var parentProduct = _productRepository.Query().Where(x => x.Id == (parentProductId ?? product.Id)).FirstOrDefault();
                            if (userAllowedSaleType.Contains(parentProduct.AllowedSaleType))
                            {
                                var cart = await _cartService.AddToCart(u.User.Id, u.User.Id, model.ProductId, model.Quantity, model.OrderType);
                                if (cart.Success)
                                {
                                    message = "新增成功。";
                                }
                                else
                                {
                                    success = false;
                                    message = cart.ErrorMessage;
                                }
                            }
                            else
                            {
                                //不符合允售類別
                                success = false;
                                message = $"商品 {product.Name} 有限定購買對象，此商品無法加入購物車";
                            }
                            
                        }
                        else
                        {
                            success = false;
                            message = "查詢不到商品";
                        }
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 修改購物車商品數量
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("updateCartItem")]
        public async Task<IActionResult> UpdateToCart([FromBody] AddToCartModel model)
        {
            string execDesc = "修改購物車商品數量";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(model.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (model.ProductId == 0)
                    {
                        success = false;
                        message = "請選擇商品。";
                    }
                    else
                    {
                        var product = _productRepository.Query().Where(x => x.Id == model.ProductId).Where(x => x.IsPublished).FirstOrDefault();
                        if (product != null)
                        {
                            var cart = await _cartService.UpdateToCart(u.User.Id, u.User.Id, model.ProductId, model.Quantity, model.OrderType);
                            if (cart.Success)
                            {
                                message = "新增成功。";
                            }
                            else
                            {
                                success = false;
                                message = cart.ErrorMessage;
                            }
                        }
                        else
                        {
                            success = false;
                            message = "查詢不到商品";
                        }
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 移除購物車商品
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("removeCartItem")]
        public async Task<IActionResult> RemoveToCart([FromBody] RemoveToCartModel model)
        {
            string execDesc = "移除購物車商品";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(model, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(model.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (model.ProductId == 0)
                    {
                        success = false;
                        message = "請選擇商品。";
                    }
                    else
                    {
                        Cart cart = new Cart();
                        if (model.OrderType == 1)
                        {
                            cart = await _cartService.GetActiveCart(u.User.Id);
                        }
                        else if (model.OrderType == 2)
                        {
                            cart = await _cartService.GetActiveCartQuantity(u.User.Id);
                        }
                        else if (model.OrderType == 3)
                        {
                            cart = await _cartService.GetActiveCartPre(u.User.Id);
                        }
                        else if (model.OrderType == 4)
                        {
                            cart = await _cartService.GetActiveCartCommon(u.User.Id);
                        }
                        else if (model.OrderType == 5)
                        {
                            cart = await _cartService.GetActiveCartCommonQuantity(u.User.Id);
                        }
                        else if (model.OrderType == 6)
                        {
                            cart = await _cartService.GetActiveCartCommonPre(u.User.Id);
                        }

                        if(cart != null)
                        {
                            await _cartService.DeleteFromCart(cart.Id, model.ProductId);
                        }
                        else
                        {
                            _logger.LogWarning("shoppingcart is null");
                        }

                        success = true;
                        message = "移除購物車商品成功。";
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }
                res.Add("message", message);
                res.Add("success", success);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 購物車商品列表
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("list")]
        public async Task<IActionResult> CartList([FromBody] AllCartItemCountForm form)
        {
            string execDesc = "購物車商品列表";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                List<CartListForm> cartList = new List<CartListForm>();
                if (u != null && u.Success && u.User != null)
                {
                    var cart1 = await _cartService.GetCartDetails(u.User.Id, 1);
                    if (cart1 != null)
                    {
                        var form1 = new CartListForm
                        {
                            CartId = cart1.Id,
                            CartItems = cart1.Items.Select(item => new CartItemForm
                            {
                                parentId = _productLinkRepository.Query().Where(x => x.LinkedProductId == item.ProductId && x.IsDisplay == true).Select(x => (long?)x.ProductId).FirstOrDefault() ?? item.ProductId,
                                productId = item.ProductId,
                                productName = item.ProductName,
                                ProductImage = item.ProductImage,
                                ProductOriginalPrice = item.ProductOriginalPrice,
                                ProductSalePrice = item.ProductSalePrice,
                                ProductQuantity = item.Quantity,
                                PreOrderShippingDate = item.PreOrderShippingDate,
                                IsPublished = item.IsPublished,
                                MeasrueType = item.MeasrueType,
                                MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(_productRepository.Query()
                                        .Where(y => y.Id == item.ProductId)
                                        .Select(y => y.SN).FirstOrDefault()))
                                    .Select(x => x.MilitaryPointsYealyQuantity)
                                    .FirstOrDefault(),
                                ProductAttribute = item.ProductAttribute.Select(pa => new ProductAttributeForm
                                {
                                    AttributeId = pa.AttributeId,
                                    AttributeName = pa.Attribute.Name,
                                    AttributeValue = pa.Value
                                }).ToList()
                            }).ToList()
                        };
                        if (form1.CartItems.Count <= 0)
                        {
                            res.Add("cart1", form1);
                        }
                        else
                        {
                            string json = JsonConvert.SerializeObject(form1, Formatting.None,
                              new JsonSerializerSettings()
                              {
                                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                              });
                            res.Add("cart1", form1);
                        }
                    }
                    else
                    {
                        res.Add("cart1", new CartListForm());
                    }

                    var cart2 = await _cartService.GetCartDetails(u.User.Id, 2);
                    if (cart2 != null)
                    {
                        var form2 = new CartListForm
                        {
                            CartId = cart2.Id,
                            CartItems = cart2.Items.Select(item => new CartItemForm
                            {
                                parentId = _productLinkRepository.Query().Where(x => x.LinkedProductId == item.ProductId && x.IsDisplay == true).Select(x => (long?)x.ProductId).FirstOrDefault() ?? item.ProductId,
                                productId = item.ProductId,
                                productName = item.ProductName,
                                ProductImage = item.ProductImage,
                                ProductOriginalPrice = item.ProductOriginalPrice,
                                ProductSalePrice = item.ProductSalePrice,
                                ProductQuantity = item.Quantity,
                                PreOrderShippingDate = item.PreOrderShippingDate,
                                IsPublished = item.IsPublished,
                                MeasrueType = item.MeasrueType,
                                MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(_productRepository.Query()
                                        .Where(y => y.Id == item.ProductId)
                                        .Select(y => y.SN).FirstOrDefault()))
                                    .Select(x => x.MilitaryPointsYealyQuantity).FirstOrDefault(),
                                ProductAttribute = item.ProductAttribute.Select(pa => new ProductAttributeForm
                                {
                                    AttributeId = pa.AttributeId,
                                    AttributeName = pa.Attribute.Name,
                                    AttributeValue = pa.Value
                                }).ToList()
                            }).ToList()
                        };
                        if (form2.CartItems.Count <= 0)
                        {
                            res.Add("cart2", form2);
                        }
                        else
                        {
                            string json = JsonConvert.SerializeObject(form2, Formatting.None,
                              new JsonSerializerSettings()
                              {
                                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                              });
                            res.Add("cart2", form2);
                        }
                    }
                    else
                    {
                        res.Add("cart2", new CartListForm());
                    }

                    var cart3 = await _cartService.GetCartDetails(u.User.Id, 3);
                    if (cart3 != null)
                    {
                        var form3 = new CartListForm
                        {
                            CartId = cart3.Id,
                            CartItems = cart3.Items.Select(item => new CartItemForm
                            {
                                parentId = _productLinkRepository.Query().Where(x => x.LinkedProductId == item.ProductId && x.IsDisplay == true).Select(x => (long?)x.ProductId).FirstOrDefault() ?? item.ProductId,
                                productId = item.ProductId,
                                productName = item.ProductName,
                                ProductImage = item.ProductImage,
                                ProductOriginalPrice = item.ProductOriginalPrice,
                                ProductSalePrice = item.ProductSalePrice,
                                ProductQuantity = item.Quantity,
                                PreOrderShippingDate = item.PreOrderShippingDate,
                                IsPublished = item.IsPublished,
                                MeasrueType = item.MeasrueType,
                                MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(_productRepository.Query()
                                        .Where(y => y.Id == item.ProductId)
                                        .Select(y => y.SN).FirstOrDefault()))
                                    .Select(x => x.MilitaryPointsYealyQuantity).FirstOrDefault(),
                                ProductAttribute = item.ProductAttribute.Select(pa => new ProductAttributeForm
                                {
                                    AttributeId = pa.AttributeId,
                                    AttributeName = pa.Attribute.Name,
                                    AttributeValue = pa.Value
                                }).ToList()
                            }).ToList()
                        };
                        if (form3.CartItems.Count <= 0)
                        {
                            res.Add("cart3", form3);
                        }
                        else
                        {
                            string json = JsonConvert.SerializeObject(form3, Formatting.None,
                              new JsonSerializerSettings()
                              {
                                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                              });
                            res.Add("cart3", form3);
                        }
                    }
                    else
                    {
                        res.Add("cart3", new CartListForm());
                    }

                    var cart4 = await _cartService.GetCartDetails(u.User.Id, 4);
                    if (cart4 != null)
                    {
                        var form4 = new CartListForm
                        {
                            CartId = cart4.Id,
                            CartItems = cart4.Items.Select(item => new CartItemForm
                            {
                                parentId = _productLinkRepository.Query().Where(x => x.LinkedProductId == item.ProductId && x.IsDisplay == true).Select(x => (long?)x.ProductId).FirstOrDefault() ?? item.ProductId,
                                productId = item.ProductId,
                                productName = item.ProductName,
                                ProductImage = item.ProductImage,
                                ProductOriginalPrice = item.ProductOriginalPrice,
                                ProductSalePrice = item.ProductSalePrice,
                                ProductQuantity = item.Quantity,
                                PreOrderShippingDate = item.PreOrderShippingDate,
                                IsPublished = item.IsPublished,
                                MeasrueType = item.MeasrueType,
                                MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(_productRepository.Query()
                                        .Where(y => y.Id == item.ProductId)
                                        .Select(y => y.SN).FirstOrDefault()))
                                    .Select(x => x.MilitaryPointsYealyQuantity).FirstOrDefault(),
                                ProductAttribute = item.ProductAttribute.Select(pa => new ProductAttributeForm
                                {
                                    AttributeId = pa.AttributeId,
                                    AttributeName = pa.Attribute.Name,
                                    AttributeValue = pa.Value
                                }).ToList()
                            }).ToList()
                        };
                        if (form4.CartItems.Count <= 0)
                        {
                            res.Add("cart4", form4);
                        }
                        else
                        {
                            string json = JsonConvert.SerializeObject(form4, Formatting.None,
                              new JsonSerializerSettings()
                              {
                                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                              });
                            res.Add("cart4", form4);
                        }
                    }
                    else
                    {
                        res.Add("cart4", new CartListForm());
                    }

                    var cart5 = await _cartService.GetCartDetails(u.User.Id, 5);
                    if (cart5 != null)
                    {
                        var form5 = new CartListForm
                        {
                            CartId = cart5.Id,
                            CartItems = cart5.Items.Select(item => new CartItemForm
                            {
                                parentId = _productLinkRepository.Query().Where(x => x.LinkedProductId == item.ProductId && x.IsDisplay == true).Select(x => (long?)x.ProductId).FirstOrDefault() ?? item.ProductId,
                                productId = item.ProductId,
                                productName = item.ProductName,
                                ProductImage = item.ProductImage,
                                ProductOriginalPrice = item.ProductOriginalPrice,
                                ProductSalePrice = item.ProductSalePrice,
                                ProductQuantity = item.Quantity,
                                PreOrderShippingDate = item.PreOrderShippingDate,
                                IsPublished = item.IsPublished,
                                MeasrueType = item.MeasrueType,
                                MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(_productRepository.Query()
                                        .Where(y => y.Id == item.ProductId)
                                        .Select(y => y.SN).FirstOrDefault()))
                                    .Select(x => x.MilitaryPointsYealyQuantity).FirstOrDefault(),
                                ProductAttribute = item.ProductAttribute.Select(pa => new ProductAttributeForm
                                {
                                    AttributeId = pa.AttributeId,
                                    AttributeName = pa.Attribute.Name,
                                    AttributeValue = pa.Value
                                }).ToList()
                            }).ToList()
                        };
                        if (form5.CartItems.Count <= 0)
                        {
                            res.Add("cart5", form5);
                        }
                        else
                        {
                            string json = JsonConvert.SerializeObject(form5, Formatting.None,
                              new JsonSerializerSettings()
                              {
                                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                              });
                            res.Add("cart5", form5);
                        }
                    }
                    else
                    {
                        res.Add("cart5", new CartListForm());
                    }

                    var cart6 = await _cartService.GetCartDetails(u.User.Id, 6);
                    if (cart6 != null)
                    {
                        var form6 = new CartListForm
                        {
                            CartId = cart6.Id,
                            CartItems = cart6.Items.Select(item => new CartItemForm
                            {
                                parentId = _productLinkRepository.Query().Where(x => x.LinkedProductId == item.ProductId && x.IsDisplay == true).Select(x => (long?)x.ProductId).FirstOrDefault() ?? item.ProductId,
                                productId = item.ProductId,
                                productName = item.ProductName,
                                ProductImage = item.ProductImage,
                                ProductOriginalPrice = item.ProductOriginalPrice,
                                ProductSalePrice = item.ProductSalePrice,
                                ProductQuantity = item.Quantity,
                                PreOrderShippingDate = item.PreOrderShippingDate,
                                IsPublished = item.IsPublished,
                                MeasrueType = item.MeasrueType,
                                MilitaryPointsYealyQuantity = _militaryProductRepository.Query()
                                    .Where(x => x.SN.Equals(_productRepository.Query()
                                        .Where(y => y.Id == item.ProductId)
                                        .Select(y => y.SN).FirstOrDefault()))
                                    .Select(x => x.MilitaryPointsYealyQuantity).FirstOrDefault(),
                                ProductAttribute = item.ProductAttribute.Select(pa => new ProductAttributeForm
                                {
                                    AttributeId = pa.AttributeId,
                                    AttributeName = pa.Attribute.Name,
                                    AttributeValue = pa.Value
                                }).ToList()
                            }).ToList()
                        };
                        if (form6.CartItems.Count <= 0)
                        {
                            res.Add("cart6", form6);
                        }
                        else
                        {
                            string json = JsonConvert.SerializeObject(form6, Formatting.None,
                              new JsonSerializerSettings()
                              {
                                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                              });
                            res.Add("cart6", form6);
                        }
                    }
                    else
                    {
                        res.Add("cart6", new CartListForm());
                    }
                }
                else
                {
                    success = false;
                    message = SimplConstants.NO_USER_MESSAGE;
                }

                res.Add("message", message);
                res.Add("success", success);

                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查新增商品至購物車EC庫存數量
        /// (未使用)
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("productQuantityCheck")]
        public async Task<IActionResult> ProductQuantityCheck([FromBody] QuantityCheckForm form)
        {
            string execDesc = "檢查新增商品至購物車EC庫存數量";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                Cart cart = new Cart();
                if (form.OrderType == 1)
                {
                    cart = await _cartService.GetActiveCart(u.User.Id);
                }
                else if (form.OrderType == 2)
                {
                    cart = await _cartService.GetActiveCartQuantity(u.User.Id);
                }
                else if (form.OrderType == 3)
                {
                    cart = await _cartService.GetActiveCartPre(u.User.Id);
                }
                else if (form.OrderType == 4)
                {
                    cart = await _cartService.GetActiveCartCommon(u.User.Id);
                }
                else if (form.OrderType == 5)
                {
                    cart = await _cartService.GetActiveCartCommonQuantity(u.User.Id);
                }
                else if (form.OrderType == 6)
                {
                    cart = await _cartService.GetActiveCartCommonPre(u.User.Id);
                }
                if (cart == null)
                {
                    cart = new Cart
                    {
                        CustomerId = u.User.Id,
                        CreatedById = u.User.Id,
                        CreatedOn = DateTimeOffset.Now,
                        LatestUpdatedOn = DateTimeOffset.Now,
                        IsActive = true,
                        ShippingMethod = 1,
                        OrderType = form.OrderType
                    };

                    _cartRepository.Add(cart);
                    await _cartRepository.SaveChangesAsync();
                    if (form.OrderType == 1)
                    {
                        cart = await _cartService.GetActiveCart(u.User.Id);
                    }
                    else if (form.OrderType == 2)
                    {
                        cart = await _cartService.GetActiveCartQuantity(u.User.Id);
                    }
                    else if (form.OrderType == 3)
                    {
                        cart = await _cartService.GetActiveCartPre(u.User.Id);
                    }
                    else if (form.OrderType == 4)
                    {
                        cart = await _cartService.GetActiveCartCommon(u.User.Id);
                    }
                    else if (form.OrderType == 5)
                    {
                        cart = await _cartService.GetActiveCartCommonQuantity(u.User.Id);
                    }
                    else if (form.OrderType == 6)
                    {
                        cart = await _cartService.GetActiveCartCommonPre(u.User.Id);
                    }
                }
                CartItem ci = await _cartService.GetProductInCart(cart.Id, form.ProductQuantity.ProductId);
                string preMessage = string.Empty;
                if (form.OrderType == 1)
                {
                    ECSaleableQuantity result = _productService.GetProductInCartECSaleableQuantity(form.ProductQuantity.ProductId);
                    var p = await _productRepository.Query().Where(x => x.Id == form.ProductQuantity.ProductId).FirstOrDefaultAsync();
                    if (form.ProductQuantity.Quantity + ci.Quantity > result.SaleableQuantity)
                    {
                        if (p.IsPreOrder == true)
                        {
                            Cart cartPre = await _cartService.GetActiveCartPre(u.User.Id);
                            var cartItem = cartPre.Items.FirstOrDefault(x => x.ProductId == form.ProductQuantity.ProductId);
                            int q = form.ProductQuantity.Quantity + ci.Quantity - result.SaleableQuantity;
                            int c = result.SaleableQuantity;
                            if (cartItem == null)
                            {

                                if (result.SaleableQuantity <= 0)
                                {
                                    q = form.ProductQuantity.Quantity + ci.Quantity;
                                    c = 0;
                                }
                                cartItem = new CartItem
                                {
                                    Cart = cartPre,
                                    ProductId = form.ProductQuantity.ProductId,
                                    Quantity = q,
                                    CreatedOn = DateTimeOffset.Now
                                };

                                _cartItemRepository.Add(cartItem);
                            }
                            else
                            {
                                cartItem.Quantity = cartItem.Quantity + (form.ProductQuantity.Quantity + ci.Quantity - result.SaleableQuantity);
                            }

                            ci.Quantity = result.SaleableQuantity;
                            if (result.SaleableQuantity <= 0)
                            {
                                _cartItemRepository.Remove(ci);
                            }

                            await _cartItemRepository.SaveChangesAsync();
                            preMessage += "由於庫存少於您的結帳數量，系統已將" + q + "個" + p.Name + "轉入預購購物車。\n";
                        }
                        else
                        {
                            int c = result.SaleableQuantity;
                            if (result.SaleableQuantity <= 0)
                            {
                                c = 0;
                            }
                            message += p.Name + "：購物車內" + (form.ProductQuantity.Quantity + c) + "個，庫存" + c + "個。\n";
                        }

                    }
                }
                //預購與量身預約暫時不檢查EC庫存數量

                if (string.IsNullOrEmpty(message))
                {
                    if (string.IsNullOrEmpty(preMessage))
                    {
                        success = true;
                        message = "購買數量檢查成功。";
                        res.Add("show", false);
                    }
                    else
                    {
                        success = true;
                        message = preMessage;
                        res.Add("show", true);
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查購物車商品EC庫存數量
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("quantityCheck")]
        public async Task<IActionResult> quantityCheck([FromBody] CartQuantityCheckForm form)
        {
            string execDesc = "檢查購物車商品EC庫存數量";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
               if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                Cart cart = new Cart();
                if (form.OrderType == (int)OrderType.General)
                {
                    cart = await _cartService.GetActiveCart(u.User.Id);
                }
                else if (form.OrderType == (int)OrderType.Measure)
                {
                    cart = await _cartService.GetActiveCartQuantity(u.User.Id);
                }
                else if (form.OrderType == (int)OrderType.PreOrder)
                {
                    cart = await _cartService.GetActiveCartPre(u.User.Id);
                }
                else if (form.OrderType == (int)OrderType.NonMilitaryGeneral)
                {
                    cart = await _cartService.GetActiveCartCommon(u.User.Id);
                }
                else if (form.OrderType == (int)OrderType.NonMilitaryMeasure)
                {
                    cart = await _cartService.GetActiveCartCommonQuantity(u.User.Id);
                }
                else if (form.OrderType == (int)OrderType.NonMilitaryPreOrder)
                {
                    cart = await _cartService.GetActiveCartCommonPre(u.User.Id);
                }

                string preMessage = string.Empty;
                //一般軍品
                if (form.OrderType == (int)OrderType.General)
                {
                    List<CartItem> list = _cartService.CheckCartItemList(cart.Id);
                    foreach (var item in list)
                    {
                        ECSaleableQuantity result = _productService.GetProductInCartECSaleableQuantity(item.ProductId);
                        //ProductDetailForm p = await _productService.ProductDetail(item.ProductId);
                        var p = await _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefaultAsync();
                        // 若商品可預購，且庫存為0
                        if (result.SaleableQuantity == 0 &&  p.IsPreOrder.HasValue && p.IsPreOrder.Value)
                        {
                            if(p.PreOrderShippingDate < DateTime.Now)
                            {
                                bool updateresult = await _cartService.UpdateProductPreOrderShippingDate(p);
                                _logger.LogInformation($"更新商品預計出貨日期：{(updateresult ? "成功" : "失敗")}");
                            }
                        }
                        if (item.Quantity > result.SaleableQuantity)
                        {
                            if (p.IsPreOrder == true)
                            {
                                Cart cartPre = await _cartService.GetActiveCartPre(u.User.Id);
                                if (cartPre == null)
                                {
                                    cartPre = new Cart
                                    {
                                        CustomerId = u.User.Id,
                                        CreatedById = u.User.Id,
                                        CreatedOn = DateTimeOffset.Now,
                                        LatestUpdatedOn = DateTimeOffset.Now,
                                        IsActive = true,
                                        ShippingMethod = 1,
                                        OrderType = 3
                                    };

                                    _cartRepository.Add(cartPre);
                                    await _cartRepository.SaveChangesAsync();
                                    cartPre = await _cartService.GetActiveCartPre(u.User.Id);
                                }
                                var cartItem = cartPre.Items.FirstOrDefault(x => x.ProductId == item.ProductId);
                                int q = item.Quantity - result.SaleableQuantity;
                                int c = result.SaleableQuantity;
                                if (cartItem == null)
                                {
                                    if (result.SaleableQuantity <= 0)
                                    {
                                        q = item.Quantity;
                                        c = 0;
                                    }
                                    cartItem = new CartItem
                                    {
                                        Cart = cartPre,
                                        ProductId = item.ProductId,
                                        Quantity = q,
                                        CreatedOn = DateTimeOffset.Now
                                    };

                                    _cartItemRepository.Add(cartItem);
                                }
                                else
                                {
                                    cartItem.Quantity = cartItem.Quantity + (item.Quantity - result.SaleableQuantity);
                                }

                                preMessage += "由於商品" + p.Name + "庫存數量" + c + "個少於您的購買數量" + item.Quantity + "個，系統已將" + q + "個轉入預購購物車。\n";


                                item.Quantity = result.SaleableQuantity;
                                if (result.SaleableQuantity <= 0)
                                {
                                    _cartItemRepository.Remove(item);
                                }

                                await _cartItemRepository.SaveChangesAsync();
                            }
                            else
                            {
                                int c = result.SaleableQuantity;
                                if (result.SaleableQuantity <= 0)
                                {
                                    c = 0;
                                }
                                message += "由於商品" + p.Name + "庫存數量" + c + "個少於您的購買數量" + item.Quantity + "個，此商品無法購買。\n";
                            }
                        }
                    }
                }
                //預購與量身預約暫時不檢查EC庫存數量
                if (form.OrderType == (int)OrderType.PreOrder || form.OrderType == (int)OrderType.NonMilitaryPreOrder)
                {
                    List<CartItem> list = _cartService.CheckCartItemList(cart.Id);
                    foreach (var item in list)
                    {
                        ECSaleableQuantity result = _productService.GetProductInCartECSaleableQuantity(item.ProductId);
                        //ProductDetailForm p = await _productService.ProductDetail(item.ProductId);
                        var p = await _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefaultAsync();
                        // 若商品可預購，且庫存為0
                        if (result.SaleableQuantity == 0 && p.IsPreOrder.HasValue && p.IsPreOrder.Value)
                        {
                            if (p.PreOrderShippingDate < DateTime.Now)
                            {
                                bool updateresult = await _cartService.UpdateProductPreOrderShippingDate(p);
                                _logger.LogInformation($"更新商品預計出貨日期：{(updateresult?"成功":"失敗")}");
                            }
                        }
                    }
                }
                //一般商品
                if (form.OrderType == (int)OrderType.NonMilitaryGeneral)
                {
                    List<CartItem> list = _cartService.CheckCartItemList(cart.Id);
                    foreach (var item in list)
                    {
                        ECSaleableQuantity result = _productService.GetProductInCartECSaleableQuantity(item.ProductId);
                        //ProductDetailForm p = await _productService.ProductDetail(item.ProductId);
                        var p = await _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefaultAsync();
                        if (result.SaleableQuantity == 0 && p.IsPreOrder.HasValue && p.IsPreOrder.Value)
                        {
                            if (p.PreOrderShippingDate < DateTime.Now)
                            {
                                bool updateresult = await _cartService.UpdateProductPreOrderShippingDate(p);
                                _logger.LogInformation($"更新商品預計出貨日期：{(updateresult ? "成功" : "失敗")}");
                            }
                        }
                        if (item.Quantity > result.SaleableQuantity)
                        {
                            if (p.IsPreOrder == true)
                            {
                                Cart cartPre = await _cartService.GetActiveCartCommonPre(u.User.Id);
                                if (cartPre == null)
                                {
                                    cartPre = new Cart
                                    {
                                        CustomerId = u.User.Id,
                                        CreatedById = u.User.Id,
                                        CreatedOn = DateTimeOffset.Now,
                                        LatestUpdatedOn = DateTimeOffset.Now,
                                        IsActive = true,
                                        ShippingMethod = 1,
                                        OrderType = 6
                                    };

                                    _cartRepository.Add(cartPre);
                                    await _cartRepository.SaveChangesAsync();
                                    cartPre = await _cartService.GetActiveCartCommonPre(u.User.Id);
                                }
                                var cartItem = cartPre.Items.FirstOrDefault(x => x.ProductId == item.ProductId);
                                int q = item.Quantity - result.SaleableQuantity;
                                int c = result.SaleableQuantity;
                                if (cartItem == null)
                                {
                                    if (result.SaleableQuantity <= 0)
                                    {
                                        q = item.Quantity;
                                        c = 0;
                                    }
                                    cartItem = new CartItem
                                    {
                                        Cart = cartPre,
                                        ProductId = item.ProductId,
                                        Quantity = q,
                                        CreatedOn = DateTimeOffset.Now
                                    };

                                    _cartItemRepository.Add(cartItem);
                                }
                                else
                                {
                                    cartItem.Quantity = cartItem.Quantity + (item.Quantity - result.SaleableQuantity);
                                }

                                preMessage += "由於商品" + p.Name + "庫存數量" + c + "個少於您的購買數量" + item.Quantity + "個，系統已將" + q + "個轉入預購購物車。\n";


                                item.Quantity = result.SaleableQuantity;
                                if (result.SaleableQuantity <= 0)
                                {
                                    _cartItemRepository.Remove(item);
                                }

                                await _cartItemRepository.SaveChangesAsync();
                            }
                            else
                            {
                                int c = result.SaleableQuantity;
                                if (result.SaleableQuantity <= 0)
                                {
                                    c = 0;
                                }
                                message += "由於商品" + p.Name + "庫存數量" + c + "個少於您的購買數量" + item.Quantity + "個，此商品無法購買。\n";
                            }
                        }
                    }
                }

                if (string.IsNullOrEmpty(message))
                {
                    if (string.IsNullOrEmpty(preMessage))
                    {
                        success = true;
                        message = "購買數量檢查成功。";
                        res.Add("show", false);
                    }
                    else
                    {
                        success = true;
                        message = preMessage;
                        res.Add("show", true);
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查購物車商品屬性
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("attributeCheck")]
        public async Task<IActionResult> AttributeCheck([FromBody] AttributeCheckForm form)
        {
            string execDesc = "檢查購物車商品屬性";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            bool success = false;
            string message = "";
            var res = new Dictionary<string, object>();
            if (form == null)
            {
                _logger.LogWarning($"{execDesc}警示：參數為null");
                success = false;
                message = "系統發生錯誤，請稍後再試";
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }

            try
            {
                var result = await _cartService.AttributeCheck(form);

                return Json(result);
            } 
            catch(Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 計算選擇的商品價格
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("calculationSelectedProductPrice")]
        public async Task<IActionResult> calculationSelectedProductPrice([FromBody] CartSelectedProductForm form)
        {
            string execDesc = "計算購物車選擇的商品價格";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = false;
                string message = "";
                int total = 0;
                var res = new Dictionary<string, object>();
                
                if (form == null)
                {
                    success = false;
                    message = "請選擇要結帳的商品";
                }
                else
                {
                    foreach (var item in form.ProductIdList)
                    {
                        var p = await _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefaultAsync();
                        if (p != null)
                        {
                            decimal salePrice = (_externalApiService.GetActualPrice(p) ?? default);
                            total += ((int)salePrice * item.Quantity);
                        }
                    }

                    success = true;
                    message = "計算購物車選擇的商品價格成功。";
                }

                res.Add("price", total);
                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 計算訂單總計價格
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("calculationCheckoutPrice")]
        public async Task<IActionResult> CalculationCheckoutPrice([FromBody] CalculationCheckForm form)
        {
            string execDesc = "計算訂單總計價格";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                var tempProducts = _productRepository.Query();

                #region 取得SystemValue 可以使用公費點數的會員身分
                var systemValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
                List<int> canUseMilitaryPointMemberList = systemValue != null
                    ? systemValue.Value.Split(',')
                        .Select(int.Parse)
                        .ToList()
                    : new List<int>();
                #endregion

                #region 取得購物車資訊
                _logger.LogInformation($"開始取得購物車，OrderType = {form.OrderType}");
                Cart cart = new Cart();
                if (form.OrderType == 1)
                {
                    cart = await _cartService.GetActiveCart(u.User.Id);
                }
                else if (form.OrderType == 2)
                {
                    cart = await _cartService.GetActiveCartQuantity(u.User.Id);
                }
                else if (form.OrderType == 3)
                {
                    cart = await _cartService.GetActiveCartPre(u.User.Id);
                }
                else if (form.OrderType == 4)
                {
                    cart = await _cartService.GetActiveCartCommon(u.User.Id);
                }
                else if (form.OrderType == 5)
                {
                    cart = await _cartService.GetActiveCartCommonQuantity(u.User.Id);
                }
                else if (form.OrderType == 6)
                {
                    cart = await _cartService.GetActiveCartCommonPre(u.User.Id);
                }
                if (cart == null)
                {
                    _logger.LogInformation($"沒有找到購物車，開始新增購物車");
                    cart = new Cart
                    {
                        CustomerId = u.User.Id,
                        CreatedById = u.User.Id,
                        CreatedOn = DateTimeOffset.Now,
                        LatestUpdatedOn = DateTimeOffset.Now,
                        IsActive = true,
                        ShippingMethod = 1,
                        OrderType = form.OrderType
                    };

                    _cartRepository.Add(cart);
                    await _cartRepository.SaveChangesAsync();

                    _logger.LogInformation($"取得新增的購物車");
                    if (form.OrderType == 1)
                    {
                        cart = await _cartService.GetActiveCart(u.User.Id);
                    }
                    else if (form.OrderType == 2)
                    {
                        cart = await _cartService.GetActiveCartQuantity(u.User.Id);
                    }
                    else if (form.OrderType == 3)
                    {
                        cart = await _cartService.GetActiveCartPre(u.User.Id);
                    }
                    else if (form.OrderType == 4)
                    {
                        cart = await _cartService.GetActiveCartCommon(u.User.Id);
                    }
                    else if (form.OrderType == 5)
                    {
                        cart = await _cartService.GetActiveCartCommonQuantity(u.User.Id);
                    }
                    else if (form.OrderType == 6)
                    {
                        cart = await _cartService.GetActiveCartCommonPre(u.User.Id);
                    }
                }
                CartForm cartForm = _cartService.GetCartSelectedItemList(cart.Id, form.ProductIdList);
                List<CartItem> cartItems = cart.Items.Where(x => form.ProductIdList.Contains(x.ProductId)).ToList();

                #endregion

                _logger.LogInformation($"檢查是否有已下架商品");
                string checkItemsMessage = "";
                List<CartItem> removeList = new List<CartItem>();
                foreach (var item in cartItems)
                {
                    var p = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                    if (p != null)
                    {
                        if (!p.IsPublished || p.IsDeleted)
                        {
                            CartItem cartItem = _cartItemRepository.Query().Where(x => x.CartId == cart.Id && x.ProductId == item.ProductId).FirstOrDefault();
                            removeList.Add(cartItem);
                            checkItemsMessage = checkItemsMessage + p.Name + "\n";
                        }
                    }
                }
                if (removeList.Count > 0)
                {
                    _logger.LogInformation($"從購物車中移除已下架商品");
                    _cartItemRepository.RemoveRange(removeList);
                    _cartItemRepository.SaveChanges();
                }
                if (!string.IsNullOrEmpty(checkItemsMessage))
                {
                    success = false;
                    checkItemsMessage = checkItemsMessage + "以上商品已被下架，將從您的購物車中移除，請確認購物車商品後再結帳。";
                    res.Add("ischeckPublished", true);
                    res.Add("success", success);
                    res.Add("message", checkItemsMessage);
                    return Json(res);
                }

                int cartTotal = 0;
                foreach (var item in cartItems)
                {
                    _logger.LogWarning("cartTotal的查詢ProductDetail");
                    var p = tempProducts.Where(x => x.Id == item.ProductId).FirstOrDefault();
                    if (p != null)
                    {
                        decimal salePrice = (_externalApiService.GetActualPrice(p) ?? default);
                        cartTotal += ((int)salePrice * item.Quantity);
                    }
                }
                _logger.LogInformation($"取得使用者屬性");
                //取得使用者屬性
                bool isMilitary = canUseMilitaryPointMemberList is not null &&
                    u.User?.MemberType is int memberType &&
                    canUseMilitaryPointMemberList.Contains(memberType);

                bool isMale = false;
                bool isFemale = false;
                var userAttributeList = await _userAttributeValueRepository.Query().Where(x => x.UserId == u.User.Id).ToListAsync();
                foreach (var uattr in userAttributeList)
                {
                    var pa = await _productAttributeRepository.Query().Where(x => x.Id == uattr.AttributeId).FirstOrDefaultAsync();
                    if (!string.IsNullOrEmpty(pa.AttributeNo))
                    {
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

                _logger.LogInformation($"判斷運費");
                //用送貨方式跟是否為外島判斷運費
                ShippingFee fee = _shippingFeeRepository.Query()
                   .Where(x => x.ShippingMethod == form.ShippingMethod && x.ShippingFeeArea == form.ShippingFeeArea && x.TotalProductAmountStart <= cartTotal && x.TotalProductAmountEnd >= cartTotal).FirstOrDefault();
                decimal shippingFeeAmount = 0;
                if (fee != null)
                {
                    shippingFeeAmount = fee.ShippingFeeOriginalPrice;
                }

                int points = 0;
                if (isMilitary)
                {
                    points = (int)(u.User.AvailableMilitaryPoints == null ? 0 : u.User.AvailableMilitaryPoints);
                }
                //取得User 紅利點數
                int bonusPoints = (int)(u.User.AvailableBonus == null ? 0 : u.User.AvailableBonus);
                int bonusDiscountAmount = Int32.Parse(_systemValueRepository.Query().Where(x => x.Type == SimplConstants.BONUS_SYSTEM_TYPE).Select(x => x.Value).FirstOrDefault());
                //取得User 購物金
                int voucher = (int)(u.User.AvailableVoucher == null ? 0 : u.User.AvailableVoucher);

                int totalPrice = 0;
                int usedPoints = 0;
                int usedBonus = 0;
                int usedVoucher = 0;
                decimal usedDiscount = 0;

                _logger.LogInformation($"計算相同父Id的子商品累計數量");
                //計算相同父Id的子商品累計數量
                var calMap = new Dictionary<long, int>();
                var countMap = new Dictionary<long, int>();
                var snMap = new Dictionary<string, int>();
                var purchaseMap = new Dictionary<long, int>();
                var overMap = new Dictionary<long, int>();
                foreach (var cartItem in cartForm.Items)
                {
                    _logger.LogInformation($"檢查商品是否為軍品");
                    //檢查商品是否為軍品
                    bool isMilitaryProducts = false;
                    bool isMaleProduct = false;
                    bool isFemaleProduct = false;
                    if (isMilitary)
                    {
                        _logger.LogWarning("檢查商品是否為軍品的查詢ProductDetail");
                        //取得父商品Id或直接使用商品Id查詢屬性
                        long pid = 0;
                        var poc = await _productOptionCombinationRepository.Query().Where(x => x.ProductId == cartItem.ProductId).FirstOrDefaultAsync();
                        if (poc == null)
                        {
                            pid = cartItem.ProductId;
                        }
                        else
                        {
                            pid = poc.ParentProductId;
                        }
                        var attrValueList = await _productAttributeValueRepository.Query().Include(x => x.Attribute).Where(x => x.ProductId == pid).ToListAsync();
                        foreach (var attr in attrValueList)
                        {
                            if (!string.IsNullOrEmpty(attr.Attribute.AttributeNo))
                            {
                                if (attr.Attribute.AttributeNo.Equals("MilitaryRestricted"))
                                {
                                    isMilitaryProducts = true;
                                }
                                if (attr.Attribute.AttributeNo.Equals("MaleRestricted"))
                                {
                                    isMaleProduct = true;
                                }
                                if (attr.Attribute.AttributeNo.Equals("FemaleRestricted"))
                                {
                                    isFemaleProduct = true;
                                }
                            }
                        }
                        _logger.LogInformation($"不限男女的商品不用檢查是否異性");
                        //不限男女的商品不用檢查是否異性
                        if (!(isMaleProduct == false && isFemaleProduct == false))
                        {
                            if (isMale != isMaleProduct || isFemale != isFemaleProduct)
                            {
                                isMilitaryProducts = false;
                            }
                        }
                    }

                    _logger.LogWarning("ProductDetailForm的查詢ProductDetail");
                    var p = tempProducts.Where(x => x.Id == cartItem.ProductId).FirstOrDefault();
                    decimal salePrice = (_externalApiService.GetActualPrice(p) ?? default);

                    //取得非軍品的紅利類別
                    ProductBonus productBonus = null;
                    if (!isMilitaryProducts)
                    {
                        productBonus = await _productBonusRepository.Query().Where(x => x.BonusType == p.BonusType).FirstOrDefaultAsync();
                    }

                    MilitaryProduct militaryProduct = null;
                    if (!string.IsNullOrEmpty(p.SN))
                    {
                        militaryProduct = await _militaryProductRepository.Query().Where(x => x.SN.Equals(p.SN)).FirstOrDefaultAsync();
                    }
                    int? militaryLimit = null;
                    if (militaryProduct != null)
                    {
                        militaryLimit = militaryProduct.MilitaryPointsYealyQuantity;
                    }
                    if (militaryLimit == null)
                    {
                        totalPrice += ((int)salePrice * cartItem.Quantity);
                        for (int i = 0; i < cartItem.Quantity; i++)
                        {
                            if (isMilitaryProducts && isMilitary) //軍品 沒有限制購買數量
                            {
                                if (points > 0)
                                {
                                    if (points >= salePrice)
                                    {
                                        points = points - (int)salePrice;
                                        usedPoints = usedPoints + (int)salePrice;
                                    }
                                    else if (points < salePrice)
                                    {
                                        usedPoints = usedPoints + points;
                                        points = 0;
                                    }
                                }
                            }
                            else //非軍品 1.計算紅利點數
                            {
                                // 1.計算紅利點數
                                if (productBonus != null && bonusPoints > 0)
                                {
                                    int bonusSalePrice = (int)Math.Round(salePrice * (productBonus.DiscountPercentage / 100), MidpointRounding.AwayFromZero);
                                    if (bonusPoints * bonusDiscountAmount >= bonusSalePrice)
                                    {
                                        // 可用的紅利點數足夠折抵商品金額，計算使用的紅利點數及折抵金額
                                        bonusPoints -= bonusSalePrice / bonusDiscountAmount;
                                        usedBonus += bonusSalePrice / bonusDiscountAmount;
                                        usedDiscount += bonusSalePrice;
                                    }
                                    else
                                    {
                                        // 可用的紅利點數不足以折抵商品金額，計算使用的紅利點數及折抵金額
                                        usedBonus += bonusPoints;
                                        usedDiscount += bonusPoints * bonusDiscountAmount;
                                        bonusPoints = 0;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        DateTime now = DateTime.Now;

                        List<long> productList = new List<long>();
                        List<Product> pList = new List<Product>();
                        bool isSNNull = false;
                        if (!string.IsNullOrEmpty(p.SN))
                        {
                            pList = _productRepository.Query().Where(x => x.SN.Equals(p.SN)).ToList();
                        }
                        else
                        {
                            isSNNull = true;
                        }
                        if (pList.Count != 0)
                        {
                            foreach (Product x in pList)
                            {
                                productList.Add(x.Id);
                            }
                            if (!snMap.ContainsKey(p.SN))
                            {
                                snMap.Add(p.SN, 0);
                            }
                        }
                        else
                        {
                            productList.Add(cartItem.ProductId);
                        }

                        if (!countMap.ContainsKey(cartItem.ProductId))
                        {
                            countMap.Add(cartItem.ProductId, 0);
                        }

                        //檢查限購商品已購買數量
                        var checkOpqList = _orderPurchaseQuantityRepository.Query()
                            .Where(x => productList.Contains(x.ProductId) && x.UserId == u.User.Id && x.PurchaseYear == now.Year)
                            .ToList();
                        int purchaseQuantity = 0;
                        foreach (OrderPurchaseQuantity checkOpq in checkOpqList)
                        {
                            purchaseQuantity = purchaseQuantity + checkOpq.Quantity;
                        }
                        purchaseMap.Add(cartItem.ProductId, purchaseQuantity);

                        totalPrice += ((int)salePrice * cartItem.Quantity);
                        for (int i = 0; i < cartItem.Quantity; i++)
                        {
                            if (isMilitaryProducts && isMilitary)
                            {
                                int cal = 0;
                                if (isSNNull == false)
                                {
                                    cal = snMap[p.SN];
                                }
                                if ((cal + purchaseQuantity) < militaryLimit)
                                {
                                    if (points > 0)
                                    {
                                        if (points >= salePrice)
                                        {
                                            points = points - (int)salePrice;
                                            usedPoints = usedPoints + (int)salePrice;
                                        }
                                        else if (points < salePrice)
                                        {
                                            usedPoints = usedPoints + points;
                                            points = 0;
                                        }

                                        if (isSNNull == false)
                                        {
                                            snMap[p.SN] = snMap[p.SN] + 1;
                                        }

                                        countMap[cartItem.ProductId] = countMap[cartItem.ProductId] + 1;
                                    }
                                }
                                else
                                {
                                    if (!overMap.ContainsKey(cartItem.ProductId))
                                    {
                                        overMap.Add(cartItem.ProductId, 0);
                                    }
                                }
                            }
                        }
                    }
                }

                //計算購物金
                if (form.IsUsedVoucher && voucher > 0)
                {
                    if (voucher > (totalPrice - (int)usedDiscount))
                    {
                        usedVoucher = totalPrice - (int)usedDiscount - SimplConstants.VOUCHER_LOWEST_PAYMENT;
                        usedDiscount += usedVoucher;
                    }
                    else if (totalPrice - (int)usedDiscount - voucher < SimplConstants.VOUCHER_LOWEST_PAYMENT)
                    {
                        usedVoucher = voucher - (SimplConstants.VOUCHER_LOWEST_PAYMENT - (totalPrice - (int)usedDiscount - voucher));
                        usedDiscount += usedVoucher;
                    }
                    else
                    {
                        usedVoucher = voucher;
                        usedDiscount += usedVoucher;
                    }
                }

                //orderType為1, 2, 3 的時候，先算運費 在折抵核配點數，4, 5, 6的時候，先折抵紅利點數 再算運費
                decimal result = 0;
                if (form.OrderType == (int)OrderType.General || form.OrderType == (int)OrderType.Measure || form.OrderType == (int)OrderType.PreOrder)
                {
                    result = totalPrice + shippingFeeAmount - usedPoints;
                }
                else
                {
                    result = totalPrice - usedBonus - usedVoucher;
                    fee = _shippingFeeRepository.Query()
                        .Where(x => x.ShippingMethod == form.ShippingMethod && x.ShippingFeeArea == form.ShippingFeeArea && x.TotalProductAmountStart <= result && x.TotalProductAmountEnd >= result).FirstOrDefault();
                    shippingFeeAmount = 0;
                    if (fee != null)
                    {
                        shippingFeeAmount = fee.ShippingFeeOriginalPrice;
                    }
                    result += shippingFeeAmount;
                }

                success = true;
                message = "計算購物車商品價格成功。";

                res.Add("price", totalPrice);
                res.Add("shippingFee", shippingFeeAmount);
                res.Add("usedPoints", usedPoints);
                res.Add("usePointCount", countMap);
                res.Add("parentCount", snMap);
                res.Add("purchaseCount", purchaseMap);
                res.Add("overCount", overMap);
                res.Add("usedBonus", usedBonus);
                res.Add("usedDiscountPrice", usedDiscount);
                res.Add("usedVoucher", usedVoucher);
                res.Add("result", result);
                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得發票捐贈列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("donationList")]
        public async Task<IActionResult> InvoiceDonationList()
        {
            string execDesc = "取得發票捐贈列表";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();

                var InvoiceDonationList = await _invoiceDonationRepository.Query().ToListAsync();

                if (InvoiceDonationList.Count() == 0)
                {
                    success = false;
                    message = "呼叫失敗。";
                }
                else
                {
                    List<InvoiceDonationForm> DonationList = new List<InvoiceDonationForm>();

                    foreach (InvoiceDonation item in InvoiceDonationList)
                    {
                        InvoiceDonationForm invoiceDonList = new InvoiceDonationForm();
                        invoiceDonList.DonationNumber = item.DonationNumber;
                        invoiceDonList.Name = item.Name;
                        invoiceDonList.Sort = item.Sort;

                        DonationList.Add(invoiceDonList);
                    }

                    res.Add("InvoiceDonationList", DonationList);
                    message = "呼叫成功。";
                }

                res.Add("message", message);
                res.Add("success", success);

                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得全部購物車商品數量
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("allCartItemCount")]
        public async Task<IActionResult> AllCartItemCount([FromBody] AllCartItemCountForm form)
        {
            string execDesc = "取得全部購物車商品數量";
            _logger.LogInformation($"{execDesc}開始, input: {JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            bool success = false;
            string message = "";
            var res = new Dictionary<string, object>();
            try
            {
                var u = _memberService.GetUser(form.ApiToken);
               if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("cartItemCount", 0);
                    return Json(res);
                }

                var cart1 = await _cartService.GetActiveCart(u.User.Id);
                var cart2 = await _cartService.GetActiveCartQuantity(u.User.Id);
                var cart3 = await _cartService.GetActiveCartPre(u.User.Id);
                var cart4 = await _cartService.GetActiveCartCommon(u.User.Id);
                var cart5 = await _cartService.GetActiveCartCommonQuantity(u.User.Id);
                var cart6 = await _cartService.GetActiveCartCommonPre(u.User.Id);

                int cartItemCount = 0;

                if (cart1 != null)
                {
                    List<CartItem> list1 = _cartService.CheckCartItemList(cart1.Id);
                    cartItemCount = cartItemCount + list1.Count;
                }

                if (cart2 != null)
                {
                    List<CartItem> list2 = _cartService.CheckCartItemList(cart2.Id);
                    cartItemCount = cartItemCount + list2.Count;
                }

                if (cart3 != null)
                {
                    List<CartItem> list3 = _cartService.CheckCartItemList(cart3.Id);
                    cartItemCount = cartItemCount + list3.Count;
                }

                if (cart4 != null)
                {
                    List<CartItem> list4 = _cartService.CheckCartItemList(cart4.Id);
                    cartItemCount = cartItemCount + list4.Count;
                }

                if (cart5 != null)
                {
                    List<CartItem> list5 = _cartService.CheckCartItemList(cart5.Id);
                    cartItemCount = cartItemCount + list5.Count;
                }

                if (cart6 != null)
                {
                    List<CartItem> list6 = _cartService.CheckCartItemList(cart6.Id);
                    cartItemCount = cartItemCount + list6.Count;
                }

                res.Add("success", success);
                res.Add("message", message);
                res.Add("cartItemCount", cartItemCount);
                _logger.LogInformation($"{execDesc}結束, input: {JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}發生錯誤 Inner");
                message = "取得全部購物車商品數量發生錯誤。";
                res.Add("success", success);
                res.Add("message", message);
                res.Add("cartItemCount", 0);
                return BadRequest();
            }
        }
    }
}
