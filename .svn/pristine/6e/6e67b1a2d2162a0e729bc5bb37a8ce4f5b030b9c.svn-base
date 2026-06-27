using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using MathNet.Numerics.Providers.LinearAlgebra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.DDF;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Services
{
    public class OrderNoticeService : IOrderNoticeService
    {
        private readonly ILogger _logger;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<ApiToken> _apiTokenRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderAgent> _orderAgentRepository;
        private readonly IRepository<OrderLogisticsDetail> _orderLogisticsDetailRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<ReservationSetting> _ReservationSettingRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;

        public OrderNoticeService(ILoggerFactory loggerFactory
            , IRepository<ApiToken> apiTokenRepository
            , IRepository<MessageSendLog> MessageSendLog
            , IRepository<Order> orderRepository
            , IRepository<OrderAgent> orderAgentRepository
            , IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository
            , IRepository<User> userRepository
            , IRepository<ReservationSetting> ReservationSettingRepository
            , IRepository<OrderLogisticsDetail> orderLogisticsDetailRepository
            , IRepository<SendMessageConfig> sendMessageConfigRepository)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _messageSendLogRepository = MessageSendLog;
            _orderRepository = orderRepository;
            _orderAgentRepository = orderAgentRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _userRepository = userRepository;
            _apiTokenRepository = apiTokenRepository;
            _ReservationSettingRepository = ReservationSettingRepository;
            _orderLogisticsDetailRepository = orderLogisticsDetailRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
        }

        //丟一個會員apiToken查詢出會員
        public GetUserForm GetUser(string token)
        {
            var res = new Dictionary<string, object>();
            var form = new GetUserForm();
            if (!string.IsNullOrEmpty(token) && token.Length < 50)
            {
                var t = _apiTokenRepository.Query().Where(x => x.Token == token.ToUpper() && x.ExpiredDate > DateTime.Now).FirstOrDefault();
                if (t != null)
                {
                    var u = _userRepository.Query().Where(x => x.Id == t.UserId).FirstOrDefault();
                    if (u != null)
                    {
                        form.Success = true;
                        form.User = u;
                    }
                    else
                    {
                        form.Success = false;
                        form.Message = "Api Token錯誤。";
                    }
                }
                else
                {
                    form.Success = false;
                    form.Message = "Api Token錯誤。";
                }
            }
            else
            {
                form.Success = false;
                form.Message = "Api Token錯誤。";
            }
            return form;
        }

        /// <summary>
        /// 訂單通知
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<bool> OrderNotice(OrderNoticeForm form)
        {
            string execDesc = "寫入推播";
            bool allowReturn = false;
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            try
            {
                var user = await _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefaultAsync();
                //var OrderData = (from order in _orderRepository.Query()
                //                 where order.OrderNo == form.OrderNo
                //                 join channel in _physicalChannelRepository.Query() on form.Class == 1 ? order.StoreNo : order.StoreNo equals channel.StoreNo
                //                 select new { Order = order, Channel = channel })
                //           .FirstOrDefault();

                var OrderData = await _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefaultAsync();
                var OrderAgent = await _orderAgentRepository.Query().Where(x => x.OrderId == OrderData.Id && x.IsDelete == false && x.Status == 2).FirstOrDefaultAsync();

                var pcOrderData = await _physicalChannelRepository.Query().Where(x => x.StoreNo == OrderData.StoreNo).FirstOrDefaultAsync();
                string verifyPoint = OrderData != null ? JsonConvert.SerializeObject(OrderData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }) : "is null";
                _logger.LogInformation($"{execDesc}確認點；OrderData :{verifyPoint}");
                if (OrderData != null)
                {
                    bool isPush = form.IsPush;//true
                    bool isSms = form.IsSms;//true
                    bool isEmail = form.IsEmail;//true
                    var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.ORDER_NOTICE)).FirstOrDefaultAsync();
                    if (config != null)
                    {
                        isPush = config.IsPush;
                        isSms = config.IsSms;
                        isEmail = config.IsEmail;
                    }
                    var messageLog = new MessageSendLog
                    {
                        Type = 3,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        UserId = user.Id,
                        IsPush = isPush,
                        IsSms = isSms,
                        IsEmail = isEmail,
                        IsRightNow = form.IsRightNow,
                        ScheduledDate = form.ScheduledDate,
                        CreatedOn = DateTime.Now,
                        AppNoticeUrl = $"/member/order/detail?orderNo={OrderData.OrderNo}",
                        ClickUrl = $"/member/order/detail?orderNo={OrderData.OrderNo}"
                    };

                    bool hasAgent = false;
                    string agentNickname = string.Empty;
                    var agentMessageLog = new MessageSendLog();
                    if (OrderAgent != null)
                    {
                        var agent = await _userRepository.Query().Where(x => x.Id == OrderAgent.AgentId).FirstOrDefaultAsync();
                        if (agent != null)
                        {
                            agentNickname = agent.Nickname;

                            agentMessageLog.Type = 3;
                            agentMessageLog.Email = agent.Email;
                            agentMessageLog.PhoneNumber = agent.PhoneNumber;
                            agentMessageLog.UserId = agent.Id;
                            agentMessageLog.IsPush = isPush;
                            agentMessageLog.IsSms = isSms;
                            agentMessageLog.IsEmail = isEmail;
                            agentMessageLog.IsRightNow = form.IsRightNow;
                            agentMessageLog.ScheduledDate = form.ScheduledDate;
                            agentMessageLog.CreatedOn = DateTime.Now;
                            agentMessageLog.AppNoticeUrl = $"/member/order/detail?orderNo={OrderData.OrderNo}";
                            agentMessageLog.ClickUrl = $"/member/order/detail?orderNo={OrderData.OrderNo}";

                            hasAgent = true;
                        }
                    }

                    _logger.LogInformation($"{execDesc}確認點；form.Class :{form.Class}");
                    if (form.Class == 1)
                    {
                        //商品送達門市後，寄出通知
                        //查詢物流狀態
                        var orderLog = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == OrderData.Id && (x.LogisticsStatusCode == (int)OrderStatusSale.Arrived || x.LogisticsStatusCode == (int)OrderStatusSale.ArrivedPart || x.LogisticsStatusCode == (int)OrderStatusExchange.ArrivedPart || x.LogisticsStatusCode == (int)OrderStatusExchange.Arrived)).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                        DateTime noticePickUp = orderLog.LogisticsTime.AddDays(3);
                        if (orderLog.LogisticsStatusCode == (int)OrderStatusSale.ArrivedPart || orderLog.LogisticsStatusCode == (int)OrderStatusExchange.ArrivedPart)
                        {
                            messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市取貨通知";
                            messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}已部分送達[{(pcOrderData != null ? pcOrderData.PC_Name : "指定")}]門市，請來店取貨，感謝您的訂購~~";
                            if (hasAgent)
                            {
                                agentMessageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市取貨通知";
                                agentMessageLog.Content = $"敬愛的{agentNickname}袍澤您好，訂單{OrderData.OrderNo}已部分送達[{(pcOrderData != null ? pcOrderData.PC_Name : "指定")}]門市，請來店取貨，感謝您的訂購~~";
                            }
                        }
                        else
                        {
                            messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市取貨通知";
                            messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}已送達[{(pcOrderData != null ? pcOrderData.PC_Name : "指定")}]門市，請於{noticePickUp:MM}/{noticePickUp:dd}日內前來店取貨，感謝您的訂購~~";
                            if (hasAgent)
                            {
                                agentMessageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市取貨通知";
                                agentMessageLog.Content = $"敬愛的{agentNickname}袍澤您好，訂單{OrderData.OrderNo}已送達[{(pcOrderData != null ? pcOrderData.PC_Name : "指定")}]門市，請於{noticePickUp:MM}/{noticePickUp:dd}日內前來店取貨，感謝您的訂購~~";
                            }

                        }

                    }
                    else if (form.Class == 2)
                    {
                        //退貨完成後，寄出通知
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]退款/點數歸還通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}已退款/點數歸還，請您確認";
                    }
                    else if (form.Class == 3)
                    {
                        //付款後，寄出通知
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單{OrderData.OrderNo}已成立";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好,訂單:{OrderData.OrderNo}已成立，祝您購物愉快！";
                    }
                    else if (form.Class == 4)
                    {
                        //退貨訂單申請成功後，寄出通知
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單{OrderData.OriginalEcOrderNo}已申請退貨";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好,訂單{OrderData.OriginalEcOrderNo}已申請退貨，祝您購物愉快！";
                        messageLog.AppNoticeUrl = $"/member/order/detail?orderNo={OrderData.OriginalEcOrderNo}";
                        messageLog.ClickUrl = $"/member/order/detail?orderNo={OrderData.OriginalEcOrderNo}";
                    }
                    else if (form.Class == 5)
                    {
                        //換貨訂單申請成功後，寄出通知
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單{OrderData.OriginalEcOrderNo}已申請換貨";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OriginalEcOrderNo}已申請換貨，換貨單({OrderData.OrderNo})已成立，祝您購物愉快！";
                    }
                    else if (form.Class == 6)
                    {
                        //返修訂單申請成功後，寄出通知
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單{OrderData.OriginalEcOrderNo}已申請返修";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OriginalEcOrderNo}已申請返修，返修單({OrderData.OrderNo})已成立，祝您購物愉快！";
                    }
                    else if (form.Class == 7)
                    {
                        var orderLog = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == OrderData.Id && (x.LogisticsStatusCode == (int)OrderStatusSale.Complete || x.LogisticsStatusCode == (int)OrderStatusSale.CompletePart || x.LogisticsStatusCode == (int)OrderStatusExchange.Complete || x.LogisticsStatusCode == (int)OrderStatusExchange.CompletePart)).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                        if (orderLog.LogisticsStatusCode == (int)OrderStatusSale.Complete || orderLog.LogisticsStatusCode == (int)OrderStatusExchange.Complete)
                        {
                            messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市已取貨通知";
                            messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}，已於{pcOrderData.PC_Name}門市取貨。";
                            if (hasAgent)
                            {
                                agentMessageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市已取貨通知";
                                agentMessageLog.Content = $"敬愛的{agentNickname}袍澤您好，訂單{OrderData.OrderNo}，已於{pcOrderData.PC_Name}門市取貨。";
                            }
                        }
                        else
                        {
                            messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市部分取貨通知";
                            messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}，已於{pcOrderData.PC_Name}門市部分取貨。";
                            if (hasAgent)
                            {
                                agentMessageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市部分取貨通知";
                                agentMessageLog.Content = $"敬愛的{agentNickname}袍澤您好，訂單{OrderData.OrderNo}，已於{pcOrderData.PC_Name}門市部分取貨。";
                            }
                        }
                    }
                    else if (form.Class == 8)
                    {
                        var orderLog = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == OrderData.Id && (x.LogisticsStatusCode == (int)OrderStatusSale.Complete || x.LogisticsStatusCode == (int)OrderStatusSale.CompletePart || x.LogisticsStatusCode == (int)OrderStatusExchange.Complete || x.LogisticsStatusCode == (int)OrderStatusExchange.CompletePart)).OrderByDescending(x => x.Id).FirstOrDefaultAsync();
                        if (orderLog.LogisticsStatusCode == (int)OrderStatusSale.Complete || orderLog.LogisticsStatusCode == (int)OrderStatusExchange.Complete)
                        {
                            messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]宅配已取貨通知";
                            messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}，已送達宅配地址。";
                            if (hasAgent)
                            {
                                messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]宅配已取貨通知";
                                messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}，已送達宅配地址。";
                            }
                        }
                        else
                        {
                            messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]宅配部分取貨通知";
                            messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}，部分商品已送達宅配地址。";
                            if (hasAgent)
                            {
                                agentMessageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]宅配部分取貨通知";
                                agentMessageLog.Content = $"敬愛的{agentNickname}袍澤您好，訂單{OrderData.OrderNo}，部分商品已送達宅配地址。";
                            }
                        }
                    }
                    else if (form.Class == 9)
                    {
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單已取消通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}已取消。";
                    }
                    else if (form.Class == 10)
                    {
                        //退貨完成後，寄出通知
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]退貨單成立通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}已成立退貨單，請您確認";
                    }
                    else if (form.Class == 11)
                    {
                        //訂單完成後，寄出通知
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單{OrderData.OrderNo}已完成";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，訂單{OrderData.OrderNo}已取貨成功!請您點此推播以進行商品評價!";
                        messageLog.AppNoticeUrl = $"/product/score/add?orderNo={OrderData.OrderNo}";
                        messageLog.ClickUrl = $"/product/score/add?orderNo={OrderData.OrderNo}";
                    }

                    if (form.Class == 1 || form.Class == 7)
                    {
                        if (hasAgent)
                        {
                            _messageSendLogRepository.Add(agentMessageLog);
                        }
                    }

                    _messageSendLogRepository.Add(messageLog);
                    await _messageSendLogRepository.SaveChangesAsync();
                    _logger.LogInformation($"{execDesc} End；messageLog :{JsonConvert.SerializeObject(messageLog, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    allowReturn = true;
                }
                return allowReturn;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"{execDesc}-發生錯誤");
                allowReturn = false;
                return allowReturn;
            }

        }


        /// <summary>
        /// 預約門市 量身訂單通知
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<bool> MeasureOrderNotice(OrderNoticeForm form)
        {
            string execDesc = "MeasureOrderNotice寫入推播";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
            bool allowReturn = false;

            var user = await _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefaultAsync();
            if (user == null)
            {
                _logger.LogWarning("查無會員資料");
                return allowReturn;
            }

            var OrderData = await _orderRepository.Query().Where(x => x.OrderNo == form.OrderNo).FirstOrDefaultAsync();
            string verifyPoint = OrderData != null ? JsonConvert.SerializeObject(OrderData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }) : "is null";
            _logger.LogInformation($"{execDesc}確認點；OrderData :{verifyPoint}");


            if (OrderData != null)
            {
                var MeasureStore = await _physicalChannelRepository.Query().Where(x => x.StoreNo == OrderData.MeasurementsStoreNo).FirstOrDefaultAsync();
                if ( MeasureStore == null ) 
                {
                    _logger.LogWarning("查無量身門市資訊");
                    return allowReturn;
                }

                ReservationSetting reservationTime = await _ReservationSettingRepository.Query().Where(x => x.Id == OrderData.PC_RSId).FirstOrDefaultAsync();
                if (reservationTime == null)
                {
                    _logger.LogWarning("查無量身時段資訊");
                    return allowReturn;
                }

                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//true
                bool isEmail = form.IsEmail;//true
                var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.MEASURE_ORDER_NOTICE)).FirstOrDefaultAsync();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 3,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    UserId = user.Id,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = DateTime.Now,
                    AppNoticeUrl = $"/member/order/detail?orderNo={OrderData.OrderNo}",
                    ClickUrl = $"/member/order/detail?orderNo={OrderData.OrderNo}"
                };
                _logger.LogInformation($"{execDesc}確認點；form.Class :{form.Class}");
                if (form.Class == 1)
                {
                    //title [陸軍服裝供售站]量製訂單提醒 - 請記得於xx年xx月xx日XX:xx 前往 XX 門市丈量身型，以利製作
                    string title = $"[{SimplConstants.EC_SYSTEM_NAME}]量製訂單提醒 - 請記得於{(reservationTime.StartTime.Year - 1911):D3}年{reservationTime.StartTime:MM}月{reservationTime.StartTime:dd}日{reservationTime.StartTime:HH:mm} 前往[{MeasureStore.PC_Name}]丈量身型，以利製作";
                    //Content 敬愛的xx袍澤您好,您預約於ｘｘ月ｘｘ日ｘｘ時於[陸軍服裝供售站]成立訂單，訂單編號為xxxx，提醒您排出時間前往xx門市(地址:xxx, 電話xxx)由專業人員為您量製身型，陸軍服裝供售站(陸軍)敬上。
                    string content = $"敬愛的{user.Nickname}袍澤您好，您預約於{OrderData.CreatedOn:MM}月{OrderData.CreatedOn:dd}日{OrderData.CreatedOn:HH}時於[{SimplConstants.EC_SYSTEM_NAME}]成立訂單，訂單編號為{OrderData.OrderNo}，提醒您排出時間前往[{MeasureStore.PC_Name}](地址:{MeasureStore.Address}，電話{MeasureStore.Phone})由專業人員為您量製身型，陸軍服裝供售站敬上。";

                    messageLog.Title = title;
                    messageLog.Content = content;
                }

                if (form.Class == 2)
                {
                    //title [陸軍服裝供售站]量製身型資訊確認提醒
                    string title = $"[{SimplConstants.EC_SYSTEM_NAME}]量製身型資訊確認提醒";

                    //Content 敬愛的xx袍澤您好，量製身型資訊已上傳，請您開啟APP確認身型資訊，訂單編號為xxxx，陸軍服裝供售站(陸軍)敬上。
                    string content = $"敬愛的{user.Nickname}袍澤您好，身型資訊量製已完成，請您開啟APP確認身型資訊，訂單編號為{OrderData.OrderNo}，{SimplConstants.EC_SYSTEM_NAME}敬上。";

                    messageLog.Title = title;
                    messageLog.Content = content;
                }

                _messageSendLogRepository.Add(messageLog);
                _messageSendLogRepository.SaveChanges();

                _logger.LogInformation($"{execDesc} End；messageLog :{JsonConvert.SerializeObject(messageLog, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                allowReturn = true;
            }
            return allowReturn;
        }

        // 訂單未取貨通知
        public async Task<bool> OrderNotPickedUp()
        {
            string execDesc = "訂單未取貨通知";
            DateTime now = DateTime.Now;
            bool success = false;
            List<MessageSendLog> sendList = new List<MessageSendLog>();
            List<Order> orderList = await _orderRepository.Query().Where(x => x.TransactionType == 1 && x.OrderStatus == 130 && x.ShippingMethod == 1).ToListAsync();
            _logger.LogInformation($"{execDesc} Start，取得來源是EC且狀態為已送達的訂單列表");

            foreach (var order in orderList)
            {
                bool checkTimeOver = false;
                bool checkTimePush = false;
                List<OrderLogisticsDetail> logisticsList = await _orderLogisticsDetailRepository.Query().Where(x => x.OrderId == order.Id).ToListAsync();
                _logger.LogInformation($"{execDesc}，訂單編號：{order.OrderNo}，取得訂單物流明細");

                foreach (var logisticsDetail in logisticsList)
                {
                    if (logisticsDetail.LogisticsStatusCode == 130)
                    {
                        if (logisticsDetail.LogisticsTime.AddDays(7).Year == now.Year && logisticsDetail.LogisticsTime.AddDays(7).Month == now.Month && logisticsDetail.LogisticsTime.AddDays(7).Day == now.Day)
                        {
                            checkTimeOver = true;
                            checkTimePush = true;
                            
                            _logger.LogInformation($"{execDesc}，訂單編號：{order.OrderNo}，物流狀態：{logisticsDetail.LogisticsStatusCode}，時間：{logisticsDetail.LogisticsTime}，推播通知");
                        }
                        else if (logisticsDetail.LogisticsTime.AddDays(14).Year == now.Year && logisticsDetail.LogisticsTime.AddDays(14).Month == now.Month && logisticsDetail.LogisticsTime.AddDays(14).Day == now.Day)
                        {
                            checkTimeOver = true;

                            _logger.LogInformation($"{execDesc}，訂單編號：{order.OrderNo}，物流狀態：{logisticsDetail.LogisticsStatusCode}，時間：{logisticsDetail.LogisticsTime}，簡訊通知");

                        }
                        break;
                    }
                }

                if (checkTimeOver)
                {
                    var user = await _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefaultAsync();
                    var OrderData = await (from x in _orderRepository.Query()
                                           where order.OrderNo == x.OrderNo
                                           join channel in _physicalChannelRepository.Query() on order.StoreNo equals channel.StoreNo
                                           select new { Order = order, Channel = channel })
                                           .FirstOrDefaultAsync();
                    string verifyPoint = OrderData != null ? JsonConvert.SerializeObject(OrderData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }) : "is null";

                    if (OrderData != null)
                    {
                        var messageLog = new MessageSendLog();
                        if (checkTimePush)
                        {
                            messageLog.Type = 3;
                            messageLog.IsPush = true;
                            messageLog.IsSms = false;
                            messageLog.IsEmail = false;
                            messageLog.UserId = user.Id;
                            messageLog.IsRightNow = true;
                            messageLog.ScheduledDate = now;
                            messageLog.CreatedOn = DateTime.Now;
                            messageLog.AppNoticeUrl = $"/member/order/detail?orderNo={OrderData.Order.OrderNo}";
                            messageLog.ClickUrl = $"/member/order/detail?orderNo={OrderData.Order.OrderNo}";
                            messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]門市取貨提醒";
                            messageLog.Content = $"您的訂單{OrderData.Order.OrderNo}已送達{OrderData.Channel.PC_Name},請您至門市憑訂單QRCode取貨,謝謝.";
                        }
                        else
                        {
                            messageLog.Type = 3;
                            messageLog.IsPush = false;
                            messageLog.IsSms = true;
                            messageLog.IsEmail = false;
                            //messageLog.IsSms = false;
                            //messageLog.IsEmail = true;
                            //messageLog.Email = user.Email;
                            messageLog.UserId = user.Id;
                            messageLog.PhoneNumber = user.PhoneNumber;
                            messageLog.IsRightNow = true;
                            messageLog.ScheduledDate = now;
                            messageLog.CreatedOn = DateTime.Now;
                            messageLog.Content = $"國軍服裝供售站(陸軍)取貨通知:您的訂單{OrderData.Order.OrderNo}已送達{OrderData.Channel.PC_Name},請您至門市憑訂單QRCode取貨,謝謝.";
                        }
                        sendList.Add(messageLog);
                    }
                }
            }
            _messageSendLogRepository.AddRange(sendList);
            _messageSendLogRepository.SaveChanges();
            success = true;

            _logger.LogInformation($"{execDesc} End");

            return success;
        }

    }
}
