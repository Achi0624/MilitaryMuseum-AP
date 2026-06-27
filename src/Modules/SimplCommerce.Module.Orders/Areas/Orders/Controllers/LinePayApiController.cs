using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Services;
using SimplCommerce.Module.ShoppingCart.Areas.ShoppingCart.ViewModels;

namespace SimplCommerce.Module.Orders.Areas.Orders.Controllers
{
    [Area("Orders")]
    [Route("api/public/linepay")]
    public class LinePayApiController : Controller
    {
        private readonly string _appScheme;
        private readonly string _websiteDomain;

        private readonly ILogger _logger;
        private readonly IMemberService _memberService;
        private readonly IOrderService _orderService;
        private readonly ILinePayService _linePayService;

        public LinePayApiController(IConfiguration configuration,
            ILoggerFactory loggerFactory,
            IMemberService memberService,
            IOrderService orderService,
            ILinePayService linePayService)
        {
            _appScheme = configuration["Payment:LinePay:RedirectUrls:AppScheme"];
            _websiteDomain = configuration["Payment:LinePay:RedirectUrls:WebsiteDomain"];

            _logger = loggerFactory.CreateLogger<LinePayApiController>();
            _memberService = memberService;
            _orderService = orderService;
            _linePayService = linePayService;
        }

        /// <summary>
        /// 建立 Line Pay 訂單
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] LinePayCreateOrderForm form)
        {
            string execDesc = "建立LinePay訂單";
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

                if (orderInfo.PaymentMethod != (int)OrderPaymentMethod.LinePay)
                {
                    _logger.LogWarning($"{execDesc}失敗，非LinePay訂單");
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -3 },
                        { "message", "非 Line Pay 訂單" }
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
                var result = await _linePayService.Request(orderInfo, detailList, userInfo.User, form.VerifyDevice);
                if (result.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", 0 },
                        { "message", string.Empty },
                        { "paymentWebUrl", result.Value.paymentWebUrl },
                        { "paymentAppUrl", result.Value.paymentAppUrl }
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
                _logger.LogError(ex, "建立 Line Pay 訂單，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 接收來自 Line Pay 打過來的 Confirm 接口
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpGet("confirm")]
        [HttpGet("confirmApp")]
        public async Task<IActionResult> Confirm(string transactionId, string orderId)
        {
            var requestPath = Request.Path.Value;
            var isApp = requestPath.Contains("confirmApp", StringComparison.OrdinalIgnoreCase);
            var appUrl = $"{_appScheme}{_websiteDomain}/paydone?";
            var webUrl = "/app/#/?";
            var url = (isApp ? appUrl : webUrl);
            var hasOrderNo = false;

            try
            {
                _logger.LogInformation($"From Line Pay, transactionId:{transactionId}, orderId:{orderId}");
                var result = await _linePayService.ConfirmAsync(transactionId, orderId);
                _logger.LogInformation($"result Success:{result.Success}, Value:{result.Value}");
                if (result.Success)
                {
                    url += $"orderNo={result.Value}";
                    hasOrderNo = true;
                }
                _logger.LogInformation($"success url:{url}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Line Pay 'Confirm' has error.");
            }

            return ContentOrRedirect(isApp, url, isConfirm: true, hasOrderNo: hasOrderNo);
        }

        /// <summary>
        ///  接收來自 Line Pay 打過來的 Cancel 接口
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        [HttpGet("cancel")]
        [HttpGet("cancelApp")]
        public async Task<IActionResult> Cancel(string transactionId, string orderId)
        {
            var requestPath = Request.Path.Value;
            var isApp = requestPath.Contains("cancelApp", StringComparison.OrdinalIgnoreCase);
            var appUrl = $"{_appScheme}{_websiteDomain}/paycancel?";
            var webUrl = "/app/#/?";
            var url = (isApp ? appUrl : webUrl);
            var hasOrderNo = false;

            try
            {
                _logger.LogInformation($"From Line Pay, transactionId:{transactionId}, orderId:{orderId}");
                var result = await _linePayService.CancelAsync(transactionId, orderId);
                if (result.Success)
                {
                    url += $"orderNo={result.Value}";
                    hasOrderNo = true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Line Pay 'Cancel' has error.");
            }

            return ContentOrRedirect(isApp, url, isConfirm: false, isCancel: true, hasOrderNo: hasOrderNo);
        }

        private IActionResult ContentOrRedirect(bool isApp, string url, bool isConfirm = false, bool isCancel = false, bool hasOrderNo = false)
        {
            _logger.LogInformation($"ContentOrRedirect, isApp:{isApp}, url:{url}");

            var msg = "付款成功，關閉頁面";

            if (isConfirm && !hasOrderNo)
            {
                msg = "付款失敗，關閉頁面";
            }
            else if (isCancel)
            {
                msg = "取消交易，關閉頁面";
            }

            // for app
            if (isApp)
            {
                url += "&openExternalBrowser=1";
                _logger.LogInformation($"--- verify url: {url}");
                //return Redirect(url);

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
