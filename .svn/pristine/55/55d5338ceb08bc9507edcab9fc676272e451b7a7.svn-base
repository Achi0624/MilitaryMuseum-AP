using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Crypto;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Helpers;
using SimplCommerce.Infrastructure.Web.SmartTable;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Events;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Orders.Services;
using SimplCommerce.Module.Catalog.Models;
using System.IO;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;

namespace SimplCommerce.Module.Orders.Areas.Orders.Controllers
{
    [Area("Orders")]
    [Route("api/orders")]
    public class OrderApiController : Controller
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IWorkContext _workContext;
        private readonly IMediator _mediator;
        private readonly ICurrencyService _currencyService;
        private readonly IOrderService _orderService;
        private readonly IMemberService _memberService;
        private readonly IPublicPhysicalChannelService _publicPhysicalChannelService;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IRepository<OrdersClothingSize> _ordersClothingSizeRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountDetailRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Case> _caseRepository;
        private readonly IRepository<CaseCategory> _caseCategoryRepository;
        private readonly ILogger _logger;
        private readonly SimplDbContext _dbContext;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IExternalApiService _iExternalApiService;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IRepository<Product> _productRepository;
        private readonly IMeasurementsOrderService _measurementsOrderService;
        private readonly IEcOrderReturnService _ecOrderReturnService;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountRepository;



        public OrderApiController(IRepository<Order> orderRepository, IWorkContext workContext, IMediator mediator, ICurrencyService currencyService,
            IOrderService orderService,
            IMemberService memberService,
            IPublicPhysicalChannelService publicPhysicalChannelService,
            IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository,
            IRepository<OrdersClothingSize> ordersClothingSizeRepository,
            IRepository<OrderProductDetail> orderProductDetailRepository,
            IRepository<OrderDiscountDetail> orderDiscountDetailRepository,
            IRepository<User> userRepository,
            IRepository<Case> caseRepository,
            IRepository<CaseCategory> caseCategoryRepository,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IExternalApiService iExternalApiService,
            SimplDbContext dbContext,
            IApiLogService apiLogServiceRepository,
            IOrderNoticeService orderNoticeService,
            IRepository<Product> productRepository,
            IMeasurementsOrderService measurementsOrderService,
            IRepository<OrderDiscountDetail> orderDiscountRepository,
            IEcOrderReturnService ecOrderReturnService,
            ILoggerFactory loggerFactory)
        {
            _orderRepository = orderRepository;
            _workContext = workContext;
            _mediator = mediator;
            _currencyService = currencyService;
            _orderService = orderService;
            _memberService = memberService;
            _publicPhysicalChannelService = publicPhysicalChannelService;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _ordersClothingSizeRepository = ordersClothingSizeRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderDiscountDetailRepository = orderDiscountDetailRepository;
            _userRepository = userRepository;
            _caseRepository = caseRepository;
            _caseCategoryRepository = caseCategoryRepository;
            _dbContext = dbContext;
            _logger = loggerFactory.CreateLogger<OrderApiController>();
            _physicalChannelRepository = physicalChannelRepository;
            _iExternalApiService = iExternalApiService;
            _apiLogServiceRepository = apiLogServiceRepository;
            _orderNoticeService = orderNoticeService;
            _productRepository = productRepository;
            _measurementsOrderService = measurementsOrderService;
            _ecOrderReturnService = ecOrderReturnService;
            _orderDiscountRepository = orderDiscountRepository;


        }

        [HttpGet]
        public async Task<ActionResult> Get(int status, int numRecords)
        {
            var orderStatus = (OrderStatus)status;
            if ((numRecords <= 0) || (numRecords > 100))
            {
                numRecords = 5;
            }

            var query = _orderRepository.Query();
            if (orderStatus != 0)
            {
                query = query.Where(x => x.OrderStatusOld == orderStatus);
            }

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin"))
            {
                query = query.Where(x => x.VendorId == currentUser.VendorId);
            }

            var model = query.OrderByDescending(x => x.CreatedOn)
                .Take(numRecords)
                .Select(x => new
                {
                    x.Id,
                    CustomerName = x.Customer.FullName,
                    x.OrderTotal,
                    OrderTotalString = _currencyService.FormatCurrency((decimal)x.OrderTotal),
                    OrderStatus = x.OrderStatusOld.ToString(),
                    x.CreatedOn
                });

            return Json(model);
        }

