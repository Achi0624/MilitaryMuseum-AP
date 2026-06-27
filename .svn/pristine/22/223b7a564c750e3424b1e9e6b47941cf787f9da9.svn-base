using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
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
    public class MeasurementsOrderService : IMeasurementsOrderService
    {
        private readonly ILogger _logger;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepository;
        private readonly IRepository<UserClothingSize> _userClothingSizeRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<UserExClothingSize> _userExClothingSizeRepository;
        private readonly IRepository<OrdersClothingSize> _ordersClothingSizeRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;

        public MeasurementsOrderService(ILoggerFactory loggerFactory
            , IOrderNoticeService orderNoticeService
            , IRepository<Order> orderRepository
            , IRepository<OrderProductDetail> orderProductDetailRepository
            , IRepository<UserClothingSize> userClothingSizeRepository
            , IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository
            , IRepository<User> userRepository
            , IRepository<Product> productRepository
            , IRepository<UserExClothingSize> userExClothingSizeRepository
            , IRepository<OrdersClothingSize> ordersClothingSizeRepository
            , IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _orderNoticeService = orderNoticeService;
            _orderRepository = orderRepository;
            _orderProductDetailRepository = orderProductDetailRepository;
            _userClothingSizeRepository = userClothingSizeRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _userExClothingSizeRepository = userExClothingSizeRepository;
            _ordersClothingSizeRepository = ordersClothingSizeRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
        }

        /// <summary>
        /// 查詢[量身銷售訂單]預約資訊(含量身結果)
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public GetReservationMeasurementsOrder API27(GetReservationMeasurementsOrderViewModel form)
        {
            _logger.LogInformation($"API-27開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            GetReservationMeasurementsOrder gmo = new GetReservationMeasurementsOrder();
            List<Order> orders = _orderRepository
                        .Query()
                        .Where(x => x.ReservationTime <= form.ReservationDateEnd &&
                        x.ReservationTime >= form.ReservationDateStart &&
                        (x.TransactionType == 1 || x.TransactionType == 3) &&
                        x.OrderType == 2 && 
                        x.IsCurrentSize == false &&
                        x.MeasurementsStoreNo == form.MeasurementsStoreNo)
                        .ToList();
            if (orders.Count > 0)
            {
                List<MeasurementOrderList> measurementOrderList = new List<MeasurementOrderList>();
                for (int i = 0; i < orders.Count; i++)
                {
                    UserClothingSizeData ucz = null;
                    var md = _userClothingSizeRepository.Query().Where(x => x.UserId == orders[i].CustomerId).FirstOrDefault();
                    if (md != null)
                    {
                        ucz = new UserClothingSizeData()
                        {
                            Height = md.Height,
                            Weight = md.Weight,
                            Shoe = md.Shoe,
                            Head = md.Head,
                            Neck = md.Neck,
                            Sleeve = md.Sleeve,
                            Waist = md.Waist,
                            Hip = md.Hip,
                            Thigh = md.Thigh,
                            Inseam = md.Inseam,
                            LatestUpdateOn = md.LatestUpdateOn
                        };
                    }
                    var UserData = _userRepository.Query().Where(x => x.Id == orders[i].CustomerId).FirstOrDefault();
                    MeasurementOrderList MeasurementOrderItem = new MeasurementOrderList();
                    MeasurementOrderItem.EcOrder = orders[i].OrderNo;
                    MeasurementOrderItem.OrderTime = orders[i].CreatedOn;
                    MeasurementOrderItem.ReservationTime = orders[i].ReservationTime;
                    MeasurementOrderItem.IsMeasured = orders[i].IsMeasured;
                    MeasurementOrderItem.IsCancel = orders[i].OrderStatus == 100;
                    MeasurementOrderItem.MeasurementsTime = orders[i].MeasurementsTime;
                    MeasurementOrderItem.OrderNote = orders[i].OrderNote;
                    MeasurementOrderItem.MilitaryNumber = UserData != null ? UserData.MilitaryNumber : "";
                    MeasurementOrderItem.Nickname = UserData.Nickname;
                    MeasurementOrderItem.LatestMeasurementsData = ucz;
                    MeasurementOrderItem.LatestUpperMeasurementsData = md != null ? md.UpperMeasurementsData : null;
                    MeasurementOrderItem.LatestLowerMeasurementsData = md != null ? md.LowerMeasurementsData : null;
                    MeasurementOrderItem.LatestCoatMeasurementsData = md != null ? md.CoatMeasurementsData : null;
                    MeasurementOrderItem.LatestOtherMeasurementsData = md != null ? md.OtherMeasurementsData : null;
                    MeasurementOrderItem.MemberSex = UserData.Sex;
                    MeasurementOrderItem.OrderMeasrueType = orders[i].OrderMeasrueType;
                    MeasurementOrderItem.MeasurementsData = orders[i].MeasurementsData;
                    MeasurementOrderItem.UpperMeasurementsData = orders[i].UpperMeasurementsData;
                    MeasurementOrderItem.LowerMeasurementsData = orders[i].LowerMeasurementsData;
                    MeasurementOrderItem.CoatMeasurementsData = orders[i].CoatMeasurementsData;
                    MeasurementOrderItem.OtherMeasurementsData = orders[i].OtherMeasurementsData;
                    MeasurementOrderItem.MeasurementsDataConfirmStatus = orders[i].MeasurementsDataConfirmStatus;
                    MeasurementOrderItem.MeasurementsDataConfirmTime = orders[i].MeasurementsDataConfirmTime;
                    MeasurementOrderItem.TransactionType = orders[i].TransactionType;

                    //// 查會員套量身形資料 

                    //var utype2 = getUserMeasureData(orders[i].CustomerId, 2);
                    //MeasurementOrderItem.LatestUpperMeasurementsData = utype2 ?? null;

                    //var utype3 = getUserMeasureData(orders[i].CustomerId, 3);
                    //MeasurementOrderItem.LatestLowerMeasurementsData = utype3 ?? null;

                    //var utype4 = getUserMeasureData(orders[i].CustomerId, 4);
                    //MeasurementOrderItem.LatestCoatMeasurementsData = utype4 ?? null;

                    //var utype5 = getUserMeasureData(orders[i].CustomerId, 5);
                    //MeasurementOrderItem.LatestOtherMeasurementsData = utype5 ?? null;


                    //// 查訂單身形資料
                    //var otype2 = getOrderMeasureData(orders[i].Id, 2);
                    //MeasurementOrderItem.UpperMeasurementsData = otype2 ?? null;

                    //var otype3 = getOrderMeasureData(orders[i].Id, 3);
                    //MeasurementOrderItem.LowerMeasurementsData = otype3 ?? null;

                    //var otype4 = getOrderMeasureData(orders[i].Id, 4);
                    //MeasurementOrderItem.CoatMeasurementsData = otype4 ?? null;

                    //var otype5 = getOrderMeasureData(orders[i].Id, 5);
                    //MeasurementOrderItem.OtherMeasurementsData = otype5 ?? null;

                    //var detailList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == orders[i].Id).ToListAsync();
                    var detailList = _orderProductDetailRepository
                            .Query()
                            .Where(x => x.OrderId == orders[i].Id)
                            .GroupBy(x => new { x.DetailSortNo, x.ProductBarCode, x.ProductName, x.MeasurementsNote, x.OrderDetailNote })
                            .Select(group => new
                            {
                                group.Key.DetailSortNo,
                                group.Key.ProductBarCode,
                                group.Key.ProductName,
                                group.Key.MeasurementsNote,
                                group.Key.OrderDetailNote,
                                Count = group.Count()
                            })
                            .ToList();
                    List<MeasurementsOrderProductDetailList> allDetail = new List<MeasurementsOrderProductDetailList>();
                    for (int y = 0; y < detailList.Count; y++)
                    {
                        MeasurementsOrderProductDetailList productDetail = new MeasurementsOrderProductDetailList
                        {
                            OrderDetailNo = (int)detailList[y].DetailSortNo,
                            ProductBarCode = detailList[y].ProductBarCode,
                            ProductName = detailList[y].ProductName,
                            SaleQuantity = detailList[y].Count,
                            MeasrueType = _productRepository.Query().Where(x => x.BarCode == detailList[y].ProductBarCode).Select(x => x.MeasrueType).FirstOrDefault().ToString(),
                            MeasurementsNote = detailList[y].MeasurementsNote,
                            OrderDetailNote = detailList[y].OrderDetailNote
                        };

                        allDetail.Add(productDetail);
                    }
                    MeasurementOrderItem.measurementsOrderProductDetailLists = allDetail;
                    measurementOrderList.Add(MeasurementOrderItem);
                }

                gmo.Code = 200;
                gmo.Message = null;
                gmo.MeasurementsStoreNo = form.MeasurementsStoreNo;
                gmo.MeasurementsOrderDataCount = orders.Count;
                gmo.MeasurementOrderList = measurementOrderList;

                _logger.LogInformation("查詢成功", new { form });
                return gmo;
            }
            else
            {
                gmo.Code = 200;
                gmo.Message = "查無量身預約訂單";
                gmo.MeasurementsStoreNo = form.MeasurementsStoreNo;
                gmo.MeasurementsOrderDataCount = orders.Count;
                _logger.LogInformation($"{gmo.Message}", new { form });
                return gmo;
            }
        }

        /// <summary>
        /// [量身銷售訂單]量身結果回傳
        /// API-28
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<GetMeasurementsOrderResponse> API28(GetMeasuredResult form, Order order)
        {
            string exeDesc = "API-28 量身結果回傳";
            GetMeasurementsOrderResponse res = new GetMeasurementsOrderResponse();
            try
            {
                _logger.LogInformation($"{exeDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                //查詢門市資訊
                var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo.Equals(form.MeasurementsStoreNo)).FirstOrDefaultAsync();
                if (pc == null)
                {
                    res.Code = 708;
                    res.Message = "查無量身門市編號資料";
                    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                }

                //訂單DB查詢
                //var order = await _orderRepository.Query().Where(x => x.OrderNo.Equals(form.EcOrderNo)).FirstOrDefaultAsync();
                if (order == null)
                {
                    res.Code = 705;
                    res.Message = "查無[EC平台銷售訂單]編號資料";
                    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                }

                res.Order = order;

                if (order.MeasurementsStoreNo != form.MeasurementsStoreNo)
                {
                    res.Code = 709;
                    res.Message = "[EC平台銷售訂單]不屬於此量身門市";
                    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                }
                // MeasurementsDataConfirmStatus = 2 
                if (order.MeasurementsDataConfirmStatus == 2)
                {
                    res.Code = 702;
                    res.Message = "[量身銷售訂單]會員已確認量身數據，不允許重複傳送";
                    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                }

                // 名條訂單 isAccept 必填
                if (order.OrderMeasrueType == "5" && form.isAccept == null)
                {
                    res.Code = 994;
                    res.Message = "Request欄位未依照格式(不允許重複的欄位值重複 or 必傳欄位未傳 or 必填欄位為空或欄位值在定義範圍以外)。";
                    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                }

                // 判斷訂單狀態
                // 310
                if (order.OrderStatus == (int)OrderStatusExchange.PaymentReceived)
                {
                    res.Code = 751;
                    res.Message = $"{order.OrderNo}訂單狀態為已返修，不允許重複傳送";
                    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                }
                // 300
                if (order.OrderStatus == (int)OrderStatusExchange.Canceled)
                {
                    res.Code = 751;
                    res.Message = $"{order.OrderNo}訂單狀態為已取消，不允許重複傳送";
                    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                }

                //訂單商品明細查詢
                List<MeasurementsOrderProductDetail> mopd = form.MeasurementsOrderProductDetailList;
                var opdList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToListAsync();

                //if(mopd.Count != opdList.Count)
                //{
                //    res.Code = 753;
                //    res.Message = $"訂單商品資訊有多或少之問題，請重新確認";
                //    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                //    return res;
                //}

                foreach (var item in mopd)
                {
                    var productDetail = await _productRepository.Query().Where(x => x.BarCode == item.ProductBarCode).FirstOrDefaultAsync();

                    if (productDetail == null)
                    {
                        res.Code = 701;
                        res.Message = "查無[商品]條碼資料";
                        _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                        return res;
                    }
                    //if (!opdList.Any(opd => opd.ProductBarCode == item.ProductBarCode))
                    //{
                    //    res.Code = 752;
                    //    res.Message = $"商品條碼：{item.ProductBarCode}，不存在於此訂單";
                    //    _logger.LogWarning($"{exeDesc}結束，Message：{res.Message}");
                    //    return res;
                    //}
                }

                if (order.OrderMeasrueType == "5")
                {
                    // 是：為名條訂單，判斷 isAccept： true 受理 直接310，false 不受理 直接300
                    if (form.isAccept.Value)
                    {
                        //受理 訂單狀態(訂單主檔+明細)改為310 新增物流明細310 
                        // 訂單主檔
                        order.OrderStatus = (int)OrderStatusExchange.PaymentReceived;
                        order.LatestUpdatedOn = DateTime.Now;

                        // 訂單明細
                        //var opdList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToListAsync();
                        foreach (var opd in opdList)
                        {
                            opd.LogisticsStatusCode = (int)OrderStatusExchange.PaymentReceived;
                        }

                        // 訂單物流明細
                        _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                        {
                            OrderId = order.Id,
                            LogisticsStatusCode = (int)OrderStatusExchange.PaymentReceived,
                            LogisticsTime = form.MeasurementsTime.Value
                        });

                        await _orderLogisticsDetailRepository.SaveChangesAsync();
                        res.Code = 200;
                        res.Message = "[量身銷售訂單]量身結果成功接收";
                        _logger.LogInformation($"{exeDesc}結束，Message：{res.Message}");
                        return res;
                    }
                    else
                    {
                        //不受理 訂單狀態(訂單主檔+明細)改為300 新增物流明細300
                        // 訂單主檔
                        order.OrderStatus = (int)OrderStatusExchange.Canceled;
                        order.LatestUpdatedOn = DateTime.Now;

                        // 訂單明細
                        //var opdList = await _orderProductDetailRepository.Query().Where(x => x.OrderId == order.Id).ToListAsync();
                        foreach (var opd in opdList)
                        {
                            opd.LogisticsStatusCode = (int)OrderStatusExchange.Canceled;

                            var originalOpd = await _orderProductDetailRepository.Query().Where(x => x.Id == opd.OriginalOPDId).FirstOrDefaultAsync();
                            if (originalOpd != null)
                            {
                                originalOpd.IsReturn = false;
                                originalOpd.IsExchange = false;
                            }
                        }

                        // 訂單物流明細
                        _orderLogisticsDetailRepository.Add(new OrderLogisticsDetail
                        {
                            OrderId = order.Id,
                            LogisticsStatusCode = (int)OrderStatusExchange.Canceled,
                            LogisticsTime = form.MeasurementsTime.Value
                        });

                        await _orderLogisticsDetailRepository.SaveChangesAsync();
                        res.Code = 200;
                        res.Message = "[量身銷售訂單]量身結果成功接收";
                        _logger.LogInformation($"{exeDesc}結束，Message：{res.Message}");
                        return res;
                    }
                }
                else
                {
                    // 否：為一般量制訂單，照舊有的流程
                    #region 一般量制訂單
                    order.IsMeasured = true;
                    order.MeasurementsTime = DateTime.Now;
                    order.LatestUpdatedOn = DateTime.Now;
                    order.UpperMeasurementsData = form.UpperMeasurementsData;
                    order.LowerMeasurementsData = form.LowerMeasurementsData;
                    order.CoatMeasurementsData = form.CoatMeasurementsData;
                    order.OtherMeasurementsData = form.OtherMeasurementsData;
                    if (order.TransactionType == 3 && order.OrderType == 2)
                    {
                        order.FixMemo = form.FixMemo;
                    }

                    //身形資料DB查詢
                    var ucsr = await _userClothingSizeRepository.Query().Where(x => x.UserId == order.CustomerId).FirstOrDefaultAsync();
                    var md = form.MeasurementsData;
                    _logger.LogInformation($"{exeDesc}確認點，傳入一般的身型資料存入 order 訂單；參數:{JsonConvert.SerializeObject(form.MeasurementsData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    order.MeasurementsData = JsonConvert.SerializeObject(form.MeasurementsData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    if (ucsr != null)
                    {
                        ucsr.Height = md.Height;
                        ucsr.Weight = md.Weight;
                        ucsr.Shoe = md.Shoe;
                        ucsr.Head = md.Head;
                        ucsr.Neck = md.Neck;
                        ucsr.Sleeve = md.Sleeve;
                        ucsr.Waist = md.Waist;
                        ucsr.Hip = md.Hip;
                        ucsr.Thigh = md.Thigh;
                        ucsr.Inseam = md.Inseam;
                        ucsr.LatestUpdateOn = md.LatestUpdateOn;
                        ucsr.UpperMeasurementsData = form.UpperMeasurementsData;
                        ucsr.LowerMeasurementsData = form.LowerMeasurementsData;
                        ucsr.CoatMeasurementsData = form.CoatMeasurementsData;
                        ucsr.OtherMeasurementsData = form.OtherMeasurementsData;

                    }
                    else
                    {
                        UserClothingSize ucs = new UserClothingSize
                        {
                            UserId = order.CustomerId,
                            Height = md.Height,
                            Weight = md.Weight,
                            Shoe = md.Shoe,
                            Head = md.Head,
                            Neck = md.Neck,
                            Sleeve = md.Sleeve,
                            Waist = md.Waist,
                            Hip = md.Hip,
                            Thigh = md.Thigh,
                            Inseam = md.Inseam,
                            LatestUpdateOn = md.LatestUpdateOn,
                            UpperMeasurementsData = form.UpperMeasurementsData,
                            LowerMeasurementsData = form.LowerMeasurementsData,
                            CoatMeasurementsData = form.CoatMeasurementsData,
                            OtherMeasurementsData = form.OtherMeasurementsData
                        };
                        _userClothingSizeRepository.Add(ucs);
                    }

                    // 查會員套量身形資料
                    List<UserExClothingSize> userexcs = await _userExClothingSizeRepository.Query().Where(x => x.UserId == order.CustomerId).ToListAsync();
                    if (userexcs != null)
                    {
                        if (userexcs.Count() > 0)
                        {
                            foreach (var uecz in userexcs)
                            {
                                _userExClothingSizeRepository.Remove(uecz);
                            }
                        }
                    }
                    // 查訂單身形資料
                    var ocz = await _ordersClothingSizeRepository.Query().Where(x => x.OrderId == order.Id).ToListAsync();
                    if (ocz != null)
                    {
                        if (ocz.Count() > 0)
                        {
                            foreach (var o in ocz)
                            {
                                _ordersClothingSizeRepository.Remove(o);
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(form.UpperMeasurementsData))
                    {
                        var upper = JsonConvert.DeserializeObject<Dictionary<string, string>>(form.UpperMeasurementsData);
                        var upperList = upper
                        .Select(kv => new MeasuerData { MeasurementsKey = kv.Key, MeasurementsValue = kv.Value })
                        .ToList();
                        InsertClothingSize(order.CustomerId, order.Id, upperList, 2, form.MeasurementsStoreNo);
                    }

                    if (!string.IsNullOrEmpty(form.LowerMeasurementsData))
                    {
                        var lower = JsonConvert.DeserializeObject<Dictionary<string, string>>(form.LowerMeasurementsData);
                        var lowerList = lower
                        .Select(kv => new MeasuerData { MeasurementsKey = kv.Key, MeasurementsValue = kv.Value })
                        .ToList();
                        InsertClothingSize(order.CustomerId, order.Id, lowerList, 3, form.MeasurementsStoreNo);

                    }
                    if (!string.IsNullOrEmpty(form.CoatMeasurementsData))
                    {
                        var coat = JsonConvert.DeserializeObject<Dictionary<string, string>>(form.CoatMeasurementsData);
                        var coatList = coat
                        .Select(kv => new MeasuerData { MeasurementsKey = kv.Key, MeasurementsValue = kv.Value })
                        .ToList();
                        InsertClothingSize(order.CustomerId, order.Id, coatList, 4, form.MeasurementsStoreNo);
                    }
                    if (!string.IsNullOrEmpty(form.OtherMeasurementsData))
                    {
                        var other = JsonConvert.DeserializeObject<Dictionary<string, string>>(form.OtherMeasurementsData);
                        var otherList = other
                        .Select(kv => new MeasuerData { MeasurementsKey = kv.Key, MeasurementsValue = kv.Value })
                        .ToList();
                        InsertClothingSize(order.CustomerId, order.Id, otherList, 5, form.MeasurementsStoreNo);
                    }

                    //資料確認後 變更DB
                    //_userExClothingSizeRepository.SaveChanges();
                    //_ordersClothingSizeRepository.SaveChanges();
                    //_userClothingSizeRepository.SaveChanges();
                    _orderRepository.SaveChanges();
                    //_orderProductDetailRepository.SaveChanges();

                    OrderNoticeForm orderNoticeForm = new OrderNoticeForm
                    {
                        UserId = order.CustomerId,
                        OrderNo = order.OrderNo,
                        IsEmail = true,
                        IsPush = true,
                        IsRightNow = true,
                        IsSms = true,
                        ScheduledDate = DateTime.Now,
                        Class = 2
                    };

                    string message = "";
                    bool result = await _orderNoticeService.MeasureOrderNotice(orderNoticeForm);
                    if (result == true)
                    {
                        message = "寄送訊息成功。";
                    }
                    else
                    {
                        message = "寄送訊息失敗";
                    }
                    _logger.LogWarning($"{exeDesc}確認點，推播發送，Message：{message}");

                    res.Code = 200;
                    res.Message = "[量身銷售訂單]量身結果成功接收";
                    _logger.LogInformation($"{exeDesc}結束，Message：{res.Message}");
                    return res;
                    #endregion
                }
            }
            catch (Exception ex) 
            {
                if(order != null)
                {
                    OrderUpdateIsLocked(order, false);
                }
                _logger.LogError($"{exeDesc}，{ex.Message}");
                res.Code = 993;
                res.Message = "系統錯誤";
                return res;
            }
        }

        private void InsertClothingSize(long userId, long orderId, List<MeasuerData> data, int type, string store)
        {
            foreach (var d in data)
            {
                UserExClothingSize uecs = new UserExClothingSize
                {
                    UserId = userId,
                    OrderId = orderId,
                    MeasrueType = type,
                    Name = d.MeasurementsKey,
                    Value = d.MeasurementsValue,
                    StoreNo = store,
                    CreatedOn = DateTime.Now,
                    LatestUpdatedOn = DateTime.Now
                };
                OrdersClothingSize ocs = new OrdersClothingSize
                {
                    OrderId = orderId,
                    MeasrueType = type,
                    Name = d.MeasurementsKey,
                    Value = d.MeasurementsValue,
                    CreatedOn = DateTime.Now,
                    LatestUpdatedOn = DateTime.Now
                };
                _userExClothingSizeRepository.Add(uecs);
                _ordersClothingSizeRepository.Add(ocs);
            }
        }

        private List<MeasuerData> getUserMeasureData(long userId, int type)
        {
            var userex = _userExClothingSizeRepository.Query().Where(x => x.UserId == userId).ToList();
            if (userex != null || userex.Count() > 0)
            {
                var data = userex.Where(x => x.MeasrueType == type).Select(x => new MeasuerData
                {
                    MeasurementsKey = x.Name,
                    MeasurementsValue = x.Value
                }).ToList();

                return data;
            }
            else
            {
                return null;
            }
        }

        private List<MeasuerData> getOrderMeasureData(long orderId, int type)
        {
            var userex = _ordersClothingSizeRepository.Query().Where(x => x.OrderId == orderId).ToList();
            if (userex != null || userex.Count() > 0)
            {
                var data = userex.Where(x => x.MeasrueType == type).Select(x => new MeasuerData
                {
                    MeasurementsKey = x.Name,
                    MeasurementsValue = x.Value
                }).ToList();

                return data;
            }
            else
            {
                return null;
            }
        }

        public void OrderUpdateIsLocked(Order order, bool isLocked)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order), "order為null");
            }

            if (isLocked)
            {
                if (!order.IsLocked.HasValue || !order.IsLocked.Value)
                {
                    order.IsLocked = true;
                    _logger.LogInformation($"訂單編號:{order.OrderNo}, IsLocked更新為true");
                }
            }
            else
            {
                order.IsLocked = false;
                _logger.LogInformation($"訂單編號:{order.OrderNo}, IsLocked更新為false");
            }

            _orderRepository.SaveChanges();
        }

    }
}
