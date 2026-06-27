using System.Drawing;
using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SimplCommerce.Module.Core.Services;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("captcha")]
    public class CaptchaController : Controller
    {
        private readonly ICaptchaService _captchaService;
        private readonly ILogger _logger;

        public CaptchaController(ICaptchaService captchaService, ILoggerFactory loggerFactory)
        {
            _captchaService = captchaService;
            _logger = loggerFactory.CreateLogger<CaptchaController>();
        }

        [HttpGet("gen/{type}")]
        public JsonResult GenerateCheckCode(string type)
        {
            try
            {
                string sessId = _captchaService.GenerateCheckCode(type);
                if (string.IsNullOrWhiteSpace(sessId))
                {
                    return Json(new Dictionary<string, object>() {
                        { "success", false }
                    });
                }
                else
                {
                    return Json(new Dictionary<string, object>() {
                        { "success", true },
                        { "sessId", sessId }
                    });
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"GenerateCheckCode type:{GenerateCheckCode} has error.");
                return Json(new Dictionary<string, object>() {
                    { "success", false }
                });
            }
        }


        [HttpGet("img/{sessId}")]
        [ResponseCache(NoStore = true)]
        public IActionResult CaptchaImage(string sessId)
        {
            try
            {
                Captcha captcha = _captchaService.GetCaptcha(sessId);
                if (captcha != null && !string.IsNullOrWhiteSpace(captcha.CheckCode))
                {
                    return File(CreateCheckCodeImage(captcha.CheckCode), "image/Png");
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"CaptchaImage sessId:{sessId} has error.");
                return NotFound();
            }
        }

        [HttpPost("checkCode")]
        [ResponseCache(NoStore = true)]
        public IActionResult CheckCode(string sessId, string checkCode)
        {
            try
            {
                var message = "";
                var success = true;
                DateTime now = DateTime.Now;
                DateTime today = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);


                if (!_captchaService.VerifyCheckCode(sessId, CaptchaService.TYPE_CS_ADD_CASE, checkCode))
                {
                    return Json(new Dictionary<string, object>()
                    {
                        { "success", false },
                        { "message", "圖形驗證碼輸入錯誤。" }
                    });
                }

                var res = new Dictionary<string, object>();
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"CaptchaImage sessId:{sessId} has error.");
                return NotFound();
            }
        }

        private byte[] CreateCheckCodeImage(string checkCode, int lines = 10)
        {
            int iWidth = (int)Math.Ceiling(checkCode.Length * 25m);
            int iHeight = 45;
            Bitmap image = new Bitmap(iWidth, iHeight);
            Graphics g = Graphics.FromImage(image);

            try
            {
                g.Clear(Color.White);
                Font f = new Font("微軟正黑體", 20, (FontStyle.Bold | FontStyle.Italic));
                System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0, 0, image.Width, image.Height), Color.Black, Color.Black, 2, true);
                char[] codeArray = checkCode.ToCharArray();
                for (int i = 0; i < codeArray.Length; i++)
                {
                    byte[] num = new byte[1];
                    RandomNumberGenerator.Create().GetBytes(num);
                    g.DrawString(codeArray[i].ToString(), f, brush, 5 + (i * 20), Convert.ToInt32(Convert.ToDouble(num[0]) / 255 * 10));
                }
                for (int i = 0; i < lines; i++)
                {
                    byte[] num = new byte[2];
                    RandomNumberGenerator.Create().GetBytes(num);
                    int x1 = Convert.ToInt32(Convert.ToDouble(num[0]) / 255 * image.Width);
                    int x2 = Convert.ToInt32(Convert.ToDouble(num[1]) / 255 * image.Width);
                    g.DrawLine(new Pen(Color.Black, 1), x1, 0, x2, image.Height);
                }
                using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                {
                    image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    return ms.ToArray();
                }
            }
            finally
            {
                g.Dispose();
                image.Dispose();
            }
        }
    }
}
