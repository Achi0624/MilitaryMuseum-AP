using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.OpenXmlFormats.Dml.Diagram;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Utilities;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;
using SixLabors.ImageSharp.Formats;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;

namespace SimplCommerce.Module.Core.Services
{
    public class ExternalApiService : IExternalApiService
    {
        private readonly ILogger _logger;
        private readonly IRepository<PlatformInfo> _platformInfoRepo;
        private readonly IRepository<PlatformAllowedIP> _platformAllowedIPRepo;
        private readonly IRepository<PlatformAuth> _platformAuthRepo;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<PosOrderPermission> _posOrderPermissionRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductRecord> _productRecordRepository;
        private readonly IRepository<ProductPrice> _productPriceRepository;
        private readonly IRepository<ProductOption> _productOptionRepository;
        private readonly IRepository<ProductOptionValue> _productOptionValueRepository;
        private readonly IRepository<ProductOptionCombination> _productOptionCombinationRepository;
        private readonly IRepository<ProductLink> _productLinkRepository;
        private readonly IRepository<ProductAttribute> _productAttributeRepository;
        private readonly IRepository<ProductAttributeValue> _productAttributeValueRepository;
        private readonly IRepository<ProductAttributeValueRecord> _productAttributeValueRecordRepository;
        private readonly IRepository<ProductFile> _productFileRepository;
        private readonly IRepository<ProductFileRecord> _productFileRecordRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<OrderPurchaseQuantity> _orderPurchaseQuantityRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _MilitaryPointsAdjustmentRecordRepository;
        private readonly IRepository<PaymentAdjustmentRecord> _PaymentAdjustmentRecordRepository;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IRepository<MilitaryProduct> _militaryProductRepository;
        private readonly IRepository<OrderEcpay> _orderEcpayRepository;
        private readonly IRepository<OrderLinePay> _orderLinePayRepository;
        private readonly IRepository<OrderICashPay> _orderICashPayRepository;
        private readonly IRepository<OrderICashPayRefund> _orderICashPayRefundRepository;
        private readonly IRepository<OrderInvoice> _orderInvoiceRepository;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly IRepository<UserAttributeValue> _userAttributeValueRepository;
        private readonly IRepository<Catalog_Menu> _menuRepository;
        private readonly IRepository<ProductBonus> _productBonusRepository;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountDetailRepository;
        private readonly IEcOrderReturnService _ecOrderReturnService;
        private readonly IRepository<ProductAllowedSaleType> _productAllowedSaleTypeRepository;
        private readonly IRepository<UserProductAllowed> _userProductAllowedRepository;
        private readonly IRepository<OrderRecord> _orderRecordRepository;
        private readonly IConfiguration _configuration;
        private readonly SimplDbContext _dbContext;
        private readonly ICheckEcOrderReturnService _checkEcOrderReturnService;
        private readonly IRepository<UserPointsSummary> _userPointsSummaryRepository;
        private readonly IUserPointsSummaryService _userPointsSummaryService;
        private readonly IMilitaryPointsService _militaryPointsService;


        public ExternalApiService(ILoggerFactory loggerFactory
            , IRepository<PlatformInfo> platformInfoRepo
            , IRepository<PlatformAllowedIP> platformAllowedIPRepo
            , IRepository<PlatformAuth> platformAuthRepo
            , IRepository<PosToken> posTokenRepository
            , IRepository<PosOrderPermission> posOrderPermissionRepository
            , IRepository<Product> productRepository
            , IRepository<ProductRecord> productRecordRepository
            , IRepository<ProductPrice> productPriceRepository
            , IRepository<ProductOption> productOptionRepository
            , IRepository<ProductOptionValue> productOptionValueRepository
            , IRepository<ProductOptionCombination> productOptionCombinationRepository
            , IRepository<ProductLink> productLinkRepository
            , IRepository<ProductAttribute> productAttributeRepository
            , IRepository<ProductAttributeValue> productAttributeValueRepository
            , IRepository<ProductAttributeValueRecord> productAttributeValueRecordRepository
            , IRepository<ProductFile> productFileRepository
            , IRepository<ProductFileRecord> productFileRecordRepository
            , IRepository<Order> orderRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<OrderPurchaseQuantity> orderPurchaseQuantityRepository
            , IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository
            , IRepository<SystemValue> systemValueRepository
            , IRepository<User> userRepository
            , IRepository<MilitaryPoints_AdjustmentRecord> militaryPointsAdjustmentRecordRepository
            , IRepository<PaymentAdjustmentRecord> PaymentAdjustmentRecordRepository
            , IRepository<Category> categoryRepo
            , IRepository<ECSaleableQuantity> eCSaleableQuantityRepository
            , IRepository<MilitaryProduct> militaryProductRepository
            , IRepository<OrderEcpay> orderEcpayRepository
            , IRepository<OrderInvoice> orderInvoiceRepository
            , IRepository<OrderLinePay> orderLinePayRepository
            , IRepository<OrderICashPay> orderICashPayRepository
            , IRepository<OrderICashPayRefund> orderICashPayRefundRepository
            , IRepository<UserSubData> userSubDataRepository
            , IRepository<UserAttributeValue> userAttributeValueRepository
            , IRepository<Catalog_Menu> menuRepository
            , IRepository<ProductBonus> productBonusRepository
            , IRepository<OrderDiscountDetail> orderDiscountDetailRepository
            , IEcOrderReturnService ecOrderReturnService
            , IRepository<ProductAllowedSaleType> productAllowedSaleTypeRepository
            , IRepository<UserProductAllowed> userProductAllowedRepository
            , IRepository<OrderRecord> orderRecordRepository
            , IRepository<UserPointsSummary> userPointsSummaryRepository
            , SimplDbContext dbContext
            , IConfiguration configuration
            , ICheckEcOrderReturnService checkEcOrderReturnService
            , IUserPointsSummaryService userPointsSummaryService
            , IMilitaryPointsService militaryPointsService)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _platformInfoRepo = platformInfoRepo;
            _platformAllowedIPRepo = platformAllowedIPRepo;
            _platformAuthRepo = platformAuthRepo;
            _posTokenRepository = posTokenRepository;
            _posOrderPermissionRepository = posOrderPermissionRepository;
            _productRepository = productRepository;
            _productRecordRepository = productRecordRepository;
            _productPriceRepository = productPriceRepository;
            _productOptionRepository = productOptionRepository;
            _productOptionValueRepository = productOptionValueRepository;
            _productOptionCombinationRepository = productOptionCombinationRepository;
            _productLinkRepository = productLinkRepository;
            _productAttributeRepository = productAttributeRepository;
            _productAttributeValueRepository = productAttributeValueRepository;
            _productAttributeValueRecordRepository = productAttributeValueRecordRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _orderPurchaseQuantityRepository = orderPurchaseQuantityRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _systemValueRepository = systemValueRepository;
            _userRepository = userRepository;
            _MilitaryPointsAdjustmentRecordRepository = militaryPointsAdjustmentRecordRepository;
            _PaymentAdjustmentRecordRepository = PaymentAdjustmentRecordRepository;
            _productFileRepository = productFileRepository;
            _productFileRecordRepository = productFileRecordRepository;
            _categoryRepo = categoryRepo;
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _militaryProductRepository = militaryProductRepository;
            _orderEcpayRepository = orderEcpayRepository;
            _orderInvoiceRepository = orderInvoiceRepository;
            _orderLinePayRepository = orderLinePayRepository;
            _orderICashPayRepository = orderICashPayRepository;
            _orderICashPayRefundRepository = orderICashPayRefundRepository;
            _userSubDataRepository = userSubDataRepository;
            _userAttributeValueRepository = userAttributeValueRepository;
            _ecOrderReturnService = ecOrderReturnService;
            _configuration = configuration;
            _menuRepository = menuRepository;
            _productBonusRepository = productBonusRepository;
            _orderDiscountDetailRepository = orderDiscountDetailRepository;
            _productAllowedSaleTypeRepository = productAllowedSaleTypeRepository;
            _userProductAllowedRepository = userProductAllowedRepository;
            _orderRecordRepository = orderRecordRepository;
            _dbContext = dbContext;
            _checkEcOrderReturnService = checkEcOrderReturnService;
            _userPointsSummaryRepository = userPointsSummaryRepository;
            _userPointsSummaryService = userPointsSummaryService;
            _militaryPointsService = militaryPointsService;
        }

        private async Task UpdatePlatformAuthCodeTime(PlatformAuth platformAuth)
        {
            using (var transaction = _platformAuthRepo.BeginTransaction())
            {
                string execDesc = "更新平台授權碼";
                _logger.LogInformation($"{execDesc}開始", platformAuth);
                Guid guid = Guid.NewGuid();
                DateTime currentTime = DateTime.Now;
                string bearerToken = EncryptionTool.JWTEncoder(guid, currentTime, SimplConstants.BEARER_TOKEN_EXPIRE_MINUTE);

                _logger.LogInformation($"{execDesc}確認點", bearerToken);

                platformAuth.AuthCode = guid.ToString();
                platformAuth.ExpiresTime = currentTime.AddMinutes(SimplConstants.BEARER_TOKEN_EXPIRE_MINUTE);
                platformAuth.BearerToken = bearerToken;
                platformAuth.ModifiedDate = currentTime;
                await _platformAuthRepo.SaveChangesAsync();
                _logger.LogInformation($"{execDesc}結束", platformAuth);
                transaction.Commit();
            }
        }

        private async Task<PlatformAuth> GetPlatformAuthRecord(PlatformAuth platform)
        {
            string execDesc = "取得平台授權碼";
            _logger.LogInformation($"{execDesc}開始", platform);
            var result = platform;
            if (string.IsNullOrEmpty(platform.BearerToken))
            {
                _logger.LogInformation($"{execDesc}-授權碼為空，新增授權碼");
                await UpdatePlatformAuthCodeTime(platform);
                result = _platformAuthRepo.Query().Where(item => item.ApiKey == platform.ApiKey && item.Secret == platform.Secret).FirstOrDefault();
            }
            else
            {
                bool verifyResult = EncryptionTool.JWTDecoder(platform.BearerToken);
                if (!verifyResult)
                {
                    _logger.LogInformation($"{execDesc}-授權碼過期，須更新授權碼");
                    await UpdatePlatformAuthCodeTime(platform);
                    result = _platformAuthRepo.Query().Where(item => item.ApiKey == platform.ApiKey && item.Secret == platform.Secret).FirstOrDefault();
                }
            }
            _logger.LogInformation($"{execDesc}結束", result);
            return result;
        }

        public async Task<Dictionary<string, object>> VerifyPlatformAuth(EXGetAuthorizationViewModel form, string requestIP)
        {
            string execDesc = "[SERVICE]平台取得授權碼";
            _logger.LogInformation($"{execDesc}開始，參數 form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}, requestIP:{requestIP}");
            var res = new Dictionary<string, object>();
            var pAuth = _platformAuthRepo.Query().Where(item => item.ApiKey == form.ApiKey && item.Secret == form.Secret).FirstOrDefault();
            if (pAuth != null)
            {
                var pInfo = _platformInfoRepo.Query().Where(item => item.Id == pAuth.PlatformInfoId).FirstOrDefault();
                if (pInfo != null)
                {
                    var pAllowedIpList = _platformAllowedIPRepo.Query().Where(item => item.PlatformInfoId == pInfo.Id && item.AllowedIP == requestIP).ToList();
                    _logger.LogInformation($"{execDesc}確認點，pAllowedIpList size:{pAllowedIpList.Count()}");
                    if (pAllowedIpList != null && pAllowedIpList.Count() != 0)
                    {
                        var pAuthRecord = await GetPlatformAuthRecord(pAuth);
                        res.Add("ResponseCode", 200);
                        res.Add("Authorization", pAuthRecord.BearerToken);
                        res.Add("AuthorizationExpiresTime", ((DateTime)pAuthRecord.ExpiresTime).ToString("yyyy-MM-dd HH:mm:ss"));
                        _logger.LogInformation($"{execDesc}成功");
                    }
                    else
                    {
                        string errMsg = $"系統錯誤-非合法來源IP:[{requestIP}]";
                        res.Add("ResponseCode", 992);
                        res.Add("ResponseMsg", errMsg);
                        _logger.LogWarning($"{execDesc}失敗-{errMsg}");
                    }
                }
                else
                {
                    string errMsg = "系統錯誤-ApiKey認證失敗";
                    res.Add("ResponseCode", 995);
                    res.Add("ResponseMsg", errMsg);
                    _logger.LogWarning($"{execDesc}失敗-{errMsg}-查無對應平台資訊");
                }
            }
            else
            {
                string errMsg = "系統錯誤-ApiKey認證失敗";
                res.Add("ResponseCode", 995);
                res.Add("ResponseMsg", errMsg);
                _logger.LogWarning($"{execDesc}失敗-{errMsg}-查無對應授權碼資訊");
            }
            return res;
        }

