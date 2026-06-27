using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Api.Gax.ResourceNames;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.HPSF;
using NPOI.SS.Formula.PTG;
using Org.BouncyCastle.Asn1.X509;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Orders.Models;
using static SimplCommerce.Module.Core.Services.EcOrderLogisticsService.GetExtenalLogisticsStatusChangeAPI25;

namespace SimplCommerce.Module.Core.Services
{
    public class EcOrderLogisticsService : ERPApiService, IEcOrderLogisticsService
    {
        private readonly ILogger _logger;
        private readonly IRepository<Order> _orderRepo;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepo;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepo;
        private readonly IRepository<OrderLinePay> _orderLinepPayRepo;
        private readonly IRepository<OrderEcpay> _orderEcpayRepo;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IInvoiceService _invoiceService;
        private readonly IMediaService _mediaService;
        private readonly IConfiguration _configuration;
        private readonly IRepository<MessageSendLog> _messageSendLogRepo;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<OrderDiscountDetail> _orderDiscountDetailRepo;
        private readonly ICheckEcOrderReturnService _checkEcOrderReturnService;
        private readonly IExternalApiService _iExternalApiService;

        public EcOrderLogisticsService(ILoggerFactory loggerFactory, IConfiguration config
            , IRepository<Order> orderRepo
            , IRepository<OrderProductDetail> orderProductDetailRepo
            , IRepository<OrderLogisticsDetail> orderLogisticsDetailRepo
             , IRepository<OrderLinePay> orderLinepPayRepo
            , IRepository<OrderEcpay> orderEcpayRepo
            , IOrderNoticeService orderNoticeService
            , IInvoiceService invoiceService
            , IMediaService mediaService
           , IConfiguration configuration
            , IRepository<OrderDiscountDetail> orderDiscountDetailRepo
            , IRepository<MessageSendLog> messageSendLogRepo
            , ICheckEcOrderReturnService checkEcOrderReturnService
            , IExternalApiService iExternalApiService
            , IRepository<User> userRepo) : base(loggerFactory, config)
        {
            _logger = loggerFactory.CreateLogger<EcOrderLogisticsService>();
            _orderRepo = orderRepo;
            _orderProductDetailRepo = orderProductDetailRepo;
            _orderLogisticsDetailRepo = orderLogisticsDetailRepo;
            _orderLinepPayRepo = orderLinepPayRepo;
            _orderEcpayRepo = orderEcpayRepo;
            _orderNoticeService = orderNoticeService;
            _invoiceService = invoiceService;
            _mediaService = mediaService;
            _configuration = configuration;
            _messageSendLogRepo = messageSendLogRepo;
            _orderDiscountDetailRepo = orderDiscountDetailRepo;
            _userRepo = userRepo;
            _checkEcOrderReturnService = checkEcOrderReturnService;
            _iExternalApiService =iExternalApiService;
        }

        public class GetExtenalLogisticsStatusChangeAPI25 : Callable
        {
            /// <summary>
            /// 呼叫所需參數
            /// </summary>
            public class InputData
            {
                #region properties

                public DateTime LogisticsStatusChangeTimeStart { get; set; }
                public DateTime LogisticsStatusChangeTimeEnd { get; set; }

                #endregion
            }

            /// <summary>
            /// 回應參數物件
            /// </summary>
            public class OutputData
            {
                #region properties
                public int ResponseCode { get; set; }

                public int LogisticsStatusChangeDataCount { get; set; }

                public List<EcOrderLogisticsStatusChange> LogisticsStatusChangeList { get; set; }
                #endregion
            }

            public InputData Input { get; set; } = new InputData();
            public OutputData Output { get; private set; }

            public class API25Response
            {
                public int ResponseCode { get; set; }
                public string ResponseMsg { get; set; }

            }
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

        public async Task UpdateOrder(Order order)
        {
            await _orderRepo.SaveChangesAsync();
        }

        public async Task UpdateOrderProductDetail(OrderProductDetail order)
        {
            await _orderProductDetailRepo.SaveChangesAsync();
        }

        public async Task CreateOrderLogisticsDetail(OrderLogisticsDetail order)
        {
            using (var transaction = _orderLogisticsDetailRepo.BeginTransaction())
            {
                _orderLogisticsDetailRepo.Add(order);
                await _orderLogisticsDetailRepo.SaveChangesAsync();
                transaction.Commit();
            }
        }

