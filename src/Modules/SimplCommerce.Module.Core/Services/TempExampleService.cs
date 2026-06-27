using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class TempExampleService : ERPApiService, ITempExampleService
    {
        
        private readonly ILogger _logger;
        private readonly IRepository<PlatformInfo> _platformInfoRepo;
        private readonly IRepository<PlatformAllowedIP> _platformAllowedIPRepo;
        private readonly IRepository<PlatformAuth> _platformAuthRepo;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;

        public TempExampleService(ILoggerFactory loggerFactory, IConfiguration config
            , IRepository<PlatformInfo> platformInfoRepo
            , IRepository<PlatformAllowedIP> platformAllowedIPRepo
            , IRepository<PlatformAuth> platformAuthRepo
            , IRepository<PosToken> posTokenRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<SystemValue> systemValueRepository) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _platformInfoRepo = platformInfoRepo;
            _platformAllowedIPRepo = platformAllowedIPRepo;
            _platformAuthRepo = platformAuthRepo;
            _posTokenRepository = posTokenRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _systemValueRepository = systemValueRepository;
        }


        #region API-12
        public class GetExtenalExampleAPI12 : Callable
        {
            /// <summary>
            /// 呼叫所需參數
            /// </summary>
            public class InputData
            {
                #region properties
                public DateTime MovementTimeStart { get; set; }

                public DateTime MovementTimeEnd { get; set; }
                #endregion
            }

            /// <summary>
            /// 回應參數物件
            /// </summary>
            public class OutputData
            {
                #region properties
                public int ResponseCode { get; set; }

                public string ResponseMsg { get; set; }

                public List<OutputDataItem> ItemList { get; set; } = new List<OutputDataItem>();
                #endregion
            }

            /// <summary>
            /// 若回應有物件列表，可宣告其他物件來承接
            /// </summary>
            public class OutputDataItem
            {
                public string ItemParameterA { get; set; }
                public string ItemParameterB { get; set; }
            }

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; private set; }

            /// <summary>
            /// 呼叫外部平台API的URI
            /// </summary>
            /// <returns>URI</returns>
            protected internal override string GetURI()
            {
                return "/exapi/get-pos-sale-order-permission";
            }

            protected internal override object GetInput()
            {
                return Input;
            }

            /// <summary>
            /// 若有需要特別轉換，可Override SetOutput方法 example
            /// </summary>
            /// <param name="externalApi"></param>
            /// <param name="json"></param>
            protected internal override void SetOutput(CallExternalApi externalApi, string json)
            {
                Output = JsonConvert.DeserializeObject<OutputData>(json);
                foreach (var item in Output.ItemList)
                {
                    //TODO
                }
            }
        }

        public GetExtenalExampleAPI12 GetExampleAPI12(string apiKey, string secret, string parameterA)
        {
            string execDesc = "呼叫外部API[範例方法]";
            try
            {
                GetExtenalExampleAPI12 o = new GetExtenalExampleAPI12();
                o.Input.MovementTimeStart = DateTime.Now;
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

        #endregion

    }
}
