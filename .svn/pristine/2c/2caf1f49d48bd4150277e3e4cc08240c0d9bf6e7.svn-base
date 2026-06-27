using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Orders.Models;
using SixLabors.ImageSharp.ColorSpaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SimplCommerce.Module.Core.Services
{
    public class MessageSendLogService : IMessageSendLogService
    {
        private const int SEND_CLASS_MILITARYNUMBER = 101;
        private const int SEND_CLASS_PHONENUMBER = 102;

        private readonly ILogger _logger;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<MessageSendBatch> _messageSendBatchRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;

        public MessageSendLogService(IRepository<User> userRepository
            , IApiLogService apiLogServiceRepository
            , IWorkContext workContext
            , IRepository<MessageSendLog> messageSendLogRepository
            , IRepository<MessageSendBatch> messageSendBatchRepository
            , IRepository<Order> orderRepository
            , IRepository<SystemValue> systemValueRepository
            , ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _userRepository = userRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _messageSendBatchRepository = messageSendBatchRepository;
            _orderRepository = orderRepository;
            _systemValueRepository = systemValueRepository;
        }

        public object GetMessageSendLogList(MessageSendLogForm form)
        {
            string execDesc = "推播記錄查詢";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form)}");
            int pageSize = 20;
            var query = _messageSendLogRepository.Query()
                    .Join(
                        _userRepository.Query(),
                        messageSendLog => messageSendLog.UserId,
                        user => user.Id,
                        (messageSendLog, user) => new { MessageSendLog = messageSendLog, User = user }
                    )
                    .Where(joinResult =>
                        (string.IsNullOrEmpty(form.MilitaryNumber) || joinResult.User.MilitaryNumber == form.MilitaryNumber)
                        && (form.Type == 0 || joinResult.MessageSendLog.Type == form.Type)
                        && (string.IsNullOrEmpty(form.PhoneNumber) || joinResult.MessageSendLog.PhoneNumber == form.PhoneNumber)
                        && (string.IsNullOrEmpty(form.Nickname) || joinResult.User.Nickname == form.Nickname)
                        && (form.CreatedOnStart == null || joinResult.MessageSendLog.CreatedOn > form.CreatedOnStart)
                        && (form.CreatedOnEnd == null || joinResult.MessageSendLog.CreatedOn <= form.CreatedOnEnd.Value.AddDays(1))
                    )
                    .OrderByDescending(joinResult => joinResult.MessageSendLog.CreatedOn);
            var totalRecords = query.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);


            var list = query.Skip((form.Page - 1) * pageSize)
                    .Take(pageSize).Select(x => new
                    {
                        x.MessageSendLog.IsPush,
                        x.MessageSendLog.IsSms,
                        x.MessageSendLog.IsEmail,
                        x.MessageSendLog.IsRead,
                        x.MessageSendLog.Type,
                        x.MessageSendLog.Title,
                        x.MessageSendLog.Content,
                        x.MessageSendLog.PhoneNumber,
                        x.MessageSendLog.Email,
                        x.MessageSendLog.PushSendTime,
                        x.MessageSendLog.EmailSendTime,
                        x.MessageSendLog.SmsSendTime,
                        x.MessageSendLog.CreatedOn,
                        x.User.MilitaryNumber,
                        x.User.Nickname
                    }).ToList();

            var data = new
            {
                list,
                totalPages,
                totalRecords,
                form.Page,
            };

            return data;
        }

        public object GetMessageBatchList(MessageSendBatchForm form)
        {
            string execDesc = "系統通知批次清單查詢";
            _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form)}");
            int pageSize = 20;

            var query = _messageSendBatchRepository.Query()
                .Include(x => x.CreatedBy)
                .Include(x => x.LatestUpdatedBy)
                .Where(x => (String.IsNullOrEmpty(form.Keyword) || x.Title.Contains(form.Keyword) || x.Content.Contains(form.Keyword))
                    && (form.Type == 0 || form.Type == x.Type)
                    && (form.SendStatus == 0 || form.SendStatus == x.SendStatus)
                    && (form.SendClass == 0 || form.SendClass == x.SendClass))
                .Select(x => new
                {
                    x.Id,
                    x.Title,
                    x.IsEmail,
                    x.IsPush,
                    x.IsSms,
                    x.Type,
                    x.ScheduledDate,
                    x.CreatedById,
                    CreatedName = x.CreatedBy.FullName,
                    x.CreatedOn,
                    x.LatestUpdatedById,
                    LatestUpdatedName = x.LatestUpdatedBy.FullName,
                    x.LatestUpdatedOn,
                    x.SendClass,
                    x.SendStatus
                })
                .OrderBy(x => x.SendStatus)
                .ThenBy(x => x.CreatedOn);

            var totalRecords = query.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var list = query.Skip((form.Page - 1) * pageSize).Take(pageSize).ToList();

            var data = new
            {
                list,
                totalPages,
                totalRecords,
                form.Page,
            };

            _logger.LogInformation($"{execDesc} 結束");
            return data;
        }

        public MessageSendBatch GetMessageSendBatch(long id)
        {
            string execDesc = "系統通知批次查詢";
            _logger.LogInformation($"{execDesc}開始；參數:{id}");

            var query = _messageSendBatchRepository.Query()
                .Include(x => x.CreatedBy)
                .Include(x => x.LatestUpdatedBy)
                .Where(x => x.Id == id)
                .FirstOrDefault();

            _logger.LogInformation($"{execDesc}結束");
            return query;
        }

        /// <summary>
        /// 後臺-建立系統通知批次
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<int> CreateMessageSendBatch(PostMessageSendBatchForm form)
        {
            string exeDesc = "建立系統通知批次";
            int code = 0;
            int count = 0;

            #region 系統操作紀錄
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>();

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.ADD,
                FunctionId = FunctionConstants.MESSAGESENDLOGFORM,
                OperationTable = DataBaseConstants.SYSTEM_MESSAGESENDLOG + ',' + DataBaseConstants.SYSTEM_MESSAGESENDBATCH,
                UserIp = userIp,
                OperationTime = now
            };
            #endregion

            using var transactionMessage = _messageSendLogRepository.BeginTransaction();
            try
            {
                _logger.LogInformation($"{exeDesc} 開始，參數{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                #region 系統通知發送批次紀錄
                //系統通知發送批次紀錄
                MessageSendBatch batch = new MessageSendBatch
                {
                    IsPush = form.IsPush,
                    IsSms = form.IsSms,
                    IsEmail = form.IsEmail,
                    Type = form.Type,
                    Title = form.Title,
                    Content = form.Content,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.IsRightNow ? null : ((DateTimeOffset)form.ScheduledDate).ToLocalTime().DateTime,
                    PushSendTime = form.IsRightNow ? now : null,
                    CreatedOn = now,
                    CreatedById = currentUser.Id,
                    LatestUpdatedById = currentUser.Id,
                    LatestUpdatedOn = now,
                    SendStatus = form.IsRightNow ? SendStatus.FINISH : SendStatus.WAIT
                };

                //發送對象類別
                if (!String.IsNullOrEmpty(form.MilitaryNumber))
                {
                    batch.MilitaryNumberList = form.MilitaryNumber;
                    batch.SendClass = SEND_CLASS_MILITARYNUMBER;
                }
                else if (!String.IsNullOrEmpty(form.PhoneNumber))
                {
                    batch.PhoneNumberList = form.PhoneNumber;
                    batch.SendClass = SEND_CLASS_PHONENUMBER;
                }
                else
                {
                    batch.SendClass = form.MemberType.Value;
                }

                _messageSendBatchRepository.Add(batch);
                await _messageSendBatchRepository.SaveChangesAsync();
                #endregion

                #region 系統通知發送紀錄
                code = InsertMessageSendLogData(batch, currentUser.Id, ref count);
                #endregion

                if (code == 200)
                {
                    operationData.Add("SendClass", batch.SendClass);
                    operationData.Add("Title", batch.Title);
                    operationData.Add("System_MsbId", batch.Id);

                    sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationDataCount = count + 1;

                    _apiLogServiceRepository.AddOperationLog(sol);

                    transactionMessage.Commit();
                    _logger.LogInformation($"{exeDesc} 結束");
                    return code;
                }
                else
                {
                    _logger.LogWarning($"{exeDesc} 發送失敗");
                    transactionMessage.Rollback();
                    return code;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"{exeDesc} Error ex: {ex}");
                transactionMessage.Rollback();
                return 400;
            }
        }

        /// <summary>
        /// 後臺-編輯系統通知批次
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<int> EditMessageSendBatch(PostMessageSendBatchForm form)
        {
            string exeDesc = "編輯系統通知批次";
            int code = 0;

            #region 系統操作紀錄
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>();
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            bool isChange = false;
            int count = 0;

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                OperationType = OperationType.MODIFY,
                FunctionId = FunctionConstants.MESSAGESENDLOGFORM,
                OperationTable = DataBaseConstants.SYSTEM_MESSAGESENDLOG + ',' + DataBaseConstants.SYSTEM_MESSAGESENDBATCH,
                UserIp = userIp,
                OperationTime = now
            };
            #endregion

            using var transactionMessage = _messageSendLogRepository.BeginTransaction();
            try
            {
                _logger.LogInformation($"{exeDesc} 開始，參數{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

                var batch = _messageSendBatchRepository.Query().Where(x => x.Id == form.Id).FirstOrDefault();
                //int sendClass = form.MilitaryNumber == null ? form.MemberType.Value : 4;
                int sendClass = form.MemberType != null ? form.MemberType.Value : !String.IsNullOrEmpty(form.MilitaryNumber) ? SEND_CLASS_MILITARYNUMBER : SEND_CLASS_PHONENUMBER;

                var systemValue = _systemValueRepository.Query().Where(x => x.Type == SimplConstants.MEMBERTYPE).Select(x => int.Parse(x.Value)).ToList();

                //檢查messageSendBatch是否有資料
                if (batch == null)
                {
                    transactionMessage.Rollback();
                    _logger.LogInformation($"{exeDesc} 結束，查無系統通知批次");
                    return 401;
                }

                #region 判斷區塊
                //判斷"是否推播"是否有變動
                if (form.IsPush != batch.IsPush)
                {
                    beforeData.Add("IsPush", batch.IsPush);
                    batch.IsPush = form.IsPush;
                    afterData.Add("IsPush", batch.IsPush);
                    isChange = true;
                }

                //判斷"是否發送簡訊"是否有變動
                if (form.IsSms != batch.IsSms)
                {
                    beforeData.Add("IsSms", batch.IsSms);
                    batch.IsSms = form.IsSms;
                    afterData.Add("IsSms", batch.IsSms);
                    isChange = true;
                }

                //判斷"是否發送電子信箱"是否有變動
                if (form.IsEmail != batch.IsEmail)
                {
                    beforeData.Add("IsEmail", batch.IsEmail);
                    batch.IsEmail = form.IsEmail;
                    afterData.Add("IsEmail", batch.IsEmail);
                    isChange = true;
                }

                //判斷通知類別是否有變動
                if (form.Type != batch.Type)
                {
                    beforeData.Add("Type", batch.Type);
                    batch.Type = form.Type;
                    afterData.Add("Type", batch.Type);
                    isChange = true;
                }

                //判斷標題是否有變動
                if (form.Title != batch.Title)
                {
                    beforeData.Add("Title", batch.Title);
                    batch.Title = form.Title;
                    afterData.Add("Title", batch.Title);
                    isChange = true;
                }

                //判斷內容是否有變動
                if (form.Content != batch.Content)
                {
                    beforeData.Add("Content", batch.Content);
                    batch.Content = form.Content;
                    afterData.Add("Content", batch.Content);
                    isChange = true;
                }

                //判斷是否變更為立即發送
                if (form.IsRightNow != batch.IsRightNow)
                {
                    beforeData.Add("IsRightNow", batch.IsRightNow);
                    batch.IsRightNow = form.IsRightNow;
                    afterData.Add("IsRightNow", batch.IsRightNow);

                    if (form.IsRightNow)
                    {
                        beforeData.Add("PushSendTime", batch.PushSendTime);
                        afterData.Add("PushSendTime", now);
                        batch.PushSendTime = now;

                        beforeData.Add("SendStatus", batch.SendStatus);
                        batch.SendStatus = 2;
                        afterData.Add("SendStatus", batch.SendStatus);
                    }
                    isChange = true;
                }

                DateTime tempTime = ((DateTimeOffset)form.ScheduledDate).ToLocalTime().DateTime;
                //判斷是否變更預計發送時間
                if (tempTime != batch.ScheduledDate)
                {
                    beforeData.Add("ScheduledDate", batch.ScheduledDate);
                    afterData.Add("ScheduledDate", tempTime);
                    batch.ScheduledDate = tempTime;
                    isChange = true;
                }

                //判斷是否取消
                if (form.IsCancel != batch.IsCancel)
                {
                    beforeData.Add("IsCancel", batch.IsCancel);
                    batch.IsCancel = form.IsCancel;
                    afterData.Add("IsCancel", batch.IsCancel);
                    isChange = true;

                    beforeData.Add("SendStatus", batch.SendStatus);
                    if (form.IsCancel == true)
                    {
                        batch.SendStatus = 3;
                    }
                    else
                    {
                        batch.SendStatus = 1;
                    }
                    afterData.Add("SendStatus", batch.IsCancel);
                }
                #endregion

                #region 發送對象
                //判斷發送對象是否有變動
                if (batch.SendClass != sendClass && systemValue.Contains(sendClass))
                {
                    beforeData.Add("SendClass", batch.SendClass);
                    afterData.Add("SendClass", sendClass);
                    batch.SendClass = sendClass;
                    isChange = true;

                    //先刪除原本的
                    var sendLogList = _messageSendLogRepository.Query().Where(x => x.System_MsbId == batch.Id).ToList();
                    _messageSendLogRepository.RemoveRange(sendLogList);

                    //新增 
                    code = InsertMessageSendLogData(batch, currentUser.Id, ref count);
                }
                else
                {
                    //個人代碼
                    if (sendClass == SEND_CLASS_MILITARYNUMBER)
                    {
                        string[] formData = String.IsNullOrEmpty(form.MilitaryNumber) ? Array.Empty<string>() : form.MilitaryNumber.Split(",").Select(x => x.Trim()).ToArray();
                        string[] BatchData = String.IsNullOrEmpty(batch.MilitaryNumberList) ? Array.Empty<string>() : batch.MilitaryNumberList.Split(",").Select(x => x.Trim()).ToArray();
                        var differentElements = formData.Except(BatchData);

                        if (differentElements.Count() > 0)
                        {
                            //有變動 刪除再新增
                            beforeData.Add("MilitaryNumberList", batch.MilitaryNumberList);
                            batch.MilitaryNumberList = form.MilitaryNumber;
                            afterData.Add("MilitaryNumberList", form.MilitaryNumber);
                            isChange = true;

                            beforeData.Add("sendClass", batch.SendClass);
                            batch.SendClass = sendClass;
                            afterData.Add("sendClass", sendClass);

                            //先刪除原本的
                            var sendLogList = _messageSendLogRepository.Query().Where(x => x.System_MsbId == batch.Id).ToList();
                            _messageSendLogRepository.RemoveRange(sendLogList);

                            //新增 
                            code = InsertMessageSendLogData(batch, currentUser.Id, ref count);
                        }
                    }
                    //手機號碼
                    if (sendClass == SEND_CLASS_PHONENUMBER)
                    {
                        string[] formData = String.IsNullOrEmpty(form.PhoneNumber) ? Array.Empty<string>() : form.PhoneNumber.Split(",").Select(x => x.Trim()).ToArray();
                        string[] BatchData = String.IsNullOrEmpty(batch.PhoneNumberList) ? Array.Empty<string>() : batch.PhoneNumberList.Split(",").Select(x => x.Trim()).ToArray();
                        var differentElements = formData.Except(BatchData);

                        if (differentElements.Count() > 0)
                        {
                            //有變動 刪除再新增
                            beforeData.Add("PhoneNumberList", batch.PhoneNumberList);
                            batch.PhoneNumberList = form.PhoneNumber;
                            afterData.Add("PhoneNumberList", batch.PhoneNumberList);
                            isChange = true;

                            beforeData.Add("sendClass", batch.SendClass);
                            batch.SendClass = sendClass;
                            afterData.Add("sendClass", sendClass);

                            //先刪除原本的
                            var sendLogList = _messageSendLogRepository.Query().Where(x => x.System_MsbId == batch.Id).ToList();
                            _messageSendLogRepository.RemoveRange(sendLogList);

                            //新增 
                            code = InsertMessageSendLogData(batch, currentUser.Id, ref count);
                        }
                    }

                    //發送對象都沒有變
                    if (isChange && code == 0)
                    {
                        //先查詢MessageSendLog的List，然後update 
                        var messageSendLogList = _messageSendLogRepository.Query().Where(x => x.System_MsbId == batch.Id).ToList();
                        count = messageSendLogList.Count;

                        List<MessageSendLog> tempList = new List<MessageSendLog>();
                        foreach (var item in messageSendLogList)
                        {
                            if (item.IsPush != batch.IsPush) item.IsPush = batch.IsPush;
                            if (item.IsSms != batch.IsSms) item.IsSms = batch.IsSms;
                            if (item.IsEmail != batch.IsEmail) item.IsEmail = batch.IsEmail;
                            if (item.Title != batch.Title) item.Title = batch.Title;
                            if (item.Content != batch.Content) item.Content = batch.Content;
                            if (item.IsRightNow != batch.IsRightNow) item.IsRightNow = batch.IsRightNow;
                            if (item.ScheduledDate != batch.ScheduledDate) item.ScheduledDate = batch.ScheduledDate;
                            if (item.PushSendTime != batch.PushSendTime) item.PushSendTime = batch.PushSendTime;
                            if (item.Type != batch.Type) item.Type = batch.Type;
                            if (item.IsHtml != batch.IsHtml) item.IsHtml = batch.IsHtml;
                            if (item.IsCancel != batch.IsCancel) item.IsCancel = batch.IsCancel;
                            item.LatestUpdatedOn = now;
                            item.LatestUpdatedById = currentUser.Id;
                            tempList.Add(item);
                        }

                        if (tempList.Count() > 0)
                        {
                            _messageSendLogRepository.SaveChanges();
                        }
                        code = 200;
                    }
                }
                #endregion

                operationData.Add("SendClass", batch.SendClass);
                operationData.Add("Title", batch.Title);
                operationData.Add("System_MsbId", batch.Id);

                sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                sol.OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                sol.OperationDataCount = count;
                _apiLogServiceRepository.AddOperationLog(sol);

                _messageSendBatchRepository.SaveChanges();

                if (code == 200)
                {
                    transactionMessage.Commit();
                    _logger.LogInformation($"{exeDesc} 結束");
                    return code;
                }
                else
                {
                    _logger.LogWarning($"{exeDesc} 失敗，CODE:{code}");
                    transactionMessage.Rollback();
                    return code;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"{exeDesc} Error ex: {ex}");
                transactionMessage.Rollback();
                return 400;
            }
        }

        public DateTime? ConvertUtcToUtcPlus8(DateTime? utcDateTime)
        {
            if (utcDateTime.HasValue)
            {
                TimeZoneInfo taipeiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

                DateTime utcPlus8DateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime.Value, taipeiTimeZone);

                return utcPlus8DateTime;
            }
            else
            {
                return null;
            }
        }

        public int QueryNonReadCount(long userId)
        {
            User u = _userRepository.Query().Where(x => x.Id == userId).FirstOrDefault();
            var nonReadOrderCount = _orderRepository.Query().Where(x => x.CustomerId == u.Id && (x.TransactionType == 1 || x.TransactionType == 3) && x.IsReaded != true).Count();
            var nonReadNotifcationCount = _messageSendLogRepository.Query().Where(x => x.UserId == userId && x.IsPush == true && (x.IsCancel == null || x.IsCancel == false) && x.IsRead != true && x.PushSendTime.HasValue).Count();
            return nonReadOrderCount + nonReadNotifcationCount;
        }
        /// <summary>
        /// 新增系統通知紀錄
        /// </summary>
        /// <param name="batch"></param>
        /// <param name="currentUserId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public int InsertMessageSendLogData(MessageSendBatch batch, long currentUserId, ref int count)
        {
            DateTime now = DateTime.Now;
            List<MessageSendLog> mslList = new List<MessageSendLog>();
            // 判斷 sendClass 
            if (batch.SendClass == SEND_CLASS_MILITARYNUMBER)
            {
                //特定個人代碼
                string[] militaryNumberList = batch.MilitaryNumberList.Split(",").Select(x => x.Trim()).ToArray();

                var filterList = _userRepository.Query()
                    .Where(x => x.RegistrationTime != null
                        && x.DeactivationTime == null
                        && militaryNumberList.Contains(x.MilitaryNumber))
                    .Select(x => new
                    {
                        x.Id,
                        x.Email,
                        x.PhoneNumber,
                        x.MilitaryNumber,
                        x.MemberType
                    })
                    .ToList();

                if (filterList.Count > 0)
                {
                    count = filterList.Count;
                    filterList.ForEach(user =>
                    {
                        MessageSendLog msl = new MessageSendLog()
                        {
                            Title = batch.Title,
                            Content = batch.Content,
                            IsPush = batch.IsPush,
                            IsEmail = batch.IsEmail,
                            IsSms = batch.IsSms,
                            Type = batch.Type,
                            UserId = user.Id,
                            Email = user.Email,
                            PhoneNumber = user.PhoneNumber,
                            IsRightNow = batch.IsRightNow,
                            ScheduledDate = batch.IsRightNow ? null : ((DateTimeOffset)batch.ScheduledDate).ToLocalTime().DateTime,
                            CreatedOn = now,
                            CreatedById = currentUserId,
                            LatestUpdatedOn = now,
                            LatestUpdatedById = currentUserId,
                            System_MsbId = batch.Id,
                            IsCancel = batch.IsCancel
                        };
                        mslList.Add(msl);
                    });
                }
                else
                {
                    return 401;
                }
            }
            else if (batch.SendClass == SEND_CLASS_PHONENUMBER)
            {
                //特定個人代碼
                string[] phoneNumberList = batch.PhoneNumberList.Split(",").Select(x => x.Trim()).ToArray();

                var filterList = _userRepository.Query()
                    .Where(x => x.RegistrationTime != null
                        && x.DeactivationTime == null
                        && phoneNumberList.Contains(x.PhoneNumber))
                    .Select(x => new
                    {
                        x.Id,
                        x.Email,
                        x.PhoneNumber,
                        x.MilitaryNumber,
                        x.MemberType
                    })
                    .ToList();

                if (filterList.Count > 0)
                {
                    count = filterList.Count;
                    filterList.ForEach(user =>
                    {
                        MessageSendLog msl = new MessageSendLog()
                        {
                            Title = batch.Title,
                            Content = batch.Content,
                            IsPush = batch.IsPush,
                            IsEmail = batch.IsEmail,
                            IsSms = batch.IsSms,
                            Type = batch.Type,
                            UserId = user.Id,
                            Email = user.Email,
                            PhoneNumber = user.PhoneNumber,
                            IsRightNow = batch.IsRightNow,
                            ScheduledDate = batch.IsRightNow ? null : ((DateTimeOffset)batch.ScheduledDate).ToLocalTime().DateTime,
                            CreatedOn = now,
                            CreatedById = currentUserId,
                            LatestUpdatedOn = now,
                            LatestUpdatedById = currentUserId,
                            System_MsbId = batch.Id,
                            IsCancel = batch.IsCancel
                        };
                        mslList.Add(msl);
                    });
                }
                else
                {
                    return 401;
                }
            }
            else
            {
                //身分類別

                var filterUserList = _userRepository.Query()
                    .Where(x => x.RegistrationTime != null
                        && x.DeactivationTime == null
                        && (batch.SendClass == 0 || x.MemberType == batch.SendClass))
                    .Select(x => new
                    {
                        x.Id,
                        x.Email,
                        x.PhoneNumber,
                        x.MilitaryNumber,
                        x.MemberType
                    })
                    .ToList();
                count = filterUserList.Count;
                foreach (var user in filterUserList)
                {
                    MessageSendLog msl = new MessageSendLog()
                    {
                        Title = batch.Title,
                        Content = batch.Content,
                        IsPush = batch.IsPush,
                        Type = batch.Type,
                        UserId = user.Id,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        IsRightNow = batch.IsRightNow,
                        ScheduledDate = batch.IsRightNow ? null : ((DateTimeOffset)batch.ScheduledDate).ToLocalTime().DateTime,
                        CreatedOn = now,
                        CreatedById = currentUserId,
                        LatestUpdatedOn = now,
                        LatestUpdatedById = currentUserId,
                        System_MsbId = batch.Id,
                        IsCancel = batch.IsCancel
                    };
                    mslList.Add(msl);
                }
            }
            _messageSendLogRepository.AddRange(mslList);
            _messageSendLogRepository.SaveChanges();
            return 200;
        }
    }
}
