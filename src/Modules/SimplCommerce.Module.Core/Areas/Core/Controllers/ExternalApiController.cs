using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Crypto;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.EcOrderExchangeService;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using static SimplCommerce.Module.Core.Services.EcSaleOrderCancelService;
using static SimplCommerce.Module.Core.Services.EcSaleOrderPaymentService;
using static SimplCommerce.Module.Core.Services.EcSaleOrderService;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("exapi")]
    public class ExternalApiController : Controller
    {
        private readonly ILogger _logger;
        private readonly IExternalApiService _iExternalApiService;
        private readonly IEcSaleOrderService _ecSaleOrderService;
        private readonly IEcSaleOrderCancelService _ecSaleOrderCancelService;
        private readonly IEcSaleOrderPaymentService _ecSaleOrderPaymentService;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<OrderAuthorization> _orderAuthorizationRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _MilitaryPointsAdjustmentRecordRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<UserAttributeValue> _userAttributeValueRepository;
        private readonly IRepository<PosOrderPermission> _posOrderPermissionRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<Catalog_Menu> _catalogMenuRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<MenuCategoryCombination> _menuCategoryCombinationRepository;  //Catalog_MenuCategoryCombination
        private readonly IRepository<MenuProductCombination> _menuProductCombinationRepository;    //Catalog_MenuProductCombination
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<OrderPurchaseQuantity> _orderPurchaseQuantityRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<Catalog_Menu> _menuRepository;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IEcOrderReturnService _ecOrderReturnService;
        private readonly IEcOrderExchangeService _ecOrderExchangeService;
        private readonly IMeasurementsOrderService _measurementsOrderService;
        private readonly IEcOrderLogisticsService _ecOrderLogisticsService;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountRepository;

        public ExternalApiController(ILoggerFactory loggerFactory
            , IExternalApiService iExternalApiService
            , IEcSaleOrderService ecSaleOrderService
            , IEcSaleOrderPaymentService ecSaleOrderPaymentService
            , IEcSaleOrderCancelService ecSaleOrderCancelService
            , IRepository<User> userRepository
            , IRepository<PosToken> posTokenRepository
            , IRepository<Order> orderRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository
            , IRepository<UserAddress> userAddressRepository
            , IRepository<OrderAuthorization> orderAuthorizationRepository
            , IRepository<Product> productRepository
            , IRepository<MilitaryPoints_AdjustmentRecord> militaryPointsAdjustmentRecordRepository
            , IRepository<ProductAttribute> productAttributeRepository
            , IRepository<ProductAttributeValue> productAttributeValueRepository
            , IRepository<UserAttributeValue> userAttributeValueRepository
            , IRepository<PosOrderPermission> posOrderPermissionRepository
            , IRepository<SystemValue> systemValueRepository
            , IRepository<Catalog_Menu> catalogMenuRepository
            , IRepository<Category> categoryRepository                                 //Catalog_Category
            , IRepository<MenuCategoryCombination> menuCategoryCombinationRepository  //Catalog_MenuCategoryCombination
            , IRepository<MenuProductCombination> menuProductCombinationRepository    //Catalog_MenuProductCombination
            , IRepository<ProductLink> productLinkRepository
            , IRepository<OrderPurchaseQuantity> orderPurchaseQuantityRepository
            , IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository
            , IRepository<MilitaryProduct> militaryProductRepository
            , IRepository<Catalog_Menu> menuRepository
            , IApiLogService apiLogServiceRepository
            , IEcOrderReturnService ecOrderReturnService
            , IMeasurementsOrderService measurementsOrderService
            , IEcOrderExchangeService ecOrderExchangeService
            , IEcOrderLogisticsService ecOrderLogisticsService
            , IOrderNoticeService orderNoticeService
            , IRepository<OrderDiscountDetail> orderDiscountRepository
            , IRepository<ProductOptionCombination> productOptionCombinationRepository)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _iExternalApiService = iExternalApiService;
            _ecSaleOrderService = ecSaleOrderService;
            _ecSaleOrderCancelService = ecSaleOrderCancelService;
            _ecSaleOrderPaymentService = ecSaleOrderPaymentService;
            _userRepository = userRepository;
            _posTokenRepository = posTokenRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _userAddressRepository = userAddressRepository;
            _orderAuthorizationRepository = orderAuthorizationRepository;
            _productRepository = productRepository;
            _MilitaryPointsAdjustmentRecordRepository = militaryPointsAdjustmentRecordRepository;
            _productAttributeRepository = productAttributeRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _userAttributeValueRepository = userAttributeValueRepository;
            _posOrderPermissionRepository = posOrderPermissionRepository;
            _systemValueRepository = systemValueRepository;
            _catalogMenuRepository = catalogMenuRepository;
            _categoryRepository = categoryRepository;                                //Catalog_Category
            _menuCategoryCombinationRepository = menuCategoryCombinationRepository;  //Catalog_MenuCategoryCombination
            _menuProductCombinationRepository = menuProductCombinationRepository;    //Catalog_MenuProductCombination
            _productLinkRepository = productLinkRepository;
            _orderPurchaseQuantityRepository = orderPurchaseQuantityRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _militaryProductRepository = militaryProductRepository;
            _apiLogServiceRepository = apiLogServiceRepository;
            _ecOrderReturnService = ecOrderReturnService;
            _ecOrderExchangeService = ecOrderExchangeService;
            _measurementsOrderService = measurementsOrderService;
            _ecOrderLogisticsService = ecOrderLogisticsService;
            _orderNoticeService = orderNoticeService;
            _productOptionCombinationRepository = productOptionCombinationRepository;
            _orderDiscountRepository = orderDiscountRepository;
            _menuRepository = menuRepository;
        }

        /// <summary>
        /// 平台取得授權碼
        /// </summary>
        /// <param name="form">參數</param>
        /// <returns>token object</returns>
        [HttpPost("get-authorization")]
        public async Task<IActionResult> ApiGetAuthorization([FromBody] EXGetAuthorizationViewModel form)
        {
            string execDesc = "平台取得授權碼";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }

                apiLog.ApiId = 0;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(form.ApiKey) && !string.IsNullOrEmpty(form.Secret))
                {
                    try
                    {
                        string requestIP = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                        _logger.LogInformation($"{execDesc}呼叫Service；參數 form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, requestIP:{requestIP}");
                        res = await _iExternalApiService.VerifyPlatformAuth(form, requestIP);
                        int requestSystem = _iExternalApiService.CheckApiKeyFrom(form.ApiKey, form.Secret);
                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "200";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;

                        string resheader = "";
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                    }
                    catch (Exception e)
                    {
                        string errMsg = "系統錯誤-資料庫無回應";
                        res.Add("ResponseCode", 993);
                        res.Add("ResponseMsg", errMsg);
                        _logger.LogError(e, $"{execDesc}失敗-{errMsg}");
                        apiLog.ResponseStatusCode = "993";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = Response.Headers.ToString();
                        apiLog.ErrorMessages = errMsg;
                    }
                }
                else
                {
                    string errMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)";
                    res.Add("ResponseCode", 994);
                    res.Add("ResponseMsg", errMsg);
                    _logger.LogWarning($"{execDesc}失敗-{errMsg}");
                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = Response.Headers.ToString();
                    apiLog.ErrorMessages = errMsg;
                }
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }
            catch (Exception ex)
            {
                apiLog.ResponseStatusCode = "995";
                apiLog.ResponseBody = "";
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                apiLog.ResponseHeader = Response.Headers.ToString();
                apiLog.ErrorMessages = "授權碼取得發生錯誤";
                _logger.LogError(ex, "授權碼取得發生錯誤");
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得個人資料
        /// API-29
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-member-data")]
        public async Task<IActionResult> GetMemberData([FromBody] GetMemberDataViewModel form)
        {
            string execDesc = "API29-取得個人資料";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            try
            {
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 29;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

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
                    string resheader = "";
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

                if (string.IsNullOrEmpty(form.MemberDataAuthorization) && string.IsNullOrEmpty(form.MemberMobile))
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
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                else if (!string.IsNullOrEmpty(form.MemberDataAuthorization) && !string.IsNullOrEmpty(form.MemberMobile))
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
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                else if (!string.IsNullOrEmpty(form.MemberDataAuthorization) && string.IsNullOrEmpty(form.MemberMobile))
                {
                    if (form.MemberDataAuthorization.Length == 36)
                    {
                        var user = await _userRepository.Query().Where(x => x.MemberDataAuthorization == form.MemberDataAuthorization && x.MemberDataExpirationTime > DateTime.Now).FirstOrDefaultAsync();
                        //int nonPickedOrder = default;
                        if (user == null)
                        {
                            ResponseMsg = "會員資料查詢失敗-授權碼非最新一次產生，或已超過有效時間。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 801);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "801";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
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
                            int orderArrivedCount = await _iExternalApiService.UserCountNonPickUpOrder(user);
                            Guid guid = Guid.NewGuid();
                            PosToken posToken = new PosToken();
                            posToken.UserId = user.Id;
                            posToken.PhoneNumber = user.PhoneNumber;
                            posToken.UserPosToken = guid.ToString();
                            posToken.UserPosTokenExpirationTime = DateTime.Now.AddMinutes(30); // 2024/08/01:原本限制10分鐘，延長至30分鐘
                            posToken.IsAvailable = true;
                            posToken.CreatedOn = DateTime.Now;
                            _posTokenRepository.Add(posToken);
                            await _posTokenRepository.SaveChangesAsync();
                            MemberDataResponseViewModel memberDataRes = new MemberDataResponseViewModel();
                            memberDataRes.ResponseCode = 200;
                            memberDataRes.MemberMobile = EncryptionTool.EncryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, user.PhoneNumber);
                            memberDataRes.MemberSex = (int)(user.Sex == null ? 1 : user.Sex);
                            memberDataRes.MemberType = (int)(user.MemberType == null ? 1 : user.MemberType);
                            memberDataRes.AvailableMilitaryPoints = (int)(user.AvailableMilitaryPoints == null ? 0 : user.AvailableMilitaryPoints);
                            memberDataRes.Token = posToken.UserPosToken;
                            memberDataRes.TokenExpiresTime = posToken.UserPosTokenExpirationTime.ToString("yyyy-MM-dd HH:mm:ss");
                            memberDataRes.MilitaryNumber = user.MilitaryNumber;
                            memberDataRes.Nickname = $"{(user.IsVip ? "＊" : "")}（{orderArrivedCount}）{user.Nickname}";
                            memberDataRes.Birthday = user.Birthday.HasValue ? user.Birthday.Value.ToString("yyyy-MM-dd") : null;

                            _logger.LogInformation($"{execDesc}API29 結束；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = memberDataRes.ResponseCode.ToString();
                            apiLog.ResponseBody = JsonConvert.SerializeObject(memberDataRes, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            _apiLogServiceRepository.SaveApiLog(apiLog);

                            return Json(memberDataRes);
                        }
                    }
                    else
                    {
                        string mda = form.MemberDataAuthorization.ToUpper().Trim();

                        var user = await _userRepository.Query().Where(x => (x.PhoneNumber + x.MilitaryNumber).ToUpper().Equals(mda)).FirstOrDefaultAsync();
                        if (user == null)
                        {
                            ResponseMsg = "會員資料查詢失敗-手機或個人代碼錯誤。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 801);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "801";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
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
                            int orderArrivedCount = await _iExternalApiService.UserCountNonPickUpOrder(user);
                            Guid guid = Guid.NewGuid();
                            PosToken posToken = new PosToken();
                            posToken.UserId = user.Id;
                            posToken.PhoneNumber = user.PhoneNumber;
                            posToken.UserPosToken = guid.ToString();
                            posToken.UserPosTokenExpirationTime = DateTime.Now.AddMinutes(30); // 2024/08/01:原本限制10分鐘，延長至30分鐘
                            posToken.IsAvailable = true;
                            posToken.CreatedOn = DateTime.Now;
                            _posTokenRepository.Add(posToken);
                            await _posTokenRepository.SaveChangesAsync();

                            MemberDataResponseViewModel memberDataRes = new MemberDataResponseViewModel();
                            memberDataRes.ResponseCode = 200;
                            memberDataRes.MemberMobile = EncryptionTool.EncryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, user.PhoneNumber);
                            memberDataRes.MemberSex = (int)(user.Sex == null ? 1 : user.Sex);
                            memberDataRes.MemberType = (int)(user.MemberType == null ? 1 : user.MemberType);
                            memberDataRes.AvailableMilitaryPoints = (int)(user.AvailableMilitaryPoints == null ? 0 : user.AvailableMilitaryPoints);
                            memberDataRes.Token = posToken.UserPosToken;
                            memberDataRes.TokenExpiresTime = posToken.UserPosTokenExpirationTime.ToString("yyyy-MM-dd HH:mm:ss");
                            memberDataRes.MilitaryNumber = user.MilitaryNumber;
                            memberDataRes.Nickname = $"{(user.IsVip ? "＊" : "")}（{orderArrivedCount}）{user.Nickname}";
                            memberDataRes.Birthday = user.Birthday.HasValue ? user.Birthday.Value.ToString("yyyy-MM-dd") : null;

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = memberDataRes.ResponseCode.ToString();
                            apiLog.ResponseBody = JsonConvert.SerializeObject(memberDataRes, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            _apiLogServiceRepository.SaveApiLog(apiLog);

                            return Json(memberDataRes);
                        }
                    }
                }
                else if (string.IsNullOrEmpty(form.MemberDataAuthorization) && !string.IsNullOrEmpty(form.MemberMobile))
                {
                    //var user = await _userRepository.Query().Where(x => x.PhoneNumber == form.MemberMobile).FirstOrDefaultAsync();

                    //手機號碼需要解密
                    string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile);
                    var user = await _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefaultAsync();
                    if (user == null)
                    {
                        ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料。";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 802);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "802";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        string resheader = "";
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
                        int orderArrivedCount = await _iExternalApiService.UserCountNonPickUpOrder(user);
                        Guid guid = Guid.NewGuid();
                        PosToken posToken = new PosToken();
                        posToken.UserId = user.Id;
                        posToken.PhoneNumber = user.PhoneNumber;
                        posToken.UserPosToken = guid.ToString();
                        posToken.UserPosTokenExpirationTime = DateTime.Now.AddMinutes(30); // 2024/08/01:原本限制10分鐘，延長至30分鐘
                        posToken.IsAvailable = true;
                        posToken.CreatedOn = DateTime.Now;
                        _posTokenRepository.Add(posToken);
                        await _posTokenRepository.SaveChangesAsync();

                        MemberDataResponseViewModel memberDataRes = new MemberDataResponseViewModel();
                        memberDataRes.ResponseCode = 200;
                        memberDataRes.MemberMobile = EncryptionTool.EncryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, user.PhoneNumber);
                        memberDataRes.MemberSex = (int)(user.Sex == null ? 1 : user.Sex);
                        memberDataRes.MemberType = (int)(user.MemberType == null ? 1 : user.MemberType);
                        memberDataRes.AvailableMilitaryPoints = (int)(user.AvailableMilitaryPoints == null ? 0 : user.AvailableMilitaryPoints);
                        memberDataRes.Token = posToken.UserPosToken;
                        memberDataRes.TokenExpiresTime = posToken.UserPosTokenExpirationTime.ToString("yyyy-MM-dd HH:mm:ss"); ;
                        memberDataRes.MilitaryNumber = user.MilitaryNumber;
                        memberDataRes.Nickname = $"{(user.IsVip ? "＊" : "")}（{orderArrivedCount}）{user.Nickname}";

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = memberDataRes.ResponseCode.ToString();
                        apiLog.ResponseBody = JsonConvert.SerializeObject(memberDataRes, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        string resheader = "";
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(memberDataRes);
                    }
                }
                else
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
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                if (ex is InvalidCipherTextException || ex is FormatException)
                {
                    _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                    ResponseMsg = "解密失敗，加密金鑰不正確";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 997);

                    apiLog.ResponseStatusCode = "997";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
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
                    _logger.LogError(ex, "取得個人資料發生錯誤");
                    apiLog.ResponseStatusCode = "";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = "取得個人資料發生錯誤";
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return BadRequest();
                }
            }
        }

        /// <summary>
        /// 查詢EC平台訂單門市待取貨資料
        /// API-35
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-pickup-ec-orders-list")]
        public async Task<IActionResult> GetPickupEcOrdersList([FromBody] GetPickupEcOrdersListViewModel form)
        {
            string execDesc = "API-35-查詢EC平台訂單門市待取貨資料";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            try
            {
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 35;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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
                    string resheader = "";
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

                #region Type1
                if (form.QueryType == 1)
                {
                    if (string.IsNullOrEmpty(form.StoreNo))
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
                        string resheader = "";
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
                        string resheader = "";
                        _logger.LogInformation($"{execDesc} QueryType = 1 call service；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                        GetPickupEcOrdersViewModel result = _iExternalApiService.GetPickupEcOrdersListType1(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.StoreNo, form.MemberMobile);
                        if (result.ResponseCode == 807)
                        {
                            ResponseMsg = "查無待取貨[EC平台銷售訂單]。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 807);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "807";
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
                        #region 到貨次數
                        else if (result.ResponseCode == 833)
                        {
                            ResponseMsg = "[EC平台銷售訂單]取得到貨次數發生錯誤";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 833);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "833";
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
                        #endregion

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "200";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(result);
                    }
                }
                #endregion

                #region Type2
                else if (form.QueryType == 2)
                {
                    if (string.IsNullOrEmpty(form.StoreNo) || string.IsNullOrEmpty(form.EcOrderPickupAuthorization))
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
                        string resheader = "";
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
                        var orderAuthorization = await _orderAuthorizationRepository.Query().Where(x => x.Authorization == form.EcOrderPickupAuthorization && x.ExpirationTime > DateTime.Now && x.IsAvailable == true).FirstOrDefaultAsync();
                        if (orderAuthorization == null)
                        {
                            ResponseMsg = "取貨QRCode授權碼查詢失敗-查無待取貨[EC平台銷售訂單]，或取貨QRCode授權碼已過期。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 806);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "806";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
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
                            string resheader = "";

                            _logger.LogInformation($"{execDesc} QueryType = 2 call service；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                            GetPickupEcOrdersViewModel result = _iExternalApiService.GetPickupEcOrdersListType2(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, orderAuthorization.OrderId, form.StoreNo);
                            if (result.ResponseCode == 806)
                            {
                                ResponseMsg = "取貨QRCode授權碼查詢失敗-查無待取貨[EC平台銷售訂單]，或取貨QRCode授權碼已過期。";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 806);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "806";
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
                            else if (result.ResponseCode == 811)
                            {
                                ResponseMsg = "查無訂單編號資料";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 811);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "811";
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
                            #region 到貨次數
                            else if (result.ResponseCode == 833)
                            {
                                ResponseMsg = "[EC平台銷售訂單]取得到貨次數發生錯誤";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 833);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "833";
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
                            #endregion

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "200";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            _apiLogServiceRepository.SaveApiLog(apiLog);
                            return Json(result);
                        }
                    }
                }
                #endregion

                #region Type3
                else if (form.QueryType == 3)
                {
                    if (string.IsNullOrEmpty(form.StoreNo) || string.IsNullOrEmpty(form.MemberMobile))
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
                        string resheader = "";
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
                        _logger.LogInformation($"{execDesc} QueryType = 3 call service；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                        GetPickupEcOrdersViewModel result = _iExternalApiService.GetPickupEcOrdersListType3(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile, form.StoreNo);
                        if (result.ResponseCode == 802)
                        {
                            ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 802);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "802";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            apiLog.ErrorMessages = ResponseMsg;
                            _apiLogServiceRepository.SaveApiLog(apiLog);
                            return Json(res);
                        }
                        if (result.ResponseCode == 807)
                        {
                            ResponseMsg = "查無待取貨[EC平台銷售訂單]。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 807);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "807";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            apiLog.ErrorMessages = ResponseMsg;
                            _apiLogServiceRepository.SaveApiLog(apiLog);
                            return Json(res);
                        }
                        #region 到貨次數
                        else if (result.ResponseCode == 833)
                        {
                            ResponseMsg = "[EC平台銷售訂單]取得到貨次數發生錯誤";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 833);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "833";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            string resheader = "";
                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            apiLog.ErrorMessages = ResponseMsg;
                            _apiLogServiceRepository.SaveApiLog(apiLog);
                            return Json(res);
                        }
                        #endregion

                        return Json(result);
                    }
                }
                #endregion

                else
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
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得個人資料發生錯誤");

                apiLog.ResponseStatusCode = "";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "取得個人資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// [POS銷售訂單]銷貨訂單成立
        /// API-33
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("pos-sale-order")]
        public async Task<IActionResult> PosSaleOrder([FromBody] GetPosSaleOrderViewModel form)
        {
            string execDesc = "API-33[POS銷售訂單]銷貨訂單成立";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            int code = 200;
            var res = new Dictionary<string, object>();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 33;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                //確認授權碼
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode == 0)
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode == 0 && verifyResult.platformAuth != null)
                {
                    int requestSystem = _iExternalApiService.CheckVerifyFrom(verifyResult);
                    apiLog.RequestSystem = requestSystem;

                    if (!string.IsNullOrEmpty(form.StoreNo) && !string.IsNullOrEmpty(form.PosOrderNo) && !string.IsNullOrEmpty(form.PosPreOrderNo) &&
                        !string.IsNullOrEmpty(form.MemberMobile) && !string.IsNullOrEmpty(form.Token))
                    {
                        bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                        //確認token
                        if (verifyPosToken)
                        {
                            //確認允售編號
                            bool verifyPosPermission = _iExternalApiService.VerifyPosSaleOrderPermission(form.PermissionCode);
                            _logger.LogWarning(form.PermissionCode, "允售編號驗證結果：", verifyPosPermission);
                            if (verifyPosPermission)
                            {
                                //手機號碼需要解密
                                string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile);
                                var u = await _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefaultAsync();
                                //確認會員資料
                                if (u != null)
                                {
                                    // 檢查會員點數
                                    int userpoints = 0;
                                    if (u.AvailableMilitaryPoints.HasValue)
                                    {
                                        userpoints = u.AvailableMilitaryPoints.Value;
                                    }
                                    if (userpoints < (int)form.TotalMilitaryPoints)
                                    {
                                        ResponseMsg = "POS銷售訂單使用公費點數超過會員剩餘點數";
                                        code = 818;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "818";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);

                                        return Json(res);
                                    }

                                    // 檢查商品總金額
                                    if (form.TotalProductAmount != (form.TotalPayment + form.TotalMilitaryPoints))
                                    {
                                        ResponseMsg = "訂單商品總金額 與 商品總自費金額及總使用[公費點數]的總和 不符";
                                        code = 825;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "825";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);

                                        return Json(res);
                                    }

                                    var orderProductQuantity = new Dictionary<long, int>();
                                    DateTime now = DateTime.Now;
                                    int year = now.Year;
                                    var snMap = new Dictionary<string, int>();
                                    List<UserAttributeValue> userAttributeList = _userAttributeValueRepository.Query().Where(x => x.UserId == u.Id).ToList();
                                    int totallimitpoints = 0;
                                    Dictionary<string, int> limitnum = new Dictionary<string, int>();

                                    var systemValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
                                    List<int> canUseMilitaryPointMemberList = systemValue != null
                                        ? systemValue.Value.Split(',')
                                            .Select(int.Parse)
                                            .ToList()
                                        : new List<int>();

                                    for (int i = 0; i < form.PosOrderProductDetailList.Count; i++)
                                    {
                                        PosOrderProductDetail product = form.PosOrderProductDetailList[i];
                                        var pr = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();
                                        //確認商品條碼
                                        if (pr == null)
                                        {
                                            ResponseMsg = "無法查詢的[商品]條碼";
                                            code = 803;
                                            _logger.LogWarning($"{ResponseMsg}", new { form });
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", code);

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "803";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);

                                            return Json(res);
                                        }
                                        // 檢查商品條碼&商品名稱
                                        if (string.IsNullOrEmpty(product.ProductBarCode) || string.IsNullOrEmpty(product.ProductName))
                                        {
                                            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                                            code = 994;
                                            _logger.LogWarning($"{ResponseMsg}", new { form });
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", code);

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "994";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);

                                            return Json(res);
                                        }

                                        // 檢查訂單明細商品數量
                                        if (product.SaleQuantity == 0)
                                        {
                                            ResponseMsg = "訂單明細商品數量不可為0";
                                            code = 816;
                                            _logger.LogWarning($"{ResponseMsg}", new { form });
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", code);

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "816";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);

                                            return Json(res);
                                        }

                                        // 檢查訂單明細商品金額 及 數量不可為負
                                        if (product.SaleQuantity < 0 || product.DetailTotalPayment < 0 || product.DetailTotalPrice < 0)
                                        {
                                            ResponseMsg = "商品明細之銷售數量或銷售金額不允許為負數，欲換貨請先退貨再銷售";
                                            code = 819;
                                            _logger.LogWarning($"{ResponseMsg}", new { form });
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", code);

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "819";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);

                                            return Json(res);
                                        }

                                        #region 檢查公費點數限購
                                        if (pr.SN != null)
                                        {
                                            //檢查限購數量
                                            List<long> productList = new List<long>();
                                            List<Product> pList = new List<Product>();
                                            if (!string.IsNullOrEmpty(pr.SN))
                                            {
                                                pList = _productRepository.Query().Where(x => x.SN.Equals(pr.SN)).ToList();
                                            }
                                            if (pList.Any())
                                            {
                                                foreach (Product x in pList)
                                                {
                                                    productList.Add(x.Id);
                                                }
                                                if (!snMap.ContainsKey(pr.SN))
                                                {
                                                    snMap.Add(pr.SN, 0);
                                                }
                                            }
                                            else
                                            {
                                                productList.Add(pr.Id);
                                            }
                                            //檢查限購商品已購買數量
                                            var checkOpqList = _orderPurchaseQuantityRepository.Query()
                                                .Where(x => productList.Contains(x.ProductId) && x.UserId == u.Id && x.PurchaseYear == now.Year)
                                                .ToList();
                                            int purchaseQuantity = 0;
                                            foreach (OrderPurchaseQuantity checkOpq in checkOpqList)
                                            {
                                                purchaseQuantity = purchaseQuantity + checkOpq.Quantity;
                                            }
                                            orderProductQuantity.Add(pr.Id, purchaseQuantity);

                                            var militaryProduct = await _militaryProductRepository.Query().Where(x => x.SN.Equals(pr.SN)).FirstOrDefaultAsync();
                                            int? militaryLimit = null;
                                            if (militaryProduct != null)
                                            {
                                                militaryLimit = militaryProduct.MilitaryPointsYealyQuantity;
                                            }

                                            List<string> nonPermittedReasonList = new();
                                            bool isProdPermitted = await _iExternalApiService.IsOrderPermittedAsync(u, pr);
                                            if (!isProdPermitted)
                                            {
                                                nonPermittedReasonList.Add("會員不符合購買資格。");
                                            }

                                            bool isMilitaryPointRedeemPermitted = await _iExternalApiService.IsMilitaryPointRedeemPermittedAsync(u, pr, canUseMilitaryPointMemberList);

                                            PosPreOrderPermittedDetail permittedDetail = new PosPreOrderPermittedDetail();
                                            permittedDetail.OrderDetailNo = product.OrderDetailNo;
                                            permittedDetail.ProductBarCode = product.ProductBarCode;
                                            permittedDetail.ProductName = product.ProductName;
                                            permittedDetail.SaleQuantity = product.SaleQuantity;
                                            permittedDetail.IsProdPermitted = isProdPermitted;
                                            bool isRankProduct = true;
                                            if (pr.IsRankProduct == null || pr.IsRankProduct == false)
                                            {
                                                isRankProduct = false;
                                            }
                                            permittedDetail.IsRankProduct = isRankProduct;
                                            int YearlyMilitaryPointsPermissionQuantity = 0;
                                            if (militaryLimit != null)
                                            {
                                                YearlyMilitaryPointsPermissionQuantity = (int)militaryLimit;
                                            }
                                            if (!isMilitaryPointRedeemPermitted)
                                            {
                                                nonPermittedReasonList.Add("會員未滿足公費點數折抵條件，會員必須為現役軍人且會員性別需與商品適用性別一致。");
                                                YearlyMilitaryPointsPermissionQuantity = 0;
                                            }
                                            permittedDetail.NonPermittedReason = string.Join("", nonPermittedReasonList);
                                            permittedDetail.YearlyMilitaryPointsPermissionQuantity = YearlyMilitaryPointsPermissionQuantity;
                                            if (permittedDetail.YearlyMilitaryPointsPermissionQuantity == 0)
                                            {
                                                permittedDetail.YearlyMilitaryPointsPurchasedQuantity = 0;
                                                permittedDetail.YearlyMilitaryPointsAvailableQuantity = 0;
                                            }
                                            else
                                            {
                                                permittedDetail.YearlyMilitaryPointsPurchasedQuantity = orderProductQuantity[pr.Id];
                                                if (permittedDetail.YearlyMilitaryPointsPermissionQuantity <= orderProductQuantity[pr.Id])
                                                {
                                                    permittedDetail.YearlyMilitaryPointsAvailableQuantity = 0;
                                                }
                                                else if (permittedDetail.YearlyMilitaryPointsPermissionQuantity > orderProductQuantity[pr.Id])
                                                {
                                                    permittedDetail.YearlyMilitaryPointsAvailableQuantity = permittedDetail.YearlyMilitaryPointsPermissionQuantity - orderProductQuantity[pr.Id];
                                                }
                                                if (!isMilitaryPointRedeemPermitted)
                                                {
                                                    permittedDetail.YearlyMilitaryPointsAvailableQuantity = 0;
                                                }
                                            }

                                            if (!limitnum.ContainsKey(pr.SN) && isMilitaryPointRedeemPermitted)
                                            {
                                                limitnum.Add(pr.SN, permittedDetail.YearlyMilitaryPointsAvailableQuantity);
                                            }
                                            else if (limitnum.ContainsKey(pr.SN) && isMilitaryPointRedeemPermitted)
                                            {
                                                permittedDetail.YearlyMilitaryPointsAvailableQuantity = limitnum[pr.SN];
                                                permittedDetail.YearlyMilitaryPointsPurchasedQuantity = permittedDetail.YearlyMilitaryPointsPermissionQuantity - permittedDetail.YearlyMilitaryPointsAvailableQuantity;
                                            }

                                            _logger.LogInformation($"{execDesc}檢查限購數量，限購:{JsonConvert.SerializeObject(permittedDetail)}");

                                            int q = 0;
                                            // 限購可花總點數
                                            if (permittedDetail.YearlyMilitaryPointsAvailableQuantity < product.SaleQuantity)
                                            {
                                                q = permittedDetail.YearlyMilitaryPointsAvailableQuantity;
                                            }
                                            else
                                            {
                                                q = product.SaleQuantity;
                                            }

                                            totallimitpoints += (int)product.SalePrice * q;

                                            if (limitnum.ContainsKey(pr.SN))
                                            {
                                                limitnum[pr.SN] -= q;
                                            }
                                        }
                                        #endregion
                                    }

                                    #region 檢查 訂單商品總金額 與各商品售價*數量是否相符
                                    var calculateTotal = 0;
                                    form.PosOrderProductDetailList.ForEach(cal => {
                                        calculateTotal += (int)cal.SalePrice * cal.SaleQuantity;
                                    });

                                    if (calculateTotal != form.TotalProductAmount)
                                    {
                                        ResponseMsg = $"訂單商品總金額({(int)form.TotalProductAmount}元) 與 所有商品售價*數量加總({calculateTotal}元) 不符";
                                        code = 825;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "825";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);

                                        return Json(res);
                                    }
                                    #endregion

                                    if (form.TotalMilitaryPoints > totallimitpoints)
                                    {
                                        ResponseMsg = $"訂單使用核配點數[{form.TotalMilitaryPoints}]，超過訂單商品剩餘可使用核配點數最大值[{totallimitpoints}]，成立訂單失敗，請修改使用核配點數";
                                        code = 824;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "824";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);

                                        return Json(res);
                                    }
                                    var o = await _orderRepository.Query().Where(x => x.OrderNo == form.PosOrderNo).FirstOrDefaultAsync();
                                    //確認是否重複成立訂單
                                    if (o == null)
                                    {
                                        //確認門市編號
                                        var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();
                                        if (pc != null)
                                        {
                                            //call service
                                            _logger.LogInformation($"{execDesc}call service, form:{JsonConvert.SerializeObject(form)}");

                                            code = await _iExternalApiService.PosSaleOrderAsync(u, form);

                                            _logger.LogInformation($"{execDesc}call service end, code:{code}");

                                            if (code == 200)
                                            {
                                                ResponseMsg = "POS銷貨訂單，建立完成";
                                            }
                                            else if (code == 803)
                                            {
                                                ResponseMsg = "無法查詢的[商品]條碼";
                                            }
                                            else if (code == 815)
                                            {
                                                ResponseMsg = "POS銷貨訂單，建立失敗";
                                            }
                                            else if (code == 817)
                                            {
                                                ResponseMsg = "此筆POS銷貨訂單，有商品使用[公費點數]購買數量超過軍方規定提領數量";
                                            }
                                            else if (code == 818)
                                            {
                                                ResponseMsg = "POS銷售訂單使用公費點數超過會員剩餘點數";
                                            }
                                            _logger.LogWarning($"{ResponseMsg}", new { form });
                                        }
                                        else
                                        {
                                            ResponseMsg = "系統錯誤-查無門市編號";
                                            code = 812;
                                            _logger.LogWarning($"{ResponseMsg}", new { form });
                                        }
                                    }
                                    else
                                    {
                                        ResponseMsg = "資料重複傳送-相同[POS銷售訂單]成立資訊重複傳送";
                                        code = 804;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                    }
                                }
                                else
                                {
                                    ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料";
                                    code = 802;
                                    _logger.LogWarning($"{ResponseMsg}", new { form });
                                }
                            }
                            else
                            {
                                ResponseMsg = "[POS銷售訂單]交易失敗-查無允售編號，或允售編號已過期";
                                code = 805;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                            }
                        }
                        else
                        {

                            ResponseMsg = "查無此[Token]或此[Token]已過期";
                            code = 813;
                            _logger.LogWarning($"{ResponseMsg}", new { form });
                        }

                    }
                    else
                    {
                        ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                        code = 994;
                        _logger.LogWarning($"{ResponseMsg}", new { form });

                    }

                }
                else
                {
                    code = verifyResult.resultCode == -5 ? 992 : 991;
                    ResponseMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    _logger.LogWarning($"{ResponseMsg}", new { form });
                }

                res.Add("ResponseMsg", ResponseMsg);
                res.Add("ResponseCode", code);

                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ResponseStatusCode = code.ToString();
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;

                if (code != 200)
                {
                    apiLog.ErrorMessages = ResponseMsg;
                }
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return Json(res);
            }
            catch (Exception ex)
            {
                if (ex is InvalidCipherTextException || ex is FormatException)
                {
                    _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                    ResponseMsg = "解密失敗，加密金鑰不正確";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 997);

                    apiLog.ResponseStatusCode = "997";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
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
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    code = 993;
                    _logger.LogWarning(ex, $"{ResponseMsg}", new { form });
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", code);

                    apiLog.ResponseStatusCode = "993";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return Json(res);
                }
            }
        }

        /// <summary>
        /// 查詢EC平台門市待取貨訂單詳細資料
        /// API-40
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-pickup-ec-order-detail")]
        public async Task<IActionResult> GetPickupEcOrderDetail([FromBody] GetPickupEcOrderDetailViewModel form)
        {
            string execDesc = "API-40-查詢EC平台門市待取貨訂單詳細資料";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 40;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();

                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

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

                if (string.IsNullOrEmpty(form.StoreNo) || string.IsNullOrEmpty(form.MemberMobile) || string.IsNullOrEmpty(form.Token) || string.IsNullOrEmpty(form.EcOrderNo))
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

                bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                if (verifyPosToken == false)
                {
                    ResponseMsg = "查無此[Token]或此[Token]已過期。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 813);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "813";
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

                var order = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo && (x.OrderStatus == 130 || x.OrderStatus == 131 || x.OrderStatus == 330 || x.OrderStatus == 331)).FirstOrDefaultAsync();
                if (order == null)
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
                    List<EcOrderProductDetail> list = _iExternalApiService.GetPickupEcOrderDetail(order.Id);

                    EcOrderProductResponse result = new EcOrderProductResponse();
                    result.ResponseCode = 200;
                    result.EcOrderNo = form.EcOrderNo;
                    result.EcOrderProductDetailList = list;

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "200";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(result);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得個人資料發生錯誤");
                apiLog.ResponseBody = "";
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "取得個人資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢允退期限內[EC平台銷售訂單]明細
        /// API-41
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-return-ec-order-detail")]
        public async Task<IActionResult> GetReturnEcOrderDetail([FromBody] ReturnEcOrderDetailViewModel form)
        {
            string execDesc = "API-41-查詢允退期限內[EC平台銷售訂單]明細";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 41;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();

                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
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

                if (string.IsNullOrEmpty(form.StoreNo) || string.IsNullOrEmpty(form.MemberMobile) || string.IsNullOrEmpty(form.Token) || string.IsNullOrEmpty(form.EcOrderNo))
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

                bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                if (verifyPosToken == false)
                {
                    ResponseMsg = "查無此[Token]或此[Token]已過期。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 813);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "813";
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

                var order = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefaultAsync();
                if (order == null)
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
                    List<ReturnEcOrderProductDetail> list = _iExternalApiService.GetReturnEcOrderDetail(order.Id);

                    ReturnEcOrderResponse result = new ReturnEcOrderResponse();
                    result.ResponseCode = 200;
                    result.EcOrderNo = form.EcOrderNo;
                    result.EcOrderProductDetailList = list;

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "200";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return Json(result);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢允退期限內[EC平台銷售訂單]明細發生錯誤");

                apiLog.ResponseBody = "";
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "查詢允退期限內[EC平台銷售訂單]明細發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return BadRequest();
            }
        }

        /// <summary>
        /// 訂單退貨
        /// API-34
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("pos-return-order")]
        public async Task<IActionResult> ReturnOrder([FromBody] EXGetReturnOrderViewModel form)
        {
            string execDesc = "API-34-[POS退貨單]成立";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 34;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                //確認授權碼 IP位置
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    _logger.LogWarning(errMsg);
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

                //POSTOKEN
                bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                if (verifyPosToken == false)
                {
                    ResponseMsg = "查無此[Token]或此[Token]已過期。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 813);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "813";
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

                //參數是否有空值
                if (form.StoreNo == null || form.MemberMobile == null || form.Token == null || form.PosOrderReturnNo == null || form.OriginalOrderNo == null
                    || form.ReturnTime == DateTime.MinValue || form.OrderReturnTime == DateTime.MinValue)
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

                //判斷門市編號
                var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();
                if (pc == null)
                {
                    ResponseMsg = "系統錯誤-查無門市編號";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 812);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "812";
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

                //判斷資料是否重複
                var orderRepeat = await _orderRepository.Query().Where(x => x.OrderNo == form.PosOrderReturnNo).FirstOrDefaultAsync();
                if (orderRepeat != null)
                {
                    ResponseMsg = "資料重複傳送-相同[POS退貨訂單]成立資訊重複傳送";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 804);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "804";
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

                string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile);
                User user = await _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefaultAsync();
                if (user != null)
                {
                    // 判斷舊訂單是否存在
                    var OriginalOrder = await _orderRepository.Query().Where(x => x.OrderNo == form.OriginalOrderNo && x.OrderSource == 2).FirstOrDefaultAsync();
                    if (OriginalOrder == null)
                    {
                        ResponseMsg = "查無原訂單編號資料";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 811);
                        _logger.LogWarning(ResponseMsg);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "811";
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
                        if(OriginalOrder.CreatedOn.Year != DateTime.Now.Year)
                        {
                            ResponseMsg = $"銷售訂單[{OriginalOrder.OrderNo}]非今年度的訂單，無法進行退貨。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 837);
                            _logger.LogWarning(ResponseMsg);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "837";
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
                        #region 判斷是否為退伍軍人，如果有用點數購買不可退貨 => 退點並回收已改由API-47處理，註解退伍軍人無法建立使用點數購買訂單的退貨單邏輯
                        //if (user.MemberType == 2 && OriginalOrder.TotalMilitaryPoints > 0)
                        //{
                        //    string dis = "";
                        //    if (user.DischargeTime.HasValue)
                        //    {
                        //        DateTime dischargeTime = user.DischargeTime.Value;
                        //        dis = (dischargeTime.Year - 1911) + "/" + string.Format("{0:00}", dischargeTime.Month) + "/" + string.Format("{0:00}", dischargeTime.Day);
                        //    }
                        //    ResponseMsg = $"會員已於{dis}退伍，而此筆訂單有使用核配點數支付全部或部份貨款。\n 依據陸軍總部規定,若將此訂單退貨,則所退回之核配點數將立即由陸軍總部收回,無法再使用。\n" +
                        //                                $"為保證 會員的權益,我們將停止此次退貨申請。若有退貨需求,請致電客服中心 0809-095008。";
                        //    res.Add("ResponseMsg", ResponseMsg);
                        //    res.Add("ResponseCode", 830);
                        //    _logger.LogWarning(ResponseMsg);

                        //    apiLog.RequestSystem = requestSystem;
                        //    apiLog.ResponseStatusCode = "830";
                        //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        //    apiLog.ResponseSystem = 1;
                        //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        //    apiLog.ResponseTime = DateTime.Now;
                        //    foreach (var value in Response.Headers)
                        //    {
                        //        resheader = resheader + value.ToString() + "\n";
                        //    }
                        //    apiLog.ResponseHeader = resheader;
                        //    apiLog.ErrorMessages = ResponseMsg;
                        //    _apiLogServiceRepository.SaveApiLog(apiLog);
                        //    return Json(res);
                        //}
                        #endregion
                        
                        if (user.Id != OriginalOrder.CustomerId)
                        {
                            ResponseMsg = $"銷售訂單[{OriginalOrder.OrderNo}]無法退貨。會員資料與銷售訂單不匹配。請確認會員資料和銷售訂單的正確性後再試。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 836);
                            _logger.LogWarning(ResponseMsg);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "836";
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

                        // 判斷是否有訂單商品明細
                        var OriginalOrderList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == OriginalOrder.Id).ToListAsync();
                        if (OriginalOrderList.Count == 0)
                        {
                            ResponseMsg = "訂單無商品明細";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 811);
                            _logger.LogWarning(ResponseMsg);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "811";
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
                            // 判斷點數金額總額是否與原訂單相符
                            if (Math.Abs(form.TotalMilitaryPoints) != OriginalOrder.TotalMilitaryPoints)
                            {
                                ResponseMsg = "訂單總使用[公費點數] 與 原訂單總使用[公費點數] 不符";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 821);
                                _logger.LogWarning(ResponseMsg);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "821";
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
                            if (Math.Abs(form.TotalPayment) != OriginalOrder.TotalPayment)
                            {
                                ResponseMsg = "訂單總自費金額(含稅) 與 原訂單總自費金額(含稅) 不符";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 820);
                                _logger.LogWarning(ResponseMsg);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "820";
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
                            if (Math.Abs(form.ReturnTotalProductAmount) != OriginalOrder.TotalProductAmount)
                            {
                                ResponseMsg = "訂單總金額 與 原訂單總金額 不符";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 822);
                                _logger.LogWarning(ResponseMsg);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "822";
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
                            // 原訂單各商品數量加總
                            var groupOriginalOrderList = OriginalOrderList.GroupBy(x => x.ProductBarCode).Select(group =>
                            {
                                return new OrderProductDetail
                                {
                                    ProductBarCode = group.Key,
                                    SaleQuantity = group.Sum(x => x.SaleQuantity)
                                };
                            }).ToList();

                            // 判斷BarCode 是否存在
                            for (int i = 0; i < form.PosOrderReturnProductDetailList.Count; i++)
                            {
                                PosOrderReturnProductDetail product = form.PosOrderReturnProductDetailList[i];
                                var pr = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();

                                //確認商品條碼
                                if (pr == null)
                                {
                                    ResponseMsg = "無法查詢的[商品]條碼";
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 803);
                                    _logger.LogWarning(ResponseMsg);

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "803";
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
                                    var check = OriginalOrderList.Any(x => x.ProductBarCode == product.ProductBarCode);
                                    if (check)
                                    {
                                        //如果有BarCode，判斷可退貨數量(isReturn的數量)
                                        int isReturnFalseCount = OriginalOrderList.Count(order => !order.IsReturn && order.DetailSortNo == product.OriginalOrderDetailNo && order.ProductBarCode == product.ProductBarCode);
                                        int OrgOrderType = OriginalOrder.OrderType;

                                        if (Math.Abs(product.ReturnQuantity) > isReturnFalseCount)
                                        {
                                            ResponseMsg = $"原訂單[{OriginalOrder.OrderNo}]已完成退貨，請勿重複退貨";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 826);
                                            _logger.LogWarning(ResponseMsg);

                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "826";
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
                                        var pq = groupOriginalOrderList.Where(x => x.ProductBarCode == product.ProductBarCode).Select(x => x.SaleQuantity).FirstOrDefault();
                                        if (pq != Math.Abs(product.ReturnQuantity))
                                        {
                                            ResponseMsg = $"訂單商品[{product.ProductBarCode}]明細數量 與 原訂單商品明細 不符";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 823);
                                            _logger.LogWarning(ResponseMsg);

                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "823";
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
                                    }
                                    else
                                    {
                                        ResponseMsg = "BarCode不存在訂單資料內";
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", 811);
                                        _logger.LogWarning(ResponseMsg);

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "811";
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
                                }
                            }
                            //修改pos退貨訂單成立時修改原訂單的AlterStatus欄位為1  --前端的綠色標籤
                            OriginalOrder.AlterStatus = 1;
                            _orderRepository.SaveChanges();
                        }
                    }
                }
                else
                {
                    ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 802);
                    _logger.LogWarning(ResponseMsg, form);

                    apiLog.ResponseStatusCode = "802";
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

                //資料庫insert
                try
                {
                    _iExternalApiService.OrderReturn(form, user);
                    ResponseMsg = "[POS退貨訂單]成立資訊接收成功。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 200);
                    _logger.LogInformation(ResponseMsg);

                    //退款退點數通知訊息建立
                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                    {
                        UserId = user.Id,
                        OrderNo = form.OriginalOrderNo,
                        Class = 2,
                        IsEmail = true,
                        IsPush = true,
                        IsRightNow = true,
                        IsSms = true,
                        ScheduledDate = DateTime.Now
                    };
                    if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                    {
                        _logger.LogInformation("退款退點數通知訊息建立成功");
                    }
                    else
                    {
                        _logger.LogWarning("退款退點數通知訊息建立失敗");
                    }

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "200";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return Json(res);
                }
                catch (Exception e)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError(e, ResponseMsg);

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                if (ex is InvalidCipherTextException || ex is FormatException)
                {
                    _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                    ResponseMsg = "解密失敗，加密金鑰不正確";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 997);

                    apiLog.ResponseStatusCode = "997";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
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
                    _logger.LogError(ex, "訂單退貨發生錯誤");

                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = "訂單退貨發生錯誤";
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return BadRequest();
                }
            }
        }

        /// <summary>
        /// EC平台退貨訂單成立
        /// API-38
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("return-ec-order")]
        public async Task<IActionResult> ReturnEcOrder([FromBody] ReturnEcOrderViewModel form)
        {
            string execDesc = "API-38-[EC平台銷售訂單]門市退貨";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            int code = 200;
            var res = new Dictionary<string, object>();

            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 38;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                //確認授權碼
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode == 0)
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode == 0 && verifyResult.platformAuth != null)
                {
                    int requestSystem = _iExternalApiService.CheckVerifyFrom(verifyResult);
                    apiLog.RequestSystem = requestSystem;
                    if (!string.IsNullOrEmpty(form.StoreNo) && !string.IsNullOrEmpty(form.EcOrderReturnNo) && !string.IsNullOrEmpty(form.OriginalOrderNo) &&
                        !string.IsNullOrEmpty(form.MemberMobile) && !string.IsNullOrEmpty(form.Token))
                    {
                        bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                        //確認token
                        if (verifyPosToken)
                        {
                            //手機號碼需要解密
                            string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile);
                            var u = await _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefaultAsync();
                            //確認會員資料
                            if (u != null)
                            {
                                var OriginalOrder = await _orderRepository.Query().Where(x => x.OrderNo == form.OriginalOrderNo).FirstOrDefaultAsync();
                                if (OriginalOrder != null)
                                {
                                    #region 判斷是否為退伍軍人，如果有用點數購買不可退貨 => 退點並回收已改由API-47處理，註解退伍軍人無法建立使用點數購買訂單的退貨單邏輯
                                    //if (u.MemberType == 2 && OriginalOrder.TotalMilitaryPoints > 0)
                                    //{
                                    //    string dis = "";
                                    //    if (u.DischargeTime.HasValue)
                                    //    {
                                    //        DateTime dischargeTime = u.DischargeTime.Value;
                                    //        dis = (dischargeTime.Year - 1911) + "/" + string.Format("{0:00}", dischargeTime.Month) + "/" + string.Format("{0:00}", dischargeTime.Day);
                                    //    }
                                    //    ResponseMsg = $"會員已於{dis}退伍，而此筆訂單有使用核配點數支付全部或部份貨款。\n 依據陸軍總部規定,若將此訂單退貨,則所退回之核配點數將立即由陸軍總部收回,無法再使用。\n" +
                                    //                                $"為保證 會員的權益,我們將停止此次退貨申請。若有退貨需求,請致電客服中心 0809-095008。";
                                    //    code = 830;
                                    //    _logger.LogWarning($"{ResponseMsg}", new { form });
                                    //    res.Add("ResponseMsg", ResponseMsg);
                                    //    res.Add("ResponseCode", code);
                                    //    foreach (var value in Response.Headers)
                                    //    {
                                    //        resheader = resheader + value.ToString() + "\n";
                                    //    }
                                    //    apiLog.ResponseHeader = resheader;
                                    //    apiLog.ResponseStatusCode = "830";
                                    //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                    //    apiLog.ResponseSystem = 1;
                                    //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                    //    apiLog.ResponseTime = DateTime.Now;
                                    //    apiLog.ErrorMessages = ResponseMsg;
                                    //    _apiLogServiceRepository.SaveApiLog(apiLog);
                                    //    return Json(res);
                                    //}
                                    #endregion

                                    if (OriginalOrder.CreatedOn.Year != DateTime.Now.Year)
                                    {
                                        ResponseMsg = $"銷售訂單[{OriginalOrder.OrderNo}]非今年度的訂單，無法進行退貨。";
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", 837);
                                        _logger.LogWarning(ResponseMsg);

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "837";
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

                                    if (u.Id != OriginalOrder.CustomerId)
                                    {
                                        ResponseMsg = $"銷售訂單[{OriginalOrder.OrderNo}]無法退貨。會員資料與銷售訂單不匹配。請確認會員資料和銷售訂單的正確性後再試。";
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", 836);
                                        _logger.LogWarning(ResponseMsg);

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "836";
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
                                }
                                else
                                {
                                    ResponseMsg = "無法查詢的原訂單編號";
                                    code = 803;
                                    _logger.LogWarning($"{ResponseMsg}", new { form });
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", code);

                                    foreach (var value in Response.Headers)
                                    {
                                        resheader = resheader + value.ToString() + "\n";
                                    }
                                    apiLog.ResponseHeader = resheader;
                                    apiLog.ResponseStatusCode = "803";
                                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                    apiLog.ResponseSystem = 1;
                                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                    apiLog.ResponseTime = DateTime.Now;
                                    apiLog.ErrorMessages = ResponseMsg;
                                    _apiLogServiceRepository.SaveApiLog(apiLog);
                                    return Json(res);
                                }

                                int OrgOrderType = 1;
                                for (int i = 0; i < form.EcOrderReturnProductDetailList.Count; i++)
                                {
                                    EcOrderReturnProductDetailList product = form.EcOrderReturnProductDetailList[i];
                                    var pr = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();
                                    //確認商品條碼
                                    if (pr == null)
                                    {
                                        ResponseMsg = "無法查詢的[商品]條碼";
                                        code = 803;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "803";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        return Json(res);
                                    }
                                    if (string.IsNullOrEmpty(product.ProductBarCode) || string.IsNullOrEmpty(product.ProductName) || product.OriginalOrderDetailNo == 0)
                                    {
                                        ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                                        code = 994;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "994";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        return Json(res);
                                    }

                                    //判斷可退貨數量
                                    // 檢查物流明細190
                                    var old = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == OriginalOrder.Id && x.LogisticsStatusCode == 190).FirstOrDefaultAsync();
                                    if (old == null)
                                    {
                                        ResponseMsg = "查無允退[EC平台銷售訂單]";
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", 809);

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "809";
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
                                    var rtntime = await _systemValueRepository.Query().Where(x => x.Type == SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES).FirstOrDefaultAsync();
                                    int freeEcOrderEvaluationMins = Int32.Parse(rtntime.Value);
                                    DateTime expireDate = old.LogisticsTime.AddDays(1).Date;
                                    DateTime expireTime = expireDate.AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                                    DateTime now = DateTime.Now;
                                    if (now > expireTime.Date)
                                    {
                                        string ex = (expireTime.Year - 1911) + "/" + string.Format("{0:00}", expireTime.Month) + "/" + string.Format("{0:00}", expireTime.Day);
                                        ResponseMsg = $"[EC平台銷售訂單]退貨失敗 -[EC平台銷售訂單]已過鑑賞期({ex})";
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", 827);

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "827";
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

                                    var OriginalOrderList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == OriginalOrder.Id).ToListAsync();
                                    if (OriginalOrderList != null)
                                    {
                                        int isReturnFalseCount = OriginalOrderList.Count(order => !order.IsReturn && order.DetailSortNo == product.OriginalOrderDetailNo);
                                        OrgOrderType = OriginalOrder.OrderType;
                                        //如果條件不符，將每筆產品的錯誤訊息都加入到ResponseMsg
                                        if (Math.Abs(product.ReturnQuantity) > isReturnFalseCount)
                                        {
                                            ResponseMsg += product.ProductName + "的退貨數量 " + product.ReturnQuantity + "超過允退數量" + isReturnFalseCount + ", \n";
                                        }
                                    }
                                    else
                                    {
                                        ResponseMsg = "無法查詢原訂單編號的商品明細";
                                        code = 803;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "803";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        return Json(res);
                                    }

                                    //判斷錯誤訊息是否為空
                                    if (!string.IsNullOrEmpty(ResponseMsg))
                                    {
                                        code = 814;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", code);

                                        foreach (var value in Response.Headers)
                                        {
                                            resheader = resheader + value.ToString() + "\n";
                                        }
                                        apiLog.ResponseHeader = resheader;
                                        apiLog.ResponseStatusCode = "814";
                                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        apiLog.ResponseSystem = 1;
                                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        apiLog.ResponseTime = DateTime.Now;
                                        apiLog.ErrorMessages = ResponseMsg;
                                        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        return Json(res);
                                    }
                                }

                                var o = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderReturnNo).FirstOrDefaultAsync();
                                //確認是否重複成立訂單
                                if (o == null)
                                {
                                    //確認門市編號
                                    var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();
                                    if (pc != null)
                                    {
                                        code = _iExternalApiService.ReturnEcOrder(u, form, OrgOrderType);
                                        if (code == 200)
                                        {
                                            ResponseMsg = "POS退貨訂單，建立完成";
                                            //退貨單成立通知訊息建立
                                            OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                                            {
                                                UserId = u.Id,
                                                OrderNo = form.OriginalOrderNo,
                                                Class = 10,
                                                IsEmail = true,
                                                IsPush = true,
                                                IsRightNow = true,
                                                IsSms = true,
                                                ScheduledDate = DateTime.Now
                                            };
                                            if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                                            {
                                                _logger.LogInformation("退貨單成立通知訊息建立成功");
                                            }
                                            else
                                            {
                                                _logger.LogWarning("退貨單成立通知訊息建立失敗");
                                            }
                                        }
                                        else if (code == 803)
                                        {
                                            ResponseMsg = "無法查詢的[商品]條碼";
                                        }
                                        else if (code == 815)
                                        {
                                            ResponseMsg = "POS退貨訂單，建立失敗";
                                        }
                                        else
                                        {
                                            ResponseMsg = "系統錯誤-資料庫無回應";
                                        }
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                    }
                                    else
                                    {
                                        ResponseMsg = "系統錯誤-查無門市編號";
                                        code = 812;
                                        _logger.LogWarning($"{ResponseMsg}", new { form });
                                    }
                                }
                                else
                                {
                                    ResponseMsg = "資料重複傳送-相同[POS退貨訂單]成立資訊重複傳送";
                                    code = 804;
                                    _logger.LogWarning($"{ResponseMsg}", new { form });
                                }
                            }
                            else
                            {
                                ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料";
                                code = 802;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                            }
                        }
                        else
                        {

                            ResponseMsg = "查無此[Token]或此[Token]已過期";
                            code = 813;
                            _logger.LogWarning($"{ResponseMsg}", new { form });
                        }
                    }
                    else
                    {
                        ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                        code = 994;
                        _logger.LogWarning($"{ResponseMsg}", new { form });

                    }
                }
                else
                {
                    code = verifyResult.resultCode == -5 ? 992 : 991;
                    ResponseMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    _logger.LogWarning($"{ResponseMsg}", new { form });
                }

                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ResponseStatusCode = code.ToString();
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;

                if (code != 200)
                {
                    apiLog.ErrorMessages = ResponseMsg;
                }
                _apiLogServiceRepository.SaveApiLog(apiLog);

                res.Add("ResponseMsg", ResponseMsg);
                res.Add("ResponseCode", code);
                return Json(res);
            }
            catch (Exception ex)
            {
                if (ex is InvalidCipherTextException || ex is FormatException)
                {
                    _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                    ResponseMsg = "解密失敗，加密金鑰不正確";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 997);

                    apiLog.ResponseStatusCode = "997";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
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
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    code = 993;
                    _logger.LogWarning(ex, $"{ResponseMsg}", new { form });
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", code);

                    apiLog.ResponseStatusCode = "993";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
            }
        }

        /// <summary>
        /// [EC平台銷售訂單]門市取貨
        /// API-36
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("pickup-ec-order")]
        public async Task<IActionResult> PickupEcOrder([FromBody] PickupEcOrderViewModel form)
        {
            string execDesc = "API-36-[EC平台銷售訂單]門市取貨";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 36;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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

                if (string.IsNullOrEmpty(form.StoreNo) || string.IsNullOrEmpty(form.MemberMobile) || string.IsNullOrEmpty(form.Token) || string.IsNullOrEmpty(form.EcOrderNo))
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

                bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                if (verifyPosToken == false)
                {
                    ResponseMsg = "查無此[Token]或此[Token]已過期。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 813);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "813";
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

                //form.MemberMobile解密
                string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile);
                var user = await _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefaultAsync();
                if (user == null)
                {
                    ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 802);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "802";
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

                var order = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefaultAsync();
                if (order == null)
                {
                    ResponseMsg = "[EC平台銷售訂單]取貨資訊接收失敗-查無待取貨[EC平台銷售訂單]。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 808);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "808";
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
                    #region 更新物流狀態
                    OrderLogisticsDetail orderLogisticsDetail = new OrderLogisticsDetail();
                    DateTime now = DateTime.Now;
                    string logisticsTrackingNumber = string.Empty;
                    //待取貨訂單 
                    int[] saleWaitingPickupList = new int[] { (int)OrderStatusSale.Picking, (int)OrderStatusSale.Shipped, (int)OrderStatusSale.Arrived };
                    int[] exchangeWaitingPickupList = new int[] { (int)OrderStatusExchange.Picking, (int)OrderStatusExchange.Shipped, (int)OrderStatusExchange.Arrived };

                    if (saleWaitingPickupList.Contains(order.OrderStatus))
                    {
                        #region 銷售訂單-待取貨
                        var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                        bool hasStatusCode130 = detailList.Any(x => x.LogisticsStatusCode == 130);

                        if (!hasStatusCode130)
                        {
                            ResponseMsg = "[EC平台銷售訂單]取貨資訊接收失敗-查無待取貨商品。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 832);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "832";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            
                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            apiLog.ErrorMessages = ResponseMsg;
                            _apiLogServiceRepository.SaveApiLog(apiLog);
                            return Json(res);
                        }

                        await _iExternalApiService.UpdateOrderProductDetailStatusAsync(detailList, form.PickupTime);

                        orderLogisticsDetail.OrderId = order.Id;
                        orderLogisticsDetail.LogisticsTime = now;
                        var groupByLogistics = detailList.Where(x => x.LogisticsStatusCode != (int)OrderStatusSale.NoPickUpCanceled && !x.IsReturn).GroupBy(x => x.LogisticsStatusCode).ToList();
                        int groupCount = groupByLogistics.Count;
                        var logisticsStatusCodes = groupByLogistics.Select(g => g.Key).ToList();
                        if (groupCount == 1 && logisticsStatusCodes.First() == (int)OrderStatusSale.Complete)
                        {
                            orderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusSale.Complete;
                            _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                            order.OrderStatus = (int)OrderStatusSale.Complete;
                            #region 傳送通知訊息
                            OrderNoticeForm onForm = new OrderNoticeForm
                            {
                                UserId = order.CustomerId,
                                OrderNo = order.OrderNo,
                                IsEmail = false,
                                IsPush = true,
                                IsRightNow = false,
                                IsSms = false,
                                ScheduledDate = now.AddDays(7),
                                Class = 11
                            };
                            bool sendSuccess = await _orderNoticeService.OrderNotice(onForm);
                            _logger.LogInformation($"發送推播通知: {(sendSuccess ? "成功":"失敗")}");
                            #endregion

                            await _orderRepository.SaveChangesAsync();
                            await _iExternalApiService.UpdateOrderLogisticsDetail(order.Id, order.OrderStatus);
                        }
                        else
                        {
                            orderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusSale.CompletePart;
                            _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                            await _orderLogisticsDetailRepository.SaveChangesAsync();
                        }
                        #endregion
                    }
                    else if (exchangeWaitingPickupList.Contains(order.OrderStatus))
                    {
                        #region 返修訂單
                        var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                        await _iExternalApiService.UpdateOrderProductDetailStatusAsync(detailList, form.PickupTime);

                        orderLogisticsDetail.OrderId = order.Id;
                        orderLogisticsDetail.LogisticsTime = now;
                        int groupCount = detailList.GroupBy(x => x.LogisticsStatusCode).ToList().Count;
                        if (groupCount == 1 && detailList.First().LogisticsStatusCode == (int)OrderStatusExchange.Complete)
                        {
                            orderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusExchange.Complete;
                            order.OrderStatus = (int)OrderStatusExchange.Complete;
                        }
                        else
                        {
                            orderLogisticsDetail.LogisticsStatusCode = (int)OrderStatusExchange.CompletePart;
                        }
                        _orderLogisticsDetailRepository.Add(orderLogisticsDetail);
                        await _orderLogisticsDetailRepository.SaveChangesAsync();
                        #endregion
                    }
                    else
                    {
                        if (order.OrderStatus == (int)OrderStatusSale.Complete || order.OrderStatus == (int)OrderStatusExchange.Complete)
                        {
                            ResponseMsg = "資料重複傳送-相同[EC平台銷售訂單]取貨資訊重複傳送。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 804);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "804";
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
                            ResponseMsg = "[EC平台銷售訂單]取貨資訊接收失敗-查無待取貨[EC平台銷售訂單]。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 808);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "808";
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
                    }

                    PickupEcOrderResponse result = new PickupEcOrderResponse();
                    result.ResponseCode = 200;
                    result.MemberMobile = form.MemberMobile;
                    result.StoreNo = order.StoreNo;
                    result.EcOrderNo = order.OrderNo;

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "200";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(result);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                if (ex is InvalidCipherTextException || ex is FormatException)
                {
                    _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                    ResponseMsg = "解密失敗，加密金鑰不正確";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 997);

                    apiLog.ResponseStatusCode = "997";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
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
                    _logger.LogError(ex, "[EC平台銷售訂單]門市取貨發生錯誤");

                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = "[EC平台銷售訂單]門市取貨發生錯誤";
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return BadRequest();
                }
            }
        }


        /// <summary>
        /// 查詢允退期限內[EC平台銷售訂單]資料
        /// API-37
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-return-ec-orders-list")]
        public async Task<IActionResult> SearchCanReturnOrder([FromBody] GetCanReturnOrder form)
        {
            string execDesc = "API-37-查詢允退期限內[EC平台銷售訂單]資料";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 37;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                //確認授權碼 IP位置
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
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

                //判斷參數空值
                if (form.QueryType == 0 || form.StoreNo == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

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
                else if (form.QueryType == 1 && form.EcOrderReturnAuthorization == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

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
                else if (form.QueryType == 2 && form.MemberMobile == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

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

                //判斷門市編號
                var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();
                if (pc == null)
                {
                    ResponseMsg = "系統錯誤-查無門市編號";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 812);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "812";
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
                try
                {
                    User queryuser = null;
                    Order resultOrder = null;
                    if (form.QueryType == 2 && form.MemberMobile != null)
                    {
                        //手機驗證
                        string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile);
                        queryuser = await _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefaultAsync();
                    }
                    else
                    {
                        //用qrcode找訂單再找user//改成直接查order
                        _logger.LogInformation("驗證碼" + form.EcOrderReturnAuthorization);
                        var orderAuthorization = await _orderAuthorizationRepository.Query().Where(x => x.Authorization == form.EcOrderReturnAuthorization && x.ExpirationTime > DateTime.Now && x.IsAvailable == true).FirstOrDefaultAsync();
                        if (orderAuthorization == null)
                        {
                            ResponseMsg = "退貨QRCode授權碼查詢失敗-查無允退[EC平台銷售訂單]，或退貨QRCode授權碼已過期";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 806);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "806";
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
                            resultOrder = await _orderRepository.Query().Where(x => x.Id == orderAuthorization.OrderId && x.OrderStatus == 190 && x.OrderSource == 1).FirstOrDefaultAsync();
                            if (resultOrder == null)
                            {
                                ResponseMsg = "查無允退[EC平台銷售訂單]";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 809);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "809";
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
                                var old = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == resultOrder.Id && x.LogisticsStatusCode == 190).FirstOrDefaultAsync();
                                if (old == null)
                                {
                                    ResponseMsg = "查無允退[EC平台銷售訂單]";
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 809);

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "809";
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
                                var rtntime = await _systemValueRepository.Query().Where(x => x.Type == SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES).FirstOrDefaultAsync();
                                int freeEcOrderEvaluationMins = Int32.Parse(rtntime.Value);
                                DateTime expireDate = old.LogisticsTime.AddDays(1).Date;
                                DateTime expireTime = expireDate.AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                                DateTime now = DateTime.Now;
                                if (now > expireTime.Date)
                                {
                                    string ex = (expireTime.Year - 1911) + "/" + string.Format("{0:00}", expireTime.Month) + "/" + string.Format("{0:00}", expireTime.Day);
                                    ResponseMsg = $"[EC平台銷售訂單]退貨失敗 -[EC平台銷售訂單]已過鑑賞期({ex})";
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 827);

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "827";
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

                                var returnFalseList = _orderProductDetailRepository.Query().Where(x => x.OrderId == resultOrder.Id && x.IsReturn == false).ToList();
                                if (returnFalseList.Count() > 0)
                                {
                                    queryuser = await _userRepository.Query().Where(x => x.Id == resultOrder.CustomerId).FirstOrDefaultAsync();
                                }
                                else
                                {
                                    ResponseMsg = "[EC平台銷售訂單]退貨失敗-已申請退/換貨";
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 828);

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "828";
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
                            }
                        }
                    }

                    if (queryuser != null)
                    {
                        List<Order> orders = _orderRepository.Query().Where(x => x.CustomerId == queryuser.Id && x.OrderStatus == 190 && x.OrderSource == 1).ToList();
                        if (orders.Count == 0)
                        {
                            ResponseMsg = "查無允退[EC平台銷售訂單]";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 809);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "809";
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
                            List<EcOrderReturnList> allecOrderReturnList = _iExternalApiService.SearchCanReturnOrder(form, queryuser, resultOrder);
                            if (allecOrderReturnList.Count > 0)
                            {
                                //建立一個postoken
                                Guid guid = Guid.NewGuid();
                                PosToken posToken = new PosToken();
                                posToken.UserId = queryuser.Id;
                                posToken.PhoneNumber = queryuser.PhoneNumber;
                                posToken.UserPosToken = guid.ToString();
                                posToken.UserPosTokenExpirationTime = DateTime.Now.AddMinutes(30); // 延長至30分鐘
                                posToken.IsAvailable = true;
                                posToken.CreatedOn = DateTime.Now;
                                _posTokenRepository.Add(posToken);
                                await _posTokenRepository.SaveChangesAsync();

                                //加密電話
                                var buyerMobile = EncryptionTool.EncryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, queryuser.PhoneNumber);
                                res.Add("ResponseCode", 200);
                                res.Add("StoreNo", form.StoreNo);
                                res.Add("MemberMobile", buyerMobile);
                                res.Add("Token", posToken.UserPosToken);
                                res.Add("TokenExpiresTime", posToken.UserPosTokenExpirationTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                res.Add("MilitaryNumber", queryuser.MilitaryNumber);
                                res.Add("Nickname", queryuser.Nickname);
                                res.Add("EcOrderReturnList", allecOrderReturnList);
                                _logger.LogInformation(ResponseMsg, form);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "200";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                _apiLogServiceRepository.SaveApiLog(apiLog);

                                return Json(res);
                            }
                            else
                            {
                                ResponseMsg = "查無允退[EC平台銷售訂單]";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 809);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "809";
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
                        }
                    }
                    else
                    {
                        ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料。";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 802);
                        _logger.LogWarning(ResponseMsg, form);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "802";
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
                }
                catch (Exception ex)
                {
                    if (ex is InvalidCipherTextException || ex is FormatException)
                    {
                        _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                        ResponseMsg = "解密失敗，加密金鑰不正確";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 997);

                        apiLog.ResponseStatusCode = "997";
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
                        _logger.LogError(ex, "錯誤訊息");
                        ResponseMsg = "系統錯誤-資料庫無回應";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 993);

                        apiLog.ResponseStatusCode = "993";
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
                    }
                    return Json(res);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢允退期限內資料發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "查詢允退期限內資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// [POS銷售訂單]允售查詢
        /// API-30
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-pos-sale-order-permission")]
        public async Task<IActionResult> GetPosSaleOrderPermission([FromBody] GetPosSaleOrderPermissionViewModel form)
        {
            string execDesc = "API-30-[POS銷售訂單]允售查詢";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 30;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();

                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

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

                if (string.IsNullOrEmpty(form.PosPreOrderNo) || string.IsNullOrEmpty(form.MemberMobile) || string.IsNullOrEmpty(form.Token) || form.PosPreOrderDetailList == null || form.PosPreOrderDetailList.Count == 0)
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

                bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                if (verifyPosToken == false)
                {
                    ResponseMsg = "查無此[Token]或此[Token]已過期。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 813);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "813";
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

                string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.MemberMobile);
                var user = await _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefaultAsync();
                if (user == null)
                {
                    ResponseMsg = "會員資料查詢失敗-手機號碼查無會員資料。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 802);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "802";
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
                    var orderProductQuantity = new Dictionary<long, int>();
                    bool isOrderPermitted = true;
                    DateTime now = DateTime.Now;
                    int year = now.Year;
                    var snMap = new Dictionary<string, int>();
                    //DateTime start = new DateTime(year, 1, 1, 0, 0, 0);
                    //DateTime end = new DateTime(year, 12, 31, 23, 59, 59);
                    //var orderList = _orderRepository.Query().Where(x => x.CustomerId == user.Id && x.CreatedOn > start && x.CreatedOn < end && x.TransactionType == 1).ToList();

                    var systemValueCanUsemilitaryPointMemberTypeList = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
                    List<int> canUseMilitaryPointMemberList = systemValueCanUsemilitaryPointMemberTypeList != null
                        ? systemValueCanUsemilitaryPointMemberTypeList.Value.Split(',')
                            .Select(int.Parse)
                            .ToList()
                        : new List<int>();

                    foreach (PosPreOrderDetail detail in form.PosPreOrderDetailList)
                    {
                        var pr = await _productRepository.Query().Where(x => x.BarCode == detail.ProductBarCode).FirstOrDefaultAsync();
                        if (pr == null)
                        {
                            ResponseMsg = "查無[商品]條碼資料，API以json格式回傳無法查詢的[商品]條碼。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 803);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "803";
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
                        // 檢查允售數量不可為0
                        if (detail.SaleQuantity == 0)
                        {
                            ResponseMsg = "商品數量不可為 0";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 816);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "816";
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

                        // 檢查允售數量不可為負數
                        if (detail.SaleQuantity < 0)
                        {
                            ResponseMsg = "商品銷售數量不允許為 負數，欲換貨請先退貨再銷售";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 819);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "819";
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

                        List<long> productList = new List<long>();
                        List<Product> pList = new List<Product>();
                        if (!string.IsNullOrEmpty(pr.SN))
                        {
                            pList = _productRepository.Query().Where(x => x.SN.Equals(pr.SN)).ToList();
                        }
                        if (pList.Count != 0)
                        {
                            foreach (Product x in pList)
                            {
                                productList.Add(x.Id);
                            }
                            if (!snMap.ContainsKey(pr.SN))
                            {
                                snMap.Add(pr.SN, 0);
                            }
                        }
                        else
                        {
                            productList.Add(pr.Id);
                        }

                        //var link = _productLinkRepository.Query().Where(x => x.LinkedProductId == pr.Id).FirstOrDefault();
                        //bool isLinkNull = false;
                        //List<long> productList = new List<long>();
                        //if (link != null)
                        //{
                        //    var linkList = _productLinkRepository.Query().Where(x => x.ProductId == link.ProductId).ToList();
                        //    foreach (ProductLink l in linkList)
                        //    {
                        //        productList.Add(l.LinkedProductId);
                        //    }
                        //}
                        //else
                        //{
                        //    isLinkNull = true;
                        //    productList.Add(pr.Id);
                        //}

                        //檢查限購商品已購買數量
                        var checkOpqList = _orderPurchaseQuantityRepository.Query()
                            .Where(x => productList.Contains(x.ProductId) && x.UserId == user.Id && x.PurchaseYear == now.Year)
                            .ToList();
                        int purchaseQuantity = 0;
                        foreach (OrderPurchaseQuantity checkOpq in checkOpqList)
                        {
                            purchaseQuantity = purchaseQuantity + checkOpq.Quantity;
                        }
                        orderProductQuantity.Add(pr.Id, purchaseQuantity);
                    }
                    _logger.LogInformation($"{execDesc}確認點, Flag1 orderProductQuantity:{JsonConvert.SerializeObject(orderProductQuantity, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    List<PosPreOrderPermittedDetail> permittedDetailList = new List<PosPreOrderPermittedDetail>();
                    List<UserAttributeValue> userAttributeList = _userAttributeValueRepository.Query().Where(x => x.UserId == user.Id).ToList();
                    Dictionary<string, int>  purchaseNum = new Dictionary<string, int>();

                    foreach (PosPreOrderDetail detail in form.PosPreOrderDetailList)
                    {
                        //取得商品
                        Product pr = await _productRepository.Query().Where(x => x.BarCode == detail.ProductBarCode).FirstOrDefaultAsync();
                        if (pr == null) { continue; }

                        List<string> nonPermittedReasonList = new();
                        bool isProdPermitted = await _iExternalApiService.IsOrderPermittedAsync(user, pr);
                        if (!isProdPermitted)
                        {
                            nonPermittedReasonList.Add("會員不符合購買資格。");
                            if (isOrderPermitted) { isOrderPermitted = false; }
                        }

                        bool isMilitaryPointRedeemPermitted = await _iExternalApiService.IsMilitaryPointRedeemPermittedAsync(user, pr, canUseMilitaryPointMemberList);

                        PosPreOrderPermittedDetail permittedDetail = new PosPreOrderPermittedDetail();
                        permittedDetail.OrderDetailNo = detail.OrderDetailNo;
                        permittedDetail.ProductBarCode = detail.ProductBarCode;
                        permittedDetail.ProductName = detail.ProductName;
                        permittedDetail.SaleQuantity = detail.SaleQuantity;
                        permittedDetail.IsProdPermitted = isProdPermitted;
                        bool isRankProduct = true;
                        if (pr.IsRankProduct == null || pr.IsRankProduct == false)
                        {
                            isRankProduct = false;
                        }
                        permittedDetail.IsRankProduct = isRankProduct;
                        int YearlyMilitaryPointsPermissionQuantity = 0;
                        int? militaryLimit = _militaryProductRepository.Query().Where(x => pr.SN == x.SN).FirstOrDefault()?.MilitaryPointsYealyQuantity;
                        if (militaryLimit != null)
                        {
                            YearlyMilitaryPointsPermissionQuantity = (int)militaryLimit;
                        }
                        if (!string.IsNullOrEmpty(pr.SN) && isMilitaryPointRedeemPermitted)
                        {
                            if (!purchaseNum.ContainsKey(pr.SN))
                            {
                                purchaseNum.Add(pr.SN, orderProductQuantity[pr.Id]);
                            }
                        }
                        if (!isMilitaryPointRedeemPermitted)
                        {
                            nonPermittedReasonList.Add("會員未滿足公費點數折抵條件，會員必須為現役軍人且會員性別需與商品適用性別一致。");
                            YearlyMilitaryPointsPermissionQuantity = 0;
                        }
                        permittedDetail.NonPermittedReason = string.Join("", nonPermittedReasonList);
                        permittedDetail.YearlyMilitaryPointsPermissionQuantity = YearlyMilitaryPointsPermissionQuantity;
                        if (permittedDetail.YearlyMilitaryPointsPermissionQuantity == 0)
                        {
                            permittedDetail.YearlyMilitaryPointsPurchasedQuantity = 0;
                            permittedDetail.YearlyMilitaryPointsAvailableQuantity = 0;
                        }
                        else
                        {
                            permittedDetail.YearlyMilitaryPointsPurchasedQuantity = purchaseNum[pr.SN];
                            if (permittedDetail.YearlyMilitaryPointsPermissionQuantity <= purchaseNum[pr.SN])
                            {
                                permittedDetail.YearlyMilitaryPointsPurchasedQuantity = permittedDetail.YearlyMilitaryPointsPermissionQuantity;
                                permittedDetail.YearlyMilitaryPointsAvailableQuantity = 0;
                            }
                            else if (permittedDetail.YearlyMilitaryPointsPermissionQuantity > purchaseNum[pr.SN])
                            {
                                permittedDetail.YearlyMilitaryPointsAvailableQuantity = permittedDetail.YearlyMilitaryPointsPermissionQuantity - purchaseNum[pr.SN];
                            }
                            if (!isMilitaryPointRedeemPermitted)
                            {
                                permittedDetail.YearlyMilitaryPointsAvailableQuantity = 0;
                            }
                        }

                        if (!string.IsNullOrEmpty(pr.SN) && isMilitaryPointRedeemPermitted)
                        {
                            purchaseNum[pr.SN] += detail.SaleQuantity;
                        }
                        permittedDetailList.Add(permittedDetail);
                    }
                    _logger.LogInformation($"{execDesc}確認點, Flag2 permittedDetailList:{JsonConvert.SerializeObject(permittedDetailList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    PosSaleOrderPermissionResponse result = new PosSaleOrderPermissionResponse();
                    result.ResponseCode = 200;
                    result.PosPreOrderNo = form.PosPreOrderNo;
                    result.MemberMobile = EncryptionTool.EncryptWithPlatformAuth(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, user.PhoneNumber);
                    result.IsOrderPermitted = isOrderPermitted;
                    if (isOrderPermitted)
                    {
                        SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals("QRCodeEffectiveMinute")).FirstOrDefaultAsync();
                        int QRCodeEffectiveMinute = Int32.Parse(systemValue.Value);
                        Guid guid = Guid.NewGuid();
                        PosOrderPermission posOrderPermission = new PosOrderPermission();
                        posOrderPermission.PosPreOrderNo = form.PosPreOrderNo;
                        posOrderPermission.PermissionCode = guid.ToString();
                        posOrderPermission.ExpirationTime = DateTime.Now.AddMinutes(QRCodeEffectiveMinute);
                        posOrderPermission.IsAvailable = true;
                        posOrderPermission.CreatedOn = DateTime.Now;
                        _posOrderPermissionRepository.Add(posOrderPermission);
                        await _posOrderPermissionRepository.SaveChangesAsync();

                        result.PermissionCode = posOrderPermission.PermissionCode;
                        result.PermissionExpirationTime = posOrderPermission.ExpirationTime.ToString("yyyy-MM-dd HH:mm:ss"); ;
                    }
                    else
                    {
                        result.PermissionCode = string.Empty;
                        result.PermissionExpirationTime = null;
                    }
                    result.PosPreOrderPermittedDetailList = permittedDetailList;

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "200";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    _logger.LogInformation($"{execDesc}結束, result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    return Json(result);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[POS銷售訂單]允售查詢發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "[POS銷售訂單]允售查詢發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// [EC平台銷售訂單]成立
        /// API-16
        /// 非外部使用，不需要授權碼認證
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-sale-order")]
        public async Task<IActionResult> EcSaleOrder([FromBody] EcSaleOrderViewModel form)
        {
            string execDesc = "API-16-[EC平台銷售訂單]成立";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string reqheader = "";
                string resheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 16;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();

                var order = await _orderRepository.Query().Where(x => x.OrderNo.Equals(form.OrderNo)).FirstOrDefaultAsync();
                if (order == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }

                if (order.OrderStatus != 101 || order.OrderSource != 1 || order.TransactionType != 1)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg + "必須為訂單成立-待付款的[EC平台銷售訂單]，才允許傳送給ERP。";
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }

                EcSaleOrderRequest req = _iExternalApiService.EcSaleOrder(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, order);

                GetExtenalAPI16 api16 = _ecSaleOrderService.GetAPI16(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }

                if (api16.Output == null)
                {
                    EcSaleOrderResponse noRes = new EcSaleOrderResponse();
                    noRes.ResponseCode = 996;
                    noRes.EcOrderNo = order.OrderNo;

                    apiLog.ResponseStatusCode = "996";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(noRes, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = "未收到回應。";
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(noRes);
                }

                apiLog.ResponseHeader = resheader;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 2;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(api16.Output);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台銷售訂單]成立發生錯誤");
                apiLog.ResponseStatusCode = "";
                apiLog.ResponseBody = "";
                apiLog.ResponseSystem = 2;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                apiLog.ResponseHeader = "";
                apiLog.ErrorMessages = "[EC平台銷售訂單]成立發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得[EC平台銷售訂單]成立資料
        /// API-17
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("check-ec-sale-order")]
        public async Task<IActionResult> CheckEcSaleOrder([FromBody] CheckEcSaleOrderViewModel form)
        {
            string execDesc = "API-17-取得[EC平台銷售訂單]成立資料";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 17;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();
                var sum = new Dictionary<long, int>();
                var payment = new Dictionary<long, decimal>();
                var militaryPoints = new Dictionary<long, decimal>();
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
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

                if (form.EcOrderTimeStart.AddDays(1) < form.EcOrderTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-時間區間超過1天";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 704);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "704";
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
                if (form.EcOrderTimeStart > form.EcOrderTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 703);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "703";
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
                List<CheckEcSaleOrderDetail> ecOrderList = _iExternalApiService.CheckEcSaleOrder(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form.EcOrderTimeStart, form.EcOrderTimeEnd);

                CheckEcSaleOrderResponse result = new CheckEcSaleOrderResponse();
                result.ResponseCode = 200;
                result.EcOrderDataCount = ecOrderList.Count;
                result.EcOrderList = ecOrderList;

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得[EC平台銷售訂單]成立資料發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "訂單退貨發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }
        /// <summary>
        /// [EC平台銷售訂單]取消
        /// API-18
        /// 非外部使用，不需要授權碼認證
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-sale-order-cancel")]
        public async Task<IActionResult> EcSaleOrderCancel([FromBody] EcSaleOrderCancelViewModel form)
        {
            string execDesc = "API-18-[EC平台銷售訂單]取消";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 18;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();

                //if (string.IsNullOrEmpty(form.OrderNo) || string.IsNullOrEmpty(form.Token))
                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    _logger.LogError($"{execDesc}未輸入正確參數");
                    return Json(res);
                }

                //bool verifyPosToken = _iExternalApiService.VerifyUserPosToken(form.Token);
                //if (verifyPosToken == false)
                //{
                //    ResponseMsg = "查無此[Token]或此[Token]已過期。";
                //    res.Add("ResponseMsg", ResponseMsg);
                //    res.Add("ResponseCode", 813);
                //    return Json(res);
                //}

                var order = await _orderRepository.Query().Where(x => x.OrderNo.Equals(form.OrderNo)).FirstOrDefaultAsync();
                if (order == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    _logger.LogWarning($"{execDesc}查無此訂單；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    return Json(res);
                }
                else
                {
                    SystemValue systemValue = await _systemValueRepository.Query().Where(x => x.Type.Equals(SimplConstants.FREE_EC_ORDER_CANCEL_TIMES)).FirstOrDefaultAsync();
                    int freeEcOrderCancelMins = Int32.Parse(systemValue.Value);
                    DateTimeOffset endTime = order.CreatedOn.AddDays(freeEcOrderCancelMins);
                    //DateTimeOffset endTime = order.CreatedOn.AddMinutes(freeEcOrderCancelMins);        //改為分鐘
                    DateTimeOffset expireTime = new DateTimeOffset(endTime.Year, endTime.Month, endTime.Day, 23, 59, 59, new TimeSpan(+8, 0, 0));
                    if (expireTime <= DateTimeOffset.Now.ToOffset(new TimeSpan(+8, 0, 0)))
                    {
                        ResponseMsg = "已超過可以取消訂單的時間。";
                        res.Add("ResponseMsg", ResponseMsg);

                        //apiLog.ResponseStatusCode = "994";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 2;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = "";
                        apiLog.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        _logger.LogWarning($"{execDesc}已超過可以取消訂單的時間；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        return Json(res);
                    }

                    if (!(order.OrderStatus == 110 || order.OrderStatus == 101) || order.OrderSource != 1 || order.TransactionType != 1)
                    {
                        ResponseMsg = "必須為已付款的[EC平台銷售訂單]或是 訂單成立-待付款的[EC平台銷售訂單]，才允許通知ERP取消。";
                        res.Add("ResponseMsg", ResponseMsg);

                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 2;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = "";
                        apiLog.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        //_logger.LogWarning("必須為已付款的[EC平台銷售訂單]或是 訂單成立 - 待付款的[EC平台銷售訂單]，才允許通知ERP取消。");
                        _logger.LogWarning($"{execDesc}必須為已付款的[EC平台銷售訂單]或是 訂單成立 - 待付款的[EC平台銷售訂單]，才允許通知ERP取消。；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        return Json(res);
                    }

                    EcSaleOrderCancelRequest req = new EcSaleOrderCancelRequest();
                    req.EcOrderNo = order.OrderNo;
                    req.OrderCancelReason = form.OrderCancelReason;
                    req.OrderCancelTime = DateTime.Now;

                    GetExtenalAPI18 api18 = _ecSaleOrderCancelService.GetAPI18(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                    order.CancelTime = req.OrderCancelTime;
                    order.CancelReason = form.OrderCancelReason;
                    order.OrderStatus = 100;
                    await _orderRepository.SaveChangesAsync();
                    //_logger.LogInformation("訂單更新");
                    _logger.LogWarning($"{execDesc}call api-18成功;參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }

                    if (api18.Output == null)
                    {
                        EcSaleOrderResponse noRes = new EcSaleOrderResponse();
                        noRes.ResponseCode = 996;
                        noRes.EcOrderNo = order.OrderNo;

                        apiLog.ResponseStatusCode = "996";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 2;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = "";
                        apiLog.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        //_logger.LogWarning("996");
                        _logger.LogWarning($"{execDesc} 996 ;參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        return Json(noRes);
                    }

                    apiLog.ResponseHeader = resheader;
                    apiLog.ResponseStatusCode = "200'";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    //_logger.LogInformation("API18-成功");
                    _logger.LogWarning($"{execDesc} API18-成功 ;參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    return Json(api18.Output);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台銷售訂單]取消發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得[EC平台銷售訂單]取消資料
        /// API-19
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("check-ec-sale-order-cancel")]
        public IActionResult CheckEcSaleOrderCancel([FromBody] CheckEcSaleOrderCancelViewModel form)
        {
            string execDesc = "API-19-取得[EC平台銷售訂單]取消資料";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 19;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();
                var sum = new Dictionary<long, int>();
                var payment = new Dictionary<long, decimal>();
                var militaryPoints = new Dictionary<long, decimal>();
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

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

                List<CheckEcSaleOrderCancelDetail> ecOrderCancelList = _iExternalApiService.CheckEcSaleOrderCancel(form.EcOrderCancelTimeStart, form.EcOrderCancelTimeEnd);
                if (form.EcOrderCancelTimeStart == DateTime.MinValue || form.EcOrderCancelTimeEnd == DateTime.MinValue)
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

                if (form.EcOrderCancelTimeStart.AddDays(1) < form.EcOrderCancelTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-時間區間超過1天";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 704);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "704";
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

                if (form.EcOrderCancelTimeStart > form.EcOrderCancelTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 703);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "703";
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

                CheckEcSaleOrderCancelResponse result = new CheckEcSaleOrderCancelResponse();
                result.ResponseCode = 200;
                result.EcOrderCancelDataCount = ecOrderCancelList.Count;
                result.EcOrderCancelList = ecOrderCancelList;

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得[EC平台銷售訂單]取消資料發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "取得[EC平台銷售訂單]取消資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }


        /// <summary>
        /// [EC平台退貨訂單]成立
        /// API-20
        /// 非外部使用，不需要授權碼認證
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-sale-order-return")]
        public async Task<IActionResult> ecSaleOrderReturn([FromBody] EcOrderReturnViewModel form)
        {
            string execDesc = "API-20-[EC平台退貨訂單]成立";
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
                apiLog.ApiId = 20;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                //判斷參數空值
                if (string.IsNullOrEmpty(form.EcOrderReturnNo))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }

                try
                {
                    GetExtenalReturnOrderAPI20 api20 = await _ecOrderReturnService.TestApi20(form);
                    apiLog.ResponseHeader = resheader;
                    apiLog.ResponseStatusCode = api20.Output == null ? "" : api20.Output.ResponseCode.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return Json(api20.Output);
                }
                catch (Exception ex)
                {
                    if (ex is InvalidCipherTextException || ex is FormatException)
                    {
                        _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                        ResponseMsg = "解密失敗，加密金鑰不正確";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 997);

                        apiLog.ResponseStatusCode = "997";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = "";
                        apiLog.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                    else
                    {
                        _logger.LogError(ex, "錯誤訊息");
                        ResponseMsg = "系統錯誤-資料庫無回應";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 993);

                        apiLog.ResponseStatusCode = "993";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = "";
                        apiLog.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台銷售訂單]成立發生錯誤");

                apiLog.ResponseStatusCode = "";
                apiLog.ResponseBody = "";
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                apiLog.ResponseHeader = "";
                apiLog.ErrorMessages = "[EC平台銷售訂單]成立發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得[EC平台退貨訂單]資料
        /// API-21
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("check-ec-sale-order-return")]
        public IActionResult GetEcReturnOrder([FromBody] CheckEcOrderReturnViewModel form)
        {
            string execDesc = "API-21-取得[EC平台退貨訂單]資料";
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
                apiLog.ApiId = 21;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                // 驗證BearerToken方式調整，接收回傳物件
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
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

                if (form.EcOrderReturnTimeStart == DateTime.MinValue || form.EcOrderReturnTimeEnd == DateTime.MinValue)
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
                if (form.EcOrderReturnTimeStart > form.EcOrderReturnTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 703);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "703";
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
                TimeSpan timeSpan = form.EcOrderReturnTimeEnd - form.EcOrderReturnTimeStart;
                if (timeSpan.TotalHours > 24)
                {
                    ResponseMsg = "查詢條件錯誤-時間區間超過1天";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 704);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "704";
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

                try
                {
                    List<EcOrderList> detailList = _iExternalApiService.GetEcReturnOrder(form.EcOrderReturnTimeStart, form.EcOrderReturnTimeEnd);

                    if (detailList.Count > 0)
                    {
                        res.Add("ResponseCode", 200);
                        res.Add("EcOrderDataCount", detailList.Count);
                        res.Add("EcOrderList", detailList);
                        _logger.LogInformation($"{ResponseMsg}", new { form });

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "200";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                    else
                    {
                        ResponseMsg = "查無當日退貨訂單";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 705);
                        _logger.LogInformation($"{ResponseMsg}", new { form });

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "705";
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
                }
                catch (Exception ex)
                {
                    if (ex is InvalidCipherTextException || ex is FormatException)
                    {
                        _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                        ResponseMsg = "解密失敗，加密金鑰不正確";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 997);

                        apiLog.ResponseStatusCode = "997";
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
                        _logger.LogError(ex, "錯誤訊息");
                        ResponseMsg = "系統錯誤-資料庫無回應";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 993);

                        apiLog.ResponseStatusCode = "993";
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
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得[EC平台退貨訂單]資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢[量身銷售訂單]預約資訊(含量身結果)
        /// API-27
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-reservation-measurements-order")]
        public async Task<IActionResult> GetReservationMeasurementsOrder([FromBody] GetReservationMeasurementsOrderViewModel form)
        {
            string execDesc = "API-27- 查詢[量身銷售訂單]預約資訊(含量身結果)";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 27;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();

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

                if (string.IsNullOrEmpty(form.MeasurementsStoreNo) || form.ReservationDateStart == DateTime.MinValue || form.ReservationDateEnd == DateTime.MinValue)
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
                if (form.ReservationDateStart > form.ReservationDateEnd)
                {
                    ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 703);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "703";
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
                TimeSpan timeSpan = form.ReservationDateEnd - form.ReservationDateStart;
                if (timeSpan.TotalDays > 60)
                {
                    ResponseMsg = "查詢條件錯誤-時間區間超過60天";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 704);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "704";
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

                try
                {
                    //call service 
                    GetReservationMeasurementsOrder API27 = _measurementsOrderService.API27(form);
                    res.Add("ResponseCode", 200);
                    res.Add("MeasurementsStoreNo", API27.MeasurementsStoreNo);
                    res.Add("MeasurementsOrderDataCount", API27.MeasurementsOrderDataCount);
                    res.Add("MeasurementOrderList", API27.MeasurementOrderList);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "200";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);

                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢[量身銷售訂單]預約資訊(含量身結果) 資料發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "查詢[量身銷售訂單]預約資訊(含量身結果) 資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// [量身銷售訂單]量身結果回傳
        /// API-28
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("measurements-order-measured-result")]
        public async Task<IActionResult> MeasurementsOrderMeasuredResult([FromBody] GetMeasuredResult form)
        {
            string execDesc = "API-28- [量身銷售訂單]量身結果回傳";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            Order? order = null;
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 28;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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

                //判斷參數空值
                if (form == null || string.IsNullOrEmpty(form.EcOrderNo) || string.IsNullOrEmpty(form.MeasurementsStoreNo) ||
                    form.MeasurementsOrderProductDetailList.Count == 0)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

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
                    order = await _orderRepository.Query().Where(x => x.OrderNo.Equals(form.EcOrderNo)).FirstOrDefaultAsync();
                    if (order == null)
                    {
                        ResponseMsg = "查無[EC平台銷售訂單]編號資料";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 705);
                        _logger.LogWarning($"查無[EC平台銷售訂單]編號資料", new { form });

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "705";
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
                        if (order.IsLocked.HasValue && order.IsLocked.Value)
                        {
                            ResponseMsg = $"訂單編號[{order.OrderNo}]資料更新中，請稍後再試";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 757);
                            _logger.LogWarning($"訂單編號:{order.OrderNo},IsLocked:{order.IsLocked.HasValue}", new { form });

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "757";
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
                            // 將該訂單鎖定
                            _measurementsOrderService.OrderUpdateIsLocked(order, true);
                        }
                    }
                }

                try
                {
                    GetMeasurementsOrderResponse r = await _measurementsOrderService.API28(form, order);

                    if (r.Order != null)
                    {
                        // 將該訂單解鎖
                        _measurementsOrderService.OrderUpdateIsLocked(order, false);
                    }
                    
                    res.Add("ResponseMsg", r.Message);
                    res.Add("ResponseCode", r.Code);
                    _logger.LogWarning($"{r.Message}", new { form });

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = r.Code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = r.Message;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    if(order != null)
                    {
                        _measurementsOrderService.OrderUpdateIsLocked(order, false);
                    }
                    if (ex is InvalidCipherTextException || ex is FormatException)
                    {
                        _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                        ResponseMsg = "解密失敗，加密金鑰不正確";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 997);

                        apiLog.ResponseStatusCode = "997";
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
                        _logger.LogError(ex, "錯誤訊息");
                        ResponseMsg = "系統錯誤-資料庫無回應";
                        Dictionary<string, object> res1 = new Dictionary<string, object>();
                        res1.Add("ResponseMsg", ResponseMsg);
                        res1.Add("ResponseCode", 993);
                        ApiLog apiLog2 = new ApiLog
                        {
                            ApiId = apiLog.ApiId,
                            RequestIp = apiLog.RequestIp,
                            RequestTime = apiLog.RequestTime,
                            RequestMethod = apiLog.RequestMethod,
                            RequestHeader = apiLog.RequestHeader,
                            RequestBody = apiLog.RequestBody,
                        };
                        apiLog2.ResponseBody = JsonConvert.SerializeObject(res1, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog2.ResponseStatusCode = "993";
                        apiLog2.ResponseSystem = 1;
                        apiLog2.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog2.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog2.ResponseHeader = resheader;
                        apiLog2.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog2);
                       
                        return Json(res1);
                    }
                }
            }
            catch (Exception ex)
            {
                if (order != null)
                {
                    _measurementsOrderService.OrderUpdateIsLocked(order, false);
                }
                ApiLog apiLog1 = new ApiLog
                {
                    ApiId = apiLog.ApiId,
                    RequestIp = apiLog.RequestIp,
                    RequestTime = apiLog.RequestTime,
                    RequestMethod = apiLog.RequestMethod,
                    RequestHeader = apiLog.RequestHeader,
                    RequestBody = apiLog.RequestBody
                };
                _logger.LogError(ex, "[量身銷售訂單]量身結果回傳 發生錯誤");
                apiLog1.ResponseSystem = 1;
                apiLog1.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog1.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog1.ResponseHeader = resheader;
                apiLog1.ErrorMessages = "[量身銷售訂單]量身結果回傳 發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog1);
                return BadRequest();
            }
        }

        /// <summary>
        /// [EC平台換貨訂單]成立
        /// API-22
        /// 非外部使用，不需要授權碼認證
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-sale-order-exchange")]
        public async Task<IActionResult> ecOrderExchange([FromBody] EcOrderExchangeView form)
        {
            string execDesc = "API-22- [EC平台換貨訂單]成立";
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
                apiLog.ApiId = 22;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                //判斷參數空值
                if (string.IsNullOrEmpty(form.EcOrderExchangeNo))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }

                try
                {
                    GetExtenalOrderExchangeAPI22 api22 = await _ecOrderExchangeService.TestApi22(form);

                    apiLog.ResponseHeader = resheader;
                    apiLog.ResponseStatusCode = api22.Output == null ? "" : api22.Output.ResponseCode.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(api22.Output);
                }
                catch (Exception ex)
                {
                    if (ex is InvalidCipherTextException || ex is FormatException)
                    {
                        _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                        ResponseMsg = "解密失敗，加密金鑰不正確";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 997);

                        apiLog.ResponseStatusCode = "997";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = resheader;
                        apiLog.ErrorMessages = "未收到回應。";
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                    else
                    {
                        _logger.LogError(ex, "錯誤訊息");
                        ResponseMsg = "系統錯誤-資料庫無回應";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 993);

                        apiLog.ResponseStatusCode = "993";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = resheader;
                        apiLog.ErrorMessages = "未收到回應。";
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台銷售訂單]成立發生錯誤");

                apiLog.ResponseStatusCode = "";
                apiLog.ResponseBody = "";
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                apiLog.ResponseHeader = "";
                apiLog.ErrorMessages = "[EC平台銷售訂單]成立發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得[EC平台換貨訂單]成立資料
        /// API-23
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("check-ec-sale-order-exchange")]
        public IActionResult GetEcExchangeOrder([FromBody] CheckEcOrderExchangeViewModel form)
        {
            string execDesc = "API-23-取得[EC平台換貨訂單]成立資料";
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
                apiLog.ApiId = 23;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                // 驗證BearerToken方式調整，接收回傳物件
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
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

                if (form.EcOrderExchangeTimeStart == DateTime.MinValue || form.EcOrderExchangeTimeEnd == DateTime.MinValue)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning(ResponseMsg);
                    return Json(res);
                }
                if (form.EcOrderExchangeTimeStart > form.EcOrderExchangeTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 703);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "703";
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
                TimeSpan timeSpan = form.EcOrderExchangeTimeEnd - form.EcOrderExchangeTimeStart;
                if (timeSpan.TotalHours > 24)
                {
                    ResponseMsg = "查詢條件錯誤-時間區間超過1天";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 704);
                    _logger.LogWarning(ResponseMsg);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "704";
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

                try
                {
                    List<EcOrderExchangeItem> detailList = _iExternalApiService.GetEcExchangeOrder(form.EcOrderExchangeTimeStart, form.EcOrderExchangeTimeEnd);

                    if (detailList.Count > 0)
                    {
                        res.Add("ResponseCode", 200);
                        res.Add("EcOrderExchangeDataCount", detailList.Count);
                        res.Add("EcOrderExchangeList", detailList);
                        _logger.LogInformation($"{ResponseMsg}", new { form });

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "200";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                    else
                    {
                        ResponseMsg = "查無當日換貨訂單";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 705);
                        _logger.LogWarning($"{ResponseMsg}", new { form });

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "705";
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
                }
                catch (Exception ex)
                {
                    if (ex is InvalidCipherTextException || ex is FormatException)
                    {
                        _logger.LogError(ex, "取得個人資料發生錯誤，加密內容解密失敗");
                        ResponseMsg = "解密失敗，加密金鑰不正確";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 997);

                        apiLog.ResponseStatusCode = "997";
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
                        _logger.LogError(ex, "錯誤訊息");
                        ResponseMsg = "系統錯誤-資料庫無回應";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 993);

                        apiLog.ResponseStatusCode = "993";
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
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得[EC平台換貨訂單]資料發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 確認[EC平台銷售訂單]是否允許出貨
        /// API-26
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("check-ec-sale-order-shipment-approval")]
        public async Task<IActionResult> CheckEcSaleOrderShipmentApproval([FromBody] CheckEcSaleOrderShipmentApprovalViewModel form)
        {
            string execDesc = "API-26-確認[EC平台銷售訂單]是否允許出貨";
            _logger.LogInformation($"{execDesc}開始, form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 26;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string CancelTime = "";
                string CancelReason = "";

                var res = new Dictionary<string, object>();
                var sum = new Dictionary<long, int>();
                var payment = new Dictionary<long, decimal>();
                var militaryPoints = new Dictionary<long, decimal>();
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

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

                if (System.String.IsNullOrEmpty(form.EcOrderNo) == true)
                {
                    res.Add("ResponseMsg", "欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)");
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
                    apiLog.ErrorMessages = "欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)";
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                //if (form.EcOrderTimeStart > form.EcOrderTimeEnd || form.EcOrderTimeStart.AddDays(1) < form.EcOrderTimeEnd)
                //{
                //    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                //    res.Add("ResponseMsg", ResponseMsg);
                //    res.Add("ResponseCode", 994);
                //    return Json(res);
                //}

                List<CheckEcSaleOrderDetail> ecOrderList = new List<CheckEcSaleOrderDetail>();
                var orderList = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).ToListAsync();

                if (orderList.Count == 0)
                {
                    res.Add("ResponseMsg", "查無[EC平台銷售訂單]編號資料");
                    res.Add("ResponseCode", 705);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "705";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = "查無[EC平台銷售訂單]編號資料";
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                foreach (Order order in orderList)
                {

                    if (order.OrderStatus == 110)
                    {

                        res.Add("ResponseMsg", "[EC平台銷售訂單]允許出貨");
                        res.Add("ResponseCode", 200);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "200";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                    if (order.OrderStatus == 100)
                    {

                        res.Add("ResponseMsg", "[EC平台銷售訂單]取消資訊");
                        res.Add("ResponseCode", 706);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "706";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        apiLog.ErrorMessages = "[EC平台銷售訂單]取消資訊";
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                    if (order.OrderStatus != 100 && order.OrderStatus != 110)
                    {

                        res.Add("ResponseMsg", "訂單狀態非待出貨 或 取消");
                        res.Add("ResponseCode", 707);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "707";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        apiLog.ErrorMessages = "訂單狀態非待出貨 或 取消";
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }



                    var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();

                    foreach (OrderProductDetail detail in detailList)
                    {
                        if (sum.ContainsKey(detail.ProductId) == false)
                        {
                            sum.Add(detail.ProductId, detail.SaleQuantity);
                            payment.Add(detail.ProductId, detail.DetailTotalPayment);
                            militaryPoints.Add(detail.ProductId, detail.DetailTotalMilitaryPoints);
                        }
                        else
                        {
                            sum[detail.ProductId] = sum[detail.ProductId] + detail.SaleQuantity;
                            payment[detail.ProductId] = payment[detail.ProductId] + detail.DetailTotalPayment;
                            militaryPoints[detail.ProductId] = militaryPoints[detail.ProductId] + detail.DetailTotalMilitaryPoints;
                        }
                    }

                    List<EcSaleOrderProductDetail> list = new List<EcSaleOrderProductDetail>();
                    var check = new Dictionary<long, int>();
                    foreach (OrderProductDetail detail in detailList)
                    {
                        if (check.ContainsKey(detail.ProductId) == false)
                        {
                            check.Add(detail.ProductId, sum[detail.ProductId]);
                            EcSaleOrderProductDetail productDetail = new EcSaleOrderProductDetail();
                            productDetail.OrderDetailNo = detail.DetailSortNo;
                            productDetail.ProductBarCode = detail.ProductBarCode;
                            productDetail.ProductName = detail.ProductName;
                            productDetail.SalePrice = detail.SalePrice;
                            productDetail.SaleQuantity = sum[detail.ProductId];
                            productDetail.DetailTotalPrice = detail.SalePrice * sum[detail.ProductId];
                            productDetail.DetailTotalPayment = payment[detail.ProductId];
                            productDetail.DetailTotalMilitaryPoints = militaryPoints[detail.ProductId];
                            //productDetail.MeasurementsNote = detail.MeasurementsNote;

                            list.Add(productDetail);
                        }
                    }

                    CancelTime = order.CancelTime.ToString();
                    CancelReason = order.CancelReason;
                }
                CheckEcSaleOrderShipmentApprovalResponse result = new CheckEcSaleOrderShipmentApprovalResponse();
                result.ResponseCode = 706;
                result.EcOrderNo = form.EcOrderNo;
                result.OrderCancelTime = CancelTime;
                result.OrderCancelReason = CancelReason;

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "706";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return Json(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得[EC平台銷售訂單]成立資料發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "取得[EC平台銷售訂單]成立資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }

        }

        /// <summary>
        /// [EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更
        /// API-24
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-order-logistics-status-change")]
        public async Task<IActionResult> EcOrderLogisticsStatusChange([FromBody] EcOrderLogisticsStatusChange form)
        {
            string execDesc = "API-24-[EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更";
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
                apiLog.ApiId = 24;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                #region 驗證BearerToken方式調整，接收回傳物件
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
                #endregion

                int requestSystem = _iExternalApiService.CheckVerifyFrom(verifyResult);

                #region 判斷參數空值
                if (string.IsNullOrEmpty(form.EcOrderNo) || form.LogisticsStatusChangeTime == DateTime.MinValue)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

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
                #endregion

                #region 檢查訂單明細List
                if (form.DeliveryProductDetailList == null || form.DeliveryProductDetailList.Count == 0)
                {
                    ResponseMsg = "訂單明細為必填欄位，請傳送本次物流商品資訊。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 715);
                    _logger.LogWarning($"{ResponseMsg}", new { form });

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "715";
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
                #endregion

                List<DeliveryProductDetail> deliveryProductList = form.DeliveryProductDetailList;

                #region 檢查barcode是否重複傳入
                var checkBarcode = deliveryProductList.GroupBy(x => x.ProductBarCode).Where(x => x.Count() > 1).Select(g => new { g.Key }).ToList();
                if (checkBarcode.Count > 0)
                {
                    string barcode = "";
                    foreach (var type in checkBarcode)
                    {
                        barcode += $"[{type.Key}]";
                    }
                    int code = 747;
                    string errMsg = $"ProductBarCode{barcode}不允許重複傳入";
                    res.Add("ResponseMsg", errMsg);
                    res.Add("ResponseCode", code);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "747";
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
                #endregion

                #region 檢查訂單明細商品編號、商品名稱
                foreach (var detail in deliveryProductList)
                {
                    if (string.IsNullOrEmpty(detail.ProductBarCode) || string.IsNullOrEmpty(detail.ProductName))
                    {
                        ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 994);
                        _logger.LogWarning($"{ResponseMsg}", new { form });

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
                }
                #endregion



                string ecOrderNo = form.EcOrderNo; // 訂單編號
                int logisticsStatusCode = form.LogisticsStatusCode; // 物流狀態碼
                Dictionary<string, int> receivedProductBarCodeDict = deliveryProductList.GroupBy(x => x.ProductBarCode).ToDictionary(x => x.Key, x => x.Sum(o => o.DeliveryQuantity));
                try
                {
                    LogisticsStatus statusChange;
                    if (logisticsStatusCode == (int)OrderStatusSale.UpdateOrderStatus192To190)
                    {
                        #region 物流狀態為192190
                        if (!_iExternalApiService.IsReceivedProductConsistentWithOrder(ecOrderNo, receivedProductBarCodeDict))
                        {
                            ResponseMsg = "退貨單為未取貨退貨，商品必須全數回倉庫。";
                            res.Add("ResponseCode", 740);
                            res.Add("ResponseMsg", ResponseMsg);
                            _logger.LogWarning($"{ResponseMsg}", new { form });

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "740";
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

                        if (!await _iExternalApiService.UpdateSaleOrderOrderStatus192To190(ecOrderNo, form.LogisticsStatusChangeTime, form.LogisticsTrackingNumber, form.PartDeliveryReason))
                        {
                            ResponseMsg = "退貨單非未取貨退貨(原訂單狀態不是192)。";
                            res.Add("ResponseCode", 739);
                            res.Add("ResponseMsg", ResponseMsg);
                            _logger.LogWarning($"{ResponseMsg}", new { form });

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "739";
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

                        statusChange = new LogisticsStatus()
                        {
                            Code = 200,
                            Message = "[生活ERP]回傳資料成功取得"
                        };
                        #endregion
                    }
                    else
                    {
                        // 物流狀態230，要看原銷貨單狀態
                        if (logisticsStatusCode == (int)OrderStatusReturn.ReturnedWarehouse)
                        {
                            //取得原銷貨單
                            Order order = _orderRepository.Query()
                                .Join(_orderRepository.Query(), rtn => rtn.OriginalEcOrderNo, ori => ori.OrderNo, (r, o) => new { r, o })
                                .Where(x => x.r.OrderNo == ecOrderNo)
                                .Select(x => x.o)
                                .FirstOrDefault();

                            #region 原銷貨單狀態為192必須是商品全退(註解)
                            //if (order != null && order.OrderStatus == (int)OrderStatusSale.NoPickUpCanceled)
                            //{
                            //    if (!_iExternalApiService.IsReceivedProductConsistentWithOrder(order.OrderNo, receivedProductBarCodeDict))
                            //    {
                            //        ResponseMsg = $"退貨單為未取貨退貨，商品必須全數回倉庫，若客戶已取貨，請更新原訂單[{order.OrderNo}]狀態至已取貨({OrderStatusSale.Complete})。";
                            //        res.Add("ResponseMsg", ResponseMsg);
                            //        res.Add("ResponseCode", 738);
                            //        _logger.LogWarning($"{ResponseMsg}", new { form });

                            //        apiLog.RequestSystem = requestSystem;
                            //        apiLog.ResponseStatusCode = "738";
                            //        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            //        apiLog.ResponseSystem = 1;
                            //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            //        apiLog.ResponseTime = DateTime.Now;
                            //        foreach (var value in Response.Headers)
                            //        {
                            //            resheader = resheader + value.ToString() + "\n";
                            //        }
                            //        apiLog.ResponseHeader = resheader;
                            //        apiLog.ErrorMessages = ResponseMsg;
                            //        _apiLogServiceRepository.SaveApiLog(apiLog);
                            //        return Json(res);
                            //    }
                            //}
                            #endregion

                            if (deliveryProductList.Where(x => x.DeliveryQuantity == 0 || x.DeliveryQuantity < -1).Any())
                            {
                                ResponseMsg = "倉庫有收到商品，數量請傳入收到商品的實際數量 (>=1， <=退貨單內退貨明細該商品的數量)；倉庫未收到商品(客戶不會寄出)，數量請傳入-1。";
                                res.Add("ResponseCode", 729);
                                res.Add("ResponseMsg", ResponseMsg);
                                _logger.LogWarning($"{ResponseMsg}", new { form });

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "729";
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
                        }
                        #region 換貨單狀態轉換
                        if (form.EcOrderNo.Contains(SimplConstants.ORDER_NUMBER_ECEXG))
                        {
                            switch (form.LogisticsStatusCode)
                            {
                                case 115:
                                    form.LogisticsStatusCode = (int)OrderStatusExchange.Picking;
                                    break;
                                case 120:
                                    form.LogisticsStatusCode = (int)OrderStatusExchange.Shipped;
                                    break;
                                case 130:
                                    form.LogisticsStatusCode = (int)OrderStatusExchange.Arrived;
                                    break;
                                case 190:
                                    form.LogisticsStatusCode = (int)OrderStatusExchange.Complete;
                                    break;
                                case 196:
                                    form.LogisticsStatusCode = (int)OrderStatusExchange.ReturnedWarehouse;
                                    break;
                            }
                        }
                        #endregion

                        _logger.LogInformation($"{execDesc} call service；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        statusChange = await _ecOrderLogisticsService.LogisticsStatusChange(form);
                    }

                    ResponseMsg = statusChange.Message;
                    res.Add("ResponseCode", statusChange.Code);
                    res.Add("ResponseMsg", ResponseMsg);

                    _logger.LogInformation($"{execDesc} end；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = statusChange.Code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    if (!(statusChange.Code == 200))
                    {
                        apiLog.ErrorMessages = ResponseMsg;
                    }
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "[EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得[EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更
        /// API-25
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        //[HttpPost("check-ec-order-logistics-status-change")]
        //public async Task<IActionResult> CheckEcOrderLogisticsStatusChange([FromBody] CheckEcOrderLogisticsStatusChange form)
        //{
        //    ApiLog apiLog = new ApiLog();
        //    string ResponseMsg = "";
        //    var res = new Dictionary<string, object>();
        //    try
        //    {
        //        string resheader = "";
        //        string reqheader = "";

        //        foreach (var value in Request.Headers)
        //        {
        //            reqheader = reqheader + value.ToString() + "\n";
        //        }
        //        apiLog.ApiId = 25;
        //        apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
        //        apiLog.RequestTime = DateTime.Now;
        //        apiLog.RequestMethod = "Post";
        //        apiLog.RequestHeader = reqheader;
        //        apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //        apiLog.RequestSystem = 1;

        //        JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
        //        if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
        //        {
        //            int code = verifyResult.resultCode == -5 ? 992 : 991;
        //            string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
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

        //        //判斷參數空值
        //        if (form.LogisticsStatusChangeTimeStart == DateTime.MinValue || form.LogisticsStatusChangeTimeEnd == DateTime.MinValue)
        //        {
        //            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 994);
        //            _logger.LogWarning(ResponseMsg);

        //            apiLog.ResponseStatusCode = "994";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 1;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }
        //        if (form.LogisticsStatusChangeTimeStart > form.LogisticsStatusChangeTimeEnd)
        //        {
        //            ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 703);
        //            _logger.LogWarning(ResponseMsg);

        //            apiLog.ResponseStatusCode = "703";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 1;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }
        //        if ((form.LogisticsStatusChangeTimeEnd - form.LogisticsStatusChangeTimeStart).TotalDays > 1)
        //        {
        //            ResponseMsg = "查詢條件錯誤-時間區間超過1天";
        //            res.Add("ResponseMsg", ResponseMsg);
        //            res.Add("ResponseCode", 704);
        //            _logger.LogWarning(ResponseMsg);

        //            apiLog.ResponseStatusCode = "704";
        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        //            apiLog.ResponseSystem = 1;
        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //            apiLog.ResponseTime = DateTime.Now;
        //            apiLog.ResponseHeader = "";
        //            apiLog.ErrorMessages = ResponseMsg;
        //            _apiLogServiceRepository.SaveApiLog(apiLog);
        //            return Json(res);
        //        }

        //        try
        //        {
        //            var API25 = _ecOrderLogisticsService.GetAPI25(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, form);
        //            return Json(API25);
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
        //            apiLog.ResponseSystem = 1;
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
        //        _logger.LogError(ex, "取得[EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更發生錯誤");
        //        apiLog.ResponseStatusCode = "";
        //        apiLog.ResponseBody = "";
        //        apiLog.ResponseSystem = 1;
        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
        //        apiLog.ResponseTime = DateTime.Now;
        //        apiLog.ResponseHeader = "";
        //        apiLog.ErrorMessages = "取得[EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更發生錯誤";
        //        _apiLogServiceRepository.SaveApiLog(apiLog);
        //        return BadRequest();
        //    }
        //}

        /// <summary>
        /// 更新[生活ERP]所有[商品]資料(含[規格選項]對應資料)至[EC平台]
        /// API-03
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("batch-product")]
        public async Task<IActionResult> BatchProduct([FromBody] BatchProductViewModel form)
        {
            string execDesc = "API-03-更新[生活ERP]所有[商品]資料(含[規格選項]對應資料)至[EC平台]";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 3;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                var res = new Dictionary<string, object>();
                int code = 200;
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    code = verifyResult.resultCode == -5 ? 992 : 991;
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

                if (form == null || form.OptionList == null || form.OptionList.Count() == 0 || form.ProductList == null || form.ProductList.Count() == 0)
                {
                    code = 994;
                    string errMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外) ";
                    res.Add("ResponseMsg", errMsg);
                    res.Add("ResponseCode", code);
                    res.Add("ErrorMsg", "未傳送資料或OptionList及ProductList沒有資料。");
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
                    apiLog.ErrorMessages = errMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }


                var result = await _iExternalApiService.BatchProduct(form);
                code = result.ResponseCode;
                res.Add("ResponseCode", code);
                res.Add("ResponseMsg", result.ResponseMsg);
                res.Add("ErrorMsg", result.ErrorMsg);

                apiLog.RequestSystem = requestSystem;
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
                if (code != 200)
                {
                    apiLog.ErrorMessages = result.ResponseMsg;
                }
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新[生活ERP]所有[商品]資料(含[規格選項]對應資料)至[EC平台]發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "更新[生活ERP]所有[商品]資料(含[規格選項]對應資料)至[EC平台]發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }
        /// <summary>
        /// [EC平台銷售訂單]付款
        /// API-44
        /// 非外部使用，不需要授權碼認證
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-sale-order-pay-test-api-44")]
        public async Task<IActionResult> EcSaleOrderPayment([FromBody] EcSaleOrderPaymentViewModel form)
        {
            string execDesc = "API-44-[EC平台銷售訂單]付款";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 44;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.RequestSystem = 1;

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();

                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }

                var order = await _orderRepository.Query().Where(x => x.OrderNo.Equals(form.OrderNo)).FirstOrDefaultAsync();
                if (order == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);

                    apiLog.ResponseStatusCode = "994";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    apiLog.ResponseHeader = "";
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                else
                {
                    if (order.OrderStatus != 110 || order.OrderSource != 1 || order.TransactionType != 1)
                    {
                        ResponseMsg = "必須為已付款的[EC平台銷售訂單]，才允許通知ERP理貨。";
                        res.Add("ResponseMsg", ResponseMsg);

                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = "";
                        apiLog.ErrorMessages = ResponseMsg;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }

                    EcSaleOrderPaymentRequest req = new EcSaleOrderPaymentRequest();
                    req.EcOrderNo = order.OrderNo;
                    req.OrderPaymentTime = DateTime.Now;
                    req.MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime;
                    req.MeasurementsData = order.MeasurementsData;

                    GetExtenalAPI44 api44 = _ecSaleOrderPaymentService.GetAPI44(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                    order.PaymentTime = req.OrderPaymentTime;
                    order.MeasurementsDataConfirmTime = req.MeasurementsDataConfirmTime;
                    order.MeasurementsData = req.MeasurementsData;

                    //OrderStatus = 110 已付款-理貨中
                    order.OrderStatus = 110;
                    await _orderRepository.SaveChangesAsync();

                    if (api44.Output == null)
                    {
                        EcSaleOrderResponse noRes = new EcSaleOrderResponse();
                        noRes.ResponseCode = 996;
                        noRes.EcOrderNo = order.OrderNo;

                        apiLog.ResponseStatusCode = "996";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        apiLog.ResponseHeader = "";
                        apiLog.ErrorMessages = "未收到回應。";
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(noRes);
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ResponseStatusCode = api44.Output.ResponseCode.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 2;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    if (api44.Output.ResponseCode != 200)
                    {
                        if (api44.Output.ResponseCode == 702)
                        {
                            ResponseMsg = "資料重複傳送-相同[EC平台銷售訂單]付款資訊重複傳送";
                        }
                        if (api44.Output.ResponseCode == 991)
                        {
                            ResponseMsg = "系統錯誤-授權碼認證失敗";
                        }
                        if (api44.Output.ResponseCode == 992)
                        {
                            ResponseMsg = "系統錯誤-非合法來源IP";
                        }
                        if (api44.Output.ResponseCode == 994)
                        {
                            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外";
                        }
                        apiLog.ErrorMessages = ResponseMsg;
                    }

                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(api44.Output);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台銷售訂單]取消發生錯誤");

                apiLog.ResponseStatusCode = "";
                apiLog.ResponseBody = "";
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                apiLog.ResponseHeader = "";
                apiLog.ErrorMessages = "[EC平台銷售訂單]取消發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得[EC平台銷售訂單]付款資料
        /// API-45
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("check-ec-sale-order-pay")]
        public IActionResult CheckEcSaleOrderPayment([FromBody] CheckEcSaleOrderPaymentViewModel form)
        {
            string execDesc = "API-45-取得[EC平台銷售訂單]付款資料";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 45;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();
                var sum = new Dictionary<long, int>();
                var payment = new Dictionary<long, decimal>();
                var militaryPoints = new Dictionary<long, decimal>();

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

                List<CheckEcSaleOrderPaymentDetail> ecOrderPaymentList = _iExternalApiService.CheckEcSaleOrderPayment(form.EcOrderPaymentTimeStart, form.EcOrderPaymentTimeEnd);
                if (form.EcOrderPaymentTimeStart == DateTime.MinValue || form.EcOrderPaymentTimeEnd == DateTime.MinValue)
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

                if (form.EcOrderPaymentTimeStart.AddDays(1) < form.EcOrderPaymentTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-時間區間超過1天";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 704);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "704";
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

                if (form.EcOrderPaymentTimeStart > form.EcOrderPaymentTimeEnd)
                {
                    ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 703);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "703";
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

                CheckEcSaleOrderPaymentResponse result = new CheckEcSaleOrderPaymentResponse();
                result.ResponseCode = 200;
                result.EcOrderPaymentDataCount = ecOrderPaymentList.Count;
                result.EcOrderPaymentList = ecOrderPaymentList;

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得[EC平台銷售訂單]付款資料發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "取得[EC平台銷售訂單]付款資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }
        /// <summary>
        /// 訂單查詢
        /// API-46
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("order-query")]
        public async Task<IActionResult> SaleOrderQuery([FromBody] SaleOrderQueryViewModel form)
        {
            string execDesc = "API-46-訂單查詢";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 46;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                string ResponseMsg = "";
                var res = new Dictionary<string, object>();
                var sum = new Dictionary<long, int>();
                var payment = new Dictionary<long, decimal>();
                var militaryPoints = new Dictionary<long, decimal>();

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

                //判斷參數空值
                if (form == null)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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

                //檢查訂單編號
                if (string.IsNullOrEmpty(form.OrderNo))
                {
                    // 檢查發票時間(兩個一組都要有值)
                    if (form.OrderCreateTimeStart.HasValue && form.OrderCreateTimeEnd.HasValue)
                    {
                        if (form.OrderCreateTimeStart > form.OrderCreateTimeEnd)
                        {
                            ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 703);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "703";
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
                    }
                    else if (form.OrderCreateTimeStart.HasValue != form.OrderCreateTimeEnd.HasValue)
                    {
                        ResponseMsg = "查詢條件錯誤-開始日期及結束日期皆須填寫";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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

                    // 檢查付款時間(兩個一組都要有值)
                    if (form.PaymentTimeStart.HasValue && form.PaymentTimeEnd.HasValue)
                    {
                        if (form.PaymentTimeStart > form.PaymentTimeEnd)
                        {
                            ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 703);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "703";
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
                    }
                    else if (form.PaymentTimeStart.HasValue != form.PaymentTimeEnd.HasValue)
                    {
                        ResponseMsg = "查詢條件錯誤-開始日期及結束日期皆須填寫";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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

                    // 檢查發票時間(兩個一組都要有值)
                    if (form.InvoiceTimeTimeStart.HasValue && form.InvoiceTimeTimeEnd.HasValue)
                    {
                        if (form.InvoiceTimeTimeStart > form.InvoiceTimeTimeEnd)
                        {
                            ResponseMsg = "查詢條件錯誤-結束日期早於開始日期";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 703);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "703";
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
                    }
                    else if (form.InvoiceTimeTimeStart.HasValue != form.InvoiceTimeTimeEnd.HasValue)
                    {
                        ResponseMsg = "查詢條件錯誤-開始日期及結束日期皆須填寫";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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

                    // 檢查訂單來源有值非1或2
                    if (form.OrderSource.HasValue && (form.OrderSource.Value <= 0 || form.OrderSource.Value >= 3))
                    {
                        ResponseMsg = "查詢條件錯誤-訂單來源輸入錯誤";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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
                    // 檢查訂單類別
                    var orderType = Enum.GetValues(typeof(OrderType)).Cast<int>().ToList();
                    if (form.OrderType.HasValue && !orderType.Contains(form.OrderType.Value))
                    {
                        ResponseMsg = "查詢條件錯誤-訂單類別輸入錯誤";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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
                    // 檢查訂單交易類別
                    var transactionType = Enum.GetValues(typeof(OrderTransactionType)).Cast<int>().ToList();
                    if (form.TransactionType.HasValue && !transactionType.Contains(form.TransactionType.Value))
                    {
                        ResponseMsg = "查詢條件錯誤-訂單交易類別輸入錯誤";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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

                    if (!form.OrderCreateTimeEnd.HasValue && !form.OrderCreateTimeStart.HasValue && !form.InvoiceTimeTimeStart.HasValue && !form.InvoiceTimeTimeEnd.HasValue && !form.PaymentTimeStart.HasValue && !form.InvoiceTimeTimeEnd.HasValue && !form.OrderType.HasValue && !form.TransactionType.HasValue && !form.OrderSource.HasValue)
                    {
                        ResponseMsg = "查詢條件錯誤-無查詢條件";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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
                }
                else
                {
                    // 其他條件皆須為null
                    if (form.OrderCreateTimeEnd.HasValue || form.OrderCreateTimeStart.HasValue || form.InvoiceTimeTimeStart.HasValue || form.InvoiceTimeTimeEnd.HasValue || form.PaymentTimeStart.HasValue || form.InvoiceTimeTimeEnd.HasValue || form.OrderType.HasValue || form.TransactionType.HasValue || form.OrderSource.HasValue)
                    {
                        ResponseMsg = "查詢條件錯誤-已輸入訂單編號，其他條件皆不可填寫";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 703);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "703";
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
                }

                _logger.LogInformation($"{execDesc}呼叫service；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                List<SaleOrderQueryDetail> OrderList = _iExternalApiService.GetSaleOrderQuery(verifyResult.platformAuth.ApiKey, verifyResult.platformAuth.Secret, form);
                SaleOrderResponse result = new SaleOrderResponse();
                if (OrderList == null || OrderList.Count == 0)
                {
                    ResponseMsg = "查無訂單資料";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 712);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "712";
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
                _logger.LogInformation($"{execDesc}呼叫API-46 成功；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                result.ResponseCode = 200;
                result.OrderDataCount = OrderList.Count();
                result.OrderList = OrderList;

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "訂單查詢發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "訂單查詢發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// get-menu – [生活ERP]取得[EC平台]所有[館別]資料
        /// API-01
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("get-menu")]
        public async Task<IActionResult> GetMenu()
        {
            string execDesc = "API-01-[生活ERP]取得[EC平台]所有[館別]資料";
            _logger.LogInformation($"{execDesc}開始");
            ApiLog apiLog = new ApiLog();
            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 1;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = "";

                var res = new Dictionary<string, object>();

                //確認授權碼 IP位置
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
                {
                    int code = verifyResult.resultCode == -5 ? 992 : 991;
                    string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    res.Add("ResponseMsg", errMsg);
                    res.Add("ResponseCode", code);
                    _logger.LogWarning($"{execDesc}失敗，{errMsg}");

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

                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    _logger.LogWarning($"{execDesc}失敗，{errMsg}");
                //    return Json(res);
                //}

                var CatalogMenuList = await _catalogMenuRepository.Query().Where(x => x.Id > 0).ToListAsync();
                CatalogMenuResponse result = new CatalogMenuResponse();

                result.ResponseCode = 200;
                List<CatalogMenu> CatalogList = new List<CatalogMenu>();
                foreach (var menuItem in CatalogMenuList)
                {
                    CatalogMenu menu = new CatalogMenu();
                    menu.id = menuItem.Id;
                    menu.MenuName = menuItem.MenuName;
                    menu.ParentMenuId = menuItem.ParentMenuId;
                    menu.IsPublished = menuItem.IsPublished;
                    menu.IsAvailable = menuItem.IsAvailable;

                    CatalogList.Add(menu);
                }
                result.MenuList = CatalogList;

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                _logger.LogInformation($"{execDesc}結束");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = $"{execDesc}發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// batch-category – 更新[生活ERP]所有[商品分類]資料至[EC平台]
        /// API-02
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("batch-category")]
        public async Task<IActionResult> BatchCategory([FromBody] BatchCategoryViewModel form)
        {
            ApiLog apiLog = new ApiLog();
            string execDesc = "API-02-更新[生活ERP]所有[商品分類]資料至[EC平台]";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            var res = new Dictionary<string, object>();

            string resheader = "";
            string reqheader = "";
            foreach (var value in Request.Headers)
            {
                reqheader = reqheader + value.ToString() + "\n";
            }
            apiLog.ApiId = 2;
            apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            apiLog.RequestTime = DateTime.Now;
            apiLog.RequestMethod = "Post";
            apiLog.RequestHeader = reqheader;
            apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

            //確認授權碼 IP位置
            JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
            if (verifyResult.resultCode != 0 || verifyResult.platformAuth == null)
            {
                int code = verifyResult.resultCode == -5 ? 992 : 991;
                string errMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                res.Add("ResponseMsg", errMsg);
                res.Add("ResponseCode", code);
                _logger.LogWarning($"{execDesc}失敗，{errMsg}");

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

            if (form.FirstCategoryList == null || form.FirstCategoryList.Count() == 0 || form.SecondCategoryList == null || form.SecondCategoryList.Count() == 0)
            {
                string errMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外) ";
                res.Add("ResponseMsg", errMsg);
                res.Add("ResponseCode", 994);
                _logger.LogWarning($"{execDesc}失敗，{errMsg}");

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
                apiLog.ErrorMessages = errMsg;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }

            bool verifyListPass = true;
            foreach (var fCategory in form.FirstCategoryList)
            {
                if (string.IsNullOrEmpty(fCategory.FirstCategoryNo) || string.IsNullOrEmpty(fCategory.FirstCategoryName))
                {
                    verifyListPass = false;
                    break;
                }
            }

            foreach (var sCategory in form.SecondCategoryList)
            {
                if (string.IsNullOrEmpty(sCategory.FirstCategoryNo) || string.IsNullOrEmpty(sCategory.SecondCategoryName)
                    || string.IsNullOrEmpty(sCategory.SecondCategoryNo) || string.IsNullOrEmpty(sCategory.ErpCode))
                {
                    verifyListPass = false;
                    break;
                }
            }

            if (!verifyListPass)
            {
                string errMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外) ";
                res.Add("ResponseMsg", errMsg);
                res.Add("ResponseCode", 994);
                _logger.LogWarning($"{execDesc}失敗，{errMsg}");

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
                apiLog.ErrorMessages = errMsg;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }

            try
            {
                //新增修改[商品大分類]資料至[EC平台]
                foreach (var fCategory in form.FirstCategoryList)
                {
                    var target = await _categoryRepository.Query().Where(x => x.ErpCategoryNo == fCategory.FirstCategoryNo && x.ParentId == null).FirstOrDefaultAsync();
                    if (target != null)
                    {
                        target.Name = fCategory.FirstCategoryName;
                        target.Slug = fCategory.FirstCategoryName;
                        target.IsMilitary = fCategory.IsMilitary;
                        target.LastUpdatedOn = DateTime.Now;
                        _categoryRepository.SaveChanges();
                    }
                    else
                    {
                        target = new Category()
                        {
                            Name = fCategory.FirstCategoryName,
                            Slug = fCategory.FirstCategoryName,
                            DisplayOrder = 0,
                            IsPublished = true,
                            IncludeInMenu = true,
                            IsDeleted = false,
                            ErpCategoryNo = fCategory.FirstCategoryNo,
                            IsMilitary = fCategory.IsMilitary,
                            CreatedOn = DateTime.Now,
                            LastUpdatedOn = DateTime.Now
                        };
                        _categoryRepository.Add(target);
                        _categoryRepository.SaveChanges();
                    }
                }

                //新增修改[商品中分類]資料至[EC平台]
                foreach (var sCategory in form.SecondCategoryList)
                {
                    var fCategory = await _categoryRepository.Query().Where(x => x.ErpCategoryNo == sCategory.FirstCategoryNo && x.ParentId == null).FirstOrDefaultAsync();
                    var target = await _categoryRepository.Query().Where(x => x.ErpCategoryNo == sCategory.SecondCategoryNo && x.ParentErpCategoryNo == sCategory.FirstCategoryNo).FirstOrDefaultAsync();
                    if (target != null)
                    {
                        target.Name = sCategory.SecondCategoryName;
                        target.Slug = sCategory.SecondCategoryName;
                        target.ErpCode = sCategory.ErpCode;
                        target.ParentErpCategoryNo = sCategory.FirstCategoryNo;
                        target.ParentId = fCategory == null ? null : fCategory.Id;
                        target.LastUpdatedOn = DateTime.Now;
                        _categoryRepository.SaveChanges();
                    }
                    else
                    {
                        target = new Category()
                        {
                            Name = sCategory.SecondCategoryName,
                            Slug = sCategory.SecondCategoryName,
                            DisplayOrder = 0,
                            IsPublished = true,
                            IncludeInMenu = true,
                            IsDeleted = false,
                            ErpCategoryNo = sCategory.SecondCategoryNo,
                            ParentErpCategoryNo = sCategory.FirstCategoryNo,
                            IsMilitary = false,
                            ErpCode = sCategory.ErpCode,
                            ParentId = fCategory == null ? null : fCategory.Id,
                            CreatedOn = DateTime.Now,
                            LastUpdatedOn = DateTime.Now
                        };
                        _categoryRepository.Add(target);
                        _categoryRepository.SaveChanges();
                    }
                }

                res.Add("ResponseCode", 200);

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return Json(res);
            }
            catch (Exception ex)
            {
                string errMsg = "系統錯誤-資料庫無回應";
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                res.Add("ResponseMsg", errMsg);
                res.Add("ResponseCode", 993);
                _logger.LogWarning($"{execDesc}失敗，{errMsg}");

                apiLog.ResponseStatusCode = "993";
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
        }

        ////////////////////////////////////////////
        /// <summary>
        /// batch-menu-mapping – 更新[生活ERP]所有[館別]設定資料至[EC平台]
        /// API-04
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("batch-menu-mapping")]
        public async Task<IActionResult> batchmenumapping([FromBody] BatchmenumappingViewModel form)
        {
            ApiLog apiLog = new ApiLog();
            string execDesc = "API-04-更新[生活ERP]所有[館別]設定資料至[EC平台]";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            var res = new Dictionary<string, object>();

            string resheader = "";
            string reqheader = "";
            foreach (var value in Request.Headers)
            {
                reqheader = reqheader + value.ToString() + "\n";
            }
            apiLog.ApiId = 4;
            apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            apiLog.RequestTime = DateTime.Now;
            apiLog.RequestMethod = "Post";
            apiLog.RequestHeader = reqheader;
            apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

            //確認授權碼 IP位置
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

            //驗證傳入參數是否為空
            if (form.MenuList == null || form.MenuList.Count() == 0)
            {
                string errMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外) ";
                res.Add("ResponseMsg", errMsg);
                res.Add("ResponseCode", 994);
                _logger.LogWarning($"{execDesc}失敗，{errMsg}");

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
                apiLog.ErrorMessages = errMsg;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }

            //判斷傳入參數的值是否符合要求
            bool verifyListPass = true;

            //驗證更新館別ID是否都有對應到已存在館別ID
            List<int> tmpMenuId = form.MenuList.Select(item => item.MenuId).Distinct().ToList();
            if (tmpMenuId.Count != 0)
            {
                List<long> reqMuenId = tmpMenuId.ConvertAll(i => long.Parse(i.ToString()));
                int verifyUpdateCount = _catalogMenuRepository.Query().Where(item => reqMuenId.Contains(item.Id)).Count();
                if (verifyUpdateCount != tmpMenuId.Count)
                {
                    verifyListPass = false;
                }
            }
            else
            {
                verifyListPass = false;
            }

            //驗證資料是否空
            foreach (var item in form.MenuList)
            {
                if (string.IsNullOrEmpty(item.MenuType))
                {
                    verifyListPass = false;
                    break;
                }

                if (item.ErpCodeList != null && item.ErpCodeList.Count != 0)
                {
                    foreach (var erpCode in item.ErpCodeList)
                    {
                        if (string.IsNullOrEmpty(erpCode.ErpCode))
                        {
                            verifyListPass = false;
                            break;
                        }
                    }
                }

                if (item.ProductList != null && item.ProductList.Count != 0)
                {
                    foreach (var product in item.ProductList)
                    {
                        if (string.IsNullOrEmpty(product.ProductBarCode))
                        {
                            verifyListPass = false;
                            break;
                        }
                    }
                }
            }

            if (!verifyListPass)
            {
                string errMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外) ";
                res.Add("ResponseMsg", errMsg);
                res.Add("ResponseCode", 994);
                _logger.LogWarning($"{execDesc}失敗，{errMsg}");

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
                apiLog.ErrorMessages = errMsg;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }

            int errCode = 0;
            string errMessage = "";
            //bool menuCheck = true;
            var menuList = _menuRepository.Query().ToList();
            var middleMenuList = menuList.Where(x => x.ParentMenuId != null).Select(x => x.Id).ToList();
            var lowMenuList = menuList.Where(x => x.ParentMenuId != null && middleMenuList.Contains(x.ParentMenuId.Value)).Select(x => x.Id).ToList();
            var productList = _productRepository.Query();
            List<string> mList = new List<string>();
            List<string> pBarcodeList = new List<string>();
            List<string> pMessageList = new List<string>();
            foreach (var item in form.MenuList)
            {
                //判斷館別是否為最下層館別
                _logger.LogInformation("判斷館別是否為最下層館別");
                if (!lowMenuList.Contains(item.MenuId))
                {
                    mList.Add(item.MenuId.ToString());
                }

                ////館別查詢商品主檔，確認是否有商品主館別未對應到
                //_logger.LogInformation("館別查詢商品主檔，確認是否有商品主館別未對應到");
                //var productBarcodeList = productList.Where(x => x.MainMenuId == item.MenuId && x.IsPublished && x.IsVisibleIndividually).Select(x => x.BarCode).ToList();
                //foreach (var p in productBarcodeList)
                //{
                //    if (!item.ProductList.Any(existingProduct => existingProduct.ProductBarCode == p))
                //    {
                //        pBarcodeList.Add(p);
                //    }
                //}

                //判斷是否有傳子商品，有的話擋掉
                _logger.LogInformation("判斷是否有傳子商品");
                List<string> pList = new List<string>();
                foreach (var pBarcode in item.ProductList)
                {
                    _logger.LogInformation($"判斷是否有傳子商品, barcode: {pBarcode.ProductBarCode} ");
                    var p = productList.Where(x => x.BarCode == pBarcode.ProductBarCode).FirstOrDefault();
                    if (p != null)
                    {
                        if (!p.IsVisibleIndividually)
                        {
                            pList.Add(p.BarCode);
                        }
                    }
                    else
                    {
                        errCode = 701;
                        errMessage = $"查無[商品]條碼資料({pBarcode.ProductBarCode})";
                        res.Add("ResponseMsg", errMessage);
                        res.Add("ResponseCode", errCode);
                        _logger.LogWarning($"{execDesc}失敗，{errMessage}");

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "701";
                        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        apiLog.ResponseSystem = 1;
                        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        apiLog.ResponseTime = DateTime.Now;
                        foreach (var value in Response.Headers)
                        {
                            resheader = resheader + value.ToString() + "\n";
                        }
                        apiLog.ResponseHeader = resheader;
                        apiLog.ErrorMessages = errMessage;
                        _apiLogServiceRepository.SaveApiLog(apiLog);
                        return Json(res);
                    }
                }

                if (pList.Count > 0) { pMessageList.Add($"[MenuId({item.MenuId}): {String.Join(",", pList.ToArray())}],"); }
            }

            if (mList.Count > 0)
            {
                errCode = 741;
                errMessage = $"主館別必須為最下層館別，MenuId如下:{String.Join(",", lowMenuList.ToArray())}";
                res.Add("ResponseMsg", errMessage);
                res.Add("ResponseCode", errCode);
                _logger.LogWarning($"{execDesc}失敗，{errMessage}");

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "741";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = errMessage;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }
            //else if (pBarcodeList.Count > 0)
            //{
            //    errCode = 742;
            //    errMessage = $"有已上架之主商品屬於此主館別，但未對應到，主商品Barcode如下:{String.Join(",", pBarcodeList.ToArray())}";
            //    res.Add("ResponseMsg", errMessage);
            //    res.Add("ResponseCode", errCode);
            //    _logger.LogWarning($"{execDesc}失敗，{errMessage}");
            //    return Json(res);
            //}
            else if (pMessageList.Count > 0)
            {
                errCode = 743;
                errMessage = $"館別商品列表只會顯示主商品(含非規格品)，並依照json傳入先後進行排序，子商品並不會顯示及排序，為維持資料正確且方便理解，子商品的Barcode請勿傳入：{String.Join(",", pMessageList.ToArray())}";
                res.Add("ResponseMsg", errMessage);
                res.Add("ResponseCode", errCode);
                _logger.LogWarning($"{execDesc}失敗，{errMessage}");
                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "743";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = errMessage;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }

            try
            {
                //Step1. 查[Catalog_MenuCategoryCombination]中屬於傳入Menu的資料
                List<long> reqMuenId = tmpMenuId.ConvertAll(i => long.Parse(i.ToString()));
                var menuCategoryList = await _menuCategoryCombinationRepository.Query().Where(x => reqMuenId.Contains(x.MenuId)).ToListAsync();
                var menuProductList = await _menuProductCombinationRepository.Query().Where(x => reqMuenId.Contains(x.MenuId)).ToListAsync();

                //Step2. 已傳入資訊的順序，查找ERP或Product資料，找到對應的CategoryID寫入[Catalog_MenuCategoryCombination]
                foreach (var mItem in form.MenuList)
                {
                    //更新catalogMenu的MenuType欄位
                    var catelogMenu = await _catalogMenuRepository.Query().Where(x => x.Id == mItem.MenuId).FirstOrDefaultAsync();
                    if (catelogMenu != null)
                    {
                        catelogMenu.MenuType = mItem.MenuType;
                        _categoryRepository.SaveChanges();
                    }

                    //更新MenuCategoryCombination
                    if (mItem.ErpCodeList != null && mItem.ErpCodeList.Count != 0)
                    {
                        List<MenuCategoryCombination> addList = new List<MenuCategoryCombination>();
                        int sort = 1;
                        foreach (var erpCode in mItem.ErpCodeList)
                        {
                            var category = await _categoryRepository.Query().Where(x => x.ErpCategoryNo == erpCode.ErpCode).FirstOrDefaultAsync();
                            if (category != null)
                            {
                                MenuCategoryCombination MenuCategoryCombinationDetail = new MenuCategoryCombination()
                                {
                                    CategoryId = category.Id,
                                    MenuId = mItem.MenuId,
                                    Sort = sort
                                };
                                addList.Add(MenuCategoryCombinationDetail);
                                sort++;
                            }
                        }

                        if (addList.Count() != 0)
                        {
                            _logger.LogInformation($"新增館別類別關聯,MenuId:{mItem.MenuId}");
                            _menuCategoryCombinationRepository.AddRange(addList);
                            _menuCategoryCombinationRepository.SaveChanges();
                        }
                    }

                    //更新MenuProductCombination
                    if (mItem.ProductList != null && mItem.ProductList.Count != 0)
                    {
                        List<MenuProductCombination> addList = new List<MenuProductCombination>();
                        int sort = 1;
                        foreach (var productBarCode in mItem.ProductList)
                        {
                            var product = await _productRepository.Query().Where(x => x.BarCode == productBarCode.ProductBarCode).FirstOrDefaultAsync();
                            if (product != null)
                            {
                                MenuProductCombination MenuProductCombinationDetail = new MenuProductCombination()
                                {
                                    ProductId = product.Id,
                                    MenuId = mItem.MenuId,
                                    Sort = sort
                                };
                                addList.Add(MenuProductCombinationDetail);
                                sort++;
                            }
                        }

                        if (addList.Count() != 0)
                        {
                            _logger.LogInformation($"新增商品館別關聯,MenuId:{mItem.MenuId}");
                            _menuProductCombinationRepository.AddRange(addList);
                            _menuProductCombinationRepository.SaveChanges();
                        }
                    }
                }

                //Step3. 刪除Menu與商品/館別的關聯
                if (menuCategoryList.Count() != 0)
                {
                    _logger.LogInformation("刪除館別類別關聯");
                    _menuCategoryCombinationRepository.RemoveRange(menuCategoryList);
                    _menuCategoryCombinationRepository.SaveChanges();
                }
                if (menuProductList.Count() != 0)
                {
                    _logger.LogInformation("刪除商品館別關聯");
                    _menuProductCombinationRepository.RemoveRange(menuProductList);
                    _menuProductCombinationRepository.SaveChanges();
                }

                _logger.LogInformation($"{execDesc}-結束");
                res.Add("ResponseCode", 200);

                apiLog.RequestSystem = requestSystem;
                apiLog.ResponseStatusCode = "200";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return Json(res);
            }
            catch (Exception ex)
            {
                string errMsg = "系統錯誤-資料庫無回應";
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                res.Add("ResponseMsg", errMsg);
                res.Add("ResponseCode", 993);
                _logger.LogWarning($"{execDesc}失敗，{errMsg}");

                apiLog.ResponseStatusCode = "993";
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
        }

        /// <summary>
        /// [EC平台退貨單]退貨金額及返還點數確認
        /// API-47
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-sale-return-order-confirm")]
        public async Task<IActionResult> CheckEcSaleReturnOrder([FromBody] CheckEcSaleReturnDetail form)
        {
            string execDesc = "API-47-[EC平台退貨單]退貨金額及返還點數確認";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 47;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                #region 驗證BearerToken方式調整，接收回傳物件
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
                #endregion 驗證BearerToken方式調整，接收回傳物件

                //判斷參數空值(訂單編號、退貨備註)
                if (string.IsNullOrEmpty(form.EcOrderNo) || string.IsNullOrEmpty(form.ReturnMemo))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                    int mp = 0;
                    int pay = 0;
                    int bonus = 0;
                    int voucher = 0;
                    // 檢查訂單
                    var rtn = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefault();
                    if (rtn == null)
                    {
                        ResponseMsg = "查無[EC平台退貨訂單]編號資料";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 705);
                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "705";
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
                        _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        return Json(res);
                    }
                    else
                    {
                        #region 取得原銷貨單
                        Order originalorder = _orderRepository.Query()
                            .Join(_orderRepository.Query(), rtn => rtn.OriginalEcOrderNo, ori => ori.OrderNo, (r, o) => new { r, o })
                            .Where(x => x.r.OrderNo == form.EcOrderNo)
                            .Select(x => x.o)
                            .FirstOrDefault();

                        if (originalorder == null)
                        {
                            ResponseMsg = "查無[EC平台退貨訂單]原訂單編號資料";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 705);
                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "705";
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
                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            return Json(res);
                        }
                        #endregion 取得原銷貨單
                        if (originalorder.CreatedOn.Year != DateTime.Now.Year)
                        {
                            ResponseMsg = $"銷售訂單[{originalorder.OrderNo}]非今年度的訂單，無法進行退貨確認。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 757);
                            _logger.LogWarning(ResponseMsg);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "757";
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

                        #region 原銷貨單狀態為192必須是商品全退(註解)
                        //if (originalorder != null && originalorder.OrderStatus == (int)OrderStatusSale.NoPickUpCanceled)
                        //{
                        //    List<ReturnDetailList> deliveryProductList = form.ReturnDetail;
                        //    //取絕對值避免正負金額比對
                        //    decimal shippingfee = Math.Abs(form.ReturnShippingfee ?? default);
                        //    decimal totalMilitaryPoints = Math.Abs(deliveryProductList.Sum(x => x.ReturnMilitaryPoints));
                        //    decimal totalPayment = Math.Abs(deliveryProductList.Sum(x => x.ReturnPayment));
                        //    int totalBonus = Math.Abs(deliveryProductList.Sum(x => x.ReturnBonus.HasValue ? x.ReturnBonus.Value : 0));
                        //    bool checkFailed = (Math.Abs(originalorder.ShippingFee) != shippingfee || Math.Abs(originalorder.TotalMilitaryPoints) != totalMilitaryPoints || Math.Abs(originalorder.TotalPayment) != totalPayment || Math.Abs(originalorder.TotalBonus) != totalBonus);
                        //    if (!checkFailed)
                        //    {
                        //        Dictionary<string, int> receivedProductBarCodeDict = deliveryProductList.ToDictionary(x => x.ProductBarCode, x => x.ReturnQuantity);
                        //        checkFailed = !_iExternalApiService.IsReceivedProductConsistentWithOrder(originalorder.OrderNo, receivedProductBarCodeDict);
                        //    }
                        //    if (checkFailed)
                        //    {
                        //        ResponseMsg = $"退貨單為未取貨退貨，必須全部退款(自費金額加總：{originalorder.TotalPayment}；核配點數加總：{originalorder.TotalMilitaryPoints}；紅利點數加總：{originalorder.TotalBonus}；運費：{originalorder.ShippingFee})，若客戶已取貨，請利用API-24更新原訂單[{originalorder.OrderNo}]狀態至已取貨(190)後，再執行部分退貨。";
                        //        res.Add("ResponseMsg", ResponseMsg);
                        //        res.Add("ResponseCode", 740);
                        //        _logger.LogWarning($"{ResponseMsg}", new { form });

                        //        apiLog.RequestSystem = requestSystem;
                        //        apiLog.ResponseStatusCode = "740";
                        //        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        //        apiLog.ResponseSystem = 1;
                        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                        //        apiLog.ResponseTime = DateTime.Now;
                        //        foreach (var value in Response.Headers)
                        //        {
                        //            resheader = resheader + value.ToString() + "\n";
                        //        }
                        //        apiLog.ResponseHeader = resheader;
                        //        apiLog.ErrorMessages = ResponseMsg;
                        //        _apiLogServiceRepository.SaveApiLog(apiLog);
                        //        return Json(res);
                        //    }
                        //}
                        #endregion 原銷貨單狀態為192必須是商品全退(註解)

                        #region 原銷貨訂單狀態必須是190、192
                        int[] completeOrderstatus = new int[] { (int)OrderStatusSale.NoPickUpCanceled, (int)OrderStatusSale.Complete };
                        if (originalorder != null && !completeOrderstatus.Contains(originalorder.OrderStatus))
                        {
                            ResponseMsg = $"原銷售訂單狀態為[{originalorder.OrderStatus}]，銷售訂單狀態必須為190/192，退貨單才可進行退貨確認。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 756);
                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "756";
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
                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            return Json(res);
                        }

                        #endregion 原銷貨訂單狀態必須是190、192

                        #region 檢查其他退貨單是否完成
                        var orderlist = _orderRepository.Query().Where(x => x.FirstOrderNo == rtn.FirstOrderNo && x.OrderNo != rtn.OrderNo && x.OrderStatus != (int)OrderStatusReturn.Canceled).ToList();
                        foreach (var checkorder in orderlist)
                        {
                            if (checkorder.ErpIsReturn.HasValue && checkorder.ErpIsReturn.Value == true && checkorder.OrderStatus != (int)OrderStatusReturn.Complete && checkorder.OrderNo != rtn.OrderNo)
                            {
                                ResponseMsg = $"原訂單[{originalorder.OrderNo}]，有退貨單[{checkorder.OrderNo}]尚未退貨完成 (退款/發票作廢/折讓，其中一項未完成)，不允許退貨";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 727);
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
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                return Json(res);
                            }
                        }
                        #endregion 檢查其他退貨單是否完成

                        #region 判斷訂單狀態230
                        if (rtn.OrderStatus != 230)
                        {
                            ResponseMsg = $"訂單狀態為{rtn.OrderStatus}，不允許更新為290";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 713);
                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "713";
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
                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                            return Json(res);
                        }
                        #endregion 判斷訂單狀態230

                        #region 檢查退貨明細
                        if (form.ReturnDetail.Count == 0 || form.ReturnDetail == null)
                        {
                            ResponseMsg = "退貨訂單明細為必填欄位，請傳送本次退貨商品資訊。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 715);
                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "715";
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
                            string mb = "";
                            var rtnOpd = _orderProductDetailRepository.Query().Where(x => x.OrderId == rtn.Id).ToList();
                            var discountDetailList = _orderDiscountRepository.Query().Where(x => x.OrderId == rtn.Id).ToList();
                            if (rtnOpd != null && rtnOpd.Count > 0)
                            {
                                var leftJoinList = rtnOpd.GroupJoin(
                                     discountDetailList,
                                     detail => detail.Id,
                                     discountDetail => discountDetail.OPDId,
                                     (detail, discountDetails) => new
                                     {
                                         detail,
                                         BonusDiscountPrice = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(b => b.DiscountPrice),
                                         VoucherDiscountPrice = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).Sum(b => b.DiscountPrice),
                                         Bonus = discountDetails.Where(b => b.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(b => b.Bonus)
                                     })
                                     .Select(x => new
                                     {
                                         x.detail.Id,
                                         x.detail.ProductId,
                                         x.detail.SaleQuantity,
                                         x.detail.DetailTotalPayment,
                                         x.detail.DetailTotalMilitaryPoints,
                                         x.detail.DetailSortNo,
                                         x.detail.ProductBarCode,
                                         x.detail.ProductName,
                                         x.detail.SalePrice,
                                         x.detail.OriginalOPDId,
                                         x.detail.DetailTotalPrice,
                                         x.BonusDiscountPrice,
                                         x.VoucherDiscountPrice,
                                         x.Bonus          
                                     })
                                     .OrderBy(x => x.Id);

                                #region 檢查barcode是否與退貨單明細相同
                                var originalBarcodes = leftJoinList.GroupBy(x => x.ProductBarCode).Select(group => new OrderProductDetail
                                {
                                    ProductBarCode = group.Key,
                                    SaleQuantity = group.Sum(x => Math.Abs(x.SaleQuantity))
                                }).Where(x => x.SaleQuantity != 0).Select(x => x.ProductBarCode).Distinct();
                                var returnBarcodes = form.ReturnDetail.Select(x => x.ProductBarCode).Distinct();
                                // 在退貨單不在確認明細
                                var missingBarcodes = originalBarcodes.Except(returnBarcodes, StringComparer.OrdinalIgnoreCase).ToList();
                                // 在確認明細不在退貨單
                                var additionalBarcodes = returnBarcodes.Except(originalBarcodes, StringComparer.OrdinalIgnoreCase).ToList();
                                bool checkBarcodeDiff = originalBarcodes.Distinct().OrderBy(x => x).SequenceEqual(form.ReturnDetail.Select(x => x.ProductBarCode).Distinct().OrderBy(x => x), StringComparer.OrdinalIgnoreCase);

                                foreach (var barcode in missingBarcodes)
                                {
                                    mb += $"[{barcode}]";
                                }
                                foreach (var barcode in additionalBarcodes)
                                {
                                    mb += $"[{barcode}]";
                                }
                                if (checkBarcodeDiff == false)
                                {
                                    ResponseMsg = $"退貨確認明細與退貨申請明細不同，barcode{mb}";
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 728);
                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "728";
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
                                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                    return Json(res);
                                }
                                #endregion 檢查barcode是否與退貨單明細相同

                                #region 檢查是否有重複barcode
                                var checkBarcode = form.ReturnDetail.GroupBy(x => x.ProductBarCode).Where(x => x.Count() > 1).Select(g => new { g.Key }).ToList();
                                if (checkBarcode.Count > 0)
                                {
                                    string b = "";
                                    foreach (var p in checkBarcode)
                                    {
                                        b += p.Key + "\n";
                                    }
                                    int code = 701;
                                    string errMsg = "[商品]條碼重複\n" + b;
                                    res.Add("ResponseMsg", errMsg);
                                    res.Add("ResponseCode", code);

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "701";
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
                                #endregion 檢查是否有重複barcode

                                #region 檢查Barcode
                                foreach (var detail in form.ReturnDetail)
                                {
                                    if (string.IsNullOrEmpty(detail.ProductBarCode))
                                    {
                                        ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", 994);
                                        _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                                        mp += Math.Abs((int)detail.ReturnMilitaryPoints);
                                        pay += Math.Abs((int)detail.ReturnPayment);
                                        bonus += Math.Abs((int)(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0));
                                        voucher += Math.Abs((int)(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0));
                                        var p = await _productRepository.Query().Where(x => x.BarCode == detail.ProductBarCode).FirstOrDefaultAsync();
                                        // 檢查商品條碼
                                        if (p == null)
                                        {
                                            ResponseMsg = $"無法查詢的商品條碼({detail.ProductBarCode})";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 701);
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "701";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);
                                            return Json(res);
                                        }
                                    }
                                }
                                #endregion  檢查Barcode

                                if (rtn.ErpIsReturn.HasValue && rtn.ErpIsReturn.Value == true)
                                {
                                    #region 檢查第二次以後傳入的運費、退貨明細是否與退貨單相同
                                    var groupByProductBarCode = leftJoinList.GroupBy(x => x.ProductBarCode).Select(x => new
                                    {
                                        ProductBarCode = x.Key,
                                        tSaleQuantity = x.Sum(x => x.SaleQuantity),
                                        tPayment = x.Sum(x => Math.Abs(x.DetailTotalPayment)),
                                        tMilitaryPoints = x.Sum(x => Math.Abs(x.DetailTotalMilitaryPoints)),
                                        tBonus = x.Sum(x => Math.Abs((decimal)x.Bonus)),
                                        tVoucher = x.Sum(x => Math.Abs(x.VoucherDiscountPrice))
                                    });
                                    foreach (var item in form.ReturnDetail)
                                    {
                                        var product = groupByProductBarCode.Where(x => x.ProductBarCode == item.ProductBarCode).FirstOrDefault();
                                        if(!item.ReturnVoucher.HasValue && Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0) >= product.tVoucher)
                                        {
                                            int productBonus = Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0) - Math.Abs((int)product.tVoucher);
                                            voucher += (int)product.tVoucher;
                                            item.ReturnVoucher = (int)product.tVoucher;
                                            item.ReturnBonus = productBonus;
                                            bonus -= (int)product.tVoucher;
                                        }
                                        else if (!item.ReturnVoucher.HasValue && Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0) < product.tVoucher)
                                        {
                                            voucher += Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0);
                                            item.ReturnVoucher = item.ReturnBonus;
                                            item.ReturnBonus = 0;
                                            bonus += 0;
                                        }

                                        if (product.tSaleQuantity != Math.Abs(item.ReturnQuantity) || product.tPayment != Math.Abs(item.ReturnPayment) || product.tMilitaryPoints != Math.Abs(item.ReturnMilitaryPoints) 
                                            || product.tBonus != Math.Abs(item.ReturnBonus.HasValue ? item.ReturnBonus.Value : 0)|| product.tVoucher != Math.Abs(item.ReturnVoucher.HasValue ? item.ReturnVoucher.Value : 0) )  
                                        {
                                            ResponseMsg += $"退貨商品[{item.ProductBarCode}明細有誤，數量：{product.tSaleQuantity}，公費點數：{product.tMilitaryPoints}，自費金額：{product.tPayment}，紅利點數：{product.tBonus}，購物金：{product.tVoucher}]";
                                        }
                                    }
                                    if (Math.Abs(rtn.ShippingFee) != (form.ReturnShippingfee.HasValue ? Math.Abs(form.ReturnShippingfee.Value) : 0))
                                    {
                                        ResponseMsg += $"退還運費金額有誤，運費：{Math.Abs(rtn.ShippingFee)}";
                                    }
                                    #endregion

                                    if (!string.IsNullOrEmpty(ResponseMsg))
                                    {
                                        res.Add("ResponseMsg", ResponseMsg);
                                        res.Add("ResponseCode", 750);
                                        _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "750";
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

                                    #region 註解資料重複傳送
                                    //ResponseMsg = "資料重複傳送-相同[EC平台退貨訂單]退貨資訊重複傳送";
                                    //res.Add("ResponseMsg", ResponseMsg);
                                    //res.Add("ResponseCode", 702);
                                    //apiLog.RequestSystem = requestSystem;
                                    //apiLog.ResponseStatusCode = "702";
                                    //apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                    //apiLog.ResponseSystem = 1;
                                    //apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                    //apiLog.ResponseTime = DateTime.Now;
                                    //foreach (var value in Response.Headers)
                                    //{
                                    //    resheader = resheader + value.ToString() + "\n";
                                    //}
                                    //apiLog.ResponseHeader = resheader;
                                    //apiLog.ErrorMessages = ResponseMsg;
                                    //_apiLogServiceRepository.SaveApiLog(apiLog);
                                    //_logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                    //return Json(res);
                                    #endregion

                                }
                                else
                                {
                                    bonus = 0;
                                    voucher = 0;
                                    #region 檢查各商品退貨數量、紅利、(紅利+點數+自費+購物金)是否大於商品售價
                                    foreach (var detail in form.ReturnDetail)
                                    {
                                        OrderProductDetail popd = rtnOpd.Where(x => x.ProductBarCode == detail.ProductBarCode).GroupBy(x => x.ProductBarCode).Select(group =>
                                        {
                                            return new OrderProductDetail
                                            {
                                                ProductBarCode = group.Key,
                                                SaleQuantity = group.Sum(x => Math.Abs(x.SaleQuantity)),

                                            };
                                        }).FirstOrDefault();

                                        var discountlist = leftJoinList.Where(x => x.ProductBarCode == detail.ProductBarCode && Math.Abs(detail.ReturnQuantity) > 0).Take(Math.Abs(detail.ReturnQuantity)).GroupBy(x => x.ProductBarCode).Select(g =>
                                        {
                                            return new
                                            {
                                                Id = g.Select(x => x.Id),
                                                ProductBarCode = g.Key,
                                                DetailTotalPayment = g.Sum(x => Math.Abs(x.DetailTotalPayment)),
                                                DetailBonus = g.Sum(x => Math.Abs((decimal)x.Bonus)),
                                                DetailMilitaryPoints = g.Sum(x => Math.Abs(x.DetailTotalMilitaryPoints)),
                                                DetailVoucherDiscount = g.Sum(x => Math.Abs(x.VoucherDiscountPrice)) // 購物金折抵
                                            };
                                        }).FirstOrDefault();
                                        bool useBonus = default;
                                        bool userVoucher = default;
                                        decimal sumMilitaryPoints = default;
                                        decimal sumPayment = default;
                                        
                                        if (discountlist != null)
                                        {
                                            useBonus = Math.Abs(discountlist.DetailBonus) > 0 ? true : Math.Abs(discountlist.DetailVoucherDiscount) > 0;
                                            userVoucher = Math.Abs(discountlist.DetailVoucherDiscount) > 0 ? true : false;
                                            sumMilitaryPoints = Math.Abs(discountlist.DetailMilitaryPoints);
                                            sumPayment = Math.Abs(discountlist.DetailTotalPayment);
                                        }

                                        #region 判斷數量小於等於退貨單
                                        if (Math.Abs(popd.SaleQuantity) < Math.Abs(detail.ReturnQuantity))
                                        {
                                            ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品總數量錯誤";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 719);
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "719";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);
                                            return Json(res);
                                        }
                                        #endregion 判斷數量小於等於退貨單

                                        #region 公費點數檢查

                                        #region 核退>商品使用(註解)
                                        //if (discountlist.DetailMilitaryPoints < Math.Abs(detail.ReturnMilitaryPoints))
                                        //{
                                        //    ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，核退點數金額大於該商品使用公費點數";
                                        //    res.Add("ResponseMsg", ResponseMsg);
                                        //    res.Add("ResponseCode", 720);
                                        //    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //    foreach (var value in Response.Headers)
                                        //    {
                                        //        resheader = resheader + value.ToString() + "\n";
                                        //    }
                                        //    apiLog.ResponseHeader = resheader;
                                        //    apiLog.ResponseStatusCode = "720";
                                        //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //    apiLog.ResponseSystem = 1;
                                        //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //    apiLog.ResponseTime = DateTime.Now;
                                        //    apiLog.ErrorMessages = ResponseMsg;
                                        //    _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //    return Json(res);
                                        //}
                                        #endregion 核退>商品使用(註解)

                                        // 退還公費點數必須等於該商品使用公費點數
                                        if (sumMilitaryPoints != Math.Abs(detail.ReturnMilitaryPoints))
                                        {
                                            ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還公費點數必須等於該商品使用公費點數";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "720";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);
                                            return Json(res);
                                        }

                                        #endregion 公費點數檢查

                                        #region 紅利檢查
                                        bool isReturnVoucher = detail.ReturnVoucher.HasValue;
                                        if (useBonus)
                                        {
                                            #region 有使用紅利/購物金折抵，返還紅利未傳入
                                            if (!detail.ReturnBonus.HasValue)
                                            {
                                                ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})，有使用紅利點數/購物金折抵，返還紅利點數(ReturnBonus)必須傳入";
                                                res.Add("ResponseMsg", ResponseMsg);
                                                res.Add("ResponseCode", 720);
                                                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                foreach (var value in Response.Headers)
                                                {
                                                    resheader = resheader + value.ToString() + "\n";
                                                }
                                                apiLog.ResponseHeader = resheader;
                                                apiLog.ResponseStatusCode = "720";
                                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                                apiLog.ResponseSystem = 1;
                                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                                apiLog.ResponseTime = DateTime.Now;
                                                apiLog.ErrorMessages = ResponseMsg;
                                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                                return Json(res);
                                            }
                                            #endregion

                                            if (userVoucher) // 有使用購物金
                                            {
                                                #region 有傳入退還購物金 && 退還紅利 大於 該商品折扣紅利
                                                if (isReturnVoucher && discountlist.DetailBonus < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                                {
                                                    ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還紅利點數大於該商品折扣之紅利點數";
                                                    res.Add("ResponseMsg", ResponseMsg);
                                                    res.Add("ResponseCode", 720);
                                                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                    foreach (var value in Response.Headers)
                                                    {
                                                        resheader = resheader + value.ToString() + "\n";
                                                    }
                                                    apiLog.ResponseHeader = resheader;
                                                    apiLog.ResponseStatusCode = "720";
                                                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                                    apiLog.ResponseSystem = 1;
                                                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                                    apiLog.ResponseTime = DateTime.Now;
                                                    apiLog.ErrorMessages = ResponseMsg;
                                                    _apiLogServiceRepository.SaveApiLog(apiLog);
                                                    return Json(res);
                                                }
                                                #endregion
                                                #region 有傳退還購物金：退還購物金不可大於商品購物金折扣
                                                if (isReturnVoucher && discountlist.DetailVoucherDiscount < Math.Abs(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0))
                                                {
                                                    ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還購物金大於該商品購物金折抵";
                                                    res.Add("ResponseMsg", ResponseMsg);
                                                    res.Add("ResponseCode", 720);
                                                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                    foreach (var value in Response.Headers)
                                                    {
                                                        resheader = resheader + value.ToString() + "\n";
                                                    }
                                                    apiLog.ResponseHeader = resheader;
                                                    apiLog.ResponseStatusCode = "720";
                                                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                                    apiLog.ResponseSystem = 1;
                                                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                                    apiLog.ResponseTime = DateTime.Now;
                                                    apiLog.ErrorMessages = ResponseMsg;
                                                    _apiLogServiceRepository.SaveApiLog(apiLog);
                                                    return Json(res);
                                                }
                                                #endregion 有傳退還購物金：退還購物金不可大於商品購物金折扣
                                                #region 未傳入退還購物金 && 退還紅利 大於 該商品折扣紅利 + 購物金
                                                if (!isReturnVoucher && discountlist.DetailBonus + (int)discountlist.DetailVoucherDiscount < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                                {
                                                    ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還紅利點數大於該商品折扣之紅利點數/購物金";
                                                    res.Add("ResponseMsg", ResponseMsg);
                                                    res.Add("ResponseCode", 720);
                                                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                    foreach (var value in Response.Headers)
                                                    {
                                                        resheader = resheader + value.ToString() + "\n";
                                                    }
                                                    apiLog.ResponseHeader = resheader;
                                                    apiLog.ResponseStatusCode = "720";
                                                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                                    apiLog.ResponseSystem = 1;
                                                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                                    apiLog.ResponseTime = DateTime.Now;
                                                    apiLog.ErrorMessages = ResponseMsg;
                                                    _apiLogServiceRepository.SaveApiLog(apiLog);
                                                    return Json(res);
                                                }
                                                #endregion
                                                #region 未傳入購物金，退還紅利 >= or < 商品折抵購物金
                                                if(!isReturnVoucher && Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0) >= discountlist.DetailVoucherDiscount)
                                                {
                                                    detail.ReturnVoucher = (int)discountlist.DetailVoucherDiscount;
                                                    detail.ReturnBonus = detail.ReturnBonus.Value - (int)discountlist.DetailVoucherDiscount;
                                                }
                                                else if (!isReturnVoucher && Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0) < discountlist.DetailVoucherDiscount)
                                                {
                                                    detail.ReturnVoucher = detail.ReturnBonus.Value;
                                                    detail.ReturnBonus = 0;
                                                }
                                                #endregion 未傳入購物金，退還紅利 > 商品折抵購物金
                                            }
                                            else
                                            {
                                                #region 退還紅利 大於 該商品折扣紅利
                                                if (discountlist.DetailBonus < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                                {
                                                    ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退還紅利點數大於該商品折扣之紅利點數";
                                                    res.Add("ResponseMsg", ResponseMsg);
                                                    res.Add("ResponseCode", 720);
                                                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                    foreach (var value in Response.Headers)
                                                    {
                                                        resheader = resheader + value.ToString() + "\n";
                                                    }
                                                    apiLog.ResponseHeader = resheader;
                                                    apiLog.ResponseStatusCode = "720";
                                                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                                    apiLog.ResponseSystem = 1;
                                                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                                    apiLog.ResponseTime = DateTime.Now;
                                                    apiLog.ErrorMessages = ResponseMsg;
                                                    _apiLogServiceRepository.SaveApiLog(apiLog);
                                                    return Json(res);
                                                }
                                                #endregion
                                            }
                                        }
                                        else
                                        {
                                            #region 未使用紅利，核退紅利點數大於該商品使用紅利點數/購物金
                                            if (0 < Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0))
                                            {
                                                ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，核退紅利點數大於該商品使用紅利點數/購物金";
                                                res.Add("ResponseMsg", ResponseMsg);
                                                res.Add("ResponseCode", 720);
                                                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                                foreach (var value in Response.Headers)
                                                {
                                                    resheader = resheader + value.ToString() + "\n";
                                                }
                                                apiLog.ResponseHeader = resheader;
                                                apiLog.ResponseStatusCode = "720";
                                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                                apiLog.ResponseSystem = 1;
                                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                                apiLog.ResponseTime = DateTime.Now;
                                                apiLog.ErrorMessages = ResponseMsg;
                                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                                return Json(res);
                                            }
                                            #endregion
                                        }
                                        #endregion 紅利檢查

                                        #region 退款金額大於商品自費金額
                                        if (sumPayment < Math.Abs(detail.ReturnPayment))
                                        {
                                            ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "720";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);
                                            return Json(res);
                                        }
                                        #endregion

                                        #region 購物金檢查
                                        //// 是否傳入退還購物金
                                        //if (userVoucher)
                                        //{
                                        //    // 購物金不一定會傳入
                                        //    #region 有使用購物金折抵，返還購物金未傳入(不使用)
                                        //    //if (!detail.ReturnVoucher.HasValue)
                                        //    //{
                                        //    //    ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})，有使用紅利點數折抵，返還購物金(ReturnVoucher)必須傳入";
                                        //    //    res.Add("ResponseMsg", ResponseMsg);
                                        //    //    res.Add("ResponseCode", 720);
                                        //    //    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //    //    foreach (var value in Response.Headers)
                                        //    //    {
                                        //    //        resheader = resheader + value.ToString() + "\n";
                                        //    //    }
                                        //    //    apiLog.ResponseHeader = resheader;
                                        //    //    apiLog.ResponseStatusCode = "720";
                                        //    //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //    //    apiLog.ResponseSystem = 1;
                                        //    //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //    //    apiLog.ResponseTime = DateTime.Now;
                                        //    //    apiLog.ErrorMessages = ResponseMsg;
                                        //    //    _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //    //    return Json(res);
                                        //    //}
                                        //    #endregion 有使用購物金折抵，返還購物金未傳入(不使用)



                                        //    #region 退還自費>商品自費，未傳入退還購物金，則分配至退還購物金
                                        //    if (discountlist.DetailTotalPayment < Math.Abs(detail.ReturnPayment))
                                        //    {
                                        //        #region 傳入退還購物金
                                        //        if (isReturnVoucher)
                                        //        {
                                        //            ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                        //            res.Add("ResponseMsg", ResponseMsg);
                                        //            res.Add("ResponseCode", 720);
                                        //            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //            foreach (var value in Response.Headers)
                                        //            {
                                        //                resheader = resheader + value.ToString() + "\n";
                                        //            }
                                        //            apiLog.ResponseHeader = resheader;
                                        //            apiLog.ResponseStatusCode = "720";
                                        //            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //            apiLog.ResponseSystem = 1;
                                        //            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //            apiLog.ResponseTime = DateTime.Now;
                                        //            apiLog.ErrorMessages = ResponseMsg;
                                        //            _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //            return Json(res);
                                        //        }
                                        //        #endregion 傳入退還購物金
                                        //        #region 未傳入退還購物金
                                        //        else
                                        //        {
                                        //            // 未傳入退還購物金
                                        //            // 退還自費金額 > 商品自費金額 + 商品折抵購物金
                                        //            if( Math.Abs(detail.ReturnPayment) > discountlist.DetailTotalPayment + discountlist.DetailVoucherDiscount)
                                        //            {
                                        //                ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                        //                res.Add("ResponseMsg", ResponseMsg);
                                        //                res.Add("ResponseCode", 720);
                                        //                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //                foreach (var value in Response.Headers)
                                        //                {
                                        //                    resheader = resheader + value.ToString() + "\n";
                                        //                }
                                        //                apiLog.ResponseHeader = resheader;
                                        //                apiLog.ResponseStatusCode = "720";
                                        //                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //                apiLog.ResponseSystem = 1;
                                        //                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //                apiLog.ResponseTime = DateTime.Now;
                                        //                apiLog.ErrorMessages = ResponseMsg;
                                        //                _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //                return Json(res);
                                        //            }
                                        //            else
                                        //            {
                                        //                // 退還購物金 = 退還自費金額 - 商品自費金額
                                        //                detail.ReturnVoucher = Math.Abs((int)detail.ReturnPayment) - (int)discountlist.DetailTotalPayment; // 退還購物金 = 退還自費金額-商品自費金額
                                        //                // 退還自費金額 = 商品自費金額
                                        //                detail.ReturnPayment = Math.Abs(discountlist.DetailTotalPayment);
                                        //            }
                                        //        }
                                        //        #endregion 未傳入退還購物金
                                        //    }
                                        //    #endregion
                                        //}
                                        //else
                                        //{
                                        //    #region 未使用購物金，傳入退還購物金，核退購物金大於該商品折抵購物金
                                        //    if (isReturnVoucher && 0 < Math.Abs(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0))
                                        //    {
                                        //        ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，核退購物金大於該商品折抵購物金";
                                        //        res.Add("ResponseMsg", ResponseMsg);
                                        //        res.Add("ResponseCode", 720);
                                        //        _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //        foreach (var value in Response.Headers)
                                        //        {
                                        //            resheader = resheader + value.ToString() + "\n";
                                        //        }
                                        //        apiLog.ResponseHeader = resheader;
                                        //        apiLog.ResponseStatusCode = "720";
                                        //        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //        apiLog.ResponseSystem = 1;
                                        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //        apiLog.ResponseTime = DateTime.Now;
                                        //        apiLog.ErrorMessages = ResponseMsg;
                                        //        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //        return Json(res);
                                        //    }
                                        //    #endregion

                                        //    #region 退款金額大於商品自費金額
                                        //    if (sumPayment < Math.Abs(detail.ReturnPayment))
                                        //    {
                                        //        ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款金額大於該商品自費金額";
                                        //        res.Add("ResponseMsg", ResponseMsg);
                                        //        res.Add("ResponseCode", 720);
                                        //        _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                        //        foreach (var value in Response.Headers)
                                        //        {
                                        //            resheader = resheader + value.ToString() + "\n";
                                        //        }
                                        //        apiLog.ResponseHeader = resheader;
                                        //        apiLog.ResponseStatusCode = "720";
                                        //        apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                        //        apiLog.ResponseSystem = 1;
                                        //        apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                        //        apiLog.ResponseTime = DateTime.Now;
                                        //        apiLog.ErrorMessages = ResponseMsg;
                                        //        _apiLogServiceRepository.SaveApiLog(apiLog);
                                        //        return Json(res);
                                        //    }
                                        //    #endregion
                                        //}
                                        #endregion 購物金檢查

                                        #region 退公費點數+退紅利+退購物金+退款 > DetailTotalPrice*退貨數量
                                        var checkprice = rtnOpd.Where(x => x.ProductBarCode == detail.ProductBarCode).OrderBy(x => x.Id).ToList();
                                        decimal producttotalprice = 0;
                                        int count = 0;
                                        foreach (var price in checkprice)
                                        {
                                            producttotalprice += Math.Abs(price.DetailTotalPrice);
                                            count++;
                                            if (count >= Math.Abs(detail.ReturnQuantity))
                                            {
                                                break;
                                            }
                                        }
                                        if (Math.Abs(producttotalprice) < Math.Abs(detail.ReturnPayment) + Math.Abs(detail.ReturnMilitaryPoints) + Math.Abs(detail.ReturnBonus.HasValue ? detail.ReturnBonus.Value : 0) + Math.Abs(detail.ReturnVoucher.HasValue ? detail.ReturnVoucher.Value : 0))
                                        {
                                            ResponseMsg = $"退貨商品(Barcode:{detail.ProductBarCode})商品，退款+核退點數+退還紅利+退還購物金大於該商品售價";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                            foreach (var value in Response.Headers)
                                            {
                                                resheader = resheader + value.ToString() + "\n";
                                            }
                                            apiLog.ResponseHeader = resheader;
                                            apiLog.ResponseStatusCode = "720";
                                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            apiLog.ResponseSystem = 1;
                                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                            apiLog.ResponseTime = DateTime.Now;
                                            apiLog.ErrorMessages = ResponseMsg;
                                            _apiLogServiceRepository.SaveApiLog(apiLog);
                                            return Json(res);
                                        }
                                        #endregion

                                        voucher += Math.Abs(detail.ReturnVoucher.HasValue ? (int)detail.ReturnVoucher.Value : 0);
                                        bonus += Math.Abs(detail.ReturnBonus.HasValue ? (int)detail.ReturnBonus.Value : 0);
                                    }
                                    
                                    #endregion 檢查各商品退貨數量、紅利、(紅利+點數+自費+購物金)是否大於商品售價

                                    #region 檢查運費
                                    if (form.ReturnShippingfee.HasValue && Math.Abs(form.ReturnShippingfee.Value) > 0)
                                    {
                                        pay += Math.Abs((int)form.ReturnShippingfee.Value);
                                        if (Math.Abs(originalorder.ShippingFee) < Math.Abs(form.ReturnShippingfee.Value))
                                        {
                                            // 核退運費錯誤 720
                                            ResponseMsg = "核退運費大於原訂單運費";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查剩餘公費點數
                                    if (originalorder.RemainMilitaryPoints.HasValue)
                                    {
                                        if (mp > originalorder.RemainMilitaryPoints.Value)
                                        {
                                            ResponseMsg = "總核退公費點數大於訂單剩餘公費點數";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查發票剩餘金額
                                    if (originalorder.RemainAllowanceAmt.HasValue)
                                    {
                                        if (pay > originalorder.RemainAllowanceAmt)
                                        {
                                            ResponseMsg = "總退款金額數大於訂單發票剩餘金額";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查剩餘紅利點數
                                    if (originalorder.RemainBonus.HasValue)
                                    {
                                        if (bonus > originalorder.RemainBonus.Value)
                                        {
                                            ResponseMsg = "總退還紅利點數大於訂單剩餘紅利點數";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 檢查剩餘購物金
                                    if (originalorder.RemainVoucher.HasValue)
                                    {
                                        if (voucher > originalorder.RemainVoucher.Value)
                                        {
                                            ResponseMsg = "總退還購物金大於訂單剩餘購物金";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    #endregion 檢查剩餘購物金

                                    #region 第二次以後的退貨
                                    if (originalorder.RemainMilitaryPoints.HasValue || originalorder.RemainAllowanceAmt.HasValue || originalorder.RemainBonus.HasValue || originalorder.RemainVoucher.HasValue)
                                    {
                                        // 檢查運費
                                        if (Math.Abs((int)originalorder.ShippingFeeAmount) < Math.Abs(form.ReturnShippingfee.Value))
                                        {
                                            ResponseMsg = "核退運費大於原訂單剩餘可退運費";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    else
                                    {
                                        if (mp > originalorder.TotalMilitaryPoints)
                                        {
                                            ResponseMsg = "總核退點數大於訂單自付公費點數";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                        if (originalorder.InvoiceAmount.HasValue)
                                        {
                                            if (pay > originalorder.InvoiceAmount)
                                            {
                                                ResponseMsg = "總退款金額數大於訂單發票金額";
                                                res.Add("ResponseMsg", ResponseMsg);
                                                res.Add("ResponseCode", 720);
                                                apiLog.RequestSystem = requestSystem;
                                                apiLog.ResponseStatusCode = "720";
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
                                                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                                return Json(res);
                                            }
                                        }

                                        if (bonus > originalorder.TotalBonus)
                                        {
                                            ResponseMsg = "總退還紅利點數大於訂單紅利點數";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }

                                        if (voucher > originalorder.TotalVoucherDiscountPrice)
                                        {
                                            ResponseMsg = "總退還購物金大於訂單購物金";
                                            res.Add("ResponseMsg", ResponseMsg);
                                            res.Add("ResponseCode", 720);
                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "720";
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
                                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                            return Json(res);
                                        }
                                    }
                                    #endregion

                                    #region 取得付款時間
                                    if (pay > 0)
                                    {
                                        DateTime? paymentTime = originalorder.PaymentTime.HasValue ? originalorder.PaymentTime.Value : null;
                                        if (paymentTime.HasValue)
                                        {
                                            /**
                                              * 0 : 更新為EC成功
                                              * 1 : 已經更新過
                                              * 2 : 非EC且非NULL
                                              * -1 : 更新失敗
                                              **/
                                            var updateresult = -2;
                                            bool hasinvoice = originalorder.InvoiceNo != null;
                                            var checkparams = -2;
                                            #region 判斷是否需要人工處理退款
                                            if (originalorder.PaymentMethod == (int)OrderPaymentMethod.EcPay)
                                            {
                                                var paymentTimeAdd90 = paymentTime.Value.Date.AddDays(90);

                                                if (DateTime.Now.Date > paymentTimeAdd90)
                                                {
                                                    updateresult = _ecOrderReturnService.UpdateReturnNote(rtn);
                                                    _logger.LogInformation($"更新退貨備註：{(updateresult == -1 ? "更新失敗" : updateresult == 0 ? "更新成功" : updateresult == 1 ? "已更新過" : updateresult == 2 ? "非EC且非NULL" : "")}");
                                                    checkparams = _ecOrderReturnService.CheckParams(updateresult, form, rtn, hasinvoice);
                                                    if (checkparams == -1)
                                                    {
                                                        ResponseMsg = "付款方式:綠界，超過付款日90天系統不處理，須由生活工場會計手動處理。人工處理完成後，需回傳退款時間";
                                                        if (hasinvoice) { ResponseMsg += "、發票折讓/發票作廢時間。"; }
                                                        res.Add("ResponseMsg", ResponseMsg);
                                                        res.Add("ResponseCode", 754);
                                                        apiLog.ResponseStatusCode = "754";
                                                    }
                                                    else if (checkparams == 1)
                                                    {
                                                        ResponseMsg = "付款方式:綠界，人工處理完成回傳的退款時間";
                                                        if (hasinvoice) { ResponseMsg += "、發票折讓/發票作廢時間"; }
                                                        ResponseMsg += "與退貨單不同。";
                                                        res.Add("ResponseMsg", ResponseMsg);
                                                        res.Add("ResponseCode", 755);
                                                        apiLog.ResponseStatusCode = "755";
                                                    }
                                                }
                                            }
                                            else if (originalorder.PaymentMethod == (int)OrderPaymentMethod.LinePay)
                                            {
                                                var paymentTimeAdd60 = paymentTime.Value.Date.AddDays(60);
                                                if (DateTime.Now.Date > paymentTimeAdd60)
                                                {
                                                    updateresult = _ecOrderReturnService.UpdateReturnNote(rtn);
                                                    _logger.LogInformation($"更新退貨備註：{(updateresult == -1 ? "更新失敗" : updateresult == 0 ? "更新成功" : updateresult == 1 ? "已更新過" : updateresult == 2 ? "非EC且非NULL" : "")}");
                                                    checkparams = _ecOrderReturnService.CheckParams(updateresult, form, rtn, hasinvoice);
                                                    if (checkparams == -1)
                                                    {
                                                        ResponseMsg = "付款方式:LINE PAY，超過付款日60天系統不處理，須由生活工場會計手動處理。人工處理完成後，需回傳退款時間";
                                                        if (hasinvoice) { ResponseMsg += "、發票折讓/發票作廢時間。"; }
                                                        res.Add("ResponseMsg", ResponseMsg);
                                                        res.Add("ResponseCode", 754);
                                                        apiLog.ResponseStatusCode = "754";
                                                    }
                                                    else if (checkparams == 1)
                                                    {
                                                        ResponseMsg = "付款方式:LINE PAY，人工處理完成回傳的退款時間";
                                                        if (hasinvoice) { ResponseMsg += "、發票折讓/發票作廢時間"; }
                                                        ResponseMsg += "與退貨單不同。";
                                                        res.Add("ResponseMsg", ResponseMsg);
                                                        res.Add("ResponseCode", 755);
                                                        apiLog.ResponseStatusCode = "755";
                                                    }
                                                }
                                            }
                                            else if (originalorder.PaymentMethod == (int)OrderPaymentMethod.iCashPay)
                                            {
                                                var paymentTimeAdd180 = paymentTime.Value.Date.AddDays(180);

                                                if (DateTime.Now > paymentTimeAdd180)
                                                {
                                                    updateresult = _ecOrderReturnService.UpdateReturnNote(rtn);
                                                    _logger.LogInformation($"更新退貨備註：{(updateresult == -1 ? "更新失敗" : updateresult == 0 ? "更新成功" : updateresult == 1 ? "已更新過" : updateresult == 2 ? "非EC且非NULL" : "")}");
                                                    checkparams = _ecOrderReturnService.CheckParams(updateresult, form, rtn, hasinvoice);
                                                    if (checkparams == -1)
                                                    {
                                                        ResponseMsg = "付款方式:iCashPay，超過付款日180天系統不處理，須由生活工場會計手動處理。人工處理完成後，需回傳退款時間";
                                                        if (hasinvoice) { ResponseMsg += "、發票折讓/發票作廢時間。"; }
                                                        res.Add("ResponseMsg", ResponseMsg);
                                                        res.Add("ResponseCode", 754);
                                                        apiLog.ResponseStatusCode = "754";
                                                    }
                                                    else if (checkparams == 1)
                                                    {
                                                        ResponseMsg = "付款方式:iCashPay，人工處理完成回傳的退款時間";
                                                        if (hasinvoice) { ResponseMsg += "、發票折讓/發票作廢時間"; }
                                                        ResponseMsg += "與退貨單不同。";
                                                        res.Add("ResponseMsg", ResponseMsg);
                                                        res.Add("ResponseCode", 755);
                                                        apiLog.ResponseStatusCode = "755";
                                                    }
                                                }
                                            }
                                            if (!string.IsNullOrEmpty(ResponseMsg))
                                            {
                                                apiLog.RequestSystem = requestSystem;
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
                                                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                                return Json(res);
                                            }
                                            #endregion
                                        }
                                    }
                                    #endregion
                                }
                            }
                        }
                        #endregion 檢查退貨明細
                    }
                }

                try
                {
                    _logger.LogInformation($"{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    var result = await _ecOrderReturnService.CheckEcSaleReturn(form);

                    res.Add("ResponseMsg", result.Message);
                    res.Add("ResponseCode", result.Code);
                    apiLog.ResponseStatusCode = result.Code.ToString();
                    //res.Add("ResponseMsg", "TEST");
                    //res.Add("ResponseCode", "200");
                    //apiLog.ResponseStatusCode = "200";

                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = result.Message;
                    //apiLog.ErrorMessages = "TEST";
                    _apiLogServiceRepository.SaveApiLog(apiLog);

                    return Json(res);
                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台退貨訂單]退貨確認-發生錯誤");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "[EC平台退貨訂單]退貨確認-發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// [EC平台]既有商品上下架
        /// API-05
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("batch-product-publish")]
        public async Task<IActionResult> BatchProductPublish([FromBody] ProductPublish form)
        {
            string execDesc = "API-05-[EC平台]既有商品上下架";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 5;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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

                //判斷參數空值
                if ((form.PublishBarcodeList == null || form.PublishBarcodeList.Count == 0) && (form.UnPublishBarcodeList == null || form.UnPublishBarcodeList.Count == 0))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                    // 如果兩個list都不是null才去找是否有重複
                    if (form.PublishBarcodeList != null && form.PublishBarcodeList.Count > 0 && form.UnPublishBarcodeList != null && form.UnPublishBarcodeList.Count > 0)
                    {
                        // 判斷上架list和下架list是否相同的barcode
                        bool checkbarcode = form.PublishBarcodeList.Intersect(form.UnPublishBarcodeList).Count() > 0;
                        if (checkbarcode)
                        {
                            int code = 721;
                            string errMsg = "已上架的商品不允許上架，已下架的商品不允許下架，或是商品同時存在上架及下架清單";
                            res.Add("ResponseMsg", errMsg);
                            res.Add("ResponseCode", code);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "721";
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
                    }

                    // 如果上架清單
                    if (form.PublishBarcodeList != null && form.PublishBarcodeList.Count > 0)
                    {
                        // 檢查有沒有重複的barcode
                        var checkpublish = form.PublishBarcodeList.GroupBy(x => x).Where(x => x.Count() > 1).Select(g => new { g.Key }).ToList();
                        if (checkpublish.Count > 0)
                        {
                            string b = "";
                            foreach (var p in checkpublish)
                            {
                                b += p.Key + "\n";
                            }
                            int code = 701;
                            string errMsg = "[商品]條碼重複\n" + b;
                            res.Add("ResponseMsg", errMsg);
                            res.Add("ResponseCode", code);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "701";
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
                            foreach (var barcode in form.PublishBarcodeList)
                            {
                                // 檢查商品條碼是否存在
                                var p = _productRepository.Query().Where(x => x.BarCode == barcode).FirstOrDefault();
                                if (p != null)
                                {
                                    // 是否為上架商品
                                    if (p.IsPublished)
                                    {
                                        int code = 721;
                                        string errMsg = $"已上架的商品不允許上架，已下架的商品不允許下架，或是商品同時存在上架及下架清單";
                                        res.Add("ResponseMsg", errMsg);
                                        res.Add("ResponseCode", code);

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "721";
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
                                        // 是否為主商品
                                        if (!p.IsVisibleIndividually)
                                        {
                                            int code = 722;
                                            string errMsg = $"上下架的商品只能是主商品，不能為子商品";
                                            res.Add("ResponseMsg", errMsg);
                                            res.Add("ResponseCode", code);

                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "722";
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
                                    }
                                }
                                else
                                {
                                    // 商品條碼不存在
                                    int code = 701;
                                    string errMsg = $"[商品]條碼{barcode}不存在";
                                    res.Add("ResponseMsg", errMsg);
                                    res.Add("ResponseCode", code);

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "701";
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
                            }
                        }
                    }
                    // 如果下架清單
                    if (form.UnPublishBarcodeList != null && form.UnPublishBarcodeList.Count > 0)
                    {
                        // 檢查有沒有重複的barcode
                        var checkunpublish = form.UnPublishBarcodeList.GroupBy(x => x).Where(x => x.Count() > 1).Select(g => new { g.Key }).ToList();
                        if (checkunpublish.Count > 0)
                        {
                            string b = "";
                            foreach (var p in checkunpublish)
                            {
                                b += p.Key + "\n";
                            }
                            int code = 701;
                            string errMsg = "[商品]條碼重複\n" + b;
                            res.Add("ResponseMsg", errMsg);
                            res.Add("ResponseCode", code);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "701";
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
                            foreach (var barcode in form.UnPublishBarcodeList)
                            {
                                // 檢查商品條碼是否存在
                                var p = _productRepository.Query().Where(x => x.BarCode == barcode).FirstOrDefault();
                                if (p != null)
                                {
                                    // 是否為下架商品
                                    if (!p.IsPublished)
                                    {
                                        int code = 721;
                                        string errMsg = $"已上架的商品不允許上架，已下架的商品不允許下架，或是商品同時存在上架及下架清單";
                                        res.Add("ResponseMsg", errMsg);
                                        res.Add("ResponseCode", code);

                                        apiLog.RequestSystem = requestSystem;
                                        apiLog.ResponseStatusCode = "721";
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
                                        // 是否為主商品
                                        if (!p.IsVisibleIndividually)
                                        {
                                            int code = 722;
                                            string errMsg = $"上下架的商品只能是主商品，不能為子商品";
                                            res.Add("ResponseMsg", errMsg);
                                            res.Add("ResponseCode", code);

                                            apiLog.RequestSystem = requestSystem;
                                            apiLog.ResponseStatusCode = "722";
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
                                    }
                                }
                                else
                                {
                                    // 商品條碼不存在
                                    int code = 701;
                                    string errMsg = $"[商品]條碼{barcode}不存在";
                                    res.Add("ResponseMsg", errMsg);
                                    res.Add("ResponseCode", code);

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "701";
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
                            }
                        }
                    }
                }

                try
                {
                    var result = await _iExternalApiService.BatchProductPublish(form);

                    res.Add("ResponseMsg", result.Message);
                    res.Add("ResponseCode", result.Code);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = result.Code.ToString();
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
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台]既有商品上下架");

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "[EC平台]既有商品上下架";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// [EC平台]既有商品查詢
        /// API-06
        /// </summary>
        /// <returns></returns>
        [HttpPost("get-product")]
        public async Task<IActionResult> BatchProductList()
        {
            string execDesc = "API-06-[EC平台]既有商品查詢";
            _logger.LogInformation($"{execDesc}開始");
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
                apiLog.ApiId = 6;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                //apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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

                try
                {
                    var result = await _iExternalApiService.QueryProductList();

                    res.Add("ResponseMsg", "查詢成功");
                    res.Add("ResponseCode", 200);
                    res.Add("TotalCount", result.Count());
                    res.Add("TotalProductList", result);


                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = "200";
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
                catch (Exception ex)
                {
                    var res1 = new Dictionary<string, object>();

                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res1.Add("ResponseMsg", ResponseMsg);
                    res1.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    //_logger.LogError($"{ResponseMsg}", new { form });
                    ApiLog apiLog1 = new ApiLog
                    {
                        ApiId = apiLog.ApiId,
                        RequestIp = apiLog.RequestIp,
                        RequestTime = apiLog.RequestTime,
                        RequestMethod = apiLog.RequestMethod,
                        RequestHeader = apiLog.RequestHeader,
                        RequestBody = apiLog.RequestBody
                    };
                    apiLog1.ResponseStatusCode = "993";
                    apiLog1.ResponseBody = JsonConvert.SerializeObject(res1, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog1.ResponseSystem = 1;
                    apiLog1.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog1.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog1.ResponseHeader = resheader;
                    apiLog1.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog1);
                    return Json(res1);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EC平台]既有商品查詢確認");
                ApiLog apiLog2 = new ApiLog
                {
                    ApiId = apiLog.ApiId,
                    RequestIp = apiLog.RequestIp,
                    RequestTime = apiLog.RequestTime,
                    RequestMethod = apiLog.RequestMethod,
                    RequestHeader = apiLog.RequestHeader,
                    RequestBody = apiLog.RequestBody
                };
                apiLog2.ResponseSystem = 1;
                apiLog2.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog2.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog2.ResponseHeader = resheader;
                apiLog2.ErrorMessages = "[EC平台]既有商品查詢確認";
                _apiLogServiceRepository.SaveApiLog(apiLog2);
                return BadRequest();
            }
        }

        /// <summary>
        ///  [EC平台]訂單金流及發票查詢
        ///  API-48
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("ec-order-payment-invoice-query")]
        public async Task<IActionResult> EcOrderPaymentInvoiceQuery([FromBody] EcOrderPaymentInvoiceQuery form)
        {
            string execDesc = "API-48-[EC平台]訂單金流及發票查詢";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 48;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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

                //判斷參數空值
                if (form == null || string.IsNullOrEmpty(form.EcOrderNo))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                    // 換貨訂單不可查詢現金及發票
                    if (form.EcOrderNo.Contains(SimplConstants.ORDER_NUMBER_ECEXG))
                    {
                        int code = 723;
                        string errMsg = $"{form.EcOrderNo}為換貨單，換貨單無金流及發票資訊";
                        res.Add("ResponseMsg", errMsg);
                        res.Add("ResponseCode", code);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "723";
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
                    // 判斷訂單是否存在
                    var o = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefault();
                    if (o == null)
                    {
                        int code = 705;
                        string errMsg = "查無[EC平台銷售訂單]編號資料";
                        res.Add("ResponseMsg", errMsg);
                        res.Add("ResponseCode", code);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "705";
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
                }
                try
                {
                    var result = await _iExternalApiService.EcOrderPaymentInvoice(form);

                    res.Add("EcPayList", result.EcPayList);
                    res.Add("LinePayList", result.LinePayList);
                    res.Add("InvoiceList", result.InvoiceList);
                    res.Add("ResponseMsg", result.Message);
                    res.Add("ResponseCode", result.Code);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = result.Code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = result.Message;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, execDesc);

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = $"{ex},{execDesc}";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 編輯個人資料(生日/性別)
        /// API-49
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("edit-member-data")]
        public async Task<IActionResult> EditMemberData([FromBody] EditMemberData form)
        {
            string execDesc = "API-49-[EC平台]編輯個人資料(性別/生日)";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 49;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode != 0)
                //{
                //    int code = verifyTokenCode == -5 ? 992 : 991;
                //    string errMsg = verifyTokenCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                //    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                //    res.Add("ResponseMsg", errMsg);
                //    res.Add("ResponseCode", code);
                //    return Json(res);
                //}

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
                // 檢查手機+個人代碼有沒有填寫
                if (form == null || string.IsNullOrEmpty(form.PhoneAndMilitaryNumber))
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
                else if (!string.IsNullOrEmpty(form.PhoneAndMilitaryNumber))
                {
                    if (!form.Birthday.HasValue && !form.Sex.HasValue)
                    {
                        ResponseMsg = "選填欄位請擇一輸入(生日/性別)。";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 724);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "724";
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
                    else if (form.Birthday.HasValue || form.Sex.HasValue)
                    {

                        if (form.Birthday.HasValue && form.Birthday.Value == DateTime.MinValue)
                        {
                            ResponseMsg = $"生日[{form.Birthday.Value.Year}/{form.Birthday.Value.Month}/{form.Birthday.Value.Day}]輸入錯誤。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 724);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "724";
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
                        if (form.Sex.HasValue && (form.Sex.Value <= 0 || form.Sex.Value >= 3))
                        {
                            ResponseMsg = $"性別[{form.Sex.Value}]輸入錯誤。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 724);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "724";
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
                    }
                    else
                    {
                        string mda = form.PhoneAndMilitaryNumber.ToUpper().Trim();

                        var user = await _userRepository.Query().Where(x => (x.PhoneNumber + x.MilitaryNumber).ToUpper().Equals(mda)).FirstOrDefaultAsync();
                        if (user == null)
                        {
                            ResponseMsg = "會員資料查詢失敗-手機或個人代碼錯誤。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 724);

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "724";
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
                    }
                }
                try
                {
                    _logger.LogInformation($"{execDesc}呼叫Service；參數 form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    var result = await _iExternalApiService.EditMemberData(form);

                    res.Add("ResponseCode", result.Code);
                    res.Add("ResponseMsg", result.Message);
                    _logger.LogInformation($"{execDesc}呼叫API-49 結束；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = result.Code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = result.Message;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "編輯個人資料發生錯誤");
                apiLog.ResponseStatusCode = "";
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = "編輯個人資料發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);

                return BadRequest();

            }
        }

        /// <summary>
        /// [EC平台退/換貨單]取消
        /// API-50
        /// </summary>
        /// <param name="form"></param>
        [HttpPost("ec-return-exchange-order-cancel")]
        public async Task<IActionResult> EcReturnExchangeOrderCancel([FromBody] EcReturnExchangeOrderCancelViewModel form)
        {
            string execDesc = "API-50:[EC平台退/換貨單]取消";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog
            {
                ApiId = 50,
                RequestTime = DateTime.Now,
                RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString(),
                RequestMethod = "Post",
                RequestHeader = string.Join("\n", Request.Headers),
                RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                ResponseTime = DateTime.Now,
                ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString(),
                ResponseSystem = 1,
                ResponseHeader = string.Join("\n", Response.Headers)
            };
            int reqSystem = default;
            Dictionary<string, object> respBodyDict = new();
            try
            {
                if (!IsAuth(ref reqSystem, ref respBodyDict))
                {
                    apiLog.ResponseBody = JsonConvert.SerializeObject(respBodyDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseStatusCode = respBodyDict["ResponseCode"].ToString();
                    apiLog.ErrorMessages = respBodyDict["ResponseMsg"].ToString();
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    _logger.LogInformation($"{execDesc}結束，{apiLog.ResponseBody}");
                    return Json(respBodyDict);
                }

                apiLog.RequestSystem = reqSystem;

                string ecOrderNo = form.EcOrderNo;
                string orderCancelReason = form.OrderCancelReason;
                if (string.IsNullOrEmpty(ecOrderNo) || string.IsNullOrEmpty(orderCancelReason))
                {
                    respBodyDict = new()
                    {
                        { "ResponseCode", 994 },
                        { "ResponseMsg", "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)" }
                    };
                    apiLog.ResponseBody = JsonConvert.SerializeObject(respBodyDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseStatusCode = respBodyDict["ResponseCode"].ToString();
                    apiLog.ErrorMessages = respBodyDict["ResponseMsg"].ToString();
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    _logger.LogInformation($"{execDesc}結束，{apiLog.ResponseBody}");
                    return Json(respBodyDict);
                }

                ReturnResult res = await _iExternalApiService.CancelEcReturnExchangeOrderAsync(ecOrderNo, orderCancelReason);
                respBodyDict = new()
                {
                    { "ResponseCode", res.Code },
                    { "ResponseMsg", res.Message }
                };
                apiLog.ResponseBody = JsonConvert.SerializeObject(respBodyDict, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseStatusCode = respBodyDict["ResponseCode"].ToString();
                apiLog.ErrorMessages = respBodyDict["ResponseMsg"].ToString();
                _apiLogServiceRepository.SaveApiLog(apiLog);
                _logger.LogInformation($"{execDesc}結束，{apiLog.ResponseBody}");
                return Json(respBodyDict);
            }
            catch (Exception ex)
            {
                apiLog.ErrorMessages = $"{execDesc}發生錯誤";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                _logger.LogError(ex, $"{execDesc}結束，發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// [EC平台銷售訂單]門市退貨，由ERP建立
        /// API-51
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("erp-return-ec-order")]
        public async Task<IActionResult> ErpReturnEcOrder([FromBody] ErpReturnEcOrder form)
        {
            string execDesc = "API-51-[EC平台銷售訂單]門市退貨，由ERP建立";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ApiLog apiLog = new ApiLog();
            string ResponseMsg = "";
            int code = 200;
            var res = new Dictionary<string, object>();

            try
            {
                string resheader = "";
                string reqheader = "";
                foreach (var value in Request.Headers)
                {
                    reqheader = reqheader + value.ToString() + "\n";
                }
                apiLog.ApiId = 51;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                //確認授權碼
                //int verifyTokenCode = _iExternalApiService.VerifyBearerToken(Request.HttpContext);
                //if (verifyTokenCode == 0)
                JWTVerifyResultViewModel verifyResult = _iExternalApiService.InspectBearerToken(Request.HttpContext);
                if (verifyResult.resultCode == 0 && verifyResult.platformAuth != null)
                {
                    int requestSystem = _iExternalApiService.CheckVerifyFrom(verifyResult);
                    apiLog.RequestSystem = requestSystem;
                    if (!string.IsNullOrEmpty(form.StoreNo) && !string.IsNullOrEmpty(form.EcOrderReturnNo) && !string.IsNullOrEmpty(form.OriginalOrderNo) && !string.IsNullOrEmpty(form.OrderNote) && form.OrderReturnTime != DateTime.MinValue && form.EcOrderReturnProductDetailList.Count != 0 && form.EcOrderReturnProductDetailList != null)
                    {

                        #region 門市編號為0000，非門市退貨，需填寫宅配收件人姓名/電話/地址
                        if ("0000".Equals(form.StoreNo))
                        {
                            if (string.IsNullOrEmpty(form.ReturnName) || string.IsNullOrEmpty(form.ReturnAddress) || string.IsNullOrEmpty(form.ReturnMobile))
                            {
                                // 非門市退貨請填寫收件人姓名地址電話
                                ResponseMsg = $"[EC平台退貨單]非門市退貨，請填寫姓名/手機(電話)/地址";
                                code = 834;
                                
                            }
                            else
                            {
                                code = 835;
                                if (!string.IsNullOrEmpty(form.ReturnName) && form.ReturnName.Length > 30)
                                {
                                    ResponseMsg += "姓名長度不可超過30字元。\n";
                                }
                                if (!string.IsNullOrEmpty(form.ReturnMobile) && form.ReturnMobile.Length > 20)
                                {
                                    ResponseMsg += "手機長度不可超過10字元。\n";
                                }
                                if (!string.IsNullOrEmpty(form.ReturnAddress) && form.ReturnAddress.Length > 100)
                                {
                                    ResponseMsg += "地址長度不可超過100字元。\n";
                                }
                            }
                            if (!string.IsNullOrEmpty(ResponseMsg))
                            {
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = code.ToString();
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }
                        }
                        #endregion

                        #region 檢查銷售訂單
                        User u = null;
                        int[] CheckOrderStatusList = new int[] { (int)OrderStatusSale.Picking, (int)OrderStatusSale.Shipped, (int)OrderStatusSale.Arrived, (int)OrderStatusSale.Complete };
                        var OriginalOrder = await _orderRepository.Query().Where(x => x.OrderNo == form.OriginalOrderNo && x.OrderSource == (int)OrderSource.EC && x.TransactionType == (int)OrderTransactionType.Sale).FirstOrDefaultAsync();
                        if (OriginalOrder != null)
                        {
                            if (OriginalOrder.CreatedOn.Year != DateTime.Now.Year)
                            {
                                ResponseMsg = $"銷售訂單[{OriginalOrder.OrderNo}]非今年度的訂單，無法進行退貨。";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 837);
                                _logger.LogWarning(ResponseMsg);

                                apiLog.RequestSystem = requestSystem;
                                apiLog.ResponseStatusCode = "837";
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

                            #region 檢查原訂單狀態是否為115/120/130/190
                            if (!CheckOrderStatusList.Contains(OriginalOrder.OrderStatus))
                            {
                                ResponseMsg = $"[EC平台銷售訂單]狀態非 揀貨中/配送中/已送達門市/已取貨";
                                code = 831;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = "831";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }
                            #endregion

                            #region 檢查是否為退伍軍人
                            u = await _userRepository.Query().Where(x => x.Id == OriginalOrder.CustomerId).FirstOrDefaultAsync();
                            if (u != null)
                            {
                                #region 判斷是否為退伍軍人，如果有用點數購買不可退貨 => 退點並回收已改由API-47處理，註解退伍軍人無法建立使用點數購買訂單的退貨單邏輯
                                //if (u.MemberType == 2 && OriginalOrder.TotalMilitaryPoints > 0)
                                //{
                                //    string dis = "";
                                //    if (u.DischargeTime.HasValue)
                                //    {
                                //        DateTime dischargeTime = u.DischargeTime.Value;
                                //        dis = (dischargeTime.Year - 1911) + "/" + string.Format("{0:00}", dischargeTime.Month) + "/" + string.Format("{0:00}", dischargeTime.Day);
                                //    }
                                //    ResponseMsg = $"會員已於{dis}退伍，而此筆訂單有使用核配點數支付全部或部份貨款。\n 依據陸軍總部規定,若將此訂單退貨,則所退回之核配點數將立即由陸軍總部收回,無法再使用。\n" +
                                //                                $"為保證 會員的權益,我們將停止此次退貨申請。若有退貨需求,請致電客服中心 0809-095008。";
                                //    code = 830;
                                //    _logger.LogWarning($"{ResponseMsg}", new { form });
                                //    res.Add("ResponseMsg", ResponseMsg);
                                //    res.Add("ResponseCode", code);
                                //    foreach (var value in Response.Headers)
                                //    {
                                //        resheader = resheader + value.ToString() + "\n";
                                //    }
                                //    apiLog.ResponseHeader = resheader;
                                //    apiLog.ResponseStatusCode = "830";
                                //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                //    apiLog.ResponseSystem = 1;
                                //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                //    apiLog.ResponseTime = DateTime.Now;
                                //    apiLog.ErrorMessages = ResponseMsg;
                                //    _apiLogServiceRepository.SaveApiLog(apiLog);
                                //    return Json(res);
                                //}
                                #endregion
                            }
                            else
                            {
                                ResponseMsg = "會員資料查詢失敗-無會員資料";
                                code = 802;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = "802";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }
                            #endregion

                            #region 物流明細已揀貨紀錄
                            var old = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == OriginalOrder.Id && (x.LogisticsStatusCode == (int)OrderStatusSale.Picking || x.LogisticsStatusCode == (int)OrderStatusSale.PickingPart)).FirstOrDefaultAsync();
                            if (old != null)
                            {
                                #region 生活要求，超過鑑賞期也可以透過API-51建立退貨單 => 註解查詢原訂單鑑賞期相關邏輯
                                //var rtntime = await _systemValueRepository.Query().Where(x => x.Type == SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES).FirstOrDefaultAsync();
                                //int freeEcOrderEvaluationMins = Int32.Parse(rtntime.Value);
                                //DateTime expireDate = old.LogisticsTime.AddDays(1).Date;
                                //DateTime expireTime = expireDate.AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                                //if (form.OrderReturnTime > expireTime.Date || form.OrderReturnTime < old.LogisticsTime)
                                //{
                                //    DateTime expireTimeMinusOneMin = expireTime.AddSeconds(-1);
                                //    string ex = expireTime.Year + "/" + string.Format("{0:00}", expireTime.Month) + "/" + string.Format("{0:00}", expireTime.Day);
                                //    ResponseMsg = $"退貨單成立時間(OrderReturnTime)須在取貨後到鑑賞期前({old.LogisticsTime}~{expireTimeMinusOneMin})";
                                //    res.Add("ResponseMsg", ResponseMsg);
                                //    res.Add("ResponseCode", 827);
                                //    apiLog.RequestSystem = requestSystem;
                                //    apiLog.ResponseStatusCode = "827";
                                //    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                //    apiLog.ResponseSystem = 1;
                                //    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                //    apiLog.ResponseTime = DateTime.Now;
                                //    foreach (var value in Response.Headers)
                                //    {
                                //        resheader = resheader + value.ToString() + "\n";
                                //    }
                                //    apiLog.ResponseHeader = resheader;
                                //    apiLog.ErrorMessages = ResponseMsg;
                                //    _apiLogServiceRepository.SaveApiLog(apiLog);
                                //    return Json(res);
                                //}
                                #endregion
                            }
                            else
                            {
                                ResponseMsg = "查無[EC平台銷售訂單]物流明細已揀貨紀錄";
                                code = 809;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = "809";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }
                            #endregion
                        }
                        else
                        {
                            ResponseMsg = "查無[EC平台銷售訂單]";
                            code = 809;
                            _logger.LogWarning($"{ResponseMsg}", new { form });
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", code);

                            foreach (var value in Response.Headers)
                            {
                                resheader = resheader + value.ToString() + "\n";
                            }
                            apiLog.ResponseHeader = resheader;
                            apiLog.ResponseStatusCode = "809";
                            apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            apiLog.ResponseSystem = 1;
                            apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                            apiLog.ResponseTime = DateTime.Now;
                            apiLog.ErrorMessages = ResponseMsg;
                            _apiLogServiceRepository.SaveApiLog(apiLog);
                            return Json(res);
                        }
                        #endregion

                        #region 檢查退貨商品
                        int OrgOrderType = OriginalOrder.OrderType;
                        for (int i = 0; i < form.EcOrderReturnProductDetailList.Count; i++)
                        {
                            ErpReturnOrderProductList product = form.EcOrderReturnProductDetailList[i];
                            if (string.IsNullOrEmpty(product.ProductBarCode) || product.OriginalOrderDetailNo == 0 || product.ReturnQuantity == 0)
                            {
                                ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                                code = 994;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = "994";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }

                            var pr = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();
                            //確認商品條碼
                            if (pr == null)
                            {
                                ResponseMsg = "無法查詢的[商品]條碼";
                                code = 803;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = "803";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }

                            //判斷可退貨數量
                            var OriginalOrderList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == OriginalOrder.Id).ToListAsync();
                            if (OriginalOrderList != null)
                            {
                                int isReturnFalseCount = OriginalOrderList.Count(order => !order.IsReturn && order.DetailSortNo == product.OriginalOrderDetailNo);
                                //如果條件不符，將每筆產品的錯誤訊息都加入到ResponseMsg
                                if (Math.Abs(product.ReturnQuantity) > isReturnFalseCount)
                                {
                                    ResponseMsg += product.ProductBarCode + "的退貨數量 " + product.ReturnQuantity + "超過允退數量" + isReturnFalseCount + ", \n";
                                }
                            }
                            else
                            {
                                ResponseMsg = "無法查詢訂單編號的商品明細";
                                code = 809;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = "809";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }

                            //判斷錯誤訊息是否為空
                            if (!string.IsNullOrEmpty(ResponseMsg))
                            {
                                code = 814;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", code);

                                foreach (var value in Response.Headers)
                                {
                                    resheader = resheader + value.ToString() + "\n";
                                }
                                apiLog.ResponseHeader = resheader;
                                apiLog.ResponseStatusCode = "814";
                                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                apiLog.ResponseSystem = 1;
                                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                                apiLog.ResponseTime = DateTime.Now;
                                apiLog.ErrorMessages = ResponseMsg;
                                _apiLogServiceRepository.SaveApiLog(apiLog);
                                return Json(res);
                            }
                        }
                        #endregion

                        var o = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderReturnNo).FirstOrDefaultAsync();
                        //確認是否重複成立訂單
                        if (o == null)
                        {
                            //確認門市編號
                            var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo).FirstOrDefaultAsync();
                            if (pc != null)
                            {
                                ReturnEcOrderViewModelAPI51 reovm = new ReturnEcOrderViewModelAPI51
                                {
                                    StoreNo = form.StoreNo,
                                    EcOrderReturnNo = form.EcOrderReturnNo,
                                    OrderReturnTime = form.OrderReturnTime,
                                    OriginalOrderNo = form.OriginalOrderNo,
                                    OrderNote = form.OrderNote,
                                    TotalPayment = 0,
                                    TotalMilitaryPoints = 0,
                                    ReturnTotalProductAmount = 0,
                                    ReturnTime = form.OrderReturnTime,
                                    ReturnName = form.ReturnName,
                                    ReturnMobile = form.ReturnMobile,
                                    ReturnAddress = form.ReturnAddress,
                                    ReturnMethod = OriginalOrder.PaymentMethod
                                };
                                List<EcOrderReturnProductDetailList> eorpdList = new List<EcOrderReturnProductDetailList>();
                                foreach (var rtn in form.EcOrderReturnProductDetailList)
                                {
                                    EcOrderReturnProductDetailList eorpd = new EcOrderReturnProductDetailList
                                    {
                                        OriginalOrderDetailNo = rtn.OriginalOrderDetailNo,
                                        ProductBarCode = rtn.ProductBarCode,
                                        SalePrice = 0,
                                        ReturnQuantity = rtn.ReturnQuantity,
                                        ReturnDetailTotalPrice = 0,
                                        ReturnDetailTotalPayment = 0,
                                        ReturnDetailTotalMilitaryPoints = 0
                                    };
                                    eorpdList.Add(eorpd);
                                }
                                reovm.EcOrderReturnProductDetailList = eorpdList;
                                _logger.LogInformation($"{execDesc}call service；參數:{JsonConvert.SerializeObject(reovm, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                code = await _iExternalApiService.ReturnEcOrderAPI51(u, reovm, OrgOrderType);
                                if (code == 200)
                                {
                                    ResponseMsg = "退貨訂單，建立完成";
                                    //退貨單成立通知訊息建立
                                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                                    {
                                        UserId = u.Id,
                                        OrderNo = form.OriginalOrderNo,
                                        Class = 10,
                                        IsEmail = true,
                                        IsPush = true,
                                        IsRightNow = true,
                                        IsSms = true,
                                        ScheduledDate = DateTime.Now
                                    };
                                    if (await _orderNoticeService.OrderNotice(orderNoticeForm))
                                    {
                                        _logger.LogInformation("退貨單成立通知訊息建立成功");
                                    }
                                    else
                                    {
                                        _logger.LogWarning("退貨單成立通知訊息建立失敗");
                                    }
                                }
                                else if (code == 803)
                                {
                                    ResponseMsg = "無法查詢的[商品]條碼";
                                }
                                else if (code == 815)
                                {
                                    ResponseMsg = "退貨訂單，建立失敗";
                                }
                                else
                                {
                                    ResponseMsg = "系統錯誤-資料庫無回應";
                                }
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                            }
                            else
                            {
                                ResponseMsg = "系統錯誤-查無門市編號";
                                code = 812;
                                _logger.LogWarning($"{ResponseMsg}", new { form });
                            }
                        }
                        else
                        {
                            ResponseMsg = $"[退貨單]編號重複-({form.EcOrderReturnNo})已存在";
                            code = 804;
                            _logger.LogWarning($"{ResponseMsg}", new { form });
                        }

                    }
                    else
                    {
                        ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                        code = 994;
                        _logger.LogWarning($"{ResponseMsg}", new { form });

                    }
                }
                else
                {
                    code = verifyResult.resultCode == -5 ? 992 : 991;
                    ResponseMsg = verifyResult.resultCode == -5 ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗";
                    _logger.LogWarning($"{ResponseMsg}", new { form });
                }

                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ResponseStatusCode = code.ToString();
                apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;

                if (code != 200)
                {
                    apiLog.ErrorMessages = ResponseMsg;
                }
                _apiLogServiceRepository.SaveApiLog(apiLog);

                res.Add("ResponseMsg", ResponseMsg);
                res.Add("ResponseCode", code);
                return Json(res);
            }
            catch (Exception ex)
            {
                if (ex is InvalidCipherTextException || ex is FormatException)
                {
                    _logger.LogError(ex, "解密失敗，加密金鑰不正確");
                    ResponseMsg = "解密失敗，加密金鑰不正確";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 997);

                    apiLog.ResponseStatusCode = "997";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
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
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    code = 993;
                    _logger.LogWarning(ex, $"{ResponseMsg}", new { form });
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", code);

                    apiLog.ResponseStatusCode = "993";
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    string resheader = "";
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = ResponseMsg;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
            }
        }

        private bool IsAuth(ref int reqSystem, ref Dictionary<string, object> respBodyDict)
        {
            //驗證BearerToken
            JWTVerifyResultViewModel jwt = _iExternalApiService.InspectBearerToken(Request.HttpContext);
            int resultCode = jwt.resultCode;
            if (jwt.platformAuth == null || resultCode != 0)
            {
                respBodyDict = new()
                {
                    { "ResponseCode", ((resultCode == -5) ? 992 : 991) },
                    { "ResponseMsg", ((resultCode == -5) ? "系統錯誤-非合法來源IP" : "系統錯誤-授權碼認證失敗") }
                };
                return default;
            }

            reqSystem = _iExternalApiService.CheckVerifyFrom(jwt);
            return true;
        }

        /// <summary>
        /// 更新[生活ERP]所有[紅利折抵類別]資料至[EC平台]
        /// API-52
        /// </summary>
        /// <param name="form"></param>
        [HttpPost("batch-bonus-type")]
        public async Task<IActionResult> InsertOrUpdateBonus([FromBody] InsertOrUpdateBonusViewModel form)
        {
            string execDesc = "API-52-更新[生活ERP]所有[紅利折抵類別]資料至[EC平台]";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 52;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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

                //判斷參數空值
                if (form == null || form.BonusTypeList == null || form.BonusTypeList.Count == 0)
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                    var checkBonusType = form.BonusTypeList.GroupBy(x => x.BonusType).Where(x => x.Count() > 1).Select(g => new { g.Key }).ToList();
                    if (checkBonusType.Count > 0)
                    {
                        string bonusType = "";
                        foreach (var type in checkBonusType)
                        {
                            bonusType += $"[{type.Key}]";
                        }
                        int code = 744;
                        string errMsg = $"BonusType{bonusType}不允許重複傳入";
                        res.Add("ResponseMsg", errMsg);
                        res.Add("ResponseCode", code);

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "744";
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
                    foreach (var bonusDetail in form.BonusTypeList)
                    {
                        if (bonusDetail.BonusType == 0 || string.IsNullOrEmpty(bonusDetail.Name))
                        {
                            ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 994);
                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                        if (bonusDetail.DiscountPercentage < 0 || bonusDetail.DiscountPercentage > 100)
                        {
                            ResponseMsg = $"BonusType[{bonusDetail.BonusType}]商品折抵比例上限(DiscountPercentage)錯誤，必須大於等於0且小於等於100";
                            res.Add("ResponseMsg", ResponseMsg);
                            res.Add("ResponseCode", 746);
                            _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                            apiLog.RequestSystem = requestSystem;
                            apiLog.ResponseStatusCode = "746";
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
                    }
                }

                try
                {
                    _logger.LogInformation($"{execDesc}call service，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    ReturnResult result = await _iExternalApiService.InsertOrUpdateBonus(form, LogInfoConstants.INSERT_OR_UPDATE_BONUS);

                    res.Add("ResponseMsg", result.Message);
                    res.Add("ResponseCode", result.Code);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = result.Code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = result.Code == 200 ? "" : result.Message;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, execDesc);

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = $"{ex},{execDesc}";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }

        /// <summary>
        /// 更新[生活ERP]EC銷售訂單配送資料至[EC平台]]
        /// API-53
        /// </summary>
        /// <param name="form"></param>
        [HttpPost("ec-sale-order-change-shippingdata")]
        public async Task<IActionResult> UpdateShippData([FromBody] UpdateECSaleOrderShippingData form)
        {
            string execDesc = "API-53-更新[生活ERP]EC銷售訂單配送資料至[EC平台]";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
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
                apiLog.ApiId = 53;
                apiLog.RequestIp = Request.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.RequestTime = DateTime.Now;
                apiLog.RequestMethod = "Post";
                apiLog.RequestHeader = reqheader;
                apiLog.RequestBody = JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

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

                //判斷參數空值
                if (form == null || string.IsNullOrEmpty(form.EcOrderNo))
                {
                    ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 994);
                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                    // 查EC平台銷售訂單(不限狀態皆可修改)
                    var o = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo && x.TransactionType == (int)OrderTransactionType.Sale && x.OrderSource == (int)OrderSource.EC).FirstOrDefault();
                    if (o == null)
                    {
                        ResponseMsg = "查無[EC平台銷售訂單]編號資料";
                        res.Add("ResponseMsg", ResponseMsg);
                        res.Add("ResponseCode", 705);
                        _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                        apiLog.RequestSystem = requestSystem;
                        apiLog.ResponseStatusCode = "705";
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
                       
                        if(o.ShippingMethod == (int)OrderShippingMethod.Store)  // 門市取貨
                        {
                            // 門市編號
                            if (string.IsNullOrEmpty(form.StoreNo))
                            {
                                ResponseMsg = "修改[EC平台銷售訂單]配送資訊，配送方式為[門市取貨]，門市編號必填。";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 994);
                                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                                // 查有啟用可取貨的門市
                                var pc = _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo && x.Status && x.ServiceItem3).FirstOrDefault();
                                if (pc == null)
                                {
                                    ResponseMsg = "查無取貨門市編號資料";
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 708);
                                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                                    apiLog.RequestSystem = requestSystem;
                                    apiLog.ResponseStatusCode = "708";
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
                            }
                        }
                        else if (o.ShippingMethod == (int)OrderShippingMethod.Delivery) // 宅配取貨
                        {
                            if(string.IsNullOrEmpty(form.ReceiverName) || string.IsNullOrEmpty(form.ReceiverMobile) || string.IsNullOrEmpty(form.ReceiverAddress))
                            {
                                ResponseMsg = "修改[EC平台銷售訂單]配送資訊，配送方式為[宅配至個人地址]，收件人姓名/手機/地址為必填。";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 994);
                                _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                                if (!string.IsNullOrEmpty(form.ReceiverName) && form.ReceiverName.Length > 30)
                                {
                                    ResponseMsg += "收件人姓名長度不可超過30字元。\n";
                                }
                                if (!string.IsNullOrEmpty(form.ReceiverMobile) && form.ReceiverMobile.Length > 10)
                                {
                                    ResponseMsg += "收件人手機長度不可超過10字元。\n";
                                }
                                if (!string.IsNullOrEmpty(form.ReceiverAddress) && form.ReceiverAddress.Length > 100)
                                {
                                    ResponseMsg += "收件人地址長度不可超過100字元。\n";
                                }

                                if (!string.IsNullOrEmpty(ResponseMsg))
                                {
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 994);
                                    _logger.LogWarning($"{ResponseMsg}，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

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
                            }
                        }
                    }
                }

                try
                {
                    _logger.LogInformation($"{execDesc}call service，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                    ReturnResult result = await _iExternalApiService.UpdareEcOrderNoShippingData(form);
                    res.Add("ResponseMsg", result.Message);
                    res.Add("ResponseCode", result.Code);

                    apiLog.RequestSystem = requestSystem;
                    apiLog.ResponseStatusCode = result.Code.ToString();
                    apiLog.ResponseBody = JsonConvert.SerializeObject(res, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    apiLog.ResponseSystem = 1;
                    apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                    apiLog.ResponseTime = DateTime.Now;
                    foreach (var value in Response.Headers)
                    {
                        resheader = resheader + value.ToString() + "\n";
                    }
                    apiLog.ResponseHeader = resheader;
                    apiLog.ErrorMessages = result.Code ==200 ? "": result.Message;
                    _apiLogServiceRepository.SaveApiLog(apiLog);
                    return Json(res);
                }
                catch (Exception ex)
                {
                    ResponseMsg = "系統錯誤-資料庫無回應";
                    res.Add("ResponseMsg", ResponseMsg);
                    res.Add("ResponseCode", 993);
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError($"{ResponseMsg}", new { form });

                    apiLog.ResponseStatusCode = "993";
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, execDesc);

                apiLog.ResponseSystem = 1;
                apiLog.ResponseIp = Response.HttpContext.Connection.RemoteIpAddress.ToString();
                apiLog.ResponseTime = DateTime.Now;
                string resheader = "";
                foreach (var value in Response.Headers)
                {
                    resheader = resheader + value.ToString() + "\n";
                }
                apiLog.ResponseHeader = resheader;
                apiLog.ErrorMessages = $"{ex},{execDesc}";
                _apiLogServiceRepository.SaveApiLog(apiLog);
                return BadRequest();
            }
        }
    }
}
