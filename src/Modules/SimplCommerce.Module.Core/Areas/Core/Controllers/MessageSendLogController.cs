using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/messageSendLog")]
    public class MessageSendLogController : Controller
    {
        private readonly IMessageSendLogService _messageSendLogServiceRepository;
        private readonly ILogger _logger;

        public MessageSendLogController(IMessageSendLogService messageSendLogServiceRepository, ILoggerFactory loggerFactory)
        {
            _messageSendLogServiceRepository = messageSendLogServiceRepository;
            _logger = loggerFactory.CreateLogger<MessageSendLogController>();
        }

        /// <summary>
        /// 查詢發送推播/簡訊/Email紀錄列表        
        /// </summary>
        /// <returns></returns>
        [HttpPost("query/messageSendLogList")]
        public IActionResult QueryMessageSendLogList([FromBody] MessageSendLogForm form)
        {
            try
            {
                var resultList = _messageSendLogServiceRepository.GetMessageSendLogList(form);

                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢發送推播/簡訊/Email紀錄列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢系統通知批次列表        
        /// </summary>
        /// <returns></returns>
        [HttpPost("query/messageBatchList")]
        public IActionResult QueryMessageSendLogBatchList([FromBody] MessageSendBatchForm form)
        {
            try
            {
                var resultList = _messageSendLogServiceRepository.GetMessageBatchList(form);

                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢系統通知批次列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查詢系統通知批次
        /// </summary>
        /// <returns></returns>
        [HttpGet("query/messageBatch/{id}")]
        public IActionResult QueryMessageSendBatch(long id)
        {
            try
            {
                var res = new Dictionary<string, object>();
                var result = _messageSendLogServiceRepository.GetMessageSendBatch(id);

                res.Add("detail", result);
                res.Add("success", 200);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢系統通知批次發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 建立系統通知批次    
        /// </summary>
        /// <returns></returns>
        [HttpPost("query/CreateMessageSendBatch")]
        public IActionResult CreateMessageSendBatch([FromBody] PostMessageSendBatchForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                string message = "";
                int code = 0;
                if (string.IsNullOrEmpty(form.Title) || form.Title.Equals("")) message += "請輸入標題<br>";
                if (string.IsNullOrEmpty(form.Content) || form.Content.Equals("")) message += "請輸入內容<br>";
                if (form.Type == 0) message += "請選擇通知類別<br>";
                if (!form.IsRightNow && form.ScheduledDate == null) message += "若非立即發送，請填寫發送時間<br>";
                if (form.ScheduledDate != null && DateTime.Compare(((DateTimeOffset)form.ScheduledDate).ToLocalTime().DateTime, DateTime.Now) < 1) message += "預計發送時間不可選擇過去時間<br>";
                if (!form.IsPush && !form.IsEmail && !form.IsSms) message += "請至少選擇一項通知項目<br>";

                if (message != "")
                {
                    code = 400;
                    res.Add("code", code);
                    res.Add("message", message);
                    _logger.LogWarning("建立系統通知批次結束");
                    return Json(res);
                }

                code = _messageSendLogServiceRepository.CreateMessageSendBatch(form).Result;

                if (code == 200)
                {
                    message = "建立系統通知批次完成";
                }
                else
                {
                    message = "建立系統通知批次失敗";
                }

                res.Add("code", code);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "建立系統通知批次發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 編輯系統通知批次    
        /// </summary>
        /// <returns></returns>
        [HttpPost("query/EditMessageSendBatch")]
        public IActionResult EditMessageSendBatch([FromBody] PostMessageSendBatchForm form)
        {
            try
            {
                var res = new Dictionary<string, object>();
                string message = "";
                int code = 0;
                if (string.IsNullOrEmpty(form.Title) || form.Title.Equals("")) message += "請輸入標題<br>";
                if (string.IsNullOrEmpty(form.Content) || form.Content.Equals("")) message += "請輸入內容<br>";
                if (form.Type == 0) message += "請選擇通知類別<br>";
                if (!form.IsRightNow && form.ScheduledDate == null) message += "若非立即發送，請填寫發送時間<br>";
                if (form.IsRightNow && form.IsCancel == true) message += "\"是否立即發送\"及\"是否取消\"不可以同時勾選";
                if (form.ScheduledDate != null && DateTime.Compare(((DateTimeOffset)form.ScheduledDate).ToLocalTime().DateTime, DateTime.Now) < 1) message += "預計發送時間不可選擇過去時間<br>";
                if (!form.IsPush && !form.IsEmail && !form.IsSms) message += "請至少選擇一項通知項目<br>";

                if (message != "")
                {
                    code = 400;
                    res.Add("code", code);
                    res.Add("message", message);
                    _logger.LogWarning("編輯系統通知批次結束");
                    return Json(res);
                }

                code = _messageSendLogServiceRepository.EditMessageSendBatch(form).Result;

                if (code == 200)
                {
                    message = "編輯系統通知批次完成";
                }
                else
                {
                    message = "編輯系統通知批次失敗";
                }

                res.Add("code", code);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "編輯系統通知批次發生錯誤");
                return BadRequest();
            }
        }
    }
}