        public async Task<LogisticsStatus> LogisticsStatusChange(EcOrderLogisticsStatusChange form)
        {
            LogisticsStatus res = new LogisticsStatus();
            OrderLogisticsDetail logisticsDetail = new OrderLogisticsDetail();
            DateTime logisticsStatusChangeTime = form.LogisticsStatusChangeTime;
            int logisticsStatusCode = form.LogisticsStatusCode;

            var order = await _orderRepo.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefaultAsync();
            if (order != null)
            {
                int originalStatus = -1;
                int newStatus = -1;
                int orderstatus = order.OrderStatus;
                bool picked = order.IsPicked.HasValue ? order.IsPicked.Value : false;
                bool isMeasureOrder = false;
                List<DeliveryProductDetail> deliveryList = form.DeliveryProductDetailList;
                if (order.OrderType == (int)OrderType.Measure || order.OrderType == (int)OrderType.NonMilitaryMeasure)
                {
                    isMeasureOrder = true;
                }

                #region 找上一狀態
                switch (logisticsStatusCode)
                {
                    // 一般訂單
                    case (int)OrderStatusSale.Picking:
                        newStatus = (int)OrderStatusSale.Picking;
                        originalStatus = (int)OrderStatusSale.PaymentReceived;
                        if (orderstatus == (int)OrderStatusSale.Picking)
                        {
                            orderstatus = (int)OrderStatusSale.PaymentReceived;
                        }
                        break;
                    case (int)OrderStatusSale.Shipped:
                        newStatus = (int)OrderStatusSale.Shipped;
                        originalStatus = (int)OrderStatusSale.Picking;
                        break;
                    case (int)OrderStatusSale.Arrived:
                        newStatus = (int)OrderStatusSale.Arrived;
                        originalStatus = (int)OrderStatusSale.Shipped;
                        break;
                    case (int)OrderStatusSale.Complete:
                        newStatus = (int)OrderStatusSale.Complete;
                        originalStatus = (int)OrderStatusSale.Arrived;
                        break;
                    case (int)OrderStatusSale.SendImage:
                        newStatus = (int)OrderStatusSale.SendImage;
                        originalStatus = (int)OrderStatusSale.Complete;
                        break;
                    // 退貨訂單
                    case (int)OrderStatusReturn.ReturnedWarehouse:
                        newStatus = (int)OrderStatusReturn.ReturnedWarehouse;
                        originalStatus = (int)OrderStatusReturn.Created;
                        break;
                    // 換貨/返修(返修單才有310)
                    case (int)OrderStatusExchange.PaymentReceived:
                        if (isMeasureOrder)
                        {
                            newStatus = (int)OrderStatusExchange.PaymentReceived;
                            originalStatus = (int)OrderStatusExchange.PendingPayment;
                        }
                        break;
                    case (int)OrderStatusExchange.Picking:
                        newStatus = (int)OrderStatusExchange.Picking;
                        if (isMeasureOrder)
                        {
                            originalStatus = (int)OrderStatusExchange.PaymentReceived;
                        }
                        else
                        {
                            originalStatus = (int)OrderStatusExchange.PendingPayment;
                        }
                        newStatus = (int)OrderStatusExchange.Picking;
                        break;
                    case (int)OrderStatusExchange.Shipped:
                        newStatus = (int)OrderStatusExchange.Shipped;
                        originalStatus = (int)OrderStatusExchange.Picking;
                        break;
                    // 返修單才有330
                    case (int)OrderStatusExchange.Arrived:
                        if (isMeasureOrder)
                        {
                            newStatus = (int)OrderStatusExchange.Arrived;
                            originalStatus = (int)OrderStatusExchange.Shipped;
                        }
                        break;
                    case (int)OrderStatusExchange.Complete:
                        if (isMeasureOrder)
                        {
                            originalStatus = (int)OrderStatusExchange.Arrived;
                        }
                        else
                        {
                            originalStatus = (int)OrderStatusExchange.Shipped;
                        }
                        newStatus = (int)OrderStatusExchange.Complete;
                        break;
                    // 換貨單才有396
                    case (int)OrderStatusExchange.ReturnedWarehouse:
                        if (isMeasureOrder == false)
                        {
                            newStatus = (int)OrderStatusExchange.ReturnedWarehouse;
                            originalStatus = (int)OrderStatusExchange.Complete;
                        }
                        break;
                }
                #endregion

                if (newStatus == -1)
                {
                    res.Code = 714;

                    #region 換貨物流變更
                    if (form.EcOrderNo.Contains(SimplConstants.ORDER_NUMBER_ECEXG))
                    {
                        logisticsStatusCode = ChangeExchangeCode(logisticsStatusCode);
                    }
                    #endregion

                    res.Message = "物流狀態" + logisticsStatusCode + "不存在此訂單的物流狀態，不允許更新";
                    return res;
                }

                //if (newStatus == (int)OrderStatusSale.Picking && order.TransactionType == (int)OrderTransactionType.Sale && order.PaymentMethod != (int)OrderPaymentMethod.None)
                //{
                //    var result = CheckPayment(order);
                //    if(result < 0)
                //    {
                //        OrderPaymentMethod payment = (OrderPaymentMethod)order.PaymentMethod;
                //        string paymentMethod = Enum.GetName(typeof(OrderPaymentMethod), payment);
                //        res.Code = 749;
                //        res.Message = $"訂單編號[{form.EcOrderNo}]查無付款成功紀錄，物流狀態不允許更新為{newStatus}，請先確認{paymentMethod}付款紀錄。";
                //        return res;
                //    }
                //}

                #region  宅配 120->190
                if (order.ShippingMethod == 2 && newStatus == (int)OrderStatusSale.Complete)
                {
                    originalStatus = 120;
                }
                else if (order.ShippingMethod == 2 && newStatus == (int)OrderStatusSale.Arrived)
                {
                    res.Code = 714;
                    res.Message = "物流狀態" + logisticsStatusCode + "不存在此訂單的物流狀態，不允許更新";
                    return res;
                }
                if (order.ShippingMethod == 1 && newStatus == (int)OrderStatusReturn.Complete)
                {
                    res.Code = 714;
                    res.Message = "物流狀態" + logisticsStatusCode + "不存在此訂單的物流狀態，不允許更新";
                    return res;
                }
                #endregion

                order.LatestUpdatedOn = DateTime.Now;

                //僅物流狀態為195，才判斷有無圖檔 by 張經理
                //if ( logisticsStatusCode == 195 || logisticsStatusCode == 345 )
                if (newStatus == 195)
                {
                    // 判斷是否有傳圖片
                    if (string.IsNullOrEmpty(form.DeliverySignatureImage))
                    {
                        res.Code = 710;
                        res.Message = "系統錯誤-簽收圖檔未傳送";
                        return res;
                    }
                }
                else
                {
                    List<OrderProductDetail> updatedProductDetails = new List<OrderProductDetail>();
                    List<int> code = new List<int>();
                    List<string> batchNo = new List<string>();
                    // 要更新數量金額的
                    List<OrderProductDetail> updatedQuantity = new List<OrderProductDetail>();
                    List<OrderProductDetail> updatedIsReturn = new List<OrderProductDetail>();
                    List<int> codeQ = new List<int>();
                    List<string> batchNoQ = new List<string>();
                    // 如果狀態是230
                    if (logisticsStatusCode == (int)OrderStatusReturn.ReturnedWarehouse)
                    {
                        #region 狀態是230
                        foreach (var deliveryProduct in deliveryList)
                        {
                            List<OrderProductDetail> productOrder = new List<OrderProductDetail>();
                            productOrder = _orderProductDetailRepo.Query()
                                .Where(x => x.OrderId == order.Id && x.ProductBarCode == deliveryProduct.ProductBarCode)
                                .ToList();

                            int count = 0;
                            if (newStatus != -1 && productOrder != null)
                            {
                                // 檢查更新數量
                                int check = 0;
                                // 確認傳進來的數量
                                int deliveryQ = 0;
                                //_logger.LogInformation($"---- originalStatus:{originalStatus}");
                                if (deliveryProduct.DeliveryQuantity == -1)
                                {
                                    deliveryQ = productOrder.Count;
                                    if (deliveryQ == 0)
                                    {
                                        res.Code = 701;
                                        res.Message = "BarCode不存在訂單資料內。";
                                        return res;
                                    }
                                    foreach (var item in productOrder)
                                    {
                                        //_logger.LogInformation($"---- item.LogisticsStatusCode:{item.LogisticsStatusCode}");
                                        if (item.LogisticsStatusCode == originalStatus)
                                        {
                                            updatedQuantity.Add(item);
                                            var updateOriOpd = _orderProductDetailRepo.Query().Where(x => x.Id == item.OriginalOPDId).FirstOrDefault();
                                            if (updateOriOpd != null)
                                            {
                                                updatedIsReturn.Add(updateOriOpd);
                                            }
                                            check++;
                                        }
                                        count++;
                                    }
                                    if (check == 0)
                                    {
                                        int neweStatusCount = productOrder.Where(x => x.LogisticsStatusCode == newStatus).Count();
                                        int oriStatus = productOrder.GroupBy(x => x.LogisticsStatusCode).Select(group => group.Key).FirstOrDefault();

                                        if (deliveryQ == neweStatusCount)
                                        {
                                            res.Code = 714;
                                            res.Message = $"商品[{deliveryProduct.ProductBarCode}]狀態為{oriStatus}，不允許更新為{newStatus}。";
                                            return res;
                                        }
                                        res.Code = 701;
                                        res.Message = "商品數量錯誤，無法更新物流狀態。";
                                        return res;
                                    }
                                }
                                else
                                {
                                    foreach (var item in productOrder)
                                    {
                                        //_logger.LogInformation($"---- item.LogisticsStatusCode:{item.LogisticsStatusCode}");
                                        deliveryQ = deliveryProduct.DeliveryQuantity;
                                        if (item.LogisticsStatusCode == originalStatus)
                                        {
                                            if (check < deliveryQ)
                                            {
                                                updatedProductDetails.Add(item);
                                                check++;
                                            }
                                            else
                                            {
                                                updatedQuantity.Add(item);
                                                var updateOriOpd = _orderProductDetailRepo.Query().Where(x => x.Id == item.OriginalOPDId).FirstOrDefault();
                                                if (updateOriOpd != null)
                                                {
                                                    updatedIsReturn.Add(updateOriOpd);
                                                }
                                                check++;
                                            }
                                        }
                                        count++;
                                    }
                                    if (count == 0)
                                    {
                                        res.Code = 701;
                                        res.Message = "BarCode不存在訂單資料內。";
                                        return res;
                                    }
                                    // 傳進來的數量大於可更新數量，錯誤
                                    if (check < deliveryQ)
                                    {
                                        // 可更新數量為0
                                        if (check == 0)
                                        {
                                            // 檢查傳進來的數量跟明細數量是否相等
                                            if (productOrder.Count == deliveryQ)
                                            {
                                                // 新狀態數量
                                                int neweStatusCount = productOrder.Where(x => x.LogisticsStatusCode == newStatus).Count();
                                                int oriStatus = productOrder.GroupBy(x => x.LogisticsStatusCode).Select(group => group.Key).FirstOrDefault();

                                                if (deliveryQ == neweStatusCount)
                                                {
                                                    res.Code = 714;
                                                    res.Message = $"商品[{deliveryProduct.ProductBarCode}]狀態為{oriStatus}，不允許更新為{newStatus}。";
                                                    return res;
                                                }
                                            }
                                        }
                                        res.Code = 701;
                                        res.Message = "商品數量錯誤，無法更新物流狀態。";
                                        return res;
                                    }
                                }
                            }
                        }


                        #endregion
                    }
                    else
                    {
                        foreach (var deliveryProduct in deliveryList)
                        {
                            bool enableUpdate = false;
                            List<OrderProductDetail> productOrder = new List<OrderProductDetail>();

                            productOrder = _orderProductDetailRepo.Query()
                                .Where(x => x.OrderId == order.Id && x.ProductBarCode == deliveryProduct.ProductBarCode && x.LogisticsStatusCode == originalStatus && (!x.IsReturn || x.LogisticsStatusCode == (int)OrderStatusSale.NoPickUpCanceled)).OrderBy(x => x.Id)
                                .ToList();
                            int enableToUpadate = productOrder.Count;
                            if (enableToUpadate < deliveryProduct.DeliveryQuantity)
                            {
                                res.Code = 701;
                                res.Message = $"商品[{deliveryProduct.ProductBarCode}]，狀態：{originalStatus}，數量：{enableToUpadate}，無法更新物流狀態。";
                                return res;
                            }
                            else if (enableToUpadate == 0)
                            {
                                res.Code = 701;
                                res.Message = $"商品[{deliveryProduct.ProductBarCode}]，狀態：{originalStatus}，數量：{enableToUpadate}，無法更新物流狀態。";
                                return res;
                            }
                            else
                            {
                                enableUpdate = true;
                            }

                            if (productOrder != null && enableUpdate)
                            {
                                updatedProductDetails.AddRange(productOrder.Take(deliveryProduct.DeliveryQuantity).ToList());
                            }
                        }

                    }
                    await _orderProductDetailRepo.SaveChangesAsync();


                    #region 更新訂單商品明細
                    updatedProductDetails.ForEach(x =>
                    {
                        x.LogisticsStatusCode = newStatus;
                        x.ProductBatchNumber = deliveryList.Where(d => d.ProductBarCode == x.ProductBarCode).Select(d => d.ProductBatchNumber).First();
                        if (newStatus == (int)OrderStatusSale.Picking || newStatus == (int)OrderStatusExchange.Picking)
                        {
                            x.PickingTime = logisticsStatusChangeTime;
                        }
                        else if (newStatus == (int)OrderStatusSale.Shipped || newStatus == (int)OrderStatusExchange.Shipped)
                        {
                            x.ShippingTime = logisticsStatusChangeTime;
                        }
                        else if (newStatus == (int)OrderStatusSale.Arrived || newStatus == (int)OrderStatusExchange.Arrived)
                        {
                            x.StoreArrivalTime = logisticsStatusChangeTime;
                        }
                        else if (newStatus == (int)OrderStatusSale.Complete || newStatus == (int)OrderStatusExchange.Complete)
                        {
                            x.PickupTime = logisticsStatusChangeTime;
                        }
                    });

                    // 更新未回倉的數量
                    if (updatedQuantity != null && updatedQuantity.Count > 0)
                    {
                        updatedQuantity.ForEach(x => {
                            x.SaleQuantity = 0;
                            x.DetailTotalMilitaryPoints = 0;
                            x.DetailTotalPayment = 0;
                            x.DetailTotalPrice = 0;
                            x.LogisticsStatusCode = newStatus;
                            x.ProductBatchNumber = deliveryList.Where(d => d.ProductBarCode == x.ProductBarCode).Select(d => d.ProductBatchNumber).First();
                        });
                        List<long> updateDiscountList = updatedQuantity.Select(x => x.Id).ToList();

                         _orderDiscountDetailRepo.Query().Where(x => x.OrderId == order.Id && updateDiscountList.Contains(x.OPDId)).ToList().ForEach(x => {
                            x.Bonus = 0;
                            x.DiscountPrice = 0;
                        });
                    }
                    #endregion

                    #region 更新原訂單商品明細isReturn
                    if (updatedIsReturn != null && updatedIsReturn.Count > 0)
                    {
                        updatedIsReturn.ForEach(x => {
                            if (!_checkEcOrderReturnService.CheckReturnAndExchangeOrderDetail(order.OriginalEcOrderNo, x.Id, x.ProductId,order.OrderNo))
                            {
                                x.IsReturn = false;
                                // 訂單商品狀態更新
                                if (x.LastLogisticsStatusCode.HasValue)
                                {
                                    x.LogisticsStatusCode = x.LastLogisticsStatusCode.Value;
                                }
                            }
                        });
                    }
                    #endregion

                    await _orderLogisticsDetailRepo.SaveChangesAsync();

                    #region 更新230，重新計算主單金額
                    if (logisticsStatusCode == (int)OrderStatusReturn.ReturnedWarehouse)
                    {
                        var opd = _orderProductDetailRepo.Query().Where(x => x.OrderId == order.Id).ToList().GroupBy(x => x.OrderId).Select(group => new OrderProductDetail
                        {
                            OrderId = group.Key,
                            DetailTotalMilitaryPoints = group.Sum(x => Math.Abs(x.DetailTotalMilitaryPoints)),
                            DetailTotalPayment = group.Sum(x => Math.Abs(x.DetailTotalPayment)),
                            DetailTotalPrice = group.Sum(x => Math.Abs(x.DetailTotalPrice))
                        }).FirstOrDefault();
                        var odd = _orderDiscountDetailRepo.Query().Where(x => x.OrderId == order.Id).ToList().GroupBy(x => x.OrderId).Select(group => new 
                        {
                            OrderId = group.Key,
                            Bonus = group.Sum(x => Math.Abs(x.Bonus)),
                            DiscountPrice = group.Sum(x => Math.Abs(x.DiscountPrice)),
                            VoucherDiscountPrice = group.Where(x => x.DiscountType == DiscountType.DISCOUNTTYPE_VOUCHER).Sum(x => Math.Abs(x.DiscountPrice)),
                            BonusDiscountPrice = group.Where(x => x.DiscountType == DiscountType.DISCOUNTTYPE_BONUS).Sum(x => Math.Abs(x.DiscountPrice))
                        }).FirstOrDefault();
                        
                        order.TotalPayment = opd.DetailTotalPayment * -1;
                        order.TotalMilitaryPoints = opd.DetailTotalMilitaryPoints * -1;
                        order.TotalProductAmount = opd.DetailTotalPrice * -1;
                        if (odd == null) 
                        {
                            order.TotalBonusDiscountPrice =0;
                            order.TotalVoucherDiscountPrice = 0;
                            order.TotalDiscountPrice = 0;
                        } 
                        else
                        {
                            order.TotalBonusDiscountPrice = odd.BonusDiscountPrice * -1;
                            order.TotalVoucherDiscountPrice = odd.VoucherDiscountPrice * -1;
                            order.TotalDiscountPrice = odd.DiscountPrice * -1;
                        }

                    }
                    #endregion

                    #region 檢查訂單商品明細是否所有商品都大於等於新物流狀態
                    var checkProductOrder = _orderProductDetailRepo.Query()
                          .Where(x => x.OrderId == order.Id && (!x.IsReturn || x.LogisticsStatusCode == (int)OrderStatusSale.NoPickUpCanceled))
                          .All(x => x.LogisticsStatusCode >= newStatus);
                    // 如果物流狀態為115/315
                    if (newStatus == (int)OrderStatusSale.Picking || newStatus == (int)OrderStatusExchange.Picking)
                    {
                        //訂單狀態不管是否所有訂單明細都是同一狀態都改115
                        order.OrderStatus = newStatus;
                        order.IsPicked = true;
                        if (checkProductOrder)
                        {
                            logisticsStatusCode = newStatus;
                        }
                        else
                        {
                            // 非所有訂單商品明細都是同一狀態則物流狀態明細+1
                            logisticsStatusCode = newStatus + 1;
                        }
                    }
                    else
                    {
                        if (checkProductOrder)
                        {
                            order.OrderStatus = newStatus;
                            #region 新狀態為230
                            if (newStatus == (int)OrderStatusReturn.ReturnedWarehouse)
                            {
                                var oriOrder = _orderRepo.Query().Where(x => x.OrderNo == order.OriginalEcOrderNo).FirstOrDefault();
                                if (oriOrder != null)
                                {
                                    var oriOpd = _orderProductDetailRepo.Query().Where(x => x.OrderId == oriOrder.Id).ToList();
                                    var orderStatusSale = Enum.GetValues(typeof(OrderStatusSale)).Cast<int>().ToList();
                                    int[] unavailableStatus = new int[] { (int)OrderStatusSale.Canceled, (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentFailed, (int)OrderStatusSale.NoPickUpCanceled };
                                    var selectOrderStatus = oriOpd.Where(x => !unavailableStatus.Contains(x.LogisticsStatusCode) && !x.IsReturn).Select(x => x.LogisticsStatusCode);
                                    int minOrderStatus = selectOrderStatus.Any() ? selectOrderStatus.Min() : 0;
                                    if (minOrderStatus != 0 && orderStatusSale.Contains(minOrderStatus))
                                    {
                                        oriOrder.OrderStatus = minOrderStatus == (int)OrderStatusSale.PaymentReceived ? (oriOrder.IsPicked.HasValue ? (oriOrder.IsPicked.Value ? (int)OrderStatusSale.Picking : minOrderStatus) : minOrderStatus) : minOrderStatus;
                                    }
                                    if (oriOrder.IsPicked.HasValue && oriOrder.IsPicked.Value)
                                    {
                                        var old = _orderLogisticsDetailRepo.Query().Where(x => x.OrderId == oriOrder.Id).ToList();
                                        await _iExternalApiService.UpdateLogistics(oriOpd, old);
                                    }
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            // 非所有訂單商品明細都是同一狀態則物流狀態明細+1
                            logisticsStatusCode = newStatus + 1;
                        }
                    }
                    #endregion
                }

                DateTime now = DateTime.Now;
                string filename = form.EcOrderNo + now.ToString("yyyyMMddHHmmss") + ".png";
                //DEMO 跳過圖檔字串若為null時，將檔名變為null
                if (string.IsNullOrEmpty(form.DeliverySignatureImage))
                {
                    filename = null;
                }

                // 存訂單物流明細
                logisticsDetail.OrderId = order.Id;
                logisticsDetail.LogisticsTime = logisticsStatusChangeTime;
                logisticsDetail.LogisticsTrackingNumber = form.LogisticsTrackingNumber;
                logisticsDetail.LogisticsStatusCode = logisticsStatusCode;
                logisticsDetail.PartDeliveryReason = form.PartDeliveryReason;
                logisticsDetail.DeliverySignatureImage = filename;
                await CreateOrderLogisticsDetail(logisticsDetail);

                if (order.TransactionType == (int)OrderTransactionType.Sale)
                {
                    await _iExternalApiService.UpdateOrderLogisticsDetail(order.Id, order.OrderStatus);
                }

                #region 若簽收圖檔為null 不產生檔案
                if (!string.IsNullOrEmpty(form.DeliverySignatureImage))
                {
                    byte[] base64Img = Convert.FromBase64String(form.DeliverySignatureImage);
                    Stream stream = new MemoryStream(base64Img);
                    await _mediaService.SaveMediaAsync(stream, filename, "image/png", "logisticsImg");
                }
                #endregion

                // 更新訂單
                await UpdateOrder(order);

                #region 物流狀態120(出貨)，且訂單發票金額不為0才開發票
                if (newStatus == (int)OrderStatusSale.Shipped && order.InvoiceAmount != 0 && order.InvoiceType.HasValue && order.PaymentMethod > 0 && order.PaymentMethod < 5 && string.IsNullOrEmpty(order.InvoiceNo))
                {
                    // 訂單發票金額不為0才開發票
                    if (order.InvoiceType.Value != 0)
                    {
                        var user = _userRepo.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                        var detail = await _orderProductDetailRepo.Query().Where(x => x.OrderId == order.Id).ToListAsync();
                        var logistics = await _orderLogisticsDetailRepo.Query().Where(x => x.OrderId == order.Id && (x.LogisticsStatusCode == (int)OrderStatusSale.Shipped || x.LogisticsStatusCode == (int)OrderStatusSale.ShippedPart)).OrderByDescending(x => x.LogisticsTime).FirstOrDefaultAsync();
                        if (logistics != null && user != null && detail.Count() > 0)
                        {
                            var invoice = await _invoiceService.SendInvoice(order, detail, user);
                            if (invoice.Success)
                            {
                                _logger.LogInformation($"API-24, OrderNo:{order.OrderNo}, SendInvoice success: {invoice.Value}.");
                            }
                            else
                            {
                                _logger.LogWarning($"API-24, OrderNo:{order.OrderNo}, SendInvoice fail: {invoice.Value}.");
                            }
                        }
                    }
                }
                #endregion

                #region 傳送到貨通知 & 已取貨通知
                if (newStatus == (int)OrderStatusSale.Arrived)
                {
                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm();
                    orderNoticeForm.UserId = order.CustomerId;
                    orderNoticeForm.OrderNo = order.OrderNo;
                    orderNoticeForm.Class = 1;
                    orderNoticeForm.IsPush = true;
                    orderNoticeForm.IsSms = true;
                    orderNoticeForm.IsEmail = true;
                    orderNoticeForm.IsRightNow = true;
                    orderNoticeForm.ScheduledDate = DateTime.Now;

                    bool result = await _orderNoticeService.OrderNotice(orderNoticeForm);
                    if (result)
                    {
                        _logger.LogInformation("OrderNotice success");
                    }
                    else
                    {
                        _logger.LogWarning("OrderNotice fail");
                    }
                }
                else if (newStatus == (int)OrderStatusSale.Complete)
                {
                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm();
                    orderNoticeForm.UserId = order.CustomerId;
                    orderNoticeForm.OrderNo = order.OrderNo;
                    orderNoticeForm.Class = 11;
                    orderNoticeForm.IsPush = true;
                    orderNoticeForm.IsSms = false;
                    orderNoticeForm.IsEmail = false;
                    orderNoticeForm.IsRightNow = false;
                    orderNoticeForm.ScheduledDate = DateTime.Now.AddDays(7);

                    bool result = await _orderNoticeService.OrderNotice(orderNoticeForm);
                    if (result)
                    {
                        _logger.LogInformation("OrderNotice success");
                    }
                    else
                    {
                        _logger.LogWarning("OrderNotice fail");
                    }
                }
                else if (logisticsStatusCode == (int)OrderStatusExchange.Arrived)
                {
                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm();
                    orderNoticeForm.UserId = order.CustomerId;
                    orderNoticeForm.OrderNo = order.OrderNo;
                    orderNoticeForm.Class = 1;
                    orderNoticeForm.IsPush = true;
                    orderNoticeForm.IsSms = true;
                    orderNoticeForm.IsEmail = true;
                    orderNoticeForm.IsRightNow = true;
                    orderNoticeForm.ScheduledDate = DateTime.Now;

                    bool result = await _orderNoticeService.OrderNotice(orderNoticeForm);
                    if (result)
                    {
                        _logger.LogInformation("OrderNotice success");
                    }
                    else
                    {
                        _logger.LogWarning("OrderNotice fail");
                    }
                }
                else if (logisticsStatusCode == (int)OrderStatusExchange.Complete)
                {
                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm();
                    orderNoticeForm.UserId = order.CustomerId;
                    orderNoticeForm.OrderNo = order.OrderNo;
                    if (order.ShippingMethod == 1)
                    {
                        orderNoticeForm.Class = 7;
                    }
                    else if (order.ShippingMethod == 2)
                    {
                        orderNoticeForm.Class = 8;
                    }
                    orderNoticeForm.IsPush = true;
                    orderNoticeForm.IsSms = true;
                    orderNoticeForm.IsEmail = true;
                    orderNoticeForm.IsRightNow = true;
                    orderNoticeForm.ScheduledDate = DateTime.Now;
                    bool result = await _orderNoticeService.OrderNotice(orderNoticeForm);
                    if (result)
                    {
                        _logger.LogInformation("OrderNotice success");
                    }
                    else
                    {
                        _logger.LogWarning("OrderNotice fail");
                    }
                }
                #endregion

            }
            else
            {
                res.Code = 705;
                res.Message = "查無[EC平台銷售訂單]編號資料";
                return res;
            }

            res.Code = 200;
            res.Message = "[生活ERP]回傳資料成功取得";
            return res;
        }

        public Task<LogisticsStatus> CheckLogisticsStatus(EcOrderLogisticsStatusChange form)
        {
            LogisticsStatus res = new LogisticsStatus();
            var order = _orderRepo.Query().Where(x => x.OrderNo == form.EcOrderNo).FirstOrDefault();
            if (order != null)
            {

                var detail = _orderLogisticsDetailRepo.Query().Where(x => x.OrderId == order.Id).ToList();
                detail = detail.Where(x => x.LogisticsTime == form.LogisticsStatusChangeTime && (x.LogisticsStatusCode == form.LogisticsStatusCode || x.LogisticsStatusCode == (form.LogisticsStatusCode + 1)) && x.LogisticsTrackingNumber == form.LogisticsTrackingNumber).ToList();

                if (detail.Count > 0)
                {
                    res.HasStatusCode = true;
                    res.Code = 702;
                    res.Message = "物流狀態已更新，資料重複傳送";
                }
                else
                {
                    res.HasStatusCode = false;
                    res.Code = 0;
                }
            }
            else
            {
                res.HasStatusCode = true;
                res.Code = 705;
                res.Message = "查無[EC平台銷售訂單]編號資料";
            }

            return Task.FromResult(res);
        }

        public async Task<GetExtenalLogisticsStatusChangeAPI25.API25Response> GetAPI25(string apiKey, string secret, CheckEcOrderLogisticsStatusChange req)
        {
            API25Response res = new API25Response();
            string execDesc = "呼叫外部API[[EC平台銷售訂單]/[EC平台退貨訂單]/[EC平台換貨訂單]物流狀態變更]";
            try
            {
                GetExtenalLogisticsStatusChangeAPI25 o = new GetExtenalLogisticsStatusChangeAPI25();
                o.Input.LogisticsStatusChangeTimeStart = req.LogisticsStatusChangeTimeStart;
                o.Input.LogisticsStatusChangeTimeEnd = req.LogisticsStatusChangeTimeEnd;

                _logger.LogInformation($"{execDesc}:請求", new { o.Input });
                Call(apiKey, secret, o);
                _logger.LogInformation($"{execDesc}:回應", new { o.Output });
                try
                {
                    if (o.Output.ResponseCode == 200)
                    {
                        foreach (var item in o.Output.LogisticsStatusChangeList)
                        {
                            if (!string.IsNullOrEmpty(item.EcOrderNo) && item.LogisticsStatusChangeTime > req.LogisticsStatusChangeTimeStart && item.LogisticsStatusChangeTime < req.LogisticsStatusChangeTimeEnd && item.DeliveryProductDetailList != null)
                            {
                                foreach (var detail in item.DeliveryProductDetailList)
                                {
                                    if (!string.IsNullOrEmpty(detail.ProductBarCode) && !string.IsNullOrEmpty(detail.ProductName))
                                    {
                                        var check = await CheckLogisticsStatus(item);
                                        if (!(bool)check.HasStatusCode)
                                        {
                                            var statusChange = await LogisticsStatusChange(item);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    res.ResponseCode = 200;
                    return res;
                }
                catch (Exception ex)
                {
                    res.ResponseCode = 993;
                    res.ResponseMsg = "系統錯誤-資料庫無回應";
                    _logger.LogError("錯誤訊息" + ex);
                    _logger.LogError(res.ResponseMsg, new { o.Output });
                    return res;
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "呼叫外部API發生錯誤");
                return null;
            }
        }

        private int ChangeExchangeCode(int logisticsStatusCode)
        {
            switch (logisticsStatusCode)
            {
                case (int)OrderStatusExchange.Picking:
                    logisticsStatusCode = 115;
                    break;
                case (int)OrderStatusExchange.Shipped:
                    logisticsStatusCode = 120;
                    break;
                case (int)OrderStatusExchange.Arrived:
                    logisticsStatusCode = 130;
                    break;
                case (int)OrderStatusExchange.Complete:
                    logisticsStatusCode = 190;
                    break;
                case (int)OrderStatusExchange.ReturnedWarehouse:
                    logisticsStatusCode = 196;
                    break;
            }
            return logisticsStatusCode;
        }

        private int CheckPayment(Order order)
        {
            string execDesc = "檢查付款";
            try
            {
                if (order == null) { return -3; }
                int paymentAmount = (int)(order.InvoiceAmount.HasValue ? order.InvoiceAmount.Value : 0);

                #region LinePay付款檢查
                if (order.PaymentMethod == (int)OrderPaymentMethod.LinePay)
                {
                    var linepay = _orderLinepPayRepo.Query().Where(x => x.OrderId == order.Id && x.Status == 5).FirstOrDefault();
                    if (linepay != null)
                    {
                        var checkpayment = JsonConvert.DeserializeObject<LinePayJson>(linepay.ConfirmRequestJson);
                        if (checkpayment.amount == paymentAmount)
                        {
                            return 1;
                        }
                        else
                        {
                            // 傳mail
                            bool sendMail = SendMessage(order, 1);
                            _logger.LogInformation($"付款紀錄有問題建立通知訊息{(sendMail ? "成功" : "失敗")}");
                            return -1;
                        }
                    }
                    else
                    {
                        // 傳mail
                        bool sendMail = SendMessage(order, 2);
                        _logger.LogInformation($"付款紀錄有問題建立通知訊息{(sendMail ? "成功" : "失敗")}");
                        return -2;
                    }
                }
                #endregion

                #region Ecpay付款檢查
                if (order.PaymentMethod == (int)OrderPaymentMethod.EcPay)
                {
                    var ecpay = _orderEcpayRepo.Query().Where(x => x.OrderId == order.Id && x.Status == 1).FirstOrDefault();
                    if (ecpay != null)
                    {
                        if (ecpay.CreditAmount == paymentAmount)
                        {
                            return 1;
                        }
                        else
                        {
                            // 傳mail
                            bool sendMail = SendMessage(order, 1);
                            _logger.LogInformation($"付款紀錄有問題建立通知訊息{(sendMail ? "成功" : "失敗")}");
                            return -1;
                        }
                    }
                    else
                    {
                        // 傳mail
                        bool sendMail = SendMessage(order, 2);
                        _logger.LogInformation($"付款紀錄有問題建立通知訊息{(sendMail ? "成功" : "失敗")}");
                        return -2;
                    }
                }
                #endregion

                return 0;
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"{execDesc} - 發生錯誤");
                return -3;
            }
        }

        private bool SendMessage(Order order, int type)
        {
            string execDesc = "API-24 檢查付款金額-發送通知";
            try
            {
                string notifyEmailF = _configuration["config:WHNotifyEmailF"];
                List<string> mailList = notifyEmailF.Split(',').ToList();
                List<MessageSendLog> mslList = new List<MessageSendLog>();
                string typeName = string.Empty;
                OrderPaymentMethod payment = (OrderPaymentMethod)order.PaymentMethod;
                string paymentMethod = Enum.GetName(typeof(OrderPaymentMethod), payment);
                string errorContent = string.Empty;
                switch (type)
                {
                    case 1:
                        errorContent = "訂單金額與付款金額不符";
                        break;
                    case 2:
                        errorContent = "查無成功付款紀錄";
                        break;
                }

                for (int i = 0; i < mailList.Count; i++)
                {
                    MessageSendLog msl = new MessageSendLog();
                    msl.IsPush = false;
                    msl.IsSms = false;
                    msl.IsEmail = true;
                    msl.IsHtml = true;
                    msl.Title = $"訂單編號[{order.OrderNo}]-{errorContent}";
                    msl.Content = $"<div>【訂單資訊】<br>訂單編號：{order.OrderNo}<br>訂單自費金額：{order.TotalPayment}<br>運費：{order.ShippingFee} <br>付款方式：{paymentMethod}</div>";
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

        //public bool UpdateOriginalOrderStatus (Order returnOrder)
        //{
        //    var oriOrder = _orderRepo.Query().Where(x => x.OrderNo == returnOrder.OriginalEcOrderNo).FirstOrDefault();
        //    var opd = _orderProductDetailRepo.Query().Where(x => x.OrderId == oriOrder.Id).ToList();
        //    var rtnOpd = _orderProductDetailRepo.Query().Where(x => x.OrderId == returnOrder.Id).ToList();
        //    bool sameQty = opd.Sum(x =>x.SaleQuantity) == rtnOpd.Sum(x =>x.SaleQuantity);
        //    bool allReturn = opd.All(x => (x.IsReturn || x.LogisticsStatusCode == (int)OrderStatusSale.NoPickUpCanceled);
        //    if (oriOrder.OrderStatus != (int)OrderStatusSale.Complete)
        //    {

        //    }

        //    oriOrder.LastOrderStatus = oriOrder.OrderStatus;
        //    if (allReturn)
        //    {
        //        oriOrder.OrderStatus = (int)OrderStatusSale.NoPickUpCanceled;
        //    }
        //    else
        //    {
        //        var orderStatusSale = Enum.GetValues(typeof(OrderStatusSale)).Cast<int>().ToList();
        //        int[] unavailableStatus = new int[] { (int)OrderStatusSale.Canceled, (int)OrderStatusSale.PendingPayment, (int)OrderStatusSale.PaymentReceived, (int)OrderStatusSale.NoPickUpCanceled };
        //        int minOrderStatus = opd.Where(x => !unavailableStatus.Contains(x.LogisticsStatusCode)).Min(x => x.LogisticsStatusCode);
        //        if (minOrderStatus != 0 && orderStatusSale.Contains(minOrderStatus))
        //        {
        //            oriOrder.OrderStatus = minOrderStatus;
        //        }
        //    }
        //}
    }
}