        [HttpPost("grid")]
        public async Task<ActionResult> List([FromBody] SmartTableParam param)
        {
            var query = _orderRepository
                .Query();

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin"))
            {
                query = query.Where(x => x.VendorId == currentUser.VendorId);
            }

            if (param.Search.PredicateObject != null)
            {
                dynamic search = param.Search.PredicateObject;
                if (search.Id != null)
                {
                    long id = search.Id;
                    query = query.Where(x => x.Id == id);
                }

                if (search.Status != null)
                {
                    var status = (OrderStatus)search.Status;
                    query = query.Where(x => x.OrderStatusOld == status);
                }

                if (search.CustomerName != null)
                {
                    string customerName = search.CustomerName;
                    query = query.Where(x => x.Customer.FullName.Contains(customerName));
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

            var orders = query.ToSmartTableResult(
                param,
                order => new
                {
                    order.Id,
                    CustomerName = order.Customer.FullName,
                    order.OrderTotal,
                    OrderTotalString = _currencyService.FormatCurrency((decimal)order.OrderTotal),
                    OrderStatus = order.OrderStatusOld.ToString(),
                    order.CreatedOn
                });

            return Json(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var order = _orderRepository
                .Query()
                .Include(x => x.ShippingAddress).ThenInclude(x => x.District)
                .Include(x => x.ShippingAddress).ThenInclude(x => x.StateOrProvince)
                .Include(x => x.ShippingAddress).ThenInclude(x => x.Country)
                .Include(x => x.OrderItems).ThenInclude(x => x.Product).ThenInclude(x => x.ThumbnailImage)
                .Include(x => x.OrderItems).ThenInclude(x => x.Product).ThenInclude(x => x.OptionCombinations).ThenInclude(x => x.Option)
                .Include(x => x.Customer)
                .FirstOrDefault(x => x.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin") && order.VendorId != currentUser.VendorId)
            {
                return BadRequest(new { error = "You don't have permission to manage this order" });
            }

            var model = new OrderDetailVm(_currencyService)
            {
                Id = order.Id,
                IsMasterOrder = (bool)order.IsMasterOrder,
                CreatedOn = order.CreatedOn,
                OrderStatus = (int)order.OrderStatusOld,
                OrderStatusString = order.OrderStatusOld.ToString(),
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.FullName,
                CustomerEmail = order.Customer.Email,
                ShippingMethod = order.ShippingMethod.ToString(),
                PaymentMethod = order.PaymentMethod.ToString(),
                PaymentFeeAmount = (decimal)order.PaymentFeeAmount,
                Subtotal = (decimal)order.SubTotal,
                DiscountAmount = (decimal)order.DiscountAmount,
                SubTotalWithDiscount = (decimal)order.SubTotalWithDiscount,
                TaxAmount = (decimal)order.TaxAmount,
                ShippingAmount = order.ShippingFeeAmount,
                OrderTotal = (decimal)order.OrderTotal,
                OrderNote = order.OrderNote,
                ShippingAddress = new ShippingAddressVm
                {
                    AddressLine1 = order.ShippingAddress.AddressLine1,
                    CityName = order.ShippingAddress.City,
                    ZipCode = order.ShippingAddress.ZipCode,
                    ContactName = order.ShippingAddress.ContactName,
                    DistrictName = order.ShippingAddress.District?.Name,
                    StateOrProvinceName = order.ShippingAddress.StateOrProvince.Name,
                    Phone = order.ShippingAddress.Phone
                },
                OrderItems = order.OrderItems.Select(x => new OrderItemVm(_currencyService)
                {
                    Id = x.Id,
                    ProductId = x.Product.Id,
                    ProductName = x.Product.Name,
                    ProductPrice = x.ProductPrice,
                    Quantity = x.Quantity,
                    DiscountAmount = x.DiscountAmount,
                    TaxAmount = x.TaxAmount,
                    TaxPercent = x.TaxPercent,
                    VariationOptions = OrderItemVm.GetVariationOption(x.Product)
                }).ToList()
            };

            if ((bool)order.IsMasterOrder)
            {
                model.SubOrderIds = _orderRepository.Query().Where(x => x.ParentId == order.Id).Select(x => x.Id).ToList();
            }

            await _mediator.Publish(new OrderDetailGot { OrderDetailVm = model });

            return Json(model);
        }

        [HttpPost("change-order-status/{id}")]
        public async Task<IActionResult> ChangeStatus(long id, [FromBody] OrderStatusForm model)
        {
            var order = _orderRepository.Query().FirstOrDefault(x => x.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin") && order.VendorId != currentUser.VendorId)
            {
                return BadRequest(new { error = "You don't have permission to manage this order" });
            }

            if (Enum.IsDefined(typeof(OrderStatus), model.StatusId))
            {
                var oldStatus = order.OrderStatusOld;
                order.OrderStatusOld = (OrderStatus)model.StatusId;
                await _orderRepository.SaveChangesAsync();

                var orderStatusChanged = new OrderChanged
                {
                    OrderId = order.Id,
                    OldStatus = oldStatus,
                    NewStatus = order.OrderStatusOld,
                    Order = order,
                    UserId = currentUser.Id,
                    Note = model.Note
                };

                await _mediator.Publish(orderStatusChanged);
                return Accepted();
            }

            return BadRequest(new { Error = "unsupported order status" });
        }

        [HttpGet("order-status")]
        public IActionResult GetOrderStatus()
        {
            var model = EnumHelper.ToDictionary(typeof(OrderStatus)).Select(x => new { Id = x.Key, Name = x.Value });

            return Json(model);
        }

        [HttpPost("export")]
        public async Task<ActionResult<OrderExportVm>> Export([FromBody] SmartTableParam param)
        {
            var query = _orderRepository.Query();

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin"))
            {
                query = query.Where(x => x.VendorId == currentUser.VendorId);
            }

            if (param.Search.PredicateObject != null)
            {
                dynamic search = param.Search.PredicateObject;
                if (search.Id != null)
                {
                    long id = search.Id;
                    query = query.Where(x => x.Id == id);
                }

                if (search.Status != null)
                {
                    var status = (OrderStatus)search.Status;
                    query = query.Where(x => x.OrderStatusOld == status);
                }

                if (search.CustomerName != null)
                {
                    string customerName = search.CustomerName;
                    query = query.Where(x => x.Customer.FullName.Contains(customerName));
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

            var orders = await query
                .Select(x => new OrderExportVm
                {
                    Id = x.Id,
                    OrderStatus = (int)x.OrderStatusOld,
                    IsMasterOrder = (bool)x.IsMasterOrder,
                    DiscountAmount = (decimal)x.DiscountAmount,
                    CreatedOn = x.CreatedOn,
                    OrderStatusString = x.OrderStatusOld.GetDisplayName(),
                    PaymentFeeAmount = (decimal)x.PaymentFeeAmount,
                    OrderTotal = (decimal)x.OrderTotal,
                    Subtotal = (decimal)x.SubTotal,
                    SubtotalWithDiscount = (decimal)x.SubTotalWithDiscount,
                    PaymentMethod = x.PaymentMethod.ToString(),
                    ShippingAmount = x.ShippingFeeAmount,
                    ShippingMethod = x.ShippingMethod.ToString(),
                    TaxAmount = (decimal)x.TaxAmount,
                    CustomerId = x.CustomerId,
                    CustomerName = x.Customer.FullName,
                    CustomerEmail = x.Customer.Email,
                    LatestUpdatedOn = x.LatestUpdatedOn,
                    Coupon = x.CouponCode,
                    Items = x.OrderItems.Count(),
                    BillingAddressId = (long)x.BillingAddressId,
                    BillingAddressAddressLine1 = x.BillingAddress.AddressLine1,
                    BillingAddressAddressLine2 = x.BillingAddress.AddressLine2,
                    BillingAddressContactName = x.BillingAddress.ContactName,
                    BillingAddressCountryName = x.BillingAddress.Country.Name,
                    BillingAddressDistrictName = x.BillingAddress.District.Name,
                    BillingAddressZipCode = x.BillingAddress.ZipCode,
                    BillingAddressPhone = x.BillingAddress.Phone,
                    BillingAddressStateOrProvinceName = x.BillingAddress.StateOrProvince.Name,
                    ShippingAddressAddressLine1 = x.ShippingAddress.AddressLine1,
                    ShippingAddressAddressLine2 = x.ShippingAddress.AddressLine2,
                    ShippingAddressId = (long)x.ShippingAddressId,
                    ShippingAddressContactName = x.ShippingAddress.ContactName,
                    ShippingAddressCountryName = x.ShippingAddress.Country.Name,
                    ShippingAddressDistrictName = x.ShippingAddress.District.Name,
                    ShippingAddressPhone = x.ShippingAddress.Phone,
                    ShippingAddressStateOrProvinceName = x.ShippingAddress.StateOrProvince.Name,
                    ShippingAddressZipCode = x.ShippingAddress.ZipCode
                })
                .ToListAsync();

            foreach (var order in orders)
            {
                order.SubtotalString = _currencyService.FormatCurrency(order.Subtotal);
                order.DiscountAmountString = _currencyService.FormatCurrency(order.DiscountAmount);
                order.SubtotalWithDiscountString = _currencyService.FormatCurrency(order.SubtotalWithDiscount);
                order.TaxAmountString = _currencyService.FormatCurrency(order.TaxAmount);
                order.ShippingAmountString = _currencyService.FormatCurrency(order.ShippingAmount);
                order.PaymentFeeAmountString = _currencyService.FormatCurrency(order.PaymentFeeAmount);
                order.OrderTotalString = _currencyService.FormatCurrency(order.OrderTotal);
            }

            var csvString = CsvConverter.ExportCsv(orders);
            var csvBytes = Encoding.UTF8.GetBytes(csvString);
            // MS Excel need the BOM to display UTF8 Correctly
            var csvBytesWithUTF8BOM = Encoding.UTF8.GetPreamble().Concat(csvBytes).ToArray();
            return File(csvBytesWithUTF8BOM, "text/csv", "orders-export.csv");
        }

        [HttpPost("lines-export")]
        public async Task<ActionResult<OrderLineExportVm>> OrderLinesExport([FromBody] SmartTableParam param, [FromServices] IRepository<OrderItem> orderItemRepository)
        {
            var query = orderItemRepository.Query();

            var currentUser = await _workContext.GetCurrentUser();
            if (!User.IsInRole("admin"))
            {
                query = query.Where(x => x.Order.VendorId == currentUser.VendorId);
            }

            if (param.Search.PredicateObject != null)
            {
                dynamic search = param.Search.PredicateObject;
                if (search.Id != null)
                {
                    long id = search.Id;
                    query = query.Where(x => x.Id == id);
                }

                if (search.Status != null)
                {
                    var status = (OrderStatus)search.Status;
                    query = query.Where(x => x.Order.OrderStatusOld == status);
                }

                if (search.CustomerName != null)
                {
                    string customerName = search.CustomerName;
                    query = query.Where(x => x.Order.Customer.FullName.Contains(customerName));
                }

                if (search.CreatedOn != null)
                {
                    if (search.CreatedOn.before != null)
                    {
                        DateTimeOffset before = search.CreatedOn.before;
                        query = query.Where(x => x.Order.CreatedOn <= before);
                    }

                    if (search.CreatedOn.after != null)
                    {
                        DateTimeOffset after = search.CreatedOn.after;
                        query = query.Where(x => x.Order.CreatedOn >= after);
                    }
                }
            }

            var orderItems = await query
                            .Select(x => new OrderLineExportVm()
                            {
                                Id = x.Id,
                                OrderStatus = (int)x.Order.OrderStatusOld,
                                IsMasterOrder = (bool)x.Order.IsMasterOrder,
                                DiscountAmount = (decimal)x.Order.DiscountAmount,
                                CreatedOn = x.Order.CreatedOn,
                                OrderStatusString = x.Order.OrderStatusOld.ToString(),
                                PaymentFeeAmount = (decimal)x.Order.PaymentFeeAmount,
                                OrderTotal = (decimal)x.Order.OrderTotal,
                                Subtotal = (decimal)x.Order.SubTotal,
                                SubtotalWithDiscount = (decimal)x.Order.SubTotalWithDiscount,
                                PaymentMethod = x.Order.PaymentMethod.ToString(),
                                ShippingAmount = x.Order.ShippingFeeAmount,
                                ShippingMethod = x.Order.ShippingMethod.ToString(),
                                TaxAmount = (decimal)x.Order.TaxAmount,
                                CustomerId = x.Order.CustomerId,
                                CustomerName = x.Order.Customer.FullName,
                                CustomerEmail = x.Order.Customer.Email,
                                LatestUpdatedOn = x.Order.LatestUpdatedOn,
                                Coupon = x.Order.CouponCode,
                                Items = x.Order.OrderItems.Count(),
                                BillingAddressId = (long)x.Order.BillingAddressId,
                                BillingAddressAddressLine1 = x.Order.BillingAddress.AddressLine1,
                                BillingAddressAddressLine2 = x.Order.BillingAddress.AddressLine2,
                                BillingAddressContactName = x.Order.BillingAddress.ContactName,
                                BillingAddressCountryName = x.Order.BillingAddress.Country.Name,
                                BillingAddressDistrictName = x.Order.BillingAddress.District.Name,
                                BillingAddressZipCode = x.Order.BillingAddress.ZipCode,
                                BillingAddressPhone = x.Order.BillingAddress.Phone,
                                BillingAddressStateOrProvinceName = x.Order.BillingAddress.StateOrProvince.Name,
                                ShippingAddressAddressLine1 = x.Order.ShippingAddress.AddressLine1,
                                ShippingAddressAddressLine2 = x.Order.ShippingAddress.AddressLine2,
                                ShippingAddressId = (long)x.Order.ShippingAddressId,
                                ShippingAddressContactName = x.Order.ShippingAddress.ContactName,
                                ShippingAddressCountryName = x.Order.ShippingAddress.Country.Name,
                                ShippingAddressDistrictName = x.Order.ShippingAddress.District.Name,
                                ShippingAddressPhone = x.Order.ShippingAddress.Phone,
                                ShippingAddressStateOrProvinceName = x.Order.ShippingAddress.StateOrProvince.Name,
                                ShippingAddressZipCode = x.Order.ShippingAddress.ZipCode,
                                OrderLineDiscountAmount = x.DiscountAmount,
                                OrderLineQuantity = x.Quantity,
                                OrderLineTaxAmount = x.TaxAmount,
                                OrderLineTaxPercent = x.TaxPercent,
                                OrderLineId = x.Id,
                                ProductId = x.ProductId,
                                ProductName = x.Product.Name,
                                ProductPrice = x.ProductPrice
                            })
                            .ToListAsync();

            foreach (var item in orderItems)
            {
                item.SubtotalString = _currencyService.FormatCurrency(item.Subtotal);
                item.DiscountAmountString = _currencyService.FormatCurrency(item.DiscountAmount);
                item.SubtotalWithDiscountString = _currencyService.FormatCurrency(item.SubtotalWithDiscount);
                item.TaxAmountString = _currencyService.FormatCurrency(item.TaxAmount);
                item.ShippingAmountString = _currencyService.FormatCurrency(item.ShippingAmount);
                item.PaymentFeeAmountString = _currencyService.FormatCurrency(item.PaymentFeeAmount);
                item.OrderTotalString = _currencyService.FormatCurrency(item.OrderTotal);

                item.OrderLineTaxAmountString = _currencyService.FormatCurrency(item.OrderLineTaxAmount);
                item.OrderLineProductPriceString = _currencyService.FormatCurrency(item.ProductPrice);
                item.OrderLineDiscountAmountString = _currencyService.FormatCurrency(item.OrderLineDiscountAmount);
                item.OrderLineTotalString = _currencyService.FormatCurrency(item.OrderLineTotal);
                item.OrderLineRowTotalString = _currencyService.FormatCurrency(item.OrderLineRowTotal);
            }

            var csvString = CsvConverter.ExportCsv(orderItems);
            var csvBytes = Encoding.UTF8.GetBytes(csvString);
            // MS Excel need the BOM to display UTF8 Correctly
            var csvBytesWithUTF8BOM = Encoding.UTF8.GetPreamble().Concat(csvBytes).ToArray();
            return File(csvBytesWithUTF8BOM, "text/csv", "order-lines-export.csv");
        }

        // 備註：以下的 action 才是我們有在用的功能

        /// <summary>
        /// 查詢後台訂單列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/list")]
        public IActionResult QueryOrderListBackend([FromBody] OrderQueryListBackendForm form)
        {
            try
            {
                var message = string.Empty;
                var resultList = _orderService.QueryOrderListBackend(form);

                return Json(resultList);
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
        [HttpGet("query/detail/{orderNo}")]
        public async Task<IActionResult> QueryOrderDetailBackend(string orderNo)
        {
            try
            {
                var success = false;
                var message = string.Empty;
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(orderNo))
                {
                    message = "沒有訂單編號。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var order = await _orderRepository.Query()
                                        .Where(x => x.OrderNo == orderNo)
                                        .FirstOrDefaultAsync();
                if (order != null)
                {
                    var productList = _orderService.QueryOrderProductDetail(order.Id);
                    var detailList = productList
                                        .GroupBy(x => new { x.ProductBarCode, x.LogisticsStatusCode, x.PreOrderShippingDate })
                                        .Select(x => new OrderProductDetail
                                        {
                                            ProductId = x.First().ProductId,
                                            ProductBarCode = x.Key.ProductBarCode,
                                            ProductName = x.First().ProductName,
                                            LogisticsStatusCode = x.First().LogisticsStatusCode,
                                            SalePrice = x.First().SalePrice,
                                            SaleQuantity = x.Sum(y => y.SaleQuantity),
                                            DetailTotalPrice = x.Sum(y => y.DetailTotalPrice),
                                            DetailTotalPayment = x.Sum(y => y.DetailTotalPayment),
                                            DetailTotalMilitaryPoints = x.Sum(y => y.DetailTotalMilitaryPoints),
                                            ReturnReason = x.First().ReturnReason,
                                            PreOrderShippingDate = x.First().PreOrderShippingDate,
                                        });
                    var returnList = productList.Where(x => !x.IsReturn)
                                        .GroupBy(x => new { x.ProductBarCode, x.LogisticsStatusCode, x.PreOrderShippingDate })
                                        .Select(x => new OrderProductDetail
                                        {
                                            DetailSortNo = x.First().DetailSortNo,
                                            ProductId = x.First().ProductId,
                                            ProductBarCode = x.Key.ProductBarCode,
                                            ProductName = x.First().ProductName,
                                            LogisticsStatusCode = x.First().LogisticsStatusCode,
                                            SalePrice = x.First().SalePrice,
                                            SaleQuantity = x.Sum(y => y.SaleQuantity),
                                            DetailTotalPrice = x.Sum(y => y.DetailTotalPrice),
                                            DetailTotalPayment = x.Sum(y => y.DetailTotalPayment),
                                            DetailTotalMilitaryPoints = x.Sum(y => y.DetailTotalMilitaryPoints),
                                            ReturnReason = x.First().ReturnReason,
                                            PreOrderShippingDate = x.First().PreOrderShippingDate,
                                        });
                    _logger.LogInformation($"detailList: {JsonConvert.SerializeObject(detailList.ToList())}");
                    var bonusDetailList = _orderService.QueryOrderDiscountDetail(order.Id).GroupBy(x => x.BarCode)
                                        .Select(x => new 
                                        {
                                            ProductId = x.First().ProductId,
                                            BarCode = x.Key,
                                            DiscountPrice = x.Sum(y => y.DiscountPrice),
                                            Bonus = x.Sum(y => y.Bonus),
                                            Voucher = x.Where(x => x.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).Sum( x => x.DiscountPrice)
                                        });
                    _logger.LogInformation($"bonusDetailList: {JsonConvert.SerializeObject(bonusDetailList.ToList())}");
                    var joinedData = from detail in detailList
                                     join bonusDetail in bonusDetailList
                                     on detail.ProductBarCode equals bonusDetail.BarCode into joinedDetails
                                     from bonusDetail in joinedDetails.DefaultIfEmpty()
                                     select new
                                     {
                                         detail.ProductId,
                                         detail.ProductBarCode,
                                         detail.ProductName,
                                         detail.LogisticsStatusCode,
                                         detail.SalePrice,
                                         detail.SaleQuantity,
                                         detail.DetailTotalPrice,
                                         detail.DetailTotalPayment,
                                         detail.DetailTotalMilitaryPoints,
                                         detail.ReturnReason,
                                         detail.PreOrderShippingDate,
                                         DiscountPrice = bonusDetail != null ? bonusDetail.DiscountPrice : 0,
                                         Bonus = bonusDetail != null ? bonusDetail.Bonus : 0,
                                         Voucher = bonusDetail != null ? bonusDetail.Voucher : 0,

                                     };
                    _logger.LogInformation($"joinedData: {JsonConvert.SerializeObject(joinedData.ToList())}");
                    var returnAndExchangeOrder = await _orderRepository.Query()
                        .Where(x => (x.OriginalEcOrderNo == orderNo && x.TransactionType == (int)OrderTransactionType.Return)
                                || (x.FirstOrderNo == orderNo && x.TransactionType == (int)OrderTransactionType.Exchange))
                        .OrderByDescending(x => x.CreatedOn)
                        .ToListAsync();
                    var userInfo = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                    var logisticsList = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id).OrderBy(x => x.LogisticsTime).ThenBy(x => x.LogisticsStatusCode).ToList();
                    var orderClothingSizeList = _ordersClothingSizeRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                    var orderAgent = _orderService.GetOrderAgent(order.Id);
                    var orderCaseList = _caseRepository.Query().Where(x => x.RelatedOrderNo == order.OrderNo).ToList();
                    var categoryList = await _caseCategoryRepository.Query().Where(x => !x.IsDeleted).OrderBy(x => x.Id).ToListAsync();
                    // 這邊起一個新物件，不跟前端的API共用，怕有衝突
                    var orderDetail = new
                    {
                        Order = order,
                        ReturnAndExchangeOrder = returnAndExchangeOrder,
                        UserInfo = userInfo,
                        OrderProductDetailList = joinedData,
                        OrderLogisticsDetailList = logisticsList.Select(x => new
                        {
                            logisticsStatusCode = x.LogisticsStatusCode,
                            logisticsTime = x.LogisticsTime,
                            logisticsTrackingNumber = x.LogisticsTrackingNumber,
                            partDeliveryReason = x.PartDeliveryReason
                        }),
                        OrderClothingSizeList = orderClothingSizeList,
                        OrderAgent = (orderAgent != null ? orderAgent : null),
                        OrderCaseList = orderCaseList,
                        ReturnList = returnList
                    };

                    message = "查詢訂單明細成功。";
                    success = true;
                    res.Add("data", orderDetail);
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    res.Add("data", null);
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
        /// 查詢後台點數異動紀錄列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/pointsRecordList")]
        public IActionResult QueryMilitaryPointsAdjustmentRecordList([FromBody] QueryPointsRecordForm form)
        {
            try
            {
                _logger.LogInformation($"查詢後台點數異動紀錄列表 開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                var success = false;
                var message = string.Empty;
                var res = new Dictionary<string, object>();

                if (form == null || form?.UserId == 0)
                {
                    message = "找不到使用者。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var userInfo = _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefault();
                if (userInfo == null)
                {
                    message = "找不到使用者。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var resultList = _orderService.QueryMilitaryPointsAdjustmentRecordList(form);
                var pageSize = form.ItemsPerPage; // 每頁顯示的記錄數
                var totalRecords = resultList.Count();// 計算總記錄數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);// 計算總頁數
                var recordsToSkip = (form.Page - 1) * pageSize;// 計算要跳過的記錄數量
                var pagedData = resultList.Skip(recordsToSkip).Take(pageSize).ToList();// 執行分頁查詢
                var adjustmentSourceDict = new Dictionary<string, string>
                {
                    [SimplConstants.MP_TYPE_YEAR_GIVE] = SimplConstants.MP_TYPE_YEAR_GIVE_DESC,
                    [SimplConstants.MP_TYPE_YEAR_CLEAN] = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC,
                    [SimplConstants.MP_TYPE_MEET_SENIORITY] = SimplConstants.MP_TYPE_MEET_SENIORITY_DESC,
                    [SimplConstants.MP_TYPE_RETIRE_FREEZE] = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                    [SimplConstants.MP_TYPE_REINSTATED_GIVE] = SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC,
                    [SimplConstants.MP_TYPE_REGISTER_GIVE] = SimplConstants.MP_TYPE_REGISTER_GIVE_DESC,
                    [SimplConstants.MP_TYPE_SPECIAL_CASE] = SimplConstants.MP_TYPE_SPECIAL_CASE_DESC,
                    [SimplConstants.MP_TYPE_EC_ORDER] = SimplConstants.MP_TYPE_EC_ORDER_DESC,
                    [SimplConstants.MP_TYPE_POS_RETURN_MINUS] = SimplConstants.MP_TYPE_POS_RETURN_MINUS_DESC,
                    [SimplConstants.MP_TYPE_POS_ORDER] = SimplConstants.MP_TYPE_POS_ORDER_DESC,
                    [SimplConstants.MP_TYPE_PAUSE_TO_ZERO] = SimplConstants.MP_TYPE_PAUSE_TO_ZERO_DESC,
                    [SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE] = SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE_DESC,
                    [SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN] = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC
                };
                var mapping = pagedData.Select((x, index) => new
                {
                    seqNumber = recordsToSkip + (index + 1),
                    AdjustmentTime = x.AdjustmentTime,
                    AdjustmentSource = adjustmentSourceDict.GetValueOrDefault(x.AdjustmentSource, x.AdjustmentSource),
                    AdjustmentMemo = x.AdjustmentMemo,
                    OrderNo = x.OrderNo,
                    x.OriginalPoints,
                    AdjustmentPoints = $"{(x.IsAdd ? x.AdjustmentPoints : x.AdjustmentPoints * -1):+#;-#;0}",
                    x.ResultPoints,
                    x.PointsYear
                });

                message = "查詢後台點數異動紀錄列表成功。";
                success = true;

                res.Add("list", mapping);
                res.Add("totalPages", totalPages);
                res.Add("totalRecords", totalRecords);
                res.Add("currentPage", form.Page);
                res.Add("success", success);
                res.Add("message", message);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢後台點數異動紀錄列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢後台現金異動紀錄列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/paymentRecordList")]
        public IActionResult QueryPaymentAdjustmentRecordList([FromBody] QueryPaymentRecordForm form)
        {
            try
            {
                var success = false;
                var message = string.Empty;
                var res = new Dictionary<string, object>();

                if (form?.UserId == 0)
                {
                    message = "找不到使用者。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var userInfo = _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefault();
                if (userInfo == null)
                {
                    message = "找不到使用者。";
                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }

                var resultList = _orderService.QueryPaymentAdjustmentRecordList(form);
                var pageSize = form.ItemsPerPage; // 每頁顯示的記錄數
                var totalRecords = resultList.Count();// 計算總記錄數
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);// 計算總頁數
                var recordsToSkip = (form.Page - 1) * pageSize;// 計算要跳過的記錄數量
                var pagedData = resultList.Skip(recordsToSkip).Take(pageSize).ToList();// 執行分頁查詢
                var paymentMethodDict = new Dictionary<int, string>
                {
                    [0] = "不需要支付任何款項",
                    [1] = "信用卡",
                    [2] = "LINE Pay",
                    [3] = "現金",
                    [4] = "icash Pay"
                };
                var mapping = pagedData.Select((x, index) => new
                {
                    seqNumber = recordsToSkip + (index + 1),
                    AdjustmentTime = x.AdjustmentTime,
                    OrderSource = x.OrderSource == 1 ? "EC訂單" : x.OrderSource == 2 ? "門市POS" : string.Empty,
                    AdjustmentMemo = x.AdjustmentMemo,
                    OrderNo = x.OrderNo,
                    AdjustmentPayment = $"{(x.IsAdd ? x.AdjustmentPayment : x.AdjustmentPayment * -1):+#;-#;0}",
                    PaymentMethod = paymentMethodDict.GetValueOrDefault(x.PaymentMethod, x.PaymentMethod.ToString())
                });

                message = "查詢後台現金異動紀錄列表成功。";
                success = true;

                res.Add("list", mapping);
                res.Add("totalPages", totalPages);
                res.Add("totalRecords", totalRecords);
                res.Add("currentPage", form.Page);
                res.Add("success", success);
                res.Add("message", message);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢後台現金異動紀錄列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 下拉選單的訂單狀態清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-status-list")]
        public IActionResult GetOrderStatusList()
        {
            var orderStatusSaleDic = EnumHelper.ToDictionary(typeof(OrderStatusSale));
            orderStatusSaleDic.Remove(OrderStatusSale.SendImage);
            var orderStatusReturnDic = EnumHelper.ToDictionary(typeof(OrderStatusReturn));
            var orderStatusExchangeDic = EnumHelper.ToDictionary(typeof(OrderStatusExchange));

            var allOrderStatusDic = orderStatusSaleDic.Concat(orderStatusReturnDic)
                    .Concat(orderStatusExchangeDic);

            var result = allOrderStatusDic.Select(x => new { Id = x.Key, Name = x.Value });

            return Json(result);
        }

        /// <summary>
        /// 下拉選單的訂單來源清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-source-list")]
        public IActionResult GetOrderSourceList()
        {
            var orderSourceDic = new Dictionary<int, string>()
            {
                { 1, "EC平台" },
                { 2, "POS訂單" }
            };

            return Json(orderSourceDic.ToList());
        }

        /// <summary>
        /// 下拉選單的交易類別清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-transaction-type-list")]
        public IActionResult GetOrderTransactionTypeList()
        {
            var orderTransactionTypeDic = new Dictionary<int, string>()
            {
                { 1, "銷售" },
                { 2, "退貨" },
                { 3, "換貨" }
            };

            return Json(orderTransactionTypeDic.ToList());
        }

        /// <summary>
        /// 下拉選單的訂單類型清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-type-list")]
        public IActionResult GetOrderTypeList()
        {
            var orderTypeDic = new Dictionary<int, string>()
            {
                { 1, "一般軍品" },
                { 2, "量製軍品" },
                { 3, "預購軍品" },
                { 4, "一般商品" },
                { 5, "量製商品" },
                { 6, "預購商品" },
            };

            return Json(orderTypeDic.ToList());
        }

        /// <summary>
        /// 下拉選單的支付方式清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-payment-method-list")]
        public IActionResult GetOrderPaymentMethodList()
        {
            var orderPaymentMethodDic = new Dictionary<int, string>()
            {
                { 0, "不需支付任何款項" },
                { 1, "信用卡" },
                { 2, "LINE Pay" },
                { 3, "現金" },
                { 4, "icash Pay"},
                { 99, "量制訂單尚未付款"}
            };

            return Json(orderPaymentMethodDic.ToList());
        }

        /// <summary>
        /// 下拉選單的送貨方式清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-shipping-method-list")]
        public IActionResult GetOrderShippingMethodList()
        {
            var orderShippingMethodDic = new Dictionary<int, string>()
            {
                { 1, "門市取貨" },
                { 2, "宅配至個人地址" },
                //{ 3, "配送至提領站" } // 現在用不到這個，所以先註解
            };

            return Json(orderShippingMethodDic.ToList());
        }

        /// <summary>
        /// 下拉選單的發票類型清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-invoice-type-list")]
        public IActionResult GetOrderInvoiceTypeList()
        {
            var orderInvoiceTypeDic = new Dictionary<int, string>()
            {
                { 1, "會員載具" },
                { 2, "開立公司統編" },
                { 3, "手機載具" },
                { 5, "捐贈碼" }
            };

            return Json(orderInvoiceTypeDic.ToList());
        }

        /// <summary>
        /// 量制類別清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-measrue-type-list")]
        public IActionResult GetOrderMeasrueTypeList()
        {
            var orderMeasrueTypeDic = new Dictionary<int, string>()
            {
                { 0, "非量製" },
                { 1, "一般量製" },
                { 2, "量製上身" },
                { 3, "量製下身" },
                { 4, "量製外套" },
                { 5, "其他" }
            };

            return Json(orderMeasrueTypeDic.ToList());
        }

        /// <summary>
        /// 量身數據確認狀態 清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-measurements-data-confirm-status-list")]
        public IActionResult GetMeasurementsDataConfirmStatusList()
        {
            var orderMeasurementsDataConfirmStatusDic = new Dictionary<int, string>()
            {
                { 1, "待確認" },
                { 2, "尺寸無誤" },
                { 3, "有誤" }
            };

            return Json(orderMeasurementsDataConfirmStatusDic.ToList());
        }

        /// <summary>
        /// 發票狀態清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("order-invoice-status-list")]
        public IActionResult GetOrderInvoiceStatusList()
        {
            var orderInvoiceStatusDic = new Dictionary<int, string>()
            {
                { 1, "已開立發票" },
                { 2, "已開立折讓" },
                { 3, "已作廢" },
                { 4, "折讓成功" }
            };

            return Json(orderInvoiceStatusDic.ToList());
        }

        /// <summary>
        /// 退貨
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("BackendReturn")]
        public async Task<IActionResult> BackendReturn([FromBody] BackendReturnOrderForm form)
        {
            string execDesc = "後端成立退貨訂單";
            _logger.LogInformation($"{execDesc}開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var o = _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefault();
                Order order = default;
                List<OrderLogisticsDetail> old = default;
                Order exOrder = default;
                List<OrderProductDetail> exOpd = default;
                User u = default;
                string returnReason = "";
                string returnMobile = "";
                string returnPhone = "";
                string returnName = "";
                string returnAddress = "";

                if (string.IsNullOrEmpty(form.ReturnReason))
                {
                    message += "請填寫退貨原因。\n";
                }
                else
                {
                    returnReason = form.ReturnReason;
                }

                if (!string.IsNullOrEmpty(form.ExChangeOrderNo))
                {
                    exOrder = _orderRepository.Query().Where(x => x.OrderNo == form.ExChangeOrderNo && x.FirstOrderNo == o.OrderNo).FirstOrDefault();
                    if (exOrder != null)
                    {
                        returnAddress = exOrder.ReceiverAddress ?? "";
                        returnMobile = exOrder.ReceiverMobile ?? "";
                        returnName = exOrder.ReceiverName ?? "";
                        returnPhone = exOrder.ReceiverLocalPhone ?? "";
                        exOpd = _orderProductDetailRepository.Query().Where(x => x.OrderId == exOrder.Id).ToList();
                        if (exOpd.Count() == 0)
                        {
                            message += "找不到換貨訂單商品明細。\n";
                        }
                        else
                        {
                            foreach (var ex in exOpd)
                            {
                                var opd = _orderProductDetailRepository.Query().Where(x => x.ProductId == ex.ProductId && x.IsReturn && x.OrderId == o.Id).FirstOrDefault();
                                if (opd != null)
                                {
                                    message += $"商品ID:{ex.ProductId}不可退貨。\n";
                                    break;
                                }
                            }
                        }

                    }
                    else
                    {
                        message += "找不到換貨訂單。\n";
                    }
                }
                else
                {
                    if (form.ProductDetailList.Count == 0 || form.ProductDetailList == null)
                    {
                        message += "請填寫退貨明細。\n";
                    }
                    else
                    {
                        foreach (var p in (form.ProductDetailList))
                        {
                            var opd = _orderProductDetailRepository.Query().Where(x => x.ProductId == p.ProductId && x.IsReturn && x.OrderId == o.Id).FirstOrDefault();
                            if (opd != null)
                            {
                                message += $"商品ID:{p.ProductId}不可退貨。\n";
                                break;
                            }
                        }

                    }
                    if (string.IsNullOrEmpty(form.ReturnMobile))
                    {
                        message += "請填寫手機。\n";
                    }
                    else
                    {
                        returnMobile = form.ReturnMobile;
                    }
                    if (string.IsNullOrEmpty(form.ReturnName))
                    {
                        message += "請填寫姓名。\n";
                    }
                    else
                    {
                        returnName = form.ReturnName;
                    }
                    if (string.IsNullOrEmpty(form.ReturnAddress))
                    {
                        message += "請填寫地址。\n";
                    }
                    else
                    {
                        returnAddress = form.ReturnAddress;
                    }

                }
                if (o != null)
                {
                    u = _userRepository.Query().Where(x => x.Id == o.CustomerId).FirstOrDefault();
                    if (u != null)
                    {
                        if (o.OrderStatus == (int)OrderStatusSale.Canceled)
                        {
                            message += "此筆訂單已取消，不可以退貨。\n";
                        }
                        old = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == o.Id && x.LogisticsStatusCode == (int)OrderStatusSale.PaymentReceived).ToList();
                        if (old.Count == 0)
                        {
                            message += "銷售訂單無已付款紀錄。\n";
                        }
                        order = await _orderService.QueryOrder(u, form.OrderNo);
                        if (order == null)
                        {
                            message += "找不到訂單。\n";
                        }
                        else
                        {
                            // 判斷是否為退伍軍人，如果有用點數購買不可退貨 
                            if (u.MemberType == 2 && order.TotalMilitaryPoints > 0)
                            {
                                string dis = "";
                                if (u.DischargeTime.HasValue)
                                {
                                    DateTime dischargeTime = o.Customer.DischargeTime.Value;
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
                        }
                    }
                    else
                    {
                        message += "找不到會員資料。\n";

                    }

                }
                else
                {
                    message += "找不到訂單。\n";
                }

                if (string.IsNullOrEmpty(message))
                {
                    List<OrderReturnProductDetail> detailList = new List<OrderReturnProductDetail>();
                    if (exOpd != null && exOpd.Count > 0)
                    {
                        foreach (var exchange in exOpd)
                        {
                            OrderReturnProductDetail orpd = new OrderReturnProductDetail()
                            {
                                ProductId = exchange.ProductId,
                                Quantity = exchange.SaleQuantity,
                                ReturnReason = returnReason
                            };
                            detailList.Add(orpd);
                        }
                    }
                    else
                    {
                        foreach (var returndetail in form.ProductDetailList)
                        {
                            OrderReturnProductDetail orpd = new OrderReturnProductDetail()
                            {
                                ProductId = returndetail.ProductId,
                                Quantity = returndetail.Quantity,
                                ReturnReason = returnReason
                            };
                            detailList.Add(orpd);
                        }
                    }

                    ReturnOrderForm returnForm = new ReturnOrderForm()
                    {
                        ApiToken = "",
                        OrderNo = order.OrderNo,
                        ReturnMobile = returnMobile,
                        ReturnAddress = returnAddress,
                        ReturnName = returnName,
                        ReturnPhone = returnPhone,
                        ProductDetailList = detailList
                    };
                    _logger.LogInformation($"{execDesc} call service，參數:{JsonConvert.SerializeObject(returnForm, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    Dictionary<string, object> result = await _orderService.ReturnEcOrderAsync(_dbContext, u, order, returnForm);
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
                _logger.LogError(ex, "退貨發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 可預購商品的保留庫存新增初始資料，避免前台預購商品購買的時候預計出貨日期顯示錯誤日期。
        /// </summary>
        /// <returns></returns>
        /*[HttpPost("Insert-PreOrder-FinalDate")]
        public async Task<IActionResult> InsertPreOrderFinalDate()
        {
            var res = new Dictionary<string, object>
            {
                { "success", await _orderService.InsertPreOrderFinalDate(_dbContext) }
            };

            return Json(res);
        }*/

        /// <summary>
        /// 後台-訂單管理-資料匯出
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("bg/order/exportOrders")]
        public IActionResult BgExportOrders([FromBody] OrderQueryListBackendForm form)
        {
            string exeDesc = "後台-訂單管理-資料匯出";
            _logger.LogInformation($"{exeDesc}開始");
            try
            {
                var resultList = _orderService.QueryOrderListForExport(form);
                if (resultList != null && resultList.Count > 0)
                {
                    var workbook = _orderService.BgExportOrders(resultList);
                    var excelDatas = new MemoryStream();
                    workbook.Write(excelDatas);
                    _logger.LogInformation($"{exeDesc}結束");
                    return File(excelDatas.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "訂單資料匯出.xlsx");
                }
                else
                {
                    _logger.LogWarning("要匯出的檔案為空");
                    return Ok();
                }
                //return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "後台訂單列表匯出發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台-訂單管理-取消退貨
        /// </summary>
        /// <param name="apiToken"></param>
        /// <returns></returns>
        [HttpPost("bg/order/cancelReturnOrder")]
        public async Task<IActionResult> BgCancelOrderAsync([FromBody] BgOrderCancel form)
        {
            string execDesc = "取消退貨單";
            string msg = "";
            try
            {
                // _logger.LogWarning($"{execDesc}，{}");
                /* 1. 檢查是交易類別=2(不論來源) 
                 * 2. 檢查訂單狀態非200
                 * 3. 檢查訂單狀態非290
                 * 4. 進service取消
                 * */
                bool success = false;

                #region 檢查訂單編號、取消原因不可為空
                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    msg = $"訂單編號為空。";
                }
                if (string.IsNullOrEmpty(form.Reason))
                {
                    msg = $"取消原因為空。";
                }
                if (!string.IsNullOrEmpty(msg))
                {
                    return Json(new Dictionary<string, object>() { { "success", success }, { "message", msg } });
                }
                #endregion

                string orderNo = form.OrderNo;
                var rtnOrder = _orderRepository.Query().Where(x => x.OrderNo == orderNo).FirstOrDefault();
                if (rtnOrder == null)
                {
                    success = false;
                    msg = $"查詢不到退貨單({orderNo})";
                    _logger.LogWarning($"{execDesc}-查詢不到退貨單({orderNo})");
                    return Json(new Dictionary<string, object>() { { "success", success }, { "message", msg } });
                }
                else
                {
                    #region 檢查退貨單狀態
                    if (rtnOrder.OrderStatus == (int)OrderStatusReturn.Canceled)
                    {
                        success = false;
                        msg = $"退貨單{orderNo}，退貨單已取消。";
                        _logger.LogWarning($"{execDesc}-退貨單{orderNo},退貨單已取消");
                        return Json(new Dictionary<string, object>() { { "success", success }, { "message", msg } });
                    }
                    if (rtnOrder.OrderStatus == (int)OrderStatusReturn.Complete)
                    {
                        success = false;
                        msg = $"退貨單{orderNo}，退貨單已完成，無法取消。";
                        _logger.LogWarning($"{execDesc}-退貨單{orderNo},退貨單已完成,無法取消");
                        return Json(new Dictionary<string, object>() { { "success", success }, { "message", msg } });
                    }
                    #endregion
                }

                /*
                 * 1. 訂單狀態201、230
                 * 1-1.訂單狀態及商品明細皆改200
                 * 1-2.物流明細新增
                 * 1-3. 找原訂單的所有退貨單商品明細數量為1的加總-更新原訂單的訂單商品明細
                 * */
                var result = await _orderService.CancelReturnOrder(form);
                if (result.ContainsKey("success"))
                {
                    success = (bool)result["success"];
                }
                if (result.ContainsKey("message"))
                {
                    msg = (string)result["message"];
                }

                return Json(new Dictionary<string, object>() { { "success", success }, { "message", msg } });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取消退貨單發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("updateShippingInfo")]
        public async Task<IActionResult> OrderShippingInfo([FromBody] UpdateECSaleOrderShippingData form)
        {
            var user = await _workContext.GetCurrentUser();
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            var operationData = new Dictionary<string, object>();
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            string execDesc = "後台-更新配送資料";
            var res = new Dictionary<string, object>();
            try
            {
                var o = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo && x.TransactionType == (int)OrderTransactionType.Sale && x.OrderSource == (int)OrderSource.EC).FirstOrDefault();
                if (o == null)
                {
                    res.Add("success", false);
                    res.Add("message", "查無訂單");
                    return Json(res);
                }
                else
                {
                    operationData.Add("OrderNo", form.EcOrderNo);
                    if (o.ShippingMethod == (int)OrderShippingMethod.Store)  // 門市取貨
                    {
                        // 門市編號
                        if (string.IsNullOrEmpty(form.StoreNo))
                        {
                            res.Add("success", false);
                            res.Add("message", "請填寫門市編號");
                            return Json(res);
                        }
                        else
                        {
                            // 查有啟用可取貨的門市
                            var pc = _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo && x.Status && x.ServiceItem3).FirstOrDefault();
                            if (pc == null)
                            {
                                res.Add("success", false);
                                res.Add("message", "查無門市編號");
                                return Json(res);
                            }
                        }
                        beforeData.Add("StoreNo", o.StoreNo);
                        afterData.Add("StoreNo", form.StoreNo);
                    }
                    else if (o.ShippingMethod == (int)OrderShippingMethod.Delivery) // 宅配取貨
                    {
                        if (string.IsNullOrEmpty(form.ReceiverName) || string.IsNullOrEmpty(form.ReceiverMobile) || string.IsNullOrEmpty(form.ReceiverAddress))
                        {
                            res.Add("success", false);
                            res.Add("message", "配送方式為[宅配至個人地址]，收件人姓名/手機/地址為必填。");
                            return Json(res);
                        }
                        else
                        {
                            string message = "";
                            if (!string.IsNullOrEmpty(form.ReceiverName) && form.ReceiverName.Length > 30)
                            {
                                message += "收件人姓名長度不可超過30字元。\n";
                            }
                            if (!string.IsNullOrEmpty(form.ReceiverMobile) && form.ReceiverMobile.Length > 10)
                            {
                                message += "收件人手機長度不可超過10字元。\n";
                            }
                            if (!string.IsNullOrEmpty(form.ReceiverAddress) && form.ReceiverAddress.Length > 100)
                            {
                                message += "收件人地址長度不可超過100字元。\n";
                            }

                            if (!string.IsNullOrEmpty(message))
                            {
                                res.Add("success", false);
                                res.Add("message", message);

                                return Json(res);
                            }
                            beforeData.Add("ReceiverName", o.ReceiverName);
                            beforeData.Add("ReceiverMobile", o.ReceiverMobile);
                            beforeData.Add("ReceiverAddress", o.ReceiverAddress);
                            afterData.Add("ReceiverName", form.ReceiverName);
                            afterData.Add("ReceiverMobile", form.ReceiverMobile);
                            afterData.Add("ReceiverAddress", form.ReceiverAddress);
                        }
                    }
                }
                
                // 系統操作紀錄 - 
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = user.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.ORDER_LIST,
                    OperationTable = DataBaseConstants.ORDERS_ORDER,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = DateTime.Now
                };

                _apiLogServiceRepository.AddOperationLog(sol);

                ReturnResult result = await _iExternalApiService.UpdareEcOrderNoShippingData(form);
                if (result.Code == 200)
                {
                    res.Add("success", true);
                    res.Add("message", "更新成功");
                    return Json(res);
                }
                else
                {
                    res.Add("success", false);
                    res.Add("message", result.Message);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("bg/createReturnOrder")]
        public async Task<IActionResult> BgCreateReturnOrder([FromBody] BgErpReturnEcOrder form)
        {
            var user = await _workContext.GetCurrentUser();
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            var operationData = new Dictionary<string, object>();
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            string execDesc = "後台-更新配送資料";
            var res = new Dictionary<string, object>();
            string message = "";
            bool success = false;
            try
            {
                if (!string.IsNullOrEmpty(form.StoreNo) && !string.IsNullOrEmpty(form.EcOrderReturnNo) && !string.IsNullOrEmpty(form.OriginalOrderNo) && !string.IsNullOrEmpty(form.OrderNote) && form.EcOrderReturnProductDetailList.Count != 0 && form.EcOrderReturnProductDetailList != null)
                {

                    #region 門市編號為0000，非門市退貨，需填寫宅配收件人姓名/電話/地址
                    if ("0000".Equals(form.StoreNo))
                    {
                        if (string.IsNullOrEmpty(form.ReturnName) || string.IsNullOrEmpty(form.ReturnAddress) || string.IsNullOrEmpty(form.ReturnMobile))
                        {
                            // 非門市退貨請填寫收件人姓名地址電話
                            message = $"[EC平台退貨單]非門市退貨，請填寫姓名/手機(電話)/地址";
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(form.ReturnName) && form.ReturnName.Length > 30)
                            {
                                message += "姓名長度不可超過30字元。\n";
                            }
                            if (!string.IsNullOrEmpty(form.ReturnMobile) && form.ReturnMobile.Length > 20)
                            {
                                message += "手機長度不可超過10字元。\n";
                            }
                            if (!string.IsNullOrEmpty(form.ReturnAddress) && form.ReturnAddress.Length > 100)
                            {
                                message += "地址長度不可超過100字元。\n";
                            }
                        }
                        if (!string.IsNullOrEmpty(message))
                        {
                            res.Add("message", message);
                            res.Add("success", success);
                            return Json(res);
                        }
                    }
                    #endregion

                    #region 檢查銷售訂單
                    User u = null;
                    int[] CheckOrderStatusList = new int[] { (int)OrderStatusSale.Picking, (int)OrderStatusSale.Shipped, (int)OrderStatusSale.Arrived, (int)OrderStatusSale.Complete };
                    var OriginalOrder = await _orderRepository.Query().Where(x => x.OrderNo == form.OriginalOrderNo && x.OrderSource == (int)OrderSource.EC && x.TransactionType == (int)OrderTransactionType.Sale).FirstOrDefaultAsync();
                    if (OriginalOrder != null)
                    {
                        if (OriginalOrder.CreatedOn.Year != DateTime.Now.Year)
                        {
                            message = $"銷售訂單[{OriginalOrder.OrderNo}]非今年度的訂單，無法進行退貨。";
                            res.Add("message", message);
                            res.Add("success", success);
                            return Json(res);
                        }

                        #region 檢查原訂單狀態是否為115/120/130/190
                        if (!CheckOrderStatusList.Contains(OriginalOrder.OrderStatus))
                        {
                            message = $"[EC平台銷售訂單]狀態非 揀貨中/配送中/已送達門市/已取貨";
                            res.Add("message", message);
                            res.Add("success", success);

                            return Json(res);
                        }
                        #endregion

                        #region 檢查是否為退伍軍人
                        u = await _userRepository.Query().Where(x => x.Id == OriginalOrder.CustomerId).FirstOrDefaultAsync();
                        if (u != null)
                        {
                            #region 判斷是否為退伍軍人，如果有用點數購買不可退貨 => 退點並回收已改由API-47處理，註解退伍軍人無法建立使用點數購買訂單的退貨單邏輯
                            //if (u.MemberType == 2 && OriginalOrder.TotalMilitaryPoints > 0)
                            //{
                            //    string dis = "";
                            //    if (u.DischargeTime.HasValue)
                            //    {
                            //        DateTime dischargeTime = u.DischargeTime.Value;
                            //        dis = (dischargeTime.Year - 1911) + "/" + string.Format("{0:00}", dischargeTime.Month) + "/" + string.Format("{0:00}", dischargeTime.Day);
                            //    }
                            //    message = $"會員已於{dis}退伍，而此筆訂單有使用核配點數支付全部或部份貨款。\n 依據陸軍總部規定,若將此訂單退貨,則所退回之核配點數將立即由陸軍總部收回,無法再使用。\n" +
                            //                                $"為保證 會員的權益,我們將停止此次退貨申請。若有退貨需求,請致電客服中心 0809-095008。";
                            //    code = 830;
                            //    _logger.LogWarning($"{message}", new { form });
                            //    res.Add("message", message);
                            //    res.Add("ResponseCode", code);
                            //    foreach (var value in Response.Headers)
                            //    {
                            //        resheader = resheader + value.ToString() + "\n";
                            //    }
                            //    apiLog.ResponseHeader = resheader;
                            //    apiLog.ResponseStatusCode = "830";
                            //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            //    apiLog.ResponseSystem = 1;
                            //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            //    apiLog.ResponseTime = DateTime.Now;
                            //    apiLog.ErrorMessages = message;
                            //    _apiLogServiceRepository.SaveApiLog(apiLog);
                            //    return Json(res);
                            //}
                            #endregion
                        }
                        else
                        {
                            message = "會員資料查詢失敗-無會員資料";
                            _logger.LogWarning($"{message}", new { form });
                            res.Add("message", message);
                            res.Add("success", success);
                            return Json(res);
                        }
                        #endregion

                        #region 物流明細已揀貨紀錄
                        var old = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == OriginalOrder.Id && (x.LogisticsStatusCode == (int)OrderStatusSale.Picking || x.LogisticsStatusCode == (int)OrderStatusSale.PickingPart)).FirstOrDefaultAsync();
                        if (old == null)
                        {
                            message = "查無[EC平台銷售訂單]物流明細已揀貨紀錄";
                            _logger.LogWarning($"{message}", new { form });
                            res.Add("message", message);
                            res.Add("success", success);

                            return Json(res);
                        }
                        #endregion
                    }
                    else
                    {
                        message = "查無[EC平台銷售訂單]";
                        _logger.LogWarning($"{message}", new { form });
                        res.Add("message", message);
                        res.Add("success", success);

                        return Json(res);
                    }
                    #endregion

                    #region 檢查退貨商品
                    int OrgOrderType = OriginalOrder.OrderType;
                    for (int i = 0; i < form.EcOrderReturnProductDetailList.Count; i++)
                    {
                        ErpReturnOrderProductList product = form.EcOrderReturnProductDetailList[i];
                        if (string.IsNullOrEmpty(product.ProductBarCode) || product.OriginalOrderDetailNo == 0 || product.ReturnQuantity == 0)
                        {
                            message = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                            _logger.LogWarning($"{message}", new { form });
                            res.Add("message", message);
                            res.Add("success", success);

                            return Json(res);
                        }

                        var pr = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();
                        //確認商品條碼
                        if (pr == null)
                        {
                            message = "無法查詢的[商品]條碼";
                            _logger.LogWarning($"{message}", new { form });
                            res.Add("message", message);
                            res.Add("success", success);

                            return Json(res);
                        }

                        //判斷可退貨數量
                        var OriginalOrderList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == OriginalOrder.Id).ToListAsync();
                        if (OriginalOrderList != null)
                        {
                            int isReturnFalseCount = OriginalOrderList.Count(order => !order.IsReturn && order.DetailSortNo == product.OriginalOrderDetailNo && order.ProductBarCode == product.ProductBarCode);
                            //如果條件不符，將每筆產品的錯誤訊息都加入到message
                            if (Math.Abs(product.ReturnQuantity) > isReturnFalseCount)
                            {
                                message += product.ProductBarCode + "的退貨數量 " + product.ReturnQuantity + "超過允退數量" + isReturnFalseCount + ", \n";
                            }
                        }
                        else
                        {
                            message = "無法查詢訂單編號的商品明細";
                            _logger.LogWarning($"{message}", new { form });
                            res.Add("message", message);
                            res.Add("success", success);
                            return Json(res);
                        }
                        //判斷錯誤訊息是否為空
                        if (!string.IsNullOrEmpty(message))
                        {
                            _logger.LogWarning($"{message}", new { form });
                            res.Add("message", message);
                            res.Add("success", success);
                            return Json(res);
                        }
                    }
                    #endregion

                    var o = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderReturnNo).FirstOrDefaultAsync();
                    //確認是否重複成立訂單
                    if (o == null)
                    {
                        //確認門市編號
                        var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();
                        if (pc != null)
                        {
                            ReturnEcOrderViewModelAPI51 reovm = new ReturnEcOrderViewModelAPI51
                            {
                                StoreNo = form.StoreNo,
                                EcOrderReturnNo = form.EcOrderReturnNo,
                                OrderReturnTime = DateTime.Now,
                                OriginalOrderNo = form.OriginalOrderNo,
                                OrderNote = form.OrderNote,
                                TotalPayment = 0,
                                TotalMilitaryPoints = 0,
                                ReturnTotalProductAmount = 0,
                                ReturnTime = DateTime.Now,
                                ReturnName = form.ReturnName,
                                ReturnMobile = form.ReturnMobile,
                                ReturnAddress = form.ReturnAddress,
                                ReturnMethod = OriginalOrder.PaymentMethod
                            };
                            List<EcOrderReturnProductDetailList> eorpdList = new List<EcOrderReturnProductDetailList>();
                            foreach (var rtn in form.EcOrderReturnProductDetailList)
                            {
                                EcOrderReturnProductDetailList eorpd = new EcOrderReturnProductDetailList
                                {
                                    OriginalOrderDetailNo = rtn.OriginalOrderDetailNo,
                                    ProductBarCode = rtn.ProductBarCode,
                                    SalePrice = 0,
                                    ReturnQuantity = rtn.ReturnQuantity,
                                    ReturnDetailTotalPrice = 0,
                                    ReturnDetailTotalPayment = 0,
                                    ReturnDetailTotalMilitaryPoints = 0
                                };
                                eorpdList.Add(eorpd);
                            }
                            reovm.EcOrderReturnProductDetailList = eorpdList;
                            _logger.LogInformation($"{execDesc}call service；參數:{JsonConvert.SerializeObject(reovm, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                            int code = await _iExternalApiService.ReturnEcOrderAPI51(u, reovm, OrgOrderType);
                            if (code == 200)
                            {
                                success = true;
                                message = "退貨訂單，建立完成";
                                //退貨單成立通知訊息建立
                                OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                                {
                                    UserId = u.Id,
                                    OrderNo = form.OriginalOrderNo,
                                    Class = 10,
                                    IsEmail = true,
                                    IsPush = true,
                                    IsRightNow = true,
                                    IsSms = true,
                                    ScheduledDate = DateTime.Now
                                };
                                if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                                {
                                    _logger.LogInformation("退貨單成立通知訊息建立成功");
                                }
                                else
                                {
                                    _logger.LogWarning("退貨單成立通知訊息建立失敗");
                                }
                            }
                            else if (code == 803)
                            {
                                message = "無法查詢的[商品]條碼";
                                res.Add("message", message);
                                res.Add("success", success);

                                return Json(res);
                            }
                            else if (code == 815)
                            {
                                message = "退貨訂單，建立失敗";
                                res.Add("message", message);
                                res.Add("success", success);

                                return Json(res);
                            }
                            else
                            {
                                message = "系統錯誤-資料庫無回應";
                                res.Add("message", message);
                                res.Add("success", success);

                                return Json(res);
                            }
                            _logger.LogWarning($"{message}", new { form });
                        }
                        else
                        {
                            message = "查無門市編號";
                            _logger.LogWarning($"{message}", new { form });
                        }
                    }
                    else
                    {
                        message = $"[退貨單]編號重複-({form.EcOrderReturnNo})已存在";
                        _logger.LogWarning($"{message}", new { form });
                    }

                }
                else
                {
                    message = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    _logger.LogWarning($"{message}", new { form });
                    res.Add("message", message);
                    res.Add("success", success);

                    return Json(res);
                }
                operationData.Add("OrderNo", form.OriginalOrderNo);
                afterData.Add("ReturnOrderNo", form.EcOrderReturnNo);
                // 系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = user.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.ORDER_LIST,
                    OperationTable = DataBaseConstants.ORDERS_ORDER,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = DateTime.Now
                };

                _apiLogServiceRepository.AddOperationLog(sol);
                res.Add("message", message);
                res.Add("success", success);

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("bg/updateMeasureData")]
        public async Task<IActionResult> BgUdateMeasureData([FromBody] GetMeasuredResult form)
        {
            var user = await _workContext.GetCurrentUser();
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            var operationData = new Dictionary<string, object>();
            string execDesc = "後台-更新配送資料";
            var res = new Dictionary<string, object>();
            string message = "";
            bool success = false;
            Order? order = null;

            try
            {
                if (form == null || string.IsNullOrEmpty(form.EcOrderNo) || string.IsNullOrEmpty(form.MeasurementsStoreNo) ||
                    form.MeasurementsOrderProductDetailList.Count == 0)
                {
                    message = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("message", message);
                    res.Add("success", success);
                    return Json(res);
                }
                else
                {
                    form.MeasurementsTime = DateTime.Now;
                    form.MeasurementsData.LatestUpdateOn = DateTime.Now;
                    order = await _orderRepository.Query().Where(x => x.OrderNo.Equals(form.EcOrderNo)).FirstOrDefaultAsync();
                    if (order == null)
                    {
                        message = "查無[EC平台銷售訂單]編號資料";
                        res.Add("message", message);
                        res.Add("success", success);
                        _logger.LogWarning($"查無[EC平台銷售訂單]編號資料", new { form });

                        return Json(res);
                    }
                    else
                    {
                        if (order.IsLocked.HasValue && order.IsLocked.Value)
                        {
                            message = $"訂單編號[{order.OrderNo}]資料更新中，請稍後再試";
                            res.Add("message", message);
                            res.Add("success", success);
                            return Json(res);
                        }
                        else
                        {
                            // 將該訂單鎖定
                            _measurementsOrderService.OrderUpdateIsLocked(order, true);
                        }
                    }
                }

                try
                {
                    GetMeasurementsOrderResponse r = await _measurementsOrderService.API28(form, order);

                    if (r.Order != null)
                    {
                        // 將該訂單解鎖
                        _measurementsOrderService.OrderUpdateIsLocked(order, false);
                    }
                    success = true;
                    message = "更新成功";
                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogWarning($"{r.Message}", new { form });

                    operationData.Add("OrderNo", order.OrderNo);
                    // 系統操作紀錄
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = user.Id,
                        OperationType = OperationType.MODIFY,
                        FunctionId = FunctionConstants.ORDER_LIST,
                        OperationTable = DataBaseConstants.ORDERS_ORDER,
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = 1,
                        OperationBeforeContent = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationAfterContent = "",
                        UserIp = userIp,
                        OperationTime = DateTime.Now
                    };

                    _apiLogServiceRepository.AddOperationLog(sol);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    if (order != null)
                    {
                        _measurementsOrderService.OrderUpdateIsLocked(order, false);
                    }
                    _logger.LogError(ex, "錯誤訊息");
                    message = "系統錯誤";
                    res.Add("message", message);
                    res.Add("success", success);
                        
                    return Json(res);
                }

            }
            catch (Exception ex)
            {
                if (order != null)
                {
                    _measurementsOrderService.OrderUpdateIsLocked(order, false);
                }
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                message = "系統錯誤";
                res.Add("message", message);
                res.Add("success", success);
                return BadRequest();
            }
        }


        [HttpPost("bg/returnConfirm")]
        public async Task<IActionResult> BgReturnConfirm([FromBody] CheckEcSaleReturnDetail form)
        {
            var user = await _workContext.GetCurrentUser();
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            var operationData = new Dictionary<string, object>();
            string execDesc = "後台-更新配送資料";
            var res = new Dictionary<string, object>();
            string message = "";
            bool success = false;

            try
            {
                
                //判斷參數空值(訂單編號、退貨備註)
                if (string.IsNullOrEmpty(form.EcOrderNo) || string.IsNullOrEmpty(form.ReturnMemo))
                {
                    message = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    return Json(res);
                }
                else
                {
                    int mp = 0;
                    int pay = 0;
                    int bonus = 0;
                    int voucher = 0;
                    // 檢查訂單
                    var rtn = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefault();
                    if (rtn == null)
                    {
                        message = "查無[EC平台退貨訂單]編號資料";
                        res.Add("message", message);
                        res.Add("success", success);
                        _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        return Json(res);
                    }
                    else
                    {
                        #region 取得原銷貨單
                        Order originalorder = _orderRepository.Query()
                            .Join(_orderRepository.Query(), rtn => rtn.OriginalEcOrderNo, ori => ori.OrderNo, (r, o) => new { r, o })
                            .Where(x => x.r.OrderNo == form.EcOrderNo)
                            .Select(x => x.o)
                            .FirstOrDefault();

                        if (originalorder == null)
                        {
                            message = "查無[EC平台退貨訂單]原訂單編號資料";
                            res.Add("message", message);
                            res.Add("success", success);
                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            return Json(res);
                        }
                        #endregion 取得原銷貨單
                        if (originalorder.CreatedOn.Year != DateTime.Now.Year)
                        {
                            message = $"銷售訂單[{originalorder.OrderNo}]非今年度的訂單，無法進行退貨確認。";
                            res.Add("message", message);
                            res.Add("success", success);
                            _logger.LogWarning(message);

                            return Json(res);
                        }

                        #region 原銷貨單狀態為192必須是商品全退(註解)
                        //if (originalorder != null && originalorder.OrderStatus == (int)OrderStatusSale.NoPickUpCanceled)
                        //{
                        //    List<ReturnDetailList> deliveryProductList = form.ReturnDetail;
                        //    //取絕對值避免正負金額比對
                        //    decimal shippingfee = Math.Abs(form.ReturnShippingfee ?? default);
                        //    decimal totalMilitaryPoints = Math.Abs(deliveryProductList.Sum(x => x.ReturnMilitaryPoints));
                        //    decimal totalPayment = Math.Abs(deliveryProductList.Sum(x => x.ReturnPayment));
                        //    int totalBonus = Math.Abs(deliveryProductList.Sum(x => x.ReturnBonus.HasValue ? x.ReturnBonus.Value : 0));
                        //    bool checkFailed = (Math.Abs(originalorder.ShippingFee) != shippingfee || Math.Abs(originalorder.TotalMilitaryPoints) != totalMilitaryPoints || Math.Abs(originalorder.TotalPayment) != totalPayment || Math.Abs(originalorder.TotalBonus) != totalBonus);
                        //    if (!checkFailed)
                        //    {
                        //        Dictionary<string, int> receivedProductBarCodeDict = deliveryProductList.ToDictionary(x => x.ProductBarCode, x => x.ReturnQuantity);
                        //        checkFailed = !_iExternalApiService.IsReceivedProductConsistentWithOrder(originalorder.OrderNo, receivedProductBarCodeDict);
                        //    }
                        //    if (checkFailed)
                        //    {
                        //        message = $"退貨單為未取貨退貨，必須全部退款(自費金額加總：{originalorder.TotalPayment}；核配點數加總：{originalorder.TotalMilitaryPoints}；紅利點數加總：{originalorder.TotalBonus}；運費：{originalorder.ShippingFee})，若客戶已取貨，請利用API-24更新原訂單[{originalorder.OrderNo}]狀態至已取貨(190)後，再執行部分退貨。";
                        //        res.Add("message", message);
                        //        res.Add("success", 740);
                        //        _logger.LogWarning($"{message}", new { form });

                        //        apiLog.RequestSystem = requestSystem;
                        //        apiLog.ResponseStatusCode = "740";
                        //        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        //        apiLog.ResponseSystem = 1;
                        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        //        apiLog.ResponseTime = DateTime.Now;
                        //        foreach (var value in Response.Headers)
                        //        {
                        //            resheader = resheader + value.ToString() + "\n";
                        //        }
                        //        apiLog.ResponseHeader = resheader;
                        //        apiLog.ErrorMessages = message;
                        //        _apiLogServiceRepository.SaveApiLog(apiLog);
                        //        return Json(res);
                        //    }
                        //}
                        #endregion 原銷貨單狀態為192必須是商品全退(註解)

                        #region 原銷貨訂單狀態必須是190、192
                        int[] completeOrderstatus = new int[] { (int)OrderStatusSale.NoPickUpCanceled, (int)OrderStatusSale.Complete };
                        if (originalorder != null && !completeOrderstatus.Contains(originalorder.OrderStatus))
                        {
                            message = $"原銷售訂單狀態為[{originalorder.OrderStatus}]，銷售訂單狀態必須為190/192，退貨單才可進行退貨確認。";
                            res.Add("message", message);
                            res.Add("success", success);
                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            return Json(res);
                        }

                        #endregion 原銷貨訂單狀態必須是190、192

                        #region 檢查其他退貨單是否完成
                        var orderlist = _orderRepository.Query().Where(x => x.FirstOrderNo == rtn.FirstOrderNo && x.OrderNo != rtn.OrderNo && x.OrderStatus != (int)OrderStatusReturn.Canceled).ToList();
                        foreach (var checkorder in orderlist)
                        {
                            if (checkorder.ErpIsReturn.HasValue && checkorder.ErpIsReturn.Value == true && checkorder.OrderStatus != (int)OrderStatusReturn.Complete && checkorder.OrderNo != rtn.OrderNo)
                            {
                                message = $"原訂單[{originalorder.OrderNo}]，有退貨單[{checkorder.OrderNo}]尚未退貨完成 (退款/發票作廢/折讓，其中一項未完成)，不允許退貨";
                                res.Add("message", message);
                                res.Add("success", success);
                                _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                return Json(res);
                            }
                        }
                        #endregion 檢查其他退貨單是否完成

                        #region 判斷訂單狀態230
                        if (rtn.OrderStatus != 230)
                        {
                            message = $"訂單狀態為{rtn.OrderStatus}，不允許更新為290";
                            res.Add("message", message);
                            res.Add("success", success);
                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            return Json(res);
                        }
                        #endregion 判斷訂單狀態230

                        #region 檢查退貨明細
                        if (form.ReturnDetail.Count == 0 || form.ReturnDetail == null)
                        {
                            message = "退貨訂單明細為必填欄位，請傳送本次退貨商品資訊。";
                            res.Add("message", message);
                            res.Add("success", success);
                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                            return Json(res);
                        }
                        else
                        {
                            string mb = "";
                            var rtnOpd = _orderProductDetailRepository.Query().Where(x => x.OrderId == rtn.Id).ToList();
                            var discountDetailList = _orderDiscountRepository.Query().Where(x => x.OrderId == rtn.Id).ToList();
                            if (rtnOpd != null && rtnOpd.Count > 0)
                            {
                                var leftJoinList = rtnOpd.GroupJoin(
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

                                #region 檢查barcode是否與退貨單明細相同
                                var originalBarcodes = leftJoinList.GroupBy(x => x.ProductBarCode).Select(group => new OrderProductDetail
                                {
                                    ProductBarCode = group.Key,
                                    SaleQuantity = group.Sum(x => Math.Abs(x.SaleQuantity))
                                }).Where(x => x.SaleQuantity != 0).Select(x => x.ProductBarCode).Distinct();
                                var returnBarcodes = form.ReturnDetail.Select(x => x.ProductBarCode).Distinct();
                                // 在退貨單不在確認明細
                                var missingBarcodes = originalBarcodes.Except(returnBarcodes, StringComparer.OrdinalIgnoreCase).ToList();
                                // 在確認明細不在退貨單
                                var additionalBarcodes = returnBarcodes.Except(originalBarcodes, StringComparer.OrdinalIgnoreCase).ToList();
                                bool checkBarcodeDiff = originalBarcodes.Distinct().OrderBy(x => x).SequenceEqual(form.ReturnDetail.Select(x => x.ProductBarCode).Distinct().OrderBy(x => x), StringComparer.OrdinalIgnoreCase);

                                foreach (var barcode in missingBarcodes)
                                {
                                    mb += $"[{barcode}]";
                                }
                                foreach (var barcode in additionalBarcodes)
                                {
                                    mb += $"[{barcode}]";
                                }
                                if (checkBarcodeDiff == false)
                                {
                                    message = $"退貨確認明細與退貨申請明細不同，barcode{mb}";
                                    res.Add("message", message);
                                    res.Add("success", success);
                                    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                    return Json(res);
                                }
                                #endregion 檢查barcode是否與退貨單明細相同

                                #region 檢查是否有重複barcode
                                var checkBarcode = form.ReturnDetail.GroupBy(x => x.ProductBarCode).Where(x => x.Count() > 1).Select(g => new { g.Key }).ToList();
                                if (checkBarcode.Count > 0)
                                {
                                    string b = "";
                                    foreach (var p in checkBarcode)
                                    {
                                        b += p.Key + "\n";
                                    }
                                    string errMsg = "[商品]條碼重複\n" + b;
                                    res.Add("message", errMsg);
                                    res.Add("success", success);
                                    return Json(res);
                                }
                                #endregion 檢查是否有重複barcode

                                #region 檢查Barcode
                                foreach (var detail in form.ReturnDetail)
                                {
                                    if (string.IsNullOrEmpty(detail.ProductBarCode))
                                    {
                                        message = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                                        res.Add("message", message);
                                        res.Add("success", success);
                                        _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        return Json(res);
                                    }
                                    else
                                    {
                                        mp += Math.Abs((int)detail.ReturnMilitaryPoints);
                                        pay += Math.Abs((int)detail.ReturnPayment);
                                        bonus += Math.Abs((int)(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0));
                                        voucher += Math.Abs((int)(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0));
                                        var p = await _productRepository.Query().Where(x => x.BarCode == detail.ProductBarCode).FirstOrDefaultAsync();
                                        // 檢查商品條碼
                                        if (p == null)
                                        {
                                            message = $"無法查詢的商品條碼({detail.ProductBarCode})";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                            return Json(res);
                                        }
                                    }
                                }
                                #endregion  檢查Barcode

                                if (rtn.ErpIsReturn.HasValue && rtn.ErpIsReturn.Value == true)
                                {
                                    #region 檢查第二次以後傳入的運費、退貨明細是否與退貨單相同
                                    var groupByProductBarCode = leftJoinList.GroupBy(x => x.ProductBarCode).Select(x => new
                                    {
                                        ProductBarCode = x.Key,
                                        tSaleQuantity = x.Sum(x => x.SaleQuantity),
                                        tPayment = x.Sum(x => Math.Abs(x.DetailTotalPayment)),
                                        tMilitaryPoints = x.Sum(x => Math.Abs(x.DetailTotalMilitaryPoints)),
                                        tBonus = x.Sum(x => Math.Abs((decimal)x.Bonus)),
                                        tVoucher = x.Sum(x => Math.Abs(x.VoucherDiscountPrice))
                                    });
                                    foreach (var item in form.ReturnDetail)
                                    {
                                        var product = groupByProductBarCode.Where(x => x.ProductBarCode == item.ProductBarCode).FirstOrDefault();
                                        if (!item.ReturnVoucher.HasValue && Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0) >= product.tVoucher)
                                        {
                                            int productBonus = Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0) - Math.Abs((int)product.tVoucher);
                                            voucher += (int)product.tVoucher;
                                            item.ReturnVoucher = (int)product.tVoucher;
                                            item.ReturnBonus = productBonus;
                                            bonus -= (int)product.tVoucher;
                                        }
                                        else if (!item.ReturnVoucher.HasValue && Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0) < product.tVoucher)
                                        {
                                            voucher += Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0);
                                            item.ReturnVoucher = item.ReturnBonus;
                                            item.ReturnBonus = 0;
                                            bonus += 0;
                                        }

                                        if (product.tSaleQuantity != Math.Abs(item.ReturnQuantity) || product.tPayment != Math.Abs(item.ReturnPayment) || product.tMilitaryPoints != Math.Abs(item.ReturnMilitaryPoints)
                                            || product.tBonus != Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0) || product.tVoucher != Math.Abs(item.ReturnVoucher.HasValue ? item.ReturnVoucher.Value : 0))
                                        {
                                            message += $"退貨商品[{item.ProductBarCode}明細有誤，數量：{product.tSaleQuantity}，公費點數：{product.tMilitaryPoints}，自費金額：{product.tPayment}，紅利點數：{product.tBonus}，購物金：{product.tVoucher}]";
                                        }
                                    }
                                    if (Math.Abs(rtn.ShippingFee) != (form.ReturnShippingfee.HasValue ? Math.Abs(form.ReturnShippingfee.Value) : 0))
                                    {
                                        message += $"退還運費金額有誤，運費：{Math.Abs(rtn.ShippingFee)}";
                                    }
                                    #endregion

                                    if (!string.IsNullOrEmpty(message))
                                    {
                                        res.Add("message", message);
                                        res.Add("success", success);
                                        _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                        return Json(res);
                                    }

                                    #region 註解資料重複傳送
                                    //message = "資料重複傳送-相同[EC平台退貨訂單]退貨資訊重複傳送";
                                    //res.Add("message", message);
                                    //res.Add("success", 702);
                                    //apiLog.RequestSystem = requestSystem;
                                    //apiLog.ResponseStatusCode = "702";
                                    //apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                    //apiLog.ResponseSystem = 1;
                                    //apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                    //apiLog.ResponseTime = DateTime.Now;
                                    //foreach (var value in Response.Headers)
                                    //{
                                    //    resheader = resheader + value.ToString() + "\n";
                                    //}
                                    //apiLog.ResponseHeader = resheader;
                                    //apiLog.ErrorMessages = message;
                                    //_apiLogServiceRepository.SaveApiLog(apiLog);
                                    //_logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                    //return Json(res);
                                    #endregion

                                }
                                else
                                {
                                    bonus = 0;
                                    voucher = 0;
                                    #region 檢查各商品退貨數量、紅利、(紅利+點數+自費+購物金)是否大於商品售價
                                    foreach (var detail in form.ReturnDetail)
                                    {
                                        OrderProductDetail popd = rtnOpd.Where(x => x.ProductBarCode == detail.ProductBarCode).GroupBy(x => x.ProductBarCode).Select(group =>
                                        {
                                            return new OrderProductDetail
                                            {
                                                ProductBarCode = group.Key,
                                                SaleQuantity = group.Sum(x => Math.Abs(x.SaleQuantity)),

                                            };
                                        }).FirstOrDefault();

                                        var discountlist = leftJoinList.Where(x => x.ProductBarCode == detail.ProductBarCode && Math.Abs(detail.ReturnQuantity) > 0).Take(Math.Abs(detail.ReturnQuantity)).GroupBy(x => x.ProductBarCode).Select(g =>
                                        {
                                            return new
                                            {
                                                Id = g.Select(x => x.Id),
                                                ProductBarCode = g.Key,
                                                DetailTotalPayment = g.Sum(x => Math.Abs(x.DetailTotalPayment)),
                                                DetailBonus = g.Sum(x => Math.Abs((decimal)x.Bonus)),
                                                DetailMilitaryPoints = g.Sum(x => Math.Abs(x.DetailTotalMilitaryPoints)),
                                                DetailVoucherDiscount = g.Sum(x => Math.Abs(x.VoucherDiscountPrice)) // 購物金折抵
                                            };
                                        }).FirstOrDefault();
                                        bool useBonus = default;
                                        bool userVoucher = default;
                                        decimal sumMilitaryPoints = default;
                                        decimal sumPayment = default;

                                        if (discountlist != null)
                                        {
                                            useBonus = Math.Abs(discountlist.DetailBonus) > 0 ? true : Math.Abs(discountlist.DetailVoucherDiscount) > 0;
                                            userVoucher = Math.Abs(discountlist.DetailVoucherDiscount) > 0 ? true : false;
                                            sumMilitaryPoints = Math.Abs(discountlist.DetailMilitaryPoints);
                                            sumPayment = Math.Abs(discountlist.DetailTotalPayment);
                                        }

                                        #region 判斷數量小於等於退貨單
                                        if (Math.Abs(popd.SaleQuantity) < Math.Abs(detail.ReturnQuantity))
                                        {
                                            message = $"退貨商品(Barcode:{detail.ProductBarCode})商品總數量錯誤";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                        #endregion 判斷數量小於等於退貨單

                                        #region 公費點數檢查

                                        #region 核退>商品使用(註解)
                                        //if (discountlist.DetailMilitaryPoints < Math.Abs(detail.ReturnMilitaryPoints))
                                        //{
                                        //    message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，核退點數金額大於該商品使用公費點數";
                                        //    res.Add("message", message);
                                        //    res.Add("success", 720);
                                        //    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //    foreach (var value in Response.Headers)
                                        //    {
                                        //        resheader = resheader + value.ToString() + "\n";
                                        //    }
                                        //    apiLog.ResponseHeader = resheader;
                                        //    apiLog.ResponseStatusCode = "720";
                                        //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //    apiLog.ResponseSystem = 1;
                                        //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //    apiLog.ResponseTime = DateTime.Now;
                                        //    apiLog.ErrorMessages = message;
                                        //    _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //    return Json(res);
                                        //}
                                        #endregion 核退>商品使用(註解)

                                        // 退還公費點數必須等於該商品使用公費點數
                                        if (sumMilitaryPoints != Math.Abs(detail.ReturnMilitaryPoints))
                                        {
                                            message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還公費點數必須等於該商品使用公費點數";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }

                                        #endregion 公費點數檢查

                                        #region 紅利檢查
                                        bool isReturnVoucher = detail.ReturnVoucher.HasValue;
                                        if (useBonus)
                                        {
                                            #region 有使用紅利/購物金折抵，返還紅利未傳入
                                            if (!detail.ReturnBonus.HasValue)
                                            {
                                                message = $"退貨商品(Barcode:{detail.ProductBarCode})，有使用紅利點數/購物金折抵，返還紅利點數(ReturnBonus)必須傳入";
                                                res.Add("message", message);
                                                res.Add("success", success);
                                                _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                                return Json(res);
                                            }
                                            #endregion

                                            if (userVoucher) // 有使用購物金
                                            {
                                                #region 有傳入退還購物金 && 退還紅利 大於 該商品折扣紅利
                                                if (isReturnVoucher && discountlist.DetailBonus < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                                {
                                                    message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還紅利點數大於該商品折扣之紅利點數";
                                                    res.Add("message", message);
                                                    res.Add("success", success);
                                                    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                                    return Json(res);
                                                }
                                                #endregion
                                                #region 有傳退還購物金：退還購物金不可大於商品購物金折扣
                                                if (isReturnVoucher && discountlist.DetailVoucherDiscount < Math.Abs(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0))
                                                {
                                                    message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還購物金大於該商品購物金折抵";
                                                    res.Add("message", message);
                                                    res.Add("success", success);
                                                    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                                    return Json(res);
                                                }
                                                #endregion 有傳退還購物金：退還購物金不可大於商品購物金折扣
                                                #region 未傳入退還購物金 && 退還紅利 大於 該商品折扣紅利 + 購物金
                                                if (!isReturnVoucher && discountlist.DetailBonus + (int)discountlist.DetailVoucherDiscount < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                                {
                                                    message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還紅利點數大於該商品折扣之紅利點數/購物金";
                                                    res.Add("message", message);
                                                    res.Add("success", success);
                                                    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                                    return Json(res);
                                                }
                                                #endregion
                                                #region 未傳入購物金，退還紅利 >= or < 商品折抵購物金
                                                if (!isReturnVoucher && Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0) >= discountlist.DetailVoucherDiscount)
                                                {
                                                    detail.ReturnVoucher = (int)discountlist.DetailVoucherDiscount;
                                                    detail.ReturnBonus = detail.ReturnBonus.Value - (int)discountlist.DetailVoucherDiscount;
                                                }
                                                else if (!isReturnVoucher && Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0) < discountlist.DetailVoucherDiscount)
                                                {
                                                    detail.ReturnVoucher = detail.ReturnBonus.Value;
                                                    detail.ReturnBonus = 0;
                                                }
                                                #endregion 未傳入購物金，退還紅利 > 商品折抵購物金
                                            }
                                            else
                                            {
                                                #region 退還紅利 大於 該商品折扣紅利
                                                if (discountlist.DetailBonus < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                                {
                                                    message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還紅利點數大於該商品折扣之紅利點數";
                                                    res.Add("message", message);
                                                    res.Add("success", success);
                                                    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                    return Json(res);
                                                }
                                                #endregion
                                            }
                                        }
                                        else
                                        {
                                            #region 未使用紅利，核退紅利點數大於該商品使用紅利點數/購物金
                                            if (0 < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                            {
                                                message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，核退紅利點數大於該商品使用紅利點數/購物金";
                                                res.Add("message", message);
                                                res.Add("success", success);
                                                _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                return Json(res);
                                            }
                                            #endregion
                                        }
                                        #endregion 紅利檢查

                                        #region 退款金額大於商品自費金額
                                        if (sumPayment < Math.Abs(detail.ReturnPayment))
                                        {
                                            message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                            return Json(res);
                                        }
                                        #endregion

                                        #region 購物金檢查
                                        //// 是否傳入退還購物金
                                        //if (userVoucher)
                                        //{
                                        //    // 購物金不一定會傳入
                                        //    #region 有使用購物金折抵，返還購物金未傳入(不使用)
                                        //    //if (!detail.ReturnVoucher.HasValue)
                                        //    //{
                                        //    //    message = $"退貨商品(Barcode:{detail.ProductBarCode})，有使用紅利點數折抵，返還購物金(ReturnVoucher)必須傳入";
                                        //    //    res.Add("message", message);
                                        //    //    res.Add("success", 720);
                                        //    //    _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //    //    foreach (var value in Response.Headers)
                                        //    //    {
                                        //    //        resheader = resheader + value.ToString() + "\n";
                                        //    //    }
                                        //    //    apiLog.ResponseHeader = resheader;
                                        //    //    apiLog.ResponseStatusCode = "720";
                                        //    //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //    //    apiLog.ResponseSystem = 1;
                                        //    //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //    //    apiLog.ResponseTime = DateTime.Now;
                                        //    //    apiLog.ErrorMessages = message;
                                        //    //    _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //    //    return Json(res);
                                        //    //}
                                        //    #endregion 有使用購物金折抵，返還購物金未傳入(不使用)



                                        //    #region 退還自費>商品自費，未傳入退還購物金，則分配至退還購物金
                                        //    if (discountlist.DetailTotalPayment < Math.Abs(detail.ReturnPayment))
                                        //    {
                                        //        #region 傳入退還購物金
                                        //        if (isReturnVoucher)
                                        //        {
                                        //            message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                        //            res.Add("message", message);
                                        //            res.Add("success", 720);
                                        //            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //            foreach (var value in Response.Headers)
                                        //            {
                                        //                resheader = resheader + value.ToString() + "\n";
                                        //            }
                                        //            apiLog.ResponseHeader = resheader;
                                        //            apiLog.ResponseStatusCode = "720";
                                        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //            apiLog.ResponseSystem = 1;
                                        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //            apiLog.ResponseTime = DateTime.Now;
                                        //            apiLog.ErrorMessages = message;
                                        //            _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //            return Json(res);
                                        //        }
                                        //        #endregion 傳入退還購物金
                                        //        #region 未傳入退還購物金
                                        //        else
                                        //        {
                                        //            // 未傳入退還購物金
                                        //            // 退還自費金額 > 商品自費金額 + 商品折抵購物金
                                        //            if( Math.Abs(detail.ReturnPayment) > discountlist.DetailTotalPayment + discountlist.DetailVoucherDiscount)
                                        //            {
                                        //                message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                        //                res.Add("message", message);
                                        //                res.Add("success", 720);
                                        //                _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //                foreach (var value in Response.Headers)
                                        //                {
                                        //                    resheader = resheader + value.ToString() + "\n";
                                        //                }
                                        //                apiLog.ResponseHeader = resheader;
                                        //                apiLog.ResponseStatusCode = "720";
                                        //                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //                apiLog.ResponseSystem = 1;
                                        //                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //                apiLog.ResponseTime = DateTime.Now;
                                        //                apiLog.ErrorMessages = message;
                                        //                _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //                return Json(res);
                                        //            }
                                        //            else
                                        //            {
                                        //                // 退還購物金 = 退還自費金額 - 商品自費金額
                                        //                detail.ReturnVoucher = Math.Abs((int)detail.ReturnPayment) - (int)discountlist.DetailTotalPayment; // 退還購物金 = 退還自費金額-商品自費金額
                                        //                // 退還自費金額 = 商品自費金額
                                        //                detail.ReturnPayment = Math.Abs(discountlist.DetailTotalPayment);
                                        //            }
                                        //        }
                                        //        #endregion 未傳入退還購物金
                                        //    }
                                        //    #endregion
                                        //}
                                        //else
                                        //{
                                        //    #region 未使用購物金，傳入退還購物金，核退購物金大於該商品折抵購物金
                                        //    if (isReturnVoucher && 0 < Math.Abs(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0))
                                        //    {
                                        //        message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，核退購物金大於該商品折抵購物金";
                                        //        res.Add("message", message);
                                        //        res.Add("success", 720);
                                        //        _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //        foreach (var value in Response.Headers)
                                        //        {
                                        //            resheader = resheader + value.ToString() + "\n";
                                        //        }
                                        //        apiLog.ResponseHeader = resheader;
                                        //        apiLog.ResponseStatusCode = "720";
                                        //        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //        apiLog.ResponseSystem = 1;
                                        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //        apiLog.ResponseTime = DateTime.Now;
                                        //        apiLog.ErrorMessages = message;
                                        //        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //        return Json(res);
                                        //    }
                                        //    #endregion

                                        //    #region 退款金額大於商品自費金額
                                        //    if (sumPayment < Math.Abs(detail.ReturnPayment))
                                        //    {
                                        //        message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                        //        res.Add("message", message);
                                        //        res.Add("success", 720);
                                        //        _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //        foreach (var value in Response.Headers)
                                        //        {
                                        //            resheader = resheader + value.ToString() + "\n";
                                        //        }
                                        //        apiLog.ResponseHeader = resheader;
                                        //        apiLog.ResponseStatusCode = "720";
                                        //        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //        apiLog.ResponseSystem = 1;
                                        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //        apiLog.ResponseTime = DateTime.Now;
                                        //        apiLog.ErrorMessages = message;
                                        //        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //        return Json(res);
                                        //    }
                                        //    #endregion
                                        //}
                                        #endregion 購物金檢查

                                        #region 退公費點數+退紅利+退購物金+退款 > DetailTotalPrice*退貨數量
                                        var checkprice = rtnOpd.Where(x => x.ProductBarCode == detail.ProductBarCode).OrderBy(x => x.Id).ToList();
                                        decimal producttotalprice = 0;
                                        int count = 0;
                                        foreach (var price in checkprice)
                                        {
                                            producttotalprice += Math.Abs(price.DetailTotalPrice);
                                            count++;
                                            if (count >= Math.Abs(detail.ReturnQuantity))
                                            {
                                                break;
                                            }
                                        }
                                        if (Math.Abs(producttotalprice) < Math.Abs(detail.ReturnPayment) + Math.Abs(detail.ReturnMilitaryPoints) + Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0) + Math.Abs(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0))
                                        {
                                            message = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款+核退點數+退還紅利+退還購物金大於該商品售價";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                        #endregion

                                        voucher += Math.Abs(detail.ReturnVoucher.HasValue ? (int)detail.ReturnVoucher.Value : 0);
                                        bonus += Math.Abs(detail.ReturnBonus.HasValue ? (int)detail.ReturnBonus.Value : 0);
                                    }

                                    #endregion 檢查各商品退貨數量、紅利、(紅利+點數+自費+購物金)是否大於商品售價

                                    #region 檢查運費
                                    if (form.ReturnShippingfee.HasValue && Math.Abs(form.ReturnShippingfee.Value) > 0)
                                    {
                                        pay += Math.Abs((int)form.ReturnShippingfee.Value);
                                        if (Math.Abs(originalorder.ShippingFee) < Math.Abs(form.ReturnShippingfee.Value))
                                        {
                                            // 核退運費錯誤 720
                                            message = "核退運費大於原訂單運費";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查剩餘公費點數
                                    if (originalorder.RemainMilitaryPoints.HasValue)
                                    {
                                        if (mp > originalorder.RemainMilitaryPoints.Value)
                                        {
                                            message = "總核退公費點數大於訂單剩餘公費點數";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查發票剩餘金額
                                    if (originalorder.RemainAllowanceAmt.HasValue)
                                    {
                                        if (pay > originalorder.RemainAllowanceAmt)
                                        {
                                            message = "總退款金額數大於訂單發票剩餘金額";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查剩餘紅利點數
                                    if (originalorder.RemainBonus.HasValue)
                                    {
                                        if (bonus > originalorder.RemainBonus.Value)
                                        {
                                            message = "總退還紅利點數大於訂單剩餘紅利點數";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查剩餘購物金
                                    if (originalorder.RemainVoucher.HasValue)
                                    {
                                        if (voucher > originalorder.RemainVoucher.Value)
                                        {
                                            message = "總退還購物金大於訂單剩餘購物金";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            return Json(res);
                                        }
                                    }
                                    #endregion 檢查剩餘購物金

                                    #region 第二次以後的退貨
                                    if (originalorder.RemainMilitaryPoints.HasValue || originalorder.RemainAllowanceAmt.HasValue || originalorder.RemainBonus.HasValue || originalorder.RemainVoucher.HasValue)
                                    {
                                        // 檢查運費
                                        if (Math.Abs((int)originalorder.ShippingFeeAmount) < Math.Abs(form.ReturnShippingfee.Value))
                                        {
                                            message = "核退運費大於原訂單剩餘可退運費";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            return Json(res);
                                        }
                                    }
                                    else
                                    {
                                        if (mp > originalorder.TotalMilitaryPoints)
                                        {
                                            message = "總核退點數大於訂單自付公費點數";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                        if (originalorder.InvoiceAmount.HasValue)
                                        {
                                            if (pay > originalorder.InvoiceAmount)
                                            {
                                                message = "總退款金額數大於訂單發票金額";
                                                res.Add("message", message);
                                                res.Add("success", success);
                                                _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                                return Json(res);
                                            }
                                        }

                                        if (bonus > originalorder.TotalBonus)
                                        {
                                            message = "總退還紅利點數大於訂單紅利點數";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }

                                        if (voucher > originalorder.TotalVoucherDiscountPrice)
                                        {
                                            message = "總退還購物金大於訂單購物金";
                                            res.Add("message", message);
                                            res.Add("success", success);
                                            _logger.LogWarning($"{message}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 取得付款時間
                                    if (pay > 0)
                                    {
                                        DateTime? paymentTime = originalorder.PaymentTime.HasValue ? originalorder.PaymentTime.Value : null;
                                        if (paymentTime.HasValue)
                                        {
                                            /**
                                              * 0 : 更新為EC成功
                                              * 1 : 已經更新過
                                              * 2 : 非EC且非NULL
                                              * -1 : 更新失敗
                                              **/
                                            var updateresult = -2;
                                            bool hasinvoice = originalorder.InvoiceNo != null;
                                            var checkparams = -2;
                                            #region 判斷是否需要人工處理退款
                                            if (originalorder.PaymentMethod == (int)OrderPaymentMethod.EcPay)
                                            {
                                                var paymentTimeAdd90 = paymentTime.Value.Date.AddDays(90);

                                                if (DateTime.Now.Date > paymentTimeAdd90)
                                                {
                                                    updateresult = _ecOrderReturnService.UpdateReturnNote(rtn);
                                                    _logger.LogInformation($"更新退貨備註：{(updateresult == -1 ? "更新失敗" : updateresult == 0 ? "更新成功" : updateresult == 1 ? "已更新過" : updateresult == 2 ? "非EC且非NULL" : "")}");
                                                    checkparams = _ecOrderReturnService.CheckParams(updateresult, form, rtn, hasinvoice);
                                                    if (checkparams == -1)
                                                    {
                                                        message = "付款方式:綠界，超過付款日90天系統不處理，須由生活工場會計手動處理。人工處理完成後，需回傳退款時間";
                                                        if (hasinvoice) { message += "、發票折讓/發票作廢時間。"; }
                                                    }
                                                    else if (checkparams == 1)
                                                    {
                                                        message = "付款方式:綠界，人工處理完成回傳的退款時間";
                                                        if (hasinvoice) { message += "、發票折讓/發票作廢時間"; }
                                                        message += "與退貨單不同。";
                                                    }
                                                }
                                            }
                                            else if (originalorder.PaymentMethod == (int)OrderPaymentMethod.LinePay)
                                            {
                                                var paymentTimeAdd60 = paymentTime.Value.Date.AddDays(60);
                                                if (DateTime.Now.Date > paymentTimeAdd60)
                                                {
                                                    updateresult = _ecOrderReturnService.UpdateReturnNote(rtn);
                                                    _logger.LogInformation($"更新退貨備註：{(updateresult == -1 ? "更新失敗" : updateresult == 0 ? "更新成功" : updateresult == 1 ? "已更新過" : updateresult == 2 ? "非EC且非NULL" : "")}");
                                                    checkparams = _ecOrderReturnService.CheckParams(updateresult, form, rtn, hasinvoice);
                                                    if (checkparams == -1)
                                                    {
                                                        message = "付款方式:LINE PAY，超過付款日60天系統不處理，須由生活工場會計手動處理。人工處理完成後，需回傳退款時間";
                                                        if (hasinvoice) { message += "、發票折讓/發票作廢時間。"; }
                                                    }
                                                    else if (checkparams == 1)
                                                    {
                                                        message = "付款方式:LINE PAY，人工處理完成回傳的退款時間";
                                                        if (hasinvoice) { message += "、發票折讓/發票作廢時間"; }
                                                        message += "與退貨單不同。";
                                                    }
                                                }
                                            }
                                            else if (originalorder.PaymentMethod == (int)OrderPaymentMethod.iCashPay)
                                            {
                                                var paymentTimeAdd180 = paymentTime.Value.Date.AddDays(180);

                                                if (DateTime.Now > paymentTimeAdd180)
                                                {
                                                    updateresult = _ecOrderReturnService.UpdateReturnNote(rtn);
                                                    _logger.LogInformation($"更新退貨備註：{(updateresult == -1 ? "更新失敗" : updateresult == 0 ? "更新成功" : updateresult == 1 ? "已更新過" : updateresult == 2 ? "非EC且非NULL" : "")}");
                                                    checkparams = _ecOrderReturnService.CheckParams(updateresult, form, rtn, hasinvoice);
                                                    if (checkparams == -1)
                                                    {
                                                        message = "付款方式:iCashPay，超過付款日180天系統不處理，須由生活工場會計手動處理。人工處理完成後，需回傳退款時間";
                                                        if (hasinvoice) { message += "、發票折讓/發票作廢時間。"; }
                                                    }
                                                    else if (checkparams == 1)
                                                    {
                                                        message = "付款方式:iCashPay，人工處理完成回傳的退款時間";
                                                        if (hasinvoice) { message += "、發票折讓/發票作廢時間"; }
                                                        message += "與退貨單不同。";
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(message))
                                            {
                                                res.Add("message", message);
                                                res.Add("success", success);

                                                return Json(res);
                                            }
                                            #endregion
                                        }
                                    }
                                    #endregion
                                }
                            }
                        }
                        #endregion 檢查退貨明細
                    }
                }

                try
                {
                    _logger.LogInformation($"{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    operationData.Add("ReturnOederNo", form.EcOrderNo);
                    var result = await _ecOrderReturnService.CheckEcSaleReturn(form);
                    if(result.Code == 200)
                    {
                        success = true;

                    }
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = user.Id,
                        OperationType = OperationType.MODIFY,
                        FunctionId = FunctionConstants.ORDER_LIST,
                        OperationTable = DataBaseConstants.ORDERS_ORDER,
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationDataCount = 1,
                        OperationBeforeContent = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        OperationAfterContent = "",
                        UserIp = userIp,
                        OperationTime = DateTime.Now
                    };

                    _apiLogServiceRepository.AddOperationLog(sol);
                    res.Add("message", result.Message);
                    res.Add("success", success);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    message = "系統錯誤-資料庫無回應";
                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{message}", new { form });

                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台退貨訂單]退貨確認-發生錯誤");
                message = "[EC平台退貨訂單]退貨確認-發生錯誤";
                res.Add("message", message);
                res.Add("success", success);


                return BadRequest();
            }
        }
    }
}
