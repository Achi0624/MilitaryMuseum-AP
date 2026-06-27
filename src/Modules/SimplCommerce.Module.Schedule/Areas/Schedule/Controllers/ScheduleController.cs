using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.Formula.PTG;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Catalog.Services;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Core.Services.Util;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Member.Services;
using SimplCommerce.Module.Orders.Services;

namespace SimplCommerce.Module.Schedule.Areas.Schedule.Controllers
{
    [Area("Schedule")]
    [Route("api/sched")]
    public class ScheduleController : Controller
    {
        private readonly ILogger _logger;
        private readonly IEmailSender _emailSender;
        private readonly IFirebaseMessagingService _firebaseMessagingService;
        private readonly IOrderNoticeService _orderNoticeService;
        private readonly IRepository<MessageSendLog> _messageSendLogRepo;
        private readonly IRepository<MessageSendBatch> _messageSendBatchRepository;
        private readonly IRepository<ApiToken> _apiTokenRepository;
        private readonly IMemberService _memberService;
        private readonly IMilitaryPointsService _MilitaryPointsService;
        private readonly IProductService _productService;
        private readonly IReportService _reportService;
        private readonly DailyTradeSummaryScheduleService _dailyTradeSummaryScheduleService;
        private readonly IEcPayService _ecPayService;
        private readonly IBonusPointsService _bonuspointsService;
        private readonly IMessageSendLogService _messageSendLogService;
        private readonly ICatalogService _catalogService;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly int _smsStageIsProd;
        private readonly IOrderService _orderService;

        public ScheduleController(IConfiguration configuration, 
            ILoggerFactory loggerFactory,
            IEmailSender emailSender,
            IFirebaseMessagingService firebaseMessagingService,
            IOrderNoticeService orderNoticeService,
            IRepository<MessageSendLog> messageSendLogRepo,
            IRepository<MessageSendBatch> messageSendBatchRepository,
            IRepository<ApiToken> apiTokenRepository,
            IMemberService memberService,
            IMilitaryPointsService MilitaryPointsService,
            IProductService productService,
            IReportService reportService,
            DailyTradeSummaryScheduleService dailyTradeSummaryScheduleService,
            IEcPayService ecPayService,
            IBonusPointsService bonuspointsService,
            IMessageSendLogService messageSendLogService,
            ICatalogService catalogService,
            IRepository<SystemValue> systemValueRepository,
            IOrderService orderService)
        {
            _logger = loggerFactory.CreateLogger<ScheduleController>();
            _emailSender = emailSender;
            _firebaseMessagingService = firebaseMessagingService;
            _orderNoticeService = orderNoticeService;
            _messageSendLogRepo = messageSendLogRepo;
            _messageSendBatchRepository = messageSendBatchRepository;
            _apiTokenRepository = apiTokenRepository;
            _memberService = memberService;
            _MilitaryPointsService = MilitaryPointsService;
            _productService = productService;
            _reportService = reportService;
            _dailyTradeSummaryScheduleService = dailyTradeSummaryScheduleService;
            _ecPayService = ecPayService;
            _bonuspointsService = bonuspointsService;
            _messageSendLogService = messageSendLogService;
            _catalogService = catalogService;
            _systemValueRepository = systemValueRepository;
            _orderService = orderService;
            _smsStageIsProd = int.TryParse(configuration["config:SMSStageIsProd"], out int result) ? result : 0;
        }

