using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;

namespace SimplCommerce.Module.Core.Services
{
    public class SaleableService : ERPApiService, ISaleableService
    {        
        private readonly ILogger _logger;
        private readonly IRepository<PlatformInfo> _platformInfoRepo;
        private readonly IRepository<PlatformAllowedIP> _platformAllowedIPRepo;
        private readonly IRepository<PlatformAuth> _platformAuthRepo;
        private readonly IRepository<PosToken> _posTokenRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<Product> _ProductRepository;
        private readonly IRepository<ProductLink> _ProductLinkRepository;
        private readonly IRepository<ECSaleableQuantity> _eCSaleableQuantityRepository;
        private readonly IRepository<EcSaleableQuantityDailyClose> _ecSaleableQuantityDailyCloseRepository;
        private readonly IRepository<EcSaleableQuantityMovment> _ecSaleableQuantityMovmentRepository;
        private readonly IRepository<EcSaleableQuantityMovmentDetail> _ecSaleableQuantityMovmentDetailRepository;
        private readonly IRepository<PCSaleableQuantity> _PCSaleableQuantityRepository;
        private readonly IRepository<PCSaleableQuantityRecord> _PCSaleableQuantityRecordRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _PhysicalChannelRepository;


        public SaleableService(ILoggerFactory loggerFactory, IConfiguration config
            , IRepository<PlatformInfo> platformInfoRepo
            , IRepository<PlatformAllowedIP> platformAllowedIPRepo
            , IRepository<PlatformAuth> platformAuthRepo
            , IRepository<PosToken> posTokenRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<Product> productRepository
            , IRepository<ProductLink> productLinkRepository
            , IRepository<ECSaleableQuantity> eCSaleableQuantityRepository
            , IRepository<EcSaleableQuantityDailyClose> ecSaleableQuantityDailyCloseRepository
            , IRepository<EcSaleableQuantityMovment> ecSaleableQuantityMovmentRepository
            , IRepository<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailRepository
            , IRepository<PCSaleableQuantity> PCSaleableQuantityRepository
            , IRepository<PCSaleableQuantityRecord> PCSaleableQuantityRecordRepository
            , IRepository<PhysicalChannel.Models.PhysicalChannel> PhysicalChannelRepository
            , IRepository<SystemValue> systemValueRepository) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _platformInfoRepo = platformInfoRepo;
            _platformAllowedIPRepo = platformAllowedIPRepo;
            _platformAuthRepo = platformAuthRepo;
            _posTokenRepository = posTokenRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _ProductRepository = productRepository;
            _ProductLinkRepository = productLinkRepository;
            _eCSaleableQuantityRepository = eCSaleableQuantityRepository;
            _ecSaleableQuantityDailyCloseRepository = ecSaleableQuantityDailyCloseRepository;
            _ecSaleableQuantityMovmentRepository = ecSaleableQuantityMovmentRepository;
            _ecSaleableQuantityMovmentDetailRepository = ecSaleableQuantityMovmentDetailRepository;
            _PCSaleableQuantityRepository = PCSaleableQuantityRepository;
            _PCSaleableQuantityRecordRepository = PCSaleableQuantityRecordRepository;
            _PhysicalChannelRepository = PhysicalChannelRepository;

            _systemValueRepository = systemValueRepository;
        }


