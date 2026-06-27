using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using EnumsNET;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Utilities;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Helpers;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Events;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Pricing.Services;
using SimplCommerce.Module.ShippingPrices.Services;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.Controllers;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;
using SimplCommerce.Module.ShoppingCart.Models;
using SimplCommerce.Module.ShoppingCart.Services;
using SimplCommerce.Module.Tax.Services;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using static SimplCommerce.Module.Core.Services.EcSaleOrderCancelService;

namespace SimplCommerce.Module.Orders.Services
{
    public class OrderService : IOrderService
    {
        private DateTime currentDate;
        private int currentNumber;
        private int numberOfDigits;
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly ICouponService _couponService;
        private readonly IRepository<CartItem> _cartItemRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;
        private readonly ITaxService _taxService;
        private readonly ICartService _cartService;
        private readonly ICartApiService _cartApiService;
        private readonly IShippingPriceService _shippingPriceService;
        private readonly IProductService _productService;
        private readonly IExternalApiService _externalApiService;
        private readonly IEcSaleOrderService _ecSaleOrderService;
        private readonly IEcSaleOrderPaymentService _ecSaleOrderPaymentService;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<ProductPrice> _productPriceRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<ShippingFee> _shippingFeeRepository;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IRepository<OrderNumber> _orderNumberRepository;
        private readonly IRepository<OrderReason> _orderReasonRepository;
        private readonly IRepository<OrderAgent> _orderAgentRepository;
        private readonly IRepository<OrderAuthorization> _orderAuthorizationRepository;
        private readonly IRepository<OrderPurchaseQuantity> _orderPurchaseQuantityRepository;
        private readonly IRepository<OrdersClothingSize> _ordersClothingSizeRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _MilitaryPointsAdjustmentRecordRepository;
        private readonly IRepository<PaymentAdjustmentRecord> _PaymentAdjustmentRecordRepository;
        private readonly IRepository<UserClothingSize> _userClothingSizeRepository;
        private readonly IRepository<UserExClothingSize> _userExClothingSizeRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<ReservationSetting> _physicalChannelReservationSettingRepository;
        private readonly IRepository<EcSaleableQuantityDailyClose> _ecSaleableQuantityDailyCloseRepository;
        private readonly IRepository<EcSaleableQuantityMovment> _ecSaleableQuantityMovmentRepository;
        private readonly IRepository<EcSaleableQuantityMovmentDetail> _ecSaleableQuantityMovmentDetailRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<UserAgent> _userAgentrepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IRepository<UserAttributeValue> _userAttributeValueRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;
        private readonly IEcOrderReturnService _ecOrderReturnService;
        private readonly IEcOrderExchangeService _ecOrderExchangeService;
        private readonly IRepository<OrderRecord> _orderRecordRepository;
        private readonly IRepository<ProductBonus> _productBonusRepository;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountDetailRepository;
        private readonly IRepository<Bonus_AdjustmentRecord> _bonusAdjustmentRecordRepository;
        private readonly IRepository<Voucher_AdjustmentRecord> _voucherAdjustmentRecordRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<EcPreOrderQuantity> _ecPreOrderQuantityRepository;
        private readonly IRepository<EcPreOrderQuantityMovment> _ecPreOrderQuantityMovmentRepository;
        private readonly IRepository<EcPreOrderQuantityMovmentDetail> _ecPreOrderQuantityMovmentDetailRepository;
        private readonly IMediator _mediator;
        private readonly ILogger _logger;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly IEcSaleOrderCancelService _ecSaleOrderCancelService;
        private readonly IRepository<ProductAllowedSaleType> _productAllowedSaleTypeRepository;
        private readonly SimplDbContext _dbContext;
        private readonly ICheckEcOrderReturnService _checkEcOrderReturnService;
        private readonly IMilitaryPointsService _militaryPointsService;
        private readonly IRepository<UserPointsSummary> _userPointSummaryRepository;
        private readonly IUserPointsSummaryService _userPointsSummaryService;


        public OrderService(IRepository<Order> orderRepository,
            IRepository<Cart> cartRepository,
            ICouponService couponService,
            IRepository<CartItem> cartItemRepository,
            IRepository<OrderItem> orderItemRepository,
            ITaxService taxService,
            ICartService cartService,
            ICartApiService cartApiService,
            IShippingPriceService shippingPriceService,
            IRepository<UserAddress> userAddressRepository,
            IMediator mediator,
            IProductService productService,
            IExternalApiService externalApiService,
            IEcSaleOrderService ecSaleOrderService,
            IEcSaleOrderPaymentService ecSaleOrderPaymentService,
            IOrderNoticeService orderNoticeService,
            IRepository<ProductPrice> productPriceRepository,
            IRepository<ProductLink> productLinkRepository,
            IRepository<OrderProductDetail> orderProductDetailRepository,
            IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository,
            IRepository<User> userRepository,
            IRepository<ShippingFee> shippingFeeRepository,
            IRepository<ECSaleableQuantity> eCSaleableQuantityRepository,
            IRepository<OrderNumber> orderNumberRepository,
            IRepository<OrderReason> orderReasonRepository,
            IRepository<OrderAgent> orderAgentRepository,
            IRepository<OrderAuthorization> orderAuthorizationRepository,
            IRepository<OrderPurchaseQuantity> orderPurchaseQuantityRepository,
            IRepository<OrdersClothingSize> ordersClothingSizeRepository,
            IRepository<Product> productRepository,
            IRepository<MilitaryPoints_AdjustmentRecord> MilitaryPointsAdjustmentRecordRepository,
            IRepository<PaymentAdjustmentRecord> PaymentAdjustmentRecordRepository,
            IRepository<UserClothingSize> userClothingSizeRepository,
            IRepository<UserExClothingSize> userExClothingSizeRepository,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IRepository<ReservationSetting> physicalChannelReservationSettingRepository,
            IRepository<EcSaleableQuantityDailyClose> ecSaleableQuantityDailyCloseRepository,
            IRepository<EcSaleableQuantityMovment> ecSaleableQuantityMovmentRepository,
            IRepository<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailRepository,
            IRepository<MessageSendLog> MessageSendLog,
            IRepository<UserAgent> UserAgent,
            IRepository<MilitaryProduct> militaryProductRepository,
            IRepository<SendMessageConfig> sendMessageConfigRepository,
            IRepository<UserAttributeValue> userAttributeValueRepository,
            IRepository<ProductAttribute> productAttributeRepository,
            IRepository<ProductAttributeValue> productAttributeValueRepository,
            IRepository<ProductOptionCombination> productOptionCombinationRepository,
            IEcOrderReturnService ecOrderReturnService,
            IEcOrderExchangeService ecOrderExchangeService,
            IRepository<OrderRecord> orderRecordRepository,
            IRepository<ProductBonus> productBonusRepository,
            IRepository<OrderDiscountDetail> orderDiscountDetailRepository,
            IRepository<Bonus_AdjustmentRecord> bonusAdjustmentRecordRepository,
            IRepository<Voucher_AdjustmentRecord> voucherAdjustmentRecordRepository,
            IRepository<SystemValue> systemValueRepository,
            IRepository<EcPreOrderQuantity> ecPreOrderQuantityRepository,
            IRepository<EcPreOrderQuantityMovment> ecPreOrderQuantityMovmentRepository,
            IRepository<EcPreOrderQuantityMovmentDetail> ecPreOrderQuantityMovmentDetailRepository,
            ILoggerFactory loggerFactory,
            IApiLogService apiLogServiceRepository,
            IEcSaleOrderCancelService ecSaleOrderCancelService,
            IRepository<ProductAllowedSaleType> productAllowedSaleTypeRepository,
            IWorkContext workContext,
            SimplDbContext dbContext,
            ICheckEcOrderReturnService checkEcOrderReturnService,
            IMilitaryPointsService militaryPointsService,
            IRepository<UserPointsSummary> userPointSummaryRepositor,
            IUserPointsSummaryService userPointsSummaryService,
            int numberOfDigits = 6)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _couponService = couponService;
            _cartItemRepository = cartItemRepository;
            _orderItemRepository = orderItemRepository;
            _taxService = taxService;
            _cartService = cartService;
            _cartApiService = cartApiService;
            _shippingPriceService = shippingPriceService;
            _userAddressRepository = userAddressRepository;
            _mediator = mediator;
            _productPriceRepository = productPriceRepository;
            _productLinkRepository = productLinkRepository;
            _productService = productService;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _orderNoticeService = orderNoticeService;
            _userRepository = userRepository;
            _shippingFeeRepository = shippingFeeRepository;
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _orderNumberRepository = orderNumberRepository;
            _orderReasonRepository = orderReasonRepository;
            _orderAgentRepository = orderAgentRepository;
            _orderAuthorizationRepository = orderAuthorizationRepository;
            _orderPurchaseQuantityRepository = orderPurchaseQuantityRepository;
            _ordersClothingSizeRepository = ordersClothingSizeRepository;
            _productRepository = productRepository;
            _MilitaryPointsAdjustmentRecordRepository = MilitaryPointsAdjustmentRecordRepository;
            _PaymentAdjustmentRecordRepository = PaymentAdjustmentRecordRepository;
            _userClothingSizeRepository = userClothingSizeRepository;
            _userExClothingSizeRepository = userExClothingSizeRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _physicalChannelReservationSettingRepository = physicalChannelReservationSettingRepository;
            _externalApiService = externalApiService;
            _ecSaleOrderService = ecSaleOrderService;
            _ecSaleOrderPaymentService = ecSaleOrderPaymentService;
            _ecSaleableQuantityDailyCloseRepository = ecSaleableQuantityDailyCloseRepository;
            _ecSaleableQuantityMovmentRepository = ecSaleableQuantityMovmentRepository;
            _ecSaleableQuantityMovmentDetailRepository = ecSaleableQuantityMovmentDetailRepository;
            _orderNoticeService = orderNoticeService;
            _messageSendLogRepository = MessageSendLog;
            _userAgentrepository = UserAgent;
            _militaryProductRepository = militaryProductRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _userAttributeValueRepository = userAttributeValueRepository;
            _productAttributeRepository = productAttributeRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _productOptionCombinationRepository = productOptionCombinationRepository;
            _ecOrderReturnService = ecOrderReturnService;
            _ecOrderExchangeService = ecOrderExchangeService;
            _orderRecordRepository = orderRecordRepository;
            _productBonusRepository = productBonusRepository;
            _orderDiscountDetailRepository = orderDiscountDetailRepository;
            _bonusAdjustmentRecordRepository = bonusAdjustmentRecordRepository;
            _voucherAdjustmentRecordRepository = voucherAdjustmentRecordRepository;
            _systemValueRepository = systemValueRepository;
            _ecPreOrderQuantityRepository = ecPreOrderQuantityRepository;
            _ecPreOrderQuantityMovmentRepository = ecPreOrderQuantityMovmentRepository;
            _ecPreOrderQuantityMovmentDetailRepository = ecPreOrderQuantityMovmentDetailRepository;
            _logger = loggerFactory.CreateLogger<CartApiPublicController>();
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _ecSaleOrderCancelService = ecSaleOrderCancelService;
            _productAllowedSaleTypeRepository = productAllowedSaleTypeRepository;
            this.numberOfDigits = numberOfDigits;
            _dbContext = dbContext;
            _checkEcOrderReturnService = checkEcOrderReturnService;
            _militaryPointsService = militaryPointsService;
            _userPointSummaryRepository = userPointSummaryRepositor;
            _userPointsSummaryService = userPointsSummaryService;
        }

        public async Task<Result<Order>> CreateOrder(long cartId, string paymentMethod, decimal paymentFeeAmount, OrderStatus orderStatus = OrderStatus.New)
        {
            var cart = await _cartRepository
               .Query()
               .Where(x => x.Id == cartId).FirstOrDefaultAsync();

            if (cart == null)
            {
                return Result.Fail<Order>($"Cart id {cartId} cannot be found");
            }

            var shippingData = JsonConvert.DeserializeObject<DeliveryInformationVm>(cart.ShippingData);
            Core.Models.Address billingAddress;
            Core.Models.Address shippingAddress;
            if (shippingData.ShippingAddressId == 0)
            {
                var address = new Core.Models.Address
                {
                    AddressLine1 = shippingData.NewAddressForm.AddressLine1,
                    AddressLine2 = shippingData.NewAddressForm.AddressLine2,
                    ContactName = shippingData.NewAddressForm.ContactName,
                    CountryId = shippingData.NewAddressForm.CountryId,
                    StateOrProvinceId = shippingData.NewAddressForm.StateOrProvinceId,
                    DistrictId = shippingData.NewAddressForm.DistrictId,
                    City = shippingData.NewAddressForm.City,
                    ZipCode = shippingData.NewAddressForm.ZipCode,
                    Phone = shippingData.NewAddressForm.Phone
                };

                var userAddress = new UserAddress
                {
                    Address = address,
                    AddressType = AddressType.Shipping,
                    UserId = cart.CustomerId
                };

                _userAddressRepository.Add(userAddress);

                shippingAddress = address;
            }
            else
            {
                shippingAddress = _userAddressRepository.Query().Where(x => x.Id == shippingData.ShippingAddressId).Select(x => x.Address).First();
            }

            if (shippingData.UseShippingAddressAsBillingAddress)
            {
                billingAddress = shippingAddress;
            }
            else if (shippingData.BillingAddressId == 0)
            {
                var address = new Core.Models.Address
                {
                    AddressLine1 = shippingData.NewBillingAddressForm.AddressLine1,
                    AddressLine2 = shippingData.NewBillingAddressForm.AddressLine2,
                    ContactName = shippingData.NewBillingAddressForm.ContactName,
                    CountryId = shippingData.NewBillingAddressForm.CountryId,
                    StateOrProvinceId = shippingData.NewBillingAddressForm.StateOrProvinceId,
                    DistrictId = shippingData.NewBillingAddressForm.DistrictId,
                    City = shippingData.NewBillingAddressForm.City,
                    ZipCode = shippingData.NewBillingAddressForm.ZipCode,
                    Phone = shippingData.NewBillingAddressForm.Phone
                };

                var userAddress = new UserAddress
                {
                    Address = address,
                    AddressType = AddressType.Billing,
                    UserId = cart.CustomerId
                };

                _userAddressRepository.Add(userAddress);

                billingAddress = address;
            }
            else
            {
                billingAddress = _userAddressRepository.Query().Where(x => x.Id == shippingData.BillingAddressId).Select(x => x.Address).First();
            }

            return await CreateOrder(cartId, paymentMethod, paymentFeeAmount, shippingData.ShippingMethod, billingAddress, shippingAddress, orderStatus);
        }

        public async Task<Result<Order>> CreateOrder(long cartId, string paymentMethod, decimal paymentFeeAmount, string shippingMethodName, Core.Models.Address billingAddress, Core.Models.Address shippingAddress, OrderStatus orderStatus = OrderStatus.New)
        {
            var cart = _cartRepository
                .Query()
                .Include(c => c.Items).ThenInclude(x => x.Product)
                .Include(c => c.Customer)
                .Include(c => c.CreatedBy)
                .Where(x => x.Id == cartId).FirstOrDefault();

            if (cart == null)
            {
                return Result.Fail<Order>($"Cart id {cartId} cannot be found");
            }

            var checkingDiscountResult = await CheckForDiscountIfAny(cart);
            if (!checkingDiscountResult.Succeeded)
            {
                return Result.Fail<Order>(checkingDiscountResult.ErrorMessage);
            }

            var validateShippingMethodResult = await ValidateShippingMethod(shippingMethodName, shippingAddress, cart);
            if (!validateShippingMethodResult.Success)
            {
                return Result.Fail<Order>(validateShippingMethodResult.Error);
            }

            var shippingMethod = validateShippingMethodResult.Value;

            var orderBillingAddress = new OrderAddress()
            {
                AddressLine1 = billingAddress.AddressLine1,
                AddressLine2 = billingAddress.AddressLine2,
                ContactName = billingAddress.ContactName,
                CountryId = billingAddress.CountryId,
                StateOrProvinceId = billingAddress.StateOrProvinceId,
                DistrictId = billingAddress.DistrictId,
                City = billingAddress.City,
                ZipCode = billingAddress.ZipCode,
                Phone = billingAddress.Phone
            };

            var orderShippingAddress = new OrderAddress()
            {
                AddressLine1 = shippingAddress.AddressLine1,
                AddressLine2 = shippingAddress.AddressLine2,
                ContactName = shippingAddress.ContactName,
                CountryId = shippingAddress.CountryId,
                StateOrProvinceId = shippingAddress.StateOrProvinceId,
                DistrictId = shippingAddress.DistrictId,
                City = shippingAddress.City,
                ZipCode = shippingAddress.ZipCode,
                Phone = shippingAddress.Phone
            };

            var order = new Order
            {
                //Customer = cart.Customer,
                CreatedOn = DateTimeOffset.Now,
                //CreatedBy = cart.CreatedBy,
                LatestUpdatedOn = DateTimeOffset.Now,
                LatestUpdatedById = cart.CreatedById,
                //BillingAddress = orderBillingAddress,
                //ShippingAddress = orderShippingAddress,
                PaymentMethod = int.Parse(paymentMethod),
                PaymentFeeAmount = paymentFeeAmount
            };

            foreach (var cartItem in cart.Items)
            {
                if (!cartItem.Product.IsAllowToOrder || !cartItem.Product.IsPublished || cartItem.Product.IsDeleted)
                {
                    return Result.Fail<Order>($"The product {cartItem.Product.Name} is not available any more");
                }

                if (cartItem.Product.StockTrackingIsEnabled && cartItem.Product.StockQuantity < cartItem.Quantity)
                {
                    return Result.Fail<Order>($"There are only {cartItem.Product.StockQuantity} items available for {cartItem.Product.Name}");
                }

                var taxPercent = await _taxService.GetTaxPercent(cartItem.Product.TaxClassId, shippingAddress.CountryId, shippingAddress.StateOrProvinceId, shippingAddress.ZipCode);
                var productPrice = cartItem.Product.Price;
                if ((bool)cart.IsProductPriceIncludeTax)
                {
                    productPrice = productPrice / (1 + (taxPercent / 100));
                }

                var orderItem = new OrderItem
                {
                    Product = cartItem.Product,
                    ProductPrice = productPrice,
                    Quantity = cartItem.Quantity,
                    TaxPercent = taxPercent,
                    TaxAmount = cartItem.Quantity * (productPrice * taxPercent / 100)
                };

                var discountedItem = checkingDiscountResult.DiscountedProducts.FirstOrDefault(x => x.Id == cartItem.ProductId);
                if (discountedItem != null)
                {
                    orderItem.DiscountAmount = discountedItem.DiscountAmount;
                }

                order.AddOrderItem(orderItem);
                if (cartItem.Product.StockTrackingIsEnabled)
                {
                    cartItem.Product.StockQuantity = cartItem.Product.StockQuantity - cartItem.Quantity;
                }
            }

            order.OrderStatusOld = orderStatus;
            order.OrderNote = cart.OrderNote;
            order.CouponCode = checkingDiscountResult.CouponCode;
            order.CouponRuleName = cart.CouponRuleName;
            order.DiscountAmount = checkingDiscountResult.DiscountAmount;
            order.ShippingFeeAmount = shippingMethod.Price;
            order.ShippingMethod = int.Parse(shippingMethod.Name);
            order.TaxAmount = order.OrderItems.Sum(x => x.TaxAmount);
            order.SubTotal = order.OrderItems.Sum(x => x.ProductPrice * x.Quantity);
            order.SubTotalWithDiscount = order.SubTotal - checkingDiscountResult.DiscountAmount;
            order.OrderTotal = order.SubTotal + order.TaxAmount + order.ShippingFeeAmount + order.PaymentFeeAmount - order.DiscountAmount;
            _orderRepository.Add(order);

            cart.IsActive = false;

            var vendorIds = cart.Items.Where(x => x.Product.VendorId.HasValue).Select(x => x.Product.VendorId.Value).Distinct();
            if (vendorIds.Any())
            {
                order.IsMasterOrder = true;
            }

            IList<Order> subOrders = new List<Order>();
            foreach (var vendorId in vendorIds)
            {
                var subOrder = new Order
                {
                    CustomerId = cart.CustomerId,
                    CreatedOn = DateTimeOffset.Now,
                    CreatedById = cart.CreatedById,
                    LatestUpdatedOn = DateTimeOffset.Now,
                    LatestUpdatedById = cart.CreatedById,
                    //BillingAddress = orderBillingAddress,
                    //ShippingAddress = orderShippingAddress,
                    VendorId = vendorId,
                    //Parent = order
                };

                foreach (var cartItem in cart.Items.Where(x => x.Product.VendorId == vendorId))
                {
                    var taxPercent = await _taxService.GetTaxPercent(cartItem.Product.TaxClassId, shippingAddress.CountryId, shippingAddress.StateOrProvinceId, shippingAddress.ZipCode);
                    var productPrice = cartItem.Product.Price;
                    if ((bool)cart.IsProductPriceIncludeTax)
                    {
                        productPrice = productPrice / (1 + (taxPercent / 100));
                    }

                    var orderItem = new OrderItem
                    {
                        Product = cartItem.Product,
                        ProductPrice = productPrice,
                        Quantity = cartItem.Quantity,
                        TaxPercent = taxPercent,
                        TaxAmount = cartItem.Quantity * (productPrice * taxPercent / 100)
                    };

                    if ((bool)cart.IsProductPriceIncludeTax)
                    {
                        orderItem.ProductPrice = orderItem.ProductPrice - orderItem.TaxAmount;
                    }

                    subOrder.AddOrderItem(orderItem);
                }

                subOrder.SubTotal = subOrder.OrderItems.Sum(x => x.ProductPrice * x.Quantity);
                subOrder.TaxAmount = subOrder.OrderItems.Sum(x => x.TaxAmount);
                subOrder.OrderTotal = subOrder.SubTotal + subOrder.TaxAmount + subOrder.ShippingFeeAmount - subOrder.DiscountAmount;
                _orderRepository.Add(subOrder);
                subOrders.Add(subOrder);
            }

            using (var transaction = _orderRepository.BeginTransaction())
            {
                _orderRepository.SaveChanges();
                await _mediator.Publish(new OrderCreated(order));
                foreach (var subOrder in subOrders)
                {
                    await _mediator.Publish(new OrderCreated(subOrder));
                }

                _couponService.AddCouponUsage(cart.CustomerId, order.Id, checkingDiscountResult);
                _orderRepository.SaveChanges();
                transaction.Commit();
            }

            await _mediator.Publish(new AfterOrderCreated(order));

            return Result.Ok(order);
        }

        public async Task<int> UpdateOrderNumber(SimplDbContext dbContext, string queryType, DateTime qyeryDate, OrderNumber currentOrderNumber)
        {
            string execDesc = "訂單取號";
            _logger.LogInformation($"{execDesc}開始，queryType:{queryType}, qyeryDate:{qyeryDate}, " +
                $"currentOrderNumber:{(currentOrderNumber != null ? JsonConvert.SerializeObject(currentOrderNumber, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }) : null)}");
            var pastRecordList = await _orderNumberRepository.Query().Where(x => x.Type.Equals(queryType) && x.Date != qyeryDate).ToListAsync();
            _logger.LogInformation($"{execDesc}確認點，移除非今日編號紀錄共:{(pastRecordList != null ? pastRecordList.Count() : 0)}筆");
            if (pastRecordList != null && pastRecordList.Count() != 0)
            {
                _orderNumberRepository.RemoveRange(pastRecordList);
                await _orderNumberRepository.SaveChangesAsync();
            }

            int result = 0;
            bool verifyUpdate = false;
            int currentNo = currentOrderNumber != null ? currentOrderNumber.Number : 1;
            _logger.LogInformation($"{execDesc}確認點，currentNo:{currentNo}");
            if (currentOrderNumber == null)
            {
                _logger.LogInformation($"{execDesc}確認點，currentOrderNumber == null");

                var target = await _orderNumberRepository.Query().Where(x => x.Type.Equals(queryType) && x.Date == qyeryDate && x.Number == currentNo).FirstOrDefaultAsync();
                if (target == null)
                {
                    OrderNumber record = new OrderNumber();
                    record.Type = queryType;
                    record.Date = qyeryDate;
                    record.Number = currentNo;
                    _orderNumberRepository.Add(record);
                    await _orderNumberRepository.SaveChangesAsync();
                    verifyUpdate = true;
                    result = record.Number;
                }
            }
            _logger.LogInformation($"{execDesc}確認點，result:{result}, verifyUpdate:{verifyUpdate}, currentNo:{currentNo}");

            while (!verifyUpdate)
            {
                object[] paramItems = new object[]
                {
                    new SqlParameter("@queryType", queryType),
                    new SqlParameter("@qyeryDate", qyeryDate),
                    new SqlParameter("@currentNo", currentNo),
                    new SqlParameter("@updateNum", (currentNo + 1))
                };
                int execResult = dbContext.Database.ExecuteSqlRaw(
                        "update Orders_OrderNumber set Number = @updateNum where Type = @queryType and Date = @qyeryDate and Number = @currentNo"
                        , paramItems);
                _logger.LogInformation($"{execDesc}確認點，當前編號{currentNo}，更新筆數:{execResult}");
                if (execResult != 0)
                {
                    verifyUpdate = true;
                    result = currentNo + 1;
                }
                currentNo++;
            }
            _logger.LogInformation($"{execDesc}結束，{qyeryDate}的{queryType}類型編號為:{currentNo}");
            return result;
        }

        /// <summary>
        /// 建立訂單 v2.0
        /// By Leo
        /// 傳入選擇的商品後，成立訂單
        /// </summary>
        /// <param name="dbContext"></param>
        /// <param name="user"></param>
        /// <param name="cartId"></param>
        /// <param name="form"></param>
        /// <param name="orderStatus"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> CreateOrderNew(SimplDbContext dbContext, User user, long cartId, CreateOrderForm form, OrderStatus orderStatus = OrderStatus.New)
        {
            string execDesc = "產生新訂單";
            _logger.LogInformation($"{execDesc}開始，user:{user.Id}, cartId:{cartId}, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, orderStatus:{JsonConvert.SerializeObject(orderStatus, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            #region 取得購物車內選擇的商品
            var cart = _cartRepository
                .Query()
                .Include(c => c.Items).ThenInclude(x => x.Product)
                .Include(c => c.Customer)
                .Include(c => c.CreatedBy)
                .Where(x => x.Id == cartId).FirstOrDefault();

            if (cart == null)
            {
                _logger.LogWarning($"{execDesc}結束，查無對應購物車編號資料");
                return new Dictionary<string, object>
                {
                    { "returnCode", -1 },
                    { "message", "查無對應購物車編號資料。" }
                };
            }

            List<CartItem> cartItemList = new(cart.Items);
            if (!cartItemList.Any())
            {
                _logger.LogWarning($"{execDesc}結束，購物車沒有商品");
                return new Dictionary<string, object>
                {
                    { "returnCode", -1 },
                    { "message", "購物車沒有商品。" }
                };
            }
            else
            {
                //判斷選擇的商品是否有在購物車裡面
                foreach (var selectedProduct in form.SelectedProducts)
                {
                    if (!cartItemList.Any(item => item.ProductId == selectedProduct.ProductId))
                    {
                        _logger.LogWarning($"{execDesc}結束，選擇的商品不在購物車中");
                        return new Dictionary<string, object>
                        {
                            { "returnCode", -1 },
                            { "message", "選擇的商品不在購物車中。" }
                        };
                    }
                }

                //篩選購物車的商品為我選擇的商品
                cartItemList = cartItemList.Where(item =>
                    form.SelectedProducts.Any(selectedProduct => selectedProduct.ProductId == item.ProductId))
                    .ToList();
                _logger.LogWarning($"{execDesc}確認點，選擇的商品");
            }
            #endregion

            #region checkingDiscountResult暫不使用
            //var checkingDiscountResult = await CheckForDiscountIfAny(cart);
            //if (!checkingDiscountResult.Succeeded)
            //{
            //    _logger.LogWarning($"{execDesc}結束，{checkingDiscountResult.ErrorMessage}");
            //    return new Dictionary<string, object>
            //    {
            //        { "returnCode", -2 },
            //        { "message", checkingDiscountResult.ErrorMessage }
            //    };
            //}
            #endregion

            #region 檢查購物車類型
            int orderType = cart.OrderType;
            if (orderType != (int)OrderType.General && orderType != (int)OrderType.Measure && orderType != (int)OrderType.PreOrder
                && orderType != (int)OrderType.NonMilitaryGeneral && orderType != (int)OrderType.NonMilitaryMeasure && orderType != (int)OrderType.NonMilitaryPreOrder)
            {
                _logger.LogWarning($"{execDesc}結束，購物車類型錯誤");
                return new Dictionary<string, object>
                {
                    { "returnCode", -3 },
                    { "message", "購物車類型錯誤。" }
                };
            }
            #endregion

            #region 宣告參數
            long userId = user.Id;
            int currentMilitaryPointVersion = user.MilitaryPointVersion;
            DateTime orderTime = DateTime.Now;
            DateTime orderDate = orderTime.Date;
            DateTimeOffset offsetNow = DateTimeOffset.Now;
            var memberTypeDict = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE)
                .ToDictionary(
                    x => int.TryParse(x.Value, out int type) ? type : 0,
                    x => x.Name
                );
            string memberTypeName = memberTypeDict.ContainsKey(user.MemberType.HasValue ? user.MemberType.Value : 0) ? memberTypeDict[user.MemberType.Value] : "";
            //訂單類型
            bool isMilitaryOrder = orderType == (int)OrderType.General || orderType == (int)OrderType.Measure || orderType == (int)OrderType.PreOrder;
            bool isGeneralOrder = orderType == (int)OrderType.General || orderType == (int)OrderType.NonMilitaryGeneral;
            bool isMeasureOrder = orderType == (int)OrderType.Measure || orderType == (int)OrderType.NonMilitaryMeasure;
            bool isPreOrder = orderType == (int)OrderType.PreOrder || orderType == (int)OrderType.NonMilitaryPreOrder;

            int? pcRSId = default;
            bool? isCurrentSize = default;
            bool? isMeasured = default;
            bool isMeasureInStore = default;
            bool isOccupyReservation = default;
            bool isReservation = default;
            string measurementsData = null;
            DateTime? reservationTime = default;
            UserClothingSize userClothingSize = null;
            ReservationSetting reservationSetting = null;
            PhysicalChannel.Models.PhysicalChannel physicalChannel = null;
            #endregion

            if (isMeasureOrder) // 量製商品 排除名條
            {
                #region 量製商品訂單
                isCurrentSize = form.IsCurrentSize;
                if (isCurrentSize.HasValue && isCurrentSize.Value)
                {
                    _logger.LogInformation("使用現有身型資料");
                    isReservation = false;
                    //取得目前記錄的身形資料
                    userClothingSize = await _userClothingSizeRepository.Query().Where(x => x.UserId == user.Id).FirstOrDefaultAsync();
                    if (userClothingSize != null)
                    {
                        measurementsData = JsonConvert.SerializeObject(new UserClothingSizeForm
                        {
                            Height = userClothingSize.Height,
                            Weight = userClothingSize.Weight,
                            Head = userClothingSize.Head,
                            Neck = userClothingSize.Neck,
                            Sleeve = userClothingSize.Sleeve,
                            Waist = userClothingSize.Waist,
                            Hip = userClothingSize.Hip,
                            Thigh = userClothingSize.Thigh,
                            Inseam = userClothingSize.Inseam,
                            Shoe = userClothingSize.Shoe,
                            latestUpdateOn = userClothingSize.LatestUpdateOn
                        }, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    }
                }
                else
                {
                    _logger.LogInformation("去門市量身");
                    isReservation = true;
                    isMeasureInStore = true;
                    isMeasured = false;
                    //取得門市的量身時段
                    if (form.PC_RSId != null)
                    {
                        pcRSId = form.PC_RSId;
                        reservationSetting = await _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == pcRSId).FirstOrDefaultAsync();
                        if (reservationSetting != null)
                        {
                            //預佔的門市預約數量
                            ++reservationSetting.ReservationQty;
                            await _physicalChannelReservationSettingRepository.SaveChangesAsync();
                            isOccupyReservation = true;

                            reservationTime = reservationSetting.StartTime;
                            physicalChannel = await _physicalChannelRepository.Query().Where(x => x.Id == reservationSetting.PC_Id).FirstOrDefaultAsync();
                        }
                    }
                    else
                    {
                        //前端沒有給PC_RSId
                        isCurrentSize = false;
                        reservationTime = form.SelectDateROC.Value.AddYears(1911);
                        physicalChannel = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();
                    }
                }
                #endregion
            }

            #region 宣告參數
            bool isUsedMilitaryPointsStatus = default;
            bool isUsedBonusStatus = default;
            List<OrderProductDetail> opdInsertList = new();
            List<OrderDiscountDetail> oddTempList = new();//訂單折扣明細暫存List(紅利)
            List<OrderDiscountDetail> oddVoucherList = new();//訂單折扣明細暫存List(購物金)
            List<OrderDiscountDetail> oddInsertList = new();//訂單折扣明細List(紅利)
            List<OrderDiscountDetail> oddVoucherInsertList = new();//訂單折扣明細List(購物金)
            List<OrderPurchaseQuantity> opqInsertList = new();
            List<OrderPurchaseQuantity> opqUpdateList = new();
            List<OrderEcUpdateForm> orderEcUpdateList = new(); //EC庫存更新列表

            bool checkFailed = default;
            List<CartItem> abnormalTypeList = new();
            List<CartItem> abnormalPricingList = new();
            List<CartItem> noPermissionList = new();
            List<CartItem> invalidList = new();
            List<CartItem> outOfStockList = new();
            int sortNo = 1;
            int availableMilitaryPoints = (user.AvailableMilitaryPoints ?? default);
            int availableBonus = (user.AvailableBonus ?? default); //User的紅利點數
            int availableVoucher = (user.AvailableVoucher ?? default); //User的購物金
            int bonusDiscountAmount = Int32.Parse(_systemValueRepository.Query().Where(x => x.Type == SimplConstants.BONUS_SYSTEM_TYPE).Select(x => x.Value).FirstOrDefault()); //紅利點數折抵金額
            Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict = new();
            Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict = new();

            decimal cartTotal = cartItemList.Sum(x => ((_externalApiService.GetActualPrice(x.Product) ?? default) * x.Quantity)); //購物車商品總金額
            decimal tempTotal = cartTotal; //計算用總金額

            var systemValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canUseMilitaryPointMemberList = systemValue != null
                ? systemValue.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();
            #endregion

            #region 檢查購物車商品
            foreach (CartItem o in cartItemList)
            {
                Product p = o.Product;

                #region 無效商品
                if (p == null || p.IsDeleted || !p.IsPublished || !p.IsAllowToOrder)
                {
                    invalidList.Add(o);
                    if (!checkFailed) { checkFailed = true; }
                    continue;
                }
                #endregion

                #region 價格異常商品
                decimal? actualPrice = _externalApiService.GetActualPrice(p);
                if (!actualPrice.HasValue)
                {
                    abnormalPricingList.Add(o);
                    if (!checkFailed) { checkFailed = true; }
                    continue;
                }
                #endregion

                long productId = o.ProductId;
                string productSn = p.SN;
                int orderQtx = o.Quantity;

                //取得主商品選項組合
                List<ProductAttributeValue> entityPavList = await _externalApiService.GetParentProductOptionCombinationListAsync(p);
                bool isMilitaryRestricted = entityPavList.Where(x => "MilitaryRestricted" == x.Attribute.AttributeNo).Any();
                bool isMeasurements = entityPavList.Where(x => "Measurements" == x.Attribute.AttributeNo).Any();

                #region 類型異常商品
                if ((isMilitaryOrder && !isMilitaryRestricted) || (!isMilitaryOrder && isMilitaryRestricted))
                {
                    abnormalTypeList.Add(o);
                    if (!checkFailed) { checkFailed = true; }
                    continue;
                }

                if (((isGeneralOrder || isPreOrder) && isMeasurements) || (isMeasureOrder && !isMeasurements))
                {
                    abnormalTypeList.Add(o);
                    if (!checkFailed) { checkFailed = true; }
                    continue;
                }
                #endregion

                #region 不能購買的軍品：OrderType(1,2,3)
                if (isMilitaryOrder && !(await _externalApiService.IsOrderPermittedAsync(user, p)))
                {
                    noPermissionList.Add(o);
                    if (!checkFailed) { checkFailed = true; }
                    continue;
                }
                #endregion

                #region 缺貨商品：OrderType(1,4)
                if (isGeneralOrder)
                {
                    int saleableQuantity = (_eCSaleableQuantityRepository.Query().Where(x => x.ProductId == productId).FirstOrDefault()?.SaleableQuantity ?? default);
                    if ((saleableQuantity < 1) || (saleableQuantity < orderQtx))
                    {
                        outOfStockList.Add(o);
                        if (!checkFailed) { checkFailed = true; }
                        continue;
                    }
                }
                #endregion

                //檢查失敗就中斷處理其餘商品
                if (checkFailed) { continue; }

                #region 目標商品
                //紀錄庫存更新
                orderEcUpdateList.Add(new OrderEcUpdateForm
                {
                    ProductId = productId,
                    SaleableQuantity = orderQtx
                });

                //是否符合公費折抵：OrderType(1,2,3)，MemberType(1)，AttributeNo(MilitaryRestricted,MaleRestricted,FemaleRestricted)
                bool isMilitaryPointRedeemPermitted = (isMilitaryOrder && await _externalApiService.IsMilitaryPointRedeemPermittedAsync(user, p, canUseMilitaryPointMemberList));
                if (isMilitaryPointRedeemPermitted)
                {
                    _externalApiService.GetProductMilitaryPointPurchaseQuantity(orderTime, userId, productId, productSn, ref productIdDict, ref productSnDict, ref opqInsertList, ref opqUpdateList);
                }

                decimal productPrice = actualPrice.Value; //商品價格
                for (int i = 0; i < orderQtx; ++i)
                {
                    decimal payment = productPrice;
                    decimal militaryPoints = default;
                    decimal bonus = default; //商品所使用的紅利點數
                    if (isMilitaryPointRedeemPermitted)
                    {
                        //軍品
                        _externalApiService.UpdateProductMilitaryPointPurchaseQuantity(productId, productSn, productPrice, ref isUsedMilitaryPointsStatus, ref militaryPoints, ref payment, ref availableMilitaryPoints, ref productIdDict, ref productSnDict);
                    }

                    if (!isMilitaryOrder && !isMeasureInStore)
                    {
                        //非軍品 紅利點數計算
                        var productBonus = await _productBonusRepository.Query().Where(x => x.BonusType == p.BonusType).FirstOrDefaultAsync();
                        int bonusSalePrice = 0;
                        if (productBonus != null)
                        {
                            bonusSalePrice = (int)Math.Round(productPrice * (productBonus.DiscountPercentage / 100), MidpointRounding.AwayFromZero);
                        }
                        _externalApiService.UpdateProductBonus(productId, productPrice, bonusSalePrice, bonusDiscountAmount, ref isUsedBonusStatus, ref bonus, ref payment, ref availableBonus, ref tempTotal);

                        oddTempList.Add(new OrderDiscountDetail
                        {
                            DiscountType = DiscountType.DISCOUNTTYPE_BONUS, //折扣類別為1.紅利點數 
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
                            _externalApiService.UpdateProductVoucher(productPrice, remainPrice, ref voucher, ref payment, ref availableVoucher, ref tempTotal);

                            oddVoucherList.Add(new OrderDiscountDetail
                            {
                                DiscountType = DiscountType.DISCOUNTTYPE_VOUCHER, //折扣類別為2.購物金 
                                ProductId = productId,
                                BarCode = p.BarCode,
                                Bonus = 0,
                                DiscountPrice = voucher,
                            });
                        }
                    }

                    opdInsertList.Add(new OrderProductDetail
                    {
                        DetailSortNo = sortNo,
                        ProductId = productId,
                        ProductName = p.Name,
                        ProductBarCode = p.BarCode,
                        MeasurementsNote = string.Empty,
                        SalePrice = productPrice,
                        SaleQuantity = 1,
                        DetailTotalPrice = productPrice,
                        DetailTotalPayment = payment,
                        DetailTotalMilitaryPoints = militaryPoints, //使用的核發點數
                    });
                }
                ++sortNo;
                #endregion
            }
            #endregion

            #region 購物車商品檢查有問題的處理
            if (checkFailed)
            {
                if (isOccupyReservation)
                {
                    //釋放預佔的門市預約數量
                    --reservationSetting.ReservationQty;
                    await _physicalChannelReservationSettingRepository.SaveChangesAsync();
                }

                if (abnormalTypeList.Any())
                {
                    _logger.LogWarning($"{execDesc}結束，購物車類型與商品類型不符合");
                    return new Dictionary<string, object>
                    {
                        { "returnCode", -4 },
                        { "message", "購物車類型與商品類型不符合" }
                    };
                }

                if (abnormalPricingList.Any())
                {
                    _logger.LogWarning($"{execDesc}結束，價格異常");
                    return new Dictionary<string, object>
                    {
                        { "returnCode", -5 },
                        { "message", "價格異常，請聯繫系統管理員" }
                    };
                }

                List<string> messageList = new();

                if (noPermissionList.Any())
                {
                    Dictionary<int, string> allowedSaleType = _productAllowedSaleTypeRepository.Query().ToDictionary(x => x.AllowedSaleType, x => x.Name);

                    #region 限定購買對象商品
                    foreach (CartItem o in invalidList)
                    {
                        string allowedTypeName = allowedSaleType.ContainsKey((int)o.Product?.AllowedSaleType) ? allowedSaleType[(int)o.Product?.AllowedSaleType] : "";
                        messageList.Add($"由於商品[{o.Product?.Name}]為{allowedTypeName}，您的身份為{memberTypeName}，無法購買。");
                    }
                    #endregion

                    _logger.LogWarning($"{execDesc}結束，限定購買對象");
                    return new Dictionary<string, object>
                    {
                        { "returnCode", -6 },
                        { "message", string.Join("\n", messageList) }
                    };
                }

                #region 無效商品
                foreach (CartItem o in invalidList)
                {
                    messageList.Add("由於商品" + o.Product?.Name + "已下架或已無法訂購，此商品無法購買。");
                }
                #endregion

                #region 缺貨商品
                foreach (CartItem o in outOfStockList)
                {
                    Product p = o.Product;
                    if (p == null) { continue; }

                    long productId = o.ProductId;
                    int orderQtx = o.Quantity;
                    int saleableQtx = (_productService.GetProductInCartECSaleableQuantity(productId)?.SaleableQuantity ?? default);
                    if (saleableQtx < 0) { saleableQtx = 0; }
                    string prodName = p.Name;

                    #region 非預購
                    if (!p.IsPreOrder.HasValue || !p.IsPreOrder.Value)
                    {
                        messageList.Add("由於商品" + prodName + "庫存數量" + saleableQtx + "個少於您的購買數量" + orderQtx + "個，此商品無法購買。");
                        continue;
                    }
                    #endregion

                    #region 預購，缺貨轉預購
                    //取得商品屬性值
                    ProductOptionCombination entityPoc = await _productOptionCombinationRepository.Query().Where(x => x.ProductId == productId && x.IsDisplay == true).FirstOrDefaultAsync();
                    //判斷是否為軍品
                    bool isMilitaryProd = await _productAttributeValueRepository.Query()
                        .Include(x => x.Attribute)
                        .Where(x => x.ProductId == ((entityPoc == null) ? productId : entityPoc.ParentProductId))
                        .Where(x => "MilitaryRestricted" == x.Attribute.AttributeNo)
                        .AnyAsync();
                    //取得預購車，沒有就新增再重取
                    Cart cartPre = (isMilitaryProd ? await _cartApiService.GetActiveCartPre(userId) : await _cartApiService.GetActiveCartCommonPre(userId));
                    if (cartPre == null)
                    {
                        cartPre = new Cart
                        {
                            CustomerId = userId,
                            OrderType = (isMilitaryProd ? 3 : 6),
                            ShippingMethod = 1,
                            IsActive = true,
                            CreatedOn = offsetNow,
                            CreatedById = userId,
                            LatestUpdatedOn = offsetNow
                        };
                        _cartRepository.Add(cartPre);
                        await _cartRepository.SaveChangesAsync();

                        cartPre = (isMilitaryProd ? await _cartApiService.GetActiveCartPre(userId) : await _cartApiService.GetActiveCartCommonPre(userId));
                    }
                    //取得預購商品，沒有就新增，有就更新數量
                    int preOrderQuantity = (orderQtx - saleableQtx);
                    CartItem obj = cartPre.Items.FirstOrDefault(x => x.ProductId == productId);
                    if (obj == null)
                    {
                        obj = new CartItem
                        {
                            Cart = cartPre,
                            ProductId = productId,
                            Quantity = preOrderQuantity,
                            CreatedOn = offsetNow
                        };
                        _cartItemRepository.Add(obj);
                    }
                    else
                    {
                        obj.Quantity += preOrderQuantity;
                    }
                    messageList.Add("由於商品" + prodName + "庫存數量" + saleableQtx + "個少於您的購買數量" + orderQtx + "個，系統已將" + preOrderQuantity + "個轉入預購購物車。");
                    //調整購買數量，數量為零就刪除
                    if (saleableQtx > 0)
                    {
                        o.Quantity = saleableQtx;
                    }
                    else
                    {
                        _cartItemRepository.Remove(o);
                    }
                    await _cartItemRepository.SaveChangesAsync();
                    #endregion
                }
                #endregion

                _logger.LogWarning($"{execDesc}結束，購買數量超過庫存數量或商品已下架");
                return new Dictionary<string, object>
                {
                    { "returnCode", -7 },
                    { "message", string.Join("\n", messageList) }
                };
            }
            #endregion

            DateTime? preOrderShippingDate = default; //訂單預計出貨日期
            if (isPreOrder)
            {
                #region 預購商品訂單
                _logger.LogInformation("預購商品訂單");
                foreach (CartItem o in cartItemList)
                {
                    DateTime? tmpPreOrderShippingDate = o.Product.PreOrderShippingDate;
                    if (!preOrderShippingDate.HasValue)
                    {
                        preOrderShippingDate = tmpPreOrderShippingDate;
                        continue;
                    }

                    if (DateTime.Compare(preOrderShippingDate.Value, tmpPreOrderShippingDate.Value) < 0)
                    {
                        preOrderShippingDate = tmpPreOrderShippingDate;
                    }
                }
                #endregion
            }

            int paymentMethod = form.PaymentMethod;
            #region 計算各項總金額
            //decimal cartTotal = cartItemList.Sum(x => ((_externalApiService.GetActualPrice(x.Product) ?? default) * x.Quantity));
            decimal totalPayment = opdInsertList.Sum(x => x.DetailTotalPayment);
            decimal totalMilitaryPoints = opdInsertList.Sum(x => x.DetailTotalMilitaryPoints);
            int totalBonus = oddTempList.Sum(x => x.Bonus);
            decimal totalVoucher = oddVoucherList.Sum(x => x.DiscountPrice);
            decimal totalDiscountPrice = oddTempList.Sum(x => x.DiscountPrice) + totalVoucher;
            #endregion

            #region 運費計算
            //原始運費
            decimal shippingFeeOriginalPrice = default;
            if (isMilitaryOrder)
            {
                shippingFeeOriginalPrice = (_shippingFeeRepository.Query()
                    .Where(x => x.ShippingMethod == form.ShippingMethod && x.ShippingFeeArea == form.ShippingFeeArea && x.TotalProductAmountStart <= cartTotal && x.TotalProductAmountEnd >= cartTotal)
                    .FirstOrDefault()?.ShippingFeeOriginalPrice ?? default);
            }
            else
            {
                shippingFeeOriginalPrice = (_shippingFeeRepository.Query()
                    .Where(x => x.ShippingMethod == form.ShippingMethod && x.ShippingFeeArea == form.ShippingFeeArea && x.TotalProductAmountStart <= (cartTotal - totalDiscountPrice) && x.TotalProductAmountEnd >= (cartTotal - totalDiscountPrice))
                    .FirstOrDefault()?.ShippingFeeOriginalPrice ?? default);
            }

            //運費減免
            decimal shippingFeeDiscountPrice = default;
            //實際運費=原始運費-運費減免
            decimal shippingFee = (shippingFeeOriginalPrice - shippingFeeDiscountPrice);
            _logger.LogInformation($"{execDesc}確認點，訂單總金額:{cartTotal}，原始運費:{shippingFeeOriginalPrice}，運費減免:{shippingFeeDiscountPrice}，實際運費:{shippingFee}");
            #endregion

            //取得或建立訂單流水號
            int orderNumber = await UpdateOrderNumber(dbContext, SimplConstants.ORDER_NUMBER_ECORD, orderDate, await _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.ORDER_NUMBER_ECORD) && x.Date == orderDate).FirstOrDefaultAsync());
            string orderNo = string.Format("{0}{1}{2:00}{3:00}{4:0000}", user.IsVip ? SimplConstants.VIP_ORDER_NUMBER_ECORD : SimplConstants.ORDER_NUMBER_ECORD, (orderTime.Year - 1911), orderTime.Month, orderTime.Day, orderNumber);
            _logger.LogInformation($"{execDesc}確認點，訂單流水號:{orderNumber}");

            using var transactionOrder = _orderRepository.BeginTransaction();
            try
            {
                bool checkVersion = default;
                int? oriUserAvailableMilitaryPoints = default;
                int resultPoints = default;
                #region 建立訂單
                Order order = new Order
                {
                    TransactionType = 1,
                    CustomerId = cart.Customer.Id,
                    OrderType = orderType,
                    OrderSource = 1,
                    FirstOrderNo = orderNo,
                    OrderNo = orderNo,
                    IsUsedMilitaryPointsStatus = (isMeasureInStore ? false : isMilitaryOrder ? isUsedMilitaryPointsStatus : (isUsedBonusStatus || form.IsUsedVoucher)),
                    IsUsedVoucher = form.IsUsedVoucher,
                    TotalMilitaryPoints = totalMilitaryPoints,
                    TotalPayment = isMilitaryOrder ? totalPayment : cartTotal - totalDiscountPrice,
                    TotalProductAmount = isMilitaryOrder ? (totalMilitaryPoints + totalPayment) : cartTotal,
                    ShippingFeeOriginalPrice = shippingFeeOriginalPrice,
                    ShippingFeeDiscountPrice = shippingFeeDiscountPrice,
                    ShippingFee = shippingFee,
                    ShippingFeeAmount = shippingFee,
                    OrderTotal = (cartTotal + shippingFee),
                    InvoiceMobileCarrierNumber = form.InvoiceMobileCarrierNumber,
                    InvoiceDonate = form.InvoiceDonate,
                    InvoiceType = form.InvoiceType,
                    InvoiceTitle = form.InvoiceTitle,
                    InvoiceUniformNumbers = form.InvoiceUniformNumbers,
                    InvoiceAmount = isMilitaryOrder ? (totalPayment + shippingFee) : (cartTotal - totalDiscountPrice + shippingFee), //是否為軍品，計算方式不一樣
                    PaymentTime = (paymentMethod == 0 ? orderTime : null),
                    PaymentMethod = paymentMethod,
                    PaymentFeeAmount = form.PaymentFeeAmount,
                    OrderStatus = (int)(isReservation == true ? OrderStatusSale.PendingPayment : (paymentMethod == 0 ? OrderStatusSale.PaymentReceived : OrderStatusSale.PaymentFailed)),
                    OrderStatusOld = orderStatus,
                    OrderNote = cart.OrderNote,
                    IsMeasured = isMeasured,
                    IsCurrentSize = isCurrentSize,
                    MeasurementsDataConfirmTime = userClothingSize?.LatestUpdateOn,
                    MeasurementsData = measurementsData,
                    UpperMeasurementsData = userClothingSize?.UpperMeasurementsData,
                    LowerMeasurementsData = userClothingSize?.LowerMeasurementsData,
                    CoatMeasurementsData = userClothingSize?.CoatMeasurementsData,
                    OtherMeasurementsData = userClothingSize?.OtherMeasurementsData,
                    PC_RSId = pcRSId,
                    ReservationTime = reservationTime,
                    ShippingMethod = (physicalChannel != null ? 1 : form.ShippingMethod),
                    StoreNo = (physicalChannel != null ? physicalChannel.StoreNo : form.StoreNo),
                    MeasurementsStoreNo = physicalChannel?.StoreNo,
                    PreOrderShippingDate = preOrderShippingDate,
                    BuyerName = user.FullName,
                    BuyerEmail = user.Email,
                    BuyerMobile = user.PhoneNumber,
                    BuyerAddress = ((user.DefaultShippingAddress != null && user.DefaultShippingAddress.Address != null) ? (user.DefaultShippingAddress.Address.City + user.DefaultShippingAddress.Address.District + user.DefaultShippingAddress.Address.AddressLine1) : string.Empty),
                    ReceiverName = form.ContactName,
                    ReceiverMobile = form.Phone,
                    ReceiverAddress = (form.City + form.District + form.Address),
                    CreatedOn = offsetNow,
                    CreatedById = cart.CreatedById,
                    LatestUpdatedOn = offsetNow,
                    LatestUpdatedById = cart.CreatedById,
                    TotalDiscountPrice = totalDiscountPrice,
                    TotalBonus = (int)totalBonus,
                    TotalBonusDiscountPrice = (int)totalBonus,
                    OrderMeasrueType = form.IsMeasureType5 ? "5" : null,
                    TotalVoucherDiscountPrice = totalVoucher,
                    //CustomerOrderNote = form.CustomerOrderNote, //兵籍名條新增User填寫的欄位
                    //暫不使用的必填項目
                    DiscountAmount = 0,
                    SubTotal = 0,
                    SubTotalWithDiscount = 0,
                    ShippingAddressId = 0,
                    BillingAddressId = 0
                };
                _orderRepository.Add(order);
                _logger.LogInformation($"{execDesc}確認點，order:{JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                await _orderRepository.SaveChangesAsync();
                #endregion

                #region 建立訂單商品明細
                foreach (OrderProductDetail o in opdInsertList)
                {
                    o.OrderId = order.Id;
                    o.LogisticsStatusCode = order.OrderStatus;
                    //兵籍名條新增User填寫的欄位
                    o.MeasurementsNote = form.SelectedProducts.Where(x => x.ProductId == o.ProductId)
                        .Select(x => x.AdditionalInfo)
                        .FirstOrDefault();
                    o.OrderDetailNote = form.SelectedProducts.Where(x => x.ProductId == o.ProductId)
                        .Select(x => x.OrderDetailNote)
                        .FirstOrDefault();
                }
                _orderProductDetailRepository.AddRange(opdInsertList);
                await _orderProductDetailRepository.SaveChangesAsync();
                #endregion

                #region 建立訂單折扣明細(紅利)
                if (!isMilitaryOrder && order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value)
                {
                    for (int i = 0; i < oddTempList.Count; i++)
                    {
                        oddTempList[i].OrderId = order.Id;
                        oddTempList[i].OPDId = opdInsertList[i].Id;

                        if (oddTempList[i].Bonus != 0)
                        {
                            oddInsertList.Add(oddTempList[i]);
                        }
                    }
                    _orderDiscountDetailRepository.AddRange(oddInsertList);
                    _logger.LogInformation($"{execDesc}確認點，非軍品 訂單折扣明細(紅利)");
                    await _orderDiscountDetailRepository.SaveChangesAsync();
                }
                #endregion

                #region 建立訂單折扣明細(購物金)
                if (!isMilitaryOrder && order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value)
                {
                    for (int i = 0; i < oddVoucherList.Count; i++)
                    {
                        oddVoucherList[i].OrderId = order.Id;
                        oddVoucherList[i].OPDId = opdInsertList[i].Id;

                        if (oddVoucherList[i].DiscountPrice != 0)
                        {
                            oddVoucherInsertList.Add(oddVoucherList[i]);
                        }
                    }
                    _orderDiscountDetailRepository.AddRange(oddVoucherInsertList);
                    _logger.LogInformation($"{execDesc}確認點，非軍品 訂單折扣明細(購物金)");
                    await _orderDiscountDetailRepository.SaveChangesAsync();
                }
                #endregion

                while (!checkVersion)
                {
                    #region 更新使用者公費點數、新增公費點數異動紀錄、新增或更新年度點數購買紀錄：IsUsedMilitaryPointsStatus(true)
                    if (order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value && order.TotalMilitaryPoints > 0)
                    {
                        dbContext.Entry(user).State = EntityState.Detached;
                        user = dbContext.Users.Find(userId);
                        _logger.LogInformation($"Version:{user.MilitaryPointVersion}");

                        currentMilitaryPointVersion = user.MilitaryPointVersion;
                        oriUserAvailableMilitaryPoints = user.AvailableMilitaryPoints;

                        // 如果成功寫異動紀錄
                        resultPoints = ((oriUserAvailableMilitaryPoints ?? default) - (int)totalMilitaryPoints);
                        if (resultPoints < 0)
                        {
                            transactionOrder.Rollback();
                            _logger.LogInformation($"{execDesc}結束，訂單使用公費點數超過會員剩餘點數");
                            return new Dictionary<string, object>
                            {
                                { "returnCode", -8 },
                                { "message", "訂單使用公費點數超過會員剩餘點數" }
                            };
                        }

                        //更新使用者公費點數
                        _logger.LogInformation($"開始更新使用者公費點數，OrderNo: {order.OrderNo}，UserId: {userId}，更新前使用者公費點數: {oriUserAvailableMilitaryPoints}");
                        object[] paramItems = new object[]
                        {
                            new SqlParameter("@militaryPointVersion", currentMilitaryPointVersion),
                            new SqlParameter("@userId", userId),
                            new SqlParameter("@resultPoints", resultPoints),
                            new SqlParameter("@newMilitaryPointVersion", currentMilitaryPointVersion +1),
                            new SqlParameter("@now", offsetNow),
                            new SqlParameter("@originalPoints", oriUserAvailableMilitaryPoints)
                        };
                        int execResult = dbContext.Database.ExecuteSqlRaw(
                                "update Core_User set AvailableMilitaryPoints = @resultPoints,MilitaryPointVersion = @newMilitaryPointVersion, LatestUpdatedOn = @now where MilitaryPointVersion = @militaryPointVersion and id = @userId and AvailableMilitaryPoints =@originalPoints "
                                , paramItems);
                        _logger.LogInformation($"{execDesc}確認點，OrderNo: {order.OrderNo}，UserId: {userId}，使用者公費點數：{resultPoints}，當前交易版本{currentMilitaryPointVersion}，更新筆數:{execResult}");
                        if (execResult != 0)
                        {
                            checkVersion = true;
                            UserPointsSummary ups = _userPointsSummaryService.GetByValid(userId, orderTime);

                            #region 點數異動紀錄
                            _logger.LogInformation("開始建立公費點數異動紀錄");
                            //新增公費點數異動紀錄
                            _MilitaryPointsAdjustmentRecordRepository.Add(new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = userId.ToString(),
                                OrderNo = order.OrderNo,
                                PointsYear = orderTime.Year,
                                AdjustmentTime = orderTime,
                                AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                                AdjustmentMemo = SimplConstants.MP_TYPE_EC_ORDER_DESC,
                                OriginalPoints = oriUserAvailableMilitaryPoints,
                                AdjustmentPoints = (int)totalMilitaryPoints,
                                ResultPoints = resultPoints,
                                LatestUpdatedOn = orderTime,
                                LatestUpdatedById = userId,
                                UserPointsSummaryId = ups != null ? ups.Id : null
                            });
                            await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                            _logger.LogInformation("結束建立公費點數異動紀錄");
                            #endregion

                            #region 年度購買紀錄
                            _logger.LogInformation("開始建立或更新年度點數購買紀錄");
                            //新增年度點數購買紀錄
                            foreach (OrderPurchaseQuantity o in opqInsertList)
                            {
                                long productId = o.ProductId;
                                if (!productIdDict.ContainsKey(productId)) { continue; }

                                o.Quantity = productIdDict[productId].PurchaseQuantity;
                                _orderPurchaseQuantityRepository.Add(o);
                            }
                            //更新年度點數購買紀錄
                            foreach (OrderPurchaseQuantity o in opqUpdateList)
                            {
                                long productId = o.ProductId;
                                if (!productIdDict.ContainsKey(productId)) { continue; }

                                o.Quantity += productIdDict[productId].PurchaseQuantity;
                            }
                            await _orderPurchaseQuantityRepository.SaveChangesAsync();
                            _logger.LogInformation("結束建立或更新年度點數購買紀錄");
                            #endregion

                            #region 更新使用者點數摘要
                            if (ups != null)
                            {
                                while (!_userPointsSummaryService.CheckVersion(ups))
                                {
                                    ups = _userPointsSummaryService.GetById(ups.Id);
                                }
                                ups.RedeemedPoints -= (int)totalMilitaryPoints;
                                ups.AvailablePoints = resultPoints;
                                ups.LatestUpdatedOn = orderTime;
                                ups.LatestUpdatedById = userId;

                                order.UserPointsSummaryId = ups.Id;

                                await _userPointSummaryRepository.SaveChangesAsync();
                            }
                            #endregion
                        }
                        #endregion
                    }
                    else
                    {
                        checkVersion = true;
                    }
                }
                _logger.LogInformation("結束更新使用者公費點數");

                #region 建立紅利點數異動紀錄
                if (order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value && order.TotalBonus > 0)
                {
                    int? oriUserAvailableBonus = user.AvailableBonus;
                    int resultBonus = ((oriUserAvailableBonus ?? default) - (int)totalBonus);
                    if (resultBonus < 0)
                    {
                        transactionOrder.Rollback();
                        _logger.LogInformation($"{execDesc}結束，訂單使用紅利點數超過會員剩餘點數");
                        return new Dictionary<string, object>
                        {
                            { "returnCode", -8 },
                            { "message", "訂單使用紅利點數超過會員剩餘點數" }
                        };
                    }

                    //更新使用者公費點數
                    _logger.LogInformation("開始更新使用者紅利點數");
                    user.AvailableBonus = resultBonus;
                    await _userRepository.SaveChangesAsync();
                    _logger.LogInformation("結束更新使用者紅利點數");

                    _logger.LogInformation("開始建立紅利點數異動紀錄");
                    //新增紅利點數異動紀錄
                    _bonusAdjustmentRecordRepository.Add(new Bonus_AdjustmentRecord
                    {
                        UserId = userId,
                        OrderNo = order.OrderNo,
                        BonusYear = orderTime.Year,
                        AdjustmentTime = orderTime,
                        AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                        AdjustmentMemo = SimplConstants.MP_TYPE_EC_ORDER_DESC,
                        OriginalBonus = oriUserAvailableBonus,
                        AdjustmentBonus = (int)totalBonus,
                        ResultBonus = resultBonus,
                        LatestUpdatedOn = orderTime,
                        LatestUpdatedById = userId
                    });
                    await _bonusAdjustmentRecordRepository.SaveChangesAsync();
                    _logger.LogInformation("結束建立紅利點數異動紀錄");
                }
                #endregion

                #region 建立購物金紀錄
                if (order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value && order.IsUsedVoucher.HasValue && order.IsUsedVoucher.Value && order.TotalVoucherDiscountPrice > 0)
                {
                    int? oriUserAvailableVoucher = user.AvailableVoucher;
                    int resultVoucher = ((oriUserAvailableVoucher ?? default) - (int)totalVoucher);
                    if (resultVoucher < 0)
                    {
                        transactionOrder.Rollback();
                        _logger.LogInformation($"{execDesc}結束，訂單使用購物金超過會員剩餘購物金");
                        return new Dictionary<string, object>
                        {
                            { "returnCode", -8 },
                            { "message", "訂單使用購物金超過會員剩餘購物金" }
                        };
                    }

                    //更新使用者購物金
                    _logger.LogInformation("開始更新使用者購物金");
                    user.AvailableVoucher = resultVoucher;
                    await _userRepository.SaveChangesAsync();
                    _logger.LogInformation("結束更新使用者購物金");

                    _logger.LogInformation("開始建立購物金異動紀錄");
                    //新增公費點數異動紀錄
                    _voucherAdjustmentRecordRepository.Add(new Voucher_AdjustmentRecord
                    {
                        UserId = userId,
                        OrderNo = order.OrderNo,
                        AdjustmentTime = orderTime,
                        AdjustmentSource = SimplConstants.VOUCHER_TYPE_EC_ORDER,
                        AdjustmentMemo = SimplConstants.VOUCHER_TYPE_EC_ORDER_DESC,
                        OriginalVoucher = oriUserAvailableVoucher,
                        AdjustmentVoucher = (int)totalVoucher,
                        ResultVoucher = resultVoucher,
                        LatestUpdatedOn = orderTime,
                        LatestUpdatedById = userId
                    });
                    await _voucherAdjustmentRecordRepository.SaveChangesAsync();
                    _logger.LogInformation("結束建立紅利點數異動紀錄");
                }
                #endregion

                #region 建立會員套量身型資料：OrderType(2,5)，isCurrentSize(true)
                if (isMeasureOrder && !isMeasureInStore)
                {
                    _logger.LogInformation("開始建立會員套量身型資料");
                    foreach (UserExClothingSize o in _userExClothingSizeRepository.Query().Where(x => x.UserId == userId).ToList())
                    {
                        _ordersClothingSizeRepository.Add(new OrdersClothingSize
                        {
                            OrderId = order.Id,
                            MeasrueType = o.MeasrueType,
                            Name = o.Name,
                            Value = o.Value,
                            CreatedOn = orderTime,
                            LatestUpdatedOn = orderTime
                        });
                        await _ordersClothingSizeRepository.SaveChangesAsync();
                    }
                    _logger.LogInformation("結束建立會員套量身型資料");
                }
                #endregion

                #region 更新EC庫存：OrderType(1,4)
                if (isGeneralOrder)
                {
                    // 1130905 改成扣庫存
                    //if (orderTime > new DateTime(2024, 8, 30) && orderTime < new DateTime(2024, 9, 17)) 
                    //{
                    //    // 1130830-1130916 23:59,不更新庫存,1130917開始更新
                    //    _logger.LogInformation("不更新EC庫存");
                    //}
                    //else
                    //{
                        _logger.LogInformation("開始更新EC庫存");
                        int movmentNumber = await UpdateOrderNumber(dbContext, SimplConstants.MOVEMENT_NUMBER_ECECSQ, orderDate, await _orderNumberRepository.Query().Where(x => SimplConstants.MOVEMENT_NUMBER_ECECSQ == x.Type && x.Date == orderDate).FirstOrDefaultAsync());
                        EcSaleableQuantityMovment ecSaleableMovment = new EcSaleableQuantityMovment
                        {
                            ApiId = "CreateOrder",
                            OrderNo = order.OrderNo,
                            MovmentType = 0,
                            MovmentSource = 1,
                            MovmentNo = string.Format("{0}{1}{2:00}{3:00}{4:0000}", SimplConstants.MOVEMENT_NUMBER_ECECSQ, (orderTime.Year - 1911), orderTime.Month, orderTime.Day, movmentNumber),
                            MovmentReason = SaleableQuantityMovmentReason.CREATE_ORDER,
                            MovmentTime = orderTime
                        };
                        _ecSaleableQuantityMovmentRepository.Add(ecSaleableMovment);
                        await _ecSaleableQuantityMovmentRepository.SaveChangesAsync();

                        Dictionary<long, Dictionary<string, int>> movementMap = new();
                        foreach (OrderEcUpdateForm o in orderEcUpdateList)
                        {
                            long productId = o.ProductId;
                            int saleableQtx = o.SaleableQuantity;

                            ECSaleableQuantity entityECsq = await _eCSaleableQuantityRepository.Query().Where(x => x.ProductId == productId).FirstOrDefaultAsync();
                            if (entityECsq == null) { continue; }

                            int ecSaleableQtx = entityECsq.SaleableQuantity;
                            entityECsq.SaleableQuantity -= saleableQtx;
                            await _eCSaleableQuantityRepository.SaveChangesAsync();

                            EcSaleableQuantityMovment entityECsqm = await _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == ecSaleableMovment.MovmentNo).FirstOrDefaultAsync();
                            if (entityECsqm == null) { continue; }

                            _ecSaleableQuantityMovmentDetailRepository.Add(new EcSaleableQuantityMovmentDetail
                            {
                                ProductId = productId,
                                BarCode = _productRepository.Query().Where(x => x.Id == productId).FirstOrDefault()?.BarCode,
                                MovmentId = entityECsqm.Id,
                                OriginalQuantity = ecSaleableQtx,
                                MovmentQuantity = saleableQtx,
                                ResultQuantity = entityECsq.SaleableQuantity
                            });
                            if (entityECsq.SaleableQuantity == 0)
                            {
                                var checkPreOrderShippingDate = _productRepository.Query().Where(x => x.Id == o.ProductId).FirstOrDefault();
                                if (checkPreOrderShippingDate.PreOrderShippingDate < DateTime.Now && checkPreOrderShippingDate.IsPreOrder.HasValue && checkPreOrderShippingDate.IsPreOrder.Value)
                                {
                                    var updateresult = await _cartApiService.UpdateProductPreOrderShippingDate(checkPreOrderShippingDate);
                                    _logger.LogInformation($"更新商品預計出貨日期：{(updateresult ? "成功" : "失敗")}");

                                }
                            }

                            await _ecSaleableQuantityMovmentDetailRepository.SaveChangesAsync();
                        }
                        _logger.LogInformation("結束更新EC庫存");
                    }
                    
                //}
                #endregion

                #region 更新購物車
                _logger.LogInformation("開始更新購物車");
                foreach (CartItem o in cartItemList)
                {
                    _cartItemRepository.Remove(o);
                }
                await _cartItemRepository.SaveChangesAsync();

                //刪除本次購買的商品後，檢查購物車是否需要刪除重建
                List<CartItem> queryCarItemList = _cartItemRepository.Query().Where(x => x.CartId == cart.Id).ToList();
                if (queryCarItemList.Count <= 0)
                {
                    cart.IsActive = false;
                    _cartRepository.Remove(cart);

                    _cartRepository.Add(new Cart
                    {
                        CustomerId = userId,
                        OrderType = orderType,
                        IsActive = true,
                        ShippingMethod = 1,
                        CreatedOn = offsetNow,
                        CreatedById = userId,
                        LatestUpdatedOn = offsetNow
                    });
                }

                await _cartRepository.SaveChangesAsync();
                _logger.LogInformation("結束更新購物車");
                #endregion

                #region 建立物流明細、通知ERP
                _logger.LogInformation("開始建立物流明細");
                EcSaleOrderRequest ecSaleOrderRequest;
                if (paymentMethod == 0)
                {
                    //101
                    _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                    {
                        OrderId = order.Id,
                        LogisticsStatusCode = (int)OrderStatusSale.PendingPayment,
                        LogisticsTime = orderTime
                    });
                    //110
                    _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                    {
                        OrderId = order.Id,
                        LogisticsStatusCode = (int)OrderStatusSale.PaymentReceived,
                        LogisticsTime = orderTime
                    });
                    _orderLogisticsDetailRepository.SaveChanges();
                    //Api16
                    ecSaleOrderRequest = _externalApiService.EcSaleOrder(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, order);

                }
                else
                {
                    //101
                    _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                    {
                        OrderId = order.Id,
                        LogisticsStatusCode = (int)OrderStatusSale.PendingPayment,
                        LogisticsTime = orderTime
                    });
                    if (!isReservation)
                    {
                        //102
                        _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                        {
                            OrderId = order.Id,
                            LogisticsStatusCode = (int)OrderStatusSale.PaymentFailed,
                            LogisticsTime = orderTime
                        });

                    }
                    _orderLogisticsDetailRepository.SaveChanges();
                    //Api16
                    ecSaleOrderRequest = _externalApiService.EcSaleOrder(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, order);
                    
                }
                _logger.LogInformation("結束建立物流明細");
                #endregion

                await _mediator.Publish(new AfterOrderCreated(order));

                #region 傳送通知訊息
                OrderNoticeForm onForm = new OrderNoticeForm
                {
                    UserId = userId,
                    OrderNo = order.OrderNo,
                    IsEmail = true,
                    IsPush = true,
                    IsRightNow = true,
                    IsSms = true,
                    ScheduledDate = orderTime
                };
                bool sendSuccess;
                if (isMeasureInStore)
                {
                    onForm.Class = 1;
                    sendSuccess = await _orderNoticeService.MeasureOrderNotice(onForm);
                }
                else
                {
                    onForm.Class = 3;
                    sendSuccess = await _orderNoticeService.OrderNotice(onForm);
                }
                _logger.LogInformation($"寄送訊息{(sendSuccess ? "成功" : "失敗")}");
                #endregion

                transactionOrder.Commit();
                _logger.LogInformation($"訂單{order.OrderNo ?? ""}建立完成");

                _logger.LogInformation($"訂單{order.OrderNo ?? ""}通知ERP");
                _ecSaleOrderService.GetAPI16(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, ecSaleOrderRequest);
                if (paymentMethod == 0)
                {
                    _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, new EcSaleOrderPaymentRequest
                    {
                        EcOrderNo = order.OrderNo,
                        OrderPaymentTime = orderTime,
                        MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime,
                        MeasurementsData = order.MeasurementsData
                    });
                }
                   
                return new Dictionary<string, object>
                {
                    { "returnCode", 0 },
                    { "message", "建立訂單成功。" },
                    { "order", order }
                };
            }
            catch (Exception ex)
            {
                transactionOrder.Rollback();
                if (isOccupyReservation)
                {
                    //釋放預佔的門市預約數量
                    --reservationSetting.ReservationQty;
                    await _physicalChannelReservationSettingRepository.SaveChangesAsync();
                }
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return new Dictionary<string, object>
                {
                    { "returnCode", -9 },
                    { "message", "建立訂單發生錯誤。" }
                };
            }
        }
        public void CancelOrderOld(Order order)
        {
            order.OrderStatusOld = OrderStatus.Canceled;
            order.LatestUpdatedOn = DateTimeOffset.Now;

            var orderItems = _orderItemRepository.Query().Include(x => x.Product).Where(x => x.Order.Id == order.Id);
            foreach (var item in orderItems)
            {
                if (item.Product.StockTrackingIsEnabled)
                {
                    item.Product.StockQuantity = item.Product.StockQuantity + item.Quantity;
                }
            }
        }

        public async Task<bool> CancelOrder(SimplDbContext dbContext, Order order, string reason)
        {
            bool success = false;
            _logger.LogInformation($"CancelOrder 開始，order: {JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, reason:{reason}");
            DateTime now = DateTime.Now;
            DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
            int originalOrderStatus = order.OrderStatus;
            if (order != null && order.CanCancel())
            {
                #region 訂單狀態
                _logger.LogInformation("訂單狀態變更");
                order.OrderStatus = (int)OrderStatusSale.Canceled;
                order.CancelTime = now;
                order.CancelReason = reason;
                _orderRepository.SaveChanges();
                #endregion

                #region 訂單明細狀態變更
                _logger.LogInformation("訂單明細狀態變更");
                var movementMap = new Dictionary<long, Dictionary<string, object>>();
                List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                foreach (OrderProductDetail detail in detailList)
                {
                    detail.LogisticsStatusCode = (int)OrderStatusSale.Canceled;

                    #region 一般訂單(OrderType：1, 4)
                    if (originalOrderStatus < (int)OrderStatusSale.PaymentReceived && order.OrderType == (int)OrderType.General || order.OrderType == (int)OrderType.NonMilitaryGeneral)
                    {
                        ECSaleableQuantity ec = _eCSaleableQuantityRepository.Query().Where(x => x.ProductId == detail.ProductId).FirstOrDefault();

                        var calMap = new Dictionary<string, object>();
                        calMap.Add("original", ec.SaleableQuantity);
                        calMap.Add("barCode", ec.BarCode);

                        ec.SaleableQuantity++;
                        _eCSaleableQuantityRepository.SaveChanges();

                        //movement 庫存異動數量、result 異動後數量
                        if (movementMap.ContainsKey(detail.ProductId))
                        {
                            movementMap[detail.ProductId]["movement"] = (int)movementMap[detail.ProductId]["movement"] + 1;
                            movementMap[detail.ProductId]["result"] = (int)movementMap[detail.ProductId]["result"] + 1;
                        }
                        else
                        {
                            calMap.Add("movement", 1);
                            calMap.Add("result", ec.SaleableQuantity);
                            movementMap.Add(detail.ProductId, calMap);
                        }
                    }
                    #endregion

                    #region 預購訂單(OrderType：3, 6)
                    /*if (order.OrderType == (int)OrderType.PreOrder || order.OrderType == (int)OrderType.NonMilitaryPreOrder)
                    {
                        EcPreOrderQuantity epoq = _ecPreOrderQuantityRepository
                            .Query()
                            .Where(x => x.ProductId == detail.ProductId
                                && x.PreOrderShippingDate == detail.PreOrderShippingDate
                                && (x.IsFinal == EcPreOrderIsFinalStatus.NOT_FINAL || x.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL))
                            .FirstOrDefault();

                        var calMap = new Dictionary<string, object>
                        {
                            { "original", epoq.PreOrderQuantity },
                            { "barCode", epoq.BarCode },
                            { "productId", epoq.ProductId }
                        };

                        epoq.PreOrderQuantity++;
                        epoq.LatestUpdatedOn = now;
                        _ecPreOrderQuantityRepository.SaveChanges();

                        //movement 庫存異動數量、result 異動後數量
                        if (movementMap.ContainsKey(epoq.Id))
                        {
                            movementMap[epoq.Id]["movement"] = (int)movementMap[epoq.Id]["movement"] + 1;
                            movementMap[epoq.Id]["result"] = (int)movementMap[epoq.Id]["result"] + 1;
                        }
                        else
                        {
                            calMap.Add("movement", 1);
                            calMap.Add("result", epoq.PreOrderQuantity);
                            movementMap.Add(epoq.Id, calMap);
                        }
                    }*/
                    #endregion
                }
                _orderProductDetailRepository.SaveChanges();
                #endregion

                #region EC庫存異動紀錄 (取消訂單皆不異動)
                //if (originalOrderStatus < (int)OrderStatusSale.PaymentReceived && (order.OrderType == (int)OrderType.General || order.OrderType == (int)OrderType.NonMilitaryGeneral))
                //{
                //    _logger.LogInformation($"更新EC庫存");
                //    var movmentNumber = _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.MOVEMENT_NUMBER_ECECSQ) && x.Date == today).FirstOrDefault();
                //    int movmentNo = await UpdateOrderNumber(dbContext, SimplConstants.MOVEMENT_NUMBER_ECECSQ, today, movmentNumber);

                //    EcSaleableQuantityMovment ecSaleableMovment = new EcSaleableQuantityMovment
                //    {
                //        MovmentSource = 1,
                //        MovmentNo = SimplConstants.MOVEMENT_NUMBER_ECECSQ + (now.Year - 1911) + string.Format("{0:00}", now.Month) + string.Format("{0:00}", now.Day) + string.Format("{0:0000}", movmentNo),
                //        MovmentType = 0,
                //        MovmentReason = SaleableQuantityMovmentReason.CANCEL_ORDER,
                //        ApiId = "CancelOrder",
                //        MovmentTime = now,
                //        OrderNo = order.OrderNo
                //    };

                //    _ecSaleableQuantityMovmentRepository.Add(ecSaleableMovment);
                //    _ecSaleableQuantityMovmentRepository.SaveChanges();

                //    List<EcSaleableQuantityMovmentDetail> ecSaleableMovmentDetailList = new List<EcSaleableQuantityMovmentDetail>();
                //    foreach (var item in movementMap)
                //    {
                //        EcSaleableQuantityMovmentDetail ecSaleableMovmentDetail = new EcSaleableQuantityMovmentDetail
                //        {
                //            MovmentId = ecSaleableMovment.Id,
                //            ProductId = item.Key,
                //            BarCode = item.Value["barCode"].ToString(),
                //            QuantityAdjustment = true,
                //            MovmentQuantity = (int)item.Value["movement"],
                //            OriginalQuantity = (int)item.Value["original"],
                //            ResultQuantity = (int)item.Value["result"]
                //        };
                //        ecSaleableMovmentDetailList.Add(ecSaleableMovmentDetail);
                //    }
                //    _ecSaleableQuantityMovmentDetailRepository.AddRange(ecSaleableMovmentDetailList);
                //    _ecSaleableQuantityMovmentDetailRepository.SaveChanges();
                //}
                #endregion

                #region 預購庫存異動紀錄
                /*if (order.OrderType == (int)OrderType.PreOrder || order.OrderType == (int)OrderType.NonMilitaryPreOrder)
                {
                    _logger.LogInformation($"更新預購庫存");
                    var preMovmentNumber = _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.PRE_ORDER_ECPQ) && x.Date == today).FirstOrDefault();
                    int preMovmentNo = await UpdateOrderNumber(dbContext, SimplConstants.PRE_ORDER_ECPQ, today, preMovmentNumber);

                    EcPreOrderQuantityMovment ecPreOrderQuantityMovment = new EcPreOrderQuantityMovment()
                    {
                        MovmentSource = 1,
                        MovmentNo = SimplConstants.MOVEMENT_NUMBER_ECECSQ + (now.Year - 1911) + string.Format("{0:00}", now.Month) + string.Format("{0:00}", now.Day) + string.Format("{0:0000}", preMovmentNo),
                        MovmentReason = SaleableQuantityMovmentReason.CANCEL_ORDER,
                        MovmentTime = now,
                        OrderNo = order.OrderNo
                    };

                    _ecPreOrderQuantityMovmentRepository.Add(ecPreOrderQuantityMovment);
                    _ecPreOrderQuantityMovmentRepository.SaveChanges();

                    List<EcPreOrderQuantityMovmentDetail> epoqMovmentDetailList = new List<EcPreOrderQuantityMovmentDetail>();
                    foreach (var item in movementMap)
                    {
                        EcPreOrderQuantityMovmentDetail ecPreOrderQuantityMovmentDetail = new EcPreOrderQuantityMovmentDetail
                        {
                            EcPreOrderQuantityMovmentId = ecPreOrderQuantityMovment.Id,
                            EPOQ_Id = item.Key,
                            ProductId = (long)item.Value["productId"],
                            BarCode = item.Value["barCode"].ToString(),
                            QuantityAdjustment = true,
                            MovmentQuantity = (int)item.Value["movement"],
                            OriginalQuantity = (int)item.Value["original"],
                            ResultQuantity = (int)item.Value["result"]
                        };
                        epoqMovmentDetailList.Add(ecPreOrderQuantityMovmentDetail);
                    }
                    _ecPreOrderQuantityMovmentDetailRepository.AddRange(epoqMovmentDetailList);
                    _ecPreOrderQuantityMovmentDetailRepository.SaveChanges();
                }*/
                #endregion

                #region 限購數量
                foreach (OrderProductDetail detail in detailList)
                {
                    if (detail.DetailTotalMilitaryPoints != 0)
                    {
                        var opq = _orderPurchaseQuantityRepository.Query()
                            .Where(x => x.ProductId == detail.ProductId && x.UserId == order.CustomerId && x.PurchaseYear == order.CreatedOn.Year)
                            .FirstOrDefault();
                        if (opq != null)
                        {
                            opq.Quantity--;
                            if (opq.Quantity < 0)
                            {
                                opq.Quantity = 0;
                                _orderPurchaseQuantityRepository.SaveChanges();
                            }
                        }
                    }
                }
                #endregion

                #region 訂單物流明細
                var orderLogisticsDetail = new OrderLogisticsDetail();
                orderLogisticsDetail.OrderId = order.Id;
                orderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusSale.Canceled;
                orderLogisticsDetail.LogisticsTime = DateTime.Now;
                _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                _orderLogisticsDetailRepository.SaveChanges();
                #endregion

                success = true;
            }

            _logger.LogInformation("CancelOrder 結束");
            return success;
        }

        //量身訂單 門市量完身後 結帳更新訂單
        public async Task<bool> UpdateOrder(SimplDbContext dbContext, User user, Order order, OrderUpdateForm form)
        {
            string execDesc = "更新訂單";
            _logger.LogInformation($"{execDesc}開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            if (order == null)
            {
                _logger.LogInformation($"{execDesc}結束，沒有訂單資料");
                return default;
            }

            using var transactionOrder = _orderRepository.BeginTransaction();
            try
            {
                long userId = user.Id;
                DateTime orderTime = DateTime.Now;

                bool isMilitaryOrder = order.OrderType == (int)OrderType.General || order.OrderType == (int)OrderType.Measure || order.OrderType == (int)OrderType.PreOrder;
                bool isUsedMilitaryPointsStatus = default;
                bool isUsedBonusStatus = default;
                List<OrderPurchaseQuantity> opqInsertList = new();
                List<OrderPurchaseQuantity> opqUpdateList = new();

                bool checkVersion = default;
                bool checkFailed = default;
                int availableMilitaryPoints = (user.AvailableMilitaryPoints ?? default);
                int availableBonus = (user.AvailableBonus ?? default);
                int availableVoucher = (user.AvailableVoucher ?? default);
                int bonusDiscountAmount = Int32.Parse(_systemValueRepository.Query().Where(x => x.Type == SimplConstants.BONUS_SYSTEM_TYPE).Select(x => x.Value).FirstOrDefault()); //紅利點數折抵金額
                Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict = new();
                Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict = new();
                int currentMilitaryPointVersion = user.MilitaryPointVersion;
                int? oriUserAvailableMilitaryPoints = default;
                DateTimeOffset offsetNow = DateTimeOffset.Now;

                List<OrderProductDetail> entityOpdList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToListAsync();

                decimal tempTotal = entityOpdList.Sum(x => x.SalePrice * x.SaleQuantity); //計算用總金額

                var systemValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
                List<int> canUseMilitaryPointMemberList = systemValue != null
                    ? systemValue.Value.Split(',')
                        .Select(int.Parse)
                        .ToList()
                    : new List<int>();

                var systemValue2 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.CAN_NOT_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
                List<int> canNotUseMilitaryPointMemberList = systemValue2 != null
                    ? systemValue2.Value.Split(',')
                        .Select(int.Parse)
                        .ToList()
                    : new List<int>();

                foreach (OrderProductDetail opd in entityOpdList)
                {
                    Product p = await _productRepository.Query().Where(x => x.Id == opd.ProductId).FirstOrDefaultAsync();
                    if (p == null)
                    {
                        if (!checkFailed) { checkFailed = true; }
                        continue;
                    }

                    //檢查失敗就中斷處理其餘商品
                    if (checkFailed) { continue; }

                    long productId = p.Id;
                    string productSn = p.SN;
                    //是否符合公費提領
                    bool isMilitaryPointRedeemPermitted = await _externalApiService.IsMilitaryPointRedeemPermittedAsync(user, p, canUseMilitaryPointMemberList);
                    if (isMilitaryPointRedeemPermitted)
                    {
                        _externalApiService.GetProductMilitaryPointPurchaseQuantity(orderTime, userId, productId, productSn, ref productIdDict, ref productSnDict, ref opqInsertList, ref opqUpdateList);
                    }

                    decimal price = opd.SalePrice;
                    decimal militaryPoints = default;
                    decimal payment = price;
                    if (isMilitaryPointRedeemPermitted)
                    {
                        _externalApiService.UpdateProductMilitaryPointPurchaseQuantity(productId, productSn, price, ref isUsedMilitaryPointsStatus, ref militaryPoints, ref payment, ref availableMilitaryPoints, ref productIdDict, ref productSnDict);
                    }

                    if (!isMilitaryOrder)
                    {
                        //非軍品 紅利點數計算
                        decimal bonus = default;
                        decimal voucher = default;
                        var productBonus = await _productBonusRepository.Query().Where(x => x.BonusType == p.BonusType).FirstOrDefaultAsync();
                        if (productBonus != null)
                        {
                            int bonusSalePrice = (int)Math.Round(price * (productBonus.DiscountPercentage / 100), MidpointRounding.AwayFromZero);
                            var oddBonus = await _orderDiscountDetailRepository.Query().Where(x => x.OPDId == opd.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).FirstOrDefaultAsync();
                            if (oddBonus != null)
                            {
                                //odd 有資料
                                bonus = oddBonus.Bonus;
                                _externalApiService.UpdateProductBonus(productId, price, bonusSalePrice, bonusDiscountAmount, ref isUsedBonusStatus, ref bonus, ref payment, ref availableBonus, ref tempTotal);

                                oddBonus.Bonus = (int)bonus;
                                oddBonus.DiscountPrice = bonus * bonusDiscountAmount;
                            }
                            else
                            {
                                // odd 沒資料
                                _externalApiService.UpdateProductBonus(productId, price, bonusSalePrice, bonusDiscountAmount, ref isUsedBonusStatus, ref bonus, ref payment, ref availableBonus, ref tempTotal);
                                OrderDiscountDetail newODD = new OrderDiscountDetail
                                {
                                    DiscountType = DiscountType.DISCOUNTTYPE_BONUS, //折扣類別為1.紅利點數 
                                    ProductId = productId,
                                    BarCode = p.BarCode,
                                    Bonus = (int)bonus,
                                    DiscountPrice = bonus * bonusDiscountAmount,
                                    OPDId = opd.Id,
                                    OrderId = opd.OrderId,
                                };
                                if (newODD.Bonus != 0)
                                {
                                    _orderDiscountDetailRepository.Add(newODD);
                                    _orderDiscountDetailRepository.SaveChanges();
                                }
                            }
                        }

                        //購物金計算
                        if (form.IsUsedVoucher)
                        {

                            decimal remainPrice = payment; //商品金額扣除紅利點數後的金額
                            var oddVoucher = await _orderDiscountDetailRepository.Query().Where(x => x.OPDId == opd.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).FirstOrDefaultAsync();
                            if (oddVoucher != null)
                            {
                                //odd 有資料
                                _externalApiService.UpdateProductVoucher(price, remainPrice, ref voucher, ref payment, ref availableVoucher, ref tempTotal);

                                oddVoucher.DiscountPrice = voucher;
                            }
                            else
                            {
                                // odd 沒資料
                                _externalApiService.UpdateProductVoucher(price, remainPrice, ref voucher, ref payment, ref availableVoucher, ref tempTotal);
                                OrderDiscountDetail newODD = new OrderDiscountDetail
                                {
                                    DiscountType = DiscountType.DISCOUNTTYPE_VOUCHER, //折扣類別為2.購物金 
                                    ProductId = productId,
                                    BarCode = p.BarCode,
                                    Bonus = 0,
                                    DiscountPrice = voucher,
                                    OPDId = opd.Id,
                                    OrderId = opd.OrderId,
                                };
                                if (newODD.DiscountPrice != 0)
                                {
                                    _orderDiscountDetailRepository.Add(newODD);
                                    _orderDiscountDetailRepository.SaveChanges();
                                }
                            }
                        }
                    }

                    #region 更新訂單明細(點數、現金)
                    opd.DetailTotalMilitaryPoints = militaryPoints;
                    opd.DetailTotalPayment = payment;
                    #endregion
                }
                if (checkFailed)
                {
                    transactionOrder.Rollback();
                    return default;
                }

                string orderNo = order.OrderNo;
                decimal totalMilitaryPoints = entityOpdList.Sum(x => x.DetailTotalMilitaryPoints);
                decimal totalPayment = entityOpdList.Sum(x => x.DetailTotalPayment);
                int totalBonus = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == order.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(x => x.Bonus);
                decimal totalVoucher = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == order.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).Sum(x => x.DiscountPrice);
                decimal totalDiscountPrice = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == order.Id).Sum(x => x.DiscountPrice);

                int paymentMethod = ((totalPayment > 0) ? form.PaymentMethod : 0);
                int orderStatus = (int)((paymentMethod == 0) ? OrderStatusSale.PaymentReceived : OrderStatusSale.PaymentFailed);

                #region 更新訂單
                order.IsUsedMilitaryPointsStatus = isMilitaryOrder ? isUsedMilitaryPointsStatus : (isUsedBonusStatus || form.IsUsedVoucher);
                order.IsUsedVoucher = form.IsUsedVoucher;
                order.TotalMilitaryPoints = totalMilitaryPoints;
                order.TotalPayment = isMilitaryOrder ? totalPayment : (order.TotalProductAmount - totalDiscountPrice);
                order.TotalBonus = (int)totalBonus;
                order.TotalBonusDiscountPrice = totalBonus;
                order.TotalDiscountPrice = totalDiscountPrice;
                order.TotalVoucherDiscountPrice = totalVoucher;
                order.PaymentTime = orderTime;
                order.PaymentMethod = paymentMethod;
                order.InvoiceType = form.InvoiceType;
                order.InvoiceTitle = form.InvoiceTitle;
                order.InvoiceAmount = (totalPayment + order.ShippingFee);
                order.InvoiceUniformNumbers = form.InvoiceUniformNumbers;
                order.InvoiceDonate = form.InvoiceDonate;
                order.InvoiceMobileCarrierNumber = form.InvoiceMobileCarrierNumber;
                order.OrderStatus = orderStatus;
                await _orderRepository.SaveChangesAsync();
                #endregion

                #region 更新訂單明細(物流狀態)
                foreach (OrderProductDetail o in entityOpdList)
                {
                    o.LogisticsStatusCode = orderStatus;
                }
                #endregion

                #region 更新使用者公費點數、新增公費點數異動紀錄、新增或更新公費點數購買紀錄：IsUsedMilitaryPointsStatus(true)
                while (!checkVersion)
                {
                    #region 更新使用者公費點數、新增公費點數異動紀錄、新增或更新年度點數購買紀錄：IsUsedMilitaryPointsStatus(true)
                    if (order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value && order.TotalMilitaryPoints > 0)
                    {
                        int resultPoints = default;
                        dbContext.Entry(user).State = EntityState.Detached;
                        user = dbContext.Users.Find(userId);
                        _logger.LogInformation($"Version:{user.MilitaryPointVersion}");

                        currentMilitaryPointVersion = user.MilitaryPointVersion;
                        oriUserAvailableMilitaryPoints = user.AvailableMilitaryPoints;

                        // 如果成功寫異動紀錄
                        resultPoints = ((oriUserAvailableMilitaryPoints ?? default) - (int)totalMilitaryPoints);
                        if (resultPoints < 0)
                        {
                            transactionOrder.Rollback();
                            _logger.LogWarning($"{execDesc}結束，訂單使用公費點數超過會員剩餘點數");
                            return false;
                        }

                        //更新使用者公費點數
                        _logger.LogInformation($"開始更新使用者公費點數，OrderNo: {order.OrderNo}，UserId: {userId}，更新前使用者公費點數: {oriUserAvailableMilitaryPoints}");
                        object[] paramItems = new object[]
                        {
                            new SqlParameter("@militaryPointVersion", currentMilitaryPointVersion),
                            new SqlParameter("@userId", userId),
                            new SqlParameter("@resultPoints", resultPoints),
                            new SqlParameter("@newMilitaryPointVersion", currentMilitaryPointVersion +1),
                            new SqlParameter("@now", offsetNow),
                            new SqlParameter("@originalPoints", oriUserAvailableMilitaryPoints)
                        };
                        int execResult = dbContext.Database.ExecuteSqlRaw(
                                "update Core_User set AvailableMilitaryPoints = @resultPoints,MilitaryPointVersion = @newMilitaryPointVersion, LatestUpdatedOn = @now where MilitaryPointVersion = @militaryPointVersion and id = @userId and AvailableMilitaryPoints =@originalPoints "
                                , paramItems);
                        _logger.LogInformation($"{execDesc}確認點，OrderNo: {order.OrderNo}，UserId: {userId}，使用者公費點數：{resultPoints}，當前交易版本{currentMilitaryPointVersion}，更新筆數:{execResult}");
                        if (execResult != 0)
                        {
                            checkVersion = true;
                            UserPointsSummary ups = _userPointsSummaryService.GetByValid(userId, orderTime);

                            #region 點數異動紀錄
                            _logger.LogInformation("開始建立公費點數異動紀錄");
                            //新增公費點數異動紀錄
                            _MilitaryPointsAdjustmentRecordRepository.Add(new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = userId.ToString(),
                                OrderNo = order.OrderNo,
                                PointsYear = orderTime.Year,
                                AdjustmentTime = orderTime,
                                AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                                AdjustmentMemo = SimplConstants.MP_TYPE_EC_ORDER_DESC,
                                OriginalPoints = oriUserAvailableMilitaryPoints,
                                AdjustmentPoints = (int)totalMilitaryPoints,
                                ResultPoints = resultPoints,
                                LatestUpdatedOn = orderTime,
                                LatestUpdatedById = userId,
                                UserPointsSummaryId = ups != null ? ups.Id : null
                            });
                            await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                            _logger.LogInformation("結束建立公費點數異動紀錄");
                            #endregion

                            #region 年度購買紀錄
                            _logger.LogInformation("開始建立或更新年度點數購買紀錄");
                            //新增年度點數購買紀錄
                            foreach (OrderPurchaseQuantity o in opqInsertList)
                            {
                                long productId = o.ProductId;
                                if (!productIdDict.ContainsKey(productId)) { continue; }

                                o.Quantity = productIdDict[productId].PurchaseQuantity;
                                _orderPurchaseQuantityRepository.Add(o);
                            }
                            //更新年度點數購買紀錄
                            foreach (OrderPurchaseQuantity o in opqUpdateList)
                            {
                                long productId = o.ProductId;
                                if (!productIdDict.ContainsKey(productId)) { continue; }

                                o.Quantity += productIdDict[productId].PurchaseQuantity;
                            }
                            await _orderPurchaseQuantityRepository.SaveChangesAsync();
                            _logger.LogInformation("結束建立或更新年度點數購買紀錄");
                            #endregion

                            #region 更新使用者點數摘要
                            if (ups != null)
                            {
                                while (!_userPointsSummaryService.CheckVersion(ups))
                                {
                                    ups = _userPointsSummaryService.GetById(ups.Id);
                                }
                                ups.RedeemedPoints -= (int)totalMilitaryPoints;
                                ups.AvailablePoints = resultPoints;
                                ups.LatestUpdatedOn = orderTime;
                                ups.LatestUpdatedById = userId;

                                order.UserPointsSummaryId = ups.Id;

                                await _userPointSummaryRepository.SaveChangesAsync();
                            }
                            #endregion
                        }
                        #endregion
                    }
                    else
                    {
                        checkVersion = true;
                    }
                }
                #endregion

                #region 建立紅利點數異動紀錄
                if (order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value && order.TotalBonus > 0)
                {
                    int? oriUserAvailableBonus = user.AvailableBonus;
                    int resultPoints = ((oriUserAvailableBonus ?? default) - (int)totalBonus);
                    if (resultPoints < 0)
                    {
                        transactionOrder.Rollback();
                        _logger.LogInformation($"{execDesc}結束，訂單使用紅利點數超過會員剩餘點數");
                        return false;
                    }

                    //更新使用者紅利點數
                    _logger.LogInformation("開始更新使用者紅利點數");
                    user.AvailableBonus = resultPoints;
                    await _userRepository.SaveChangesAsync();
                    _logger.LogInformation("結束更新使用者紅利點數");

                    _logger.LogInformation("開始建立紅利點數異動紀錄");
                    //新增紅利點數異動紀錄
                    _bonusAdjustmentRecordRepository.Add(new Bonus_AdjustmentRecord
                    {
                        UserId = userId,
                        OrderNo = order.OrderNo,
                        BonusYear = orderTime.Year,
                        AdjustmentTime = orderTime,
                        AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                        AdjustmentMemo = SimplConstants.MP_TYPE_EC_ORDER_DESC,
                        OriginalBonus = oriUserAvailableBonus,
                        AdjustmentBonus = (int)totalBonus,
                        ResultBonus = resultPoints,
                        LatestUpdatedOn = orderTime
                    });
                    await _bonusAdjustmentRecordRepository.SaveChangesAsync();
                    _logger.LogInformation("結束建立紅利點數異動紀錄");
                }
                #endregion

                #region 建立購物金異動紀錄
                if (order.IsUsedMilitaryPointsStatus.HasValue && order.IsUsedMilitaryPointsStatus.Value && order.IsUsedVoucher.HasValue && order.IsUsedVoucher.Value && order.TotalVoucherDiscountPrice > 0)
                {
                    int? oriUserAvailableVoucher = user.AvailableVoucher;
                    int resultVoucher = ((oriUserAvailableVoucher ?? default) - (int)totalVoucher);
                    if (resultVoucher < 0)
                    {
                        transactionOrder.Rollback();
                        _logger.LogInformation($"{execDesc}結束，訂單使用購物金超過會員剩餘點數");
                        return false;
                    }

                    //更新使用者購物金
                    _logger.LogInformation("開始更新使用者購物金");
                    user.AvailableVoucher = resultVoucher;
                    await _userRepository.SaveChangesAsync();
                    _logger.LogInformation("結束更新使用者購物金");

                    _logger.LogInformation("開始建立購物金異動紀錄");
                    //新增購物金異動紀錄
                    _voucherAdjustmentRecordRepository.Add(new Voucher_AdjustmentRecord
                    {
                        UserId = userId,
                        OrderNo = order.OrderNo,
                        AdjustmentTime = orderTime,
                        AdjustmentSource = SimplConstants.VOUCHER_TYPE_EC_ORDER,
                        AdjustmentMemo = SimplConstants.VOUCHER_TYPE_EC_ORDER_DESC,
                        OriginalVoucher = oriUserAvailableVoucher,
                        AdjustmentVoucher = (int)totalVoucher,
                        ResultVoucher = resultVoucher,
                        LatestUpdatedOn = orderTime
                    });
                    await _voucherAdjustmentRecordRepository.SaveChangesAsync();
                    _logger.LogInformation("結束建立購物金異動紀錄");
                }
                #endregion

                #region PaymentMethod(0)、新增物流明細、傳送通知訊息
                if (paymentMethod == 0)
                {
                    //Api44
                    //_ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, new EcSaleOrderPaymentRequest
                    //{
                    //    EcOrderNo = orderNo,
                    //    OrderPaymentTime = orderTime,
                    //    MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime,
                    //    MeasurementsData = order.MeasurementsData,
                    //    UpperMeasurementsData = order.UpperMeasurementsData,
                    //    LowerMeasurementsData = order.LowerMeasurementsData,
                    //    CoatMeasurementsData = order.CoatMeasurementsData,
                    //    OtherMeasurementsData = order.OtherMeasurementsData
                    //});

                    OrderLogisticsDetail old = new OrderLogisticsDetail
                    {
                        OrderId = order.Id,
                        LogisticsStatusCode = (int)OrderStatusSale.PaymentReceived,
                        LogisticsTime = DateTime.Now
                    };
                    _orderLogisticsDetailRepository.Add(old);
                    await _orderLogisticsDetailRepository.SaveChangesAsync();

                    MessageSendLog msl = new MessageSendLog()
                    {
                        IsPush = true,
                        IsSms = false,
                        IsEmail = true,
                        Type = 3,
                        Title = $"訂單編號{order.OrderNo}付款成功通知",
                        Content = $"訂單編號 {order.OrderNo} 已於 {(orderTime.Year - 1911):D3}/{orderTime.Month:D2}/{orderTime.Day:D2} {orderTime.Hour:D2}:{orderTime.Minute:D2}:{orderTime.Second:D2} 付款成功，我們將立即準備您的商品。",
                        UserId = userId,
                        Email = user.Email,
                        IsRightNow = true,
                        CreatedOn = DateTime.Now,
                        AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                        ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                        ScheduledDate = orderTime
                    };
                    _messageSendLogRepository.Add(msl);
                    await _messageSendLogRepository.SaveChangesAsync();
                    _logger.LogInformation($"寄送通知{JsonConvert.SerializeObject(msl, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                }
                #endregion

                transactionOrder.Commit();

                if (paymentMethod == 0)
                {
                    _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, new EcSaleOrderPaymentRequest
                    {
                        EcOrderNo = orderNo,
                        OrderPaymentTime = orderTime,
                        MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime,
                        MeasurementsData = order.MeasurementsData,
                        UpperMeasurementsData = order.UpperMeasurementsData,
                        LowerMeasurementsData = order.LowerMeasurementsData,
                        CoatMeasurementsData = order.CoatMeasurementsData,
                        OtherMeasurementsData = order.OtherMeasurementsData
                    });
                }

                return true;
            }
            catch (Exception ex)
            {
                transactionOrder.Rollback();
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return default;
            }
        }

        //返修訂單 身型資料確認後 更新訂單物流狀態
        public void UpdateRepairOrder(Order order)
        {
            _logger.LogInformation("UpdateRepairOrder");

            //更新訂單物流狀態
            order.OrderStatus = (int)OrderStatusExchange.PaymentReceived;
            order.PaymentTime = DateTime.Now;

            //更新訂單商品明細物流狀態
            List<OrderProductDetail> opdList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
            if (opdList.Count > 0)
            {
                foreach (var item in opdList)
                {
                    item.LogisticsStatusCode = (int)OrderStatusExchange.PaymentReceived;
                }
            }

            //新增訂單物流明細
            var orderLogisticsDetail310 = new OrderLogisticsDetail();
            orderLogisticsDetail310.OrderId = order.Id;
            orderLogisticsDetail310.LogisticsStatusCode = (int)OrderStatusExchange.PaymentReceived;
            orderLogisticsDetail310.LogisticsTime = DateTime.Now;
            _orderLogisticsDetailRepository.Add(orderLogisticsDetail310);
            _orderLogisticsDetailRepository.SaveChanges();
        }

        public async Task<decimal> GetTax(long cartId, string countryId, long stateOrProvinceId, string zipCode)
        {
            decimal taxAmount = 0;

            var cartItems = _cartItemRepository.Query()
                .Where(x => x.CartId == cartId)
                .Select(x => new CartItemVm
                {
                    Quantity = x.Quantity,
                    Price = x.Product.Price,
                    TaxClassId = x.Product.TaxClass.Id
                }).ToList();

            foreach (var cartItem in cartItems)
            {
                if (cartItem.TaxClassId.HasValue)
                {
                    var taxRate = await _taxService.GetTaxPercent(cartItem.TaxClassId, countryId, stateOrProvinceId, zipCode);
                    taxAmount = taxAmount + cartItem.Quantity * cartItem.Price * taxRate / 100;
                }
            }

            return taxAmount;
        }

        public async Task<OrderTaxAndShippingPriceVm> UpdateTaxAndShippingPrices(long cartId, TaxAndShippingPriceRequestVm model)
        {
            var cart = await _cartRepository.Query().FirstOrDefaultAsync(x => x.Id == cartId);
            if (cart == null)
            {
                throw new ApplicationException($"Cart id {cartId} not found");
            }

            Core.Models.Address address;
            if (model.ExistingShippingAddressId != 0)
            {
                address = await _userAddressRepository.Query().Where(x => x.Id == model.ExistingShippingAddressId).Select(x => x.Address).FirstOrDefaultAsync();
                if (address == null)
                {
                    throw new ApplicationException($"Address id {model.ExistingShippingAddressId} not found");
                }
            }
            else
            {
                address = new Core.Models.Address
                {
                    CountryId = model.NewShippingAddress.CountryId,
                    StateOrProvinceId = model.NewShippingAddress.StateOrProvinceId,
                    DistrictId = model.NewShippingAddress.DistrictId,
                    ZipCode = model.NewShippingAddress.ZipCode,
                    AddressLine1 = model.NewShippingAddress.AddressLine1,
                };
            }

            var orderTaxAndShippingPrice = new OrderTaxAndShippingPriceVm
            {
                Cart = await _cartService.GetActiveCartDetails(cart.CustomerId, cart.CreatedById)
            };

            cart.TaxAmount = orderTaxAndShippingPrice.Cart.TaxAmount = await GetTax(cartId, address.CountryId, address.StateOrProvinceId, address.ZipCode);

            var request = new GetShippingPriceRequest
            {
                OrderAmount = orderTaxAndShippingPrice.Cart.OrderTotal,
                ShippingAddress = address
            };

            orderTaxAndShippingPrice.ShippingPrices = await _shippingPriceService.GetApplicableShippingPrices(request);
            var selectedShippingMethod = string.IsNullOrWhiteSpace(model.SelectedShippingMethodName)
                ? orderTaxAndShippingPrice.ShippingPrices.FirstOrDefault()
                : orderTaxAndShippingPrice.ShippingPrices.FirstOrDefault(x => x.Name == model.SelectedShippingMethodName);
            if (selectedShippingMethod != null)
            {
                cart.ShippingAmount = orderTaxAndShippingPrice.Cart.ShippingAmount = selectedShippingMethod.Price;
                cart.ShippingMethod = 1;
            }

            await _cartRepository.SaveChangesAsync();
            return orderTaxAndShippingPrice;
        }

        private async Task<CouponValidationResult> CheckForDiscountIfAny(Cart cart)
        {
            if (string.IsNullOrWhiteSpace(cart.CouponCode))
            {
                return new CouponValidationResult { Succeeded = true, DiscountAmount = 0 };
            }

            var cartInfoForCoupon = new CartInfoForCoupon
            {
                Items = cart.Items.Select(x => new CartItemForCoupon { ProductId = x.ProductId, Quantity = x.Quantity }).ToList()
            };

            var couponValidationResult = await _couponService.Validate(cart.CustomerId, cart.CouponCode, cartInfoForCoupon);
            return couponValidationResult;
        }

        private async Task<Result<ShippingPrice>> ValidateShippingMethod(string shippingMethodName, Core.Models.Address shippingAddress, Cart cart)
        {
            var applicableShippingPrices = await _shippingPriceService.GetApplicableShippingPrices(new GetShippingPriceRequest
            {
                OrderAmount = cart.Items.Sum(x => x.Product.Price * x.Quantity),
                ShippingAddress = shippingAddress
            });

            var shippingMethod = applicableShippingPrices.FirstOrDefault(x => x.Name == shippingMethodName);
            if (shippingMethod == null)
            {
                return Result.Fail<ShippingPrice>($"Invalid shipping method {shippingMethod}");
            }

            return Result.Ok(shippingMethod);
        }

        public void CreateOrder(Order order)
        {
            if (order != null)
            {
                using (var transaction = _orderRepository.BeginTransaction())
                {
                    _orderRepository.Add(order);
                    _orderRepository.SaveChanges();

                    transaction.Commit();
                }
            }
        }

        public string OrderNoGenerate()
        {
            DateTime now = DateTime.Now.Date;
            if (now != currentDate)
            {
                ResetNumber();
                currentDate = now;
            }

            string serialNumber = currentNumber.ToString().PadLeft(numberOfDigits, '0');
            currentNumber++;
            return "ECORD" + currentDate.ToString("yyyyMMdd") + serialNumber;
        }

        private void ResetNumber()
        {
            currentNumber = 1;
            currentDate = DateTime.Now.Date;
        }

        public List<OrderDetail> QueryOrderList(User user, string orderStatus, DateTimeOffset? orderTimeStart, DateTimeOffset? orderTimeEnd, string productOrOrder)
        {
            List<int> statusList = new List<int>();
            if (!string.IsNullOrEmpty(orderStatus))
            {
                string[] statusSplit = orderStatus.Split(',');

                foreach (string status in statusSplit)
                {
                    statusList.Add(Int32.Parse(status));
                }
            }

            List<Order> orderList = _orderRepository.Query().Where(x =>
            x.CustomerId == user.Id
            && (x.TransactionType == 1 || x.TransactionType == 3)
            && (string.IsNullOrEmpty(orderStatus) || statusList.Contains(x.OrderStatus))
            && (orderTimeStart == null || x.CreatedOn > orderTimeStart) && (orderTimeEnd == null || x.CreatedOn <= orderTimeEnd)
            ).ToList();
            List<OrderAgent> agentList = _orderAgentRepository.Query().Where(x => x.AgentId == user.Id && x.PublishStatus == 1 && !(x.IsDelete == true && x.Status == 2)).ToList();
            List<long> agentOrderIdList = new List<long>();
            foreach (OrderAgent agent in agentList)
            {
                agentOrderIdList.Add(agent.OrderId);
            }
            List<Order> agentOrderList = _orderRepository.Query().Where(x => agentOrderIdList.Contains(x.Id) && (string.IsNullOrEmpty(orderStatus) || statusList.Contains(x.OrderStatus)) && (orderTimeStart == null || x.CreatedOn > orderTimeStart) && (orderTimeEnd == null || x.CreatedOn <= orderTimeEnd)).ToList();
            foreach (Order agentOrder in agentOrderList)
            {
                orderList.Add(agentOrder);
            }
            List<Order> sortOrderList = orderList.OrderByDescending(x => x.CreatedOn).ToList();
            List<OrderDetail> result = new List<OrderDetail>();
            foreach (Order order in sortOrderList)
            {
                OrderDetail orderDetail = new OrderDetail();

                #region 訂單商品明細
                List<OrderProductDetailInfo> opdList = new List<OrderProductDetailInfo>();
                List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).OrderBy(x => x.DetailSortNo).ToList();
                foreach (OrderProductDetail detail in detailList)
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
                            OrderNo = order.OrderNo,
                            MeasureType = product.MeasrueType,
                            OrderDetailNote = detail.OrderDetailNote,
                        };

                        var oddList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == detail.OrderId && x.OPDId == detail.Id).ToList();
                        if (oddList != null && oddList.Count > 0)
                        {
                            int bonus = 0;
                            decimal bonusDiscountPrice = 0;
                            decimal voucherDiscountPrice = 0;
                            foreach(var odd in oddList)
                            {
                                if(odd.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                {
                                    voucherDiscountPrice += odd.DiscountPrice;
                                }
                                else if(odd.DiscountType == DiscountType.DISCOUNTTYPE_BONUS)
                                {
                                    bonus += odd.Bonus;
                                    bonusDiscountPrice += odd.DiscountPrice;
                                }
                            }
                            rp.DetailTotalBonus =bonus;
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

                if (string.IsNullOrEmpty(productOrOrder) || order.OrderNo.Contains(productOrOrder) ||
                    detailList.Where(x => x.ProductName.Contains(productOrOrder)).Count() > 0)
                {
                    List<OrderLogisticsDetail> logisticsList = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id).OrderBy(x => x.LogisticsTime).ThenBy(x => x.LogisticsStatusCode).ToList();
                    orderDetail.Order = order;
                    orderDetail.OrderProductDetailList = opdList;
                    orderDetail.OrderLogisticsDetailList = logisticsList;
                    orderDetail.OrderAgent = _orderAgentRepository.Query().Where(x => x.OrderId == order.Id && x.PublishStatus.Value == 1).FirstOrDefault();
                    result.Add(orderDetail);
                }
            }
            return result;
        }

        public async Task<Order> QueryOrder(User user, string orderNo)
        {
            //訂購人查詢訂單
            var order = await _orderRepository.Query().Where(x => x.CustomerId == user.Id && x.OrderNo == orderNo).FirstOrDefaultAsync();
            if (order == null)
            {
                //代領人查詢訂單，先查訂單編號，在查這張訂單的代領人，且訂單代領人狀態要為啟用
                var checkOrder = await _orderRepository.Query().Where(x => x.OrderNo == orderNo).FirstOrDefaultAsync();
                if (checkOrder != null)
                {
                    var agent = await _orderAgentRepository.Query().Where(x => x.OrderId == checkOrder.Id && x.AgentId == user.Id && x.PublishStatus.Value == 1).FirstOrDefaultAsync();
                    if (agent != null)
                    {
                        return checkOrder;
                    }
                }
            }
            return order;
        }

        public List<Order> QueryAllOrderNonReadList(User user)
        {
            List<Order> orderList = _orderRepository.Query().Where(x =>
                    x.CustomerId == user.Id
                    && (x.TransactionType == 1 || x.TransactionType == 3)
                    && x.IsReaded != true
                    ).ToList();
            return orderList;
        }

        public List<Order> QueryReturnOrderList(User user, string orderNo)
        {
            List<Order> orderList = _orderRepository.Query().Where(x => x.CustomerId == user.Id && x.OriginalEcOrderNo == orderNo).ToList();

            return orderList;
        }

        public List<OrderProductDetail> QueryOrderProductDetail(long orderId)
        {
            List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId).ToList();

            return detailList;
        }

        public List<OrderDiscountDetail> QueryOrderDiscountDetail(long orderId)
        {
            List<OrderDiscountDetail> detailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == orderId).ToList();

            return detailList;
        }

        public List<OrderReason> QueryOrderReasonList(int type)
        {
            List<OrderReason> reasonList = _orderReasonRepository.Query().Where(x => x.Type == type).ToList();

            return reasonList;
        }

        public Order GetOrder(long id)
        {
            var order = _orderRepository.Query().Where(x => x.Id == id).FirstOrDefault();

            return order;
        }

        public async Task<OrderAuthorization> CreateOrderAuthorization(long orderId, int type)
        {
            Guid guid = Guid.NewGuid();
            OrderAuthorization auth = new OrderAuthorization();
            auth.OrderId = orderId;
            auth.Type = type;
            auth.Authorization = "ECORD-" + guid.ToString();
            auth.ExpirationTime = DateTime.Now.AddMinutes(10);
            auth.IsAvailable = true;
            auth.CreatedOn = DateTime.Now;
            _orderAuthorizationRepository.Add(auth);
            await _orderAuthorizationRepository.SaveChangesAsync();

            return auth;
        }

        public bool CheckAllowReturn(long orderId)
        {
            bool allowReturn = false;
            var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId).ToList();
            foreach (OrderProductDetail detail in detailList)
            {
                if (detail.IsReturn == false)
                {
                    var product = _productRepository.Query().Where(x => x.Id == detail.ProductId).FirstOrDefault();
                    if (product != null)
                    {
                        if (product.IsAllowReturn == true)
                        {
                            allowReturn = true;
                            break;
                        }
                    }
                }
            }
            return allowReturn;
        }

        public List<OrderProductDetailInfo> GetReturnProductList(long orderId)
        {
            List<OrderProductDetailInfo> allowReturnList = new List<OrderProductDetailInfo>();
            var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId).ToList();
            foreach (OrderProductDetail detail in detailList)
            {
                if (detail.IsReturn == false)
                {
                    var product = _productRepository.Query().Where(x => x.Id == detail.ProductId).FirstOrDefault();
                    if (product != null)
                    {
                        if (product.IsAllowReturn == true)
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
                                OrderNo = detail.Order.OrderNo,
                                DetailTotalBonus = 0,
                                DetailBonusDiscountPrice = 0,
                                DetailVoucherDiscountPrice = 0,
                                DetailTotalDiscountPrice = 0,
                            };


                            OrderDiscountDetail bonus = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == detail.OrderId && x.OPDId == detail.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).FirstOrDefault();
                            if (bonus != null)
                            {
                                rp.DetailTotalBonus = bonus.Bonus;
                                rp.DetailBonusDiscountPrice = bonus.Bonus;
                                rp.DetailTotalDiscountPrice = bonus.DiscountPrice;
                            }

                            OrderDiscountDetail voucher = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == detail.OrderId && x.OPDId == detail.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).FirstOrDefault();
                            if (voucher != null)
                            {
                                rp.DetailVoucherDiscountPrice = voucher.DiscountPrice;
                                rp.DetailTotalDiscountPrice += voucher.DiscountPrice;
                            }

                            allowReturnList.Add(rp);
                        }
                    }
                }
            }

            return allowReturnList;
        }

        //線上退貨
        public async Task<Dictionary<string, object>> ReturnEcOrderAsync(SimplDbContext dbContext, User u, Order returnOrder, ReturnOrderForm form)
        {
            string execDesc = "線上退貨";
            _logger.LogInformation($"{execDesc}開始");
            int code = 0;
            var result = new Dictionary<string, object>();
            using var transactionOrder = _orderRepository.BeginTransaction();
            try
            {
                //取得或建立OrderNo流水號
                DateTime now = DateTime.Now;
                DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
                int orderNumber = await UpdateOrderNumber(dbContext, SimplConstants.ORDER_NUMBER_ECRTN, today, await _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.ORDER_NUMBER_ECRTN) && x.Date == today).FirstOrDefaultAsync());
                string orderNum = string.Format("{0}{1}{2:00}{3:00}{4:0000}", u.IsVip ? SimplConstants.VIP_ORDER_NUMBER_ECRTN : SimplConstants.ORDER_NUMBER_ECRTN, (now.Year - 1911), now.Month, now.Day, orderNumber);

                _logger.LogInformation($"{execDesc}確認點，訂單流水號:{orderNum}");

                decimal totalPrice = 0;
                decimal totalPayment = 0;
                decimal totalMilitaryPoints = 0;
                decimal totalVoucherDiscountPrice = 0;
                decimal totalBonusDiscountPrice = 0;
                int totalBonus = 0;
                //計算退貨商品金額及點數
                foreach (var item in form.ProductDetailList)
                {
                    var rList = _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id && x.ProductId == item.ProductId && !x.IsReturn).OrderByDescending(x => x.DetailTotalMilitaryPoints).ToList();
                    for (int i = 0; i < item.Quantity; i++)
                    {
                        totalPrice = totalPrice - rList[i].DetailTotalPrice;
                        totalPayment = totalPayment - rList[i].DetailTotalPayment;
                        totalMilitaryPoints = totalMilitaryPoints - rList[i].DetailTotalMilitaryPoints;

                        var oddItemList = _orderDiscountDetailRepository.Query().Where(x => x.OPDId == rList[i].Id).ToList();
                        if (oddItemList != null && oddItemList.Count > 0)
                        {
                            foreach (var odd in oddItemList)
                            {
                                if (odd.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                {
                                    totalVoucherDiscountPrice -= odd.DiscountPrice;
                                }
                                else if (odd.DiscountType == DiscountType.DISCOUNTTYPE_BONUS)
                                {
                                    totalBonus -= odd.Bonus;
                                    totalBonusDiscountPrice -= odd.DiscountPrice;
                                }
                            }
                        }
                    }
                }

                #region 是否同意發票及折讓單處理
                //先判斷付款類別為"核配點數"以外的付款方式
                bool? isAgreeInvoiceHandling = null;
                if (returnOrder.PaymentMethod != 0)
                {
                    isAgreeInvoiceHandling = form.isAgreeInvoiceHandling;
                }
                #endregion

                var order = new Order
                {
                    CustomerId = u.Id,
                    CreatedOn = now,
                    CreatedById = u.Id,
                    LatestUpdatedOn = now,
                    LatestUpdatedById = u.Id,
                    ShippingMethod = 1,
                    PosStoreNo = null,
                    BuyerName = null,
                    BuyerEmail = null,
                    BuyerMobile = null,
                    BuyerAddress = null,
                    ReceiverName = form.ReturnName,
                    ReceiverMobile = form.ReturnMobile,
                    ReceiverAddress = form.ReturnAddress,
                    ReceiverLocalPhone = form.ReturnPhone,
                    PaymentMethod = returnOrder.PaymentMethod,
                    PaymentTime = now,
                    //OrderNote = form.OrderNote,
                    OrderNo = orderNum,
                    OrderSource = 1,
                    OrderStatus = (int)OrderStatusReturn.Created,
                    OriginalEcOrderNo = returnOrder.OrderNo,
                    TotalProductAmount = totalPrice,
                    TotalMilitaryPoints = totalMilitaryPoints,
                    TotalPayment = totalPayment,
                    FirstOrderNo = returnOrder.FirstOrderNo,
                    UserPointsSummaryId = returnOrder.UserPointsSummaryId,
                    //必填項目但暫不使用
                    TransactionType = 2,
                    PaymentFeeAmount = 0,
                    ShippingFeeAmount = 0,
                    DiscountAmount = 0,
                    SubTotal = 0,
                    SubTotalWithDiscount = 0,
                    ShippingAddressId = 0,
                    BillingAddressId = 0,
                    IsMasterOrder = false,
                    TotalBonus = totalBonus,
                    TotalBonusDiscountPrice = totalBonusDiscountPrice ,
                    TotalDiscountPrice = totalVoucherDiscountPrice + totalBonusDiscountPrice,
                    TotalVoucherDiscountPrice = totalVoucherDiscountPrice,
                    IsAgreeInvoiceHandling = isAgreeInvoiceHandling
                };
                _orderRepository.Add(order);
                _orderRepository.SaveChanges();
                _logger.LogInformation($"{execDesc}確認點，退貨訂單:{JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                var o1 = _orderRepository.Query().Where(x => x.OrderNo == order.OrderNo).FirstOrDefault();
                if (o1 != null)
                {
                    int qCount = 1;

                    foreach (OrderReturnProductDetail returnProduct in form.ProductDetailList)
                    {
                        List<OrderDiscountDetail> insertODDList = new List<OrderDiscountDetail>();
                        List<OrderProductDetail> insertOPDList = new List<OrderProductDetail>();
                        var pr = _productRepository.Query().Where(x => x.Id == returnProduct.ProductId).FirstOrDefault();

                        //確認商品
                        if (pr == null)
                        {
                            code = 803;
                            result.Add("code", code);
                            return result;
                        }
                        else
                        {
                            //修改舊的訂單明細
                            var orderProductDetailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id && x.ProductId == returnProduct.ProductId && !x.IsReturn).OrderByDescending(x => x.DetailTotalMilitaryPoints).ToList();
                            int q = returnProduct.Quantity;
                            foreach (OrderProductDetail originalDetail in orderProductDetailList)
                            {
                                if (q == 0)
                                {
                                    break;
                                }
                                _logger.LogInformation("修改舊訂單明細");
                                //修改舊訂單明細
                                originalDetail.IsReturn = true;
                                originalDetail.LastLogisticsStatusCode = originalDetail.LogisticsStatusCode;
                                _orderProductDetailRepository.SaveChanges();
                                //建立退貨單的訂單明細
                                OrderProductDetail opd = new OrderProductDetail
                                {
                                    DetailSortNo = qCount,
                                    OriginalOPDId = originalDetail.Id,
                                    OrderId = o1.Id,
                                    ProductId = originalDetail.ProductId,
                                    ProductBarCode = originalDetail.ProductBarCode,
                                    ProductName = originalDetail.ProductName,
                                    SalePrice = originalDetail.SalePrice,
                                    SaleQuantity = 1,
                                    DetailTotalPayment = originalDetail.DetailTotalPayment * -1,
                                    DetailTotalPrice = originalDetail.DetailTotalPrice * -1,
                                    DetailTotalMilitaryPoints = originalDetail.DetailTotalMilitaryPoints * -1,
                                    IsReturn = false,
                                    LogisticsStatusCode = (int)OrderStatusReturn.Created,
                                    ReturnReason = returnProduct.ReturnReason
                                };
                                _orderProductDetailRepository.Add(opd);
                                _orderProductDetailRepository.SaveChanges();
                                _logger.LogInformation("建退貨單明細");
                                q--;

                                #region 訂單折抵明細
                                List<OrderDiscountDetail> oddList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id && x.ProductId == returnProduct.ProductId && x.OPDId == originalDetail.Id).ToList();

                                for (int i = 0; i < oddList.Count(); i++)
                                {
                                    OrderDiscountDetail odd = new OrderDiscountDetail
                                    {
                                        OriginalODDId = oddList[i].Id,
                                        OrderId = o1.Id,
                                        DiscountType = oddList[i].DiscountType,
                                        OPDId = opd.Id,
                                        ProductId = oddList[i].ProductId,
                                        BarCode = oddList[i].BarCode,
                                        Bonus = oddList[i].Bonus * -1,
                                        DiscountPrice = oddList[i].DiscountPrice * -1,
                                        Note = oddList[i].Note,
                                    };
                                    insertODDList.Add(odd);
                                }
                                

                                #endregion
                            }
                            _orderDiscountDetailRepository.AddRange(insertODDList);
                            _orderProductDetailRepository.SaveChanges();
                            _logger.LogInformation("退貨單折抵明細");

                            qCount++;
                        }
                    }
                    _logger.LogWarning($"{execDesc}確認點，OrderProductDetail和OrderDiscountDetail建立完成");



                    // 建立訂單物流明細
                    var orderLogisticsDetail = new OrderLogisticsDetail();
                    orderLogisticsDetail.OrderId = o1.Id;
                    orderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusReturn.Created;
                    orderLogisticsDetail.LogisticsTime = DateTime.Now;

                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                    _orderLogisticsDetailRepository.SaveChanges();
                    _logger.LogWarning("訂單物流明細建立完成");

                    //退貨訂單成立通知訊息建立
                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                    {
                        UserId = u.Id,
                        OrderNo = o1.OrderNo,
                        Class = 4,
                        IsEmail = true,
                        IsPush = true,
                        IsRightNow = true,
                        IsSms = true,
                        ScheduledDate = DateTime.Now
                    };
                    if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                    {
                        _logger.LogInformation("退貨訂單成立通知訊息建立成功");
                    }
                    else
                    {
                        _logger.LogWarning("退貨訂單成立通知訊息建立失敗");
                    }

                    //退貨訂單建立成功後，檢查原訂單的商品明細，是否有退貨或換貨的商品，變更原訂單的AlterStatus
                    //Orders_Order AlterStatus 1.退貨 2.換貨 3.退貨且換貨 4.返修
                    int returnCount = 0; //退貨商品數量
                    int exchangeCount = 0; //換貨商品數量
                    var orderDetailProductList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id).ToListAsync();
                    if (orderDetailProductList.Count > 0)
                    {
                        //讀取每個商品明細，判斷是否是退貨或換貨
                        foreach (var item in orderDetailProductList)
                        {
                            if (item.IsReturn && item.IsExchange == true)
                            {
                                //IsReturn = true AND IsExchange = true 換貨商品數量+1
                                exchangeCount += 1;
                            }
                            else if (item.IsReturn)
                            {
                                //IsReturn = true 退貨商品數量+1
                                returnCount += 1;
                            }
                        }
                        if (returnCount > 0 && exchangeCount > 0)
                        {
                            //有退貨商品且有換貨商品
                            returnOrder.AlterStatus = 3;
                        }
                        else if (returnCount > 0)
                        {
                            //只有退貨商品
                            returnOrder.AlterStatus = 1;
                        }
                        else if (exchangeCount > 0)
                        {
                            //只有換貨商品
                            returnOrder.AlterStatus = 2;
                        }
                    }
                    _orderRepository.SaveChanges();


                    var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();
                    var discountDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();

                    // 使用 GroupJoin 方法實現 left join
                    var leftJoinList = detailList.GroupJoin(
                        discountDetailList,
                        detail => detail.Id,
                        discountDetail => discountDetail.OPDId,
                        (detail, discountDetails) => new
                        {
                            detail,
                            BonusDiscountPrice = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(b => b.DiscountPrice),
                            VoucherDiscountPrice = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).Sum(b => b.DiscountPrice),
                            Bonus = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(b => b.Bonus)
                        })
                        .Select(x => new
                        {
                            x.detail.Id,
                            x.detail.ProductId,
                            x.detail.SaleQuantity,
                            x.detail.DetailTotalPayment,
                            x.detail.DetailTotalMilitaryPoints,
                            x.detail.DetailSortNo,
                            x.detail.ProductBarCode,
                            x.detail.ProductName,
                            x.detail.SalePrice,
                            x.detail.OriginalOPDId,
                            x.detail.DetailTotalPrice,
                            x.BonusDiscountPrice,
                            x.VoucherDiscountPrice,
                            x.Bonus
                        })
                        .OrderBy(x => x.Id);

                    List<EcOrderReturnProductDetailList> allProductDetail = new List<EcOrderReturnProductDetailList>();
                    //for (int i = 0; i < leftJoinList.Count(); i++)
                    foreach (var detail in leftJoinList)
                    {
                        var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detail.OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();
                        EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                        productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno;
                        productDetail.ProductBarCode = detail.ProductBarCode;
                        productDetail.ProductName = detail.ProductName;
                        productDetail.SalePrice = detail.SalePrice;
                        productDetail.ReturnQuantity = detail.SaleQuantity;
                        productDetail.ReturnDetailTotalPrice = detail.DetailTotalPrice;
                        productDetail.ReturnDetailTotalPayment = detail.DetailTotalPayment;
                        productDetail.ReturnDetailTotalMilitaryPoints = detail.DetailTotalMilitaryPoints;
                        productDetail.ReturnDetailBonus = detail.Bonus + (int)detail.VoucherDiscountPrice;
                        productDetail.ReturnDetailDiscountPrice = detail.VoucherDiscountPrice + detail.BonusDiscountPrice;
                        //productDetail.ReturnDetailBonusDiscountPrice = detail.BonusDiscountPrice;
                        //productDetail.ReturnDetailVoucherDiscountPrice = detail.VoucherDiscountPrice;
                        allProductDetail.Add(productDetail);
                    }

                    var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();

                    GetExtenalReturnOrderAPI20.InputData req = new GetExtenalReturnOrderAPI20.InputData();
                    req.EcOrderReturnNo = o1.OrderNo;
                    req.OrderReturnTime = o1.CreatedOn;
                    req.OriginalOrderNo = o1.OriginalEcOrderNo;
                    req.OrderNote = o1.OrderNote;
                    req.ReturnAndExchangeCount = 0;
                    req.TotalPayment = o1.TotalPayment;
                    req.TotalMilitaryPoints = o1.TotalMilitaryPoints;
                    req.ReturnTotalProductAmount = o1.TotalProductAmount;
                    req.ShippingFeeOriginalPrice = o1.ShippingFeeOriginalPrice;
                    req.ShippingFeeDiscountPrice = o1.ShippingFeeDiscountPrice;
                    req.ShippingFee = o1.ShippingFee;
                    req.ReturnMethod = o1.PaymentMethod;
                    req.ReturnTime = o1.PaymentTime;
                    req.ReceiverName = o1.ReceiverName;
                    req.ReceiverMobile = o1.ReceiverMobile;
                    req.ReceiverAddress = o1.ReceiverAddress;
                    req.ReceiverAddressIsElevator = o1.ReceiverAddressIsElevator;
                    req.EcOrderReturnProductDetailList = allProductDetail;
                    req.MilitaryNumber = user.MilitaryNumber;
                    req.Nickname = user.Nickname;
                    req.TotalBonus = o1.TotalBonus + (int)o1.TotalVoucherDiscountPrice;
                    req.TotalBonusDiscountPrice = o1.TotalBonusDiscountPrice + o1.TotalVoucherDiscountPrice;
                    //req.TotalVoucherDiscountPrice = o1.TotalVoucherDiscountPrice;
                    req.TotalDiscountPrice = o1.TotalDiscountPrice;

                    transactionOrder.Commit();

                    GetExtenalReturnOrderAPI20 api20 = _ecOrderReturnService.GetAPI20(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                    //ResponseMsg = "訂單成立成功";
                    code = 200;
                    result.Add("code", code);
                    result.Add("returnOrderNo", order.OrderNo);
                    _logger.LogWarning("訂單成立成功", new { form });
                    return result;
                }
                else
                {
                    transactionOrder.Rollback();
                    //ResponseMsg = "系統錯誤-訂單未建立成功";
                    code = 815;
                    _logger.LogWarning("系統錯誤-訂單未建立成功", new { form });
                    result.Add("code", code);
                    return result;
                }
            }
            catch (Exception ex)
            {
                transactionOrder.Rollback();
                code = 815;
                _logger.LogWarning("系統錯誤-訂單未建立成功", new { form });
                result.Add("code", code);
                return result;
            }

        }

        // 線上退貨未取貨訂單
        public async Task<Dictionary<string, object>> ReturnEcOrderAllAsync(SimplDbContext dbContext, User u, Order returnOrder, bool? isAgreeInvoice)
        {
            string execDesc = "線上退貨未取貨訂單";
            _logger.LogInformation($"{execDesc}開始");
            var result = new Dictionary<string, object>();

            int code = 0;
            using var transactionOrder = _orderRepository.BeginTransaction();

            #region 是否同意發票及折讓單處理
            //先判斷付款類別為"核配點數"以外的付款方式
            bool? isAgreeInvoiceHandling = null;
            if (returnOrder.PaymentMethod != 0)
            {
                isAgreeInvoiceHandling = isAgreeInvoice;
            }
            #endregion
            try
            {
                //取得或建立OrderNo流水號
                DateTime now = DateTime.Now;
                DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
                int orderNumber = await UpdateOrderNumber(dbContext, SimplConstants.ORDER_NUMBER_ECRTN, today, await _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.ORDER_NUMBER_ECRTN) && x.Date == today).FirstOrDefaultAsync());
                string orderNum = string.Format("{0}{1}{2:00}{3:00}{4:0000}", u.IsVip ? SimplConstants.VIP_ORDER_NUMBER_ECRTN : SimplConstants.ORDER_NUMBER_ECRTN, (now.Year - 1911), now.Month, now.Day, orderNumber);

                _logger.LogInformation($"{execDesc}確認點，訂單流水號:{orderNum}");

                var orderProductList = _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id && !x.IsReturn).OrderByDescending(x => x.DetailTotalMilitaryPoints).ToList();

                #region 建立退貨訂單
                var order = new Order
                {
                    CustomerId = u.Id,
                    CreatedOn = now,
                    CreatedById = u.Id,
                    LatestUpdatedOn = now,
                    LatestUpdatedById = u.Id,
                    ShippingMethod = 1,
                    PosStoreNo = null,
                    BuyerName = null,
                    BuyerEmail = null,
                    BuyerMobile = null,
                    BuyerAddress = null,
                    ReceiverName = null,
                    ReceiverMobile = null,
                    ReceiverAddress = null,
                    ReceiverLocalPhone = null,
                    PaymentMethod = returnOrder.PaymentMethod,
                    PaymentTime = now,
                    //OrderNote = form.OrderNote,
                    OrderNo = orderNum,
                    OrderSource = 1,
                    OrderStatus = (int)OrderStatusReturn.Created,
                    OriginalEcOrderNo = returnOrder.OrderNo,
                    TotalProductAmount = (returnOrder.TotalProductAmount * -1),
                    TotalMilitaryPoints = (returnOrder.TotalMilitaryPoints * -1),
                    TotalPayment = (returnOrder.TotalPayment * -1),
                    FirstOrderNo = returnOrder.FirstOrderNo,
                    TotalBonus = returnOrder.TotalBonus * -1,
                    TotalBonusDiscountPrice = returnOrder.TotalBonusDiscountPrice * -1,
                    TotalDiscountPrice = returnOrder.TotalDiscountPrice * -1,
                    UserPointsSummaryId = returnOrder.UserPointsSummaryId,
                    //必填項目但暫不使用
                    TransactionType = 2,
                    PaymentFeeAmount = 0,
                    ShippingFeeAmount = 0,
                    DiscountAmount = 0,
                    SubTotal = 0,
                    SubTotalWithDiscount = 0,
                    ShippingAddressId = 0,
                    BillingAddressId = 0,
                    IsMasterOrder = false,
                    IsAgreeInvoiceHandling = isAgreeInvoiceHandling,
                };

                returnOrder.LastOrderStatus = returnOrder.OrderStatus;
                returnOrder.OrderStatus = (int)OrderStatusSale.NoPickUpCanceled;

                _orderRepository.Add(order);
                _orderRepository.SaveChanges();
                #endregion

                List<OrderDiscountDetail> newOddList = new List<OrderDiscountDetail>();
                var o1 = _orderRepository.Query().Where(x => x.OrderNo == order.OrderNo).FirstOrDefault();
                if (o1 != null)
                {
                    decimal mp = 0;
                    decimal pay = 0;
                    decimal bonusdiscountPrice = 0;
                    decimal voucherdiscountPrice = 0;
                    int bonus = 0;
                    #region 建立退貨訂單商品明細
                    foreach (var originalDetail in orderProductList)
                    {
                        var pr = _productRepository.Query().Where(x => x.Id == originalDetail.ProductId).FirstOrDefault();

                        //確認商品
                        if (pr == null)
                        {
                            code = 803;
                            result.Add("code", code);
                            return result;
                        }
                        else
                        {
                            //修改舊的訂單明細
                            originalDetail.IsReturn = true;
                            originalDetail.LastLogisticsStatusCode = originalDetail.LogisticsStatusCode;
                            originalDetail.LogisticsStatusCode = (int)OrderStatusSale.NoPickUpCanceled;
                            _orderProductDetailRepository.SaveChanges();
                            pay += originalDetail.DetailTotalPayment;
                            mp += originalDetail.DetailTotalMilitaryPoints;
                            OrderProductDetail opd = new OrderProductDetail
                            {
                                DetailSortNo = originalDetail.DetailSortNo,
                                OriginalOPDId = originalDetail.Id,
                                OrderId = o1.Id,
                                ProductId = originalDetail.ProductId,
                                ProductBarCode = originalDetail.ProductBarCode,
                                ProductName = originalDetail.ProductName,
                                SalePrice = originalDetail.SalePrice,
                                SaleQuantity = 1,
                                DetailTotalPayment = originalDetail.DetailTotalPayment * -1,
                                DetailTotalPrice = originalDetail.DetailTotalPrice * -1,
                                DetailTotalMilitaryPoints = originalDetail.DetailTotalMilitaryPoints * -1,
                                IsReturn = false,
                                LogisticsStatusCode = (int)OrderStatusReturn.Created,
                                ReturnReason = "未收貨退貨"
                            };
                            _orderProductDetailRepository.Add(opd);
                            _orderProductDetailRepository.SaveChanges();

                            #region 建立退貨訂單折扣明細
                            var originalODDList = _orderDiscountDetailRepository.Query().Where(x => x.OPDId == originalDetail.Id && x.OrderId == originalDetail.OrderId).ToList();
                            if (originalODDList != null && originalODDList.Count > 0)
                            {
                                foreach(var oriODD in originalODDList)
                                {
                                    if(oriODD.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                    {
                                        voucherdiscountPrice += oriODD.DiscountPrice;
                                    }
                                    else if (oriODD.DiscountType == DiscountType.DISCOUNTTYPE_BONUS)
                                    {
                                        bonus += oriODD.Bonus;
                                        bonusdiscountPrice += oriODD.DiscountPrice;
                                    }
                                    
                                    OrderDiscountDetail odd = new OrderDiscountDetail()
                                    {
                                        OriginalODDId = oriODD.Id,
                                        OrderId = o1.Id,
                                        DiscountType = oriODD.DiscountType,
                                        ProductId = oriODD.ProductId,
                                        BarCode = oriODD.BarCode,
                                        Bonus = oriODD.Bonus * -1,
                                        DiscountPrice = oriODD.DiscountPrice * -1,
                                        Note = oriODD.Note,
                                        OPDId = opd.Id
                                    };
                                    newOddList.Add(odd);
                                }
                            }
                            #endregion
                        }
                    }
                    //if(newOpdList.Count > 0) { _orderProductDetailRepository.AddRange(newOpdList); }
                    if(newOddList.Count > 0) { _orderDiscountDetailRepository.AddRange(newOddList); }
                    #region 修改退貨單金額
                    o1.TotalPayment = pay * -1;
                    o1.TotalMilitaryPoints = mp * -1;
                    o1.TotalBonus = bonus * -1;
                    o1.TotalBonusDiscountPrice = bonusdiscountPrice * -1;
                    o1.TotalDiscountPrice = (bonusdiscountPrice + voucherdiscountPrice) * -1;
                    o1.TotalVoucherDiscountPrice = voucherdiscountPrice * -1;
                    #endregion 修改退貨單金額
                    _orderProductDetailRepository.SaveChanges();
                    _logger.LogWarning("OrderProductDetail訂單商品明細和OrderDiscountDetail訂單紅利點數明細建立完成");
                    #endregion

                    // 建立訂單物流明細
                    var orderLogisticsDetail = new OrderLogisticsDetail();
                    orderLogisticsDetail.OrderId = o1.Id;
                    orderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusReturn.Created;
                    orderLogisticsDetail.LogisticsTime = DateTime.Now;

                    var oldOrderLogisticsDetail = new OrderLogisticsDetail();
                    oldOrderLogisticsDetail.OrderId = returnOrder.Id;
                    oldOrderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusSale.NoPickUpCanceled;
                    oldOrderLogisticsDetail.LogisticsTime = DateTime.Now;

                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                    _orderLogisticsDetailRepository.Add(oldOrderLogisticsDetail);
                    _orderLogisticsDetailRepository.SaveChanges();
                    _logger.LogWarning("訂單物流明細建立完成");

                    //退款退點數通知訊息建立
                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                    {
                        UserId = u.Id,
                        OrderNo = o1.OrderNo,
                        Class = 4,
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

                    //退貨訂單建立成功後，檢查原訂單的商品明細，是否有退貨或換貨的商品，變更原訂單的AlterStatus
                    //Orders_Order AlterStatus 1.退貨 2.換貨 3.退貨且換貨 4.返修
                    int returnCount = 0; //退貨商品數量
                    int exchangeCount = 0; //換貨商品數量
                    var orderDetailProductList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id).ToListAsync();
                    if (orderDetailProductList.Count > 0)
                    {
                        //讀取每個商品明細，判斷是否是退貨或換貨
                        foreach (var item in orderDetailProductList)
                        {
                            if (item.IsReturn && item.IsExchange == true)
                            {
                                //IsReturn = true AND IsExchange = true 換貨商品數量+1
                                exchangeCount += 1;
                            }
                            else if (item.IsReturn)
                            {
                                //IsReturn = true 退貨商品數量+1
                                returnCount += 1;
                            }
                        }
                        if (returnCount > 0 && exchangeCount > 0)
                        {
                            //有退貨商品且有換貨商品
                            returnOrder.AlterStatus = 3;
                        }
                        else if (returnCount > 0)
                        {
                            //只有退貨商品
                            returnOrder.AlterStatus = 1;
                        }
                        else if (exchangeCount > 0)
                        {
                            //只有換貨商品
                            returnOrder.AlterStatus = 2;
                        }
                    }
                    _orderRepository.SaveChanges();

                    var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();
                    var discountDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();

                    // 使用 GroupJoin 方法實現 left join
                    var leftJoinList = detailList.GroupJoin(
                        discountDetailList,
                        detail => detail.Id,
                        discountDetail => discountDetail.OPDId,
                        (detail, discountDetails) => new
                        {
                            detail,
                            BonusDiscountPrice = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(b => b.DiscountPrice),
                            VoucherDiscountPrice = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).Sum(b => b.DiscountPrice),
                            Bonus = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(b => b.Bonus)
                        })
                        .Select(x => new
                        {
                            x.detail.Id,
                            x.detail.ProductId,
                            x.detail.SaleQuantity,
                            x.detail.DetailTotalPayment,
                            x.detail.DetailTotalMilitaryPoints,
                            x.detail.DetailSortNo,
                            x.detail.ProductBarCode,
                            x.detail.ProductName,
                            x.detail.SalePrice,
                            x.detail.OriginalOPDId,
                            x.detail.DetailTotalPrice,
                            x.BonusDiscountPrice,
                            x.VoucherDiscountPrice,
                            x.Bonus
                        })
                        .OrderBy(x => x.Id);

                    List<EcOrderReturnProductDetailList> allProductDetail = new List<EcOrderReturnProductDetailList>();
                    //for (int i = 0; i < leftJoinList.Count(); i++)
                    foreach (var detail in leftJoinList)
                    {
                        var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detail.OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();
                        EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                        productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno;
                        productDetail.ProductBarCode = detail.ProductBarCode;
                        productDetail.ProductName = detail.ProductName;
                        productDetail.SalePrice = detail.SalePrice;
                        productDetail.ReturnQuantity = detail.SaleQuantity;
                        productDetail.ReturnDetailTotalPrice = detail.DetailTotalPrice;
                        productDetail.ReturnDetailTotalPayment = detail.DetailTotalPayment;
                        productDetail.ReturnDetailTotalMilitaryPoints = detail.DetailTotalMilitaryPoints;
                        productDetail.ReturnDetailBonus = detail.Bonus + (int)detail.VoucherDiscountPrice;
                        //productDetail.ReturnDetailBonusDiscountPrice = detail.BonusDiscountPrice;
                        productDetail.ReturnDetailDiscountPrice = detail.BonusDiscountPrice + detail.VoucherDiscountPrice;
                        //productDetail.ReturnDetailVoucherDiscountPrice = detail.VoucherDiscountPrice;
                        allProductDetail.Add(productDetail);
                    }

                    var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();

                    GetExtenalReturnOrderAPI20.InputData req = new GetExtenalReturnOrderAPI20.InputData();
                    req.EcOrderReturnNo = o1.OrderNo;
                    req.OrderReturnTime = o1.CreatedOn;
                    req.OriginalOrderNo = o1.OriginalEcOrderNo;
                    req.OrderNote = o1.OrderNote;
                    req.ReturnAndExchangeCount = 0;
                    req.TotalPayment = o1.TotalPayment;
                    req.TotalMilitaryPoints = o1.TotalMilitaryPoints;
                    req.ReturnTotalProductAmount = o1.TotalProductAmount;
                    req.ShippingFeeOriginalPrice = o1.ShippingFeeOriginalPrice;
                    req.ShippingFeeDiscountPrice = o1.ShippingFeeDiscountPrice;
                    req.ShippingFee = o1.ShippingFee;
                    req.ReturnMethod = o1.PaymentMethod;
                    req.ReturnTime = o1.PaymentTime;
                    req.ReceiverName = o1.ReceiverName;
                    req.ReceiverMobile = o1.ReceiverMobile;
                    req.ReceiverAddress = o1.ReceiverAddress;
                    req.ReceiverAddressIsElevator = o1.ReceiverAddressIsElevator;
                    req.EcOrderReturnProductDetailList = allProductDetail;
                    req.MilitaryNumber = user.MilitaryNumber;
                    req.Nickname = user.Nickname;
                    req.TotalBonus = o1.TotalBonus + (int)o1.TotalVoucherDiscountPrice;
                    req.TotalBonusDiscountPrice = o1.TotalBonusDiscountPrice + o1.TotalVoucherDiscountPrice;
                    req.TotalDiscountPrice = o1.TotalDiscountPrice;
                    //req.TotalVoucherDiscountPrice = o1.TotalVoucherDiscountPrice;
                    transactionOrder.Commit();

                    GetExtenalReturnOrderAPI20 api20 = _ecOrderReturnService.GetAPI20(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                    //ResponseMsg = "訂單成立成功";
                    code = 200;
                    result.Add("code", code);
                    result.Add("returnOrderNo", order.OrderNo);
                    _logger.LogWarning("訂單成立成功");
                    return result;
                }
                else
                {
                    transactionOrder.Rollback();
                    //ResponseMsg = "系統錯誤-訂單未建立成功";
                    code = 815;
                    _logger.LogWarning("系統錯誤-訂單未建立成功");
                    result.Add("code", code);
                    return result;
                }
            }
            catch (Exception ex)
            {
                transactionOrder.Rollback();
                code = 815;
                _logger.LogWarning("系統錯誤-訂單未建立成功");
                result.Add("code", code);
                return result;
            }

        }

        // 線上換貨
        public async Task<Dictionary<string, object>> ExchangeEcOrderAsync(SimplDbContext dbContext, User u, Order returnOrder, ReturnOrderForm form)
        {
            _logger.LogInformation("換貨訂單開始");
            string execDesc = "線上換貨";
            var result = new Dictionary<string, object>();

            int code = 0;

            //取得或建立OrderNo流水號
            DateTime now = DateTime.Now;
            DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
            int orderNumber = await UpdateOrderNumber(dbContext, SimplConstants.ORDER_NUMBER_ECEXG, today, await _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.ORDER_NUMBER_ECEXG) && x.Date == today).FirstOrDefaultAsync());
            string orderNo = string.Format("{0}{1}{2:00}{3:00}{4:0000}", u.IsVip ? SimplConstants.VIP_ORDER_NUMBER_ECEXG : SimplConstants.ORDER_NUMBER_ECEXG, (now.Year - 1911), now.Month, now.Day, orderNumber);

            _logger.LogInformation($"{execDesc}確認點，訂單流水號:{orderNo}");

            decimal totalPrice = 0;
            decimal totalPayment = 0;
            decimal totalMilitaryPoints = 0;
            //計算退貨商品金額及點數
            //_logger.LogInformation("計算退貨商品金額及點數");
            //foreach (var item in form.ProductDetailList)
            //{
            //    var rList = _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id && x.ProductId == item.ProductId).OrderByDescending(x => x.DetailTotalMilitaryPoints).ToList();
            //    for (int i = 0; i < item.Quantity; i++)
            //    {
            //        totalPrice = totalPrice - rList[i].DetailTotalPrice;
            //        totalPayment = totalPayment - rList[i].DetailTotalPayment;
            //        totalMilitaryPoints = totalMilitaryPoints - rList[i].DetailTotalMilitaryPoints;
            //    }
            //}

            var order = new Order
            {
                CustomerId = u.Id,
                CreatedOn = now,
                CreatedById = u.Id,
                LatestUpdatedOn = now,
                LatestUpdatedById = u.Id,
                ShippingMethod = 2,
                PosStoreNo = null,
                BuyerName = null,
                BuyerEmail = null,
                BuyerMobile = null,
                BuyerAddress = null,
                ReceiverName = form.ReturnName,
                ReceiverMobile = form.ReturnMobile,
                ReceiverAddress = form.ReturnAddress,
                ReceiverLocalPhone = form.ReturnPhone,
                PaymentMethod = 0,
                PaymentTime = now,
                //OrderNote = form.OrderNote,
                OrderNo = orderNo,
                OrderSource = 1,
                OrderStatus = (int)OrderStatusExchange.PendingPayment,
                OrderType = 0,
                OriginalEcOrderNo = returnOrder.OrderNo,
                TotalProductAmount = totalPrice,
                TotalMilitaryPoints = totalMilitaryPoints,
                TotalPayment = totalPayment,
                FirstOrderNo = returnOrder.FirstOrderNo,
                //必填項目但暫不使用
                TransactionType = 3,
                PaymentFeeAmount = 0,
                ShippingFeeAmount = 0,
                DiscountAmount = 0,
                SubTotal = 0,
                SubTotalWithDiscount = 0,
                ShippingAddressId = 0,
                BillingAddressId = 0,
                IsMasterOrder = false
            };

            _orderRepository.Add(order);
            _orderRepository.SaveChanges();
            _logger.LogInformation("換貨訂單成立");

            var o1 = _orderRepository.Query().Where(x => x.OrderNo == order.OrderNo).FirstOrDefault();
            if (o1 != null)
            {
                int qCount = 1; //訂單商品明細的 DetailSortNo
                foreach (OrderReturnProductDetail returnProduct in form.ProductDetailList)
                {
                    var pr = _productRepository.Query().Where(x => x.Id == returnProduct.ProductId).FirstOrDefault();

                    //確認商品
                    if (pr == null)
                    {
                        code = 803;
                        result.Add("code", code);
                        return result;
                    }
                    else
                    {
                        //修改舊的訂單明細
                        var orderProductDetailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id && x.ProductId == returnProduct.ProductId && x.IsReturn == false).OrderByDescending(x => x.DetailTotalMilitaryPoints).ToList();
                        int q = returnProduct.Quantity; //訂單商品數量
                        foreach (OrderProductDetail originalDetail in orderProductDetailList)
                        {
                            if (q == 0)
                            {
                                break;
                            }
                            //返修訂單 IsReturn = true IsExchange = true orderType = 2
                            originalDetail.IsReturn = true;
                            originalDetail.IsExchange = true;
                            _orderProductDetailRepository.SaveChanges();

                            OrderProductDetail opd = new OrderProductDetail
                            {
                                DetailSortNo = qCount,
                                OriginalOPDId = originalDetail.Id,
                                OrderId = o1.Id,
                                ProductId = originalDetail.ProductId,
                                ProductBarCode = originalDetail.ProductBarCode,
                                ProductName = originalDetail.ProductName,
                                SalePrice = originalDetail.SalePrice,
                                SaleQuantity = 1,
                                DetailTotalPayment = 0,
                                DetailTotalPrice = 0,
                                DetailTotalMilitaryPoints = 0,
                                IsReturn = false,
                                LogisticsStatusCode = (int)OrderStatusExchange.PendingPayment,
                                ReturnReason = returnProduct.ReturnReason
                            };
                            _orderProductDetailRepository.Add(opd);

                            //OrderProductDetail copd = new OrderProductDetail
                            //{
                            //    DetailSortNo = qCount,
                            //    OriginalOPDId = originalDetail.Id,
                            //    OrderId = o1.Id,
                            //    ProductId = originalDetail.ProductId,
                            //    ProductBarCode = originalDetail.ProductBarCode,
                            //    ProductName = originalDetail.ProductName,
                            //    SalePrice = originalDetail.SalePrice,
                            //    SaleQuantity = 1,
                            //    DetailTotalPayment = originalDetail.DetailTotalPayment * -1,
                            //    DetailTotalPrice = originalDetail.SalePrice * -1,
                            //    DetailTotalMilitaryPoints = originalDetail.DetailTotalMilitaryPoints * -1,
                            //    IsReturn = false,
                            //    LogisticsStatusCode = 310,
                            //};
                            //_orderProductDetailRepository.Add(copd);
                            _orderProductDetailRepository.SaveChanges();
                            _logger.LogInformation("換貨訂單明細成立");
                            q--;
                        }
                        qCount++;
                    }
                }
                _logger.LogWarning("OrderProductDetail訂單建立完成");

                // 建立訂單物流明細
                var orderLogisticsDetail301 = new OrderLogisticsDetail();
                orderLogisticsDetail301.OrderId = o1.Id;
                orderLogisticsDetail301.LogisticsStatusCode = (int)OrderStatusExchange.PendingPayment;
                orderLogisticsDetail301.LogisticsTime = DateTime.Now;

                _orderLogisticsDetailRepository.Add(orderLogisticsDetail301);
                _orderLogisticsDetailRepository.SaveChanges();
                _logger.LogWarning("訂單物流明細建立完成");

                //換貨訂單通知訊息建立
                OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                {
                    UserId = u.Id,
                    OrderNo = o1.OrderNo,
                    Class = 5,
                    IsEmail = true,
                    IsPush = true,
                    IsRightNow = true,
                    IsSms = true,
                    ScheduledDate = DateTime.Now
                };
                if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                {
                    _logger.LogInformation("換貨訂單通知訊息建立成功");
                }
                else
                {
                    _logger.LogWarning("換貨訂單通知訊息建立失敗");
                }

                //換貨貨訂單建立成功後，檢查原訂單的商品明細，是否有退貨或換貨的商品，變更原訂單的AlterStatus
                //Orders_Order AlterStatus 1.退貨 2.換貨 3.退貨且換貨 4.返修
                int returnCount = 0; //退貨商品數量
                int exchangeCount = 0; //換貨商品數量
                var orderDetailProductList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == returnOrder.Id).ToListAsync();
                if (orderDetailProductList.Count > 0)
                {
                    //讀取每個商品明細，判斷是否是退貨或換貨
                    foreach (var item in orderDetailProductList)
                    {
                        if (item.IsReturn && item.IsExchange == true)
                        {
                            //IsReturn = true AND IsExchange = true 換貨商品數量+1
                            exchangeCount += 1;
                        }
                        else if (item.IsReturn)
                        {
                            //IsReturn = true 退貨商品數量+1
                            returnCount += 1;
                        }
                    }
                    if (returnCount > 0 && exchangeCount > 0)
                    {
                        //有退貨商品且有換貨商品
                        returnOrder.AlterStatus = 3;
                    }
                    else if (returnCount > 0)
                    {
                        //只有退貨商品
                        returnOrder.AlterStatus = 1;
                    }
                    else if (exchangeCount > 0)
                    {
                        //只有換貨商品
                        returnOrder.AlterStatus = 2;
                    }
                }
                _orderRepository.SaveChanges();

                var detaiExchangelList = _orderProductDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();
                //List<EcOrderReturnProductDetailList> allReturnProductDetail = new List<EcOrderReturnProductDetailList>();
                List<EcOrderExchangeProductDetail> allExchangeProductDetail = new List<EcOrderExchangeProductDetail>();
                var UserData = _userRepository.Query().Where(x => x.Id == o1.CustomerId).FirstOrDefault();
                //for (int i = 0; i < detaiReturnlList.Count; i++)
                //{
                //    EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                //    productDetail.OriginalOrderDetailNo = i + 1;
                //    productDetail.ProductBarCode = detaiReturnlList[i].ProductBarCode;
                //    productDetail.ProductName = detaiReturnlList[i].ProductName;
                //    productDetail.SalePrice = detaiReturnlList[i].SalePrice;
                //    productDetail.ReturnQuantity = detaiReturnlList.Count;
                //    productDetail.ReturnDetailTotalPrice = detaiReturnlList[i].DetailTotalPayment;
                //    productDetail.ReturnDetailTotalMilitaryPoints = detaiReturnlList[i].DetailTotalMilitaryPoints;
                //    allReturnProductDetail.Add(productDetail);
                //}
                for (int i = 0; i < detaiExchangelList.Count; i++)
                {
                    var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detaiExchangelList[i].OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();

                    EcOrderExchangeProductDetail productDetail = new EcOrderExchangeProductDetail();
                    productDetail.OrderDetailNo = detaiExchangelList[i].DetailSortNo;
                    productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno; ;
                    productDetail.ProductBarCode = detaiExchangelList[i].ProductBarCode;
                    productDetail.ProductName = detaiExchangelList[i].ProductName;
                    productDetail.SalePrice = detaiExchangelList[i].SalePrice;
                    productDetail.SaleQuantity = detaiExchangelList[i].SaleQuantity;
                    productDetail.DetailTotalPrice = detaiExchangelList[i].DetailTotalPrice;
                    productDetail.DetailTotalPayment = detaiExchangelList[i].DetailTotalPayment;
                    productDetail.DetailTotalMilitaryPoints = detaiExchangelList[i].DetailTotalMilitaryPoints;
                    allExchangeProductDetail.Add(productDetail);
                }

                EcOrderExchangeViewModel ecOrderExchangeViewModel = new EcOrderExchangeViewModel();
                ecOrderExchangeViewModel.EcExchangeOrderNo = o1.OrderNo;
                ecOrderExchangeViewModel.OrderType = o1.OrderType;
                ecOrderExchangeViewModel.OrderTime = o1.CreatedOn.DateTime;
                ecOrderExchangeViewModel.OriginalOrderNo = o1.OriginalEcOrderNo;
                ecOrderExchangeViewModel.OrderNote = o1.OrderNote;
                ecOrderExchangeViewModel.ReturnAndExchangeCount = 0;
                ecOrderExchangeViewModel.TotalProductAmount = o1.TotalProductAmount;
                ecOrderExchangeViewModel.TotalPayment = o1.TotalPayment;
                ecOrderExchangeViewModel.TotalMilitaryPoints = o1.TotalMilitaryPoints;
                ecOrderExchangeViewModel.ShippingFeeOriginalPrice = o1.ShippingFeeOriginalPrice;
                ecOrderExchangeViewModel.ShippingFeeDiscountPrice = o1.ShippingFeeDiscountPrice;
                ecOrderExchangeViewModel.ShippingFee = o1.ShippingFee;
                ecOrderExchangeViewModel.PaymentMethod = o1.PaymentMethod;
                ecOrderExchangeViewModel.PaymentTime = o1.PaymentTime;
                ecOrderExchangeViewModel.CreditCardInstallmentTerm = o1.CreditCardInstallmentTerm;
                ecOrderExchangeViewModel.CreditCardFirst6Digits = o1.CreditCardFirst6Digits;
                ecOrderExchangeViewModel.CreditCardLast4Digits = o1.CreditCardLast4Digits;
                ecOrderExchangeViewModel.CreditCardInstitution = o1.CreditCardInstitution;
                ecOrderExchangeViewModel.InvoiceNo = o1.InvoiceNo;
                ecOrderExchangeViewModel.InvoiceAmount = o1.InvoiceAmount;
                ecOrderExchangeViewModel.InvoiceType = o1.InvoiceType;
                ecOrderExchangeViewModel.InvoiceTime = o1.InvoiceTime;
                ecOrderExchangeViewModel.InvoiceUniformNumbers = o1.InvoiceUniformNumbers;
                ecOrderExchangeViewModel.InvoiceTitle = o1.InvoiceTitle;
                ecOrderExchangeViewModel.InvoiceMobileCarrierNumber = o1.InvoiceMobileCarrierNumber;
                ecOrderExchangeViewModel.InvoiceDonate = o1.InvoiceDonate;
                ecOrderExchangeViewModel.ShippingMethod = o1.ShippingMethod;
                ecOrderExchangeViewModel.StoreNo = o1.StoreNo;
                ecOrderExchangeViewModel.MilitaryNumber = UserData.MilitaryNumber;
                ecOrderExchangeViewModel.Nickname = UserData.Nickname;
                ecOrderExchangeViewModel.ReceiverName = o1.ReceiverName;
                ecOrderExchangeViewModel.ReceiverMobile = o1.ReceiverMobile;
                ecOrderExchangeViewModel.ReceiverAddress = o1.ReceiverAddress;
                ecOrderExchangeViewModel.ReceiverAddressIsElevator = o1.ReceiverAddressIsElevator;
                ecOrderExchangeViewModel.EcOrderExchangeProductDetailList = allExchangeProductDetail;
                //ecOrderExchangeViewModel.EcOrderReturnProductDetailList = allReturnProductDetail;

                var api22 = _ecOrderExchangeService.GetAPI22(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, ecOrderExchangeViewModel);

                //ResponseMsg = "訂單成立成功";
                code = 200;
                result.Add("code", code);
                result.Add("exchangeOrderNo", order.OrderNo);
                _logger.LogWarning("訂單成立成功", new { form });
                return result;
            }
            else
            {
                //ResponseMsg = "系統錯誤-訂單未建立成功";
                code = 815;
                _logger.LogWarning("系統錯誤-訂單未建立成功", new { form });
                result.Add("code", code);
                return result;
            }
        }

        // 線上返修
        public async Task<Dictionary<string, object>> RepairEcOrderAsync(SimplDbContext dbContext, User u, Order repairOrder, RepairOrderForm form)
        {
            _logger.LogInformation("返修訂單開始");
            var result = new Dictionary<string, object>();

            int code = 0;

            string execDesc = "線上返修";

            //取得或建立OrderNo流水號
            DateTime now = DateTime.Now;
            DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
            int orderNumber = await UpdateOrderNumber(dbContext, SimplConstants.ORDER_NUMBER_ECEXG, today, await _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.ORDER_NUMBER_ECEXG) && x.Date == today).FirstOrDefaultAsync());
            string orderNo = string.Format("{0}{1}{2:00}{3:00}{4:0000}", u.IsVip ? SimplConstants.VIP_ORDER_NUMBER_ECEXG : SimplConstants.ORDER_NUMBER_ECEXG, (now.Year - 1911), now.Month, now.Day, orderNumber);
            _logger.LogInformation($"{execDesc}確認點，訂單流水號:{orderNo}");

            decimal totalPrice = 0;
            decimal totalPayment = 0;
            decimal totalMilitaryPoints = 0;
            bool isMeasureType5 = repairOrder.OrderMeasrueType == "5";

            var order = new Order
            {
                CustomerId = u.Id,
                CreatedOn = now,
                CreatedById = u.Id,
                LatestUpdatedOn = now,
                LatestUpdatedById = u.Id,
                ShippingMethod = 1,
                PosStoreNo = null,
                BuyerName = null,
                BuyerEmail = null,
                BuyerMobile = null,
                BuyerAddress = null,
                ReceiverName = form.ReturnName,
                ReceiverMobile = form.ReturnMobile,
                ReceiverAddress = form.ReturnAddress,
                ReceiverLocalPhone = form.ReturnPhone,
                PaymentMethod = 0,
                PaymentTime = null,
                //OrderNote = form.OrderNote,
                OrderNo = orderNo,
                OrderSource = 1,
                OrderStatus = 301,
                OrderType = 2,
                OriginalEcOrderNo = repairOrder.OrderNo,
                TotalProductAmount = totalPrice,
                TotalMilitaryPoints = totalMilitaryPoints,
                TotalPayment = totalPayment,
                StoreNo = repairOrder.StoreNo,
                PC_RSId = form.PC_RSId,
                MeasurementsStoreNo = repairOrder.StoreNo,
                FirstOrderNo = repairOrder.FirstOrderNo,
                IsCurrentSize = false,
                TransactionType = 3,
                OrderMeasrueType = repairOrder.OrderMeasrueType,
                ReservationTime = form.ReturnDate,
                //必填項目但暫不使用
                PaymentFeeAmount = 0,
                ShippingFeeAmount = 0,
                DiscountAmount = 0,
                SubTotal = 0,
                SubTotalWithDiscount = 0,
                ShippingAddressId = 0,
                BillingAddressId = 0,
                IsMasterOrder = false
            };

            //量身時段
            var reservationSetting = _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == form.PC_RSId).FirstOrDefault();
            if (reservationSetting != null)
            {
                order.ReservationTime = reservationSetting.StartTime;
                //找PC_Id查詢PhysicalChannel.StoreNo放到order.MeasurementsStoreNo
                var pc = _physicalChannelRepository.Query().Where(x => x.Id == reservationSetting.PC_Id).FirstOrDefault();
                if (pc != null)
                {
                    order.MeasurementsStoreNo = pc.StoreNo;
                }
                reservationSetting.ReservationQty = reservationSetting.ReservationQty + 1;
            }
            else if (reservationSetting == null && order.OrderMeasrueType != "5")
            {
                code = 804;
                result.Add("code", code);
                return result;
            }

            _orderRepository.Add(order);
            _orderRepository.SaveChanges();
            _logger.LogInformation("返修訂單成立");

            var o1 = _orderRepository.Query().Where(x => x.OrderNo == order.OrderNo).FirstOrDefault();
            if (o1 != null)
            {
                int qCount = 1; //訂單商品明細的 DetailSortNo
                foreach (OrderReturnProductDetail returnProduct in form.ProductDetailList)
                {
                    var pr = _productRepository.Query().Where(x => x.Id == returnProduct.ProductId).FirstOrDefault();

                    //確認商品
                    if (pr == null)
                    {
                        code = 803;
                        result.Add("code", code);
                        return result;
                    }
                    else
                    {
                        //修改舊的訂單明細
                        var orderProductDetailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == repairOrder.Id && x.ProductId == returnProduct.ProductId && x.IsReturn == false).OrderByDescending(x => x.DetailTotalMilitaryPoints).ToList();
                        int q = returnProduct.Quantity; //訂單商品數量
                        foreach (OrderProductDetail originalDetail in orderProductDetailList)
                        {
                            if (q == 0)
                            {
                                break;
                            }
                            //返修訂單 IsReturn = true IsExchange = true orderType = 2
                            originalDetail.IsReturn = true;
                            originalDetail.IsExchange = true;
                            _orderProductDetailRepository.SaveChanges();

                            OrderProductDetail opd = new OrderProductDetail
                            {
                                DetailSortNo = qCount,
                                OriginalOPDId = originalDetail.Id,
                                OrderId = o1.Id,
                                ProductId = originalDetail.ProductId,
                                ProductBarCode = originalDetail.ProductBarCode,
                                ProductName = originalDetail.ProductName,
                                SalePrice = originalDetail.SalePrice,
                                SaleQuantity = 1,
                                DetailTotalPayment = 0,
                                DetailTotalPrice = 0,
                                DetailTotalMilitaryPoints = 0,
                                IsReturn = false,
                                LogisticsStatusCode = 301,
                                ReturnReason = returnProduct.ReturnReason,
                                MeasurementsNote = originalDetail.MeasurementsNote,
                                OrderDetailNote = originalDetail.OrderDetailNote
                            };
                            _orderProductDetailRepository.Add(opd);

                            _orderProductDetailRepository.SaveChanges();
                            _logger.LogInformation("返修訂單明細成立");
                            q--;
                        }
                        qCount++;
                    }
                }
                _logger.LogWarning("OrderProductDetail訂單建立完成");

                // 建立訂單物流明細
                var orderLogisticsDetail = new OrderLogisticsDetail();
                orderLogisticsDetail.OrderId = o1.Id;
                orderLogisticsDetail.LogisticsStatusCode = 301;
                orderLogisticsDetail.LogisticsTime = DateTime.Now;

                _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                _orderLogisticsDetailRepository.SaveChanges();
                _logger.LogWarning("訂單物流明細建立完成");

                //返修訂單通知訊息建立
                OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                {
                    UserId = u.Id,
                    OrderNo = o1.OrderNo,
                    Class = 6,
                    IsEmail = true,
                    IsPush = true,
                    IsRightNow = true,
                    IsSms = true,
                    ScheduledDate = DateTime.Now
                };
                if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                {
                    _logger.LogInformation("返修訂單通知訊息建立成功");
                }
                else
                {
                    _logger.LogWarning("返修訂單通知訊息建立失敗");
                }

                //返修訂單建立成功後，檢查原訂單的商品明細，變更原訂單的AlterStatus
                //Orders_Order AlterStatus 1.退貨 2.換貨 3.退貨且換貨 4.返修
                //返修商品不會有退貨商品
                int exchangeCount = 0; //換貨商品數量
                var orderDetailProductList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == repairOrder.Id).ToListAsync();
                if (orderDetailProductList.Count > 0)
                {
                    //讀取每個商品明細，判斷是否是退貨或換貨
                    foreach (var item in orderDetailProductList)
                    {
                        if (item.IsReturn && item.IsExchange == true)
                        {
                            //IsReturn = true AND IsExchange = true 返修商品數量+1
                            exchangeCount += 1;
                        }
                    }
                    if (exchangeCount > 0)
                    {
                        //只有返修商品
                        repairOrder.AlterStatus = 4;
                    }
                }
                _orderRepository.SaveChanges();

                var detaiExchangelList = _orderProductDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();
                //List<EcOrderReturnProductDetailList> allReturnProductDetail = new List<EcOrderReturnProductDetailList>();
                List<EcOrderExchangeProductDetail> allExchangeProductDetail = new List<EcOrderExchangeProductDetail>();
                var UserData = _userRepository.Query().Where(x => x.Id == o1.CustomerId).FirstOrDefault();
                //for (int i = 0; i < detaiReturnlList.Count; i++)
                //{
                //    EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                //    productDetail.OriginalOrderDetailNo = i + 1;
                //    productDetail.ProductBarCode = detaiReturnlList[i].ProductBarCode;
                //    productDetail.ProductName = detaiReturnlList[i].ProductName;
                //    productDetail.SalePrice = detaiReturnlList[i].SalePrice;
                //    productDetail.ReturnQuantity = detaiReturnlList.Count;
                //    productDetail.ReturnDetailTotalPrice = detaiReturnlList[i].DetailTotalPayment;
                //    productDetail.ReturnDetailTotalMilitaryPoints = detaiReturnlList[i].DetailTotalMilitaryPoints;
                //    allReturnProductDetail.Add(productDetail);
                //}
                for (int i = 0; i < detaiExchangelList.Count; i++)
                {
                    var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detaiExchangelList[i].OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();
                    EcOrderExchangeProductDetail productDetail = new EcOrderExchangeProductDetail();
                    productDetail.OrderDetailNo = detaiExchangelList[i].DetailSortNo;
                    productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno;
                    productDetail.ProductBarCode = detaiExchangelList[i].ProductBarCode;
                    productDetail.ProductName = detaiExchangelList[i].ProductName;
                    productDetail.SalePrice = detaiExchangelList[i].SalePrice;
                    productDetail.SaleQuantity = detaiExchangelList[i].SaleQuantity;
                    productDetail.DetailTotalPrice = detaiExchangelList[i].DetailTotalPrice;
                    productDetail.DetailTotalPayment = detaiExchangelList[i].DetailTotalPayment;
                    productDetail.DetailTotalMilitaryPoints = detaiExchangelList[i].DetailTotalMilitaryPoints;
                    allExchangeProductDetail.Add(productDetail);
                }


                EcOrderExchangeViewModel ecOrderExchangeViewModel = new EcOrderExchangeViewModel();
                ecOrderExchangeViewModel.EcExchangeOrderNo = o1.OrderNo;
                ecOrderExchangeViewModel.OrderType = o1.OrderType;
                ecOrderExchangeViewModel.OrderTime = o1.CreatedOn.DateTime;
                ecOrderExchangeViewModel.OriginalOrderNo = o1.OriginalEcOrderNo;
                ecOrderExchangeViewModel.OrderNote = o1.OrderNote;
                ecOrderExchangeViewModel.ReturnAndExchangeCount = 0;
                ecOrderExchangeViewModel.TotalProductAmount = o1.TotalProductAmount;
                ecOrderExchangeViewModel.TotalPayment = o1.TotalPayment;
                ecOrderExchangeViewModel.TotalMilitaryPoints = o1.TotalMilitaryPoints;
                ecOrderExchangeViewModel.ShippingFeeOriginalPrice = o1.ShippingFeeOriginalPrice;
                ecOrderExchangeViewModel.ShippingFeeDiscountPrice = o1.ShippingFeeDiscountPrice;
                ecOrderExchangeViewModel.ShippingFee = o1.ShippingFee;
                ecOrderExchangeViewModel.PaymentMethod = o1.PaymentMethod;
                ecOrderExchangeViewModel.PaymentTime = o1.PaymentTime;
                ecOrderExchangeViewModel.CreditCardInstallmentTerm = o1.CreditCardInstallmentTerm;
                ecOrderExchangeViewModel.CreditCardFirst6Digits = o1.CreditCardFirst6Digits;
                ecOrderExchangeViewModel.CreditCardLast4Digits = o1.CreditCardLast4Digits;
                ecOrderExchangeViewModel.CreditCardInstitution = o1.CreditCardInstitution;
                ecOrderExchangeViewModel.InvoiceNo = o1.InvoiceNo;
                ecOrderExchangeViewModel.InvoiceAmount = o1.InvoiceAmount;
                ecOrderExchangeViewModel.InvoiceType = o1.InvoiceType;
                ecOrderExchangeViewModel.InvoiceTime = o1.InvoiceTime;
                ecOrderExchangeViewModel.InvoiceUniformNumbers = o1.InvoiceUniformNumbers;
                ecOrderExchangeViewModel.InvoiceTitle = o1.InvoiceTitle;
                ecOrderExchangeViewModel.InvoiceMobileCarrierNumber = o1.InvoiceMobileCarrierNumber;
                ecOrderExchangeViewModel.InvoiceDonate = o1.InvoiceDonate;
                ecOrderExchangeViewModel.ShippingMethod = o1.ShippingMethod;
                ecOrderExchangeViewModel.StoreNo = o1.StoreNo;
                ecOrderExchangeViewModel.MilitaryNumber = UserData.MilitaryNumber;
                ecOrderExchangeViewModel.Nickname = UserData.Nickname;
                ecOrderExchangeViewModel.ReceiverName = o1.ReceiverName;
                ecOrderExchangeViewModel.ReceiverMobile = o1.ReceiverMobile;
                ecOrderExchangeViewModel.ReceiverAddress = o1.ReceiverAddress;
                ecOrderExchangeViewModel.ReceiverAddressIsElevator = o1.ReceiverAddressIsElevator;
                ecOrderExchangeViewModel.EcOrderExchangeProductDetailList = allExchangeProductDetail;
                //ecOrderExchangeViewModel.EcOrderReturnProductDetailList = allReturnProductDetail;

                var api22 = _ecOrderExchangeService.GetAPI22(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, ecOrderExchangeViewModel);

                //ResponseMsg = "訂單成立成功";
                code = 200;
                result.Add("code", code);
                result.Add("exchangeOrderNo", order.OrderNo);
                _logger.LogWarning("訂單成立成功", new { form });
                return result;
            }
            else
            {
                //ResponseMsg = "系統錯誤-訂單未建立成功";
                code = 815;
                _logger.LogWarning("系統錯誤-訂單未建立成功", new { form });
                result.Add("code", code);
                return result;
            }
        }

        // 取得物流狀態紀錄
        public List<OrderLogisticsDetail> GetLogisticsDetailList(long orderId)
        {
            var detailList = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == orderId).OrderBy(x => x.LogisticsTime).ThenBy(x => x.LogisticsStatusCode).ToList();

            return detailList;
        }

        public bool UpOrderScore(OrderScoreForm form)
        {
            bool allowReturn = false;
            var OrderData = _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefault();
            if (!string.IsNullOrEmpty(Convert.ToString(OrderData.OrderScoreTime)))
            {
                return allowReturn;
            }
            if (OrderData != null)
            {
                OrderData.OrderScore = form.OrderScore;
                OrderData.OrderScoreTime = DateTime.Now;
                OrderData.OrderScoreReason = form.Reason;

                _orderRepository.SaveChanges();

                allowReturn = true;
            }

            return allowReturn;
        }

        public bool UpOrderMeasurementsDataConfirmStatus(OrderMeasurementsDataConfirmStatusForm form)
        {
            string execDesc = "更新量身確認狀態(Service)";
            _logger.LogInformation($"{execDesc}開始，參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            bool allowReturn = false;
            try
            {
                var OrderData = _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefault();
                if (OrderData != null)
                {
                    OrderData.MeasurementsDataConfirmStatus = form.MeasurementsDataConfirmStatus;
                    OrderData.MeasurementsDataConfirmTime = DateTime.Now;

                    _orderRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}成功，資料庫儲存完成");
                    allowReturn = true;
                }
                else
                {
                    _logger.LogInformation($"{execDesc}失敗，查無訂單");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生錯誤");
                _logger.LogError(ex.InnerException, $"{execDesc}失敗，發生錯誤(InnerException)");
            }

            return allowReturn;
        }

        public void cancelOrderMilitaryPointsAdjustmentRecord(User user, Order order)
        {
            string execDesc = "點數退還作業";
            int originalPoints = user.AvailableMilitaryPoints ?? 0;
            int? OriginalBonus = user.AvailableBonus != null ? user.AvailableBonus : 0;
            int? OriginalVoucher = user.AvailableVoucher != null ? user.AvailableVoucher : 0;
            int resultPoints = default;
            int? ResultBonus = OriginalBonus + (int)order.TotalBonus;
            int? ResultVoucher = OriginalVoucher + (int)order.TotalVoucherDiscountPrice;
            bool isMilitaryOrder = Regex.Match(Convert.ToString(order.OrderType), "^[1-3]$").Success;
            DateTime now = DateTime.Now;

            // UserPointsSummary 所用到的變數
            var oriOrderUps = order.UserPointsSummaryId != null ? _userPointsSummaryService.GetById(order.UserPointsSummaryId.Value) : null;
            long? oriOrderUpsId = oriOrderUps != null ? oriOrderUps.Id : null;
            var currentUps = _userPointsSummaryService.GetByValid(user.Id, now);
            int redeemedPoints = 0, modificationPoints = 0, specialPoint = 0;
            int currentModificationPoints = 0, currentSpecialPoints = 0;

            var systemValue = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.CAN_NOT_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canNotUseMilitaryPointMemberList = systemValue != null
                ? systemValue.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();
            var systemValue1 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canUseMilitaryPointMemberList = systemValue1 != null
                ? systemValue1.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();

            //軍品訂單 退還核配點數，非軍品 退還紅利點數
            if (isMilitaryOrder)
            {
                if (now.Year == order.CreatedOn.Year)
                {
                    user.AvailableMilitaryPoints = user.AvailableMilitaryPoints + (int)order.TotalMilitaryPoints;
                    MilitaryPoints_AdjustmentRecord mpadr = new MilitaryPoints_AdjustmentRecord
                    {
                        CustomerNo = user.Id.ToString(),
                        PointsYear = now.Year,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                        IsAdd = true,
                        AdjustmentMemo = order.FirstOrderNo,
                        OrderNo = order.OrderNo,
                        AdjustmentPoints = (int)order.TotalMilitaryPoints,
                        OriginalPoints = originalPoints,
                        ResultPoints = user.AvailableMilitaryPoints,
                        LatestUpdatedById = user.Id,
                        LatestUpdatedOn = now,
                        UserPointsSummaryId = oriOrderUpsId
                    };
                    _MilitaryPointsAdjustmentRecordRepository.Add(mpadr);
                    var (isExecute, specialPoints, specialAdj) = _militaryPointsService.ExecuteMilitaryPointsSpecialAdjustment(ref user, now, now.Year - 1911, (int)order.TotalMilitaryPoints, "CANCELORDER", order.OrderNo);
                    if (specialAdj != null)
                    {
                        specialAdj.UserPointsSummaryId = oriOrderUpsId;
                    }
                    _logger.LogInformation($"userid:{user.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                    int adjPoints = (user.AvailableMilitaryPoints ?? 0) - originalPoints;
                    _ecOrderReturnService.ReturnMilitaryPoints(ref user, adjPoints, ref resultPoints, ref originalPoints);
                    #region 點數異動紀錄
                    _logger.LogInformation($"{execDesc}開始，訂單成立日期年份和當前時間年份相同，退還點數給使用者，並更新點數紀錄");
                    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}確認點，退還點數紀錄:{JsonConvert.SerializeObject(mpadr, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    #endregion

                    //退點更新ups
                    redeemedPoints += (int)order.TotalMilitaryPoints;

                    if (canNotUseMilitaryPointMemberList.Contains(user.MemberType.Value))
                    {
                        #region 若為退伍軍人，將公費點數退伍凍結
                        _ecOrderReturnService.ReturnMilitaryPoints(ref user, (int)order.TotalMilitaryPoints * -1, ref resultPoints, ref originalPoints);

                        MilitaryPoints_AdjustmentRecord mpadrt = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = user.Id.ToString(),
                            PointsYear = now.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE, // 異動來源-退伍凍結
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = (int)order.TotalMilitaryPoints,
                            OriginalPoints = originalPoints,
                            ResultPoints = resultPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrt);

                        modificationPoints -= (int)order.TotalMilitaryPoints;
                        #endregion
                    }

                    #region 軍校生轉現役軍人 退還點數要轉專案發點 
                    if (oriOrderUps.MemberType == MemberTypeConstants.TYPE_CADET && user.MemberType.Value == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
                    {
                        //軍校生 專案扣點
                        MilitaryPoints_AdjustmentRecord mpadrt1 = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = order.CustomerId.ToString(),
                            PointsYear = order.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = (int)order.TotalMilitaryPoints,
                            OriginalPoints = resultPoints,
                            ResultPoints = originalPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrt1);

                        //現役軍人 專案發點
                        MilitaryPoints_AdjustmentRecord mpadrt2 = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = order.CustomerId.ToString(),
                            PointsYear = order.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                            IsAdd = true,
                            AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = (int)order.TotalMilitaryPoints,
                            OriginalPoints = originalPoints,
                            ResultPoints = resultPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = currentUps != null ? currentUps.Id : null
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrt2);

                        //計算ups
                        specialPoint -= (int)order.TotalMilitaryPoints;
                        currentSpecialPoints += (int)order.TotalMilitaryPoints;
                    }
                    #endregion

                    if (canUseMilitaryPointMemberList.Contains(user.MemberType.Value) && ((user.IsCommissioning.HasValue && !user.IsCommissioning.Value) || user.IsPaused))
                    {
                        #region 若為專案暫停，將公費點數專案暫停收回
                        _ecOrderReturnService.ReturnMilitaryPoints(ref user, (int)order.TotalMilitaryPoints * -1, ref resultPoints, ref originalPoints);
                        // 留停則收回
                        MilitaryPoints_AdjustmentRecord mpadrBack = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = user.Id.ToString(),
                            PointsYear = now.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_PAUSE_TO_ZERO,
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.EDIT_TYPE_PAUSE_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = (int)order.TotalMilitaryPoints,
                            OriginalPoints = originalPoints,
                            ResultPoints = resultPoints,
                            LatestUpdatedById = user.Id,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = currentUps != null ? currentUps.Id : null
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrBack);
                        _logger.LogInformation($"{execDesc}確認點，留職停薪收回點數紀錄:{JsonConvert.SerializeObject(mpadrBack, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                        if (oriOrderUps != null)
                        {
                            if (oriOrderUps.Id != currentUps.Id)
                            {
                                currentModificationPoints -= (int)order.TotalMilitaryPoints;
                            }
                            else
                            {
                                modificationPoints -= (int)order.TotalMilitaryPoints;
                            }
                        }
                        #endregion
                    }

                    #region 更新 使用者點數摘要
                    if (oriOrderUps != null)
                    {
                        _logger.LogInformation($"{execDesc}確認點，更新使用者摘要開始");

                        if(currentUps != null)
                        {
                            if (oriOrderUps.Id != currentUps.Id)
                            {
                                //軍校生轉現役軍人
                                while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                                {
                                    oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                                }
                                oriOrderUps.RedeemedPoints += redeemedPoints;
                                oriOrderUps.ModificationPoints += modificationPoints;
                                oriOrderUps.SpecialPoints += specialPoint;
                                oriOrderUps.AvailablePoints = 0;
                                oriOrderUps.LatestUpdatedOn = now;
                                oriOrderUps.LatestUpdatedById = user.Id;

                                while (!_userPointsSummaryService.CheckVersion(currentUps))
                                {
                                    currentUps = _userPointsSummaryService.GetById(currentUps.Id);
                                }
                                currentUps.ModificationPoints += currentModificationPoints;
                                currentUps.SpecialPoints = currentUps.SpecialPoints + currentSpecialPoints + specialPoints;
                                currentUps.AvailablePoints = resultPoints;
                                currentUps.LatestUpdatedOn = now;
                                currentUps.LatestUpdatedById = user.Id;
                            }
                            else
                            {
                                //一般可使用公費點數的身分+專案凍結
                                while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                                {
                                    oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                                }

                                oriOrderUps.RedeemedPoints += redeemedPoints;
                                oriOrderUps.ModificationPoints += modificationPoints;
                                oriOrderUps.SpecialPoints = oriOrderUps.SpecialPoints + specialPoint + specialPoints;
                                oriOrderUps.AvailablePoints = resultPoints;
                                oriOrderUps.LatestUpdatedOn = now;
                                oriOrderUps.LatestUpdatedById = user.Id;
                            }
                        }
                        else
                        {
                            //身分為不能使用點數的身分
                            while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                            {
                                oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                            }

                            oriOrderUps.RedeemedPoints += redeemedPoints;
                            oriOrderUps.ModificationPoints += modificationPoints;
                            oriOrderUps.SpecialPoints = oriOrderUps.SpecialPoints + specialPoint + specialPoints;
                            oriOrderUps.AvailablePoints = resultPoints;
                            oriOrderUps.LatestUpdatedOn = now;
                            oriOrderUps.LatestUpdatedById = user.Id;
                        }
                        
                    }
                    else
                    {
                        _logger.LogWarning($"{execDesc}確認點，此訂單{order.OrderNo}沒有對應的使用者點數摘要");
                    }
                    _userPointSummaryRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}確認點，更新使用者摘要結束");
                    #endregion
                }
                else
                {
                    _logger.LogInformation($"{execDesc}開始，訂單成立日期年份和當前時間年份不同，不退還點數給使用者，僅更新點數紀錄");
                    MilitaryPoints_AdjustmentRecord returnRecord = new MilitaryPoints_AdjustmentRecord
                    {
                        CustomerNo = user.Id.ToString(),
                        PointsYear = order.CreatedOn.Year,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                        IsAdd = true,
                        AdjustmentMemo = order.FirstOrderNo,
                        OrderNo = order.OrderNo,
                        AdjustmentPoints = (int)order.TotalMilitaryPoints,
                        OriginalPoints = originalPoints,
                        ResultPoints = resultPoints,
                        LatestUpdatedById = user.Id,
                        LatestUpdatedOn = now,
                        UserPointsSummaryId = oriOrderUpsId
                    };
                    _MilitaryPointsAdjustmentRecordRepository.Add(returnRecord);
                    _logger.LogInformation($"{execDesc}結束，退還點數紀錄:{JsonConvert.SerializeObject(returnRecord, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    // 如果退伍不年末清零
                    if (canNotUseMilitaryPointMemberList.Contains(user.MemberType.Value))
                    {
                        //建立公費點數異動紀錄
                        MilitaryPoints_AdjustmentRecord Reclaim = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = order.CustomerId.ToString(),
                            OrderNo = order.OrderNo,
                            PointsYear = order.CreatedOn.Year,
                            AdjustmentTime = now,
                            IsAdd = false,
                            AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                            AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                            OriginalPoints = resultPoints,
                            AdjustmentPoints = (int)order.TotalMilitaryPoints,
                            ResultPoints = originalPoints,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(Reclaim);
                        _logger.LogInformation($"{execDesc}結束，收回點數紀錄:{JsonConvert.SerializeObject(Reclaim, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    }
                    else
                    {
                        MilitaryPoints_AdjustmentRecord Reclaim = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = order.CustomerId.ToString(),
                            OrderNo = order.OrderNo,
                            PointsYear = order.CreatedOn.Year,
                            AdjustmentTime = now,
                            IsAdd = false,
                            AdjustmentSource = SimplConstants.MP_TYPE_YEAR_CLEAN,
                            AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC,
                            OriginalPoints = resultPoints,
                            AdjustmentPoints = (int)order.TotalMilitaryPoints,
                            ResultPoints = originalPoints,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(Reclaim);
                        _logger.LogInformation($"{execDesc}結束，收回點數紀錄:{JsonConvert.SerializeObject(Reclaim, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    }
                    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}結束，使用者原有:{originalPoints}點，退還使用者:{(int)order.TotalMilitaryPoints}點，收回:{(int)order.TotalMilitaryPoints}點，使用者現有:{originalPoints}點");
                }
            }
            else
            {
                if (order.TotalBonus > 0)
                {
                    _logger.LogInformation($"{execDesc}開始，退還紅利點數給使用者，並更新點數紀錄");
                    Bonus_AdjustmentRecord badr = new Bonus_AdjustmentRecord
                    {
                        UserId = user.Id,
                        BonusYear = now.Year,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.BONUS_TYPE_EC_ORDER,
                        IsAdd = true,
                        AdjustmentMemo = SimplConstants.BONUS_TYPE_EC_ORDER_DESC,
                        OrderNo = order.OrderNo,
                        AdjustmentBonus = (int)order.TotalBonus,
                        OriginalBonus = OriginalBonus,
                        ResultBonus = ResultBonus,
                        LatestUpdatedById = user.Id,
                        LatestUpdatedOn = now
                    };
                    _bonusAdjustmentRecordRepository.Add(badr);
                    _bonusAdjustmentRecordRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}確認點，退還紅利點數紀錄:{JsonConvert.SerializeObject(badr, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    //取消訂單後，需要把紅利點數退還給使用者 by Leo
                    user.AvailableBonus = ResultBonus;
                    _userRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}結束，使用者原有:{OriginalBonus}點，退還使用者:{(int)order.TotalBonus}點，使用者現有:{ResultBonus}點");
                }

                //退購物金
                if (order.TotalVoucherDiscountPrice > 0)
                {
                    _logger.LogInformation($"{execDesc}開始，退還購物金給使用者，並更新購物金紀錄");
                    Voucher_AdjustmentRecord voucher = new Voucher_AdjustmentRecord
                    {
                        UserId = user.Id,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.BONUS_TYPE_EC_ORDER,
                        IsAdd = true,
                        AdjustmentMemo = SimplConstants.BONUS_TYPE_EC_ORDER_DESC,
                        OrderNo = order.OrderNo,
                        AdjustmentVoucher = (int)order.TotalVoucherDiscountPrice,
                        OriginalVoucher = OriginalVoucher,
                        ResultVoucher = ResultVoucher,
                        LatestUpdatedById = user.Id,
                        LatestUpdatedOn = now
                    };
                    _voucherAdjustmentRecordRepository.Add(voucher);
                    _voucherAdjustmentRecordRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}確認點，退還購物金紀錄:{JsonConvert.SerializeObject(voucher, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    //取消訂單後，需要把購物金退還給使用者 by Leo
                    user.AvailableVoucher = ResultVoucher;
                    _userRepository.SaveChanges();
                    _logger.LogInformation($"{execDesc}結束，使用者原有:{OriginalBonus}點，退還使用者:{(int)order.TotalBonus}點，使用者現有:{ResultBonus}點");
                }
            }
        }

        public OrderAgent GetOrderAgent(long orderId)
        {
            return _orderAgentRepository.Query().Where(x => x.OrderId == orderId && x.PublishStatus.Value == 1).FirstOrDefault();
        }

        public bool AgentNoticeReq(AgentNoticeForm form, User user)
        {
            bool allowReturn = false;
            var OrderData = (from order in _orderRepository.Query()
                             where order.OrderNo == form.OrderNo
                             select order)
                 .FirstOrDefault();
            var AgentUserInfo = _userRepository.Query().Where(x => x.Id == form.NickNameId).FirstOrDefault();

            if (OrderData != null)
            {
                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//true
                bool isEmail = form.IsEmail;//true
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AGENT_NOTICE_REQ)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 3,
                    UserId = AgentUserInfo.Id,
                    Email = AgentUserInfo.Email,
                    PhoneNumber = AgentUserInfo.PhoneNumber,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = "/member/order/agentDetail?orderNo=" + form.OrderNo,
                    ClickUrl = "/member/order/agentDetail?orderNo=" + form.OrderNo,
                };
                if (form.Class == 1)
                {
                    messageLog.Title = "設定代領人";
                    messageLog.Content = $"{user.Nickname}已設定您為訂單代領人，訂單編號為{form.OrderNo}";
                }

                if (form.Class == 4)
                {
                    messageLog.Title = "取消訂單代領";
                    messageLog.Content = $"{user.Nickname}已取消設定您為訂單代領人，訂單編號為{form.OrderNo}";
                }
                _messageSendLogRepository.Add(messageLog);
                _messageSendLogRepository.SaveChanges();
                allowReturn = true;
            }
            return allowReturn;
        }

        public bool AgentNoticeResp(CustomerForm form, User user)
        {
            bool allowReturn = false;
            var OrderData = (from order in _orderRepository.Query()
                             where order.OrderNo == form.OrderNo
                             select order)
                 .FirstOrDefault();
            var CustomerUserInfo = _userRepository.Query().Where(x => x.Id == form.NickNameId).FirstOrDefault();
            string CustomerNickName = CustomerUserInfo.Nickname;

            if (OrderData != null)
            {
                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//true
                bool isEmail = form.IsEmail;//true
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AGENT_NOTICE_RESP)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 3,
                    UserId = CustomerUserInfo.Id,
                    Email = CustomerUserInfo.Email,
                    PhoneNumber = CustomerUserInfo.PhoneNumber,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = "/member/order/detail?orderNo=" + form.OrderNo,
                    ClickUrl = "/member/order/detail?orderNo=" + form.OrderNo,
                };

                if (form.Class == 2)
                {
                    messageLog.Title = "設定代領人回覆接受";
                    messageLog.Content = $"{user.Nickname}已接受成為代領人";
                }
                if (form.Class == 3)
                {
                    messageLog.Title = "設定代領人回覆拒絕";
                    messageLog.Content = $"{user.Nickname}已拒絕成為代領人";
                }

                _messageSendLogRepository.Add(messageLog);
                _messageSendLogRepository.SaveChanges();
                allowReturn = true;
            }
            return allowReturn;
        }

        public object QueryOrderListBackend(OrderQueryListBackendForm form)
        {
            // 備註：以下預設時間是為了查詢資料庫快一點，不要用null去跟資料庫要資料
            DateTimeOffset? start = new DateTime(2023, 1, 1);
            DateTimeOffset? end = DateTimeOffset.Now.Date.AddHours(23).AddMinutes(59).AddSeconds(59).AddMilliseconds(998);
            //DateTime? paymentStart = new DateTime(2023, 1, 1);
            //DateTime? paymentEnd = DateTime.Now.Date.AddDays(1);
            if (form != null && form.StartTime != null)
            {
                start = new DateTimeOffset(form.StartTime.Value);
            }
            if (form != null && form.EndTime != null)
            {
                end = new DateTimeOffset(form.EndTime.Value);
            }

            if (form?.CurrentPage > 0)
            {
                var userQuery = _userRepository.Query();

                // 如有填寫 UserMobile 先檢查
                if (!string.IsNullOrEmpty(form.UserMobile))
                {
                    userQuery = userQuery.Where(x => x.PhoneNumber == form.UserMobile);
                }

                // 如有填寫 MilitaryNumber 先檢查
                if (!string.IsNullOrEmpty(form.MilitaryNumber))
                {
                    userQuery = userQuery.Where(x => x.MilitaryNumber.Contains(form.MilitaryNumber));
                }

                // 如有填寫 Identity 先檢查
                if (form.Identity != -1)
                {
                    userQuery = userQuery.Where(x => x.MemberType == form.Identity);
                }

                // 如有填寫 IsInstructor 先檢查
                if (form.IsInstructor == 1 || form.IsInstructor == 2)
                {
                    bool Instructor = false;
                    if (form.IsInstructor == 1)
                    {
                        Instructor = true;
                    }
                    userQuery = userQuery.Where(x => x.IsInstructor == Instructor);
                }

                // 如有填寫 IsVip 先檢查
                if (form.IsVip == 1 || form.IsVip == 2)
                {
                    bool vip = false;
                    if (form.IsVip == 1)
                    {
                        vip = true;
                    }
                    userQuery = userQuery.Where(x => x.IsVip == vip);
                }

                // 沒有該使用者就不用繼續往下找
                if (!userQuery.Any())
                {
                    return new
                    {
                        List = new List<string>(),
                        TotalPages = 0,
                        TotalRecords = 0,
                        CurrentPage = form.CurrentPage
                    };
                }

                var orderQuery = _orderRepository.Query();

                // 將 訂單資訊 過濾出來
                orderQuery = orderQuery.Where(x => (string.IsNullOrEmpty(form.OrderNo) || x.OrderNo.Contains(form.OrderNo))
                        && (form.TransactionType == -1 || form.TransactionType == x.TransactionType)
                        && (start == null || x.CreatedOn > start)
                        && (end == null || x.CreatedOn <= end)
                        //&& (paymentStart == null || x.PaymentTime > paymentStart)
                        //&& (paymentEnd == null || x.PaymentTime <= paymentEnd)
                        && (form.OrderSource == -1 || form.OrderSource == x.OrderSource.Value)
                        && (form.OrderType == -1 || form.OrderType == x.OrderType)
                        && (form.OrderStatus == -1 || form.OrderStatus == x.OrderStatus)
                        && (form.PaymentMethod == -1 || form.PaymentMethod == x.PaymentMethod)
                        && (form.ShippingMethod == -1 || form.ShippingMethod == x.ShippingMethod)
                        && (string.IsNullOrEmpty(form.StoreNo) || x.StoreNo.Contains(form.StoreNo))
                        && (string.IsNullOrEmpty(form.PosStoreNo) || x.PosStoreNo.Contains(form.PosStoreNo))
                    );

                if (form != null && form.PaymentStartTime != null)
                {
                    //paymentStart = orm.PaymentStartTime.Value;
                    orderQuery = orderQuery.Where(x => x.PaymentTime >= form.PaymentStartTime.Value);
                }
                if (form != null && form.PaymentEndTime != null)
                {
                    //paymentEnd = form.PaymentEndTime.Value.AddDays(1);
                    orderQuery = orderQuery.Where(x => x.PaymentTime < form.PaymentEndTime.Value.AddDays(1));
                }

                // 接著過濾是否訂單明細裡面有該商品條碼(模糊查詢)
                if (!string.IsNullOrEmpty(form.ProductBarCode))
                {
                    orderQuery = orderQuery.Where(x => x.OrderProductDetailList.Any(f => f.ProductBarCode.Contains(form.ProductBarCode)));
                }

                // 接著過濾是否訂單明細裡面有該商品名稱(模糊查詢)
                if (!string.IsNullOrEmpty(form.ProductName))
                {
                    orderQuery = orderQuery.Where(x => x.OrderProductDetailList.Any(f => f.ProductName.Contains(form.ProductName)));
                }

                if (form.IsOrderByCreateOn.HasValue && form.IsOrderByCreateOn.Value)
                {
                    orderQuery = orderQuery.OrderByDescending(x => x.CreatedOn);
                }

                // 拿 訂單資訊 INNER JOIN 使用者
                var orderJoinUserQuery = orderQuery
                    .Join(userQuery,
                            order => order.CustomerId,
                            user => user.Id,
                            (order, user) => new
                            {
                                Order = order,
                                User = user
                            });

                // 接續上面查詢條件再 LEFT JOIN physicalChannel
                var leftJoinPhysicalChannelQuery = orderJoinUserQuery.GroupJoin(_physicalChannelRepository.Query(),
                            userAndOrderJoinResult => (userAndOrderJoinResult.Order.StoreNo ?? userAndOrderJoinResult.Order.PosStoreNo),
                            physicalChannel => physicalChannel.StoreNo,
                            (userAndOrderJoinResult, physicalChannel) => new
                            {
                                Order = userAndOrderJoinResult.Order,
                                User = userAndOrderJoinResult.User,
                                PhysicalChannel = physicalChannel
                            });

                // 將最後查詢結果導出
                var resultQuery = leftJoinPhysicalChannelQuery.SelectMany(
                        first => first.PhysicalChannel.DefaultIfEmpty(),
                        (first, second) => new
                        {
                            first.Order,
                            first.User,
                            PhysicalChannel = second ?? new PhysicalChannel.Models.PhysicalChannel()
                        })
                    .OrderByDescending(item => item.Order.CreatedOn);

                // 每頁顯示的記錄數
                var pageSize = form.ItemsPerPage;
                // 計算總記錄數
                var totalRecords = resultQuery.Count();
                // 計算總頁數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                // 計算要跳過的記錄數量
                var recordsToSkip = (form.CurrentPage - 1) * pageSize;
                // 執行分頁查詢
                var pageData = resultQuery.Skip(recordsToSkip).Take(pageSize).ToList();

                var mapping = pageData.Select((result, index) => new
                {
                    seqNumber = recordsToSkip + (index + 1),
                    id = result.Order.Id,
                    orderSource = result.Order.OrderSource,
                    storeNo = string.IsNullOrEmpty(result.Order.StoreNo) ?
                        string.Empty : $"{result.Order.StoreNo}-{result?.PhysicalChannel?.PC_Name}",
                    posStoreNo = string.IsNullOrEmpty(result.Order.PosStoreNo) ?
                        string.Empty : $"{result.Order.PosStoreNo}-{result?.PhysicalChannel?.PC_Name}",
                    orderType = result.Order.OrderType,
                    transactionType = result.Order.TransactionType,
                    createdOn = result.Order.CreatedOn,
                    latestUpdatedOn = result.Order.LatestUpdatedOn,
                    orderNo = result.Order.OrderNo,
                    orderStatus = result.Order.OrderStatus,
                    shippingMethod = result.Order.ShippingMethod,
                    militaryNumber = result.User.MilitaryNumber,
                    phoneNumber = result.User.PhoneNumber,
                    paymentMethod = result.Order.PaymentMethod,
                    paymentTime = result.Order.PaymentTime,
                    invoiceAmount = result.Order.InvoiceAmount,
                    orderTotal = result.Order.TotalProductAmount + result.Order.ShippingFee,
                    result.User.IsVip
                });

                return new
                {
                    List = mapping,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    CurrentPage = form.CurrentPage
                };
            }

            return null;
        }

        public List<MilitaryPoints_AdjustmentRecord> QueryMilitaryPointsAdjustmentRecordList(QueryPointsRecordForm form)
        {
            List<MilitaryPoints_AdjustmentRecord> list = _MilitaryPointsAdjustmentRecordRepository.Query()
                    .Where(x => (x.CustomerNo == form.UserId.ToString())
                    && (string.IsNullOrEmpty(form.OrderNo) || x.OrderNo.Contains(form.OrderNo))
                    && (form.PointsYear == null || x.PointsYear == form.PointsYear)
                    && (form.AdjustmentSource == null || x.AdjustmentSource == form.AdjustmentSource)
                    && (form.StartTime == null || x.AdjustmentTime > form.StartTime) && (form.EndTime == null || x.AdjustmentTime <= form.EndTime)
                    && (form.IsAdd == null || x.IsAdd == form.IsAdd)
                    ).OrderByDescending(x => x.AdjustmentTime).ThenByDescending(x => x.Id).ToList();

            return list;
        }

        public List<PaymentAdjustmentRecord> QueryPaymentAdjustmentRecordList(QueryPaymentRecordForm form)
        {
            List<PaymentAdjustmentRecord> list = _PaymentAdjustmentRecordRepository.Query()
                    .Where(x => x.UserId == form.UserId
                    && (string.IsNullOrEmpty(form.OrderNo) || x.OrderNo.Contains(form.OrderNo))
                    && (form.OrderSource == null || x.OrderSource == form.OrderSource)
                    && (form.StartTime == null || x.AdjustmentTime > form.StartTime) && (form.EndTime == null || x.AdjustmentTime <= form.EndTime)
                    && (form.IsAdd == null || x.IsAdd == form.IsAdd)
                    ).OrderByDescending(x => x.AdjustmentTime).ToList();
            return list;
        }

        public bool sendCancelOrderAgent(String orderNo)
        {
            if (!string.IsNullOrEmpty(orderNo))
            {
                var order = _orderRepository.Query().Where(x => x.OrderNo == orderNo).FirstOrDefault();
                if (order != null)
                {
                    User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                    //_logger.LogInformation(user);
                    if (user != null)
                    {
                        var orderAgent = _orderAgentRepository.Query().Where(x => x.OrderId == order.Id && x.PublishStatus == 1).FirstOrDefault();
                        if (orderAgent != null)
                        {
                            var agent = _userRepository.Query().Where(x => x.Id == orderAgent.AgentId).FirstOrDefault();
                            if (agent != null)
                            {
                                orderAgent.PublishStatus = 0;
                                orderAgent.LatestUpdatedOn = DateTime.Now;
                                _orderAgentRepository.SaveChanges();

                                bool isPush = true;
                                bool isSms = true;
                                bool isEmail = true;
                                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.SEND_CANCEL_ORDER_AGENT_NOTICE)).FirstOrDefault();
                                if (config != null)
                                {
                                    isPush = config.IsPush;
                                    isSms = config.IsSms;
                                    isEmail = config.IsEmail;
                                }
                                MessageSendLog messageDate = new MessageSendLog();
                                messageDate.IsPush = isPush;
                                messageDate.IsSms = isSms;
                                messageDate.IsEmail = isEmail;
                                messageDate.Type = 3;
                                messageDate.Title = "取消代領人";
                                messageDate.Content = "訂單編號" + orderNo + "的訂單，已從" + user.Nickname + "取消設定";
                                messageDate.UserId = agent.Id;
                                messageDate.Email = agent.Email;
                                messageDate.PhoneNumber = agent.PhoneNumber;
                                messageDate.IsRightNow = true;
                                messageDate.CreatedOn = DateTime.Now;
                                _messageSendLogRepository.Add(messageDate);
                                _messageSendLogRepository.SaveChanges();
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 量制訂單修改量身門市及時間
        /// </summary>
        /// <param name="user"></param>
        /// <param name="order"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> UpdateMeasureTime(User user, Order order, UpadateMeasureTime form)
        {
            string execDesc = "量制訂單修改量身門市或時間";
            int? pcRSId = default;
            DateTime? reservationTime = default;
            ReservationSetting reservationSetting = null;
            PhysicalChannel.Models.PhysicalChannel physicalChannel = null;
            DateTime now = DateTime.Now;
            _logger.LogInformation($"{execDesc}開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            if (order == null)
            {
                _logger.LogInformation($"{execDesc}結束，沒有訂單資料");
                return new Dictionary<string, object>
                {
                    { "success",  false},
                    { "message", "量制訂單更新失敗" }
                };
            }
            _logger.LogInformation($"{execDesc} ，訂單備份開始");
            _externalApiService.CloneOrder(order, 1);
            _logger.LogInformation($"{execDesc} ，訂單備份結束");

            if (order.PC_RSId != null)
            {
                var oldReservationSetting = await _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == order.PC_RSId).FirstOrDefaultAsync();
                if (oldReservationSetting != null)
                {
                    // 原本預佔的門市預約數量減回去
                    _logger.LogInformation($"{execDesc} ，更新 原預佔門市預約數量，原數量：{oldReservationSetting.ReservationQty}");
                    oldReservationSetting.ReservationQty = oldReservationSetting.ReservationQty - 1;
                    if (oldReservationSetting.ReservationQty < 0)
                    {
                        oldReservationSetting.ReservationQty = 0;
                    }
                }
            }

            //取得門市的量身時段
            if (form.PC_RSId != null)
            {
                // 新的預約ID
                pcRSId = form.PC_RSId;
                reservationSetting = await _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == pcRSId).FirstOrDefaultAsync();
                if (reservationSetting != null)
                {
                    //預佔的門市預約數量
                    _logger.LogInformation($"{execDesc} ，更新 新預佔門市預約數量，原數量：{reservationSetting.ReservationQty}");
                    ++reservationSetting.ReservationQty;

                    reservationTime = reservationSetting.StartTime;
                    physicalChannel = await _physicalChannelRepository.Query().Where(x => x.Id == reservationSetting.PC_Id).FirstOrDefaultAsync();
                }
            }
            else
            {
                //前端沒有給PC_RSId
                //reservationTime = form.selectDateROC.Value.AddYears(1911);

                //physicalChannel = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();

                _logger.LogInformation($"{execDesc}結束，沒有預約時段資料");
                return new Dictionary<string, object>
                {
                    { "success",  false},
                    { "message", "量制訂單更新失敗" }
                };
            }
            order.StoreNo = physicalChannel != null ? physicalChannel.StoreNo : form.StoreNo;
            order.MeasurementsStoreNo = physicalChannel != null ? physicalChannel.StoreNo : form.StoreNo;
            order.PC_RSId = pcRSId;
            order.ReservationTime = reservationTime;
            order.LatestUpdatedOn = DateTime.Now;

            await _orderRepository.SaveChangesAsync();

            #region 發送推播提醒
            var storeNote = _physicalChannelRepository.Query().Where(x => x.StoreNo == order.StoreNo).FirstOrDefault();
            bool isPush = true;
            bool isSms = true;
            bool isEmail = true;
            var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.SEND_MEASURE_ORDER_REMIND_NOTICE)).FirstOrDefault();
            if (config != null)
            {
                isPush = config.IsPush;
                isSms = config.IsSms;
                isEmail = config.IsEmail;
            }
            MessageSendLog messageDate = new MessageSendLog
            {
                IsPush = isPush,
                IsSms = isSms,
                IsEmail = isEmail,
                Type = 3,
                Title = $"[{SimplConstants.EC_SYSTEM_NAME}]量製訂單提醒 - 請記得於{(order.ReservationTime.Value.Year - 1911):D3}年{order.ReservationTime.Value.Month:D2}月{order.ReservationTime.Value.Day:D2}日 {order.ReservationTime.Value.TimeOfDay} 前往{storeNote.PC_Name}丈量身型，以利製作",
                Content = $"敬愛的{user.Nickname}袍澤您好,您已修改量訂門市與時間,您預約於{(order.ReservationTime.Value.Year - 1911):D3}年{order.ReservationTime.Value.Month:D2}月{order.ReservationTime.Value.Day:D2}日 {order.ReservationTime.Value.TimeOfDay}，提醒您排出時間前往{storeNote.PC_Name}門市(地址：{storeNote.Address}，電話：{storeNote.Phone})由專業人員為您量製身型，{SimplConstants.EC_SYSTEM_NAME}敬上。",
                UserId = user.Id,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsRightNow = true,
                CreatedOn = now,
                CreatedById = 2,
                LatestUpdatedOn = now,
                LatestUpdatedById = 2,
                ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}"
            };
            _messageSendLogRepository.Add(messageDate);
            _messageSendLogRepository.SaveChanges();
            _logger.LogInformation("已發送量身預約提醒信件");
            #endregion

            return new Dictionary<string, object>
                {
                    { "success",  true},
                    { "message", "量制訂單更新成功" }
                };

        }

        public int MeasureOrderStatus()
        {
            DateTime todayStart = DateTime.Today;
            DateTime todayEnd = todayStart.AddDays(1).AddTicks(-1);
            List<Order> result = _orderRepository.Query().Where(x => x.OrderType == 2).ToList();
            int cancelCount = 0;//量制取消數量
            int notMeasure = 0;//收到訂單未量身數量
            foreach (var item in result)
            {
                if (item.OrderStatus == 100)
                {
                    cancelCount++;
                }
                if (item.OrderStatus == 101 && item.IsCurrentSize.HasValue && !item.IsCurrentSize.Value && item.IsMeasured.HasValue && !item.IsMeasured.Value)
                {
                    notMeasure++;
                }
            }

            return notMeasure;
        }

        public bool checkOrderAgent()
        {
            bool success = false;
            //取得訂單列表
            List<Order> orderList = _orderRepository.Query().Where(x => x.ShippingMethod == 1 && x.OrderStatus == 130).ToList();
            //List<Order> result = new List<Order>();
            if (orderList != null)
            {
                foreach (var order in orderList)
                {
                    //找是否為代領訂單
                    OrderAgent orderAgent = _orderAgentRepository.Query().Where(x => x.OrderId == order.Id).FirstOrDefault();
                    if (orderAgent != null)
                    {
                        //找訂單物流
                        List<OrderLogisticsDetail> OrderLogisticsDetailList = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id).OrderBy(x => x.LogisticsTime).ThenBy(x => x.LogisticsStatusCode).ToList();
                        if (orderAgent != null && OrderLogisticsDetailList.Count > 0)
                        {
                            foreach (var detail in OrderLogisticsDetailList)
                            {
                                //物流為三天前且狀態為130將此筆訂單取消代領設定
                                if (detail.LogisticsStatusCode == 130 && detail.LogisticsTime < DateTime.Now.AddDays(-3))
                                {
                                    bool result = sendCancelOrderAgent(order.OrderNo);
                                    //result.Add(order);
                                    if (result)
                                    {
                                        success = true;
                                    }
                                    else
                                    {
                                        success = false;
                                        return success;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        _logger.LogInformation("查無門市");
                    }
                }
            }
            return success;
        }

        public List<Order> sendmeasureOrderRemind()
        {
            DateTime today = DateTime.Now.Date;
            DateTime tomorrowDay = DateTime.Now.Date.AddDays(1);

            List<Order> orderList = _orderRepository.Query().Where(x => x.OrderType == 2 && x.IsMeasured.HasValue && !x.IsMeasured.Value && x.IsCurrentSize.HasValue && !x.IsCurrentSize.Value).ToList();
            List<Order> result = new List<Order>();
            if (orderList.Count > 0)
            {
                foreach (var order in orderList)
                {
                    if (order.ReservationTime?.Date == today || order.ReservationTime?.Date == tomorrowDay)
                    {
                        //查門市
                        var storeNote = _physicalChannelRepository.Query().Where(x => x.StoreNo == order.StoreNo).FirstOrDefault();
                        if (storeNote != null)
                        {
                            //查user
                            var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                            if (user != null)
                            {
                                //查訂單明細
                                var productDetailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                                var productName = "";
                                if (productDetailList.Count > 0)
                                {
                                    foreach (var item in productDetailList)
                                    {
                                        productName += item.ProductName;
                                    }
                                    var content = $"敬愛的{user.Nickname}袍澤您好,您預約於{(order.ReservationTime.Value.Year - 1911):D3}年{order.ReservationTime.Value.Month:D2}月{order.ReservationTime.Value.Day:D2}日 {order.ReservationTime.Value.TimeOfDay}量制{productName}，提醒您排出時間前往{storeNote.PC_Name}門市(地址：{storeNote.Address}，電話：{storeNote.Phone})由專業人員為您量製身型，{SimplConstants.EC_SYSTEM_NAME}敬上。";

                                    //數量正常發送信件
                                    String reservationTime = order.ReservationTime.ToString();
                                    _logger.LogInformation(order.ReservationTime.ToString());

                                    bool isPush = true;
                                    bool isSms = true;
                                    bool isEmail = true;
                                    var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.SEND_MEASURE_ORDER_REMIND_NOTICE)).FirstOrDefault();
                                    if (config != null)
                                    {
                                        isPush = config.IsPush;
                                        isSms = config.IsSms;
                                        isEmail = config.IsEmail;
                                    }
                                    MessageSendLog messageDate = new MessageSendLog();
                                    messageDate.IsPush = isPush;
                                    messageDate.IsSms = isSms;
                                    messageDate.IsEmail = isEmail;
                                    messageDate.Type = 2;
                                    messageDate.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]量製訂單提醒 - 請記得於{(order.ReservationTime.Value.Year - 1911):D3}年{order.ReservationTime.Value.Month:D2}月{order.ReservationTime.Value.Day:D2}日 {order.ReservationTime.Value.TimeOfDay} 前往{storeNote.PC_Name}丈量身型，以利製作";
                                    messageDate.Content = content;
                                    messageDate.UserId = 0;
                                    messageDate.Email = "";
                                    messageDate.PhoneNumber = "";
                                    messageDate.IsRightNow = true;
                                    messageDate.CreatedOn = DateTime.Now;
                                    _messageSendLogRepository.Add(messageDate);
                                    _messageSendLogRepository.SaveChanges();
                                    _logger.LogInformation("已發送量身預約提醒信件");
                                    result.Add(order);
                                }
                                else
                                {
                                    _logger.LogInformation("查無訂單明細");
                                }
                            }
                            else
                            {
                                _logger.LogInformation("查無使用者");
                            }
                        }
                        else
                        {
                            _logger.LogInformation("查無門市");
                        }
                    }
                    else
                    {
                        _logger.LogInformation("查無昨日與今日須前往量身的訂單");
                    }
                }
            }
            else
            {
                _logger.LogInformation("查無量身需要預約之訂單");
            }
            return result;
        }

        public List<Order> sendOrderOverdue()
        {
            List<Order> result = _orderRepository.Query().Where(x => (x.TransactionType == 1 && x.OrderType == 1 && new[] { 110, 115, 120 }.Contains(x.OrderStatus)) ||
            ((x.TransactionType == 3 && x.OrderType != 2) && new[] { 301, 315, 320 }.Contains(x.OrderStatus)) &&
            x.CreatedOn < DateTime.Now.AddDays(-5)
            ).ToList();
            DateTime now = DateTime.Now;
            if (result.Count > 0)
            {
                var EmailData = "";
                foreach (var item in result)
                {
                    var TT = "";
                    TT = item.TransactionType == 1 ? "銷售" : "換貨";
                    int OS = 0;
                    var orderStatus = "";
                    OS = item.OrderStatus;
                    if (OS == 110)
                    {
                        orderStatus = "已付款";
                    }
                    else if (OS == 115)
                    {
                        orderStatus = "揀貨中";
                    }
                    else if (OS == 120)
                    {
                        orderStatus = "已出貨";
                    }
                    else if (OS == 301)
                    {
                        orderStatus = "換貨訂單成立";
                    }
                    else if (OS == 315)
                    {
                        orderStatus = "揀貨中";
                    }
                    else if (OS == 320)
                    {
                        orderStatus = "已出貨";
                    }

                    EmailData += item.OrderNo + $"\t\t\t{(item.CreatedOn.Year - 1911):D3}-{item.CreatedOn.Month:D2}-{item.CreatedOn.Day:D2}\t\t{TT}\t\t{orderStatus}\n";
                }

                bool isPush = false;
                bool isSms = false;
                bool isEmail = true;
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.SEND_ORDER_OVERDUE_NOTICE)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                //List<MessageSendLog> messageLogs = new List<MessageSendLog>();
                //foreach (string email in emails)
                //{
                MessageSendLog messageDate = new MessageSendLog();
                messageDate.IsPush = isPush;
                messageDate.IsSms = isSms;
                messageDate.IsEmail = isEmail;
                messageDate.Type = 2;
                messageDate.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]一般訂單及換貨單配送將逾期提醒 -{(now.Year - 1911):D3}年{now.Month:D2}月{now.Day:D2}日";
                messageDate.Content = "訂單編號\t\t\t\t\t\t建立時間\t\t交易類型\t\t訂單狀態\n" + EmailData;
                messageDate.UserId = 0;
                messageDate.Email = "AFEC-almost-delay@workinghouse.com.tw";
                messageDate.PhoneNumber = "";
                messageDate.IsRightNow = true;
                messageDate.CreatedOn = DateTime.Now;
                //messageLogs.Add(messageDate);
                //_logger.LogInformation("email長度" + email.Count());
                _messageSendLogRepository.Add(messageDate);
                _messageSendLogRepository.SaveChanges();
                //}
                //foreach (var messageLog in messageLogs)
                //{
                //    _messageSendLogRepository.Add(messageLog);
                //}

                //_messageSendLogRepository.SaveChanges();


            }
            return result;
        }

        public List<Order> sendPreOrderOverdue()
        {
            List<Order> result = _orderRepository.Query().Where(x => x.TransactionType == 1 && x.OrderType == 3 && new[] { 110, 115, 120 }.Contains(x.OrderStatus) && x.PreOrderShippingDate < DateTime.Now.AddDays(-6)
            ).ToList();
            DateTime now = DateTime.Now;
            if (result.Count > 0)
            {
                var EmailData = "";
                foreach (var item in result)
                {
                    var TT = "";
                    TT = item.TransactionType == 1 ? "銷售" : "換貨";
                    int OS = 0;
                    var orderStatus = "";
                    OS = item.OrderStatus;
                    if (OS == 110)
                    {
                        orderStatus = "已付款";
                    }
                    else if (OS == 115)
                    {
                        orderStatus = "揀貨中";
                    }
                    else if (OS == 120)
                    {
                        orderStatus = "已出貨";
                    }
                    else if (OS == 301)
                    {
                        orderStatus = "換貨訂單成立";
                    }
                    else if (OS == 315)
                    {
                        orderStatus = "處理中";
                    }
                    else if (OS == 320)
                    {
                        orderStatus = "已出貨";
                    }

                    EmailData += item.OrderNo + $"\t\t\t{(item.CreatedOn.Year - 1911):D3}-{item.CreatedOn.Month:D2}-{item.CreatedOn.Day:D2}\t\t{TT}\t\t{orderStatus}\n";
                }

                bool isPush = false;
                bool isSms = false;
                bool isEmail = true;
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.SEND_PRE_ORDER_OVERDUE_NOTICE)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                MessageSendLog messageDate = new MessageSendLog();
                messageDate.IsPush = isPush;
                messageDate.IsSms = isSms;
                messageDate.IsEmail = isEmail;
                messageDate.Type = 2;
                messageDate.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]預購訂單出貨將逾期提醒 -{(now.Year - 1911):D3}年{now.Month:D2}月{now.Day:D2}日";
                messageDate.Content = "訂單編號\t\t\t\t\t\t建立時間\t\t交易類型\t\t訂單狀態\n" + EmailData;
                messageDate.UserId = 0;
                messageDate.Email = "AFEC-almost-delay@workinghouse.com.tw";//AFEC-almost-delay@workinghouse.com.tw"
                messageDate.PhoneNumber = "";
                messageDate.IsRightNow = true;
                messageDate.CreatedOn = DateTime.Now;
                _messageSendLogRepository.Add(messageDate);
                _messageSendLogRepository.SaveChanges();
            }
            return result;
        }

        public IWorkbook createBankStatement(DateTime dateTime)
        {
            //DateTimeOffset firstDayOfMonth = new DateTimeOffset(2023, month, 1, 0, 0, 0, DateTimeOffset.Now.Offset);//DateTimeOffset.Now.Year  抓當年
            DateTimeOffset firstDayOfMonth = new DateTimeOffset(new DateTime(dateTime.Year, dateTime.Month, 1), DateTimeOffset.Now.Offset);//dateTime.Year
            DateTimeOffset lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddSeconds(-1);
            DateTimeOffset sevenDay = firstDayOfMonth.AddMonths(1).AddDays(-7);
            DateTime now = DateTime.Now;

            //將多次查詢放此
            var orderQuery = _orderRepository.Query();
            var productDetailsQuery = _orderProductDetailRepository.Query();
            var productQuery = _productRepository.Query();
            var ol = _orderLogisticsDetailRepository.Query();

            var query = from o in orderQuery
                        join u in _userRepository.Query() on o.CustomerId equals u.Id
                        join pc in _physicalChannelRepository.Query() on o.StoreNo equals pc.StoreNo into pcGroup
                        from pc in pcGroup.DefaultIfEmpty()
                        join ol130 in ol.Where(ol => ol.LogisticsStatusCode == 130) on o.Id equals ol130.OrderId into ol130Group
                        from ol130 in ol130Group.DefaultIfEmpty()
                        join ol190 in ol.Where(ol => ol.LogisticsStatusCode == 190) on o.Id equals ol190.OrderId into ol190Group
                        from ol190 in ol190Group.DefaultIfEmpty()
                        join ol195 in ol.Where(ol => ol.LogisticsStatusCode == 195) on o.Id equals ol195.OrderId into ol195Group
                        from ol195 in ol195Group.DefaultIfEmpty()
                            //是否有退貨單
                        let havaReturnOrder = orderQuery.FirstOrDefault(ro => ro.OriginalEcOrderNo == o.OrderNo)
                        //是否已退貨完成
                        let isReturnComplete = orderQuery.FirstOrDefault(ro => ro.OriginalEcOrderNo == o.OrderNo && ro.OrderStatus == 290)
                        where ((o.OrderType == 2 && ol190.LogisticsTime > firstDayOfMonth && ol190.LogisticsTime < lastDayOfMonth) ||
                               (o.OrderType == 1 && ol190.LogisticsTime < sevenDay) ||
                               (o.OrderSource == 2 && o.CreatedOn > firstDayOfMonth && o.CreatedOn < lastDayOfMonth) ||
                               (o.OrderType == 3 && o.OrderStatus == 190))
                               && o.TransactionType == 1
                               && o.PaymentHasBeenRequested == null
                               && o.OrderStatus == 190
                               && productDetailsQuery.Any(opd => opd.OrderId == o.Id && productQuery.Any(p => p.Id == opd.ProductId && p.SN != null))
                               && (havaReturnOrder == null || (havaReturnOrder != null && isReturnComplete != null))
                               && ((u.Id > 26878 && u.Id < 56824) || (u.Id == 2000 || u.Id == 2001 || u.Id == 2002 || u.Id == 2003))
                        orderby o.Id
                        select new
                        {
                            OrderId = o.Id,
                            軍種 = u.ServiceUnit,
                            官兵代號 = u.MilitaryNumber,
                            訂單編號 = o.OrderNo,
                            原訂單編號 = o.FirstOrderNo,
                            訂購通路 = o.OrderSource == 1 ? "EC" : (o.OrderSource == 2 ? "POS" : null),
                            訂購日期 = o.CreatedOn,
                            提領點日期 = ol130 != null ? ol130.LogisticsTime : ol190 != null ? ol190.LogisticsTime : o.CreatedOn,
                            提領門市 = pc.PC_Name ?? "宅配",
                            提領日期 = ol190 != null ? ol190.LogisticsTime : o.CreatedOn,
                            使用額度 = o.TotalMilitaryPoints,
                            自費金額 = o.TotalPayment,
                            狀態 = isReturnComplete != null ? "退貨完成" : "一般領貨",
                            身分識別 = ol195.DeliverySignatureImage ?? string.Empty,
                            物流編號 = ol190.LogisticsTrackingNumber ?? string.Empty,
                            一般_量制 = (o.OrderType == 1) ? "一般" : ((o.OrderType == 2) ? "量制" : "一般"),
                        };

            var result = query.ToList();

            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();
            ISheet orderSheet = workbook.CreateSheet("請款訂單項目");
            ISheet sheet = workbook.CreateSheet("明細");
            ISheet holidaySheet = workbook.CreateSheet("Holiday");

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
            //時間格式
            ICellStyle styleDate = workbook.CreateCellStyle();
            styleDate.CloneStyleFrom(styleBorder);
            styleDate.SetFont(font);
            styleDate.DataFormat = workbook.CreateDataFormat().GetFormat("yyyy/MM/dd");
            styleCenter.Alignment = HorizontalAlignment.Center;

            #region Order
            IRow orderRow;
            ICell orderCell;
            int orderRowIndex = default;
            #region Title
            orderRow = orderSheet.CreateRow(orderRowIndex++);
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { 0, "項次" }, { 1, "軍種" }, { 2, "官兵代號" }, { 3, "訂單編號" }, { 4, "原訂單編號" }, { 5, "訂購通路" }, { 6, "訂購日期" },
                { 7, "提領點日期" }, { 8, "提領門市" } , { 9, "提領日期" },  { 10, "使用額度" }, { 11, "自費金額" }, { 12, "狀態" }, { 13, "身分識別" },{ 14, "物流編號" }, { 15, "一般/量制" },
                { 16, "結報月份" }, { 17, "履約天數" }, { 18, "修約" }, { 19, "deadline" }, { 20, "修約逾期否" }})
            {
                int key = dict.Key;
                orderCell = orderRow.CreateCell(dict.Key);
                orderCell.SetCellValue(dict.Value);
                orderCell.CellStyle = styleTitle;
                orderSheet.AutoSizeColumn(key);
                var filter = orderRow.Sheet as XSSFSheet;
                filter.SetAutoFilter(new CellRangeAddress(0, 0, 0, orderRow.LastCellNum - 1));
            }

            #endregion Title

            Dictionary<int, string> orderPropValueDict;
            List<int> orderStyleCenterKeyList = new() { 0, 1, 11 };
            for (var i = 0; i < result.Count; i++)
            {
                orderPropValueDict = new() {
                    { 0, orderRowIndex.ToString() ?? string.Empty},
                    { 1, result[i]?.軍種 ?? string.Empty },
                    { 2, result[i]?.官兵代號 ?? string.Empty},
                    { 3, result[i]?.訂單編號 ?? string.Empty},
                    { 4, result[i]?.原訂單編號 ?? string.Empty},
                    { 5, result[i]?.訂購通路  ?? string.Empty},
                    { 6, result[i].訂購日期.ToString("yyyy/MM/dd") ?? string.Empty },
                    { 7, result[i].提領點日期.ToString("yyyy/MM/dd") ?? string.Empty},
                    { 8, result[i].提領門市 ?? string.Empty},
                    { 9, result[i].提領日期.ToString("yyyy/MM/dd") ?? string.Empty},
                    { 10, result[i].使用額度.ToString() ?? string.Empty},
                    { 11, result[i].自費金額.ToString() ?? string.Empty},
                    { 12, result[i].狀態 ?? string.Empty},
                    { 13, result[i].身分識別 ?? string.Empty},
                    { 14, result[i].物流編號 ?? string.Empty},
                    { 15, result[i].一般_量制 ?? string.Empty},
                    { 16, dateTime.ToString("yyyy.MM")?? string.Empty},
                    { 17, "履約天數" ?? string.Empty},
                    { 18, "修約" ?? string.Empty},
                    { 19, "deadline" ?? string.Empty},
                    { 20, "修約逾期否" ?? string.Empty}
                };
                orderRow = orderSheet.CreateRow(orderRowIndex++);
                foreach (KeyValuePair<int, string> dict in orderPropValueDict)
                {
                    int key = dict.Key;
                    orderCell = orderRow.CreateCell(key);
                    orderCell.SetCellValue(dict.Value);
                    orderCell.CellStyle = (style);

                    if (key == 6 || key == 7 || key == 9)
                    {
                        orderCell.SetCellValue(DateTime.Parse(dict.Value));
                        orderCell.CellStyle = styleDate;
                    }
                    //履約天數
                    if (key == 17)
                    {
                        string formula = $"NETWORKDAYS(G{orderRowIndex},H{orderRowIndex},Holiday!$B$2:$B$300)";
                        orderCell.SetCellFormula(formula);
                    }
                    //修約
                    if (key == 18)
                    {
                        string formula = $"IF(P{orderRowIndex}=\"一般\",30,30)";
                        orderCell.SetCellFormula(formula);
                    }
                    //deadline
                    if (key == 19)
                    {
                        string formula = $"IF(P{orderRowIndex}=\"量製\",WORKDAY(G{orderRowIndex},S{orderRowIndex},Holiday!$B$2:$B$300),G{orderRowIndex}+S{orderRowIndex})";
                        orderCell.SetCellFormula(formula);
                        orderCell.CellStyle = styleDate;
                    }
                    if (key == 20)
                    {
                        string formula = $"IF(H{orderRowIndex}>T{orderRowIndex},\"V\",\"\")";
                        orderCell.SetCellFormula(formula);
                    }
                }
            }
            //設定自動寬度
            for (int i = 0; i < 21; i++)
            {
                orderSheet.AutoSizeColumn(i);
            }



            #endregion Order

            #region Detail
            IRow row;
            ICell cell;
            int rowIndex = default;
            #region Title
            row = sheet.CreateRow(rowIndex++);
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { 0, "項次" }, { 1, "軍種" }, { 2, "官兵代號" }, { 3, "訂單編號" }, { 4, "原訂單編號" }, { 5, "訂購通路" }, { 6, "訂購日期" }, { 7, "提領點日期" }, { 8, "提領門市" }, { 9, "提領日期" }, { 10, "型號" }, { 11, "SN編號" }, { 12, "料號" }, { 13, "提領品項" }, { 14, "一般/量制" }, { 15, "售價" }
            , { 16, "數量" }, { 17, "使用額度" }, { 18, "自費金額" }, { 19, "自費付款方式" }, { 20, "退換貨完成日期" }, { 21, "狀態" }, { 22, "物流編號" }, { 23, "結報月份" }, { 24, "履約天數" }, { 25, "修約" }, { 26, "deadline" }, { 27, "修約逾期否" }})
            {
                int key = dict.Key;
                cell = row.CreateCell(dict.Key);
                cell.SetCellValue(dict.Value);
                cell.CellStyle = styleTitle;
                sheet.AutoSizeColumn(key);
                var filter = row.Sheet as XSSFSheet;
                filter.SetAutoFilter(new CellRangeAddress(0, 0, 0, row.LastCellNum - 1));
            }
            #endregion Title
            try
            {
                var queryDetail = from opd in productDetailsQuery
                                  join o in orderQuery on opd.OrderId equals o.Id
                                  join u in _userRepository.Query() on o.CustomerId equals u.Id
                                  join pc in _physicalChannelRepository.Query() on o.StoreNo equals pc.StoreNo into pcGroup
                                  from pc in pcGroup.DefaultIfEmpty()
                                  join p in productQuery on opd.ProductId equals p.Id
                                  join ol130 in ol.Where(ol => ol.LogisticsStatusCode == 130) on o.Id equals ol130.OrderId into ol130Group
                                  from ol130 in ol130Group.DefaultIfEmpty()
                                  join ol190 in ol.Where(ol => ol.LogisticsStatusCode == 190) on o.Id equals ol190.OrderId into ol190Group
                                  from ol190 in ol190Group.DefaultIfEmpty()
                                  join ol290 in ol.Where(ol => ol.LogisticsStatusCode == 290) on o.Id equals ol290.OrderId into ol290Group
                                  from ol290 in ol290Group.DefaultIfEmpty()
                                      //let isReturnComplete = orderQuery.FirstOrDefault(ro => ro.OriginalEcOrderNo == o.OrderNo && ro.OrderStatus == 290 && ro.TransactionType == 2)
                                      //let returnOverTime = ol.FirstOrDefault(x => x.OrderId == isReturnComplete.Id && x.LogisticsStatusCode == 290)
                                      //型號
                                  let poc = _productOptionCombinationRepository.Query().FirstOrDefault(x => x.ProductId == opd.ProductId && x.IsDisplay == true)
                                  //提領品項
                                  let productName = _militaryProductRepository.Query().FirstOrDefault(x => x.SN == p.SN)
                                  where ((o.OrderType == 2 && o.CreatedOn > firstDayOfMonth && o.CreatedOn < lastDayOfMonth) ||
                                  (o.OrderType == 1 && o.CreatedOn < sevenDay) ||
                                   (o.OrderSource == 2 && o.CreatedOn > firstDayOfMonth && o.CreatedOn < lastDayOfMonth) ||
                                   (o.OrderType == 3 && o.OrderStatus == 190))
                                   && (o.TransactionType == 1 || o.TransactionType == 2)
                                   && o.PaymentHasBeenRequested == null
                                   && (o.OrderStatus == 190 || o.OrderStatus == 290)
                                   && productDetailsQuery.Any(subOpd => subOpd.OrderId == o.Id && productQuery.Any(subP => subP.Id == subOpd.ProductId && subP.SN != null))
                                   && ((u.Id > 26878 && u.Id < 56824) || (u.Id == 2000 || u.Id == 2001 || u.Id == 2002 || u.Id == 2003))
                                  group new
                                  {
                                      OrderId = o.Id,
                                      軍種 = u.ServiceUnit,
                                      官兵代號 = u.MilitaryNumber,
                                      訂單編號 = o.OrderNo,
                                      原訂單編號 = o.OriginalEcOrderNo ?? o.FirstOrderNo,
                                      訂購通路 = o.OrderSource == 1 ? "EC" : (o.OrderSource == 2 ? "POS" : null),
                                      訂購日期 = o.CreatedOn,
                                      提領點日期 = ol130 != null ? ol130.LogisticsTime : ol190 != null ? ol190.LogisticsTime : ol290 != null ? ol290.LogisticsTime : o.CreatedOn,
                                      提領門市 = pc.PC_Name ?? "宅配",
                                      提領日期 = ol190 != null ? ol190.LogisticsTime : ol290 != null ? ol290.LogisticsTime : o.CreatedOn,
                                      型號 = poc.Value ?? "不分",
                                      SN編號 = p.SN,
                                      料號 = p.BarCode,
                                      提領品項 = productName.Name,
                                      一般_量制 = o.OrderType == 1 ? "一般" : (o.OrderType == 2 ? "量制" : "一般"),
                                      售價 = opd.SalePrice,
                                      數量 = productDetailsQuery.Where(subOpd => subOpd.OrderId == o.Id && p.BarCode != null && subOpd.ProductId == p.Id)
                                      .GroupBy(subOpd => subOpd.ProductBarCode)
                                      .Select(groupedOpds => groupedOpds.Sum(subOpd => subOpd.SaleQuantity))
                                      .FirstOrDefault(),
                                      使用額度 = productDetailsQuery.Where(subOpd => subOpd.OrderId == o.Id && p.BarCode != null && subOpd.ProductId == p.Id)
                                      .GroupBy(subOpd => subOpd.ProductBarCode)
                                      .Select(groupedOpds => groupedOpds.Sum(subOpd => subOpd.DetailTotalMilitaryPoints))
                                      .FirstOrDefault(),
                                      自費金額 = productDetailsQuery.Where(subOpd => subOpd.OrderId == o.Id && p.BarCode != null && subOpd.ProductId == p.Id)
                                      .GroupBy(subOpd => subOpd.ProductBarCode)
                                      .Select(groupedOpds => groupedOpds.Sum(subOpd => subOpd.DetailTotalPayment))
                                      .FirstOrDefault(),
                                      自費付款方式 = o.PaymentMethod == 0 ? "點數" : "自費",
                                      狀態 = ol290 != null ? "退貨完成" : "一般領貨",
                                      物流編號 = ol190.LogisticsTrackingNumber ?? string.Empty,
                                      結報月份 = dateTime.ToString("yyyy.MM"),
                                      退換貨時間 = ol290 != null ? ol290.LogisticsTime.ToString("yyyy/MM/dd") : string.Empty,
                                  } by new
                                  {
                                      o.Id,
                                      u.ServiceUnit,
                                      u.MilitaryNumber,
                                      o.OrderNo,
                                      o.OriginalEcOrderNo,
                                      o.OrderSource,
                                      o.CreatedOn,
                                      ol130.LogisticsTime,
                                      pc.PC_Name,
                                      p.SN,
                                      p.BarCode,
                                      productName.Name,
                                      o.OrderType,
                                      opd.SalePrice,
                                      o.TotalMilitaryPoints,
                                      o.TotalPayment,
                                      o.PaymentMethod,
                                      ol190.LogisticsTrackingNumber,
                                      opd.IsReturn,
                                      o.CustomerId,
                                      poc.Value
                                  } into grouped
                                  orderby grouped.Key.OriginalEcOrderNo ?? "default-value"
                                  select grouped.FirstOrDefault();
                var resultDetail = queryDetail.ToList();

                Dictionary<int, string> propValueDict;
                List<int> styleCenterKeyList = new() { 1, 10, 11 };
                for (var i = 0; i < resultDetail.Count(); i++)
                {
                    propValueDict = new() {
                                { 0, rowIndex.ToString() ?? string.Empty},
                                { 1, resultDetail[i].軍種 ?? string.Empty},
                                { 2, resultDetail[i].官兵代號 ?? string.Empty},
                                { 3, resultDetail[i].訂單編號 ?? string.Empty},
                                { 4, resultDetail[i].原訂單編號 ?? string.Empty},
                                { 5, resultDetail[i].訂購通路 ?? string.Empty},
                                { 6, resultDetail[i].訂購日期.ToString("yyyy/MM/dd") ?? string.Empty },
                                { 7, resultDetail[i].提領點日期.ToString("yyyy/MM/dd") ?? string.Empty},
                                { 8, resultDetail[i].提領門市},
                                { 9, resultDetail[i].提領日期.ToString("yyyy/MM/dd") ?? string.Empty},
                                { 10, resultDetail[i].型號 ?? "不分"},
                                { 11, resultDetail[i].SN編號 ?? string.Empty},
                                { 12, resultDetail[i].料號 ?? string.Empty},
                                { 13, resultDetail[i].提領品項 ?? string.Empty},
                                { 14, resultDetail[i].一般_量制 ?? string.Empty },
                                { 15, resultDetail[i].售價.ToString() ?? string.Empty},
                                { 16, resultDetail[i].數量.ToString()  ?? string.Empty},
                                { 17, resultDetail[i].使用額度.ToString() ?? string.Empty},
                                { 18, resultDetail[i].自費金額.ToString() ?? string.Empty},
                                { 19, resultDetail[i].自費付款方式 ?? string.Empty},
                                { 20, resultDetail[i].退換貨時間 ?? string.Empty},
                                { 21, resultDetail[i].狀態 ?? string.Empty},
                                { 22, resultDetail[i].物流編號?? string.Empty},
                                { 23, dateTime.ToString("yyyy.MM")?? string.Empty},
                                { 24, "履約天數" ?? string.Empty},
                                { 25, "修約" ?? string.Empty},
                                { 26, "deadline" ?? string.Empty},
                                { 27, "修約逾期否" ?? string.Empty}
                            };
                    row = sheet.CreateRow(rowIndex++);
                    foreach (KeyValuePair<int, string> dict in propValueDict)
                    {
                        int key = dict.Key;
                        cell = row.CreateCell(key);
                        cell.SetCellValue(dict.Value);
                        cell.CellStyle = (styleCenterKeyList.Contains(key) ? styleCenter : style);
                        if (key == 6 || key == 7 || key == 9)
                        {
                            cell.SetCellValue(DateTime.Parse(dict.Value));
                            cell.CellStyle = styleDate;
                        }
                        if (key == 24)
                        {
                            string formula = $"NETWORKDAYS(G{rowIndex},H{rowIndex},Holiday!$B$2:$B$300)";
                            cell.SetCellFormula(formula);
                        }

                        if (key == 25)
                        {
                            string formula = $"IF(O{rowIndex}=\"一般\",30,30)";
                            cell.SetCellFormula(formula);
                        }
                        //deline
                        if (key == 26)
                        {
                            string formula = $"IF(O{rowIndex}=\"量製\",WORKDAY(G{rowIndex},Z{rowIndex},Holiday!$B$2:$B$300),G{rowIndex}+Z{rowIndex})";
                            cell.SetCellFormula(formula);
                            cell.CellStyle = styleDate;
                        }
                        if (key == 27)
                        {
                            string formula = $"IF(H{rowIndex}>AA{rowIndex},\"V\",\"\")";//$"IF(G2>Z2,\"V\",\"\")";
                            cell.SetCellFormula(formula);
                        }

                        //sheet.AutoSizeColumn(key);
                    }
                }
                for (int i = 0; i < 28; i++)
                {
                    sheet.AutoSizeColumn(i);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "製作明細發生錯誤");
                Console.WriteLine(ex.ToString());

            }
            #endregion Detail

            //2024年假日
            List<DateTime> holidayList = new List<DateTime>{ DateTime.Parse("2024/01/01"),DateTime.Parse("2024/01/06"),DateTime.Parse("2024/01/07"),DateTime.Parse("2024/01/13"),DateTime.Parse("2024/01/14"),
                DateTime.Parse("2024/01/20"),DateTime.Parse("2024/01/21"),DateTime.Parse("2024/01/27"),DateTime.Parse("2024/01/28"),DateTime.Parse("2024/02/03"),DateTime.Parse("2024/02/04"),DateTime.Parse("2024/02/08"),
                DateTime.Parse("2024/02/09"),DateTime.Parse("2024/02/10"),DateTime.Parse("2024/02/11"),DateTime.Parse("2024/02/12"),DateTime.Parse("2024/02/13"),DateTime.Parse("2024/02/14"),DateTime.Parse("2024/02/18"),
                DateTime.Parse("2024/02/24"),DateTime.Parse("2024/02/25"),DateTime.Parse("2024/02/28"),DateTime.Parse("2024/03/02"),DateTime.Parse("2024/03/03"),DateTime.Parse("2024/03/09"),DateTime.Parse("2024/03/10"),
                DateTime.Parse("2024/03/16"),DateTime.Parse("2024/03/17"),DateTime.Parse("2024/03/23"),DateTime.Parse("2024/03/24"),DateTime.Parse("2024/03/30"),DateTime.Parse("2024/03/31"),DateTime.Parse("2024/04/04"),
                DateTime.Parse("2024/04/05"),DateTime.Parse("2024/04/06"),DateTime.Parse("2024/04/07"),DateTime.Parse("2024/04/13"),DateTime.Parse("2024/04/14"),DateTime.Parse("2024/04/20"),DateTime.Parse("2024/04/21"),
                DateTime.Parse("2024/04/27"),DateTime.Parse("2024/04/28"),DateTime.Parse("2024/05/04"),DateTime.Parse("2024/05/05"),DateTime.Parse("2024/05/11"),DateTime.Parse("2024/05/12"),DateTime.Parse("2024/05/18"),
                DateTime.Parse("2024/05/19"),DateTime.Parse("2024/05/25"),DateTime.Parse("2024/05/26"),DateTime.Parse("2024/06/01"),DateTime.Parse("2024/06/02"),DateTime.Parse("2024/06/08"),DateTime.Parse("2024/06/09"),
                DateTime.Parse("2024/06/10"),DateTime.Parse("2024/06/15"),DateTime.Parse("2024/06/16"),DateTime.Parse("2024/06/22"),DateTime.Parse("2024/06/23"),DateTime.Parse("2024/06/29"),DateTime.Parse("2024/06/30"),
                DateTime.Parse("2024/07/06"),DateTime.Parse("2024/07/07"),DateTime.Parse("2024/07/13"),DateTime.Parse("2024/07/14"),DateTime.Parse("2024/07/20"),DateTime.Parse("2024/07/21"),DateTime.Parse("2024/07/27"),
                DateTime.Parse("2024/07/28"),DateTime.Parse("2024/08/03"),DateTime.Parse("2024/08/04"),DateTime.Parse("2024/08/10"),DateTime.Parse("2024/08/11"),DateTime.Parse("2024/08/17"),DateTime.Parse("2024/08/18"),
                DateTime.Parse("2024/08/24"),DateTime.Parse("2024/08/25"),DateTime.Parse("2024/08/31"),DateTime.Parse("2024/09/01"),DateTime.Parse("2024/09/07"),DateTime.Parse("2024/09/08"),DateTime.Parse("2024/09/14"),
                DateTime.Parse("2024/09/15"),DateTime.Parse("2024/09/17"),DateTime.Parse("2024/09/21"),DateTime.Parse("2024/09/22"),DateTime.Parse("2024/09/28"),DateTime.Parse("2024/09/29"),DateTime.Parse("2024/10/05"),
                DateTime.Parse("2024/10/06"),DateTime.Parse("2024/10/10"),DateTime.Parse("2024/10/12"),DateTime.Parse("2024/10/13"),DateTime.Parse("2024/10/19"),DateTime.Parse("2024/10/20"),DateTime.Parse("2024/10/26"),
                DateTime.Parse("2024/10/27"),DateTime.Parse("2024/11/02"),DateTime.Parse("2024/11/03"),DateTime.Parse("2024/11/09"),DateTime.Parse("2024/11/10"),DateTime.Parse("2024/11/16"),DateTime.Parse("2024/11/17"),
                DateTime.Parse("2024/11/23"),DateTime.Parse("2024/11/24"),DateTime.Parse("2024/11/30"),DateTime.Parse("2024/12/01"),DateTime.Parse("2024/12/07"),DateTime.Parse("2024/12/08"),DateTime.Parse("2024/12/14"),
                DateTime.Parse("2024/12/15"),DateTime.Parse("2024/12/21"),DateTime.Parse("2024/12/22"),DateTime.Parse("2024/12/28"),DateTime.Parse("2024/12/29")
            };
            #region Holiday
            IRow holidayRow;
            ICell holidayCell;
            int holidayRowIndex = default;
            #region Title
            holidayRow = holidaySheet.CreateRow(holidayRowIndex++);
            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { { 0, "資料日期" }, { 1, "Holiday" } })
            {
                int key = dict.Key;
                holidayCell = holidayRow.CreateCell(dict.Key);
                holidayCell.SetCellValue(dict.Value);
                holidayCell.CellStyle = styleTitle;
                holidaySheet.AutoSizeColumn(key);
            }
            #endregion Title

            int startRow = 1;
            foreach (var item in holidayList)
            {
                holidayRow = holidaySheet.CreateRow(startRow++);
                if (startRow == 2)
                {
                    holidayCell = holidayRow.CreateCell(0);
                    holidayCell.SetCellValue(DateTime.Now.Month + "月" + DateTime.Now.Day + "日");
                }
                holidayCell = holidayRow.CreateCell(1);
                holidayCell.SetCellValue(item);
                holidayCell.CellStyle = styleDate;
            }
            holidaySheet.AutoSizeColumn(0);
            holidaySheet.AutoSizeColumn(1);
            #endregion Holiday

            //以建立的報表要註記
            //foreach (var order in result)
            //{
            //    var orderDetail = _orderRepository.Query().Where(x => x.Id == order.OrderId).FirstOrDefault();
            //    orderDetail.PaymentHasBeenRequested = dateTime;
            //    _orderRepository.SaveChanges();//測試中註解
            //}

            return workbook;
        }

        public bool cancelBankStatement(DateTime dateTime)
        {
            bool result = false;
            List<Order> orderList = _orderRepository.Query().Where(x => x.PaymentHasBeenRequested == dateTime).ToList();
            if (orderList.Count > 0)
            {
                foreach (var order in orderList)
                {
                    order.PaymentHasBeenRequested = null;
                }
                result = true;
                _logger.LogInformation("取消對帳單紀錄成功");
            }
            else
            {
                result = false;
                _logger.LogInformation("查無當月已請款紀錄");
            }

            _orderRepository.SaveChanges();
            return result;
        }

        /// <summary>
        /// 新增可預購商品的初始保留庫存。
        /// </summary>
        /// <returns></returns>
        /*public async Task<bool> InsertPreOrderFinalDate(SimplDbContext dbContext)
        {
            bool success = false;
            string exeDesc = "新增可預購商品的初始保留庫存";
            _logger.LogInformation($"{exeDesc} 開始");

            try
            {
                List<Product> PreProductList = await _productRepository.Query().Where(x => x.IsPublished && x.IsPreOrder.Value).ToListAsync();
                List<EcPreOrderQuantity> epoqList = new List<EcPreOrderQuantity>();
                List<EcPreOrderQuantityMovmentDetail> epoqMovmentDetailList = new List<EcPreOrderQuantityMovmentDetail>();
                DateTime now = DateTime.Now;
                DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);

                PreProductList.ForEach(product =>
                {
                    //上架的預購商品 查詢庫存資料
                    EcPreOrderQuantity epoq = _ecPreOrderQuantityRepository.Query().Where(x => x.ProductId == product.Id && (x.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL || x.IsFinal == EcPreOrderIsFinalStatus.IS_FINAL)).FirstOrDefault();
                    if (epoq == null)
                    {
                        epoqList.Add(new EcPreOrderQuantity
                        {
                            ProductId = product.Id,
                            BarCode = product.BarCode,
                            PreOrderShippingDate = new DateTime(2025, 1, 1, 0, 0, 0),
                            PreOrderQuantity = (int)SimplConstants.PREORDER_FINAL_QUANTITY,
                            CreatedOn = DateTime.Now,
                            CreatedById = 10,
                            LatestUpdatedById = 10,
                            LatestUpdatedOn = DateTime.Now,
                            IsFinal = EcPreOrderIsFinalStatus.IS_FINAL,
                            ParentProductId = 0
                        });
                    }
                });
                _ecPreOrderQuantityRepository.AddRange(epoqList);
                _ecPreOrderQuantityRepository.SaveChanges();

                var preMovmentNumber = _orderNumberRepository.Query().Where(x => x.Type.Equals(SimplConstants.PRE_ORDER_ECPQ) && x.Date == today).FirstOrDefault();
                int preMovmentNo = await UpdateOrderNumber(dbContext, SimplConstants.PRE_ORDER_ECPQ, today, preMovmentNumber);

                EcPreOrderQuantityMovment ecPreOrderQuantityMovment = new EcPreOrderQuantityMovment()
                {
                    MovmentSource = 1,
                    MovmentNo = SimplConstants.MOVEMENT_NUMBER_ECECSQ + (now.Year - 1911) + string.Format("{0:00}", now.Month) + string.Format("{0:00}", now.Day) + string.Format("{0:0000}", preMovmentNo),
                    MovmentReason = SaleableQuantityMovmentReason.BATCH_INSERT,
                    MovmentTime = now,
                    OrderNo = null
                };

                _ecPreOrderQuantityMovmentRepository.Add(ecPreOrderQuantityMovment);
                _ecPreOrderQuantityMovmentRepository.SaveChanges();

                foreach (var item in epoqList)
                {
                    EcPreOrderQuantityMovmentDetail ecPreOrderQuantityMovmentDetail = new EcPreOrderQuantityMovmentDetail
                    {
                        EcPreOrderQuantityMovmentId = ecPreOrderQuantityMovment.Id,
                        EPOQ_Id = item.Id,
                        ProductId = item.ProductId,
                        BarCode = item.BarCode,
                        QuantityAdjustment = true,
                        MovmentQuantity = (int)SimplConstants.PREORDER_FINAL_QUANTITY,
                        OriginalQuantity = 0,
                        ResultQuantity = (int)SimplConstants.PREORDER_FINAL_QUANTITY
                    };
                    epoqMovmentDetailList.Add(ecPreOrderQuantityMovmentDetail);
                }
                _ecPreOrderQuantityMovmentDetailRepository.AddRange(epoqMovmentDetailList);
                _ecPreOrderQuantityMovmentDetailRepository.SaveChanges();
                success = true;
            }
            catch (Exception ex)
            {
                success = false;
                _logger.LogError($"{exeDesc} 發生錯誤，EX: {ex}");
            }

            _logger.LogInformation($"{exeDesc} 結束");
            return success;
        }*/


        public List<OrderExport> QueryOrderListForExport(OrderQueryListBackendForm form)
        {
            string execDesc = "後台-訂單匯出-查訂單資料";
            // 備註：以下預設時間是為了查詢資料庫快一點，不要用null去跟資料庫要資料
            DateTimeOffset? start = new DateTime(2023, 1, 1);
            DateTimeOffset? end = DateTimeOffset.Now.Date.AddHours(23).AddMinutes(59).AddSeconds(59).AddMilliseconds(998);
            //DateTime? paymentStart = new DateTime(2023, 1, 1);
            //DateTime? paymentEnd = DateTime.Now.Date.AddDays(1);

            _logger.LogInformation($"{execDesc}開始");
            if (form != null && form.StartTime != null)
            {
                start = new DateTimeOffset(form.StartTime.Value);
            }
            if (form != null && form.EndTime != null)
            {
                end = new DateTimeOffset(form.EndTime.Value);
            }

            var userQuery = _userRepository.Query();

            // 如有填寫 UserMobile 先檢查
            if (!string.IsNullOrEmpty(form.UserMobile))
            {
                userQuery = userQuery.Where(x => x.PhoneNumber == form.UserMobile);
            }

            // 如有填寫 MilitaryNumber 先檢查
            if (!string.IsNullOrEmpty(form.MilitaryNumber))
            {
                userQuery = userQuery.Where(x => x.MilitaryNumber.Contains(form.MilitaryNumber));
            }

            // 如有填寫 Identity 先檢查
            if (form.Identity != -1)
            {
                userQuery = userQuery.Where(x => x.MemberType == form.Identity);
            }

            // 如有填寫 IsInstructor 先檢查
            if (form.IsInstructor == 1 || form.IsInstructor == 2)
            {
                bool Instructor = false;
                if (form.IsInstructor == 1)
                {
                    Instructor = true;
                }
                userQuery = userQuery.Where(x => x.IsInstructor == Instructor);
            }

            // 如有填寫 IsVip 先檢查
            if (form.IsVip == 1 || form.IsVip == 2)
            {
                bool vip = false;
                if (form.IsVip == 1)
                {
                    vip = true;
                }
                userQuery = userQuery.Where(x => x.IsVip == vip);
            }

            // 沒有該使用者就不用繼續往下找
            if (!userQuery.Any())
            {
                return new List<OrderExport>();
            }

            var orderQuery = _orderRepository.Query();

            // 將 訂單資訊 過濾出來
            orderQuery = orderQuery.Where(x => (string.IsNullOrEmpty(form.OrderNo) || x.OrderNo.Contains(form.OrderNo))
                    && (form.TransactionType == -1 || form.TransactionType == x.TransactionType)
                    && (start == null || x.CreatedOn > start)
                    && (end == null || x.CreatedOn <= end)
                    //&& (paymentStart == null || x.PaymentTime > paymentStart)
                    //&& (paymentEnd == null || x.PaymentTime <= paymentEnd)
                    && (form.OrderSource == -1 || form.OrderSource == x.OrderSource.Value)
                    && (form.OrderType == -1 || form.OrderType == x.OrderType)
                    && (form.OrderStatus == -1 || form.OrderStatus == x.OrderStatus)
                    && (form.PaymentMethod == -1 || form.PaymentMethod == x.PaymentMethod)
                    && (form.ShippingMethod == -1 || form.ShippingMethod == x.ShippingMethod)
                    && (string.IsNullOrEmpty(form.StoreNo) || x.StoreNo.Contains(form.StoreNo))
                    && (string.IsNullOrEmpty(form.PosStoreNo) || x.PosStoreNo.Contains(form.PosStoreNo))
                );

            if (form != null && form.PaymentStartTime != null)
            {
                //paymentStart = orm.PaymentStartTime.Value;
                orderQuery = orderQuery.Where(x => x.PaymentTime >= form.PaymentStartTime.Value);
            }
            if (form != null && form.PaymentEndTime != null)
            {
                //paymentEnd = form.PaymentEndTime.Value.AddDays(1);
                orderQuery = orderQuery.Where(x => x.PaymentTime < form.PaymentEndTime.Value.AddDays(1));
            }

            // 接著過濾是否訂單明細裡面有該商品條碼(模糊查詢)
            if (!string.IsNullOrEmpty(form.ProductBarCode))
            {
                orderQuery = orderQuery.Where(x => x.OrderProductDetailList.Any(f => f.ProductBarCode.Contains(form.ProductBarCode)));
            }

            // 接著過濾是否訂單明細裡面有該商品名稱(模糊查詢)
            if (!string.IsNullOrEmpty(form.ProductName))
            {
                orderQuery = orderQuery.Where(x => x.OrderProductDetailList.Any(f => f.ProductName.Contains(form.ProductName)));
            }

            if (form.IsOrderByCreateOn.HasValue && form.IsOrderByCreateOn.Value)
            {
                orderQuery = orderQuery.OrderByDescending(x => x.CreatedOn);
            }

            // 拿 訂單資訊 INNER JOIN 使用者
            var orderJoinUserQuery = orderQuery
                .Join(userQuery,
                        order => order.CustomerId,
                        user => user.Id,
                        (order, user) => new
                        {
                            Order = order,
                            User = user
                        });

            // 接續上面查詢條件再 LEFT JOIN physicalChannel
            var leftJoinPhysicalChannelQuery = orderJoinUserQuery.GroupJoin(_physicalChannelRepository.Query(),
                        userAndOrderJoinResult => (userAndOrderJoinResult.Order.StoreNo ?? userAndOrderJoinResult.Order.PosStoreNo),
                        physicalChannel => physicalChannel.StoreNo,
                        (userAndOrderJoinResult, physicalChannel) => new
                        {
                            Order = userAndOrderJoinResult.Order,
                            User = userAndOrderJoinResult.User,
                            PhysicalChannel = physicalChannel
                        });

            // 將最後查詢結果導出
            var resultQuery = leftJoinPhysicalChannelQuery.SelectMany(
                    first => first.PhysicalChannel.DefaultIfEmpty(),
                    (first, second) => new
                    {
                        first.Order,
                        first.User,
                        PhysicalChannel = second ?? new PhysicalChannel.Models.PhysicalChannel()
                    })
                .OrderByDescending(item => item.Order.CreatedOn).ToList();


            var resultData = resultQuery.Select(result => new OrderExport
            {
                Id = result.Order.Id,
                OrderSource = GetDisplayDescription<OrderSource>(result.Order.OrderSource.HasValue ? result.Order.OrderSource.Value : 0),
                StoreNo = string.IsNullOrEmpty(result.Order.StoreNo) ? string.Empty : $"{result.Order.StoreNo}-{result?.PhysicalChannel?.PC_Name}",
                PosStoreNo = string.IsNullOrEmpty(result.Order.PosStoreNo) ? string.Empty : $"{result.Order.PosStoreNo}-{result?.PhysicalChannel?.PC_Name}",
                OrderType = GetDisplayDescription<OrderType>(result.Order.OrderType),
                TransactionType = GetDisplayDescription<OrderTransactionType>(result.Order.TransactionType),
                CreatedOn = result.Order.CreatedOn,
                LatestUpdatedOn = result.Order.LatestUpdatedOn,
                OrderNo = result.Order.OrderNo,
                OrderStatus = result.Order.TransactionType == 1 ? GetDisplayDescription<OrderStatusSale>(result.Order.OrderStatus) : (result.Order.TransactionType == 2 ? GetDisplayDescription<OrderStatusReturn>(result.Order.OrderStatus) : (result.Order.TransactionType == 3 ? GetDisplayDescription<OrderStatusExchange>(result.Order.OrderStatus) : "")),
                ShippingMethod = GetDisplayDescription<OrderShippingMethod>(result.Order.ShippingMethod),
                MilitaryNumber = result.User.MilitaryNumber,
                PhoneNumber = result.User.PhoneNumber,
                PaymentMethod = GetDisplayDescription<OrderPaymentMethod>(result.Order.PaymentMethod),
                PaymentTime = result.Order.PaymentTime,
                InvoiceAmount = result.Order.InvoiceAmount,
                OrderTotal = result.Order.TotalProductAmount + result.Order.ShippingFee,
                isVip = result.User.IsVip ? "是" : "否",
                IsInstructor = result.User.IsInstructor ? "是" :  "否",
                MeasurementsStoreNo = result.Order.MeasurementsStoreNo,
                ReservationTime = result.Order.ReservationTime,
            }).ToList();

            _logger.LogInformation($"{execDesc}結束, RESULT:{resultData.Count}");

            return resultData;
        }

        private string GetDisplayDescription<T>(int value)
        {
            if (!Enum.IsDefined(typeof(T), value))
            {
                return string.Empty;
            }

            var enumValue = (T)(object)value;
            var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());
            var displayAttribute = fieldInfo.GetCustomAttributes(typeof(DisplayAttribute), false)
                                             .FirstOrDefault() as DisplayAttribute;

            return displayAttribute?.Description ?? string.Empty;
        }

        public IWorkbook BgExportOrders(List<OrderExport> orderList)
        {
            //建立Excel
            IWorkbook workbook = new XSSFWorkbook();

            // 設置樣式
            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 14;
            font.FontName = "標楷體";

            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = false;
            fontBold.FontHeightInPoints = 14;
            fontBold.FontName = "標楷體";

            ICellStyle styleBorder = workbook.CreateCellStyle();
            styleBorder.BorderTop = BorderStyle.Thin;
            styleBorder.BorderRight = BorderStyle.Thin;
            styleBorder.BorderBottom = BorderStyle.Thin;
            styleBorder.BorderLeft = BorderStyle.Thin;

            ICellStyle style = workbook.CreateCellStyle();
            style.CloneStyleFrom(styleBorder);
            style.SetFont(font);
            style.VerticalAlignment = VerticalAlignment.Center;

            ICellStyle styleTitle = workbook.CreateCellStyle();
            styleTitle.CloneStyleFrom(style);
            styleTitle.SetFont(fontBold);
            styleTitle.Alignment = HorizontalAlignment.Center;

            // 創建訂單資料匯出工作表
            ISheet orderSheet = workbook.CreateSheet("訂單資料匯出");
            FillOrderSheet(orderSheet, style, styleTitle, orderList);

            // 創建訂單明細工作表
            ISheet detailSheet = workbook.CreateSheet("訂單明細");
            List<OrderDetailExport> orderDetailList = GetOrderDetailListFromDB(orderList);
            FillOrderDetailSheet(detailSheet, style, styleTitle, orderDetailList);

            return workbook;
        }

        private void FillOrderSheet(ISheet sheet, ICellStyle style, ICellStyle styleTitle, List<OrderExport> orderList)
        {
            IRow orderRow;
            ICell orderCell;
            int orderRowIndex = default;
            orderRow = sheet.CreateRow(orderRowIndex++);

            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string>
            {
                { 0, "項次" }, { 1, "訂單來源" }, { 2, "門市編號" }, { 3, "配送門市" }, { 4, "交易類型" }, { 5, "EC訂單類型" }, { 6, "成立時間" },
                { 7, "訂單編號" }, { 8, "訂單狀態" }, { 9, "配送方式" }, { 10, "個人代碼" }, { 11, "會員手機" }, { 12, "付款方式" }, { 13, "付款時間" },
                { 14, "訂單總金額" }, { 15, "是否為VIP" }, { 16, "是否為教育部教官" }, { 17, "量身門市編號" }, { 18, "量身時段" }
            })
            {
                int key = dict.Key;
                orderCell = orderRow.CreateCell(dict.Key);
                orderCell.SetCellValue(dict.Value);
                orderCell.CellStyle = styleTitle;
            }
            int[] width = { 10, 15, 35, 35, 15, 20, 38, 35, 25, 15, 18, 18, 28, 38, 17, 17, 25, 35, 38 };
            for (int c = 0; c <= 18; c++)
            {
                sheet.SetColumnWidth(c, width[c] * 256);
            }

            Dictionary<int, string> orderListDict;
            foreach (var order in orderList)
            {
                orderListDict = new()
                {
                    { 0, orderRowIndex.ToString() ?? string.Empty},
                    { 1, order.OrderSource?? string.Empty },
                    { 2, order.PosStoreNo.ToString() ?? string.Empty},
                    { 3, order.StoreNo.ToString() ?? string.Empty},
                    { 4, order.TransactionType ?? string.Empty},
                    { 5, order.OrderType ?? string.Empty},
                    { 6, order.CreatedOn.ToString("yyyy/M/d tt hh:mm:ss") ?? string.Empty},
                    { 7, order.OrderNo?? string.Empty},
                    { 8, order.OrderStatus?? string.Empty},
                    { 9, order.ShippingMethod ?? string.Empty},
                    { 10, order.MilitaryNumber ?? string.Empty},
                    { 11, order.PhoneNumber ?? string.Empty},
                    { 12, order.PaymentMethod ?? string.Empty},
                    { 13, order.PaymentTime.ToString() ?? string.Empty},
                    { 14, Math.Floor(order.OrderTotal).ToString() ?? string.Empty},
                    { 15, order.isVip ?? string.Empty},
                    { 16, order.IsInstructor ?? string.Empty},
                    { 17, order.MeasurementsStoreNo ?? string.Empty},
                    { 18, order.ReservationTime != null ? order.ReservationTime.Value.ToString("yyyy/M/d tt hh:mm:ss") : string.Empty}
                };
                orderRow = sheet.CreateRow(orderRowIndex++);
                foreach (KeyValuePair<int, string> dict in orderListDict)
                {
                    int key = dict.Key;
                    orderCell = orderRow.CreateCell(key);
                    orderCell.SetCellValue(dict.Value);
                    orderCell.CellStyle = style;
                }
            }
        }

        private void FillOrderDetailSheet(ISheet sheet, ICellStyle style, ICellStyle styleTitle, List<OrderDetailExport> orderDetailList)
        {
            IRow detailRow;
            ICell detailCell;
            int detailRowIndex = default;
            detailRow = sheet.CreateRow(detailRowIndex++);

            foreach (KeyValuePair<int, string> dict in new Dictionary<int, string>
            {
                { 0, "訂單編號" }, { 1, "商品名稱" }, { 2, "商品條碼" }, { 3, "商品狀態" }, { 4, "是否退貨" },
                { 5, "單一商品售價(含稅)" }, { 6, "商品數量" }, { 7, "商品售價(含稅)" }, { 8, "自費金額(含稅)" },
                { 9, "明細總使用公費點數" }, { 10, "明細總使用紅利點數" }, { 11, "明細總使用購物金" }
            })
            {
                int key = dict.Key;
                detailCell = detailRow.CreateCell(dict.Key);
                detailCell.SetCellValue(dict.Value);
                detailCell.CellStyle = styleTitle;
            }
            int[] width = { 30, 30, 15, 15, 15, 35, 15, 25, 25, 30, 30, 30 };
            for (int c = 0; c <= 11; c++)
            {
                sheet.SetColumnWidth(c, width[c] * 256);
            }

            Dictionary<int, string> detailListDict;
            foreach (var detail in orderDetailList)
            {
                detailListDict = new()
                {
                    { 0, detail.OrderNo ?? string.Empty },
                    { 1, detail.ProductName ?? string.Empty },
                    { 2, detail.ProductBarCode ?? string.Empty },
                    { 3, detail.LogisticsStatusCode.ToString() ?? string.Empty },
                    { 4, detail.IsReturn ? "是" : "否"},
                    { 5, Math.Floor(detail.SalePrice).ToString() ?? string.Empty },
                    { 6, detail.SaleQuantity.ToString() ?? string.Empty },
                    { 7, Math.Floor(detail.DetailTotalPrice).ToString() ?? string.Empty },
                    { 8, Math.Floor(detail.DetailTotalPayment).ToString() ?? string.Empty },
                    { 9, Math.Floor(detail.DetailTotalMilitaryPoints).ToString() ?? string.Empty },
                    { 10, Math.Floor(detail.BonusDiscountPrice).ToString() ?? string.Empty },
                    { 11, Math.Floor(detail.VoucherDiscountPrice).ToString() ?? string.Empty }
                };
                detailRow = sheet.CreateRow(detailRowIndex++);
                foreach (KeyValuePair<int, string> dict in detailListDict)
                {
                    int key = dict.Key;
                    detailCell = detailRow.CreateCell(key);
                    detailCell.SetCellValue(dict.Value);
                    detailCell.CellStyle = style;
                }
            }
        }

        private List<OrderDetailExport> GetOrderDetailListFromDB(List<OrderExport> orderList)
        {
            const int batchSize = 1000; // 每次處理 1000 筆，避免 SQL Server 超載
            var orderIds = orderList.Select(o => o.Id).ToList();
            if (!orderIds.Any()) return new List<OrderDetailExport>();

            var resultList = new List<OrderDetailExport>();
            int totalOrders = orderIds.Count;

            _logger.LogInformation($"查訂單訂單共{totalOrders}筆");
            
            for (int i = 0; i < totalOrders; i += batchSize)
            {
                var batchOrderIds = orderIds.Skip(i).Take(batchSize).ToList();

                // **1️ 讓 SQL Server 執行 `JOIN`，避免 `IN` 查詢效能問題**
                var discountList = (from d in _orderDiscountDetailRepository.Query()
                                    join o in _orderRepository.Query() on d.OrderId equals o.Id
                                    where batchOrderIds.Contains(o.Id)
                                    group d by new { d.OPDId, d.DiscountType } into g
                                    select new
                                    {
                                        OPDId = g.Key.OPDId,
                                        DiscountType = g.Key.DiscountType,
                                        TotalPrice = g.Sum(d => d.DiscountPrice)
                                    }).ToList();

                // **轉換成 Dictionary，避免 `ToDictionary()` 出錯**
                var discounts = discountList
                    .GroupBy(d => d.OPDId)
                    .ToDictionary(
                        g => g.Key,
                        g => new {
                            Bonus = g.Where(d => d.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(d => d.TotalPrice),
                            Voucher = g.Where(d => d.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).Sum(d => d.TotalPrice)
                        }
                    );

                // **2️ 只查詢必要欄位，避免記憶體過載**
                var batchResult = (from opd in _orderProductDetailRepository.Query()
                                   join order in _orderRepository.Query() on opd.OrderId equals order.Id
                                   where batchOrderIds.Contains(order.Id)
                                   orderby order.CreatedOn descending
                                   select new
                                   {
                                       OrderNo = order.OrderNo,
                                       ProductName = opd.ProductName,
                                       ProductBarCode = opd.ProductBarCode,
                                       LogisticsStatusCode = opd.LogisticsStatusCode,
                                       IsReturn = opd.IsReturn,
                                       SalePrice = opd.SalePrice,
                                       SaleQuantity = opd.SaleQuantity,
                                       DetailTotalPrice = opd.DetailTotalPrice,
                                       DetailTotalPayment = opd.DetailTotalPayment,
                                       DetailTotalMilitaryPoints = opd.DetailTotalMilitaryPoints,
                                       PreOrderShippingDate = opd.PreOrderShippingDate,
                                       OPDId = opd.Id
                                   })
                                   .AsEnumerable() // **轉為記憶體處理**
                                   .Select(data => new OrderDetailExport
                                   {
                                       OrderNo = data.OrderNo,
                                       ProductName = data.ProductName,
                                       ProductBarCode = data.ProductBarCode,
                                       LogisticsStatusCode = data.LogisticsStatusCode,
                                       IsReturn = data.IsReturn,
                                       SalePrice = data.SalePrice,
                                       SaleQuantity = data.SaleQuantity,
                                       DetailTotalPrice = data.DetailTotalPrice,
                                       DetailTotalPayment = data.DetailTotalPayment,
                                       DetailTotalMilitaryPoints = data.DetailTotalMilitaryPoints,
                                       PreOrderShippingDate = data.PreOrderShippingDate,
                                       BonusDiscountPrice = discounts.TryGetValue(data.OPDId, out var discount) ? discount.Bonus : 0,
                                       VoucherDiscountPrice = discounts.TryGetValue(data.OPDId, out discount) ? discount.Voucher : 0
                                   })
                                   .ToList();

                resultList.AddRange(batchResult);
            }

            _logger.LogInformation($"Total Result Count: {resultList.Count}");
            return resultList;
        }


        /// <summary>
        /// 取消退貨單
        /// </summary>
        /// <param name="orderNo">訂單號碼</param>
        /// <param name="cancelReason">訂單取消原因</param>
        public async Task<Dictionary<string, object>> CancelReturnOrder(BgOrderCancel form)
        {
            string execDesc = "取消退貨單[SERVICE]";
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();

            bool success = false;
            string msg = string.Empty;

            string rtnOrderNo = form.OrderNo;
            string reason = form.Reason;

            Order rtnOrder = _orderRepository.Query().Where(x => x.OrderNo == rtnOrderNo).FirstOrDefault();
            if (rtnOrder == null)
            {
                msg = $"[{rtnOrderNo}]不存在";
                _logger.LogWarning($"{execDesc}失敗，{msg}");
                return new Dictionary<string, object>() { { "success", success }, { "message", msg } };
            }
            operationData.Add("OrderNo", rtnOrderNo);
            beforeData.Add("OrderStatus", rtnOrder.OrderStatus);
            int orderStatus = rtnOrder.OrderStatus;
            //取得銷貨單
            Order oriOrder = _orderRepository.Query().Where(x => x.OrderNo == rtnOrder.OriginalEcOrderNo).FirstOrDefault();
            if (oriOrder == null)
            {
                msg = $"[{rtnOrderNo}]的原訂單{rtnOrder.OriginalEcOrderNo}不存在";
                _logger.LogWarning($"{execDesc}失敗，{msg}");
                return new Dictionary<string, object>() { { "success", success }, { "message", msg } };
            }

            using IDbContextTransaction transaction = _orderRepository.BeginTransaction();
            try
            {
                long orderId = rtnOrder.Id;
                int newOrderStatus = (int)OrderStatusReturn.Canceled;
                int lastCode = default;
                bool noPickUpCancel = oriOrder.OrderStatus == (int)OrderStatusSale.NoPickUpCanceled ? true : false;
                DateTime modifyTime = DateTime.Now;
                //更新退貨單
                rtnOrder.CancelTime = modifyTime;
                rtnOrder.OrderStatus = newOrderStatus;
                rtnOrder.CancelReason = reason;
                //更新退貨單明細
                _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId).ToList().ForEach(x =>
                {
                    x.LogisticsStatusCode = newOrderStatus;
                });
                // 刪除銷貨單物流
                var old = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == oriOrder.Id).ToList();
                if (noPickUpCancel)
                {
                    var old192 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.NoPickUpCanceled).ToList();
                    lastCode = old.Where(x => x.LogisticsStatusCode != (int)OrderStatusSale.NoPickUpCanceled).Select(x => x.LogisticsStatusCode).LastOrDefault();
                    oriOrder.OrderStatus = lastCode;

                    _orderLogisticsDetailRepository.RemoveRange(old192);
                    _orderLogisticsDetailRepository.SaveChanges();
                }

                //更新銷貨單明細
                //var oriOpdIds = _orderProductDetailRepository.Query().Where(x => x.OrderId == rtnOrder.Id && Math.Abs(x.SaleQuantity) == 1).Select(x => x.OriginalOPDId).ToList();
                _orderProductDetailRepository.Query()
                     .Join(_orderProductDetailRepository.Query(), re => re.OriginalOPDId, s => s.Id, (re, s) => new { re, s })
                     .Where(x => x.re.OrderId == rtnOrder.Id && Math.Abs(x.re.SaleQuantity) == 1)
                    .ToList()
                    .ForEach(x =>
                    {
                         if (!_checkEcOrderReturnService.CheckReturnAndExchangeOrderDetail(oriOrder.OrderNo, x.re.OriginalOPDId.Value, x.re.ProductId, rtnOrder.OrderNo))
                         {
                             x.s.IsReturn = default;
                             x.s.LogisticsStatusCode = x.s.LastLogisticsStatusCode.HasValue ? x.s.LastLogisticsStatusCode.Value : (x.s.PickupTime.HasValue ? (int)OrderStatusSale.Complete : (x.s.StoreArrivalTime.HasValue ? (int)OrderStatusSale.Arrived : (x.s.ShippingTime.HasValue ? (int)OrderStatusSale.Shipped : (int)OrderStatusSale.Picking)));
                         }
                    });

                #region 重算銷售訂單狀態 
                var oriOpd = _orderProductDetailRepository.Query().Where(x => x.OrderId == oriOrder.Id).ToList();

                var orderStatusSale = Enum.GetValues(typeof(OrderStatusSale)).Cast<int>().ToList();
                int[] unavailableStatus = new int[] { (int)OrderStatusSale.Canceled, (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentFailed, (int)OrderStatusSale.NoPickUpCanceled };
                var selectOrderStatus = oriOpd.Where(x => !unavailableStatus.Contains(x.LogisticsStatusCode) && !x.IsReturn).Select(x => x.LogisticsStatusCode);
                int minOrderStatus = selectOrderStatus.Any() ? selectOrderStatus.Min() : 0;

                if (minOrderStatus != 0 && orderStatusSale.Contains(minOrderStatus))
                {
                    oriOrder.OrderStatus = minOrderStatus == (int)OrderStatusSale.PaymentReceived ? (oriOrder.IsPicked.HasValue ? (oriOrder.IsPicked.Value ? (int)OrderStatusSale.Picking : minOrderStatus) : minOrderStatus) : minOrderStatus;
                }
                if (oriOrder.IsPicked.HasValue && oriOrder.IsPicked.Value)
                {
                    await _externalApiService.UpdateLogistics(oriOpd, old);
                }
                //UpdateLogistics(oriOpd, old);

                #endregion

                //新增物流明細
                _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                {
                    OrderId = orderId,
                    LogisticsStatusCode = newOrderStatus,
                    LogisticsTime = modifyTime
                });
                await _orderRepository.SaveChangesAsync();
                afterData.Add("OrderStatus", newOrderStatus);
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.ORDER_LIST,
                    OperationTable = $"{DataBaseConstants.ORDERS_ORDER}, {DataBaseConstants.ORDERS_ORDERPRODUCTDETAIL}, {DataBaseConstants.ORDERS_ORDERLOGISTICSDETAIL}",
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = now
                };
                _apiLogServiceRepository.AddOperationLog(sol);
                transaction.Commit();
                success = true;
                msg = "退貨單取消成功";
                _logger.LogInformation($"{execDesc}成功，[{rtnOrderNo}]，OrderStatus[{orderStatus}->{newOrderStatus}]");
                return new Dictionary<string, object>() { { "success", success }, { "message", msg } };
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, $"{execDesc}發生錯誤，[{rtnOrderNo}]");
                return new Dictionary<string, object>() { { "success", false }, { "message", "取消退貨發生錯誤" } };
            }
        }

        /// <summary>
        /// 自動取消訂單
        /// </summary>
        /// <returns></returns>
        public async Task AutoCancelOrder()
        {
            string execDesc = "自動取消訂單(Service)";

            _logger.LogInformation($"{execDesc} 開始");
            DateTimeOffset checkTime = DateTimeOffset.Now.Date.AddHours(22).AddMinutes(00);
            DateTime now = DateTime.Now;
            List<Order> cancelOrderList = new List<Order>();
            List<MilitaryPoints_AdjustmentRecord> insertRefundMilitaryPointList = new List<MilitaryPoints_AdjustmentRecord>();
            List<Bonus_AdjustmentRecord> insertRefundBonusList = new List<Bonus_AdjustmentRecord>();
            List<Voucher_AdjustmentRecord> insertRefundVoucherList = new List<Voucher_AdjustmentRecord>();
            List<OrderLogisticsDetail> insertLogisticsList = new List<OrderLogisticsDetail>();
            List<MessageSendLog> insertSendList = new List<MessageSendLog>();

            var systemValue = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.CAN_NOT_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canNotUseMilitaryPointMemberList = systemValue != null
                ? systemValue.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();
            var systemValue1 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canUseMilitaryPointMemberList = systemValue1 != null
                ? systemValue1.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();

            // 取得自動取消天數
            //var cancelTime = await _systemValueRepository.Query().Where(x => x.Type == SimplConstants.AUTO_CANCEL_ORDER).FirstOrDefaultAsync();
            //int autoCancelDay = Int32.Parse(cancelTime.Value);

            #region 取得訂單狀態小於110且訂單狀態不等於100的訂單 檢查兩天內所有訂單
            _logger.LogInformation($"{execDesc}，取得訂單列表");
            int[] orderstatus = new int[] { (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentFailed };
            int[] measureOrderType = new int[] { (int)OrderType.Measure, (int)OrderType.NonMilitaryMeasure };
            var orderList = await _orderRepository.Query().Include(x => x.Customer)
                                                          .Where(x => x.TransactionType == (int)OrderTransactionType.Sale && x.OrderSource == (int)OrderSource.EC
                                                                      && orderstatus.Contains(x.OrderStatus) && x.CreatedOn.Date >= now.Date.AddDays(-1) &&x.CreatedOn < checkTime).ToListAsync();
            //一般訂單(含名條訂單) 
            var nonMeasureOrderList = orderList.Where(x => (!measureOrderType.Contains(x.OrderType) || (measureOrderType.Contains(x.OrderType) && x.OrderMeasrueType == "5"))
                                                                && x.CreatedOn <= checkTime && orderstatus.Contains(x.OrderStatus)).ToList();
            cancelOrderList.AddRange(nonMeasureOrderList);

            //// 1.量制訂單-沿用身形
            //var isCurrentSizeOrderList = orderList.Where(x => measureOrderType.Contains(x.OrderType) && x.OrderMeasrueType != "5"
            //                                                    && (x.IsCurrentSize.HasValue && x.IsCurrentSize.Value == true) && orderstatus.Contains(x.OrderStatus)).ToList();
            //cancelOrderList.AddRange(isCurrentSizeOrderList);

            //// 2.量制訂單-未量身
            //var exceedResOrderList = orderList.Where(x => measureOrderType.Contains(x.OrderType) && x.OrderMeasrueType != "5"
            //                                            && (x.IsMeasured.HasValue && x.IsMeasured.Value == false) && 
            //                                            && orderstatus.Contains(x.OrderStatus)).ToList();
            //cancelOrderList.AddRange(measureOrderList);

            //// 3.量制訂單-已量身且未確認身型
            //var unconfirmOrderList = orderList.Where(x => measureOrderType.Contains(x.OrderType) && x.OrderMeasrueType != "5"
            //                                            && x.MeasurementsTime.HasValue && (x.MeasurementsDataConfirmStatus == 3 || !x.MeasurementsDataConfirmStatus.HasValue)
            //                                            && orderstatus.Contains(x.OrderStatus)).ToList();
            //cancelOrderList.AddRange(measureOrderList);
            
            //// 4. 量制訂單-已量身且確認身型
            //var measureOrderList = orderList.Where(x => measureOrderType.Contains(x.OrderType) && x.OrderMeasrueType != "5"
            //                                            && (x.IsMeasured.HasValue && x.IsMeasured.Value == true) && x.MeasurementsDataConfirmStatus == 2
            //                                            && orderstatus.Contains(x.OrderStatus) ).ToList();
            //cancelOrderList.AddRange(measureOrderList);

            #endregion

            //取消訂單處理
            _logger.LogInformation($"{execDesc}，開始取消訂單處理");
            foreach (var cancelOrder in cancelOrderList)
            {
                User user = cancelOrder.Customer;
                long userId = user.Id;

                // UserPointsSummary 所用到的變數
                var oriOrderUps = cancelOrder.UserPointsSummaryId != null ? _userPointsSummaryService.GetById(cancelOrder.UserPointsSummaryId.Value) : null;
                long? oriOrderUpsId = oriOrderUps != null ? oriOrderUps.Id : null;
                var currentUps = _userPointsSummaryService.GetByValid(userId, now);
                int redeemedPoints = 0, modificationPoints = 0, specialPoint = 0;
                int currentModificationPoints = 0, currentSpecialPoints = 0;

                _logger.LogInformation($"{execDesc}確認點，OrderNo: {cancelOrder.OrderNo}，UserId: {userId}，開始");

                cancelOrder.OrderStatus = (int)OrderStatusSale.Canceled;
                cancelOrder.LatestUpdatedOn = now;
                cancelOrder.LatestUpdatedById = 2;

                //判斷是否有使用點數(公費&紅利)
                if (cancelOrder.IsUsedMilitaryPointsStatus == true)
                {
                    #region 訂單公費點數退還
                    if (cancelOrder.TotalMilitaryPoints > 0)
                    {
                        // 訂單花費公費點數
                        int mp = (int)cancelOrder.TotalMilitaryPoints;
                        int resultPoints = default;
                        int originalPoints = user.AvailableMilitaryPoints ?? 0;
                        if (cancelOrder.CreatedOn.Year == now.Year)
                        {
                            user.AvailableMilitaryPoints = user.AvailableMilitaryPoints + mp;
                            MilitaryPoints_AdjustmentRecord refund = new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = cancelOrder.CustomerId.ToString(),
                                OrderNo = cancelOrder.OrderNo,
                                PointsYear = cancelOrder.CreatedOn.Year,
                                AdjustmentTime = now,
                                IsAdd = true,
                                AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                                AdjustmentMemo = SimplConstants.SYSTEM_CANCEL_ORDER,
                                OriginalPoints = originalPoints,
                                AdjustmentPoints = mp,
                                ResultPoints = user.AvailableMilitaryPoints,
                                LatestUpdatedOn = now,
                                UserPointsSummaryId = oriOrderUpsId,
                            };
                            insertRefundMilitaryPointList.Add(refund);
                            var (isExecute, specialPoints, specialAdj) = _militaryPointsService.ExecuteMilitaryPointsSpecialAdjustment(ref user, now, now.Year - 1911, mp, "CANCELORDER", cancelOrder.OrderNo);
                            if (specialAdj != null)
                            {
                                specialAdj.UserPointsSummaryId = oriOrderUpsId;
                            }
                            _logger.LogInformation($"userid:{user.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                            int adjPoints = (user.AvailableMilitaryPoints ?? 0) - originalPoints;
                            User adjUser = user;
                            _ecOrderReturnService.ReturnMilitaryPoints(ref adjUser, adjPoints, ref resultPoints, ref originalPoints);

                            redeemedPoints += mp;

                            #region 退伍 退學 教育部教官(專案結束)
                            if (canNotUseMilitaryPointMemberList.Contains(user.MemberType.Value))
                            {
                                _ecOrderReturnService.ReturnMilitaryPoints(ref adjUser, mp * -1, ref resultPoints, ref originalPoints);
                                //建立公費點數異動紀錄
                                MilitaryPoints_AdjustmentRecord Reclaim = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = cancelOrder.CustomerId.ToString(),
                                    OrderNo = cancelOrder.OrderNo,
                                    PointsYear = cancelOrder.CreatedOn.Year,
                                    AdjustmentTime = now,
                                    IsAdd = false,
                                    AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                    OriginalPoints = originalPoints,
                                    AdjustmentPoints = mp,
                                    ResultPoints = resultPoints,
                                    LatestUpdatedOn = now,
                                    UserPointsSummaryId = oriOrderUpsId
                                };
                                insertRefundMilitaryPointList.Add(Reclaim);

                                modificationPoints -= mp;
                            }
                            #endregion

                            #region 軍校生轉現役軍人
                            if (oriOrderUps.MemberType == MemberTypeConstants.TYPE_CADET && user.MemberType.Value == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
                            {
                                //軍校生 專案扣點
                                MilitaryPoints_AdjustmentRecord mpadrt1 = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = cancelOrder.CustomerId.ToString(),
                                    PointsYear = cancelOrder.CreatedOn.Year,
                                    AdjustmentTime = now,
                                    AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                                    IsAdd = false,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                                    OrderNo = cancelOrder.OrderNo,
                                    AdjustmentPoints = mp,
                                    OriginalPoints = resultPoints,
                                    ResultPoints = originalPoints,
                                    LatestUpdatedById = null,
                                    LatestUpdatedOn = now,
                                    UserPointsSummaryId = oriOrderUpsId
                                };
                                insertRefundMilitaryPointList.Add(mpadrt1);

                                //現役軍人 專案發點
                                MilitaryPoints_AdjustmentRecord mpadrt2 = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = cancelOrder.CustomerId.ToString(),
                                    PointsYear = cancelOrder.CreatedOn.Year,
                                    AdjustmentTime = now,
                                    AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                                    IsAdd = true,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                                    OrderNo = cancelOrder.OrderNo,
                                    AdjustmentPoints = mp,
                                    OriginalPoints = originalPoints,
                                    ResultPoints = resultPoints,
                                    LatestUpdatedById = null,
                                    LatestUpdatedOn = now,
                                    UserPointsSummaryId = currentUps != null ? currentUps.Id : null
                                };
                                insertRefundMilitaryPointList.Add(mpadrt2);

                                //計算ups
                                specialPoint -= mp;
                                currentSpecialPoints += mp;
                            }
                            #endregion

                            #region 專案暫停
                            if (canUseMilitaryPointMemberList.Contains(user.MemberType.Value) && ((user.IsCommissioning.HasValue && !user.IsCommissioning.Value) || user.IsPaused))
                            {
                                _ecOrderReturnService.ReturnMilitaryPoints(ref adjUser, mp * -1, ref resultPoints, ref originalPoints);
                                //建立公費點數異動紀錄
                                MilitaryPoints_AdjustmentRecord Reclaim = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = cancelOrder.CustomerId.ToString(),
                                    OrderNo = cancelOrder.OrderNo,
                                    PointsYear = cancelOrder.CreatedOn.Year,
                                    AdjustmentTime = now,
                                    IsAdd = false,
                                    AdjustmentSource = SimplConstants.MP_TYPE_PAUSE_TO_ZERO,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_PAUSE_TO_ZERO_DESC,
                                    OriginalPoints = originalPoints,
                                    AdjustmentPoints = mp,
                                    ResultPoints = resultPoints,
                                    LatestUpdatedOn = now,
                                    UserPointsSummaryId = oriOrderUpsId
                                };
                                insertRefundMilitaryPointList.Add(Reclaim);

                                if (oriOrderUps != null)
                                {
                                    if (oriOrderUps.Id != currentUps.Id)
                                    {
                                        currentModificationPoints -= mp;
                                    }
                                    else
                                    {
                                        modificationPoints -= mp;
                                    }
                                }
                            }
                            #endregion

                            #region 更新 使用者點數摘要
                            if (oriOrderUps != null)
                            {
                                _logger.LogInformation($"{execDesc}確認點，更新使用者摘要開始");
                                if(currentUps != null )
                                {
                                    if (oriOrderUps.Id != currentUps.Id)
                                    {
                                        while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                                        {
                                            oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                                        }
                                        oriOrderUps.RedeemedPoints += redeemedPoints;
                                        oriOrderUps.ModificationPoints += modificationPoints;
                                        oriOrderUps.SpecialPoints += specialPoint;
                                        oriOrderUps.AvailablePoints = 0;
                                        oriOrderUps.LatestUpdatedOn = now;
                                        oriOrderUps.LatestUpdatedById = user.Id;

                                        while (!_userPointsSummaryService.CheckVersion(currentUps))
                                        {
                                            currentUps = _userPointsSummaryService.GetById(currentUps.Id);
                                        }
                                        currentUps.ModificationPoints += currentModificationPoints;
                                        currentUps.SpecialPoints = currentUps.SpecialPoints + currentSpecialPoints + specialPoints;
                                        currentUps.AvailablePoints = resultPoints;
                                        currentUps.LatestUpdatedOn = now;
                                        currentUps.LatestUpdatedById = user.Id;
                                    }
                                    else
                                    {
                                        while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                                        {
                                            oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                                        }

                                        oriOrderUps.RedeemedPoints += redeemedPoints;
                                        oriOrderUps.ModificationPoints += modificationPoints;
                                        oriOrderUps.SpecialPoints = oriOrderUps.SpecialPoints + specialPoint + specialPoints;
                                        oriOrderUps.AvailablePoints = resultPoints;
                                        oriOrderUps.LatestUpdatedOn = now;
                                        oriOrderUps.LatestUpdatedById = user.Id;
                                    }
                                }
                                else
                                {
                                    while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                                    {
                                        oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                                    }

                                    oriOrderUps.RedeemedPoints += redeemedPoints;
                                    oriOrderUps.ModificationPoints += modificationPoints;
                                    oriOrderUps.SpecialPoints = oriOrderUps.SpecialPoints + specialPoint + specialPoints;
                                    oriOrderUps.AvailablePoints = resultPoints;
                                    oriOrderUps.LatestUpdatedOn = now;
                                    oriOrderUps.LatestUpdatedById = user.Id;
                                }
                            }
                            else
                            {
                                _logger.LogWarning($"{execDesc}確認點，此訂單{cancelOrder.OrderNo}沒有對應的使用者點數摘要");
                            }
                            _userPointSummaryRepository.SaveChanges();
                            _logger.LogInformation($"{execDesc}確認點，更新使用者摘要結束");
                            #endregion

                        }
                        else
                        {
                            //建立公費點數異動紀錄
                            MilitaryPoints_AdjustmentRecord refund = new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = cancelOrder.CustomerId.ToString(),
                                OrderNo = cancelOrder.OrderNo,
                                PointsYear = cancelOrder.CreatedOn.Year,
                                AdjustmentTime = now,
                                IsAdd = true,
                                AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                                AdjustmentMemo = SimplConstants.SYSTEM_CANCEL_ORDER,
                                OriginalPoints = originalPoints,
                                AdjustmentPoints = mp,
                                ResultPoints = resultPoints,
                                LatestUpdatedOn = now,
                                UserPointsSummaryId = oriOrderUpsId
                            };
                            insertRefundMilitaryPointList.Add(refund);
                            // 如果退伍不年末清零
                            if (canNotUseMilitaryPointMemberList.Contains(user.MemberType.Value))
                            {
                                //建立公費點數異動紀錄
                                MilitaryPoints_AdjustmentRecord Reclaim = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = cancelOrder.CustomerId.ToString(),
                                    OrderNo = cancelOrder.OrderNo,
                                    PointsYear = cancelOrder.CreatedOn.Year,
                                    AdjustmentTime = now,
                                    IsAdd = false,
                                    AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                    OriginalPoints = resultPoints,
                                    AdjustmentPoints = mp,
                                    ResultPoints = originalPoints,
                                    LatestUpdatedOn = now,
                                    UserPointsSummaryId = oriOrderUpsId
                                };
                                insertRefundMilitaryPointList.Add(Reclaim);
                            }
                            else
                            {
                                MilitaryPoints_AdjustmentRecord Reclaim = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = cancelOrder.CustomerId.ToString(),
                                    OrderNo = cancelOrder.OrderNo,
                                    PointsYear = cancelOrder.CreatedOn.Year,
                                    AdjustmentTime = now,
                                    IsAdd = false,
                                    AdjustmentSource = SimplConstants.MP_TYPE_YEAR_CLEAN,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC,
                                    OriginalPoints = resultPoints,
                                    AdjustmentPoints = mp,
                                    ResultPoints = originalPoints,
                                    LatestUpdatedOn = now,
                                    UserPointsSummaryId = oriOrderUpsId
                                };
                                insertRefundMilitaryPointList.Add(Reclaim);
                            }
                        }
                    }
                    #endregion

                    #region 訂單紅利退還
                    if (cancelOrder.TotalBonus > 0)
                    {
                        // 訂單花費紅利
                        int bonus = (int)cancelOrder.TotalBonus;
                        // 紅利退還後，user紅利
                        int resultBonus = (user.AvailableBonus ?? 0) + bonus;

                        Bonus_AdjustmentRecord Refund = new Bonus_AdjustmentRecord()
                        {
                            UserId = cancelOrder.Customer.Id,
                            BonusYear = now.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.BONUS_TYPE_EC_ORDER,
                            AdjustmentBonus = bonus,
                            OriginalBonus = user.AvailableBonus ?? 0,
                            ResultBonus = resultBonus,
                            OrderNo = cancelOrder.OrderNo,
                            AdjustmentMemo = SimplConstants.SYSTEM_CANCEL_ORDER,
                            IsAdd = true,
                            LatestUpdatedOn = now
                        };
                        insertRefundBonusList.Add(Refund);
                        // 更新User 主檔
                        user.AvailableBonus += (int)cancelOrder.TotalBonus;
                        user.LatestUpdatedOn = now;
                    }
                    #endregion

                    #region 訂單購物金退還
                    if (cancelOrder.TotalVoucherDiscountPrice > 0)
                    {
                        // 訂單花費紅利
                        int voucher = (int)cancelOrder.TotalVoucherDiscountPrice;
                        // 紅利退還後，user紅利
                        int resultVoucher = (user.AvailableVoucher ?? 0) + voucher;

                        Voucher_AdjustmentRecord RefundVoucher = new Voucher_AdjustmentRecord()
                        {
                            UserId = cancelOrder.Customer.Id,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.VOUCHER_TYPE_EC_ORDER,
                            AdjustmentVoucher = voucher,
                            OriginalVoucher = user.AvailableVoucher ?? 0,
                            ResultVoucher = resultVoucher,
                            OrderNo = cancelOrder.OrderNo,
                            AdjustmentMemo = SimplConstants.SYSTEM_CANCEL_ORDER,
                            IsAdd = true,
                            LatestUpdatedOn = now
                        };
                        insertRefundVoucherList.Add(RefundVoucher);
                        // 更新User 主檔
                        user.AvailableVoucher += (int)cancelOrder.TotalVoucherDiscountPrice;
                        user.LatestUpdatedOn = now;
                    }
                    #endregion

                }

                #region 新增物流明細
                OrderLogisticsDetail old = new OrderLogisticsDetail
                {
                    OrderId = cancelOrder.Id,
                    LogisticsStatusCode = (int)OrderStatusSale.Canceled,
                    LogisticsTime = now
                };
                insertLogisticsList.Add(old);
                #endregion

                #region 更新商品明細、年度限購
                Dictionary<long, int> purchaseQuantity = new Dictionary<long, int>();
                List<long> productId = new List<long>();
                // 更新商品明細
                _orderProductDetailRepository.Query().Where(x => x.OrderId == cancelOrder.Id).ToList().ForEach(x =>
                {
                    x.LogisticsStatusCode = (int)OrderStatusSale.Canceled;
                    // 商品有花公費點數，返還限購
                    if (x.DetailTotalMilitaryPoints > 0 && cancelOrder.IsUsedMilitaryPointsStatus.HasValue && cancelOrder.IsUsedMilitaryPointsStatus.Value)
                    {
                        if (purchaseQuantity.ContainsKey(x.ProductId))
                        {
                            purchaseQuantity[x.ProductId] += x.SaleQuantity;
                        }
                        else
                        {
                            productId.Add(x.ProductId);
                            purchaseQuantity.Add(x.ProductId, x.SaleQuantity);
                        }
                    }
                });

                if (purchaseQuantity.Count > 0)
                {
                    // 更新限購
                    _orderPurchaseQuantityRepository.Query().Where(x => x.UserId == cancelOrder.Customer.Id && x.PurchaseYear == cancelOrder.CreatedOn.Year && productId.Contains(x.ProductId)).ToList().ForEach(x =>
                    {
                        if (purchaseQuantity.ContainsKey(x.ProductId))
                        {
                            x.Quantity -= purchaseQuantity[x.ProductId];
                            if (x.Quantity < 0)
                            {
                                x.Quantity = 0;
                            }
                        }
                    });
                }

                #endregion

                #region 發推播Email通知
                var messageLog = new MessageSendLog
                {
                    Type = 3,
                    IsPush = true,
                    IsSms = false,
                    IsEmail = !string.IsNullOrEmpty(cancelOrder.Customer.Email),
                    UserId = cancelOrder.Customer.Id,
                    IsRightNow = true,
                    Email = string.IsNullOrEmpty(cancelOrder.Customer.Email) ? null : cancelOrder.Customer.Email,
                    PhoneNumber = cancelOrder.Customer.PhoneNumber,
                    ScheduledDate = now,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = $"/member/order/detail?orderNo={cancelOrder.OrderNo}",
                    ClickUrl = $"/member/order/detail?orderNo={cancelOrder.OrderNo}",
                    Title = $"[{SimplConstants.EC_SYSTEM_NAME}]取消訂單{cancelOrder.OrderNo}提醒",
                    Content = $"抱歉!!由於你尚未完成線上付款動作，系統已自動取消該筆訂單，如仍有採購需要，煩請您重新選購下單，造成您的不便，敬請見諒。"
                };

                insertSendList.Add(messageLog);
                #endregion

                EcSaleOrderCancelRequest req = new EcSaleOrderCancelRequest();
                req.EcOrderNo = cancelOrder.OrderNo;
                req.OrderCancelReason = SimplConstants.SYSTEM_CANCEL_ORDER;
                req.OrderCancelTime = DateTime.Now;

                GetExtenalAPI18 api18 = _ecSaleOrderCancelService.GetAPI18(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                Thread.Sleep(1000);
                _logger.LogInformation($"{execDesc}確認點，OrderNo: {cancelOrder.OrderNo}，UserId: {userId}，結束");
            }
            

            _bonusAdjustmentRecordRepository.AddRange(insertRefundBonusList);
            _MilitaryPointsAdjustmentRecordRepository.AddRange(insertRefundMilitaryPointList);
            _voucherAdjustmentRecordRepository.AddRange(insertRefundVoucherList);
            _logger.LogInformation($"{execDesc}確認點，預計發送通知共 {insertSendList.Count}筆");
            _messageSendLogRepository.AddRange(insertSendList);
            _orderLogisticsDetailRepository.AddRange(insertLogisticsList);
            _orderRepository.SaveChanges();
            _logger.LogInformation($"{execDesc}，結束取消訂單處理");
        }

        /// <summary>
        /// 自動完成訂單
        /// </summary>
        /// <returns></returns>
        public async Task AutoFinishOrder()
        {
            string execDesc = "自動完成訂單(Service)";

            _logger.LogInformation($"{execDesc} 開始");
            DateTime now = DateTime.Now;
            List<OrderLogisticsDetail> insertLogisticsList = new List<OrderLogisticsDetail>();
            List<Order> updateOrderList = new List<Order>();

            // 取得自動取消天數
            var finishTime = await _systemValueRepository.Query().Where(x => x.Type == SimplConstants.AUTO_FINISH_ORDER).FirstOrDefaultAsync();
            int autoFinishDay = Int32.Parse(finishTime.Value);

            // 取得銷售訂單所有狀態
            var orderStatusSale = Enum.GetValues(typeof(OrderStatusSale)).Cast<int>().ToList();


            #region 取得訂單類型4/5/6，狀態110/115/120
            _logger.LogInformation($"{execDesc}，取得訂單列表");
            int[] nonMilitaryProduct = new int[] { (int)OrderType.NonMilitaryGeneral, (int)OrderType.NonMilitaryMeasure, (int)OrderType.NonMilitaryPreOrder };
            int[] availableOrderStatus = new int[] { (int)OrderStatusSale.PaymentReceived, (int)OrderStatusSale.Picking, (int)OrderStatusSale.Shipped };
            var finishOrderList = await _orderRepository.Query().Include(x => x.Customer)
                                                          .Where(x => x.TransactionType == (int)OrderTransactionType.Sale && x.OrderSource == (int)OrderSource.EC
                                                                      && x.ShippingMethod == (int)OrderShippingMethod.Delivery && nonMilitaryProduct.Contains(x.OrderType)
                                                                      && availableOrderStatus.Contains(x.OrderStatus)).ToListAsync();
            #endregion

            //完成配送處理
            _logger.LogInformation($"{execDesc}，開始 完成配送處理");
            foreach (var finishOrder in finishOrderList)
            {
                _orderProductDetailRepository.Query().Where(x => x.OrderId == finishOrder.Id && x.LogisticsStatusCode == (int)OrderStatusSale.Shipped).ToList().ForEach(x =>
                {
                    if (x.ShippingTime.HasValue && (x.ShippingTime.Value.Date.AddDays(autoFinishDay) < now))
                    {
                        updateOrderList.Add(finishOrder);
                        x.LogisticsStatusCode = (int)OrderStatusSale.Complete;
                        x.PickupTime = now;
                    }
                    else if (!x.ShippingTime.HasValue)
                    {
                        var old120 = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == finishOrder.Id && x.LogisticsStatusCode == (int)OrderStatusSale.Shipped).FirstOrDefault();
                        if (old120 != null)
                        {
                            if (old120.LogisticsTime.Date.AddDays(autoFinishDay) < now)
                            {
                                updateOrderList.Add(finishOrder);
                                x.LogisticsStatusCode = (int)OrderStatusSale.Complete;
                                x.PickupTime = now;
                            }
                        }
                    }
                });
            }
            _orderRepository.SaveChanges();
            foreach (var updateOrder in updateOrderList)
            {
                bool check = _orderProductDetailRepository.Query().Where(x => x.OrderId == updateOrder.Id && !x.IsReturn).All(x => x.LogisticsStatusCode == (int)OrderStatusSale.Complete);
                if (check)
                {
                    updateOrder.OrderStatus = (int)OrderStatusSale.Complete;
                    OrderLogisticsDetail old = new OrderLogisticsDetail
                    {
                        OrderId = updateOrder.Id,
                        LogisticsStatusCode = (int)OrderStatusSale.Complete,
                        LogisticsTime = now
                    };
                    insertLogisticsList.Add(old);
                }
                else
                {

                    var selectOrderStatus = _orderProductDetailRepository.Query().Where(x => x.OrderId == updateOrder.Id && !x.IsReturn).Select(x => x.LogisticsStatusCode);
                    int minOrderStatus = selectOrderStatus.Any() ? selectOrderStatus.Min() : 0;

                    if (minOrderStatus != 0 && orderStatusSale.Contains(minOrderStatus))
                    {
                        updateOrder.OrderStatus = minOrderStatus == (int)OrderStatusSale.PaymentReceived ? (updateOrder.IsPicked.HasValue ? (updateOrder.IsPicked.Value ? (int)OrderStatusSale.Picking : minOrderStatus) : minOrderStatus) : minOrderStatus;
                    }
                    OrderLogisticsDetail old = new OrderLogisticsDetail
                    {
                        OrderId = updateOrder.Id,
                        LogisticsStatusCode = (int)OrderStatusSale.CompletePart,
                        LogisticsTime = now
                    };
                    insertLogisticsList.Add(old);
                }
            }

            _logger.LogInformation($"{execDesc}，結束完成配送訂單處理");

            _orderLogisticsDetailRepository.AddRange(insertLogisticsList);
            _orderRepository.SaveChanges();
        }

        /// <summary>
        /// 查未收貨退貨未回倉明細
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> CheckNoPickUpCanceledReturnOrder()
        {
            string execDesc = "檢查未收貨退貨退貨單未回倉";
            _logger.LogInformation($"{execDesc} 開始");
            Dictionary<string, object> result = new Dictionary<string, object>();
            List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
            try
            {
                var pcList = _physicalChannelRepository.Query().ToList();
                // 未收貨退貨EC銷售訂單
                var noPickUpCanceledOrder = await _orderRepository.Query().Where(x => x.OrderStatus == (int)OrderStatusSale.NoPickUpCanceled && x.TransactionType == (int)OrderTransactionType.Sale && x.OrderSource == (int)OrderSource.EC)
                    .Select(x => new
                    {
                        x.Id,
                        x.OrderNo,
                        ShippingMethod = x.ShippingMethod == (int)OrderShippingMethod.Store ? "門市取貨" : x.ShippingMethod == (int)OrderShippingMethod.Delivery ? "宅配" : "",
                        x.StoreNo
                    }).ToListAsync();
                var noPickUpCanceledOrderNoList = noPickUpCanceledOrder.Select(x => x.OrderNo).ToList();

                // 退貨明細狀態201
                var returnProductDetail = await _orderProductDetailRepository.Query().Include(x =>x.Order)
                    .Where(x => noPickUpCanceledOrderNoList.Contains(x.Order.OriginalEcOrderNo) && x.Order.TransactionType == (int)OrderTransactionType.Return && x.Order.OrderStatus == (int)OrderStatusReturn.Created
                        && x.LogisticsStatusCode == (int)OrderStatusReturn.Created)
                    .GroupBy(g => new { g.OrderId, g.ProductBarCode }).Select(g => new
                        {
                            ReturnOrderId = g.Key.OrderId,
                            ReturnOrderNo = g.First().Order.OrderNo,
                            OriOrderNo = g.First().Order.OriginalEcOrderNo,
                            BarCode = g.Key.ProductBarCode,
                            g.First().ProductName,
                            Quantity = g.Sum(x => Math.Abs(x.SaleQuantity))
                        })
                    .ToListAsync();
                _logger.LogInformation($"{execDesc} 查退貨明細結束");
                int count = 1;
                foreach (var re in returnProductDetail)
                {
                    var oriOrder = noPickUpCanceledOrder.Where(x => x.OrderNo == re.OriOrderNo).FirstOrDefault();
                    string pcName = string.Empty;
                    if (!string.IsNullOrEmpty(oriOrder.StoreNo))
                    {
                        pcName = pcList.Where(x => x.StoreNo == oriOrder.StoreNo).FirstOrDefault().PC_Name;
                    }
                    Dictionary<string, object> res = new Dictionary<string, object>
                    {
                        { "ItemNo", count },
                        { "ReturnOrderNo", re.ReturnOrderNo },
                        { "OriOrderNo", re.OriOrderNo },
                        { "ShippingMethod",  oriOrder.ShippingMethod },
                        { "StoreNo", oriOrder.StoreNo ?? "" },
                        { "StoreName", pcName },
                        { "BarCode", re.BarCode },
                        { "ProductName", re.ProductName },
                        { "Quantity", re.Quantity }
                    };
                    dataList.Add(res);
                    count++;
                }
                _logger.LogInformation($"{execDesc} ,data共{dataList.Count}筆");
                if (dataList.Count > 0)
                {
                    IWorkbook workbook = new XSSFWorkbook();
                    ISheet sheet = workbook.CreateSheet("未取貨退貨未回倉商品明細");

                    // Font
                    IFont font = workbook.CreateFont();
                    font.FontHeightInPoints = 12;
                    font.FontName = "標楷體";
                    // FontBold
                    IFont fontBold = workbook.CreateFont();
                    fontBold.IsBold = false;
                    fontBold.FontHeightInPoints = 12;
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
                    style.WrapText = true;
                    style.VerticalAlignment = VerticalAlignment.Center;
                    // StyleTitle
                    ICellStyle styleTitle = workbook.CreateCellStyle();
                    styleTitle.CloneStyleFrom(style);
                    styleTitle.SetFont(fontBold);
                    styleTitle.Alignment = HorizontalAlignment.Center;


                    _logger.LogInformation($"{execDesc} ,data開始寫入excel");

                    IRow row;
                    ICell cell;
                    int rowIndex = default;
                    row = sheet.CreateRow(rowIndex);
                    foreach (KeyValuePair<int, string> dict in new Dictionary<int, string> { 
                        { 0, "項次" }, { 1, "退貨單編號" }, { 2, "原訂單編號" }, { 3, "配送方式" }, { 4, "門市編號" }, { 5, "門市名稱" }, { 6, "貨號" }, { 7, "商品名稱" }, { 8, "數量" } })
                    {
                        int key = dict.Key;
                        cell = row.CreateCell(key);
                        cell.SetCellValue(dict.Value);
                        cell.CellStyle = styleTitle;
                        if (key == 0 || key == 8) { sheet.SetColumnWidth(key, 7 * 256); }
                        else if (key == 1 || key == 2) { sheet.SetColumnWidth(key, 25 * 256); }
                        else if (key == 3 || key == 4 || key == 6) { sheet.SetColumnWidth(key, 12 * 256); }
                        else if (key == 5) { sheet.SetColumnWidth(key, 30 * 256); }
                        else if (key == 7) { sheet.SetColumnWidth(key, 35 * 256); }
                    }
                    rowIndex++;
                    int maxColumns = 0;
                    foreach (var data in dataList)
                    {
                        IRow sRow = sheet.CreateRow(rowIndex);
                        var col = 0;
                        foreach (var d in data)
                        {
                            if (col == 8)
                            {
                                cell = sRow.CreateCell(col);
                                cell.SetCellValue((int)d.Value);
                                cell.CellStyle = style;
                            }
                            else
                            {
                                cell = sRow.CreateCell(col);
                                cell.SetCellValue(d.Value.ToString());
                                cell.CellStyle = style;
                            }

                            col++;
                        }
                        rowIndex++;
                        maxColumns = Math.Max(maxColumns, sRow.LastCellNum);
                    }

                    _logger.LogInformation($"{execDesc} ,data寫入excel結束");

                    MemoryStream ms = new MemoryStream();
                    workbook.Write(ms);

                    result.Add("success", true);
                    result.Add("data", ms.ToArray());
                    result.Add("message", "查詢成功");
                }
                else
                {
                    _logger.LogInformation($"{execDesc} ,查無資料");
                    result.Add("success", true);
                    result.Add("message", "查無資料");
                }
            }
            catch (Exception ex)
            {
                result.Add("success", false);
                result.Add("message", $"{execDesc},發生錯誤");
                _logger.LogError(ex, $"{execDesc},發生錯誤");
            }
            return result;
        }

        public void ChangePaymentMethod (Order order, int paymentMethod)
        {
            try
            {
                order.PaymentMethod = paymentMethod;
                _orderRepository.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "變更支付方式發生錯誤");
            }
        }

        public async Task<(bool,string)> ChechReturnEnable(Order order)
        {
            DateTime now = DateTime.Now;
            #region 禁止退貨期限
            var sysValues = await _systemValueRepository.Query()
                .Where(x => x.Type == SimplConstants.ANNUAL_NONRETURNABLE_STARTDATE || x.Type == SimplConstants.ANNUAL_NONRETURNABLE_ENDDATE)
                .ToListAsync();
            var sysNonReturnStart = sysValues.FirstOrDefault(x => x.Type == SimplConstants.ANNUAL_NONRETURNABLE_STARTDATE);
            var sysNonReturnEnd = sysValues.FirstOrDefault(x => x.Type == SimplConstants.ANNUAL_NONRETURNABLE_ENDDATE);

            DateTime nonReturnStartDate;
            DateTime nonReturnEndDate;
            if (DateTime.TryParseExact(sysNonReturnStart.Value, "MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime nrStartDate))
            {
                nonReturnStartDate = new DateTime(now.Year, nrStartDate.Month, nrStartDate.Day);
            }
            else
            {
                nonReturnStartDate = new DateTime(now.Year, 12, 15);
            }
            if (DateTime.TryParseExact(sysNonReturnEnd.Value, "MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime nrEndDate))
            {
                nonReturnEndDate = new DateTime(now.Year, nrEndDate.Month, nrEndDate.Day);
            }
            else
            {
                nonReturnEndDate = new DateTime(now.Year, 12, 31);
            }
            #endregion

            if(order.CreatedOn.Year != now.Year)
            {
                return (false, "此訂單非本年度訂單，若您有退貨需求，請至門市或致電客服中心 0809-095008，由客服專員人工為您服務。\n造成不便之處，還請見諒。");
            }
            if(now > nonReturnStartDate.AddDays(1) && now < nonReturnEndDate.AddDays(1))
            {
                return (false, "因應年度會計作業，今年度退貨申請只到12/15，若您有退貨需求，請至門市或致電客服中心 0809-095008，由客服專員人工為您服務。\n造成不便之處，還請見諒。");
            }
            return (true, "");
        }

        public async Task<(bool, string)> PlaceOrderEnable (bool isFirstDayOfYear)
        {
            DateTime now = DateTime.Now;
            #region 不受理訂單的時間

            var sysValues = await _systemValueRepository.Query()
                .Where(x => x.Type == SimplConstants.DATETIME_CANNOTPLACEORDER_START || x.Type == SimplConstants.DATETIME_CANNOTPLACEORDER_END)
                .ToListAsync();
            var cannotplaceorderStart = sysValues.Where(x => x.Type == SimplConstants.DATETIME_CANNOTPLACEORDER_START).Select(x => x.Value).FirstOrDefault();
            var cannotplaceorderEnd = sysValues.Where(x => x.Type == SimplConstants.DATETIME_CANNOTPLACEORDER_END).Select(x => x.Value).FirstOrDefault();
            int currentYear = DateTime.Now.Year; // 取得當前年份
            string cannotplaceorderStartString = string.Empty;
            string cannotplaceorderEndString = string.Empty;

            if (isFirstDayOfYear)
            {
                cannotplaceorderStartString = $"{currentYear-1}-{cannotplaceorderStart}";
                cannotplaceorderEndString = $"{currentYear}-{cannotplaceorderEnd}";
            }
            else
            {
                cannotplaceorderStartString = $"{currentYear}-{cannotplaceorderStart}";
                cannotplaceorderEndString = $"{currentYear + 1}-{cannotplaceorderEnd}";
            }

            DateTime dateCannotplaceorderStart;
            DateTime dateCannotplaceorderEnd;
            if (DateTime.TryParseExact(cannotplaceorderStartString, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime nrStartDate))
            {
                dateCannotplaceorderStart = nrStartDate;
            }
            else
            {
                dateCannotplaceorderStart = new DateTime(now.Year, 12, 31, 23, 0, 0);
            }
            
            if (DateTime.TryParseExact(cannotplaceorderEndString, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime nrEndDate))
            {
                dateCannotplaceorderEnd = nrEndDate;
            }
            else
            {
                dateCannotplaceorderEnd = new DateTime(now.Year+1, 01, 01, 01, 0, 0);
            }
            #endregion
            string startFormatted = $"{dateCannotplaceorderStart.Year - 1911}/{dateCannotplaceorderStart:MM/dd HH:mm}";
            string endFormatted = $"{dateCannotplaceorderEnd.Year - 1911}/{dateCannotplaceorderEnd:MM/dd HH:mm}";
            if (DateTime.Now > dateCannotplaceorderStart && DateTime.Now < dateCannotplaceorderEnd)
            {
                return (false, $"本站{startFormatted} ~ {endFormatted}間停止下單，如有任何疑問，請致電客服中心 0809-095008，由客服專員人工為您服務。\n造成不便之處，還請見諒。");
            }
            return (true, "");
        }

    }
}