        /// <summary>
        /// 發送系統簡訊
        /// </summary>
        [HttpGet("sendSysSms")]
        public async Task<IActionResult> SendSysSms()
        {
            if (!IsAuth()) { return Forbid(); }

            _logger.LogInformation("Begin Schedule: SendSysSms");
            string LOG_MSG_PREFIX = "發送系統簡訊";
            try
            {
                string urlFmt = _smsStageIsProd switch
                {
                    1 => SimplConstants.BACKUP_MESSAGE_BASIC_URL + "{0}&smbody={1}",
                    2 => SimplConstants.MESSAGE_BASIC_URL + "{0}&smbody={1}",
                    3 => SimplConstants.MPUSH_SERVICE_URL,
                    _ => SimplConstants.MPUSH_SERVICE_URL
                };
                DateTime currDateTime = DateTime.Now;
                // 1.  IsSms: true
                // 2.  IsCancel: null, false
                // 3.  SmsSendTime: null
                // 4.  PhoneNumber: not null, not empty
                // 5.  Content: not null, not empty
                // 6.1.IsRightNow: true
                // 6.2.IsRightNow: false, ScheduledDate <= Today
                List<MessageSendLog> entityList = await _messageSendLogRepo.Query()
                    .Where(r => r.IsSms && (!r.IsCancel.HasValue || !r.IsCancel.Value) && !r.SmsSendTime.HasValue && !string.IsNullOrEmpty(r.PhoneNumber) && !string.IsNullOrEmpty(r.Content)
                        && (r.IsRightNow || (r.ScheduledDate.HasValue && DateTime.Compare(r.ScheduledDate.Value, currDateTime) < 1)))
                    .OrderBy(r => r.Id).ToListAsync();

                //SmsSendTime 針對已抓取的資料先給一個發送時間，避免排程重複發送
                var tempDateTime = DateTime.ParseExact("2000-01-01 00:00:00", "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                entityList.ForEach(x => x.SmsSendTime = tempDateTime);
                await _messageSendLogRepo.SaveChangesAsync();

                //系統通知批次 更新發送時間
                var msbIdList = entityList.Select(x => x.System_MsbId).Distinct().ToList();
                List<MessageSendBatch> batchList = _messageSendBatchRepository.Query().Where(x => msbIdList.Contains(x.Id)).ToList();
                foreach (MessageSendBatch batch in batchList)
                {
                    batch.SmsSendTime = currDateTime;
                    batch.SendStatus = 2;
                }
                await _messageSendBatchRepository.SaveChangesAsync();
                if(_smsStageIsProd == 1 || _smsStageIsProd == 2)
                {
                    await _memberService.ScheduleSendSms(entityList, urlFmt, currDateTime);
                }
                else
                {
                    await _memberService.QuerySmsMPushByMsl();
                    await _memberService.ScheduleSendSmsMPush(entityList, urlFmt, currDateTime);
                }
                _logger.LogInformation("End Schedule: SendSysSms");

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{LOG_MSG_PREFIX}異常", LOG_MSG_PREFIX);
                _logger.LogInformation("End Schedule: SendSysSms");
                return BadRequest();
            }
        }

        /// <summary>
        /// 發送系統信件
        /// </summary>
        [HttpGet("sendSysEmail")]
        public async Task<IActionResult> SendSysEmail()
        {
            if (!IsAuth()) { return Forbid(); }

            _logger.LogInformation("Begin Schedule: SendSysEmail");
            string LOG_MSG_PREFIX = "發送系統信件";
            try
            {
                DateTime currDateTime = DateTime.Now;
                // 1.  IsEmail: true
                // 2.  IsCancel: null, false
                // 3.  EmailSendTime: null
                // 4.  Email: not null, not empty
                // 5.  Content: not null, not empty
                // 6.1.IsRightNow: true
                // 6.2.IsRightNow: false, ScheduledDate <= Today
                List<MessageSendLog> entityList = await _messageSendLogRepo.Query()
                    .Where(r => r.IsEmail && (!r.IsCancel.HasValue || !r.IsCancel.Value) && !r.EmailSendTime.HasValue && !string.IsNullOrEmpty(r.Email) && !string.IsNullOrEmpty(r.Content)
                    && (r.IsRightNow || (r.ScheduledDate.HasValue && DateTime.Compare(r.ScheduledDate.Value, currDateTime) < 1))).OrderBy(r => r.Id).ToListAsync();

                //EmailSendTime 針對已抓取的資料先給一個發送時間，避免排程重複發送
                var tempDateTime = DateTime.ParseExact("2000-01-01 00:00:00", "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                entityList.ForEach(x => x.EmailSendTime = tempDateTime);
                await _messageSendLogRepo.SaveChangesAsync();

                //系統通知批次 更新發送時間
                var msbIdList = entityList.Select(x => x.System_MsbId).Distinct().ToList();
                List<MessageSendBatch> batchList = _messageSendBatchRepository.Query().Where(x => msbIdList.Contains(x.Id)).ToList();
                foreach (MessageSendBatch batch in batchList)
                {
                    batch.EmailSendTime = currDateTime;
                    batch.SendStatus = 2;
                }
                await _messageSendBatchRepository.SaveChangesAsync();

                string emailPattern = @"^(?!.*\.\.)[a-zA-Z0-9._%+-]+@[a-zA-Z0-9-]+(\.[a-zA-Z]{2,})+$";
                foreach (MessageSendLog o in entityList)
                {
                    string title = (o.Title?.Trim() ?? string.Empty);
                    string email = (o.Email?.Trim() ?? string.Empty);
                    string content = (o.Content?.Trim() ?? string.Empty);
                    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(content))
                    { continue; }
                    else if (!Regex.IsMatch(email, emailPattern))
                    {
                        o.IsCancel = true;
                        o.EmailSendTime = currDateTime;
                        o.ErrorMessage = "Email格式錯誤";
                        _logger.LogWarning("{LOG_MSG_PREFIX}，Email格式錯誤，Id：{id}。", LOG_MSG_PREFIX, o.Id);
                        continue;
                    }

                    long id = o.Id;
                    try
                    {
                        if (o.IsHtml == true)
                        {
                            await _emailSender.SendEmailAsync(email, title, content, true);
                        }
                        else
                        {
                            await _emailSender.SendEmailAsync(email, title, content);
                        }

                        o.EmailSendTime = currDateTime;
                        _logger.LogInformation("{LOG_MSG_PREFIX}成功，Id：{id}。", LOG_MSG_PREFIX, id);
                    }
                    catch (Exception ex)
                    {
                        string errmsg = ex.Message;
                        o.IsCancel = true;
                        o.EmailSendTime = currDateTime;
                        o.ErrorMessage = errmsg.Length > 255 ? errmsg.Substring(0, 255) : errmsg;
                        _logger.LogError(ex, "{LOG_MSG_PREFIX}異常，Id：{id}。", LOG_MSG_PREFIX, id);
                    }
                }
                await _messageSendLogRepo.SaveChangesAsync();
                _logger.LogInformation("End Schedule: SendSysEmail");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{LOG_MSG_PREFIX}異常", LOG_MSG_PREFIX);
                _logger.LogInformation("End Schedule: SendSysEmail");
                return BadRequest();
            }
        }

        /// <summary>
        /// 發送推播
        /// </summary>
        [HttpGet("sendSysNotification")]
        public async Task<IActionResult> sendSysNotification()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "發送推播通知";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                DateTime currDateTime = DateTime.Now;
                // 1.  IsPush: true
                // 2.  IsCancel: null, false
                // 3.  UserID: null, false
                // 5.  Content: not null, not empty
                // 6.1.IsRightNow: true
                // 6.2.IsRightNow: false, ScheduledDate <= Today
                List<MessageSendLog> entityList = await _messageSendLogRepo.Query()
                    .Where(r => r.IsPush && (!r.IsCancel.HasValue || !r.IsCancel.Value) && (r.UserId != null) && !r.PushSendTime.HasValue && !string.IsNullOrEmpty(r.Content)
                        && (r.IsRightNow || (r.ScheduledDate.HasValue && DateTime.Compare(r.ScheduledDate.Value, currDateTime) < 1)))
                    .OrderBy(r => r.Id)
                    .ToListAsync();

                //PushSendTime  針對已抓取的資料先給一個發送時間，避免排程重複發送
                var tempDateTime = DateTime.ParseExact("2000-01-01 00:00:00", "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                entityList.ForEach(x => x.PushSendTime = tempDateTime);
                await _messageSendLogRepo.SaveChangesAsync();

                //系統通知批次 更新發送時間
                var msbIdList = entityList.Select(x => x.System_MsbId).Distinct().ToList();
                List<MessageSendBatch> batchList = _messageSendBatchRepository.Query().Where(x => msbIdList.Contains(x.Id)).ToList();
                foreach (MessageSendBatch batch in batchList)
                {
                    batch.PushSendTime = currDateTime;
                    batch.SendStatus = 2;
                }
                await _messageSendBatchRepository.SaveChangesAsync();

                foreach (MessageSendLog o in entityList)
                {
                    //_logger.LogInformation($"MessageSendLog: {JsonConvert.SerializeObject(o, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                    var apiToken = await _apiTokenRepository.Query().Where(item => item.UserId == o.UserId).FirstOrDefaultAsync();
                    if (apiToken != null)
                    {
                        //_logger.LogInformation($"apiToken: {JsonConvert.SerializeObject(apiToken, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                        string title = (o.Title?.Trim() ?? string.Empty);
                        string content = (o.Content?.Trim() ?? string.Empty);
                        if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(content) && !string.IsNullOrEmpty(apiToken.DeviceToken))
                        {
                            try
                            {
                                //TODO 找出未讀的訊息與訂單加總
                                int nonReadCount = _messageSendLogService.QueryNonReadCount(apiToken.UserId);
                                var result = await _firebaseMessagingService.SendMessageAsync(apiToken.DeviceToken, title, content, nonReadCount);
                                o.PushSendTime = currDateTime;
                                await _messageSendLogRepo.SaveChangesAsync();
                                _logger.LogInformation($"{execDesc}成功，result：{result}");
                            }
                            catch (Exception ex)
                            {
                                string errmsg = ex.Message;
                                o.IsCancel = true;
                                o.PushSendTime = currDateTime;
                                o.ErrorMessage = errmsg.Length > 255 ? errmsg.Substring(0, 255) : errmsg;
                                await _messageSendLogRepo.SaveChangesAsync();
                                _logger.LogError(ex, $"{execDesc}失敗，發生例外");
                            }
                        }
                        else if (string.IsNullOrEmpty(apiToken.DeviceToken))
                        {
                            string errmsg = "DeviceToken 為 NULL";
                            o.IsCancel = true;
                            o.PushSendTime = currDateTime;
                            o.ErrorMessage = errmsg.Length > 255 ? errmsg.Substring(0, 255) : errmsg;
                            await _messageSendLogRepo.SaveChangesAsync();
                            _logger.LogWarning($"{execDesc}失敗，{errmsg}");
                        }
                    }
                }
                _logger.LogInformation($"{execDesc}結束");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生例外");
                return BadRequest();
            }
        }

