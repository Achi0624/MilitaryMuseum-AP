using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Orders.Services
{
    public class ICashPayService : IICashPayService
    {
        private const int WebsiteOrder = 1;

        private readonly ILogger _logger;
       
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IEcSaleOrderPaymentService _ecSaleOrderPaymentService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<PaymentAdjustmentRecord> _paymentAdjustmentRecordRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IRepository<OrderICashPay> _iCashPayRepository;
        private readonly IRepository<OrderICashPayRefund> _iCashPayRefundRepository;

        private readonly string _websiteScheme;
        private readonly string _appScheme;
        private readonly string _websiteDomain;
        private readonly string _merchantID;
        private readonly string _storeID;
        private readonly string _aesKeyID;
        private readonly string _aesKey;
        private readonly string _aesIV;
        private readonly string _clientPrivateKey;
        private readonly string _iCashServerPublicKey;
        private readonly string _iCashPayServerUrl;
        private readonly string _iCashAppUrl;
        private readonly string _iCashWebUrl;
        private readonly string _notifyEmailF;
        private readonly string _notifyPhone;

        private const string ICPO_001_CREATE_TRADE = "/CreateTradeICPO";
        private const string ICPO_004_REFUND = "/RefundICPO";
        private const string ICPO_005_QUERY_TRADE = "/QueryTradeICPO";

        public ICashPayService(IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IRepository<Order> orderRepository,
            IRepository<OrderProductDetail> orderProductDetailRepository,
            IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository,
            IEcSaleOrderPaymentService ecSaleOrderPaymentService,
            IHttpClientFactory httpClientFactory,
            IRepository<User> userRepository,
            IRepository<MessageSendLog> messageSendLogRepository,
            IRepository<PaymentAdjustmentRecord> paymentAdjustmentRecordRepository,
            IRepository<SendMessageConfig> sendMessageConfigRepository,
            IRepository<OrderICashPay> iCashPayRepository,
            IRepository<OrderICashPayRefund> iCashPayRefundRepository
        )
        {
            _logger = loggerFactory.CreateLogger<LinePayService>();
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _ecSaleOrderPaymentService = ecSaleOrderPaymentService;
            _httpClientFactory = httpClientFactory;
            _userRepository = userRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _paymentAdjustmentRecordRepository = paymentAdjustmentRecordRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _iCashPayRepository = iCashPayRepository;
            _iCashPayRefundRepository = iCashPayRefundRepository;

            _websiteScheme = configuration["config:WebsiteScheme"];
            _appScheme = configuration["config:AppScheme"];
            _websiteDomain = configuration["config:WebsiteDomain"];
            _merchantID = configuration["Payment:iCashPay:MerchantID"];
            _storeID = configuration["Payment:iCashPay:StoreID"];
            _aesKeyID = configuration["Payment:iCashPay:AesKeyID"];
            _aesKey = configuration["Payment:iCashPay:AesKey"];
            _aesIV = configuration["Payment:iCashPay:AesIV"];
            _clientPrivateKey = configuration["Payment:iCashPay:ClientPrivateKey"];
            _iCashServerPublicKey = configuration["Payment:iCashPay:iCashServerPublicKey"];
            _iCashPayServerUrl = configuration["Payment:iCashPay:ServerUrl"];
            _iCashAppUrl = configuration["Payment:iCashPay:iCashAppUrl"];
            _iCashWebUrl = configuration["Payment:iCashPay:iCashWebUrl"];
            _notifyEmailF = configuration["config:WHNotifyEmailF"];
            _notifyPhone = configuration["config:WHNotifyPhone"];
        }

        /// <summary>
        /// 產生交易加密資訊
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public string EncryptOrderInfo(ICashPayGetTokenForm form)
        {
            var requestBody = JsonConvert.SerializeObject(form, Formatting.None);
            return EncryptionTool.EncryptWithAes256CBC(_aesIV, _aesKey, requestBody);
        }

        /// <summary>
        /// 解密交易資訊
        /// </summary>
        /// <param name="encryptText"></param>
        /// <returns></returns>
        public ICashPayGetTokenForm DecryptOrderInfo(string encryptText)
        {
            var decryptStr = EncryptionTool.DecryptWithAes256CBC(_aesIV, _aesKey, encryptText);
            return JsonConvert.DeserializeObject<ICashPayGetTokenForm>(decryptStr);
        }

        /// <summary>
        /// 建立iCashPay訂單
        /// </summary>
        /// <param name="order"></param>
        /// <param name="detailList"></param>
        /// <param name="user"></param>
        /// <param name="verifyDevice"></param>
        /// <returns></returns>
        public async Task<Result<(string appUrl, string webUrl)>> CreateOrder(Order order, List<OrderProductDetail> detailList, User user, string verifyDevice)
        {
            string execDesc = "建立iCashPay訂單";
            _logger.LogInformation($"{execDesc}開始，訂單編號:{(order != null ? order.OrderNo : "訂單為null")}");

            if (order != null && user != null && order.CustomerId == user.Id &&
                order.OrderSource.HasValue && order.OrderSource.Value == WebsiteOrder &&        // EC訂單 (OrderScore = 1)
                order.TransactionType == (int)OrderTransactionType.Sale &&                      // 銷售訂單 (TransactionType = 1)
                order.PaymentMethod == (int)OrderPaymentMethod.iCashPay &&                      // iCashPay付款 (order.PaymentMethod = 4)
                (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed) &&        // 未付款、付款失敗
                ((order.OrderType != (int)OrderType.Measure && order.OrderType != (int)OrderType.NonMilitaryMeasure) ||     // 非量身訂單 (OrderType != 2 && OrderType != 5)直接允許
                    (order.IsCurrentSize.HasValue && order.IsCurrentSize.Value) ||              // 量身訂單 (OrderType = 2 || OrderType = 5)，需判斷是使用當前身形資訊 (IsCurrentSize = 1)
                    (order.IsMeasured.HasValue && order.IsMeasured.Value
                        && order.MeasurementsDataConfirmStatus.HasValue && order.MeasurementsDataConfirmStatus.Value == 2)     //或已確認尺寸(IsMeasured = 1 & MeasurementsDataConfirmStatus = 2)
                ))
            {
                var tradeCount = 0;
                var orderICashPayInfo = _iCashPayRepository.Query().Where(x => x.OrderId == order.Id).OrderByDescending(x => x.TradeCount).FirstOrDefault();
                if (orderICashPayInfo != null)
                {
                    tradeCount = orderICashPayInfo.TradeCount;
                }
                tradeCount++;
                var merchantTradeNo = $"{order.OrderNo}{tradeCount:00}";        // 特店業者交易序號
                var baseUrl = $"{_websiteScheme}{_websiteDomain}";
                var callbackURL = $"{baseUrl}{SimplConstants.PAY_CALLBACK_URL}";  // web url

                // 依據裝置給予不同的link路徑
                var deviceName = new string[] { "ios", "android" };
                var isApp = deviceName.Any(x => x.Equals(verifyDevice, StringComparison.OrdinalIgnoreCase));
                var redirectURL = $"{baseUrl}{(isApp ? $"{SimplConstants.APP_REDIRCT_URL}{order.OrderNo}" : $"{SimplConstants.WEB_REDIRCT_URL}{order.OrderNo}")}";

                var iCashCreateOrderForm = new ICashCreateOrderForm
                {
                    PlatformID = _merchantID,
                    MerchantID = _merchantID,
                    MerchantTradeNo = merchantTradeNo,
                    StoreID = _storeID,
                    StoreName = SimplConstants.STORE_NAME,
                    MerchantTradeDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
                    TotalAmount = ((long) order.InvoiceAmount).ToString("0.00").Replace(".", ""),
                    ItemAmt = ((long) order.InvoiceAmount).ToString("0.00").Replace(".", ""),
                    UtilityAmt = "0",
                    ItemNonRedeemAmt = "0",
                    UtilityNonRedeemAmt = "0",
                    NonPointAmt = "0",
                    TradeMode = isApp ? "1" : "2",
                    CallbackURL = callbackURL,
                    RedirectURL = redirectURL
                };
                var requestJson = JsonConvert.SerializeObject(iCashCreateOrderForm, Formatting.None);
                _logger.LogInformation($"{execDesc}確認點，iCashPay request:{requestJson}");

                // 發送 POST 請求
                var response = await CallICashPayApiAsync(HttpMethod.Post, ICPO_001_CREATE_TRADE, requestJson);
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"{execDesc} API 請求成功，iCashPay response:{response}");
                    var responseJson = await response.Content.ReadAsStringAsync();
                    OrderICashPay orderICashPay = new OrderICashPay()
                    {
                        OrderId = order.Id,
                        OrderNo = order.OrderNo,
                        TradeCount = tradeCount,
                        MerchantTradeNo = merchantTradeNo,
                        CreateOrderRequestJson = requestJson,
                        CreateOrderResponseJson = responseJson,
                        CreatedOn = DateTime.Now,
                        LatestUpdatedOn = DateTime.Now
                    };

                    var iCashApiResponse = JsonConvert.DeserializeObject<ICashApiResponseModel>(responseJson);
                    var resEncData = iCashApiResponse.EncData;
                    var decryptResponse = EncryptionTool.DecryptWithAes256CBC(_aesIV, _aesKey, resEncData);
                    _logger.LogInformation($"{execDesc}確認點，decrypt response:{decryptResponse}");
                    // 確認回傳代碼是否成功，0001表示成功 => ECICashStatus = 1；其餘失敗 => ECICashStatus = 2
                    orderICashPay.ECICashStatus = iCashApiResponse.RtnCode == 1 ? 1 : 2;

                    // 解密後寫回CreateOrderResponseJson欄位
                    ICashApiResponseModel createOrderResponseModel = new ICashApiResponseModel()
                    {
                        RtnCode = iCashApiResponse.RtnCode,
                        RtnMsg = iCashApiResponse.RtnMsg,
                        EncData = decryptResponse
                    };
                    orderICashPay.CreateOrderResponseJson = JsonConvert.SerializeObject(createOrderResponseModel);

                    _iCashPayRepository.Add(orderICashPay);
                    await _iCashPayRepository.SaveChangesAsync();

                    if (iCashApiResponse.RtnCode == 1)
                    {
                        var createOrderResultModel = JsonConvert.DeserializeObject<ICashCreateOrderResponseEncDataModel>(decryptResponse);
                        _logger.LogInformation($"{execDesc}成功，TradeToken:{createOrderResultModel.TradeToken}");
                        var redirectAppUrl = $"{_iCashAppUrl}{createOrderResultModel.TradeToken}";
                        var redirectWebUrl = $"{_iCashWebUrl}{createOrderResultModel.TradeToken}";
                        return Result.Ok((redirectAppUrl, redirectWebUrl));
                    }
                    else
                    {
                        _logger.LogWarning($"{execDesc}失敗，iCashPay錯誤代碼:{iCashApiResponse.RtnCode}");
                        return Result.Fail<(string appURL, string webURL)>($"{execDesc}失敗，iCashPay錯誤代碼:{iCashApiResponse.RtnCode}");
                    }
                }
                else
                {
                    _logger.LogWarning($"{execDesc}失敗，呼叫iCash API失敗，StatusCode:{response.StatusCode}");
                    return Result.Fail<(string appURL, string webURL)>($"{execDesc}失敗，呼叫iCash API失敗");
                }
            }
            else
            {
                _logger.LogWarning($"{execDesc}失敗，建立訂單參數有誤");
                return Result.Fail<(string appURL, string webURL)>($"{execDesc}失敗，建立訂單參數有誤");
            }
        }

        /// <summary>
        /// 處理iCashPay回傳付款結果
        /// </summary>
        /// <param name="iCashSign"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<Result<ICashApiPayResponseModel>> RecivePayResult(bool verifySign, string iCashSign, ICashApiPayResultRequestModel form)
        {
            string execDesc = "處理iCashPay回傳付款結果";
            _logger.LogInformation($"{execDesc}開始");
            var handleResult = new ICashApiPayResponseModel();

            using var transactionOrder = _orderRepository.BeginTransaction();
            try {
                if (!verifySign || (verifySign && EncryptionTool.VerifySignWithSHA256RSA(_iCashServerPublicKey, iCashSign, form.EncData)))
                {
                    var resultCode = (int)form.TradeResultCode;
                    _logger.LogInformation($"{execDesc}確認點，TradeResultCode:{resultCode}，TradeResultMsg:{form.TradeResultMsg}");

                    var decryptResponse = EncryptionTool.DecryptWithAes256CBC(_aesIV, _aesKey, form.EncData);
                    _logger.LogInformation($"{execDesc}確認點，decrypt response:{decryptResponse}");

                    var payResultModel = JsonConvert.DeserializeObject<ICashApiPayResultRequestModelEncDataModel>(decryptResponse);
                    var orderICashPayInfo = await _iCashPayRepository.Query().Where(x => x.MerchantTradeNo == payResultModel.MerchantTradeNo).FirstOrDefaultAsync();
                    if (orderICashPayInfo != null)
                    {
                        ICashApiPayResultRequestModel payResultRequestModel = new ICashApiPayResultRequestModel()
                        {
                            TradeResultCode = form.TradeResultCode,
                            TradeResultMsg = form.TradeResultMsg,
                            EncData = decryptResponse
                        };
                        orderICashPayInfo.ICashResultRequestJson = JsonConvert.SerializeObject(payResultRequestModel);

                        var orderInfo = await _orderRepository.Query().Where(x => x.Id == orderICashPayInfo.OrderId && x.OrderNo == orderICashPayInfo.OrderNo).FirstOrDefaultAsync();
                        if (orderInfo != null)
                        {
                            var user = _userRepository.Query().Where(x => x.Id == orderInfo.CustomerId).FirstOrDefault();
                            if (resultCode == SimplConstants.TRADE_STATUS_NON_PAY)
                            {
                                // 使用者未付款，更新iCashPay訂單，訂單保持不變
                                _logger.LogInformation($"{execDesc}確認點，回傳代碼:{resultCode}，訊息:{form.TradeResultMsg}");
                            }
                            else if (resultCode == SimplConstants.TRADE_STATUS_TRADE_SUCCESS)
                            {
                                // API回覆付款成功，判斷訂單狀態是否為等待付款(101, 102)
                                // true: 更新iCashPay訂單紀錄，並更新原本訂單相關狀態
                                // false: 因已付款完成，暫不動作（TODO:可能需要修正）
                                if (orderInfo.OrderStatus == (int)OrderStatusSale.PendingPayment || orderInfo.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                                {
                                    orderICashPayInfo.ECICashStatus = 3;
                                    orderICashPayInfo.TransactionId = payResultModel.TransactionID;
                                    _logger.LogInformation($"{execDesc}確認點，orderICashPayInfo{JsonConvert.SerializeObject(orderICashPayInfo, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                    // iCashPay 付款成功，改訂單狀態
                                    orderInfo.OrderStatus = (int)OrderStatusSale.PaymentReceived;
                                    orderInfo.PaymentTime = DateTime.Now;
                                    orderInfo.LatestUpdatedOn = DateTimeOffset.Now;
                                    _logger.LogInformation($"{execDesc}確認點，orderInfo{JsonConvert.SerializeObject(orderICashPayInfo, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                    await _orderRepository.SaveChangesAsync();

                                    // iCashPay 付款成功，改訂單明細狀態
                                    var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderInfo.Id).ToList();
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
                                        PaymentMethod = (int)OrderPaymentMethod.iCashPay,
                                    };

                                    _paymentAdjustmentRecordRepository.Add(paymentAdjustmentRecord);
                                    await _paymentAdjustmentRecordRepository.SaveChangesAsync();
                                }
                            }
                            else if (resultCode == SimplConstants.TRADE_STATUS_FULL_REFUND || resultCode == SimplConstants.TRADE_STATUS_PARTIAL_REFUND)
                            {
                                // 退款(2: 全額退款；3: 部分退款)
                                // TODO
                            }
                            else
                            {
                                // 交易失敗
                                orderICashPayInfo.ECICashStatus = 4;
                                _logger.LogError($"{execDesc}失敗，代碼:{resultCode}，訊息:{form.TradeResultMsg}");

                                // LinePay 付款失敗，改我方訂單狀態
                                var orderStatus = (int)OrderStatusSale.PaymentFailed;
                                orderInfo.OrderStatus = orderStatus;
                                orderInfo.LatestUpdatedOn = DateTimeOffset.Now;
                                _orderRepository.SaveChanges();

                                // LinePay 付款失敗，改我方訂單明細狀態
                                var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderInfo.Id).ToList();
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
                            }

                            handleResult = new ICashApiPayResponseModel()           // 產生回應物件，供Controller回覆iCashPay API
                            {
                                RtnCode = 1,
                                RtnMsg = $"{execDesc}成功",
                                Timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                            };
                            orderICashPayInfo.ICashResultResponseJson = JsonConvert.SerializeObject(handleResult);
                            orderICashPayInfo.LatestUpdatedOn = DateTime.Now;

                            await _iCashPayRepository.SaveChangesAsync();
                            transactionOrder.Commit();
                            _logger.LogInformation($"{execDesc}結束");
                        }
                        else
                        {
                            handleResult = new ICashApiPayResponseModel()           // 產生回應物件，供Controller回覆iCashPay API
                            {
                                RtnCode = 7,
                                RtnMsg = "查無相關訂單紀錄",
                                Timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                            };

                            orderICashPayInfo.ECICashStatus = 2;
                            orderICashPayInfo.ICashResultResponseJson = JsonConvert.SerializeObject(handleResult);
                            orderICashPayInfo.LatestUpdatedOn = DateTime.Now;
                            await _iCashPayRepository.SaveChangesAsync();
                            transactionOrder.Commit();
                            _logger.LogInformation($"{execDesc}結束，查無相關訂單(Order)紀錄。");
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"{execDesc}失敗，以特店交易序號(MerchantTradeNo)查無iCashPay訂單建立紀錄。");
                        handleResult = new ICashApiPayResponseModel()           // 產生回應物件，供Controller回覆iCashPay API
                        {
                            RtnCode = 6,
                            RtnMsg = "以特店交易序號查無iCashPay訂單建立紀錄",
                            Timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                        };
                    }
                }
                else
                {
                    _logger.LogError($"{execDesc}失敗，驗證簽章失敗，請確認金鑰是否正確。");
                    handleResult = new ICashApiPayResponseModel()           // 產生回應物件，供Controller回覆iCashPay API
                    {
                        RtnCode = 5,
                        RtnMsg = "驗證簽章失敗，請確認金鑰是否正確",
                        Timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                    };
                }
                return Result.Ok(handleResult);
            }
            catch (Exception ex)
            {
                transactionOrder.Rollback();
                _logger.LogError(ex, $"{execDesc}失敗，發生錯誤");
                handleResult = new ICashApiPayResponseModel()           // 產生回應物件，供Controller回覆iCashPay API
                {
                    RtnCode = 4,
                    RtnMsg = $"{execDesc}失敗，發生錯誤",
                    Timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                };
                return Result.Ok(handleResult);
            }
        }

        /// <summary>
        /// 查詢iCashPay訂單交易結果
        /// </summary>
        /// <param name="orderICashPay"></param>
        /// <returns></returns>
        public async Task<Result<(int code, string msg)>> VerifyPayResult(OrderICashPay orderICashPay)
        {
            string execDesc = "查詢iCashPay交易結果";
            _logger.LogInformation($"{execDesc}開始，iCashPay訂單:{JsonConvert.SerializeObject(orderICashPay, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            if (orderICashPay == null || string.IsNullOrEmpty(orderICashPay.MerchantTradeNo))
            {
                _logger.LogInformation($"{execDesc}失敗，iCashPay訂單不應為null或交易序號不應為無效(NullOrEmpty)");
                return Result.Fail<(int, string)>($"{execDesc}失敗，iCashPay訂單不應為null或交易序號不應為無效(NullOrEmpty)");
            }

            ICashQueryOrderForm form = new ICashQueryOrderForm()
            {
                PlatformID = _merchantID,
                MerchantID = _merchantID,
                MerchantTradeNo = orderICashPay.MerchantTradeNo
            };
            var requestJson = JsonConvert.SerializeObject(form, Formatting.None);
            _logger.LogInformation($"{execDesc}確認點，iCashPay request:{requestJson}");

            // 發送 POST 請求
            var response = await CallICashPayApiAsync(HttpMethod.Post, ICPO_005_QUERY_TRADE, requestJson);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"{execDesc} API 請求成功，iCashPay response:{response}");
                var responseJson = await response.Content.ReadAsStringAsync();
                var iCashApiResponse = JsonConvert.DeserializeObject<ICashApiResponseModel>(responseJson);
                var resEncData = iCashApiResponse.EncData;
                var decryptResponse = EncryptionTool.DecryptWithAes256CBC(_aesIV, _aesKey, resEncData);
                _logger.LogInformation($"{execDesc}確認點，decrypt response:{decryptResponse}");

                // 解密後寫回CheckOrderStatusResponseJson欄位
                ICashApiResponseModel responseModel = new ICashApiResponseModel()
                {
                    RtnCode = iCashApiResponse.RtnCode,
                    RtnMsg = iCashApiResponse.RtnMsg,
                    EncData = decryptResponse
                };
                orderICashPay.CheckOrderStatusResponseJson = JsonConvert.SerializeObject(responseModel);
                await _iCashPayRepository.SaveChangesAsync();

                if (iCashApiResponse.RtnCode == 1)
                {
                    var queryOrderResultModel = JsonConvert.DeserializeObject<ICashQuertOrderResponseEncDataModel>(decryptResponse);
                    _logger.LogInformation($"{execDesc}成功，queryOrderResultModel:{JsonConvert.SerializeObject(queryOrderResultModel, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    if (queryOrderResultModel.TradeStatus == SimplConstants.TRADE_STATUS_NON_PAY)
                    {
                        _logger.LogInformation($"{execDesc}結束：未付款，交易時間:{queryOrderResultModel.PaymentDate}");
                        return Result.Ok((0, $"訂單未付款，交易時間:{queryOrderResultModel.PaymentDate}"));
                    }
                    else if (queryOrderResultModel.TradeStatus == SimplConstants.TRADE_STATUS_TRADE_SUCCESS)
                    {
                        _logger.LogInformation($"{execDesc}結束：交易成功，交易時間:{queryOrderResultModel.PaymentDate}");
                        return Result.Ok((1, $"訂單交易成功，付款時間:{queryOrderResultModel.PaymentDate}"));
                    }
                    else if (queryOrderResultModel.TradeStatus == SimplConstants.TRADE_STATUS_FULL_REFUND || queryOrderResultModel.TradeStatus == SimplConstants.TRADE_STATUS_PARTIAL_REFUND)
                    {
                        _logger.LogInformation($"{execDesc}結束：{(queryOrderResultModel.TradeStatus == SimplConstants.TRADE_STATUS_FULL_REFUND ? "全額" : "部分" )}退款成功，交易時間:{queryOrderResultModel.PaymentDate}");
                        return Result.Ok(((int) queryOrderResultModel.TradeStatus, $"訂單{(queryOrderResultModel.TradeStatus >= SimplConstants.TRADE_STATUS_FULL_REFUND ? "全額" : "部分")}退款成功，交易時間:{queryOrderResultModel.PaymentDate}"));
                    }
                    else
                    {
                        _logger.LogWarning($"{execDesc}結束：交易失敗，回傳交易狀態:{queryOrderResultModel.TradeStatus}");
                        return Result.Ok(((int) queryOrderResultModel.TradeStatus, $"交易失敗，回傳交易狀態:{queryOrderResultModel.TradeStatus}"));
                    }
                }
                else
                {
                    _logger.LogWarning($"{execDesc}失敗，iCashPay錯誤代碼:{iCashApiResponse.RtnCode}");
                    return Result.Fail<(int, string)>($"{execDesc}失敗，iCashPay錯誤代碼:{iCashApiResponse.RtnCode}");
                }
            }
            else
            {
                _logger.LogWarning($"{execDesc}失敗，呼叫iCash API失敗，StatusCode:{response.StatusCode}");
                return Result.Fail<(int, string)>($"{execDesc}失敗，呼叫iCash API失敗，StatusCode:{response.StatusCode}");
            }
        }

        /// <summary>
        /// 執行iCashPay退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundAmount"></param>
        /// <returns></returns>
        public async Task<Result<string>> RefundAsync(Order order, decimal refundAmount)
        {
            string execDesc = "執行iCashPay退款";
            _logger.LogInformation($"{execDesc}開始，訂單編號:{order.OrderNo}，退款金額:{refundAmount}");
            long orderId = order.Id;
            string partialRefunfOrderNo = order.OrderNo;
            Order oriOrder = order;
            if (order.TransactionType != (int) OrderTransactionType.Sale)
            {
                _logger.LogInformation($"{execDesc}確認點，傳入的訂單編號不是原始訂單，需找到原始訂單");
                oriOrder = _orderRepository.Query().Where(x => x.OrderNo.Equals(order.FirstOrderNo)).FirstOrDefault();
                if (oriOrder != null)
                {
                    _logger.LogInformation($"{execDesc}確認點，原始訂單編號:{order.OrderNo}");
                    orderId = oriOrder.Id;
                    partialRefunfOrderNo = oriOrder.OrderNo;
                }
            }
            
            List<string> mailList = _notifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            
            var userInfo = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();       // 查詢使用者資訊
            var iCashPayInfo = await _iCashPayRepository.Query().Where(x => x.OrderId == orderId && x.OrderNo == partialRefunfOrderNo).OrderBy(e => e.TradeCount).LastOrDefaultAsync();        // 查出原始訂單的iCashPay訂單

            if (iCashPayInfo == null)
            {
                return Result.Fail<string>("無iCashPay訂單資訊");
            }

            // 查詢訂單交易結果
            var verifyResult = await VerifyPayResult(iCashPayInfo);
            if (verifyResult.Success)
            {
                if (verifyResult.Value.code == SimplConstants.TRADE_STATUS_NON_PAY)                 // 原訂單尚未付款，無法退款
                {
                    _logger.LogWarning($"{execDesc}失敗，查詢iCashPay交易結果:{verifyResult.Error}");
                    return Result.Fail<string>($"{execDesc}失敗，查詢iCashPay交易結果:{verifyResult.Value.msg}");
                }
                else if (verifyResult.Value.code >= SimplConstants.TRADE_STATUS_TRADE_FAIL)         // 原訂單交易失敗，無法退款
                {
                    _logger.LogWarning($"{execDesc}失敗，查詢iCashPay交易結果:{verifyResult.Error}");
                    return Result.Fail<string>($"{execDesc}失敗，查詢iCashPay交易結果:{verifyResult.Value.msg}");
                }
                else
                {
                    var now = DateTime.Now;
                    var tradeCount = 0;
                    var iCashPayRefund = _iCashPayRefundRepository.Query().Where(x => x.OrderId == order.Id).OrderByDescending(x => x.TradeCount).FirstOrDefault();
                    if (iCashPayRefund != null)
                    {
                        tradeCount = iCashPayRefund.TradeCount;
                    }
                    tradeCount++;
                    var merchantTradeNo = $"{iCashPayInfo.MerchantTradeNo}-{tradeCount:00}";        // 特店業者交易序號

                    ICashRefundForm refundForm = new ICashRefundForm()
                    {
                        PlatformID = _merchantID,
                        MerchantID = _merchantID,
                        OMerchantTradeNo = iCashPayInfo.MerchantTradeNo,
                        TransactionID = iCashPayInfo.TransactionId,
                        StoreID = _storeID,
                        StoreName = SimplConstants.STORE_NAME,
                        MerchantTradeNo = merchantTradeNo,
                        RefundTotalAmount = refundAmount.ToString("0.00").Replace(".", ""),
                        RefundItemAmt = refundAmount.ToString("0.00").Replace(".", ""),
                        RefundUtilityAmt = "0",
                        MerchantTradeDate = now.ToString("yyyy/MM/dd HH:mm:ss"),
                    };

                    var requestJson = JsonConvert.SerializeObject(refundForm, Formatting.None);
                    _logger.LogInformation($"{execDesc}確認點，iCashPay request:{requestJson}");

                    var errMsg = "";

                    // 發送 POST 請求
                    var response = await CallICashPayApiAsync(HttpMethod.Post, ICPO_004_REFUND, requestJson);
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation($"{execDesc} API 請求成功，iCashPay response:{response}");
                        var responseJson = await response.Content.ReadAsStringAsync();
                        OrderICashPayRefund orderICashPayRefund = new OrderICashPayRefund()
                        {
                            OrderId = order.Id,
                            OrderNo = order.OrderNo,
                            OMerchantTradeNo = refundForm.OMerchantTradeNo,
                            OTransactionId = refundForm.TransactionID,
                            TradeCount = tradeCount,
                            MerchantTradeNo = refundForm.MerchantTradeNo,
                            RefundOrderRequestJson = requestJson,
                            RefundOrderResponseJson = responseJson,
                            CreatedOn = DateTime.Now,
                            LatestUpdatedOn = DateTime.Now
                        };

                        var iCashApiResponse = JsonConvert.DeserializeObject<ICashApiResponseModel>(responseJson);
                        var resEncData = iCashApiResponse.EncData;
                        var decryptResponse = EncryptionTool.DecryptWithAes256CBC(_aesIV, _aesKey, resEncData);
                        _logger.LogInformation($"{execDesc}確認點，decrypt response:{decryptResponse}");
                        // 確認回傳代碼是否成功，0001表示成功 => ECICashStatus = 5；其餘失敗 => ECICashStatus = 6
                        orderICashPayRefund.ECICashStatus = iCashApiResponse.RtnCode == 1 ? 5 : 6;

                        // 解密後寫回CreateOrderResponseJson欄位
                        ICashApiResponseModel createOrderResponseModel = new ICashApiResponseModel()
                        {
                            RtnCode = iCashApiResponse.RtnCode,
                            RtnMsg = iCashApiResponse.RtnMsg,
                            EncData = decryptResponse
                        };
                        orderICashPayRefund.RefundOrderResponseJson = JsonConvert.SerializeObject(createOrderResponseModel);

                        if (iCashApiResponse.RtnCode == 1)
                        {
                            _logger.LogWarning($"{execDesc}成功");
                            var refundResultModel = JsonConvert.DeserializeObject<ICashRefundResponseEncDataModel>(decryptResponse);
                            orderICashPayRefund.TransactionId = refundResultModel.TransactionID;
                            _logger.LogInformation($"{execDesc}確認點，orderICashPayRefund:{JsonConvert.SerializeObject(orderICashPayRefund, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            _iCashPayRefundRepository.Add(orderICashPayRefund);
                            await _iCashPayRefundRepository.SaveChangesAsync();

                            var orderNo = order.TransactionType == (int)OrderTransactionType.Sale ? order.OrderNo : order.OriginalEcOrderNo;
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
                                UserId = order.CustomerId,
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
                                UserId = order.CustomerId,
                                AdjustmentTime = DateTime.Now,
                                OrderSource = 1,
                                IsAdd = true,
                                AdjustmentMemo = null,
                                OrderNo = orderNo,
                                AdjustmentPayment = (int) refundAmount,
                                LatestUpdatedById = null,
                                LatestUpdatedOn = null,
                                PaymentMethod = (int)OrderPaymentMethod.iCashPay,
                            };

                            _paymentAdjustmentRecordRepository.Add(paymentAdjustmentRecord);
                            await _paymentAdjustmentRecordRepository.SaveChangesAsync();

                            _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                        }
                        else
                        {
                            _logger.LogWarning($"{execDesc}失敗，iCashPay錯誤代碼:{iCashApiResponse.RtnCode}");
                            _logger.LogInformation($"{execDesc}確認點，orderICashPayRefund:{JsonConvert.SerializeObject(orderICashPayRefund, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            _iCashPayRefundRepository.Add(orderICashPayRefund);
                            await _iCashPayRefundRepository.SaveChangesAsync();

                            errMsg = $"{execDesc}失敗，iCashPay錯誤代碼:{iCashApiResponse.RtnCode}";
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"{execDesc}失敗，呼叫iCash API失敗，StatusCode:{response.StatusCode}");
                        errMsg = $"{execDesc}失敗，呼叫iCash API失敗";
                    }

                    if (errMsg.Trim().Equals(""))
                    {
                        return Result.Ok($"{execDesc}結束");
                    }
                    else
                    {
                        var mslRefundFailed = new MessageSendLog()
                        {
                            IsPush = false,
                            IsSms = true,
                            IsEmail = false,
                            Type = 3,
                            Content = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}]部分退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{userInfo.UserName ?? userInfo.Nickname}，個人代碼：{userInfo.MilitaryNumber}，手機號碼：{userInfo.PhoneNumber ?? "(無)"}，" +
                                                      $"退貨單編號：{order.OrderNo} ，退款金額：{refundAmount}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤訊息：{errMsg}。",
                            UserId = order.CustomerId,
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
                            mslFail.Title = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],iCashPay 部分退款 失敗";
                            mslFail.Content = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{userInfo.UserName ?? userInfo.Nickname}<br>個人代碼：{userInfo.MilitaryNumber} <br>手機號碼：{userInfo.PhoneNumber ?? "(無)"}<br>" +
                                         $"Email：{userInfo.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：iCashPay<br>" +
                                         $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{refundAmount}<br>退款方式：iCashPay<br>" +
                                         $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息：{errMsg}。</div>";
                            mslFail.UserId = order.CustomerId;
                            mslFail.Email = mailList[i];
                            mslFail.IsRightNow = true;
                            mslFail.CreatedOn = DateTime.Now;
                            mslList.Add(mslFail);
                        }


                        _messageSendLogRepository.AddRange(mslList);
                        await _messageSendLogRepository.SaveChangesAsync();

                        return Result.Fail<string>(errMsg);
                    }
                }
            }
            else
            {
                _logger.LogWarning($"{execDesc}失敗，無法取得iCashPay交易結果，錯誤訊息:{verifyResult.Error}");
                return Result.Fail<string>($"{execDesc}失敗，無法取得iCashPay交易結果，錯誤訊息:{verifyResult.Error}");
            }
        }

        #region 共用方法

        private async Task<HttpResponseMessage> CallICashPayApiAsync(HttpMethod httpMethod, string methodUrlPath, string requestBody)
        {
            var encData = EncryptionTool.EncryptWithAes256CBC(_aesIV, _aesKey, requestBody);
            var signature = EncryptionTool.SignWithSHA256RSA(_clientPrivateKey, encData);

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
            client.DefaultRequestHeaders.Add("X-iCP-EncKeyID", _aesKeyID);
            client.DefaultRequestHeaders.Add("X-iCP-Signature", signature);

            Dictionary<string, string> formDataDictionary = new Dictionary<string, string>()
            {
                { "EncData", encData}
            };


            var apiUrl = $"{_iCashPayServerUrl}{methodUrlPath}";
            if (httpMethod == HttpMethod.Post)
            {
                var response = await client.PostAsync(apiUrl, new FormUrlEncodedContent(formDataDictionary));
                return response;
            }
            else
            {
                var response = await client.GetAsync(apiUrl);
                return response;
            }
        }

        #endregion
    }
}
