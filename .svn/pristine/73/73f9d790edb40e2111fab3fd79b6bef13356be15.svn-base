using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Orders.Services;

namespace SimplCommerce.Module.Orders.Areas.Orders.Controllers
{
    [Area("Orders")]
    [Route("api/public/ecpay")]
    public class EcPayApiPublicController : Controller
    {
        private readonly string AppScheme;
        private readonly string WebsiteDomain;
        private readonly string PaymentServerUrl;

        private readonly IMemberService _memberService;
        private readonly IOrderService _orderService;
        private readonly IEcPayService _ecPayService;
        private readonly ILogger _logger;
        private readonly Random r = new Random();

        public EcPayApiPublicController(IMemberService memberService, IOrderService orderService, IEcPayService ecPayService,
            IConfiguration configuration, ILoggerFactory loggerFactory)
        {
            AppScheme = configuration["config:AppScheme"];
            WebsiteDomain = configuration["config:WebsiteDomain"];
            PaymentServerUrl = configuration["Payment:EcPay:ServerUrl"];

            _memberService = memberService;
            _ecPayService = ecPayService;
            _orderService = orderService;
            _logger = loggerFactory.CreateLogger<OrderApiPublicController>();
        }

        #region 站內付2.0
        /// <summary>
        /// 取得綠界付款廠商驗證碼
        /// </summary>
        /// <param name="form"></param>
        /// <returns>
        ///  0: 成功，回傳 token
        /// -1: apiToken 錯誤
        /// -2: 查無訂單
        /// -3: 非綠界訂單
        /// -4: 訂單已付款/取消
        /// -9: 綠界API執行失敗
        /// </returns>
        [HttpPost("get-token")]
        public async Task<IActionResult> GetToken([FromBody] EcPayGetTokenForm form)
        {
            if (form == null || !form.Validate())
            {
                return BadRequest();
            }

            try
            {
                GetUserForm u = _memberService.GetUser(form.ApiToken);
                if (u == null || u.User == null || !u.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -1 },
                        { "message", "apiToken 錯誤" }
                    });
                }

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -2 },
                        { "message", "查無訂單" }
                    });
                }

                if (order.PaymentMethod != (int)OrderPaymentMethod.EcPay)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -3 },
                        { "message", "非綠界訂單" }
                    });
                }

                if (order.OrderStatus != (int)OrderStatusSale.PendingPayment && order.OrderStatus != (int)OrderStatusSale.PaymentFailed)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -4 },
                        { "message", "訂單已" + (order.OrderStatus == (int)OrderStatusSale.Canceled ? "取消" : "付款") }
                    });
                }

                List<OrderProductDetail> detailList = _orderService.QueryOrderProductDetail(order.Id);
                bool isApp = new string[] { "ios", "android" }.Any(x => x.Equals(form.device, StringComparison.OrdinalIgnoreCase));
                var result = await _ecPayService.GetTokenByTrade(order, detailList, u.User, isApp);
                if (result.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", 0 },
                        { "message", "" },
                        { "merchantTradeNo", result.Value.Item1 },
                        { "token", result.Value.Item2 }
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
                _logger.LogError(ex, "取得綠界付款廠商驗證碼發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 建立綠界交易
        /// </summary>
        /// <param name="form"></param>
        /// <returns>
        ///  0: 成功，回傳 token
        /// -1: apiToken 錯誤
        /// -2: 查無訂單
        /// -3: 非綠界訂單
        /// -4: 訂單已付款/取消
        /// -9: 綠界API執行失敗
        /// </returns>
        [HttpPost("create-payment")]
        public async Task<IActionResult> CreatePayment([FromBody] EcPayCreatePaymentForm form)
        {
            if (form == null || !form.Validate())
            {
                return BadRequest();
            }

            try
            {
                GetUserForm u = _memberService.GetUser(form.ApiToken);
                if (u == null || u.User == null || !u.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -1 },
                        { "message", "apiToken 錯誤" }
                    });
                }

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -2 },
                        { "message", "查無訂單" }
                    });
                }

                if (order.PaymentMethod != (int)OrderPaymentMethod.EcPay)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -3 },
                        { "message", "非綠界訂單" }
                    });
                }

                if (order.OrderStatus != (int)OrderStatusSale.PendingPayment && order.OrderStatus != (int)OrderStatusSale.PaymentFailed)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -4 },
                        { "message", "訂單已" + (order.OrderStatus == (int)OrderStatusSale.Canceled ? "取消" : "付款") }
                    });
                }

                var result = await _ecPayService.CreatePayment(form.MerchantTradeNo, form.PayToken);
                if (result.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", 0 },
                        { "message", "" },
                        { "ThreeDURL", result.Value }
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
                _logger.LogError(ex, "建立綠界交易發生錯誤");
                return BadRequest();
            }
        }
        
        [HttpPost("result")]
        public async Task<IActionResult> PayResult([FromBody] EcPayResultForm form)
        {
            try
            {
                _logger.LogInformation("PayResult, data:{0}", form);
                var result = await _ecPayService.PayResult(form);
                _logger.LogInformation("PayResult, success:{0}, message:{1}", result.Success, result.Error);
                if (result.Success)
                {
                    return Ok("1|OK");
                }
                else
                {
                    return Ok("0|Fail");
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "PayResult has error.");
                return Ok("0|Fail");
            }
        }

        /// <summary>
        /// 付款結果通知
        /// 回傳頁面
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("payment/result")]
        [HttpPost("payment/result/app")]
        public async Task<IActionResult> OrderResult([FromForm] string ResultData)
        {
            bool isApp = Request.Path.Value.Contains("/app", StringComparison.OrdinalIgnoreCase);
            StringBuilder url = new StringBuilder(isApp ? $"{AppScheme}{WebsiteDomain}/paydone" : "/app/#/");
            string msg = "付款失敗，關閉頁面";
            try
            {
                _logger.LogInformation("OrderResult, data:{0}", ResultData);
                var result = await _ecPayService.OrderResultAsync(ResultData);
                if (result.Success)
                {
                    msg = "付款成功，關閉頁面";
                }
                if (!string.IsNullOrWhiteSpace(result.Value))
                {
                    url.Append("?orderNo=" + result.Value);
                }
                return new ContentResult
                {
                    Content = $"<!DOCTYPE html><html lang=\"zh-Hant-TW\"><head><script> window.location.href = '{url}'; </script></head><body><a href='{url}'>{msg}</a></body></html>",
                    ContentType = "text/html"
                };
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "OrderResult has error.");
                return new ContentResult
                {
                    Content = $"<!DOCTYPE html><html lang=\"zh-Hant-TW\"><head><script> window.location.href = '{url}'; </script></head><body><a href='{url}'>{msg}</a></body></html>",
                    ContentType = "text/html"
                };
            }
        }
        #endregion 站內付2.0

        #region 全方位
        [HttpPost("aio/check-out")]
        public async Task<IActionResult> AioCheckOut([FromBody] EcPayCheckOutForm form)
        {
            if (form == null || !form.Validate())
            {
                return BadRequest();
            }

            try
            {
                GetUserForm u = _memberService.GetUser(form.ApiToken);
                if (u == null || u.User == null || !u.Success)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -1 },
                        { "message", "apiToken 錯誤" }
                    });
                }

                Order order = await _orderService.QueryOrder(u.User, form.OrderNo);
                if (order == null)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -2 },
                        { "message", "查無訂單" }
                    });
                }

                if (order.PaymentMethod != (int)OrderPaymentMethod.EcPay)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -3 },
                        { "message", "非綠界訂單" }
                    });
                }

                if (order.OrderStatus != (int)OrderStatusSale.PendingPayment && order.OrderStatus != (int)OrderStatusSale.PaymentFailed)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -4 },
                        { "message", "訂單已" + (order.OrderStatus == (int)OrderStatusSale.Canceled ? "取消" : "付款") }
                    });
                }

                List<OrderProductDetail> detailList = _orderService.QueryOrderProductDetail(order.Id);
                bool isApp = new string[] { "ios", "android" }.Any(x => x.Equals(form.device, StringComparison.OrdinalIgnoreCase));
                Hashtable result = _ecPayService.CheckOut(order, detailList, u.User, isApp);
                if (result != null)
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", 0 },
                        { "message", "" },
                        { "serverUrl", PaymentServerUrl + "/Cashier/AioCheckOut/V5" },
                        { "parameters", result }
                    });
                }
                else
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "code", -9 },
                        { "message", "參數錯誤" }
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得綠界付款廠商驗證碼發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("aio/encrypt")]
        public IActionResult AioEncrypt([FromBody] EcPayCheckOutForm form)
        {
            _logger.LogInformation("QQQ:" + form.ToString());
            if (form == null || !form.Validate())
            {
                return BadRequest();
            }

            try
            {
                return Json(new Dictionary<string, object>()
                {
                    { "code", 0 },
                    { "value", _ecPayService.EncryptFormData(form.ToString()) }
                });
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Encrypt form data has error.");
                return BadRequest();
            }
        }

        [HttpPost("aio/check-out-encrypt")]
        public async Task<IActionResult> AioCheckOutEncrypt([FromForm] string EncryptData)
        {
            System.Diagnostics.Debug.WriteLine("QQQ:" + EncryptData);
            EcPayCheckOutForm form = null;
            try
            {
                string decryptData = _ecPayService.DecryptFormData(EncryptData);
                form = JsonConvert.DeserializeObject<EcPayCheckOutForm>(decryptData);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Decrypt form data has error.");
                return BadRequest();
            }
            return await AioCheckOut(form);
        }

        [HttpPost("aio/result")]
        public async Task<IActionResult> AioPayResult([FromForm] EcPayAioCheckOutReturnForm form)
        {
            try
            {
                _logger.LogInformation("AioPayResult, data:{0}", form);
                var result = await _ecPayService.AioPayResultAsync(form);
                _logger.LogInformation("AioPayResult, success:{0}, message:{1}", result.Success, result.Error);
                if (result.Success)
                {
                    return Ok("1|OK");
                }
                else
                {
                    return Ok("0|Fail");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AioPayResult has error.");
                return Ok("0|Fail");
            }
        }

        /// <summary>
        /// 付款結果通知
        /// 回傳頁面
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("aio/payment/result")]
        [HttpPost("aio/payment/result/app")]
        public async Task<IActionResult> AioOrderResult([FromForm] EcPayAioCheckOutReturnForm form)
        {
            foreach (KeyValuePair<string, StringValues> name in Request.Form)
            {
                _logger.LogInformation("AioOrderResult, name:{0}, value:{1}", name.Key, name.Value);
            }
            bool isApp = Request.Path.Value.Contains("/app", StringComparison.OrdinalIgnoreCase);
            StringBuilder url = new StringBuilder(isApp ? $"{AppScheme}{WebsiteDomain}/paydone" : "/app/#/");
            string msg = "付款失敗，關閉頁面";
            try
            {
                _logger.LogInformation("AioOrderResult, data:{0}", form);
                var result = await _ecPayService.AioOrderResultAsync(form);
                _logger.LogInformation("AioOrderResult, success:{0}, message:{1}", result.Success, result.Error);
                if (result.Success)
                {
                    msg = "付款成功，關閉頁面";
                }
                if (!string.IsNullOrWhiteSpace(result.Value))
                {
                    url.Append("?orderNo=" + result.Value);
                }
                return new ContentResult
                {
                    Content = $"<!DOCTYPE html><html lang=\"zh-Hant-TW\"><head><script> window.location.href = '{url}'; </script></head><body><a href='{url}'>{msg}</a></body></html>",
                    ContentType = "text/html"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OrderResult has error.");
                return new ContentResult
                {
                    Content = $"<!DOCTYPE html><html lang=\"zh-Hant-TW\"><head><script> window.location.href = '{url}'; </script></head><body><a href='{url}'>{msg}</a></body></html>",
                    ContentType = "text/html"
                };
            }
        }
        #endregion 全方位
    }
}