        #region 每日點數交易統計

        // 建議：過晚上12點後就可以呼叫該 UserPointDailyClose 了，需要比以下的 UserPointReport 排程先執行，這樣製作報表時才有資料可抓
        [HttpGet("userPointDailyClose")]
        public async Task<IActionResult> UserPointDailyClose(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAuth()) { return Forbid(); }

            var actionName = nameof(UserPointDailyClose);

            try
            {
                _logger.LogInformation($"{actionName} 開始執行");
                var isSuccess = await _dailyTradeSummaryScheduleService.UserPointDailyClose(startDate, endDate);

                _logger.LogInformation($"{actionName} 執行結果 isSuccess: {isSuccess}");
                _logger.LogInformation($"{actionName} 結束執行");
                return Ok(isSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{actionName} 失敗，發生例外");

                return BadRequest();
            }
        }

        [HttpGet("userPointReport")]
        public async Task<IActionResult> UserPointReport(DateTime? startDate)
        {
            if (!IsAuth()) { return Forbid(); }

            var actionName = nameof(UserPointReport);

            try
            {
                _logger.LogInformation($"{actionName} 開始執行");
                var isSuccess = await _dailyTradeSummaryScheduleService.PointCheck(startDate);

                _logger.LogInformation($"{actionName} 執行結果 isSuccess: {isSuccess}");
                _logger.LogInformation($"{actionName} 結束執行");

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{actionName} 失敗，發生例外");

                return BadRequest();
            }
        }

