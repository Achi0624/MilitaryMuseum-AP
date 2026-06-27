using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.ExternalApiService;


namespace SimplCommerce.Module.Core.Services
{
    public class InvoiceService : AbstractEcPayService, IInvoiceService
    {
        private readonly ILogger _logger;

        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderInvoice> _orderInvoiceRepo;
        private readonly IRepository<MessageSendLog> _messageSendLogRepo;
        private readonly IRepository<User> _userRepo;
        private readonly ICheckEcOrderReturnService _checkEcOrderReturnService;

        private readonly IHttpContextAccessor _httpContextAccessor;

        public InvoiceService(IConfiguration configuration, ILoggerFactory loggerFactory, IHttpContextAccessor httpContextAccessor,
            IRepository<Order> orderRepository, IRepository<OrderInvoice> orderInvoiceRepo, IRepository<MessageSendLog> messageSendLogRepo, IRepository<User> userRepo
            //, IEcOrderReturnService ecOrderReturnService
            , ICheckEcOrderReturnService checkEcOrderReturnService
            )
        {
            ServerUrl = configuration["config:einvoiceServerUrl"];
            MerchantID = configuration["config:einvoiceMerchantID"];
            HashKey = configuration["config:einvoiceHashKey"];
            HashIV = configuration["config:einvoiceHashIV"];
            NotifyEmail = configuration["config:WHNotifyEmail"];
            NotifyEmailF = configuration["config:WHNotifyEmailF"];
            NotifyPhone = configuration["config:WHNotifyPhone"];
            RetuenServerUrl = configuration["config:WebsiteScheme"] + configuration["config:WebsiteDomain"];
            _logger = loggerFactory.CreateLogger<InvoiceService>();

            _orderRepository = orderRepository;
            _orderInvoiceRepo = orderInvoiceRepo;
            _messageSendLogRepo = messageSendLogRepo;
            _userRepo = userRepo;
            _checkEcOrderReturnService = checkEcOrderReturnService;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        ///  開立發票
        /// </summary>
        /// <param name="form"></param>
        /// <param name="order"></param>
        /// <param name="detailList"></param>
        /// <param name="user"></param>
        /// <returns></returns>

        public async Task<Result<string>> SendInvoice(Order order, List<OrderProductDetail> detailList, User user)
        {
            DateTime rq;
            DateTime rp;
            OrderInvoice invoice = new OrderInvoice();
            if (!string.IsNullOrEmpty(order.OrderNo) && order.InvoiceType.HasValue && order.InvoiceType.Value != 0 && order.PaymentMethod > 0 && order.PaymentMethod < 5)
            {
                invoice.InvoiceNo = "";
                invoice.OrderId = order.Id;
                invoice.InvoiceStatus = InvoiceStatus.INVOICE_FAILED;
                string carriertype = "";
                string uniformNumbers = "";
                string donate = "";
                string phone = "";
                string email = "";
                phone = user.PhoneNumber;
                if (string.IsNullOrEmpty(phone))
                {
                    email = user.Email;
                }

                // 判斷發票類型
                if (order.InvoiceType == 3 || order.InvoiceType == 2 || order.InvoiceType == 5)
                {
                    // 如果載具號碼為空
                    if (string.IsNullOrEmpty(order.InvoiceMobileCarrierNumber))
                    {
                        // 使用綠界載具
                        carriertype = "1";
                    }
                    else
                    {
                        // 手機載具
                        carriertype = "3";
                    }
                    // 公司發票
                    if (order.InvoiceType == 2)
                    {
                        uniformNumbers = order.InvoiceUniformNumbers;
                    }
                    // 捐贈發票
                    if (order.InvoiceType == 5)
                    {
                        donate = order.InvoiceDonate;
                    }
                }
                int count = 1;
                var invoiceitemList = new List<InvoiceItem>();
                //訂單明細
                var groupByProduct = detailList.Where(d => d.DetailTotalPayment > 0).GroupBy(d => d.ProductBarCode).Select(x => new
                {
                    ProductBarCode = x.Key,
                    ProductName = x.FirstOrDefault().ProductName,
                    SalePrice = x.FirstOrDefault().SalePrice,
                    SaleQuantity = x.Sum(x => x.SaleQuantity),
                    DetailTotalPayment = x.Sum(x => x.DetailTotalPayment),
                });

                foreach (var detail in groupByProduct)
                {
                    //byte[] UTF8bytes = Encoding.UTF8.GetBytes(detail.ProductName);
                    //_logger.LogInformation($"UTF8bytes：{UTF8bytes.Length}");

                    var invoiceItem = new InvoiceItem
                    {
                        ItemSeq = count, // 商品序號
                        ItemName = detail.ProductName.Length > 24 ? detail.ProductName.Substring(0, 24) : detail.ProductName,
                        //ItemName = detail.ProductName,
                        ItemCount = detail.SaleQuantity,
                        ItemWord = "件",
                        ItemPrice = detail.SalePrice,
                        ItemTaxType = "1",
                        ItemAmount = detail.DetailTotalPayment,
                        ItemMark = ""
                    };
                    count++;
                    invoiceitemList.Add(invoiceItem);
                }

                // 如果有運費
                if (order.ShippingFee > 0)
                {
                    var shippingfee = new InvoiceItem
                    {
                        ItemSeq = count,
                        ItemName = "運費",
                        ItemCount = 1, // 商品數量
                        ItemWord = "件",    // 商品單位 
                        ItemPrice = order.ShippingFee, // 含稅金額
                        ItemTaxType = "1", // 應稅
                        ItemAmount = order.ShippingFee, //商品合計
                        ItemMark = ""
                    };
                    invoiceitemList.Add(shippingfee);
                }
                var data = new Dictionary<string, object>()
                {
                    { "MerchantID", MerchantID },
                    { "RelateNumber", order.OrderNo },
                    { "CustomerID", user.Id.ToString() }, // 客戶編號
                    { "CustomerIdentifier",  uniformNumbers}, // 統一編號
                    { "CustomerName", order.InvoiceTitle ?? "" },
                    { "CustomerAddr", "" }, // 客戶地址
                    { "CustomerPhone", phone }, //客戶手機
                    { "CustomerEmail", email },
                    { "ClearanceMark", "1" },
                    { "Print ", "0" },  // 發票皆不列印
                    { "Donation", !string.IsNullOrEmpty(donate) ? "1" : "0" },  // 是否捐贈
                    { "LoveCode", !string.IsNullOrEmpty(donate) ? donate : null }, // 捐贈碼
                    { "CarrierType", carriertype.Equals("") ? "1" : carriertype },
                    { "CarrierNum", order.InvoiceMobileCarrierNumber ?? "" },
                    { "TaxType", "1" },
                    { "SalesAmount", (int)order.InvoiceAmount },
                    { "InvoiceRemark",  "" },
                    { "InvType",  "07" }, // 一般稅額
                    { "vat",  "1" },  // 含稅
                    { "Items", invoiceitemList }

                };
                invoice.RequestData = JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });


                var formData = new Dictionary<string, object>() {
                    { "MerchantID", MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    }},
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                };
                invoice.InvoiceRequestJson = JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                invoice.CreatedOn = DateTime.Now;
                _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, formData:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/B2CInvoice/Issue";
                    System.Diagnostics.Debug.WriteLine(url);
                    rq = DateTime.Now;
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    rp = DateTime.Now;
                    int res = 0;
                    string invoiceno = null;
                    string invoicedate = null;
                    string randomNumber = null;
                    _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, response:{JsonConvert.SerializeObject(response, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            // 取得回傳參數
                            string strResult = await response.Content.ReadAsStringAsync();
                            invoice.InvoicResponseJson = strResult;
                            Dictionary<string, object> resp = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                            _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, ,strResult:{strResult}");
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
                                    _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, no data");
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
                                        _logger.LogInformation(e, $"OrderNo:{order.OrderNo} IssueInvoice, decrypt data error.");
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, decryptdata is empty.");
                                        }
                                        else
                                        {
                                            Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                            _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, decryptData:{respData}.");
                                            invoice.ResponseData = JsonConvert.SerializeObject(respData);
                                            long? RtnCode = null;
                                            if (respData.ContainsKey("RtnCode"))
                                            {
                                                RtnCode = (long)respData["RtnCode"];
                                            }
                                            if (RtnCode.HasValue && RtnCode.Value == 1)
                                            {

                                                res = 1;
                                                // 是否包含發票號碼
                                                if (respData.ContainsKey("InvoiceNo"))
                                                {
                                                    invoiceno = respData["InvoiceNo"] as string;
                                                    order.InvoiceNo = invoiceno;
                                                    order.InvoiceStatus = InvoiceStatus.ISSUE_INVOICE;

                                                    invoice.InvoiceStatus = InvoiceStatus.ISSUE_INVOICE;
                                                    invoice.InvoiceNo = invoiceno;
                                                    invoice.SalesAmount = order.InvoiceAmount;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, do not contain InvoiceNo");
                                                }
                                                // 是否包含發票時間
                                                if (respData.ContainsKey("InvoiceDate"))
                                                {
                                                    invoicedate = respData["InvoiceDate"] as string;
                                                    invoice.InvoiceDate = invoicedate;
                                                    if (DateTime.TryParseExact(invoicedate, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime invoicedatetime))
                                                    {
                                                        order.InvoiceTime = invoicedatetime;
                                                    }
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, do not contain InvoiceDate");
                                                }
                                                // 是否包含發票隨機碼
                                                if (respData.ContainsKey("RandomNumber"))
                                                {
                                                    randomNumber = respData["RandomNumber"] as string;
                                                    order.RandomNumber = randomNumber;
                                                    invoice.RandomNumber = randomNumber;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, do not contain RandomNumber");
                                                }

                                                if (!string.IsNullOrEmpty(invoiceno) && !string.IsNullOrEmpty(invoicedate) && !string.IsNullOrEmpty(randomNumber))
                                                {
                                                    //mail發票開立訊息
                                                    string emailContent = $"敬愛的{user.Nickname}袍澤您好，感謝您自{SimplConstants.EC_SYSTEM_NAME}購買商品，您的電子發票已開立。\r\n發票號碼：{invoiceno}\r\n隨機碼：{randomNumber}\r\n開立日期：{invoicedate}\r\n請至連結 查詢電子發票明細。\r\n請於發票期別期間前至7-ELEVEN ibon機台列印消費發票，如逾期將不得進行列印。\r\n※提醒您，若發票有開立統編或已歸戶載具，將無法透過超商多媒體機台列印。\r\n※操作步驟如下：\r\n於ibon機台點選「生活服務」>「電子發票」>「綠界科技」>「消費發票列印」(未兌獎)輸入發票號碼 & 隨機碼，確認後列印消費發票，或參考ibon發票列印服務介紹\r\n________________________________________\r\n※ 本信件為系統自動發送 ( 請勿回信 )。\r\n電子發票服務由 綠界科技ECPay 提供\r\n";
                                                    //推播發票開立訊息
                                                    string pushContent = $"感謝您自{SimplConstants.EC_SYSTEM_NAME}購買商品，您的電子發票已開立。\r\n發票號碼：{invoiceno}\r\n隨機碼：{randomNumber}\r\n開立日期：{invoicedate}\r\n";
                                                    //發票開立標題
                                                    string title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單編號{order.OrderNo}已開立發票";

                                                    // 發票開立成功通知user - Email
                                                    MessageSendLog msluserEmail = new MessageSendLog()
                                                    {
                                                        IsPush = false,
                                                        IsSms = false,
                                                        IsEmail = true,
                                                        Type = 3,
                                                        Title = title,
                                                        Content = emailContent,
                                                        UserId = order.CustomerId,
                                                        Email = user.Email,
                                                        //PhoneNumber =
                                                        IsRightNow = true,
                                                        CreatedOn = DateTime.Now,
                                                        AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                                        ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                                                    };
                                                    _messageSendLogRepo.Add(msluserEmail);

                                                    // 發票開立成功通知user - 推播
                                                    MessageSendLog msluserPush = new MessageSendLog()
                                                    {
                                                        IsPush = true,
                                                        IsSms = false,
                                                        IsEmail = false,
                                                        Type = 3,
                                                        Title = title,
                                                        Content = pushContent,
                                                        UserId = order.CustomerId,
                                                        Email = user.Email,
                                                        //PhoneNumber =
                                                        IsRightNow = true,
                                                        CreatedOn = DateTime.Now,
                                                        AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                                        ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                                                    };
                                                    _messageSendLogRepo.Add(msluserPush);

                                                    // 通知生活工場
                                                    MessageSendLog mslwh = new MessageSendLog()
                                                    {
                                                        IsPush = false,
                                                        IsSms = false,
                                                        IsEmail = true,
                                                        Type = 3,
                                                        Title = title,
                                                        Content = emailContent,
                                                        UserId = order.CustomerId,
                                                        Email = NotifyEmail,
                                                        //PhoneNumber =
                                                        IsRightNow = false,
                                                        IsCancel = false,
                                                        CreatedOn = DateTime.Now,
                                                    };
                                                    _messageSendLogRepo.Add(mslwh);
                                                    await _messageSendLogRepo.SaveChangesAsync();

                                                }
                                                _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, InvoiceNo:{respData["InvoiceNo"]}, InvoiceDate:{respData["InvoiceDate"]}, RandomNumber:{respData["RandomNumber"]}");
                                            }
                                            else
                                            {
                                                _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, RtnCode:{respData["RtnCode"]}, RtnMsg:{respData["RtnMsg"]}");
                                                // 傳送訊息給張經理(訂單編號、綠界開發票時間、綠界回覆時間
                                                MessageSendLog msl = new MessageSendLog()
                                                {
                                                    IsPush = false,
                                                    IsSms = true,
                                                    IsEmail = true,
                                                    Type = 3,
                                                    Title = $"訂單編號{order.OrderNo}發票開立失敗",
                                                    Content = $"訂單編號：{order.OrderNo}，於{rq}請綠界開立發票，綠界於{rp}回覆{respData["RtnMsg"]}。",
                                                    UserId = order.CustomerId,
                                                    Email = NotifyEmail,
                                                    //PhoneNumber =
                                                    IsRightNow = true,
                                                    CreatedOn = DateTime.Now,
                                                    ScheduledDate = DateTime.Now
                                                };
                                                _messageSendLogRepo.Add(msl);
                                                await _messageSendLogRepo.SaveChangesAsync();
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, TransCode:{resp["TransCode"]}, TransMsg:{resp["TransMsg"]}");
                                MessageSendLog msl = new MessageSendLog()
                                {
                                    IsPush = false,
                                    IsSms = true,
                                    IsEmail = true,
                                    Type = 3,
                                    Title = $"訂單編號{order.OrderNo}發票開立失敗",
                                    Content = $"訂單編號：{order.OrderNo}，於{rq}請綠界開立發票，綠界於{rp}回覆{resp["TransMsg"]}。",
                                    UserId = order.CustomerId,
                                    Email = NotifyEmail,
                                    //PhoneNumber = ,
                                    IsRightNow = true,
                                    CreatedOn = DateTime.Now,
                                    ScheduledDate = DateTime.Now
                                };
                                _messageSendLogRepo.Add(msl);
                                await _messageSendLogRepo.SaveChangesAsync();
                            }
                        }
                        else
                        {
                            _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, response code:{response.StatusCode}");
                            MessageSendLog msl = new MessageSendLog()
                            {
                                IsPush = false,
                                IsSms = true,
                                IsEmail = true,
                                Type = 3,
                                Title = $"訂單編號{order.OrderNo}發票開立失敗",
                                Content = $"訂單編號：{order.OrderNo}，於{rq}請綠界開立發票，綠界於{rp}回覆{response.StatusCode}。",
                                UserId = order.CustomerId,
                                Email = NotifyEmail,
                                //PhoneNumber = ,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                ScheduledDate = DateTime.Now
                            };
                            _messageSendLogRepo.Add(msl);
                            await _messageSendLogRepo.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"OrderNo:{order.OrderNo} IssueInvoice, response null");
                        MessageSendLog msl = new MessageSendLog()
                        {
                            IsPush = false,
                            IsSms = true,
                            IsEmail = true,
                            Type = 3,
                            Title = $"訂單編號{order.OrderNo}發票開立失敗",
                            Content = "訂單編號：" + order.OrderNo + "，於" + rq + "請綠界開立發票，綠界無回應",
                            UserId = order.CustomerId,
                            Email = NotifyEmail,
                            //PhoneNumber = ,
                            IsRightNow = true,
                            CreatedOn = DateTime.Now,
                            ScheduledDate = DateTime.Now
                        };
                        _messageSendLogRepo.Add(msl);
                        await _messageSendLogRepo.SaveChangesAsync();
                        res = -1;
                    }

