using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using MathNet.Numerics.Providers.LinearAlgebra;
using Newtonsoft.Json;
using SimplCommerce.Module.Catalog.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Policy;
using System.Runtime.ConstrainedExecution;

namespace SimplCommerce.Module.Core.Services
{
    public class BonusPointsService : IBonusPointsService
    {
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _MilitaryPointsAdjustmentRecordRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IRepository<Bonus_AdjustmentRecord> _bonusAdjustmentRecordRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;

        public BonusPointsService(ILoggerFactory loggerFactory
            , IRepository<User> userRepository
            , IRepository<MilitaryPoints_AdjustmentRecord> MilitaryPointsAdjustmentRecordRepository
            , IRepository<MessageSendLog> messageSendLogRepository
            , IRepository<SendMessageConfig> sendMessageConfigRepository
            , IRepository<Bonus_AdjustmentRecord> bonusAdjustmentRecordRepository
            , IRepository<SystemValue> systemValueRepository)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _MilitaryPointsAdjustmentRecordRepository = MilitaryPointsAdjustmentRecordRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _bonusAdjustmentRecordRepository = bonusAdjustmentRecordRepository;
            _systemValueRepository = systemValueRepository;
        }

        #region AvailableBonusPoints
        /// <summary>
        /// 月初發放紅利點數
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<DailyUpdateMilitaryPointsForm> BonusPointsCalculate()
        {
            string execDesc = "月初更新紅利點數";
            _logger.LogInformation($"{execDesc}開始");

            DailyUpdateMilitaryPointsForm result = new DailyUpdateMilitaryPointsForm();
            var currentDate = DateTime.Now;
            var sysUser = await _userRepository.Query().Where(x => x.UserName.Equals("system")).FirstOrDefaultAsync();
            List<Bonus_AdjustmentRecord> monthCleanList = new List<Bonus_AdjustmentRecord>(); //月底清零點數紀錄
            List<Bonus_AdjustmentRecord> monthGiveList = new List<Bonus_AdjustmentRecord>();  //月初核配點數紀錄
            List<MilitaryNoticeForm> bonusNoticeList = new List<MilitaryNoticeForm>();     //通知列表
            List<User> updateUserList = new List<User>();
            List<UserSubData> updateUserSubDataList = new List<UserSubData>();

            DateTime scheduledDate = DateTime.Now;

            if (!(scheduledDate.Year == 2024 && scheduledDate.Month == 4))
            {
                //判斷使用者是否符合更新點數條件: RegistrationTime->已有註冊時間 && DeactivationTime->未有帳號停用時間
                //var userList = await _userRepository.Query().Where(x => x.RegistrationTime != null && x.DeactivationTime == null).ToListAsync();
                //我要清除前全部紅利點數，並且新增當月壽星的紅利點數
                //首先我要取得有紅利點數的user list 
                var hasBonusUserList = await _userRepository.Query()
                    .Where(x => x.RegistrationTime != null &&
                        x.DeactivationTime == null &&
                        x.AvailableBonus != null && x.AvailableBonus != 0)
                    .ToListAsync();

                //第一步 將有紅利點數的會員都先清零
                foreach (var user in hasBonusUserList)
                {
                    MilitaryNoticeForm bonusNoticeForm = new MilitaryNoticeForm
                    {
                        UserId = user.Id,
                        Class = 1,
                        IsEmail = true,
                        IsPush = true,
                        IsRightNow = true,
                        IsSms = false,
                        ScheduledDate = scheduledDate,
                        removePoints = 0
                    };

                    //月底清零
                    Bonus_AdjustmentRecord monthClean = new Bonus_AdjustmentRecord()
                    {
                        UserId = (int)user.Id,
                        BonusYear = currentDate.Month == 1 ? currentDate.Year - 1 : currentDate.Year,
                        AdjustmentTime = currentDate,
                        AdjustmentSource = SimplConstants.BONUS_TYPE_MONTH_CLEAN,
                        AdjustmentBonus = Convert.ToInt32(user.AvailableBonus != null ? user.AvailableBonus : 0),
                        OriginalBonus = user.AvailableBonus != null ? user.AvailableBonus : 0,
                        ResultBonus = 0,
                        AdjustmentMemo = SimplConstants.BONUS_TYPE_MONTH_CLEAN_DESC,
                        IsAdd = false,
                        LatestUpdatedOn = currentDate,
                        LatestUpdatedById = sysUser.Id,
                    };
                    _logger.LogInformation($"{execDesc}確認點，使用者:{user.Id}新增月底清零紀錄。");
                    monthCleanList.Add(monthClean);

                    if (user.AvailableBonus != null && user.AvailableBonus != 0)
                    {
                        bonusNoticeForm.removePoints = monthClean.AdjustmentBonus;
                        bonusNoticeList.Add(bonusNoticeForm);
                    }

                    user.AvailableBonus = 0;
                    user.LatestUpdatedOn = currentDate;

                    updateUserList.Add(user);
                }
            }

            //第二步 取得當月壽星的User List 
            var currentMonthUserList = await _userRepository.Query()
                .Where(x => x.Birthday != null &&
                    x.Birthday.Value.Month == currentDate.Month &&
                    x.RegistrationTime != null &&
                    x.DeactivationTime == null)
                .ToListAsync();

            var birthDayBonus = await _systemValueRepository.Query().Where(x => x.Type == "birthdayBonus").FirstOrDefaultAsync();

            //用一個for迴圈 1.先查詢當月壽星的紅利點數歷史紀錄是否有新增的紀錄，沒有的話新增，並將User主檔的紅利點數新增生日紅利點數的部分
            foreach (var user in currentMonthUserList)
            {
                MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                {
                    UserId = user.Id,
                    Class = 2,
                    IsEmail = true,
                    IsPush = true,
                    IsRightNow = true,
                    IsSms = false,
                    ScheduledDate = scheduledDate
                };

                //1.先查詢當月壽星的紅利點數歷史紀錄是否有新增的紀錄
                var lastBonusGiveRecord = await _bonusAdjustmentRecordRepository.Query()
                    .Where(x => x.UserId == user.Id && x.BonusYear == currentDate.Year && x.AdjustmentSource == SimplConstants.BONUS_TYPE_BIRTHDAY_GIVE)
                    .OrderByDescending(x => x.AdjustmentTime)
                    .FirstOrDefaultAsync();

                militaryNoticeForm.points = 0;
                if (lastBonusGiveRecord == null)
                {
                    //當月壽星核發紅利點數
                    Bonus_AdjustmentRecord monthGive = new Bonus_AdjustmentRecord()
                    {
                        UserId = (int)user.Id,
                        BonusYear = currentDate.Year,
                        AdjustmentTime = currentDate,
                        AdjustmentSource = SimplConstants.BONUS_TYPE_BIRTHDAY_GIVE,
                        AdjustmentBonus = Convert.ToInt32(birthDayBonus.Value != null ? birthDayBonus.Value : 0),
                        OriginalBonus = user.AvailableBonus != null ? user.AvailableBonus : 0,
                        ResultBonus = Convert.ToInt32(birthDayBonus.Value != null ? birthDayBonus.Value : 0),
                        AdjustmentMemo = SimplConstants.BONUS_TYPE_BIRTHDAY_GIVE_DESC,
                        IsAdd = true,
                        LatestUpdatedOn = currentDate,
                        LatestUpdatedById = sysUser.Id,
                    };
                    _logger.LogInformation($"{execDesc}確認點，使用者:{user.Id}新增生日發放紀錄。");
                    monthGiveList.Add(monthGive);

                    user.AvailableBonus = monthGive.AdjustmentBonus;
                    user.LatestUpdatedOn = currentDate;

                    militaryNoticeForm.points = monthGive.AdjustmentBonus;
                    bonusNoticeList.Add(militaryNoticeForm);

                    updateUserList.Add(user);
                }
            }

            await _userRepository.SaveChangesAsync();
            _logger.LogInformation($"{execDesc}確認點，更新個人點數紀錄共 {updateUserList.Count}筆");

            if (monthCleanList.Count() != 0)
            {
                _bonusAdjustmentRecordRepository.AddRange(monthCleanList);
            }
            _logger.LogInformation($"{execDesc}確認點，{SimplConstants.BONUS_TYPE_MONTH_CLEAN_DESC}共 {monthCleanList.Count}筆");

            if (monthGiveList.Count() != 0)
            {
                _bonusAdjustmentRecordRepository.AddRange(monthGiveList);
            }
            _logger.LogInformation($"{execDesc}確認點，{SimplConstants.BONUS_TYPE_BIRTHDAY_GIVE_DESC}共 {monthGiveList.Count}筆");

            await _bonusAdjustmentRecordRepository.SaveChangesAsync();

            _logger.LogInformation($"{execDesc}確認點，預計發送通知共 {bonusNoticeList.Count}筆");
            BonusNotice(bonusNoticeList);
            _logger.LogInformation($"{execDesc}確認點，寫入發送通知共 {bonusNoticeList.Count}筆");

            result.ResponseCode = 200;
            string msg = $"{execDesc}完成";
            result.ResponseMsg = msg;
            return result;
        }