        #endregion 每日點數交易統計


        /// <summary>
        /// 任官點數發放計算
        /// </summary>
        /// <param name="isFirstDayOfYear">true: 年末計算; false: 每日計算 </param>
        /// <returns></returns>
        [HttpGet("ec-military-points-calculate")]
        public async Task<IActionResult> UpdateMilitaryPointsDaily()
        {
            if (!IsAuth()) { return Forbid(); }

            DateTime currentDate = DateTime.Now;
            bool isFirstDayOfYear = currentDate.DayOfYear == 1;
            string execDesc = $"{(isFirstDayOfYear ? "年度" : "每日")}任官點數發放計算";
            try
            {
                _logger.LogInformation($"{execDesc}開始，isFirstDayOfYear:{isFirstDayOfYear}");
                DailyUpdateMilitaryPointsForm result = await _MilitaryPointsService.MilitaryPointsCalculate(isFirstDayOfYear);
                _logger.LogInformation($"{execDesc}結束，result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }


        /// <summary>
        /// 發送訂單未取貨通知
        /// </summary>
        [HttpGet("sendOrderNotPickedUpNotification")]
        public async Task<IActionResult> sendOrderNotPickedUpNotification()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "發送訂單未取貨通知";
            _logger.LogInformation($"{execDesc}開始");
            try
            {
                _logger.LogInformation($"{execDesc}，呼叫service");

                bool success = await _orderNoticeService.OrderNotPickedUp();

                _logger.LogInformation($"{execDesc} 結束");

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生例外");
                return BadRequest();
            }
        }

        /// <summary>
        /// 商品自動上下架
        /// </summary>
        [HttpGet("autoChangePublished")]
        public async Task<IActionResult> AutoChangePublished()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "商品自動上下架";
            _logger.LogInformation($"{execDesc}開始");
            try
            {

                bool success = await _productService.AutoChangePublished();
                _logger.LogInformation($"{execDesc}結束");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}失敗，發生例外");
                return BadRequest();
            }
        }

