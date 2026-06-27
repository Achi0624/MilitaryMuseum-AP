using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Services.Util;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Module.Core.Models;
using Microsoft.Extensions.Configuration;
using System.IO;
using NPOI.Util;
using Org.BouncyCastle.Asn1.Cms.Ecc;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Services;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Module.Catalog.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text.RegularExpressions;
using SimplCommerce.Module.Core.Data;
using Microsoft.Data.SqlClient;

namespace SimplCommerce.Module.Core.Services
{
    public class EcOrderReturnService : ERPApiService, IEcOrderReturnService
    {
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _mpRepo;
        private readonly IEcPayService _ecPayService;
        private readonly ILinePayService _linePayService;
        private readonly IInvoiceService _invoiceService;
        private readonly IRepository<OrderInvoice> _orderinvoiceRepo;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepo;
        private readonly IApiLogService _apiLogService;
        private readonly IRepository<OrderPurchaseQuantity> _orderpurchasequantityRepo;
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountDetailrepository;
        private readonly IConfiguration _configuration;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepo;
        private readonly IRepository<Bonus_AdjustmentRecord> _bonusAdjustmentRecordRepository;
        private readonly IRepository<Voucher_AdjustmentRecord> _voucherAdjustmentRecordRepository;
        private readonly ICheckEcOrderReturnService _checkEcOrderReturnService;
        private readonly IICashPayService _iCashPayService;
        private readonly IRepository<PaymentAdjustmentRecord> _paymentAdjustmentRecordRepository;
        private readonly SimplDbContext _dbContext;
        private readonly IMilitaryPointsService _militaryPointsService;
        private readonly IUserPointsSummaryService _userPointsSummaryService;

        public EcOrderReturnService(ILoggerFactory loggerFactory, IConfiguration config
            , IRepository<User> userRepository
            , IRepository<Order> orderRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<MilitaryPoints_AdjustmentRecord> mpRepo
            , ILinePayService linePayService
            , IEcPayService ecPayService
            , IInvoiceService invoiceService
            , IRepository<OrderInvoice> orderinvoiceRepo
            , IRepository<OrderLogisticsDetail> orderLogisticsDetailRepo
            , IOrderNoticeService orderNoticeService
            , IRepository<OrderPurchaseQuantity> orderpurchasequantityRepo
            , IRepository<Product> productRepo
            , IRepository<OrderDiscountDetail> orderDiscountDetailrepository
            , IConfiguration configuration
            , IRepository<MessageSendLog> messageSendLogRepo
            , IRepository<SystemValue> systemValueRepository
            , IRepository<Bonus_AdjustmentRecord> bonusAdjustmentRecordRepository
            , IRepository<Voucher_AdjustmentRecord> voucherAdjustmentRecordRepository
            , ICheckEcOrderReturnService checkEcOrderReturnService
            , IApiLogService apiLogService
            , IRepository<PaymentAdjustmentRecord> paymentAdjustmentRecordRepository
            , SimplDbContext dbContext
            , IMilitaryPointsService militaryPointsService
            , IUserPointsSummaryService userPointsSummaryService
            , IICashPayService iCashPayService) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _mpRepo = mpRepo;
            _linePayService = linePayService;
            _ecPayService = ecPayService;
            _invoiceService = invoiceService;
            _orderinvoiceRepo = orderinvoiceRepo;
            _orderNoticeService = orderNoticeService;
            _orderLogisticsDetailRepo = orderLogisticsDetailRepo;
            _apiLogService = apiLogService;
            _orderpurchasequantityRepo = orderpurchasequantityRepo;
            _productRepo = productRepo;
            _orderDiscountDetailrepository = orderDiscountDetailrepository;
            _configuration = configuration;
            _systemValueRepository = systemValueRepository;
            _bonusAdjustmentRecordRepository = bonusAdjustmentRecordRepository;
            _voucherAdjustmentRecordRepository = voucherAdjustmentRecordRepository;
            _messageSendLogRepo = messageSendLogRepo;
            _checkEcOrderReturnService = checkEcOrderReturnService;
            _iCashPayService = iCashPayService;
            _paymentAdjustmentRecordRepository = paymentAdjustmentRecordRepository;
            _dbContext = dbContext;
            _militaryPointsService = militaryPointsService;
            _userPointsSummaryService = userPointsSummaryService;
        }


        public class GetExtenalReturnOrderAPI20 : Callable
        {
            /// <summary>
            /// 呼叫所需參數
            /// </summary>
            public class InputData
            {
                #region properties

                public string EcOrderReturnNo { get; set; }
                public DateTimeOffset OrderReturnTime { get; set; }
                public string OriginalOrderNo { get; set; }
                public string OrderNote { get; set; }
                public int ReturnAndExchangeCount { get; set; }
                public Decimal TotalPayment { get; set; }
                public Decimal TotalMilitaryPoints { get; set; }
                public Decimal ReturnTotalProductAmount { get; set; }
                public Decimal ShippingFeeOriginalPrice { get; set; }
                public Decimal ShippingFeeDiscountPrice { get; set; }
                public Decimal ShippingFee { get; set; }
                public int? ReturnMethod { get; set; }
                public DateTime? ReturnTime { get; set; }
                public string MilitaryNumber { get; set; }
                public string Nickname { get; set; }
                public string ReceiverName { get; set; }
                public string ReceiverMobile { get; set; }
                public string ReceiverAddress { get; set; }
                public bool? ReceiverAddressIsElevator { get; set; }
                public List<EcOrderReturnProductDetailList> EcOrderReturnProductDetailList { get; set; }
                public int TotalBonus { get; set; }
                public decimal TotalBonusDiscountPrice { get; set; }
                //public decimal TotalVoucherDiscountPrice { get; set; }
                public decimal TotalDiscountPrice { get; set; }

                #endregion properties
            }

            /// <summary>
            /// 回應參數物件
            /// </summary>
            public class OutputData
            {
                #region properties

                public int ResponseCode { get; set; }

                public string EcOrderReturnNo { get; set; }

                #endregion properties
            }

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; private set; }