        /// <summary>
        /// 發放點數通知
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        private void BonusNotice(List<MilitaryNoticeForm> bonusNoticeList)
        {
            DateTime now = DateTime.Now;
            int rocYear = now.Year - 1911;
            //獲取當月最後一天
            int lastDayOfMonth = DateTime.DaysInMonth(now.Year, now.Month);

            List<MessageSendLog> messageSendLogList = new List<MessageSendLog>();
            string execDesc = "寫入推播";
            _logger.LogInformation($"{execDesc}開始");
            foreach (var form in bonusNoticeList)
            {
                var user = _userRepository.Query()
                    .Where(x => x.Id == form.UserId)
                    .Select(x => new
                    {
                        x.Id,
                        x.PhoneNumber,
                        x.Email,
                        x.Nickname
                    })
                    .FirstOrDefault();

                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//false
                bool isEmail = form.IsEmail;//false
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.BONUS_NOTICE)).FirstOrDefault();
                if (config != null)
                {
                    isPush = config.IsPush;
                    isSms = config.IsSms;
                    isEmail = config.IsEmail;
                }
                var messageLog = new MessageSendLog
                {
                    Type = 2,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    UserId = user.Id,
                    IsPush = isPush,
                    IsSms = isSms,
                    IsEmail = isEmail,
                    IsRightNow = form.IsRightNow,
                    ScheduledDate = form.ScheduledDate,
                    CreatedOn = now,
                };
                //_logger.LogInformation($"{execDesc}確認點；form.Class :{form.Class}");
                switch (form.Class)
                {
                    case 1:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]紅利點數回收通知";
                        messageLog.Content = $"敬愛的{user.Nickname}您好，依總部規定，紅利點數(您的餘額:{form.removePoints}點)已於{rocYear}年{now.Month}月1日回收無法繼續使用，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008。";
                        break;
                    case 2:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]紅利點數配發通知";
                        if (now.Year == 2024 && (now.Month == 3 || now.Month == 4))
                        {
                            messageLog.Content = $"敬愛的{user.Nickname}您好，生日紅利點數({form.points}點)已配發至您的APP中，歡迎使用生日紅利點數，祝您購物愉快，紅利點數將於5/1歸零，逾期不再補發。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008";
                        }
                        else
                        {
                            messageLog.Content = $"敬愛的{user.Nickname}您好，生日紅利點數({form.points}點)已配發至您的APP中，歡迎使用生日紅利點數，祝您購物愉快，紅利點數將於{now.Month + 1}/1歸零，逾期不再補發。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008";
                        }
                        break;
                    case 3:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]紅利點數提醒通知";
                        messageLog.Content = $"親愛的{user.Nickname} 您好,您的生日紅利點數尚有{form.points} 點尚未使用,未使用的點數將於下月1號歸零,逾期不再補發,不要忘記使用它們喔,祝您購物愉快!!";
                        break;
                }
                if (!string.IsNullOrEmpty(messageLog.Title) && !string.IsNullOrEmpty(messageLog.Content))
                {
                    messageSendLogList.Add(messageLog);
                }
            }
            if (messageSendLogList != null && messageSendLogList.Count() != 0)
            {
                _messageSendLogRepository.AddRange(messageSendLogList);
                _messageSendLogRepository.SaveChanges();
                _logger.LogInformation($"{execDesc} 結束");
            }
        }

        public async Task BonusNotUsedUpRemind()
        {
            string execDesc = "生日紅利尚未使用完畢人員推播(Service)";

            _logger.LogInformation($"{execDesc} 開始");

            var hasBonusUserList = await _userRepository.Query()
                    .Where(x => x.RegistrationTime != null &&
                        x.DeactivationTime == null &&
                        x.AvailableBonus != null && x.AvailableBonus != 0)
                    .Select(x => new
                    {
                        x.Id,
                        x.AvailableBonus,
                    })
                    .ToListAsync();

            List<MilitaryNoticeForm> bonusNoticeList = new List<MilitaryNoticeForm>();     //通知列表
            hasBonusUserList.ForEach(x =>
            {
                MilitaryNoticeForm bonusNotice = new MilitaryNoticeForm()
                {
                    UserId = x.Id,
                    IsPush = true,
                    IsSms = false,
                    IsEmail = false,
                    IsRightNow = true,
                    Class = 3,
                    points = x.AvailableBonus != null ? x.AvailableBonus.Value : 0,
                    removePoints = 0,
                    ScheduledDate = DateTime.Now,
                };
                bonusNoticeList.Add(bonusNotice);
            });

            _logger.LogInformation($"{execDesc}確認點，預計發送通知共 {bonusNoticeList.Count}筆");
            BonusNotice(bonusNoticeList);
            _logger.LogInformation($"{execDesc}確認點，寫入發送通知共 {bonusNoticeList.Count}筆");

        }
        #endregion
    }
}
