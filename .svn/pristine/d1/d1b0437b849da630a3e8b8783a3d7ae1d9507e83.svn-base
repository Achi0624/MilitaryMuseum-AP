using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MathNet.Numerics.Providers.LinearAlgebra;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.PTG;
using Org.BouncyCastle.Crypto;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.SaleableService;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("exapi")]
    public class SaleableController : Controller
    {
        private readonly ILogger _logger;
        private readonly IRepository<PlatformInfo> _platformInfo;
        private readonly IRepository<PlatformAllowedIP> _platformAllowedIP;
        private readonly IRepository<PlatformAuth> _platformAuth;
        private readonly IExternalApiService _iExternalApiService;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Product> _ProductRepository;
        private readonly IRepository<ProductLink> _ProductLinkRepository;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IRepository<EcSaleableQuantityDailyClose> _ecSaleableQuantityDailyCloseRepository;
        private readonly IRepository<EcSaleableQuantityMovment> _ecSaleableQuantityMovmentRepository;
        private readonly IRepository<EcSaleableQuantityMovmentDetail> _ecSaleableQuantityMovmentDetailRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<OrderAuthorization> _orderAuthorizationRepository;
        private readonly ISaleableService _ecSaleableService;
        private readonly IApiLogService _apiLogServiceRepository;

        public SaleableController(ILoggerFactory loggerFactory
            , IRepository<PlatformInfo> platformInfo
            , IRepository<PlatformAllowedIP> platformAllowedIP
            , IRepository<PlatformAuth> platformAuth
            , IExternalApiService iExternalApiService
            , IRepository<User> userRepository
            , IRepository<PosToken> posTokenRepository
            , IRepository<Order> orderRepository
            , IRepository<Product> productRepository
            , IRepository<ProductLink> productLinkRepository
            , IRepository<ECSaleableQuantity> eCSaleableQuantityRepository
            , IRepository<EcSaleableQuantityDailyClose> ecSaleableQuantityDailyCloseRepository
            , IRepository<EcSaleableQuantityMovment> ecSaleableQuantityMovmentRepository
            , IRepository<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailRepository
            , IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository
            , IRepository<UserAddress> userAddressRepository
            , ISaleableService ecSaleableService
            , IRepository<OrderAuthorization> orderAuthorizationRepository
            , IApiLogService apiLogServiceRepository)
        {
            _platformInfo = platformInfo;
            _platformAllowedIP = platformAllowedIP;
            _platformAuth = platformAuth;
            _iExternalApiService = iExternalApiService;
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _posTokenRepository = posTokenRepository;
            _orderRepository = orderRepository;
            _ProductRepository = productRepository;
            _ProductLinkRepository = productLinkRepository;
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _ecSaleableQuantityDailyCloseRepository = ecSaleableQuantityDailyCloseRepository;
            _ecSaleableQuantityMovmentRepository = ecSaleableQuantityMovmentRepository;
            _ecSaleableQuantityMovmentDetailRepository = ecSaleableQuantityMovmentDetailRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _userAddressRepository = userAddressRepository;
            _ecSaleableService = ecSaleableService;
            _orderAuthorizationRepository = orderAuthorizationRepository;
            _apiLogServiceRepository = apiLogServiceRepository;
        }


        /// <summary>
        /// API-11 [生活ERP]異動[EC平台可銷售量]
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-saleable-quantity-movement-by-erp")]
        public async Task<IActionResult> UpdateSalesableQuantityMovementByErp([FromBody] UpdateSalesableQuantityMovementByErpViewModel form)
        {
            string execDesc = "API-11 [生活ERP]異動[EC平台可銷售量]";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 11;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                GetSalesableQuantityMovementByErpViewModel result = new GetSalesableQuantityMovementByErpViewModel();

                // 驗證BearerToken方式調整，接收回傳物件
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    res.Add("ResponseMsg", errMsg);
                    res.Add("ResponseCode", code);
                    _logger.LogWarning(errMsg);

                    apiLog.ResponseStatusCode = code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = errMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                int requestSystem = _iExternalApiService.CheckVerifyFrom(verifyResult);

                if (form == null || string.IsNullOrEmpty(form.EcSaleableQuantityMovementNo) || string.IsNullOrEmpty(Convert.ToString(form.MovementTime))
                    || string.IsNullOrEmpty(form.MovementReason) || form.MovementProductList == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                else
                {
                    bool hasMinus = false;
                    string minusMessage = "";
                    foreach (MovementProductList MovementProductItem in form.MovementProductList)
                    {
                        if (MovementProductItem.CurrentQuantity < 0)
                        {
                            minusMessage += $"商品條碼[{MovementProductItem.ProductBarCode}]為負庫存。\n";
                            hasMinus = true;
                        }
                    }
                    if (hasMinus) 
                    {
                        res.Add("ResponseMsg", minusMessage);
                        res.Add("ResponseCode", 727);
                        _logger.LogWarning(minusMessage);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "727";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        apiLog.ErrorMessages = minusMessage;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }

                    _logger.LogInformation("進入GetAPI11");
                    result = await _ecSaleableService.GetAPI11(form);
                    
                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = result.ResponseCode.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    if (result.ResponseCode != 200) 
                    {
                        if (result.ResponseCode == 701) 
                        {
                            ResponseMsg = "";
                            foreach (var ep in result.ErrorProductList)
                            {
                                ResponseMsg = ResponseMsg + ep.ProductBarCode + "：" + ep.ErrorReason + "\n";
                            }
                            
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 991)
                        {
                            ResponseMsg = "系統錯誤-授權碼認證失敗";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 992)
                        {
                            ResponseMsg = "系統錯誤-非合法來源IP";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 993)
                        {
                            ResponseMsg = "系統錯誤-資料庫無回應";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 994)
                        {
                            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                    }
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[生活ERP]異動[EC平台可銷售量]發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "[生活ERP]異動[EC平台可銷售量]發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// API-14 取得[生活ERP]異動[EC平台可銷售量]
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        //[HttpPost("check-ec-saleable-quantity-movement-by-ec")]
        //public async Task<IActionResult> ErpGetSalesableQuantityMovementByEc([FromBody] ErpGetSalesableQuantityMovementByEcViewModel form)
        //{
        //    try
        //    {
        //        string ResponseMsg = "";
        //        var res = new Dictionary<string, object>();                
        //        ErpGetResponeSalesableQuantityMovementByEcViewModel result = new ErpGetResponeSalesableQuantityMovementByEcViewModel();

        //        // 驗證BearerToken方式調整，接收回傳物件
        //        JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
        //        if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
        //        {
        //            int code = verifyResult.resultCode == -5 ? 992 : 991;
        //            string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", errMsg);
        //            res.Add("ResponseCode", code);
        //            return Json(res);
        //        }


        //        if (form == null || string.IsNullOrEmpty(Convert.ToString(form.MovementTimeStart)) || string.IsNullOrEmpty(Convert.ToString(form.MovementTimeEnd)))
        //        {
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 994);
        //            return Json(res);
        //        }
        //        else  { 
        //            if (form.MovementTimeStart > form.MovementTimeEnd)
        //            {
        //                ResponseMsg = "Request查詢條件錯誤-結束日期早於開始日期。";
        //                res.Add("ResponseMsg", ResponseMsg);
        //                res.Add("ResponseCode", 703);
        //                return Json(res);
        //            }
        //            if ((form.MovementTimeEnd.Subtract(form.MovementTimeStart)).Days > 1)
        //            {
        //                ResponseMsg = "Request查詢條件錯誤-時間區間超過1天。";
        //                res.Add("ResponseMsg", ResponseMsg);
        //                res.Add("ResponseCode", 704);
        //                return Json(res);
        //            }
        //            result = _ecSaleableService.GetAPI14(form);
        //        //    List<EcSaleableQuantityMovment> ecSaleableQuantityMovmentList = new List<EcSaleableQuantityMovment>();
        //        //    ecSaleableQuantityMovmentList = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentTime >= form.MovementTimeStart && x.MovmentTime <= form.MovementTimeEnd && x.MovmentSource == 1).ToList();

        //        //    result.ResponseCode = 200;
        //        //    result.EcSaleableQuantityMovementDataCount = ecSaleableQuantityMovmentList.Count();
        //        //    List<EcSaleableQuantityMovementList> ecSaleableQtyList = new List<EcSaleableQuantityMovementList>();
        //        //    EcSaleableQuantityMovementList ecSaleableQtyMoveList = new EcSaleableQuantityMovementList();
        //        //    foreach (EcSaleableQuantityMovment ecSaleableQuantityMovmentItem in ecSaleableQuantityMovmentList)
        //        //    {
        //        //        List<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailList = new List<EcSaleableQuantityMovmentDetail>();
        //        //        ecSaleableQuantityMovmentDetailList = _ecSaleableQuantityMovmentDetailRepository.Query().Where(x => x.MovmentId == ecSaleableQuantityMovmentItem.Id).ToList();
                        
        //        //        ecSaleableQtyMoveList.EcSaleableQuantityMovementNo = ecSaleableQuantityMovmentItem.MovmentNo;
        //        //        ecSaleableQtyMoveList.MovementTime = ecSaleableQuantityMovmentItem.MovmentTime;
        //        //        ecSaleableQtyMoveList.MovementType = ecSaleableQuantityMovmentItem.MovmentType;
        //        //        ecSaleableQtyMoveList.MovementOrderNo = ecSaleableQuantityMovmentItem.OrderNo;

        //        //        List<ErpMovementProductList> erpMoveProdList = new List<ErpMovementProductList>();
        //        //        ErpMovementProductList erpMoveProductList = new ErpMovementProductList();
        //        //        foreach (EcSaleableQuantityMovmentDetail EcSaleableQuantityMovmentDetailItem in ecSaleableQuantityMovmentDetailList)
        //        //        {
        //        //            erpMoveProductList.ProductBarCode = EcSaleableQuantityMovmentDetailItem.BarCode;
        //        //            erpMoveProductList.QuantityAdjustment = EcSaleableQuantityMovmentDetailItem.QuantityAdjustment;
        //        //            erpMoveProductList.MovementQuantity = EcSaleableQuantityMovmentDetailItem.MovmentQuantity;

        //        //            erpMoveProdList.Add(erpMoveProductList);                            
        //        //        }
        //        //        ecSaleableQtyMoveList.ErpMovementProductList = erpMoveProdList;
        //        //        ecSaleableQtyList.Add(ecSaleableQtyMoveList);
        //        //    }
        //        //    result.EcSaleableQuantityMovementList = ecSaleableQtyList;
        //        }               
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "取得[生活ERP]異動[EC平台可銷售量]發生錯誤");
        //        return BadRequest();
        //    }
        //}
    

        /// <summary>
        /// API-15 [EC平台可銷售量]日結
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        //[HttpPost("ec-saleable-quantity-daily-close")]
        //public async Task<IActionResult> CompareSalesableQuantityDailyCloseByErp([FromBody] CompareSalesableQuantityDailyByErpViewModel form)
        //{
        //    ApiLog apiLog = new ApiLog();
        //    string ResponseMsg = "";
        //    try
        //    {
        //        string resheader = "";
        //        string reqheader = "";
        //        foreach (var value in Request.Headers)
        //        {
        //            reqheader = reqheader + value.ToString() + "\n";
        //        }
        //        apiLog.ApiId = 15;
        //        apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
        //        apiLog.RequestTime = DateTime.Now;
        //        apiLog.RequestMethod = "Post";
        //        apiLog.RequestHeader = reqheader;
        //        apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

        //        var res = new Dictionary<string, object>();
        //        CompareResponeSalesableQuantityDailyByErpViewModel result = new CompareResponeSalesableQuantityDailyByErpViewModel();

        //        // 驗證BearerToken方式調整，接收回傳物件
        //        JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
        //        if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
        //        {
        //            int code = verifyResult.resultCode == -5 ? 992 : 991;
        //            string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", errMsg);
        //            res.Add("ResponseCode", code);

        //            apiLog.ResponseStatusCode = code.ToString();
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 1;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            foreach (var value in Response.Headers)
        //            {
        //                resheader = resheader + value.ToString() + "\n";
        //            }
        //            apiLog.ResponseHeader = resheader;
        //            apiLog.ErrorMessages = errMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }
        //        int requestSystem = _iExternalApiService.CheckVerifyFrom(verifyResult);

        //        if (form == null || string.IsNullOrEmpty(Convert.ToString(form.DailyCloseDate)) || string.IsNullOrEmpty(Convert.ToString(form.ErpDailyCloseTime))
        //            || form.DailyCloseProductDataCount <= 0 || form.DailyCloseProductList == null)
        //        {
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 994);

        //            apiLog.RequestSystem = requestSystem;
        //            apiLog.ResponseStatusCode = "994";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 1;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            foreach (var value in Response.Headers)
        //            {
        //                resheader = resheader + value.ToString() + "\n";
        //            }
        //            apiLog.ResponseHeader = resheader;
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);

        //            return Json(res);
        //        }
        //        else
        //        {
        //            result = _ecSaleableService.GetAPI15(form);
        //            //var preBarCode = "";
        //            //foreach (DailyCloseProductList tmpDailyCloseProductItem in form.DailyCloseProductList.OrderBy(x => x.ProductBarCode))
        //            //{
        //            //    if (preBarCode != "" && preBarCode == tmpDailyCloseProductItem.ProductBarCode)
        //            //    {
        //            //        List<ErrorProductList> errorProductList = new List<ErrorProductList>();

        //            //        ErrorProductList ecErrorProduct = new ErrorProductList();
        //            //        ecErrorProduct.ProductBarCode = tmpDailyCloseProductItem.ProductBarCode;
        //            //        ecErrorProduct.ErrorCode = 2;
        //            //        ecErrorProduct.ErrorReason = "[商品]條碼重複";

        //            //        errorProductList.Add(ecErrorProduct);

        //            //        result.ResponseCode = 701;
        //            //        result.DailyCloseDate = form.DailyCloseDate;
        //            //        result.ErpDailyCloseTime = form.ErpDailyCloseTime;                            
        //            //        result.ErrorProductList = errorProductList;
        //            //        return Json(result);
        //            //    }

        //            //    preBarCode = tmpDailyCloseProductItem.ProductBarCode;
        //            //}

        //            //foreach (DailyCloseProductList DailyCloseProductItem in form.DailyCloseProductList)
        //            //{
        //            //    var product = _ProductRepository.Query().Where(x => x.BarCode == DailyCloseProductItem.ProductBarCode).ToList();
        //            //    if (product.Count == 0)
        //            //    {
        //            //        List<ErrorProductList> errorProductList = new List<ErrorProductList>();

        //            //        ErrorProductList ecErrorProduct = new ErrorProductList();
        //            //        ecErrorProduct.ProductBarCode = DailyCloseProductItem.ProductBarCode;
        //            //        ecErrorProduct.ErrorCode = 1;
        //            //        ecErrorProduct.ErrorReason = "[商品]條碼不存在";

        //            //        errorProductList.Add(ecErrorProduct);

        //            //        result.ResponseCode = 701;
        //            //        result.DailyCloseDate = form.DailyCloseDate;
        //            //        result.ErpDailyCloseTime = form.ErpDailyCloseTime;
        //            //        result.ErrorProductList = errorProductList;
        //            //        return Json(result);
        //            //    }
        //            //    foreach (Product productItem in product)
        //            //    {
        //            //        var productLink = _ProductLinkRepository.Query().Where(x => x.LinkedProductId == productItem.Id).FirstOrDefault();
        //            //        if (productLink == null)
        //            //        {
        //            //            List<ErrorProductList> errorProductList = new List<ErrorProductList>();

        //            //            ErrorProductList ecErrorProduct = new ErrorProductList();
        //            //            ecErrorProduct.ProductBarCode = DailyCloseProductItem.ProductBarCode;
        //            //            ecErrorProduct.ErrorCode = 1;
        //            //            ecErrorProduct.ErrorReason = "[商品]條碼不存在";

        //            //            errorProductList.Add(ecErrorProduct);

        //            //            result.ResponseCode = 701;
        //            //            result.DailyCloseDate = form.DailyCloseDate;
        //            //            result.ErpDailyCloseTime = form.ErpDailyCloseTime;
        //            //            result.ErrorProductList = errorProductList;
        //            //            return Json(result);
        //            //        }
        //            //        else
        //            //        {
        //            //            var ecSaleableQuantityDailyClose = _ecSaleableQuantityDailyCloseRepository.Query().Where(x => x.ProductId == productItem.Id && x.BarCode == productItem.BarCode && x.LatestUpdatedOn >= Convert.ToDateTime(form.DailyCloseDate.AddDays(-1).ToString("yyyy-MM-dd 00:00:00")) && x.LatestUpdatedOn <= Convert.ToDateTime(form.DailyCloseDate.AddDays(-1).ToString("yyyy-MM-dd 23:59:59"))).FirstOrDefault();
        //            //            if (ecSaleableQuantityDailyClose != null) { 
        //            //                if (ecSaleableQuantityDailyClose.SaleableQuantity != DailyCloseProductItem.SaleableQuantity) { 

        //            //                EcSaleableQuantityMovment ecSaleableMovment = new EcSaleableQuantityMovment();

        //            //                 var ecSaleableQuantityMovmentNo = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == ecSaleableMovment.MovmentNo).FirstOrDefault();

        //            //                    if ("WHECSQ" + form.ErpDailyCloseTime.ToString("yyyyMMddhhmmss") != ecSaleableQuantityMovmentNo.MovmentNo) {                              
        //            //                        ecSaleableMovment.MovmentSource = 2;
        //            //                        ecSaleableMovment.MovmentNo = "WHECSQ"+form.ErpDailyCloseTime.ToString("yyyyMMddhhmmss");
        //            //                        ecSaleableMovment.MovmentType = 0;
        //            //                        ecSaleableMovment.MovmentReason = "日結數量不同";
        //            //                        ecSaleableMovment.ApiId = "API-15";
        //            //                        ecSaleableMovment.MovmentTime = DateTime.Now;

        //            //                        _ecSaleableQuantityMovmentRepository.Add(ecSaleableMovment);
        //            //                        await _ecSaleableQuantityMovmentRepository.SaveChangesAsync();
        //            //                    }

        //            //                    EcSaleableQuantityMovmentDetail ecSaleableMovmentDetail = new EcSaleableQuantityMovmentDetail();

        //            //                    var ecSaleableQuantityMovment = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == ecSaleableMovment.MovmentNo).FirstOrDefault();

        //            //                    ecSaleableMovmentDetail.MovmentId = ecSaleableQuantityMovment.Id;
        //            //                    ecSaleableMovmentDetail.ProductId = productItem.Id;
        //            //                    ecSaleableMovmentDetail.BarCode = DailyCloseProductItem.ProductBarCode;

        //            //                    var Qty = DailyCloseProductItem.SaleableQuantity - ecSaleableQuantityDailyClose.SaleableQuantity;
        //            //                    // 0 = false, 1 = true,
        //            //                    if (Qty > 0)
        //            //                    {
        //            //                        //增加
        //            //                        ecSaleableMovmentDetail.QuantityAdjustment = true;
        //            //                        ecSaleableMovmentDetail.MovmentQuantity = Qty;
        //            //                    }
        //            //                    else if (Qty < 0)
        //            //                    {
        //            //                        //減少
        //            //                        ecSaleableMovmentDetail.QuantityAdjustment = false;
        //            //                        ecSaleableMovmentDetail.MovmentQuantity = -(Qty);
        //            //                    }

        //            //                    if (Qty != 0)
        //            //                    { 
        //            //                        _ecSaleableQuantityMovmentDetailRepository.Add(ecSaleableMovmentDetail);
        //            //                        await _ecSaleableQuantityMovmentDetailRepository.SaveChangesAsync();
        //            //                    }
        //            //                }

        //            //                ecSaleableQuantityDailyClose.SaleableQuantity = DailyCloseProductItem.SaleableQuantity;
        //            //                ecSaleableQuantityDailyClose.LatestUpdatedOn = form.ErpDailyCloseTime;

        //            //                await _eCSaleableQuantityRepository.SaveChangesAsync();
        //            //            }
        //            //            result.ResponseCode = 200;
        //            //            result.DailyCloseDate = form.DailyCloseDate;
        //            //            result.ErpDailyCloseTime = form.ErpDailyCloseTime;
        //            //            result.ErrorProductList = null;
        //            //        }                            
        //            //    }
        //            //}
        //            //將來要改成發email通知生活erp的管理者
        //            apiLog.RequestSystem = requestSystem;
        //            apiLog.ResponseStatusCode = result.ResponseCode.ToString();
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 1;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            foreach (var value in Response.Headers)
        //            {
        //                resheader = resheader + value.ToString() + "\n";
        //            }
        //            apiLog.ResponseHeader = resheader;
        //            if (result.ResponseCode != 200)
        //            {
        //                if (result.ResponseCode == 701)
        //                {
        //                    ResponseMsg = "";
        //                    foreach (var ep in result.ErrorProductList)
        //                    {
        //                        ResponseMsg = ResponseMsg + ep.ProductBarCode + "：" + ep.ErrorReason + "\n";
        //                    }

        //                    apiLog.ErrorMessages = ResponseMsg;
        //                }
        //                if (result.ResponseCode == 991)
        //                {
        //                    ResponseMsg = "系統錯誤-授權碼認證失敗";
        //                    apiLog.ErrorMessages = ResponseMsg;
        //                }
        //                if (result.ResponseCode == 992)
        //                {
        //                    ResponseMsg = "系統錯誤-非合法來源IP";
        //                    apiLog.ErrorMessages = ResponseMsg;
        //                }
        //                if (result.ResponseCode == 993)
        //                {
        //                    ResponseMsg = "系統錯誤-資料庫無回應";
        //                    apiLog.ErrorMessages = ResponseMsg;
        //                }
        //                if (result.ResponseCode == 994)
        //                {
        //                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)";
        //                    apiLog.ErrorMessages = ResponseMsg;
        //                }
        //            }
        //            _apiLogServiceRepository.SaveApiLog(apiLog);

        //            return Json(result);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "[EC平台可銷售量]日結發生錯誤");
        //        apiLog.ResponseSystem = 1;
        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //        apiLog.ResponseTime = DateTime.Now;
        //        string resheader = "";
        //        foreach (var value in Response.Headers)
        //        {
        //            resheader = resheader + value.ToString() + "\n";
        //        }
        //        apiLog.ResponseHeader = resheader;
        //        apiLog.ErrorMessages = "[EC平台可銷售量]日結發生錯誤";
        //        _apiLogServiceRepository.SaveApiLog(apiLog);

        //        return BadRequest();
        //    }
        //}

        /// <summary>
        /// API-10 更新所有[門市可銷售量]
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("replace-store-saleable-quantity")]
        public async Task<IActionResult> ReplaceStoreSaleableQuantityByErp([FromBody] EcRequestCheckSalesableQuantityByErpViewModel form)
        {
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 10;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                var res = new Dictionary<string, object>();
                EcResponeCheckSalesableQuantityByErpViewModel result = new EcResponeCheckSalesableQuantityByErpViewModel();

                // 驗證BearerToken方式調整，接收回傳物件
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    res.Add("ResponseMsg", errMsg);
                    res.Add("ResponseCode", code);

                    apiLog.ResponseStatusCode = code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = errMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                int requestSystem = _iExternalApiService.CheckVerifyFrom(verifyResult);

                if (form == null || form.StoreList.Count() == 0)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                else
                {
                    result = await _ecSaleableService.GetAPI10(form);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = result.ResponseCode.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    if (result.ResponseCode != 200)
                    {
                        if (result.ResponseCode == 701)
                        {
                            ResponseMsg = "";
                            foreach (var ep in result.ErrorProductList)
                            {
                                ResponseMsg = ResponseMsg + ep.ProductBarCode + "：" + ep.ErrorReason + "\n";
                            }

                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 991)
                        {
                            ResponseMsg = "系統錯誤-授權碼認證失敗";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 992)
                        {
                            ResponseMsg = "系統錯誤-非合法來源IP";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 993)
                        {
                            ResponseMsg = "系統錯誤-資料庫無回應";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 994)
                        {
                            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)";
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                        if (result.ResponseCode == 708)
                        {
                            ResponseMsg = result.ResponseMessage;
                            apiLog.ErrorMessages = ResponseMsg;
                        }
                    }
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新所有[門市可銷售量]發生錯誤");
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "更新所有[門市可銷售量]發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        ///// <summary>
        ///// API-10 Test 取得[生活ERP][門市可銷售量]
        ///// </summary>
        ///// <param name="form"></param>
        ///// <returns></returns>
        //[HttpPost("check-store-saleable-quantity-test-api10")]
        //public async Task<IActionResult> ecStoreSaleableReturn([FromBody] EcResponeCheckSalesableQuantityByErpViewModel form)
        //{
        //    string ResponseMsg = "";
        //    var res = new Dictionary<string, object>();
        //    try
        //    {
        //        //// 驗證BearerToken方式調整，接收回傳物件
        //        //JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
        //        //if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
        //        //{
        //        //    int code = verifyResult.resultCode == -5 ? 992 : 991;
        //        //    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
        //        //    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //        //    res.Add("ResponseMsg", errMsg);
        //        //    res.Add("ResponseCode", code);
        //        //    return Json(res);
        //        //}

        //        //判斷參數空值
        //        if (string.IsNullOrEmpty(Convert.ToString(form.ResponseCode)) || form.StoreList == null)
        //        {
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 994);
        //            _logger.LogWarning($"{ResponseMsg}", new { form });
        //            return Json(res);
        //        }

        //        try
        //        {

        //            Dictionary<string, object> api10 = await _ecSaleableService.TestApi10(form);
        //            return Json(api10);
        //        }
        //        catch (Exception ex)
        //        {
        //            ResponseMsg = "系統錯誤-資料庫無回應";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 993);
        //            _logger.LogError("錯誤訊息" + ex);
        //            _logger.LogError($"{ResponseMsg}", new { form });
        //            return Json(res);
        //        }
        //    }
        //    catch (InvalidCipherTextException e)
        //    {
        //        _logger.LogError(e, "取得個人資料發生錯誤，加密內容解密失敗");
        //        ResponseMsg = "解密失敗，加密金鑰不正確";
        //        res.Add("ResponseMsg", ResponseMsg);
        //        res.Add("ResponseCode", 997);
        //        return Json(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Test取得[生活ERP][門市可銷售量]發生錯誤");
        //        return BadRequest();
        //    }
        //}

        /// <summary>
        /// API-12 Test 取得[生活ERP]異動[EC平台可銷售量] 
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        //[HttpPost("check-ec-saleable-quantity-movement-by-erp-test-api12")]
        //public async Task<IActionResult> ecSaleableQtyMovementReturn([FromBody] EcResponeCheckSalesableQuantityMovementByErpViewModel form)
        //{
        //    ApiLog apiLog = new ApiLog();
        //    string ResponseMsg = "";
        //    var res = new Dictionary<string, object>();
        //    try
        //    {
        //        string reqheader = "";
        //        string resheader = "";
        //        foreach (var value in Request.Headers)
        //        {
        //            reqheader = reqheader + value.ToString() + "\n";
        //        }
        //        apiLog.ApiId = 12;
        //        apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
        //        apiLog.RequestTime = DateTime.Now;
        //        apiLog.RequestMethod = "Post";
        //        apiLog.RequestHeader = reqheader;
        //        apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //        apiLog.RequestSystem = 1;

        //        //// 驗證BearerToken方式調整，接收回傳物件
        //        JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
        //        if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
        //        {
        //            int code = verifyResult.resultCode == -5 ? 992 : 991;
        //            string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", errMsg);
        //            res.Add("ResponseCode", code);
        //            return Json(res);
        //        }

        //        //判斷參數空值
        //        if (string.IsNullOrEmpty(Convert.ToString(form.ResponseCode)) || form.EcSaleableQtyMovementList == null)
        //        {
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 994);
        //            _logger.LogWarning($"{ResponseMsg}", new { form });

        //            apiLog.ResponseStatusCode = "994";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }

        //        try
        //        {

        //            Dictionary<string, object> api12 = await _ecSaleableService.TestApi12(form);

        //            foreach (var value in Response.Headers)
        //            {
        //                resheader = resheader + value.ToString() + "\n";
        //            }
        //            apiLog.ResponseHeader = resheader;
        //            apiLog.ResponseStatusCode = api12["ResponseCode"].ToString();
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ErrorMessages = api12["ResponseMsg"].ToString();
        //            _apiLogServiceRepository.SaveApiLog(apiLog);

        //            return Json(api12);
        //        }
        //        catch (Exception ex)
        //        {
        //            ResponseMsg = "系統錯誤-資料庫無回應";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 993);
        //            _logger.LogError("錯誤訊息" + ex);
        //            _logger.LogError($"{ResponseMsg}", new { form });

        //            apiLog.ResponseStatusCode = "993";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(ResponseMsg);
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = resheader;
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex is InvalidCipherTextException || ex is FormatException)
        //        {
        //            _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
        //            ResponseMsg = "解密失敗，加密金鑰不正確";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 997);

        //            apiLog.ResponseStatusCode = "997";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }
        //        else
        //        {
        //            _logger.LogError(ex, "取得[生活ERP]異動[EC平台可銷售量] 發生錯誤");
        //            apiLog.ResponseStatusCode = "";
        //            apiLog.ResponseBody = "";
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = "取得[生活ERP]異動[EC平台可銷售量] 發生錯誤";
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return BadRequest();
        //        }
        //    }
        //}

        /// <summary>
        /// API-13 Test [EC平台]異動[EC平台可銷售量] 
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        //[HttpPost("ec-saleable-quantity-movement-by-ec-test-api13")]
        //public async Task<IActionResult> ecSaleableQtyMovementByEcReturn([FromBody] EcSalesableQuantityMovementByEcViewModel form)
        //{
        //    ApiLog apiLog = new ApiLog();
        //    string ResponseMsg = "";
        //    var res = new Dictionary<string, object>();
        //    try
        //    {
        //        string reqheader = "";
        //        string resheader = "";
        //        foreach (var value in Request.Headers)
        //        {
        //            reqheader = reqheader + value.ToString() + "\n";
        //        }
        //        apiLog.ApiId = 13;
        //        apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
        //        apiLog.RequestTime = DateTime.Now;
        //        apiLog.RequestMethod = "Post";
        //        apiLog.RequestHeader = reqheader;
        //        apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //        apiLog.RequestSystem = 1;
        //        //// 驗證BearerToken方式調整，接收回傳物件
        //        JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
        //        if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
        //        {
        //            int code = verifyResult.resultCode == -5 ? 992 : 991;
        //            string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", errMsg);
        //            res.Add("ResponseCode", code);
        //            return Json(res);
        //        }

        //        //判斷參數空值
        //        if (string.IsNullOrEmpty(Convert.ToString(form.EcSaleableQuantityMovementNo)) || form.MovementProductList == null)
        //        {
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 994);
        //            _logger.LogWarning($"{ResponseMsg}", new { form });

        //            apiLog.ResponseStatusCode = "994";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }

        //        try
        //        {

        //            GetExtenalAPI13 api13 = _ecSaleableService.TestApi13(form);

        //            if (api13.Output == null)
        //            {
        //                apiLog.ResponseStatusCode = "996";
        //                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //                apiLog.ResponseSystem = 2;
        //                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //                apiLog.ResponseTime = DateTime.Now;
        //                apiLog.ResponseHeader = resheader;
        //                apiLog.ErrorMessages = "未收到回應。";
        //                _apiLogServiceRepository.SaveApiLog(apiLog);
        //                return Json(api13);
        //            }
        //            foreach (var value in Response.Headers)
        //            {
        //                resheader = resheader + value.ToString() + "\n";
        //            }
        //            apiLog.ResponseHeader = resheader;
        //            apiLog.ResponseStatusCode = api13.Output.ResponseCode.ToString();
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            string errMessage = "";
        //            foreach (var value in api13.Output.ErrList)
        //            {
        //                errMessage = errMessage + value.ErrorReason + "\n";
        //            }
        //            apiLog.ErrorMessages = errMessage;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(api13);
        //        }
        //        catch (Exception ex)
        //        {
        //            ResponseMsg = "系統錯誤-資料庫無回應";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 993);
        //            _logger.LogError("錯誤訊息" + ex);
        //            _logger.LogError($"{ResponseMsg}", new { form });

        //            apiLog.ResponseStatusCode = "993";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex is InvalidCipherTextException || ex is FormatException)
        //        {
        //            _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
        //            ResponseMsg = "解密失敗，加密金鑰不正確";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 997);

        //            apiLog.ResponseStatusCode = "997";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }
        //        else
        //        {
        //            _logger.LogError(ex, "Test取得[生活ERP]異動[EC平台可銷售量] 發生錯誤");

        //            apiLog.ResponseStatusCode = "";
        //            apiLog.ResponseBody = "";
        //            apiLog.ResponseSystem = 2;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = "取得[生活ERP]異動[EC平台可銷售量] 發生錯誤";
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return BadRequest();
        //        }
        //    }
        //}
    }
}