        /// <summary>
        /// 驗證BearerToken
        /// </summary>
        /// <param name="ctx">HttpContext Object</param>
        /// <returns>
        /// 0:      驗證成功
        /// -1:     無BearerToken
        /// -2:     驗證碼過期
        /// -3:     驗證碼無效
        /// -4:     查無對應驗證碼紀錄
        /// -5:     非合法來源IP
        /// -99:    Exception
        /// </returns>
        public int VerifyBearerToken(HttpContext ctx)
        {
            string execDesc = "驗證BearerToken";
            _logger.LogInformation($"{execDesc}開始");
            int code = -4;      // 預設若查無相關資料，回傳查無對應驗證碼紀錄
            try
            {
                var res = new Dictionary<string, object>();
                if (ctx != null && ctx.Request.Headers.TryGetValue("Authorization", out StringValues headerValue))
                {
                    string token = headerValue;
                    if (!string.IsNullOrEmpty(token) && token.StartsWith(EncryptionTool.BearerPrefix))
                    {
                        token = token.Substring(EncryptionTool.BearerPrefix.Length);
                        var pAuth = _platformAuthRepo.Query().Where(item => item.BearerToken == token).FirstOrDefault();
                        if (pAuth != null)
                        {
                            if (pAuth.ExpiresTime != null)
                            {
                                if (((DateTime)pAuth.ExpiresTime) < DateTime.Now)
                                {
                                    code = -2;      // 驗證碼過期
                                }
                                else
                                {
                                    string requestIP = ctx.Connection.RemoteIpAddress.ToString();
                                    var pInfo = _platformInfoRepo.Query().Where(item => item.Id == pAuth.PlatformInfoId).FirstOrDefault();
                                    if (pInfo != null)
                                    {
                                        var pAllowedIpList = _platformAllowedIPRepo.Query().Where(item => item.PlatformInfoId == pInfo.Id && item.AllowedIP == requestIP).ToList();
                                        code = (pAllowedIpList != null && pAllowedIpList.Count != 0) ? (EncryptionTool.JWTDecoder(token) ? 0 : -3) : -5;    // -5: 非合法來源IP; -3:驗證碼無效; 0: 驗證成功
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        code = -1;      // 無BearerToken
                    }
                }
                else
                {
                    code = -1;          // 無BearerToken
                }
            }
            catch (Exception ex)
            {
                code = -99;
                _logger.LogError(ex, $"{execDesc}失敗-發生例外");
            }

            switch (code)
            {
                case -1: _logger.LogWarning($"{execDesc}失敗-Header無授權碼"); break;
                case -2: _logger.LogWarning($"{execDesc}失敗-驗證碼過期"); break;
                case -3: _logger.LogWarning($"{execDesc}失敗-驗證碼無效"); break;
                case -4: _logger.LogWarning($"{execDesc}失敗-查無對應驗證碼紀錄"); break;
                case -5: _logger.LogWarning($"{execDesc}失敗-非合法來源IP"); break;
                default: _logger.LogInformation($"{execDesc}驗證成功"); break;
            }
            _logger.LogInformation($"{execDesc}結束", new { code });
            return code;
        }

        /// <summary>
        /// 驗證BearerToken
        /// </summary>
        /// <param name="ctx">HttpContext Object</param>
        /// <returns>
        /// 0:      驗證成功並回傳平台授權物件(PlatformAuth)
        /// -1:     無BearerToken
        /// -2:     驗證碼過期
        /// -3:     驗證碼無效
        /// -4:     查無對應驗證碼紀錄
        /// -5:     非合法來源IP
        /// -99:    Exception
        /// </returns>
        public JWTVerifyResultViewModel InspectBearerToken(HttpContext ctx)
        {
            string execDesc = "驗證BearerToken";
            _logger.LogInformation($"{execDesc}開始");
            JWTVerifyResultViewModel result = new JWTVerifyResultViewModel
            {
                resultCode = -4,            // 預設若查無相關資料，回傳查無對應驗證碼紀錄
                platformAuth = null
            };
            try
            {
                var res = new Dictionary<string, object>();
                if (ctx != null && ctx.Request.Headers.TryGetValue("Authorization", out StringValues headerValue))
                {
                    string token = headerValue;
                    if (!string.IsNullOrEmpty(token) && token.StartsWith(EncryptionTool.BearerPrefix))
                    {
                        token = token.Substring(EncryptionTool.BearerPrefix.Length);
                        var pAuth = _platformAuthRepo.Query().Where(item => item.BearerToken == token).FirstOrDefault();
                        if (pAuth != null)
                        {
                            if (pAuth.ExpiresTime != null)
                            {
                                if (((DateTime)pAuth.ExpiresTime) < DateTime.Now)
                                {
                                    result.resultCode = -2;      // 驗證碼過期
                                }
                                else
                                {
                                    string requestIP = ctx.Connection.RemoteIpAddress.ToString();
                                    var pInfo = _platformInfoRepo.Query().Where(item => item.Id == pAuth.PlatformInfoId).FirstOrDefault();
                                    if (pInfo != null)
                                    {
                                        var pAllowedIpList = _platformAllowedIPRepo.Query().Where(item => item.PlatformInfoId == pInfo.Id && item.AllowedIP == requestIP).ToList();
                                        result.resultCode = (pAllowedIpList != null && pAllowedIpList.Count != 0) ? (EncryptionTool.JWTDecoder(token) ? 0 : -3) : -5;    // -5: 非合法來源IP; -3:驗證碼無效; 0: 驗證成功
                                        if (result.resultCode == 0)
                                        {
                                            result.platformAuth = pAuth;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        result.resultCode = -1;      // 無BearerToken
                    }
                }
                else
                {
                    result.resultCode = -1;          // 無BearerToken
                }
            }
            catch (Exception ex)
            {
                result.resultCode = -99;
                _logger.LogError(ex, $"{execDesc}失敗-發生例外");
            }

            switch (result.resultCode)
            {
                case -1: _logger.LogWarning($"{execDesc}失敗-Header無授權碼"); break;
                case -2: _logger.LogWarning($"{execDesc}失敗-驗證碼過期"); break;
                case -3: _logger.LogWarning($"{execDesc}失敗-驗證碼無效"); break;
                case -4: _logger.LogWarning($"{execDesc}失敗-查無對應驗證碼紀錄"); break;
                case -5: _logger.LogWarning($"{execDesc}失敗-非合法來源IP"); break;
                default: _logger.LogInformation($"{execDesc}驗證成功"); break;
            }
            _logger.LogInformation($"{execDesc}結束；result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            return result;
        }

        /// <summary>
        /// 驗證UserPosToken
        /// </summary>
        /// <param name="ctx">HttpContext Object</param>
        /// <returns>
        /// true:      驗證成功
        /// false:     查無此[Token]或此[Token]已過期
        /// </returns>
        public bool VerifyUserPosToken(string token)
        {
            var posToken = _posTokenRepository.Query().Where(x => x.UserPosToken == token && x.IsAvailable == true && x.UserPosTokenExpirationTime > DateTime.Now).FirstOrDefault();
            if (posToken == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 驗證PosSaleOrderPermission
        /// </summary>
        /// <param name="ctx">HttpContext Object</param>
        /// <returns>
        /// true:      驗證成功
        /// false:     查無此[Permission]或此[Permission]已過期
        /// </returns>
        public bool VerifyPosSaleOrderPermission(string permission)
        {
            var posPermission = _posOrderPermissionRepository.Query().Where(x => x.PermissionCode == permission && x.IsAvailable == true && x.ExpirationTime > DateTime.Now).FirstOrDefault();
            if (posPermission == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// [EC平台銷售訂單]門市取貨更新商品詳細狀態
        /// </summary>
        /// <param name="detailList">List<OrderProductDetail></param>
        /// <param name="pickupTime">DateTime</param>
        public async Task UpdateOrderProductDetailStatusAsync(List<OrderProductDetail> detailList, DateTime pickupTime)
        {

            foreach (OrderProductDetail detail in detailList)
            {
                if (detail.LogisticsStatusCode == (int)OrderStatusSale.Arrived)
                {
                    detail.LogisticsStatusCode = (int)OrderStatusSale.Complete;
                    detail.PickupTime = pickupTime;
                }
                else if (detail.LogisticsStatusCode == (int)OrderStatusExchange.Arrived)
                {
                    detail.LogisticsStatusCode = (int)OrderStatusExchange.Complete;
                    detail.PickupTime = pickupTime;
                }
                await _orderProductDetailRepository.SaveChangesAsync();
            }
        }

        /// <summary>
        /// [EC平台銷售訂單]門市取貨更新物流狀態
        /// </summary>
        /// <param name="detailList">List<OrderProductDetail></param>
        /// <param name="pickupTime">DateTime</param>
        public async Task UpdateOrderLogisticsDetail(long orderId, int status)
        {
            var old = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == orderId).ToList();

            if (old != null && old.Count > 0)
            {
                if (status >= (int)OrderStatusSale.Picking)
                {
                    var old115 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Picking).ToList();
                    if (old115.Count == 0)
                    {
                        var old116 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.PickingPart).LastOrDefault();
                        if (old116 != null) { old116.LogisticsStatusCode = (int)OrderStatusSale.Picking; }
                    }
                }
                if (status >= (int)OrderStatusSale.Shipped)
                {
                    var old120 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Shipped).ToList();
                    if (old120.Count == 0)
                    {
                        var old121 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.ShippedPart).LastOrDefault();
                        if (old121 != null) { old121.LogisticsStatusCode = (int)OrderStatusSale.Shipped; }
                    }
                }
                if (status >= (int)OrderStatusSale.Arrived)
                {
                    var old130 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Arrived).ToList();
                    if (old130.Count == 0)
                    {
                        var old131 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.ArrivedPart).LastOrDefault();
                        if (old131 != null) { old131.LogisticsStatusCode = (int)OrderStatusSale.Arrived; }
                    }
                }
                if (status >= (int)OrderStatusSale.Complete)
                {
                    var old190 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Complete).ToList();
                    if (old190.Count == 0)
                    {
                        var old191 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.CompletePart).LastOrDefault();
                        if (old191 != null) { old191.LogisticsStatusCode = (int)OrderStatusSale.Complete; }
                    }
                }

            }
            await _orderLogisticsDetailRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 查詢EC平台門市待取貨訂單詳細資料API35
        /// </summary>
        /// <param name="orderId"></param>
        public List<EcOrderProductDetail> GetPickupEcOrderDetailAPI35(List<OrderProductDetail> detailList)
        {
            string execDesc = "API-35-查訂單商品明細";
            //_logger.LogInformation($"{execDesc}開始");
            try
            {
                List<EcOrderProductDetail> list = detailList.GroupBy(d => new { d.ProductBarCode, d.LogisticsStatusCode }).Select(group => new EcOrderProductDetail
                {
                    OrderDetailNo = group.First().DetailSortNo,
                    ProductBarCode = group.Key.ProductBarCode,
                    ProductName = group.First().ProductName,
                    ArrivalQuantity = group.Sum(group => Math.Abs(group.SaleQuantity)),
                    MeasurementsNote = group.First().MeasurementsNote,
                    LogisticsStatusCode = group.Key.LogisticsStatusCode,
                    LogisticsTrackingNumber = group.First().LogisticsTrackingNumber,
                    StoreArrivalTime = group.First().StoreArrivalTime
                }).ToList();
                //_logger.LogInformation($"{execDesc}結束");
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc} 發生錯誤，orderId:{detailList.Select(x => x.OrderId).FirstOrDefault()}，EX:{ex}");
                return null;
            }
        }

        private int GetArrivalTimes(List<OrderProductDetail> detailList)
        {
            string execDesc = "API-35-查到貨次數";
            //_logger.LogInformation($"{execDesc},orderId:{detailList.Select(x => x.OrderId).FirstOrDefault()}");
            try
            {
                var groupbystatus130 = detailList.Where(d => d.LogisticsStatusCode == (int)OrderStatusSale.Arrived && d.PickupTime == null)
                .GroupBy(d => new { d.LogisticsStatusCode, d.StoreArrivalTime })
                .Select(group => new
                {
                    LogisticsStatusCode = group.Key.LogisticsStatusCode,
                    ArriveTime = group.Key.StoreArrivalTime,
                })
                .ToList();
                //_logger.LogInformation($"{execDesc},orderId:{detailList.Select(x => x.OrderId).FirstOrDefault()},到貨次數:{groupbystatus130.Count()}");
                return groupbystatus130.Count();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{execDesc} 發生錯誤，orderId:{detailList.Select(x => x.OrderId).FirstOrDefault()}，EX:{ex}");
                return -1;
            }
        }

        /// <summary>
        /// 查詢EC平台門市待取貨訂單詳細資料
        /// </summary>
        /// <param name="orderId"></param>
        public List<EcOrderProductDetail> GetPickupEcOrderDetail(long orderId)
        {
            var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId).ToList();
            /*
                        var groupbystatus130 = detailList.Where(d => d.LogisticsStatusCode == (int)OrderStatusSale.Arrived && d.PickupTime == null)
                            .GroupBy(d => new { d.ProductBarCode, d.StoreArrivalTime })
                            .Select(group => new
                            {
                                BarCode = group.Key.ProductBarCode,
                                ArriveTime = group.Key.StoreArrivalTime,
                                SaleQuantity = group.Sum(group => Math.Abs(group.SaleQuantity))
                            })
                            .ToList();
            */

            var sum = new Dictionary<long, int>();
            foreach (OrderProductDetail detail in detailList)
            {
                //if (detail.LogisticsStatusCode == 110 || detail.LogisticsStatusCode == 120 || detail.LogisticsStatusCode == 130 || detail.LogisticsStatusCode == 310 || detail.LogisticsStatusCode == 320 || detail.LogisticsStatusCode == 330)
                if (true)
                {
                    if (sum.ContainsKey(detail.ProductId) == false)
                    {
                        sum.Add(detail.ProductId, detail.SaleQuantity);
                    }
                    else
                    {
                        sum[detail.ProductId] = sum[detail.ProductId] + detail.SaleQuantity;
                    }
                }
            }

            List<EcOrderProductDetail> list = new List<EcOrderProductDetail>();
            var check = new Dictionary<long, int>();
            foreach (OrderProductDetail detail in detailList)
            {
                if (check.ContainsKey(detail.ProductId) == false)
                {
                    check.Add(detail.ProductId, sum[detail.ProductId]);
                    EcOrderProductDetail productDetail = new EcOrderProductDetail
                    {
                        OrderDetailNo = detail.DetailSortNo,
                        ProductBarCode = detail.ProductBarCode,
                        ProductName = detail.ProductName,
                        ArrivalQuantity = sum[detail.ProductId],
                        MeasurementsNote = detail.MeasurementsNote,
                        // LogisticsStatusCode = detail.LogisticsStatusCode
                    };
                    list.Add(productDetail);
                }
            }
            return list;
        }

        /// <summary>
        /// 查詢允退期限內[EC平台銷售訂單]明細
        /// </summary>
        /// <param name="orderId"></param>
        public List<ReturnEcOrderProductDetail> GetReturnEcOrderDetail(long orderId)
        {
            SystemValue systemValue = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.FREE_EC_ORDER_EVALUATION_TIMES).FirstOrDefault();
            int freeEcOrderEvaluationMins = int.Parse(systemValue.Value);
            DateTime currentDate = DateTime.Now;
            //var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId && x.IsReturn == false
            //    && currentDate < x.PickupTime.Value.AddDays(freeEcOrderEvaluationMins) && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 340)).ToList();
            var old = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == orderId && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 340)).FirstOrDefault();
            List<ReturnEcOrderProductDetail> list = new List<ReturnEcOrderProductDetail>();
            if (old != null)
            {
                DateTime expireDate = old.LogisticsTime.AddDays(1).Date;
                DateTime expireTime = expireDate.AddMinutes(freeEcOrderEvaluationMins);   //改為分鐘
                DateTime now = DateTime.Now;
                if (now <= expireTime)
                {
                    var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId && x.IsReturn == false && (x.LogisticsStatusCode == 190 || x.LogisticsStatusCode == 340)).ToList();     //改為分鐘
                    var discountDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == orderId).ToList();

                    // 使用 GroupJoin 方法實現 left join
                    var leftJoinList = detailList.GroupJoin(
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
                    foreach (OrderProductDetail detail in detailList)
                    {
                        var leftJoinDetail = leftJoinList.Where(x => x.Id == detail.Id).FirstOrDefault();
                        ReturnEcOrderProductDetail returnDetail = new ReturnEcOrderProductDetail();
                        returnDetail.OrderDetailNo = detail.DetailSortNo;
                        returnDetail.ProductBarCode = detail.ProductBarCode;
                        returnDetail.ProductName = detail.ProductName;
                        returnDetail.SalePrice = detail.SalePrice;
                        returnDetail.SaleQuantity = detail.SaleQuantity;
                        returnDetail.DetailTotalPrice = detail.DetailTotalPrice;
                        returnDetail.DetailTotalPayment = detail.DetailTotalPayment;
                        returnDetail.DetailTotalMilitaryPoints = detail.DetailTotalMilitaryPoints;
                        //returnDetail.DetailBonusDiscountPrice = leftJoinDetail.BonusDiscountPrice;
                        //returnDetail.DetailVoucherDiscountPrice = leftJoinDetail.VoucherDiscountPrice;
                        //returnDetail.DetailTotalBonus = leftJoinDetail.Bonus;
                        //returnDetail.DetailTotalDiscountPrice = leftJoinDetail.BonusDiscountPrice + leftJoinDetail.VoucherDiscountPrice;
                        returnDetail.MeasurementsNote = detail.MeasurementsNote;

                        list.Add(returnDetail);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 取得[EC平台退貨訂單]資料
        /// </summary>
        /// <param name="orderId"></param>
        public List<EcOrderList> GetEcReturnOrder(DateTime returnTimeStart, DateTime returnTimeEnd)
        {
            List<Order> orders = _orderRepository.Query().Where(x => x.CreatedOn < returnTimeEnd && x.CreatedOn > returnTimeStart && x.TransactionType == 2).ToList();
            List<EcOrderList> EcOrderReturnProductDetailList = new List<EcOrderList>();
            if (orders.Count > 0)
            {
                for (int i = 0; i < orders.Count; i++)
                {
                    Order oriOder = _orderRepository.Query().Where(item => item.OrderNo == orders[i].OriginalEcOrderNo).FirstOrDefault();
                    if (oriOder != null && oriOder.OrderSource == 1)
                    {
                        var UserData = _userRepository.Query().Where(x => x.Id == orders[i].CustomerId).FirstOrDefault();
                        EcOrderList EcOrderReturnItem = new EcOrderList();
                        EcOrderReturnItem.EcOrderReturnNo = orders[i].OrderNo;
                        EcOrderReturnItem.OrderReturnTime = orders[i].CreatedOn.DateTime;
                        EcOrderReturnItem.OriginalOrderNo = orders[i].OriginalEcOrderNo;
                        EcOrderReturnItem.OrderNote = orders[i].OrderNote;
                        EcOrderReturnItem.ReturnAndExchangeCount = 0;
                        EcOrderReturnItem.TotalPayment = orders[i].TotalPayment;
                        EcOrderReturnItem.TotalMilitaryPoints = orders[i].TotalMilitaryPoints;
                        EcOrderReturnItem.ReturnTotalProductAmount = orders[i].TotalProductAmount;
                        EcOrderReturnItem.ShippingFeeOriginalPrice = orders[i].ShippingFeeOriginalPrice;
                        EcOrderReturnItem.ShippingFeeDiscountPrice = orders[i].ShippingFeeDiscountPrice;
                        EcOrderReturnItem.ShippingFee = orders[i].ShippingFee;
                        EcOrderReturnItem.ReturnMethod = orders[i].PaymentMethod;
                        EcOrderReturnItem.ReturnTime = orders[i].PaymentTime;
                        EcOrderReturnItem.MilitaryNumber = UserData.MilitaryNumber;
                        EcOrderReturnItem.Nickname = UserData.Nickname;
                        EcOrderReturnItem.ReceiverName = orders[i].ReceiverName;
                        EcOrderReturnItem.ReceiverMobile = orders[i].ReceiverMobile;
                        EcOrderReturnItem.ReceiverAddress = orders[i].ReceiverAddress;
                        EcOrderReturnItem.ReceiverAddressIsElevator = orders[i].ReceiverAddressIsElevator;
                        EcOrderReturnItem.TotalBonus = orders[i].TotalBonus + (int)orders[i].TotalVoucherDiscountPrice;
                        EcOrderReturnItem.TotalBonusDiscountPrice = orders[i].TotalBonusDiscountPrice + (int)orders[i].TotalVoucherDiscountPrice;
                        EcOrderReturnItem.TotalDiscountPrice = orders[i].TotalDiscountPrice;
                        //EcOrderReturnItem.TotalVoucherDiscountPrice = orders[i].TotalVoucherDiscountPrice;

                        var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orders[i].Id).ToList();
                        List<EcOrderReturnProductDetailList> allDetail = new List<EcOrderReturnProductDetailList>();
                        for (int y = 0; y < detailList.Count; y++)
                        {
                            var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detailList[y].OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();
                            var discountDetail = _orderDiscountDetailRepository.Query().Where(x => x.OPDId == detailList[y].Id && x.OrderId == detailList[y].OrderId).ToList();

                            EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                            productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno;
                            productDetail.ProductBarCode = detailList[y].ProductBarCode;
                            productDetail.ProductName = detailList[y].ProductName;
                            productDetail.SalePrice = detailList[y].SalePrice;
                            productDetail.ReturnQuantity = detailList[y].SaleQuantity;
                            productDetail.ReturnDetailTotalPrice = detailList[y].DetailTotalPrice;
                            productDetail.ReturnDetailTotalPayment = detailList[y].DetailTotalPayment;
                            productDetail.ReturnDetailTotalMilitaryPoints = detailList[y].DetailTotalMilitaryPoints;
                            
                            if (discountDetail != null && discountDetail.Count > 0)
                            {
                                decimal voucherDiscount = 0;
                                decimal bonusDiscount = 0;
                                int bonus = 0;
                                foreach(var discount in discountDetail)
                                {
                                    if(discount.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                    {
                                        voucherDiscount += discount.DiscountPrice;
                                    }
                                    else if(discount.DiscountType == DiscountType.DISCOUNTTYPE_BONUS)
                                    {
                                        bonus += discount.Bonus;
                                        bonusDiscount += discount.DiscountPrice;
                                    }
                                }
                                productDetail.ReturnDetailBonus = bonus + (int)voucherDiscount;
                                //productDetail.ReturnDetailVoucherDiscountPrice = voucherDiscount;
                                //productDetail.ReturnDetailBonusDiscountPrice = bonusDiscount;
                                productDetail.ReturnDetailDiscountPrice = voucherDiscount + bonusDiscount;
                            }
                            else
                            {
                                productDetail.ReturnDetailBonus = 0;
                                productDetail.ReturnDetailDiscountPrice = 0;
                                //productDetail.ReturnDetailVoucherDiscountPrice = 0;
                                //productDetail.ReturnDetailBonusDiscountPrice = 0;
                            }

                            allDetail.Add(productDetail);
                        }
                        EcOrderReturnItem.EcOrderReturnProductDetailList = allDetail;
                        EcOrderReturnProductDetailList.Add(EcOrderReturnItem);
                    }
                }
            }
            return EcOrderReturnProductDetailList;
        }

        /// <summary>
        /// 取得[EC平台換貨訂單]資料
        /// </summary>
        /// <param name="orderId"></param>
        public List<EcOrderExchangeItem> GetEcExchangeOrder(DateTime returnTimeStart, DateTime returnTimeEnd)
        {
            List<Order> orders = _orderRepository.Query().Where(x => x.CreatedOn < returnTimeEnd && x.CreatedOn > returnTimeStart && x.TransactionType == 3
                    && x.OrderSource == 1).ToList();
            List<EcOrderExchangeItem> EcOrderExchangeProductDetailList = new List<EcOrderExchangeItem>();
            if (orders.Count > 0)
            {
                for (int i = 0; i < orders.Count; i++)
                {
                    EcOrderExchangeItem ExchangeItem = new EcOrderExchangeItem();
                    // 退貨明細
                    //var detaiReturnlList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orders[i].Id && x.IsExchange == false).ToList();
                    // 換貨明細
                    //var detaiExchangelList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orders[i].Id && x.IsExchange.HasValue && x.IsExchange.Value).ToList();
                    var detaiExchangelList = _orderProductDetailRepository.Query().Where(x => x.OrderId == orders[i].Id).ToList();
                    //List<EcOrderReturnProductDetailList> allReturnProductDetail = new List<EcOrderReturnProductDetailList>();
                    List<EcOrderExchangeProductDetail> allExchangeProductDetail = new List<EcOrderExchangeProductDetail>();
                    var UserData = _userRepository.Query().Where(x => x.Id == orders[i].CustomerId).FirstOrDefault();
                    ExchangeItem.EcExchangeOrderNo = orders[i].OrderNo;
                    ExchangeItem.OrderType = orders[i].OrderType;
                    ExchangeItem.OrderTime = orders[i].CreatedOn.DateTime;
                    ExchangeItem.OriginalOrderNo = orders[i].OriginalEcOrderNo;
                    ExchangeItem.OrderNote = orders[i].OrderNote;
                    ExchangeItem.ReturnAndExchangeCount = 0;
                    ExchangeItem.TotalProductAmount = orders[i].TotalProductAmount;
                    ExchangeItem.TotalPayment = orders[i].TotalPayment;
                    ExchangeItem.TotalMilitaryPoints = orders[i].TotalMilitaryPoints;
                    ExchangeItem.ShippingFeeOriginalPrice = orders[i].ShippingFeeOriginalPrice;
                    ExchangeItem.ShippingFeeDiscountPrice = orders[i].ShippingFeeDiscountPrice;
                    ExchangeItem.ShippingFee = orders[i].ShippingFee;
                    ExchangeItem.PaymentMethod = orders[i].PaymentMethod;
                    ExchangeItem.PaymentTime = orders[i].PaymentTime;
                    ExchangeItem.CreditCardInstallmentTerm = orders[i].CreditCardInstallmentTerm;
                    ExchangeItem.CreditCardFirst6Digits = orders[i].CreditCardFirst6Digits;
                    ExchangeItem.CreditCardLast4Digits = orders[i].CreditCardLast4Digits;
                    ExchangeItem.CreditCardInstitution = orders[i].CreditCardInstitution;
                    ExchangeItem.InvoiceNo = orders[i].InvoiceNo;
                    ExchangeItem.InvoiceAmount = orders[i].InvoiceAmount;
                    ExchangeItem.InvoiceType = orders[i].InvoiceType;
                    ExchangeItem.InvoiceTime = orders[i].InvoiceTime;
                    ExchangeItem.InvoiceUniformNumbers = orders[i].InvoiceUniformNumbers;
                    ExchangeItem.InvoiceTitle = orders[i].InvoiceTitle;
                    ExchangeItem.InvoiceMobileCarrierNumber = orders[i].InvoiceMobileCarrierNumber;
                    ExchangeItem.InvoiceDonate = orders[i].InvoiceDonate;
                    ExchangeItem.MilitaryNumber = UserData.MilitaryNumber;
                    ExchangeItem.Nickname = UserData.Nickname;
                    ExchangeItem.ShippingMethod = orders[i].ShippingMethod;
                    ExchangeItem.StoreNo = orders[i].StoreNo;
                    ExchangeItem.ReceiverName = orders[i].ReceiverName;
                    ExchangeItem.ReceiverMobile = orders[i].ReceiverMobile;
                    ExchangeItem.ReceiverAddress = orders[i].ReceiverAddress;
                    ExchangeItem.ReceiverAddressIsElevator = orders[i].ReceiverAddressIsElevator;
                    //找每筆訂單的退換貨資料

                    for (int y = 0; y < detaiExchangelList.Count; y++)
                    {
                        var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detaiExchangelList[y].OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();

                        EcOrderExchangeProductDetail productDetail = new EcOrderExchangeProductDetail();
                        productDetail.OrderDetailNo = detaiExchangelList[y].DetailSortNo; ;
                        productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno;
                        productDetail.ProductBarCode = detaiExchangelList[y].ProductBarCode;
                        productDetail.ProductName = detaiExchangelList[y].ProductName;
                        productDetail.SalePrice = detaiExchangelList[y].SalePrice;
                        productDetail.SaleQuantity = detaiExchangelList[y].SaleQuantity;
                        productDetail.DetailTotalPrice = detaiExchangelList[y].DetailTotalPrice;
                        productDetail.DetailTotalPayment = detaiExchangelList[y].DetailTotalPayment;
                        productDetail.DetailTotalMilitaryPoints = detaiExchangelList[y].DetailTotalMilitaryPoints;
                        allExchangeProductDetail.Add(productDetail);
                    }
                    //for (int x = 0; x < detaiReturnlList.Count; x++)
                    //{
                    //    EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                    //    productDetail.OriginalOrderDetailNo = x + 1;
                    //    productDetail.ProductBarCode = detaiReturnlList[x].ProductBarCode;
                    //    productDetail.ProductName = detaiReturnlList[x].ProductName;
                    //    productDetail.SalePrice = detaiReturnlList[x].SalePrice;
                    //    productDetail.ReturnQuantity = detaiReturnlList.Count;
                    //    productDetail.ReturnDetailTotalPrice = detaiReturnlList[x].DetailTotalPayment;
                    //    productDetail.ReturnDetailTotalMilitaryPoints = detaiReturnlList[x].DetailTotalMilitaryPoints;
                    //    allReturnProductDetail.Add(productDetail);
                    //}
                    ExchangeItem.EcOrderExchangeProductDetailList = allExchangeProductDetail;
                    //ExchangeItem.EcOrderReturnProductDetailList = allReturnProductDetail;
                    EcOrderExchangeProductDetailList.Add(ExchangeItem);
                }
            }
            return EcOrderExchangeProductDetailList;
        }

        /// <summary>
        /// 取得[EC平台銷售訂單]取消資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public List<CheckEcSaleOrderCancelDetail> CheckEcSaleOrderCancel(DateTime cancelTimeStart, DateTime cancelTimeEnd)
        {
            List<CheckEcSaleOrderCancelDetail> ecOrderCancelList = new List<CheckEcSaleOrderCancelDetail>();
            var orderList = _orderRepository.Query().Where(x => x.CancelTime > cancelTimeStart && x.CancelTime < cancelTimeEnd).ToList();
            foreach (Order order in orderList)
            {
                if (order.OrderStatus != 100 || order.OrderSource != 1 || order.TransactionType != 1)
                {
                    continue;
                }

                CheckEcSaleOrderCancelDetail orderDetail = new CheckEcSaleOrderCancelDetail();
                orderDetail.EcOrderNo = order.OrderNo;
                orderDetail.OrderCancelTime = order.CancelTime;
                orderDetail.OrderCancelReason = order.CancelReason;

                ecOrderCancelList.Add(orderDetail);
            }
            return ecOrderCancelList;
        }

        /// <summary>
        /// 取得[EC平台銷售訂單]成立資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public List<CheckEcSaleOrderDetail> CheckEcSaleOrder(String apiKey, String secret, DateTime orderTimeStart, DateTime orderTimeEnd)
        {
            var res = new Dictionary<string, object>();
            List<CheckEcSaleOrderDetail> ecOrderList = new List<CheckEcSaleOrderDetail>();
            var orderList = _orderRepository.Query().Where(x => x.CreatedOn > orderTimeStart && x.CreatedOn < orderTimeEnd).ToList();

            foreach (Order order in orderList)
            {
                var sum = new Dictionary<long, int>();
                var payment = new Dictionary<long, decimal>();
                var militaryPoints = new Dictionary<long, decimal>();
                var bonus = new Dictionary<long, int>();
                var discountPrice = new Dictionary<long, decimal>();
                var UserData = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                if (order.OrderSource != 1 || order.TransactionType != 1)
                {
                    continue;
                }

                if (order.OrderStatus == 100)
                {
                    continue;
                }
                var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                var bonusDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();

                // 商品明細以及紅利明細 使用 GroupJoin 方法實現 left join
                var leftJoinList = detailList.GroupJoin(
                    bonusDetailList,
                    detail => detail.Id,
                    bonusDetail => bonusDetail.OPDId,
                    (detail, bonusDetail) => new
                    {
                        detail.ProductId,
                        detail.SaleQuantity,
                        detail.DetailTotalPayment,
                        detail.DetailTotalMilitaryPoints,
                        detail.DetailSortNo,
                        detail.ProductBarCode,
                        detail.ProductName,
                        detail.SalePrice,
                        detail.MeasurementsNote,
                        Bonus = bonusDetail.Select(bonusDetail => bonusDetail.Bonus).FirstOrDefault(),
                        DiscountPrice = bonusDetail.Select(bonusDetail => bonusDetail.DiscountPrice).FirstOrDefault()
                    }
                );

                foreach (var detail in leftJoinList)
                {
                    if (sum.ContainsKey(detail.ProductId) == false)
                    {
                        sum.Add(detail.ProductId, detail.SaleQuantity);
                        payment.Add(detail.ProductId, detail.DetailTotalPayment);
                        militaryPoints.Add(detail.ProductId, detail.DetailTotalMilitaryPoints);
                        bonus.Add(detail.ProductId, detail.Bonus);
                        discountPrice.Add(detail.ProductId, detail.DiscountPrice);
                    }
                    else
                    {
                        sum[detail.ProductId] = sum[detail.ProductId] + detail.SaleQuantity;
                        payment[detail.ProductId] = payment[detail.ProductId] + detail.DetailTotalPayment;
                        militaryPoints[detail.ProductId] = militaryPoints[detail.ProductId] + detail.DetailTotalMilitaryPoints;
                        bonus[detail.ProductId] = bonus[detail.ProductId] + detail.Bonus;
                        discountPrice[detail.ProductId] = discountPrice[detail.ProductId] + detail.DiscountPrice;
                    }
                }

                List<EcSaleOrderProductDetail> list = new List<EcSaleOrderProductDetail>();
                var check = new Dictionary<long, int>();
                foreach (OrderProductDetail detail in detailList)
                {
                    var productData = _productRepository.Query().Where(x => x.BarCode == detail.ProductBarCode).FirstOrDefault();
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
                        productDetail.DetailTotalBonus = bonus[detail.ProductId];
                        productDetail.DetailTotalDiscountPrice = discountPrice[detail.ProductId];
                        if (productData != null)
                            productDetail.MeasrueType = productData.MeasrueType;
                        productDetail.MeasurementsNote = detail.MeasurementsNote;
                        productDetail.OrderDetailNote = detail.OrderDetailNote;

                        list.Add(productDetail);
                    }
                }

                CheckEcSaleOrderDetail orderDetail = new CheckEcSaleOrderDetail();
                orderDetail.EcOrderNo = order.OrderNo;
                orderDetail.OrderTime = order.CreatedOn.DateTime;
                orderDetail.OrderType = order.OrderType;
                orderDetail.IsCurrentSize = order.IsCurrentSize;
                orderDetail.MeasurementsStoreNo = order.MeasurementsStoreNo;
                orderDetail.ReservationTime = order.ReservationTime;
                //orderDetail.MeasurementsTime = order.MeasurementsTime;
                orderDetail.OrderNote = order.OrderNote;
                orderDetail.TotalPayment = order.TotalPayment;
                orderDetail.TotalMilitaryPoints = order.TotalMilitaryPoints;
                orderDetail.TotalProductAmount = order.TotalProductAmount;
                orderDetail.ShippingFeeOriginalPrice = order.ShippingFeeOriginalPrice;
                orderDetail.ShippingFeeDiscountPrice = order.ShippingFeeDiscountPrice;
                orderDetail.ShippingFee = order.ShippingFee;
                orderDetail.PaymentMethod = order.PaymentMethod;
                orderDetail.PaymentTime = order.PaymentTime;
                orderDetail.CreditCardInstallmentTerm = order.CreditCardInstallmentTerm;
                orderDetail.CreditCardFirst6Digits = order.CreditCardFirst6Digits;
                orderDetail.CreditCardLast4Digits = order.CreditCardLast4Digits;
                orderDetail.CreditCardInstitution = order.CreditCardInstitution;
                orderDetail.InvoiceNo = order.InvoiceNo;
                orderDetail.InvoiceAmount = order.InvoiceAmount;
                orderDetail.InvoiceType = order.InvoiceType;
                orderDetail.InvoiceTime = order.InvoiceTime;
                orderDetail.InvoiceUniformNumbers = order.InvoiceUniformNumbers;
                orderDetail.InvoiceTitle = order.InvoiceTitle;
                orderDetail.InvoiceMobileCarrierNumber = order.InvoiceMobileCarrierNumber;
                orderDetail.InvoiceDonate = order.InvoiceDonate;
                orderDetail.MilitaryNumber = UserData.MilitaryNumber;
                orderDetail.Nickname = UserData.Nickname;
                orderDetail.ShippingMethod = order.ShippingMethod;
                orderDetail.StoreNo = order.StoreNo;
                orderDetail.ReceiverName = order.ReceiverName != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverName) : order.ReceiverName;          //OK    
                orderDetail.ReceiverMobile = order.ReceiverMobile != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverMobile) : order.ReceiverMobile;      //OK
                orderDetail.ReceiverAddress = order.ReceiverAddress != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverAddress) : order.ReceiverAddress;    //OK
                orderDetail.ReceiverAddressIsElevator = order.ReceiverAddressIsElevator;
                orderDetail.MemberSex = UserData.Sex;
                orderDetail.MeasurementsData = order.MeasurementsData;
                orderDetail.UpperMeasurementsData = order.UpperMeasurementsData;
                orderDetail.LowerMeasurementsData = order.LowerMeasurementsData;
                orderDetail.CoatMeasurementsData = order.CoatMeasurementsData;
                orderDetail.OtherMeasurementsData = order.OtherMeasurementsData;
                orderDetail.EcOrderProductDetailList = list;
                orderDetail.TotalBonus = order.TotalBonus;
                orderDetail.TotalBonusDiscountPrice = order.TotalBonusDiscountPrice;
                orderDetail.TotalDiscountPrice = order.TotalDiscountPrice;
                //orderDetail.CustomerOrderNote = order.CustomerOrderNote;

                string preOrderShippingDate = "";
                if (order.PreOrderShippingDate != null)
                {
                    preOrderShippingDate = order.PreOrderShippingDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
                }
                orderDetail.PreOrderShippingDate = preOrderShippingDate;

                ecOrderList.Add(orderDetail);
            }

            return ecOrderList;
        }

        /// <summary>
        /// [EC平台銷售訂單]成立
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public EcSaleOrderRequest EcSaleOrder(String apiKey, String secret, Order order)
        {
            var sum = new Dictionary<long, int>();
            var payment = new Dictionary<long, decimal>();
            var militaryPoints = new Dictionary<long, decimal>();
            var bonus = new Dictionary<long, int>();
            //var voucher = new Dictionary<long, decimal>();
            var discountPrice = new Dictionary<long, decimal>();


            var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
            var discountDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();

            // 商品明細, 紅利明細, 購物金 使用 GroupJoin 方法實現 left join
            var leftJoinList = detailList.GroupJoin(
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
                    x.detail.MeasurementsNote,
                    x.detail.OrderDetailNote,
                    x.BonusDiscountPrice,
                    x.VoucherDiscountPrice,
                    x.Bonus
                })
                .OrderBy(x => x.Id);

            foreach (var detail in leftJoinList)
            {
                if (sum.ContainsKey(detail.ProductId) == false)
                {
                    sum.Add(detail.ProductId, detail.SaleQuantity);
                    payment.Add(detail.ProductId, detail.DetailTotalPayment);
                    militaryPoints.Add(detail.ProductId, detail.DetailTotalMilitaryPoints);
                    bonus.Add(detail.ProductId, detail.Bonus + (int)detail.VoucherDiscountPrice);
                    //voucher.Add(detail.ProductId, detail.VoucherDiscountPrice);
                    discountPrice.Add(detail.ProductId, detail.BonusDiscountPrice+detail.VoucherDiscountPrice);
                }
                else
                {
                    sum[detail.ProductId] = sum[detail.ProductId] + detail.SaleQuantity;
                    payment[detail.ProductId] = payment[detail.ProductId] + detail.DetailTotalPayment;
                    militaryPoints[detail.ProductId] = militaryPoints[detail.ProductId] + detail.DetailTotalMilitaryPoints;
                    bonus[detail.ProductId] = bonus[detail.ProductId] + detail.Bonus + (int)detail.VoucherDiscountPrice;
                    //voucher[detail.ProductId] = voucher[detail.ProductId] + detail.VoucherDiscountPrice;
                    discountPrice[detail.ProductId] = discountPrice[detail.ProductId] + detail.BonusDiscountPrice + detail.VoucherDiscountPrice;
                }
            }

            List<EcSaleOrderProductDetail> list = new List<EcSaleOrderProductDetail>();
            var check = new Dictionary<long, int>();
            foreach (var detail in leftJoinList)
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
                    productDetail.DetailTotalBonus = bonus[detail.ProductId];
                    productDetail.DetailTotalDiscountPrice = discountPrice[detail.ProductId];
                    //productDetail.DetailTotalVoucherDiscountPrice = voucher[detail.ProductId];
                    productDetail.MeasurementsNote = detail.MeasurementsNote;
                    productDetail.OrderDetailNote = detail.OrderDetailNote;

