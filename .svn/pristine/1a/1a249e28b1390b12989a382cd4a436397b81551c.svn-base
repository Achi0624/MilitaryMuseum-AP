using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Orders.Services;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;
using SimplCommerce.Module.ShoppingCart.Models;
using SimplCommerce.Module.ShoppingCart.Services;
using static SimplCommerce.Module.Core.Services.EcSaleOrderCancelService;

namespace SimplCommerce.Module.Orders.Areas.Orders.Controllers
{
    [Area("Orders")]
    [Route("api/public/orders")]
    public class OrderApiPublicController : Controller
    {
        private readonly IRepository<Order> _orderRepository;     //Orders_Order
        private readonly IRepository<OrderAgent> _OrderAgentRepository;     //Orders_OrderAgent
        private readonly IRepository<User> _UserRepository;     //Core_User
        private readonly IWorkContext _workContext;
        private readonly IMediator _mediator;
        private readonly ICurrencyService _currencyService;
        private readonly IMemberService _memberService;
        private readonly ICartApiService _cartService;
        private readonly IOrderService _orderService;
        private readonly IEcPayService _ecPayService;
        private readonly IEcSaleOrderCancelService _ecSaleOrderCancelService;
        private readonly IEcOrderReturnService _ecOrderReturnService;
        private readonly IEcOrderExchangeService _ecOrderExchangeService;
        private readonly IPublicPhysicalChannelService _publicPhysicalChannelService;
        private readonly IProductService _productService;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IRepository<OrdersClothingSize> _ordersClothingSizeRepository;
        private readonly IRepository<ReservationSetting> _physicalChannelReservationSettingRepository;
        private readonly IRepository<UserClothingSize> _userClothingSizeRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<UserAttributeValue> _userAttributeValueRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;
        private readonly IRepository<ProductBonus> _productBonusRepository;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountDetailRepository;
        private readonly ILogger _logger;
        private readonly ILinePayService _linePayService;
        private readonly IExternalApiService _externalApiService;
        private readonly SimplDbContext _dbContext;
        private readonly IEmailSender _emailSender;
        private readonly IICashPayService _iCashPayService;
        private readonly IMessageSendLogService _messageSendLogService;

        public OrderApiPublicController(
            IRepository<Order> orderRepository,
            IRepository<OrderAgent> OrderAgentRepository,
            IRepository<User> UserRepository,
            IWorkContext workContext,
            IMediator mediator,
            ICurrencyService currencyService,
            IMemberService memberService, ICartApiService cartService,
            IOrderService orderService, ILoggerFactory loggerFactory,
            IOrderNoticeService orderNoticeService,
            IRepository<SystemValue> systemValueRepository,
            IRepository<Product> productRepository,
            IRepository<ProductLink> productLinkRepository,
            IRepository<OrderProductDetail> orderProductDetailRepository,
            IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository,
            IRepository<OrdersClothingSize> ordersClothingSizeRepository,
            IEcOrderReturnService ecOrderReturnService,
            IEcOrderExchangeService ecOrderExchangeService,
            IEcSaleOrderCancelService ecSaleOrderCancelService,
            IPublicPhysicalChannelService publicPhysicalChannelService,
            IProductService productService,
            IEcPayService ecPayService,
            IRepository<UserClothingSize> userClothingSizeRepository,
            IRepository<ReservationSetting> physicalChannelReservationSettingRepository,
            IRepository<MilitaryProduct> militaryProductRepository,
            IRepository<UserAttributeValue> userAttributeValueRepository,
            IRepository<ProductAttribute> productAttributeRepository,
            IRepository<ProductAttributeValue> productAttributeValueRepository,
            IRepository<ProductOptionCombination> productOptionCombinationRepository,
            IRepository<ProductBonus> productBonusRepository,
            IRepository<OrderDiscountDetail> orderDiscountDetailRepository,
            ILinePayService linePayService,
            IExternalApiService externalApiService,
            IEmailSender emailSender,
            IICashPayService iCashPayService,
            IMessageSendLogService messageSendLogService,
            SimplDbContext dbContext)
        {
            _orderRepository = orderRepository;   //Orders_Order
            _OrderAgentRepository = OrderAgentRepository;   //Orders_Order
            _UserRepository = UserRepository;   //Core_User
            _workContext = workContext;
            _mediator = mediator;
            _currencyService = currencyService;
            _memberService = memberService;
            _cartService = cartService;
            _orderService = orderService;
            _orderNoticeService = orderNoticeService;
            _logger = loggerFactory.CreateLogger<OrderApiPublicController>();
            _systemValueRepository = systemValueRepository;
            _productRepository = productRepository;
            _productLinkRepository = productLinkRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _ordersClothingSizeRepository = ordersClothingSizeRepository;
            _ecOrderReturnService = ecOrderReturnService;
            _ecOrderExchangeService = ecOrderExchangeService;
            _ecSaleOrderCancelService = ecSaleOrderCancelService;
            _publicPhysicalChannelService = publicPhysicalChannelService;
            _physicalChannelReservationSettingRepository = physicalChannelReservationSettingRepository;
            _userClothingSizeRepository = userClothingSizeRepository;
            _productService = productService;
            _ecPayService = ecPayService;
            _militaryProductRepository = militaryProductRepository;
            _userAttributeValueRepository = userAttributeValueRepository;
            _productAttributeRepository = productAttributeRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _productOptionCombinationRepository = productOptionCombinationRepository;
            _linePayService = linePayService;
            _externalApiService = externalApiService;
            _dbContext = dbContext;
            _emailSender = emailSender;
            _productBonusRepository = productBonusRepository;
            _orderDiscountDetailRepository = orderDiscountDetailRepository;
            _iCashPayService = iCashPayService;
            _messageSendLogService = messageSendLogService;
        }

        /// <summary>
        /// 建立訂單 v2.0
        /// By Leo
        /// 傳入選擇的商品後，成立訂單
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("createOrderNew")]
        public async Task<IActionResult> CreateOrderNew([FromBody] CreateOrderForm form)
        {
            try
            {
                string execDesc = "建立訂單";
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    res.Add("success", false);
                    res.Add("message", SimplConstants.NO_USER_MESSAGE);
                    _logger.LogInformation($"{execDesc}失敗；參數-{u.Message}");
                    return Json(res);
                }
                bool isFirstDayOfYear = DateTime.Now.DayOfYear == 1;
                var (enable, enableMsg) = await _orderService.PlaceOrderEnable(isFirstDayOfYear);
                if (!enable)
                {
                    res.Add("success", enable);
                    res.Add("message", enableMsg);
                    _logger.LogInformation($"{execDesc}失敗；參數-{enableMsg}");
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

                    if (form.IsCurrentSize == true && !form.IsMeasureType5)
                    {
                        var userClothingSize = _userClothingSizeRepository.Query().Where(x => x.UserId == u.User.Id).FirstOrDefault();
                        if (userClothingSize == null)
                        {
                            success = false;
                            message = "沒有現有量身資料。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogInformation($"{execDesc}失敗；參數-{message}");
                            return Json(res);
                        }
                    }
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

                    if (form.IsCurrentSize == true && !form.IsMeasureType5)
                    {
                        var userClothingSize = _userClothingSizeRepository.Query().Where(x => x.UserId == u.User.Id).FirstOrDefault();
                        if (userClothingSize == null)
                        {
                            success = false;
                            message = "沒有現有量身資料。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogInformation($"{execDesc}失敗；參數-{message}");
                            return Json(res);
                        }
                    }
                }
                else if (form.OrderType == 6)
                {
                    cart = await _cartService.GetActiveCartCommonPre(u.User.Id);
                }
                if (cart == null)
                {
                    success = false;
                    message = "沒有購物車資料。";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}失敗；參數-{message}");
                    return Json(res);
                }

