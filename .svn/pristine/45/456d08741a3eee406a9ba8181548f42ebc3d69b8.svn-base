using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X9;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Services;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;

namespace SimplCommerce.Module.Orders.Areas.Orders.Controllers
{
    [Area("Orders")]
    [Route("api/public/icashpay")]
    public class ICashPayApiPublicController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMemberService _memberService;
        private readonly IOrderService _orderService;
        private readonly IICashPayService _iCashPayService;

        private readonly string _websiteScheme;
        private readonly string _appScheme;
        private readonly string _websiteDomain;

        public ICashPayApiPublicController(IConfiguration configuration,
                    ILoggerFactory loggerFactory,
                    IMemberService memberService,
                    IOrderService orderService,
                    IICashPayService iCashPayService)
        {
            _logger = loggerFactory.CreateLogger<LinePayApiController>();
            _memberService = memberService;
            _orderService = orderService;
            _iCashPayService = iCashPayService;

            _websiteScheme = configuration["config:WebsiteScheme"];
            _appScheme = configuration["config:AppScheme"];
            _websiteDomain = configuration["config:WebsiteDomain"];
        }

        /// <summary>
        /// 將訂單交易所需資訊加密
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("exec-encrypt")]
        public IActionResult ExecEncrypt([FromBody] ICashPayGetTokenForm form)
        {
            string execDesc = "產生加密交易訊息";
            _logger.LogInformation($"{execDesc}開始，參數 form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            if (form == null || !form.Validate())
            {
                return BadRequest();
            }

            try
            {
                return Json(new Dictionary<string, object>()
                {
                    { "code", 0 },
                    { "value", _iCashPayService.EncryptOrderInfo(form) }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 建立 iCashPay 訂單(Web) -> ICPO001-建立訂單
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] ICashPayGetTokenForm form)
        {
            string execDesc = "建立iCashPay訂單(Web)";
            _logger.LogInformation($"{execDesc}開始，參數 form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            if (form == null || !form.Validate())
            {
                _logger.LogWarning($"{execDesc}失敗，輸入參數為空");
                return BadRequest();
            }

            try
            {
                var userInfo = _memberService.GetUser(form.ApiToken);
                if (userInfo == null || userInfo.User == null || !userInfo.Success)
                {
                    _logger.LogWarning($"{execDesc}失敗，ApiToken查無對應使用者");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -1 },
                        { "message", "apiToken 錯誤" }
                    });
                }

                var orderInfo = await _orderService.QueryOrder(userInfo.User, form.OrderNo);
                if (orderInfo == null)
                {
                    _logger.LogWarning($"{execDesc}失敗，查無對應訂單");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -2 },
                        { "message", "查無訂單" }
                    });
                }

                if (orderInfo.PaymentMethod != (int)OrderPaymentMethod.iCashPay)
                {
                    _logger.LogWarning($"{execDesc}失敗，非iCashPay訂單");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -3 },
                        { "message", "非 iCash Pay 訂單" }
                    });
                }

                if (orderInfo.OrderStatus != (int)OrderStatusSale.PendingPayment && orderInfo.OrderStatus != (int)OrderStatusSale.PaymentFailed)
                {
                    _logger.LogWarning($"{execDesc}失敗，訂單狀態不為待付款(101)或付款失敗(102)");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -4 },
                        { "message", "訂單已" + (orderInfo.OrderStatus == (int)OrderStatusSale.Canceled ? "取消" : "付款") }
                    });
                }

                var detailList = _orderService.QueryOrderProductDetail(orderInfo.Id);
                var result = await _iCashPayService.CreateOrder(orderInfo, detailList, userInfo.User, form.VerifyDevice);
                if (result.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", 0 },
                        { "message", string.Empty },
                        { "iCashAppUrl", result.Value.appUrl },
                        { "iCashWebUrl", result.Value.webUrl }
                    });
                }
                else
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -9 },
                        { "message", result.Error }
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 建立 iCashPay 訂單 -> ICPO001-建立訂單
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("create-order-encrypt")]
        public async Task<IActionResult> CreateOrderByEncrypt([FromForm] string encryptText)
        {
            string execDesc = "建立iCashPay訂單";
            _logger.LogInformation($"{execDesc}開始，參數 EncryptData:{encryptText}");
            try
            {
                if (string.IsNullOrEmpty(encryptText))
                {
                    _logger.LogWarning($"{execDesc}失敗，輸入參數為空");
                    return BadRequest();
                }

                var form = _iCashPayService.DecryptOrderInfo(encryptText);
                if (form == null || !form.Validate())
                {
                    _logger.LogWarning($"{execDesc}失敗，輸入參數為空");
                    return BadRequest();
                }

                var userInfo = _memberService.GetUser(form.ApiToken);
                if (userInfo == null || userInfo.User == null || !userInfo.Success)
                {
                    _logger.LogWarning($"{execDesc}失敗，ApiToken查無對應使用者");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -1 },
                        { "message", "apiToken 錯誤" }
                    });
                }

                var orderInfo = await _orderService.QueryOrder(userInfo.User, form.OrderNo);
                if (orderInfo == null)
                {
                    _logger.LogWarning($"{execDesc}失敗，查無對應訂單");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -2 },
                        { "message", "查無訂單" }
                    });
                }

                if (orderInfo.PaymentMethod != (int)OrderPaymentMethod.iCashPay)
                {
                    _logger.LogWarning($"{execDesc}失敗，非iCashPay訂單");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -3 },
                        { "message", "非 iCash Pay 訂單" }
                    });
                }

                if (orderInfo.OrderStatus != (int)OrderStatusSale.PendingPayment && orderInfo.OrderStatus != (int)OrderStatusSale.PaymentFailed)
                {
                    _logger.LogWarning($"{execDesc}失敗，訂單狀態不為待付款(101)或付款失敗(102)");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -4 },
                        { "message", "訂單已" + (orderInfo.OrderStatus == (int)OrderStatusSale.Canceled ? "取消" : "付款") }
                    });
                }

                var detailList = _orderService.QueryOrderProductDetail(orderInfo.Id);
                var result = await _iCashPayService.CreateOrder(orderInfo, detailList, userInfo.User, form.VerifyDevice);
                if (result.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", 0 },
                        { "message", string.Empty },
                        { "iCashAppUrl", result.Value.appUrl },
                        { "iCashWebUrl", result.Value.webUrl }
                    });
                }
                else
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -9 },
                        { "message", result.Error }
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 接收 iCashPay 付款結果 -> ICPO003-回傳付款結果給特店業者
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpPost("recive-pay-result")]
        public async Task<IActionResult> RecivePayResult([FromBody] ICashApiPayResultRequestModel form)
        {
            string execDesc = "接收iCashPay付款結果";
            _logger.LogInformation($"{execDesc}開始，參數 form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                var headers = Request.Headers;
                if (!headers.TryGetValue("X-iCP-Signature", out var signValue))
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "RtnCode", 2 },
                        { "RtnMsg", $"{execDesc}失敗，無伺服器簽章" },
                        { "Timestamp", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}
                    });
                }

                if (form == null || !form.Validate())
                {
                    _logger.LogWarning($"{execDesc}失敗，輸入參數為空");
                    return Json(new Dictionary<string, object>()
                    {
                        { "RtnCode", 3 },
                        { "RtnMsg", $"{execDesc}失敗，輸入參數為空" },
                        { "Timestamp", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}
                    });
                }

                var signStr = signValue.FirstOrDefault();
                var result = await _iCashPayService.RecivePayResult(true, signStr, form);
                if (result.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "RtnCode", result.Value.RtnCode },
                        { "RtnMsg", result.Value.RtnMsg },
                        { "Timestamp", result.Value.Timestamp }
                    });
                }
                else
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "RtnCode", 0 },
                        { "RtnMsg", result.Error },
                        { "Timestamp", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 接收iCashPay付款結果(By URL)
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpGet("finish")]
        [HttpGet("finishapp")]
        public async Task<IActionResult> RedirectFinish(string orderNo, int TradeResultCode, string TradeResultMsg, string EncData)
        {
            string execDesc = "接收iCashPay付款結果(By URL)";
            _logger.LogInformation($"{execDesc}開始，參數 orderNo:{orderNo}, TradeResultCode:{TradeResultCode}, TradeResultMsg:{TradeResultMsg}, EncData:{EncData}");

            var requestPath = Request.Path.Value;
            var isApp = requestPath.Contains("finishapp", StringComparison.OrdinalIgnoreCase);
            var appUrl = $"{_appScheme}{_websiteDomain}/paydone?";
            var webUrl = "/app/#/?";
            var url = (isApp ? appUrl : webUrl);
            try
            {
                ICashApiPayResultRequestModel requestModel = new ICashApiPayResultRequestModel()
                {
                    TradeResultCode = TradeResultCode,
                    TradeResultMsg = TradeResultMsg,
                    EncData = EncData
                };
                var payResult = await _iCashPayService.RecivePayResult(false, null, requestModel);
                _logger.LogInformation($"{execDesc}確認點，payResult:{JsonConvert.SerializeObject(payResult, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                if (payResult.Success)
                {
                    _logger.LogInformation($"{execDesc}確認點，代碼:{payResult.Value.RtnCode}，說明:{payResult.Value.RtnMsg}");
                    url += $"orderNo={orderNo}";
                    return ContentOrRedirect(isApp, url, isPaySuccess: (payResult.Value.RtnCode == 1), hasOrderNo: true);
                }
                else
                {
                    _logger.LogWarning($"{execDesc}失敗，更新iCashPay訂單失敗，代碼:{payResult.Value.RtnCode}，說明:{payResult.Value.RtnMsg}");
                    return ContentOrRedirect(isApp, url, isPaySuccess: false, hasOrderNo: false);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生錯誤");
                return ContentOrRedirect(isApp, url, isPaySuccess: false, hasOrderNo: false);
            }
        }


        /// <summary>
        /// 產生回到APP所需網頁
        /// </summary>
        /// <param name="isApp"></param>
        /// <param name="url"></param>
        /// <param name="isPaySuccess"></param>
        /// <param name="hasOrderNo"></param>
        /// <returns></returns>
        private IActionResult ContentOrRedirect(bool isApp, string url, bool isPaySuccess, bool hasOrderNo = false)
        {
            _logger.LogInformation($"ContentOrRedirect, isApp:{isApp}, url:{url}, isPaySuccess:{isPaySuccess}, hasOrderNo:{hasOrderNo}");

            var msg = $"{(isPaySuccess ? "付款成功" : (hasOrderNo ? "付款失敗" : "取消交易"))}，關閉頁面";
            // for app
            if (isApp)
            {
                url += "&openExternalBrowser=1";
                _logger.LogInformation($"--- verify url: {url}");
                
                return new ContentResult
                {
                    Content = $@"<!DOCTYPE html>
                                    <html lang='zh-Hant-TW'>
                                       <head><meta charset='utf-8' /></head>
                                       <script>
                                          setTimeout(function() {{
                                            window.location.href = '{url}';
                                          }}, 1000);
                                        </script>
                                        <a href='{url}'>{msg}</a>
                                    </html>",
                    ContentType = "text/html"
                };
            }

            // for web
            return new ContentResult
            {
                Content = $@"<!DOCTYPE html>
                                <html lang='zh-Hant-TW'>
                                    <head><meta charset='utf-8' /></head>
                                    <script>
                                        setTimeout(function() {{
                                            window.opener.postMessage({{redirectUrl:'{url}'}}, '*');
                                        }}, 1000);
                                    </script>
                                    <a href='{url}'>{msg}</a>
                                    <p>{msg}</p>
                                </html>",
                ContentType = "text/html"
            };
        }
    }
}