                    list.Add(productDetail);
                }
            }

            var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();

            EcSaleOrderRequest req = new EcSaleOrderRequest();
            req.EcOrderNo = order.OrderNo;
            req.OrderTime = order.CreatedOn.DateTime;
            req.OrderType = order.OrderType;
            req.IsCurrentSize = order.IsCurrentSize;
            req.MeasurementsStoreNo = order.MeasurementsStoreNo;
            req.ReservationTime = order.ReservationTime;
            //req.MeasurementsTime = order.MeasurementsTime;
            req.OrderNote = order.OrderNote;
            req.TotalPayment = order.TotalPayment;
            req.TotalMilitaryPoints = order.TotalMilitaryPoints;
            req.TotalProductAmount = order.TotalProductAmount;
            req.ShippingFeeOriginalPrice = order.ShippingFeeOriginalPrice;
            req.ShippingFeeDiscountPrice = order.ShippingFeeDiscountPrice;
            req.ShippingFee = order.ShippingFee;
            req.PaymentMethod = order.PaymentMethod;
            req.PaymentTime = order.PaymentTime;
            req.CreditCardInstallmentTerm = order.CreditCardInstallmentTerm;
            req.CreditCardFirst6Digits = order.CreditCardFirst6Digits;
            req.CreditCardLast4Digits = order.CreditCardLast4Digits;
            req.CreditCardInstitution = order.CreditCardInstitution;
            req.InvoiceNo = order.InvoiceNo;
            req.InvoiceAmount = order.InvoiceAmount;
            req.InvoiceType = order.InvoiceType;
            req.InvoiceTime = order.InvoiceTime;
            req.InvoiceUniformNumbers = order.InvoiceUniformNumbers;
            req.InvoiceTitle = order.InvoiceTitle;
            req.InvoiceMobileCarrierNumber = order.InvoiceMobileCarrierNumber;
            req.InvoiceDonate = order.InvoiceDonate;
            req.ShippingMethod = order.ShippingMethod;
            req.StoreNo = order.StoreNo;
            req.ReceiverName = order.ReceiverName != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverName) : order.ReceiverName;
            req.ReceiverMobile = order.ReceiverMobile != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverMobile) : order.ReceiverMobile;
            req.ReceiverAddress = order.ReceiverAddress != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverAddress) : order.ReceiverAddress;
            req.ReceiverAddressIsElevator = order.ReceiverAddressIsElevator;
            req.EcOrderProductDetailList = list;
            req.MilitaryNumber = user.MilitaryNumber;
            req.Nickname = user.Nickname;
            req.PreOrderShippingDate = order.PreOrderShippingDate;
            req.TotalBonus = order.TotalBonus + (int)order.TotalVoucherDiscountPrice;
            req.TotalBonusDiscountPrice = order.TotalBonusDiscountPrice + order.TotalVoucherDiscountPrice;
            req.TotalDiscountPrice = order.TotalDiscountPrice;
            //req.TotalVoucherDiscountPrice = order.TotalVoucherDiscountPrice;
            //req.CustomerOrderNote = order.CustomerOrderNote;

            return req;
        }

        /// <summary>
        /// 查詢EC平台訂單門市待取貨資料Type1
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public GetPickupEcOrdersViewModel GetPickupEcOrdersListType1(string apiKey, string secret, string storeNo, string memberMobile)
        {
            string execDesc = "API-35-QueryType1";
            GetPickupEcOrdersViewModel result = new GetPickupEcOrdersViewModel();
            int[] waitingPickupList = new int[] {
                (int)OrderStatusSale.PaymentReceived,
                (int)OrderStatusSale.Picking,
                (int)OrderStatusSale.Shipped,
                (int)OrderStatusSale.Arrived,
                (int)OrderStatusExchange.PaymentReceived,
                (int)OrderStatusExchange.Picking,
                (int)OrderStatusExchange.Shipped,
                (int)OrderStatusExchange.Arrived
            };

            _logger.LogInformation($"{execDesc},查訂單列表");
            var orderList = _orderRepository.Query()
                .Include(x => x.Customer)
                .Where(x => x.StoreNo == storeNo
                    && x.OrderSource == 1
                    && waitingPickupList.Contains(x.OrderStatus))
                .Select(x => new
                {
                    x.Id,
                    x.OrderNo,
                    x.CreatedOn,
                    x.OrderType,
                    x.OrderNote,
                    x.OrderStatus,
                    x.Customer,
                    x.CustomerId,
                    x.MeasurementsTime
                })
                .ToList();
            if (orderList == null || orderList.Count == 0)
            {
                result.ResponseCode = 807;
                return result;
            }
            List<EcOrderPickup> ecOrderPickupList = new List<EcOrderPickup>();
            int count = 0;
            _logger.LogInformation($"{execDesc},進訂單列表迴圈");
            foreach (var order in orderList)
            {
                //System.Diagnostics.Debug.WriteLine("進入迴圈" + order.Id.ToString());
                var orderProductDetail = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                //var u = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();

                //加密電話
                var buyerMobile = EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.Customer.PhoneNumber);

                if (orderProductDetail != null && orderProductDetail.Count > 0)
                {
                    List<EcOrderProductDetail> list = GetPickupEcOrderDetailAPI35(orderProductDetail);
                    int arrivalTimes = GetArrivalTimes(orderProductDetail);

                    if (arrivalTimes != -1)
                    {
                        EcOrderPickup ecOrder = new EcOrderPickup
                        {
                            EcOrderNo = order.OrderNo,
                            LogisticsTrackingNumber = null,
                            StoreArrivalTime = null,
                            OrderTime = order.CreatedOn.DateTime,
                            OrderType = order.OrderType,
                            MeasurementsTime = order.MeasurementsTime,
                            OrderNote = order.OrderNote,
                            BuyerMobile = buyerMobile,
                            LogisticsStatusCode = order.OrderStatus,
                            MilitaryNumber = order.Customer.MilitaryNumber,
                            Nickname = order.Customer.Nickname,
                            EcOrderProductDetailList = list,
                            ArrivalTimes = arrivalTimes
                        };
                        ecOrderPickupList.Add(ecOrder);
                        count++;
                    }
                    else
                    {
                        result.ResponseCode = 833;
                        return result;
                    }
                }
            }
            _logger.LogInformation($"{execDesc},結束訂單列表迴圈");

            result.ResponseCode = 200;
            result.StoreNo = storeNo;
            result.MemberMobile = memberMobile == null ? "" : EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, memberMobile);
            result.EcOrderPickupDataCount = count;
            result.EcOrderPickupList = ecOrderPickupList;
            return result;
        }
        /// <summary>
        /// 查詢EC平台訂單門市待取貨資料Type2
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public GetPickupEcOrdersViewModel GetPickupEcOrdersListType2(string apiKey, string secret, long orderId, string storeNo)
        {
            GetPickupEcOrdersViewModel result = new GetPickupEcOrdersViewModel();
            int[] waitingPickupList = new int[] {
                (int)OrderStatusSale.PaymentReceived,
                (int)OrderStatusSale.Picking,
                (int)OrderStatusSale.Shipped,
                (int)OrderStatusSale.Arrived,
                (int)OrderStatusExchange.PaymentReceived,
                (int)OrderStatusExchange.Picking,
                (int)OrderStatusExchange.Shipped,
                (int)OrderStatusExchange.Arrived
            };

            var order = _orderRepository.Query().Where(x => x.Id == orderId && x.StoreNo == storeNo && x.OrderSource == 1 && waitingPickupList.Contains(x.OrderStatus)).FirstOrDefault();
            if (order == null)
            {
                result.ResponseCode = 806;
                return result;
            }
            else
            {
                List<EcOrderPickup> ecOrderPickupList = new List<EcOrderPickup>();
                var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                //加密電話
                var buyerMobile = EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.Customer.PhoneNumber);
                var orderProductDetail = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();

                if (orderProductDetail != null && orderProductDetail.Count > 0)
                {
                    List<EcOrderProductDetail> list = GetPickupEcOrderDetailAPI35(orderProductDetail);
                    int arrivalTimes = GetArrivalTimes(orderProductDetail);

                    if (arrivalTimes != -1)
                    {
                        EcOrderPickup ecOrder = new EcOrderPickup
                        {
                            EcOrderNo = order.OrderNo,
                            LogisticsTrackingNumber = null,
                            StoreArrivalTime = null,
                            OrderTime = order.CreatedOn.DateTime,
                            OrderType = order.OrderType,
                            MeasurementsTime = order.MeasurementsTime,
                            OrderNote = order.OrderNote,
                            BuyerMobile = buyerMobile,
                            LogisticsStatusCode = order.OrderStatus,
                            MilitaryNumber = user.MilitaryNumber,
                            Nickname = user.Nickname,
                            EcOrderProductDetailList = list,
                            ArrivalTimes = arrivalTimes
                        };
                        ecOrderPickupList.Add(ecOrder);
                    }
                    else
                    {
                        result.ResponseCode = 833;
                        return result;
                    }

                    Guid guid = Guid.NewGuid();
                    PosToken posToken = new PosToken();
                    posToken.UserId = user.Id;
                    posToken.PhoneNumber = user.PhoneNumber;
                    posToken.UserPosToken = guid.ToString();
                    posToken.UserPosTokenExpirationTime = DateTime.Now.AddMinutes(30); //延長至30分鐘
                    posToken.IsAvailable = true;
                    posToken.CreatedOn = DateTime.Now;
                    _posTokenRepository.Add(posToken);
                    _posTokenRepository.SaveChanges();

                    result.ResponseCode = 200;
                    result.StoreNo = storeNo;
                    result.MemberMobile = buyerMobile;
                    result.EcOrderPickupDataCount = 1;
                    result.EcOrderPickupList = ecOrderPickupList;
                    result.Token = posToken.UserPosToken;
                    result.TokenExpiresTime = posToken.UserPosTokenExpirationTime.ToString("yyyy-MM-dd HH:mm:ss"); ;

                }
                else
                {
                    result.ResponseCode = 811;
                }
            }
            return result;
        }

        /// <summary>
        /// 查詢EC平台訂單門市待取貨資料Type3
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public GetPickupEcOrdersViewModel GetPickupEcOrdersListType3(string apiKey, string secret, string moblie, string storeNo)
        {

            GetPickupEcOrdersViewModel result = new GetPickupEcOrdersViewModel();
            //將傳入的加密電話號碼進行解密
            string decryptMobile = EncryptionTool.DecryptWithPlatformAuth(apiKey, secret, moblie);
            var user = _userRepository.Query().Where(x => x.PhoneNumber == decryptMobile).FirstOrDefault();

            if (user == null)
            {
                result.ResponseCode = 802;
                return result;
            }
            else
            {
                int[] waitingPickupList = new int[] {
                (int)OrderStatusSale.PaymentReceived,
                (int)OrderStatusSale.Picking,
                (int)OrderStatusSale.Shipped,
                (int)OrderStatusSale.Arrived,
                (int)OrderStatusExchange.PaymentReceived,
                (int)OrderStatusExchange.Picking,
                (int)OrderStatusExchange.Shipped,
                (int)OrderStatusExchange.Arrived
            };
                var orderList = _orderRepository.Query().Where(x => x.CustomerId == user.Id && x.StoreNo == storeNo && x.OrderSource == 1 && waitingPickupList.Contains(x.OrderStatus)).ToList();
                if (orderList == null || orderList.Count == 0)
                {
                    result.ResponseCode = 807;
                    return result;
                }
                else
                {
                    List<EcOrderPickup> ecOrderPickupList = new List<EcOrderPickup>();
                    int count = 0;
                    foreach (Order item in orderList)
                    {
                        var orderProductDetail = _orderProductDetailRepository.Query().Where(x => x.OrderId == item.Id).ToList();
                        if (orderProductDetail != null && orderProductDetail.Count > 0)
                        {
                            List<EcOrderProductDetail> list = GetPickupEcOrderDetailAPI35(orderProductDetail);
                            int arrivalTimes = GetArrivalTimes(orderProductDetail);

                            if (arrivalTimes != -1)
                            {
                                EcOrderPickup ecOrder = new EcOrderPickup
                                {
                                    EcOrderNo = item.OrderNo,
                                    LogisticsTrackingNumber = null,
                                    StoreArrivalTime = null,
                                    OrderTime = item.CreatedOn.DateTime,
                                    OrderType = item.OrderType,
                                    MeasurementsTime = item.MeasurementsTime,
                                    OrderNote = item.OrderNote,
                                    BuyerMobile = moblie,
                                    LogisticsStatusCode = item.OrderStatus,
                                    MilitaryNumber = user.MilitaryNumber,
                                    Nickname = user.Nickname,
                                    EcOrderProductDetailList = list,
                                    ArrivalTimes = arrivalTimes
                                };
                                ecOrderPickupList.Add(ecOrder);
                                count++;
                            }
                            else
                            {
                                result.ResponseCode = 833;
                                return result;
                            }
                        }
                    }

                    Guid guid = Guid.NewGuid();
                    PosToken posToken = new PosToken();
                    posToken.UserId = user.Id;
                    posToken.PhoneNumber = user.PhoneNumber;
                    posToken.UserPosToken = guid.ToString();
                    posToken.UserPosTokenExpirationTime = DateTime.Now.AddMinutes(30); //延長至30分鐘
                    posToken.IsAvailable = true;
                    posToken.CreatedOn = DateTime.Now;
                    _posTokenRepository.Add(posToken);
                    _posTokenRepository.SaveChanges();

                    result.ResponseCode = 200;
                    result.StoreNo = storeNo;
                    result.MemberMobile = moblie;
                    result.EcOrderPickupDataCount = count;
                    result.EcOrderPickupList = ecOrderPickupList;
                    result.Token = posToken.UserPosToken;
                    result.TokenExpiresTime = posToken.UserPosTokenExpirationTime.ToString("yyyy-MM-dd HH:mm:ss"); ;

                }
            }
            return result;
        }


        /// <summary>
        /// [POS銷售訂單]銷貨訂單成立
        /// API-33
        /// </summary>
        /// <param name="u">會員</param>
        /// <param name="form">資料</param>
        public async Task<int> PosSaleOrderAsync(User u, GetPosSaleOrderViewModel form)
        {
            if (u == null) { return 802; }

            long userId = u.Id;
            _logger.LogInformation($"POS-建立訂單，user:{JsonConvert.SerializeObject(u, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            DateTime orderTime = form.OrderTime;

            bool isUsedMilitaryPointsStatus = default;
            List<OrderProductDetail> opdInsertList = new();
            List<OrderPurchaseQuantity> opqInsertList = new();
            List<OrderPurchaseQuantity> opqUpdateList = new();

            int availableMilitaryPoints = (int)form.TotalMilitaryPoints;
            Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict = new();
            Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict = new();

            var systemValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canUseMilitaryPointMemberList = systemValue != null
                ? systemValue.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();

            foreach (PosOrderProductDetail o in form.PosOrderProductDetailList)
            {
                Product p = _productRepository.Query().Where(x => x.BarCode == o.ProductBarCode).FirstOrDefault();
                if (p == null) { return 803; }

                long productId = p.Id;
                string productSn = p.SN;
                //是否符合公費提領
                bool isMilitaryPointRedeemPermitted = await IsMilitaryPointRedeemPermittedAsync(u, p, canUseMilitaryPointMemberList);
                if (isMilitaryPointRedeemPermitted)
                {
                    GetProductMilitaryPointPurchaseQuantity(orderTime, userId, productId, productSn, ref productIdDict, ref productSnDict, ref opqInsertList, ref opqUpdateList);
                }

                decimal productPrice = o.SalePrice;
                for (int i = 0; i < o.SaleQuantity; ++i)
                {
                    #region 紀錄訂單明細
                    decimal militaryPoints = default;
                    decimal payment = productPrice;
                    if (isMilitaryPointRedeemPermitted)
                    {
                        UpdateProductMilitaryPointPurchaseQuantity(productId, productSn, productPrice, ref isUsedMilitaryPointsStatus, ref militaryPoints, ref payment, ref availableMilitaryPoints, ref productIdDict, ref productSnDict);
                    }
                    opdInsertList.Add(new OrderProductDetail
                    {
                        DetailSortNo = o.OrderDetailNo,
                        ProductId = productId,
                        ProductName = p.Name,
                        ProductBarCode = p.BarCode,
                        SalePrice = productPrice,
                        SaleQuantity = 1,
                        DetailTotalPrice = productPrice,
                        DetailTotalMilitaryPoints = militaryPoints,
                        DetailTotalPayment = payment
                    });
                    #endregion
                }
            }

            using var transactionOrder = _orderRepository.BeginTransaction();
            try
            {
                string orderNo = form.PosOrderNo;
                decimal totalMilitaryPoints = Math.Abs(form.TotalMilitaryPoints);

                #region 建立訂單
                Order order = new Order
                {
                    CustomerId = userId,
                    TransactionType = 1,
                    OrderSource = 2,
                    PosStoreNo = form.StoreNo,
                    OrderNo = orderNo,
                    FirstOrderNo = orderNo,
                    IsUsedMilitaryPointsStatus = isUsedMilitaryPointsStatus,
                    TotalMilitaryPoints = totalMilitaryPoints,
                    TotalPayment = form.TotalPayment,
                    TotalProductAmount = form.TotalProductAmount,
                    PaymentTime = form.PaymentTime,
                    PaymentMethod = form.PaymentMethod,
                    InvoiceTime = form.InvoiceTime,
                    InvoiceType = form.InvoiceType,
                    InvoiceTitle = form.InvoiceTitle,
                    InvoiceNo = form.InvoiceNo,
                    InvoiceAmount = form.InvoiceAmount,
                    InvoiceUniformNumbers = form.InvoiceUniformNumbers,
                    InvoiceDonate = form.InvoiceDonate,
                    InvoiceMobileCarrierNumber = form.InvoiceMobileCarrierNumber,
                    ShippingMethod = 1,
                    OrderNote = form.OrderNote,
                    OrderStatus = 190,
                    CreditCardInstallmentTerm = form.CreditCardInstallmentTerm,
                    CreditCardInstitution = form.CreditCardInstitution,
                    CreditCardFirst6Digits = form.CreditCardFirst6Digits,
                    CreditCardLast4Digits = form.CreditCardLast4Digits,
                    CreatedOn = orderTime,
                    CreatedById = userId,
                    LatestUpdatedById = userId,
                    //暫不使用的必填項目
                    DiscountAmount = 0,
                    SubTotal = 0,
                    SubTotalWithDiscount = 0,
                    ShippingAddressId = 0,
                    BillingAddressId = 0
                };
                _logger.LogInformation($"建立訂單，order:{JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                _orderRepository.Add(order);
                await _orderRepository.SaveChangesAsync();

                #endregion

                #region 建立訂單明細
                foreach (OrderProductDetail o in opdInsertList)
                {
                    o.OrderId = order.Id;
                    o.LogisticsStatusCode = order.OrderStatus;
                }
                _orderProductDetailRepository.AddRange(opdInsertList);
                await _orderProductDetailRepository.SaveChangesAsync();
                #endregion

                #region 更新使用者公費點數、新增公費點數異動紀錄、新增或更新公費點數購買紀錄：IsUsedMilitaryPointsStatus(true)
                if (isUsedMilitaryPointsStatus)
                {
                    bool checkVersion = default;
                    int? oriUserAvailableMilitaryPoints = u.AvailableMilitaryPoints;
                    int currentMilitaryPointVersion = u.MilitaryPointVersion;
                    _logger.LogInformation($"POS訂單扣公費點數，原公費點數:{oriUserAvailableMilitaryPoints}");
                    int resultPoints = ((oriUserAvailableMilitaryPoints ?? default) - (int)totalMilitaryPoints);
                    DateTimeOffset now = DateTimeOffset.Now;

                    _logger.LogInformation($"POS訂單扣公費點數，更新公費點數:{resultPoints}");
                    while (!checkVersion)
                    {
                        _dbContext.Entry(u).State = EntityState.Detached;
                        u = _dbContext.Users.Find(userId);
                        _logger.LogInformation($"Version:{u.MilitaryPointVersion}");
                        currentMilitaryPointVersion = u.MilitaryPointVersion;
                        oriUserAvailableMilitaryPoints = u.AvailableMilitaryPoints;
                        resultPoints = (oriUserAvailableMilitaryPoints ?? default) - (int)totalMilitaryPoints;
                        if (resultPoints < 0)
                        {
                            transactionOrder.Rollback();
                            return 818;
                        }
                        _logger.LogInformation("開始更新使用者公費點數");
                        object[] paramItems = new object[]
                        {
                            new SqlParameter("@militaryPointVersion", currentMilitaryPointVersion),
                            new SqlParameter("@userId", userId),
                            new SqlParameter("@resultPoints", resultPoints),
                            new SqlParameter("@newMilitaryPointVersion", currentMilitaryPointVersion +1),
                            new SqlParameter("@now", now),
                            new SqlParameter("@originalPoints", oriUserAvailableMilitaryPoints)
                        };
                        int execResult = _dbContext.Database.ExecuteSqlRaw(
                                "update Core_User set AvailableMilitaryPoints = @resultPoints,MilitaryPointVersion = @newMilitaryPointVersion, LatestUpdatedOn = @now where MilitaryPointVersion = @militaryPointVersion and id = @userId and AvailableMilitaryPoints = @originalPoints "
                                , paramItems);
                        _logger.LogInformation($"POS訂單確認點，當前交易版本{currentMilitaryPointVersion}，更新筆數:{execResult}");
                        if (execResult != 0)
                        {
                            checkVersion = true;
                            #region 更新使用者點數摘要
                            var ups = _userPointsSummaryService.GetByValid(userId, orderTime);

                            if (ups != null)
                            {
                                while (!_userPointsSummaryService.CheckVersion(ups))
                                {
                                    ups = _userPointsSummaryService.GetById(ups.Id);
                                }

                                ups.RedeemedPoints -= (int)totalMilitaryPoints;
                                ups.AvailablePoints = resultPoints;
                                ups.LatestUpdatedOn = orderTime;
                                ups.LatestUpdatedById = userId;

                                order.UserPointsSummaryId = ups.Id;
                                await _userPointsSummaryRepository.SaveChangesAsync();
                            }
                            #endregion

                            #region 新增公費點數異動紀錄
                            _MilitaryPointsAdjustmentRecordRepository.Add(new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = userId.ToString(),
                                OrderNo = orderNo,
                                PointsYear = orderTime.Year,
                                AdjustmentTime = orderTime,
                                AdjustmentSource = SimplConstants.MP_TYPE_POS_ORDER,
                                AdjustmentMemo = SimplConstants.MP_TYPE_POS_ORDER_DESC,
                                OriginalPoints = oriUserAvailableMilitaryPoints,
                                AdjustmentPoints = (int)totalMilitaryPoints,
                                ResultPoints = resultPoints,
                                LatestUpdatedOn = orderTime,
                                LatestUpdatedById = userId,
                                UserPointsSummaryId = ups != null ? ups.Id : null
                            });

                            _logger.LogInformation($"POS訂單新增點數異動紀錄");
                            await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                            #endregion

                            #region 新增公費點數購買紀錄
                            foreach (OrderPurchaseQuantity o in opqInsertList)
                            {
                                long productId = o.ProductId;
                                if (!productIdDict.ContainsKey(productId)) { continue; }

                                o.Quantity = productIdDict[productId].PurchaseQuantity;
                                _orderPurchaseQuantityRepository.Add(o);
                            }
                            //更新公費點數購買紀錄
                            foreach (OrderPurchaseQuantity o in opqUpdateList)
                            {
                                long productId = o.ProductId;
                                if (!productIdDict.ContainsKey(productId)) { continue; }

                                o.Quantity += productIdDict[productId].PurchaseQuantity;
                            }
                            await _orderPurchaseQuantityRepository.SaveChangesAsync();
                            #endregion
                        }
                    }
                }
                #endregion
                transactionOrder.Commit();
                _logger.LogInformation($"POS訂單建立完成，order:{JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                return 200;
            }
            catch (Exception ex)
            {
                transactionOrder.Rollback();
                _logger.LogError(ex, "建立訂單發生錯誤");
                return 815;
            }
        }

        /// <summary>
        /// API-38
        /// </summary>
        /// <param name="u"></param>
        /// <param name="form"></param>
        /// <param name="OrgOrderType"></param>
        /// <returns></returns>
        public int ReturnEcOrder(User u, ReturnEcOrderViewModel form, int OrgOrderType)
        {
            string execDesc = "API-38-[EC平台銷售訂單]門市退貨";
            int code = 0;
            using var transactionOrder = _orderRepository.BeginTransaction();
            try
            {
                var order = new Order
                {
                    CustomerId = u.Id,
                    CreatedOn = form.OrderReturnTime,
                    CreatedById = u.Id,
                    LatestUpdatedOn = DateTimeOffset.Now,
                    LatestUpdatedById = u.Id,
                    ShippingMethod = (int)OrderShippingMethod.Store,
                    PosStoreNo = form.StoreNo,
                    BuyerName = null,
                    BuyerEmail = null,
                    BuyerMobile = null,
                    BuyerAddress = null,
                    ReceiverName = null,
                    ReceiverMobile = null,
                    ReceiverAddress = null,
                    PaymentMethod = form.ReturnMethod,
                    PaymentTime = form.ReturnTime,
                    OrderNote = form.OrderNote,
                    OrderNo = form.EcOrderReturnNo,
                    OrderType = OrgOrderType,
                    OrderSource = (int)OrderSource.POS,
                    OrderStatus = (int)OrderStatusReturn.ReturnedWarehouse,
                    OriginalEcOrderNo = form.OriginalOrderNo,
                    TransactionType = (int)OrderTransactionType.Return,
                    PaymentFeeAmount = 0,
                    ShippingFeeAmount = 0,
                    DiscountAmount = 0,
                    SubTotal = 0,
                    SubTotalWithDiscount = 0,
                    ShippingAddressId = 0,
                    BillingAddressId = 0,
                    IsMasterOrder = false,
                    FirstOrderNo = form.OriginalOrderNo,
                    IsAgreeInvoiceHandling = true
                };
                _orderRepository.Add(order);
                _orderRepository.SaveChanges();
                _logger.LogInformation($"{execDesc}確認點，Order訂單建立完成");

                var o1 = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderReturnNo).FirstOrDefault();
                decimal ordermp = 0;
                decimal orderpay = 0;
                int orderBonus = 0;
                decimal orderDiscountPrice = 0;
                decimal voucherDiscountPrice = 0;
                if (o1 != null)
                {
                    for (int i = 0; i < form.EcOrderReturnProductDetailList.Count; i++)
                    {
                        EcOrderReturnProductDetailList product = form.EcOrderReturnProductDetailList[i];
                        var pr = _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefault();
                        //確認商品條碼
                        if (pr == null)
                        {
                            //ResponseMsg = "無法查詢的[商品]條碼";
                            //_logger.LogWarning($"{ResponseMsg}", new { form });
                            //res.Add("ResponseMsg", ResponseMsg);
                            //res.Add("ResponseCode", code);
                            //return Json(res);
                            transactionOrder.Rollback();
                            code = 803;
                            return code;

                        }
                        else
                        {
                            //修改舊的訂單明細
                            var originalOrder = _orderRepository.Query().Where(x => x.OrderNo == form.OriginalOrderNo).FirstOrDefault();
                            originalOrder.AlterStatus = 1;
                            var originalOrderList = _orderProductDetailRepository.Query().Where(x => x.OrderId == originalOrder.Id && x.ProductBarCode == pr.BarCode).ToList();
                            /* 部分退貨*/
                            int orderProductCount = originalOrderList.Count(order => order.DetailSortNo == product.OriginalOrderDetailNo);
                            _logger.LogWarning($"orderProductCount: {orderProductCount}");
                            int count = 0, index = 0;
                            List<OrderProductDetail> originalOrderProductList = new List<OrderProductDetail>();
                            List<OrderDiscountDetail> originalOrderBonusList = new List<OrderDiscountDetail>();//新增紅利點數 2024/03/08 by Leo
                            while (count < Math.Abs(product.ReturnQuantity))
                            {
                                if (originalOrderList[index].DetailSortNo == product.OriginalOrderDetailNo)
                                {
                                    if (originalOrderList[index].IsReturn == false)
                                    {
                                        originalOrderList[index].IsReturn = true;
                                        ordermp += originalOrderList[index].DetailTotalMilitaryPoints;
                                        orderpay += originalOrderList[index].DetailTotalPayment;
                                        originalOrderList[index].LastLogisticsStatusCode = originalOrderList[index].LogisticsStatusCode;
                                        originalOrderProductList.Add(originalOrderList[index]);

                                        // OPDID查詢 ODD
                                        var oddList = _orderDiscountDetailRepository.Query().Where(x => x.OPDId == originalOrderList[index].Id).ToList();
                                        if (oddList != null && oddList.Count > 0)
                                        {
                                            foreach(var odd in oddList)
                                            {
                                                orderBonus += odd.Bonus;
                                                orderDiscountPrice += odd.DiscountPrice;
                                                if (odd.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                                {
                                                    voucherDiscountPrice += odd.DiscountPrice;
                                                }
                                                originalOrderBonusList.Add(odd);
                                            }
                                        }
                                        count++;
                                    }
                                    else
                                    {
                                        if (index < orderProductCount)
                                        {
                                            index++;
                                        }
                                        else
                                        {
                                            _logger.LogWarning("退貨數量大於可退貨的數量");
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    index++;
                                }
                            }
                            _logger.LogInformation($"{execDesc}確認點，舊訂單明細資料更新完成");

                            //new order product detail
                            List<OrderProductDetail> insertOPDList = new List<OrderProductDetail>();
                            for (int j = 0; j < Math.Abs(product.ReturnQuantity); j++)
                            {
                                OrderProductDetail opd = new OrderProductDetail
                                {
                                    DetailSortNo = i + 1,
                                    OriginalOPDId = originalOrderProductList[j].Id,
                                    OrderId = o1.Id,
                                    ProductId = pr.Id,
                                    ProductBarCode = originalOrderProductList[j].ProductBarCode,
                                    ProductName = originalOrderProductList[j].ProductName,
                                    SalePrice = originalOrderProductList[j].SalePrice,
                                    SaleQuantity = 1,
                                    DetailTotalPayment = originalOrderProductList[j].DetailTotalPayment * -1,
                                    DetailTotalPrice = originalOrderProductList[j].SalePrice * -1,
                                    DetailTotalMilitaryPoints = originalOrderProductList[j].DetailTotalMilitaryPoints * -1,
                                    IsReturn = false,
                                    LogisticsStatusCode = (int)OrderStatusReturn.ReturnedWarehouse,
                                };
                                insertOPDList.Add(opd);
                            }
                            _orderProductDetailRepository.AddRange(insertOPDList);
                            _orderProductDetailRepository.SaveChanges();
                            _logger.LogInformation($"{execDesc}確認點，退貨訂單商品明細資料更新完成");

                            //new order bonus deatil
                            List<OrderDiscountDetail> insertODDList = new List<OrderDiscountDetail>();
                            foreach (OrderDiscountDetail odd in originalOrderBonusList)
                            {
                                OrderDiscountDetail newODD = new OrderDiscountDetail
                                {
                                    OrderId = o1.Id,
                                    DiscountType = odd.DiscountType,
                                    OriginalODDId = odd.Id,
                                    ProductId = odd.ProductId,
                                    BarCode = odd.BarCode,
                                    Bonus = odd.Bonus * -1,
                                    DiscountPrice = odd.DiscountPrice * -1,
                                };

                                OrderProductDetail opdTemp = _orderProductDetailRepository.Query().Where(x => x.OriginalOPDId == odd.OPDId && x.OrderId == o1.Id).FirstOrDefault();
                                if (opdTemp != null)
                                {
                                    newODD.OPDId = opdTemp.Id;
                                }
                                insertODDList.Add(newODD);
                            }
                            _orderDiscountDetailRepository.AddRange(insertODDList);
                            _orderDiscountDetailRepository.SaveChanges();
                            _logger.LogInformation($"{execDesc}確認點，退貨訂單折扣明細資料更新完成");
                        }
                    }

                    o1.TotalMilitaryPoints = ordermp * -1;
                    o1.TotalPayment = orderpay * -1;
                    o1.TotalProductAmount = (ordermp + orderpay + orderDiscountPrice) * -1;
                    o1.TotalBonus = orderBonus * -1;
                    o1.TotalBonusDiscountPrice = orderBonus * -1;
                    o1.TotalDiscountPrice = orderDiscountPrice * -1;
                    o1.TotalVoucherDiscountPrice = voucherDiscountPrice * -1;

                    // 建立訂單物流明細
                    var orderLogisticsDetail210 = new OrderLogisticsDetail();
                    orderLogisticsDetail210.OrderId = o1.Id;
                    orderLogisticsDetail210.LogisticsStatusCode = (int)OrderStatusReturn.Created;
                    orderLogisticsDetail210.LogisticsTime = DateTime.Now;

                    var orderLogisticsDetail230 = new OrderLogisticsDetail();
                    orderLogisticsDetail230.OrderId = o1.Id;
                    orderLogisticsDetail230.LogisticsStatusCode = (int)OrderStatusReturn.ReturnedWarehouse;
                    orderLogisticsDetail230.LogisticsTime = DateTime.Now;

                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail210);
                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail230);
                    _orderLogisticsDetailRepository.SaveChanges();
                    _logger.LogWarning("訂單物流明細建立完成");

                    _orderProductDetailRepository.SaveChanges();
                    _logger.LogWarning("OrderProductDetail訂單建立完成");

                    var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();
                    var discountDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();

                    // 使用 GroupJoin 方法實現 left join
                    var leftJoinList = detailList.GroupJoin(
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
                    List<EcOrderReturnProductDetailList> allProducyDetail = new List<EcOrderReturnProductDetailList>();
                    foreach (var detail in leftJoinList)
                    {
                        var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detail.OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();

                        EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                        productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno; ;
                        productDetail.ProductBarCode = detail.ProductBarCode;
                        productDetail.ProductName = detail.ProductName;
                        productDetail.SalePrice = detail.SalePrice;
                        productDetail.ReturnQuantity = detail.SaleQuantity;
                        productDetail.ReturnDetailTotalPrice = detail.DetailTotalPrice;
                        productDetail.ReturnDetailTotalPayment = detail.DetailTotalPayment;
                        productDetail.ReturnDetailTotalMilitaryPoints = detail.DetailTotalMilitaryPoints;
                        productDetail.ReturnDetailBonus = detail.Bonus + (int)detail.VoucherDiscountPrice;
                        //productDetail.ReturnDetailBonusDiscountPrice = detail.BonusDiscountPrice;
                        productDetail.ReturnDetailDiscountPrice = detail.BonusDiscountPrice + detail.VoucherDiscountPrice;
                        //productDetail.ReturnDetailVoucherDiscountPrice = detail.VoucherDiscountPrice;
                        allProducyDetail.Add(productDetail);
                    }

                    var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();

                    GetExtenalReturnOrderAPI20.InputData req = new GetExtenalReturnOrderAPI20.InputData();
                    req.EcOrderReturnNo = o1.OrderNo;
                    req.OrderReturnTime = o1.CreatedOn;
                    req.OriginalOrderNo = o1.OriginalEcOrderNo;
                    req.OrderNote = o1.OrderNote;
                    req.ReturnAndExchangeCount = 0;
                    req.TotalPayment = o1.TotalPayment;
                    req.TotalMilitaryPoints = o1.TotalMilitaryPoints;
                    req.ReturnTotalProductAmount = o1.TotalProductAmount;
                    req.ShippingFeeOriginalPrice = o1.ShippingFeeOriginalPrice;
                    req.ShippingFeeDiscountPrice = o1.ShippingFeeDiscountPrice;
                    req.ShippingFee = o1.ShippingFee;
                    req.ReturnMethod = o1.PaymentMethod;
                    req.ReturnTime = o1.PaymentTime;
                    req.ReceiverName = o1.ReceiverName;
                    req.ReceiverMobile = o1.ReceiverMobile;
                    req.ReceiverAddress = o1.ReceiverAddress;
                    req.ReceiverAddressIsElevator = o1.ReceiverAddressIsElevator;
                    req.EcOrderReturnProductDetailList = allProducyDetail;
                    req.MilitaryNumber = user.MilitaryNumber;
                    req.Nickname = user.Nickname;
                    req.TotalBonus = o1.TotalBonus + (int)o1.TotalVoucherDiscountPrice;
                    req.TotalBonusDiscountPrice = o1.TotalBonusDiscountPrice + (int)o1.TotalVoucherDiscountPrice;
                    //req.TotalVoucherDiscountPrice = o1.TotalVoucherDiscountPrice;
                    req.TotalDiscountPrice = o1.TotalDiscountPrice;

                    transactionOrder.Commit();

                    GetExtenalReturnOrderAPI20 api20 = _ecOrderReturnService.GetAPI20(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                    code = 200;
                    _logger.LogWarning("訂單成立成功", new { form });
                    return code;
                }
                else
                {
                    transactionOrder.Rollback();
                    //ResponseMsg = "系統錯誤-訂單未建立成功";
                    code = 815;
                    _logger.LogWarning("系統錯誤-訂單未建立成功", new { form });
                    return code;
                }
            }
            catch (Exception e)
            {
                transactionOrder.Rollback();
                _logger.LogError(e, "系統錯誤-訂單未建立成功", new { form });
                code = 993;
                return code;
            }
        }

        /// <summary>
        /// API-51
        /// </summary>
        /// <param name="u"></param>
        /// <param name="form"></param>
        /// <param name="OrgOrderType"></param>
        /// <returns></returns>
        public async Task<int> ReturnEcOrderAPI51(User u, ReturnEcOrderViewModelAPI51 form, int OrgOrderType)
        {
            string execDesc = "API-51-[EC平台銷售訂單]退貨";
            int code = 0;
            using var transactionOrder = _orderRepository.BeginTransaction();
            try
            {
                var order = new Order
                {
                    CustomerId = u.Id,
                    CreatedOn = form.OrderReturnTime,
                    CreatedById = u.Id,
                    LatestUpdatedOn = DateTimeOffset.Now,
                    LatestUpdatedById = u.Id,
                    ShippingMethod = "0000".Equals(form.StoreNo) ? (int)OrderShippingMethod.Delivery : (int)OrderShippingMethod.Store,
                    PosStoreNo = form.StoreNo,
                    BuyerName = null,
                    BuyerEmail = null,
                    BuyerMobile = null,
                    BuyerAddress = null,
                    ReceiverName = "0000".Equals(form.StoreNo) ? form.ReturnName : null,
                    ReceiverMobile = "0000".Equals(form.StoreNo) ? form.ReturnMobile : null,
                    ReceiverAddress = "0000".Equals(form.StoreNo) ? form.ReturnAddress : null,
                    PaymentMethod = form.ReturnMethod,
                    PaymentTime = form.ReturnTime,
                    OrderNote = form.OrderNote,
                    OrderNo = form.EcOrderReturnNo,
                    OrderType = OrgOrderType,
                    OrderSource = "0000".Equals(form.StoreNo) ? (int)OrderSource.EC : (int)OrderSource.POS,
                    OrderStatus = (int)OrderStatusReturn.Created,
                    OriginalEcOrderNo = form.OriginalOrderNo,
                    TransactionType = (int)OrderTransactionType.Return,
                    PaymentFeeAmount = 0,
                    ShippingFeeAmount = 0,
                    DiscountAmount = 0,
                    SubTotal = 0,
                    SubTotalWithDiscount = 0,
                    ShippingAddressId = 0,
                    BillingAddressId = 0,
                    IsMasterOrder = false,
                    FirstOrderNo = form.OriginalOrderNo,
                    IsAgreeInvoiceHandling = true
                };
                _orderRepository.Add(order);
                _orderRepository.SaveChanges();
                _logger.LogInformation($"{execDesc}確認點，Order訂單建立完成");

                var o1 = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderReturnNo).FirstOrDefault();
                var originalOrder = _orderRepository.Query().Where(x => x.OrderNo == form.OriginalOrderNo).FirstOrDefault();
                decimal ordermp = 0;
                decimal orderpay = 0;
                int orderBonus = 0;
                decimal orderDiscountPrice = 0;
                decimal voucherDiscountPrice = 0;
                if (o1 != null)
                {
                    for (int i = 0; i < form.EcOrderReturnProductDetailList.Count; i++)
                    {
                        EcOrderReturnProductDetailList product = form.EcOrderReturnProductDetailList[i];
                        var pr = _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefault();
                        //確認商品條碼
                        if (pr == null)
                        {
                            transactionOrder.Rollback();
                            code = 803;
                            return code;
                        }
                        else
                        {
                            #region 修改舊的訂單明細
                            originalOrder.AlterStatus = 1;
                            var originalOrderList = _orderProductDetailRepository.Query().Where(x => x.OrderId == originalOrder.Id && x.ProductBarCode == pr.BarCode).ToList();
                            /* 部分退貨*/
                            int orderProductCount = originalOrderList.Count(order => order.DetailSortNo == product.OriginalOrderDetailNo);
                            _logger.LogWarning($"orderProductCount: {orderProductCount}");
                            int count = 0, index = 0;
                            List<OrderProductDetail> originalOrderProductList = new List<OrderProductDetail>();
                            List<OrderDiscountDetail> originalOrderBonusList = new List<OrderDiscountDetail>();//新增紅利點數 2024/03/08 by Leo
                            while (count < Math.Abs(product.ReturnQuantity))
                            {
                                if (originalOrderList[index].DetailSortNo == product.OriginalOrderDetailNo)
                                {
                                    if (originalOrderList[index].IsReturn == false)
                                    {
                                        originalOrderList[index].IsReturn = true;
                                        originalOrderList[index].LastLogisticsStatusCode = originalOrderList[index].LogisticsStatusCode;
                                        //if (originalOrderList[index].LogisticsStatusCode != (int)OrderStatusSale.Complete)
                                        //{
                                        //    originalOrderList[index].LogisticsStatusCode = (int)OrderStatusSale.NoPickUpCanceled;
                                        //}
                                        ordermp += originalOrderList[index].DetailTotalMilitaryPoints;
                                        orderpay += originalOrderList[index].DetailTotalPayment;
                                        originalOrderProductList.Add(originalOrderList[index]);

                                        // OPDID查詢 ODD
                                        var oddList = _orderDiscountDetailRepository.Query().Where(x => x.OPDId == originalOrderList[index].Id).ToList();
                                        if (oddList != null && oddList.Count > 0)
                                        {
                                            foreach (var odd in oddList)
                                            {
                                                orderBonus += odd.Bonus;
                                                orderDiscountPrice += odd.DiscountPrice;
                                                if (odd.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER)
                                                {
                                                    voucherDiscountPrice += odd.DiscountPrice;
                                                }
                                                originalOrderBonusList.Add(odd);
                                            }
                                        }
                                        count++;
                                    }
                                    else
                                    {
                                        if (index < orderProductCount)
                                        {
                                            index++;
                                        }
                                        else
                                        {
                                            _logger.LogWarning("退貨數量大於可退貨的數量");
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    index++;
                                }
                            }
                            _logger.LogInformation($"{execDesc}確認點，舊訂單明細資料更新完成");
                            #endregion

                            #region 新增退貨單商品明細
                            List<OrderProductDetail> insertOPDList = new List<OrderProductDetail>();
                            for (int j = 0; j < Math.Abs(product.ReturnQuantity); j++)
                            {
                                OrderProductDetail returnOpd = new OrderProductDetail
                                {
                                    DetailSortNo = i + 1,
                                    OriginalOPDId = originalOrderProductList[j].Id,
                                    OrderId = o1.Id,
                                    ProductId = pr.Id,
                                    ProductBarCode = originalOrderProductList[j].ProductBarCode,
                                    ProductName = originalOrderProductList[j].ProductName,
                                    SalePrice = originalOrderProductList[j].SalePrice,
                                    SaleQuantity = 1,
                                    DetailTotalPayment = originalOrderProductList[j].DetailTotalPayment * -1,
                                    DetailTotalPrice = originalOrderProductList[j].SalePrice * -1,
                                    DetailTotalMilitaryPoints = originalOrderProductList[j].DetailTotalMilitaryPoints * -1,
                                    IsReturn = false,
                                    LogisticsStatusCode = (int)OrderStatusReturn.Created,
                                };
                                insertOPDList.Add(returnOpd);
                            }
                            _orderProductDetailRepository.AddRange(insertOPDList);
                            _orderProductDetailRepository.SaveChanges();
                            _logger.LogInformation($"{execDesc}確認點，退貨訂單商品明細資料更新完成");
                            #endregion

                            #region 新增退貨單折扣明細
                            List<OrderDiscountDetail> insertODDList = new List<OrderDiscountDetail>();
                            foreach (OrderDiscountDetail odd in originalOrderBonusList)
                            {
                                OrderDiscountDetail newODD = new OrderDiscountDetail
                                {
                                    OrderId = o1.Id,
                                    DiscountType = odd.DiscountType,
                                    OriginalODDId = odd.Id,
                                    ProductId = odd.ProductId,
                                    BarCode = odd.BarCode,
                                    Bonus = odd.Bonus * -1,
                                    DiscountPrice = odd.DiscountPrice * -1,
                                };

                                OrderProductDetail opdTemp = _orderProductDetailRepository.Query().Where(x => x.OriginalOPDId == odd.OPDId && x.OrderId == o1.Id).FirstOrDefault();
                                if (opdTemp != null)
                                {
                                    newODD.OPDId = opdTemp.Id;
                                }
                                insertODDList.Add(newODD);
                            }
                            _orderDiscountDetailRepository.AddRange(insertODDList);
                            _orderDiscountDetailRepository.SaveChanges();
                            _logger.LogInformation($"{execDesc}確認點，退貨訂單紅利明細資料更新完成");
                            #endregion
                        }
                    }

                    o1.TotalMilitaryPoints = ordermp * -1;
                    o1.TotalPayment = orderpay * -1;
                    o1.TotalProductAmount = (ordermp + orderpay + orderDiscountPrice) * -1;
                    o1.TotalBonus = orderBonus * -1;
                    o1.TotalBonusDiscountPrice = orderBonus * -1;
                    o1.TotalDiscountPrice = orderDiscountPrice * -1;
                    o1.TotalVoucherDiscountPrice = voucherDiscountPrice * -1;

                    #region 重算銷售訂單狀態 
                    var opd = _orderProductDetailRepository.Query().Where(x => x.OrderId == originalOrder.Id).ToList();
                    bool allReturn = opd.All(x => x.IsReturn);

                    originalOrder.LastOrderStatus = originalOrder.OrderStatus;
                    if (allReturn && originalOrder.OrderStatus != (int)OrderStatusSale.Complete)
                    {
                        originalOrder.OrderStatus = (int)OrderStatusSale.NoPickUpCanceled;
                    }
                    else
                    {
                        var orderStatusSale = Enum.GetValues(typeof(OrderStatusSale)).Cast<int>().ToList();
                        int[] unavailableStatus = new int[] { (int)OrderStatusSale.Canceled, (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentFailed, (int)OrderStatusSale.NoPickUpCanceled };
                        var selectOrderStatus = opd.Where(x => !unavailableStatus.Contains(x.LogisticsStatusCode) && !x.IsReturn).Select(x => x.LogisticsStatusCode);
                        int minOrderStatus = selectOrderStatus.Any() ? selectOrderStatus.Min() : 0;

                        if (minOrderStatus != 0 && orderStatusSale.Contains(minOrderStatus))
                        {
                            originalOrder.OrderStatus = minOrderStatus == (int)OrderStatusSale.PaymentReceived ? (originalOrder.IsPicked.HasValue ? (originalOrder.IsPicked.Value ? (int)OrderStatusSale.Picking : minOrderStatus) : minOrderStatus) : minOrderStatus;
                        }
                    }
                    await UpdateOrderLogisticsDetail(originalOrder.Id, originalOrder.OrderStatus);
                    #endregion

                    #region 建立訂單物流明細201
                    var orderLogisticsDetail201 = new OrderLogisticsDetail();
                    orderLogisticsDetail201.OrderId = o1.Id;
                    orderLogisticsDetail201.LogisticsStatusCode = (int)OrderStatusReturn.Created;
                    orderLogisticsDetail201.LogisticsTime = DateTime.Now;

                    _orderLogisticsDetailRepository.Add(orderLogisticsDetail201);
                    _orderLogisticsDetailRepository.SaveChanges();
                    _logger.LogWarning("訂單物流明細建立完成");
                    #endregion

                    _orderProductDetailRepository.SaveChanges();
                    _logger.LogWarning("OrderProductDetail訂單建立完成");

                    var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();
                    var discountDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == o1.Id).ToList();

                    // 使用 GroupJoin 方法實現 left join
                    var leftJoinList = detailList.GroupJoin(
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
                    List<EcOrderReturnProductDetailList> allProducyDetail = new List<EcOrderReturnProductDetailList>();
                    foreach (var detail in leftJoinList)
                    {
                        var detailsortno = _orderProductDetailRepository.Query().Where(x => x.Id == detail.OriginalOPDId).Select(x => x.DetailSortNo).FirstOrDefault();

                        EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                        productDetail.OriginalOrderDetailNo = detailsortno == 0 ? null : detailsortno; ;
                        productDetail.ProductBarCode = detail.ProductBarCode;
                        productDetail.ProductName = detail.ProductName;
                        productDetail.SalePrice = detail.SalePrice;
                        productDetail.ReturnQuantity = detail.SaleQuantity;
                        productDetail.ReturnDetailTotalPrice = detail.DetailTotalPrice;
                        productDetail.ReturnDetailTotalPayment = detail.DetailTotalPayment;
                        productDetail.ReturnDetailTotalMilitaryPoints = detail.DetailTotalMilitaryPoints;
                        productDetail.ReturnDetailBonus = detail.Bonus + (int)detail.VoucherDiscountPrice;
                        //productDetail.ReturnDetailBonusDiscountPrice = detail.BonusDiscountPrice;
                        productDetail.ReturnDetailDiscountPrice = detail.BonusDiscountPrice + detail.VoucherDiscountPrice;
                        //productDetail.ReturnDetailVoucherDiscountPrice = detail.VoucherDiscountPrice;
                        allProducyDetail.Add(productDetail);
                    }

                    var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();

                    GetExtenalReturnOrderAPI20.InputData req = new GetExtenalReturnOrderAPI20.InputData();
                    req.EcOrderReturnNo = o1.OrderNo;
                    req.OrderReturnTime = o1.CreatedOn;
                    req.OriginalOrderNo = o1.OriginalEcOrderNo;
                    req.OrderNote = o1.OrderNote;
                    req.ReturnAndExchangeCount = 0;
                    req.TotalPayment = o1.TotalPayment;
                    req.TotalMilitaryPoints = o1.TotalMilitaryPoints;
                    req.ReturnTotalProductAmount = o1.TotalProductAmount;
                    req.ShippingFeeOriginalPrice = o1.ShippingFeeOriginalPrice;
                    req.ShippingFeeDiscountPrice = o1.ShippingFeeDiscountPrice;
                    req.ShippingFee = o1.ShippingFee;
                    req.ReturnMethod = o1.PaymentMethod;
                    req.ReturnTime = o1.PaymentTime;
                    req.ReceiverName = o1.ReceiverName;
                    req.ReceiverMobile = o1.ReceiverMobile;
                    req.ReceiverAddress = o1.ReceiverAddress;
                    req.ReceiverAddressIsElevator = o1.ReceiverAddressIsElevator;
                    req.EcOrderReturnProductDetailList = allProducyDetail;
                    req.MilitaryNumber = user.MilitaryNumber;
                    req.Nickname = user.Nickname;
                    req.TotalBonus = o1.TotalBonus + (int)o1.TotalVoucherDiscountPrice;
                    req.TotalBonusDiscountPrice = o1.TotalBonusDiscountPrice + o1.TotalVoucherDiscountPrice;
                    //req.TotalVoucherDiscountPrice = o1.TotalVoucherDiscountPrice;
                    req.TotalDiscountPrice = o1.TotalDiscountPrice;

                    transactionOrder.Commit();

                    GetExtenalReturnOrderAPI20 api20 = _ecOrderReturnService.GetAPI20(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

                    code = 200;
                    _logger.LogWarning("訂單成立成功", new { form });
                    return code;
                }
                else
                {
                    transactionOrder.Rollback();
                    //ResponseMsg = "系統錯誤-訂單未建立成功";
                    code = 815;
                    _logger.LogWarning("系統錯誤-訂單未建立成功", new { form });
                    return code;
                }
            }
            catch (Exception e)
            {
                transactionOrder.Rollback();
                _logger.LogError(e, "系統錯誤-訂單未建立成功", new { form });
                code = 993;
                return code;
            }
        }
        public List<EcOrderReturnList> SearchCanReturnOrder(GetCanReturnOrder form, User queryuser, Order resultOrder)
        {

            List<Order> orders = new List<Order>();
            if (resultOrder == null)
            {
                orders = _orderRepository.Query().Where(x => x.CustomerId == queryuser.Id && x.OrderStatus == 190 && x.OrderSource == 1).ToList();
            }
            else
            {
                orders.Add(resultOrder);
            }


            List<EcOrderReturnList> allecOrderReturnList = new List<EcOrderReturnList>();
            for (int i = 0; i < orders.Count; i++)
            {
                EcOrderReturnList ecOrderReturnList = new EcOrderReturnList();
                ecOrderReturnList.EcOrderNo = orders[i].OrderNo;
                ecOrderReturnList.OrderTime = orders[i].CreatedOn.DateTime;
                ecOrderReturnList.OrderType = orders[i].OrderType;
                ecOrderReturnList.MeasurementsTime = orders[i].MeasurementsTime;
                ecOrderReturnList.OrderNote = orders[i].OrderNote;
                ecOrderReturnList.TotalPayment = orders[i].TotalPayment;
                ecOrderReturnList.TotalMilitaryPoints = orders[i].TotalMilitaryPoints;
                ecOrderReturnList.TotalProductAmount = orders[i].TotalProductAmount;
                //ecOrderReturnList.TotalBonus = orders[i].TotalBonus;
                //ecOrderReturnList.TotalBonusDiscountPrice = orders[i].TotalBonusDiscountPrice;
                //ecOrderReturnList.TotalVoucherDiscountPrice = orders[i].TotalVoucherDiscountPrice;
                //ecOrderReturnList.TotalDiscountPrice = orders[i].TotalDiscountPrice;
                ecOrderReturnList.ShippingFeeOriginalPrice = orders[i].ShippingFeeOriginalPrice;
                ecOrderReturnList.ShippingFeeDiscountPrice = orders[i].ShippingFeeDiscountPrice;
                ecOrderReturnList.ShippingFee = orders[i].ShippingFee;
                ecOrderReturnList.PaymentMethod = orders[i].PaymentMethod;
                ecOrderReturnList.PaymentTime = orders[i].PaymentTime;
                ecOrderReturnList.InvoiceNo = orders[i].InvoiceNo;
                ecOrderReturnList.InvoiceAmount = orders[i].InvoiceAmount;
                ecOrderReturnList.InvoiceType = orders[i].InvoiceType;
                ecOrderReturnList.InvoiceTime = orders[i].InvoiceTime;
                ecOrderReturnList.EcOrderProductDetailList = GetReturnEcOrderDetail(orders[i].Id);
                allecOrderReturnList.Add(ecOrderReturnList);
            }
            return allecOrderReturnList;
        }

        /// <summary>
        /// API-34
        /// </summary>
        /// <param name="form"></param>
        /// <param name="user"></param>
        public async void OrderReturn(EXGetReturnOrderViewModel form, User user)
        {
            DateTime currentTime = DateTime.Now;

            var Oldorder = _orderRepository.Query().Where(x => x.OrderNo == form.OriginalOrderNo).FirstOrDefault();

            var oriOrderUps = Oldorder.UserPointsSummaryId != null ? _userPointsSummaryService.GetById(Oldorder.UserPointsSummaryId.Value) : null;
            long? oriOrderUpsId = oriOrderUps != null ? oriOrderUps.Id : null;
            var currentUps = _userPointsSummaryService.GetByValid(user.Id, currentTime);
            int redeemedPoints = 0, modificationPoints = 0, specialPoint = 0;
            int currentModificationPoints = 0, currentSpecialPoints = 0;

            var systemValue1 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canUseMilitaryPointMemberList = systemValue1 != null
                ? systemValue1.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();

            var systemValue2 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.CAN_NOT_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canNotUseMilitaryPointMemberList = systemValue2 != null
                ? systemValue2.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();

            Order order = new Order();
            order.PosStoreNo = form.StoreNo;
            order.OrderNo = form.PosOrderReturnNo;
            order.CreatedOn = form.OrderReturnTime;
            order.OriginalEcOrderNo = form.OriginalOrderNo;
            order.OrderNote = form.OrderNote;
            order.TotalPayment = form.TotalPayment;
            order.TotalMilitaryPoints = form.TotalMilitaryPoints;
            order.TotalProductAmount = form.ReturnTotalProductAmount;
            order.PaymentMethod = form.ReturnMethod;
            order.PaymentTime = form.ReturnTime;
            order.OrderStatus = 290;
            //order訂單必填
            order.CustomerId = user.Id;
            order.LatestUpdatedOn = currentTime;
            order.LatestUpdatedById = user.Id;
            order.CreatedById = user.Id;
            order.DiscountAmount = 0;
            order.SubTotal = 0;
            order.SubTotalWithDiscount = 0;
            order.ShippingAddressId = 0;
            order.BillingAddressId = 0;
            order.IsMasterOrder = false;
            order.ShippingFeeAmount = 0;
            order.TaxAmount = 0;
            order.OrderTotal = 0;
            order.PaymentFeeAmount = 0;
            order.ShippingMethod = 1;
            order.TransactionType = 2;
            order.FirstOrderNo = form.OriginalOrderNo;
            order.UserPointsSummaryId = oriOrderUpsId;
            //購買
            order.BuyerAddress = "";
            order.BuyerEmail = "";
            order.BuyerMobile = "";
            order.BuyerName = "";
            order.ShippingFeeOriginalPrice = 0;
            order.ShippingFeeDiscountPrice = 0;
            order.ShippingFee = 0;
            order.OrderSource = 2;
            //新增點數
            int originalPoints = user.AvailableMilitaryPoints.Value;
            int resultPoints = user.AvailableMilitaryPoints.Value + Math.Abs((int)form.TotalMilitaryPoints);
            

            //舊的訂單給orderType
            if (Oldorder != null)
            {
                long OldorderId = Oldorder.Id;
                order.OrderType = Oldorder.OrderType;

                int sort = 1;
                List<OrderProductDetail> opd = new List<OrderProductDetail>();

                for (int x = 0; x < form.PosOrderReturnProductDetailList.Count; x++)
                {
                    var product = form.PosOrderReturnProductDetailList[x];
                    //barCodo找productId
                    string barCode = product.ProductBarCode;
                    var pr = _productRepository.Query().Where(x => x.BarCode == barCode).FirstOrDefault();
                    //修改舊的訂單明細
                    var OldorderList = _orderProductDetailRepository.Query().Where(x => x.OrderId == OldorderId && x.ProductBarCode == pr.BarCode).ToList();
                    int orderProductCount = OldorderList.Count(order => order.DetailSortNo == product.OriginalOrderDetailNo);
                    //確認是否減少已購買數量
                    bool isPurchaseLimit = true;
                    //取得當前處理商品購買數量資料
                    var opq = _orderPurchaseQuantityRepository.Query()
                        .Where(x => x.ProductId == pr.Id && x.UserId == user.Id && x.PurchaseYear == Oldorder.CreatedOn.Year)
                        .FirstOrDefault();
                    if (opq == null)
                    {
                        isPurchaseLimit = false;
                        _logger.LogWarning($"API-34: UserID:{order.CustomerId}，商品ID:{pr.Id}，沒有限購資料");
                    }
                    int count = 0, index = 0;
                    //List<OrderProductDetail> orderProductDetails = new List<OrderProductDetail>();
                    while (count < Math.Abs(product.ReturnQuantity))
                    {
                        if (OldorderList[index].DetailSortNo == product.OriginalOrderDetailNo)
                        {
                            if (OldorderList[index].IsReturn == false)
                            {
                                OldorderList[index].IsReturn = true;
                                //orderProductDetails.Add(OldorderList[index]);
                                count++;
                            }
                            else
                            {
                                if (index < orderProductCount)
                                {
                                    index++;
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            index++;
                        }
                    }

                    //新增退貨訂單明細
                    //var orderId = order.Id;
                    int DetailSize = form.PosOrderReturnProductDetailList.Count;
                    int productSize = Math.Abs(form.PosOrderReturnProductDetailList[x].ReturnQuantity);
                    var detail = OldorderList.Where(x => x.ProductBarCode == product.ProductBarCode).ToList();
                    int limit = 0;
                    for (int i = 0; i < detail.Count; i++)
                    {
                        if (i + 1 <= productSize)
                        {
                            OrderProductDetail orderProductDetail = new OrderProductDetail();
                            orderProductDetail.DetailSortNo = sort;
                            orderProductDetail.ProductBarCode = detail[i].ProductBarCode;
                            orderProductDetail.ProductName = detail[i].ProductName;
                            orderProductDetail.SalePrice = detail[i].SalePrice;
                            orderProductDetail.SaleQuantity = -1;
                            orderProductDetail.DetailTotalPrice = detail[i].DetailTotalPrice * -1;
                            orderProductDetail.DetailTotalPayment = detail[i].DetailTotalPayment * -1;
                            orderProductDetail.DetailTotalMilitaryPoints = detail[i].DetailTotalMilitaryPoints * -1;

                            //訂單明細必填
                            //orderProductDetail.OrderId = orderId;
                            orderProductDetail.IsReturn = false;
                            orderProductDetail.ProductId = pr.Id;
                            orderProductDetail.LogisticsStatusCode = 290;
                            opd.Add(orderProductDetail);

                            if (orderProductDetail.DetailTotalMilitaryPoints != 0)
                            {
                                limit++;
                            }

                        }
                    }

                    if (isPurchaseLimit == true && limit != 0)
                    {
                        opq.Quantity = opq.Quantity - limit;
                        if (opq.Quantity < 0)
                        {
                            _logger.LogWarning($"API-34: UserID:{order.CustomerId}，商品ID:{pr.Id}，退還限購數量{limit}，限購數量為{opq.Quantity}");
                            opq.Quantity = 0;
                        }
                    }


                    sort++;
                }
                _orderRepository.Add(order);
                _orderRepository.SaveChanges();

                foreach (var d in opd)
                {
                    d.OrderId = order.Id;
                }
                _orderProductDetailRepository.AddRange(opd);
                _orderProductDetailRepository.SaveChanges();

                if(form.TotalMilitaryPoints != 0)
                {
                    MilitaryPoints_AdjustmentRecord mpadr = new MilitaryPoints_AdjustmentRecord
                    {
                        CustomerNo = user.Id.ToString(),
                        PointsYear = currentTime.Year,
                        AdjustmentTime = currentTime,
                        AdjustmentSource = SimplConstants.MP_TYPE_POS_ORDER,
                        IsAdd = true,
                        AdjustmentMemo = order.FirstOrderNo,
                        OrderNo = order.OrderNo,
                        AdjustmentPoints = Math.Abs((int)form.TotalMilitaryPoints),
                        OriginalPoints = originalPoints,
                        ResultPoints = resultPoints,
                        LatestUpdatedById = user.Id,
                        LatestUpdatedOn = currentTime,
                        UserPointsSummaryId = oriOrderUpsId
                    };
                    _MilitaryPointsAdjustmentRecordRepository.Add(mpadr);
                    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                    _logger.LogInformation("MilitaryPointsAdjustment紀錄建立完成");

                    user.AvailableMilitaryPoints = resultPoints;

                    var (isExecute, specialPoints, specialAdj) = _militaryPointsService.ExecuteMilitaryPointsSpecialAdjustment(ref user, currentTime, currentTime.Year - 1911, Math.Abs((int)form.TotalMilitaryPoints), "RETURNORDER", order.OrderNo);
                    if(specialAdj != null)
                    {
                        specialAdj.UserPointsSummaryId = oriOrderUpsId;
                    }
                    _logger.LogInformation($"userid:{user.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                    int adjPoints = (user.AvailableMilitaryPoints ?? 0) - originalPoints;
                    _ecOrderReturnService.ReturnMilitaryPoints(ref user, adjPoints, ref resultPoints, ref originalPoints);

                    redeemedPoints += Math.Abs((int)form.TotalMilitaryPoints);

                    #region 若為退伍軍人，將公費點數退伍凍結
                    if (canNotUseMilitaryPointMemberList.Contains(user.MemberType.Value))
                    {
                        _ecOrderReturnService.ReturnMilitaryPoints(ref user, Math.Abs((int)form.TotalMilitaryPoints) * -1, ref resultPoints, ref originalPoints);

                        MilitaryPoints_AdjustmentRecord mpadrt = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = user.Id.ToString(),
                            PointsYear = currentTime.Year,
                            AdjustmentTime = currentTime,
                            AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE, // 異動來源-退伍凍結
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = Math.Abs((int)form.TotalMilitaryPoints),
                            OriginalPoints = originalPoints,
                            ResultPoints = resultPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = currentTime,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrt);

                        //計算ups
                        modificationPoints -= Math.Abs((int)form.TotalMilitaryPoints);
                    }
                    #endregion

                    #region 軍校生轉現役軍人 退還點數要轉專案發點 
                    if (Oldorder.UserPointsSummary.MemberType == MemberTypeConstants.TYPE_CADET && user.MemberType.Value == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
                    {
                        //軍校生 專案扣點
                        MilitaryPoints_AdjustmentRecord mpadrt1 = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = user.Id.ToString(),
                            PointsYear = currentTime.Year,
                            AdjustmentTime = currentTime,
                            AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = Math.Abs((int)form.TotalMilitaryPoints),
                            OriginalPoints = resultPoints,
                            ResultPoints = originalPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = currentTime,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrt1);

                        //現役軍人 專案發點
                        MilitaryPoints_AdjustmentRecord mpadrt2 = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = user.Id.ToString(),
                            PointsYear = currentTime.Year,
                            AdjustmentTime = currentTime,
                            AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                            IsAdd = true,
                            AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = Math.Abs((int)form.TotalMilitaryPoints),
                            OriginalPoints = originalPoints,
                            ResultPoints = resultPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = currentTime,
                            UserPointsSummaryId = currentUps != null ? currentUps.Id : null
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrt2);

                        //計算ups
                        specialPoint -= Math.Abs((int)form.TotalMilitaryPoints);
                        currentSpecialPoints += Math.Abs((int)form.TotalMilitaryPoints);
                    }
                    #endregion

                    #region 若為專案暫停，將公費點數專案暫停收回
                    if (canUseMilitaryPointMemberList.Contains(user.MemberType.Value) && ((user.IsCommissioning.HasValue && !user.IsCommissioning.Value) || user.IsPaused))
                    {
                        _ecOrderReturnService.ReturnMilitaryPoints(ref user, Math.Abs((int)form.TotalMilitaryPoints) * -1, ref resultPoints, ref originalPoints);

                        MilitaryPoints_AdjustmentRecord mpadrt = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = user.Id.ToString(),
                            PointsYear = currentTime.Year,
                            AdjustmentTime = currentTime,
                            AdjustmentSource = SimplConstants.MP_TYPE_PAUSE_TO_ZERO, // 異動來源-專案暫停
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_PAUSE_TO_ZERO_DESC,
                            OrderNo = order.OrderNo,
                            AdjustmentPoints = Math.Abs((int)form.TotalMilitaryPoints),
                            OriginalPoints = originalPoints,
                            ResultPoints = resultPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = currentTime,
                            UserPointsSummaryId = currentUps != null ? currentUps.Id : null
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(mpadrt);

                        if (oriOrderUps != null)
                        {
                            if (oriOrderUps.Id != currentUps.Id)
                            {
                                currentModificationPoints -= Math.Abs((int)form.TotalMilitaryPoints);
                            }
                            else
                            {
                                modificationPoints -= Math.Abs((int)form.TotalMilitaryPoints);
                            }
                        }
                    }
                    #endregion

                    #region 更新 UserPointsSummary 
                    if (oriOrderUps != null)
                    {
                        _logger.LogInformation($"API-34確認點，更新使用者摘要開始");
                        if (currentUps != null)
                        {
                            if (oriOrderUps.Id != currentUps.Id)
                            {
                                while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                                {
                                    oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                                }
                                oriOrderUps.RedeemedPoints += redeemedPoints;
                                oriOrderUps.ModificationPoints += modificationPoints;
                                oriOrderUps.SpecialPoints += specialPoint;
                                oriOrderUps.AvailablePoints = 0;
                                oriOrderUps.LatestUpdatedOn = currentTime;
                                oriOrderUps.LatestUpdatedById = 10;

                                while (!_userPointsSummaryService.CheckVersion(currentUps))
                                {

                                    currentUps = _userPointsSummaryService.GetById(currentUps.Id);
                                }
                                currentUps.ModificationPoints += currentModificationPoints;
                                currentUps.SpecialPoints = currentUps.SpecialPoints + currentSpecialPoints + specialPoints;
                                currentUps.AvailablePoints = resultPoints;
                                currentUps.LatestUpdatedOn = currentTime;
                                currentUps.LatestUpdatedById = 10;
                            }
                            else
                            {
                                while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                                {
                                    oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                                }
                                oriOrderUps.RedeemedPoints += redeemedPoints;
                                oriOrderUps.ModificationPoints += modificationPoints;
                                oriOrderUps.SpecialPoints = oriOrderUps.SpecialPoints + specialPoint + specialPoints;
                                oriOrderUps.AvailablePoints = resultPoints;
                                oriOrderUps.LatestUpdatedOn = currentTime;
                                oriOrderUps.LatestUpdatedById = 10;
                            }
                        }
                        else
                        {
                            while (!_userPointsSummaryService.CheckVersion(oriOrderUps))
                            {
                                oriOrderUps = _userPointsSummaryService.GetById(oriOrderUps.Id);
                            }
                            oriOrderUps.RedeemedPoints += redeemedPoints;
                            oriOrderUps.ModificationPoints += modificationPoints;
                            oriOrderUps.SpecialPoints = oriOrderUps.SpecialPoints + specialPoint + specialPoints;
                            oriOrderUps.AvailablePoints = resultPoints;
                            oriOrderUps.LatestUpdatedOn = currentTime;
                            oriOrderUps.LatestUpdatedById = 10;
                        }

                        _userPointsSummaryRepository.SaveChanges();
                        _logger.LogInformation($"API-34確認點，更新使用者摘要結束");
                    }
                    else
                    {
                        _logger.LogWarning($"API-34確認點，此訂單{Oldorder.OrderNo}沒有對應的使用者點數摘要");
                    }
                    #endregion
                }

                if (form.TotalPayment != 0)
                {
                    PaymentAdjustmentRecord par = new PaymentAdjustmentRecord
                    {
                        UserId = user.Id,
                        AdjustmentTime = currentTime,
                        OrderSource = 2,
                        IsAdd = true,
                        AdjustmentMemo = null,
                        OrderNo = order.OrderNo,
                        AdjustmentPayment = Math.Abs((int)form.TotalPayment),
                        LatestUpdatedById = null,
                        LatestUpdatedOn = null,
                        PaymentMethod = form.ReturnMethod
                    };
                    _PaymentAdjustmentRecordRepository.Add(par);
                    _PaymentAdjustmentRecordRepository.SaveChanges();
                    _logger.LogInformation("PaymentAdjustment紀錄建立完成");
                }

                //_orderProductDetailRepository.SaveChanges();
                _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
            }
        }

        /// <summary>
        /// 更新[生活ERP]所有[商品]資料(含[規格選項]對應資料)至[EC平台]
        /// API-03
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<BatchProductResponse> BatchProduct(BatchProductViewModel form)
        {
            BatchProductResponse result = new BatchProductResponse();
            result.ResponseCode = 200;
            result.ResponseMsg = "";
            result.ErrorMsg = "";

            using var transactionProduct = _productRepository.BeginTransaction();
            try
            {
                bool check = true;
                //先檢查，只要一個有問題就全部撤回
                #region 檢查OptionList
                foreach (OptionData option in form.OptionList)
                {
                    if (string.IsNullOrEmpty(option.OptionNo))
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = "規格選項編號OptionNo為必填。";
                        break;
                    }

                    if (string.IsNullOrEmpty(option.OptionName))
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = $"規格選項編號[{option.OptionNo}]，OptionName為必填。";
                        break;
                    }

                    if (option.OptionType < 1 || option.OptionType > 2)
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = $"規格選項編號[{option.OptionNo}]，OptionType超出可選範圍。";
                        break;
                    }

                    //OptionList.OptionNo，值不允許重複
                    bool isDuplicate = form.OptionList.Count(o => o.OptionNo == option.OptionNo) > 1;
                    if (isDuplicate)
                    {
                        check = false;
                        result.ResponseCode = 728;
                        result.ErrorMsg = $"規格選項編號[{option.OptionNo}]，OptionNo重複。";
                        break;
                    }
                }

                if (!check)
                {
                    if (result.ResponseCode == 994)
                    {
                        result.ResponseMsg = "request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)";
                    }
                    return result;
                }
                #endregion

                #region 檢查barcode是否重複
                // 查詢ProductList 的Barcode存入 allBarcodeTemp
                string[] allBarcodeTemp = form.ProductList.Select(product => product.ProductBarCode).ToArray();
                // 查詢ProductList 的ParentBarcode存入 allParentBarcodeTemp
                string[] allParentBarcodeTemp = form.ProductList.Select(product => product.ParentProductBarCode).Distinct().ToArray();

                //判斷allBarcodeTemp 的長度 是否跟排除重複的allBarcodeTemp長度相同
                if (allBarcodeTemp.Length != allBarcodeTemp.Distinct().Count())
                {
                    check = false;
                    result.ResponseCode = 732;
                    result.ErrorMsg = "此次上傳商品列表中有商品資料重複，請重新確認。";
                    return result;
                }
                #endregion

                var menuList = _menuRepository.Query().ToList();
                var middleMenuList = menuList.Where(x => x.ParentMenuId != null).Select(x => x.Id).ToList();
                var lowMenuList = menuList.Where(x => x.ParentMenuId != null && middleMenuList.Contains(x.ParentMenuId.Value)).Select(x => x.Id).ToList();

                foreach (ProductData product in form.ProductList)
                {
                    if (string.IsNullOrEmpty(product.ProductBarCode))
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = "商品條碼ProductBarCode為必填。";
                        break;
                    }

                    if (string.IsNullOrEmpty(product.ProductName))
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，ProductName為必填。";
                        break;
                    }

                    if (product.OriginalPrice < 0 || product.SalePrice < 0)
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，OriginalPrice和SalePrice不能小於0。";
                        break;
                    }

                    if (product.MainMenuId.HasValue == false)
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，MainMenuId 為必填。";
                        break;
                    }

                    //檢查父商品欄位不得為空
                    if (product.ProductOptionValueList != null && product.ProductOptionValueList.Count > 0)
                    {
                        if (string.IsNullOrEmpty(product.ParentProductBarCode) || product.ParentProductBarCode == "")
                        {
                            check = false;
                            result.ResponseCode = 994;
                            result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，ParentProductBarCode為必填。";
                            break;
                        }
                    }

                    //有父商品的BarCode 但在ProductList 沒有這個父商品
                    if (!string.IsNullOrWhiteSpace(product.ParentProductBarCode) && !allBarcodeTemp.Contains(product.ParentProductBarCode))
                    {
                        check = false;
                        result.ResponseCode = 731;
                        result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，此次上傳商品列表中查無所屬主商品之資料。";
                        break;
                    }

                    // ProductList 查詢是否有子商品是別人的父商品
                    // 1.先判斷此商品是否為主商品
                    if (allParentBarcodeTemp.Contains(product.ProductBarCode))
                    {
                        // 2.是，判斷此商品的BarCode=ParentBarCode
                        if (!product.ProductBarCode.Trim().Equals(product.ParentProductBarCode.Trim()))
                        {
                            // 3.不是，表示此商品是子商品，也是別人的父商品
                            check = false;
                            result.ResponseCode = 733;
                            result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，此商品是子商品，也是別項商品的主商品。";
                            break;
                        }
                    }

                    // 檢查商品若為別人的子商品，在這次上傳是否變更為主商品
                    var p = _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefault();
                    if (p != null)
                    {
                        var poc = _productOptionCombinationRepository.Query().Where(x => x.ProductId == p.Id && x.IsDisplay == true).FirstOrDefault();
                        if (poc != null)
                        {
                            // 判斷子商品 parentProductBarcode 不能為空 不能為空白字串 不能為自己
                            if (poc.ProductId != poc.ParentProductId && (string.IsNullOrWhiteSpace(product.ParentProductBarCode) || product.ProductBarCode == product.ParentProductBarCode))
                            {
                                check = false;
                                result.ResponseCode = 748;
                                result.ResponseMsg = $"商品條碼[{product.ProductBarCode}]，此商品是子商品，不得更新成非規格品。若須更新成非規格品，必須先解除子商品與主商品的對應關係(上傳主商品及子商品，不包含此商品)。";
                                break;
                            }
                            // 判斷主商品 parentProductBarcode 不能為空 不能為空白字串
                            else if (poc.ProductId == poc.ParentProductId
                                && (string.IsNullOrWhiteSpace(product.ParentProductBarCode) || product.ProductOptionList == null || product.ProductOptionList.Count <= 0
                                || product.SpecificationCount == null || product.SpecificationCount <= 0))
                            {
                                check = false;
                                result.ResponseCode = 748;
                                result.ResponseMsg = $"商品條碼商品條碼[{product.ProductBarCode}]，此商品是主商品，不得更新成非規格品。";
                                break;
                            }
                        }
                    }


                    //檢查預計出貨日期
                    if (product.PreOrderShippingDate.HasValue == false)
                    {
                        check = false;
                        result.ResponseCode = 717;
                        result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，預計出貨日期不得為空。";
                        break;
                    }

                    if (product.PreOrderShippingDate.HasValue && product.PreOrderShippingDate.Value <= DateTime.Today)
                    {
                        check = false;
                        result.ResponseCode = 717;
                        result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，預計出貨日期不得小於等於今天。";
                        break;
                    }

                    if (product.ProductFileNameList == null || product.ProductFileNameList.Count == 0)
                    {
                        check = false;
                        result.ResponseCode = 994;
                        result.ErrorMsg = $"商品條碼[{product.ProductBarCode}]，沒有商品圖檔。";
                        break;
                    }
                    else
                    {
                        int count = 0;
                        foreach (var pf in product.ProductFileNameList)
                        {
                            if (pf.FileDisplayPlace == 1)
                            {
                                count++;
                            }
                            string mediaPath = _configuration["config:mediaPath"];

                            string path = mediaPath;
                            if (mediaPath.StartsWith("http://") || mediaPath.StartsWith("https://"))
                            {
                                //暫時不用
                                path += "/" + pf.FileName.Replace("\\", "/");
                                using (HttpClient client = new HttpClient())
                                {
                                    HttpResponseMessage response = await client.GetAsync(path);
                                    if (response != null)
                                    {
                                        if (response.IsSuccessStatusCode == false)
                                        {
                                            check = false;
                                            result.ResponseCode = 716;
                                            result.ErrorMsg = "查無商品BarCode為" + product.ProductBarCode + "之檔案(" + path + ")";
                                        }
                                    }
                                    else
                                    {
                                        check = false;
                                        result.ResponseCode = 716;
                                        result.ErrorMsg = "查無商品BarCode為" + product.ProductBarCode + "之檔案(" + path + ")";
                                    }
                                }
                            }
                            else
                            {
                                //path += (SimplConstants.MEDIA_ROOT_FOLDER.StartsWith(Path.DirectorySeparatorChar) ? "" : Path.DirectorySeparatorChar) + SimplConstants.MEDIA_ROOT_FOLDER;
                                //string tempFileName = pf.FileName.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
                                //path += (tempFileName.StartsWith(Path.DirectorySeparatorChar) ? "" : Path.DirectorySeparatorChar) + tempFileName;
                                //_logger.LogInformation($"path:{path}");
                                //if (!File.Exists(path))
                                //{
                                //    check = false;
                                //    result.ResponseCode = 716;
                                //    result.ResponseMsg = "查無商品BarCode為" + product.ProductBarCode + "之檔案(" + pf.FileName + ")";
                                //}
                            }
                        }
                        if (count != 1)
                        {
                            check = false;
                            result.ResponseCode = 716;
                            result.ErrorMsg = "商品BarCode：" + product.ProductBarCode + "檔案不包含類型1 -商品主圖(1張)或類型1-商品主圖多於一張";
                        }
                    }

                    // 檢查父商品optionList
                    if (!string.IsNullOrEmpty(product.ProductBarCode) && !string.IsNullOrEmpty(product.ParentProductBarCode) && product.ProductBarCode.Equals(product.ParentProductBarCode))
                    {
                        if (product.ProductOptionList != null && product.ProductOptionList.Count > 0)
                        {
                            //SpecificationCount 主商品必填
                            if (product.SpecificationCount == null)
                            {
                                check = false;
                                result.ResponseCode = 994;
                                result.ErrorMsg = $"商品BarCode：{product.ProductBarCode}的SpecificationCount為必填。";
                                break;
                            }
                            if (product.SpecificationCount.Value <= 0)
                            {
                                check = false;
                                result.ResponseCode = 994;
                                result.ErrorMsg = $"商品BarCode：{product.ProductBarCode}的SpecificationCount小於等於0。";
                                break;
                            }

                            if (product.ProductOptionList.Count != 1)
                            {
                                check = false;
                                result.ResponseCode = 726;
                                result.ErrorMsg = $"商品BarCode：{product.ProductBarCode}的ProductOptionList只開放一種";
                                break;
                            }

                            //父商品ProductOptionList.AllOptionValue，值不允許重複
                            string[] valueSplit = product.ProductOptionList[0].AllOptionValue.Split(','); ;
                            bool hasDuplicates = valueSplit.GroupBy(x => x).Any(g => g.Count() > 1);
                            if (hasDuplicates)
                            {
                                check = false;
                                result.ResponseCode = 729;
                                result.ErrorMsg = $"商品BarCode：{product.ProductBarCode}的AllOptionValue 有值重複";
                                break;
                            }
                            else if (product.SpecificationCount != valueSplit.Count())
                            {
                                //沒有重複 查詢資料長度是否等於 product.SpecificationCount.Value
                                check = false;
                                result.ResponseCode = 729;
                                result.ErrorMsg = $"商品BarCode：{product.ProductBarCode}的AllOptionValue 有值有誤";
                                break;
                            }

                            List<ProductData> subProduct = form.ProductList.Where(x => x.ParentProductBarCode.Trim().Equals(product.ProductBarCode.Trim())).ToList();

                            //主商品的規格數量 > 傳入的子商品總數 ： 少傳子商品，拒收
                            if (product.SpecificationCount > subProduct.Count)
                            {
                                check = false;
                                result.ResponseCode = 730;
                                result.ErrorMsg = $"商品BarCode：{product.ProductBarCode}的子商品數量不符";
                                break;
                            }
                        }
                    }

                    if (!lowMenuList.Contains(product.MainMenuId.Value))
                    {
                        check = false;
                        result.ResponseCode = 741;
                        result.ErrorMsg = $"商品BarCode：{product.ProductBarCode}主館別必須為最下層館別，MenuId如下:{String.Join(",", lowMenuList.ToArray())}";
                        break;
                    }
                }

                if (check)
                {
                    List<Product> addProductList = new List<Product>();
                    List<Product> updateProductList = new List<Product>();
                    var isMilitaryMap = new Dictionary<string, bool>();
                    #region OptionList 處理
                    // OptionList 處理
                    foreach (OptionData option in form.OptionList)
                    {
                        var productOption = await _productOptionRepository.Query().Where(x => x.OptionNo.Equals(option.OptionNo)).FirstOrDefaultAsync();
                        if (productOption == null)
                        {
                            // 新規格種類 -> 新增
                            ProductOption newProductOption = new ProductOption();
                            newProductOption.OptionNo = option.OptionNo;
                            newProductOption.OptionType = option.OptionType;
                            newProductOption.Sort = option.Sort;
                            newProductOption.Name = option.OptionName;

                            _productOptionRepository.Add(newProductOption);
                            await _productOptionRepository.SaveChangesAsync();
                        }
                        else
                        {
                            // 舊規格種類 -> 更新
                            productOption.OptionNo = option.OptionNo;
                            productOption.OptionType = option.OptionType;
                            productOption.Sort = option.Sort;
                            productOption.Name = option.OptionName;

                            await _productOptionRepository.SaveChangesAsync();
                        }
                    }
                    #endregion

                    // ProductList 處理
                    string erpMessage = "";
                    string snMessage = "";
                    string bonusMessage = "";
                    bool checkErpCode = true;
                    bool checkSN = true;
                    bool checkBonusType = true;
                    var allSaleTypes = _productAllowedSaleTypeRepository.Query().ToList();
                    List<int> allowedSaleType = allSaleTypes.Select(x => x.AllowedSaleType).ToList();// 允售類別
                    List<int> militaryAllowedSaleType = allSaleTypes.Where(x => x.IsMilitary).Select(x => x.AllowedSaleType).ToList(); //軍品允售類別
                    List<int> nonMilitaryAllowedSaleType = allSaleTypes.Where(x => !x.IsMilitary).Select(x => x.AllowedSaleType).ToList(); //非軍品允售類別

                    foreach (ProductData product in form.ProductList)
                    {
                        //檢查軍品主檔 & ERPCode
                        bool isMilitary = false;
                        if (!string.IsNullOrEmpty(product.ErpCode))
                        {
                            // 查詢商品的ERPCode
                            var category = await _categoryRepo.Query().Where(x => x.ErpCode.Equals(product.ErpCode)).FirstOrDefaultAsync();
                            if (category != null)
                            {
                                if (category.ParentErpCategoryNo != null)
                                {
                                    //查詢這個ERPCode的父層
                                    var parentCategory = await _categoryRepo.Query().Where(x => x.ErpCategoryNo.Equals(category.ParentErpCategoryNo)).FirstOrDefaultAsync();
                                    if (parentCategory != null)
                                    {
                                        //判斷是否為軍品 true -> 確認SN
                                        if (category.IsMilitary == true || parentCategory.IsMilitary == true)
                                        {
                                            isMilitary = true;

                                            if (string.IsNullOrEmpty(product.SN))
                                            {
                                                checkSN = false;
                                                snMessage += $"商品條碼[{product.ProductBarCode}]為軍品主商品，對應不到軍品主檔SN編號[{product.SN}]。\n";
                                            }
                                            else
                                            {
                                                MilitaryProduct militaryProduct = null;
                                                if (!string.IsNullOrEmpty(product.SN))
                                                {
                                                    militaryProduct = await _militaryProductRepository.Query().Where(x => x.SN.Equals(product.SN)).FirstOrDefaultAsync();
                                                }
                                                if (militaryProduct == null)
                                                {
                                                    checkSN = false;
                                                    snMessage += $"商品條碼[{product.ProductBarCode}]為軍品主商品，對應不到軍品主檔SN編號[{product.SN}]。\n";
                                                }
                                                else
                                                {
                                                    if (allowedSaleType.Contains(product.AllowedSaleType))
                                                    {
                                                        if (!militaryAllowedSaleType.Contains(product.AllowedSaleType))
                                                        {
                                                            checkSN = false;
                                                            string allowedSaleTypeString = string.Join("/", militaryAllowedSaleType);
                                                            snMessage += $"商品條碼[{product.ProductBarCode}]為軍品，對應允售類別應為{allowedSaleTypeString}。\n";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        checkSN = false;
                                                        snMessage += $"商品條碼[{product.ProductBarCode}]，請填入對應允售類別。\n";
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (allowedSaleType.Contains(product.AllowedSaleType))
                                            {
                                                if (!nonMilitaryAllowedSaleType.Contains(product.AllowedSaleType))
                                                {
                                                    checkSN = false;
                                                    string allowedSaleTypeString = string.Join("/", nonMilitaryAllowedSaleType);
                                                    snMessage += $"商品條碼[{product.ProductBarCode}]非軍品，對應允售類別應為{allowedSaleTypeString}。\n";
                                                }
                                            }
                                            else
                                            {
                                                checkSN = false;
                                                snMessage += $"商品條碼[{product.ProductBarCode}]，請填入對應允售類別。\n";
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (category.IsMilitary == true)
                                    {
                                        isMilitary = true;

                                        if (string.IsNullOrEmpty(product.SN))
                                        {
                                            checkSN = false;
                                            snMessage += $"商品條碼[{product.ProductBarCode}]為軍品主商品，對應不到軍品主檔SN編號[{product.SN}]。\n";
                                        }
                                        else
                                        {
                                            var militaryProduct = await _militaryProductRepository.Query().Where(x => x.SN.Equals(product.SN)).FirstOrDefaultAsync();
                                            if (militaryProduct == null)
                                            {
                                                checkSN = false;
                                                snMessage += $"商品條碼[{product.ProductBarCode}]為軍品主商品，對應不到軍品主檔SN編號[{product.SN}]。\n";
                                            }
                                            else
                                            {
                                                if (allowedSaleType.Contains(product.AllowedSaleType))
                                                {
                                                    if (!militaryAllowedSaleType.Contains(product.AllowedSaleType))
                                                    {
                                                        checkSN = false;
                                                        string allowedSaleTypeString = string.Join("/", militaryAllowedSaleType);
                                                        snMessage += $"商品條碼[{product.ProductBarCode}]為軍品，對應允售類別應為{allowedSaleTypeString}。\n";
                                                    }
                                                }
                                                else
                                                {
                                                    checkSN = false;
                                                    snMessage += $"商品條碼[{product.ProductBarCode}]，請填入對應允售類別。\n";
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (allowedSaleType.Contains(product.AllowedSaleType))
                                        {
                                            if (!nonMilitaryAllowedSaleType.Contains(product.AllowedSaleType))
                                            {
                                                checkSN = false;
                                                string allowedSaleTypeString = string.Join("/", nonMilitaryAllowedSaleType);
                                                snMessage += $"商品條碼[{product.ProductBarCode}]非軍品，對應允售類別應為{allowedSaleTypeString}。\n";
                                            }
                                        }
                                        else
                                        {
                                            checkSN = false;
                                            snMessage += $"商品條碼[{product.ProductBarCode}]，請填入對應允售類別。\n";
                                        }
                                    }
                                }
                            }
                            else
                            {
                                checkErpCode = false;
                                erpMessage += $"商品條碼[{product.ProductBarCode}]的ErpCode[{product.ErpCode}]查無資料。\n";
                            }
                        }
                        else
                        {
                            checkErpCode = false;
                            erpMessage += $"商品條碼[{product.ProductBarCode}]的ErpCode[{product.ErpCode}]查無資料。\n";
                        }

                        isMilitaryMap.Add(product.ProductBarCode, isMilitary);
                        //檢查紅利點數類別(BonusType)，如果是軍品 BonusType=null，如果非軍品 BonusType為必填，另外確認是否有紅利點數類別的資料
                        if (isMilitary)
                        {
                            if (product.BonusType != null)
                            {
                                checkBonusType = false;
                                bonusMessage += $"商品條碼[{product.ProductBarCode}]為軍品，不可填寫BonusType。\n";
                            }
                        }
                        else
                        {
                            if (product.BonusType == null)
                            {
                                checkBonusType = false;
                                bonusMessage += $"商品條碼[{product.ProductBarCode}]為非軍品，BonusType為必填值。\n";
                            }
                            else
                            {
                                var queryBonusType = await _productBonusRepository.Query().Where(x => x.BonusType == product.BonusType).FirstOrDefaultAsync();
                                if (queryBonusType == null)
                                {
                                    checkBonusType = false;
                                    bonusMessage += $"商品條碼[{product.ProductBarCode}]的BonusType[{product.BonusType}]查無資料。\n";
                                }
                            }
                        }

                        // 商品的hasOptions和isVisibleIndividually判斷
                        bool hasOptions = false;
                        bool isVisibleIndividually = false;
                        if (product.ProductOptionList != null && product.ProductOptionList.Count != 0)
                        {
                            hasOptions = true;
                            isVisibleIndividually = true;
                        }
                        else if (string.IsNullOrWhiteSpace(product.ParentProductBarCode) && (product.ProductOptionList == null || product.ProductOptionList.Count == 0))
                        {
                            isVisibleIndividually = true;
                        }
                        else if (!string.IsNullOrWhiteSpace(product.ParentProductBarCode) && product.ParentProductBarCode.Equals(product.ProductBarCode))
                        {
                            isVisibleIndividually = true;
                        }
                        _logger.LogInformation($"isVisibleIndividually: {isVisibleIndividually}");
                        var user = await _userRepository.Query().Where(x => x.UserName.Equals("system")).FirstOrDefaultAsync();
                        var checkProduct = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();

                        if (checkProduct == null)
                        {
                            _logger.LogInformation("新建商品檔案");
                            //insert
                            Product newProduct = new Product();
                            newProduct.Name = product.ProductName;
                            newProduct.Slug = product.ProductName;
                            newProduct.BarCode = product.ProductBarCode;
                            newProduct.IsAllowReturn = product.IsAllowReturn;
                            newProduct.IsPreOrder = product.IsPreOrder;
                            newProduct.PreOrderShippingDate = product.PreOrderShippingDate;       //2023年12月31日 22:41 發現的bug... 少存這個日期
                            newProduct.IsMeasurements = product.IsMeasurements;
                            newProduct.IsIndividualPurchase = product.IsIndividualPurchase;
                            newProduct.IsAutoRemove = product.IsAutoRemove;
                            newProduct.IsMaleRestriction = product.IsMaleRestriction;
                            newProduct.IsFemaleRestriction = product.IsFemaleRestriction;
                            newProduct.IsRankRestriction = product.IsRankRestriction;
                            newProduct.MilitaryPointsYealyQuantity = product.MilitaryPointsYealyQuantity;
                            newProduct.Description = product.Description;
                            newProduct.ShortDescription = product.ShortDescription;
                            newProduct.Specification = product.Specification;
                            newProduct.ShoppingNote = product.ShoppingNote;
                            newProduct.DeliveryNote = product.DeliveryNote;
                            newProduct.MainMenuId = product.MainMenuId;
                            newProduct.Price = product.SalePrice;
                            newProduct.OriginalPrice = product.OriginalPrice;
                            newProduct.SalePrice = product.SalePrice;
                            newProduct.SpecialPrice = product.SpecialPrice;
                            newProduct.MetaTitle = product.MetaTitle;
                            newProduct.MeasrueType = product.MeasrueType;
                            newProduct.ERPCode = product.ErpCode;
                            newProduct.SpecificationCount = product.SpecificationCount;
                            newProduct.BonusType = product.BonusType;
                            newProduct.AllowedSaleType = product.AllowedSaleType;

                            // 商品的ispublished判斷 : 子商品IsPublished若為null，用父商品的IsPublished
                            bool checkParentIspublish = false;
                            if (string.IsNullOrEmpty(product.ParentProductBarCode) || product.IsPublished != null)
                            {
                                checkParentIspublish = (bool)product.IsPublished;
                            }
                            else if (!string.IsNullOrEmpty(product.ParentProductBarCode) && product.IsPublished == null)
                            {
                                var parent = _productRepository.Query().Where(x => x.BarCode == product.ParentProductBarCode).FirstOrDefault();
                                checkParentIspublish = parent.IsPublished;
                            }
                            newProduct.IsPublished = checkParentIspublish;

                            //其他欄位
                            newProduct.IsDeleted = false;
                            newProduct.CreatedById = user.Id;
                            newProduct.CreatedOn = new DateTimeOffset(DateTime.Now);
                            newProduct.LatestUpdatedById = user.Id;
                            newProduct.LatestUpdatedOn = new DateTimeOffset(DateTime.Now);
                            newProduct.HasOptions = hasOptions;
                            newProduct.IsVisibleIndividually = isVisibleIndividually;
                            newProduct.IsFeatured = false;
                            newProduct.IsCallForPricing = false;
                            newProduct.IsAllowToOrder = true;
                            newProduct.StockTrackingIsEnabled = true;
                            newProduct.StockQuantity = 0;
                            newProduct.DisplayOrder = 0;
                            newProduct.ReviewsCount = 0;
                            newProduct.TaxClassId = 1;
                            if (isMilitary == true)
                            {
                                newProduct.SN = product.SN;
                            }

                            addProductList.Add(newProduct);
                        }
                        else
                        {
                            _logger.LogInformation("更新商品檔案");
                            //備份商品主檔
                            await BackupProduct(checkProduct, LogInfoConstants.TYPE_API, LogInfoConstants.BATCH_PRODUCT);

                            var parentProduct = await _productRepository.Query().Where(x => !string.IsNullOrEmpty(product.ParentProductBarCode) && x.BarCode == product.ParentProductBarCode).FirstOrDefaultAsync();
                            //update商品主檔
                            Product updateProduct = new Product();
                            updateProduct.Name = product.ProductName;
                            updateProduct.Slug = product.ProductName;
                            updateProduct.HasOptions = hasOptions;
                            updateProduct.IsVisibleIndividually = isVisibleIndividually;
                            updateProduct.BarCode = product.ProductBarCode;
                            updateProduct.IsAllowReturn = product.IsAllowReturn;
                            updateProduct.IsPreOrder = product.IsPreOrder;
                            updateProduct.PreOrderShippingDate = product.PreOrderShippingDate;       //2023年12月31日 22:41 發現的bug... 少存這個日期
                            updateProduct.IsMeasurements = product.IsMeasurements;
                            updateProduct.IsIndividualPurchase = product.IsIndividualPurchase;
                            updateProduct.IsAutoRemove = product.IsAutoRemove;
                            updateProduct.IsMaleRestriction = product.IsMaleRestriction;
                            updateProduct.IsFemaleRestriction = product.IsFemaleRestriction;
                            updateProduct.IsRankRestriction = product.IsRankRestriction;
                            updateProduct.MilitaryPointsYealyQuantity = product.MilitaryPointsYealyQuantity;
                            updateProduct.Description = product.Description;
                            updateProduct.ShortDescription = product.ShortDescription;
                            updateProduct.Specification = product.Specification;
                            updateProduct.ShoppingNote = product.ShoppingNote;
                            updateProduct.DeliveryNote = product.DeliveryNote;
                            updateProduct.MainMenuId = product.MainMenuId;
                            updateProduct.Price = product.SalePrice;
                            updateProduct.OriginalPrice = product.OriginalPrice;
                            updateProduct.SalePrice = product.SalePrice;
                            updateProduct.SpecialPrice = product.SpecialPrice;
                            updateProduct.MetaTitle = product.MetaTitle;
                            updateProduct.MeasrueType = product.MeasrueType;
                            updateProduct.ERPCode = product.ErpCode;
                            updateProduct.SpecificationCount = product.SpecificationCount;
                            updateProduct.BonusType = product.BonusType;
                            updateProduct.AllowedSaleType = product.AllowedSaleType; //看主商品還是子商品的允售類別

                            // 商品的ispublished判斷 : 子商品IsPublished若為null，用父商品的IsPublished
                            bool checkParentIspublish = false;
                            if (string.IsNullOrEmpty(product.ParentProductBarCode) || product.IsPublished != null)
                            {
                                checkParentIspublish = (bool)product.IsPublished;
                            }
                            else if (!string.IsNullOrEmpty(product.ParentProductBarCode) && product.IsPublished == null)
                            {
                                checkParentIspublish = parentProduct.IsPublished;
                            }
                            updateProduct.IsPublished = checkParentIspublish;

                            //其他欄位
                            updateProduct.LatestUpdatedById = user.Id;
                            updateProduct.LatestUpdatedOn = new DateTimeOffset(DateTime.Now);
                            if (isMilitary == true)
                            {
                                updateProduct.SN = product.SN;
                            }
                            updateProductList.Add(updateProduct);
                        }
                    }

                    if (checkErpCode == false)
                    {
                        check = false;
                        result.ResponseCode = 719;
                        result.ResponseMsg = erpMessage;
                        transactionProduct.Rollback();
                    }
                    else if (!checkBonusType)
                    {
                        check = false;
                        result.ResponseCode = 746;
                        result.ResponseMsg = bonusMessage;
                        transactionProduct.Rollback();
                    }
                    else
                    {
                        if (checkSN == false)
                        {
                            check = false;
                            result.ResponseCode = 720;
                            result.ResponseMsg = snMessage;
                            transactionProduct.Rollback();
                        }
                        else
                        {
                            foreach (Product updateProduct in updateProductList)
                            {
                                Product checkProduct = await _productRepository.Query().Where(x => x.BarCode == updateProduct.BarCode).FirstOrDefaultAsync();
                                checkProduct.Name = updateProduct.Name;
                                checkProduct.Slug = updateProduct.Slug;
                                checkProduct.HasOptions = updateProduct.HasOptions;
                                checkProduct.IsVisibleIndividually = updateProduct.IsVisibleIndividually;
                                checkProduct.BarCode = updateProduct.BarCode;
                                checkProduct.IsAllowReturn = updateProduct.IsAllowReturn;
                                checkProduct.IsPreOrder = updateProduct.IsPreOrder;
                                checkProduct.PreOrderShippingDate = updateProduct.PreOrderShippingDate;
                                checkProduct.IsMeasurements = updateProduct.IsMeasurements;
                                checkProduct.IsIndividualPurchase = updateProduct.IsIndividualPurchase;
                                checkProduct.IsAutoRemove = updateProduct.IsAutoRemove;
                                checkProduct.IsMaleRestriction = updateProduct.IsMaleRestriction;
                                checkProduct.IsFemaleRestriction = updateProduct.IsFemaleRestriction;
                                checkProduct.IsRankRestriction = updateProduct.IsRankRestriction;
                                checkProduct.MilitaryPointsYealyQuantity = updateProduct.MilitaryPointsYealyQuantity;
                                checkProduct.Description = updateProduct.Description;
                                checkProduct.ShortDescription = updateProduct.ShortDescription;
                                checkProduct.Specification = updateProduct.Specification;
                                checkProduct.ShoppingNote = updateProduct.ShoppingNote;
                                checkProduct.DeliveryNote = updateProduct.DeliveryNote;
                                checkProduct.MainMenuId = updateProduct.MainMenuId;
                                checkProduct.Price = updateProduct.Price;
                                checkProduct.OriginalPrice = updateProduct.OriginalPrice;
                                checkProduct.SalePrice = updateProduct.SalePrice;
                                checkProduct.SpecialPrice = updateProduct.SpecialPrice;
                                checkProduct.MetaTitle = updateProduct.MetaTitle;
                                checkProduct.MeasrueType = updateProduct.MeasrueType;
                                checkProduct.ERPCode = updateProduct.ERPCode;
                                checkProduct.SpecificationCount = updateProduct.SpecificationCount;
                                checkProduct.BonusType = updateProduct.BonusType;
                                checkProduct.IsPublished = updateProduct.IsPublished;
                                checkProduct.LatestUpdatedById = updateProduct.LatestUpdatedById;
                                checkProduct.LatestUpdatedOn = updateProduct.LatestUpdatedOn;
                                checkProduct.SN = updateProduct.SN;
                                checkProduct.AllowedSaleType = updateProduct.AllowedSaleType;
                            }
                            _productRepository.AddRange(addProductList);
                            await _productRepository.SaveChangesAsync();

                            //var removeproductlink = new List<ProductLink>();
                            var addproductlink = new List<ProductLink>();
                            //var removepoc = new List<ProductOptionCombination>();
                            var addpoc = new List<ProductOptionCombination>();
                            var removeattr = new List<ProductAttributeValue>();
                            var addattr = new List<ProductAttributeValue>();
                            //var removeoptionvalue = new List<ProductOptionValue>();
                            var addoptionvalue = new List<ProductOptionValue>();
                            var removepf = new List<ProductFile>();
                            var addpf = new List<ProductFile>();

                            //先處理父商品
                            var parentProductList = form.ProductList.Where(product => !string.IsNullOrWhiteSpace(product.ParentProductBarCode) && product.ProductBarCode.Trim().Equals(product.ParentProductBarCode.Trim())).ToList();
                            foreach (var product in parentProductList)
                            {
                                var getProduct = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();
                                //var pProduct = await _productRepository.Query().Where(x => !string.IsNullOrEmpty(product.ParentProductBarCode) && x.BarCode == product.ParentProductBarCode).FirstOrDefaultAsync();

                                //取得子商品的LIST
                                List<ProductData> subProductList = form.ProductList.Where(x => x.ParentProductBarCode.Trim().Equals(product.ProductBarCode.Trim())).ToList();

                                // 從子商品List 去查 ProdcutLink跟ProductOptionCombination，將之前可能是主商品的子商品的productLink isDisplay變更為False
                                foreach (ProductData subProduct in subProductList)
                                {
                                    //查詢ProductLink的ProductId(主商品ID)為 子商品的ID
                                    var checkProductLink = await (from pl in _productLinkRepository.Query()
                                                                  join p in _productRepository.Query() on pl.ProductId equals p.Id into productGroup1
                                                                  from productItem1 in productGroup1.DefaultIfEmpty()
                                                                  join p in _productRepository.Query() on pl.LinkedProductId equals p.Id into productGroup2
                                                                  from productItem2 in productGroup2.DefaultIfEmpty()
                                                                  where (productItem1 != null && productItem1.BarCode == subProduct.ProductBarCode) ||
                                                                        (productItem2 != null && productItem2.BarCode == subProduct.ProductBarCode)
                                                                  select pl).ToListAsync();

                                    foreach (ProductLink cp in checkProductLink)
                                    {
                                        cp.IsDisplay = false;
                                        cp.LatestUpdatedOn = DateTime.Now;
                                    }

                                    //查詢ProductOptionCombination的ParentProductId(主商品ID)為 子商品的ID
                                    var checkProductOptionCombination = await (from pl in _productOptionCombinationRepository.Query()
                                                                               join p in _productRepository.Query() on pl.ParentProductId equals p.Id into productGroup1
                                                                               from productItem1 in productGroup1.DefaultIfEmpty()
                                                                               join p in _productRepository.Query() on pl.ProductId equals p.Id into productGroup2
                                                                               from productItem2 in productGroup2.DefaultIfEmpty()
                                                                               where (productItem1 != null && productItem1.BarCode == subProduct.ProductBarCode) ||
                                                                                     (productItem2 != null && productItem2.BarCode == subProduct.ProductBarCode)
                                                                               select pl).ToListAsync();
                                    foreach (ProductOptionCombination poc in checkProductOptionCombination)
                                    {
                                        poc.IsDisplay = false;
                                        poc.LatestUpdatedOn = DateTime.Now;
                                    }
                                }

                                //處理父商品的optionValue
                                if (product.ProductOptionList != null && product.ProductOptionList.Count() != 0)
                                {
                                    foreach (ProductOptionData option in product.ProductOptionList)
                                    {
                                        //查詢規格種類
                                        ProductOption productOption = await _productOptionRepository.Query().Where(x => x.OptionNo.Equals(option.OptionNo)).FirstOrDefaultAsync();
                                        //查詢OptionValue 是否有資料 有：update 沒有：insert
                                        ProductOptionValue optionValue = await _productOptionValueRepository.Query().Where(x => x.ProductId == getProduct.Id && x.OptionId == productOption.Id).FirstOrDefaultAsync();
                                        //組Json
                                        string[] valueSplit = option.AllOptionValue.Split(',');
                                        List<ProductOptionJson> jsonList = new List<ProductOptionJson>();
                                        foreach (string v in valueSplit)
                                        {
                                            ProductOptionJson productOptionJson = new ProductOptionJson();
                                            productOptionJson.Key = v;

                                            jsonList.Add(productOptionJson);
                                        }

                                        if (optionValue == null)
                                        {
                                            //insert
                                            optionValue = new ProductOptionValue();
                                            optionValue.OptionId = productOption.Id;
                                            optionValue.ProductId = getProduct.Id;
                                            optionValue.Value = JsonConvert.SerializeObject(jsonList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            optionValue.SortIndex = 0;
                                            optionValue.SizeRestrictionType = option.SizeRestrictionType;
                                            optionValue.SizeRestrictionRange = option.SizeRestrictionRange;
                                            optionValue.CreatedOn = DateTime.Now;
                                            optionValue.LatestUpdatedOn = DateTime.Now;

                                            addoptionvalue.Add(optionValue);
                                        }
                                        else
                                        {
                                            //update
                                            optionValue.OptionId = productOption.Id;
                                            optionValue.ProductId = getProduct.Id;
                                            optionValue.Value = JsonConvert.SerializeObject(jsonList, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                                            optionValue.SortIndex = 0;
                                            optionValue.SizeRestrictionType = option.SizeRestrictionType;
                                            optionValue.SizeRestrictionRange = option.SizeRestrictionRange;
                                            optionValue.LatestUpdatedOn = DateTime.Now;
                                        }
                                    }
                                }
                            }

                            //check成功才進行insert或update
                            foreach (ProductData product in form.ProductList)
                            {
                                bool isMilitary = isMilitaryMap[product.ProductBarCode];
                                var user = await _userRepository.Query().Where(x => x.UserName.Equals("system")).FirstOrDefaultAsync();
                                var getNewProduct = await _productRepository.Query().Where(x => x.BarCode == product.ProductBarCode).FirstOrDefaultAsync();
                                var parentProduct = await _productRepository.Query().Where(x => !string.IsNullOrEmpty(product.ParentProductBarCode) && x.BarCode == product.ParentProductBarCode).FirstOrDefaultAsync();

                                //刪除舊的Attribute
                                var attributeValueList = _productAttributeValueRepository.Query().Where(x => x.ProductId == getNewProduct.Id).ToList();
                                if (attributeValueList != null && attributeValueList.Count > 0)
                                {
                                    removeattr.AddRange(attributeValueList);
                                }

                                //加入對應的Attribute
                                if (isMilitary == true)
                                {
                                    var militaryAttribute = await _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("MilitaryRestricted")).FirstOrDefaultAsync();
                                    if (militaryAttribute != null)
                                    {
                                        ProductAttributeValue productAttribute = new ProductAttributeValue();
                                        productAttribute.AttributeId = militaryAttribute.Id;
                                        productAttribute.ProductId = getNewProduct.Id;
                                        addattr.Add(productAttribute);
                                    }
                                }
                                if (product.IsMeasurements == true)
                                {
                                    var measurementAttribute = await _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("Measurements")).FirstOrDefaultAsync();
                                    if (measurementAttribute != null)
                                    {
                                        ProductAttributeValue productAttribute = new ProductAttributeValue();
                                        productAttribute.AttributeId = measurementAttribute.Id;
                                        productAttribute.ProductId = getNewProduct.Id;
                                        addattr.Add(productAttribute);
                                    }
                                }
                                if (product.IsMaleRestriction == true)
                                {
                                    var maleAttribute = await _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("MaleRestricted")).FirstOrDefaultAsync();
                                    if (maleAttribute != null)
                                    {
                                        ProductAttributeValue productAttribute = new ProductAttributeValue();
                                        productAttribute.AttributeId = maleAttribute.Id;
                                        productAttribute.ProductId = getNewProduct.Id;
                                        addattr.Add(productAttribute);
                                    }
                                }
                                if (product.IsFemaleRestriction == true)
                                {
                                    var femaleAttribute = await _productAttributeRepository.Query().Where(x => x.AttributeNo.Equals("FemaleRestricted")).FirstOrDefaultAsync();
                                    if (femaleAttribute != null)
                                    {
                                        ProductAttributeValue productAttribute = new ProductAttributeValue();
                                        productAttribute.AttributeId = femaleAttribute.Id;
                                        productAttribute.ProductId = getNewProduct.Id;
                                        addattr.Add(productAttribute);
                                    }
                                }

                                // 商品關聯ProductLink ProductOptionCombination ProductOptionValue
                                if (parentProduct != null)
                                {
                                    //處理ProductLink
                                    var link = await _productLinkRepository.Query().Where(x => x.ProductId == parentProduct.Id && x.LinkedProductId == getNewProduct.Id).FirstOrDefaultAsync();

                                    if (link != null)
                                    {
                                        //update
                                        link.IsDisplay = true;
                                        link.LatestUpdatedOn = DateTime.Now;
                                    }
                                    else
                                    {
                                        //insert
                                        link = new ProductLink();
                                        link.ProductId = parentProduct.Id;
                                        link.LinkedProductId = getNewProduct.Id;
                                        link.LinkType = ProductLinkType.Super;
                                        link.CreatedOn = DateTime.Now;
                                        link.LatestUpdatedOn = DateTime.Now;
                                        link.IsDisplay = true;

                                        addproductlink.Add(link);
                                    }

                                    //處理ProductOptionCombination
                                    if (product.ProductOptionValueList != null && product.ProductOptionValueList.Count() != 0)
                                    {
                                        foreach (ProductOptionValueData optionValue in product.ProductOptionValueList)
                                        {
                                            var optionCombination = await _productOptionCombinationRepository.Query().Where(x => x.ParentProductId == parentProduct.Id && x.ProductId == getNewProduct.Id).FirstOrDefaultAsync();
                                            var productOption = await _productOptionRepository.Query().Where(x => x.OptionNo.Equals(optionValue.OptionNo)).FirstOrDefaultAsync();

                                            ProductOptionValue productOptionValue = new ProductOptionValue();
                                            if (addoptionvalue.Count != 0)
                                            {
                                                productOptionValue = addoptionvalue.Where(x => x.ProductId == parentProduct.Id && x.OptionId == productOption.Id).FirstOrDefault();
                                            }
                                            else
                                            {
                                                productOptionValue = _productOptionValueRepository.Query().Where(x => x.ProductId == parentProduct.Id && x.OptionId == productOption.Id).FirstOrDefault();
                                            }

                                            List<ProductOptionJson> productOptions = JsonConvert.DeserializeObject<List<ProductOptionJson>>(productOptionValue.Value);
                                            int index = productOptions.FindIndex(option => option.Key == optionValue.OptionValue) + 1;

                                            if (optionCombination == null)
                                            {
                                                //insert
                                                optionCombination = new ProductOptionCombination();
                                                optionCombination.ProductId = getNewProduct.Id;
                                                optionCombination.OptionId = productOption.Id;
                                                optionCombination.Value = optionValue.OptionValue;
                                                optionCombination.SortIndex = index;
                                                optionCombination.ParentProductId = parentProduct.Id;
                                                optionCombination.IsDisplay = true;
                                                optionCombination.CreatedOn = DateTime.Now;
                                                optionCombination.LatestUpdatedOn = DateTime.Now;

                                                addpoc.Add(optionCombination);
                                            }
                                            else
                                            {
                                                //update
                                                optionCombination.OptionId = productOption.Id;
                                                optionCombination.Value = optionValue.OptionValue;
                                                optionCombination.SortIndex = index;
                                                optionCombination.IsDisplay = true;
                                                optionCombination.LatestUpdatedOn = DateTime.Now;
                                            }
                                        }
                                    }
                                }

                                // 刪除該商品對應圖片檔名後更新
                                var fileList = _productFileRepository.Query().Where(x => x.ProductId == getNewProduct.Id).ToList();
                                if (fileList != null && fileList.Count > 0)
                                {
                                    removepf.AddRange(fileList);
                                }

                                // 新增商品檔名
                                foreach (ProductFileData file in product.ProductFileNameList)
                                {
                                    string tempFileName = file.FileName.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
                                    if (tempFileName.StartsWith(Path.DirectorySeparatorChar))
                                    {
                                        tempFileName = tempFileName.Substring(1);
                                    }
                                    ProductFile productFile = new ProductFile
                                    {
                                        ProductId = getNewProduct.Id,
                                        FileName = tempFileName,
                                        Sort = file.Sort,
                                        FileDisplayPlace = file.FileDisplayPlace
                                    };
                                    addpf.Add(productFile);
                                }
                            }
                            _productFileRepository.RemoveRange(removepf);
                            _productFileRepository.AddRange(addpf);
                            _productAttributeValueRepository.RemoveRange(removeattr);
                            _productAttributeValueRepository.AddRange(addattr);
                            _productLinkRepository.AddRange(addproductlink);
                            _productOptionValueRepository.AddRange(addoptionvalue);
                            _productOptionCombinationRepository.AddRange(addpoc);
                            await _productOptionCombinationRepository.SaveChangesAsync();
                            transactionProduct.Commit();
                        }
                    }
                }

                if (result.ResponseCode == 994)
                {
                    result.ResponseMsg = "request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)";
                }
                _logger.LogInformation($"result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return result;
            }
            catch (Exception ex)
            {
                transactionProduct.Rollback();
                _logger.LogError(ex, "更新[生活ERP]所有[商品]資料(含[規格選項]對應資料)至[EC平台]發生錯誤");
                result.ResponseCode = 993;
                result.ResponseMsg = "系統錯誤-資料庫無回應";
                return result;
            }
        }

        /// <summary>
        /// api-45 取得[EC平台銷售訂單]付款資料
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public List<CheckEcSaleOrderPaymentDetail> CheckEcSaleOrderPayment(DateTime paymentTimeStart, DateTime paymentTimeEnd)
        {
            List<CheckEcSaleOrderPaymentDetail> ecOrderPaymentList = new List<CheckEcSaleOrderPaymentDetail>();
            var orderList = _orderRepository.Query().Where(x => x.PaymentTime > paymentTimeStart && x.PaymentTime < paymentTimeEnd).ToList();
            foreach (Order order in orderList)
            {
                if (order.OrderStatus != 110 || order.OrderSource != 1 || order.TransactionType != 1)
                {
                    continue;
                }

                CheckEcSaleOrderPaymentDetail orderDetail = new CheckEcSaleOrderPaymentDetail();
                orderDetail.EcOrderNo = order.OrderNo;
                orderDetail.OrderPaymentTime = order.PaymentTime;
                orderDetail.MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime;
                orderDetail.MeasurementsData = order.MeasurementsData;
                orderDetail.UpperMeasurementsData = order.UpperMeasurementsData;
                orderDetail.LowerMeasurementsData = order.LowerMeasurementsData;
                orderDetail.CoatMeasurementsData = order.CoatMeasurementsData;
                orderDetail.OtherMeasurementsData = order.OtherMeasurementsData;

                ecOrderPaymentList.Add(orderDetail);
            }
            return ecOrderPaymentList;
        }

        /// <summary>
        /// 訂單查詢
        /// API-46
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public List<SaleOrderQueryDetail> GetSaleOrderQuery(string apiKey, string secret, SaleOrderQueryViewModel form)
        {
            var orderList = new List<Order>();
            var res = new Dictionary<string, object>();
            List<SaleOrderQueryDetail> OrderDetail = new List<SaleOrderQueryDetail>();

            var query = _orderRepository.Query();

            // 用訂單編號查
            if (!string.IsNullOrEmpty(form.OrderNo))
            {
                query = query.Where(x => x.OrderNo == form.OrderNo);
            }
            else
            {
                if (form.OrderCreateTimeStart.HasValue && form.OrderCreateTimeEnd.HasValue)
                {
                    query = query.Where(x => x.CreatedOn > form.OrderCreateTimeStart.Value && x.CreatedOn < form.OrderCreateTimeEnd.Value);
                }

                if (form.PaymentTimeStart.HasValue && form.PaymentTimeEnd.HasValue)
                {
                    query = query.Where(x => x.PaymentTime > form.PaymentTimeStart.Value && x.PaymentTime < form.PaymentTimeEnd.Value);
                }

                if (form.InvoiceTimeTimeStart.HasValue && form.InvoiceTimeTimeEnd.HasValue)
                {
                    query = query.Where(x => x.InvoiceTime > form.InvoiceTimeTimeStart.Value && x.InvoiceTime < form.InvoiceTimeTimeEnd.Value);
                }

                if (form.OrderType.HasValue)
                {
                    query = query.Where(x => x.OrderType == form.OrderType.Value);
                }

                if (form.TransactionType.HasValue)
                {
                    query = query.Where(x => x.TransactionType == form.TransactionType.Value);
                }

                if (form.OrderSource.HasValue)
                {
                    query = query.Where(x => x.OrderSource == form.OrderSource.Value);
                }
            }

            orderList = query.ToList();

            // 查不到訂單
            if (orderList.Count() == 0)
            {
                return null;
            }

            // 查到訂單
            foreach (Order order in orderList)
            {

                var sum = new Dictionary<long, int>();
                var payment = new Dictionary<long, decimal>();
                var militaryPoints = new Dictionary<long, decimal>();
                var bonus = new Dictionary<long, int>();
                //var voucher = new Dictionary<long, decimal>();
                var discountPrice = new Dictionary<long, decimal>();
                var UserData = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                // 查訂單明細
                var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
                var discountDetailList = _orderDiscountDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();

                // 使用 GroupJoin 方法實現 left join
                var leftJoinList = detailList.GroupJoin(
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

                //System.Diagnostics.Debug.WriteLine("----------------" + order.OrderNo + "--------------------");

                foreach (var detail in leftJoinList)
                {

                    // 如果sum裡面沒有
                    if (sum.ContainsKey(detail.ProductId) == false)
                    {
                        // 商品ID跟數量
                        sum.Add(detail.ProductId, detail.SaleQuantity);
                        // 商品ID跟總額
                        payment.Add(detail.ProductId, detail.DetailTotalPayment);
                        // 商品ID跟點數
                        militaryPoints.Add(detail.ProductId, detail.DetailTotalMilitaryPoints);
                        // 商品ID跟紅利
                        bonus.Add(detail.ProductId, detail.Bonus + (int)detail.VoucherDiscountPrice);
                        // 商品ID跟折扣金額
                        discountPrice.Add(detail.ProductId, detail.BonusDiscountPrice + detail.VoucherDiscountPrice);
                        // 商品ID跟購物金金額
                        //voucher.Add(detail.ProductId, detail.VoucherDiscountPrice);
                    }
                    else
                    {
                        // 如果有商品ID
                        sum[detail.ProductId] = sum[detail.ProductId] + detail.SaleQuantity;
                        // System.Diagnostics.Debug.WriteLine("----------------" + sum[detail.ProductId] + "--------------------"+ detail.SaleQuantity + "---------------");
                        payment[detail.ProductId] = payment[detail.ProductId] + detail.DetailTotalPayment;
                        militaryPoints[detail.ProductId] = militaryPoints[detail.ProductId] + detail.DetailTotalMilitaryPoints;
                        bonus[detail.ProductId] = bonus[detail.ProductId] + detail.Bonus + (int)detail.VoucherDiscountPrice;
                        discountPrice[detail.ProductId] = discountPrice[detail.ProductId] + detail.BonusDiscountPrice + detail.VoucherDiscountPrice;
                        //voucher[detail.ProductId] = voucher[detail.ProductId] + detail.VoucherDiscountPrice;
                    }
                }

                List<OrderProductDetailList> list = new List<OrderProductDetailList>();
                var check = new Dictionary<long, int>();
                foreach (OrderProductDetail detail in detailList)
                {
                    if (check.ContainsKey(detail.ProductId) == false)
                    {
                        // 查有沒有商品
                        var productData = _productRepository.Query().Where(x => x.BarCode == detail.ProductBarCode).FirstOrDefault();
                        check.Add(detail.ProductId, sum[detail.ProductId]);
                        OrderProductDetailList productDetail = new OrderProductDetailList
                        {
                            OrderDetailNo = detail.DetailSortNo,
                            ProductBarCode = detail.ProductBarCode,
                            ProductName = detail.ProductName,
                            SalePrice = detail.SalePrice,
                            SaleQuantity = sum[detail.ProductId],
                            IsReturn = detail.IsReturn,
                            LogisticsStatusCode = detail.LogisticsStatusCode,
                            DetailTotalPrice = detail.SalePrice * sum[detail.ProductId],
                            DetailTotalPayment = payment[detail.ProductId],
                            DetailTotalMilitaryPoints = militaryPoints[detail.ProductId],
                            MeasurementsNote = detail.MeasurementsNote,
                            DetailTotalDiscountPrice = discountPrice[detail.ProductId],
                            DetailTotalBonus = bonus[detail.ProductId],
                            //DetailVoucherDiscountPrice = voucher[detail.ProductId],
                            OrderDetailNote = detail.OrderDetailNote,
                        };
                        productDetail.MeasurementsNote = detail.MeasurementsNote;

                        if (productData != null)
                            productDetail.MeasrueType = productData.MeasrueType;

                        list.Add(productDetail);
                    }
                }

                bool hasDeliverySignatureImage = false;
                var logistic = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id && x.LogisticsStatusCode == 195).FirstOrDefault();
                if (logistic != null)
                {
                    if (string.IsNullOrEmpty(logistic.DeliverySignatureImage))
                    {
                        hasDeliverySignatureImage = true;
                    }
                }

                SaleOrderQueryDetail orderDetail = new SaleOrderQueryDetail
                {
                    OrderNo = order.OrderNo,
                    OrderTime = order.CreatedOn.DateTime,
                    OrderSource = order.OrderSource,
                    PosStoreNo = order.PosStoreNo,
                    TransactionType = order.TransactionType,
                    OriginalOrderNo = order.OriginalEcOrderNo,
                    OrderStatus = order.OrderStatus,
                    OrderType = order.OrderType,
                    MeasurementsDataConfirmStatus = order.MeasurementsDataConfirmStatus,
                    MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime,
                    IsCurrentSize = order.IsCurrentSize,
                    MeasurementsStoreNo = order.MeasurementsStoreNo,
                    ReservationTime = order.ReservationTime,
                    //orderDetail.MeasurementsTime = order.MeasurementsTime;
                    OrderNote = order.OrderNote,
                    TotalPayment = order.TotalPayment,
                    TotalMilitaryPoints = order.TotalMilitaryPoints,
                    TotalProductAmount = order.TotalProductAmount,
                    ShippingFeeOriginalPrice = order.ShippingFeeOriginalPrice,
                    ShippingFeeDiscountPrice = order.ShippingFeeDiscountPrice,
                    ShippingFee = order.ShippingFee,
                    PaymentMethod = order.PaymentMethod,
                    PaymentTime = order.PaymentTime,
                    CreditCardInstallmentTerm = order.CreditCardInstallmentTerm,
                    CreditCardFirst6Digits = order.CreditCardFirst6Digits,
                    CreditCardLast4Digits = order.CreditCardLast4Digits,
                    CreditCardInstitution = order.CreditCardInstitution,
                    InvoiceNo = order.InvoiceNo,
                    InvoiceAmount = order.InvoiceAmount,
                    InvoiceType = order.InvoiceType,
                    InvoiceTime = order.InvoiceTime,
                    InvoiceUniformNumbers = order.InvoiceUniformNumbers,
                    InvoiceTitle = order.InvoiceTitle,
                    InvoiceMobileCarrierNumber = order.InvoiceMobileCarrierNumber,
                    InvoiceDonate = order.InvoiceDonate,
                    MilitaryNumber = UserData.MilitaryNumber,
                    MemberMobile = UserData.PhoneNumber != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, UserData.PhoneNumber) : UserData.PhoneNumber,
                    Nickname = UserData.Nickname,
                    ShippingMethod = order.ShippingMethod,
                    StoreNo = order.StoreNo,
                    ReceiverName = order.ReceiverName != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverName) : order.ReceiverName,
                    ReceiverMobile = order.ReceiverMobile != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverMobile) : order.ReceiverMobile,
                    ReceiverAddress = order.ReceiverAddress != null ? EncryptionTool.EncryptWithPlatformAuth(apiKey, secret, order.ReceiverAddress) : order.ReceiverAddress,
                    ReceiverAddressIsElevator = order.ReceiverAddressIsElevator,
                    MemberSex = UserData.Sex,
                    MeasurementsData = order.MeasurementsData,
                    UpperMeasurementsData = order.UpperMeasurementsData,
                    LowerMeasurementsData = order.LowerMeasurementsData,
                    CoatMeasurementsData = order.CoatMeasurementsData,
                    OtherMeasurementsData = order.OtherMeasurementsData,
                    TotalBonus = order.TotalBonus + (int)order.TotalVoucherDiscountPrice,
                    TotalBonusDiscountPrice = order.TotalBonusDiscountPrice + order.TotalVoucherDiscountPrice,
                    TotalDiscountPrice = order.TotalDiscountPrice,
                    //TotalVoucherDiscountPrice = order.TotalVoucherDiscountPrice,
                    //CustomerOrderNote = order.CustomerOrderNote,
                    OrderProductDetailList = list,
                    HasDeliverySignatureImage = hasDeliverySignatureImage
                };

                string preOrderShippingDate = "";
                if (order.PreOrderShippingDate != null)
                {
                    preOrderShippingDate = order.PreOrderShippingDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
                }
                orderDetail.PreOrderShippingDate = preOrderShippingDate;

                OrderDetail.Add(orderDetail);
            }
            return OrderDetail;
        }

        /// <summary>
        /// 商品上下架變更
        /// API-05
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<ReturnResult> BatchProductPublish(ProductPublish form)
        {
            ReturnResult res = new ReturnResult();
            if (form != null)
            {
                if (form.PublishBarcodeList != null && form.PublishBarcodeList.Count > 0)
                {
                    foreach (var item in form.PublishBarcodeList)
                    {
                        // 檢查下架主商品
                        var p = await _productRepository.Query().Where(x => x.BarCode == item && x.IsVisibleIndividually && !x.IsPublished).FirstOrDefaultAsync();
                        if (p != null)
                        {
                            await BackupProduct(p, LogInfoConstants.TYPE_API, LogInfoConstants.BATCH_PRODUCT_PUBLISH);
                            p.IsPublished = true;
                            var linkp = await _productLinkRepository.Query().Where(x => x.ProductId == p.Id && x.IsDisplay == true).ToListAsync();
                            if (linkp != null && linkp.Count != 0)
                            {
                                foreach (var childp in linkp)
                                {
                                    var childproduct = await _productRepository.Query().Where(x => x.Id == childp.LinkedProductId).FirstOrDefaultAsync();
                                    if (childproduct != null)
                                    {
                                        await BackupProduct(childproduct, LogInfoConstants.TYPE_API, LogInfoConstants.BATCH_PRODUCT_PUBLISH);
                                        childproduct.IsPublished = true;
                                    }
                                }
                            }
                            await _productRepository.SaveChangesAsync();
                        }
                        else
                        {
                            res.Code = 701;
                            res.Message = "查無下架[商品]條碼資料";
                            return res;
                        }
                    }
                }
                if (form.UnPublishBarcodeList != null && form.UnPublishBarcodeList.Count > 0)
                {
                    foreach (var item in form.UnPublishBarcodeList)
                    {
                        // 檢查上架主商品
                        var p = await _productRepository.Query().Where(x => x.BarCode == item && x.IsVisibleIndividually && x.IsPublished).FirstOrDefaultAsync();
                        if (p != null)
                        {
                            await BackupProduct(p, LogInfoConstants.TYPE_API, LogInfoConstants.BATCH_PRODUCT_PUBLISH);
                            p.IsPublished = false;
                            var linkp = await _productLinkRepository.Query().Where(x => x.ProductId == p.Id && x.IsDisplay == true).ToListAsync();
                            if (linkp != null && linkp.Count != 0)
                            {
                                foreach (var childp in linkp)
                                {
                                    var childproduct = await _productRepository.Query().Where(x => x.Id == childp.LinkedProductId).FirstOrDefaultAsync();
                                    if (childproduct != null)
                                    {
                                        await BackupProduct(childproduct, LogInfoConstants.TYPE_API, LogInfoConstants.BATCH_PRODUCT_PUBLISH);
                                        childproduct.IsPublished = false;
                                    }
                                }
                            }
                            await _productRepository.SaveChangesAsync();
                        }
                        else
                        {
                            res.Code = 701;
                            res.Message = "查無上架[商品]條碼資料";
                            return res;
                        }
                    }
                }
            }
            res.Code = 200;
            res.Message = "";
            return res;
        }

        /// <summary>
        /// [EC平台]既有商品查詢
        /// API-06
        /// </summary>
        /// <returns></returns>
        public async Task<List<BatchProductList>> QueryProductList()
        {
            _logger.LogInformation("QueryProductList 開始查詢");
            //var productList = await (from x in _productRepository.Query()
            //                         join productLink in _ProductLinkRepository.Query() on x.Id equals productLink.LinkedProductId
            //                         join saleablequantity in _eCSaleableQuantityRepository.Query() on x.Id equals saleablequantity.ProductId
            //                         select new { Product = x, link = productLink, quantity = saleablequantity }).ToListAsync();

            var productList = await (from x in _productRepository.Query()
                                         //join productLink in _ProductLinkRepository.Query() on x.Id equals productLink.LinkedProductId into productLinkGroup
                                         //from productLink in productLinkGroup.DefaultIfEmpty()
                                     join saleablequantity in _eCSaleableQuantityRepository.Query() on x.Id equals saleablequantity.ProductId into saleableQuantityGroup
                                     from saleablequantity in saleableQuantityGroup.DefaultIfEmpty()
                                     select new { Product = x, Quantity = saleablequantity }).ToListAsync();

            _logger.LogInformation("productList 長度" + productList.Count().ToString());

            List<BatchProductList> batchProductList = productList
            .OrderBy(product => product.Product.Id)
            .Select(product => new BatchProductList
            {
                BarCode = product.Product.BarCode,
                ProductName = product.Product.Name,
                MetaTitle = product.Product.MetaTitle,
                ParentBarcode = (from parentProductLink in _productLinkRepository.Query()
                                 join parentProduct in _productRepository.Query() on parentProductLink.ProductId equals parentProduct.Id
                                 where parentProductLink.LinkedProductId == product.Product.Id && parentProductLink.IsDisplay == true
                                 select parentProduct.BarCode).FirstOrDefault() ?? product.Product?.BarCode,
                SN = product.Product.SN,
                MainMenuId = product.Product.MainMenuId,
                SalePrice = product.Product.SalePrice,
                OriginalPrice = product.Product.OriginalPrice,
                SpecialPrice = product.Product.SpecialPrice,
                isPublish = product.Product.IsPublished,
                IsAllowReturn = product.Product.IsAllowReturn,
                PreOrderShippingDate = product.Product.PreOrderShippingDate,
                IsMeasurements = product.Product.IsMeasurements,
                MeasrueType = product.Product.MeasrueType,
                IsMaleRestriction = product.Product.IsMaleRestriction,
                IsFemaleRestriction = product.Product.IsFemaleRestriction,
                SaleableQuantity = product.Quantity?.SaleableQuantity ?? 0
            }).ToList();

            _logger.LogInformation("QueryProductList 查詢完畢");
            return batchProductList;
        }

        /// <summary>
        /// [EC平台]訂單金流及發票查詢
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<EcOrderPaymentInvoiceResult> EcOrderPaymentInvoice(EcOrderPaymentInvoiceQuery form)
        {
            EcOrderPaymentInvoiceResult res = new EcOrderPaymentInvoiceResult();
            List<EcPayResult> ecpay = new List<EcPayResult>();
            List<LinePayResult> linepay = new List<LinePayResult>();
            List<InvoiceResult> invoice = new List<InvoiceResult>();
            List<ICashPayResult> icashpay = new List<ICashPayResult>();
            var order = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefaultAsync();
            if (order != null)
            {
                // 查第一張訂單
                var firstorder = await _orderRepository.Query().Where(x => x.OrderNo == order.FirstOrderNo).FirstOrDefaultAsync();
                if (firstorder != null)
                {
                    if (firstorder.PaymentMethod == (int)OrderPaymentMethod.EcPay)
                    {
                        var orderecpay = await _orderEcpayRepository.Query().Where(x => x.OrderId == firstorder.Id).ToListAsync();
                        if (orderecpay.Count > 0)
                        {
                            ecpay = orderecpay.OrderBy(x => x.Id).Select(x => new EcPayResult
                            {
                                MerchantTradeNo = x.MerchantTradeNo,
                                TradeCount = x.TradeCount,
                                Status = x.Status,
                                TradeNo = x.TradeNo,
                                CreatedOn = x.CreatedOn,
                                LatestUpdatedOn = x.LatestUpdatedOn
                            }).ToList();
                        }
                    }
                    else if (firstorder.PaymentMethod == (int)OrderPaymentMethod.LinePay)
                    {
                        var orderlinepay = await _orderLinePayRepository.Query().Where(x => x.OrderId == firstorder.Id).ToListAsync();
                        if (orderlinepay.Count > 0)
                        {
                            linepay = orderlinepay.OrderBy(x => x.Id).Select(x => new LinePayResult
                            {
                                LinePayTransactionId = x.LinePayTransactionId,
                                TradeCount = x.TradeCount,
                                Status = x.Status,
                                RefundTransactionId = x.RefundTransactionId,
                                CreatedOn = x.CreatedOn,
                                LatestUpdatedOn = x.LatestUpdatedOn

                            }).ToList();
                        }
                    }
                    else if (firstorder.PaymentMethod == (int)OrderPaymentMethod.iCashPay)
                    {
                        var orderICashPay = await _orderICashPayRepository.Query().Where(x => x.OrderId == firstorder.Id).ToListAsync();
                        var orderICashPayRefund = await _orderICashPayRefundRepository.Query().Where(x => x.OrderId == firstorder.Id).ToListAsync();

                        if (orderICashPay.Count > 0)
                        {
                            icashpay = orderICashPay.OrderBy(x => x.Id).Select(x => new ICashPayResult
                            {
                                MerchantTradeNo = x.MerchantTradeNo,
                                TradeCount = x.TradeCount,
                                Status = x.ECICashStatus,
                                TradeNo = x.TransactionId,
                                CreatedOn = x.CreatedOn,
                                LatestUpdatedOn = x.LatestUpdatedOn
                            }).ToList();
                        }

                        if (orderICashPayRefund.Count > 0)
                        {
                            var queryICashPayRefund = orderICashPayRefund.Select(x => new ICashPayResult
                            {
                                MerchantTradeNo = x.MerchantTradeNo,
                                TradeCount = x.TradeCount,
                                Status = x.ECICashStatus,
                                TradeNo = x.TransactionId,
                                CreatedOn = x.CreatedOn,
                                LatestUpdatedOn = x.LatestUpdatedOn
                            }).ToList();

                            icashpay.AddRange(queryICashPayRefund);
                        }
                    }

                    if (firstorder.InvoiceType.HasValue)
                    {
                        var orderinvoice = await _orderInvoiceRepository.Query().Where(x => x.OrderId == firstorder.Id).ToListAsync();
                        if (orderinvoice.Count > 0)
                        {
                            invoice = orderinvoice.OrderBy(x => x.Id).Select(x => new InvoiceResult
                            {
                                InvoiceStatus = x.InvoiceStatus,
                                InvoiceNo = x.InvoiceNo,
                                InvoiceDate = x.InvoiceDate,
                                SalesAmount = x.SalesAmount,
                                RandomNumber = x.RandomNumber,
                                AllowNo = x.AllowNo,
                                AllowanceTempDate = x.AllowanceTempDate,
                                TempExpireDate = x.TempExpireDate,
                                AllowanceDate = x.AllowanceDate,
                                RemainAllowanceAmt = x.RemainAllowanceAmt,
                                InvalidReason = x.InvalidReason,
                                InvalidDate = x.InvalidDate,
                                CreatedOn = x.CreatedOn
                            }).ToList();
                        }
                    }
                }

                res.Code = 200;
                res.Message = "查詢成功";

            }
            else
            {
                res.Code = 705;
                res.Message = "查無[EC平台銷售訂單]編號資料";
            }
            res.EcPayList = ecpay;
            res.LinePayList = linepay;
            res.ICashPayList = icashpay;
            res.InvoiceList = invoice;
            return res;
        }

        /// <summary>
        /// 驗證ApiKey來源
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public int CheckApiKeyFrom(string apiKey, string secret)
        {
            var auth = _platformAuthRepo.Query().Where(x => x.ApiKey.Equals(apiKey) && x.Secret.Equals(secret)).FirstOrDefault();
            var info = _platformInfoRepo.Query().Where(x => x.Id == auth.PlatformInfoId).FirstOrDefault();
            int result = 0;
            if (info.PlatformName.Contains("ERP"))
            {
                result = 2;
            }

            if (info.PlatformName.Contains("POS"))
            {
                result = 3;
            }
            return result;
        }

        /// <summary>
        /// 驗證verify來源
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public int CheckVerifyFrom(JWTVerifyResultViewModel verify)
        {
            var info = _platformInfoRepo.Query().Where(x => x.Id == verify.platformAuth.PlatformInfoId).FirstOrDefault();
            int result = 0;
            if (info.PlatformName.Contains("ERP"))
            {
                result = 2;
            }

            if (info.PlatformName.Contains("POS"))
            {
                result = 3;
            }
            return result;
        }

        /// <summary>
        /// API-49-[EC平台]編輯個人資料(性別/生日)
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<ReturnResult> EditMemberData(EditMemberData form)
        {
            string execDesc = "[SERVICE] API-49";
            _logger.LogInformation($"{execDesc}開始，form:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            ReturnResult res = new ReturnResult();
            using var transactionUser = _userRepository.BeginTransaction();
            try
            {
                string mda = form.PhoneAndMilitaryNumber.ToUpper().Trim();
                var user = await _userRepository.Query().Where(x => (x.PhoneNumber + x.MilitaryNumber).ToUpper().Equals(mda)).FirstOrDefaultAsync();
                if (user != null)
                {
                    var usersex = await _userSubDataRepository.Query().Where(x => x.UserId == user.Id).FirstOrDefaultAsync();

                    #region 修改生日
                    if (form.Birthday.HasValue)
                    {
                        _logger.LogInformation($"{execDesc} 修改生日，原生日：{user.Birthday}，修改後：{form.Birthday.Value}");
                        user.Birthday = form.Birthday.Value;
                    }
                    #endregion

                    #region 修改性別
                    if (form.Sex.HasValue)
                    {
                        _logger.LogInformation($"{execDesc} 修改性別，Core_user：原性別：{user.Sex}，Core_UserSubData：原性別：{usersex.Sex}，修改後：{form.Sex.Value}");
                        int sex = form.Sex.Value;
                        user.Sex = sex;
                        usersex.Sex = sex;

                        #region 只有軍職身分要修改會員屬性
                        var systemValue = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.IS_MILITARY_MEMBER_TYPE_LIST);
                        List<int> militaryMemberTypeList = systemValue != null
                            ? systemValue.Value.Split(',')
                                .Select(int.Parse)
                                .ToList()
                            : new List<int>();
                        if (user.MemberType.HasValue && militaryMemberTypeList.Contains(user.MemberType.Value))
                        {
                            _logger.LogInformation($"{execDesc} 會員屬性");
                            var userAttr = await _userAttributeValueRepository.Query().Where(x => x.UserId == user.Id && x.AttributeId != SimplConstants.MILITARY_RESTRICTED).ToListAsync();
                            if (userAttr != null || userAttr.Count > 0)
                            {
                                _logger.LogInformation($"{execDesc} 會員屬性-刪除MilitaryRestricted外的會員屬性，參數：{JsonConvert.SerializeObject(userAttr, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                                _userAttributeValueRepository.RemoveRange(userAttr);
                            }
                            UserAttributeValue newAttr = new UserAttributeValue
                            {
                                UserId = user.Id,
                                CreatedOn = DateTime.Now
                            };
                            if (sex == 1)
                            {
                                _logger.LogInformation($"{execDesc} 新增會員屬性為MaleRestriction");
                                newAttr.AttributeId = SimplConstants.MaleRestriction;
                                _userAttributeValueRepository.Add(newAttr);
                            }
                            else
                            {
                                _logger.LogInformation($"{execDesc} 新增會員屬性為FemaleRestriction");
                                newAttr.AttributeId = SimplConstants.FemaleRestriction;
                                _userAttributeValueRepository.Add(newAttr);
                            }
                        }
                        #endregion
                    }
                    #endregion

                    res.Code = 200;
                    res.Message = "編輯成功";
                    await _userSubDataRepository.SaveChangesAsync();
                    transactionUser.Commit();
                }
                else
                {
                    res.Code = 724;
                    res.Message = "會員資料查詢失敗-手機或個人代碼錯誤";
                }
                return res;
            }
            catch (Exception ex)
            {
                transactionUser.Rollback();
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                res.Code = 993;
                res.Message = "系統錯誤-資料庫無回應";
                return res;
            }
        }

        /// <summary>
        /// 取得商品實際價格
        /// </summary>
        /// <param name="product">商品</param>
        public decimal? GetActualPrice(Product product)
        {
            if (product == null) { return default; }

            decimal? specialPrice = product.SpecialPrice;
            if (specialPrice.HasValue && specialPrice.Value <= 0)
            {
                specialPrice = default;
            }
            decimal? salePrice = product.SalePrice;
            if (salePrice.HasValue && salePrice.Value <= 0)
            {
                salePrice = default;
            }
            return (specialPrice ?? salePrice ?? product.OriginalPrice);
        }

        /// <summary>
        /// 取得主商品選項組合
        /// </summary>
        /// <param name="product">商品</param>
        public async Task<List<ProductAttributeValue>> GetParentProductOptionCombinationListAsync(Product product)
        {
            if (product == null) { return Enumerable.Empty<ProductAttributeValue>().ToList(); }

            long productId = product.Id;
            long? parentProductId = (await _productOptionCombinationRepository.Query().Where(x => x.ProductId == productId && x.IsDisplay == true).FirstOrDefaultAsync())?.ParentProductId;
            return await _productAttributeValueRepository.Query().Include(x => x.Attribute).Where(x => x.ProductId == (parentProductId ?? productId)).ToListAsync();
        }


        /// <summary>
        /// 是否允許訂購
        /// </summary>
        /// <param name="user">會員</param>
        /// <param name="product">商品</param>
        public async Task<bool> IsOrderPermittedAsync(User user, Product product)
        {
            if (user == null || product == null) { return default; }

            var userSub = _userSubDataRepository.Query().Where(x => x.UserId == user.Id).FirstOrDefault();
            if (userSub == null) { return default; }
            long productId = product.Id;
            List<int> userAllowedSaleType = _userProductAllowedRepository.Query().Where(x => x.MemberType == userSub.MemberType).Select(x => x.AllowedSaleType).ToList();
            long? parentProductId = (await _productOptionCombinationRepository.Query().Where(x => x.ProductId == productId && x.IsDisplay == true).FirstOrDefaultAsync())?.ParentProductId;
            var parentProduct = _productRepository.Query().Where(x => x.Id == (parentProductId ?? productId)).FirstOrDefault();
            if (userAllowedSaleType.Contains(parentProduct.AllowedSaleType))
            {
                return true;
            }

            #region  現役軍人或退伍軍人才能訂購A類軍品(註解)
            //bool isMilitaryRestricted = (await GetParentProductOptionCombinationListAsync(product)).Where(x => "MilitaryRestricted" == x.Attribute.AttributeNo).Any();
            //if (isMilitaryRestricted && (!user.MemberType.HasValue || !Regex.Match(Convert.ToString(user.MemberType.Value), "^[1-2]$").Success))
            //{
            //    string categoryNo = (await _militaryProductRepository.Query().Where(x => product.SN == x.SN).FirstOrDefaultAsync())?.CategoryNo;
            //    return !string.Equals("A", categoryNo, StringComparison.OrdinalIgnoreCase);
            //}
            #endregion

            return false;
        }

        /// <summary>
        /// 是否允許公費點數折抵
        /// </summary>
        /// <param name="user">會員</param>
        /// <param name="product">商品</param>
        public async Task<bool> IsMilitaryPointRedeemPermittedAsync(User user, Product product, List<int> canUseMilitaryPointMemberTypeList)
        {
            if (user == null || product == null) { return default; }

            //現役軍人才能折抵
            if (!user.MemberType.HasValue || !canUseMilitaryPointMemberTypeList.Contains(user.MemberType.Value)) { return default; }

            List<ProductAttributeValue> entityProdAttrList = await GetParentProductOptionCombinationListAsync(product);
            bool isMilitaryRestricted = entityProdAttrList.Where(x => "MilitaryRestricted" == x.Attribute.AttributeNo).Any();

            //軍品才能折抵
            if (!isMilitaryRestricted) { return default; }

            bool isMaleRestricted = entityProdAttrList.Where(x => "MaleRestricted" == x.Attribute.AttributeNo).Any();
            bool isFemaleRestricted = entityProdAttrList.Where(x => "FemaleRestricted" == x.Attribute.AttributeNo).Any();

            List<long> userAttributeIdList = await _userAttributeValueRepository.Query().Where(x => x.UserId == user.Id).Select(x => x.AttributeId).ToListAsync();
            List<ProductAttribute> entityUserAttrList = await _productAttributeRepository.Query().Where(x => userAttributeIdList.Contains(x.Id)).ToListAsync();
            bool isMaleMember = entityUserAttrList.Where(x => "MaleRestricted" == x.AttributeNo).Any();
            bool isFemaleMember = entityUserAttrList.Where(x => "FemaleRestricted" == x.AttributeNo).Any();

            //符合性別才能折抵
            if ((isMaleMember && !isMaleRestricted && isFemaleRestricted) || (isFemaleMember && !isFemaleRestricted && isMaleRestricted)) { return default; }

            return true;
        }

        /// <summary>
        /// 取得主商品每年公費點數購買最大數量與本次公費點數購買數量、商品當年度公費點數已購買數量與本次公費點數購買數量、商品當年度公費點數購買紀錄
        /// </summary>
        /// <param name="orderTime">訂購時間</param>
        /// <param name="userId">會員代碼</param>
        /// <param name="productId">商品代碼</param>
        /// <param name="productSn">商品編號</param>
        /// <param name="productIdDict">商品公費點數購買字典</param>
        /// <param name="productSnDict">主商品公費點數購買字典</param>
        /// <param name="opqInsertList">商品當年度公費點數購買新增列表</param>
        /// <param name="opqUpdateList">商品當年度公費點數購買更新列表</param>
        public void GetProductMilitaryPointPurchaseQuantity(DateTime orderTime, long userId, long productId, string productSn, ref Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict, ref Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict, ref List<OrderPurchaseQuantity> opqInsertList, ref List<OrderPurchaseQuantity> opqUpdateList)
        {
            productIdDict ??= new();
            productSnDict ??= new();
            opqInsertList ??= new();
            opqUpdateList ??= new();

            List<long> entityProductIdList = new();
            if (productSn != null)
            {
                //主商品每年公費點數購買最大數量與本次公費點數購買數量
                entityProductIdList = _productRepository.Query().Where(x => productSn == x.SN).Select(x => x.Id).ToList();
                if (entityProductIdList.Any() && !productSnDict.ContainsKey(productSn))
                {
                    int? yearlyQuantity = _militaryProductRepository.Query().Where(x => productSn == x.SN).FirstOrDefault()?.MilitaryPointsYealyQuantity;
                    productSnDict.Add(productSn, (YearlyQuantity: yearlyQuantity, PurchaseQuantity: default));
                }
            }
            if (!entityProductIdList.Any())
            {
                entityProductIdList.Add(productId);
            }
            if (!productIdDict.ContainsKey(productId))
            {
                //商品當年度公費點數已購買數量與本次公費點數購買數量
                int yearlyPurchaseQuantity = _orderPurchaseQuantityRepository.Query().Where(x => x.PurchaseYear == orderTime.Year && x.UserId == userId && entityProductIdList.Contains(x.ProductId)).Sum(x => x.Quantity);
                productIdDict.Add(productId, (YearlyPurchaseQuantity: yearlyPurchaseQuantity, PurchaseQuantity: default));
                //商品當年度公費點數購買紀錄
                OrderPurchaseQuantity entityOpq = _orderPurchaseQuantityRepository.Query().Where(x => x.PurchaseYear == orderTime.Year && x.UserId == userId && x.ProductId == productId).FirstOrDefault();
                if (entityOpq == null)
                {
                    opqInsertList.Add(new OrderPurchaseQuantity
                    {
                        PurchaseYear = orderTime.Year,
                        UserId = userId,
                        ProductId = productId,
                        Quantity = 0
                    });
                }
                else
                {
                    opqUpdateList.Add(entityOpq);
                }
            }
        }

        /// <summary>
        /// 取得主商品每年公費點數購買最大數量與本次公費點數購買數量、商品當年度公費點數已購買數量與本次公費點數購買數量、商品當年度公費點數購買紀錄
        /// </summary>
        /// <param name="productId">商品代碼</param>
        /// <param name="productSn">商品編號</param>
        /// <param name="productPrice">商品價格</param>
        /// <param name="isUsedMilitaryPoint">是否使用公費點數</param>
        /// <param name="militaryPoints">公費點數</param>
        /// <param name="payment">支付金額</param>
        /// <param name="availableMilitaryPoints">可用公費點數</param>
        /// <param name="productIdDict">商品公費點數購買字典</param>
        /// <param name="productSnDict">主商品公費點數購買字典</param>
        public void UpdateProductMilitaryPointPurchaseQuantity(long productId, string productSn, decimal productPrice, ref bool isUsedMilitaryPoint, ref decimal militaryPoints, ref decimal payment, ref int availableMilitaryPoints, ref Dictionary<long, (int YearlyPurchaseQuantity, int PurchaseQuantity)> productIdDict, ref Dictionary<string, (int? YearlyQuantity, int PurchaseQuantity)> productSnDict)
        {
            productIdDict ??= new();
            productSnDict ??= new();

            int? yearlyQuantity = default;
            int purchaseQtx = default;
            if (productSn != null && productSnDict.ContainsKey(productSn))
            {
                (int? YearlyQuantity, int PurchaseQuantity) = productSnDict[productSn];
                yearlyQuantity = YearlyQuantity;
                purchaseQtx = PurchaseQuantity;
            }
            bool isLimited = default;
            if (yearlyQuantity.HasValue)
            {
                int yearlyPurchaseQuantity = (!productIdDict.ContainsKey(productId) ? default : productIdDict[productId].YearlyPurchaseQuantity);
                isLimited = ((purchaseQtx + yearlyPurchaseQuantity) >= yearlyQuantity.Value);
            }
            if (!isLimited && availableMilitaryPoints > 0)
            {
                //標記為使用公費提領
                if (!isUsedMilitaryPoint)
                {
                    isUsedMilitaryPoint = true;
                }
                //公費點數是否全部折抵
                bool isRedeemAll = (availableMilitaryPoints < productPrice);
                militaryPoints = (isRedeemAll ? availableMilitaryPoints : productPrice);
                payment = (isRedeemAll ? (productPrice - availableMilitaryPoints) : default);
                availableMilitaryPoints = (isRedeemAll ? default : (availableMilitaryPoints - (int)productPrice));
                //紀錄本次公費提領數量
                if (productSn != null && productSnDict.ContainsKey(productSn))
                {
                    (int? YearlyQuantity, int PurchaseQuantity) = productSnDict[productSn];
                    productSnDict[productSn] = (YearlyQuantity, PurchaseQuantity: (PurchaseQuantity + 1));
                }
                if (productIdDict.ContainsKey(productId))
                {
                    (int YearlyPurchaseQuantity, int PurchaseQuantity) = productIdDict[productId];
                    productIdDict[productId] = (YearlyPurchaseQuantity, PurchaseQuantity: (PurchaseQuantity + 1));
                }
            }
        }

        /// <summary>
        /// 商品紅利點數計算
        /// </summary>
        /// <param name="productId">商品代碼</param>
        /// <param name="productPrice">商品價格</param>
        /// <param name="bonusSalePrice">商品可折扣的紅利點數</param>
        /// <param name="bonusDiscountAmount">紅利點數折抵金額</param>
        /// <param name="isUsedBonusStatus">是否使用紅利點數</param>
        /// <param name="bonus">紅利點數</param>
        /// <param name="payment">自費金額</param>
        /// <param name="availableBonus">可用紅利點數</param>
        public void UpdateProductBonus(long productId, decimal productPrice, decimal bonusSalePrice, int bonusDiscountAmount, ref bool isUsedBonusStatus, ref decimal bonus, ref decimal payment, ref int availableBonus, ref decimal tempTotal)
        {
            if (availableBonus > 0)
            {
                //標記為使用紅利點數
                if (!isUsedBonusStatus)
                {
                    isUsedBonusStatus = true;
                }

                // 判斷商品是否有自付金額，若有自付金額，計算商品自付金額扣除紅利點數
                if (payment > 0)
                {
                    //紅利點數是否全部折抵
                    bool isRedeemAll = (availableBonus * bonusDiscountAmount < bonusSalePrice); // T:部分折抵 F:全部折抵
                    bonus = (isRedeemAll ? availableBonus : bonusSalePrice / bonusDiscountAmount);
                    payment = (isRedeemAll ? (productPrice - availableBonus * bonusDiscountAmount) : (productPrice - bonusSalePrice));
                    availableBonus = availableBonus - (int)bonus;
                    tempTotal -= bonus * bonusDiscountAmount;
                }
            }
        }

        /// <summary>
        /// 商品購物金計算
        /// </summary>
        /// <param name="productPrice">商品價格</param>
        /// <param name="remainPrice">商品金額扣除紅利點數後的金額</param>
        /// <param name="voucher">購物金</param>
        /// <param name="payment">自費金額</param>
        /// <param name="availableVoucher">可用購物金</param>
        /// <param name="tempTotal">計算用總商品金額</param>
        public void UpdateProductVoucher(decimal productPrice, decimal remainPrice, ref decimal voucher, ref decimal payment, ref int availableVoucher, ref decimal tempTotal)
        {
            if (availableVoucher > 0 && payment > 0)
            {
                //可用購物金 > 商品剩餘金額 且 總訂單剩餘金額-商品剩餘金額 >= 5
                if (availableVoucher > remainPrice && (tempTotal - remainPrice) >= SimplConstants.VOUCHER_LOWEST_PAYMENT)
                {
                    //全部用購物金折抵
                    voucher = remainPrice;
                    payment = 0;
                    availableVoucher -= (int)voucher; 
                }
                else if (availableVoucher <= remainPrice && (remainPrice - availableVoucher) >= SimplConstants.VOUCHER_LOWEST_PAYMENT)
                {
                    voucher = availableVoucher;
                    payment = remainPrice - voucher;
                    availableVoucher = 0;
                }
                else
                {
                    voucher = remainPrice - SimplConstants.VOUCHER_LOWEST_PAYMENT;
                    payment = SimplConstants.VOUCHER_LOWEST_PAYMENT;
                    availableVoucher -= (int)voucher;
                }
                tempTotal -= remainPrice;
            }
        }

        /// <summary>
        /// 收到的商品是否與訂單一致
        /// </summary>
        /// <param name="orderNo">訂單號碼</param>
        /// <param name="receivedProductBarCodeDict">收到的商品條碼字典</param>
        public bool IsReceivedProductConsistentWithOrder(string orderNo, Dictionary<string, int> receivedProductBarCodeDict)
        {
            Dictionary<string, int> productBarCodeDict = _orderProductDetailRepository.Query()
                .Join(_orderRepository.Query(), d => d.OrderId, o => o.Id, (d, o) => new { d, o })
                .Where(x => x.o.OrderNo == orderNo)
                .AsEnumerable()
                .Select(x => x.d)
                .GroupBy(x => x.ProductBarCode)
                .ToDictionary(x => x.Key, x => x.Sum(o => o.SaleQuantity));
            _logger.LogInformation($"ProductBarCodeDict:{JsonConvert.SerializeObject(productBarCodeDict)},ReceivedProductBarCodeDict:{JsonConvert.SerializeObject(receivedProductBarCodeDict)}");
            return !productBarCodeDict.Where(x => !receivedProductBarCodeDict.ContainsKey(x.Key) || receivedProductBarCodeDict[x.Key] != x.Value).Any();
        }

        /// <summary>
        /// 更新銷貨訂單的訂單狀態由192至190，並查漏補缺相關物流紀錄
        /// </summary>
        /// <param name="orderNo">訂單號碼</param>
        /// <param name="logisticsTime">物流異動時間</param>
        /// <param name="logisticsTrackingNumber">物流追蹤單據號碼</param>
        /// <param name="partDeliveryReason">部分出貨原因</param>
        public async Task<bool> UpdateSaleOrderOrderStatus192To190(string orderNo, DateTime logisticsTime, string logisticsTrackingNumber, string partDeliveryReason)
        {
            Order entity = _orderRepository.Query().Where(x => x.OrderNo == orderNo).FirstOrDefault();
            if (entity == null || entity.OrderStatus != (int)OrderStatusSale.NoPickUpCanceled)
            {
                _logger.LogWarning("沒有訂單資料或訂單狀態非192");
                return default;
            }

            using IDbContextTransaction transaction = _orderRepository.BeginTransaction();
            try
            {
                List<OrderLogisticsDetail> insertOrderLogisticsList = new();
                Dictionary<int, int> orderLogisticsDict = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == entity.Id).AsEnumerable().GroupBy(x => x.LogisticsStatusCode).ToDictionary(x => x.Key, x => x.Count());
                foreach (int o in new List<int>() { (int)OrderStatusSale.Shipped, (int)OrderStatusSale.Arrived, (int)OrderStatusSale.Complete })
                {
                    //運送方式為宅配時不用補物流資料130
                    if (entity.ShippingMethod == 2 && o == (int)OrderStatusSale.Arrived) { continue; }

                    //已有物流資料不用補
                    if (orderLogisticsDict.ContainsKey(o)) { continue; }

                    insertOrderLogisticsList.Add(new OrderLogisticsDetail
                    {
                        OrderId = entity.Id,
                        LogisticsStatusCode = o,
                        LogisticsTime = logisticsTime,
                        LogisticsTrackingNumber = logisticsTrackingNumber,
                        PartDeliveryReason = partDeliveryReason
                    });
                }
                //新增物流紀錄
                if (insertOrderLogisticsList.Any())
                {
                    _orderLogisticsDetailRepository.AddRange(insertOrderLogisticsList);
                    await _orderLogisticsDetailRepository.SaveChangesAsync();
                }
                //更新訂單狀態
                entity.OrderStatus = (int)OrderStatusSale.Complete;
                //更新訂單明細狀態
                _orderProductDetailRepository.Query().Where(x => x.OrderId == entity.Id).ToList().ForEach(x =>
                {
                    x.LogisticsStatusCode = entity.OrderStatus;
                });
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "更新銷貨訂單的訂單狀態由192至190，並查漏補缺相關物流紀錄發生錯誤");
                return default;
            }
        }

        /// <summary>
        /// 備份商品資料(商品主檔，商品屬性，商品檔案(圖檔))
        /// </summary>
        /// <param name="product"></param>
        /// <param name="updateType"></param>
        /// <param name="updateBy"></param>
        public async Task BackupProduct(Product product, string updateType, string updateBy)
        {
            _logger.LogInformation("備份商品資料開始");
            DateTimeOffset NOW = DateTimeOffset.Now;

            //商品主檔備份
            _logger.LogInformation("備份商品主檔");
            ProductRecord productRecord = new ProductRecord()
            {
                Name = product.Name,
                Slug = product.Slug,
                MetaTitle = product.MetaTitle,
                MetaKeywords = product.MetaKeywords,
                MetaDescription = product.MetaDescription,
                IsPublished = product.IsPublished,
                PublishedOn = product.PublishedOn,
                IsDeleted = product.IsDeleted,
                CreatedById = product.CreatedById,
                CreatedOn = product.CreatedOn,
                LatestUpdatedOn = product.LatestUpdatedOn,
                LatestUpdatedById = product.LatestUpdatedById,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                Specification = product.Specification,
                Price = product.Price,
                OldPrice = product.OldPrice,
                SalePrice = product.SalePrice,
                OriginalPrice = product.OriginalPrice,
                SpecialPrice = product.SpecialPrice,
                SpecialPriceStart = product.SpecialPriceStart,
                SpecialPriceEnd = product.SpecialPriceEnd,
                HasOptions = product.HasOptions,
                IsVisibleIndividually = product.IsVisibleIndividually,
                IsFeatured = product.IsFeatured,
                IsCallForPricing = product.IsCallForPricing,
                IsAllowToOrder = product.IsAllowToOrder,
                StockTrackingIsEnabled = product.StockTrackingIsEnabled,
                StockQuantity = product.StockQuantity,
                Sku = product.Sku,
                Gtin = product.Gtin,
                NormalizedName = product.NormalizedName,
                DisplayOrder = product.DisplayOrder,
                VendorId = product.VendorId,
                ReviewsCount = product.ReviewsCount,
                RatingAverage = product.RatingAverage,
                BrandId = product.BrandId,
                TaxClassId = product.TaxClassId,
                BarCode = product.BarCode,
                ReturnNote = product.ReturnNote,
                DeliveryNote = product.DeliveryNote,
                SpecImageName = product.SpecImageName,
                IsRankProduct = product.IsRankProduct,
                YearlyMilitaryPointsPermissionQuantity = product.YearlyMilitaryPointsPermissionQuantity,
                IsAllowReturn = product.IsAllowReturn,
                IsPreOrder = product.IsPreOrder,
                IsMeasurements = product.IsMeasurements,
                IsMilitaryTagsPrint = product.IsMilitaryTagsPrint,
                IsIndividualPurchase = product.IsIndividualPurchase,
                IsAutoRemove = product.IsAutoRemove,
                IsMaleRestriction = product.IsMaleRestriction,
                IsFemaleRestriction = product.IsFemaleRestriction,
                IsRankRestriction = product.IsRankRestriction,
                MilitaryPointsYealyQuantity = product.MilitaryPointsYealyQuantity,
                ShoppingNote = product.ShoppingNote,
                MainMenuId = product.MainMenuId,
                PreOrderShippingDate = product.PreOrderShippingDate,
                MeasrueType = product.MeasrueType,
                DescriptionSeo = product.DescriptionSeo,
                SpecificationSeo = product.SpecificationSeo,
                SN = product.SN,
                ERPCode = product.ERPCode,
                SpecificationCount = product.SpecificationCount,
                AllowedSaleType = product.AllowedSaleType,
                UpdateType = updateType,
                UpdateBy = updateBy,
                UpdateTime = NOW
            };
            _productRecordRepository.Add(productRecord);

            //商品屬性備份
            _logger.LogInformation("備份商品屬性");
            var productAttributeValueList = await _productAttributeValueRepository
                .Query()
                .Where(x => x.ProductId == product.Id)
                .ToListAsync();
            List<ProductAttributeValueRecord> productAttributeValueRecords = new List<ProductAttributeValueRecord>();
            foreach (var value in productAttributeValueList)
            {
                ProductAttributeValueRecord productAttributeValueRecord = new ProductAttributeValueRecord()
                {
                    AttributeId = value.AttributeId,
                    ProductId = value.ProductId,
                    BarCode = product.BarCode,
                    Value = value.Value,
                    UpdateType = updateType,
                    UpdateBy = updateBy,
                    UpdateTime = NOW
                };
                productAttributeValueRecords.Add(productAttributeValueRecord);
            }
            _productAttributeValueRecordRepository.AddRange(productAttributeValueRecords);

            //商品檔案(圖檔)備份
            _logger.LogInformation("備份商品檔案(圖檔)");
            var productFileList = await _productFileRepository
                .Query()
                .Where(x => x.ProductId == product.Id)
                .ToListAsync();
            List<ProductFileRecord> productFileRecords = new List<ProductFileRecord>();
            foreach (var file in productFileList)
            {
                ProductFileRecord productFileRecord = new ProductFileRecord()
                {
                    ProductId = file.ProductId,
                    BarCode = product.BarCode,
                    FileDisplayPlace = file.FileDisplayPlace,
                    FileName = file.FileName,
                    Sort = file.Sort,
                    UpdateType = updateType,
                    UpdateBy = updateBy,
                    UpdateTime = NOW
                };
                productFileRecords.Add(productFileRecord);
            }
            _productFileRecordRepository.AddRange(productFileRecords);
            await _productFileRecordRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 取消[EC平台退/換貨單]
        /// </summary>
        /// <param name="orderNo">訂單號碼</param>
        /// <param name="cancelReason">訂單取消原因</param>
        public async Task<ReturnResult> CancelEcReturnExchangeOrderAsync(string orderNo, string cancelReason)
        {
            string execDesc = "取消[EC平台退/換貨單]";
            string msg = string.Empty;

            Order entityRtnExch = _orderRepository.Query().Where(x => x.OrderNo == orderNo).FirstOrDefault();
            if (entityRtnExch == null)
            {
                msg = $"[{orderNo}]不存在";
                _logger.LogWarning($"{execDesc}失敗，{msg}");
                return new ReturnResult() { Code = 705, Message = $"取消失敗，{msg}" };
            }

            int transactionType = entityRtnExch.TransactionType;
            if (!new List<int>() { (int)OrderTransactionType.Return, (int)OrderTransactionType.Exchange }.Contains(transactionType))
            {
                msg = $"[{orderNo}]存在但訂單交易類別非退貨/換貨";
                _logger.LogWarning($"{execDesc}失敗，{msg}");
                return new ReturnResult() { Code = 732, Message = $"取消失敗，{msg}" };
            }

            //取得銷貨單
            Order entitySale = _orderRepository.Query()
                .Join(_orderRepository.Query(), re => re.OriginalEcOrderNo, s => s.OrderNo, (re, s) => new { re, s })
                .Where(x => x.re.OrderNo == orderNo)
                .Select(x => x.s)
                .FirstOrDefault();
            if (entitySale.OrderSource == 2)
            {
                msg = $"[{orderNo}]存在但退/換貨單對應之原訂單(OriginalEcOrderNo)，來源(OrderSource)為POS";
                _logger.LogWarning($"{execDesc}失敗，{msg}");
                return new ReturnResult() { Code = 733, Message = $"取消失敗，{msg}" };
            }

            bool isReturnOrder = (transactionType == (int)OrderTransactionType.Return);
            int orderStatus = entityRtnExch.OrderStatus;
            //退貨取消(2,200)、換貨取消(3,300)
            if ((isReturnOrder && orderStatus == (int)OrderStatusReturn.Canceled) || (!isReturnOrder && orderStatus == (int)OrderStatusExchange.Canceled))
            {
                msg = $"[{orderNo}]存在但退/換貨單狀態已取消";
                _logger.LogWarning($"{execDesc}失敗，{msg}");
                return new ReturnResult() { Code = 734, Message = $"取消失敗，{msg}" };
            }

            //退貨完成(2,290)、換貨完成(3,396)
            if ((isReturnOrder && orderStatus == (int)OrderStatusReturn.Complete) || (!isReturnOrder && orderStatus == (int)OrderStatusExchange.ReturnedWarehouse))
            {
                msg = $"[{orderNo}]存在但退/換貨單狀態已完成";
                _logger.LogWarning($"{execDesc}失敗，{msg}");
                return new ReturnResult() { Code = 735, Message = $"取消失敗，{msg}" };
            }

            using IDbContextTransaction transaction = _orderRepository.BeginTransaction();
            try
            {
                long orderId = entityRtnExch.Id;
                int newOrderStatus = (isReturnOrder ? (int)OrderStatusReturn.Canceled : (int)OrderStatusExchange.Canceled);
                bool noPickUpCancel = entitySale.OrderStatus == (int)OrderStatusSale.NoPickUpCanceled ? true : false;
                DateTime modifyTime = DateTime.Now;
                //更新退/換貨單
                entityRtnExch.CancelTime = modifyTime;
                entityRtnExch.OrderStatus = newOrderStatus;
                entityRtnExch.CancelReason = cancelReason;
                //更新退/換貨單明細
                _orderProductDetailRepository.Query().Where(x => x.OrderId == orderId).ToList().ForEach(x =>
                {
                    x.LogisticsStatusCode = newOrderStatus;
                });
                // 刪除銷貨單物流
                var old = _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == entitySale.Id).ToList();
                if (noPickUpCancel)
                {
                    var old192 = old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.NoPickUpCanceled).ToList();

                    _orderLogisticsDetailRepository.RemoveRange(old192);
                    _orderLogisticsDetailRepository.SaveChanges();
                }
                //更新銷貨單明細
                _orderProductDetailRepository.Query()
                    .Join(_orderProductDetailRepository.Query(), re => re.OriginalOPDId, s => s.Id, (re, s) => new { re, s })
                    .Where(x => x.re.OrderId == orderId)
                    .ToList()
                    .ForEach(x =>
                    {
                        if(!_checkEcOrderReturnService.CheckReturnAndExchangeOrderDetail(entitySale.OrderNo,x.re.OriginalOPDId.Value, x.re.ProductId, entityRtnExch.OrderNo))
                        {
                            x.s.IsReturn = default;
                            if (!isReturnOrder)
                            {
                                x.s.IsExchange = false;
                            }
                            x.s.LogisticsStatusCode = x.s.LastLogisticsStatusCode.HasValue ? x.s.LastLogisticsStatusCode.Value : (x.s.PickupTime.HasValue ? (int)OrderStatusSale.Complete : (x.s.StoreArrivalTime.HasValue ? (int)OrderStatusSale.Arrived : (x.s.ShippingTime.HasValue ? (int)OrderStatusSale.Shipped : (int)OrderStatusSale.Picking)));
                        }
                    });
                #region 重算銷售訂單狀態 
                var oriOpd = _orderProductDetailRepository.Query().Where(x => x.OrderId == entitySale.Id).ToList();

                var orderStatusSale = Enum.GetValues(typeof(OrderStatusSale)).Cast<int>().ToList();
                int[] unavailableStatus = new int[] { (int)OrderStatusSale.Canceled, (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentFailed, (int)OrderStatusSale.NoPickUpCanceled };
                var selectOrderStatus = oriOpd.Where(x => !unavailableStatus.Contains(x.LogisticsStatusCode) && !x.IsReturn).Select(x => x.LogisticsStatusCode);
                int minOrderStatus = selectOrderStatus.Any() ? selectOrderStatus.Min() : 0;
                if (minOrderStatus != 0 && orderStatusSale.Contains(minOrderStatus))
                {
                    entitySale.OrderStatus = minOrderStatus == (int)OrderStatusSale.PaymentReceived ? (entitySale.IsPicked.HasValue ? (entitySale.IsPicked.Value ? (int)OrderStatusSale.Picking : minOrderStatus) : minOrderStatus) : minOrderStatus;
                }
                #endregion
                if (entitySale.IsPicked.HasValue && entitySale.IsPicked.Value)
                {
                    await UpdateLogistics(oriOpd, old);
                }

                //新增物流明細
                _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                {
                    OrderId = orderId,
                    LogisticsStatusCode = newOrderStatus,
                    LogisticsTime = modifyTime
                });
                await _orderRepository.SaveChangesAsync();
                transaction.Commit();
                _logger.LogInformation($"{execDesc}成功，[{orderNo}]，OrderStatus[{orderStatus}->{newOrderStatus}]");
                return new ReturnResult() { Code = 200, Message = $"[{orderNo}]退/換貨取消成功" };
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, $"{execDesc}發生錯誤，[{orderNo}]");
                return new ReturnResult() { Code = 993, Message = "系統錯誤-資料庫無回應" };
            }
        }

        /// <summary>
        /// API-52
        /// 紅利點數類別 新增/編輯
        /// </summary>
        /// <param name="form">表單</param>
        public async Task<ReturnResult> InsertOrUpdateBonus(InsertOrUpdateBonusViewModel form, string updateBy)
        {
            string execDesc = "紅利點數類別 新增/編輯";
            DateTime now = DateTime.Now;
            List<ProductBonus> insertList = new List<ProductBonus>();
            using IDbContextTransaction transaction = _orderRepository.BeginTransaction();
            try
            {
                foreach (var bonus in form.BonusTypeList)
                {
                    ProductBonus pb = await _productBonusRepository.Query().Where(x => x.BonusType == bonus.BonusType).FirstOrDefaultAsync();

                    if (pb == null)
                    {
                        //新增 紅利點數類別
                        ProductBonus newBonus = new ProductBonus()
                        {
                            BonusType = bonus.BonusType,
                            Name = bonus.Name,
                            DiscountPercentage = bonus.DiscountPercentage,
                            CreatedBy = updateBy,
                            CreatedOn = now,
                            LatestUpdatedBy = updateBy,
                            LatestUpdatedOn = now
                        };
                        insertList.Add(newBonus);
                    }
                    else
                    {
                        //修改 紅利點數類別
                        pb.Name = bonus.Name;
                        pb.DiscountPercentage = bonus.DiscountPercentage;
                        pb.LatestUpdatedBy = updateBy;
                        pb.LatestUpdatedOn = now;
                    }
                }
                _productBonusRepository.AddRange(insertList);
                await _productBonusRepository.SaveChangesAsync();
                transaction.Commit();

                _logger.LogInformation($"{execDesc}，新增成功");
                return new ReturnResult() { Code = 200, Message = "新增成功" };
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return new ReturnResult() { Code = 993, Message = "系統錯誤-資料庫無回應" };
            }
        }
        public async Task UpdateLogistics(List<OrderProductDetail> oriOpd, List<OrderLogisticsDetail> old)
        {
            var opd115 = oriOpd.Where(x => !x.IsReturn).All(x => x.PickingTime.HasValue);
            if (!opd115)
            {
                var old115 = old.Any(x => x.LogisticsStatusCode == (int)OrderStatusSale.Picking);
                if (old115)
                {
                    old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Picking).ToList().ForEach(x =>
                    {
                        x.LogisticsStatusCode = (int)OrderStatusSale.PickingPart;
                    });
                }
            }
            var opd120 = oriOpd.Where(x => !x.IsReturn).All(x => x.ShippingTime.HasValue);
            if (!opd120)
            {
                var old120 = old.Any(x => x.LogisticsStatusCode == (int)OrderStatusSale.Shipped);
                if (old120)
                {
                    old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Shipped).ToList().ForEach(x =>
                    {
                        x.LogisticsStatusCode = (int)OrderStatusSale.ShippedPart;
                    });
                }
            }
            var opd130 = oriOpd.Where(x => !x.IsReturn).All(x => x.StoreArrivalTime.HasValue);
            if (!opd130)
            {
                var old130 = old.Any(x => x.LogisticsStatusCode == (int)OrderStatusSale.Arrived);
                if (old130)
                {
                    old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Arrived).ToList().ForEach(x =>
                    {
                        x.LogisticsStatusCode = (int)OrderStatusSale.ArrivedPart;
                    });
                }
            }
            var opd190 = oriOpd.Where(x => !x.IsReturn).All(x => x.PickupTime.HasValue);
            if (!opd190)
            {
                var old190 = old.Any(x => x.LogisticsStatusCode == (int)OrderStatusSale.Complete);
                if (old190)
                {
                    old.Where(x => x.LogisticsStatusCode == (int)OrderStatusSale.Complete).ToList().ForEach(x =>
                    {
                        x.LogisticsStatusCode = (int)OrderStatusSale.CompletePart;
                    });
                }
            }
            await _orderLogisticsDetailRepository.SaveChangesAsync();
        }

        public async Task<int> UserCountNonPickUpOrder(User user)
        {
            string execDesc = "計算已達門市未取貨訂單";
            int orderCount = 0;
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                if (user == null) { return orderCount; };
                // 找所有110/115/120/130的EC銷售訂單,且為門市取貨,只要商品明細有一筆130且isReturn為false
                int[] checkOrderstatus = new int[] { (int)OrderStatusSale.PaymentReceived, (int)OrderStatusSale.Picking, (int)OrderStatusSale.Shipped, (int)OrderStatusSale.Arrived };
                List<Order> userOrder = await _orderRepository.Query().Where(x => x.CustomerId == user.Id && checkOrderstatus.Contains(x.OrderStatus) && x.ShippingMethod == (int)OrderShippingMethod.Store && x.TransactionType == (int)OrderTransactionType.Sale).ToListAsync();
                if (userOrder.Count > 0)
                {
                    foreach (var order in userOrder)
                    {
                        bool productArrived = false;
                        _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id && !x.IsReturn).ToList().ForEach(x =>
                        {
                            if (x.LogisticsStatusCode == (int)OrderStatusSale.Arrived)
                            {
                                productArrived = true;
                            }
                        });

                        if (productArrived)
                        {
                            orderCount++;
                        }
                    }
                }
                _logger.LogInformation($"{execDesc}結束,未取貨門市訂單:{orderCount},useeId:{user.Id}");
                return orderCount;
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, $"{execDesc}，發生錯誤");
                return 0;
            }
        }

        /// <summary>
        /// API-53
        /// EC銷售訂單修改送貨資料
        /// </summary>
        /// <param name="form">表單</param>
        public async Task<ReturnResult> UpdareEcOrderNoShippingData(UpdateECSaleOrderShippingData form)
        {
            string execDesc = "EC銷售訂單修改送貨資料";
            DateTime now = DateTime.Now;
            using IDbContextTransaction transaction = _orderRepository.BeginTransaction();
            try
            {
                var order = _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefault();
                if (order == null) { return new ReturnResult() { Code = 705, Message = "查無[EC平台銷售訂單]編號資料" }; }

                // 備份訂單紀錄
                CloneOrder(order, 2);

                //修改訂單
                order.LatestUpdatedOn = now;
                if (order.ShippingMethod == (int)OrderShippingMethod.Store)
                {
                    order.StoreNo = form.StoreNo;
                }
                else if (order.ShippingMethod == (int)OrderShippingMethod.Delivery)
                {
                    order.ReceiverName = form.ReceiverName;
                    order.ReceiverMobile = form.ReceiverMobile;
                    order.ReceiverAddress = form.ReceiverAddress;
                }
                await _orderRepository.SaveChangesAsync();

                transaction.Commit();
                return new ReturnResult() { Code = 200, Message = "更新成功" };
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return new ReturnResult() { Code = 993, Message = "系統錯誤-資料庫無回應" };
            }
        }


        /// <summary>
        /// 訂單異動備份
        /// </summary>
        /// <param name="order"></param>
        /// <param name="UpdateType"></param>
        /// <returns></returns>
        public void CloneOrder(Order order, int UpdateType)
        {
            string execDesc = "訂單異動備份";
            _logger.LogInformation($"{execDesc} Start，參數:{JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            OrderRecord orderRecord = new OrderRecord
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                LatestUpdatedOn = order.LatestUpdatedOn,
                LatestUpdatedById = order.LatestUpdatedById,
                CreatedOn = order.CreatedOn,
                CreatedById = order.CreatedById,
                VendorId = order.VendorId,
                CouponCode = order.CouponCode,
                CouponRuleName = order.CouponRuleName,
                DiscountAmount = order.DiscountAmount,
                SubTotal = order.SubTotal,
                SubTotalWithDiscount = order.SubTotalWithDiscount,
                ShippingAddressId = order.ShippingAddressId,
                BillingAddressId = order.BillingAddressId,
                OrderStatusOld = order.OrderStatusOld,
                OrderNote = order.OrderNote,
                ParentId = order.ParentId,
                IsMasterOrder = order.IsMasterOrder,
                ShippingMethod = order.ShippingMethod,
                ShippingFeeAmount = order.ShippingFeeAmount,
                TaxAmount = order.TaxAmount,
                OrderTotal = order.OrderTotal,
                PaymentMethod = order.PaymentMethod,
                PaymentFeeAmount = order.PaymentFeeAmount,
                TransactionType = order.TransactionType,
                OrderNo = order.OrderNo,
                OrderType = order.OrderType,
                TotalPayment = order.TotalPayment,
                TotalMilitaryPoints = order.TotalMilitaryPoints,
                TotalProductAmount = order.TotalProductAmount,
                ShippingFeeOriginalPrice = order.ShippingFeeOriginalPrice,
                ShippingFeeDiscountPrice = order.ShippingFeeDiscountPrice,
                ShippingFee = order.ShippingFee,
                PaymentTime = order.PaymentTime,
                CreditCardInstallmentTerm = order.CreditCardInstallmentTerm,
                CreditCardFirst6Digits = order.CreditCardFirst6Digits,
                CreditCardLast4Digits = order.CreditCardLast4Digits,
                CreditCardInstitution = order.CreditCardInstitution,
                InvoiceNo = order.InvoiceNo,
                InvoiceAmount = order.InvoiceAmount,
                InvoiceType = order.InvoiceType,
                InvoiceTime = order.InvoiceTime,
                InvoiceUniformNumbers = order.InvoiceUniformNumbers,
                InvoiceTitle = order.InvoiceTitle,
                InvoiceMobileCarrierNumber = order.InvoiceMobileCarrierNumber,
                InvoiceDonate = order.InvoiceDonate,
                BuyerName = order.BuyerName,
                BuyerEmail = order.BuyerEmail,
                BuyerMobile = order.BuyerMobile,
                BuyerAddress = order.BuyerAddress,
                StoreNo = order.StoreNo,
                ReceiverName = order.ReceiverName,
                ReceiverMobile = order.ReceiverMobile,
                ReceiverAddress = order.ReceiverAddress,
                ReceiverAddressIsElevator = order.ReceiverAddressIsElevator,
                OriginalEcOrderNo = order.OriginalEcOrderNo,
                IsMeasured = order.IsMeasured,
                ReservationId = order.ReservationId,
                ReservationTime = order.ReservationTime,
                MeasurementsStoreNo = order.MeasurementsStoreNo,
                MeasurementsTime = order.MeasurementsTime,
                MeasurementsData = order.MeasurementsData,
                OrderSource = order.OrderSource,
                OrderSnapshotId = order.OrderSnapshotId,
                OrderStatus = order.OrderStatus,
                QRCodeAuthorization = order.QRCodeAuthorization,
                QRCodeExpirationTime = order.QRCodeExpirationTime,
                PosStoreNo = order.PosStoreNo,
                CancelTime = order.CancelTime,
                CancelReason = order.CancelReason,
                IsCurrentSize = order.IsCurrentSize,
                PC_RSId = order.PC_RSId,
                MeasurementsDataConfirmStatus = order.MeasurementsDataConfirmStatus,
                MeasurementsDataConfirmTime = order.MeasurementsDataConfirmTime,
                OrderScore = order.OrderScore,
                OrderScoreTime = order.OrderScoreTime,
                OrderScoreReason = order.OrderScoreReason,
                BuyerLocalPhone = order.BuyerLocalPhone,
                ReceiverLocalPhone = order.ReceiverLocalPhone,
                UpperMeasurementsData = order.UpperMeasurementsData,
                LowerMeasurementsData = order.LowerMeasurementsData,
                CoatMeasurementsData = order.CoatMeasurementsData,
                OtherMeasurementsData = order.OtherMeasurementsData,
                OrderMeasrueType = order.OrderMeasrueType,
                PreOrderShippingDate = order.PreOrderShippingDate,
                InvalidTime = order.InvalidTime,
                RemainAllowanceAmt = order.RemainAllowanceAmt,
                RandomNumber = order.RandomNumber,
                InvoiceStatus = order.InvoiceStatus,
                FixMemo = order.FixMemo,
                IsPicked = order.IsPicked,
                FirstOrderNo = order.FirstOrderNo,
                ReturnMemo = order.ReturnMemo,
                RemainMilitaryPoints = order.RemainMilitaryPoints,
                AlterStatus = order.AlterStatus,
                IsReaded = order.IsReaded,
                ErpIsReturn = order.ErpIsReturn,
                IsUsedMilitaryPointsStatus = order.IsUsedMilitaryPointsStatus,
                PaymentHasBeenRequested = order.PaymentHasBeenRequested,
                TotalEbtiPayment = order.TotalEbtiPayment,
                TotalWhPayment = order.TotalWhPayment,
                UpdateType = UpdateType,
                UpdateBy = order.CustomerId,
                UpdateTime = DateTime.Now,
                RemainBonus = order.RemainBonus,
                TotalDiscountPrice = order.TotalDiscountPrice,
                TotalBonus = order.TotalBonus,
                TotalBonusDiscountPrice = order.TotalBonusDiscountPrice,
                ApplyRefundTime = order.ApplyRefundTime,
                RefundTime = order.RefundTime,
                ApplyAllowanceTime = order.ApplyAllowanceTime,
                ReturnBonusTime = order.ReturnBonusTime,
                ReturnMilitaryPointsTime = order.ReturnMilitaryPointsTime,
                LastOrderStatus = order.LastOrderStatus,
                IsAgreeInvoiceHandling = order.IsAgreeInvoiceHandling,
                ReturnNote = order.ReturnNote,
                RemainVoucher = order.RemainVoucher,
                IsUsedVoucher = order.IsUsedVoucher,
                ReturnVoucherTime = order.ReturnVoucherTime,
                TotalVoucherDiscountPrice = order.TotalVoucherDiscountPrice,
            };

            _orderRecordRepository.Add(orderRecord);
            _orderRecordRepository.SaveChanges();

            _logger.LogInformation($"{execDesc} End，參數:{JsonConvert.SerializeObject(order, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

        }


    }
}