                    await _orderRepository.SaveChangesAsync();
                    _orderInvoiceRepo.Add(invoice);
                    await _orderInvoiceRepo.SaveChangesAsync();
                    if (res == 1)
                    {
                        return Result.Ok(invoiceno);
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
                MessageSendLog msl = new MessageSendLog()
                {
                    IsPush = false,
                    IsSms = true,
                    IsEmail = true,
                    Type = 3,
                    Title = $"訂單編號{order.OrderNo}發票開立失敗",
                    Content = "訂單編號：" + order.OrderNo + "，訂單付款方式或發票類型錯誤",
                    UserId = order.CustomerId,
                    Email = NotifyEmail,
                    //PhoneNumber = ,
                    IsRightNow = true,
                    CreatedOn = DateTime.Now,
                    ScheduledDate = DateTime.Now
                };
                _messageSendLogRepo.Add(msl);
                await _messageSendLogRepo.SaveChangesAsync();
                return Result.Fail<string>("參數錯誤");
            }

        }

        /// <summary>
        /// 作廢發票
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<Result<string>> InvalidInvoice(Order order, string invalidreason, string returnOrderNo)
        {
            DateTime rq;
            DateTime rp;
            OrderInvoice invoice = new OrderInvoice();
            var u = _userRepo.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
            List<string> mailList = NotifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            if (order.InvoiceNo != null && order.InvoiceTime != null && order.InvoiceTime > DateTime.MinValue && u != null)
            {
                invoice.InvoiceNo = "";
                invoice.OrderId = order.Id;
                invoice.InvoiceStatus = InvoiceStatus.INVOICE_FAILED;
                string invoiceDate = order.InvoiceTime.HasValue ? order.InvoiceTime.Value.ToString("yyyy/MM/dd") : "";
                var data = new Dictionary<string, object>()
                {
                    { "MerchantID", MerchantID },
                    { "InvoiceNo", order.InvoiceNo },
                    { "InvoiceDate",  invoiceDate},
                    { "Reason", invalidreason } // 發票作廢原因
                 };
                invoice.RequestData = JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                var formData = new Dictionary<string, object>() {
                { "MerchantID",MerchantID },
                { "RqHeader", new Dictionary<string, int>(){
                    { "Timestamp", GetTimestamp() }
                }},
                { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
            };
                invoice.InvoiceRequestJson = JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                invoice.CreatedOn = DateTime.Now;
                _logger.LogInformation($"OrderNo:{order.OrderNo} InvalidInvoice, formData:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/B2CInvoice/Invalid";
                    rq = DateTime.Now;
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    rp = DateTime.Now;
                    int res = 0;
                    string invoiceNo = null;

                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            // 取得呼叫完成 API 後的回報內容
                            string strResult = await response.Content.ReadAsStringAsync();
                            invoice.InvoicResponseJson = strResult;
                            _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, strResult:{strResult}");
                            Dictionary<string, object> resp = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                            long? TransCode = null;
                            if (resp.ContainsKey("TransCode"))
                            {
                                TransCode = (long)resp["TransCode"];
                            }
                            if (TransCode.HasValue && TransCode.Value == 1)
                            {
                                string strRespData = resp["Data"] as string;
                                _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, ,Data:{strRespData}");
                                if (string.IsNullOrWhiteSpace(strRespData))
                                {
                                    _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, no data");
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
                                        _logger.LogInformation(e, $"OrderNo:{order.FirstOrderNo} InvalidInvoice, decrypt data error.");
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, data is empty.");
                                        }
                                        else
                                        {
                                            Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                            _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, decryptData:{JsonConvert.SerializeObject(respData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}.");
                                            invoice.ResponseData = JsonConvert.SerializeObject(respData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            long? RtnCode = null;
                                            if (respData.ContainsKey("RtnCode"))
                                            {
                                                RtnCode = (long)respData["RtnCode"];
                                            }
                                            if (RtnCode.HasValue && RtnCode.Value == 1)
                                            {
                                                // 回傳發票號碼作廢成功
                                                if (respData.ContainsKey("InvoiceNo"))
                                                {
                                                    invoiceNo = respData["InvoiceNo"] as string;
                                                    if (!string.IsNullOrEmpty(invoiceNo))
                                                    {
                                                        res = 1;
                                                        _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, invoiceNo:{invoiceNo}");
                                                        invoice.OrderId = order.Id;
                                                        invoice.InvoiceStatus = InvoiceStatus.INVALID_INVOICE;
                                                        invoice.InvoiceNo = invoiceNo;
                                                        invoice.InvalidReason = invalidreason;
                                                        invoice.InvalidDate = DateTime.Now;
                                                        invoice.ReturnOrderNo = returnOrderNo;

                                                        order.InvalidTime = DateTime.Now;
                                                        order.InvoiceStatus = InvoiceStatus.INVALID_INVOICE;
                                                        _orderRepository.SaveChanges();
                                                        MessageSendLog msluser = new MessageSendLog()
                                                        {
                                                            IsPush = true,
                                                            IsSms = false,
                                                            IsEmail = true,
                                                            Type = 3,
                                                            Title = $"訂單編號{order.FirstOrderNo}已作廢發票",
                                                            Content = $"訂單編號：{order.FirstOrderNo}，已於{rp}作廢發票，發票號碼為{invoiceNo}。",
                                                            UserId = order.CustomerId,
                                                            Email = u.Email,
                                                            //PhoneNumber =
                                                            IsRightNow = true,
                                                            CreatedOn = DateTime.Now,
                                                            AppNoticeUrl = $"/member/order/detail?orderNo={order.FirstOrderNo}",
                                                            ClickUrl = $"/member/order/detail?orderNo={order.FirstOrderNo}"
                                                        };
                                                        _messageSendLogRepo.Add(msluser);

                                                        // 通知生活工場
                                                        MessageSendLog mslwh = new MessageSendLog()
                                                        {
                                                            IsPush = false,
                                                            IsSms = false,
                                                            IsEmail = true,
                                                            Type = 3,
                                                            Title = $"訂單編號{order.FirstOrderNo}已作廢發票",
                                                            Content = $"訂單編號：{order.FirstOrderNo}，已於{rp}作廢發票，發票號碼為{invoiceNo}。",
                                                            UserId = order.CustomerId,
                                                            Email = NotifyEmail,
                                                            //PhoneNumber =
                                                            IsRightNow = false,
                                                            IsCancel = false,
                                                            CreatedOn = DateTime.Now,
                                                            ScheduledDate = DateTime.Now.Date
                                                        };
                                                        _messageSendLogRepo.Add(mslwh);
                                                        await _messageSendLogRepo.SaveChangesAsync();

                                                    }
                                                    else
                                                    {
                                                        _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, invoiceNo:{invoiceNo}");
                                                    }
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice,  do not contain invoiceNo");
                                                }
                                            }
                                            else
                                            {
                                                _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, RtnCode:{respData["RtnCode"]}, RtnMsg:{respData["RtnMsg"]}");
                                                // 傳送訊息給張經理(訂單編號、綠界作廢時間、綠界回覆時間
                                                MessageSendLog mslSms = new MessageSendLog();
                                                mslSms.IsPush = false;
                                                mslSms.IsSms = true;
                                                mslSms.IsEmail = false;
                                                mslSms.Content = $"訂單編號[{order.FirstOrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗。訂單編號：{order.FirstOrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                                        $"Email：{u.Email ?? "(無)"}，退貨單編號：{returnOrderNo} ，發票號碼：{invoiceNo}，錯誤代碼：{respData["RtnCode"]} ，錯誤訊息：{respData["RtnMsg"]}";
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
                                                    msl.Title = $"訂單編號[{order.OrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗";
                                                    msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{order.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{order.InvoiceNo}<br>發票金額：{order.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{returnOrderNo} <br>發票號碼：{order.InvoiceNo}<br>" +
                                                        $"錯誤代碼：{respData["RtnCode"]} <br>錯誤訊息：{respData["RtnMsg"]}</div>";
                                                    msl.UserId = order.CustomerId;
                                                    msl.Email = mailList[i];
                                                    //PhoneNumber =;
                                                    msl.IsRightNow = true;
                                                    msl.CreatedOn = DateTime.Now;
                                                    mslList.Add(msl);
                                                }
                                                _messageSendLogRepo.AddRange(mslList);
                                                _messageSendLogRepo.SaveChanges();
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, TransCode:{resp["TransCode"]}, TransMsg:{resp["TransMsg"]}");
                                MessageSendLog mslSms = new MessageSendLog();
                                mslSms.IsPush = false;
                                mslSms.IsSms = true;
                                mslSms.IsEmail = false;
                                mslSms.Content = $"訂單編號[{order.OrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗。訂單編號：{order.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                        $"Email：{u.Email ?? "(無)"}，退貨單編號：{returnOrderNo} ，發票號碼：{invoiceNo}，錯誤代碼：{resp["TransCode"]} ，錯誤訊息：{resp["TransMsg"]}";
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
                                    msl.Title = $"訂單編號[{order.OrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗";
                                    msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{order.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{order.InvoiceNo}<br>發票金額：{order.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{returnOrderNo} <br>發票號碼：{order.InvoiceNo}<br>" +
                                                        $"錯誤代碼：{resp["TransCode"]} <br>錯誤訊息：{resp["TransMsg"]}</div>";
                                    msl.UserId = order.CustomerId;
                                    msl.Email = mailList[i];
                                    //PhoneNumber =;
                                    msl.IsRightNow = true;
                                    msl.CreatedOn = DateTime.Now;
                                    mslList.Add(msl);
                                }
                                _messageSendLogRepo.AddRange(mslList);
                                _messageSendLogRepo.SaveChanges();

                            }
                        }
                        else
                        {
                            _logger.LogInformation($"OrderNo:{order.OrderNo} InvalidInvoice, response code:{response.StatusCode}");
                            MessageSendLog mslSms = new MessageSendLog();
                            mslSms.IsPush = false;
                            mslSms.IsSms = true;
                            mslSms.IsEmail = false;
                            mslSms.Content = $"訂單編號[{order.OrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗。訂單編號：{order.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                    $"Email：{u.Email ?? "(無)"}，退貨單編號：{returnOrderNo} ，發票號碼：{invoiceNo}，StatusCode：{response.StatusCode}";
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
                                msl.Title = $"訂單編號[{order.OrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗";
                                msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{order.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{order.InvoiceNo}<br>發票金額：{order.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{returnOrderNo} <br>發票號碼：{order.InvoiceNo}<br>" +
                                        $"StatusCode：{response.StatusCode}</div>";
                                msl.UserId = order.CustomerId;
                                msl.Email = mailList[i];
                                //PhoneNumber =;
                                msl.IsRightNow = true;
                                msl.CreatedOn = DateTime.Now;
                                mslList.Add(msl);
                            }
                            _messageSendLogRepo.AddRange(mslList);
                            _messageSendLogRepo.SaveChanges();

                        }
                    }
                    else
                    {
                        _logger.LogInformation($"OrderNo:{order.FirstOrderNo} InvalidInvoice, response null");
                        res = -1;
                        MessageSendLog mslSms = new MessageSendLog();
                        mslSms.IsPush = false;
                        mslSms.IsSms = true;
                        mslSms.IsEmail = false;
                        mslSms.Content = $"訂單編號[{order.OrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗。訂單編號：{order.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                $"Email：{u.Email ?? "(無)"}，退貨單編號：{returnOrderNo} ，發票號碼：{invoiceNo}，綠界無回應";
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
                            msl.Title = $"訂單編號[{order.OrderNo}]退貨單編號[{returnOrderNo}]發票作廢失敗";
                            msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{order.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{order.InvoiceNo}<br>發票金額：{order.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{returnOrderNo} <br>發票號碼：{order.InvoiceNo}<br>" +
                                        $"綠界無回應</div>";
                            msl.UserId = order.CustomerId;
                            msl.Email = mailList[i];
                            //PhoneNumber =;
                            msl.IsRightNow = true;
                            msl.CreatedOn = DateTime.Now;
                            mslList.Add(msl);
                        }
                        _messageSendLogRepo.AddRange(mslList);
                        _messageSendLogRepo.SaveChanges();

                    }

                    _orderInvoiceRepo.Add(invoice);
                    _orderInvoiceRepo.SaveChanges();
                    if (res == 1)
                    {
                        return Result.Ok(invoiceNo);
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

        /// <summary>
        /// 線上折讓
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<Result<string>> AllowanceByCollegiate(AllowanceByCollegiate form, long userId, string usermail, long orderId, string returnOrderNo)
        {
            DateTime rq;
            DateTime rp;
            OrderInvoice invoice = new OrderInvoice();
            List<string> mailList = NotifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            var u = _userRepo.Query().Where(x => x.Id == userId).FirstOrDefault();
            var o = _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefault();
            var originalorder = _orderRepository.Query().Where(x => x.OrderNo == o.FirstOrderNo).FirstOrDefault();
            if (form != null && !string.IsNullOrEmpty(form.OrderNo) && !string.IsNullOrEmpty(form.InvoiceNo) && !string.IsNullOrEmpty(form.InvoiceDate) && form.AllowanceAmount > 0 && form.Items.Count() > 0 && u != null && o != null && originalorder != null)
            {
                invoice.InvoiceNo = "";
                invoice.OrderId = orderId;
                invoice.InvoiceStatus = InvoiceStatus.INVOICE_FAILED;
                foreach (var item in form.Items)
                {
                    if (item != null)
                    {
                        if (string.IsNullOrEmpty(item.ItemName) || string.IsNullOrEmpty(item.ItemWord) || item.ItemCount <= 0 || item.ItemPrice <= 0 || item.ItemAmount <= 0)
                        {
                            return Result.Fail<string>("參數錯誤");
                        }
                    }
                    else
                    {
                        return Result.Fail<string>("參數錯誤");
                    }
                }

                var data = new Dictionary<string, object>()
                {
                    { "MerchantID", MerchantID },
                    { "InvoiceNo", form.InvoiceNo },
                    { "InvoiceDate", form.InvoiceDate},
                    { "AllowanceNotify", "E" }, // 通知類別:E 電子郵件
                    { "CustomerName", form.CustomerName },
                    { "NotifyMail", form.NotifyMail },
                    { "AllowanceAmount", form.AllowanceAmount },
                    { "Items", form.Items },
                    { "ReturnURL", $"{RetuenServerUrl}/api/public/invoice/allowanceresult" } //------------寫controller接回傳的東西
                };
                invoice.RequestData = JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                var formData = new Dictionary<string, object>()
                {
                    { "MerchantID",MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    }},
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                 };
                invoice.InvoiceRequestJson = JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                invoice.CreatedOn = DateTime.Now;
                _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, formData:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/B2CInvoice/AllowanceByCollegiate";
                    rq = DateTime.Now;
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    rp = DateTime.Now;
                    int res = 0;

                    string IA_Allow_No = null;
                    string IA_Invoice_No = null;
                    string IA_TempDate = null;
                    string IA_TempExpireDate = null;
                    int IA_Remain_Allowance_Amt = 0;

                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            string strResult = await response.Content.ReadAsStringAsync();
                            invoice.InvoicResponseJson = strResult;
                            if (_logger.IsEnabled(LogLevel.Debug))
                            {
                                _logger.LogDebug($"OrderNo:{form.OrderNo} AllowanceByCollegiate, strResult:{strResult}");
                            }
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
                                    _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, no data");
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
                                        _logger.LogInformation(e, $"OrderNo:{form.OrderNo} AllowanceByCollegiate, decrypt data error.");
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrEmpty(decryptData))
                                        {
                                            _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, data is empty.");
                                        }
                                        else
                                        {
                                            Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                            _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, decryptData:{JsonConvert.SerializeObject(respData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}.");
                                            invoice.ResponseData = JsonConvert.SerializeObject(respData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            long? RtnCode = null;
                                            if (respData.ContainsKey("RtnCode"))
                                            {
                                                RtnCode = (long)respData["RtnCode"];
                                            }
                                            if (RtnCode.HasValue && RtnCode.Value == 1)
                                            {
                                                // 折讓單號
                                                if (respData.ContainsKey("IA_Allow_No"))
                                                {
                                                    IA_Allow_No = respData["IA_Allow_No"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, do not contain IA_Allow_No:{respData["IA_Allow_No"]}");
                                                }

                                                // 折讓發票號碼
                                                if (respData.ContainsKey("IA_Invoice_No"))
                                                {
                                                    IA_Invoice_No = respData["IA_Invoice_No"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, do not contain IA_Invoice_No:{respData["IA_Invoice_No"]}");
                                                }

                                                // 線上折讓時間
                                                if (respData.ContainsKey("IA_TempDate"))
                                                {
                                                    IA_TempDate = respData["IA_TempDate"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, do not contain IA_TempDate :{respData["IA_TempDate"]}");
                                                }

                                                // 線上折讓同意到期日
                                                if (respData.ContainsKey("IA_TempExpireDate"))
                                                {
                                                    IA_TempExpireDate = respData["IA_TempExpireDate"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate,do not contain IA_TempExpireDate :{respData["IA_TempExpireDate"]}");
                                                }

                                                // 折讓剩餘金額
                                                if (respData.ContainsKey("IA_Remain_Allowance_Amt"))
                                                {
                                                    object value = respData["IA_Remain_Allowance_Amt"];

                                                    if (value is long longValue)
                                                    {
                                                        IA_Remain_Allowance_Amt = (int)longValue;
                                                    }
                                                    else if (value is int intValue)
                                                    {
                                                        IA_Remain_Allowance_Amt = intValue;
                                                    }
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate,do not contain IA_Remain_Allowance_Amt :{respData["IA_Remain_Allowance_Amt"]}");
                                                }


                                                if (!string.IsNullOrEmpty(IA_Allow_No) && !string.IsNullOrEmpty(IA_Invoice_No) && !string.IsNullOrEmpty(IA_TempDate) && !string.IsNullOrEmpty(IA_TempExpireDate))
                                                {
                                                    res = 1;
                                                    // 通知消費者開立折讓
                                                    MessageSendLog msl = new MessageSendLog()
                                                    {
                                                        IsPush = true,
                                                        IsSms = false,
                                                        IsEmail = true,
                                                        Type = 3,
                                                        Title = $"訂單編號{form.OrderNo}發票已線上開立折讓",
                                                        Content = $"訂單編號 {form.OrderNo}發票已線上開立折讓，並發出折讓通知Email，請您收到Email後儘快確認折讓內容，點擊確認驗證連結，謝謝您。",
                                                        UserId = userId,
                                                        Email = usermail,
                                                        IsRightNow = true,
                                                        CreatedOn = DateTime.Now,
                                                        AppNoticeUrl = $"/member/order/detail?orderNo={form.OrderNo}",
                                                        ClickUrl = $"/member/order/detail?orderNo={form.OrderNo}"
                                                    };
                                                    _messageSendLogRepo.Add(msl);

                                                    // 通知生活工場
                                                    MessageSendLog mslwh = new MessageSendLog()
                                                    {
                                                        IsPush = false,
                                                        IsSms = false,
                                                        IsEmail = true,
                                                        Type = 3,
                                                        Title = $"訂單編號{form.OrderNo}發票已線上開立折讓",
                                                        Content = $"訂單編號： {form.OrderNo}發票已線上開立折讓，並發出折讓通知Email給消費者。",
                                                        UserId = userId,
                                                        Email = NotifyEmail,
                                                        //PhoneNumber =
                                                        IsRightNow = false,
                                                        IsCancel = false,
                                                        CreatedOn = DateTime.Now,
                                                    };
                                                    _messageSendLogRepo.Add(mslwh);
                                                    await _messageSendLogRepo.SaveChangesAsync();

                                                    invoice.OrderId = orderId;
                                                    invoice.InvoiceStatus = InvoiceStatus.APPLY_DISCOUNT_INVOICE;
                                                    invoice.InvoiceNo = form.InvoiceNo;
                                                    invoice.AllowNo = IA_Allow_No;
                                                    invoice.AllowanceTempDate = IA_TempDate;
                                                    invoice.TempExpireDate = IA_TempExpireDate;
                                                    invoice.RemainAllowanceAmt = IA_Remain_Allowance_Amt;
                                                    invoice.ReturnOrderNo = returnOrderNo;

                                                    originalorder.RemainAllowanceAmt = IA_Remain_Allowance_Amt;
                                                    _orderRepository.SaveChanges();
                                                }
                                            }
                                            else
                                            {
                                                _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, RtnCode:{(resp.TryGetValue("RtnCode", out object codeValue) ? codeValue : "No Such Key: RtnCode")}, RtnMsg:{(resp.TryGetValue("RtnMsg", out object msgValue) ? msgValue : "No Such Key: RtnMsg")}"); MessageSendLog mslSms = new MessageSendLog();
                                                mslSms.IsPush = false;
                                                mslSms.IsSms = true;
                                                mslSms.IsEmail = false;
                                                mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                                    $"Email：{u.Email ?? "(無)"}，退貨單編號：{o.OrderNo} ，發票號碼：{o.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，錯誤代碼：{respData["RtnCode"]} ，錯誤訊息：{respData["RtnMsg"]}";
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
                                                    msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗";
                                                    msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{o.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>錯誤代碼：{respData["RtnCode"]} <br>錯誤訊息：{respData["RtnMsg"]}</div>";
                                                    msl.UserId = u.Id;
                                                    msl.Email = mailList[i];
                                                    msl.CreatedOn = DateTime.Now;
                                                    msl.IsRightNow = true;
                                                    mslList.Add(msl);
                                                }
                                                _messageSendLogRepo.AddRange(mslList);
                                                _messageSendLogRepo.SaveChanges();

                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, TransCode:{(resp.TryGetValue("TransCode", out object codeValue) ? codeValue : "No Such Key: TransCode")}, TransMsg:{(resp.TryGetValue("TransMsg", out object msgValue) ? msgValue : "No Such Key: RtnMsg")}");
                                MessageSendLog mslSms = new MessageSendLog();
                                mslSms.IsPush = false;
                                mslSms.IsSms = true;
                                mslSms.IsEmail = false;
                                mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                    $"Email：{u.Email ?? "(無)"}，退貨單編號：{o.OrderNo} ，發票號碼：{o.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，錯誤代碼：{resp["TransCode"]} ，錯誤訊息：{resp["TransMsg"]}";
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
                                    msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗";
                                    msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{o.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>錯誤代碼：{resp["TransCode"]}<br>錯誤訊息：{resp["TransMsg"]}</div>";
                                    msl.UserId = u.Id;
                                    msl.Email = mailList[i];
                                    //PhoneNumber =;
                                    msl.IsRightNow = true;
                                    msl.CreatedOn = DateTime.Now;
                                    mslList.Add(msl);
                                }
                                _messageSendLogRepo.AddRange(mslList);
                                _messageSendLogRepo.SaveChanges();

                            }
                        }
                        else
                        {
                            _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, response code:{response.StatusCode}");
                            MessageSendLog mslSms = new MessageSendLog();
                            mslSms.IsPush = false;
                            mslSms.IsSms = true;
                            mslSms.IsEmail = false;
                            mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                $"Email：{u.Email ?? "(無)"}，退貨單編號：{o.OrderNo} ，發票號碼：{o.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，StatusCode：{response.StatusCode}。";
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
                                msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗";
                                msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{o.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>StatusCode：{response.StatusCode}</div>";
                                msl.UserId = u.Id;
                                msl.Email = mailList[i];
                                //PhoneNumber =;
                                msl.IsRightNow = true;
                                msl.CreatedOn = DateTime.Now;
                                mslList.Add(msl);
                            }
                            _messageSendLogRepo.AddRange(mslList);
                            _messageSendLogRepo.SaveChanges();
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, response null");
                        MessageSendLog mslSms = new MessageSendLog();
                        mslSms.IsPush = false;
                        mslSms.IsSms = true;
                        mslSms.IsEmail = false;
                        mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                            $"Email：{u.Email ?? "(無)"}，退貨單編號：{o.OrderNo} ，發票號碼：{o.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，綠界無回應";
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
                            msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{o.OrderNo}]發票折讓失敗";
                            msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{o.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>綠界無回應</div>";
                            msl.UserId = u.Id;
                            msl.Email = mailList[i];
                            //PhoneNumber =;
                            msl.IsRightNow = true;
                            msl.CreatedOn = DateTime.Now;
                            mslList.Add(msl);
                        }
                        _messageSendLogRepo.AddRange(mslList);
                        _messageSendLogRepo.SaveChanges();
                        res = -1;
                    }

                    _orderInvoiceRepo.Add(invoice);
                    await _orderInvoiceRepo.SaveChangesAsync();

                    if (res == 1)
                    {
                        return Result.Ok(IA_Allow_No);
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
                MessageSendLog msl = new MessageSendLog()
                {
                    IsPush = false,
                    IsSms = true,
                    IsEmail = true,
                    Type = 3,
                    Title = $"訂單編號{o.OrderNo}發票折讓失敗",
                    Content = "訂單編號：" + o.OrderNo + "，參數錯誤",
                    UserId = o.CustomerId,
                    Email = NotifyEmail,
                    //PhoneNumber = ,
                    IsRightNow = true,
                    CreatedOn = DateTime.Now,
                    ScheduledDate = DateTime.Now
                };
                _messageSendLogRepo.Add(msl);
                await _messageSendLogRepo.SaveChangesAsync();
                return Result.Fail<string>("參數錯誤");
            }
        }


        /// <summary>
        /// 一般紙本折讓
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<Result<string>> Allowance(AllowanceByCollegiate form, long userId, string usermail, string userphone, long orderId, string returnOrderNo)
        {
            string execDesc = "Allowance";
            DateTime rq;
            DateTime rp;
            OrderInvoice invoice = new OrderInvoice();
            List<string> mailList = NotifyEmailF.Split(',').ToList();
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            var u = _userRepo.Query().Where(x => x.Id == userId).FirstOrDefault();
            var rtn = _orderRepository.Query().Where(x => x.OrderNo == returnOrderNo).FirstOrDefault();
            var originalorder = _orderRepository.Query().Where(x => x.OrderNo == rtn.FirstOrderNo).FirstOrDefault();
            bool mail = string.IsNullOrEmpty(usermail);
            bool phone = string.IsNullOrEmpty(userphone);
            if (form != null && !string.IsNullOrEmpty(form.OrderNo) && !string.IsNullOrEmpty(form.InvoiceNo) && !string.IsNullOrEmpty(form.InvoiceDate) && form.AllowanceAmount > 0 && form.Items.Count() > 0 && u != null && rtn != null && originalorder != null)
            {
                // S：簡訊，E：電子郵件，A：皆通知時，N：皆不通知
                string notify = !mail ? "E" : (!phone?"S" : "N");
                invoice.InvoiceNo = "";
                invoice.OrderId = orderId;
                invoice.InvoiceStatus = InvoiceStatus.INVOICE_FAILED;
                foreach (var item in form.Items)
                {
                    if (item != null)
                    {
                        if (string.IsNullOrEmpty(item.ItemName) || string.IsNullOrEmpty(item.ItemWord) || item.ItemCount <= 0 || item.ItemPrice <= 0 || item.ItemAmount <= 0)
                        {
                            return Result.Fail<string>("參數錯誤");
                        }
                    }
                    else
                    {
                        return Result.Fail<string>("參數錯誤");
                    }
                }

                var data = new Dictionary<string, object>()
                {
                    { "MerchantID", MerchantID },
                    { "InvoiceNo", form.InvoiceNo },
                    { "InvoiceDate", form.InvoiceDate},
                    { "AllowanceNotify", notify }, 
                    { "CustomerName", form.CustomerName },
                    { "NotifyMail", notify.Equals("E")?usermail:"" },
                    { "NotifyPhone", notify.Equals("S")?userphone:"" },
                    { "AllowanceAmount", form.AllowanceAmount },
                    { "Items", form.Items }
                };
                invoice.RequestData = JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                var formData = new Dictionary<string, object>()
                {
                    { "MerchantID",MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    }},
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                 };
                invoice.InvoiceRequestJson = JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                invoice.CreatedOn = DateTime.Now;
                _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo} , formData:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, data:{JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/B2CInvoice/Allowance";
                    rq = DateTime.Now;
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    rp = DateTime.Now;
                    int res = 0;

                    string IA_Allow_No = null;
                    string IA_Invoice_No = null;
                    string IA_Date = null;
                    int IA_Remain_Allowance_Amt = 0;

                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            string strResult = await response.Content.ReadAsStringAsync();
                            invoice.InvoicResponseJson = strResult;
                            if (_logger.IsEnabled(LogLevel.Debug))
                            {
                                _logger.LogDebug($"{execDesc}-OrderNo:{form.OrderNo}, strResult:{strResult}");
                            }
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
                                    _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, no data");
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
                                        _logger.LogInformation(e, $"{execDesc}-OrderNo:{form.OrderNo}, decrypt data error.");
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrEmpty(decryptData))
                                        {
                                            _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, data is empty.");
                                        }
                                        else
                                        {
                                            Dictionary<string, object> respData = JsonConvert.DeserializeObject<Dictionary<string, object>>(decryptData);
                                            _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, decryptData:{JsonConvert.SerializeObject(respData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}.");
                                            invoice.ResponseData = JsonConvert.SerializeObject(respData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            long? RtnCode = null;
                                            if (respData.ContainsKey("RtnCode"))
                                            {
                                                RtnCode = (long)respData["RtnCode"];
                                            }
                                            if (RtnCode.HasValue && RtnCode.Value == 1)
                                            {
                                                // 折讓單號
                                                if (respData.ContainsKey("IA_Allow_No"))
                                                {
                                                    IA_Allow_No = respData["IA_Allow_No"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, do not contain IA_Allow_No:{respData["IA_Allow_No"]}");
                                                }

                                                // 折讓發票號碼
                                                if (respData.ContainsKey("IA_Invoice_No"))
                                                {
                                                    IA_Invoice_No = respData["IA_Invoice_No"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, do not contain IA_Invoice_No:{respData["IA_Invoice_No"]}");
                                                }

                                                // 線上折讓時間
                                                if (respData.ContainsKey("IA_Date"))
                                                {
                                                    IA_Date = respData["IA_Date"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, do not contain IA_Date :{respData["IA_Date"]}");
                                                }

                                                // 折讓剩餘金額
                                                if (respData.ContainsKey("IA_Remain_Allowance_Amt"))
                                                {
                                                    object value = respData["IA_Remain_Allowance_Amt"];

                                                    if (value is long longValue)
                                                    {
                                                        IA_Remain_Allowance_Amt = (int)longValue;
                                                    }
                                                    else if (value is int intValue)
                                                    {
                                                        IA_Remain_Allowance_Amt = intValue;
                                                    }
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo},do not contain IA_Remain_Allowance_Amt :{respData["IA_Remain_Allowance_Amt"]}");
                                                }


                                                if (!string.IsNullOrEmpty(IA_Allow_No) && !string.IsNullOrEmpty(IA_Invoice_No) && !string.IsNullOrEmpty(IA_Date))
                                                {
                                                    res = 1;
                                                    #region 改消費者同意授權
                                                    // 通知消費者開立折讓
                                                    //MessageSendLog msl = new MessageSendLog()
                                                    //{
                                                    //    IsPush = true,
                                                    //    IsSms = false,
                                                    //    IsEmail = false,
                                                    //    Type = 3,
                                                    //    Title = $"訂單編號{form.OrderNo}發票已開立折讓",
                                                    //    Content = $"訂單編號 {form.OrderNo}發票已開立折讓。",
                                                    //    UserId = userId,
                                                    //    IsRightNow = true,
                                                    //    CreatedOn = DateTime.Now,
                                                    //    AppNoticeUrl = $"/member/order/detail?orderNo={form.OrderNo}",
                                                    //    ClickUrl = $"/member/order/detail?orderNo={form.OrderNo}"
                                                    //};
                                                    //_messageSendLogRepo.Add(msl);
                                                    #endregion

                                                    // 通知生活工場
                                                    MessageSendLog mslwh = new MessageSendLog()
                                                    {
                                                        IsPush = false,
                                                        IsSms = false,
                                                        IsEmail = true,
                                                        Type = 3,
                                                        Title = $"訂單編號{form.OrderNo}發票已折讓",
                                                        Content = $"訂單編號： {form.OrderNo}發票已折讓。",
                                                        UserId = userId,
                                                        Email = NotifyEmail,
                                                        //PhoneNumber =
                                                        IsRightNow = false,
                                                        IsCancel = false,
                                                        CreatedOn = DateTime.Now,
                                                    };
                                                    _messageSendLogRepo.Add(mslwh);
                                                    await _messageSendLogRepo.SaveChangesAsync();

                                                    invoice.OrderId = orderId;
                                                    invoice.InvoiceStatus = InvoiceStatus.DISCOUNT_INVOICE;
                                                    invoice.InvoiceNo = form.InvoiceNo;
                                                    invoice.AllowNo = IA_Allow_No;
                                                    invoice.AllowanceDate = IA_Date;
                                                    invoice.RemainAllowanceAmt = IA_Remain_Allowance_Amt;
                                                    invoice.ReturnOrderNo = returnOrderNo;

                                                    originalorder.RemainAllowanceAmt = IA_Remain_Allowance_Amt;
                                                    _orderRepository.SaveChanges();
                                                }
                                            }
                                            else
                                            {
                                                _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, RtnCode:{(resp.TryGetValue("RtnCode", out object codeValue) ? codeValue : "No Such Key: RtnCode")}, RtnMsg:{(resp.TryGetValue("RtnMsg", out object msgValue) ? msgValue : "No Such Key: RtnMsg")}"); MessageSendLog mslSms = new MessageSendLog();
                                                mslSms.IsPush = false;
                                                mslSms.IsSms = true;
                                                mslSms.IsEmail = false;
                                                mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                                    $"Email：{u.Email ?? "(無)"}，退貨單編號：{rtn.OrderNo} ，發票號碼：{originalorder.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，錯誤代碼：{respData["RtnCode"]} ，錯誤訊息：{respData["RtnMsg"]}";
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
                                                    msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗";
                                                    msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{rtn.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>錯誤代碼：{respData["RtnCode"]} <br>錯誤訊息：{respData["RtnMsg"]}</div>";
                                                    msl.UserId = u.Id;
                                                    msl.Email = mailList[i];
                                                    msl.CreatedOn = DateTime.Now;
                                                    msl.IsRightNow = true;
                                                    mslList.Add(msl);
                                                }
                                                _messageSendLogRepo.AddRange(mslList);
                                                _messageSendLogRepo.SaveChanges();

                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation($"{execDesc}-OrderNo:{form.OrderNo}, TransCode:{(resp.TryGetValue("TransCode", out object codeValue) ? codeValue : "No Such Key: TransCode")}, TransMsg:{(resp.TryGetValue("TransMsg", out object msgValue) ? msgValue : "No Such Key: RtnMsg")}");
                                MessageSendLog mslSms = new MessageSendLog();
                                mslSms.IsPush = false;
                                mslSms.IsSms = true;
                                mslSms.IsEmail = false;
                                mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                    $"Email：{u.Email ?? "(無)"}，退貨單編號：{rtn.OrderNo} ，發票號碼：{originalorder.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，錯誤代碼：{resp["TransCode"]} ，錯誤訊息：{resp["TransMsg"]}";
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
                                    msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗";
                                    msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{rtn.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>錯誤代碼：{resp["TransCode"]}<br>錯誤訊息：{resp["TransMsg"]}</div>";
                                    msl.UserId = u.Id;
                                    msl.Email = mailList[i];
                                    //PhoneNumber =;
                                    msl.IsRightNow = true;
                                    msl.CreatedOn = DateTime.Now;
                                    mslList.Add(msl);
                                }
                                _messageSendLogRepo.AddRange(mslList);
                                _messageSendLogRepo.SaveChanges();

                            }
                        }
                        else
                        {
                            _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, response code:{response.StatusCode}");
                            MessageSendLog mslSms = new MessageSendLog();
                            mslSms.IsPush = false;
                            mslSms.IsSms = true;
                            mslSms.IsEmail = false;
                            mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                                $"Email：{u.Email ?? "(無)"}，退貨單編號：{rtn.OrderNo} ，發票號碼：{originalorder.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，StatusCode：{response.StatusCode}。";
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
                                msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗";
                                msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{rtn.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>StatusCode：{response.StatusCode}</div>";
                                msl.UserId = u.Id;
                                msl.Email = mailList[i];
                                //PhoneNumber =;
                                msl.IsRightNow = true;
                                msl.CreatedOn = DateTime.Now;
                                mslList.Add(msl);
                            }
                            _messageSendLogRepo.AddRange(mslList);
                            _messageSendLogRepo.SaveChanges();
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"OrderNo:{form.OrderNo} AllowanceByCollegiate, response null");
                        MessageSendLog mslSms = new MessageSendLog();
                        mslSms.IsPush = false;
                        mslSms.IsSms = true;
                        mslSms.IsEmail = false;
                        mslSms.Content = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗。訂單編號：{originalorder.OrderNo}，訂購人：{u.UserName ?? u.Nickname}，個人代碼：{u.MilitaryNumber} + 手機號碼：{u.PhoneNumber ?? "(無)"}，" +
                            $"Email：{u.Email ?? "(無)"}，退貨單編號：{rtn.OrderNo} ，發票號碼：{originalorder.InvoiceNo}，折讓金額：{form.AllowanceAmount}，折讓時間：{rq}，綠界無回應";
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
                            msl.Title = $"訂單編號[{originalorder.OrderNo}]退貨單編號[{rtn.OrderNo}]發票折讓失敗";
                            msl.Content = $"<div> 【銷售資訊】<br> 訂單編號：{originalorder.OrderNo}<br>訂購人(暱稱/姓名)：{u.UserName ?? u.Nickname}<br>個人代碼：{u.MilitaryNumber} <br>手機號碼：{u.PhoneNumber ?? "(無)"}<br>" +
                                                        $"Email：{u.Email ?? "(無)"}<br>發票號碼：{originalorder.InvoiceNo}<br>發票金額：{originalorder.InvoiceAmount}<br>【退貨資訊】<br>退貨單編號：{rtn.OrderNo} <br>發票號碼：{originalorder.InvoiceNo}<br>" +
                                                        $"折讓金額：{form.AllowanceAmount}<br>折讓時間：{rq}<br>綠界無回應</div>";
                            msl.UserId = u.Id;
                            msl.Email = mailList[i];
                            //PhoneNumber =;
                            msl.IsRightNow = true;
                            msl.CreatedOn = DateTime.Now;
                            mslList.Add(msl);
                        }
                        _messageSendLogRepo.AddRange(mslList);
                        _messageSendLogRepo.SaveChanges();
                        res = -1;
                    }

                    _orderInvoiceRepo.Add(invoice);
                    await _orderInvoiceRepo.SaveChangesAsync();

                    if (res == 1)
                    {
                        return Result.Ok(IA_Allow_No);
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
                MessageSendLog msl = new MessageSendLog()
                {
                    IsPush = false,
                    IsSms = true,
                    IsEmail = true,
                    Type = 3,
                    Title = $"訂單編號{rtn.OrderNo}發票折讓失敗",
                    Content = "訂單編號：" + rtn.OrderNo + "，參數錯誤",
                    UserId = rtn.CustomerId,
                    Email = NotifyEmail,
                    //PhoneNumber = ,
                    IsRightNow = true,
                    CreatedOn = DateTime.Now,
                    ScheduledDate = DateTime.Now
                };
                _messageSendLogRepo.Add(msl);
                await _messageSendLogRepo.SaveChangesAsync();
                return Result.Fail<string>("參數錯誤");
            }
        }

        /// <summary>
        ///  折讓回傳
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> AllowanceResult(string ResultData)
        {
            Dictionary<string, object> res = new Dictionary<string, object>();
            MessageSendLog mslwh = new MessageSendLog();

            if (string.IsNullOrEmpty(ResultData))
            {
                _logger.LogInformation($"AllowanceResult , no data:{ResultData}");
                res.Add("data", "Data is empty");
                res.Add("Success", false);
                return res;
            }
            else
            {
                NameValueCollection param = System.Web.HttpUtility.ParseQueryString(ResultData);
                AllowanceResult result = new AllowanceResult()
                {
                    IA_Allow_No = param["IA_Allow_No"],
                    IA_Invoice_No = param["IA_Invoice_No"],
                    IA_Date = param["IA_Date"],
                    IIS_Remain_Allowance_Amt = param["IIS_Remain_Allowance_Amt"],
                    CheckMacValue = param["CheckMacValue"]
                };
                var o = _orderRepository.Query().Where(x => x.InvoiceNo == param["IA_Invoice_No"]).FirstOrDefault();
                if (o != null)
                {
                    var u = _userRepo.Query().Where(x => x.Id == o.CustomerId).FirstOrDefault();
                    o.InvoiceStatus = InvoiceStatus.DISCOUNT_INVOICE; // 已折讓
                    o.RemainAllowanceAmt = int.Parse(param["IIS_Remain_Allowance_Amt"]); // 剩餘折讓金額
                    _orderRepository.SaveChanges();
                    OrderInvoice invoice = new OrderInvoice()
                    {
                        OrderId = o.Id,
                        InvoiceStatus = InvoiceStatus.DISCOUNT_INVOICE,
                        InvoiceNo = param["IA_Invoice_No"],
                        AllowNo = param["IA_Allow_No"],
                        AllowanceDate = param["IA_Date"],
                        RemainAllowanceAmt = int.Parse(param["IIS_Remain_Allowance_Amt"]),
                        ResponseData = param["CheckMacValue"],
                        CreatedOn = DateTime.Now
                    };
                    _orderInvoiceRepo.Add(invoice);
                    _orderInvoiceRepo.SaveChanges();
                    if (u != null)
                    {
                        // 通知消費者開立折讓
                        MessageSendLog msl = new MessageSendLog()
                        {
                            IsPush = true,
                            IsSms = false,
                            IsEmail = true,
                            Type = 3,
                            Title = $"訂單編號{o.OrderNo}發票已成功開立折讓",
                            Content = $"訂單編號 {o.OrderNo}發已成功開立折讓。",
                            UserId = o.CustomerId,
                            Email = u.Email ?? null,
                            IsRightNow = true,
                            CreatedOn = DateTime.Now,
                            AppNoticeUrl = $"/member/order/detail?orderNo={o.OrderNo}",
                            ClickUrl = $"/member/order/detail?orderNo={o.OrderNo}"
                        };
                        _messageSendLogRepo.Add(msl);
                    }
                    // 通知生活工場
                    mslwh.IsPush = false;
                    mslwh.IsSms = false;
                    mslwh.IsEmail = true;
                    mslwh.Type = 3;
                    mslwh.Title = $"訂單編號{o.OrderNo}發票已成功開立折讓";
                    mslwh.Content = $"訂單編號： {o.OrderNo}發票已成功開立折讓。";
                    mslwh.UserId = o.CustomerId;
                    mslwh.Email = NotifyEmail;
                    // mslwh.PhoneNumber =
                    mslwh.IsRightNow = false;
                    mslwh.IsCancel = false;
                    mslwh.CreatedOn = DateTime.Now;
                    _messageSendLogRepo.Add(mslwh);
                    await _messageSendLogRepo.SaveChangesAsync();
                    _logger.LogInformation($"AllowanceResult , save success");

                    var allowInvoice = _orderInvoiceRepo.Query().Where(x => x.AllowNo == result.IA_Allow_No && x.InvoiceStatus == InvoiceStatus.APPLY_DISCOUNT_INVOICE).FirstOrDefault();
                    if (allowInvoice != null)
                    {
                        var returnOrder = _orderRepository.Query().Where(x => x.OrderNo == allowInvoice.ReturnOrderNo).FirstOrDefault();
                        invoice.ReturnOrderNo = allowInvoice.ReturnOrderNo;
                        _orderInvoiceRepo.SaveChanges();
                        if (returnOrder != null)
                        {
                            bool check290 = _checkEcOrderReturnService.CheckReturnOrder(returnOrder);
                            _logger.LogInformation($"EcPay退款成功，退貨單狀態變更為290：{(check290 ? "是" : "否")}");
                        }
                        else
                        {
                            _logger.LogWarning($"AllowanceResult , no order");
                            // 通知生活工場
                            mslwh.IsPush = false;
                            mslwh.IsSms = false;
                            mslwh.IsEmail = true;
                            mslwh.Type = 3;
                            mslwh.Title = $"訂單編號{o.OrderNo}發票已成功開立折讓";
                            mslwh.Content = $"訂單編號： {o.OrderNo}發票已成功開立折讓，但查詢不到該筆訂單資料。";
                            mslwh.UserId = o.CustomerId;
                            mslwh.Email = NotifyEmail;
                            // mslwh.PhoneNumber =
                            mslwh.IsRightNow = true;
                            mslwh.IsCancel = false;
                            mslwh.CreatedOn = DateTime.Now;

                            _messageSendLogRepo.Add(mslwh);
                            await _messageSendLogRepo.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"AllowanceResult ,沒有發票折讓紀錄");
                        // 通知生活工場
                        mslwh.IsPush = false;
                        mslwh.IsSms = false;
                        mslwh.IsEmail = true;
                        mslwh.Type = 3;
                        mslwh.Title = $"訂單編號{o.OrderNo}發票已成功開立折讓";
                        mslwh.Content = $"訂單編號： {o.OrderNo}發票已成功開立折讓，但查詢不到該筆發票折讓紀錄。";
                        mslwh.UserId = o.CustomerId;
                        mslwh.Email = NotifyEmail;
                        // mslwh.PhoneNumber =
                        mslwh.IsRightNow = true;
                        mslwh.IsCancel = false;
                        mslwh.CreatedOn = DateTime.Now;
                        _messageSendLogRepo.Add(mslwh);
                        await _messageSendLogRepo.SaveChangesAsync();
                    }
                }
                else
                {
                    _logger.LogWarning($"AllowanceResult , no order");
                    // 通知生活工場
                    mslwh.IsPush = false;
                    mslwh.IsSms = false;
                    mslwh.IsEmail = true;
                    mslwh.Type = 3;
                    mslwh.Title = $"訂單編號{o.OrderNo}發票已成功開立折讓";
                    mslwh.Content = $"訂單編號： {o.OrderNo}發票已成功開立折讓，但查詢不到該筆訂單資料。";
                    mslwh.UserId = o.CustomerId;
                    mslwh.Email = NotifyEmail;
                    //mslwh.PhoneNumber =
                    mslwh.IsRightNow = true;
                    mslwh.IsCancel = false;
                    mslwh.CreatedOn = DateTime.Now;
                    _messageSendLogRepo.Add(mslwh);
                    await _messageSendLogRepo.SaveChangesAsync();
                }

                _logger.LogInformation($"AllowanceResult , data:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                res.Add("Result", result);
                res.Add("Success", true);
                return res;
            }
        }

        /// <summary>
        /// 統一編號驗證
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<CheckResult> GetCompanyNameByTaxID(string UnifiedBusinessNo)
        {
            int n;
            bool check = int.TryParse(UnifiedBusinessNo, out n);
            CheckResult res = new CheckResult();
            res.success = false;
            res.message = "";
            if (!string.IsNullOrEmpty(UnifiedBusinessNo) && check && UnifiedBusinessNo.Length == 8)
            {
                var data = new Dictionary<string, string>()
                {
                    { "MerchantID", MerchantID },
                    { "UnifiedBusinessNo", UnifiedBusinessNo }
                };
                var formData = new Dictionary<string, object>()
                {
                    { "MerchantID", MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    } },
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                };
                _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, formData:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })},data:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/B2CInvoice/GetCompanyNameByTaxID";
                    System.Diagnostics.Debug.WriteLine(url);
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);
                    //string companyname = null;
                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            string strResult = await response.Content.ReadAsStringAsync();
                            _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, strResult:{strResult}");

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
                                    _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, no data");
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
                                        _logger.LogInformation(e, $"CheckUnifiedBusinessNo:{UnifiedBusinessNo},  data is empty.");
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, decrypt data error.");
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

                                                if (respData.ContainsKey("CompanyName"))
                                                {
                                                    // API執行成功，有公司名稱才是有查到資料
                                                    res.success = true;
                                                    res.message = respData["CompanyName"] as string;
                                                    //companyname = respData["CompanyName"] as string;
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, Data do not contain CompanyName");
                                                }
                                            }
                                            else
                                            {
                                                res.message = respData["RtnMsg"] as string;
                                                _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, RtnCode:{respData["RtnCode"]}, RtnMsg:{respData["RtnMsg"]}");
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                res.message = resp["TransMsg"] as string;
                                _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, TransCode:{resp["TransCade"]},TransMsg{resp["TransMsg"]}");
                            }
                        }
                        else
                        {
                            res.message = "呼叫綠界API失敗";
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"CheckUnifiedBusinessNo:{UnifiedBusinessNo}, response null");
                        res.message = "綠界無回應";

                    }

                    return res;
                }
            }
            else
            {
                res.message = "參數錯誤";
                return res;
            }

        }

        /// <summary>
        /// 手機條碼驗證
        /// </summary>
        /// <param name="Barcode"></param>
        /// <returns></returns>
        public async Task<CheckResult> CheckBarcode(string Barcode)
        {
            CheckResult res = new CheckResult();
            res.success = false;
            res.message = "";
            if (!string.IsNullOrEmpty("Barcode") && Barcode.StartsWith("/") && Barcode.Length == 8)
            {
                var data = new Dictionary<string, string>()
                {
                    { "MerchantID", MerchantID },
                    { "BarCode", Barcode }
                };
                var formData = new Dictionary<string, object>()
                {
                    { "MerchantID", MerchantID },
                    { "RqHeader", new Dictionary<string, int>(){
                        { "Timestamp", GetTimestamp() }
                    } },
                    { "Data", EncryptData(JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })) }
                };
                _logger.LogInformation($"CheckBarcode:{Barcode}, formData:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })},data:{JsonConvert.SerializeObject(formData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                using (HttpClient client = new HttpClient())
                {
                    string url = ServerUrl + "/B2CInvoice/CheckBarcode";
                    HttpResponseMessage response = await client.PostAsJsonAsync(url, formData);

                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode == true)
                        {
                            string strResult = await response.Content.ReadAsStringAsync();
                            _logger.LogInformation($"CheckBarcode:{Barcode}, strResult:{strResult}");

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
                                    _logger.LogInformation($"BarCode:{Barcode}, no data");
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
                                        _logger.LogInformation(e, $"CheckBarcode:{Barcode},  data is empty.");
                                        decryptData = null;
                                    }
                                    if (decryptData != null)
                                    {
                                        if (string.IsNullOrWhiteSpace(decryptData))
                                        {
                                            _logger.LogInformation($"CheckBarcode:{Barcode}, decrypt data error.");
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
                                                if (respData.ContainsKey("IsExist"))
                                                {
                                                    // API執行成功
                                                    res.success = true;
                                                    res.message = respData["IsExist"] as string;
                                                }
                                                else
                                                {
                                                    res.message = respData["RtnMsg"] as string;
                                                    _logger.LogInformation($"CheckBarcode:{Barcode}, Data do not contain IsExist");
                                                }
                                            }
                                            else
                                            {
                                                res.message = respData["RtnMsg"] as string;
                                                _logger.LogInformation($"CheckBarcode:{Barcode}, RtnCode:{respData["RtnCode"]}, RtnMsg:{respData["RtnMsg"]}");
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                res.message = resp["TransMsg"] as string;
                                _logger.LogInformation($"CheckBarcode:{Barcode}, TransCode:{resp["TransCade"]},TransMsg{resp["TransMsg"]}");
                            }
                        }
                        else
                        {
                            res.message = "呼叫綠界API失敗";
                        }
                    }
                    else
                    {
                        _logger.LogInformation($"CheckBarcode:{Barcode}, response null");
                        res.success = false;
                        res.message = "綠界無回應";
                    }
                    return res;
                }
            }
            else
            {
                res.message = "參數錯誤";
                return res;
            }

        }
    }
}