        /// <summary>
        /// 綠界部分退款
        /// </summary>
        [HttpGet("ecpayPartialRefund")]
        public async Task<IActionResult> EcpayPartialRefund()
        {
            if (!IsAuth()) { return Forbid(); }

            _logger.LogInformation("Begin Schedule: EcpayPartialRefund");
            string LOG_MSG_PREFIX = "綠界部分退款";
            try
            {
                List<EcpayPartialRefundQueue> list = _ecPayService.GetPartialRefundQueue();
                // 一筆一筆做，並停1秒，省的綠界死
                foreach (EcpayPartialRefundQueue o in list)
                {
                    long id = o.Id;
                    try
                    {
                        var res = await _ecPayService.PartialRefund(o);
                        _logger.LogInformation("{LOG_MSG_PREFIX}成功，Id：{id}。", LOG_MSG_PREFIX, id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "{LOG_MSG_PREFIX}異常，Id：{id}。", LOG_MSG_PREFIX, id);
                    }
                    Thread.Sleep(1000);
                }
                _logger.LogInformation("End Schedule: EcpayPartialRefund");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{LOG_MSG_PREFIX}異常", LOG_MSG_PREFIX);
                _logger.LogInformation("End Schedule: EcpayPartialRefund");
                return BadRequest();
            }
        }

