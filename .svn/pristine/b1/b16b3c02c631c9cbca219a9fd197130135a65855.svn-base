using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;

using System.Security.Cryptography;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Configuration;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("exapi/example")]
    public class ExampleERPApiController : Controller
    {
        private readonly ILogger _logger;
        private readonly IERPApiService _iERPApiService;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IEmailSender _iEmailSender;

        private readonly IConfiguration _iConfiguration;

        public ExampleERPApiController(IConfiguration configuration, ILoggerFactory loggerFactory, IERPApiService iERPApiService, IEmailSender iEmailSender, IOrderNoticeService orderNoticeService)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _iConfiguration = configuration;
            _iERPApiService = iERPApiService;
            _iEmailSender = iEmailSender;
            _orderNoticeService = orderNoticeService;
        }

        [HttpPost("call-other-api")]
        public async Task<IActionResult> CallOtherApiExmaple([FromBody] ExternalApiViewModel form)
        {
            string execDesc = "呼叫外部平台範例";
            try
            {
                int code = 200;
                string errMsg = "";
                var res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                //string apiKey = EncryptionTool.GetRandamKey(16);
                //string secret = EncryptionTool.GetRandamKey(32);
                //System.Diagnostics.Debug.WriteLine($"----- apiKey: {apiKey}, Secret: {secret}");

                //string encrypt = EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, form.ParameterA);
                //System.Diagnostics.Debug.WriteLine($"----- encrypt: {encrypt}");
                string decrypt = EncryptionTool.DecryptWithPlatformAuth("RPSHGyvxWQLy1oiq", "RpdHaf7BBds6LNR5ZadLFqcw5g64jLCa", form.ParameterA);
                System.Diagnostics.Debug.WriteLine($"----- decrypt: {decrypt}");

                GetExtenalExample result = _iERPApiService.GetExtenalExample(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, form.ParameterA);
                if (result != null)
                {
                    System.Diagnostics.Debug.WriteLine($"----- result.Output: {JsonConvert.SerializeObject(result.Output, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    if (result.Output.ResponseCode == 200)
                    {
                        _logger.LogInformation($"{execDesc}成功");
                    }
                    else
                    {
                        code = result.Output.ResponseCode;
                        errMsg = $"{execDesc}-失敗，{result.Output.ResponseMsg}";
                        _logger.LogWarning($"{errMsg}");
                    }
                }

                res.Add("ResponseCode", code);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    res.Add("ResponseMsg", errMsg);
                }
                _logger.LogInformation($"{execDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗-發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("example_sha256withrsa")]
        public async Task<IActionResult> Sha256WithRsa([FromBody] ExternalApiViewModel form)
        {
            string execDesc = "呼叫外部平台範例";
            try
            {
                int code = 200;
                var res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                var iCashPayCreateOrderForm = new ICashCreateOrderForm
                {
                    PlatformID = "10524011",
                    MerchantID = "10524011",
                    MerchantTradeNo = "202401291331icptest001",
                    StoreID = "ICASH-001",
                    StoreName = "測試店名",
                    MerchantTradeDate = "2024/01/29 13:31:00",
                    TotalAmount = "100",
                    ItemAmt = "100",
                    UtilityAmt = "0",
                    ItemNonRedeemAmt = "100",
                    UtilityNonRedeemAmt = "0",
                    NonPointAmt = "0",
                    TradeMode = "2",
                    CallbackURL = "http://localhost/api/ICPCallback?TradeNo=202401291331icptest001",
                    RedirectURL = "http://localhost/CompletedPayment?TradeNo=202401291331icptest001"
                };
                var jsonRequest = JsonConvert.SerializeObject(iCashPayCreateOrderForm, Formatting.None);
                _logger.LogInformation($"{execDesc}CheckPoint；jsonRequest:{jsonRequest}");
                var encData = EncryptionTool.EncryptWithAes256CBC(_iConfiguration["Payment:iCashPay:AesIV"], _iConfiguration["Payment:iCashPay:AesKey"], jsonRequest);
                _logger.LogInformation($"{execDesc}CheckPoint；encData:{encData}");
                
                string rsaPrivateKey = _iConfiguration["Payment:iCashPay:ClientPrivateKey"];
                string strSigned = EncryptionTool.SignWithSHA256RSA(rsaPrivateKey, encData);
                _logger.LogInformation($"{execDesc}CheckPoint；strSigned:{strSigned}");

                string rsaPublicKey = _iConfiguration["Payment:iCashPay:ClientPublicKey"];
                _logger.LogInformation($"{execDesc}CheckPoint；rsaPublicKey:{rsaPublicKey}");
                bool verifySignResult = EncryptionTool.VerifySignWithSHA256RSA(rsaPublicKey, strSigned, encData);
                _logger.LogInformation($"{execDesc}CheckPoint；verifySignResult:{verifySignResult}");

                res.Add("ResponseCode", code);
                res.Add("ResponseMsg", strSigned);
                _logger.LogInformation($"{execDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗-發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("call-send-mail-example")]
        public async Task<IActionResult> CallSendMailExmaple([FromBody] ExampleSendMailViewModel form)
        {
            string execDesc = "寄送夾帶檔案信件範例";
            try
            {
                int code = 200;
                string errMsg = "";
                var res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                if (form.hasFile)
                {
                    byte[] fileContent = new byte[] { 0x00 };
                    string fileName = "QQ.txt";
                    string fileContentType = "text/plain";
                    await _iEmailSender.SendEmailWithFileAsync(form.email, "測試寄信內容", form.body, fileContent, fileName, fileContentType, false);
                }
                else
                {
                    await _iEmailSender.SendEmailAsync(form.email, "測試寄信內容", form.body, false);
                }

                res.Add("ResponseCode", code);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    res.Add("ResponseMsg", errMsg);
                }
                _logger.LogInformation($"{execDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗-發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("send-notification")]
        public async Task<IActionResult> SendNotification([FromBody] ExmapleSendNotificationViewModel form)
        {
            string execDesc = "發送推播測試";
            try
            {
                int code = 200;
                string errMsg = "";
                var res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore } )}");

                

                res.Add("ResponseCode", code);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    res.Add("ResponseMsg", errMsg);
                }
                _logger.LogInformation($"{execDesc}結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗-發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 寄送訂單取貨//退款完成推播
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("notice")]
        public async Task<IActionResult> OrderNotice([FromBody] OrderNoticeForm form)
        {
            ApiLog apiLog = new ApiLog();
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    message = "訂單編號為null。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("訂單編號為null。");
                    return Json(res);
                }
                if (form.Class == 0)
                {
                    message = "通知分類不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("通知分類不能為空");
                    return Json(res);
                }
                if (!form.IsPush)
                {
                    message = "是否推播不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("是否推播不能為空");
                    return Json(res);
                }
                if (!form.IsSms)
                {
                    message = "是否寄送簡訊不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("是否寄送簡訊不能為空。");
                    return Json(res);
                }
                if (!form.IsEmail)
                {
                    message = "是否寄送Email不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("是否寄送Email不能為空。");
                    return Json(res);
                }
                if (!form.IsRightNow)
                {
                    message = "是否立即發送不能為空。";
                    success = false;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("是否立即發送不能為空。");
                    return Json(res);
                }


                bool result = await _orderNoticeService.OrderNotice(form);
                if (result == true)
                {
                    message = "寄送訊息成功。";
                    success = true;
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogInformation(message);
                }
                else
                {
                    message = "訂單不存在，無法寄送訊息。";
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
    }
}
