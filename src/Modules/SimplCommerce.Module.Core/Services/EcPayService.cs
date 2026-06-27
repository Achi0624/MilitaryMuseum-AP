using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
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
using static SimplCommerce.Module.Core.Services.EcSaleOrderPaymentService;
using static SimplCommerce.Module.Core.Services.ExternalApiService;

namespace SimplCommerce.Module.Orders.Services
{
    public class EcPayService : AbstractEcPayService, IEcPayService
    {
        /// <summary>是否開啟自動關帳</summary>
        private readonly bool AutoCloseAccount = true;
        private readonly int AutoCloseTimeStartHour = 20;
        private readonly int AutoCloseTimeStartMinute = 0;
        private readonly int AutoCloseTimeEndHour = 20;
        private readonly int AutoCloseTimeEndMinute = 30;
        private readonly string AppScheme;
        private readonly string WebsiteDomain;
        private readonly string EcpaymentServerUrl;
        private readonly string CreditCheckCode;
        private readonly ILogger _logger;

        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IRepository<OrderEcpay> _orderEcpayRepository;
        private readonly IRepository<OrderInvoice> _orderInvoiceRepository;
        private readonly IRepository<EcpayCreditDoAction> _ecpayCreditDoActionRepository;
        private readonly IRepository<EcpayPartialRefundQueue> _ecpayPartialRefundQueueRepository;
        private readonly IRepository<PaymentAdjustmentRecord> _paymentAdjustmentRecordRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IEcSaleOrderPaymentService _ecSaleOrderPaymentService;
        private readonly ICheckEcOrderReturnService _checkEcOrderReturnService;


        private readonly Dictionary<string, EcpayTradeStatus> TradeStatusDict = new Dictionary<string, EcpayTradeStatus>() {
            { "Canceled", EcpayTradeStatus.Canceled },
            { "Unauthorized", EcpayTradeStatus.Unauthorized },
            { "Authorized", EcpayTradeStatus.Authorized },
            { "To be captured", EcpayTradeStatus.ToBeCaptured },
            { "Captured", EcpayTradeStatus.Captured },
            { "Operation canceled", EcpayTradeStatus.OperationCanceled },
            { "已取消", EcpayTradeStatus.Canceled },
            { "未授權", EcpayTradeStatus.Unauthorized },
            { "已授權", EcpayTradeStatus.Authorized },
            { "要關帳", EcpayTradeStatus.ToBeCaptured },
            { "已關帳", EcpayTradeStatus.Captured },
            { "操作取消", EcpayTradeStatus.OperationCanceled }
        };

        public EcPayService(IRepository<User> userRepository, IRepository<Order> orderRepository, IRepository<OrderProductDetail> orderProductDetailRepository, IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository,
            IRepository<OrderEcpay> orderEcpayRepository, IRepository<OrderInvoice> orderInvoiceRepository, IRepository<EcpayCreditDoAction> ecpayCreditDoActionRepository, IRepository<EcpayPartialRefundQueue> ecpayPartialRefundQueueRepository,
            IRepository<PaymentAdjustmentRecord> paymentAdjustmentRecordRepository, IRepository<MessageSendLog> messageSendLogRepository, IRepository<SendMessageConfig> sendMessageConfigRepository,
            IEcSaleOrderPaymentService ecSaleOrderPaymentService, IConfiguration configuration
            , ICheckEcOrderReturnService checkEcOrderReturnService 
            , ILoggerFactory loggerFactory)
        {
            AppScheme = configuration["config:AppScheme"];
            WebsiteDomain = configuration["config:WebsiteDomain"];
            RetuenServerUrl = configuration["config:WebsiteScheme"] + configuration["config:WebsiteDomain"];
            ServerUrl = configuration["Payment:EcPay:ServerUrl"];
            EcpaymentServerUrl = configuration["Payment:EcPay:paymentServerUrl"];
            CreditCheckCode = configuration["Payment:EcPay:CreditCheckCode"];
            MerchantID = configuration["Payment:EcPay:MerchantID"];
            HashKey = configuration["Payment:EcPay:HashKey"];
            HashIV = configuration["Payment:EcPay:HashIV"];
            NotifyEmail = configuration["config:WHNotifyEmail"];
            NotifyEmailF = configuration["config:WHNotifyEmailF"];
            NotifyPhone = configuration["config:WHNotifyPhone"];
            _logger = loggerFactory.CreateLogger<EcPayService>();

            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _orderEcpayRepository = orderEcpayRepository;
            _orderInvoiceRepository = orderInvoiceRepository;
            _ecpayCreditDoActionRepository = ecpayCreditDoActionRepository;
            _ecpayPartialRefundQueueRepository = ecpayPartialRefundQueueRepository;
            _paymentAdjustmentRecordRepository = paymentAdjustmentRecordRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _ecSaleOrderPaymentService = ecSaleOrderPaymentService;
            _checkEcOrderReturnService = checkEcOrderReturnService ;
        }

