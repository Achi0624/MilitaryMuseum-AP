using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;

namespace SimplCommerce.Module.Core.Services
{
    public class ERPApiService : IERPApiService
    {
        private readonly ILogger _logger;
        private readonly bool _callERPApi = false;

        public ERPApiService(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
        }

        public ERPApiService(ILoggerFactory loggerFactory, IConfiguration config)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _callERPApi = config != null ? config["config:callERPApi"].Equals("true", StringComparison.OrdinalIgnoreCase) : false;
        }

        /// <summary>
        /// 共用物件呼叫變數
        /// </summary>
        /// <typeparam name="T">物件類型</typeparam>
        /// <param name="apiKey">apiKey</param>
        /// <param name="secret">secret</param>
        /// <param name="callable">Callable物件</param>
        /// <returns>T物件類型</returns>
        public T Call<T>(string apiKey, string secret, T callable, int setTimeOutSec = 100) where T : Callable
        {
            CallExternalApi exApi = new CallExternalApi(new CallExternalApi.Settings
            {
                UrlPrefix = SimplConstants.ERP_API_URL_PREFIX,
                TimeOutSec = setTimeOutSec
            });
            
            _logger.LogInformation($"urlPrefix:{exApi.settings.UrlPrefix}, TimeOutSec:{exApi.settings.TimeOutSec}, apiKey: {apiKey}, secret: {secret}, _callERPApi: {_callERPApi}");
            //if ((DateTime.Now - exApi.LastGetTokenTime).TotalMinutes > 10)
            //{
            //    GetToken gt = new GetToken();
            //    gt.Input.ApiKey = apiKey;
            //    gt.Input.Secret = secret;
            //    _logger.LogInformation($"取得ERP Beaer Token 請求；參數:{JsonConvert.SerializeObject(gt.Input)}");
            //    exApi.Call(gt);
            //    _logger.LogInformation($"取得ERP Beaer Token 回應；參數:{JsonConvert.SerializeObject(gt.Output)}");
            //}
            if (_callERPApi)
            {
                 _logger.LogInformation($"呼叫外部API請求");
                exApi.Call(callable);
                 _logger.LogInformation($"呼叫外部API回應");
            }
            return callable;
        }

        /// <summary>
        /// 呼叫外部API範例
        /// </summary>
        /// <param name="apiKey">外部平台提供API Key</param>
        /// <param name="secret">外部平台提供API Secret</param>
        /// <param name="parameterA">傳遞參數 Secret</param>
        /// <returns>取回物件</returns>
        public GetExtenalExample GetExtenalExample(string apiKey, string secret, string parameterA)
        {
            string execDesc = "呼叫外部API[範例方法]";
            try
            {
                GetExtenalExample o = new GetExtenalExample();
                o.Input.ParameterA = parameterA;
                _logger.LogInformation($"{execDesc}:請求", new { o.Input });
                Call(apiKey, secret, o);
                _logger.LogInformation($"{execDesc}:回應", new { o.Output });
                return o;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API發生錯誤");
                return null;
            }
        }
    }
}