        #region API-10
        /// <summary>
        /// API-10 更新所有[門市可銷售量]
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<EcResponeCheckSalesableQuantityByErpViewModel> GetAPI10(EcRequestCheckSalesableQuantityByErpViewModel form)
        {
            string execDesc = "API10[SERVICE]";
            _logger.LogInformation($"{execDesc}-開始");
            EcResponeCheckSalesableQuantityByErpViewModel result = new EcResponeCheckSalesableQuantityByErpViewModel();
            List<string> inBarcodes = new List<string>(); //傳入的商品編號
            List<string> nonexistentBarcodes = new List<string>(); // 商品編號不存在
            List<StoreDiffProductList> diffBarcode = new List<StoreDiffProductList>(); // DB有但是沒有更新的上架中的商品編號
            List<PCSaleableQuantityRecord> recordList = new List<PCSaleableQuantityRecord>(); // 更新的門市庫存原始紀錄
            List<PCSaleableQuantity> insertList = new List<PCSaleableQuantity>(); // 要新增的門市庫存
            List<string> updateBarcodes = new List<string>(); // 要更新門市庫存的商品編號
            List<string> insertBarcodes = new List<string>(); // 要新增門市庫存的商品編號
            List<string> missingBarcodes = new List<string>(); // DB有但是沒有傳入的商品編號
            if (form.StoreList.Count() > 0) {
                _logger.LogInformation($"{execDesc}-檢查門市及商品條碼重複");
                #region 檢查門市
                foreach (var storeitem in form.StoreList.OrderBy(x => x.StoreNo)) 
                {
                    var PhysicalChannel = await _PhysicalChannelRepository.Query().Where(x => x.StoreNo == storeitem.StoreNo).FirstOrDefaultAsync();
                    if (PhysicalChannel != null)
                    {
                        var checkBarcode = storeitem.ProductSaleableQuantityList.GroupBy(x => x.ProductBarCode).Where(x => x.Count() > 1).Select(g => new { g.Key }).ToList();

                        # region 檢查商品條碼重複
                        if (checkBarcode.Count > 0)
                        {
                            List<ErrorProductList> errorProductList = new List<ErrorProductList>();
                            foreach (var barcode in checkBarcode)
                            {
                                ErrorProductList ecErrorProduct = new ErrorProductList();
                                ecErrorProduct.ProductBarCode = barcode.Key;
                                ecErrorProduct.ErrorCode = 2;
                                ecErrorProduct.ErrorReason = "[商品]條碼重複";

                                errorProductList.Add(ecErrorProduct);
                            }
                            result.ResponseCode = 701;
                            result.ErrorProductList = errorProductList;
                            return result;
                        }
                        #endregion
                        
                        inBarcodes.AddRange(storeitem.ProductSaleableQuantityList.Select(x => x.ProductBarCode));
                    }
                    else
                    {
                        result.ResponseCode = 708;
                        result.ResponseMessage = $"門市編號[{storeitem.StoreNo}]不存在";
                        return result;
                    }
                }
                #endregion

                _logger.LogInformation($"{execDesc}-檢查商品");

                #region 檢查商品
                foreach (var product in inBarcodes.Distinct())
                {
                    var p = await _ProductRepository.Query().Where(x => x.BarCode == product).ToListAsync();
                   if(p.Count == 0)
                    {
                        nonexistentBarcodes.Add(product);
                    }
                }
                // 商品條碼不存在直接return
                if (nonexistentBarcodes.Count > 0)
                {
                    List<ErrorProductList> errorProductList = new List<ErrorProductList>();
                    foreach (var product in nonexistentBarcodes)
                    {
                        ErrorProductList ecErrorProduct = new ErrorProductList();
                        ecErrorProduct.ProductBarCode = product;
                        ecErrorProduct.ErrorCode = 1;
                        ecErrorProduct.ErrorReason = "[商品]條碼不存在";

                        errorProductList.Add(ecErrorProduct);
                    }
                    result.ResponseCode = 701;
                    result.ErrorProductList = errorProductList;
                    return result;
                }
                #endregion

                _logger.LogInformation($"{execDesc}-開始處理資料");
                foreach (var item in form.StoreList.OrderBy(x => x.StoreNo))
                {
                    var PhysicalChannel = await _PhysicalChannelRepository.Query().Where(x => x.StoreNo == item.StoreNo).FirstOrDefaultAsync();
                    if (PhysicalChannel != null)
                    {
                        updateBarcodes = item.ProductSaleableQuantityList.Select(x => x.ProductBarCode).ToList();
                        var originalBarcodes = await _PCSaleableQuantityRepository.Query().Where(x => x.PC_Id == PhysicalChannel.Id && x.StoreNo == PhysicalChannel.StoreNo).Select(x => x.BarCode).ToListAsync();
                        missingBarcodes = originalBarcodes.Except(updateBarcodes, StringComparer.OrdinalIgnoreCase).ToList();
                        insertBarcodes = updateBarcodes.Except(originalBarcodes, StringComparer.OrdinalIgnoreCase).ToList();

                        #region  DB有但是未傳入的上架中的商品編號
                        var ispublishedBarcodes = _ProductRepository.Query().Where(x => missingBarcodes.Contains(x.BarCode) && x.IsPublished).Select(x => x.BarCode).ToList();
                        if (ispublishedBarcodes.Count > 0)
                        {
                            StoreDiffProductList diff = new StoreDiffProductList
                            {
                                StoreNo = PhysicalChannel.StoreNo,
                                ProductList = ispublishedBarcodes
                            };
                            diffBarcode.Add(diff);
                        }
                        #endregion

                        #region 更新門市庫存，原庫存資料存進歷史紀錄
                        _PCSaleableQuantityRepository.Query().Where(x => x.PC_Id == PhysicalChannel.Id && x.StoreNo == PhysicalChannel.StoreNo).ToList().ForEach(x =>
                        {
                            if (updateBarcodes.Contains(x.BarCode))
                            {
                                PCSaleableQuantityRecord record = new PCSaleableQuantityRecord
                                {
                                    PCSQ_Id = x.Id,
                                    PC_Id = x.PC_Id,
                                    StoreNo = x.StoreNo,
                                    ProductId = x.ProductId,
                                    BarCode = x.BarCode,
                                    SaleableQuantity = x.SaleableQuantity,
                                    LatestAPI_Id = x.LatestAPI_Id,
                                    LatestUpdatedOn = x.LatestUpdatedOn,
                                    CreatedOn = DateTime.Now
                                };
                                recordList.Add(record);
                                x.SaleableQuantity = item.ProductSaleableQuantityList.Where(p => p.ProductBarCode == x.BarCode).Select(p => p.SaleableQuantity).First();
                                x.LatestAPI_Id = 10;
                                x.LatestUpdatedOn = DateTime.Now;
                            }
                        });
                        #endregion

                        #region 新增門市庫存資料
                        insertBarcodes.ForEach(barcodes =>
                        {
                            var p =  _ProductRepository.Query().Where(x => x.BarCode == barcodes).FirstOrDefault();
                            PCSaleableQuantity pcSaleable = new PCSaleableQuantity
                            {
                                PC_Id = PhysicalChannel.Id,
                                StoreNo = PhysicalChannel.StoreNo,
                                ProductId =p.Id ,
                                BarCode =barcodes,
                                SaleableQuantity = item.ProductSaleableQuantityList.Where(p => p.ProductBarCode == barcodes).Select(p => p.SaleableQuantity).First(),
                                LatestAPI_Id = 10,
                                LatestUpdatedOn = DateTime.Now,
                            };
                            insertList.Add(pcSaleable);
                        });
                        #endregion
                    }
                }
                _PCSaleableQuantityRecordRepository.AddRange(recordList);
                _PCSaleableQuantityRepository.AddRange(insertList);
                await _PCSaleableQuantityRepository.SaveChangesAsync();

                _logger.LogInformation($"{execDesc}-結束處理資料");

                result.ResponseCode = 200;
                result.ErrorProductList = null;
                result.StoreDiffProductList = diffBarcode;
            }
            else
            {
                result.ResponseCode = 994;
                result.ErrorProductList = null;
                result.StoreDiffProductList = null;
            }
            return result;
        }

        //public class GetExtenalAPI10 : Callable
        //{
        //    / <summary>
        //    / 呼叫所需參數
        //    / </summary>
        //    public class InputData
        //    {
        //        #region properties
        //        public DateTime MovementTimeStart { get; set; }

        //        public DateTime MovementTimeEnd { get; set; }
        //        #endregion
        //    }

        //    / <summary>
        //    / 回應參數物件
        //    / </summary>
        //    public class OutputData
        //    {
        //        #region properties
        //        public int ResponseCode { get; set; }

        //        public int StoreDataCount { get; set; }

        //        public IList<StoreList> StoreList { get; set; } = new List<StoreList>();
        //        #endregion
        //    }

        //    public class StoreList
        //    {
        //        public string StoreNo { get; set; }
        //        public IList<ProductSaleableQuantityList> ProductSaleableQuantityList { get; set; } = new List<ProductSaleableQuantityList>();
        //    }

        //    public class ProductSaleableQuantityList
        //    {
        //        public string ProductBarCode { get; set; }

        //        public int SaleableQuantity { get; set; }
        //    }

        //    public InputData Input { get; set; } = new InputData();
        //    public OutputData Output { get; set; }

        //    / <summary>
        //    / 呼叫外部平台API的URI
        //    / </summary>
        //    / <returns>URI</returns>
        //    protected internal override string GetURI()
        //    {
        //        return "/exapi/check-store-saleable-quantity";
        //    }

        //    protected internal override object GetInput()
        //    {
        //        return Input;
        //    }

