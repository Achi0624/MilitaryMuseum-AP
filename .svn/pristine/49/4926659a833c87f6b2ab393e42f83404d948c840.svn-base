using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Services
{
    public class LinePayService : ILinePayService
    {
        private readonly ILogger _logger;
        private readonly string _notifyEmail;
        private readonly string _notifyEmailF;
        private readonly string _notifyPhone;
        private readonly string _linePayServerUrl;
        private readonly string _linePayChannelId;
        private readonly string _linePaySecretKey;
        private readonly string _websiteScheme;
        private readonly string _websiteDomain;
        private readonly string _linePayConfirmCallbackUrl;
        private readonly string _linePayCancelCallbackUrl;
        private readonly string _linePayConfirmCallbackAppUrl;
        private readonly string _linePayCancelCallbackAppUrl;

        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderLinePay> _orderLinePayRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IEcSaleOrderPaymentService _ecSaleOrderPaymentService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<PaymentAdjustmentRecord> _paymentAdjustmentRecordRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;

        public LinePayService(IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IRepository<Order> orderRepository,
            IRepository<OrderProductDetail> orderProductDetailRepository,
            IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository,
            IRepository<OrderLinePay> orderLinePayRepository,
            IEcSaleOrderPaymentService ecSaleOrderPaymentService,
            IHttpClientFactory httpClientFactory,
            IRepository<User> userRepository,
            IRepository<MessageSendLog> messageSendLogRepository,
            IRepository<PaymentAdjustmentRecord> paymentAdjustmentRecordRepository,
            IRepository<SendMessageConfig> sendMessageConfigRepository
            )
        {
            _notifyEmail = configuration["config:WHNotifyEmail"];
            _notifyEmailF = configuration["config:WHNotifyEmailF"];
            _notifyPhone = configuration["config:WHNotifyPhone"];
            _linePayServerUrl = configuration["Payment:LinePay:ServerUrl"];
            _linePayChannelId = configuration["Payment:LinePay:ChannelId"];
            _linePaySecretKey = configuration["Payment:LinePay:SecretKey"];
            _websiteScheme = configuration["Payment:LinePay:RedirectUrls:WebsiteScheme"];
            _websiteDomain = configuration["Payment:LinePay:RedirectUrls:WebsiteDomain"];
            _linePayConfirmCallbackUrl = configuration["Payment:LinePay:RedirectUrls:ConfirmUrl"];
            _linePayCancelCallbackUrl = configuration["Payment:LinePay:RedirectUrls:CancelUrl"];
            _linePayConfirmCallbackAppUrl = configuration["Payment:LinePay:RedirectUrls:ConfirmAppUrl"];
            _linePayCancelCallbackAppUrl = configuration["Payment:LinePay:RedirectUrls:CancelAppUrl"];

            _logger = loggerFactory.CreateLogger<LinePayService>();
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _orderLinePayRepository = orderLinePayRepository;
            _ecSaleOrderPaymentService = ecSaleOrderPaymentService;
            _httpClientFactory = httpClientFactory;
            _userRepository = userRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _paymentAdjustmentRecordRepository = paymentAdjustmentRecordRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
        }

        /// <summary>
        /// 建立 Line Pay 訂單
        /// </summary>
        /// <param name="order"></param>
        /// <param name="detailList"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result<(string paymentWebUrl, string paymentAppUrl)>> Request(Order order,
            List<OrderProductDetail> detailList,
            User user,
            string verifyDevice)
        {
            const int WebsiteOrder = 1;
            // 備註：以下判斷式從EcPayService.cs參考過來

            if (order != null && user != null && order.CustomerId == user.Id &&
                order.OrderSource.HasValue && order.OrderSource.Value == WebsiteOrder &&        // EC訂單 (OrderScore = 1)
                order.TransactionType == (int)OrderTransactionType.Sale &&                      // 銷售訂單 (TransactionType = 1)
                order.PaymentMethod == (int)OrderPaymentMethod.LinePay &&                       // LinePay付款 (order.PaymentMethod = 2)
                (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed) &&        // 未付款、付款失敗
                ((order.OrderType != (int)OrderType.Measure && order.OrderType != (int)OrderType.NonMilitaryMeasure) ||     // 非量身訂單 (OrderType != 2 && OrderType != 5)直接允許
                    (order.IsCurrentSize.HasValue && order.IsCurrentSize.Value) ||              // 量身訂單 (OrderType = 2 || OrderType = 5)，需判斷是使用當前身形資訊 (IsCurrentSize = 1)
                    (order.IsMeasured.HasValue && order.IsMeasured.Value                        
                        && order.MeasurementsDataConfirmStatus.HasValue && order.MeasurementsDataConfirmStatus.Value == 2)     //或已確認尺寸(IsMeasured = 1 & MeasurementsDataConfirmStatus = 2)
                ))
            {
                _logger.LogInformation("開始建立 Line Pay 訂單");

                var tradeCount = 0;
                var orderLinePayInfo = _orderLinePayRepository.Query()
                    .Where(x => x.OrderId == order.Id)
                    .OrderByDescending(x => x.TradeCount)
                    .FirstOrDefault();
                if (orderLinePayInfo != null)
                {
                    tradeCount = orderLinePayInfo.TradeCount;
                }
                tradeCount++;

                var tradeNo = $"{order.OrderNo}{tradeCount:00}";
                // 運費
                var shippingFee = order.ShippingFee;
                // 依據裝置給予不同的link路徑
                var deviceName = new string[] { "ios", "android" };
                var isApp = deviceName.Any(x => x.Equals(verifyDevice, StringComparison.OrdinalIgnoreCase));
                var baseUrl = $"{_websiteScheme}{_websiteDomain}";
                // web url
                var confirmUrl = $"{baseUrl}{_linePayConfirmCallbackUrl}";
                var cancelUrl = $"{baseUrl}{_linePayCancelCallbackUrl}";
                // app url
                if (isApp)
                {
                    confirmUrl = $"{baseUrl}{_linePayConfirmCallbackAppUrl}?openExternalBrowser=1";
                    cancelUrl = $"{baseUrl}{_linePayCancelCallbackAppUrl}?openExternalBrowser=1";
                }

                var linePayApiRequestForm = new LinePayApiRequestForm
                {
                    Amount = (long)order.InvoiceAmount.Value,
                    Currency = "TWD",
                    OrderId = tradeNo,
                    Packages = new List<LinePayPackage>
                    {
                        // 每次結帳只會有一個包
                        new LinePayPackage
                        {
                            Id = order.OrderNo,
                            // 裡外金額要一致
                            Amount = (long)order.InvoiceAmount.Value,
                            Name = order.OrderNo,
                            // ※注意：大於0的才顯示明細
                            Products = detailList.Where(z => z.DetailTotalPayment > 0)
                                        .Select(x => new LinePayProduct {
                                            Id = x.ProductBarCode,
                                            Name = x.ProductName,
                                            Quantity = 1,
                                            Price = (long)x.DetailTotalPayment
                                        })
                                        .ToList()
                                        // 判斷是否要加入運費的明細
                                        .Concat(shippingFee > 0 ?
                                            new List<LinePayProduct>() {
                                                new LinePayProduct
                                                    {
                                                        Id = "Shipping Fee",
                                                        Name = "運費",
                                                        Quantity = 1,
                                                        Price = (long)shippingFee
                                                    }
                                            } : new List<LinePayProduct>())
                        }
                    },
                    RedirectUrls = new RedirectUrls
                    {
                        ConfirmUrl = confirmUrl,
                        CancelUrl = cancelUrl
                    }
                };

                var jsonRequest = JsonConvert.SerializeObject(linePayApiRequestForm, Formatting.None);

                _logger.LogInformation($"Line Pay Request API jsonRequest:{jsonRequest}");

                var methodUrlPath = "/v3/payments/request";
                // 發送 POST 請求
                var response = await CallLinePayApiAsync(HttpMethod.Post, methodUrlPath, jsonRequest);
                // 存到資料庫紀錄
                var orderLinePay = new OrderLinePay
                {
                    OrderId = order.Id,
                    OrderNo = order.OrderNo,
                    TradeCount = tradeCount,
                    CreateOrderRequestJson = jsonRequest,
                    CreatedOn = DateTime.Now
                };

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("請求 Line Pay Request API 成功");

                    // 將回應內容轉換為模型
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    orderLinePay.CreateOrderResponseJson = jsonResponse;
                    _logger.LogInformation($"Line Pay Request API jsonResponse:{jsonResponse}");

                    var linePayApiResponse = JsonConvert.DeserializeObject<LinePayApiResponse>(jsonResponse);
                    const string Success = "0000";
                    if (linePayApiResponse.ReturnCode == Success)
                    {
                        var paymentUrl = linePayApiResponse.Info.PaymentUrl;

                        orderLinePay.Status = 1; // 1: 建立訂單成功
                        orderLinePay.LinePayTransactionId = linePayApiResponse.Info.TransactionId;

                        _orderLinePayRepository.Add(orderLinePay);
                        _orderLinePayRepository.SaveChanges();

                        _logger.LogInformation("建立 Line Pay 訂單成功");

                        return Result.Ok((paymentUrl.Web, paymentUrl.App));
                    }

                    orderLinePay.Status = 2; // 2: 建立訂單失敗

                    _orderLinePayRepository.Add(orderLinePay);
                    _orderLinePayRepository.SaveChanges();

                    _logger.LogInformation($"建立 Line Pay 訂單失敗。錯誤代碼:{linePayApiResponse.ReturnCode}, 錯誤訊息:{GetReturnCodeMsg(linePayApiResponse.ReturnCode)}, jsonResponse:{linePayApiResponse}");

                    return Result.Fail<(string paymentWebUrl, string paymentAppUrl)>("建立 Line Pay 訂單失敗");
                }

                _logger.LogInformation($"請求 Line Pay Request API 失敗 Http StatusCode:{response.StatusCode}");

                return Result.Fail<(string paymentWebUrl, string paymentAppUrl)>("請求 Line Pay Request API 失敗");
            };

            _logger.LogInformation("參數錯誤");
            return Result.Fail<(string paymentWebUrl, string paymentAppUrl)>("參數錯誤");
        }

        /// <summary>
        /// 批准使用者的LinePay付款
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<Result<string>> ConfirmAsync(string transactionId, string orderId)
        {
            if (string.IsNullOrEmpty(transactionId)
                || string.IsNullOrEmpty(orderId))
            {
                return Result.Fail<string>("參數錯誤");
            }

            // 查出該筆LinePay訂單
            var orderLinePay = _orderLinePayRepository.Query()
                .Where(x => x.LinePayTransactionId == Convert.ToInt64(transactionId))
                .FirstOrDefault();

            if (orderLinePay == null)
            {
                return Result.Fail<string>("無LinePay訂單資訊");
            }

            var orderInfo = _orderRepository.Query()
                .FirstOrDefault(x => x.Id == orderLinePay.OrderId && x.OrderNo == orderLinePay.OrderNo);

            if (orderInfo == null)
            {
                return Result.Fail<string>("無訂單資訊");
            }

            var orderAmount = orderInfo.InvoiceAmount.Value;
            var requestJson = new
            {
                amount = (long)orderAmount,
                currency = "TWD"
            };
            var requestBody = JsonConvert.SerializeObject(requestJson, Formatting.None);

            _logger.LogInformation($"jsonRequest:{requestBody}");

            var methodUrlPath = $"/v3/payments/{transactionId}/confirm";
            // 發送 POST 請求
            var response = await CallLinePayApiAsync(HttpMethod.Post, methodUrlPath, requestBody);

            orderLinePay.ConfirmRequestJson = requestBody;

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("請求 Line Pay Confirm API 成功");

                var jsonResponse = await response.Content.ReadAsStringAsync();
                orderLinePay.ConfirmResponseJson = jsonResponse;
                _logger.LogInformation($"Line Pay Confirm API jsonResponse:{jsonResponse}");

                var user = _userRepository.Query().Where(x => x.Id == orderInfo.CustomerId).FirstOrDefault();

                var linePayApiResponse = JObject.Parse(jsonResponse);
                var confirmOrderReturncode = linePayApiResponse.Value<string>("returnCode");
                const string Success = "0000";
                if (confirmOrderReturncode == Success)
                {
                    if (orderInfo.OrderStatus == (int)OrderStatusSale.PendingPayment
                        || orderInfo.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                    {
                        // 5我方批准使用者付款成功
                        orderLinePay.Status = 5;
                        orderLinePay.LatestUpdatedOn = DateTime.Now;
                        _orderLinePayRepository.SaveChanges();

                        _logger.LogInformation("批准使用者交易成功");

                        // LinePay 付款成功，改我方訂單狀態
                        orderInfo.OrderStatus = (int)OrderStatusSale.PaymentReceived;
                        orderInfo.PaymentTime = DateTime.Now;
                        orderInfo.LatestUpdatedOn = DateTimeOffset.Now;
                        await _orderRepository.SaveChangesAsync();

                        // LinePay 付款成功，改我方訂單明細狀態
                        var detailList = _orderProductDetailRepository.Query()
                            .Where(x => x.OrderId == orderInfo.Id).ToList();
                        foreach (var detail in detailList)
                        {
                            detail.LogisticsStatusCode = orderInfo.OrderStatus;
                        }
                        _orderProductDetailRepository.SaveChanges();

                        // 新增物流資訊
                        var orderLogisticsDetail = new OrderLogisticsDetail
                        {
                            OrderId = orderInfo.Id,
                            LogisticsStatusCode = orderInfo.OrderStatus,
                            LogisticsTime = DateTime.Now
                        };
                        _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                        _orderLogisticsDetailRepository.SaveChanges();

                        // 呼叫 API 通知到 ERP
                        var ecSaleOrderPaymentRequest = new EcSaleOrderPaymentRequest
                        {
                            EcOrderNo = orderInfo.OrderNo,
                            OrderPaymentTime = DateTime.Now,
                            MeasurementsDataConfirmTime = orderInfo.MeasurementsDataConfirmTime,
                            MeasurementsData = orderInfo.MeasurementsData
                        };

                        //Server使用的apiKey & secret
                        var api44 = _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, ecSaleOrderPaymentRequest);

                        DateTime now = DateTime.Now;
                        // 付款成功通知
                        bool isSuccessPush = true;
                        bool isSuccessSms = true;
                        bool isSuccessEmail = true;
                        var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_CONFIRM_SUCCESS)).FirstOrDefaultAsync();
                        if (config != null)
                        {
                            isSuccessPush = config.IsPush;
                            isSuccessSms = config.IsSms;
                            isSuccessEmail = config.IsEmail;
                        }
                        var msl = new MessageSendLog()
                        {
                            IsPush = isSuccessPush,
                            IsSms = isSuccessSms,
                            IsEmail = isSuccessEmail,
                            Type = 3,
                            Title = $"訂單編號{orderInfo.OrderNo}付款成功通知",
                            Content = $"訂單編號 {orderInfo.OrderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 付款成功，我們將立即準備您的商品。",
                            UserId = orderInfo.CustomerId,
                            Email = user.Email,
                            PhoneNumber = user.PhoneNumber,
                            IsRightNow = true,
                            CreatedOn = DateTime.Now,
                            AppNoticeUrl = $"/member/order/detail?orderNo={orderInfo.OrderNo}",
                            ClickUrl = $"/member/order/detail?orderNo={orderInfo.OrderNo}"
                        };
                        _messageSendLogRepository.Add(msl);
                        await _messageSendLogRepository.SaveChangesAsync();

                        // 現金付款紀錄
                        var paymentAdjustmentRecord = new PaymentAdjustmentRecord
                        {
                            UserId = orderInfo.CustomerId,
                            AdjustmentTime = DateTime.Now,
                            OrderSource = 1,
                            IsAdd = false,
                            AdjustmentMemo = null,
                            OrderNo = orderInfo.OrderNo,
                            AdjustmentPayment = Math.Abs((int)orderInfo.InvoiceAmount.Value),
                            LatestUpdatedById = null,
                            LatestUpdatedOn = null,
                            PaymentMethod = (int)OrderPaymentMethod.LinePay,
                        };

                        _paymentAdjustmentRecordRepository.Add(paymentAdjustmentRecord);
                        await _paymentAdjustmentRecordRepository.SaveChangesAsync();

                        return Result.Ok(orderInfo.OrderNo);
                    }
                }

                // 當 confirmOrderReturncode 是 1172(存在一樣的訂單) 且 OrderLinePay Status 是 5(已付款)，不做任何處理
                const string ExistingSameOrderId = "1172";
                if (confirmOrderReturncode == ExistingSameOrderId && orderLinePay.Status == 5)
                {
                    _logger.LogInformation($"Line Pay 收到相同的 Confirm 請求 但 紀錄是已付款，所以不做任何處理。錯誤代碼:{confirmOrderReturncode}, 錯誤訊息:{GetReturnCodeMsg(confirmOrderReturncode)}, jsonResponse:{jsonResponse}");

                    return Result.Ok(orderInfo.OrderNo);
                }

                if (orderInfo.OrderStatus == (int)OrderStatusSale.PendingPayment
                    || orderInfo.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                {
                    // 6我方批准使用者付款失敗
                    orderLinePay.Status = 6;

                    // LinePay 付款失敗，改我方訂單狀態
                    var orderStatus = (int)OrderStatusSale.PaymentFailed;
                    orderInfo.OrderStatus = orderStatus;
                    orderInfo.LatestUpdatedOn = DateTimeOffset.Now;
                    _orderRepository.SaveChanges();

                    // LinePay 付款失敗，改我方訂單明細狀態
                    var detailList = _orderProductDetailRepository.Query()
                        .Where(x => x.OrderId == orderInfo.Id).ToList();
                    foreach (var detail in detailList)
                    {
                        detail.LogisticsStatusCode = orderStatus;
                    }
                    _orderProductDetailRepository.SaveChanges();

                    // 新增物流資訊
                    var orderLogisticsDetail = new OrderLogisticsDetail
                    {
                        OrderId = orderInfo.Id,
                        LogisticsStatusCode = orderStatus,
                        LogisticsTime = DateTime.Now
                    };
                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                    _orderLogisticsDetailRepository.SaveChanges();

                    // 付款失敗通知
                    DateTime now = DateTime.Now;
                    bool isFailurePush = true;
                    bool isFailureSms = true;
                    bool isFailureEmail = true;
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_CONFIRM_FAILURE)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isFailurePush = config.IsPush;
                        isFailureSms = config.IsSms;
                        isFailureEmail = config.IsEmail;
                    }
                    var msl = new MessageSendLog()
                    {
                        IsPush = isFailurePush,
                        IsSms = isFailureSms,
                        IsEmail = isFailureEmail,
                        Type = 3,
                        Title = $"訂單編號{orderInfo.OrderNo}付款失敗通知",
                        Content = $"訂單編號 {orderInfo.OrderNo} 於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 付款失敗，請於訂單查詢功能進行重新付款。",
                        UserId = orderInfo.CustomerId,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        IsRightNow = true,
                        CreatedOn = DateTime.Now,
                        AppNoticeUrl = $"/member/order/detail?orderNo={orderInfo.OrderNo}",
                        ClickUrl = $"/member/order/detail?orderNo={orderInfo.OrderNo}"
                    };
                    _messageSendLogRepository.Add(msl);
                    await _messageSendLogRepository.SaveChangesAsync();

                    orderLinePay.LatestUpdatedOn = DateTime.Now;
                    _orderLinePayRepository.SaveChanges();

                    _logger.LogInformation($"Line Pay 批准使用者交易失敗。錯誤代碼:{confirmOrderReturncode}, 錯誤訊息:{GetReturnCodeMsg(confirmOrderReturncode)}, jsonResponse:{jsonResponse}");

                    return Result.Fail<string>("Line Pay 批准使用者交易失敗");
                }
            }

            _logger.LogInformation($"請求 Line Pay Confirm API 失敗 Http StatusCode:{response.StatusCode}");

            return Result.Fail<string>("請求 Line Pay Confirm API 失敗");
        }

        /// <summary>
        /// 使用者取消付款，也就是到了LINE Pay付款頁面後點返回取消付款的按鈕
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<Result<string>> CancelAsync(string transactionId, string orderId)
        {
            _logger.LogInformation($"接收到 Line Pay 取消付款 transactionId:{transactionId}, orderId:{orderId}");

            if (string.IsNullOrEmpty(transactionId)
                || string.IsNullOrEmpty(orderId))
            {
                _logger.LogInformation($"接收到 Line Pay 取消付款 transactionId:{transactionId}, orderId:{orderId}, 參數錯誤");
                return Result.Fail<string>("參數錯誤");
            }

            // 查出該筆LinePay訂單
            var orderLinePay = await _orderLinePayRepository.Query()
                    .Where(x => x.LinePayTransactionId == Convert.ToInt64(transactionId))
                    .FirstOrDefaultAsync();

            if (orderLinePay == null)
            {
                _logger.LogInformation($"接收到 Line Pay 取消訂單 transactionId:{transactionId}, orderId:{orderId}, 無LinePay訂單資訊");
                return Result.Fail<string>("無LinePay訂單資訊");
            }

            var orderInfo = await _orderRepository.Query().FirstOrDefaultAsync(x => x.Id == orderLinePay.OrderId);

            if (orderInfo == null)
            {
                _logger.LogInformation($"接收到 Line Pay 取消訂單 transactionId:{transactionId}, orderId:{orderId}, 無訂單資訊");
                return Result.Fail<string>("無訂單資訊");
            }

            orderLinePay.Status = 9;
            orderLinePay.LatestUpdatedOn = DateTime.Now;
            _orderLinePayRepository.SaveChanges();

            return Result.Ok(orderInfo.OrderNo);
        }

        /// <summary>
        /// Line Pay 全額退款
        /// </summary>
        /// <param name="ourOrderNo">要被全額退款的訂單</param>
        /// <returns></returns>
        public async Task<Result<string>> FullRefundAsync(Order orderInfo)
        {
            long orderId = orderInfo.Id;
            string fullRefunfOrderNo = orderInfo.OrderNo;
            int invoiceAmount = orderInfo.InvoiceAmount.HasValue == true ? (int)orderInfo.InvoiceAmount.Value : default;
            Order oriOrder = new Order();
            if (orderInfo.TransactionType != (int)OrderTransactionType.Sale)
            {
                oriOrder = _orderRepository.Query().Where(x => x.OrderNo.Equals(orderInfo.FirstOrderNo)).FirstOrDefault();
                if (oriOrder != null)
                {
                    invoiceAmount = (int)oriOrder.InvoiceAmount.Value;
                    orderId = oriOrder.Id;
                    fullRefunfOrderNo = oriOrder.OrderNo;
                }
            }
            // 備註：檢查該訂單狀態是否可以退款應該是於呼叫該功能時外部以先確定過
            List<string> mailList = _notifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            var userInfo = _userRepository.Query().Where(x => x.Id == orderInfo.CustomerId).FirstOrDefault();

            // 查出該筆LinePay訂單
            var orderLinePay = _orderLinePayRepository.Query()
                .Where(x => x.OrderId == orderId && x.OrderNo == fullRefunfOrderNo)
                .OrderBy(e => e.TradeCount)
                .LastOrDefault();

            if (orderLinePay == null)
            {
                return Result.Fail<string>("無LinePay訂單資訊");
            }
            var transactionId = orderLinePay.LinePayTransactionId;
            var methodUrlPath = $"/v3/payments/requests/{transactionId}/check";
            // 發送 GET 請求
            var response = await CallLinePayApiAsync(HttpMethod.Get, methodUrlPath, string.Empty);

            if (response.IsSuccessStatusCode)
            {
                // 紀錄到 CheckOrderStatusResponseJson
                var jsonResponse = await response.Content.ReadAsStringAsync();
                orderLinePay.CheckOrderStatusResponseJson = jsonResponse;
                _logger.LogInformation($"請求 Line Pay Check API jsonResponse:{jsonResponse}");

                var linePayCheckStatusApiResponse = JObject.Parse(jsonResponse);
                var linePayCheckStatusReturnCode = linePayCheckStatusApiResponse.Value<string>("returnCode");
                // 因 returnCode:0123 是 "付款成功 - 交易已經結束了"，所以才該執行 Refund(退款)
                const string PaymentCompleted = "0123";
                DateTime now = DateTime.Now;
                if (linePayCheckStatusReturnCode == PaymentCompleted)
                {
                    // 這邊才要呼叫 Refund API 退款
                    var refundJsonRequest = "{}"; // 給空的{}是退款全退的意思
                    var refundMethodUrlPath = $"/v3/payments/{transactionId}/refund";
                    // 發送 POST 請求
                    var refundResponse = await CallLinePayApiAsync(HttpMethod.Post, refundMethodUrlPath, refundJsonRequest);
                    if (refundResponse.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("請求 Line Pay Refund API status 200 OK");

                        var refundJsonResponse = await refundResponse.Content.ReadAsStringAsync();
                        orderLinePay.RefundOrderRequestJson = refundJsonRequest;
                        orderLinePay.RefundOrderResponseJson = refundJsonResponse;

                        _logger.LogInformation($"Line Pay Refund API refundJsonResponse:{refundJsonResponse}");

                        var linePayRefundApiResponse = JObject.Parse(refundJsonResponse);

                        const string Success = "0000";
                        var refundReturnCode = linePayRefundApiResponse.Value<string>("returnCode");

                        // 退款成功
                        if (refundReturnCode == Success)
                        {
                            _logger.LogInformation("請求 Line Pay Refund API 全額退款 成功");
                            var refundTransactionId = linePayRefundApiResponse["info"].Value<long>("refundTransactionId");

                            orderLinePay.Status = 7;
                            orderLinePay.RefundTransactionId = refundTransactionId;
                            orderLinePay.LatestUpdatedOn = DateTime.Now;
                            _orderLinePayRepository.SaveChanges();

                            var orderNo = orderInfo.TransactionType == (int)OrderTransactionType.Sale ? orderInfo.OrderNo : orderInfo.OriginalEcOrderNo;
                            bool isRefundSuccessPush = true;
                            bool isRefundSuccessSms = true;
                            bool isRefundSuccessEmail = true;
                            var refundSuccessConfig = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_FULL_REFUND_SUCCESS)).FirstOrDefaultAsync();
                            if (refundSuccessConfig != null)
                            {
                                isRefundSuccessPush = refundSuccessConfig.IsPush;
                                isRefundSuccessSms = refundSuccessConfig.IsSms;
                                isRefundSuccessEmail = refundSuccessConfig.IsEmail;
                            }
                            var mslRefundSuccess = new MessageSendLog()
                            {
                                IsPush = isRefundSuccessPush,
                                IsSms = isRefundSuccessSms,
                                IsEmail = isRefundSuccessEmail,
                                Type = 3,
                                Title = $"訂單編號 {orderNo} 全額退款成功通知",
                                Content = $"訂單編號 {orderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 全額退款。",
                                UserId = orderInfo.CustomerId,
                                Email = userInfo.Email,
                                PhoneNumber = userInfo.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={orderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={orderNo}"
                            };

                            _messageSendLogRepository.Add(mslRefundSuccess);
                            await _messageSendLogRepository.SaveChangesAsync();

                            // 現金付款紀錄
                            var paymentAdjustmentRecord = new PaymentAdjustmentRecord
                            {
                                UserId = orderInfo.CustomerId,
                                AdjustmentTime = DateTime.Now,
                                OrderSource = 1,
                                IsAdd = true,
                                AdjustmentMemo = null,
                                OrderNo = orderNo,
                                AdjustmentPayment = Math.Abs(invoiceAmount),
                                LatestUpdatedById = null,
                                LatestUpdatedOn = null,
                                PaymentMethod = (int)OrderPaymentMethod.LinePay,
                            };

                            _paymentAdjustmentRecordRepository.Add(paymentAdjustmentRecord);
                            await _paymentAdjustmentRecordRepository.SaveChangesAsync();

                            _logger.LogInformation("PaymentAdjustment紀錄建立完成");

                            return Result.Ok("Line Pay Refund API 全額退款 成功");
                        }

                        // 退款失敗，並改狀態
                        orderLinePay.Status = 8;
                        orderLinePay.LatestUpdatedOn = DateTime.Now;
                        _orderLinePayRepository.SaveChanges();

                        // 通知生活工場
                        string smsContent = "";
                        string mailTitle = "";
                        string mailContent = "";
                        if (orderInfo.TransactionType == (int)OrderTransactionType.Sale)
                        {
                            smsContent = $"訂單編號[{orderInfo.FirstOrderNo}]取消訂單,LINE Pay 全額退款 失敗。訂單編號：{orderInfo.FirstOrderNo}，訂購人：{userInfo.UserName ?? userInfo.Nickname}，個人代碼：{userInfo.MilitaryNumber}，手機號碼：{userInfo.PhoneNumber}，" +
                            $"退款金額：{orderInfo.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤代碼：{refundReturnCode}，錯誤訊息：{GetReturnCodeMsg(refundReturnCode)}。";
                            mailTitle = $"訂單編號[{orderInfo.FirstOrderNo}]取消訂單,LINE Pay 全額退款 失敗";
                            mailContent = $"<div>【銷售資訊】<br> 訂單編號：{orderInfo.FirstOrderNo}<br>訂購人(暱稱/姓名)：{userInfo.UserName ?? userInfo.Nickname}<br>個人代碼：{userInfo.MilitaryNumber} <br>手機號碼：{userInfo.PhoneNumber ?? "(無)"}<br>" +
                                                   $"Email：{userInfo.Email ?? "(無)"}<br>訂單金額：{orderInfo.TotalProductAmount}<br>使用點數：{orderInfo.TotalMilitaryPoints}<br>付款金額：{orderInfo.TotalPayment}<br>付款方式：LINE Pay<br>" +
                                                   $"【退款資訊】<br>退還點數：{orderInfo.TotalMilitaryPoints}<br>退款金額：{orderInfo.TotalPayment}<br>退款方式：LINE Pay<br>" +
                                                   $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤代碼：{refundReturnCode}<br>錯誤訊息：{GetReturnCodeMsg(refundReturnCode)}</div>";
                        }
                        else
                        {
                            smsContent = $"訂單編號[{orderInfo.FirstOrderNo}]退貨單編號[{orderInfo.OrderNo}]退款失敗。訂單編號：{orderInfo.FirstOrderNo}，訂購人：{userInfo.UserName ?? userInfo.Nickname}，個人代碼：{userInfo.MilitaryNumber}，手機號碼：{userInfo.PhoneNumber}，" +
                            $"退貨單編號：{orderInfo.OrderNo} ，退款金額：{orderInfo.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤代碼：{refundReturnCode}，錯誤訊息：{GetReturnCodeMsg(refundReturnCode)}。";
                            mailTitle = $"訂單編號[{orderInfo.FirstOrderNo}],退貨單編號[{orderInfo.OrderNo}],LINE Pay 全額退款 失敗";
                            mailContent = $"<div>【銷售資訊】<br> 訂單編號：{orderInfo.FirstOrderNo}<br>訂購人(暱稱/姓名)：{userInfo.UserName ?? userInfo.Nickname}<br>個人代碼：{userInfo.MilitaryNumber} <br>手機號碼：{userInfo.PhoneNumber ?? "(無)"}<br>" +
                                                   $"Email：{userInfo.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：LINE Pay<br>" +
                                                   $"【退貨資訊】<br>退貨單編號：{orderInfo.OrderNo} <br>退還點數：{orderInfo.TotalMilitaryPoints}<br>退款金額：{orderInfo.TotalPayment}<br>退款方式：LINE Pay<br>" +
                                                   $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤代碼：{refundReturnCode}<br>錯誤訊息：{GetReturnCodeMsg(refundReturnCode)}</div>";
                        }
                        //bool isRefundFailurePush = true;
                        //bool isRefundFailureSms = true;
                        //bool isRefundFailureEmail = true;
                        //var refundFailureConfig = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_FULL_REFUND_FAILURE)).FirstOrDefaultAsync();
                        //if (refundFailureConfig != null)
                        //{
                        //    isRefundFailurePush = refundFailureConfig.IsPush;
                        //    isRefundFailureSms = refundFailureConfig.IsSms;
                        //    isRefundFailureEmail = refundFailureConfig.IsEmail;
                        //}
                        var mslRefundFailed = new MessageSendLog()
                        {
                            IsPush = false,
                            IsSms = true,
                            IsEmail = false,
                            Type = 3,
                            Content = smsContent,
                            UserId = orderInfo.CustomerId,
                            PhoneNumber = _notifyPhone,
                            IsRightNow = true,
                            CreatedOn = DateTime.Now
                        };
                        mslList.Add(mslRefundFailed);
                        for (int i = 0; i < mailList.Count; i++)
                        {
                            MessageSendLog mslFail = new MessageSendLog();
                            mslFail.IsPush = false;
                            mslFail.IsSms = false;
                            mslFail.IsEmail = true;
                            mslFail.IsHtml = true;
                            mslFail.Title = mailTitle;
                            mslFail.Content =mailContent;
                            mslFail.UserId = orderInfo.CustomerId;
                            mslFail.Email = mailList[i];
                            mslFail.IsRightNow = true;
                            mslFail.CreatedOn = DateTime.Now;
                            mslList.Add(mslFail);
                        }


                        _messageSendLogRepository.Add(mslRefundFailed);
                        await _messageSendLogRepository.SaveChangesAsync();

                        return Result.Fail<string>("Line Pay Refund API 全額退款 失敗");
                    }

                    _logger.LogInformation($"請求 Line Pay Refund API 失敗 Http StatusCode:{response.StatusCode}");

                    _orderLinePayRepository.SaveChanges();
                    return Result.Fail<string>("請求 Line Pay Refund API 失敗");
                }

                var checkStatusCodeMsg = (linePayCheckStatusReturnCode == "0000" ?
                    "授權尚未完成" : GetReturnCodeMsg(linePayCheckStatusReturnCode));

                // 通知生活工場
                string smsContentFail = "";
                string mailTitleFail = "";
                string mailContentFail = "";
                if (orderInfo.TransactionType == (int)OrderTransactionType.Sale)
                {
                    smsContentFail = $"訂單編號[{orderInfo.FirstOrderNo}]取消訂單,LINE Pay 全額退款 失敗。訂單編號：{orderInfo.FirstOrderNo}，訂購人：{userInfo.UserName ?? userInfo.Nickname}，個人代碼：{userInfo.MilitaryNumber}，手機號碼：{userInfo.PhoneNumber}，" +
                    $"退款金額：{orderInfo.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤代碼：{linePayCheckStatusReturnCode}，錯誤訊息：{checkStatusCodeMsg}。";
                    mailTitleFail = $"訂單編號[{orderInfo.FirstOrderNo}]取消訂單,LINE Pay 全額退款 失敗";
                    mailContentFail = $"<div>【銷售資訊】<br> 訂單編號：{orderInfo.FirstOrderNo}<br>訂購人(暱稱/姓名)：{userInfo.UserName ?? userInfo.Nickname}<br>個人代碼：{userInfo.MilitaryNumber} <br>手機號碼：{userInfo.PhoneNumber ?? "(無)"}<br>" +
                                           $"Email：{userInfo.Email ?? "(無)"}<br>訂單金額：{orderInfo.TotalProductAmount}<br>使用點數：{orderInfo.TotalMilitaryPoints}<br>付款金額：{orderInfo.TotalPayment}<br>付款方式：LINE Pay<br>" +
                                           $"【退款資訊】<br>退還點數：{orderInfo.TotalMilitaryPoints}<br>退款金額：{orderInfo.TotalPayment}<br>退款方式：LINE Pay<br>" +
                                           $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤代碼：{linePayCheckStatusReturnCode}<br>錯誤訊息：{checkStatusCodeMsg}</div>";
                }
                else
                {
                    smsContentFail = $"訂單編號[{orderInfo.FirstOrderNo}]退貨單編號[{orderInfo.OrderNo}]退款失敗。訂單編號：{orderInfo.FirstOrderNo}，訂購人：{userInfo.UserName ?? userInfo.Nickname}，個人代碼：{userInfo.MilitaryNumber}，手機號碼：{userInfo.PhoneNumber}，" +
                    $"退貨單編號：{orderInfo.OrderNo} ，退款金額：{orderInfo.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤代碼：{linePayCheckStatusReturnCode}，錯誤訊息：{checkStatusCodeMsg}。";
                    mailTitleFail = $"訂單編號[{orderInfo.FirstOrderNo}],退貨單編號[{orderInfo.OrderNo}],LINE Pay 全額退款 失敗";
                    mailContentFail = $"<div>【銷售資訊】<br> 訂單編號：{orderInfo.FirstOrderNo}<br>訂購人(暱稱/姓名)：{userInfo.UserName ?? userInfo.Nickname}<br>個人代碼：{userInfo.MilitaryNumber} <br>手機號碼：{userInfo.PhoneNumber ?? "(無)"}<br>" +
                                           $"Email：{userInfo.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：LINE Pay<br>" +
                                           $"【退貨資訊】<br>退貨單編號：{orderInfo.OrderNo} <br>退還點數：{orderInfo.TotalMilitaryPoints}<br>退款金額：{orderInfo.TotalPayment}<br>退款方式：LINE Pay<br>" +
                                           $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤代碼：{linePayCheckStatusReturnCode}<br>錯誤訊息：{checkStatusCodeMsg}</div>";
                }
                //bool isRefundCheckStatusPush = false;
                //bool isRefundCheckStatusSms = false;
                //bool isRefundCheckStatusEmail = true;
                //var refundCheckStatusFailureConfig = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_FULL_REFUND_CHECK_STATUS_FAILURE)).FirstOrDefaultAsync();
                //if (refundCheckStatusFailureConfig != null)
                //{
                //    isRefundCheckStatusPush = refundCheckStatusFailureConfig.IsPush;
                //    isRefundCheckStatusSms = refundCheckStatusFailureConfig.IsSms;
                //    isRefundCheckStatusEmail = refundCheckStatusFailureConfig.IsEmail;
                //}
                var msl = new MessageSendLog()
                {
                    IsPush = false,
                    IsSms = true,
                    IsEmail = false,
                    Type = 3,
                    Content = smsContentFail,
                    UserId = orderInfo.CustomerId,
                    PhoneNumber = _notifyPhone,
                    IsRightNow = true,
                    CreatedOn = DateTime.Now
                };
                mslList.Add(msl);
                for (int i = 0; i < mailList.Count; i++)
                {
                    MessageSendLog mslFail = new MessageSendLog();
                    mslFail.IsPush = false;
                    mslFail.IsSms = false;
                    mslFail.IsEmail = true;
                    mslFail.IsHtml = true;
                    mslFail.Title = mailTitleFail;
                    mslFail.Content = mailContentFail;
                    mslFail.UserId = orderInfo.CustomerId;
                    mslFail.Email = mailList[i];
                    mslFail.IsRightNow = true;
                    mslFail.CreatedOn = DateTime.Now;
                    mslList.Add(mslFail);
                }
                _messageSendLogRepository.AddRange(mslList);
                await _messageSendLogRepository.SaveChangesAsync();

                _logger.LogInformation($"取消訂單前先檢查LinePay訂單狀態，得到付款成功以外的狀態，所以導致無法退款。 錯誤代碼:{linePayCheckStatusReturnCode}, 錯誤訊息:{checkStatusCodeMsg}, jsonResponse:{jsonResponse}");

                return Result.Fail<string>($"請求 Line Pay Check API 檢查狀態後不可退款。錯誤代碼:{linePayCheckStatusReturnCode}, 錯誤訊息:{checkStatusCodeMsg}");
            }

            _logger.LogInformation($"請求 Line Pay Check API 失敗 Http StatusCode:{response.StatusCode}");

            return Result.Fail<string>("請求 Line Pay Check API 失敗");
        }

        private async Task<HttpResponseMessage> CallLinePayApiAsync(HttpMethod httpMethod, string methodUrlPath, string requestBody)
        {
            var guid = Guid.NewGuid().ToString();
            var concatData = $"{_linePaySecretKey}{methodUrlPath}{requestBody}{guid}";
            var base64 = HMACSHA256(_linePaySecretKey, concatData);
            var apiUrl = $"{_linePayServerUrl}{methodUrlPath}";
            var client = _httpClientFactory.CreateClient();

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("X-LINE-ChannelId", _linePayChannelId);
            client.DefaultRequestHeaders.Add("X-LINE-Authorization-Nonce", guid);
            client.DefaultRequestHeaders.Add("X-LINE-Authorization", base64);

            if (httpMethod == HttpMethod.Post)
            {
                var response = await client.PostAsync(apiUrl, new StringContent(requestBody, Encoding.UTF8, "application/json"));

                return response;
            }
            else if (httpMethod == HttpMethod.Get)
            {
                var response = await client.GetAsync(apiUrl);

                return response;
            }
            else
            {
                // 不應該到這
                throw new Exception("Line Pay 使用了其它 Http Method");
            }
        }

        private static string HMACSHA256(string key, string data)
        {
            var encoding = new UTF8Encoding();
            var keyByte = encoding.GetBytes(key);
            var hmacsha256 = new HMACSHA256(keyByte);
            var messageBytes = encoding.GetBytes(data);
            var hashMessage = hmacsha256.ComputeHash(messageBytes);

            return Convert.ToBase64String(hashMessage);
        }

        private static string GetReturnCodeMsg(string returnCode)
        {
            var mapping = new Dictionary<string, string>()
            {
                ["0000"] = "成功",
                ["0110"] = "授權完成",
                ["0121"] = "該交易已被用戶取消，或者超時取消（20分鐘）",
                ["0122"] = "付款失敗 - 交易已經結束了",
                ["0123"] = "付款成功 - 交易已經結束了",
                ["1101"] = "買家不是LINE Pay的用戶",
                ["1102"] = "買方被停止交易",
                ["1104"] = "此商家不存在",
                ["1105"] = "此商家無法使用 LINE Pay",
                ["1106"] = "標頭(Header)資訊錯誤",
                ["1110"] = "無法使用的信用卡",
                ["1124"] = "金額錯誤 (scale)",
                ["1141"] = "付款帳戶狀態錯誤",
                ["1142"] = "Balance餘額不足",
                ["1145"] = "正在進行付款",
                ["1150"] = "交易記錄不存在",
                ["1152"] = "該transactionId的交易記錄已經存在",
                ["1153"] = "付款request時的金額與申請confirm的金額不一致",
                ["1154"] = "買家設定為自動付款的信用卡暫時無法使用",
                ["1155"] = "交易編號不符合退款資格",
                ["1159"] = "無付款申請資訊",
                ["1163"] = "可退款日期已過無法退款",
                ["1164"] = "超過退款額度",
                ["1165"] = "已經退款而關閉的交易",
                ["1169"] = "用來確認付款的資訊錯誤（請訪問LINE Pay設置付款方式與密碼認證）",
                ["1170"] = "使用者帳戶的餘額有變動",
                ["1172"] = "該訂單編號(orderId)的交易記錄已經存在",
                ["1177"] = "超過允許查詢的交易數目 (100筆)",
                ["1178"] = "商家不支援該貨幣",
                ["1179"] = "無法處理的狀態",
                ["1180"] = "付款時限已過",
                ["1183"] = "付款金額不能小於 0",
                ["1184"] = "付款金額比付款申請時候的金額還大",
                ["1190"] = "regKey 不存在",
                ["1193"] = "regKey 已過期",
                ["1194"] = "此商家無法使用自動付款",
                ["1197"] = "已在處理使用 regKey 進行的付款",
                ["1198"] = "API重覆呼叫，或者授權更新過程中，呼叫了Capture API（請幾分鐘後重試一下）",
                ["1199"] = "內部請求錯誤",
                ["1264"] = "一卡通MONEY相關錯誤",
                ["1280"] = "信用卡付款時候發生了臨時錯誤",
                ["1281"] = "信用卡付款錯誤",
                ["1282"] = "信用卡授權錯誤",
                ["1283"] = "因有異常交易疑慮暫停交易，請洽LINE Pay客服確認",
                ["1284"] = "暫時無法以信用卡付款",
                ["1285"] = "信用卡資訊不完整",
                ["1286"] = "信用卡付款資訊不正確",
                ["1287"] = "信用卡已過期",
                ["1288"] = "信用卡的額度不足",
                ["1289"] = "超過信用卡付款金額上限",
                ["1290"] = "超過一次性付款的額度",
                ["1291"] = "此信用卡已被掛失",
                ["1292"] = "此信用卡已被停卡",
                ["1293"] = "信用卡驗證碼 (CVN) 無效",
                ["1294"] = "此信用卡已被列入黑名單",
                ["1295"] = "信用卡號無效",
                ["1296"] = "無效的金額",
                ["1298"] = "信用卡付款遭拒絕",
                ["2101"] = "參數錯誤",
                ["2102"] = "JSON 資料格式錯誤",
                ["9000"] = "內部錯誤"
            };

            return mapping.GetValueOrDefault(returnCode, "未知錯誤");
        }

        /// <summary>
        /// LINE Pay 部分退款
        /// </summary>
        /// <param name="orderInfo">要被部分退款的訂單</param>
        /// <param name="partialRefundAmount">部分退款金額</param>
        /// <returns></returns>
        public async Task<Result<string>> PartialRefundAsync(Order orderInfo, int partialRefundAmount)
        {
            long orderId = orderInfo.Id;
            string partialRefunfOrderNo = orderInfo.OrderNo;
            Order oriOrder = new Order();
            if (orderInfo.TransactionType != (int)OrderTransactionType.Sale)
            {
                oriOrder = _orderRepository.Query().Where(x => x.OrderNo.Equals(orderInfo.FirstOrderNo)).FirstOrDefault();
                if (oriOrder != null)
                {
                    orderId = oriOrder.Id;
                    partialRefunfOrderNo = oriOrder.OrderNo;
                }
            }
            // 備註：檢查該訂單狀態是否可以退款應該是於呼叫該功能時外部以先確定過
            List<string> mailList = _notifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            var userInfo = _userRepository.Query().Where(x => x.Id == orderInfo.CustomerId).FirstOrDefault();
            // 查出該筆LinePay訂單
            var orderLinePay = _orderLinePayRepository.Query()
                .Where(x => x.OrderId == orderId && x.OrderNo == partialRefunfOrderNo)
                .OrderBy(e => e.TradeCount)
                .LastOrDefault();

            if (orderLinePay == null)
            {
                return Result.Fail<string>("無LinePay訂單資訊");
            }
            var transactionId = orderLinePay.LinePayTransactionId;
            var methodUrlPath = $"/v3/payments/requests/{transactionId}/check";
            // 發送 GET 請求
            var response = await CallLinePayApiAsync(HttpMethod.Get, methodUrlPath, string.Empty);

            if (response.IsSuccessStatusCode)
            {
                // 紀錄到 PartialRefundRequestResponseHistoryJson
                var jsonResponse = await response.Content.ReadAsStringAsync();
                orderLinePay.PartialRefundRequestResponseHistoryJson += jsonResponse;

                _logger.LogInformation($"請求 Line Pay Check API jsonResponse:{jsonResponse}");

                var linePayCheckStatusApiResponse = JObject.Parse(jsonResponse);
                var linePayCheckStatusReturnCode = linePayCheckStatusApiResponse.Value<string>("returnCode");
                // 因 returnCode:0123 是 "付款成功 - 交易已經結束了"，所以才能執行 Patial Refund(部分退款)
                const string PaymentCompleted = "0123";
                DateTime now = DateTime.Now;
                if (linePayCheckStatusReturnCode == PaymentCompleted)
                {
                    // 這邊才要呼叫 Refund API 退款
                    var refundJsonRequest = new
                    {
                        refundAmount = partialRefundAmount
                    };
                    var jsonRequest = JsonConvert.SerializeObject(refundJsonRequest, Formatting.None);
                    orderLinePay.PartialRefundRequestResponseHistoryJson += jsonRequest;
                    var refundMethodUrlPath = $"/v3/payments/{transactionId}/refund";
                    // 發送 POST 請求
                    var refundResponse = await CallLinePayApiAsync(HttpMethod.Post, refundMethodUrlPath, jsonRequest);
                    if (refundResponse.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("請求 Line Pay Refund API status 200 OK");

                        var refundJsonResponse = await refundResponse.Content.ReadAsStringAsync();

                        _logger.LogInformation($"Line Pay Refund API refundJsonResponse:{refundJsonResponse}");

                        var linePayRefundApiResponse = JObject.Parse(refundJsonResponse);
                        orderLinePay.PartialRefundRequestResponseHistoryJson += linePayRefundApiResponse;

                        const string Success = "0000";
                        var refundReturnCode = linePayRefundApiResponse.Value<string>("returnCode");

                        // 部分退款成功
                        if (refundReturnCode == Success)
                        {
                            _logger.LogInformation("請求 Line Pay Refund API 部分退款 成功");
                            var refundTransactionId = linePayRefundApiResponse["info"].Value<long>("refundTransactionId");

                            orderLinePay.Status = 10;
                            orderLinePay.LatestUpdatedOn = DateTime.Now;
                            _orderLinePayRepository.SaveChanges();
                            
                            var orderNo = orderInfo.TransactionType == (int)OrderTransactionType.Sale ? orderInfo.OrderNo : orderInfo.OriginalEcOrderNo;
                            bool isRefundSuccessPush = true;
                            bool isRefundSuccessSms = true;
                            bool isRefundSuccessEmail = true;
                            var refundSuccessConfig = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_PARTIAL_REFUND_SUCCESS)).FirstOrDefaultAsync();
                            if (refundSuccessConfig != null)
                            {
                                isRefundSuccessPush = refundSuccessConfig.IsPush;
                                isRefundSuccessSms = refundSuccessConfig.IsSms;
                                isRefundSuccessEmail = refundSuccessConfig.IsEmail;
                            }
                            var mslRefundSuccess = new MessageSendLog()
                            {
                                IsPush = isRefundSuccessPush,
                                IsSms = isRefundSuccessSms,
                                IsEmail = isRefundSuccessEmail,
                                Type = 3,
                                Title = $"訂單編號 {orderNo} 部分退款成功通知",
                                Content = $"訂單編號 {orderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 部分退款。",
                                UserId = orderInfo.CustomerId,
                                Email = userInfo.Email,
                                PhoneNumber = userInfo.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={orderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={orderNo}"
                            };

                            _messageSendLogRepository.Add(mslRefundSuccess);
                            await _messageSendLogRepository.SaveChangesAsync();

                            // 現金付款紀錄
                            var paymentAdjustmentRecord = new PaymentAdjustmentRecord
                            {
                                UserId = orderInfo.CustomerId,
                                AdjustmentTime = DateTime.Now,
                                OrderSource = 1,
                                IsAdd = true,
                                AdjustmentMemo = null,
                                OrderNo = orderNo,
                                AdjustmentPayment = partialRefundAmount,
                                LatestUpdatedById = null,
                                LatestUpdatedOn = null,
                                PaymentMethod = (int)OrderPaymentMethod.LinePay,
                            };

                            _paymentAdjustmentRecordRepository.Add(paymentAdjustmentRecord);
                            await _paymentAdjustmentRecordRepository.SaveChangesAsync();

                            _logger.LogInformation("PaymentAdjustment紀錄建立完成");

                            return Result.Ok("Line Pay Refund API 部分退款 成功");
                        }

                        // 部分退款失敗，並改狀態
                        orderLinePay.Status = 11;
                        orderLinePay.LatestUpdatedOn = DateTime.Now;
                        _orderLinePayRepository.SaveChanges();

                        //bool isRefundFailurePush = true;
                        //bool isRefundFailureSms = true;
                        //bool isRefundFailureEmail = true;
                        //var refundFailureConfig = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_PARTIAL_REFUND_FAILURE)).FirstOrDefaultAsync();
                        //if (refundFailureConfig != null)
                        //{
                        //    isRefundFailurePush = refundFailureConfig.IsPush;
                        //    isRefundFailureSms = refundFailureConfig.IsSms;
                        //    isRefundFailureEmail = refundFailureConfig.IsEmail;
                        //}
                        // 通知生活工場
                        var mslRefundFailed = new MessageSendLog()
                        {
                            IsPush = false,
                            IsSms = true,
                            IsEmail = false,
                            Type = 3,
                            Content = $"訂單編號[{orderInfo.FirstOrderNo}],退貨單編號[{orderInfo.OrderNo}]部分退款失敗。訂單編號：{orderInfo.FirstOrderNo}，訂購人：{userInfo.UserName ?? userInfo.Nickname}，個人代碼：{userInfo.MilitaryNumber}，手機號碼：{userInfo.PhoneNumber ?? "(無)"}，" +
                                              $"退貨單編號：{orderInfo.OrderNo} ，退款金額：{partialRefundAmount}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤代碼：{refundReturnCode}，錯誤訊息：{GetReturnCodeMsg(refundReturnCode)}。",
                            UserId = orderInfo.CustomerId,
                            PhoneNumber = _notifyPhone,
                            IsRightNow = true,
                            CreatedOn = DateTime.Now
                        };
                        mslList.Add(mslRefundFailed);
                        for (int i = 0; i < mailList.Count; i++)
                        {
                            MessageSendLog mslFail = new MessageSendLog();
                            mslFail.IsPush = false;
                            mslFail.IsSms = false;
                            mslFail.IsEmail = true;
                            mslFail.IsHtml = true;
                            mslFail.Title = $"訂單編號[{orderInfo.FirstOrderNo}],退貨單編號[{orderInfo.OrderNo}],LINE Pay 部分退款 失敗";
                            mslFail.Content = $"<div>【銷售資訊】<br> 訂單編號：{orderInfo.FirstOrderNo}<br>訂購人(暱稱/姓名)：{userInfo.UserName ?? userInfo.Nickname}<br>個人代碼：{userInfo.MilitaryNumber} <br>手機號碼：{userInfo.PhoneNumber ?? "(無)"}<br>" +
                                         $"Email：{userInfo.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：LINE Pay<br>" +
                                         $"【退貨資訊】<br>退貨單編號：{orderInfo.OrderNo} <br>退還點數：{orderInfo.TotalMilitaryPoints}<br>退款金額：{partialRefundAmount}<br>退款方式：LINE Pay<br>" +
                                         $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤代碼：{refundReturnCode}<br>錯誤訊息：{GetReturnCodeMsg(refundReturnCode)}。</div>";
                            mslFail.UserId = orderInfo.CustomerId;
                            mslFail.Email = mailList[i];
                            mslFail.IsRightNow = true;
                            mslFail.CreatedOn = DateTime.Now;
                            mslList.Add(mslFail);
                        }


                        _messageSendLogRepository.AddRange(mslList);
                        await _messageSendLogRepository.SaveChangesAsync();

                        return Result.Fail<string>("Line Pay Refund API 部分退款 失敗");
                    }

                    _logger.LogInformation($"請求 Line Pay Refund API 失敗 Http StatusCode:{response.StatusCode}");

                    _orderLinePayRepository.SaveChanges();
                    return Result.Fail<string>("請求 Line Pay Refund API 失敗");
                }

                var checkStatusCodeMsg = (linePayCheckStatusReturnCode == "0000" ?
                    "授權尚未完成" : GetReturnCodeMsg(linePayCheckStatusReturnCode));

                // 通知生活工場
                //bool isRefundCheckStatusPush = false;
                //bool isRefundCheckStatusSms = false;
                //bool isRefundCheckStatusEmail = true;
                //var refundCheckStatusFailureConfig = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.LINE_PAY_PARTIAL_REFUND_CHECK_STATUS_FAILURE)).FirstOrDefaultAsync();
                //if (refundCheckStatusFailureConfig != null)
                //{
                //    isRefundCheckStatusPush = refundCheckStatusFailureConfig.IsPush;
                //    isRefundCheckStatusSms = refundCheckStatusFailureConfig.IsSms;
                //    isRefundCheckStatusEmail = refundCheckStatusFailureConfig.IsEmail;
                //}
                var msl = new MessageSendLog()
                {
                    IsPush = false,
                    IsSms = true,
                    IsEmail = false,
                    Type = 3,
                    Content = $"訂單編號[{orderInfo.FirstOrderNo}],退貨單編號[{orderInfo.OrderNo}]部分退款失敗。訂單編號：{orderInfo.FirstOrderNo}，訂購人：{userInfo.UserName ?? userInfo.Nickname}，個人代碼：{userInfo.MilitaryNumber}，手機號碼：{userInfo.PhoneNumber ?? "(無)"}，" +
                      $"退貨單編號：{orderInfo.OrderNo} ，退款金額：{partialRefundAmount}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤代碼：{linePayCheckStatusReturnCode}，錯誤訊息：{checkStatusCodeMsg}。",
                    UserId = orderInfo.CustomerId,
                    PhoneNumber = _notifyPhone,
                    IsRightNow = true,
                    CreatedOn = DateTime.Now
                };
                mslList.Add(msl);
                for (int i = 0; i < mailList.Count; i++)
                {
                    MessageSendLog mslFail = new MessageSendLog();
                    mslFail.IsPush = false;
                    mslFail.IsSms = false;
                    mslFail.IsEmail = true;
                    mslFail.IsHtml = true;
                    mslFail.Title = $"訂單編號[{orderInfo.FirstOrderNo}],退貨單編號[{orderInfo.OrderNo}],LINE Pay 部分退款 失敗";
                    mslFail.Content = $"<div>【銷售資訊】<br> 訂單編號：{orderInfo.FirstOrderNo}<br>訂購人(暱稱/姓名)：{userInfo.UserName ?? userInfo.Nickname}<br>個人代碼：{userInfo.MilitaryNumber} <br>手機號碼：{userInfo.PhoneNumber ?? "(無)"}<br>" +
                                 $"Email：{userInfo.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：LINE Pay<br>" +
                                 $"【退貨資訊】<br>退貨單編號：{orderInfo.OrderNo} <br>退還點數：{orderInfo.TotalMilitaryPoints}<br>退款金額：{partialRefundAmount}<br>退款方式：LINE Pay<br>" +
                                 $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤代碼：{linePayCheckStatusReturnCode}<br>錯誤訊息：{checkStatusCodeMsg}。</div>";
                    mslFail.UserId = orderInfo.CustomerId;
                    mslFail.Email = mailList[i];
                    mslFail.IsRightNow = true;
                    mslFail.CreatedOn = DateTime.Now;
                    mslList.Add(mslFail);
                }


                _messageSendLogRepository.AddRange(mslList);
                await _messageSendLogRepository.SaveChangesAsync();

                _logger.LogInformation($"取消訂單前先檢查LinePay訂單狀態，得到付款成功以外的狀態，所以導致無法退款。 錯誤代碼:{linePayCheckStatusReturnCode}, 錯誤訊息:{checkStatusCodeMsg}, jsonResponse:{jsonResponse}");

                return Result.Fail<string>($"請求 Line Pay Check API 檢查狀態後不可退款。錯誤代碼:{linePayCheckStatusReturnCode}, 錯誤訊息:{checkStatusCodeMsg}");
            }

            _logger.LogInformation($"請求 Line Pay Check API 失敗 Http StatusCode:{response.StatusCode}");

            return Result.Fail<string>("請求 Line Pay Check API 失敗");
        }
    }
}