            /// <summary>
            /// 呼叫外部平台API的URI
            /// </summary>
            /// <returns>URI</returns>
            protected internal override string GetURI()
            {
                return SimplConstants.ERP_API_22;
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
                //Output = JsonConvert.DeserializeObject<OutputData>(json);
                //foreach (var item in Output.ItemList)
                //{
                //    //TODO
                //}
            }
        }

        public GetExtenalReturnOrderAPI20 GetAPI20(string apiKey, string secret, GetExtenalReturnOrderAPI20.InputData req)
        {
            string execDesc = "呼叫外部API[[EC平台退貨訂單]成立]";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(req, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            try
            {
                GetExtenalReturnOrderAPI20 o = new GetExtenalReturnOrderAPI20();
                o.Input.EcOrderReturnNo = req.EcOrderReturnNo;
                o.Input.OrderReturnTime = req.OrderReturnTime;
                o.Input.OriginalOrderNo = req.OriginalOrderNo;
                o.Input.OrderNote = req.OrderNote;
                o.Input.ReturnAndExchangeCount = 0;
                o.Input.TotalPayment = req.TotalPayment;
                o.Input.TotalMilitaryPoints = req.TotalMilitaryPoints;
                o.Input.ReturnTotalProductAmount = req.ReturnTotalProductAmount;
                o.Input.ShippingFeeOriginalPrice = req.ShippingFeeOriginalPrice;
                o.Input.ShippingFeeDiscountPrice = req.ShippingFeeDiscountPrice;
                o.Input.ShippingFee = req.ShippingFee;
                o.Input.ReturnMethod = req.ReturnMethod;
                o.Input.ReturnTime = req.ReturnTime;
                o.Input.MilitaryNumber = req.MilitaryNumber;
                o.Input.Nickname = req.Nickname;
                o.Input.ReceiverName = req.ReceiverName;
                o.Input.ReceiverMobile = req.ReceiverMobile;
                o.Input.ReceiverAddress = req.ReceiverAddress;
                o.Input.ReceiverAddressIsElevator = req.ReceiverAddressIsElevator;
                o.Input.EcOrderReturnProductDetailList = req.EcOrderReturnProductDetailList;
                o.Input.MilitaryNumber = req.MilitaryNumber;
                o.Input.Nickname = req.Nickname;
                o.Input.TotalBonus = req.TotalBonus;
                o.Input.TotalBonusDiscountPrice = req.TotalBonusDiscountPrice;
                o.Input.TotalDiscountPrice = req.TotalDiscountPrice;
                //o.Input.TotalVoucherDiscountPrice = req.TotalVoucherDiscountPrice;

                ApiLog apiLog = new ApiLog();
                apiLog.ApiId = 20;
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
                //            _logger.LogError(ex, "Return Order has exception");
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
                        apiLog.ErrorMessages = "資料重複傳送-相同[EC平台退貨訂單]成立資訊重複傳送";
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
                //        o.Output.EcOrderReturnNo = req.EcOrderReturnNo;
                //    }
                //}
                return o;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API發生錯誤");
                return null;
            }
        }


        public async Task<ReturnResult> CheckEcSaleReturn(CheckEcSaleReturnDetail form)
        {
            string execDesc = "API47-退貨確認[SERVICE]";
            ReturnResult res = new ReturnResult();
            res.Message = "";
            DateTime min = new DateTime(1900, 1, 1);

            try
            {
                //紅利點數折抵金額
                int bonusDiscountAmount = Int32.Parse(_systemValueRepository.Query().Where(x => x.Type == SimplConstants.BONUS_SYSTEM_TYPE).Select(x => x.Value).FirstOrDefault());
                var rtnOrder = await _orderRepository.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefaultAsync();
                if (rtnOrder != null)
                {
                    bool notice = default;
                    bool isReturnMilitaryPoints = Math.Abs(rtnOrder.TotalBonus) > 0 ? false : true;
                    bool calculation = rtnOrder.ErpIsReturn.HasValue ? false : true;
                    bool changeOriStatus = default;
                    var u = _userRepository.Query().Where(x => x.Id == rtnOrder.CustomerId).FirstOrDefault();
                    if (u == null)
                    {
                        res.Code = 802;
                        res.Message = "會員資料查詢失敗-無會員資料";
                        return res;
                    }
                    var originalorder = await _orderRepository.Query().Include(x => x.UserPointsSummary).Where(x => x.OrderNo == rtnOrder.FirstOrderNo).FirstOrDefaultAsync();
                    if (originalorder != null)
                    {
                        var originaldetail = await _orderProductDetailRepository.Query().Where(x => x.OrderId == originalorder.Id).ToListAsync();
                        var rtnOpd = _orderProductDetailRepository.Query().Where(x => x.OrderId == rtnOrder.Id).ToList();
                        if (rtnOpd != null && rtnOpd.Count > 0 && originaldetail != null && originaldetail.Count > 0)
                        {
                            decimal tmp = default; // 退點總和
                            decimal subtotal = default; // 退費小計(不含運費)
                            int tbonus = default;// 退紅利點數總和
                            int tvoucher = default; // 退購物金總和
                            decimal total = default;// 含運費的退款總額

                            #region 計算訂單商品明細
                            if (calculation)
                            {
                                #region 退貨單商品明細點數金額
                                // 檢查是否更新過
                                List<long> updated = new List<long>();
                                foreach (var rtn in form.ReturnDetail)
                                {
                                    List<long> copy = updated.Copy();
                                    decimal prtnmp = Math.Abs(rtn.ReturnMilitaryPoints);
                                    decimal prtnpay = Math.Abs(rtn.ReturnPayment);
                                    int prtnbonus = Math.Abs(rtn.ReturnBonus.HasValue ? rtn.ReturnBonus.Value : 0);
                                    int prtnvoucher = Math.Abs(rtn.ReturnVoucher.HasValue ? rtn.ReturnVoucher.Value : 0);
                                    int count = 0; // 計算變更明細數量
                                    int countmppurchase = 0; //點數退貨數量
                                    var change = rtnOpd.Where(x => x.ProductBarCode == rtn.ProductBarCode).OrderBy(x => x.Id).ToList();
                                    foreach (var item in change)
                                    {
                                        int discountprice = 0;
                                        count++;
                                        if (count <= Math.Abs(rtn.ReturnQuantity))
                                        {
                                            //判斷計算紅利還是公費點數
                                            if (isReturnMilitaryPoints)
                                            {
                                                // 剩餘金額
                                                decimal remaintotalpay = 0;
                                                // 先扣點數
                                                if (prtnmp > 0)
                                                {
                                                    // 核退點數 >= 商品售價
                                                    if (prtnmp >= Math.Abs(item.DetailTotalPrice))
                                                    {
                                                        // 點數 >= 商品售價
                                                        item.DetailTotalMilitaryPoints = Math.Abs(item.DetailTotalPrice) * -1;

                                                        // 計算該商品總核退點數
                                                        prtnmp -= Math.Abs(item.DetailTotalPrice);

                                                        countmppurchase++;
                                                    }
                                                    else
                                                    {
                                                        // 核退點數 < 商品售價
                                                        // 剩餘金額
                                                        remaintotalpay = Math.Abs(item.DetailTotalPrice) - prtnmp;
                                                        // 點數 = 核退點數
                                                        item.DetailTotalMilitaryPoints = prtnmp * -1;
                                                        // 計算該商品總核退點數
                                                        prtnmp -= Math.Abs(prtnmp);

                                                        countmppurchase++;
                                                    }
                                                }
                                                else
                                                {
                                                    remaintotalpay = Math.Abs(item.DetailTotalPrice);
                                                    item.DetailTotalMilitaryPoints = 0;
                                                }
                                                if (prtnpay > 0 && prtnmp == 0)
                                                {
                                                    if (remaintotalpay > 0)
                                                    {
                                                        if (prtnpay >= remaintotalpay)
                                                        {
                                                            // 剩餘金額 = 核退金額
                                                            item.DetailTotalPayment = remaintotalpay * -1;
                                                            // 計算該商品總核退金額
                                                            prtnpay -= remaintotalpay;
                                                        }
                                                        else
                                                        {
                                                            item.DetailTotalPayment = prtnpay * -1;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        item.DetailTotalPayment = 0;
                                                    }
                                                }
                                                else
                                                {
                                                    item.DetailTotalPayment = 0;
                                                }
                                            }
                                            else
                                            {
                                                // 退還紅利點數
                                                if (prtnbonus >= 0)
                                                {
                                                    var odd = _orderDiscountDetailrepository.Query().Where(x => x.OPDId == item.Id && x.OrderId == rtnOrder.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).FirstOrDefault();
                                                    if (odd != null)
                                                    {
                                                        if (prtnbonus > Math.Abs(odd.Bonus))
                                                        {
                                                            prtnbonus -= Math.Abs(odd.Bonus);
                                                            odd.DiscountPrice = Math.Abs(odd.Bonus) * bonusDiscountAmount * -1;
                                                            discountprice += Math.Abs(odd.Bonus) * bonusDiscountAmount * -1;
                                                        }
                                                        else
                                                        {
                                                            odd.Bonus = prtnbonus * -1;
                                                            odd.DiscountPrice = prtnbonus * bonusDiscountAmount * -1;
                                                            discountprice += prtnbonus * bonusDiscountAmount * -1;
                                                            prtnbonus = 0;
                                                        }
                                                    }
                                                }

                                                // 退還購物金
                                                if (prtnvoucher >= 0)
                                                {
                                                    var odd = _orderDiscountDetailrepository.Query().Where(x => x.OPDId == item.Id && x.OrderId == rtnOrder.Id && x.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).FirstOrDefault();
                                                    if (odd != null)
                                                    {
                                                        if (prtnvoucher > Math.Abs(odd.DiscountPrice))
                                                        {
                                                            prtnvoucher -= Math.Abs((int)odd.DiscountPrice);
                                                            odd.DiscountPrice = Math.Abs((int)odd.DiscountPrice) * -1;
                                                            discountprice += Math.Abs((int)odd.DiscountPrice) * -1;
                                                        }
                                                        else
                                                        {
                                                            odd.DiscountPrice = prtnvoucher * -1;
                                                            discountprice += Math.Abs((int)odd.DiscountPrice) * -1;
                                                            prtnvoucher = 0;
                                                        }
                                                    }
                                                }
                                                // 退自費金額
                                                if (prtnpay >= 0)
                                                {
                                                    if (prtnpay > Math.Abs(item.DetailTotalPayment))
                                                    {
                                                        prtnpay -= Math.Abs(item.DetailTotalPayment);
                                                    }
                                                    else
                                                    {
                                                        item.DetailTotalPayment = prtnpay * -1;
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            item.DetailTotalMilitaryPoints = 0;
                                            item.DetailTotalPayment = 0;
                                            item.SaleQuantity = 0;

                                            // 不論折扣種類都改成0
                                            var oddList = _orderDiscountDetailrepository.Query().Where(x => x.OPDId == item.Id && x.OrderId == rtnOrder.Id).ToList();
                                            if (oddList != null && oddList.Count > 0)
                                            {
                                                foreach (var odd in oddList)
                                                {
                                                    odd.DiscountPrice = 0;
                                                    odd.Bonus = 0;
                                                }
                                            }
                                            updated.Add(item.Id);
                                        }
                                        item.DetailTotalPrice = (Math.Abs(item.DetailTotalPayment) + Math.Abs(item.DetailTotalMilitaryPoints) + Math.Abs(discountprice)) * -1;
                                    }
                                    rtnOpd.Where(x => x.SaleQuantity == 0).ToList().ForEach(r =>
                                    {
                                        var orgopd = originaldetail.Where(x => x.Id == r.OriginalOPDId && x.IsReturn).FirstOrDefault();
                                        if (orgopd != null)
                                        {
                                            var changeIsReturn = !_checkEcOrderReturnService.CheckReturnAndExchangeOrderDetail(originalorder.OrderNo, r.OriginalOPDId.Value, r.ProductId, rtnOrder.OrderNo);
                                            if (changeIsReturn)
                                            {
                                                orgopd.IsReturn = false;
                                                if (orgopd.LogisticsStatusCode != (int)OrderStatusSale.Complete)
                                                {
                                                    changeOriStatus = true;
                                                    if (orgopd.LastLogisticsStatusCode.HasValue)
                                                    {
                                                        orgopd.LogisticsStatusCode = orgopd.LastLogisticsStatusCode.Value;
                                                    }
                                                }
                                            }
                                        }
                                    });

                                    #region 退限購
                                    var pid = _productRepo.Query().Where(x => x.BarCode == rtn.ProductBarCode).FirstOrDefault();
                                    if (pid != null)
                                    {
                                        var opq = _orderpurchasequantityRepo.Query().Where(x => x.UserId == rtnOrder.CustomerId && x.PurchaseYear == originalorder.CreatedOn.Year && x.ProductId == pid.Id).FirstOrDefault();
                                        if (opq != null)
                                        {
                                            opq.Quantity = opq.Quantity - countmppurchase;

                                            if (opq.Quantity < 0)
                                            {
                                                _logger.LogWarning($"{execDesc}: UserID:{rtnOrder.CustomerId}，商品ID:{pid.Id}，退還限購數量{countmppurchase}，限購數量為{opq.Quantity}");
                                                opq.Quantity = 0;
                                            }
                                        }
                                    }
                                    #endregion

                                }
                                #endregion

                                #region 原銷售訂單狀態非已取貨
                                if (changeOriStatus)
                                {
                                    originalorder.LastOrderStatus = originalorder.OrderStatus;

                                    var orderStatusSale = Enum.GetValues(typeof(OrderStatusSale)).Cast<int>().ToList();
                                    int[] unavailableStatus = new int[] { (int)OrderStatusSale.Canceled, (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentFailed, (int)OrderStatusSale.NoPickUpCanceled };
                                    var selectOrderStatus = originaldetail.Where(x => !unavailableStatus.Contains(x.LogisticsStatusCode) && !x.IsReturn).Select(x => x.LogisticsStatusCode);
                                    int minOrderStatus = selectOrderStatus.Any() ? selectOrderStatus.Min() : 0;
                                    if (minOrderStatus != 0 && orderStatusSale.Contains(minOrderStatus))
                                    {
                                        originalorder.OrderStatus = minOrderStatus == (int)OrderStatusSale.PaymentReceived ? (originalorder.IsPicked.HasValue ? (originalorder.IsPicked.Value ? (int)OrderStatusSale.Picking : minOrderStatus) : minOrderStatus) : minOrderStatus;
                                    }
                                }
                                #endregion


                                // 退點總和
                                tmp = form.ReturnDetail.Sum(x => Math.Abs(x.ReturnMilitaryPoints));
                                // 退費小計(不含運費)
                                subtotal = form.ReturnDetail.Sum(x => Math.Abs(x.ReturnPayment));
                                // 退紅利點數總和
                                tbonus = form.ReturnDetail.Sum(x => Math.Abs(x.ReturnBonus.HasValue ? x.ReturnBonus.Value : 0));
                                // 退購物金總和
                                tvoucher = form.ReturnDetail.Sum(x => Math.Abs(x.ReturnVoucher.HasValue ? x.ReturnVoucher.Value : 0));

                                #region 修改退貨單
                                rtnOrder.TotalMilitaryPoints = tmp * -1; // 總點數-退的點數
                                rtnOrder.TotalPayment = subtotal * -1; // 總自付-退款金額
                                rtnOrder.TotalProductAmount = (subtotal + tmp + tbonus + tvoucher) * -1;
                                rtnOrder.TotalBonus = tbonus * -1; // 退還紅利
                                rtnOrder.TotalBonusDiscountPrice = tbonus * bonusDiscountAmount * -1; // 紅利折抵金額
                                rtnOrder.TotalVoucherDiscountPrice = tvoucher * -1; // 購物金折抵金額
                                rtnOrder.TotalDiscountPrice = (tbonus * bonusDiscountAmount + tvoucher)* -1; // 折扣金額 = 紅利折抵+購物金折抵
                                rtnOrder.ReturnMemo = form.ReturnMemo;

                                rtnOrder.ErpIsReturn = true;
                                #endregion

                                #region 修改原訂單
                                // 修改原訂單剩餘點數
                                originalorder.RemainMilitaryPoints = (int)(Math.Abs(originalorder.TotalMilitaryPoints) - tmp);
                                // 修改原訂單剩餘紅利
                                originalorder.RemainBonus = (int)(Math.Abs(originalorder.TotalBonus) - tbonus);
                                // 修改原訂單剩餘購物金
                                originalorder.RemainVoucher = (int)Math.Abs(originalorder.TotalVoucherDiscountPrice) - tvoucher;

                                // 含運費的退款總額
                                if (form.ReturnShippingfee.HasValue)
                                {
                                    rtnOrder.ShippingFee = Math.Abs(form.ReturnShippingfee.Value) * -1;

                                    if (originalorder.RemainMilitaryPoints.HasValue || originalorder.RemainAllowanceAmt.HasValue)
                                    {
                                        originalorder.ShippingFeeAmount = Math.Abs(originalorder.ShippingFeeAmount) - Math.Abs(form.ReturnShippingfee.Value);
                                    }
                                    else
                                    {
                                        // 修改原訂單剩餘運費
                                        originalorder.ShippingFeeAmount = Math.Abs(originalorder.ShippingFee) - Math.Abs(form.ReturnShippingfee.Value);
                                    }

                                    total = subtotal + Math.Abs(form.ReturnShippingfee.Value);
                                }
                                else
                                {
                                    total = subtotal;
                                }

                                rtnOrder.ReturnMilitaryPointsTime = tmp == 0 ? min : null;
                                rtnOrder.ReturnBonusTime = tbonus == 0 ? min : null;
                                rtnOrder.ApplyRefundTime = total == 0 ? min : null;
                                rtnOrder.RefundTime = total == 0 ? min : null;
                                rtnOrder.ApplyAllowanceTime = total == 0 ? min : null;
                                rtnOrder.InvalidTime = total == 0 ? min : null;
                                rtnOrder.ReturnVoucherTime = tvoucher == 0 ? min : null;

                                #region 生活工場人工退款
                                if ("EC".Equals(rtnOrder.ReturnNote) && form.RefundTime.HasValue)
                                {
                                    _logger.LogInformation($"{execDesc},人工處理退款時間註記");
                                    rtnOrder.RefundTime = form.RefundTime;
                                    rtnOrder.ApplyRefundTime = min;
                                    PaymentAdjustmentRecord payar = new PaymentAdjustmentRecord
                                    {
                                        UserId = rtnOrder.CustomerId,
                                        AdjustmentTime = form.RefundTime.Value,
                                        OrderSource = (int)OrderSource.EC,
                                        IsAdd = true,
                                        AdjustmentMemo = "生活工場人工處理退款",
                                        OrderNo = originalorder.OrderNo,
                                        AdjustmentPayment = (int)total,
                                        PaymentMethod = originalorder.PaymentMethod
                                    };
                                    _paymentAdjustmentRecordRepository.Add(payar);

                                    if (!string.IsNullOrEmpty(originalorder.InvoiceNo))
                                    {
                                        OrderInvoice orderInvoice = new OrderInvoice
                                        {
                                            OrderId = originalorder.Id,
                                            InvoiceNo = originalorder.InvoiceNo,
                                            ReturnOrderNo = rtnOrder.OrderNo,
                                            CreatedOn = DateTime.Now
                                        };
                                        if (form.AllowanceTime.HasValue)
                                        {
                                            rtnOrder.ApplyAllowanceTime = form.AllowanceTime;
                                            orderInvoice.InvoiceStatus = InvoiceStatus.DISCOUNT_INVOICE;
                                            originalorder.InvoiceStatus = InvoiceStatus.DISCOUNT_INVOICE;
                                            orderInvoice.AllowanceDate = form.AllowanceTime.Value.ToString("yyyy-MM-dd");
                                            var allowanceAmt = (int)originalorder.InvoiceAmount - (int)total;
                                            orderInvoice.RemainAllowanceAmt = allowanceAmt;
                                            rtnOrder.RemainAllowanceAmt = allowanceAmt;
                                        }
                                        else
                                        {
                                            rtnOrder.ApplyAllowanceTime = min;
                                        }

                                        if (form.InvalidTime.HasValue)
                                        {
                                            rtnOrder.InvalidTime = form.InvalidTime;
                                            originalorder.InvoiceStatus = InvoiceStatus.INVALID_INVOICE;
                                            orderInvoice.InvoiceStatus = InvoiceStatus.INVALID_INVOICE;
                                            orderInvoice.InvalidDate = form.InvalidTime;
                                            orderInvoice.InvalidReason = "生活工場人工處理發票作廢";
                                        }
                                        else
                                        {
                                            rtnOrder.InvalidTime = min;
                                        }
                                        _orderinvoiceRepo.Add(orderInvoice);
                                    }

                                    rtnOrder.ReturnNote = "ERP";
                                }

                                // 若沒有發票
                                if (string.IsNullOrEmpty(originalorder.InvoiceNo))
                                {
                                    rtnOrder.InvalidTime = min;
                                    rtnOrder.ApplyAllowanceTime = min;
                                }
                                #endregion

                                // 存訂單及訂單明細資料
                                _orderRepository.SaveChanges();
                                _orderinvoiceRepo.SaveChanges();
                                _paymentAdjustmentRecordRepository.SaveChanges();
                                #endregion
                            }
                            else
                            {
                                tmp = Math.Abs(rtnOrder.TotalMilitaryPoints);
                                tbonus = Math.Abs(rtnOrder.TotalBonus);
                                tvoucher = Math.Abs((int)rtnOrder.TotalVoucherDiscountPrice);
                                total = Math.Abs(rtnOrder.TotalPayment) + Math.Abs(rtnOrder.ShippingFee);

                            }
                            #endregion

                            #region 退款
                            bool refund = false;
                            if (total > 0)
                            {
                                if (!rtnOrder.ApplyRefundTime.HasValue)
                                {
                                    if (total == Math.Abs((int)originalorder.InvoiceAmount))
                                    {
                                        #region 全額退款
                                        try
                                        {
                                            if (rtnOrder.PaymentMethod == (int)OrderPaymentMethod.EcPay)
                                            {
                                                int result = await _ecPayService.FullRefund(rtnOrder);
                                                _logger.LogInformation($"{execDesc}: orderNo:{rtnOrder.OrderNo} full refund, result:{result}");
                                                if (result < 0)
                                                {
                                                    refund = false;
                                                }
                                                else
                                                {
                                                    res.Message += $"Ecpay退款成功({total}元)\n";
                                                    refund = true;
                                                    rtnOrder.RefundTime = DateTime.Now;
                                                    rtnOrder.ApplyRefundTime = min;
                                                }
                                            }
                                            else if (rtnOrder.PaymentMethod == (int)OrderPaymentMethod.LinePay)
                                            {
                                                // line pay 退款
                                                var linePayRefundResult = await _linePayService.FullRefundAsync(rtnOrder);
                                                _logger.LogInformation($"{execDesc}: orderNo:{rtnOrder.OrderNo}, orignialOrderNo:{originalorder.OrderNo} full refund, success:{linePayRefundResult.Success}, message:{linePayRefundResult.Error}");

                                                if (!linePayRefundResult.Success)
                                                {
                                                    refund = false;
                                                }
                                                else
                                                {
                                                    res.Message += $"LinePay退款成功({total}元)\n";
                                                    refund = true;
                                                    rtnOrder.RefundTime = DateTime.Now;
                                                    rtnOrder.ApplyRefundTime = min;
                                                }
                                            }
                                            else if (rtnOrder.PaymentMethod == (int)OrderPaymentMethod.iCashPay)
                                            {
                                                // iCashPay 退款
                                                var iCashPayRefundResult = await _iCashPayService.RefundAsync(rtnOrder, (decimal)originalorder.InvoiceAmount);
                                                _logger.LogInformation($"API-47: orderNo:{rtnOrder.OrderNo}, orignialOrderNo:{originalorder.OrderNo} full refund, success:{iCashPayRefundResult.Success}, message:{iCashPayRefundResult.Error}");

                                                if (!iCashPayRefundResult.Success)
                                                {
                                                    refund = false;
                                                }
                                                else
                                                {
                                                    res.Message += $"iCashPay退款成功({total}元)\n";
                                                    refund = true;
                                                    rtnOrder.RefundTime = DateTime.Now;
                                                    rtnOrder.ApplyRefundTime = min;
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            refund = false;
                                            _logger.LogError(ex, $"{execDesc}全額退款，發生錯誤");
                                            bool sendMessageResult = SendMessage(rtnOrder, 1, ex);
                                            _logger.LogInformation($"{execDesc} 發送異常通知,result : {(sendMessageResult == true ? "成功" : "失敗")}");

                                            res.Code = 745;
                                            res.Message += $"退貨單[{form.EcOrderNo}][全額退款]，發生錯誤，[退點、退款、發票折讓或作廢] 皆未處理，請聯繫EC平台維運方處理。\n";
                                            return res;
                                        }
                                        #endregion
                                    }
                                    else if (total < Math.Abs((int)originalorder.InvoiceAmount))
                                    {
                                        #region 部分退款
                                        try
                                        {
                                            if (rtnOrder.PaymentMethod == (int)OrderPaymentMethod.EcPay)
                                            {
                                                int result = await _ecPayService.PartialRefund(rtnOrder, (int)total);
                                                _logger.LogInformation($"{execDesc}: orderNo:{rtnOrder.OrderNo} partial refund, result:{result}");
                                                if (result < 0)
                                                {
                                                    if (result == -10)
                                                    {
                                                        res.Message += $"部分退款：需等待綠界關帳後，由EC平台進行退款，請於隔日(含)以後再使用API-46查詢退貨單狀態\n";
                                                        refund = true;
                                                        rtnOrder.ApplyRefundTime = DateTime.Now;
                                                    }
                                                    else
                                                    {
                                                        refund = false;
                                                    }
                                                }
                                                else
                                                {
                                                    res.Message += $"Ecpay退款成功({total}元)\n";
                                                    refund = true;
                                                    rtnOrder.RefundTime = DateTime.Now;
                                                    rtnOrder.ApplyRefundTime = min;
                                                }
                                            }
                                            else if (rtnOrder.PaymentMethod == (int)OrderPaymentMethod.LinePay)
                                            {
                                                // line pay 退款
                                                var linePayRefundResult = await _linePayService.PartialRefundAsync(rtnOrder, (int)total);
                                                _logger.LogInformation($"{execDesc}: orderNo:{rtnOrder.OrderNo}, orignialOrderNo:{originalorder.OrderNo} partial refund, success:{linePayRefundResult.Success}, message:{linePayRefundResult.Error}");
                                                if (!linePayRefundResult.Success)
                                                {
                                                    refund = false;
                                                }
                                                else
                                                {
                                                    res.Message += $"Linepay退款成功({total}元)\n ";
                                                    refund = true;
                                                    rtnOrder.RefundTime = DateTime.Now;
                                                    rtnOrder.ApplyRefundTime = min;
                                                }
                                            }
                                            else if (rtnOrder.PaymentMethod == (int)OrderPaymentMethod.iCashPay)
                                            {
                                                // iCashPay 退款
                                                var iCashPayRefundResult = await _iCashPayService.RefundAsync(rtnOrder, total);
                                                _logger.LogInformation($"API-47: orderNo:{rtnOrder.OrderNo}, orignialOrderNo:{originalorder.OrderNo} full refund, success:{iCashPayRefundResult.Success}, message:{iCashPayRefundResult.Error}");

                                                if (!iCashPayRefundResult.Success)
                                                {
                                                    refund = false;
                                                }
                                                else
                                                {
                                                    res.Message += $"iCashPay退款成功({total}元)\n ";
                                                    refund = true;
                                                    rtnOrder.RefundTime = DateTime.Now;
                                                    rtnOrder.ApplyRefundTime = min;
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            refund = false;
                                            _logger.LogError(ex, $"{execDesc}部分退款，發生錯誤");
                                            bool sendMessageResult = SendMessage(rtnOrder, 2, ex);
                                            _logger.LogInformation($"{execDesc} 發送異常通知,result : {(sendMessageResult == true ? "成功" : "失敗")}");

                                            res.Code = 745;
                                            res.Message += $"退貨單[{form.EcOrderNo}][部分退款]，發生錯誤，[退點、退款、發票折讓或作廢] 皆未處理，請聯繫EC平台維運方處理。\n";
                                            return res;
                                        }
                                        #endregion
                                    }
                                }
                                else
                                {
                                    refund = true;
                                }

                                if (!refund)
                                {
                                    res.Code = 745;
                                    res.Message += $"退貨單[{form.EcOrderNo}][退款]，發生錯誤，[退點、退款、發票折讓或作廢] 皆未處理，請聯繫EC平台維運方處理。\n";
                                    return res;
                                }
                            }
                            else
                            {
                                refund = true;
                            }
                            #endregion

                            if (refund)
                            {
                                #region 退公費點數
                                if (tmp > 0)
                                {
                                    if (!rtnOrder.ReturnMilitaryPointsTime.HasValue)
                                    {
                                        bool rtnmp = ReturnMilitaryPoint(originalorder, rtnOrder, u, tmp);

                                        if (rtnmp)
                                        {
                                            res.Message += $"公費點數退還成功({tmp}pt)\n";
                                            rtnOrder.ReturnMilitaryPointsTime = DateTime.Now;
                                            //退款退點數通知訊息建立
                                            notice = await OrderReturnNotice(rtnOrder, originalorder);
                                            _logger.LogInformation($"{execDesc} 退公費點數訊息建立：{(notice ? "成功" : "失敗")}");
                                        }
                                        else
                                        {
                                            res.Message += $"公費點數退還失敗\n";
                                        }
                                    }
                                }
                                #endregion

                                #region 退紅利
                                bool rtnbonus = false;
                                if (tbonus > 0)
                                {
                                    if (!rtnOrder.ReturnBonusTime.HasValue)
                                    {
                                        rtnbonus = ReturnBonus(rtnOrder, u, tbonus);
                                        if (rtnbonus)
                                        {
                                            res.Message += $"紅利點數退還成功({tbonus}pt)";
                                            rtnOrder.ReturnBonusTime = DateTime.Now;
                                            //退款退點數通知訊息建立
                                            //notice = await OrderReturnNotice(rtnOrder, originalorder);
                                            //_logger.LogInformation($"{execDesc} 退紅利點數訊息建立：{(notice ? "成功" : "失敗")}");
                                        }
                                        else
                                        {
                                            res.Message = $"紅利點數退還失敗\n";
                                        }
                                    }
                                }
                                #endregion

                                #region 退購物金
                                bool rtnvoucher = false;
                                if (tvoucher > 0)
                                {
                                    if (!rtnOrder.ReturnVoucherTime.HasValue)
                                    {
                                        rtnvoucher = ReturnVoucher(rtnOrder, u, tvoucher);
                                        if (rtnvoucher)
                                        {
                                            res.Message += $"購物金退還成功({tvoucher}pt)";
                                            rtnOrder.ReturnVoucherTime = DateTime.Now;
                                            //退款退點數通知訊息建立
                                            notice = await OrderReturnNotice(rtnOrder, originalorder);
                                            //_logger.LogInformation($"{execDesc} 退購物金訊息建立：{(notice ? "成功" : "失敗")}");
                                        }
                                        else
                                        {
                                            res.Message = $"購物金退還失敗\n";
                                        }
                                    }
                                }
                                #endregion 退購物金

                                if(rtnbonus || rtnvoucher)
                                {
                                    //退款退點數通知訊息建立
                                    notice = await OrderReturnNotice(rtnOrder, originalorder);
                                    _logger.LogInformation($"{execDesc} 退購物金/紅利訊息建立：{(notice ? "成功" : "失敗")}, 退購物金:{rtnvoucher},退紅利:{rtnbonus}");
                                }

                                #region 發票作廢/折讓
                                if (!rtnOrder.InvalidTime.HasValue && !rtnOrder.ApplyAllowanceTime.HasValue)
                                {
                                    if (!string.IsNullOrEmpty(originalorder.InvoiceNo) && originalorder.InvoiceTime.HasValue && (originalorder.InvoiceStatus == InvoiceStatus.ISSUE_INVOICE || originalorder.InvoiceStatus == InvoiceStatus.DISCOUNT_INVOICE || originalorder.InvoiceStatus == InvoiceStatus.APPLY_DISCOUNT_INVOICE))
                                    {
                                        int checkAmount = 0;
                                        if (originalorder.InvoiceStatus == 1)
                                        {
                                            checkAmount = Math.Abs((int)originalorder.InvoiceAmount);
                                        }
                                        else
                                        {
                                            checkAmount = Math.Abs((int)originalorder.RemainAllowanceAmt);
                                        }
                                        bool isinvalid = false;
                                        DateTime invoicedate = originalorder.InvoiceTime.Value;
                                        if (total > 0)
                                        {
                                            if (total == checkAmount && originalorder.InvoiceStatus == InvoiceStatus.ISSUE_INVOICE)
                                            {
                                                // 判斷今天的日期及發票日期
                                                DateTime d = DateTime.Now.Date;
                                                d = d.AddDays(1 - d.Day);
                                                // 若今天月份為雙月，d 要減一個月(小於前一個月1日則折讓)
                                                if (d.Month % 2 == 0)
                                                {
                                                    d = d.AddMonths(-1);
                                                }
                                                //發票日期小於d折讓
                                                if (invoicedate < d)
                                                {
                                                    isinvalid = false;
                                                }
                                                else
                                                {
                                                    isinvalid = true;
                                                }
                                            }
                                            else
                                            {
                                                isinvalid = false;
                                            }

                                            if (isinvalid)
                                            {
                                                // 作廢
                                                try
                                                {
                                                    var result = await _invoiceService.InvalidInvoice(originalorder, "退貨", rtnOrder.OrderNo);
                                                    _logger.LogInformation($"orderNo:{rtnOrder.OrderNo} InvalidInvoice, success:{result.Success}, message:{result.Value}");
                                                    if (!result.Success)
                                                    {
                                                        res.Message += $"發票作廢失敗，請聯繫EC平台維運方處理。\n";
                                                    }
                                                    else
                                                    {
                                                        originalorder.InvoiceStatus = InvoiceStatus.INVALID_INVOICE;
                                                        rtnOrder.InvalidTime = DateTime.Now;
                                                        rtnOrder.ApplyAllowanceTime = min;
                                                        res.Message += $"發票作廢成功";

                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    _logger.LogError(ex, $"發票作廢-發生錯誤");
                                                    bool sendMessageResult = SendMessage(rtnOrder, 5, ex);
                                                    _logger.LogInformation($"{execDesc} 發送異常通知,result : {(sendMessageResult == true ? "成功" : "失敗")}");
                                                    res.Message += "發票作廢，發生錯誤，請聯繫EC平台維運方處理。\n";
                                                }
                                            }
                                            else
                                            {
                                                bool validmail = false;
                                                if (!string.IsNullOrEmpty(u.Email))
                                                {
                                                    validmail = IsValidMail(u.Email);
                                                }
                                                string mail = string.IsNullOrEmpty(u.Email) ? "" : (validmail ? u.Email : "");
                                                int count = 1;
                                                List<AllowanceItem> items = new List<AllowanceItem>();
                                                var groupByProduct = rtnOpd.Where(d => Math.Abs(d.DetailTotalPayment) > 0).GroupBy(d => new { d.ProductBarCode, Price = Math.Abs(d.DetailTotalPayment) })
                                                    .Select(x => new
                                                    {
                                                        ProductBarCode = x.Key.ProductBarCode,
                                                        SalePrice = Math.Abs(x.Key.Price),
                                                        ProductName = x.FirstOrDefault().ProductName,
                                                        SaleQuantity = x.Sum(x => x.SaleQuantity),
                                                        TotalDetailTotalPayment = x.Sum(x => x.DetailTotalPayment),
                                                    });

                                                foreach (var detail in groupByProduct)
                                                {
                                                    var invoiceItem = new AllowanceItem
                                                    {
                                                        ItemSeq = count, // 商品序號
                                                        ItemName = detail.ProductName,
                                                        ItemCount = Math.Abs(detail.SaleQuantity),
                                                        ItemWord = "件",
                                                        ItemPrice = Math.Abs(detail.SalePrice),
                                                        ItemTaxType = "1",
                                                        ItemAmount = Math.Abs(detail.TotalDetailTotalPayment),
                                                    };
                                                    count++;
                                                    items.Add(invoiceItem);
                                                }
                                                if (form.ReturnShippingfee.HasValue && Math.Abs(form.ReturnShippingfee.Value) > 0)
                                                {
                                                    var shippingfee = new AllowanceItem
                                                    {
                                                        ItemSeq = count,
                                                        ItemName = "運費",
                                                        ItemCount = 1, // 商品數量
                                                        ItemWord = "件",    // 商品單位
                                                        ItemPrice = Math.Abs(form.ReturnShippingfee.Value), // 含稅金額
                                                        ItemTaxType = "1", // 應稅
                                                        ItemAmount = Math.Abs(form.ReturnShippingfee.Value), //商品合計
                                                    };
                                                    items.Add(shippingfee);
                                                }
                                                AllowanceByCollegiate allowform = new AllowanceByCollegiate
                                                {
                                                    OrderNo = originalorder.OrderNo,
                                                    InvoiceNo = originalorder.InvoiceNo,
                                                    InvoiceDate = invoicedate.ToString("yyyy-MM-dd"),
                                                    CustomerName = u.Nickname,
                                                    NotifyMail = u.Email,
                                                    AllowanceAmount = total,
                                                    Items = items
                                                };
                                                //if (order.IsAgreeInvoiceHandling.HasValue && order.IsAgreeInvoiceHandling.Value)
                                                //{
                                                try
                                                {
                                                    //var result = await _invoiceService.AllowanceByCollegiate(allowform, u.Id, u.Email, originalorder.Id, order.OrderNo);
                                                    var result = await _invoiceService.Allowance(allowform, u.Id, mail, u.PhoneNumber, originalorder.Id, rtnOrder.OrderNo);
                                                    _logger.LogInformation($"{execDesc}: orderNo:{rtnOrder.OrderNo} Allowance, success:{result.Success}, message:{result.Value}");
                                                    if (result.Success)
                                                    {
                                                        originalorder.InvoiceStatus = InvoiceStatus.DISCOUNT_INVOICE;
                                                        rtnOrder.ApplyAllowanceTime = DateTime.Now;
                                                        rtnOrder.InvalidTime = min;
                                                        res.Message += $"發票已折讓。\n";
                                                    }
                                                    else
                                                    {
                                                        res.Message += $"發票折讓失敗，請聯繫EC平台維運方處理。\n";
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    _logger.LogError(ex, $"發票折讓-發生錯誤");
                                                    bool sendMessageResult = SendMessage(rtnOrder, 6, ex);
                                                    _logger.LogInformation($"{execDesc} 發送異常通知,result : {(sendMessageResult == true ? "成功" : "失敗")}");
                                                    res.Message += "發票折讓，發生錯誤，請聯繫EC平台維運方處理。\n";
                                                }
                                                #region 註解
                                                //}
                                                //else
                                                //{
                                                //    if (validmail)
                                                //    {
                                                //        try
                                                //        {
                                                //            var result = await _invoiceService.AllowanceByCollegiate(allowform, u.Id, mail, originalorder.Id, order.OrderNo);
                                                //            _logger.LogInformation($"{execDesc}: orderNo:{order.OrderNo} Allowance, success:{result.Success}, message:{result.Value}");
                                                //            if (result.Success)
                                                //            {
                                                //                originalorder.InvoiceStatus = InvoiceStatus.APPLY_DISCOUNT_INVOICE;
                                                //                order.ApplyAllowanceTime = DateTime.Now;
                                                //                order.InvalidTime = min;
                                                //                res.Message += $"發票已申請折讓。\n";
                                                //            }
                                                //            else
                                                //            {
                                                //                res.Message += $"發票申請折讓失敗，請聯繫EC平台維運方處理。\n";
                                                //            }
                                                //        }
                                                //        catch (Exception ex)
                                                //        {
                                                //            _logger.LogError(ex, $"發票折讓-發生錯誤");
                                                //            bool sendMessageResult = SendMessage(order, 6, ex);
                                                //            _logger.LogInformation($"{execDesc} 發送異常通知,result : {(sendMessageResult == true ? "成功" : "失敗")}");
                                                //            res.Message += "發票折讓，發生錯誤，請聯繫EC平台維運方處理。\n";
                                                //        }
                                                //    }
                                                //    else
                                                //    {
                                                //        res.Message += $"發票折讓申請失敗：會員沒有Email/Email格式錯誤。\n";
                                                //    }

                                                //}
                                                #endregion
                                            }
                                        }
                                    }
                                }
                                #endregion
                            }
                            _orderRepository.SaveChanges();
                            var change290 = _checkEcOrderReturnService.CheckReturnOrder(rtnOrder);
                            if (change290)
                            {
                                res.Message = "";
                                if (rtnOrder.RefundTime > min)
                                {
                                    res.Message += $"退款成功({total}元)\n";
                                }
                                if (rtnOrder.ReturnMilitaryPointsTime > min)
                                {
                                    res.Message += $"公費點數退還成功({tmp}pt)\n";
                                }
                                if (rtnOrder.ReturnVoucherTime > min)
                                {
                                    res.Message += $"購物金退還成功({tvoucher}pt)\n";
                                }
                                if (rtnOrder.ReturnBonusTime > min)
                                {
                                    res.Message += $"紅利點數退還成功({tbonus}pt)\n";
                                }
                                if (rtnOrder.InvalidTime > min)
                                {
                                    res.Message += $"發票作廢成功\n";
                                }
                                if (rtnOrder.ApplyAllowanceTime > min && originalorder.InvoiceStatus == InvoiceStatus.DISCOUNT_INVOICE)
                                {
                                    res.Message += $"發票已折讓\n";
                                }
                                res.Code = 200;
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(res.Message))
                                {
                                    if (rtnOrder.ApplyRefundTime > min && !rtnOrder.RefundTime.HasValue)
                                    {
                                        res.Message += $"部分退款：需等待綠界關帳後，由EC平台進行退款\n";
                                    }
                                    if (rtnOrder.RefundTime > min)
                                    {
                                        res.Message += $"退款成功({total}元)\n";
                                    }
                                    if (rtnOrder.ReturnMilitaryPointsTime > min)
                                    {
                                        res.Message += $"公費點數退還成功({tmp}pt)\n";
                                    }
                                    if (rtnOrder.ReturnBonusTime > min)
                                    {
                                        res.Message += $"紅利點數退還成功({tbonus}pt)\n";
                                    }
                                    if (rtnOrder.InvalidTime > min)
                                    {
                                        res.Message += $"發票作廢成功\n";
                                    }
                                    if (rtnOrder.ApplyAllowanceTime > min && originalorder.InvoiceStatus == InvoiceStatus.DISCOUNT_INVOICE)
                                    {
                                        res.Message += $"發票已折讓\n";
                                    }
                                    //if (order.ApplyAllowanceTime > min && originalorder.InvoiceStatus == InvoiceStatus.APPLY_DISCOUNT_INVOICE)
                                    //{
                                    //    res.Message += $"發票已申請折讓\n";
                                    //}

                                }
                                res.Code = 745;
                            }
                            return res;
                        }
                        else
                        {
                            _logger.LogWarning($"{execDesc}-查不到退貨訂單明細");
                            res.Code = 705;
                            res.Message += "查無[EC平台銷售訂單]編號資料";
                            return res;
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"{execDesc}-查不到原訂單");
                        res.Code = 705;
                        res.Message += "查無[EC平台銷售訂單]編號資料";
                        return res;
                    }
                }
                else
                {
                    _logger.LogWarning("API47-查不到訂單");
                    res.Code = 705;
                    res.Message += "查無[EC平台銷售訂單]編號資料";
                    return res;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                res.Code = 993;
                res.Message += $"{execDesc}發生錯誤";
                return res;
            }
        }

        private bool SendMessage(Order order, int type, Exception ex)
        {
            string execDesc = "API-47 退貨確認-發送錯誤通知";
            try
            {
                _logger.LogInformation($"{execDesc} start");
                string notifyEmailF = _configuration["config:WHNotifyEmailF"];
                List<string> mailList = notifyEmailF.Split(',').ToList();
                List<MessageSendLog> mslList = new List<MessageSendLog>();
                string typeName = string.Empty;
                switch (type)
                {
                    case 1:
                        typeName = "全額退款";
                        break;
                    case 2:
                        typeName = "部分退款";
                        break;
                    case 5:
                        typeName = "發票-作廢";
                        break;
                    case 6:
                        typeName = "發票-折讓";
                        break;
                    default:
                        typeName = "API-47-退貨確認";
                        break;
                }
                for (int i = 0; i < mailList.Count; i++)
                {
                    MessageSendLog msl = new MessageSendLog();
                    msl.IsPush = false;
                    msl.IsSms = false;
                    msl.IsEmail = true;
                    msl.IsHtml = true;
                    msl.Title = $"退貨單編號[{order.OrderNo}] {typeName}發生錯誤";
                    msl.Content = $"<div>【退貨資訊】<br>退貨單編號：{order.OrderNo} <br>錯誤訊息：{ex}</div>";
                    msl.UserId = order.CustomerId;
                    msl.Email = mailList[i];
                    msl.IsRightNow = true;
                    msl.CreatedOn = DateTime.Now;
                    mslList.Add(msl);
                }
                _messageSendLogRepo.AddRange(mslList);
                _messageSendLogRepo.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"{execDesc}-發生錯誤");
                return false;
            }
        }

        private async Task<bool> OrderReturnNotice(Order returnOrder, Order oriOrder)
        {
            string execDesc = "退款退點數通知訊息";
            try
            {
                _logger.LogInformation($"{execDesc} start");
                OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                {
                    UserId = returnOrder.CustomerId,
                    OrderNo = oriOrder.OrderNo,
                    Class = 2,
                    IsEmail = true,
                    IsPush = true,
                    IsRightNow = true,
                    IsSms = true,
                    ScheduledDate = DateTime.Now
                };
                bool success = await _orderNoticeService.OrderNotice(orderNoticeForm);
                _logger.LogInformation($"{execDesc} end -建立{(success ? "成功" : "失敗")}");
                return success;
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"{execDesc}-發生錯誤");
                return false;
            }
        }

        private bool ReturnMilitaryPoint(Order oriOrder, Order rtnOrder, User user, decimal returnMilitaryPoints)
        {
            string execDesc = "API47-返還點數";
            DateTime now = DateTime.Now;

            using var transactionUser = _userRepository.BeginTransaction();
            try
            {
                if (user == null || rtnOrder == null) { return false; }
                if (rtnOrder.ErpIsReturn == true && rtnOrder.ReturnMilitaryPointsTime.HasValue) { return false; }
                _logger.LogInformation($"{execDesc} check ,userID:{user.Id}, user剩餘公費點數:{user.AvailableMilitaryPoints}");
                int originalPoint = user.AvailableMilitaryPoints ?? 0;
                int resultPoint = originalPoint + (int)returnMilitaryPoints;
                long userId = user.Id;

                // UserPointsSummary 所用到的變數
                var oriOrderUps = oriOrder.UserPointsSummary;
                long? oriOrderUpsId = oriOrderUps != null ? oriOrderUps.Id : null;
                var currentUps = _userPointsSummaryService.GetByValid(userId, now);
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

                if (now.Year == oriOrder.CreatedOn.Year)
                {
                    MilitaryPoints_AdjustmentRecord mpadr = new MilitaryPoints_AdjustmentRecord
                    {
                        CustomerNo = rtnOrder.CustomerId.ToString(),
                        PointsYear = oriOrder.CreatedOn.Year,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                        IsAdd = true,
                        AdjustmentMemo = rtnOrder.FirstOrderNo,
                        OrderNo = rtnOrder.OrderNo,
                        AdjustmentPoints = (int)returnMilitaryPoints,
                        OriginalPoints = originalPoint,
                        ResultPoints = resultPoint,
                        LatestUpdatedById = null,
                        LatestUpdatedOn = now,
                        UserPointsSummaryId = oriOrderUpsId
                    };
                    _mpRepo.Add(mpadr);
                    user.AvailableMilitaryPoints = resultPoint;
                    var (isExecute, specialPoints, specialAdj) = _militaryPointsService.ExecuteMilitaryPointsSpecialAdjustment(ref user, now, now.Year - 1911, (int)returnMilitaryPoints, "RETURNORDER", rtnOrder.OrderNo);
                    if (specialAdj != null)
                    {
                        specialAdj.UserPointsSummaryId = oriOrderUpsId;
                    }
                    _logger.LogInformation($"userid:{user.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                    int adjPoints = (user.AvailableMilitaryPoints ?? 0) - originalPoint;
                    ReturnMilitaryPoints(ref user, adjPoints, ref resultPoint, ref originalPoint);

                    //退點更新ups
                    redeemedPoints += (int)returnMilitaryPoints;

                    #region 若為退伍軍人，將公費點數退伍凍結
                    if (canNotUseMilitaryPointMemberList.Contains(user.MemberType.Value))
                    {
                        ReturnMilitaryPoints(ref user, (int)returnMilitaryPoints * -1, ref resultPoint, ref originalPoint);

                        MilitaryPoints_AdjustmentRecord mpadrt = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = rtnOrder.CustomerId.ToString(),
                            PointsYear = oriOrder.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE, // 異動來源-退伍凍結
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                            OrderNo = rtnOrder.OrderNo,
                            AdjustmentPoints = (int)returnMilitaryPoints,
                            OriginalPoints = originalPoint,
                            ResultPoints = resultPoint,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _mpRepo.Add(mpadrt);

                        //計算ups
                        modificationPoints -= (int)returnMilitaryPoints;
                    }
                    #endregion

                    #region 軍校生轉現役軍人 退還點數要轉專案發點 
                    if (oriOrder.UserPointsSummary.MemberType == MemberTypeConstants.TYPE_CADET && user.MemberType.Value == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
                    {
                        //軍校生 專案扣點
                        MilitaryPoints_AdjustmentRecord mpadrt1 = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = rtnOrder.CustomerId.ToString(),
                            PointsYear = oriOrder.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                            OrderNo = rtnOrder.OrderNo,
                            AdjustmentPoints = (int)returnMilitaryPoints,
                            OriginalPoints = resultPoint,
                            ResultPoints = originalPoint,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _mpRepo.Add(mpadrt1);

                        //現役軍人 專案發點
                        MilitaryPoints_AdjustmentRecord mpadrt2 = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = rtnOrder.CustomerId.ToString(),
                            PointsYear = oriOrder.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN, // 異動來源-專案扣點
                            IsAdd = true,
                            AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                            OrderNo = rtnOrder.OrderNo,
                            AdjustmentPoints = (int)returnMilitaryPoints,
                            OriginalPoints = originalPoint,
                            ResultPoints = resultPoint,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = currentUps != null ? currentUps.Id : null
                        };
                        _mpRepo.Add(mpadrt2);

                        //計算ups
                        specialPoint -= (int)returnMilitaryPoints;
                        currentSpecialPoints += (int)returnMilitaryPoints;
                    }
                    #endregion

                    #region 若為專案暫停，將公費點數專案暫停收回
                    if(canUseMilitaryPointMemberList.Contains(user.MemberType.Value) && ((user.IsCommissioning.HasValue && !user.IsCommissioning.Value) || user.IsPaused))
                    {
                        ReturnMilitaryPoints(ref user, (int)returnMilitaryPoints * -1, ref resultPoint, ref originalPoint);

                        MilitaryPoints_AdjustmentRecord mpadrt = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = rtnOrder.CustomerId.ToString(),
                            PointsYear = oriOrder.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_PAUSE_TO_ZERO, // 異動來源-專案暫停
                            IsAdd = false,
                            AdjustmentMemo = SimplConstants.MP_TYPE_PAUSE_TO_ZERO_DESC,
                            OrderNo = rtnOrder.OrderNo,
                            AdjustmentPoints = (int)returnMilitaryPoints,
                            OriginalPoints = originalPoint,
                            ResultPoints = resultPoint,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = currentUps != null ? currentUps.Id : null
                        };
                        _mpRepo.Add(mpadrt);

                        if(oriOrderUps != null)
                        {
                            if(oriOrderUps.Id != currentUps.Id)
                            {
                                currentModificationPoints -= (int)returnMilitaryPoints;
                            } 
                            else
                            {
                                modificationPoints -= (int)returnMilitaryPoints;
                            }
                        }
                    }
                    #endregion

                    #region 更新 UserPointsSummary 
                    if (oriOrderUps != null)
                    {
                        _logger.LogInformation($"{execDesc}確認點，更新使用者摘要開始");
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
                                oriOrderUps.LatestUpdatedOn = now;
                                oriOrderUps.LatestUpdatedById = 10;

                                while (!_userPointsSummaryService.CheckVersion(currentUps))
                                {

                                    currentUps = _userPointsSummaryService.GetById(currentUps.Id);
                                }
                                currentUps.ModificationPoints += currentModificationPoints;
                                currentUps.SpecialPoints = currentUps.SpecialPoints + currentSpecialPoints + specialPoints;
                                currentUps.AvailablePoints = resultPoint;
                                currentUps.LatestUpdatedOn = now;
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
                                oriOrderUps.AvailablePoints = resultPoint;
                                oriOrderUps.LatestUpdatedOn = now;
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
                            oriOrderUps.AvailablePoints = resultPoint;
                            oriOrderUps.LatestUpdatedOn = now;
                            oriOrderUps.LatestUpdatedById = 10;
                        }
                        _logger.LogInformation($"{execDesc}確認點，更新使用者摘要結束");
                    }
                    else
                    {
                        _logger.LogWarning($"{execDesc}確認點，此訂單{oriOrder.OrderNo}沒有對應的使用者點數摘要");
                    }
                    #endregion

                }
                else
                {
                    _logger.LogInformation($"{execDesc}開始，銷售訂單成立日期年份和當前年份不同，不退點數，僅更新異動紀錄");
                    MilitaryPoints_AdjustmentRecord mpadrDiffYear = new MilitaryPoints_AdjustmentRecord
                    {
                        CustomerNo = rtnOrder.CustomerId.ToString(),
                        PointsYear = oriOrder.CreatedOn.Year,
                        AdjustmentTime = now,
                        AdjustmentSource = SimplConstants.MP_TYPE_EC_ORDER,
                        IsAdd = true,
                        AdjustmentMemo = rtnOrder.FirstOrderNo,
                        OrderNo = rtnOrder.OrderNo,
                        AdjustmentPoints = (int)returnMilitaryPoints,
                        OriginalPoints = originalPoint,
                        ResultPoints = resultPoint,
                        LatestUpdatedById = null,
                        LatestUpdatedOn = now,
                        UserPointsSummaryId = oriOrderUpsId
                    };
                    _mpRepo.Add(mpadrDiffYear);

                    if (canNotUseMilitaryPointMemberList.Contains(user.MemberType.Value))
                    {
                        #region 若為退伍軍人，將公費點數退伍凍結
                        MilitaryPoints_AdjustmentRecord mpadrt = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = rtnOrder.CustomerId.ToString(),
                            PointsYear = oriOrder.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE, // 異動來源-退伍凍結
                            IsAdd = false,
                            AdjustmentMemo = "退伍凍結",
                            OrderNo = rtnOrder.OrderNo,
                            AdjustmentPoints = (int)returnMilitaryPoints,
                            OriginalPoints = resultPoint,
                            ResultPoints = resultPoint - (int)returnMilitaryPoints,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _mpRepo.Add(mpadrt);
                        #endregion
                    }
                    else
                    {
                        // 新增年末清零異動紀錄
                        MilitaryPoints_AdjustmentRecord mpadrt = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = rtnOrder.CustomerId.ToString(),
                            PointsYear = oriOrder.CreatedOn.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_YEAR_CLEAN,
                            IsAdd = false,
                            AdjustmentMemo = $"{SimplConstants.MP_TYPE_YEAR_CLEAN_DESC}:訂單成立年份和當前時間年份不同",
                            OrderNo = rtnOrder.OrderNo,
                            AdjustmentPoints = (int)returnMilitaryPoints,
                            OriginalPoints = resultPoint,
                            ResultPoints = originalPoint,
                            LatestUpdatedById = null,
                            LatestUpdatedOn = now,
                            UserPointsSummaryId = oriOrderUpsId
                        };
                        _mpRepo.Add(mpadrt);
                    }
                }

                _mpRepo.SaveChanges();
                transactionUser.Commit();
                _logger.LogInformation($"{execDesc} end,userID:{user.Id}, user剩餘公費點數:{user.AvailableMilitaryPoints}");

                return true;
            }
            catch (Exception ex)
            {
                transactionUser.Rollback();
                _logger.LogError(ex, $"{execDesc}返還點數發生錯誤");
                return false;
            }
        }

        private bool ReturnBonus(Order order, User user, int returnBonus)
        {
            string execDesc = "API-47返還紅利";
            using var transactionUser = _userRepository.BeginTransaction();
            try
            {
                if (user == null || order == null) { return false; }
                if (order.ErpIsReturn == true && order.ReturnBonusTime.HasValue) { return false; }
                _logger.LogInformation($"{execDesc} check ,userID:{user.Id}, user剩餘紅利點數:{user.AvailableBonus}");
                int originalBonus = user.AvailableBonus != null ? (int)user.AvailableBonus : 0;
                int resultBonus = originalBonus + returnBonus;
                user.AvailableBonus = resultBonus;

                // 退紅利
                // TODO 跨年份退貨/換貨要阻擋點數更新(紅利需要嗎?)
                Bonus_AdjustmentRecord bonusadr = new Bonus_AdjustmentRecord
                {
                    UserId = order.CustomerId,
                    BonusYear = DateTime.Now.Year,
                    AdjustmentTime = DateTime.Now,
                    AdjustmentSource = SimplConstants.BONUS_TYPE_EC_ORDER,
                    IsAdd = true,
                    AdjustmentMemo = order.FirstOrderNo,
                    OrderNo = order.OrderNo,
                    AdjustmentBonus = returnBonus,
                    OriginalBonus = originalBonus,
                    ResultBonus = resultBonus,
                    LatestUpdatedById = null,
                    LatestUpdatedOn = DateTime.Now
                };
                _bonusAdjustmentRecordRepository.Add(bonusadr);
                _bonusAdjustmentRecordRepository.SaveChanges();
                transactionUser.Commit();
                _logger.LogInformation($"{execDesc} end,userID:{user.Id}, user剩餘紅利點數:{user.AvailableBonus}");

                return true;
            }
            catch (Exception ex)
            {
                transactionUser.Rollback();
                _logger.LogError(ex, $"{execDesc}-發生錯誤");
                return false;
            }
        }

        private bool ReturnVoucher(Order order, User user, int returnVoucher)
        {
            string execDesc = "API-47返還購物金";
            using var transactionUser = _userRepository.BeginTransaction();
            try
            {
                if (user == null || order == null) { return false; }
                if (order.ErpIsReturn == true && order.ReturnVoucherTime.HasValue) { return false; }
                _logger.LogInformation($"{execDesc} check ,userID:{user.Id}, user剩餘購物金:{user.AvailableVoucher}");
                int originalVoucher = user.AvailableVoucher != null ? (int)user.AvailableVoucher : 0; //996
                int resultVoucher = originalVoucher + returnVoucher;//996+996
                user.AvailableVoucher = resultVoucher;

                // 退紅利
                // TODO 跨年份退貨/換貨要阻擋點數更新(紅利需要嗎?)
                Voucher_AdjustmentRecord voucheradr = new Voucher_AdjustmentRecord
                {
                    UserId = order.CustomerId,
                    AdjustmentTime = DateTime.Now,
                    AdjustmentSource = SimplConstants.VOUCHER_TYPE_EC_ORDER,
                    IsAdd = true,
                    AdjustmentMemo = order.FirstOrderNo,
                    OrderNo = order.OrderNo,
                    AdjustmentVoucher = returnVoucher,
                    OriginalVoucher = originalVoucher,
                    ResultVoucher = resultVoucher,
                    LatestUpdatedById = null,
                    LatestUpdatedOn = DateTime.Now
                };
                _voucherAdjustmentRecordRepository.Add(voucheradr);
                _voucherAdjustmentRecordRepository.SaveChanges();
                transactionUser.Commit();
                _logger.LogInformation($"{execDesc} end,userID:{user.Id}, user剩餘購物金:{user.AvailableVoucher}");

                return true;
            }
            catch (Exception ex)
            {
                transactionUser.Rollback();
                _logger.LogError(ex, $"{execDesc}-發生錯誤");
                return false;
            }
        }

        private bool IsValidMail(string mail)
        {
            string pattern = @"^((([A-Za-z]|\d|[!#\$%&’\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([A-Za-z]|\d|[!#\$%&’\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([A-Za-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([A-Za-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([A-Za-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([A-Za-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$";
            return Regex.IsMatch(mail, pattern);
        }

        public int UpdateReturnNote(Order returnOrder)
        {
            try
            {
                /**
              * 0 : 更新為EC成功
              * 1 : 已經更新過
              * 2 : 非EC且非NULL
              * -1 : 更新失敗
              */
                int result = default;
                if (string.IsNullOrEmpty(returnOrder.ReturnNote))
                {
                    returnOrder.ReturnNote = "EC";
                    _orderRepository.SaveChanges();
                    result = 0;
                }
                else if ("EC".Equals(returnOrder.ReturnNote))
                {
                    result = 1;
                }
                else
                {
                    result = 2;
                }
                return result;
            }
            catch (Exception e)
            {
                _logger.LogWarning(e, "更新退貨單發生錯誤");
                return -1;
            }
        }

        public int CheckParams(int updateresult, CheckEcSaleReturnDetail form, Order returnOrder, bool hasInvoice)
        {
            DateTime min = new DateTime(1900, 1, 1);
            if (form.RefundTime.HasValue)
            {
                // 有開立發票 兩個都沒傳
                if (hasInvoice && !form.AllowanceTime.HasValue && !form.InvalidTime.HasValue) { return -1; }
                // 有開立發票 兩個都有傳
                if (hasInvoice && form.AllowanceTime.HasValue && form.InvalidTime.HasValue) { return -1; }
                if (updateresult == 1 || updateresult == 0)
                {
                    if (form.RefundTime.Value == DateTime.MinValue) { return -1; }
                    if (hasInvoice && form.AllowanceTime.HasValue && form.AllowanceTime.Value == DateTime.MinValue) { return -1; }
                    if (hasInvoice && form.InvalidTime.HasValue && form.InvalidTime.Value == DateTime.MinValue) { return -1; }
                }
                else if (updateresult == 2)
                {
                    if ("ERP".Equals(returnOrder.ReturnNote))
                    {
                        if (returnOrder.RefundTime.HasValue && returnOrder.RefundTime.Value != form.RefundTime.Value) { return 1; }
                        if (hasInvoice && form.AllowanceTime.HasValue && returnOrder.ApplyAllowanceTime.HasValue && returnOrder.ApplyAllowanceTime != min && returnOrder.ApplyAllowanceTime != form.AllowanceTime.Value) { return 1; }
                        if (hasInvoice && form.InvalidTime.HasValue && returnOrder.InvalidTime.HasValue && returnOrder.InvalidTime != min && returnOrder.InvalidTime != form.InvalidTime.Value) { return 1; }
                    }
                }
                else if (updateresult == -1)
                {
                    return -1;
                }
                return 0;
            }
            else
            {
                return -1;
            }
        }

        public void ReturnMilitaryPoints(ref User u, int totalMilitaryPoint, ref int resultPoints, ref int originalPoints)
        {
            string execDesc = "退還點數";
            bool checkVersion = default;
            long userId = u.Id;
            DateTimeOffset now = DateTimeOffset.Now;
            while (!checkVersion)
            {
                _dbContext.Entry(u).State = EntityState.Detached;
                u = _dbContext.Users.Find(userId);
                int currentMilitaryPointVersion = u.MilitaryPointVersion;
                _logger.LogInformation($"{execDesc}確認點，UserId:{userId}，Version:{currentMilitaryPointVersion}");
                // 點數退還後，user點數
                originalPoints = u.AvailableMilitaryPoints ?? 0;
                resultPoints = originalPoints + totalMilitaryPoint;
                _logger.LogInformation($"開始更新使用者公費點數，UserId:{userId}，originalPoints:{originalPoints}");
                object[] paramItems = new object[]
                {
                            new SqlParameter("@militaryPointVersion", currentMilitaryPointVersion),
                            new SqlParameter("@userId", userId),
                            new SqlParameter("@resultPoints", resultPoints),
                            new SqlParameter("@newMilitaryPointVersion", currentMilitaryPointVersion +1),
                            new SqlParameter("@now", now),
                            new SqlParameter("@originalPoints", originalPoints)

                };
                int execResult = _dbContext.Database.ExecuteSqlRaw(
                        "update Core_User set AvailableMilitaryPoints = @resultPoints,MilitaryPointVersion = @newMilitaryPointVersion, LatestUpdatedOn = @now where MilitaryPointVersion = @militaryPointVersion and id = @userId and AvailableMilitaryPoints = @originalPoints"
                        , paramItems);
                _logger.LogInformation($"{execDesc}確認點，UserId:{userId}，使用者公費點數：{resultPoints}，當前交易版本{currentMilitaryPointVersion}，更新筆數:{execResult}");
                if (execResult != 0)
                {
                    checkVersion = true;
                    _logger.LogInformation("結束更新使用者公費點數");
                }
            }
        }

        #region 測試用方法

        public async Task<GetExtenalReturnOrderAPI20> TestApi20(EcOrderReturnViewModel form)
        {
            var order = await _orderRepository.Query().Where(x => x.OrderNo.Equals(form.EcOrderReturnNo)).FirstOrDefaultAsync();
            var detailList = _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToList();
            var bonusDetailList = _orderDiscountDetailrepository.Query().Where(x => x.OrderId == order.Id).ToList();

            // 使用 GroupJoin 方法實現 left join
            var joinedList = detailList.GroupJoin(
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
                    Bonus = bonusDetail.Select(bonusDetail => bonusDetail.Bonus).FirstOrDefault(),
                    DiscountPrice = bonusDetail.Select(bonusDetail => bonusDetail.DiscountPrice).FirstOrDefault()
                }
            );
            List<EcOrderReturnProductDetailList> allProducyDetail = new List<EcOrderReturnProductDetailList>();
            for (int i = 0; i < detailList.Count; i++)
            {
                EcOrderReturnProductDetailList productDetail = new EcOrderReturnProductDetailList();
                productDetail.OriginalOrderDetailNo = i + 1;
                productDetail.ProductBarCode = detailList[i].ProductBarCode;
                productDetail.ProductName = detailList[i].ProductName;
                productDetail.SalePrice = detailList[i].SalePrice;
                productDetail.ReturnQuantity = detailList[i].SaleQuantity;
                productDetail.ReturnDetailTotalPrice = detailList[i].DetailTotalPayment;
                productDetail.ReturnDetailTotalMilitaryPoints = detailList[i].DetailTotalMilitaryPoints;
                //productDetail.ReturnDetailBonus = bonusDetailList
                allProducyDetail.Add(productDetail);
            }

            var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();

            GetExtenalReturnOrderAPI20.InputData req = new GetExtenalReturnOrderAPI20.InputData();
            req.EcOrderReturnNo = form.EcOrderReturnNo;
            req.OrderReturnTime = order.CreatedOn;
            req.OriginalOrderNo = order.OriginalEcOrderNo;
            req.OrderNote = order.OrderNote;
            req.ReturnAndExchangeCount = 0;
            req.TotalPayment = order.TotalPayment;
            req.TotalMilitaryPoints = order.TotalMilitaryPoints;
            req.ReturnTotalProductAmount = detailList.Count;
            req.ShippingFeeOriginalPrice = order.ShippingFeeOriginalPrice;
            req.ShippingFeeDiscountPrice = order.ShippingFeeDiscountPrice;
            req.ShippingFee = order.ShippingFee;
            req.ReturnMethod = order.PaymentMethod;
            req.ReturnTime = order.PaymentTime;
            req.ReceiverName = order.ReceiverName;
            req.ReceiverMobile = order.ReceiverMobile;
            req.ReceiverAddress = order.ReceiverAddress;
            req.ReceiverAddressIsElevator = order.ReceiverAddressIsElevator;
            req.EcOrderReturnProductDetailList = allProducyDetail;
            req.MilitaryNumber = user.MilitaryNumber;
            req.Nickname = user.Nickname;

            GetExtenalReturnOrderAPI20 api20 = GetAPI20(SimplConstants.EC_API_KEY, SimplConstants.EC_SECRET, req);

            return api20;
        }


        #endregion 測試用方法
    }

}