                if (form.SelectedProducts.Count() <= 0)
                {
                    success = false;
                    message = "無選擇的商品。";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}失敗；參數-{message}");
                    return Json(res);
                }

                string checkItemsMessage = "";
                foreach (var item in form.SelectedProducts)
                {
                    var p = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                    if (p != null)
                    {
                        if (!p.IsPublished || p.IsDeleted)
                        {
                            await _cartService.DeleteFromCart(cart.Id, item.ProductId);
                            checkItemsMessage = checkItemsMessage + p.Name + "\n";
                        }
                    }
                }
                if (!string.IsNullOrEmpty(checkItemsMessage))
                {
                    success = false;
                    checkItemsMessage = checkItemsMessage + "以上商品已被下架，將從您的購物車中移除，請確認購物車商品後重新結帳。";
                    res.Add("success", success);
                    res.Add("message", checkItemsMessage);
                    _logger.LogInformation($"{execDesc}失敗；參數-{message}");
                    return Json(res);
                }

                Dictionary<string, object> result = await _orderService.CreateOrderNew(_dbContext, u.User, cart.Id, form);
                if (result != null)
                {
                    if (string.Equals("0", result["returnCode"].ToString()))
                    {
                        success = true;
                        message = "建立訂單成功。";
                        Order o = (Order)result["order"];
                        res.Add("orderNo", o.OrderNo);
                        _logger.LogInformation($"{execDesc}成功；參數-{message}");
                    }
                    else
                    {
                        if (string.Equals("-3", result["returnCode"].ToString()))
                        {
                            success = false;
                            message = (string)result["message"];
                            res.Add("errorCode", (int)result["returnCode"]);
                        }
                        else if (string.Equals("-7", result["returnCode"].ToString()))
                        {
                            success = false;
                            message = (string)result["message"];
                            res.Add("errorCode", (int)result["returnCode"]);
                        }
                        else
                        {
                            success = false;
                            message = "建立訂單失敗。";
                            res.Add("errorCode", (int)result["returnCode"]);
                        }

                        _logger.LogInformation($"{execDesc}失敗；參數-{message}");
                    }
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "建立訂單發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢訂單列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/list")]
        public IActionResult QueryOrderList([FromBody] OrderQueryListForm form)
        {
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

                DateTimeOffset? start = null;
                DateTimeOffset? end = null;
                if (form.OrderTime != null)
                {
                    int year = form.OrderTime.Value.Year;
                    int month = form.OrderTime.Value.Month;
                    int nextMonth = month + 1;
                    if (form.isDefault)
                    {
                        nextMonth = month + 3;
                    }
                    int nextYear = year + 1;
                    if (nextMonth > 12)
                    {
                        nextMonth = nextMonth % 12;
                        start = new DateTimeOffset(new DateTime(year, month, 1, 23, 59, 59).AddDays(-1));
                        end = new DateTimeOffset(new DateTime(nextYear, nextMonth, 1, 23, 59, 59).AddDays(-1));
                    }
                    else
                    {
                        start = new DateTimeOffset(new DateTime(year, month, 1, 23, 59, 59).AddDays(-1));
                        end = new DateTimeOffset(new DateTime(year, nextMonth, 1, 23, 59, 59).AddDays(-1));
                    }
                }

                List<OrderDetail> resultList = _orderService.QueryOrderList(u.User, form.OrderStatus, start, end, form.ProductOrOrder);
                message = "查詢訂單列表成功。";
                success = true;
                res.Add("list", resultList);
                res.Add("customerId", u.User.Id);
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢訂單明細
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/detail")]
        public async Task<IActionResult> QueryOrderDetailAsync([FromBody] OrderQueryDetailForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var u = _memberService.GetUser(form.ApiToken);
                var res = new Dictionary<string, object>();

                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    message = "沒有訂單編號。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order != null)
                {
                    var physicalChannel = _publicPhysicalChannelService.GetPhysicalChannel(order.StoreNo);
                    var measurementsPhysicalChannel = _publicPhysicalChannelService.GetPhysicalChannel(order.MeasurementsStoreNo);
                    var posPhysicalChannel = _publicPhysicalChannelService.GetPhysicalChannel(order.PosStoreNo);
                    List<OrderLogisticsDetail> logisticsList = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id).OrderBy(x => x.LogisticsTime).ThenBy(x => x.LogisticsStatusCode).ToList();
                    List<OrdersClothingSize> orderClothingSizeList = _ordersClothingSizeRepository.Query().Where(x => x.OrderId == order.Id).ToList();

                    #region 訂單商品明細
                    List<OrderProductDetailInfo> opdList = new List<OrderProductDetailInfo>();
                    List<OrderProductDetail> detailList = _orderService.QueryOrderProductDetail(order.Id);
                    foreach (OrderProductDetail detail in detailList)
                    {
                        Product product = _productRepository.Query().Where(x => x.Id == detail.ProductId).FirstOrDefault();
                        if (product != null)
                        {
                            OrderProductDetailInfo rp = new OrderProductDetailInfo()
                            {
                                OrderId = detail.OrderId,
                                ProductId = detail.ProductId,
                                ProductBarCode = detail.ProductBarCode,
                                ProductName = detail.ProductName,
                                SalePrice = detail.SalePrice,
                                SaleQuantity = detail.SaleQuantity,
                                DetailTotalPrice = detail.DetailTotalPrice,
                                DetailTotalPayment = detail.DetailTotalPayment,
                                DetailTotalMilitaryPoints = detail.DetailTotalMilitaryPoints,
                                ReturnReason = detail.ReturnReason,
                                TotalEbtiPayment = detail.TotalEbtiPayment,
                                TotalWhPayment = detail.TotalWhPayment,
                                IsExchange = detail.IsExchange,
                                IsReturn = detail.IsReturn,
                                OrderNo = order.OrderNo,
                                MeasureType = product.MeasrueType,
                                MeasurementsNote = detail.MeasurementsNote,
                                OrderDetailNote = detail.OrderDetailNote,
                                //PreOrderShippingDate = detail.PreOrderShippingDate,
                                LogisticsStatusCode = detail.LogisticsStatusCode
                            };

                            var oddList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == detail.OrderId && x.OPDId == detail.Id).ToList();
                            if (oddList != null && oddList.Count > 0)
                            {
                                int bonus = 0;
                                decimal bonusDiscountPrice = 0;
                                decimal voucherDiscountPrice = 0;
                                foreach (var odd in oddList)
                                {
                                    if (odd.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                    {
                                        voucherDiscountPrice += odd.DiscountPrice;
                                    }
                                    else if (odd.DiscountType == DiscountType.DISCOUNTTYPE_BONUS)
                                    {
                                        bonus += odd.Bonus;
                                        bonusDiscountPrice += odd.DiscountPrice;
                                    }
                                }
                                rp.DetailTotalBonus = bonus;
                                rp.DetailTotalDiscountPrice = bonusDiscountPrice + voucherDiscountPrice;
                                rp.DetailBonusDiscountPrice = bonusDiscountPrice;
                                rp.DetailVoucherDiscountPrice = voucherDiscountPrice;
                            }
                            else
                            {
                                rp.DetailTotalBonus = 0;
                                rp.DetailTotalDiscountPrice = 0;
                                rp.DetailBonusDiscountPrice = 0;
                                rp.DetailVoucherDiscountPrice = 0;
                            }
                            opdList.Add(rp);
                        }
                    }
                    #endregion

                    OrderDetail orderDetail = new OrderDetail();
                    orderDetail.Order = order;
                    orderDetail.PC = physicalChannel;
                    orderDetail.MPC = measurementsPhysicalChannel;
                    orderDetail.PosPC = posPhysicalChannel;
                    orderDetail.OrderProductDetailList = opdList;
                    orderDetail.OrderLogisticsDetailList = logisticsList;
                    orderDetail.OrderClothingSizeList = orderClothingSizeList;
                    orderDetail.OrderAgent = _orderService.GetOrderAgent(order.Id);

                    List<OrderDetail> returnOrderDetailList = new List<OrderDetail>();
                    List<Order> returnOrderList = _orderService.QueryReturnOrderList(u.User, form.OrderNo);
                    foreach (Order returnOrder in returnOrderList)
                    {
                        //List<OrderProductDetail> returnDetailList = _orderService.QueryOrderProductDetail(returnOrder.Id);
                        List<OrderLogisticsDetail> returnLogisticsList = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id).OrderBy(x => x.LogisticsTime).ThenBy(x => x.LogisticsStatusCode).ToList();

                        #region 退貨訂單商品明細
                        List<OrderProductDetailInfo> returnOpdList = new List<OrderProductDetailInfo>();
                        List<OrderProductDetail> returnDetailList = _orderService.QueryOrderProductDetail(returnOrder.Id);
                        foreach (OrderProductDetail detail in returnDetailList)
                        {
                            var product = _productRepository.Query().Where(x => x.Id == detail.ProductId).FirstOrDefault();
                            if (product != null)
                            {
                                OrderProductDetailInfo rp = new OrderProductDetailInfo()
                                {
                                    OrderId = detail.OrderId,
                                    ProductId = detail.ProductId,
                                    ProductBarCode = detail.ProductBarCode,
                                    ProductName = detail.ProductName,
                                    SalePrice = detail.SalePrice,
                                    SaleQuantity = detail.SaleQuantity,
                                    DetailTotalPrice = detail.DetailTotalPrice,
                                    DetailTotalPayment = detail.DetailTotalPayment,
                                    DetailTotalMilitaryPoints = detail.DetailTotalMilitaryPoints,
                                    ReturnReason = detail.ReturnReason,
                                    TotalEbtiPayment = detail.TotalEbtiPayment,
                                    TotalWhPayment = detail.TotalWhPayment,
                                    IsExchange = detail.IsExchange,
                                    IsReturn = detail.IsReturn,
                                    OrderNo = returnOrder.OrderNo,
                                };

                                var oddList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == detail.OrderId && x.OPDId == detail.Id).ToList();
                                if (oddList != null && oddList.Count > 0)
                                {
                                    int bonus = 0;
                                    decimal bonusDiscountPrice = 0;
                                    decimal voucherDiscountPrice = 0;
                                    foreach (var odd in oddList)
                                    {
                                        if (odd.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                        {
                                            voucherDiscountPrice += odd.DiscountPrice;
                                        }
                                        else if (odd.DiscountType == DiscountType.DISCOUNTTYPE_BONUS)
                                        {
                                            bonus += odd.Bonus;
                                            bonusDiscountPrice += odd.DiscountPrice;
                                        }
                                    }
                                    rp.DetailTotalBonus = bonus;
                                    rp.DetailTotalDiscountPrice = bonusDiscountPrice + voucherDiscountPrice;
                                    rp.DetailBonusDiscountPrice = bonusDiscountPrice;
                                    rp.DetailVoucherDiscountPrice = voucherDiscountPrice;
                                }
                                else
                                {
                                    rp.DetailTotalBonus = 0;
                                    rp.DetailTotalDiscountPrice = 0;
                                    rp.DetailBonusDiscountPrice = 0;
                                    rp.DetailVoucherDiscountPrice = 0;
                                }

                                returnOpdList.Add(rp);
                            }
                        }
                        #endregion

                        OrderDetail returnOrderDetail = new OrderDetail();
                        returnOrderDetail.Order = returnOrder;
                        returnOrderDetail.PC = new PhysicalChannel.Models.PhysicalChannel();
                        returnOrderDetail.MPC = new PhysicalChannel.Models.PhysicalChannel();
                        returnOrderDetail.OrderProductDetailList = returnOpdList;
                        returnOrderDetail.OrderLogisticsDetailList = returnLogisticsList;

                        returnOrderDetailList.Add(returnOrderDetail);
                    }

                    message = "查詢訂單明細成功。";
                    success = true;
                    res.Add("data", orderDetail);
                    res.Add("returnData", returnOrderDetailList);
                    res.Add("customerId", u.User.Id);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("data", null);
                    res.Add("returnData", null);
                    res.Add("success", false);
                    res.Add("message", "查無訂單。");
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單明細發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得訂單常用理由
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("get/reasonList")]
        public IActionResult QueryOrderReasonList([FromBody] OrderQueryReasonListForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                List<OrderReason> resultList = _orderService.QueryOrderReasonList(form.Type);
                message = "取得訂單常用理由成功。";
                success = true;
                res.Add("list", resultList);
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得訂單常用理由發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取消訂單
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("cancel")]
        public async Task<IActionResult> OrderCancel([FromBody] OrderCancelForm form)
        {
            string execDesc = "取消訂單";
            _logger.LogInformation($"{execDesc}開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                    _logger.LogWarning("找不到使用者。");
                    return Json(res);
                }
                else
                {
                    Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                    if (order == null)
                    {
                        message = "找不到訂單。";
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning("找不到訂單。");
                        return Json(res);
                    }
                    else
                    {
                        _logger.LogInformation($"{execDesc}確認點，order:{JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        if (order.OrderSource != 1 || order.TransactionType != 1)
                        {
                            message = "真抱歉，訂單必須為待付款或已付款的[APP平台銷售訂單]，才允許取消。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning("真抱歉，訂單必須為待付款或已付款的[APP平台銷售訂單]，才允許取消。");
                            return Json(res);
                        }
                        if ((order.OrderType == 2 || order.OrderType == 5) && order.OrderStatus >= (int)OrderStatusSale.PaymentReceived)
                        {
                            message = "真抱歉，量製商品已轉由廠商訂製,無法取消訂單。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning("真抱歉，量製商品已轉由廠商訂製,無法取消訂單。。");
                            return Json(res);
                        }
                        List<OrderProductDetail> detail = _orderService.QueryOrderProductDetail(order.Id);
                        if (detail == null)
                        {
                            message = "查詢不到訂單商品明細";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning($"OrderNo:{order.OrderNo}，查詢不到訂單商品明細");
                            return Json(res);
                        }
                        else
                        {
                            if (detail.All(x => x.LogisticsStatusCode >= (int)OrderStatusSale.Picking))
                            {
                                message = "真抱歉，訂單必須為待付款或已付款的[APP平台銷售訂單]，才允許取消。";
                                res.Add("success", success);
                                res.Add("message", message);
                                _logger.LogWarning("真抱歉，訂單必須為待付款或已付款的[APP平台銷售訂單]，才允許取消。");
                                return Json(res);
                            }
                            else if (detail.Any(x => x.LogisticsStatusCode >= (int)OrderStatusSale.Picking))
                            {
                                message = "真抱歉，部分商品已在揀貨中，無法取消訂單。";
                                res.Add("success", success);
                                res.Add("message", message);
                                _logger.LogWarning($"OrderNo:{order.OrderNo}，真抱歉，部分商品已在揀貨中，無法取消訂單。");
                                return Json(res);
                            }
                        }

                        if (order.OrderStatus == (int)OrderStatusSale.PaymentReceived && !detail.Any(x => x.LogisticsStatusCode >= (int)OrderStatusSale.Picking))
                        {
                            await _orderService.CancelOrder(_dbContext, order, form.Reason);


                            // 取消量測預約
                            var reservationSetting = _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == order.PC_RSId).FirstOrDefault();
                            if (reservationSetting != null)
                            {
                                reservationSetting.ReservationQty = reservationSetting.ReservationQty - 1;
                                await _physicalChannelReservationSettingRepository.SaveChangesAsync();
                            }

                            if (order.IsUsedMilitaryPointsStatus == true)
                            {
                                // 退還點數
                                _orderService.cancelOrderMilitaryPointsAdjustmentRecord(u.User, order);
                            }

                            EcSaleOrderCancelRequest req = new EcSaleOrderCancelRequest();
                            req.EcOrderNo = order.OrderNo;
                            req.OrderCancelReason = form.Reason;
                            req.OrderCancelTime = DateTime.Now;

                            GetExtenalAPI18 api18 = _ecSaleOrderCancelService.GetAPI18(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                            // 退費
                            if (order.PaymentMethod == (int)OrderPaymentMethod.EcPay)
                            {
                                int result = await _ecPayService.FullRefund(order);
                                _logger.LogInformation($"orderNo:{order.OrderNo} full refund, result:{result}");
                                if (result < 0)
                                {
                                    res.Add("success", false);
                                    res.Add("message", "退費失敗，請聯絡客服人員。");
                                    return Json(res);
                                }
                            }
                            else if (order.PaymentMethod == (int)OrderPaymentMethod.LinePay)
                            {
                                // line pay 退款
                                var linePayRefundResult = await _linePayService.FullRefundAsync(order);
                                _logger.LogInformation($"orderNo:{order.OrderNo} full refund, success:{linePayRefundResult.Success}, message:{linePayRefundResult.Error}");

                                if (!linePayRefundResult.Success)
                                {
                                    res.Add("success", false);
                                    res.Add("message", "退費失敗，請聯絡客服人員。");

                                    return Json(res);
                                }
                            }
                            else if (order.PaymentMethod == (int)OrderPaymentMethod.iCashPay)
                            {
                                // iCashPay 退款
                                var iCashPayRefundResult = await _iCashPayService.RefundAsync(order, (decimal)order.InvoiceAmount);
                                _logger.LogInformation($"orderNo:{order.OrderNo} full refund, success:{iCashPayRefundResult.Success}, message:{iCashPayRefundResult.Error}");
                                if (!iCashPayRefundResult.Success)
                                {
                                    res.Add("success", false);
                                    res.Add("message", "退費失敗，請聯絡客服人員。");

                                    return Json(res);
                                }
                            }

                            if (api18.Output == null)
                            {
                                //message = "ERP沒有回應。";
                                //res.Add("responseCode", 996);
                                //res.Add("ecOrderNo", order.OrderNo);
                                //res.Add("success", success);
                                //res.Add("message", message);
                                //return Json(res);
                                _logger.LogDebug("ERP沒有回應。response code : 996");
                            }
                            else
                            {
                                if (api18.Output.ResponseCode == 200 || api18.Output.ResponseCode == 702)
                                {
                                    //success = true;
                                    //message = "取消成功。";
                                    _logger.LogDebug("ERP回應：取消成功。response code : " + api18.Output.ResponseCode);
                                }
                            }
                            //else
                            //{
                            //    message = "取消失敗。";
                            //}

                            //退款退點數通知訊息建立
                            OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                            {
                                UserId = u.User.Id,
                                OrderNo = form.OrderNo,
                                Class = 2,
                                IsEmail = true,
                                IsPush = true,
                                IsRightNow = true,
                                IsSms = true,
                                ScheduledDate = DateTime.Now
                            };
                            if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                            {
                                _logger.LogInformation("退款退點數通知訊息建立成功");
                            }
                            else
                            {
                                _logger.LogWarning("退款退點數通知訊息建立失敗");
                            }

                            success = true;
                            message = "取消成功。";

                            //res.Add("responseCode", api18.Output.ResponseCode);
                            res.Add("ecOrderNo", order.OrderNo);
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogInformation($"訂單取消成功，訂單編號:{order.OrderNo}");
                            return Json(res);
                        }
                        else if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                        {
                            await _orderService.CancelOrder(_dbContext, order, form.Reason);

                            if (order.IsUsedMilitaryPointsStatus == true)
                            {
                                // 退還點數
                                _orderService.cancelOrderMilitaryPointsAdjustmentRecord(u.User, order);
                            }

                            var reservationSetting = _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == order.PC_RSId).FirstOrDefault();
                            if (reservationSetting != null)
                            {
                                reservationSetting.ReservationQty = reservationSetting.ReservationQty - 1;
                                await _physicalChannelReservationSettingRepository.SaveChangesAsync();
                            }

                            //退款退點數通知訊息建立
                            OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                            {
                                UserId = u.User.Id,
                                OrderNo = form.OrderNo,
                                Class = 9,
                                IsEmail = true,
                                IsPush = true,
                                IsRightNow = true,
                                IsSms = true,
                                ScheduledDate = DateTime.Now
                            };
                            if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                            {
                                _logger.LogInformation("訂單取消通知訊息建立成功");
                            }
                            else
                            {
                                _logger.LogWarning("訂單取消通知訊息建立失敗");
                            }

                            EcSaleOrderCancelRequest req = new EcSaleOrderCancelRequest();
                            req.EcOrderNo = order.OrderNo;
                            req.OrderCancelReason = form.Reason;
                            req.OrderCancelTime = DateTime.Now;

                            GetExtenalAPI18 api18 = _ecSaleOrderCancelService.GetAPI18(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                            success = true;
                            message = "取消成功。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogInformation($"訂單取消成功，訂單編號:{order.OrderNo}");
                            return Json(res);
                        }
                        else
                        {
                            message = "真抱歉，訂單必須為待付款或已付款的[APP平台銷售訂單]，才允許取消。";
                            res.Add("success", success);
                            res.Add("message", message);
                            return Json(res);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"取消訂單發生錯誤，訂單編號：{form.OrderNo}");
                return BadRequest();
            }
        }

        /// <summary>
        /// 更新訂單狀態
        /// 量身預約-確認身型資料後結帳，結帳成功更新訂單狀態
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("measure-update")]
        public async Task<IActionResult> OrderUpdate([FromBody] OrderUpdateForm form)
        {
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
                    _logger.LogWarning(message);
                    return Json(res);
                }
                else
                {
                    Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                    if (order == null)
                    {
                        message = "找不到訂單。";
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning(message);
                        return Json(res);
                    }
                    else
                    {
                        //等待付款
                        if (order.OrderStatus != (int)OrderStatusSale.PendingPayment)
                        {
                            message = "真抱歉，訂單必須為「待付款」。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning(message);
                            return Json(res);
                        }
                        if (order.OrderType != 2 && order.OrderType != 5)
                        {
                            message = "真抱歉，訂單必須為「量制訂單」。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning(message);
                            return Json(res);
                        }
                        if (order.IsCurrentSize != true)
                        {
                            if (order.MeasurementsDataConfirmStatus != 2)
                            {
                                message = "真抱歉，訂單必須為「尺寸無誤」。";
                                res.Add("success", success);
                                res.Add("message", message);
                                _logger.LogWarning(message);
                                return Json(res);
                            }
                        }

                        var result = await _orderService.UpdateOrder(_dbContext, u.User, order, form);
                        if (result)
                        {
                            message = "訂單更新成功";
                            success = true;
                            res.Add("orderNo", order.OrderNo);
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning(message);
                        }
                        else
                        {
                            message = "訂單更新失敗";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning(message);
                        }

                        return Json(res);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "訂單更新發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 返修更新訂單狀態
        /// 量身資訊確認後，更新物流狀態，不更新金額
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("Repair-update")]
        public async Task<IActionResult> RepairOrderUpdate([FromBody] RepairOrderUpdateForm form)
        {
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
                    _logger.LogWarning(message);
                    return Json(res);
                }
                else
                {
                    Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                    if (order == null)
                    {
                        message = "找不到訂單。";
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning(message);
                        return Json(res);
                    }
                    else
                    {
                        if (order.OrderType != 2 && order.OrderType != 5)
                        {
                            message = "真抱歉，訂單必須為「量制訂單」。";
                            res.Add("success", success);
                            res.Add("message", message);
                            _logger.LogWarning(message);
                            return Json(res);
                        }
                        if (order.IsCurrentSize != true)
                        {
                            if (order.MeasurementsDataConfirmStatus != 2)
                            {
                                message = "真抱歉，訂單必須為「尺寸無誤」。";
                                res.Add("success", success);
                                res.Add("message", message);
                                _logger.LogWarning(message);
                                return Json(res);
                            }
                        }

                        _orderService.UpdateRepairOrder(order);
                        message = "訂單更新成功";
                        success = true;
                        res.Add("ecOrderNo", order.OrderNo);
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning(message);
                        return Json(res);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "訂單更新發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 產生取貨QRcode
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("pickup/authorizationNo")]
        public async Task<IActionResult> CreatePickupOrderQR([FromBody] CreateOrderQRForm form)
        {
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message = "訂單來源必須是EC平台。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (order.ShippingMethod != 1)
                    {
                        message = "配送方式必須是門市取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    var detailList = _orderService.QueryOrderProductDetail(order.Id);
                    if (order.TransactionType == (int)OrderTransactionType.Sale)
                    {
                        if (!detailList.Any(x => x.LogisticsStatusCode == (int)OrderStatusSale.Arrived))
                        {
                            message = "商品狀態必須是待取貨。";
                            res.Add("success", success);
                            res.Add("message", message);
                            return Json(res);
                        }
                    }
                    else if (order.TransactionType == (int)OrderTransactionType.Exchange)
                    {
                        if (!detailList.Any(x => x.LogisticsStatusCode == (int)OrderStatusExchange.Arrived))
                        {
                            message = "商品狀態必須是待取貨。";
                            res.Add("success", success);
                            res.Add("message", message);
                            return Json(res);
                        }
                    }


                    OrderAuthorization auth = await _orderService.CreateOrderAuthorization(order.Id, 1);

                    message = "產生取貨QRcode成功。";
                    success = true;
                    res.Add("token", auth.Authorization);
                    res.Add("expirationTime", auth.ExpirationTime);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "產生取貨QRcode發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 產生退貨QRcode
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("return/authorizationNo")]
        public async Task<IActionResult> CreateReturnOrderQR([FromBody] CreateOrderQRForm form)
        {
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message = "訂單來源必須是EC平台。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message = "訂單交易類別必須是銷售或換貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390))
                    {
                        message = "訂單狀態必須是已取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    bool allowReturn = _orderService.CheckAllowReturn(order.Id);
                    if (allowReturn == false)
                    {
                        message = "訂單已退貨或沒有可退貨商品。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                    if (logisticsDetail == null)
                    {
                        message = "訂單尚未取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES)).FirstOrDefaultAsync();
                    int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                    //DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(freeEcOrderEvaluationMins);
                    DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                    DateTime now = DateTime.Now;
                    if (now > expireTime.Date)
                    {
                        message = "訂單已超過可退貨期限。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    OrderAuthorization auth = await _orderService.CreateOrderAuthorization(order.Id, 2);

                    message = "產生退貨QRcode成功。";
                    success = true;
                    res.Add("token", auth.Authorization);
                    res.Add("expirationTime", auth.ExpirationTime);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "產生退貨QRcode發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 允許退貨檢查
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("return/checkReturn")]
        public async Task<IActionResult> CheckReturn([FromBody] CreateOrderQRForm form)
        {
            _logger.LogInformation("檢查是否允許退貨");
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message = "訂單來源必須是EC平台。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message = "訂單交易類別必須是銷售或換貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390))
                    {
                        message = "訂單狀態必須是已取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    bool allowReturn = _orderService.CheckAllowReturn(order.Id);
                    if (allowReturn == false)
                    {
                        message = "訂單已退貨或沒有可退貨商品。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                    if (logisticsDetail == null)
                    {
                        message = "訂單尚未取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES)).FirstOrDefaultAsync();
                    int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                    DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                    DateTime now = DateTime.Now;
                    if (now > expireTime.Date)
                    {
                        message = "訂單已超過可退貨期限。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    message = "檢查成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "允許退貨檢查發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 允許換貨檢查
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("return/checkExchange")]
        public async Task<IActionResult> CheckExchange([FromBody] CreateOrderQRForm form)
        {
            _logger.LogInformation("檢查是否允許換貨");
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message = "訂單來源必須是EC平台。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message = "訂單交易類別必須是銷售或換貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390 || order.OrderStatus == 396))
                    {
                        message = "訂單狀態必須是已取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    bool allowReturn = _orderService.CheckAllowReturn(order.Id);
                    if (allowReturn == false)
                    {
                        message = "訂單已退換貨或沒有可換貨商品。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                    if (logisticsDetail == null)
                    {
                        message = "訂單尚未取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES)).FirstOrDefaultAsync();
                    int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                    DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                    DateTime now = DateTime.Now;
                    if (now > expireTime.Date)
                    {
                        message = "訂單已超過可換貨期限。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    message = "檢查成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "允許換貨檢查發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 允許返修檢查
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("return/checkRepair")]
        public async Task<IActionResult> CheckRepair([FromBody] CreateOrderQRForm form)
        {
            _logger.LogInformation("檢查是否允許返修");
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message = "訂單來源必須是EC平台。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message = "訂單交易類別必須是銷售或換貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390))
                    {
                        message = "訂單狀態必須是已取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    bool allowReturn = _orderService.CheckAllowReturn(order.Id);
                    if (allowReturn == false)
                    {
                        message = "訂單已返修或沒有可返修商品。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                    if (logisticsDetail == null)
                    {
                        message = "訂單尚未取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES)).FirstOrDefaultAsync();
                    int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                    DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                    DateTime now = DateTime.Now;
                    if (now > expireTime.Date)
                    {
                        message = "訂單已超過可換貨期限。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    message = "檢查成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "允許換貨檢查發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得訂單允許退貨商品列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("get/returnProductList")]
        public async Task<IActionResult> GetReturnProductList([FromBody] CreateOrderQRForm form)
        {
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message = "訂單來源必須是EC平台。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message = "訂單交易類別必須是銷售。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390))
                    {
                        message = "訂單狀態必須是已取貨。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                    SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES)).FirstOrDefaultAsync();
                    int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                    //DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(freeEcOrderEvaluationMins);
                    DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                    DateTime now = DateTime.Now;
                    if (now > expireTime.Date)
                    {
                        message = "訂單已超過可退貨期限。";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    List<OrderProductDetailInfo> list = _orderService.GetReturnProductList(order.Id);

                    message = "取得訂單允許退貨商品列表成功。";
                    success = true;
                    res.Add("list", list);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得訂單允許退貨商品列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 線上退貨
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("onlineReturn")]
        public async Task<IActionResult> OnlineReturn([FromBody] ReturnOrderForm form)
        {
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
                
                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message += "找不到訂單。\n";
                }
                else
                {
                    var (check, checkmessage) = await _orderService.ChechReturnEnable(order);
                    if (!check)
                    {
                        message = checkmessage;
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    // 判斷是否為退伍軍人，如果有用點數購買不可退貨 
                    if (u.User.MemberType == 2 && order.TotalMilitaryPoints > 0)
                    {
                        string dis = "";
                        if (u.User.DischargeTime.HasValue)
                        {
                            DateTime dischargeTime = u.User.DischargeTime.Value;
                            dis = (dischargeTime.Year - 1911) + "/" + string.Format("{0:00}", dischargeTime.Month) + "/" + string.Format("{0:00}", dischargeTime.Day);
                        }
                        message = $"您已於{dis}退伍，而此筆訂單有使用核配點數支付全部或部份貨款。\n 依據陸軍總部規定,若您將此訂單退貨,則所退回之核配點數將立即由陸軍總部收回,無法再使用。\n" +
                            $"為保證 您的權益,我們將停止此次退貨申請。若您確有退貨需求,請致電客服中心 0809-095008，由客服專員人工為您服務。\n造成不便之處，還請見諒。";
                        success = false;
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    if (order.OrderSource != 1)
                    {
                        message += "訂單來源必須是EC平台。\n";
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message += "訂單交易類別必須是銷售或換貨。\n";
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390))
                    {
                        message += "訂單狀態必須是已取貨。\n";
                    }

                    var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                    if (logisticsDetail == null)
                    {
                        message += "訂單尚未取貨。\n";
                    }
                    else
                    {
                        SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES)).FirstOrDefaultAsync();
                        int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                        //DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(freeEcOrderEvaluationMins);
                        DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).Date.AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                        DateTime now = DateTime.Now;
                        if (now > expireTime.Date)
                        {
                            message += "訂單已超過可退貨期限。\n";
                        }
                    }
                    if (form.ProductDetailList.Count <= 0)
                    {
                        message += "請選擇退貨商品。\n";
                    }
                }

                if (string.IsNullOrEmpty(message))
                {
                    Dictionary<string, object> result = await _orderService.ReturnEcOrderAsync(_dbContext, u.User, order, form);
                    int code = (int)result["code"];
                    if (code == 200)
                    {
                        success = true;
                        message = "退貨訂單建立完成。";
                    }
                    else if (code == 803)
                    {
                        success = false;
                        message = "無法查詢的[商品]條碼。";
                    }
                    else if (code == 815)
                    {
                        success = false;
                        message = "退貨訂單建立失敗。";
                    }

                    //EcOrderReturnViewModel returnForm = new EcOrderReturnViewModel();
                    //returnForm.EcOrderReturnNo = (string)result["returnOrderNo"];
                    //GetExtenalReturnOrderAPI20 api20 = await _ecOrderReturnService.TestApi20(returnForm);

                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "線上退貨發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 線上換貨
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("onlineExchange")]
        public async Task<IActionResult> OnlineExchange([FromBody] ReturnOrderForm form)
        {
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message += "找不到訂單。\n";
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message += "訂單來源必須是EC平台。\n";
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message += "訂單交易類別必須是銷售。\n";
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390))
                    {
                        message += "訂單狀態必須是已取貨。\n";
                    }

                    var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                    if (logisticsDetail == null)
                    {
                        message += "訂單尚未取貨。\n";
                    }
                    else
                    {
                        SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES)).FirstOrDefaultAsync();
                        int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                        //DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(freeEcOrderEvaluationMins);
                        DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                        DateTime now = DateTime.Now;
                        if (now > expireTime.Date)
                        {
                            message += "訂單已超過可換貨期限。\n";
                        }
                    }
                    if (form.ProductDetailList.Count <= 0)
                    {
                        message += "請選擇換貨商品。\n";
                    }
                }

                if (string.IsNullOrEmpty(message))
                {
                    Dictionary<string, object> result = await _orderService.ExchangeEcOrderAsync(_dbContext, u.User, order, form);
                    int code = (int)result["code"];
                    if (code == 200)
                    {
                        success = true;
                        message = "換貨訂單建立完成。";
                    }
                    else if (code == 803)
                    {
                        success = false;
                        message = "無法查詢的[商品]條碼。";
                    }
                    else if (code == 815)
                    {
                        success = false;
                        message = "換貨訂單建立失敗。";
                    }

                    //EcOrderExchangeView exchangeForm = new EcOrderExchangeView();
                    //exchangeForm.EcOrderExchangeNo = (string)result["exchangeOrderNo"];
                    //GetExtenalOrderExchangeAPI22 api22 = await _ecOrderExchangeService.TestApi22(exchangeForm);

                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "線上退貨發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 線上返修
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("OnlineRepair")]
        public async Task<IActionResult> OnlineRepair([FromBody] RepairOrderForm form)
        {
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message += "找不到訂單。\n";
                }
                else
                {
                    if (order.OrderSource != 1)
                    {
                        message += "訂單來源必須是EC平台。\n";
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message += "訂單交易類別必須是銷售。\n";
                    }
                    if (!(order.OrderStatus == 190 || order.OrderStatus == 390))
                    {
                        message += "訂單狀態必須是已取貨。\n";
                    }
                    if (form.ProductDetailList.Count <= 0)
                    {
                        message += "請選擇返修商品。\n";
                    }
                }

                var logisticsDetail = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 390)).FirstOrDefaultAsync();
                if (logisticsDetail == null)
                {
                    message += "訂單尚未取貨。\n";
                }
                else
                {
                    SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_REPAIR_TIMES)).FirstOrDefaultAsync();
                    int freeEcOrderEvaluationMins = Int32.Parse(systemValue.Value);
                    //DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(freeEcOrderEvaluationMins);
                    DateTime expireTime = logisticsDetail.LogisticsTime.AddDays(1).AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                    DateTime now = DateTime.Now;
                    if (now > expireTime.Date)
                    {
                        message += "訂單已超過可返修期限。\n";
                    }
                }

                if (form.ReturnDate < DateTime.Now)
                {
                    message += "返修日期不可為過去日期。\n";
                }

                if (string.IsNullOrEmpty(message))
                {
                    Dictionary<string, object> result = await _orderService.RepairEcOrderAsync(_dbContext, u.User, order, form);
                    int code = (int)result["code"];
                    if (code == 200)
                    {
                        success = true;
                        message = "返修訂單建立完成。";
                    }
                    else if (code == 803)
                    {
                        success = false;
                        message = "無法查詢的[商品]條碼。";
                    }
                    else if (code == 815)
                    {
                        success = false;
                        message = "返修訂單建立失敗。";
                    }
                    else if (code == 804)
                    {
                        success = false;
                        message = "請選擇量身時段。";
                    }


                    //EcOrderExchangeView exchangeForm = new EcOrderExchangeView();
                    //exchangeForm.EcOrderExchangeNo = (string)result["exchangeOrderNo"];
                    //GetExtenalOrderExchangeAPI22 api22 = await _ecOrderExchangeService.TestApi22(exchangeForm);

                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "線上返修發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 線上退貨未取貨訂單
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("onlineReturnOrder")]
        public async Task<IActionResult> OnlineReturnOrder([FromBody] ReturnOrderAllForm form)
        {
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

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message += "找不到訂單。\n";
                }
                else
                {
                    var (check, checkmessage) = await _orderService.ChechReturnEnable(order);
                    if (!check)
                    {
                        message = checkmessage;
                        success = false;
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    // 判斷是否為退伍軍人，如果有用點數購買不可退貨 
                    if (u.User.MemberType == 2 && order.TotalMilitaryPoints > 0)
                    {
                        string dis = "";
                        if (u.User.DischargeTime.HasValue)
                        {
                            DateTime dischargeTime = u.User.DischargeTime.Value;
                            dis = (dischargeTime.Year - 1911) + "/" + string.Format("{0:00}", dischargeTime.Month) + "/" + string.Format("{0:00}", dischargeTime.Day);
                        }
                        message = $"您已於{dis}退伍，而此筆訂單有使用核配點數支付全部或部份貨款。\n 依據陸軍總部規定,若您將此訂單退貨,則所退回之核配點數將立即由陸軍總部收回,無法再使用。\n" +
                            $"為保證 您的權益,我們將停止此次退貨申請。若您確有退貨需求,請致電客服中心 0809-095008，由客服專員人工為您服務。\n造成不便之處，還請見諒。";
                        success = false;
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }

                    if (order.OrderSource != 1)
                    {
                        message += "訂單來源必須是EC平台。\n";
                    }
                    if (!(order.TransactionType == 1 || order.TransactionType == 3))
                    {
                        message += "訂單交易類別必須是銷售或換貨。\n";
                    }
                    if (!(order.OrderStatus == 115 || order.OrderStatus == 120 || order.OrderStatus == 130))
                    {
                        message += "訂單狀態必須是揀貨中、已出貨、已送達門市。\n";
                    }
                    /*else
                    {
                        List<OrderProductDetail> detail = _orderService.QueryOrderProductDetail(order.Id);
                        if (detail != null && detail.Count > 0)
                        {
                            if (detail.Any(x => x.LogisticsStatusCode == (int)OrderStatusSale.Complete))
                            {
                                message += "部分商品已取貨。\n";
                            }
                        }
                        else
                        {
                            message += "查詢不到訂單商品明細。\n";
                        }
                    }*/
                }

                if (string.IsNullOrEmpty(message))
                {
                    Dictionary<string, object> result = await _orderService.ReturnEcOrderAllAsync(_dbContext, u.User, order, form.isAgreeInvoiceHandling);
                    int code = (int)result["code"];
                    if (code == 200)
                    {
                        success = true;
                        message = "退貨訂單建立完成。";
                    }
                    else if (code == 803)
                    {
                        success = false;
                        message = "無法查詢的[商品]條碼。";
                    }
                    else if (code == 815)
                    {
                        success = false;
                        message = "退貨訂單建立失敗。";
                    }

                    //EcOrderReturnViewModel returnForm = new EcOrderReturnViewModel();
                    //returnForm.EcOrderReturnNo = (string)result["returnOrderNo"];
                    //GetExtenalReturnOrderAPI20 api20 = await _ecOrderReturnService.TestApi20(returnForm);

                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "線上退貨發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 代領人設定
        /// </summary>
        /// <returns></returns>
        [HttpPost("pickup/agentSetting")]
        public async Task<IActionResult> ordersPickupAgentSetting([FromBody] orderPickupFrom form)
        {
            string exeDesc = "訂單代理人設定";
            _logger.LogInformation($"{exeDesc}開始，參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            bool success = true;
            string message = "";
            var res = new Dictionary<string, object>();
            int[] WaitingPickupList = {
                (int)OrderStatusSale.PaymentReceived,
                (int)OrderStatusSale.Picking,
                (int)OrderStatusSale.Shipped,
                (int)OrderStatusSale.Arrived
            };

            try
            {
                var order = await _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefaultAsync();
                if (order != null)
                {
                    if (order.OrderSource == 1)
                    {
                        if (order.TransactionType == 1)
                        {
                            if (order.ShippingMethod == 1)
                            {
                                if (WaitingPickupList.Contains(order.OrderStatus))
                                {
                                    var user = await _UserRepository.Query().Where(x => x.Id == form.AgentId && x.RegistrationTime != null && x.DeactivationTime == null).FirstOrDefaultAsync();
                                    if (user == null)
                                    {
                                        success = false;
                                        message = "查無代領人資料";
                                        _logger.LogWarning($"{exeDesc}結束，Message:{message}");

                                        res.Add("success", success);
                                        res.Add("message", message);
                                        return Json(res);
                                    }

                                    var orderAgent = await _OrderAgentRepository.Query().Where(x => x.OrderId == order.Id && x.PublishStatus == 1).FirstOrDefaultAsync();
                                    if (form.Action == 1)
                                    {
                                        //新增
                                        if (orderAgent != null)
                                        {
                                            if (orderAgent.AgentId == form.AgentId)
                                            {
                                                success = false;
                                                message = "此用戶已設定為代領人";
                                                _logger.LogWarning($"{exeDesc}結束，Message:{message}");

                                                res.Add("success", success);
                                                res.Add("message", message);
                                                return Json(res);
                                            }
                                            else
                                            {
                                                _logger.LogInformation($"{exeDesc}確認點，訂單有訂單代領人，更新原訂單代領人狀態，並新增新的訂單代領人資料");
                                                orderAgent.PublishStatus = 0;
                                                orderAgent.LatestUpdatedOn = DateTime.Now;

                                                //執行新增代領人動作
                                                OrderAgent oa = new OrderAgent
                                                {
                                                    OrderId = order.Id,
                                                    AgentId = form.AgentId,
                                                    UserName = user.UserName,
                                                    MilitaryNumber = user.MilitaryNumber,
                                                    PhoneNumber = user.PhoneNumber,
                                                    CreatedOn = DateTime.Now,
                                                    LatestUpdatedOn = DateTime.Now,
                                                    IsDelete = form.IsDelete,
                                                    Status = form.Status,
                                                    PublishStatus = 1
                                                };
                                                _OrderAgentRepository.Add(oa);
                                                message = "訂單代領人-新增成功";
                                            }
                                        }
                                        else
                                        {
                                            //此訂單尚未設定代領人，執行新增代領人動作
                                            _logger.LogInformation($"{exeDesc}確認點，訂單無訂單代領人，新增新的訂單代領人資料");
                                            OrderAgent oa = new OrderAgent
                                            {
                                                OrderId = order.Id,
                                                AgentId = form.AgentId,
                                                UserName = user.UserName,
                                                MilitaryNumber = user.MilitaryNumber,
                                                PhoneNumber = user.PhoneNumber,
                                                CreatedOn = DateTime.Now,
                                                LatestUpdatedOn = DateTime.Now,
                                                IsDelete = form.IsDelete,
                                                Status = form.Status,
                                                PublishStatus = 1
                                            };
                                            _OrderAgentRepository.Add(oa);
                                            message = "訂單代領人-新增成功";
                                        }
                                    }
                                    else if (form.Action == 2)
                                    {
                                        //更新
                                        if (orderAgent != null)
                                        {
                                            if (orderAgent.AgentId == form.AgentId)
                                            {
                                                //此訂單已設定代領人，執行更新代領人動作
                                                _logger.LogInformation($"{exeDesc}確認點，更新訂單代領人資料");
                                                orderAgent.OrderId = order.Id;
                                                orderAgent.AgentId = form.AgentId;
                                                orderAgent.UserName = user.UserName;
                                                orderAgent.MilitaryNumber = user.MilitaryNumber;
                                                orderAgent.PhoneNumber = user.PhoneNumber;
                                                orderAgent.CreatedOn = DateTime.Now;
                                                orderAgent.LatestUpdatedOn = DateTime.Now;
                                                orderAgent.IsDelete = form.IsDelete;
                                                orderAgent.Status = form.Status;

                                                if (form.IsDelete && form.Status == 2)
                                                {
                                                    orderAgent.PublishStatus = 0;
                                                }

                                                message = "訂單代領人-更新成功";
                                            }
                                            else
                                            {
                                                success = false;
                                                message = "此訂單的代領人不符，請聯繫客服";
                                                _logger.LogWarning($"{exeDesc}結束，Message:{message}");

                                                res.Add("success", success);
                                                res.Add("message", message);
                                                return Json(res);
                                            }
                                        }
                                        else
                                        {
                                            success = false;
                                            message = "此訂單尚未設定訂單代領人或已取消訂單代領人，請聯繫客服";
                                            _logger.LogWarning($"{exeDesc}結束，Message:{message}");

                                            res.Add("success", success);
                                            res.Add("message", message);
                                            return Json(res);
                                        }

                                    }
                                    else
                                    {
                                        success = false;
                                        message = "操作代碼有誤";
                                        _logger.LogWarning($"{exeDesc}結束，Message:{message}");

                                        res.Add("success", success);
                                        res.Add("message", message);
                                        return Json(res);
                                    }

                                }
                                else
                                {
                                    success = false;
                                    message = "訂單狀態非待取貨";
                                }
                            }
                            else
                            {
                                success = false;
                                message = "此訂單配送方式非門市取貨";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "此訂單交易類別非銷售類別";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此訂單來源非EC平台";
                    }
                }
                else
                {
                    message = "查無此訂單";
                    success = false;
                }
                _logger.LogInformation($"{exeDesc}結束，message:{message}");
                _OrderAgentRepository.SaveChanges();
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代領人設定發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 代領人狀態
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        ///
        [HttpPost("pickup/agentStatus")]
        public async Task<IActionResult> ordersPickupAgentStatus([FromBody] OrderPickupAgentForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    message = "傳入參數有誤。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var orderRepository = await _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefaultAsync();
                if (orderRepository != null)
                {
                    var orderAgentRepository = await _OrderAgentRepository.Query().Where(x => x.OrderId == orderRepository.Id && x.PublishStatus.Value == 1).FirstOrDefaultAsync();
                    if (orderAgentRepository == null)
                    {
                        success = false;
                        message = "無代領人資料";
                        res.Add("data", orderAgentRepository);
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                    else
                    {
                        message = "查詢代領人明細成功。";
                        success = true;
                        res.Add("data", orderAgentRepository);
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                }
                else
                {
                    success = false;
                    message = "無該訂單資料";
                    res.Add("data", null);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢代領人狀態發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得物流狀態紀錄
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/logisticsDetail")]
        public IActionResult QueryLogisticsDetailList([FromBody] OrderQueryLogisticsDetailListForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                List<OrderLogisticsDetail> resultList = _orderService.GetLogisticsDetailList(form.OrderId);
                message = "取得物流狀態紀錄成功。";
                success = true;
                res.Add("list", resultList);
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得物流狀態紀錄發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 量製/返修訂單確認
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("measureCheck")]
        public IActionResult MeasureCheck([FromBody] MeasureCheckForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var order = _orderService.GetOrder(form.OrderId);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                order.MeasurementsDataConfirmStatus = form.MeasurementsDataConfirmStatus;
                order.MeasurementsDataConfirmTime = DateTime.Now;
                _orderRepository.SaveChanges();

                message = "量製/返修訂單確認成功。";
                success = true;
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "量製/返修訂單確認發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 更新訂單滿意度評分
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("score")]
        public IActionResult UpdateOrderScore([FromBody] OrderScoreForm form)
        {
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

                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    message = "訂單編號為null。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                if (form.Reason.Length > 100)
                {
                    message = "原因必須100字以內。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                bool result = _orderService.UpOrderScore(form);
                if (result == true)
                {
                    message = "訂單滿意度評分更新成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                }
                else
                {
                    message = "訂單不存在或已評分過，無法更新滿意度評分。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                }
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新訂單滿意度評分發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 更新量身數據確認狀態
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("measurementsDataConfirm")]
        public IActionResult UpdateOrderMeasurementsDataConfirmStatus([FromBody] OrderMeasurementsDataConfirmStatusForm form)
        {
            try
            {
                string execDesc = "更新量身數據確認狀態";
                _logger.LogInformation($"{execDesc}開始，參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
               if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning($"{execDesc}結束，{message}");
                    return Json(res);
                }

                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    message = "訂單編號為null。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning($"{execDesc}結束，{message}");
                    return Json(res);
                }

                bool result = _orderService.UpOrderMeasurementsDataConfirmStatus(form);
                if (result == true)
                {
                    message = "量身數據確認狀態更新成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc}結束，{message}");
                }
                else
                {
                    message = "訂單不存在，無法更新量身數據確認狀態。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning($"{execDesc}結束，{message}");
                }
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新量身數據確認狀態發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 計算量製訂單總計價格
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("calculationOrder")]
        public async Task<IActionResult> calculationOrderPrice([FromBody] CalculationOrderForm form)
        {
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

                var systemValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
                List<int> canUseMilitaryPointMemberList = systemValue != null
                    ? systemValue.Value.Split(',')
                        .Select(int.Parse)
                        .ToList()
                    : new List<int>();

                var order = await _orderService.QueryOrder(u.User, form.OrderNo);
                bool isMilitaryOrder = order.OrderType == (int)OrderType.General || order.OrderType == (int)OrderType.Measure || order.OrderType == (int)OrderType.PreOrder;
                if (order != null)
                {

                    User user = u.User;
                    long userId = user.Id;
                    DateTime orderTime = DateTime.Now;
                    bool isUsedMilitaryPointsStatus = default;
                    bool isUsedBonusStatus = default;
                    int availableMilitaryPoints = (user.AvailableMilitaryPoints ?? default);
                    int availableBonus = (user.AvailableBonus ?? default);
                    int availableVoucher = (user.AvailableVoucher ?? default);
                    int bonusDiscountAmount = Int32.Parse(_systemValueRepository.Query().Where(x => x.Type == SimplConstants.BONUS_SYSTEM_TYPE).Select(x => x.Value).FirstOrDefault());

                    Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict = new();
                    Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict = new();
                    List<OrderPurchaseQuantity> opqInsertList = new();
                    List<OrderPurchaseQuantity> opqUpdateList = new();

                    List<OrderProductDetail> detailList = _orderService.QueryOrderProductDetail(order.Id);
                    List<OrderDiscountDetail> bonusList = new List<OrderDiscountDetail>();
                    List<OrderDiscountDetail> voucherList = new List<OrderDiscountDetail>();

                    decimal tempTotal = detailList.Sum(x => x.SalePrice * x.SaleQuantity); //計算用總金額

                    foreach (OrderProductDetail o in detailList)
                    {
                        Product p = await _productRepository.Query().Where(x => x.Id == o.ProductId).FirstOrDefaultAsync();

                        long productId = p.Id;
                        string productSn = p.SN;
                        //是否符合公費提領
                        bool isMilitaryPointRedeemPermitted = await _externalApiService.IsMilitaryPointRedeemPermittedAsync(user, p, canUseMilitaryPointMemberList);
                        if (isMilitaryPointRedeemPermitted)
                        {
                            _externalApiService.GetProductMilitaryPointPurchaseQuantity(orderTime, userId, productId, productSn, ref productIdDict, ref productSnDict, ref opqInsertList, ref opqUpdateList);
                        }

                        decimal price = o.SalePrice;
                        decimal militaryPoints = default;
                        decimal payment = price;
                        if (isMilitaryPointRedeemPermitted)
                        {
                            _externalApiService.UpdateProductMilitaryPointPurchaseQuantity(productId, productSn, price, ref isUsedMilitaryPointsStatus, ref militaryPoints, ref payment, ref availableMilitaryPoints, ref productIdDict, ref productSnDict);
                        }

                        #region 紅利點數
                        if (!isMilitaryOrder)
                        {
                            decimal bonus = default; //商品所使用的紅利點數
                            var productBonus = await _productBonusRepository.Query().Where(x => x.BonusType == p.BonusType).FirstOrDefaultAsync();
                            int bonusSalePrice = productBonus != null ? (int)Math.Round(price * (productBonus.DiscountPercentage / 100), MidpointRounding.AwayFromZero) : 0;
                            _externalApiService.UpdateProductBonus(productId, price, bonusSalePrice, bonusDiscountAmount, ref isUsedBonusStatus, ref bonus, ref payment, ref availableBonus, ref tempTotal);
                            bonusList.Add(new OrderDiscountDetail
                            {
                                DiscountType = DiscountType.DISCOUNTTYPE_BONUS, //折扣類別... 先固定為1.紅利點數 
                                ProductId = productId,
                                BarCode = p.BarCode,
                                Bonus = (int)bonus,
                                DiscountPrice = bonus * bonusDiscountAmount,
                            });

                            //計算購物金
                            if (form.IsUsedVoucher)
                            {
                                decimal voucher = default; //商品所使用的購物金
                                decimal remainPrice = payment; //商品金額扣除紅利點數後的金額
                                _externalApiService.UpdateProductVoucher(price, remainPrice, ref voucher, ref payment, ref availableVoucher, ref tempTotal);

                                voucherList.Add(new OrderDiscountDetail
                                {
                                    DiscountType = DiscountType.DISCOUNTTYPE_VOUCHER, //折扣類別為2.購物金 
                                    ProductId = productId,
                                    BarCode = p.BarCode,
                                    Bonus = 0,
                                    DiscountPrice = voucher,
                                });
                            }
                        }
                        #endregion

                        #region 更新訂單明細(點數、現金)
                        o.DetailTotalMilitaryPoints = militaryPoints;
                        o.DetailTotalPayment = payment;
                        #endregion
                    }

                    decimal totalMilitaryPoints = detailList.Sum(x => x.DetailTotalMilitaryPoints);
                    decimal totalPayment = detailList.Sum(x => x.DetailTotalPayment);
                    int totalBonus = bonusList.Sum(x => x.Bonus);
                    decimal totalVoucher = voucherList.Sum(x => x.DiscountPrice);
                    decimal totalDiscountPrice = bonusList.Sum(x => x.DiscountPrice) + totalVoucher;
                    decimal totalProductAmount = isMilitaryOrder ? totalMilitaryPoints + totalPayment : totalDiscountPrice + totalPayment;

                    success = true;
                    message = "計算量製訂單商品價格成功。";

                    res.Add("price", totalProductAmount);
                    res.Add("shippingFee", 0);
                    res.Add("usedPoints", totalMilitaryPoints);
                    res.Add("result", totalPayment);
                    res.Add("usedBonus", totalBonus);
                    res.Add("usedDiscountPrice", totalDiscountPrice);
                    res.Add("usedVoucher", totalVoucher);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    message = "找不到該訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "計算量製訂單總計價格發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 寄送訂單代領人資訊
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("agentNoticeReq")]
        public IActionResult AgentNoticeReq([FromBody] AgentNoticeForm form)
        {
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
                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    message = "找不到訂單編號。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                if (form.NickNameId == 0)
                {
                    message = "暱稱Id不能為空值。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (form.Class == 0)
                {
                    message = "通知分類不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsPush)
                {
                    message = "是否推播不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsSms)
                {
                    message = "是否寄送簡訊不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsEmail)
                {
                    message = "是否寄送Email不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsRightNow)
                {
                    message = "是否立即發送不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                bool result = _orderService.AgentNoticeReq(form, u.User);
                if (result == true)
                {
                    message = "寄送訊息成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                }
                else
                {
                    message = "案件不存在，無法寄送訊息。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "寄送訊息失敗");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢預約店家
        /// </summary>
        [HttpPost("getPcStore")]
        public IActionResult GetPcStore(GetPcStoreForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var physicalChannel = _publicPhysicalChannelService.GetPhysicalChannel(form.StoreNo);
                if (physicalChannel != null)
                {
                    message = "查詢預約店家成功。";
                    success = true;
                    res.Add("pc", physicalChannel);
                    res.Add("success", success);
                    res.Add("message", message);
                }
                else
                {
                    message = "查詢預約店家失敗。";
                    res.Add("success", success);
                    res.Add("message", message);
                }
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢預約店家發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢預約時段
        /// </summary>
        //[HttpPost("getReservationSetting")]
        //public IActionResult GetReservationSetting(GetPcRsForm form)
        //{
        //    try
        //    {
        //        bool success = false;
        //        string message = "";
        //        var res = new Dictionary<string, object>();
        //        var reservationSetting = _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == form.Id).FirstOrDefault();

        //        ReservationSetting rs = new ReservationSetting { };

        //        if (reservationSetting != null)
        //        {
        //            message = "查詢預約時段成功。";
        //            success = true;
        //            res.Add("rs", reservationSetting);
        //            res.Add("success", success);
        //            res.Add("message", message);
        //        }
        //        else
        //        {
        //            message = "查詢預約時段失敗。";
        //            res.Add("success", success);
        //            res.Add("message", message);
        //        }
        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "查詢預約時段發生錯誤");
        //        return BadRequest();
        //    }
        //}

        /// <summary>
        /// 寄送訂單代領人回覆資訊
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("agentNoticeResp")]
        public IActionResult AgentNoticeResp([FromBody] CustomerForm form)
        {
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
                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    message = "找不到訂單編號。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                if (form.NickNameId == 0)
                {
                    message = "訂購人暱稱Id不能為空值。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (form.Class == 0)
                {
                    message = "通知分類不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsPush)
                {
                    message = "是否推播不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsSms)
                {
                    message = "是否寄送簡訊不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsEmail)
                {
                    message = "是否寄送Email不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                if (!form.IsRightNow)
                {
                    message = "是否立即發送不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                bool result = _orderService.AgentNoticeResp(form, u.User);
                if (result == true)
                {
                    message = "寄送訊息成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                }
                else
                {
                    message = "案件不存在，無法寄送訊息。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                }

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "寄送訊息失敗");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取消訂單代領人設定
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("cancelOrderAgent")]
        public async Task<IActionResult> cancelOrderAgent([FromBody] CalculationOrderForm form)
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
                if (u != null && u.Success && u.User != null)
                {
                    if (!string.IsNullOrEmpty(form.OrderNo))
                    {
                        string orderNo = form.OrderNo;
                        var order = await _orderRepository.Query().Where(x => x.OrderNo == orderNo).FirstOrDefaultAsync();
                        if (order != null)
                        {
                            var orderAgent = await _OrderAgentRepository.Query().Where(x => x.OrderId == order.Id && x.PublishStatus.Value == 1).FirstOrDefaultAsync();
                            if (orderAgent != null)
                            {
                                bool sendMail = _orderService.sendCancelOrderAgent(orderNo);
                                if (sendMail)
                                {
                                    success = true;
                                    message = "已取消代領設定";
                                    res.Add("success", success);
                                    res.Add("message", message);
                                    res.Add("data", orderAgent);
                                    return Json(res);
                                }
                                else
                                {
                                    success = true;
                                    message = "設定訊息失敗";
                                    res.Add("success", success);
                                    res.Add("message", message);
                                    return Json(res);
                                }

                            }
                            else
                            {
                                success = true;
                                message = "查無此訂單的代領人資訊";
                                res.Add("success", success);
                                res.Add("message", message);
                                return Json(res);
                            }
                        }
                        else
                        {
                            success = true;
                            message = "查無此筆訂單";
                            res.Add("success", success);
                            res.Add("message", message);
                            return Json(res);
                        }
                    }
                    else
                    {
                        success = true;
                        message = "請輸入訂單編號";
                        res.Add("success", success);
                        res.Add("message", message);
                        return Json(res);
                    }
                }
                else
                {
                    res.Add("message", SimplConstants.NO_USER_MESSAGE);
                    res.Add("success", false);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取消訂單代領人設定發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得訂單總數
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("allOrderCount")]
        public IActionResult AllOrderCount([FromBody] AllOrderCountForm form)
        {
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
                    res.Add("orderCount", 0);
                    return Json(res);
                }

                int orderCount = 0;
                List<Order> orderList = _orderRepository.Query().Where(x =>
                    x.CustomerId == u.User.Id
                    && (x.TransactionType == 1 || x.TransactionType == 3)
                    && x.IsReaded != true
                    ).ToList();
                orderCount = orderList.Count;

                message = "取得訂單總數成功。";
                success = true;
                res.Add("success", success);
                res.Add("message", message);
                res.Add("orderCount", orderCount);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得訂單總數發生錯誤。");

                message = "取得訂單總數發生錯誤。";
                res.Add("success", success);
                res.Add("message", message);
                res.Add("orderCount", 0);
                return Json(res);
            }
        }

        /// <summary>
        /// 已讀訂單明細
        /// </summary>
        /// <returns></returns>
        [HttpPost("orderIsReaded")]
        public async Task<IActionResult> OrderIsReaded([FromBody] OrderQueryDetailForm form)
        {
            bool success = false;
            string message = "";
            int nonReadCount = 0;
            var res = new Dictionary<string, object>();

            try
            {
                var u = _memberService.GetUser(form.ApiToken);
                if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order != null)
                {
                    order.IsReaded = true;
                    await _orderRepository.SaveChangesAsync();

                    nonReadCount = _messageSendLogService.QueryNonReadCount(u.User.Id);

                    message = "已讀訂單更新成功。";
                    success = true;
                    res.Add("nonReadCount", nonReadCount);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("success", success);
                    res.Add("message", "查無訂單。");
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "已讀訂單更新發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 已讀全部訂單明細
        /// </summary>
        /// <returns></returns>
        [HttpPost("allOrderIsReaded")]
        public async Task<IActionResult> AllOrderIsReaded([FromBody] OrderQueryDetailForm form)
        {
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
                    return Json(res);
                }

                var orderList = _orderService.QueryAllOrderNonReadList(u.User);
                if (orderList != null)
                {
                    foreach (var order in orderList)
                    {
                        order.IsReaded = true;
                    }
                    await _orderRepository.SaveChangesAsync();

                    message = "已讀全部訂單更新成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("success", success);
                    res.Add("message", "查無訂單。");
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "已讀全部訂單更新發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 每日量身訂單狀態
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("dailyMeasureOrderStatus")]
        public async Task<IActionResult> dailyMeasureOrderStatus()
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                int result = _orderService.MeasureOrderStatus();
                if (result != null)
                {
                    success = true;
                    message = "已發送每日量製訂單狀態訊息";
                    res.Add("數量", result);
                    res.Add("data", result);
                    _logger.LogInformation("已發送每日量製訂單狀態訊息");
                }
                else
                {
                    success = true;
                    message = "發送每日量製訂單狀態訊息失敗";
                    _logger.LogInformation("發送每日量製訂單狀態訊息失敗");
                }
                res.Add("success", success);
                res.Add(message, message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢每日量身訂單狀態發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 排程用代領訂單取貨期限如果超過到貨後三天取消代領設定
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("dailyCancelOrderAgent")]
        public async Task<IActionResult> dailyCancelOrderAgent()
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();

                bool result = _orderService.checkOrderAgent();

                if (result)
                {
                    success = true;
                    message = "已取消代領訂單超過三天未領取之代領人設定";
                    _logger.LogInformation("已取消代領訂單超過三天未領取之代領人設定");
                }
                else
                {
                    success = true;
                    message = "取消代領設定失敗失敗";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "排程取消代領發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 背景作業量身前一日與當日發送email
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("measureOrderRemind")]
        public async Task<IActionResult> measureOrderRemind()
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                List<Order> result = _orderService.sendmeasureOrderRemind();
                if (result != null)
                {
                    success = true;
                    message = "發送量身提醒成功";
                }
                else
                {
                    success = true;
                    message = "發送量身提醒失敗";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "量身前一日與當日發送email發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 一般訂單配送將逾期
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("orderOverdue")]
        public async Task<IActionResult> orderOverdue()
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                List<Order> result = _orderService.sendOrderOverdue();

                if (result != null)
                {
                    success = true;
                    message = "查詢成功";
                    res.Add("data", result);
                    res.Add("數量", result.Count);
                }
                else
                {
                    success = true;
                    message = "查詢失敗";
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "一般訂單配送將逾期發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 預購訂單配送將逾期
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("preOrderOverdue")]
        public async Task<IActionResult> preOrderOverdue()
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                List<Order> result = _orderService.sendPreOrderOverdue();

                if (result != null)
                {
                    success = true;
                    message = "查詢成功";
                    res.Add("data", result);
                    res.Add("數量", result.Count);
                }
                else
                {
                    success = true;
                    message = "查詢失敗";
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "預購訂單配送將逾期發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 每月10日，給軍方請款用的對帳單(後臺用)
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("bankStatement")]
        public async Task<IActionResult> bankStatement(DateTime dateTime)
        {
            string execDesc = "每月10日，給軍方請款用的對帳單";
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                if (dateTime == DateTime.MinValue)
                {
                    success = true;
                    message = "請輸入要查詢的年、月份";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation($"{execDesc};未輸入查詢月份");
                    return Json(res);
                }

                _logger.LogInformation($"{execDesc}開始；參數:{dateTime}");
                //JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                //if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                //{
                //    int code = verifyResult.resultCode == -5 ? 992 : 991;
                //    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);

                //    apiLog.ResponseStatusCode = code.ToString();
                //    apiLog.ResponseBody = JsonConvert.SerializeObject(res);
                //    apiLog.ResponseSystem = 1;
                //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                //    apiLog.ResponseTime = DateTime.Now;
                //    foreach (var value in Response.Headers)
                //    {
                //        resheader = resheader + value.ToString() + "\n";
                //    }
                //    apiLog.ResponseHeader = resheader;
                //    apiLog.ErrorMessages = errMsg;
                //    _apiLogServiceRepository.SaveApiLog(apiLog);
                //    return Json(res);
                //}

                //bool success = false;
                //string message = "";
                //var res = new Dictionary<string, object>();
                IWorkbook result = _orderService.createBankStatement(dateTime);
                if (result != null)
                {
                    var excelDatas = new MemoryStream();
                    result.Write(excelDatas);
                    _logger.LogInformation($"{execDesc}excel建立成功；參數:{dateTime}");
                    int taiwanYear = dateTime.Year - 1911;
                    string taiwanDate = $"{taiwanYear}/{dateTime.Month:D2}";
                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", string.Format($"{taiwanDate}請款單.xlsx"));
                }
                else
                {
                    _logger.LogWarning($"{execDesc}excel建立失敗；參數:{dateTime}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤；參數:{dateTime}");
                return BadRequest();
            }
        }

        /// <summary>
        /// 每月10日，給軍方請款用的對帳單(排程用)
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpGet("bankStatementSchedule")]
        public async Task<IActionResult> bankStatementSchedule()
        {
            string execDesc = "每月10日，給軍方請款用的對帳單(排程)";
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                DateTime dateTime = DateTime.Now;
                _logger.LogInformation($"{execDesc}開始；參數:{dateTime}");
                IWorkbook result = _orderService.createBankStatement(dateTime);
                if (result != null)
                {
                    //發email夾excel檔案
                    var excelData = new MemoryStream();
                    result.Write(excelData);
                    byte[] excelByte = excelData.ToArray();
                    DateTime now = DateTime.Now;
                    string timeNo = now.ToString("yyyyMMddHHmmss");
                    string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                    foreach (string email in emails)
                    {
                        await _emailSender.SendEmailWithFileAsync(email, $"{dateTime.Year}/{dateTime.Month:D2}請款報表", "", excelByte, $"{dateTime.Year}/{dateTime.Month:D2}請款報表" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                    }
                    success = true;
                    message = "信件發送完成";
                    _logger.LogInformation($"{execDesc}信件已寄送完成；參數:{dateTime}");
                }
                else
                {
                    success = true;
                    message = "查無當月資料";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning($"{execDesc};查無當月資料");
                }
                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation($"{execDesc}結束；參數:{dateTime}");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤;");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取消對帳單已請款紀錄(後臺用)
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("cancelBankStatement")]
        public async Task<IActionResult> cancelBankStatement(DateTime dateTime)
        {
            string execDesc = "取消對帳單已請款紀錄";
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                if (dateTime == DateTime.MinValue)
                {
                    success = true;
                    message = "請輸入要取消的月份";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("未輸入要取消的對帳單月份");
                    return Json(res);
                }
                _logger.LogInformation($"{execDesc}開始；參數:{dateTime}");
                bool result = _orderService.cancelBankStatement(dateTime);
                if (result)
                {
                    success = true;
                    message = "已成功取消當月份對帳單紀錄";
                    _logger.LogInformation($"{execDesc}，已成功取消；參數:{dateTime}");
                }
                else
                {
                    success = true;
                    message = "查無當月份對帳單紀錄";
                    _logger.LogInformation($"{execDesc}，查無資料；參數:{dateTime}");
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤；參數:{dateTime}");
                return BadRequest();
            }
        }
        
        /// <summary>
        /// 量制訂單修改量身門市及時間
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("update-measure-time")]
        public async Task<IActionResult> UpdateMeasureTime([FromBody] UpadateMeasureTime form)
        {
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
                    _logger.LogWarning(message);
                    return Json(res);
                }

                if (form.PC_RSId == null || form.selectDateROC == null || string.IsNullOrEmpty(form.StoreNo))
                {
                    message = "請輸入您要預約的日期時間與門市。";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning(message);
                    return Json(res);
                }

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    message = "找不到訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning(message);
                    return Json(res);
                }
                else
                {
                    if (order.OrderType != (int)OrderType.Measure && order.OrderType != (int)OrderType.NonMilitaryMeasure)
                    {
                        message = "真抱歉，訂單必須為「量制訂單」。";
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning(message);
                        return Json(res);
                    }

                    if (order.IsMeasured != false)
                    {
                        message = "真抱歉，訂單已量身。";
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning(message);
                        return Json(res);
                    }

                    if (order.ReservationTime.Value.Date == DateTime.Now.Date)
                    {
                        message = "真抱歉，預約量身不可修改當天預約時段。";
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning(message);
                        return Json(res);
                    }

                    Dictionary<string, object> result = await _orderService.UpdateMeasureTime(u.User, order, form);
                    res.Add("ecOrderNo", order.OrderNo);
                    res.Add("success", result["success"]);
                    res.Add("message", result["message"].ToString());
                    _logger.LogWarning(result["message"].ToString());
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "量制訂單更新發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 前台查詢量製訂單的MeasrueType
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("query/detail/measrueType")]
        public async Task<IActionResult> QueryOrderDetailMeasrueType([FromBody] OrderQueryDetailForm form)
        {
            string execDesc = "查詢量製訂單的MeasrueType";
            try
            {
                _logger.LogInformation($"{execDesc}開始");
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var u = _memberService.GetUser(form.ApiToken);
               if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning(message);
                    return Json(res);
                }

                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    success = false;
                    message = "請輸入訂單編號";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning(message);
                    return Json(res);
                }

                var order = await _orderService.QueryOrder(u.User, form.OrderNo);
                List<int> result = new List<int>();
                if (order != null && (order.OrderType == 2 || order.OrderType == 5))
                {
                    List<OrderProductDetail> detailList = _orderService.QueryOrderProductDetail(order.Id);
                    if (detailList.Count > 0)
                    {

                        foreach (var item in detailList)
                        {
                            var product = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                            result.Add(product.MeasrueType);
                        }
                        success = true;
                        message = "查MeasrueType成功。";
                        res.Add("data", result);
                        _logger.LogInformation(message);
                    }
                    else
                    {
                        success = false;
                        message = "查無訂單明細。";
                        res.Add("success", success);
                        res.Add("message", message);
                        _logger.LogWarning(message);
                        return Json(res);
                    }
                }
                else
                {
                    success = false;
                    message = "查無此訂單或此訂單不是量製訂單。";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning(message);
                    return Json(res);
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤；參數:{form}");
                return BadRequest();
            }
        }

        /// <summary>
        /// 變更付款方式
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ChangePaymentMethod")]
        public async Task<IActionResult> ChangePaymentMethod([FromBody] ChangePaymentMethodForm form)
        {
            string execDesc = "變更付款方式";
            try
            {
                _logger.LogInformation($"{execDesc}開始");
                bool success = true;
                string message = "變更成功";
                int code = 200;
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(form.ApiToken))
                {
                    message = "ApiToken Error";
                    code = 701;
                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("code", code);
                    _logger.LogWarning(message);
                    return Json(res);
                }

                var u = _memberService.GetUser(form.ApiToken);
               if (u == null || !u.Success || u.User == null)
                {
                    message = SimplConstants.NO_USER_MESSAGE;
                    code = 704;
                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("code", code);
                    _logger.LogWarning(message);
                    return Json(res);
                }
                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    success = false;
                    message = "訂單編號錯誤";
                    code = 702;
                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("code", code);
                    _logger.LogWarning(message);
                    return Json(res);
                }
                if (form.PaymentMethod != (int)OrderPaymentMethod.EcPay && form.PaymentMethod != (int)OrderPaymentMethod.LinePay && form.PaymentMethod != (int)OrderPaymentMethod.iCashPay)
                {
                    success = false;
                    message = "付款方式發生錯誤";
                    code = 703;
                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("code", code);
                    _logger.LogWarning(message);
                    return Json(res);
                }

                var order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if(order.CustomerId != u.User.Id)
                {
                    success = false;
                    message = "取得訂單發生錯誤。";
                    code = 705;
                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("code", code);
                    _logger.LogWarning("訂單購買人與當前使用者不匹配。");
                    return Json(res);
                }
                if (order != null)
                {
                    _externalApiService.CloneOrder(order, 3);
                    _orderService.ChangePaymentMethod(order, form.PaymentMethod);
                }
                else
                {
                    success = false;
                    message = "查無此訂單。";
                    code = 706;
                    res.Add("success", success);
                    res.Add("message", message);
                    res.Add("code", code);
                    _logger.LogWarning(message);
                    return Json(res);
                }

                res.Add("success", success);
                res.Add("message", message);
                res.Add("code", code);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤；參數:{form}");
                return BadRequest();
            }
        }
    }
}
