using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels;
using SimplCommerce.Module.Catalog.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;
using Microsoft.AspNetCore.Authorization;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.Controllers
{
    [Area("Catalog")]
    [Route("bgApi/saleable")]
    public class SaleableBgApiController : Controller
    {
        private readonly IRepository<ECSaleableQuantity> _ECSaleableQuantityRepository;
        private readonly IRepository<EcSaleableQuantityDailyClose> _EcSaleableQuantityDailyCloseRepository;
        private readonly IRepository<EcSaleableQuantityMovment> _EcSaleableQuantityMovmentRepository;
        private readonly IRepository<EcSaleableQuantityMovmentDetail> _EcSaleableQuantityMovmentDetailRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly ILogger _logger;

        public SaleableBgApiController(IRepository<ECSaleableQuantity> ECSaleableRepository,
            ILoggerFactory loggerFactory,
            IRepository<EcSaleableQuantityDailyClose> EcSaleableQuantityDailyClose,
            IRepository<EcSaleableQuantityMovment> EcSaleableQuantityMovment,
            IRepository<EcSaleableQuantityMovmentDetail> EcSaleableQuantityMovmentDetail,
            IRepository<MessageSendLog> MessageSendLog,
            IRepository<SendMessageConfig> sendMessageConfigRepository,
            IRepository<Product> productRepository
            )
        {
            _ECSaleableQuantityRepository = ECSaleableRepository;
            _logger = loggerFactory.CreateLogger<ProductApiPublicController>();
            _EcSaleableQuantityDailyCloseRepository = EcSaleableQuantityDailyClose;
            _EcSaleableQuantityMovmentRepository = EcSaleableQuantityMovment;
            _EcSaleableQuantityMovmentDetailRepository = EcSaleableQuantityMovmentDetail;
            _messageSendLogRepository = MessageSendLog;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _productRepository = productRepository;
        }


        /// <summary>
        /// 計算日結資料
        /// </summary>
        /// <returns></returns>
        [HttpPost("insertTodayMovent")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> insertDailySaleable()
        {
            try
            {
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                DateTime todayStart = DateTime.Today;
                DateTime todayEnd = todayStart.AddDays(1).AddTicks(-1);
                DateTime yesterday = todayStart.AddDays(-1);

                //查當日可銷售量異動
                var SaleableQuantityMovenList = await _EcSaleableQuantityMovmentRepository.Query().Where(x => x.MovmentTime < todayEnd && x.MovmentTime > todayStart).Distinct().ToListAsync();
                if (SaleableQuantityMovenList != null && SaleableQuantityMovenList.Count > 0)
                {
                    foreach (var item in SaleableQuantityMovenList)
                    {
                        //可銷售量異動明細
                        var SaleableQuantityMovenDetailList = await _EcSaleableQuantityMovmentDetailRepository.Query().Where(x => x.MovmentId == item.Id).ToListAsync();
                        if (SaleableQuantityMovenDetailList != null && SaleableQuantityMovenDetailList.Count > 0)
                        {
                            foreach (var detail in SaleableQuantityMovenDetailList)
                            {
                                //先查詢有無今日的庫存資料
                                var todaySaleableQuantity = await _EcSaleableQuantityDailyCloseRepository.Query().Where(x => x.ProductId == detail.ProductId && x.Dailyclosedate == todayStart).FirstOrDefaultAsync();
                                if (todaySaleableQuantity != null)
                                {
                                    todaySaleableQuantity.SaleableQuantity = detail.QuantityAdjustment ? todaySaleableQuantity.SaleableQuantity + detail.MovmentQuantity : todaySaleableQuantity.SaleableQuantity - detail.MovmentQuantity;
                                    todaySaleableQuantity.LatestUpdatedOn = DateTime.Now;
                                    await _EcSaleableQuantityDailyCloseRepository.SaveChangesAsync();
                                    success = true;
                                    message = "建立今日的庫存日結成功";

                                }
                                else
                                {
                                    //讀取昨日剩餘數量
                                    var SaleableQuantityDailyClose = await _EcSaleableQuantityDailyCloseRepository.Query().Where(x => x.ProductId == detail.ProductId && x.Dailyclosedate == yesterday).FirstOrDefaultAsync();
                                    if (SaleableQuantityDailyClose != null)
                                    {
                                        EcSaleableQuantityDailyClose data = new EcSaleableQuantityDailyClose
                                        {
                                            Dailyclosedate = todayStart,
                                            ProductId = SaleableQuantityDailyClose.ProductId,
                                            BarCode = SaleableQuantityDailyClose.BarCode,
                                            SaleableQuantity = detail.QuantityAdjustment ? SaleableQuantityDailyClose.SaleableQuantity + detail.MovmentQuantity : SaleableQuantityDailyClose.SaleableQuantity - detail.MovmentQuantity,
                                            LatestUpdatedOn = todayStart
                                        };
                                        _EcSaleableQuantityDailyCloseRepository.Add(data);
                                        _EcSaleableQuantityDailyCloseRepository.SaveChanges();
                                        success = true;
                                        message = "建立今日的庫存日結成功";
                                    }
                                    else
                                    {
                                        //沒有昨天的庫存建立一個今天的資料
                                        EcSaleableQuantityDailyClose data = new EcSaleableQuantityDailyClose
                                        {
                                            Dailyclosedate = todayStart,
                                            ProductId = detail.ProductId,
                                            BarCode = detail.BarCode,
                                            SaleableQuantity = detail.QuantityAdjustment ?  detail.MovmentQuantity : 0 - detail.MovmentQuantity,
                                            LatestUpdatedOn = todayStart
                                        };
                                        _EcSaleableQuantityDailyCloseRepository.Add(data);
                                        _EcSaleableQuantityDailyCloseRepository.SaveChanges();
                                        success = true;
                                        message = "建立今日的庫存日結成功";
                                        _logger.LogInformation("查無昨日庫存");
                                    }
                                }
                            }
                        }
                        else
                        {
                            success = true;
                            message = "有銷量異動沒有異動明細";
                            _logger.LogInformation("有銷量異動沒有異動明細");
                        }
                    }

                    res.Add("success", success);
                    res.Add("message", message);
                    return Json(res);
                }
                else
                {
                    success = true;
                    message = "查無當日銷量異動";
                    _logger.LogInformation("查無當日銷量異動");
                }

                res.Add("success", success);
                res.Add("message", message);
                _logger.LogInformation("計算日結資料完成");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "輸入今日結餘發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 確認EC產品庫存與每日產品日結庫存是否相同
        /// </summary>
        /// <returns></returns>
        [HttpPost("checkSaleable")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> checkSaleable()
        {
            try
            {
                DateTime todayStart = DateTime.Today;
                DateTime yesterday = todayStart.AddDays(-1);
                int rocYear = todayStart.Year - 1911;
                bool success = false;
                string message = "";
                var res = new Dictionary<string, object>();
                var SaleableQuantityList = await _ECSaleableQuantityRepository.Query().ToListAsync();
                if (SaleableQuantityList.Count > 0 && SaleableQuantityList != null)
                {
                    var emailData = string.Empty;
                    foreach (var item in SaleableQuantityList)
                    {
                        var YesterdayQuantityDailyClose = await _EcSaleableQuantityDailyCloseRepository.Query().Where(x => x.ProductId == item.ProductId && x.Dailyclosedate == yesterday).FirstOrDefaultAsync();
                        var EcSaleableQuantityDailyClose = await _EcSaleableQuantityDailyCloseRepository.Query().Where(x => x.ProductId == item.ProductId && x.Dailyclosedate == todayStart).FirstOrDefaultAsync();
                        if (EcSaleableQuantityDailyClose != null && YesterdayQuantityDailyClose != null)
                        {
                            if (item.SaleableQuantity == EcSaleableQuantityDailyClose.SaleableQuantity)
                            {
                                //發給我們沒異常
                                _logger.LogInformation("日結數量與庫存相同");
                            }
                            else
                            {
                                //發給我們異常發資訊
                                var product = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                                emailData += product.Name + "\t\t\t" + EcSaleableQuantityDailyClose.SaleableQuantity + "\t\t\t" + YesterdayQuantityDailyClose.SaleableQuantity  + "\t\t\t" + item.SaleableQuantity+"\n";
                            }
                        }
                        else
                        {
                            _logger.LogInformation("查無產品日結");
                        }
                    }
                    if (!string.IsNullOrEmpty(emailData))
                    {
                        //數量異常發送信件
                        bool isPush = true;
                        bool isSms = true;
                        bool isEmail = true;
                        var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.CHECK_SALEABLE_ERROR)).FirstOrDefaultAsync();
                        if (config != null) 
                        {
                            isPush = config.IsPush;
                            isSms = config.IsSms;
                            isEmail = config.IsEmail;
                        }
                        MessageSendLog messageDate = new MessageSendLog();
                        messageDate.IsPush = isPush;
                        messageDate.IsSms = isSms;
                        messageDate.IsEmail = isEmail;
                        messageDate.Type = 2;
                        messageDate.Title = "庫存異常";
                        messageDate.Content = "商品名稱\t\t"+ $"{rocYear:D3}/{yesterday.Month:D2}/{yesterday.Day:D2}庫存\t"+ $"{rocYear:D3}/{todayStart.Month:D2}/{todayStart.Day:D2}庫存\t" +"當前庫存\n"+ emailData ;
                        messageDate.UserId = 0;
                        messageDate.Email = "";
                        messageDate.PhoneNumber = "";
                        messageDate.IsRightNow = true;
                        messageDate.CreatedOn = DateTime.Now;
                        _messageSendLogRepository.Add(messageDate);
                        _messageSendLogRepository.SaveChanges();
                        success = true;
                        message = "已發送異常產品信件";
                        _logger.LogInformation("已發送異常產品信件");
                    }
                    else
                    {
                        //數量正常發送信件
                        bool isPush = true;
                        bool isSms = true;
                        bool isEmail = true;
                        var config = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.CHECK_SALEABLE_SUCCESS)).FirstOrDefaultAsync();
                        if (config != null)
                        {
                            isPush = config.IsPush;
                            isSms = config.IsSms;
                            isEmail = config.IsEmail;
                        }
                        MessageSendLog messageDate = new MessageSendLog();
                        messageDate.IsPush = isPush;
                        messageDate.IsSms = isSms;
                        messageDate.IsEmail = isEmail;
                        messageDate.Type = 2;
                        messageDate.Title = "庫存正常";
                        messageDate.Content = "";
                        messageDate.UserId = 0;
                        messageDate.Email = "";
                        messageDate.PhoneNumber = "";
                        messageDate.IsRightNow = true;
                        messageDate.CreatedOn = DateTime.Now;
                        _messageSendLogRepository.Add(messageDate);
                        _messageSendLogRepository.SaveChanges();
                        success = true;
                        message = "已發送庫存正確信件";
                        _logger.LogInformation("已發送庫存正確信件");
                    }
                }
                else
                {
                    success = true;
                    message = "EC產品庫存為空";
                }
                //發信給生活
                var TodayProductList = await _EcSaleableQuantityDailyCloseRepository.Query().Where(x => x.Dailyclosedate == todayStart).ToListAsync();
                var todayMessageData = "";
                if (TodayProductList.Count > 0)
                {
                    foreach (var item in TodayProductList)
                    {
                        var product = _productRepository.Query().Where(x => x.Id == item.ProductId).FirstOrDefault();
                        todayMessageData += product.BarCode+ "\t\t" + product.Name+ "\t\t\t\t"+ item.SaleableQuantity+"\n";
                    }
                }
                //發今日庫存給生活
                bool isDailyClosePush = true;
                bool isDailyCloseSms = true;
                bool isDailyCloseEmail = true;
                var dailyCloseConfig = await _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.CHECK_SALEABLE_DAILY_CLOSE)).FirstOrDefaultAsync();
                if (dailyCloseConfig != null)
                {
                    isDailyClosePush = dailyCloseConfig.IsPush;
                    isDailyCloseSms = dailyCloseConfig.IsSms;
                    isDailyCloseEmail = dailyCloseConfig.IsEmail;
                }
                MessageSendLog messageContent = new MessageSendLog();
                messageContent.IsPush = isDailyClosePush;
                messageContent.IsSms = isDailyCloseSms;
                messageContent.IsEmail = isDailyCloseEmail;
                messageContent.Type = 2;
                messageContent.Title = "庫存數量";
                messageContent.Content = $"{rocYear:D3}/{todayStart.Month:D2}/{todayStart.Day:D2}日結資料:\n商品貨號\t\t\t\t商品名稱\t\t\t\t數量\n" + todayMessageData ;
                messageContent.UserId = 0;
                messageContent.Email = "";
                messageContent.PhoneNumber = "";
                messageContent.IsRightNow = true;
                messageContent.CreatedOn = DateTime.Now;
                _messageSendLogRepository.Add(messageContent);
                _messageSendLogRepository.SaveChanges();
                success = true;
                message += "，已發送庫存信件";
                _logger.LogInformation("已發送異常產品信件");

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "庫存比對發生錯誤");
                return BadRequest();
            }
        }
    }
}
