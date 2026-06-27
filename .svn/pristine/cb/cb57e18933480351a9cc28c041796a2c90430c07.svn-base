using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure;
using static Org.BouncyCastle.Bcpg.Attr.ImageAttrib;

namespace SimplCommerce.Module.Core.Services
{
    public class RecaptchaService : IRecaptchaService
    {
        private string recaptcha2Key;
        private readonly ILogger _logger;

        public RecaptchaService(IConfiguration configuration, ILoggerFactory loggerFactory)
        {
            recaptcha2Key = configuration["config:recaptcha2Key"];
            _logger = loggerFactory.CreateLogger<RecaptchaService>();
        }

        public async Task<Result> SiteVerify(string responseToken)
        {
            if (string.IsNullOrWhiteSpace(responseToken))
            {
                return Result.Fail("驗證失敗");
            }
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = "https://www.google.com/recaptcha/api/siteverify";
                    IEnumerable<KeyValuePair<string, string>> paramt = new List<KeyValuePair<string, string>>()
                    {
                        new KeyValuePair<string,string>("secret", recaptcha2Key),
                        new KeyValuePair<string,string>("response", responseToken)
                    };
                    HttpResponseMessage response = await client.PostAsync(url, new FormUrlEncodedContent(paramt));
                    if (response != null)
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            // 取得呼叫完成 API 後的回報內容
                            string strResult = await response.Content.ReadAsStringAsync();
                            _logger.LogDebug("RecaptchaVerify, strResult:{}", strResult);
                            Dictionary<string, object> resp = JsonConvert.DeserializeObject<Dictionary<string, object>>(strResult);
                            bool success = (bool) resp["success"];
                            if (success)
                            {
                                return Result.Ok();
                            }
                            else
                            {
                                return Result.Fail("驗證失敗");
                            }
                        }
                        else
                        {
                            _logger.LogDebug("RecaptchaVerify, response code:{}", response.StatusCode);
                            return Result.Fail<string>("請求失敗");
                        }
                    }
                    else
                    {
                        _logger.LogDebug("RecaptchaVerify, response null");
                        return Result.Fail<string>("未收到回應");
                    }
                }
                catch(Exception ex)
                {
                    _logger.LogError(ex, "RecaptchaVerify error.");
                    return Result.Fail("驗證失敗");
                }
            }
        }
    }
}