        #region 站內付2.0
        /// <summary>
        /// 取得付款Token
        /// </summary>
        /// <returns>
        /// Item1: MerchantTradeNo
        /// Item2: Token
        /// </returns>
        public async Task<Result<Tuple<string, string>>> GetTokenByTrade(Order order, List<OrderProductDetail> detailList, User user, bool isApp)
        {
            // 銷售訂單 (TransactionType = 1) TODO 退換貨待補
            // EC訂單(OrderSource = 1)，綠界付款(order.PaymentMethod = 1)
            // 未付款、付款失敗
            // 才執行
            // 量身訂單(OrderType = 2)，使用當前身形資訊(IsCurrentSize = 1)或已確認尺寸(IsMeasured = 1 & MeasurementsDataConfirmStatus = 2)
            if (order != null && detailList != null && user != null && order.OrderSource.HasValue && order.OrderSource.Value == 1 && order.CustomerId == user.Id
                && order.TransactionType == (int)OrderTransactionType.Sale && order.PaymentMethod == (int)OrderPaymentMethod.EcPay
                && (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                && (order.OrderType != (int)OrderType.Measure || (order.IsCurrentSize.HasValue && order.IsCurrentSize.Value) || (order.IsMeasured.HasValue && order.IsMeasured.Value && order.MeasurementsDataConfirmStatus.HasValue && order.MeasurementsDataConfirmStatus.Value == 2)))
            {
                // 產生MerchantTradeNo
                int tradeCount = 0;
                OrderEcpay e = _orderEcpayRepository.Query().Where(x => x.OrderId == order.Id).OrderByDescending(x => x.TradeCount).FirstOrDefault();
                if (e != null)
                {
                    tradeCount = e.TradeCount;
                }
                tradeCount++;
                string MerchantTradeNo = order.OrderNo + tradeCount.ToString("00");
                string TradeDesc = (ServerUrl.Contains("stage") ? "" : $"{SimplConstants.EC_SYSTEM_NAME}(線上交易):") + "訂單編號 " + order.OrderNo;
                string ItemName = String.Join('#', detailList.Where(o => o.DetailTotalPayment > 0).Select(o => o.ProductName).Distinct().ToList());
                if (order.ShippingFee > 0)
                {
                    if (!string.IsNullOrEmpty(ItemName))
                    {
                        ItemName += "#";
                    }
                    ItemName += "運費";
                }
                // ReturnURL只能用443
                string ReturnURL = "";
                if (RetuenServerUrl != null)
                {
                    string[] sArr = RetuenServerUrl.Split(':');
                    ReturnURL = sArr[0];
                    if (sArr.Length > 1)
                    {
                        ReturnURL += ":" + sArr[1];
                    }
                }
                ReturnURL += "/api/public/ecpay/result";
                string OrderResultURL = $"{RetuenServerUrl}/api/public/ecpay/payment/result" + (isApp ? "/app" : "");

                var data = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "RememberCard", 0 },
                    { "PaymentUIType", 2 },
                    { "ChoosePaymentList", "1" },
                    { "OrderInfo", new Dictionary<string, object>() {
                        { "MerchantTradeDate", order.CreatedOn.ToString("yyyy/MM/dd HH:mm:ss") },
                        { "MerchantTradeNo", MerchantTradeNo },
                        { "TotalAmount", (int) order.InvoiceAmount },
                        { "ReturnURL", ReturnURL },
                        { "TradeDesc", TradeDesc },
                        { "ItemName", ItemName }
                    }},
                    { "CardInfo", new Dictionary<string, string>() {
                        { "OrderResultURL", OrderResultURL }
                    }},
                    { "ConsumerInfo", new Dictionary<string, object>() {
                        { "MerchantMemberID", user.Id.ToString() },
                        { "Email", user.Email },
                        { "CountryCode", "158" }
                    }}
                };
                var formData = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    }},
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                };
                OrderEcpay ecpay = new OrderEcpay()
                {
                    MerchantTradeNo = MerchantTradeNo,
                    OrderId = order.Id,
                    TradeCount = tradeCount,
                    GetTokenRequestJson = JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    HashKey = HashKey,
                    HashIV = HashIV,
                    CreatedOn = DateTime.Now,
                    LatestUpdatedOn = DateTime.Now
                };
                _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, formData:{1}, data:{2}", order.OrderNo, ecpay.GetTokenRequestJson, JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }));
                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/Merchant/GetTokenbyTrade";
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    int res = 0;
                    string token = null;
                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            // 取得呼叫完成 API 後的回報內容
                            string strResult = await response.Content.ReadAsStringAsync();
                            ecpay.GetTokenResponseJson = strResult;
                            _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, strResult:{1}", order.OrderNo, strResult);
                            Dictionary<string, object> resp = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                            long? TransCode = null;
                            if (resp.ContainsKey("TransCode"))
                            {
                                TransCode = (long)resp["TransCode"];
                            }
                            if (TransCode.HasValue && TransCode.Value == 1)
                            {
                                string strRespData = resp["Data"] as string;
                                if (string.IsNullOrWhiteSpace(strRespData))
                                {
                                    _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, response no data", order.OrderNo);
                                }
                                else
                                {
                                    string decryptData = null;
                                    try
                                    {
                                        decryptData = DecryptData(strRespData);
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogInformation(ex, "OrderNo:{0} GetTokenbyTrade, decrypt data error.", order.OrderNo);
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, data is empty.", order.OrderNo);
                                        }
                                        else
                                        {
                                            Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                            long? RtnCode = null;
                                            if (respData.ContainsKey("RtnCode"))
                                            {
                                                RtnCode = (long)respData["RtnCode"];
                                            }
                                            if (RtnCode.HasValue && RtnCode.Value == 1)
                                            {
                                                if (respData.ContainsKey("Token"))
                                                {
                                                    res = 1;
                                                    token = respData["Token"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, RtnCode:{1}, no Token", order.OrderNo, respData["RtnCode"]);
                                                }
                                            }
                                            else
                                            {
                                                _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, RtnCode:{1}, RtnMsg:{2}", order.OrderNo, respData["RtnCode"], respData["RtnMsg"]);
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, TransCode:{1}, TransMsg:{2}", order.OrderNo, resp["TransCode"], resp["TransMsg"]);
                            }
                        }
                        else
                        {
                            _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, response code:{1}", order.OrderNo, response.StatusCode);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("OrderNo:{0} GetTokenbyTrade, response null", order.OrderNo);
                        res = -1;
                    }

                    _orderEcpayRepository.Add(ecpay);
                    _orderEcpayRepository.SaveChanges();
                    if (res == 1)
                    {
                        return Result.Ok(Tuple.Create(MerchantTradeNo, token));
                    }
                    else if (res == -1)
                    {
                        return Result.Fail<Tuple<string, string>>("未收到回應");
                    }
                    else
                    {
                        return Result.Fail<Tuple<string, string>>("請求失敗");
                    }
                }
            }
            else
            {
                return Result.Fail<Tuple<string, string>>("參數錯誤");
            }
        }

        public async Task<Result<string>> CreatePayment(string merchantTradeNo, string payToken)
        {
            if (!string.IsNullOrWhiteSpace(merchantTradeNo) && !string.IsNullOrWhiteSpace(payToken))
            {
                OrderEcpay ecpay = _orderEcpayRepository.Query().Where(x => x.MerchantTradeNo == merchantTradeNo).FirstOrDefault();
                if (ecpay == null)
                {
                    return Result.Fail<string>("參數錯誤");
                }
                var data = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "PayToken", payToken },
                    { "MerchantTradeNo", merchantTradeNo }
                };
                var formData = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    }},
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                };
                ecpay.CreatePaymentRequestJson = JsonConvert.SerializeObject(formData);
                ecpay.LatestUpdatedOn = DateTime.Now;
                _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, formData:{1}, data:{2}", merchantTradeNo, ecpay.CreatePaymentRequestJson, JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }));
                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/Merchant/CreatePayment";
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    int res = 0;
                    string ThreeDURL = null;
                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            string strResult = await response.Content.ReadAsStringAsync();
                            if (_logger.IsEnabled(LogLevel.Debug))
                            {
                                _logger.LogDebug("MerchantTradeNo:{0} CreatePayment, strResult:{1}", merchantTradeNo, strResult);
                            }
                            ecpay.CreatePaymentResponseJson = strResult;
                            // 取得呼叫完成 API 後的回報內容
                            Dictionary<string, object> resp = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                            long? TransCode = null;
                            if (resp.ContainsKey("TransCode"))
                            {
                                TransCode = (long)resp["TransCode"];
                            }
                            if (TransCode.HasValue && TransCode.Value == 1)
                            {
                                string strRespData = resp["Data"] as string;
                                if (string.IsNullOrWhiteSpace(strRespData))
                                {
                                    _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, response no data", merchantTradeNo);
                                }
                                else
                                {
                                    string decryptData = null;
                                    try
                                    {
                                        decryptData = DecryptData(strRespData);
                                    }
                                    catch (Exception e)
                                    {
                                        _logger.LogInformation(e, "MerchantTradeNo:{0} CreatePayment, decrypt data error.", merchantTradeNo);
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, data is empty.", merchantTradeNo);
                                        }
                                        else
                                        {
                                            Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                            long? RtnCode = null;
                                            if (respData.ContainsKey("RtnCode"))
                                            {
                                                RtnCode = (long)respData["RtnCode"];
                                            }
                                            if (RtnCode.HasValue && RtnCode.Value == 1)
                                            {
                                                if (respData.ContainsKey("ThreeDInfo"))
                                                {
                                                    JObject ThreeDInfo = (JObject)respData["ThreeDInfo"];
                                                    if (ThreeDInfo.ContainsKey("ThreeDURL"))
                                                    {
                                                        ThreeDURL = ThreeDInfo.GetValue("ThreeDURL").Value<string>();
                                                        _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, ThreeDURL:{1}", merchantTradeNo, ThreeDURL);
                                                        res = 1;
                                                    }
                                                    else
                                                    {
                                                        _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, ThreeDInfo do not contain ThreeDURL", merchantTradeNo);
                                                    }
                                                }
                                                else
                                                {
                                                    _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, do not contain ThreeDInfo", merchantTradeNo);
                                                }
                                            }
                                            else
                                            {
                                                _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, RtnCode:{1}, RtnMsg:{2}", merchantTradeNo, respData["RtnCode"], respData["RtnMsg"]);
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, TransCode:{1}, TransMsg:{2}", merchantTradeNo, resp["TransCode"], resp["TransMsg"]);
                            }
                        }
                        else
                        {
                            _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, response code:{1}", merchantTradeNo, response.StatusCode);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("MerchantTradeNo:{0} CreatePayment, response null", merchantTradeNo);
                        res = -1;
                    }
                    _orderEcpayRepository.SaveChanges();
                    if (res == 1)
                    {
                        return Result.Ok(ThreeDURL);
                    }
                    else if (res == -1)
                    {
                        return Result.Fail<string>("未收到回應");
                    }
                    else
                    {
                        return Result.Fail<string>("請求失敗");
                    }
                }
            }
            else
            {
                return Result.Fail<string>("參數錯誤");
            }
        }

        public async Task<Result<string>> PayResult(EcPayResultForm form)
        {
            if (form == null)
            {
                return Result.Fail<string>("參數錯誤");
            }
            if (!string.Equals(MerchantID, form.MerchantID))
            {
                return Result.Fail<string>("特店編號錯誤");
            }

            if (form.TransCode == 1)
            {
                string strData = form.Data;
                if (string.IsNullOrWhiteSpace(strData))
                {
                    return Result.Fail<string>("參數錯誤");
                }
                string decryptData = null;
                try
                {
                    decryptData = DecryptData(strData);
                }
                catch (Exception)
                {
                    decryptData = null;
                }
                if (string.IsNullOrWhiteSpace(decryptData))
                {
                    return Result.Fail<string>("參數錯誤");
                }

                Dictionary<string, object> data = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                long? SimulatePaid = null;
                if (data.ContainsKey("SimulatePaid"))
                {
                    SimulatePaid = (long)data["SimulatePaid"];
                }
                if (SimulatePaid.HasValue && SimulatePaid.Value == 1)
                {
                    return Result.Ok<string>("此為模擬付款");
                }

                if (data.ContainsKey("OrderInfo"))
                {
                    JObject OrderInfo = (JObject)data["OrderInfo"];
                    string MerchantTradeNo = OrderInfo.ContainsKey("MerchantTradeNo") ? OrderInfo.GetValue("MerchantTradeNo").Value<string>() : "";
                    OrderEcpay ecpay = _orderEcpayRepository.Query().Where(x => x.MerchantTradeNo == MerchantTradeNo).FirstOrDefault();
                    if (ecpay == null)
                    {
                        return Result.Fail<string>("無訂單資訊");
                    }
                    int res = 0;
                    Order order = _orderRepository.Query().Where(x => x.Id == ecpay.OrderId).FirstOrDefault();
                    if (order == null)
                    {
                        res = -1;
                    }
                    else
                    {
                        ecpay.ReturnJson = form.ToString();
                        if (ecpay.Status == 0)
                        {
                            User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                            ecpay.TradeNo = OrderInfo.ContainsKey("TradeNo") ? OrderInfo.GetValue("TradeNo").Value<string>() : "";
                            long? RtnCode = null;
                            if (data.ContainsKey("RtnCode"))
                            {
                                RtnCode = (long)data["RtnCode"];
                            }
                            if (RtnCode.HasValue && RtnCode.Value == 1)
                            {
                                res = 1;
                                ecpay.Status = 1;
                                // TODO 退/換貨付款
                                if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                                {
                                    order.OrderStatus = (int)OrderStatusSale.PaymentReceived;
                                    order.LatestUpdatedOn = DateTimeOffset.Now;

                                    // 訂單明細狀態變更
                                    List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                                    foreach (OrderProductDetail detail in detailList)
                                    {
                                        detail.LogisticsStatusCode = order.OrderStatus;
                                    }

                                    // 物流
                                    var orderLogisticsDetail = new OrderLogisticsDetail
                                    {
                                        OrderId = order.Id,
                                        LogisticsStatusCode = order.OrderStatus,
                                        LogisticsTime = DateTime.Now
                                    };
                                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                                    // call api to ERP
                                    EcSaleOrderPaymentRequest req2 = new EcSaleOrderPaymentRequest();
                                    req2.EcOrderNo = order.OrderNo;
                                    req2.OrderPaymentTime = DateTime.Now;
                                    req2.MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime;
                                    req2.MeasurementsData = order.MeasurementsData;
                                    //Server使用的apiKey & secret
                                    GetExtenalAPI44 api44 = _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req2);

                                    // 付款成功通知
                                    DateTime PaymentDate;
                                    string PaymentDateStr = OrderInfo.ContainsKey("PaymentDate") ? OrderInfo.GetValue("PaymentDate").Value<string>() : "";
                                    if (!DateTime.TryParseExact(PaymentDateStr, "yyyy/MM/dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out PaymentDate))
                                    {
                                        PaymentDate = DateTime.Now;
                                    }

                                    bool isPush = true;
                                    bool isSms = true;
                                    bool isEmail = true;
                                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PAY_RESULT_SUCCESS)).FirstOrDefaultAsync();
                                    if (config != null)
                                    {
                                        isPush = config.IsPush;
                                        isSms = config.IsSms;
                                        isEmail = config.IsEmail;
                                    }
                                    MessageSendLog msl = new MessageSendLog()
                                    {
                                        IsPush = isPush,
                                        IsSms = isSms,
                                        IsEmail = isEmail,
                                        Type = 3,
                                        Title = $"訂單編號{order.OrderNo}付款成功通知",
                                        Content = $"訂單編號 {order.OrderNo} 已於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款成功，我們將立即準備您的商品。",
                                        UserId = order.CustomerId,
                                        Email = user.Email,
                                        PhoneNumber = user.PhoneNumber,
                                        IsRightNow = true,
                                        CreatedOn = DateTime.Now,
                                        AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                        ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                                    };
                                    _messageSendLogRepository.Add(msl);

                                    // 現金付款紀錄
                                    PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                                    {
                                        UserId = order.CustomerId,
                                        AdjustmentTime = PaymentDate,
                                        OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                        IsAdd = false,
                                        AdjustmentMemo = null,
                                        OrderNo = order.OrderNo,
                                        AdjustmentPayment = Math.Abs((int)order.InvoiceAmount),
                                        LatestUpdatedById = null,
                                        LatestUpdatedOn = null,
                                        PaymentMethod = (int)OrderPaymentMethod.EcPay
                                    };
                                    _paymentAdjustmentRecordRepository.Add(par);
                                    _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                                }
                            }
                            else
                            {
                                ecpay.Status = 2;
                                if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                                {
                                    int orderStatus = (int)OrderStatusSale.PaymentFailed;
                                    order.OrderStatus = orderStatus;
                                    order.LatestUpdatedOn = DateTimeOffset.Now;

                                    // 訂單明細狀態變更
                                    List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                                    foreach (OrderProductDetail detail in detailList)
                                    {
                                        detail.LogisticsStatusCode = orderStatus;
                                    }

                                    // 物流
                                    var orderLogisticsDetail = new OrderLogisticsDetail
                                    {
                                        OrderId = order.Id,
                                        LogisticsStatusCode = orderStatus,
                                        LogisticsTime = DateTime.Now
                                    };
                                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                                    // 付款失敗通知
                                    DateTime PaymentDate = DateTime.Now;

                                    bool isPush = true;
                                    bool isSms = true;
                                    bool isEmail = true;
                                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PAY_RESULT_FAILURE)).FirstOrDefaultAsync();
                                    if (config != null)
                                    {
                                        isPush = config.IsPush;
                                        isSms = config.IsSms;
                                        isEmail = config.IsEmail;
                                    }
                                    MessageSendLog msl = new MessageSendLog()
                                    {
                                        IsPush = isPush,
                                        IsSms = isSms,
                                        IsEmail = isEmail,
                                        Type = 3,
                                        Title = $"訂單編號{order.OrderNo}付款失敗通知",
                                        Content = $"訂單編號 {order.OrderNo} 於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款失敗，請於訂單查詢功能進行重新付款。",
                                        UserId = order.CustomerId,
                                        Email = user.Email,
                                        PhoneNumber = user.PhoneNumber,
                                        IsRightNow = true,
                                        CreatedOn = DateTime.Now,
                                        AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                        ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                                    };
                                    _messageSendLogRepository.Add(msl);
                                }
                            }
                        }
                        else
                        {
                            res = 2;
                        }
                    }
                    ecpay.LatestUpdatedOn = DateTime.Now;
                    await _orderEcpayRepository.SaveChangesAsync();
                    if (res == 1)
                    {
                        return Result.Ok<string>(order.OrderNo);
                    }
                    else if (res == 2)
                    {
                        return Result.Ok<string>("已更新狀態");
                    }
                    else if (res == -1)
                    {
                        return Result.Fail<string>("無訂單資訊");
                    }
                    else
                    {
                        return Result.Ok<string>("付款失敗");
                    }
                }
                else
                {
                    return Result.Fail<string>("無訂單資訊");
                }
            }
            else
            {
                return Result.Ok<string>("API 傳輸資料 (MerchantID, RqHeader, Data) 接收失敗");
            }
        }

        public async Task<Result<string>> OrderResultAsync(string ResultData)
        {
            if (string.IsNullOrWhiteSpace(ResultData))
            {
                return Result.Fail<string>("參數錯誤");
            }
            Dictionary<string, object> result = JsonConvert.DeserializeObject<Dictionary<string, object>>(ResultData);
            string _MerchantID = result.ContainsKey("MerchantID") ? (result["MerchantID"] as string) : "";
            if (!string.Equals(MerchantID, _MerchantID))
            {
                return Result.Fail<string>("特店編號錯誤");
            }

            long? TransCode = null;
            if (result.ContainsKey("TransCode"))
            {
                TransCode = (long)result["TransCode"];
            }
            if (TransCode.HasValue && TransCode.Value == 1)
            {
                string strData = result["Data"] as string;
                if (string.IsNullOrWhiteSpace(strData))
                {
                    return Result.Fail<string>("參數錯誤");
                }
                string decryptData = null;
                try
                {
                    decryptData = DecryptData(strData);
                }
                catch (Exception)
                {
                    decryptData = null;
                }
                if (string.IsNullOrWhiteSpace(decryptData))
                {
                    return Result.Fail<string>("參數錯誤");
                }

                Dictionary<string, object> data = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                long? SimulatePaid = null;
                if (data.ContainsKey("SimulatePaid"))
                {
                    SimulatePaid = (long)data["SimulatePaid"];
                }
                if (SimulatePaid.HasValue && SimulatePaid.Value == 1)
                {
                    return Result.Fail<string>("此為模擬付款");
                }

                if (data.ContainsKey("OrderInfo"))
                {
                    JObject OrderInfo = (JObject)data["OrderInfo"];
                    string MerchantTradeNo = OrderInfo.ContainsKey("MerchantTradeNo") ? OrderInfo.GetValue("MerchantTradeNo").Value<string>() : "";
                    OrderEcpay ecpay = _orderEcpayRepository.Query().Where(x => x.MerchantTradeNo == MerchantTradeNo).FirstOrDefault();
                    if (ecpay == null)
                    {
                        return Result.Fail<string>("無訂單資訊");
                    }
                    int res = 0;
                    Order order = _orderRepository.Query().Where(x => x.Id == ecpay.OrderId).FirstOrDefault();
                    if (order == null)
                    {
                        res = -1;
                    }
                    else
                    {
                        ecpay.OrderReturnJson = ResultData;
                        if (ecpay.Status == 0)
                        {
                            User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                            ecpay.TradeNo = OrderInfo.ContainsKey("TradeNo") ? OrderInfo.GetValue("TradeNo").Value<string>() : "";
                            long? RtnCode = null;
                            if (data.ContainsKey("RtnCode"))
                            {
                                RtnCode = (long)data["RtnCode"];
                            }
                            if (RtnCode.HasValue && RtnCode.Value == 1)
                            {
                                res = 1;
                                ecpay.Status = 1;
                                // TODO 退/換貨付款
                                if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                                {
                                    order.OrderStatus = (int)OrderStatusSale.PaymentReceived;
                                    order.LatestUpdatedOn = DateTimeOffset.Now;

                                    // 訂單明細狀態變更
                                    List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                                    foreach (OrderProductDetail detail in detailList)
                                    {
                                        detail.LogisticsStatusCode = order.OrderStatus;
                                    }

                                    // 物流
                                    var orderLogisticsDetail = new OrderLogisticsDetail
                                    {
                                        OrderId = order.Id,
                                        LogisticsStatusCode = order.OrderStatus,
                                        LogisticsTime = DateTime.Now
                                    };
                                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                                    // call api to ERP
                                    EcSaleOrderPaymentRequest req2 = new EcSaleOrderPaymentRequest();
                                    req2.EcOrderNo = order.OrderNo;
                                    req2.OrderPaymentTime = DateTime.Now;
                                    req2.MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime;
                                    req2.MeasurementsData = order.MeasurementsData;
                                    //Server使用的apiKey & secret
                                    GetExtenalAPI44 api44 = _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req2);

                                    // 付款成功通知
                                    DateTime PaymentDate;
                                    string PaymentDateStr = OrderInfo.ContainsKey("PaymentDate") ? OrderInfo.GetValue("PaymentDate").Value<string>() : "";
                                    if (!DateTime.TryParseExact(PaymentDateStr, "yyyy/MM/dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out PaymentDate))
                                    {
                                        PaymentDate = DateTime.Now;
                                    }

                                    bool isPush = true;
                                    bool isSms = true;
                                    bool isEmail = true;
                                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.ORDER_RESULT_SUCCESS)).FirstOrDefaultAsync();
                                    if (config != null)
                                    {
                                        isPush = config.IsPush;
                                        isSms = config.IsSms;
                                        isEmail = config.IsEmail;
                                    }
                                    MessageSendLog msl = new MessageSendLog()
                                    {
                                        IsPush = isPush,
                                        IsSms = isSms,
                                        IsEmail = isEmail,
                                        Type = 3,
                                        Title = $"訂單編號{order.OrderNo}付款成功通知",
                                        Content = $"訂單編號 {order.OrderNo} 已於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款成功，我們將立即準備您的商品。",
                                        UserId = order.CustomerId,
                                        Email = user.Email,
                                        PhoneNumber = user.PhoneNumber,
                                        IsRightNow = true,
                                        CreatedOn = DateTime.Now,
                                        AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                        ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                                    };
                                    _messageSendLogRepository.Add(msl);

                                    // 現金付款紀錄
                                    PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                                    {
                                        UserId = order.CustomerId,
                                        AdjustmentTime = PaymentDate,
                                        OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                        IsAdd = false,
                                        AdjustmentMemo = null,
                                        OrderNo = order.OrderNo,
                                        AdjustmentPayment = Math.Abs((int)order.InvoiceAmount),
                                        LatestUpdatedById = null,
                                        LatestUpdatedOn = null,
                                        PaymentMethod = (int)OrderPaymentMethod.EcPay
                                    };
                                    _paymentAdjustmentRecordRepository.Add(par);
                                    _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                                }
                            }
                            else
                            {
                                res = 2;
                                ecpay.Status = 2;
                                if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                                {
                                    int orderStatus = (int)OrderStatusSale.PaymentFailed;
                                    order.OrderStatus = orderStatus;
                                    order.LatestUpdatedOn = DateTimeOffset.Now;

                                    // 訂單明細狀態變更
                                    List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                                    foreach (OrderProductDetail detail in detailList)
                                    {
                                        detail.LogisticsStatusCode = orderStatus;
                                    }

                                    // 物流
                                    var orderLogisticsDetail = new OrderLogisticsDetail
                                    {
                                        OrderId = order.Id,
                                        LogisticsStatusCode = orderStatus,
                                        LogisticsTime = DateTime.Now
                                    };
                                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                                    // 付款失敗通知
                                    DateTime PaymentDate = DateTime.Now;

                                    bool isPush = true;
                                    bool isSms = true;
                                    bool isEmail = true;
                                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.ORDER_RESULT_FAILURE)).FirstOrDefaultAsync();
                                    if (config != null)
                                    {
                                        isPush = config.IsPush;
                                        isSms = config.IsSms;
                                        isEmail = config.IsEmail;
                                    }
                                    MessageSendLog msl = new MessageSendLog()
                                    {
                                        IsPush = isPush,
                                        IsSms = isSms,
                                        IsEmail = isEmail,
                                        Type = 3,
                                        Title = $"訂單編號{order.OrderNo}付款失敗通知",
                                        Content = $"訂單編號 {order.OrderNo} 於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款失敗，請於訂單查詢功能進行重新付款。",
                                        UserId = order.CustomerId,
                                        Email = user.Email,
                                        PhoneNumber = user.PhoneNumber,
                                        IsRightNow = true,
                                        CreatedOn = DateTime.Now,
                                        AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                        ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                                    };
                                    _messageSendLogRepository.Add(msl);
                                }
                            }
                        }
                        else
                        {
                            res = 2;
                        }
                    }
                    ecpay.LatestUpdatedOn = DateTime.Now;
                    await _orderEcpayRepository.SaveChangesAsync();
                    if (res == 1)
                    {
                        return Result.Ok<string>(order.OrderNo);
                    }
                    else if (res == 2)
                    {
                        return Result.Fail<string>("付款失敗", order.OrderNo);
                    }
                    else if (res == 3)
                    {
                        return Result.Ok<string>(order.OrderNo);
                    }
                    else if (res == -1)
                    {
                        return Result.Fail<string>("無訂單資訊");
                    }
                    else
                    {
                        return Result.Fail<string>("付款失敗");
                    }
                }
                else
                {
                    return Result.Fail<string>("無訂單資訊");
                }
            }
            else
            {
                return Result.Fail<string>("交易失敗");
            }
        }

        /// <summary>
        /// 查詢信用卡單筆明細紀錄
        /// </summary>
        /// <param name="MerchantTradeNo"></param>
        /// <param name="TradeNo"></param>
        /// <returns></returns>
        private async Task<Result<EcPayCreditTrade>> QueryTrade(string MerchantTradeNo, string TradeNo)
        {
            if (string.IsNullOrWhiteSpace(MerchantTradeNo))
            {
                return Result.Fail<EcPayCreditTrade>("參數錯誤");
            }
            var data = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "MerchantTradeNo", MerchantTradeNo },
                    { "TradeNo", TradeNo }
                };
            var formData = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    }},
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                };
            _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, formData:{1}, data:{2}", MerchantTradeNo
                , JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })
                , JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }));
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = EcpaymentServerUrl + "/1.0.0/CreditDetail/QueryTrade";
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            string strResult = await response.Content.ReadAsStringAsync();
                            _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, response:{1}", MerchantTradeNo, strResult);
                            Dictionary<string, object> resp = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                            long? TransCode = null;
                            if (resp.ContainsKey("TransCode"))
                            {
                                TransCode = (long)resp["TransCode"];
                            }
                            if (TransCode.HasValue && TransCode.Value == 1)
                            {
                                string strRespData = resp["Data"] as string;
                                if (string.IsNullOrWhiteSpace(strRespData))
                                {
                                    _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, response no data", MerchantTradeNo);
                                }
                                else
                                {
                                    string decryptData = null;
                                    try
                                    {
                                        decryptData = DecryptData(strRespData);
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogInformation(ex, "OrderNo:{0} QueryTrade, decrypt data error.", MerchantTradeNo);
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, data is empty.", MerchantTradeNo);
                                        }
                                        else
                                        {
                                            _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, decryptData:{1}", MerchantTradeNo, decryptData);
                                            Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                            string RtnMsg = respData.ContainsKey("RtnMsg") ? respData["RtnMsg"] as string : "";
                                            if (string.IsNullOrWhiteSpace(RtnMsg))
                                            {
                                                if (respData.ContainsKey("RtnValue"))
                                                {
                                                    JObject RtnValue = (JObject)respData["RtnValue"];
                                                    string status = RtnValue.ContainsKey("Status") ? RtnValue.GetValue("Status").Value<string>() : "";
                                                    if (TradeStatusDict.ContainsKey(status))
                                                    {
                                                        EcPayCreditTrade m = new EcPayCreditTrade
                                                        {
                                                            MerchantTradeNo = MerchantTradeNo,
                                                            TradeNo = TradeNo,
                                                            Status = TradeStatusDict[status],
                                                            Amount = RtnValue.ContainsKey("Amount") ? RtnValue.GetValue("Amount").Value<int>() : 0,
                                                            ClsAmt = RtnValue.ContainsKey("ClsAmt") ? RtnValue.GetValue("ClsAmt").Value<int>() : 0,
                                                            AuthTime = RtnValue.ContainsKey("AuthTime") ? RtnValue.GetValue("AuthTime").Value<string>() : ""
                                                        };
                                                        return Result.Ok<EcPayCreditTrade>(m);
                                                    }
                                                    else
                                                    {
                                                        return Result.Fail<EcPayCreditTrade>("綠界回傳格式錯誤");
                                                    }
                                                }
                                                else
                                                {
                                                    return Result.Fail<EcPayCreditTrade>("綠界回傳格式錯誤");
                                                }
                                            }
                                            else
                                            {
                                                return RtnMsg switch
                                                {
                                                    "error_Stop" => Result.Fail<EcPayCreditTrade>("查無商家或商家己到期"),
                                                    "error_nopay" => Result.Fail<EcPayCreditTrade>("查無交易授權單號"),
                                                    "error" => Result.Fail<EcPayCreditTrade>("發生錯誤或資料檢核失敗"),
                                                    _ => Result.Fail<EcPayCreditTrade>("綠界回傳格式錯誤"),
                                                };
                                            }
                                        }
                                    }
                                }
                                return Result.Fail<EcPayCreditTrade>("綠界回傳格式錯誤");
                            }
                            else
                            {
                                _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, TransCode:{1}, TransMsg:{2}", MerchantTradeNo, resp["TransCode"], resp["TransMsg"]);
                                return Result.Fail<EcPayCreditTrade>("綠界請求失敗:" + resp["TransMsg"]);
                            }
                        }
                        else
                        {
                            _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, response code:{1}", MerchantTradeNo, response.StatusCode);
                            return Result.Fail<EcPayCreditTrade>("綠界請求失敗");
                        }
                    }
                    else
                    {
                        _logger.LogInformation("MerchantTradeNo:{0} QueryTrade, response null.", MerchantTradeNo);
                        return Result.Fail<EcPayCreditTrade>("綠界請求失敗");
                    }
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "MerchantTradeNo:{0} QueryTrade, has error.", MerchantTradeNo);
                    return Result.Fail<EcPayCreditTrade>("發生錯誤");
                }
            }
        }

        /// <summary>
        /// 信用卡請退款功能
        /// </summary>
        /// <param name="oriOrderId"></param>
        /// <param name="Trade"></param>
        /// <param name="Action"></param>
        /// <param name="TotalAmount"></param>
        /// <returns>
        ///  0: 成功
        /// -1: 執行失敗，RtnMsg
        /// -2: 請求失敗，TransMsg
        /// -3: Data 解析錯誤
        /// -4: 綠界回傳格式錯誤
        /// -6: 請求失敗，StatusCode != 2xx
        /// -7: 請求失敗，response is null
        /// -8: 發生錯誤
        /// -9: 參數錯誤
        /// </returns>
        private async Task<Tuple<int, string>> CreditDoAction(long oriOrderId, EcPayCreditTrade Trade, string Action, int TotalAmount)
        {
            if (Trade == null || string.IsNullOrWhiteSpace(Trade.MerchantTradeNo) || string.IsNullOrWhiteSpace(Trade.TradeNo) || string.IsNullOrWhiteSpace(Action))
            {
                return Tuple.Create(-9, "參數錯誤");
            }
            var data = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "MerchantTradeNo", Trade.MerchantTradeNo },
                    { "TradeNo", Trade.TradeNo },
                    { "Action", Action },
                    { "TotalAmount", TotalAmount }
                };
            var formData = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    }},
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                };
            EcpayCreditDoAction cda = new EcpayCreditDoAction()
            {
                OrderId = oriOrderId,
                MerchantTradeNo = Trade.MerchantTradeNo,
                TradeNo = Trade.TradeNo,
                Action = Action,
                ActionAmount = TotalAmount,
                TotalAmount = Trade.Amount,
                BeforeClsAmt = Trade.ClsAmt,
                Status = 0,
                HashKey = HashKey,
                HashIV = HashIV,
                RequestJson = JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })
            };
            _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, formData:{0}, data:{1}", cda.RequestJson, JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }));
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = EcpaymentServerUrl + "/1.0.0/Credit/DoAction";
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    Tuple<int, string> res = null;
                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            string strResult = await response.Content.ReadAsStringAsync();
                            cda.ResponseJson = strResult;
                            _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, response:{strResult}");
                            Dictionary<string, object> resp = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                            long? TransCode = null;
                            if (resp.ContainsKey("TransCode"))
                            {
                                TransCode = (long)resp["TransCode"];
                            }
                            if (TransCode.HasValue && TransCode.Value == 1)
                            {
                                string strRespData = resp["Data"] as string;
                                if (string.IsNullOrWhiteSpace(strRespData))
                                {
                                    _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, response no data");
                                    res = Tuple.Create(-4, "");
                                }
                                else
                                {
                                    string decryptData = null;
                                    try
                                    {
                                        decryptData = DecryptData(strRespData);
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogInformation(ex, $"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, decrypt data error.");
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, data is empty.");
                                            res = Tuple.Create(-4, "");
                                        }
                                        else
                                        {
                                            _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, decryptData:{decryptData}");
                                            try
                                            {
                                                Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                                long? RtnCode = null;
                                                if (respData.ContainsKey("RtnCode"))
                                                {
                                                    if (long.TryParse(respData["RtnCode"].ToString(), out long l))
                                                    {
                                                        RtnCode = l;
                                                    }
                                                }
                                                if (RtnCode.HasValue)
                                                {
                                                    if (RtnCode.Value == 1)
                                                    {
                                                        cda.Status = 1;
                                                        res = Tuple.Create(0, "");
                                                    }
                                                    else
                                                    {
                                                        string RtnMsg = respData.ContainsKey("RtnMsg") ? respData["RtnMsg"] as string : "";
                                                        res = Tuple.Create(-1, RtnMsg);
                                                    }
                                                }
                                                else
                                                {
                                                    res = Tuple.Create(-4, "");
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                _logger.LogInformation(ex, $"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, deserialize error.");
                                                res = Tuple.Create(-3, "");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        res = Tuple.Create(-3, "");
                                    }
                                }
                            }
                            else
                            {
                                string TransMsg = resp.ContainsKey("TransMsg") ? resp["TransMsg"] as string : "";
                                _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, TransCode:{0}, TransMsg:{1}", resp["TransCode"], TransMsg);
                                res = Tuple.Create(-2, TransMsg);
                            }
                        }
                        else
                        {
                            _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, response code:{0}", response.StatusCode);
                            res = Tuple.Create(-6, "" + (int)response.StatusCode);
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, response null.");
                        res = Tuple.Create(-7, "請求失敗");
                    }
                    _ecpayCreditDoActionRepository.Add(cda);
                    await _ecpayCreditDoActionRepository.SaveChangesAsync();

                    return res;
                }
                catch (Exception e)
                {
                    _logger.LogError(e, $"MerchantTradeNo:{Trade.MerchantTradeNo} PaymentDoAction, action:{Action}, has error.");
                    return Tuple.Create(-8, "發生錯誤");
                }
            }
        }
        #endregion 站內付2.0

        #region 全方位
        public string EncryptFormData(string formData)
        {
            return EncryptData(formData);
        }

        public string DecryptFormData(string formData)
        {
            return DecryptData(formData);
        }

        public Hashtable CheckOut(Order order, List<OrderProductDetail> detailList, User user, bool isApp)
        {
            // 銷售訂單 (TransactionType = 1) TODO 退換貨待補
            // EC訂單(OrderSource = 1)，綠界付款(order.PaymentMethod = 1)
            // 未付款、付款失敗
            // 才執行
            // 量身訂單(OrderType = 2)，使用當前身形資訊(IsCurrentSize = 1)或已確認尺寸(IsMeasured = 1 & MeasurementsDataConfirmStatus = 2)
            if (order != null && detailList != null && user != null && order.OrderSource.HasValue && order.OrderSource.Value == 1 && order.CustomerId == user.Id
                && order.TransactionType == (int)OrderTransactionType.Sale && order.PaymentMethod == (int)OrderPaymentMethod.EcPay
                && (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                && ((order.OrderType != (int)OrderType.Measure && order.OrderType != (int)OrderType.NonMilitaryMeasure)
                    || (order.IsCurrentSize.HasValue && order.IsCurrentSize.Value) || (order.IsMeasured.HasValue && order.IsMeasured.Value && order.MeasurementsDataConfirmStatus.HasValue && order.MeasurementsDataConfirmStatus.Value == 2)))
            {
                // 產生MerchantTradeNo
                int tradeCount = 0;
                OrderEcpay e = _orderEcpayRepository.Query().Where(x => x.OrderId == order.Id).OrderByDescending(x => x.TradeCount).FirstOrDefault();
                if (e != null)
                {
                    tradeCount = e.TradeCount;
                }
                tradeCount++;
                string MerchantTradeNo = order.OrderNo + tradeCount.ToString("00");
                string TradeDesc = (ServerUrl.Contains("stage") ? "" : $"{SimplConstants.EC_SYSTEM_NAME}(線上交易):") + "訂單編號 " + order.OrderNo;
                string ItemName = String.Join('#', detailList.Where(o => o.DetailTotalPayment > 0).Select(o => o.ProductName).Distinct().ToList());
                if (order.ShippingFee > 0)
                {
                    if (!string.IsNullOrEmpty(ItemName))
                    {
                        ItemName += "#";
                    }
                    ItemName += "運費";
                }
                // ReturnURL只能用443
                string ReturnURL = "";
                if (RetuenServerUrl != null)
                {
                    string[] sArr = RetuenServerUrl.Split(':');
                    ReturnURL = sArr[0];
                    if (sArr.Length > 1)
                    {
                        ReturnURL += ":" + sArr[1];
                    }
                }
                ReturnURL += "/api/public/ecpay/aio/result";
                string OrderResultURL = $"{RetuenServerUrl}/api/public/ecpay/aio/payment/result" + (isApp ? "/app" : "");
                string ClientBackURL = isApp ? AppScheme + WebsiteDomain + "/paycancel" : (RetuenServerUrl + $"/app/#/member/order/detail?orderNo={order.OrderNo}");

                Hashtable htParameters = new Hashtable
                {
                    { "MerchantID", this.MerchantID },
                    { "MerchantTradeNo", MerchantTradeNo },
                    { "MerchantTradeDate", order.CreatedOn.ToString("yyyy/MM/dd HH:mm:ss") },
                    { "PaymentType", "aio" },
                    { "TotalAmount", (int)order.InvoiceAmount },
                    { "TradeDesc", TradeDesc },
                    { "ItemName", ItemName },
                    { "ReturnURL", ReturnURL },
                    { "ChoosePayment", "Credit" },
                    { "EncryptType", 1 },
                    { "OrderResultURL", OrderResultURL },
                    { "ClientBackURL", ClientBackURL },
                    { "NeedExtraPaidInfo", "Y" },
                    { "UnionPay", "2" }
                };
                string parameters = BuildParamenter(htParameters);
                string CheckMacValue = BuildCheckMacValue(parameters);
                htParameters.Add("CheckMacValue", CheckMacValue);
                _logger.LogInformation("OrderNo:{0} CheckOut, parameters:{1}, CheckMacValue:{2}", order.OrderNo, parameters, CheckMacValue);
                OrderEcpay ecpay = new OrderEcpay()
                {
                    MerchantTradeNo = MerchantTradeNo,
                    OrderId = order.Id,
                    TradeCount = tradeCount,
                    HashKey = HashKey,
                    HashIV = HashIV,
                    CheckOutParameters = String.Format("CheckMacValue={0}{1}", CheckMacValue, parameters),
                    CreditAmount = (int)order.InvoiceAmount,
                    CreatedOn = DateTime.Now,
                    LatestUpdatedOn = DateTime.Now
                };
                _orderEcpayRepository.Add(ecpay);
                _orderEcpayRepository.SaveChanges();
                return htParameters;
            }
            else
            {
                return null;
            }
        }

        public async Task<Result<string>> AioPayResultAsync(EcPayAioCheckOutReturnForm form)
        {
            if (form == null)
            {
                return Result.Fail<string>("參數錯誤");
            }
            Hashtable htParameters = new Hashtable
            {
                { "MerchantID", form.MerchantID ?? "" },
                { "MerchantTradeNo", form.MerchantTradeNo ?? "" },
                { "StoreID", form.StoreID ?? "" },
                { "RtnCode", form.RtnCode ?? "" },
                { "RtnMsg", form.RtnMsg ?? "" },
                { "TradeNo", form.TradeNo ?? "" },
                { "TradeAmt", form.TradeAmt ?? "" },
                { "PaymentDate", form.PaymentDate ?? "" },
                { "PaymentType", form.PaymentType ?? "" },
                { "PaymentTypeChargeFee", form.PaymentTypeChargeFee ?? "" },
                { "TradeDate", form.TradeDate ?? "" },
                { "SimulatePaid", form.SimulatePaid ?? "" },
                { "CustomField1", form.CustomField1 ?? "" },
                { "CustomField2", form.CustomField2 ?? "" },
                { "CustomField3", form.CustomField3 ?? "" },
                { "CustomField4", form.CustomField4 ?? "" },
                { "AlipayID", form.AlipayID ?? "" },
                { "AlipayTradeNo", form.AlipayTradeNo ?? "" },
                { "amount", form.amount ?? "" },
                { "ATMAccBank", form.ATMAccBank ?? "" },
                { "ATMAccNo", form.ATMAccNo ?? "" },
                { "auth_code", form.auth_code ?? "" },
                { "card4no", form.card4no ?? "" },
                { "card6no", form.card6no ?? "" },
                { "eci", form.eci ?? "" },
                { "ExecTimes", form.ExecTimes ?? "" },
                { "Frequency", form.Frequency ?? "" },
                { "gwsr", form.gwsr ?? "" },
                { "PayFrom", form.PayFrom ?? "" },
                { "PaymentNo", form.PaymentNo ?? "" },
                { "PeriodAmount", form.PeriodAmount ?? "" },
                { "PeriodType", form.PeriodType ?? "" },
                { "process_date", form.process_date ?? "" },
                { "red_dan", form.red_dan ?? "" },
                { "red_de_amt", form.red_de_amt ?? "" },
                { "red_ok_amt", form.red_ok_amt ?? "" },
                { "red_yet", form.red_yet ?? "" },
                { "staed", form.staed ?? "" },
                { "stage", form.stage ?? "" },
                { "stast", form.stast ?? "" },
                { "TenpayTradeNo", form.TenpayTradeNo ?? "" },
                { "TotalSuccessAmount", form.TotalSuccessAmount ?? "" },
                { "TotalSuccessTimes", form.TotalSuccessTimes ?? "" },
                { "WebATMAccBank", form.WebATMAccBank ?? "" },
                { "WebATMAccNo", form.WebATMAccNo ?? "" },
                { "WebATMBankName", form.WebATMBankName ?? "" }
            };
            string parameters = BuildParamenter(htParameters);
            _logger.LogInformation("AioPayResult, parameters:{0}", parameters);
            if (!CompareCheckMacValue(parameters, form.CheckMacValue))
            {
                _logger.LogInformation("AioPayResult, Check mac value fail, parameters:{0}", parameters);
                return Result.Fail<string>("檢查碼檢查失敗");
            }

            if (!string.Equals(MerchantID, form.MerchantID))
            {
                return Result.Fail<string>("特店編號錯誤");
            }

            if (!string.IsNullOrWhiteSpace(form.SimulatePaid))
            {
                if (long.TryParse(form.SimulatePaid, out long SimulatePaid))
                {
                    if (SimulatePaid == 1)
                    {
                        _logger.LogInformation("AioPayResult, is simulate paid, parameters:{0}", parameters);
                        return Result.Ok<string>("此為模擬付款");
                    }
                }
            }

            OrderEcpay ecpay = _orderEcpayRepository.Query().Where(x => x.MerchantTradeNo == form.MerchantTradeNo).FirstOrDefault();
            if (ecpay == null)
            {
                _logger.LogInformation("AioPayResult, no ecpat data, MerchantTradeNo:{0}", form.MerchantTradeNo);
                return Result.Fail<string>("無訂單資訊");
            }
            int res = 0;
            Order order = _orderRepository.Query().Where(x => x.Id == ecpay.OrderId).FirstOrDefault();
            if (order == null)
            {
                _logger.LogInformation("AioPayResult, no order, MerchantTradeNo:{0}", form.MerchantTradeNo);
                res = -1;
            }
            else
            {
                ecpay.ReturnParameters = String.Format("CheckMacValue={0}{1}", form.CheckMacValue, parameters);
                if (ecpay.Status == 0)
                {
                    User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                    ecpay.TradeNo = form.TradeNo ?? "";
                    ecpay.CreditRefundId = form.gwsr ?? "";
                    if (string.Equals(form.RtnCode, "1"))
                    {
                        _logger.LogInformation("AioPayResult, pay success, MerchantTradeNo:{0}", form.MerchantTradeNo);
                        res = 1;
                        ecpay.Status = 1;
                        // TODO 退/換貨付款
                        if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                        {
                            order.OrderStatus = (int)OrderStatusSale.PaymentReceived;
                            order.PaymentTime = DateTime.Now;
                            order.LatestUpdatedOn = DateTimeOffset.Now;

                            // 訂單明細狀態變更
                            List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                            foreach (OrderProductDetail detail in detailList)
                            {
                                detail.LogisticsStatusCode = order.OrderStatus;
                            }

                            // 物流
                            var orderLogisticsDetail = new OrderLogisticsDetail
                            {
                                OrderId = order.Id,
                                LogisticsStatusCode = order.OrderStatus,
                                LogisticsTime = DateTime.Now
                            };
                            _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                            // call api to ERP
                            EcSaleOrderPaymentRequest req2 = new EcSaleOrderPaymentRequest();
                            req2.EcOrderNo = order.OrderNo;
                            req2.OrderPaymentTime = DateTime.Now;
                            req2.MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime;
                            req2.MeasurementsData = order.MeasurementsData;
                            //Server使用的apiKey & secret
                            GetExtenalAPI44 api44 = _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req2);

                            // 付款成功通知
                            DateTime PaymentDate;
                            if (!DateTime.TryParseExact(form.PaymentDate, "yyyy/MM/dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out PaymentDate))
                            {
                                PaymentDate = DateTime.Now;
                            }

                            bool isPush = true;
                            bool isSms = true;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AIO_PAY_RESULT_SUCCESS)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = isPush,
                                IsSms = isSms,
                                IsEmail = isEmail,
                                Type = 3,
                                Title = $"訂單編號{order.OrderNo}付款成功通知",
                                Content = $"訂單編號 {order.OrderNo} 已於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款成功，我們將立即準備您的商品。",
                                UserId = order.CustomerId,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                            };
                            _messageSendLogRepository.Add(msl);

                            // 現金付款紀錄
                            PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                            {
                                UserId = order.CustomerId,
                                AdjustmentTime = PaymentDate,
                                OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                IsAdd = false,
                                AdjustmentMemo = null,
                                OrderNo = order.OrderNo,
                                AdjustmentPayment = Math.Abs((int)order.InvoiceAmount),
                                LatestUpdatedById = null,
                                LatestUpdatedOn = null,
                                PaymentMethod = (int)OrderPaymentMethod.EcPay
                            };
                            _paymentAdjustmentRecordRepository.Add(par);
                            _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                        }
                    }
                    else
                    {
                        _logger.LogInformation("AioPayResult, pay fail, msg:{1}, MerchantTradeNo:{0}", form.MerchantTradeNo, form.RtnMsg);
                        ecpay.Status = 2;
                        if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                        {
                            int orderStatus = (int)OrderStatusSale.PaymentFailed;
                            order.OrderStatus = orderStatus;
                            order.LatestUpdatedOn = DateTimeOffset.Now;

                            // 訂單明細狀態變更
                            List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                            foreach (OrderProductDetail detail in detailList)
                            {
                                detail.LogisticsStatusCode = orderStatus;
                            }

                            // 物流
                            var orderLogisticsDetail = new OrderLogisticsDetail
                            {
                                OrderId = order.Id,
                                LogisticsStatusCode = orderStatus,
                                LogisticsTime = DateTime.Now
                            };
                            _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                            // 付款失敗通知
                            DateTime PaymentDate = DateTime.Now;

                            bool isPush = true;
                            bool isSms = true;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AIO_PAY_RESULT_FAILURE)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = isPush,
                                IsSms = isSms,
                                IsEmail = isEmail,
                                Type = 3,
                                Title = $"訂單編號{order.OrderNo}付款失敗通知",
                                Content = $"訂單編號 {order.OrderNo} 於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款失敗，請於訂單查詢功能進行重新付款。",
                                UserId = order.CustomerId,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                            };
                            _messageSendLogRepository.Add(msl);
                        }
                    }
                }
                else
                {
                    res = 2;
                }
            }
            ecpay.LatestUpdatedOn = DateTime.Now;
            await _orderEcpayRepository.SaveChangesAsync();
            if (res == 1)
            {
                return Result.Ok<string>(order.OrderNo);
            }
            else if (res == 2)
            {
                return Result.Ok<string>("已更新狀態");
            }
            else if (res == -1)
            {
                return Result.Fail<string>("無訂單資訊");
            }
            else
            {
                return Result.Ok<string>("付款失敗");
            }
        }

        public async Task<Result<string>> AioOrderResultAsync(EcPayAioCheckOutReturnForm form)
        {
            if (form == null)
            {
                return Result.Fail<string>("參數錯誤");
            }
            Hashtable htParameters = new Hashtable
            {
                { "MerchantID", form.MerchantID ?? "" },
                { "MerchantTradeNo", form.MerchantTradeNo ?? "" },
                { "StoreID", form.StoreID ?? "" },
                { "RtnCode", form.RtnCode ?? "" },
                { "RtnMsg", form.RtnMsg ?? "" },
                { "TradeNo", form.TradeNo ?? "" },
                { "TradeAmt", form.TradeAmt ?? "" },
                { "PaymentDate", form.PaymentDate ?? "" },
                { "PaymentType", form.PaymentType ?? "" },
                { "PaymentTypeChargeFee", form.PaymentTypeChargeFee ?? "" },
                { "TradeDate", form.TradeDate ?? "" },
                { "SimulatePaid", form.SimulatePaid ?? "" },
                { "CustomField1", form.CustomField1 ?? "" },
                { "CustomField2", form.CustomField2 ?? "" },
                { "CustomField3", form.CustomField3 ?? "" },
                { "CustomField4", form.CustomField4 ?? "" },
                { "AlipayID", form.AlipayID ?? "" },
                { "AlipayTradeNo", form.AlipayTradeNo ?? "" },
                { "amount", form.amount ?? "" },
                { "ATMAccBank", form.ATMAccBank ?? "" },
                { "ATMAccNo", form.ATMAccNo ?? "" },
                { "auth_code", form.auth_code ?? "" },
                { "card4no", form.card4no ?? "" },
                { "card6no", form.card6no ?? "" },
                { "eci", form.eci ?? "" },
                { "ExecTimes", form.ExecTimes ?? "" },
                { "Frequency", form.Frequency ?? "" },
                { "gwsr", form.gwsr ?? "" },
                { "PayFrom", form.PayFrom ?? "" },
                { "PaymentNo", form.PaymentNo ?? "" },
                { "PeriodAmount", form.PeriodAmount ?? "" },
                { "PeriodType", form.PeriodType ?? "" },
                { "process_date", form.process_date ?? "" },
                { "red_dan", form.red_dan ?? "" },
                { "red_de_amt", form.red_de_amt ?? "" },
                { "red_ok_amt", form.red_ok_amt ?? "" },
                { "red_yet", form.red_yet ?? "" },
                { "staed", form.staed ?? "" },
                { "stage", form.stage ?? "" },
                { "stast", form.stast ?? "" },
                { "TenpayTradeNo", form.TenpayTradeNo ?? "" },
                { "TotalSuccessAmount", form.TotalSuccessAmount ?? "" },
                { "TotalSuccessTimes", form.TotalSuccessTimes ?? "" },
                { "WebATMAccBank", form.WebATMAccBank ?? "" },
                { "WebATMAccNo", form.WebATMAccNo ?? "" },
                { "WebATMBankName", form.WebATMBankName ?? "" }
            };
            string parameters = BuildParamenter(htParameters);
            _logger.LogInformation("AioOrderResult, parameters:{0}", parameters);
            if (!CompareCheckMacValue(parameters, form.CheckMacValue))
            {
                _logger.LogInformation("AioOrderResult, Check mac value fail, parameters:{0}", parameters);
                return Result.Fail<string>("檢查碼檢查失敗");
            }

            if (!string.Equals(MerchantID, form.MerchantID))
            {
                _logger.LogInformation("AioOrderResult, MerchantID fail, parameters:{0}", parameters);
                return Result.Fail<string>("特店編號錯誤");
            }


            if (!string.IsNullOrWhiteSpace(form.SimulatePaid))
            {
                if (long.TryParse(form.SimulatePaid, out long SimulatePaid))
                {
                    if (SimulatePaid == 1)
                    {
                        _logger.LogInformation("AioOrderResult, is simulate paid, parameters:{0}", parameters);
                        return Result.Fail<string>("此為模擬付款");
                    }
                }
            }

            OrderEcpay ecpay = _orderEcpayRepository.Query().Where(x => x.MerchantTradeNo == form.MerchantTradeNo).FirstOrDefault();
            if (ecpay == null)
            {
                _logger.LogInformation("AioOrderResult, no ecpat data, MerchantTradeNo:{0}", form.MerchantTradeNo);
                return Result.Fail<string>("無訂單資訊");
            }
            int res = 0;
            Order order = _orderRepository.Query().Where(x => x.Id == ecpay.OrderId).FirstOrDefault();
            if (order == null)
            {
                _logger.LogInformation("AioOrderResult, no order, MerchantTradeNo:{0}", form.MerchantTradeNo);
                res = -1;
            }
            else
            {
                ecpay.OrderReturnParameters = String.Format("CheckMacValue={0}{1}", form.CheckMacValue, parameters);
                if (ecpay.Status == 0)
                {
                    User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                    ecpay.TradeNo = form.TradeNo ?? "";
                    ecpay.CreditRefundId = form.gwsr ?? "";
                    if (string.Equals(form.RtnCode, "1"))
                    {
                        _logger.LogInformation("AioOrderResult, pay success, MerchantTradeNo:{0}", form.MerchantTradeNo);
                        res = 1;
                        ecpay.Status = 1;
                        // TODO 退/換貨付款
                        if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                        {
                            order.OrderStatus = (int)OrderStatusSale.PaymentReceived;
                            order.PaymentTime = DateTime.Now;
                            order.LatestUpdatedOn = DateTimeOffset.Now;

                            // 訂單明細狀態變更
                            List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                            foreach (OrderProductDetail detail in detailList)
                            {
                                detail.LogisticsStatusCode = order.OrderStatus;
                            }

                            // 物流
                            var orderLogisticsDetail = new OrderLogisticsDetail
                            {
                                OrderId = order.Id,
                                LogisticsStatusCode = order.OrderStatus,
                                LogisticsTime = DateTime.Now
                            };
                            _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                            // call api to ERP
                            EcSaleOrderPaymentRequest req2 = new EcSaleOrderPaymentRequest();
                            req2.EcOrderNo = order.OrderNo;
                            req2.OrderPaymentTime = DateTime.Now;
                            req2.MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime;
                            req2.MeasurementsData = order.MeasurementsData;
                            //Server使用的apiKey & secret
                            GetExtenalAPI44 api44 = _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req2);

                            // 付款成功通知
                            DateTime PaymentDate;
                            if (!DateTime.TryParseExact(form.PaymentDate, "yyyy/MM/dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out PaymentDate))
                            {
                                PaymentDate = DateTime.Now;
                            }

                            bool isPush = true;
                            bool isSms = true;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AIO_ORDER_RESULT_SUCCESS)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = isPush,
                                IsSms = isSms,
                                IsEmail = isEmail,
                                Type = 3,
                                Title = $"訂單編號{order.OrderNo}付款成功通知",
                                Content = $"訂單編號 {order.OrderNo} 已於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款成功，我們將立即準備您的商品。",
                                UserId = order.CustomerId,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                            };
                            _messageSendLogRepository.Add(msl);

                            // 現金付款紀錄
                            PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                            {
                                UserId = order.CustomerId,
                                AdjustmentTime = PaymentDate,
                                OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                IsAdd = false,
                                AdjustmentMemo = null,
                                OrderNo = order.OrderNo,
                                AdjustmentPayment = Math.Abs((int)order.InvoiceAmount),
                                LatestUpdatedById = null,
                                LatestUpdatedOn = null,
                                PaymentMethod = (int)OrderPaymentMethod.EcPay
                            };
                            _paymentAdjustmentRecordRepository.Add(par);
                            _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                        }
                    }
                    else
                    {
                        _logger.LogInformation("AioOrderResult, pay fail, msg:{1}, MerchantTradeNo:{0}", form.MerchantTradeNo, form.RtnMsg);
                        res = 2;
                        ecpay.Status = 2;
                        if (order.OrderStatus == (int)OrderStatusSale.PendingPayment || order.OrderStatus == (int)OrderStatusSale.PaymentFailed)
                        {
                            int orderStatus = (int)OrderStatusSale.PaymentFailed;
                            order.OrderStatus = orderStatus;
                            order.LatestUpdatedOn = DateTimeOffset.Now;

                            // 訂單明細狀態變更
                            List<OrderProductDetail> detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                            foreach (OrderProductDetail detail in detailList)
                            {
                                detail.LogisticsStatusCode = orderStatus;
                            }

                            // 物流
                            var orderLogisticsDetail = new OrderLogisticsDetail
                            {
                                OrderId = order.Id,
                                LogisticsStatusCode = orderStatus,
                                LogisticsTime = DateTime.Now
                            };
                            _orderLogisticsDetailRepository.Add(orderLogisticsDetail);

                            // 付款失敗通知
                            DateTime PaymentDate = DateTime.Now;

                            bool isPush = true;
                            bool isSms = true;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.AIO_ORDER_RESULT_FAILURE)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = isPush,
                                IsSms = isSms,
                                IsEmail = isEmail,
                                Type = 3,
                                Title = $"訂單編號{order.OrderNo}付款失敗通知",
                                Content = $"訂單編號 {order.OrderNo} 於 {(PaymentDate.Year - 1911):D3}/{PaymentDate.Month:D2}/{PaymentDate.Day:D2} {PaymentDate.Hour:D2}:{PaymentDate.Minute:D2}:{PaymentDate.Second:D2} 付款失敗，請於訂單查詢功能進行重新付款。",
                                UserId = order.CustomerId,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                            };
                            _messageSendLogRepository.Add(msl);
                        }
                    }
                }
                else
                {
                    res = 3;
                }
            }
            ecpay.LatestUpdatedOn = DateTime.Now;
            await _orderEcpayRepository.SaveChangesAsync();
            if (res == 1)
            {
                return Result.Ok<string>(order.OrderNo);
            }
            else if (res == 2)
            {
                return Result.Fail<string>("付款失敗", order.OrderNo);
            }
            else if (res == 3)
            {
                return Result.Ok<string>(order.OrderNo);
            }
            else if (res == -1)
            {
                return Result.Fail<string>("無訂單資訊");
            }
            else
            {
                return Result.Fail<string>("付款失敗");
            }
        }

        /// <summary>
        /// 查詢信用卡單筆明細紀錄
        /// </summary>
        /// <param name="CreditRefundId"></param>
        /// <param name="CreditAmount"></param>
        /// <returns></returns>
        private async Task<Result<EcPayCreditTrade>> AioQueryTrade(string CreditRefundId, int CreditAmount)
        {
            if (string.IsNullOrWhiteSpace(CreditRefundId) || CreditAmount <= 0)
            {
                return Result.Fail<EcPayCreditTrade>("參數錯誤");
            }
            Dictionary<string, string> dtFormData = new Dictionary<string, string>()
            {
                { "MerchantID", this.MerchantID },
                { "CreditRefundId", CreditRefundId },
                { "CreditAmount", CreditAmount.ToString() },
                { "CreditCheckCode", CreditCheckCode }
            };
            Hashtable htParameters = new Hashtable(dtFormData);
            string parameters = BuildParamenter(htParameters);
            string CheckMacValue = BuildCheckMacValue(parameters);
            dtFormData.Add("CheckMacValue", CheckMacValue);
            FormUrlEncodedContent formData = new FormUrlEncodedContent(dtFormData);

            _logger.LogInformation("CreditRefundId:{0} AioQueryTrade, parameters:{1}, CheckMacValue:{2}", CreditRefundId, parameters, CheckMacValue);
            using HttpClient client = new HttpClient();
            try
            {
                string url = ServerUrl + "/CreditDetail/QueryTrade/V2";
                HttpResponseMessage response = await client.PostAsync(url, formData);
                if (response != null)
                {
                    if (response.IsSuccessStatusCode == true)
                    {
                        string strResult = await response.Content.ReadAsStringAsync();
                        _logger.LogInformation("CreditRefundId:{0} AioQueryTrade, response:{1}", CreditRefundId, strResult);
                        if (string.IsNullOrEmpty(strResult))
                        {
                            _logger.LogInformation("CreditRefundId:{0} AioQueryTrade, response empty", CreditRefundId);
                            return Result.Fail<EcPayCreditTrade>("綠界請求失敗");
                        }
                        Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                        string RtnMsg = respData.ContainsKey("RtnMsg") ? respData["RtnMsg"] as string : "";
                        if (string.IsNullOrWhiteSpace(RtnMsg))
                        {
                            if (respData.ContainsKey("RtnValue"))
                            {
                                JObject RtnValue = (JObject)respData["RtnValue"];
                                string status = RtnValue.ContainsKey("status") ? RtnValue.GetValue("status").Value<string>() : "";
                                if (TradeStatusDict.ContainsKey(status))
                                {
                                    EcPayCreditTrade m = new EcPayCreditTrade
                                    {
                                        CreditRefundId = CreditRefundId,
                                        Status = TradeStatusDict[status],
                                        Amount = RtnValue.ContainsKey("amount") ? RtnValue.GetValue("amount").Value<int>() : 0,
                                        ClsAmt = RtnValue.ContainsKey("clsamt") ? RtnValue.GetValue("clsamt").Value<int>() : 0,
                                        AuthTime = RtnValue.ContainsKey("authtime") ? RtnValue.GetValue("authtime").Value<string>() : ""
                                    };
                                    return Result.Ok<EcPayCreditTrade>(m);
                                }
                                else
                                {
                                    return Result.Fail<EcPayCreditTrade>("綠界回傳格式錯誤");
                                }
                            }
                            else
                            {
                                return Result.Fail<EcPayCreditTrade>("綠界回傳格式錯誤");
                            }
                        }
                        else
                        {
                            return RtnMsg switch
                            {
                                "error_Stop" => Result.Fail<EcPayCreditTrade>("查無商家或商家己到期"),
                                "error_nopay" => Result.Fail<EcPayCreditTrade>("查無交易授權單號"),
                                "error" => Result.Fail<EcPayCreditTrade>("發生錯誤或資料檢核失敗"),
                                _ => Result.Fail<EcPayCreditTrade>(RtnMsg)
                            };
                        }
                    }
                    else
                    {
                        _logger.LogInformation("CreditRefundId:{0} AioQueryTrade, response code:{1}", CreditRefundId, response.StatusCode);
                        return Result.Fail<EcPayCreditTrade>("綠界請求失敗");
                    }
                }
                else
                {
                    _logger.LogInformation("CreditRefundId:{0} AioQueryTrade, response null.", CreditRefundId);
                    return Result.Fail<EcPayCreditTrade>("綠界請求失敗");
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "CreditRefundId:{0} AioQueryTrade, has error.", CreditRefundId);
                return Result.Fail<EcPayCreditTrade>("發生錯誤");
            }
        }

        /// <summary>
        /// 信用卡請退款功能
        /// </summary>
        /// <param name="oriOrderId"></param>
        /// <param name="Trade"></param>
        /// <param name="Action"></param>
        /// <param name="TotalAmount"></param>
        /// <returns>
        ///  0: 成功
        /// -1: 執行失敗，RtnMsg
        /// -4: 綠界回傳格式錯誤
        /// -6: 請求失敗，StatusCode != 2xx
        /// -7: 請求失敗，response is null
        /// -8: 發生錯誤
        /// -9: 參數錯誤
        /// </returns>
        private async Task<Tuple<int, string>> AioCreditDoAction(long oriOrderId, EcPayCreditTrade Trade, string Action, int TotalAmount)
        {
            if (Trade == null || string.IsNullOrWhiteSpace(Trade.MerchantTradeNo) || string.IsNullOrWhiteSpace(Trade.TradeNo) || string.IsNullOrWhiteSpace(Action))
            {
                return Tuple.Create(-9, "參數錯誤");
            }
            Dictionary<string, string> dtFormData = new Dictionary<string, string>()
            {
                { "MerchantID", this.MerchantID },
                { "MerchantTradeNo", Trade.MerchantTradeNo },
                { "TradeNo", Trade.TradeNo },
                { "Action", Action },
                { "TotalAmount", TotalAmount.ToString() }
            };
            Hashtable htParameters = new Hashtable(dtFormData);
            string parameters = BuildParamenter(htParameters);
            string CheckMacValue = BuildCheckMacValue(parameters);
            dtFormData.Add("CheckMacValue", CheckMacValue);
            FormUrlEncodedContent formData = new FormUrlEncodedContent(dtFormData);
            _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} AioCreditDoAction, action:{Action}, parameters:{{0}}, CheckMacValue:{{1}}", parameters, CheckMacValue);
            EcpayCreditDoAction cda = new EcpayCreditDoAction()
            {
                OrderId = oriOrderId,
                MerchantTradeNo = Trade.MerchantTradeNo,
                TradeNo = Trade.TradeNo,
                Action = Action,
                ActionAmount = TotalAmount,
                TotalAmount = Trade.Amount,
                BeforeClsAmt = Trade.ClsAmt,
                Status = 0,
                HashKey = HashKey,
                HashIV = HashIV,
                RequestParameters = String.Format("CheckMacValue={0}{1}", CheckMacValue, parameters),
                CreatedOn = DateTime.Now
            };
            using HttpClient client = new HttpClient();
            try
            {
                string url = ServerUrl + "/CreditDetail/DoAction";
                HttpResponseMessage response = await client.PostAsync(url, formData);
                Tuple<int, string> res = null;
                if (response != null)
                {
                    if (response.IsSuccessStatusCode == true)
                    {
                        string strResult = await response.Content.ReadAsStringAsync();
                        _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} AioCreditDoAction, action:{Action}, response:{strResult}");
                        cda.ResponseParameters = strResult;
                        if (string.IsNullOrWhiteSpace(strResult))
                        {
                            _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} AioCreditDoAction, action:{Action}, response no data");
                            res = Tuple.Create(-4, "");
                        }
                        else
                        {
                            int? RtnCode = null;
                            string RtnMsg = null;
                            foreach (string szData in strResult.Split(new char[] { '&' }))
                            {
                                if (!String.IsNullOrEmpty(szData))
                                {
                                    string[] saData = szData.Split(new char[] { '=' });

                                    string szKey = saData[0];
                                    string szValue = saData[1];

                                    switch (szKey)
                                    {
                                        case "RtnCode":
                                            if (int.TryParse(szValue, out int code))
                                            {
                                                RtnCode = code;
                                            }
                                            break;
                                        case "RtnMsg":
                                            RtnMsg = szValue;
                                            break;
                                    }
                                }
                            }
                            if (RtnCode.HasValue)
                            {
                                if (RtnCode.Value == 1)
                                {
                                    cda.Status = 1;
                                    res = Tuple.Create(0, "");
                                }
                                else
                                {
                                    res = Tuple.Create(-1, RtnMsg);
                                }
                            }
                            else
                            {
                                res = Tuple.Create(-4, "");
                            }
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} AioCreditDoAction, action:{Action}, response code:{{0}}", response.StatusCode);
                        res = Tuple.Create(-6, "" + (int)response.StatusCode);
                    }
                }
                else
                {
                    _logger.LogInformation($"MerchantTradeNo:{Trade.MerchantTradeNo} AioCreditDoAction, action:{Action}, response null.");
                    res = Tuple.Create(-7, "請求失敗");
                }
                _ecpayCreditDoActionRepository.Add(cda);
                await _ecpayCreditDoActionRepository.SaveChangesAsync();

                return res;
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"MerchantTradeNo:{Trade.MerchantTradeNo} AioCreditDoAction, action:{Action}, has error.");
                return Tuple.Create(-8, "發生錯誤");
            }
        }

        private string BuildParamenter(Hashtable htParameters)
        {
            string parameters = String.Empty;
            ArrayList aryKeys = new ArrayList(htParameters.Keys);
            aryKeys.Sort();

            foreach (string szKey in aryKeys)
            {
                string szValue = String.Empty;
                object oValue = htParameters[szKey];

                if (null != oValue)
                {
                    if (oValue.GetType().Equals(typeof(DateTime)))
                        szValue = ((DateTime)oValue).ToString("yyyy/MM/dd HH:mm:ss");
                    else
                        szValue = oValue.ToString();
                }
                parameters += String.Format("&{0}={1}", szKey, oValue);
            }
            return parameters;
        }

        /// <summary>
        /// 產生檢查碼。
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        private string BuildCheckMacValue(string parameters, int encryptType = 1)
        {
            string szCheckMacValue = String.Empty;
            // 產生檢查碼。
            szCheckMacValue = String.Format("HashKey={0}{1}&HashIV={2}", this.HashKey, parameters, this.HashIV);
            szCheckMacValue = HttpUtility.UrlEncode(szCheckMacValue).ToLower();
            if (encryptType == 1)
            {
                szCheckMacValue = SHA256Encoder.Encrypt(szCheckMacValue);
            }
            else
            {
                szCheckMacValue = MD5Encoder.Encrypt(szCheckMacValue);
            }
            return szCheckMacValue;
        }

        /// <summary>
        /// 比對驗證檢查碼。
        /// </summary>
        /// <param name="parameters"></param>
        /// <param name="checkMacValue"></param>
        /// <returns></returns>
        private bool CompareCheckMacValue(string parameters, string checkMacValue)
        {
            if (!String.IsNullOrWhiteSpace(checkMacValue))
            {
                // 產生檢查碼。
                string szConfirmMacValueMD5 = this.BuildCheckMacValue(parameters, 0);

                // 產生檢查碼。
                string szConfirmMacValueSHA256 = this.BuildCheckMacValue(parameters, 1);

                // 比對檢查碼。
                if (checkMacValue != szConfirmMacValueMD5 && checkMacValue != szConfirmMacValueSHA256)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            // 查無檢查碼時，拋出例外。
            else
            {
                return false;
            }
        }
        #endregion 全方位

        // 全退:
        //   已授權: 放棄交易 (Action=N)
        //   要關帳: 先執行[取消] (Action=E)，接著進行[放棄] (Action=N)
        //          啟用自動關帳，會直接變已關帳
        //   已關帳: 執行[退刷] (Action=R)
        /// <summary>
        /// 全額退款
        /// </summary>
        /// <param name="order"></param>
        /// <returns>
        ///   0: 退款成功，通知購買人
        ///   1: 無須退款，查無綠界付款成功紀錄
        ///   2: 無須退款，此筆交易銀行未授權
        ///   3: 無須退款，綠界交易已取消
        /// 
        ///  -1: 退款失敗，查詢交易狀態失敗，發送訊息通知生活工場
        ///  
        /// -11: 已授權放棄失敗，執行失敗，發送訊息通知生活工場
        /// -12: 已授權放棄失敗，請求失敗，發送訊息通知生活工場
        /// -13: 已授權放棄失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -14: 已授權放棄失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -16: 已授權放棄失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -17: 已授權放棄失敗，response is null，發送訊息通知生活工場
        /// 
        /// -21: 要關帳取消關帳失敗，執行失敗，發送訊息通知生活工場
        /// -22: 要關帳取消關帳失敗，請求失敗，發送訊息通知生活工場
        /// -23: 要關帳取消關帳失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -24: 要關帳取消關帳失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -26: 要關帳取消關帳失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -27: 要關帳取消關帳失敗，response is null，發送訊息通知生活工場
        /// 
        /// -31: 要關帳取消關帳後放棄失敗，執行失敗，發送訊息通知生活工場
        /// -32: 要關帳取消關帳後放棄失敗，請求失敗，發送訊息通知生活工場
        /// -33: 要關帳取消關帳後放棄失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -34: 要關帳取消關帳後放棄失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -36: 要關帳取消關帳後放棄失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -37: 要關帳取消關帳後放棄失敗，response is null，發送訊息通知生活工場
        /// 
        /// -41: 已關帳退刷失敗，執行失敗，發送訊息通知生活工場
        /// -42: 已關帳退刷失敗，請求失敗，發送訊息通知生活工場
        /// -43: 已關帳退刷失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -44: 已關帳退刷失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -46: 已關帳退刷失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -47: 已關帳退刷失敗，response is null，發送訊息通知生活工場
        /// 
        /// -98: 發生錯誤 
        /// -99: 參數錯誤
        /// </returns>
        public async Task<int> FullRefund(Order order)
        {
            List<string> mailList = NotifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            var u = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
            if (order == null || order.PaymentMethod != (int)OrderPaymentMethod.EcPay)
            {
                return -99;
            }
            try
            {
                DateTime now = DateTime.Now;
                // 1. 查詢綠界付款資訊
                long orderId = order.Id;
                Order oriOrder = new Order();
                if (order.TransactionType != (int)OrderTransactionType.Sale)
                {
                    oriOrder = _orderRepository.Query().Where(x => x.OrderNo.Equals(order.FirstOrderNo)).FirstOrDefault();
                    if (oriOrder != null)
                    {
                        orderId = oriOrder.Id;
                    }
                }
                OrderEcpay ecpay = _orderEcpayRepository.Query().Where(x => x.OrderId == orderId && x.Status == 1 && !string.IsNullOrEmpty(x.TradeNo))
                        .OrderBy(x => x.TradeCount).FirstOrDefault();
                if (ecpay == null)
                {
                    return 1;
                }
                // 2. 查詢付款狀態
                var tradeStatus = await AioQueryTrade(ecpay.CreditRefundId, ecpay.CreditAmount ?? 0);
                if (!tradeStatus.Success)
                {
                    string smsContent = "";
                    string mailTitle = "";
                    string mailContent = "";
                    if (order.TransactionType == (int)OrderTransactionType.Sale)
                    {
                        smsContent = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                        $"退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{tradeStatus.Error}。";
                        mailTitle = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗";
                        mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                               $"Email：{u.Email ?? "(無)"}<br>訂單金額：{order.TotalProductAmount}<br>使用點數：{order.TotalMilitaryPoints}<br>付款金額：{order.TotalPayment}<br>付款方式：信用卡<br>" +
                                               $"【退款資訊】<br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                               $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息： {tradeStatus.Error}</div>";
                    }
                    else
                    {
                        smsContent = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{order.OrderNo}]退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                        $"退貨單編號：{order.OrderNo} ，退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{tradeStatus.Error}。";
                        mailTitle = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],信用卡 全額退款 失敗";
                        mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                               $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                               $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                               $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息： {tradeStatus.Error}</div>";
                    }

                    // 通知生活工場
                    bool isPush = false;
                    bool isSms = false;
                    bool isEmail = true;
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_TRADE_STATUS_FAILURE)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isPush = config.IsPush;
                        isSms = config.IsSms;
                        isEmail = config.IsEmail;
                    }

                    MessageSendLog mslSms = new MessageSendLog();
                    mslSms.IsPush = false;
                    mslSms.IsSms = true;
                    mslSms.IsEmail = false;
                    mslSms.Content = smsContent;
                    mslSms.UserId = order.CustomerId;
                    mslSms.PhoneNumber = NotifyPhone;
                    mslSms.IsRightNow = true;
                    mslList.Add(mslSms);

                    for (int i = 0; i < mailList.Count; i++)
                    {
                        MessageSendLog msl = new MessageSendLog();
                        msl.IsPush = false;
                        msl.IsSms = false;
                        msl.IsEmail = true;
                        msl.IsHtml = true;
                        msl.Title = mailTitle;
                        msl.Content = mailContent;
                        msl.UserId = order.CustomerId;
                        msl.Email = mailList[i];
                        msl.IsRightNow = true;
                        mslList.Add(msl);
                    }
                    _messageSendLogRepository.AddRange(mslList);
                    _messageSendLogRepository.SaveChanges();

                    return -1;
                }
                Tuple<int, string> actionResult;
                int res = 0;
                string message = string.Empty;
                tradeStatus.Value.MerchantTradeNo = ecpay.MerchantTradeNo;
                tradeStatus.Value.TradeNo = ecpay.TradeNo;
                switch (tradeStatus.Value.Status)
                {
                    case EcpayTradeStatus.Unauthorized:
                        return 2;
                    case EcpayTradeStatus.Canceled:
                        return 3;
                    case EcpayTradeStatus.Authorized:
                    case EcpayTradeStatus.OperationCanceled:
                        actionResult = await AioCreditDoAction(orderId, tradeStatus.Value, EcpayCreditAction.GiveUp, tradeStatus.Value.Amount);
                        if (actionResult.Item1 == 0)
                        {
                            // 退款成功通知
                            User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                            string OrderNo = order.TransactionType == (int)OrderTransactionType.Sale ? order.OrderNo : order.FirstOrderNo;

                            bool isPush = true;
                            bool isSms = true;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_SUCCESS)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = isPush,
                                IsSms = isSms,
                                IsEmail = isEmail,
                                Type = 3,
                                Title = $"訂單編號{OrderNo}退款成功通知",
                                Content = $"訂單編號 {OrderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 全額退款。",
                                UserId = order.CustomerId,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={OrderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={OrderNo}"
                            };
                            _messageSendLogRepository.Add(msl);

                            // 現金付款紀錄
                            PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                            {
                                UserId = order.CustomerId,
                                AdjustmentTime = DateTime.Now,
                                OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                IsAdd = true,
                                AdjustmentMemo = null,
                                OrderNo = OrderNo,
                                AdjustmentPayment = Math.Abs(tradeStatus.Value.Amount),
                                LatestUpdatedById = null,
                                LatestUpdatedOn = null,
                                PaymentMethod = (int)OrderPaymentMethod.EcPay
                            };
                            _paymentAdjustmentRecordRepository.Add(par);
                            await _paymentAdjustmentRecordRepository.SaveChangesAsync();
                            _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                            return 0;
                        }
                        else
                        {
                            // 通知生活工場
                            switch (actionResult.Item1)
                            {
                                case -1:
                                    res = -11;
                                    message = "已授權交易放棄授權執行失敗，" + actionResult.Item2;
                                    break;
                                case -2:
                                    res = -12;
                                    message = "已授權交易放棄授權請求失敗，" + actionResult.Item2;
                                    break;
                                case -3:
                                    res = -13;
                                    message = "已授權交易放棄授權請求失敗，Data 解析錯誤";
                                    break;
                                case -4:
                                    res = -14;
                                    message = "已授權交易放棄授權，綠界回傳格式錯誤";
                                    break;
                                case -6:
                                    res = -16;
                                    message = "已授權交易放棄授權，請求失敗";
                                    break;
                                case -7:
                                    res = -17;
                                    message = "已授權交易放棄授權，請求失敗";
                                    break;
                                case -9:
                                    return -99;
                                default:
                                    return -98;
                            }
                            string smsContent = "";
                            string mailTitle = "";
                            string mailContent = "";
                            if (order.TransactionType == (int)OrderTransactionType.Sale)
                            {
                                // 取消訂單
                                smsContent = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                $"退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                mailTitle = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗";
                                mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                       $"Email：{u.Email ?? "(無)"}<br>訂單金額：{order.TotalProductAmount}<br>使用點數：{order.TotalMilitaryPoints}<br>付款金額：{order.TotalPayment}<br>付款方式：信用卡<br>" +
                                                       $"【退款資訊】<br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                       $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息：{message}</div>";
                            }
                            else
                            {
                                // 退貨
                                smsContent = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{order.OrderNo}]退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                $"退貨單編號：{order.OrderNo} ，退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                mailTitle = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],信用卡 全額退款 失敗";
                                mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                       $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                                       $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                       $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息： {message}</div>";
                            }
                            bool isPush = false;
                            bool isSms = false;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_FAILURE)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog mslSms = new MessageSendLog();
                            mslSms.IsPush = false;
                            mslSms.IsSms = true;
                            mslSms.IsEmail = false;
                            mslSms.Content = smsContent;
                            mslSms.UserId = order.CustomerId;
                            mslSms.PhoneNumber = NotifyPhone;
                            mslSms.IsRightNow = true;
                            mslSms.CreatedOn = DateTime.Now;
                            mslList.Add(mslSms);

                            for (int i = 0; i < mailList.Count; i++)
                            {
                                MessageSendLog msl = new MessageSendLog();
                                msl.IsPush = false;
                                msl.IsSms = false;
                                msl.IsEmail = true;
                                msl.IsHtml = true;
                                msl.Title = mailTitle;
                                msl.Content = mailContent;
                                msl.UserId = order.CustomerId;
                                msl.Email = mailList[i];
                                msl.IsRightNow = true;
                                msl.CreatedOn = DateTime.Now;
                                mslList.Add(msl);
                            }
                            _messageSendLogRepository.AddRange(mslList);
                            _messageSendLogRepository.SaveChanges();

                            return res;
                        }
                    case EcpayTradeStatus.ToBeCaptured:
                        actionResult = await AioCreditDoAction(orderId, tradeStatus.Value, EcpayCreditAction.Cancel, tradeStatus.Value.ClsAmt);
                        if (actionResult.Item1 == 0)
                        {
                            actionResult = await AioCreditDoAction(orderId, tradeStatus.Value, EcpayCreditAction.GiveUp, tradeStatus.Value.Amount);
                            if (actionResult.Item1 == 0)
                            {
                                // 退款成功通知
                                User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                                string OrderNo = order.TransactionType == (int)OrderTransactionType.Sale ? order.OrderNo : order.FirstOrderNo;

                                bool isPush = true;
                                bool isSms = true;
                                bool isEmail = true;
                                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_SUCCESS)).FirstOrDefaultAsync();
                                if (config != null)
                                {
                                    isPush = config.IsPush;
                                    isSms = config.IsSms;
                                    isEmail = config.IsEmail;
                                }
                                MessageSendLog msl = new MessageSendLog()
                                {
                                    IsPush = isPush,
                                    IsSms = isSms,
                                    IsEmail = isEmail,
                                    Type = 3,
                                    Title = $"訂單編號{OrderNo}退款成功通知",
                                    Content = $"訂單編號 {OrderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 全額退款。",
                                    UserId = order.CustomerId,
                                    Email = user.Email,
                                    PhoneNumber = user.PhoneNumber,
                                    IsRightNow = true,
                                    CreatedOn = DateTime.Now,
                                    AppNoticeUrl = $"/member/order/detail?orderNo={OrderNo}",
                                    ClickUrl = $"/member/order/detail?orderNo={OrderNo}"
                                };
                                _messageSendLogRepository.Add(msl);

                                // 現金付款紀錄
                                PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                                {
                                    UserId = order.CustomerId,
                                    AdjustmentTime = DateTime.Now,
                                    OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                    IsAdd = true,
                                    AdjustmentMemo = null,
                                    OrderNo = OrderNo,
                                    AdjustmentPayment = Math.Abs(tradeStatus.Value.Amount),
                                    LatestUpdatedById = null,
                                    LatestUpdatedOn = null,
                                    PaymentMethod = (int)OrderPaymentMethod.EcPay
                                };
                                _paymentAdjustmentRecordRepository.Add(par);
                                await _paymentAdjustmentRecordRepository.SaveChangesAsync();
                                _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                                return 0;
                            }
                            else
                            {
                                // 通知生活工場
                                switch (actionResult.Item1)
                                {
                                    case -1:
                                        res = -31;
                                        message = "要關帳取消關帳後放棄授權執行失敗，" + actionResult.Item2;
                                        break;
                                    case -2:
                                        res = -32;
                                        message = "要關帳取消關帳後放棄授權請求失敗，" + actionResult.Item2;
                                        break;
                                    case -3:
                                        res = -33;
                                        message = "要關帳取消關帳後放棄授權請求失敗，Data 解析錯誤";
                                        break;
                                    case -4:
                                        res = -34;
                                        message = "要關帳取消關帳後放棄授權，綠界回傳格式錯誤";
                                        break;
                                    case -6:
                                        res = -36;
                                        message = "要關帳取消關帳後放棄授權，請求失敗";
                                        break;
                                    case -7:
                                        res = -37;
                                        message = "要關帳取消關帳後放棄授權，請求失敗";
                                        break;
                                    case -9:
                                        return -99;
                                    default:
                                        return -98;
                                }
                                string smsContent = "";
                                string mailTitle = "";
                                string mailContent = "";
                                if (order.TransactionType == (int)OrderTransactionType.Sale)
                                {
                                    smsContent = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                    $"退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                    mailTitle = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗";
                                    mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                           $"Email：{u.Email ?? "(無)"}<br>訂單金額：{order.TotalProductAmount}<br>使用點數：{order.TotalMilitaryPoints}<br>付款金額：{order.TotalPayment}<br>付款方式：信用卡<br>" +
                                                           $"【退款資訊】<br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                           $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息：{message}</div>";
                                }
                                else
                                {
                                    smsContent = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{order.OrderNo}]退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                    $"退貨單編號：{order.OrderNo} ，退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                    mailTitle = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],信用卡 全額退款 失敗";
                                    mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                           $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                                           $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                           $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息： {message}</div>";
                                }
                                bool isPush = false;
                                bool isSms = false;
                                bool isEmail = true;
                                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_FAILURE)).FirstOrDefaultAsync();
                                if (config != null)
                                {
                                    isPush = config.IsPush;
                                    isSms = config.IsSms;
                                    isEmail = config.IsEmail;
                                }

                                MessageSendLog mslSms = new MessageSendLog();
                                mslSms.IsPush = false;
                                mslSms.IsSms = true;
                                mslSms.IsEmail = false;
                                mslSms.Content = smsContent;
                                mslSms.UserId = order.CustomerId;
                                mslSms.PhoneNumber = NotifyPhone;
                                mslSms.IsRightNow = true;
                                mslSms.CreatedOn = DateTime.Now;
                                mslList.Add(mslSms);

                                for (int i = 0; i < mailList.Count; i++)
                                {
                                    MessageSendLog msl = new MessageSendLog();
                                    msl.IsPush = false;
                                    msl.IsSms = false;
                                    msl.IsEmail = true;
                                    msl.IsHtml = true;
                                    msl.Title = mailTitle;
                                    msl.Content = mailContent;
                                    msl.UserId = order.CustomerId;
                                    msl.Email = mailList[i];
                                    msl.IsRightNow = true;
                                    msl.CreatedOn = DateTime.Now;
                                    mslList.Add(msl);
                                }
                                _messageSendLogRepository.AddRange(mslList);
                                _messageSendLogRepository.SaveChanges();

                                return res;
                            }
                        }
                        else
                        {
                            // 通知生活工場
                            switch (actionResult.Item1)
                            {
                                case -1:
                                    res = -21;
                                    message = "要關帳取消關帳執行失敗，" + actionResult.Item2;
                                    break;
                                case -2:
                                    res = -22;
                                    message = "要關帳取消關帳請求失敗，" + actionResult.Item2;
                                    break;
                                case -3:
                                    res = -23;
                                    message = "要關帳取消關帳請求失敗，Data 解析錯誤";
                                    break;
                                case -4:
                                    res = -24;
                                    message = "要關帳取消關帳，綠界回傳格式錯誤";
                                    break;
                                case -6:
                                    res = -26;
                                    message = "要關帳取消關帳，請求失敗";
                                    break;
                                case -7:
                                    res = -27;
                                    message = "要關帳取消關帳，請求失敗";
                                    break;
                                case -9:
                                    return -99;
                                default:
                                    return -98;
                            }
                            string smsContent = "";
                            string mailTitle = "";
                            string mailContent = "";
                            if (order.TransactionType == (int)OrderTransactionType.Sale)
                            {
                                smsContent = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                $"退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                mailTitle = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗";
                                mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                       $"Email：{u.Email ?? "(無)"}<br>訂單金額：{order.TotalProductAmount}<br>使用點數：{order.TotalMilitaryPoints}<br>付款金額：{order.TotalPayment}<br>付款方式：信用卡<br>" +
                                                       $"【退款資訊】<br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                       $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息：{message}</div>";
                            }
                            else
                            {
                                smsContent = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{order.OrderNo}]退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                $"退貨單編號：{order.OrderNo} ，退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                mailTitle = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],信用卡 全額退款 失敗";
                                mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                       $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                                       $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                       $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息： {message}</div>";
                            }
                            bool isPush = false;
                            bool isSms = false;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_FAILURE)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog mslSms = new MessageSendLog();
                            mslSms.IsPush = false;
                            mslSms.IsSms = true;
                            mslSms.IsEmail = false;
                            mslSms.Content = smsContent;
                            mslSms.UserId = order.CustomerId;
                            mslSms.PhoneNumber = NotifyPhone;
                            mslSms.IsRightNow = true;
                            mslSms.CreatedOn = DateTime.Now;
                            mslList.Add(mslSms);

                            for (int i = 0; i < mailList.Count; i++)
                            {
                                MessageSendLog msl = new MessageSendLog();
                                msl.IsPush = false;
                                msl.IsSms = false;
                                msl.IsEmail = true;
                                msl.IsHtml = true;
                                msl.Title = mailTitle;
                                msl.Content = mailContent;
                                msl.UserId = order.CustomerId;
                                msl.Email = mailList[i];
                                msl.IsRightNow = true;
                                msl.CreatedOn = DateTime.Now;
                                mslList.Add(msl);
                            }
                            _messageSendLogRepository.AddRange(mslList);
                            _messageSendLogRepository.SaveChanges();
                            return res;
                        }
                    case EcpayTradeStatus.Captured:
                        actionResult = await AioCreditDoAction(orderId, tradeStatus.Value, EcpayCreditAction.Refund, tradeStatus.Value.Amount);
                        if (actionResult.Item1 == 0)
                        {
                            // 退款成功通知
                            User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                            string OrderNo = order.TransactionType == (int)OrderTransactionType.Sale ? order.OrderNo : order.FirstOrderNo;

                            bool isPush = true;
                            bool isSms = true;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_SUCCESS)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = isPush,
                                IsSms = isSms,
                                IsEmail = isEmail,
                                Type = 3,
                                Title = $"訂單編號{OrderNo}退款成功通知",
                                Content = $"訂單編號 {OrderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 全額退款。",
                                UserId = order.CustomerId,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={OrderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={OrderNo}"
                            };
                            _messageSendLogRepository.Add(msl);

                            // 現金付款紀錄
                            PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                            {
                                UserId = order.CustomerId,
                                AdjustmentTime = DateTime.Now,
                                OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                IsAdd = true,
                                AdjustmentMemo = null,
                                OrderNo = OrderNo,
                                AdjustmentPayment = Math.Abs(tradeStatus.Value.Amount),
                                LatestUpdatedById = null,
                                LatestUpdatedOn = null,
                                PaymentMethod = (int)OrderPaymentMethod.EcPay
                            };
                            _paymentAdjustmentRecordRepository.Add(par);
                            await _paymentAdjustmentRecordRepository.SaveChangesAsync();
                            _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                            return 0;
                        }
                        else
                        {
                            // 通知生活工場
                            switch (actionResult.Item1)
                            {
                                case -1:
                                    res = -41;
                                    message = "已關帳交易退刷執行失敗，" + actionResult.Item2;
                                    break;
                                case -2:
                                    res = -42;
                                    message = "已關帳交易退刷請求失敗，" + actionResult.Item2;
                                    break;
                                case -3:
                                    res = -43;
                                    message = "已關帳交易退刷請求失敗，Data 解析錯誤";
                                    break;
                                case -4:
                                    res = -44;
                                    message = "已關帳交易退刷，綠界回傳格式錯誤";
                                    break;
                                case -6:
                                    res = -46;
                                    message = "已關帳交易退刷，請求失敗";
                                    break;
                                case -7:
                                    res = -47;
                                    message = "已關帳交易退刷，請求失敗";
                                    break;
                                case -9:
                                    return -99;
                                default:
                                    return -98;
                            }

                            string smsContent = "";
                            string mailTitle = "";
                            string mailContent = "";
                            if (order.TransactionType == (int)OrderTransactionType.Sale)
                            {
                                smsContent = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                $"退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                mailTitle = $"訂單編號[{order.FirstOrderNo}]取消訂單,信用卡 全額退款 失敗";
                                mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                       $"Email：{u.Email ?? "(無)"}<br>訂單金額：{order.TotalProductAmount}<br>使用點數：{order.TotalMilitaryPoints}<br>付款金額：{order.TotalPayment}<br>付款方式：信用卡<br>" +
                                                       $"【退款資訊】<br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                       $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息：{message}</div>";
                            }
                            else
                            {
                                smsContent = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{order.OrderNo}]退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                                $"退貨單編號：{order.OrderNo} ，退款金額：{order.TotalPayment}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{message}。";
                                mailTitle = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],信用卡 全額退款 失敗";
                                mailContent = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                       $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                                       $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{order.TotalPayment}<br>退款方式：信用卡<br>" +
                                                       $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息： {message}</div>";
                            }
                            bool isPush = false;
                            bool isSms = false;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.FULL_REFUND_FAILURE)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog mslSms = new MessageSendLog();
                            mslSms.IsPush = false;
                            mslSms.IsSms = true;
                            mslSms.IsEmail = false;
                            mslSms.Content = smsContent;
                            mslSms.UserId = order.CustomerId;
                            mslSms.PhoneNumber = NotifyPhone;
                            mslSms.IsRightNow = true;
                            mslSms.CreatedOn = DateTime.Now;
                            mslList.Add(mslSms);

                            for (int i = 0; i < mailList.Count; i++)
                            {
                                MessageSendLog msl = new MessageSendLog();
                                msl.IsPush = false;
                                msl.IsSms = false;
                                msl.IsEmail = true;
                                msl.IsHtml = true;
                                msl.Title = mailTitle;
                                msl.Content = mailContent;
                                msl.UserId = order.CustomerId;
                                msl.Email = mailList[i];
                                msl.IsRightNow = true;
                                msl.CreatedOn = DateTime.Now;
                                mslList.Add(msl);
                            }
                            _messageSendLogRepository.AddRange(mslList);
                            _messageSendLogRepository.SaveChanges();
                            return res;
                        }
                    default:
                        // 不會來這
                        return -98;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"OrderNo:{order.OrderNo} FullRefund has error.");
                return -98;
            }
        }

        // 部份退:
        //   已授權: 先進行請款關作業 (Action=C)，接著進行[退刷] (Action=R)
        //          啟用自動關帳，無法執行自動關帳，直接通知生活
        //   要關帳: 執行[退刷] (Action=R)
        //          啟用自動關帳，會直接變已關帳
        //   已關帳: 執行[退刷] (Action=R)
        /// <summary>
        /// 部分退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundAmount"></param>
        /// <returns>
        ///   0: 退款成功，通知購買人
        ///   1: 無須退款，查無綠界付款成功紀錄
        ///   2: 無須退款，此筆交易銀行未授權
        ///   3: 無須退款，綠界交易已取消
        /// 
        ///  -1: 退款失敗，查詢交易狀態失敗，發送訊息通知生活工場
        ///  
        /// -10: 已授權退刷失敗，開啟綠界自動關帳，無法用API關帳
        ///      退貨: 寫入排程等待自動關帳後再執行
        ///      排程: 發送訊息通知生活工場
        /// 
        /// -11: 已授權關帳失敗，執行失敗，發送訊息通知生活工場
        /// -12: 已授權關帳失敗，請求失敗，發送訊息通知生活工場
        /// -13: 已授權關帳失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -14: 已授權關帳失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -16: 已授權關帳失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -17: 已授權關帳失敗，response is null，發送訊息通知生活工場
        /// 
        /// -21: 已授權關帳後退刷失敗，執行失敗，發送訊息通知生活工場
        /// -22: 已授權關帳後退刷失敗，請求失敗，發送訊息通知生活工場
        /// -23: 已授權關帳後退刷失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -24: 已授權關帳後退刷失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -26: 已授權關帳後退刷失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -27: 已授權關帳後退刷失敗，response is null，發送訊息通知生活工場
        /// 
        /// -31: 要關帳退刷失敗，執行失敗，發送訊息通知生活工場
        /// -32: 要關帳退刷失敗，請求失敗，發送訊息通知生活工場
        /// -33: 要關帳退刷失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -34: 要關帳退刷失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -36: 要關帳退刷失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -37: 要關帳退刷失敗，response is null，發送訊息通知生活工場
        /// 
        /// -41: 已關帳退刷失敗，執行失敗，發送訊息通知生活工場
        /// -42: 已關帳退刷失敗，請求失敗，發送訊息通知生活工場
        /// -43: 已關帳退刷失敗，Data 解析錯誤，發送訊息通知生活工場
        /// -44: 已關帳退刷失敗，綠界回傳格式錯誤，發送訊息通知生活工場
        /// -46: 已關帳退刷失敗，請求失敗，StatusCode != 2xx，發送訊息通知生活工場
        /// -47: 已關帳退刷失敗，response is null，發送訊息通知生活工場
        /// 
        /// -98: 發生錯誤 
        /// -99: 參數錯誤
        /// </returns>
        public async Task<int> PartialRefund(Order order, int refundAmount, bool fromQueue = false)
        {
            List<string> mailList = NotifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            var u = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
            Order oriOrder = new Order();
            if (order == null || order.PaymentMethod != (int)OrderPaymentMethod.EcPay || refundAmount <= 0)
            {
                return -99;
            }
            // 1. 查詢綠界付款資訊
            long orderId = order.Id;
            if (order.TransactionType != (int)OrderTransactionType.Sale)
            {
                oriOrder = _orderRepository.Query().Where(x => x.OrderNo.Equals(order.FirstOrderNo)).FirstOrDefault();
                if (oriOrder != null)
                {
                    orderId = oriOrder.Id;
                }
            }
            OrderEcpay ecpay = _orderEcpayRepository.Query().Where(x => x.OrderId == orderId && x.Status == 1 && !string.IsNullOrEmpty(x.TradeNo))
                    .OrderBy(x => x.TradeCount).FirstOrDefault();
            if (ecpay == null)
            {
                return 1;
            }
            DateTime now = DateTime.Now;
            // 2. 查詢付款狀態
            var tradeStatus = await AioQueryTrade(ecpay.CreditRefundId, ecpay.CreditAmount ?? 0);
            if (!tradeStatus.Success)
            {
                // 通知生活工場
                bool isPush = false;
                bool isSms = false;
                bool isEmail = true;
                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PARTIAL_REFUND_TRADE_STATUS_FAILURE)).FirstOrDefaultAsync();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }

                MessageSendLog mslSms = new MessageSendLog();
                mslSms.IsPush = false;
                mslSms.IsSms = true;
                mslSms.IsEmail = false;
                mslSms.Content = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{order.OrderNo}]退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber}，" +
                    $"退貨單編號：{order.OrderNo} ，退款金額：{refundAmount}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，查詢交易狀態失敗，錯誤訊息：{tradeStatus.Error}。";
                mslSms.UserId = u.Id;
                mslSms.PhoneNumber = NotifyPhone;
                mslSms.IsRightNow = true;
                mslList.Add(mslSms);

                for (int i = 0; i < mailList.Count; i++)
                {
                    MessageSendLog msl = new MessageSendLog();
                    msl.IsPush = false;
                    msl.IsSms = false;
                    msl.IsEmail = true;
                    msl.IsHtml = true;
                    msl.Title = $"訂單編號[{order.FirstOrderNo}],信用卡 部分退款 失敗";
                    msl.Content = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                           $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                           $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{refundAmount}<br>退款方式：信用卡<br>" +
                                           $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息： {tradeStatus.Error}</div>";
                    msl.UserId = order.CustomerId;
                    msl.Email = mailList[i];
                    msl.IsRightNow = true;
                    mslList.Add(msl);
                }
                _messageSendLogRepository.AddRange(mslList);
                _messageSendLogRepository.SaveChanges();

                return -1;
            }
            Tuple<int, string> actionResult;
            int res = 0;
            string message = string.Empty;
            tradeStatus.Value.MerchantTradeNo = ecpay.MerchantTradeNo;
            tradeStatus.Value.TradeNo = ecpay.TradeNo;
            switch (tradeStatus.Value.Status)
            {
                case EcpayTradeStatus.Unauthorized:
                    return 2;
                case EcpayTradeStatus.Canceled:
                    return 3;
                case EcpayTradeStatus.Authorized:
                case EcpayTradeStatus.OperationCanceled:
                    // 有開自動關帳
                    if (AutoCloseAccount)
                    {
                        // 排程執行，發送訊息通知生活工場
                        if (fromQueue)
                        {
                            bool isPush = false;
                            bool isSms = false;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PARTIAL_REFUND_FAILURE)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog mslSms = new MessageSendLog();
                            mslSms.IsPush = false;
                            mslSms.IsSms = true;
                            mslSms.IsEmail = false;
                            mslSms.Content = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{order.OrderNo}]部分退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                $"退貨單編號：{order.OrderNo} ，退款金額：{refundAmount}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，交易尚未關帳，無法部分退費。";
                            mslSms.UserId = u.Id;
                            mslSms.PhoneNumber = NotifyPhone;
                            mslSms.IsRightNow = true;
                            mslSms.CreatedOn = DateTime.Now;
                            mslList.Add(mslSms);

                            for (int i = 0; i < mailList.Count; i++)
                            {
                                MessageSendLog msl = new MessageSendLog();
                                msl.IsPush = false;
                                msl.IsSms = false;
                                msl.IsEmail = true;
                                msl.IsHtml = true;
                                msl.Title = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],信用卡 部分退款 失敗";
                                msl.Content = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                          $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                          $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{refundAmount}<br>退款方式：信用卡<br>" +
                                          $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息：交易尚未關帳，無法部分退費。</div>";
                                msl.UserId = order.CustomerId;
                                msl.Email = mailList[i];
                                msl.IsRightNow = true;
                                msl.CreatedOn = DateTime.Now;
                                mslList.Add(msl);
                            }
                            _messageSendLogRepository.AddRange(mslList);
                            _messageSendLogRepository.SaveChanges();
                        }
                        // 不是排程，寫入排程等待自動關帳後再執行
                        else
                        {
                            EcpayPartialRefundQueue queue = new EcpayPartialRefundQueue()
                            {
                                OrderId = order.Id,
                                RefundAmount = refundAmount,
                                PaymentTime = order.PaymentTime,
                                CreatedOn = DateTime.Now
                            };
                            _ecpayPartialRefundQueueRepository.Add(queue);
                            await _ecpayPartialRefundQueueRepository.SaveChangesAsync();
                        }
                        return -10;
                    }
                    else
                    {
                        actionResult = await AioCreditDoAction(orderId, tradeStatus.Value, EcpayCreditAction.Close, refundAmount);
                        if (actionResult.Item1 == 0)
                        {
                            actionResult = await AioCreditDoAction(orderId, tradeStatus.Value, EcpayCreditAction.Refund, refundAmount);
                            if (actionResult.Item1 == 0)
                            {
                                // 退款成功通知
                                User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                                string OrderNo = order.TransactionType == (int)OrderTransactionType.Sale ? order.OrderNo : order.FirstOrderNo;

                                bool isPush = true;
                                bool isSms = true;
                                bool isEmail = true;
                                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PARTIAL_REFUND_SUCCESS)).FirstOrDefaultAsync();
                                if (config != null)
                                {
                                    isPush = config.IsPush;
                                    isSms = config.IsSms;
                                    isEmail = config.IsEmail;
                                }
                                MessageSendLog msl = new MessageSendLog()
                                {
                                    IsPush = isPush,
                                    IsSms = isSms,
                                    IsEmail = isEmail,
                                    Type = 3,
                                    Title = $"訂單編號{OrderNo}退款成功通知",
                                    Content = $"訂單編號 {OrderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 退款 {refundAmount}元。",
                                    UserId = order.CustomerId,
                                    Email = user.Email,
                                    PhoneNumber = user.PhoneNumber,
                                    IsRightNow = true,
                                    CreatedOn = DateTime.Now,
                                    AppNoticeUrl = $"/member/order/detail?orderNo={OrderNo}",
                                    ClickUrl = $"/member/order/detail?orderNo={OrderNo}"
                                };
                                _messageSendLogRepository.Add(msl);

                                // 現金付款紀錄
                                PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                                {
                                    UserId = order.CustomerId,
                                    AdjustmentTime = DateTime.Now,
                                    OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                                    IsAdd = true,
                                    AdjustmentMemo = null,
                                    OrderNo = OrderNo,
                                    AdjustmentPayment = Math.Abs(refundAmount),
                                    LatestUpdatedById = null,
                                    LatestUpdatedOn = null,
                                    PaymentMethod = (int)OrderPaymentMethod.EcPay
                                };
                                _paymentAdjustmentRecordRepository.Add(par);
                                await _paymentAdjustmentRecordRepository.SaveChangesAsync();
                                _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                                return 0;
                            }
                            else
                            {
                                // 通知生活工場
                                switch (actionResult.Item1)
                                {
                                    case -1:
                                        res = -21;
                                        message = "已授權交易關帳後退刷執行失敗，" + actionResult.Item2;
                                        break;
                                    case -2:
                                        res = -22;
                                        message = "已授權交易關帳後退刷請求失敗，" + actionResult.Item2;
                                        break;
                                    case -3:
                                        res = -23;
                                        message = "已授權交易關帳後退刷請求失敗，Data 解析錯誤";
                                        break;
                                    case -4:
                                        res = -24;
                                        message = "已授權交易關帳後退刷，綠界回傳格式錯誤";
                                        break;
                                    case -6:
                                        res = -26;
                                        message = "已授權交易關帳後退刷，請求失敗";
                                        break;
                                    case -7:
                                        res = -27;
                                        message = "已授權交易關帳後退刷，請求失敗";
                                        break;
                                    case -9:
                                        return -99;
                                    default:
                                        return -98;
                                }

                                bool isPush = false;
                                bool isSms = false;
                                bool isEmail = true;
                                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PARTIAL_REFUND_FAILURE)).FirstOrDefaultAsync();
                                if (config != null)
                                {
                                    isPush = config.IsPush;
                                    isSms = config.IsSms;
                                    isEmail = config.IsEmail;
                                }


                                MessageSendLog msl = new MessageSendLog()
                                {
                                    IsPush = isPush,
                                    IsSms = isSms,
                                    IsEmail = isEmail,
                                    Type = 3,
                                    Title = $"訂單編號{order.OrderNo}綠界退費失敗",
                                    Content = $"訂單編號 {order.OrderNo} 於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 執行綠界部分退費 {refundAmount}元，{message}。",
                                    UserId = order.CustomerId,
                                    Email = NotifyEmail,
                                    IsRightNow = true,
                                    CreatedOn = DateTime.Now
                                };
                                _messageSendLogRepository.Add(msl);
                                await _messageSendLogRepository.SaveChangesAsync();
                                return res;
                            }
                        }
                        else
                        {
                            // 通知生活工場
                            switch (actionResult.Item1)
                            {
                                case -1:
                                    res = -31;
                                    message = "已授權交易關帳執行失敗，" + actionResult.Item2;
                                    break;
                                case -2:
                                    res = -32;
                                    message = "已授權交易關帳請求失敗，" + actionResult.Item2;
                                    break;
                                case -3:
                                    res = -33;
                                    message = "已授權交易關帳請求失敗，Data 解析錯誤";
                                    break;
                                case -4:
                                    res = -34;
                                    message = "已授權交易關帳，綠界回傳格式錯誤";
                                    break;
                                case -6:
                                    res = -36;
                                    message = "已授權交易關帳，請求失敗";
                                    break;
                                case -7:
                                    res = -37;
                                    message = "已授權交易關帳，請求失敗";
                                    break;
                                case -9:
                                    return -99;
                                default:
                                    return -98;
                            }

                            bool isPush = false;
                            bool isSms = false;
                            bool isEmail = true;
                            var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PARTIAL_REFUND_FAILURE)).FirstOrDefaultAsync();
                            if (config != null)
                            {
                                isPush = config.IsPush;
                                isSms = config.IsSms;
                                isEmail = config.IsEmail;
                            }
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = isPush,
                                IsSms = isSms,
                                IsEmail = isEmail,
                                Type = 3,
                                Title = $"訂單編號{order.OrderNo}綠界退費失敗",
                                Content = $"訂單編號 {order.OrderNo} 於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 執行綠界部分退費 {refundAmount}元，{message}。",
                                UserId = order.CustomerId,
                                Email = NotifyEmail,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now
                            };
                            _messageSendLogRepository.Add(msl);
                            await _messageSendLogRepository.SaveChangesAsync();
                            return res;
                        }
                    }
                case EcpayTradeStatus.ToBeCaptured:
                case EcpayTradeStatus.Captured:
                    actionResult = await AioCreditDoAction(orderId, tradeStatus.Value, EcpayCreditAction.Refund, refundAmount);
                    if (actionResult.Item1 == 0)
                    {
                        // 退款成功通知
                        User user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                        string OrderNo = order.TransactionType == (int)OrderTransactionType.Sale ? order.OrderNo : order.FirstOrderNo;

                        bool isPush = true;
                        bool isSms = true;
                        bool isEmail = true;
                        var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PARTIAL_REFUND_SUCCESS)).FirstOrDefaultAsync();
                        if (config != null)
                        {
                            isPush = config.IsPush;
                            isSms = config.IsSms;
                            isEmail = config.IsEmail;
                        }
                        MessageSendLog msl = new MessageSendLog()
                        {
                            IsPush = isPush,
                            IsSms = isSms,
                            IsEmail = isEmail,
                            Type = 3,
                            Title = $"訂單編號{OrderNo}退款成功通知",
                            Content = $"訂單編號 {OrderNo} 已於 {(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2} 退款 {refundAmount}元。",
                            UserId = order.CustomerId,
                            Email = user.Email,
                            PhoneNumber = user.PhoneNumber,
                            IsRightNow = true,
                            CreatedOn = DateTime.Now,
                            AppNoticeUrl = $"/member/order/detail?orderNo={OrderNo}",
                            ClickUrl = $"/member/order/detail?orderNo={OrderNo}"
                        };
                        _messageSendLogRepository.Add(msl);

                        // 現金付款紀錄
                        PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                        {
                            UserId = order.CustomerId,
                            AdjustmentTime = DateTime.Now,
                            OrderSource = order.OrderSource.HasValue ? order.OrderSource.Value : 1,
                            IsAdd = true,
                            AdjustmentMemo = null,
                            OrderNo = OrderNo,
                            AdjustmentPayment = Math.Abs(refundAmount),
                            LatestUpdatedById = null,
                            LatestUpdatedOn = null,
                            PaymentMethod = (int)OrderPaymentMethod.EcPay
                        };
                        _paymentAdjustmentRecordRepository.Add(par);
                        await _paymentAdjustmentRecordRepository.SaveChangesAsync();
                        _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                        return 0;
                    }
                    else
                    {
                        // 通知生活工場
                        switch (actionResult.Item1)
                        {
                            case -1:
                                res = -31;
                                message = "交易退刷執行失敗，" + actionResult.Item2;
                                break;
                            case -2:
                                res = -32;
                                message = "交易退刷請求失敗，" + actionResult.Item2;
                                break;
                            case -3:
                                res = -33;
                                message = "交易退刷請求失敗，Data 解析錯誤";
                                break;
                            case -4:
                                res = -34;
                                message = "交易退刷，綠界回傳格式錯誤";
                                break;
                            case -6:
                                res = -36;
                                message = "交易退刷，請求失敗";
                                break;
                            case -7:
                                res = -37;
                                message = "交易退刷，請求失敗";
                                break;
                            case -9:
                                return -99;
                            default:
                                return -98;
                        }
                        if (tradeStatus.Value.Status == EcpayTradeStatus.ToBeCaptured)
                        {
                            message = "要關帳" + message;
                        }
                        else
                        {
                            message = "已關帳" + message;
                            res -= 10;
                        }

                        bool isPush = false;
                        bool isSms = false;
                        bool isEmail = true;
                        var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.PARTIAL_REFUND_FAILURE)).FirstOrDefaultAsync();
                        if (config != null)
                        {
                            isPush = config.IsPush;
                            isSms = config.IsSms;
                            isEmail = config.IsEmail;
                        }
                        MessageSendLog mslSms = new MessageSendLog();
                        mslSms.IsPush = false;
                        mslSms.IsSms = true;
                        mslSms.IsEmail = false;
                        mslSms.Content = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}]部分退款失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber}，手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                            $"退貨單編號：{order.OrderNo} ，退款金額：{refundAmount}，退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}，錯誤訊息：{message}。";
                        mslSms.UserId = order.CustomerId;
                        mslSms.PhoneNumber = NotifyPhone;
                        mslSms.IsRightNow = true;
                        mslSms.CreatedOn = DateTime.Now;
                        mslList.Add(mslSms);

                        for (int i = 0; i < mailList.Count; i++)
                        {
                            MessageSendLog msl = new MessageSendLog();
                            msl.IsPush = false;
                            msl.IsSms = false;
                            msl.IsEmail = true;
                            msl.IsHtml = true;
                            msl.Title = $"訂單編號[{order.FirstOrderNo}],退貨單編號[{order.OrderNo}],信用卡 部分退款 失敗";
                            msl.Content = $"<div>【銷售資訊】<br> 訂單編號：{order.FirstOrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                         $"Email：{u.Email ?? "(無)"}<br>訂單金額：{oriOrder.TotalProductAmount}<br>使用點數：{oriOrder.TotalMilitaryPoints}<br>付款金額：{oriOrder.TotalPayment}<br>付款方式：信用卡<br>" +
                                         $"【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>退還點數：{order.TotalMilitaryPoints}<br>退款金額：{refundAmount}<br>退款方式：信用卡<br>" +
                                         $"退款時間：{(now.Year - 1911):D3}/{now.Month:D2}/{now.Day:D2} {now.Hour:D2}:{now.Minute:D2}:{now.Second:D2}<br>錯誤訊息：{message}</div>";
                            msl.UserId = order.CustomerId;
                            msl.Email = mailList[i];
                            msl.IsRightNow = true;
                            msl.CreatedOn = DateTime.Now;
                            mslList.Add(msl);
                        }
                        _messageSendLogRepository.AddRange(mslList);
                        _messageSendLogRepository.SaveChanges();
                        return res;
                    }
                default:
                    // 不會來這
                    return -98;
            }
        }

        public async Task<int> PartialRefund(EcpayPartialRefundQueue queue)
        {
            if (queue == null) return -99;

            Order order = await _orderRepository.Query().Where(x => x.Id == queue.OrderId).FirstOrDefaultAsync();
            if (order == null) return -99;
            int result = await PartialRefund(order, queue.RefundAmount, true);
            if (result < 0)
            {
                queue.Status = 2;
            }
            else
            {
                // 退款成功
                queue.Status = 1;
                order.RefundTime = DateTime.Now;
                bool check290 = _checkEcOrderReturnService.CheckReturnOrder(order);
                _logger.LogInformation($"EcPay退款成功，退貨單狀態變更為290：{(check290 ? "是" : "否")}");

                //// 查詢發票狀態
                //long orderId = order.Id;
                //if (order.TransactionType != (int)OrderTransactionType.Sale)
                //{
                //    Order oriOrder = _orderRepository.Query().Where(x => x.OrderNo.Equals(order.FirstOrderNo)).FirstOrDefault();
                //    if (oriOrder != null)
                //    {
                //        orderId = oriOrder.Id;
                //    }
                //}
                //OrderInvoice invoice = _orderInvoiceRepository.Query().Where(x => x.OrderId == orderId).OrderByDescending(x => x.Id).FirstOrDefault();
                //if (invoice != null && invoice.InvoiceStatus != 0)
                //{
                //    // 修改訂單主檔訂單狀態
                //    // 修改訂單明細狀態
                //    order.OrderStatus = (int)OrderStatusReturn.Complete;
                //    var opd = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                //    foreach (var dopd in opd)
                //    {
                //        dopd.LogisticsStatusCode = (int)OrderStatusReturn.Complete;
                //    }

                //    // 新增退貨訂單物流明細
                //    OrderLogisticsDetail orderLogistics = new OrderLogisticsDetail
                //    {
                //        OrderId = order.Id,
                //        LogisticsStatusCode = (int)OrderStatusReturn.Complete,
                //        LogisticsTime = DateTime.Now
                //    };
                //    _orderLogisticsDetailRepository.Add(orderLogistics);
                //}
            }
            queue.LatestUpdatedOn = DateTime.Now;
            await _ecpayPartialRefundQueueRepository.SaveChangesAsync();
            return 0;
        }

        public List<EcpayPartialRefundQueue> GetPartialRefundQueue()
        {
            DateTime autoCloseTimeStart = DateTime.Today.AddHours(AutoCloseTimeStartHour).AddMinutes(AutoCloseTimeStartMinute);
            DateTime autoCloseTimeEnd = DateTime.Today.AddHours(AutoCloseTimeEndHour).AddMinutes(AutoCloseTimeEndMinute);
            if (DateTime.Now < autoCloseTimeEnd)
            {
                autoCloseTimeStart = autoCloseTimeStart.AddDays(-1);
            }
            return _ecpayPartialRefundQueueRepository.Query().Where(x => x.Status == 0 && x.PaymentTime < autoCloseTimeStart).ToList();
        }

        public async void Test(string CreditRefundId, int CreditAmount)
        {
            await AioQueryTrade(CreditRefundId, CreditAmount);
        }
    }

    internal static class SHA256Encoder
    {
        /// <summary>
        /// 雜湊加密演算法物件。
        /// </summary>
        private static readonly HashAlgorithm Crypto = null;

        static SHA256Encoder()
        {
            SHA256Encoder.Crypto = new SHA256CryptoServiceProvider();
        }

        public static string Encrypt(string originalString)
        {
            byte[] source = Encoding.Default.GetBytes(originalString);//將字串轉為Byte[]
            byte[] crypto = SHA256Encoder.Crypto.ComputeHash(source);//進行SHA256加密
            string result = string.Empty;

            for (int i = 0; i < crypto.Length; i++)
            {
                result += crypto[i].ToString("X2");
            }

            return result.ToUpper();
        }
    }

    internal static class MD5Encoder
    {
        /// <summary>
        /// 雜湊加密演算法物件。
        /// </summary>
        private static readonly HashAlgorithm Crypto = null;

        static MD5Encoder()
        {
            MD5Encoder.Crypto = new MD5CryptoServiceProvider();
        }

        public static string Encrypt(string originalString)
        {
            byte[] byValue = Encoding.UTF8.GetBytes(originalString);
            byte[] byHash = MD5Encoder.Crypto.ComputeHash(byValue);

            StringBuilder stringBuilder = new StringBuilder();

            for (int i = 0; i < byHash.Length; i++)
            {
                //stringBuilder.Append(byHash[i].ToString("X2"));
                stringBuilder.Append(byHash[i].ToString("X").PadLeft(2, '0'));
            }

            return stringBuilder.ToString().ToUpper();
        }
    }
}