        /// <summary>
        /// 建立報表資料並寄送email
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpGet("createAndSendExcel")]
        public IActionResult CreateAndSendExcel()
        {
            _logger.LogInformation($"開始建立報表資料並寄送email");
            if (!IsAuth()) { return Forbid(); }
            List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();

            try
            {
                _logger.LogInformation($"開始查詢點數異常");
                var resultList = _reportService.QueryUserPaymentReport();
                byte[] data = new ExcelUtil().ExportExcel("點數異常", "點數異常"
                     , new string[] { "會員ID", "總共付款", "總共點數", "訂單總金額", "會員現有點數", "總共點數+會員現有點數" }
                     , new string[] { "UserId", "TotalPayment", "TotalMilitaryPoints", "TotalProductAmount", "AvailableMilitaryPoints", "TotalMilitaryPointsAndAvailableMilitaryPoints" }
                , resultList);
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "點數異常報表", "點數異常報表", data, "點數異常_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryUserPaymentReport", "查詢點數異常成功。");
                result.Add(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢點數異常發生錯誤");
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryUserPaymentReport", "查詢點數異常發生錯誤。");
                result.Add(res);
            }

            try
            {
                _logger.LogInformation($"開始查詢註冊會員數");
                var resultList = _reportService.QueryTotalRegisterUserReport();
                byte[] data = new ExcelUtil().ExportExcel("查詢註冊會員數", "查詢註冊會員數"
                     , new string[] { "會員總數", "註冊會員總數" }
                     , new string[] { "TotalUser", "TotalRegisterUser" }
                , resultList);
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "註冊會員數報表", "註冊會員數報表", data, "註冊會員數_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryTotalRegisterUserReport", "查詢註冊會員數成功。");
                result.Add(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢註冊會員數發生錯誤");
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryTotalRegisterUserReport", "查詢註冊會員數發生錯誤。");
                result.Add(res);
            }

            try
            {
                _logger.LogInformation($"開始查詢未退貨/取消訂單總數");
                var resultList = _reportService.QueryNotCancelOrderReport();
                byte[] data = new ExcelUtil().ExportExcel("未退貨取消訂單總數", "未退貨取消訂單總數"
                     , new string[] { "未退貨/取消訂單總數", "總花費公費點數", "總花費自費金額", "總訂單金額(自費+公費)" }
                     , new string[] { "TotalOrders", "TotalMilitaryPoints", "TotalPayment", "TotalProductAmount" }
                , resultList);

                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "未退貨取消訂單總數報表", "未退貨取消訂單總數報表", data, "未退貨取消訂單總數_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryNotCancelOrderReport", "查詢未退貨/取消訂單總數成功。");
                result.Add(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢未退貨/取消訂單總數發生錯誤");
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryNotCancelOrderReport", "查詢未退貨/取消訂單總數發生錯誤。");
                result.Add(res);
            }

            try
            {
                _logger.LogInformation($"開始查詢未退貨/取消訂單的品項總數");
                var resultList = _reportService.QueryNotCancelOrderProductDetailReport();
                byte[] data = new ExcelUtil().ExportExcel("未退貨取消訂單的品項總數", "未退貨取消訂單的品項總數總數"
                     , new string[] { "商品編號", "品項總數" }
                     , new string[] { "ProductBarCode", "TotalCount" }
                , resultList);

                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "未退貨取消訂單的品項報表", "未退貨取消訂單的品項報表", data, "未退貨取消訂單的品項_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryNotCancelOrderProductDetailReport", "查詢未退貨/取消訂單的品項總數成功。");
                result.Add(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢未退貨/取消訂單的品項總數發生錯誤");
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryNotCancelOrderProductDetailReport", "查詢未退貨/取消訂單的品項總數發生錯誤。");
                result.Add(res);
            }

            try
            {
                _logger.LogInformation($"開始查詢訂單與明細的點數/自費/總金額不符合的資料");
                var resultList = _reportService.QueryOrderComparePaymentReport();
                byte[] data = new ExcelUtil().ExportExcel("訂單與明細的金額不符合的資料", "訂單與明細的金額不符合的資料"
                     , new string[] { "訂單來源", "POSTORENO", "成立日期", "訂單狀態", "個人代碼", "手機號碼", "訂單點數", "訂單自費", "訂單總金額", "明細點數", "明細自費", "明細總金額" }
                     , new string[] { "OrderSource", "PosStoreNo", "CreatedOn", "OrderStatus", "MilitaryNumber", "PhoneNumber", "TotalMilitaryPoints", "TotalPayment", "TotalProductAmount", "DetailTotalMilitaryPoints", "DetailTotalPayment", "DetailTotalPrice" }
                , resultList);

                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "訂單與明細的金額不符合的資料", "訂單與明細的金額不符合的資料", data, "訂單與明細的金額不符合_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryOrderComparePaymentReport", "查詢訂單與明細的點數/自費/總金額不符合的資料成功。");
                result.Add(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單與明細的點數/自費/總金額不符合的資料發生錯誤");
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryOrderComparePaymentReport", "查詢訂單與明細的點數/自費/總金額不符合的資料發生錯誤。");
                result.Add(res);
            }

            try
            {
                _logger.LogInformation($"開始查詢訂單應開立而未開立發票的資料");
                var resultList = _reportService.QueryOrderNoInvoiceReport();
                byte[] data = new ExcelUtil().ExportExcel("訂單應開立而未開立發票的資料", "訂單應開立而未開立發票的資料"
                     , new string[] { "訂單來源", "POSTORENO", "成立日期", "訂單狀態", "個人代碼", "手機號碼", "訂單自費", "付款方式", "發票金額" }
                     , new string[] { "OrderSource", "PosStoreNo", "CreatedOn", "OrderStatus", "MilitaryNumber", "PhoneNumber", "TotalPayment", "PaymentMethod", "InvoiceAmount" }
                , resultList);

                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "訂單應開立而未開立發票的資料", "訂單應開立而未開立發票的資料", data, "訂單應開立而未開立發票_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryOrderNoInvoiceReport", "查詢訂單應開立而未開立發票的資料成功。");
                result.Add(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢訂單應開立而未開立發票的資料發生錯誤");
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QueryOrderNoInvoiceReport", "查詢訂單應開立而未開立發票的資料發生錯誤。");
                result.Add(res);
            }

            try
            {
                _logger.LogInformation($"開始查詢銷售/退貨單報表");
                var resultList = _reportService.QuerySalesAndReturnOrderReport();
                byte[] data = new ExcelUtil().ExportExcel("銷售退貨單報表", "銷售退貨單報表"
                     , new string[] { "EC銷貨訂單總數", "EC總公費點數", "EC總自費金額", "EC銷貨訂單總金額(自費+公費)", "EC銷售商品總數"
                                     ,"EC退貨訂單總數", "EC總公費點數", "EC總自費金額", "EC退貨訂單總金額(自費+公費)", "EC退貨商品總數"
                                     ,"POS銷貨訂單總數", "POS總公費點數", "POS總自費金額", "POS銷貨訂單總金額(自費+公費)", "POS銷售商品總數"
                                     ,"POS退貨訂單總數", "POS總公費點數", "POS總自費金額", "POS退貨訂單總金額(自費+公費)", "POS退貨商品總數"}
                     , new string[] { "EC_Sale_Order_Count", "EC_Sale_Order_TotalMilitaryPoints", "EC_Sale_Order_TotalPayment", "EC_Sale_Order_TotalAmount", "EC_Sale_Order_DetailsCount"
                                     ,"EC_Return_Order_Count", "EC_Return_Order_TotalMilitaryPoints", "EC_Return_Order_TotalPayment", "EC_Return_Order_TotalAmount", "EC_Return_Order_DetailsCount"
                                     ,"POS_Sale_Order_Count", "POS_Sale_Order_TotalMilitaryPoints", "POS_Sale_Order_TotalPayment", "POS_Sale_Order_TotalAmount", "POS_Sale_Order_DetailsCount"
                                     ,"POS_Return_Order_Count", "POS_Return_Order_TotalMilitaryPoints", "POS_Return_Order_TotalPayment", "POS_Return_Order_TotalAmount", "POS_Return_Order_DetailsCount"}
                , resultList);
                //測試用寄信
                DateTime now = DateTime.Now;
                string timeNo = now.ToString("yyyyMMddHHmmss");
                string[] emails = SimplConstants.REPORT_EMAIL.Split(",");
                foreach (string email in emails)
                {
                    _emailSender.SendEmailWithFileAsync(email, "銷售退貨單報表", "銷售退貨單報表", data, "銷售退貨單報表_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }
                //_emailSender.SendEmailWithFileAsync(SimplConstants.REPORT_EMAIL, "test", "test", data, "未退貨取消訂單的品項_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QuerySalesAndReturnOrderReport", "查詢銷售/退貨單報表成功。");
                result.Add(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢銷售/退貨單報表發生錯誤");
                Dictionary<string, string> res = new Dictionary<string, string>();
                res.Add("QuerySalesAndReturnOrderReport", "查詢銷售/退貨單報表發生錯誤。");
                result.Add(res);
            }

            return Json(result);
        }

        /// <summary>
        /// 紅利點數發放計算
        /// </summary>
        /// <returns></returns>
        [HttpGet("ec-bonus-clean-issue-calculate")]
        public async Task<IActionResult> cleanAndIssueBonus()
        {
            if (!IsAuth()) { return Forbid(); }

            DateTime currentDate = DateTime.Now;
            string execDesc = $"月初紅利點數發放計算";
            try
            {
                _logger.LogInformation($"{execDesc}開始");
                DailyUpdateMilitaryPointsForm result = await _bonuspointsService.BonusPointsCalculate();
                _logger.LogInformation($"{execDesc}結束，result:{JsonConvert.SerializeObject(result, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 檢查可預購商品的預購庫存批次
        /// 檢查條件：
        /// 1.上架商品 
        /// 2.商品為可預購商品  
        /// 3.商品可使用的預購庫存(1.數量大於0 2.日期大於今天 3.不是保留庫存)
        /// 4.(最晚預購庫存 - 今天) < 60天
        /// </summary>
        /// <returns></returns>
        [HttpGet("Check-PreOrder-Quantity")]
        public async Task<IActionResult> CheckPreOrderQuantity()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "檢查可預購商品的預購庫存批次";
            try
            {
                _logger.LogInformation($"{execDesc} 開始(Controller)");
                Dictionary<string, object> res = new Dictionary<string, object>();
                var resultList = _catalogService.CheckPreOrderQuantity();
                byte[] data = new ExcelUtil().ExportExcel("須補預購庫存商品列表", "須補預購庫存商品列表"
                     , new string[] { "商品貨號", "原因" }
                     , new string[] { "ProductBarCode", "Note" }
                , resultList);

                DateTime now = DateTime.Now;
                string[] emails = new string[] { };
                string timeNo = now.ToString("yyyyMMddHHmmss");
                var values = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.WORKINGHOUSE_EMAIL).FirstOrDefault();
                if (values != null)
                {
                    emails = values.Value.Split(",");
                }
                else
                {
                    res = new Dictionary<string, object>
                    {
                        { "success", false },
                        { "message", $"{execDesc} 失敗，找不到電子信箱。" }
                    };
                    return Json(res);
                }

                //string[] emails = { "leo.lo@ebti.com.tw" };
                foreach (string email in emails)
                {
                    await _emailSender.SendEmailWithFileAsync(email, "須補預購庫存商品列表", "須補預購庫存商品列表", data, "須補預購庫存商品列表_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                }

                res = new Dictionary<string, object>
                {
                    { "success", true },
                    { "message", $"{execDesc}成功。" }
                };

                _logger.LogInformation($"{execDesc} 結束(Controller)");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 每月20號針對當月生日紅利尚未使用完畢人員,發送推播提醒
        /// </summary>
        /// <returns></returns>
        [HttpGet("Bonus-Not-Used-Up-Remind")]
        public async Task<IActionResult> BonusNotUsedUpRemind()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "生日紅利尚未使用完畢人員推播";
            try
            {
                _logger.LogInformation($"{execDesc}開始");
                await _bonuspointsService.BonusNotUsedUpRemind();
                _logger.LogInformation($"{execDesc}結束");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 自動完成訂單
        /// </summary>
        /// <returns></returns>
        [HttpGet("Auto-Finish-Order")]
        public async Task<IActionResult> AutoFinishOrder()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "自動完成訂單";
            try
            {
                _logger.LogInformation($"{execDesc}開始");
                await _orderService.AutoFinishOrder();
                _logger.LogInformation($"{execDesc}結束");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 自動取消訂單
        /// 訂單狀態為101和102，若超過24小時未變成110，取消訂單和發推播Email通知。
        /// </summary>
        /// <returns></returns>
        [HttpGet("Auto-Cancel-Order")]
        public async Task<IActionResult> AutoCancelOrder()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "自動取消訂單";
            try
            {
                _logger.LogInformation($"{execDesc}開始");
                await _orderService.AutoCancelOrder();
                _logger.LogInformation($"{execDesc}結束");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }
        private bool IsAuth()
        {
            _logger.LogDebug("remoteIpAddress: {remoteIpAddress}", HttpContext.Connection.RemoteIpAddress);
            return new List<string> { "::1", "localhost", "127.0.0.1" }.Contains(HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty);
        }


        [HttpGet("Check-NoPickUpCanceledOrder")]
        public async Task<IActionResult> CheckNoPickUpCanceledOrder()
        {
            if (!IsAuth()) { return Forbid(); }

            string execDesc = "未取貨退貨未回倉商品明細";
            bool success = false;
            string message = string.Empty;
            try
            {
                _logger.LogInformation($"{execDesc} 開始");
                Dictionary<string, object> res = new Dictionary<string, object>();
                _logger.LogInformation($"{execDesc} call service");
                var result = await _orderService.CheckNoPickUpCanceledReturnOrder();
                DateTime now = DateTime.Now;
                if (result.ContainsKey("success") && (bool)result["success"])
                {
                    if (result.ContainsKey("data"))
                    {
                        byte[] excel = (byte[])result["data"];
                        string timeNo = now.ToString("yyyyMMddHHmmss");
                        //string[] emails = { "megan.lai@ebti.com.tw" };
                        string[] emails = new string[] { };
                        var values = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.WORKINGHOUSE_EMAIL).FirstOrDefault();
                        if (values != null)
                        {
                            emails = values.Value.Split(",");
                        }
                        else
                        {
                            res = new Dictionary<string, object>
                            {
                                { "success", false },
                                { "message", $"{execDesc} 失敗，找不到電子信箱。" }
                            };
                            return Json(res);
                        }
                        foreach (string email in emails)
                        {
                            await _emailSender.SendEmailWithFileAsync(email, "未取貨退貨未回倉商品明細", "未取貨退貨未回倉商品明細", excel, "未取貨退貨未回倉商品明細_" + timeNo + ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", false);
                        }
                        success = true;
                        //resp.TryGetValue("message", out object msgValue)
                        message = result.ContainsKey("message") ? result["message"].ToString() : "查詢成功";
                    }
                    else
                    {
                        success = true;
                        message = result.ContainsKey("message") ? result["message"].ToString() : "查無資料";
                    }
                }
                else
                {
                    success = false;
                    message = result.ContainsKey("message") ? result["message"].ToString() :"查詢失敗";
                }
                
                res.Add("success", success);
                res.Add("message", message);

                _logger.LogInformation($"{execDesc} 結束");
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
