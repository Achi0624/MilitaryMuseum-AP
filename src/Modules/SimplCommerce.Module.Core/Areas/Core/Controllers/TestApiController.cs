using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;
using MathNet.Numerics.Providers.LinearAlgebra;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Web.SmartTable;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Areas.Orders.ViewModels;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Authorize(Roles = "admin")]
    [Route("api/test")]
    public class TestApiController : Controller
    {
        private readonly IEcOrderLogisticsService _ecOrderLogisticsService;
        private readonly IRepository<Order> _orderRepo;
        private readonly IRepository<OrderProductDetail> _orderProductDetailRepo;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<ReservationSetting> _physicalChannelReservationSettingRepository;
        private readonly IMeasurementsOrderService _measurementsOrderService;
        private readonly IRepository<MessageSendLog> _messageSendLogRepo;
        private readonly IRepository<OrderLogisticsDetail> _orderlogisticsdetailRepo;
        private readonly IRepository<OrderInvoice> _orderinvoiceRepo;
        private readonly IRepository<SendSmsStatus> _sendSmsStatusRepo;
        private readonly IInvoiceService _invoiceService;
        private readonly ILogger _logger;
        

        public TestApiController
            (ILoggerFactory loggerFactory
            ,IEcOrderLogisticsService ecOrderLogisticsService
            , IRepository<Order> orderRepo
            , IRepository<OrderProductDetail> orderProductDetailRepo
            , IRepository<User> userRepository
            , IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository
            , IRepository<ReservationSetting> physicalChannelReservationSettingRepository
            , IMeasurementsOrderService measurementsOrderService
            ,IRepository<MessageSendLog> messageSendLogRepo
            ,IRepository<OrderLogisticsDetail> orderlogisticsdetailRepo
            ,IRepository<OrderInvoice> orderinvoiceRepo
            ,IInvoiceService invoiceService
            ,IRepository<SendSmsStatus> sendSmsStatusRepo
            )
        {
            _logger = loggerFactory.CreateLogger<TestApiController>();
            _ecOrderLogisticsService = ecOrderLogisticsService;
            _orderRepo = orderRepo;
            _orderProductDetailRepo = orderProductDetailRepo;
            _userRepository = userRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _physicalChannelReservationSettingRepository = physicalChannelReservationSettingRepository;
            _measurementsOrderService = measurementsOrderService;
            _messageSendLogRepo = messageSendLogRepo;
            _orderlogisticsdetailRepo = orderlogisticsdetailRepo;
            _orderinvoiceRepo = orderinvoiceRepo;
            _invoiceService = invoiceService;
            _sendSmsStatusRepo = sendSmsStatusRepo;
        }

        [HttpGet("logistics/{orderno}/{logisticscode}")]
        public async Task<IActionResult> UpdateLogistics (string orderno, int logisticscode)
        {
            string execDesc = "測試-物流";
            _logger.LogInformation($"{execDesc}開始；訂單號碼:{orderno}，物流狀態:{logisticscode}");
            try
            {
                var res = new Dictionary<string, object>();
                var message = "狀態已更新";
                var success = true;
                int track = 0;
                var o = _orderRepo.Query().Where(x => x.OrderNo == orderno).FirstOrDefault();
                if (o != null)
                {
                    var detail = _orderProductDetailRepo.Query().Where(x => x.OrderId == o.Id && !x.IsReturn).ToList();
                    if (detail.Count() > 0)
                    {
                        List<DeliveryProductDetail> list = detail
                        .GroupBy(x => x.ProductBarCode)
                        .Select(group =>
                        {
                            return new DeliveryProductDetail
                            {
                                ProductBarCode = group.Key,
                                ProductName = group.First().ProductName,
                                DeliveryQuantity = group.Sum(x => x.SaleQuantity),
                                ProductBatchNumber = ""
                            };
                        }).ToList();

                        EcOrderLogisticsStatusChange form = new EcOrderLogisticsStatusChange
                        {
                            EcOrderNo = orderno,
                            LogisticsStatusCode = logisticscode,
                            LogisticsStatusChangeTime = DateTime.Now,
                            LogisticsTrackingNumber = orderno + track,
                            DeliverySignatureImage = "",
                            PartDeliveryReason = "",
                            DeliveryProductDetailList = list
                        };

                        var result = await _ecOrderLogisticsService.LogisticsStatusChange(form);

                        if (result.Code != 200)
                        {
                            success = false;
                            message = result.Message;
                        }
                    }
                    else
                    {
                        success = false;
                        message = "查無訂單明細。";
                    }

                }
                else
                {
                    success = false;
                    message = "查無訂單。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        [HttpGet("measure/{orderno}/{type}")]
        public async Task<IActionResult> UpdateMeasurement(string orderno, int type)
        {
            string execDesc = "測試-量身資料";
            _logger.LogInformation($"{execDesc}開始；訂單號碼:{orderno}，類型:{type}");
            Order? o = null;
            try
            {
                var res = new Dictionary<string, object>();
                var message = "身型資料已更新";
                var success = true;

                o = _orderRepo.Query().Where(x => x.OrderNo == orderno).FirstOrDefault();
                if (o != null)
                {
                    List<MeasurementsOrderProductDetail> mop = new List<MeasurementsOrderProductDetail>();
                    UserClothingSizeData ucs = new UserClothingSizeData();
                    string upper;
                    string lower;
                    string coat;
                    string other;
                    var detail = _orderProductDetailRepo.Query().Where(x => x.OrderId == o.Id).ToList();
                    if (detail.Count() > 0)
                    {
                        mop = detail.Select(x => new MeasurementsOrderProductDetail
                        {
                            OrderDetailNo = (int)x.DetailSortNo,
                            ProductBarCode = x.ProductBarCode
                        }).ToList();
                    }
                    if (type == 1)
                    {
                        upper = "{\"領圍\": \"15\",\"肩寬\": \"19\",\"胸圍\": \"41\"}";
                        lower = "{\"褲腰圍\": \"33\",\"臀圍\": \"41\"}";
                        coat = "{\"袖長\": \"23.5\",\"衣長\": \"28\",\"手臂圍\": \"10\"}";
                        other = "{\"袖衫修圓\": \"是\"}";
                        ucs.LatestUpdateOn = DateTime.Now;
                        ucs.Height = 175;
                        ucs.Weight = 70;
                        ucs.Shoe = "27.5";
                        ucs.Head = 60;
                        ucs.Neck = 30;
                        ucs.Sleeve = 60;
                        ucs.Waist = 70;
                        ucs.Hip = 75;
                        ucs.Thigh = 60;
                        ucs.Inseam = 100;
                    }
                    else
                    {
                        upper = "{\"領圍\": \"18\",\"肩寬\": \"22\",\"胸圍\": \"43\"}";
                        lower = "{\"褲腰圍\": \"35\",\"臀圍\": \"44\"}";
                        coat = "{\"袖長\": \"26.5\",\"衣長\": \"31\",\"手臂圍\": \"12\"}";
                        other = "{\"袖衫修圓\": \"否\"}";
                        ucs.LatestUpdateOn = DateTime.Now;
                        ucs.Height = 165;
                        ucs.Weight = 55;
                        ucs.Shoe = "26.5";
                        ucs.Head = 50;
                        ucs.Neck = 35;
                        ucs.Sleeve = 55;
                        ucs.Waist = 60;
                        ucs.Hip = 70;
                        ucs.Thigh = 50;
                        ucs.Inseam = 90;
                    }

                    GetMeasuredResult form = new GetMeasuredResult
                    {
                        MeasurementsStoreNo = o.MeasurementsStoreNo,
                        EcOrderNo = o.OrderNo,
                        MeasurementsTime = DateTime.Now,
                        UpperMeasurementsData = upper,
                        CoatMeasurementsData = coat,
                        LowerMeasurementsData = lower,
                        OtherMeasurementsData = other,
                        MeasurementsData = ucs,
                        MeasurementsOrderProductDetailList = mop
                    };
                    _measurementsOrderService.OrderUpdateIsLocked(o, true);
                    var result = await _measurementsOrderService.API28(form, o);
                    if(result != null && result.Order != null)
                    {
                        _measurementsOrderService.OrderUpdateIsLocked(result.Order, false);
                    }   
                    if (result.Code != 200)
                    {
                        success = false;
                        message = result.Message;
                    }
                }
                else
                {
                    success = false;
                    message = "查無訂單。";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch(Exception ex)
            {
                if(o != null)
                {
                    _measurementsOrderService.OrderUpdateIsLocked(o, false);
                }
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        [HttpGet("backendEmailSmsNotice/{orderno}/{type}")]
        public async Task<IActionResult> BackendEmailSmsNotice(string orderno, int type)
        {
            string execDesc = "測試-訊息通知";
            _logger.LogInformation($"{execDesc}開始；訂單號碼:{orderno}，類型:{type}");
            try
            {
                var res = new Dictionary<string, object>();
                var message = "已發送通知";
                var success = false;

                var order = await _orderRepo.Query().Where(x => x.OrderNo == orderno).FirstOrDefaultAsync();
                if (order != null)
                {
                    var user = _userRepository.Query().Where(x => x.Id == order.CustomerId).FirstOrDefault();
                    if (type == 1)
                    {
                        string pcName = "";
                        string address = "";
                        string phone = "";
                        var pc = _physicalChannelRepository.Query().Where(x => x.StoreNo == order.StoreNo).FirstOrDefault();
                        if (pc != null)
                        {
                            pcName = pc.PC_Name;
                            address = pc.Address;
                            phone = pc.Phone;

                            string title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單取貨提醒 - 請記得前往{pcName}取貨";
                            string context = $"敬愛的{user.Nickname}袍澤您好，訂單編號已送達{pcName}(地址:{address}, 電話:{phone})，提醒您排出時間前往門市取貨，{SimplConstants.EC_SYSTEM_NAME}敬上。";

                            MessageSendLog msl = new MessageSendLog
                            {
                                IsPush = true,
                                IsSms = true,
                                IsEmail = true,
                                Type = 3,
                                Title = title,
                                Content = context,
                                UserId = user.Id,
                                IsRightNow = true,
                                CreatedOn = DateTime.Now,
                                AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                            };
                            _messageSendLogRepo.Add(msl);
                            success = true;
                        }
                        else
                        {
                            message = "找不到指定門市。";
                        }
                        //string title = $"[{SimplConstants.EC_SYSTEM_NAME}]訂單取貨提醒 - 請記得前往[@門市名稱@]取貨";
                        //string context = $"敬愛的" + user.Nickname + "袍澤您好，訂單編號已送達[@門市名稱@](地址:xxx, 電話xxx)，提醒您排出時間前往門市取貨，{SimplConstants.EC_SYSTEM_NAME}敬上。";

                    }
                    else if (type == 2)
                    {
                        int year = 0;
                        int month = 0;
                        int day = 0;
                        int hour = 0;
                        int minute = 0;
                        string pcName = "";
                        string address = "";
                        string phone = "";
                        var reservationSetting = _physicalChannelReservationSettingRepository.Query().Where(x => x.Id == order.PC_RSId).FirstOrDefault();
                        if (reservationSetting != null)
                        {
                            year = reservationSetting.StartTime.Year;
                            month = reservationSetting.StartTime.Month;
                            day = reservationSetting.StartTime.Day;
                            hour = reservationSetting.StartTime.Hour;
                            minute = reservationSetting.StartTime.Minute;

                            var pc = _physicalChannelRepository.Query().Where(x => x.Id == reservationSetting.PC_Id).FirstOrDefault();
                            if (pc != null)
                            {
                                pcName = pc.PC_Name;
                                address = pc.Address;
                                phone = pc.Phone;

                                string title = $"[{SimplConstants.EC_SYSTEM_NAME}]量製訂單提醒 - 請記得於{year}年{month}月{day}日{string.Format("{0:00}", hour)}:{string.Format("{0:00}", minute)}前往[{pcName}]丈量身型，以利製作";
                                string context = $"敬愛的{user.Nickname}袍澤您好，您預約於{month}月{day}日{string.Format("{0:00}", hour)}時量製，訂單編號為{orderno}，提醒您排出時間前往[{pcName}](地址:{address}, 電話:{phone})由專業人員為您量製身型，{SimplConstants.EC_SYSTEM_NAME}敬上。";

                                MessageSendLog msl = new MessageSendLog
                                {
                                    IsPush = true,
                                    IsSms = true,
                                    IsEmail = true,
                                    Type = 3,
                                    Title = title,
                                    Content = context,
                                    UserId = user.Id,
                                    IsRightNow = true,
                                    CreatedOn = DateTime.Now,
                                    AppNoticeUrl = $"/member/order/detail?orderNo={order.OrderNo}",
                                    ClickUrl = $"/member/order/detail?orderNo={order.OrderNo}"
                                };
                                _messageSendLogRepo.Add(msl);

                                success = true;
                            }
                            else
                            {
                                message = "找不到指定門市。";
                            }
                        }
                        else
                        {
                            message = "找不到量製預約時段。";
                        }
                    }
                    else
                    {
                        message = "不存在的類型。";
                    }
                }
                else
                {
                    message = "找不到訂單。";
                }

                _messageSendLogRepo.SaveChanges();
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
            
        }

        [HttpPost("order/invoice")]
        public async Task<IActionResult> TestInvoice ([FromBody] Testform form)
        {
            string execDesc = "測試-補開發票";
            _logger.LogInformation($"{execDesc}開始；訂單號碼:{form.orderno}");
            try
            {
                var res = new Dictionary<string, object>();
                var message = "";
                var success = false;

                var o = _orderRepo.Query().Where(x => x.OrderNo == form.orderno).FirstOrDefault();
                if (o != null)
                {
                    if (string.IsNullOrEmpty(o.InvoiceNo) && (o.InvoiceTime.HasValue == false))
                    {
                        var invoice = _orderinvoiceRepo.Query().Where(x => x.OrderId == o.Id && x.InvoiceStatus != 0).ToList();
                        if (invoice.Count != 0)
                        {
                            success = false;
                            message = "此筆訂單已有發票紀錄。";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "此筆訂單發票號碼或發票開立時間不為空。";
                    }
                    var old = _orderlogisticsdetailRepo.Query().Where(x => x.OrderId == o.Id && x.LogisticsStatusCode == (int)OrderStatusSale.Shipped).FirstOrDefault();
                    if (old == null)
                    {
                        success = false;
                        message = "此筆訂單查無物流明細狀態為120的資料。";
                    }

                    var opd = _orderProductDetailRepo.Query().Where(x => x.OrderId == o.Id).ToList();
                    if (opd == null || opd.Count == 0)
                    {
                        success = false;
                        message = "查無此筆訂單的訂單商品明細。";
                    }

                    var u = _userRepository.Query().Where(x => x.Id == o.CustomerId).FirstOrDefault();
                    if (u == null)
                    {
                        success = false;
                        message = "查無此消費者";
                    }
                    if (string.IsNullOrEmpty(message))
                    {
                        _logger.LogInformation($"{execDesc}call service；訂單號碼:{form.orderno}");
                        var invoiceresult = await _invoiceService.SendInvoice(o, opd, u);
                        if (invoiceresult.Success)
                        {
                            success = true;
                            message = "補開發票成功";
                        }
                        else
                        {
                            success = false;
                            message = "補開發票失敗";
                        }
                    }
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        [HttpPost("system/sss")]
        public async Task<IActionResult> UpdateSendSmsStatus([FromBody] UpdateSendSmsStatusform form)
        {
            string execDesc = "測試-更新簡訊發送狀態";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                var res = new Dictionary<string, object>();
                var message = "";
                var success = false;

                var msl = await _messageSendLogRepo.Query().Where(x => x.Id == form.messageSendLogId).FirstOrDefaultAsync();
                if (msl != null)
                {
                    var sss = await _sendSmsStatusRepo.Query().Where(x => x.MessageSendLogId == msl.Id).OrderBy(x => x.Id).FirstOrDefaultAsync();
                    List<string> requery = new List<string> { "submitted", "accepted", "enroute" };
                    if (sss.DeliveryStatus == null || requery.Contains(sss.DeliveryStatus))
                    {
                        try
                        {
                            string url = SimplConstants.MPUSH_QUERYDR_URL;
                            _logger.LogInformation($"{execDesc}開始,手機號碼：{sss.DestAddress},作業編號:{sss.MessageId ?? ""}");

                            string reqXml = new XDocument(
                                    new XElement("SmsQueryDrReq",
                                    new XElement("SysId", SimplConstants.MPUSH_SYSID),
                                    new XElement("MessageId", sss.MessageId),
                                    new XElement("DestAddress", sss.DestAddress)
                                )
                            ).ToString();

                            using HttpClient client = new HttpClient();
                            var content = new StringContent("xml=" + HttpUtility.UrlEncode(reqXml), Encoding.UTF8, "application/x-www-form-urlencoded");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            if (response != null)
                            {
                                string respXml = await response.Content.ReadAsStringAsync();
                                _logger.LogInformation($"response:{respXml}");
                                XDocument xmlDoc = XDocument.Parse(respXml);

                                string resultCode = xmlDoc.Root.Element("ResultCode")?.Value;
                                string resultText = xmlDoc.Root.Element("ResultText")?.Value;

                                sss.ResultCode = resultCode;
                                sss.ResultText = resultText;

                                if (resultCode.Equals("00000"))
                                {
                                    var receipts = xmlDoc.Descendants("Receipt")
                                    .Select(r => new
                                    {
                                        MessageId = (string)r.Element("MessageId"),
                                        DestAddress = (string)r.Element("DestAddress"),
                                        DeliveryStatus = (string)r.Element("DeliveryStatus"),
                                        SubmitDate = (string)r.Element("SubmitDate"),
                                        DoneDate = (string)r.Element("DoneDate"),
                                        RetrieveDate = (string)r.Element("RetrieveDate"),
                                        Seq = (string)r.Element("Seq"),
                                        ErrorCode = (string)r.Element("ErrorCode")
                                    }).ToList();

                                    if (receipts.Count > 0)
                                    {
                                        int count = 1;
                                        foreach (var rec in receipts)
                                        {
                                            if (count == 1)
                                            {
                                                sss.DeliveryStatus = rec.DeliveryStatus;
                                                sss.SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                                sss.DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                                sss.RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null;
                                                sss.Seq = rec.Seq;
                                                sss.ErrorCode = rec.ErrorCode;
                                                sss.LatestUpdatedOn = DateTime.Now;
                                            }
                                            else
                                            {
                                                var newSss = new SendSmsStatus
                                                {
                                                    MessageSendLogId = sss.MessageSendLogId,
                                                    MessageId = sss.MessageId,
                                                    DestAddress = sss.DestAddress,
                                                    ResultCode = resultCode,
                                                    ResultText = resultText,
                                                    DeliveryStatus = rec.DeliveryStatus,
                                                    SubmitDate = rec.SubmitDate != null ? DateTime.ParseExact("20" + rec.SubmitDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                    DoneDate = rec.DoneDate != null ? DateTime.ParseExact("20" + rec.DoneDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                    RetrieveDate = rec.RetrieveDate != null ? DateTime.ParseExact("20" + rec.RetrieveDate, "yyyyMMddHHmmss", null) : (DateTime?)null,
                                                    Seq = rec.Seq,
                                                    ErrorCode = rec.ErrorCode,
                                                    CreatedOn = DateTime.Now,
                                                    LatestUpdatedOn = DateTime.Now
                                                };
                                                _sendSmsStatusRepo.Add(newSss);
                                            }
                                            count++;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation($"未收到回應。");
                            }

                            _sendSmsStatusRepo.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"{execDesc}發生錯誤,{ex.Message}");
                        }
                    }
                    else
                    {
                        success = true;
                        message = "狀態已是最新";
                    }

                }
                else
                {
                    message = "查無此ID的資料";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }
    }
}
