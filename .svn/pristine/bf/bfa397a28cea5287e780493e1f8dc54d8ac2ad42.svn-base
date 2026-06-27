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
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;
using static Google.Apis.Requests.BatchRequest;

namespace SimplCommerce.Module.Core.Services
{
    public class EcSaleOrderPaymentService : ERPApiService, IEcSaleOrderPaymentService
    {
        
        private readonly ILogger _logger;
        private readonly IRepository<PlatformInfo> _platformInfoRepo;
        private readonly IRepository<PlatformAllowedIP> _platformAllowedIPRepo;
        private readonly IRepository<PlatformAuth> _platformAuthRepo;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IApiLogService _apiLogService;

        public EcSaleOrderPaymentService(ILoggerFactory loggerFactory, IConfiguration config
            , IRepository<PlatformInfo> platformInfoRepo
            , IRepository<PlatformAllowedIP> platformAllowedIPRepo
            , IRepository<PlatformAuth> platformAuthRepo
            , IRepository<PosToken> posTokenRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<SystemValue> systemValueRepository
            , IApiLogService apiLogService) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _platformInfoRepo = platformInfoRepo;
            _platformAllowedIPRepo = platformAllowedIPRepo;
            _platformAuthRepo = platformAuthRepo;
            _posTokenRepository = posTokenRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _systemValueRepository = systemValueRepository;
            _apiLogService = apiLogService;
        }


        #region API-44
        public class GetExtenalAPI44 : Callable
        {
            /// <summary>
            /// 呼叫所需參數
            /// </summary>
            public class InputData
            {
                #region properties
                public string EcOrderNo { get; set; }

                public DateTime OrderPaymentTime { get; set; }

                public DateTime? MeasurementsDataConfirmTime { get; set; }
                public string? MeasurementsData { get; set; }
                public string UpperMeasurementsData { get; set; }
                public string LowerMeasurementsData { get; set; }
                public string CoatMeasurementsData { get; set; }
                public string OtherMeasurementsData { get; set; }
                #endregion
            }

            /// <summary>
            /// 回應參數物件
            /// </summary>
            public class OutputData
            {
                #region properties
                public int ResponseCode { get; set; }

                public string EcOrderNo { get; set; }
                #endregion
            }
          

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; private set; } 

            /// <summary>
            /// 呼叫外部平台API的URI
            /// </summary>
            /// <returns>URI</returns>
            protected internal override string GetURI()
            {
                return SimplConstants.ERP_API_44;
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
                
            }
        }

        public GetExtenalAPI44 GetAPI44(string apiKey, string secret, EcSaleOrderPaymentRequest req)
        {
            string execDesc = "呼叫外部API[EC平台銷售訂單]付款成立";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(req, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            try
            {
                GetExtenalAPI44 o = new GetExtenalAPI44();
                o.Input.EcOrderNo = req.EcOrderNo;
                o.Input.OrderPaymentTime = req.OrderPaymentTime;               
                o.Input.MeasurementsDataConfirmTime = req.MeasurementsDataConfirmTime;
                o.Input.MeasurementsData = req.MeasurementsData;
                o.Input.UpperMeasurementsData = req.UpperMeasurementsData;
                o.Input.LowerMeasurementsData = req.LowerMeasurementsData;
                o.Input.CoatMeasurementsData = req.CoatMeasurementsData;
                o.Input.OtherMeasurementsData = req.OtherMeasurementsData;

                ApiLog apiLog = new ApiLog();
                apiLog.ApiId = 44;
                apiLog.RequestIp = "127.0.0.1";
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = "";
                apiLog.RequestBody = JsonConvert.SerializeObject(req, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                _logger.LogInformation($"{execDesc}:請求，參數: {JsonConvert.SerializeObject(o.Input, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                int count = 1;
                bool success = false;
                Call(apiKey, secret, o, 120);
                //Task execTask = Task.Factory.StartNew(async () =>
                //{
                //    while (count < 5 && success == false)
                //    {
                //        try
                //        {
                //            await Task.Run(() => Call(apiKey, secret, o, 120));
                //            if (o.Output != null)
                //            {
                //                if (o.Output.ResponseCode == 200 || o.Output.ResponseCode == 702)
                //                {
                //                    success = true;
                //                }
                //            }
                //            count++;
                //        }
                //        catch (Exception ex)
                //        {
                //            _logger.LogError(ex, "Paid Order has exception");
                //            count++;
                //        }
                //    }
                //});

                _logger.LogInformation($"{execDesc}:回應，參數:{JsonConvert.SerializeObject(o.Output, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                apiLog.ResponseHeader = "";
                apiLog.ResponseStatusCode = o.Output?.ResponseCode.ToString();
                apiLog.ResponseBody = o.Output == null ? "" : JsonConvert.SerializeObject(o.Output, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 2;
                apiLog.ResponseIp = "";
                apiLog.ResponseTime = DateTime.Now;

                if (o.Output != null)
                {
                    if (o.Output.ResponseCode == 702)
                    {
                        apiLog.ErrorMessages = "資料重複傳送-相同[EC平台銷售訂單]付款資訊重複傳送";
                    }
                    if (o.Output.ResponseCode == 991)
                    {
                        apiLog.ErrorMessages = "系統錯誤-授權碼認證失敗";
                    }
                    if (o.Output.ResponseCode == 992)
                    {
                        apiLog.ErrorMessages = "系統錯誤-非合法來源IP";
                    }
                    if (o.Output.ResponseCode == 993)
                    {
                        apiLog.ErrorMessages = "系統錯誤-資料庫無回應";
                    }
                    if (o.Output.ResponseCode == 994)
                    {
                        apiLog.ErrorMessages = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外";
                    }
                }
                else
                {
                    apiLog.ErrorMessages = "Response為null";
                }

                _apiLogService.SaveApiLog(apiLog);
                //始終都沒收到回應的狀況
                //if (count == 5 && success == false)
                //{
                //    if (o.Output != null)
                //    {
                //        o.Output.ResponseCode = 996;
                //        o.Output.EcOrderNo = req.EcOrderNo;
                //        _logger.LogInformation($"{execDesc}:回應，參數:{JsonConvert.SerializeObject(o.Output)}");

                //    }
                //}
                //o.Output.ResponseCode = 200;
                //o.Output.EcOrderNo = req.EcOrderNo;

                return o;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API[EC平台銷售訂單]付款發生錯誤");
                return null;
            }
        }

        #endregion

    }
}