        //    / <summary>
        //    / 若有需要特別轉換，可Override SetOutput方法 
        //    / </summary>
        //    / <param name = "externalApi" ></ param >
        //    / < param name="json"></param>
        //    protected internal override void SetOutput(CallExternalApi externalApi, string json)
        //    {
        //        Output = JsonConvert.DeserializeObject<OutputData>(json);
        //    }
        //}

        //public async Task<Dictionary<string, object>> GetAPI10(string apiKey, string secret, EcResponeCheckSalesableQuantityByErpViewModel form)
        //{

        //    string execDesc = "呼叫外部API取得[生活ERP][門市可銷售量]";
        //    string ResponseMsg = "";
        //    var res = new Dictionary<string, object>();
        //    try
        //    {
        //        GetExtenalAPI10 o = new GetExtenalAPI10();

        //        _logger.LogInformation($"{execDesc}:請求", new { o.Input });
        //        Call(apiKey, secret, o);
        //        _logger.LogInformation($"{execDesc}:回應", new { o.Output });

        //        if (form.ResponseCode == 200)
        //        {
        //            if (form.StoreList.Count() > 0)
        //            {
        //                foreach (var item in form.StoreList)
        //                {
        //                    if (item.StoreNo != null)
        //                    {
        //                        var PhysicalChannel = _PhysicalChannelRepository.Query().Where(x => x.StoreNo == item.StoreNo).FirstOrDefault();
        //                        if (PhysicalChannel != null)
        //                        {
        //                            foreach (var itemDetail in item.ProductSaleableQuantityList)
        //                            {
        //                                List<ECSaleableQuantity> ECSaleableQuantity = new List<ECSaleableQuantity>();
        //                                var product = _ProductRepository.Query().Where(x => x.BarCode == itemDetail.ProductBarCode).ToList();

        //                                if (product.Count == 0)
        //                                {
        //                                    ResponseMsg = "Respone[商品]條碼不存在。";
        //                                    res.Add("ResponseMsg", ResponseMsg);
        //                                    res.Add("ResponseCode", 701);
        //                                    return res;
        //                                }

        //                                foreach (Product productItem in product)
        //                                {
        //                                    var productLink = _ProductLinkRepository.Query().Where(x => x.LinkedProductId == productItem.Id).FirstOrDefault();
        //                                    if (productLink == null)
        //                                    {
        //                                        ResponseMsg = "Respone[商品]條碼不存在。";
        //                                        res.Add("ResponseMsg", ResponseMsg);
        //                                        res.Add("ResponseCode", 701);
        //                                        return res;
        //                                    }
        //                                    else
        //                                    {
        //                                        var PCSaleableQuantity = _PCSaleableQuantityRepository.Query().Where(x => x.PC_Id == PhysicalChannel.Id && x.StoreNo == PhysicalChannel.StoreNo && x.BarCode == itemDetail.ProductBarCode && x.ProductId == productItem.Id).FirstOrDefault();
        //                                        PCSaleableQuantity pcSaleable = new PCSaleableQuantity();
        //                                        if (PCSaleableQuantity != null)
        //                                        {
        //                                            PCSaleableQuantity.SaleableQuantity = itemDetail.SaleableQuantity;
        //                                            PCSaleableQuantity.LatestAPI_Id = 10;
        //                                            PCSaleableQuantity.LatestUpdatedOn = DateTime.Now;

        //                                            await _PCSaleableQuantityRepository.SaveChangesAsync();
        //                                        }
        //                                        else
        //                                        {
        //                                            pcSaleable.PC_Id = PhysicalChannel.Id;
        //                                            pcSaleable.StoreNo = PhysicalChannel.StoreNo;
        //                                            pcSaleable.ProductId = productItem.Id;
        //                                            pcSaleable.BarCode = itemDetail.ProductBarCode;
        //                                            pcSaleable.SaleableQuantity = itemDetail.SaleableQuantity;
        //                                            pcSaleable.LatestAPI_Id = 10;
        //                                            pcSaleable.LatestUpdatedOn = DateTime.Now;

        //                                            _PCSaleableQuantityRepository.Add(pcSaleable);
        //                                            await _PCSaleableQuantityRepository.SaveChangesAsync();
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //                res.Add("ResponseCode", 200);
        //            }
        //            else
        //            {
        //                ResponseMsg = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
        //                res.Add("ResponseMsg", ResponseMsg);
        //                res.Add("ResponseCode", 994);
        //                return res;
        //            }
        //        }
        //        return res;
        //    }
        //    catch (Exception e)
        //    {
        //        _logger.LogError(e, "呼叫外部API發生錯誤");
        //        ResponseMsg = "系統錯誤-資料庫無回應";
        //        res.Add("ResponseMsg", ResponseMsg);
        //        res.Add("ResponseCode", 993);
        //        return res;
        //    }
        //}

        #endregion

        #region API-12
        public class GetExtenalAPI12 : Callable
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

                public int EcSaleableQuantityMovementDataCount { get; set; }

                public IList<EcSaleableQuantityMovementList> EcSaleableQuantityMovementList { get; set; } = new List<EcSaleableQuantityMovementList>();
                #endregion
            }

            public class EcSaleableQuantityMovementList
            {
                public string EcSaleableQuantityMovementNo { get; set; }
                public DateTime MovementTime { get; set; }

                public string MovementReason { get; set; }
                public IList<MovementProductList> MovementProductList { get; set; } = new List<MovementProductList>();
            }

            public class MovementProductList
            {
                public string ProductBarCode { get; set; }

                public int CurrentQuantity { get; set; }
            }

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; private set; }

            /// <summary>
            /// 呼叫外部平台API的URI
            /// </summary>
            /// <returns>URI</returns>
            protected internal override string GetURI()
            {
                return "/exapi/check-ec-saleable-quantity-movement-by-erp";
            }

            protected internal override object GetInput()
            {
                return Input;
            }

            /// <summary>
            /// 若有需要特別轉換，可Override SetOutput方法 
            /// </summary>
            /// <param name="externalApi"></param>
            /// <param name="json"></param>
            protected internal override void SetOutput(CallExternalApi externalApi, string json)
            {
                Output = JsonConvert.DeserializeObject<OutputData>(json);              
            }
        }

        public async Task<Dictionary<string, object>> GetAPI12(string apiKey, string secret, EcResponeCheckSalesableQuantityMovementByErpViewModel form)
        {
            string ResponseMsg = "";
            var res = new Dictionary<string, object>();
            string execDesc = "呼叫外部API取得[生活ERP]異動[EC平台可銷售量]";
            try
            {               
                GetExtenalAPI12 o = new GetExtenalAPI12();              
                _logger.LogInformation($"{execDesc}:請求", new { o.Input });
                Call(apiKey, secret, o);
                _logger.LogInformation($"{execDesc}:回應", new { o.Output });

                if (form.ResponseCode == 200)
                {
                    foreach (var item in form.EcSaleableQtyMovementList)
                    {
                        var ecSaleableQuantityMovment = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == item.EcSaleableQuantityMovementNo).FirstOrDefault();
                       
                        if (ecSaleableQuantityMovment != null)
                        {
                            List<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailList = _ecSaleableQuantityMovmentDetailRepository.Query().Where(x => x.MovmentId == ecSaleableQuantityMovment.Id).ToList();
                            _ecSaleableQuantityMovmentDetailRepository.RemoveRange(ecSaleableQuantityMovmentDetailList);
                            await _ecSaleableQuantityMovmentDetailRepository.SaveChangesAsync();

                            _ecSaleableQuantityMovmentRepository.Remove(ecSaleableQuantityMovment);
                            await _ecSaleableQuantityMovmentRepository.SaveChangesAsync();
                        } 
                       
                            EcSaleableQuantityMovment ecSaleableQtyMov = new EcSaleableQuantityMovment();

                            ecSaleableQtyMov.MovmentNo = item.EcSaleableQuantityMovementNo;
                            ecSaleableQtyMov.MovmentSource = 1;
                            ecSaleableQtyMov.MovmentTime = item.MovementTime;
                            ecSaleableQtyMov.MovmentReason = item.MovementReason;
                            ecSaleableQtyMov.MovmentType = 0;
                            ecSaleableQtyMov.ApiId = "API-12";

                            _ecSaleableQuantityMovmentRepository.Add(ecSaleableQtyMov);
                        await _ecSaleableQuantityMovmentRepository.SaveChangesAsync();

                        foreach (var itemDetail in item.MovementProdList)
                        {
                            List<ECSaleableQuantity> ECSaleableQuantity = new List<ECSaleableQuantity>();
                            var product = _ProductRepository.Query().Where(x => x.BarCode == itemDetail.ProductBarCode).ToList();

                            if (product.Count == 0)
                            {
                                ResponseMsg = "Respone[商品]條碼不存在。";
                                res.Add("ResponseMsg", ResponseMsg);
                                res.Add("ResponseCode", 701);
                                return res;
                            }
                            foreach (Product productItem in product)
                            {
                                var saleableQty = 0;
                                var productLink = _ProductLinkRepository.Query().Where(x => x.LinkedProductId == productItem.Id && x.IsDisplay == true).FirstOrDefault();
                                if (productLink == null)
                                {
                                    ResponseMsg = "Respone[商品]條碼不存在。";
                                    res.Add("ResponseMsg", ResponseMsg);
                                    res.Add("ResponseCode", 701);
                                    return res;
                                }
                                else
                                {
                                    var ecSaleableQuantity = _eCSaleableQuantityRepository.Query().Where(x => x.BarCode == itemDetail.ProductBarCode && x.ProductId == productItem.Id).FirstOrDefault();
                                    ECSaleableQuantity ecSaleable = new ECSaleableQuantity();
                                    if (ecSaleableQuantity != null)
                                    {
                                        saleableQty = ecSaleableQuantity.SaleableQuantity;
                                        ecSaleableQuantity.ProductId = productItem.Id;
                                        ecSaleableQuantity.BarCode = itemDetail.ProductBarCode;
                                        ecSaleableQuantity.SaleableQuantity = itemDetail.CurrentQuantity;
                                        ecSaleableQuantity.LatestUpdatedOn = item.MovementTime;
                                        ecSaleableQuantity.ParentProductId = productLink.ProductId;

                                        await _eCSaleableQuantityRepository.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        ecSaleable.ProductId = productItem.Id;
                                        ecSaleable.BarCode = itemDetail.ProductBarCode;
                                        ecSaleable.SaleableQuantity = itemDetail.CurrentQuantity;
                                        ecSaleable.LatestUpdatedOn = item.MovementTime;
                                        if (productLink != null)
                                        {
                                            ecSaleable.ParentProductId = productLink.ProductId;
                                        }

                                        _eCSaleableQuantityRepository.Add(ecSaleable);
                                        await _eCSaleableQuantityRepository.SaveChangesAsync();
                                    }

                                    var ecSaleableQuantityMovmentID = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == item.EcSaleableQuantityMovementNo).FirstOrDefault();
                                    var ecSQMID = ecSaleableQuantityMovmentID.Id;

                                    List<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailList = _ecSaleableQuantityMovmentDetailRepository.Query().Where(x => x.MovmentId == ecSQMID && x.ProductId == productItem.Id).ToList();

                                    int Qty = itemDetail.CurrentQuantity - saleableQty;
                                    if (ecSaleableQuantityMovmentDetailList.Count() > 0 && Qty != 0)
                                    {
                                        _ecSaleableQuantityMovmentDetailRepository.RemoveRange(ecSaleableQuantityMovmentDetailList);
                                        await _ecSaleableQuantityMovmentDetailRepository.SaveChangesAsync();
                                    }

                                    EcSaleableQuantityMovmentDetail ecSaleableMovmentDetail = new EcSaleableQuantityMovmentDetail();

                                    ecSaleableMovmentDetail.MovmentId = ecSQMID;
                                    ecSaleableMovmentDetail.ProductId = productItem.Id;
                                    ecSaleableMovmentDetail.BarCode = itemDetail.ProductBarCode;
                                    // 0 = false, 1 = true,
                                    if (Qty > 0)
                                    {
                                        //增加
                                        ecSaleableMovmentDetail.QuantityAdjustment = true;
                                        ecSaleableMovmentDetail.MovmentQuantity = Qty;
                                    }
                                    else if (Qty < 0)
                                    {
                                        //減少
                                        ecSaleableMovmentDetail.QuantityAdjustment = false;
                                        ecSaleableMovmentDetail.MovmentQuantity = -(Qty);
                                    }

                                    if (Qty != 0)
                                    {
                                        _ecSaleableQuantityMovmentDetailRepository.Add(ecSaleableMovmentDetail);
                                        await _ecSaleableQuantityMovmentDetailRepository.SaveChangesAsync();
                                    }
                                }
                            }
                        }
                    }
                    res.Add("ResponseCode", 200);
                }
                return res;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API發生錯誤");
                ResponseMsg = "系統錯誤-資料庫無回應";
                res.Add("ResponseMsg", ResponseMsg);
                res.Add("ResponseCode", 993);
                return res;
            }
        }

        #endregion

        #region API-13
        public class GetExtenalAPI13 : Callable
        {
            /// <summary>
            /// 呼叫所需參數
            /// </summary>
            public class InputData
            {
                #region properties
                public string EcSaleableQuantityMovementNo { get; set; }

                public DateTime MovementTime { get; set; }

                public int MovementType { get; set; }
                public string MovementOrderNo { get; set; }

                public IList<EcMovementProductList> MovementProductList { get; set; } = new List<EcMovementProductList>();
                #endregion
            }
         
            /// <summary>
            /// 回應參數物件
            /// </summary>
            public class OutputData
            {
                #region properties
                public int ResponseCode { get; set; }

                public string MovementNo { get; set; }

                public DateTime MovementTime { get; set; }

                public IList<ErrorProductList> ErrList { get; set; } = new List<ErrorProductList>();
                #endregion
            }
       

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; set; } = new OutputData();

            /// <summary>
            /// 呼叫外部平台API的URI
            /// </summary>
            /// <returns>URI</returns>
            protected internal override string GetURI()
            {
                return "/exapi/ec-saleable-quantity-movement-by-ec";
            }

            protected internal override object GetInput()
            {
                return Input;
            }

            /// <summary>
            /// 若有需要特別轉換，可Override SetOutput方法 
            /// </summary>
            /// <param name="externalApi"></param>
            /// <param name="json"></param>
            protected internal override void SetOutput(CallExternalApi externalApi, string json)
            {
                Output = JsonConvert.DeserializeObject<OutputData>(json);
            }
        }

        public GetExtenalAPI13 GetAPI13(string apiKey, string secret, EcSalesableQuantityMovementByEcViewModel form)
        {
            string execDesc = "呼叫外部API[EC平台]異動[EC平台可銷售量]";
            try
            {
                var res = new Dictionary<string, object>();
                GetExtenalAPI13 o = new GetExtenalAPI13();

                _logger.LogInformation($"{execDesc}:請求", new { o.Input });
                //Call(apiKey, secret, o);
                _logger.LogInformation($"{execDesc}:回應", new { o.Output });

                if (form.EcSaleableQuantityMovementNo != null)
                {
                    var ecSaleableQuantityMovment = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == form.EcSaleableQuantityMovementNo).FirstOrDefault();
                    if (ecSaleableQuantityMovment != null) { 
                    var ecSQMID = ecSaleableQuantityMovment.Id;
                    ecSaleableQuantityMovment.MovmentTime = form.MovementTime;
                    ecSaleableQuantityMovment.OrderNo = form.MovementOrderNo;
                    ecSaleableQuantityMovment.MovmentType = form.MovementType;
                    ecSaleableQuantityMovment.MovmentSource = 1;
                    ecSaleableQuantityMovment.MovmentType = 0;
                    ecSaleableQuantityMovment.ApiId = "API-13";

                    _ecSaleableQuantityMovmentRepository.SaveChanges();

                    var preBarCode = "";
                    foreach (var tmpMovementProductItem in form.MovementProductList.OrderBy(x => x.ProductBarCode))
                    {
                        if (preBarCode != "" && preBarCode == tmpMovementProductItem.ProductBarCode)
                        {
                            List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                            ErrorProductList ecErrorProduct = new ErrorProductList();
                            ecErrorProduct.ProductBarCode = tmpMovementProductItem.ProductBarCode;
                            ecErrorProduct.ErrorCode = 2;
                            ecErrorProduct.ErrorReason = "[商品]條碼重複";

                            errorProductList.Add(ecErrorProduct);

                            o.Output.ResponseCode = 701;
                            o.Output.MovementNo = form.EcSaleableQuantityMovementNo;
                            o.Output.MovementTime = form.MovementTime;
                            o.Output.ErrList = errorProductList;
                        }

                        preBarCode = tmpMovementProductItem.ProductBarCode;
                    }

                    foreach (var itemDetail in form.MovementProductList)
                    {
                        List<ECSaleableQuantity> ECSaleableQuantity = new List<ECSaleableQuantity>();
                        var product = _ProductRepository.Query().Where(x => x.BarCode == itemDetail.ProductBarCode).ToList();

                        if (product.Count == 0)
                        {
                            List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                            ErrorProductList ecErrorProduct = new ErrorProductList();
                            ecErrorProduct.ProductBarCode = itemDetail.ProductBarCode;
                            ecErrorProduct.ErrorCode = 1;
                            ecErrorProduct.ErrorReason = "[商品]條碼不存在";

                            errorProductList.Add(ecErrorProduct);
                            o.Output.ResponseCode = 701;
                            o.Output.MovementNo = form.EcSaleableQuantityMovementNo;
                            o.Output.MovementTime = form.MovementTime;
                            o.Output.ErrList = errorProductList;
                        }

                        foreach (Product productItem in product)
                        {
                            var productLink = _ProductLinkRepository.Query().Where(x => x.LinkedProductId == productItem.Id && x.IsDisplay == true).FirstOrDefault();
                            if (productLink == null)
                            {
                                List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                                ErrorProductList ecErrorProduct = new ErrorProductList();
                                ecErrorProduct.ProductBarCode = itemDetail.ProductBarCode;
                                ecErrorProduct.ErrorCode = 1;
                                ecErrorProduct.ErrorReason = "[商品]條碼不存在";

                                errorProductList.Add(ecErrorProduct);
                                o.Output.ResponseCode = 701;
                                o.Output.MovementNo = form.EcSaleableQuantityMovementNo;
                                o.Output.MovementTime = form.MovementTime;
                                o.Output.ErrList = errorProductList;
                            }
                            else
                            {
                                var ecSaleableQuantityMovmentDetail = _ecSaleableQuantityMovmentDetailRepository.Query().Where(x => x.MovmentId == ecSQMID && x.ProductId == productItem.Id).FirstOrDefault();

                                ecSaleableQuantityMovmentDetail.QuantityAdjustment = itemDetail.QuantityAdjustment;
                                ecSaleableQuantityMovmentDetail.MovmentQuantity = itemDetail.MovementQuantity;
                                _ecSaleableQuantityMovmentDetailRepository.SaveChanges();
                            }
                        }
                    }
                    o.Output.ResponseCode = 200;
                    o.Output.MovementNo = form.EcSaleableQuantityMovementNo;
                    o.Output.MovementTime = form.MovementTime;
                    o.Output.ErrList = null;
                    }
                }
                return o;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API[EC平台]異動[EC平台可銷售量]發生錯誤");
                return null;
            }
        }

        #endregion

        #region API-11
        /// <summary>
        /// API-11 [生活ERP]異動[EC平台可銷售量]
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<GetSalesableQuantityMovementByErpViewModel> GetAPI11(UpdateSalesableQuantityMovementByErpViewModel form)
        {
            _logger.LogInformation($"GetAPI11開始，參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            GetSalesableQuantityMovementByErpViewModel result = new GetSalesableQuantityMovementByErpViewModel();
            var preBarCode = "";
            int saleableQty = 0;

            _logger.LogInformation("檢查傳入的商品Barcode是否有重複");
            foreach (MovementProductList tmpMovementProductItem in form.MovementProductList.OrderBy(x => x.ProductBarCode))
            {
                if (preBarCode != "" && preBarCode == tmpMovementProductItem.ProductBarCode)
                {
                    List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                    ErrorProductList ecErrorProduct = new ErrorProductList();
                    ecErrorProduct.ProductBarCode = tmpMovementProductItem.ProductBarCode;
                    ecErrorProduct.ErrorCode = 2;
                    ecErrorProduct.ErrorReason = "[商品]條碼重複";

                    errorProductList.Add(ecErrorProduct);

                    result.ResponseCode = 701;
                    result.MovementNo = form.EcSaleableQuantityMovementNo;
                    result.MovementTime = form.MovementTime;
                    result.ErrorProductList = errorProductList;
                    _logger.LogWarning(ecErrorProduct.ErrorReason);
                    return result;
                }
                preBarCode = tmpMovementProductItem.ProductBarCode;
            }

            _logger.LogInformation("檢查商品是否存在於資料庫");
            foreach (MovementProductList MovementProductItem in form.MovementProductList)
            {
                var product = await _ProductRepository.Query().Where(x => x.BarCode == MovementProductItem.ProductBarCode).FirstOrDefaultAsync();
                if (product == null)
                {
                    List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                    ErrorProductList ecErrorProduct = new ErrorProductList();
                    ecErrorProduct.ProductBarCode = MovementProductItem.ProductBarCode;
                    ecErrorProduct.ErrorCode = 1;
                    ecErrorProduct.ErrorReason = "[商品]條碼不存在";

                    errorProductList.Add(ecErrorProduct);

                    result.ResponseCode = 701;
                    result.MovementNo = form.EcSaleableQuantityMovementNo;
                    result.MovementTime = form.MovementTime;
                    result.ErrorProductList = errorProductList;
                    _logger.LogWarning(ecErrorProduct.ErrorReason);
                    return result;
                }
            }

            foreach (MovementProductList MovementProductItem in form.MovementProductList)
            {
                var productItem = await _ProductRepository.Query().Where(x => x.BarCode == MovementProductItem.ProductBarCode).FirstOrDefaultAsync();   
                var productLink = _ProductLinkRepository.Query().Where(x => x.LinkedProductId == productItem.Id && x.IsDisplay == true).FirstOrDefault();
                var ecSaleableQuantity = _eCSaleableQuantityRepository.Query().Where(x => x.BarCode == MovementProductItem.ProductBarCode && x.ProductId == productItem.Id).FirstOrDefault();

                if (ecSaleableQuantity != null)
                {
                    saleableQty = ecSaleableQuantity.SaleableQuantity;
                    ecSaleableQuantity.ProductId = productItem.Id;
                    ecSaleableQuantity.BarCode = MovementProductItem.ProductBarCode;
                    ecSaleableQuantity.SaleableQuantity = MovementProductItem.CurrentQuantity;
                    ecSaleableQuantity.LatestUpdatedOn = form.MovementTime;
                    if (productLink != null)
                    {
                        ecSaleableQuantity.ParentProductId = productLink.ProductId;
                    }
                    else
                    {
                        ecSaleableQuantity.ParentProductId = productItem.Id;
                    }
                }
                else
                {
                    ECSaleableQuantity ecSaleable = new ECSaleableQuantity();
                    ecSaleable.ProductId = productItem.Id;
                    ecSaleable.BarCode = MovementProductItem.ProductBarCode;
                    ecSaleable.SaleableQuantity = MovementProductItem.CurrentQuantity;
                    ecSaleable.LatestUpdatedOn = form.MovementTime;
                    if (productLink != null)
                    {
                        ecSaleable.ParentProductId = productLink.ProductId;
                    }
                    else
                    {
                        ecSaleable.ParentProductId = productItem.Id;
                    }
                    _eCSaleableQuantityRepository.Add(ecSaleable);
                }
                await _eCSaleableQuantityRepository.SaveChangesAsync();
                _logger.LogInformation("eCSaleableQuantityRepository save");

                var ecSaleableQuantityMovment = await _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == form.EcSaleableQuantityMovementNo).FirstOrDefaultAsync();
                EcSaleableQuantityMovment ecSaleableMovment = new EcSaleableQuantityMovment();

                if (ecSaleableQuantityMovment != null)
                {
                    ecSaleableQuantityMovment.MovmentSource = 2;
                    ecSaleableQuantityMovment.MovmentNo = form.EcSaleableQuantityMovementNo;
                    ecSaleableQuantityMovment.MovmentType = 0;
                    ecSaleableQuantityMovment.MovmentReason = form.MovementReason;
                    ecSaleableQuantityMovment.ApiId = "API-11";
                    ecSaleableQuantityMovment.MovmentTime = form.MovementTime;
                }
                else
                {
                    ecSaleableMovment.MovmentSource = 2;
                    ecSaleableMovment.MovmentNo = form.EcSaleableQuantityMovementNo;
                    ecSaleableMovment.MovmentType = 0;
                    ecSaleableMovment.MovmentReason = form.MovementReason;
                    ecSaleableMovment.ApiId = "API-11";
                    ecSaleableMovment.MovmentTime = form.MovementTime;
                    _ecSaleableQuantityMovmentRepository.Add(ecSaleableMovment);
                }
                await _ecSaleableQuantityMovmentRepository.SaveChangesAsync();
                _logger.LogInformation("ecSaleableQuantityMovmentRepository save");

                var ecSaleableQuantityMovmentID = await _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == form.EcSaleableQuantityMovementNo).FirstOrDefaultAsync();
                var ecSQMID = ecSaleableQuantityMovmentID.Id;

                List<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailList = _ecSaleableQuantityMovmentDetailRepository.Query().Where(x => x.MovmentId == ecSQMID && x.ProductId == productItem.Id).ToList();

                int Qty = MovementProductItem.CurrentQuantity - saleableQty;
                if (ecSaleableQuantityMovmentDetailList.Count() > 0 && Qty != 0)
                {
                    _ecSaleableQuantityMovmentDetailRepository.RemoveRange(ecSaleableQuantityMovmentDetailList);
                    await _ecSaleableQuantityMovmentDetailRepository.SaveChangesAsync();
                    _logger.LogInformation("重複的資料刪除 ecSaleableQuantityMovmentDetailRepository save");
                }

                EcSaleableQuantityMovmentDetail ecSaleableMovmentDetail = new EcSaleableQuantityMovmentDetail();

                ecSaleableMovmentDetail.MovmentId = ecSQMID;
                ecSaleableMovmentDetail.ProductId = productItem.Id;
                ecSaleableMovmentDetail.BarCode = MovementProductItem.ProductBarCode;
                //int Qty = saleableQty - MovementProductItem.CurrentQuantity;
                // 0 = false, 1 = true,
                if (Qty > 0)
                {
                    //增加
                    ecSaleableMovmentDetail.QuantityAdjustment = true;
                    ecSaleableMovmentDetail.MovmentQuantity = Qty;
                    ecSaleableMovmentDetail.OriginalQuantity = saleableQty;
                    ecSaleableMovmentDetail.ResultQuantity = MovementProductItem.CurrentQuantity;
                }
                else if (Qty < 0)
                {
                    //減少
                    ecSaleableMovmentDetail.QuantityAdjustment = false;
                    ecSaleableMovmentDetail.MovmentQuantity = -(Qty);
                    ecSaleableMovmentDetail.OriginalQuantity = saleableQty;
                    ecSaleableMovmentDetail.ResultQuantity = MovementProductItem.CurrentQuantity;
                }

                if (Qty != 0)
                {
                    _ecSaleableQuantityMovmentDetailRepository.Add(ecSaleableMovmentDetail);
                    await _ecSaleableQuantityMovmentDetailRepository.SaveChangesAsync();
                    _logger.LogInformation("EcSaleableQuantityMovmentDetail save");
                }
                result.ResponseCode = 200;
                result.MovementNo = form.EcSaleableQuantityMovementNo;
                result.MovementTime = form.MovementTime;
                result.ErrorProductList = null;
            }
            return result;
        }
        #endregion

        #region API-14
        /// <summary>
        /// API-14 取得[生活ERP]異動[EC平台可銷售量]
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public ErpGetResponeSalesableQuantityMovementByEcViewModel GetAPI14(ErpGetSalesableQuantityMovementByEcViewModel form)
        {
            ErpGetResponeSalesableQuantityMovementByEcViewModel result = new ErpGetResponeSalesableQuantityMovementByEcViewModel();

            List<EcSaleableQuantityMovment> ecSaleableQuantityMovmentList = new List<EcSaleableQuantityMovment>();
            ecSaleableQuantityMovmentList = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentTime >= form.MovementTimeStart && x.MovmentTime <= form.MovementTimeEnd && x.MovmentSource == 1).ToList();

            result.ResponseCode = 200;
            result.EcSaleableQuantityMovementDataCount = ecSaleableQuantityMovmentList.Count();
            List<EcSaleableQuantityMovementList> ecSaleableQtyList = new List<EcSaleableQuantityMovementList>();
            EcSaleableQuantityMovementList ecSaleableQtyMoveList = new EcSaleableQuantityMovementList();
            foreach (EcSaleableQuantityMovment ecSaleableQuantityMovmentItem in ecSaleableQuantityMovmentList)
            {
                List<EcSaleableQuantityMovmentDetail> ecSaleableQuantityMovmentDetailList = new List<EcSaleableQuantityMovmentDetail>();
                ecSaleableQuantityMovmentDetailList = _ecSaleableQuantityMovmentDetailRepository.Query().Where(x => x.MovmentId == ecSaleableQuantityMovmentItem.Id).ToList();

                ecSaleableQtyMoveList.EcSaleableQuantityMovementNo = ecSaleableQuantityMovmentItem.MovmentNo;
                ecSaleableQtyMoveList.MovementTime = ecSaleableQuantityMovmentItem.MovmentTime;
                ecSaleableQtyMoveList.MovementType = ecSaleableQuantityMovmentItem.MovmentType;
                ecSaleableQtyMoveList.MovementOrderNo = ecSaleableQuantityMovmentItem.OrderNo;

                List<ErpMovementProductList> erpMoveProdList = new List<ErpMovementProductList>();
                ErpMovementProductList erpMoveProductList = new ErpMovementProductList();
                foreach (EcSaleableQuantityMovmentDetail EcSaleableQuantityMovmentDetailItem in ecSaleableQuantityMovmentDetailList)
                {
                    erpMoveProductList.ProductBarCode = EcSaleableQuantityMovmentDetailItem.BarCode;
                    erpMoveProductList.QuantityAdjustment = EcSaleableQuantityMovmentDetailItem.QuantityAdjustment;
                    erpMoveProductList.MovementQuantity = EcSaleableQuantityMovmentDetailItem.MovmentQuantity;

                    erpMoveProdList.Add(erpMoveProductList);
                }
                ecSaleableQtyMoveList.ErpMovementProductList = erpMoveProdList;
                ecSaleableQtyList.Add(ecSaleableQtyMoveList);
            }
            result.EcSaleableQuantityMovementList = ecSaleableQtyList;

        
            return result;
        }
        #endregion

        #region API-15
        /// <summary>
        /// API-15 [EC平台可銷售量]日結
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public CompareResponeSalesableQuantityDailyByErpViewModel GetAPI15(CompareSalesableQuantityDailyByErpViewModel form)
        {
            CompareResponeSalesableQuantityDailyByErpViewModel result = new CompareResponeSalesableQuantityDailyByErpViewModel();

            var preBarCode = "";
            foreach (DailyCloseProductList tmpDailyCloseProductItem in form.DailyCloseProductList.OrderBy(x => x.ProductBarCode))
            {
                if (preBarCode != "" && preBarCode == tmpDailyCloseProductItem.ProductBarCode)
                {
                    List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                    ErrorProductList ecErrorProduct = new ErrorProductList();
                    ecErrorProduct.ProductBarCode = tmpDailyCloseProductItem.ProductBarCode;
                    ecErrorProduct.ErrorCode = 2;
                    ecErrorProduct.ErrorReason = "[商品]條碼重複";

                    errorProductList.Add(ecErrorProduct);

                    result.ResponseCode = 701;
                    result.DailyCloseDate = form.DailyCloseDate;
                    result.ErpDailyCloseTime = form.ErpDailyCloseTime;
                    result.ErrorProductList = errorProductList;
                    return result;
                }

                preBarCode = tmpDailyCloseProductItem.ProductBarCode;
            }

            foreach (DailyCloseProductList DailyCloseProductItem in form.DailyCloseProductList)
            {
                var product = _ProductRepository.Query().Where(x => x.BarCode == DailyCloseProductItem.ProductBarCode).ToList();
                if (product.Count == 0)
                {
                    List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                    ErrorProductList ecErrorProduct = new ErrorProductList();
                    ecErrorProduct.ProductBarCode = DailyCloseProductItem.ProductBarCode;
                    ecErrorProduct.ErrorCode = 1;
                    ecErrorProduct.ErrorReason = "[商品]條碼不存在";

                    errorProductList.Add(ecErrorProduct);

                    result.ResponseCode = 701;
                    result.DailyCloseDate = form.DailyCloseDate;
                    result.ErpDailyCloseTime = form.ErpDailyCloseTime;
                    result.ErrorProductList = errorProductList;
                    return result;
                }
                foreach (Product productItem in product)
                {
                    var productLink = _ProductLinkRepository.Query().Where(x => x.LinkedProductId == productItem.Id && x.IsDisplay == true).FirstOrDefault();
                    if (productLink == null)
                    {
                        List<ErrorProductList> errorProductList = new List<ErrorProductList>();

                        ErrorProductList ecErrorProduct = new ErrorProductList();
                        ecErrorProduct.ProductBarCode = DailyCloseProductItem.ProductBarCode;
                        ecErrorProduct.ErrorCode = 1;
                        ecErrorProduct.ErrorReason = "[商品]條碼不存在";

                        errorProductList.Add(ecErrorProduct);

                        result.ResponseCode = 701;
                        result.DailyCloseDate = form.DailyCloseDate;
                        result.ErpDailyCloseTime = form.ErpDailyCloseTime;
                        result.ErrorProductList = errorProductList;
                        return result;
                    }
                    else
                    {
                        var ecSaleableQuantityDailyClose = _ecSaleableQuantityDailyCloseRepository.Query().Where(x => x.ProductId == productItem.Id && x.BarCode == productItem.BarCode && x.LatestUpdatedOn >= Convert.ToDateTime(form.DailyCloseDate.AddDays(-1).ToString("yyyy-MM-dd 00:00:00")) && x.LatestUpdatedOn <= Convert.ToDateTime(form.DailyCloseDate.AddDays(-1).ToString("yyyy-MM-dd 23:59:59"))).FirstOrDefault();
                        if (ecSaleableQuantityDailyClose != null)
                        {
                            if (ecSaleableQuantityDailyClose.SaleableQuantity != DailyCloseProductItem.SaleableQuantity)
                            {

                                EcSaleableQuantityMovment ecSaleableMovment = new EcSaleableQuantityMovment();

                                var ecSaleableQuantityMovmentNo = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == ecSaleableMovment.MovmentNo).FirstOrDefault();

                                if ("WHECSQ" + form.ErpDailyCloseTime.ToString("yyyyMMddhhmmss") != ecSaleableQuantityMovmentNo.MovmentNo)
                                {
                                    ecSaleableMovment.MovmentSource = 2;
                                    ecSaleableMovment.MovmentNo = "WHECSQ" + form.ErpDailyCloseTime.ToString("yyyyMMddhhmmss");
                                    ecSaleableMovment.MovmentType = 0;
                                    ecSaleableMovment.MovmentReason = "日結數量不同";
                                    ecSaleableMovment.ApiId = "API-15";
                                    ecSaleableMovment.MovmentTime = DateTime.Now;

                                    _ecSaleableQuantityMovmentRepository.Add(ecSaleableMovment);
                                    _ecSaleableQuantityMovmentRepository.SaveChanges();
                                }

                                EcSaleableQuantityMovmentDetail ecSaleableMovmentDetail = new EcSaleableQuantityMovmentDetail();

                                var ecSaleableQuantityMovment = _ecSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentNo == ecSaleableMovment.MovmentNo).FirstOrDefault();

                                ecSaleableMovmentDetail.MovmentId = ecSaleableQuantityMovment.Id;
                                ecSaleableMovmentDetail.ProductId = productItem.Id;
                                ecSaleableMovmentDetail.BarCode = DailyCloseProductItem.ProductBarCode;

                                var Qty = DailyCloseProductItem.SaleableQuantity - ecSaleableQuantityDailyClose.SaleableQuantity;
                                // 0 = false, 1 = true,
                                if (Qty > 0)
                                {
                                    //增加
                                    ecSaleableMovmentDetail.QuantityAdjustment = true;
                                    ecSaleableMovmentDetail.MovmentQuantity = Qty;
                                }
                                else if (Qty < 0)
                                {
                                    //減少
                                    ecSaleableMovmentDetail.QuantityAdjustment = false;
                                    ecSaleableMovmentDetail.MovmentQuantity = -(Qty);
                                }

                                if (Qty != 0)
                                {
                                    _ecSaleableQuantityMovmentDetailRepository.Add(ecSaleableMovmentDetail);
                                     _ecSaleableQuantityMovmentDetailRepository.SaveChanges();
                                }
                            }

                            ecSaleableQuantityDailyClose.SaleableQuantity = DailyCloseProductItem.SaleableQuantity;
                            ecSaleableQuantityDailyClose.LatestUpdatedOn = form.ErpDailyCloseTime;

                             _eCSaleableQuantityRepository.SaveChanges();
                        }
                        result.ResponseCode = 200;
                        result.DailyCloseDate = form.DailyCloseDate;
                        result.ErpDailyCloseTime = form.ErpDailyCloseTime;
                        result.ErrorProductList = null;
                    }
                }
            }
            return result;
        }
        #endregion

        #region 測試用方法

        public async Task<Dictionary<string, object>> TestApi12(EcResponeCheckSalesableQuantityMovementByErpViewModel form)
        {
            var api12 = new Dictionary<string, object>();
            api12 = await GetAPI12(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, form);

            return api12;
        }
        public GetExtenalAPI13 TestApi13(EcSalesableQuantityMovementByEcViewModel form)
        {
            GetExtenalAPI13 api13 = GetAPI13(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, form);

            return api13;
        }
        #endregion
        //public void temp()
        //{
        //    GetExtenalExampleAPI12 result = GetExampleAPI12("Key", "Secret", "PA");

        //    List<ECSaleableQuantity> ECSaleableQuantity = new List<ECSaleableQuantity>();
        //    foreach (var item in result.Output.EcSaleableQuantityMovementList) {
        //        ECSaleableQuantity r = new ECSaleableQuantity();
        //        r.SaleableQuantity = item.EcSaleableQuantityMovementNo;
        //    }
        //}
    }
}
