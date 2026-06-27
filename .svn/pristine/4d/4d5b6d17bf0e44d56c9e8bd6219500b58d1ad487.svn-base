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
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Module.Core.Data;
using System.Reflection.Metadata;
using Org.BouncyCastle.Asn1.X509;
using NPOI.SS.Formula.Functions;

namespace SimplCommerce.Module.Core.Services
{
    public class MilitaryPointsService : IMilitaryPointsService
    {        
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _MilitaryPointsAdjustmentRecordRepository;
        private readonly IRepository<MessageSendLog> _messageSendLogRepository;
        private readonly IRepository<SendMessageConfig> _sendMessageConfigRepository;
        private readonly IRepository<UserSubData> _userSubDataRepository;
        private readonly SimplDbContext _dbcontext;
        private readonly IRepository<UserRemark> _userRemarkRepository;
        private readonly IRepository<MilitaryPoints_SpecialAdjustment> _militaryPointsSpecialAdjustmentRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IUserPointsSummaryService _userPointsSummaryService;
        private readonly IRepository<UserPointsSummary> _userPointsSummaryRepository;

        public MilitaryPointsService(ILoggerFactory loggerFactory
            , IRepository<User> userRepository
            , IRepository<MilitaryPoints_AdjustmentRecord> MilitaryPointsAdjustmentRecordRepository
            , IRepository<MessageSendLog> messageSendLogRepository
            , IRepository<SendMessageConfig> sendMessageConfigRepository
            , IRepository<UserSubData> userSubDataRepository
            , IRepository<UserRemark> userRemarkRepository
            , IRepository<MilitaryPoints_SpecialAdjustment> militaryPointsSpecialAdjustmentRepository
            , IRepository<SystemValue> systemValueRepository
            , SimplDbContext dbcontext
            , IUserPointsSummaryService userPointsSummaryService
            , IRepository<UserPointsSummary> userPointsSummaryRepository)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _MilitaryPointsAdjustmentRecordRepository = MilitaryPointsAdjustmentRecordRepository;
            _messageSendLogRepository = messageSendLogRepository;
            _sendMessageConfigRepository = sendMessageConfigRepository;
            _userSubDataRepository = userSubDataRepository;
            _dbcontext = dbcontext;
            _userRemarkRepository = userRemarkRepository;
            _militaryPointsSpecialAdjustmentRepository = militaryPointsSpecialAdjustmentRepository;
            _systemValueRepository = systemValueRepository;
            _userPointsSummaryService = userPointsSummaryService;
            _userPointsSummaryRepository = userPointsSummaryRepository;
        }

        #region AvailableMilitaryPoints
        /// <summary>
        /// 任官發放點數-每日、退伍清零、復官點數歸還
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public async Task<DailyUpdateMilitaryPointsForm> MilitaryPointsCalculate(bool isFirstDayOfYear)
        {
            string execDesc = $"{(isFirstDayOfYear ? "年初" : "每日")}更新點數";
            _logger.LogInformation($"{execDesc}開始");

            DailyUpdateMilitaryPointsForm result = new DailyUpdateMilitaryPointsForm();
            var currentDate = DateTime.Now.Date;
            int yearCleanCount = 0, yearGiveCount = 0, meetSeniorityCount = 0, retireFreeezeCount = 0, reinstatedCount = 0;
            List<MilitaryPoints_AdjustmentRecord> yearCleanList = new List<MilitaryPoints_AdjustmentRecord>();          //年末清零點數紀錄
            List<MilitaryPoints_AdjustmentRecord> yearGiveList = new List<MilitaryPoints_AdjustmentRecord>();           //年初核配點數紀錄
            List<MilitaryPoints_AdjustmentRecord> meetSeniorityList = new List<MilitaryPoints_AdjustmentRecord>();      //滿任官年份發放點數紀錄
            List<MilitaryPoints_AdjustmentRecord> retireFreeezeList = new List<MilitaryPoints_AdjustmentRecord>();      //退伍凍結紀錄列表
            List<MilitaryPoints_AdjustmentRecord> reinstatedList = new List<MilitaryPoints_AdjustmentRecord>();         //復官點數歸還紀錄列表
            List<MilitaryNoticeForm> militaryNoticeList = new List<MilitaryNoticeForm>();      //通知列表
            List<User> updateUserList = new List<User>();
            List<UserSubData> updateUserSubDataList = new List<UserSubData>();
            DateTime scheduledDate = DateTime.Now;

            var memberTypePointsDict = _systemValueRepository.Query()
                .Where(x => x.Type == SimplConstants.MEMBERTYPE_POINTS)
                .AsEnumerable()
                .GroupBy(x => x.Name)
                .ToDictionary(
                    g => g.Key,  
                    g => g.ToDictionary(
                        x => int.TryParse(x.Value, out var year) ? year : 0,
                        x => int.TryParse(x.Description, out var points) ? points : 0  
                    )
                );
            var systemValueCanUsemilitaryPointMemberTypeList = await _systemValueRepository.Query().FirstOrDefaultAsync(x => x.Type == SimplConstants.CAN_USE_MILITARY_POINT_MEMBER_TYPE_LIST);
            List<int> canUseMilitaryPointMemberList = systemValueCanUsemilitaryPointMemberTypeList != null
                ? systemValueCanUsemilitaryPointMemberTypeList.Value.Split(',')
                    .Select(int.Parse)
                    .ToList()
                : new List<int>();
            // 年初發點身分
            List<int> yearGiveMemberType = new List<int> { MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY, MemberTypeConstants.TYPE_CADET };

            #region 查詢為現役軍人的使用者: memberType = 1、4、6
            var militaryList = _userRepository.Query().Where(x => x.MemberType.HasValue && canUseMilitaryPointMemberList.Contains(x.MemberType.Value)).ToList();
            foreach (var militaryUser in militaryList)
            {
                int updateMembertype = militaryUser.MemberType.Value;
                int modifyPoints = 0, specialPoints = 0, issuedPoints = 0;
                MilitaryPoints_AdjustmentRecord specialAdj = null;
                UserPointsSummary ups = _userPointsSummaryService.GetByValid(militaryUser.Id, DateTime.Now);
                // 判斷使用者是否符合更新點數條件: RegistrationTime->已有註冊時間 && DeactivationTime->未有帳號停用時間
                if (militaryUser.RegistrationTime != null && militaryUser.DeactivationTime == null)
                {
                    // 判斷使用者是否符合更新點數條件: IsCommissioning->任官日期合理(入伍日!=任官日)
                    if (militaryUser.IsCommissioning != null && militaryUser.IsCommissioning == true)
                    {
                        // 使用者復官點數歸還: IsDischargeDeductExecuted->不為空且已執行退伍清零 && IsExecuteReturn->不為空且待復官點數歸還
                        if (militaryUser.IsDischargeDeductExecuted != null && militaryUser.IsDischargeDeductExecuted == true
                            && militaryUser.IsExecuteReturn != null && militaryUser.IsExecuteReturn == true)
                        {
                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}符合復官點數歸還檢查條件，檢查是否有今年內退伍凍結點數紀錄。");
                            // 查詢今年的最後一筆退伍凍結紀錄
                            var lastRetireFreezeRecord = _MilitaryPointsAdjustmentRecordRepository.Query()
                                .Where(x => x.CustomerNo == Convert.ToString(militaryUser.Id) && x.PointsYear == currentDate.Year && x.AdjustmentSource == SimplConstants.MP_TYPE_RETIRE_FREEZE)
                                .OrderByDescending(x => x.AdjustmentTime)
                                .FirstOrDefault();
                            // 如果沒有退伍凍結紀錄，發還當時的點數 ** 復官點數歸還暫不處理
                            if (lastRetireFreezeRecord != null)
                            {
                                //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}因復官需要歸還凍結點數，寫入記錄改以手動處理。");
                                /** 復官點數歸還暫不處理，僅寫Log紀錄
                                int exReturnPoint = lastRetireFreezeRecord.AdjustmentPoints;
                                MilitaryPoints_AdjustmentRecord reinstated = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = Convert.ToString(militaryUser.Id),
                                    PointsYear = DateTime.Now.Year,
                                    AdjustmentTime = DateTime.Now,
                                    AdjustmentSource = SimplConstants.MP_TYPE_REINSTATED_GIVE,
                                    AdjustmentPoints = exReturnPoint,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC,
                                    IsAdd = true,
                                    LatestUpdatedOn = DateTime.Now
                                };

                                _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}有今年退伍凍結點數紀錄，返回凍結點數:{exReturnPoint}");
                                reinstatedList.Add(reinstated);

                                militaryUser.AvailableMilitaryPoints = exReturnPoint;
                                militaryUser.IsDischargeDeductExecuted = false;
                                militaryUser.IsExecuteReturn = false;
                                militaryUser.DischargeTime = null;
                                updateUserList.Add(militaryUser);

                                //_userRepository.SaveChanges();
                                */
                            }
                        }
                        // 使用者尚未註記為退伍人員
                        else if (militaryUser.IsDischargeDeductExecuted == null || militaryUser.IsDischargeDeductExecuted == false)
                        {
                            // 判斷使用者是否符合退伍資格，IsCommissioning == true
                            if (militaryUser.DischargeTime != null && (((DateTime)militaryUser.DischargeTime).AddDays(1)) <= currentDate)
                            {
                                retireFreeezeCount++;
                                #region 退伍後身分
                                updateMembertype = SwitchRetireMemberTye(militaryUser.MemberType.Value);
                                #endregion
                                //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}新增退伍凍結紀錄。");
                                int originalPoints = militaryUser.AvailableMilitaryPoints ?? 0;
                                int resultPoints = default;
                                //militaryUser.AvailableMilitaryPoints = 0;
                                User adjustUser = militaryUser;
                                UpdatetMilitaryPoints(ref adjustUser, SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC, originalPoints, ref originalPoints, ref resultPoints);

                                MilitaryPoints_AdjustmentRecord retireFreeze = new MilitaryPoints_AdjustmentRecord
                                {
                                    CustomerNo = Convert.ToString(militaryUser.Id),
                                    PointsYear = DateTime.Now.Year,
                                    AdjustmentTime = DateTime.Now,
                                    AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                    AdjustmentPoints = Convert.ToInt32(originalPoints),
                                    OriginalPoints = originalPoints,
                                    ResultPoints = resultPoints,
                                    AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                    IsAdd = false,
                                    LatestUpdatedOn = DateTime.Now
                                };

                                MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                {
                                    UserId = militaryUser.Id,
                                    Class = 3,
                                    points = originalPoints,
                                    verifySeniorityYear = DateTime.Now.Year,
                                    IsEmail = true,
                                    IsPush = true,
                                    IsRightNow = true,
                                    IsSms = false,
                                    ScheduledDate = scheduledDate
                                };
                                militaryNoticeList.Add(militaryNoticeForm);

                                adjustUser.IsDischargeDeductExecuted = true;
                                adjustUser.MemberDataExpirationTime = DateTime.Now;
                                adjustUser.MemberType = updateMembertype;
                                adjustUser.IsCommissioning = false;
                                adjustUser.LatestUpdatedOn = DateTime.Now;
                                updateUserList.Add(adjustUser);

                                UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == militaryUser.Id).FirstOrDefault();
                                if (subData != null)
                                {
                                    subData.MemberType = updateMembertype;
                                    updateUserSubDataList.Add(subData);
                                }

                                if(ups != null)
                                {
                                    retireFreeezeList.Add(retireFreeze);
                                    while (!_userPointsSummaryService.CheckVersion(ups))
                                    {
                                        ups = _userPointsSummaryService.GetByValid(militaryUser.Id, DateTime.Now);
                                    }
                                    ups.ValidTo = DateTime.Now;
                                    ups.LatestUpdatedOn = DateTime.Now;
                                    ups.LatestUpdatedById = null;
                                    ups.AvailablePoints = 0;
                                    ups.ModificationPoints -= originalPoints;
                                }
                                else
                                {
                                    _MilitaryPointsAdjustmentRecordRepository.Add(retireFreeze);
                                    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                    ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, DateTime.Now, militaryUser, resultPoints, null, DateTime.Now);
                                    _userPointsSummaryRepository.Add(ups);
                                }
                                _userPointsSummaryRepository.SaveChanges();
                                retireFreeze.UserPointsSummaryId = ups.Id;
                            }
                            else
                            {
                                // 判斷是否執行年末清零與年初配點(現役軍人/軍校生)
                                if (isFirstDayOfYear && yearGiveMemberType.Contains(militaryUser.MemberType.Value))
                                {
                                    // 判斷任官日期為空
                                    if (militaryUser.CommissioningDate != null)
                                    {
                                        yearCleanCount++;
                                        #region 年末清零
                                        MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                        {
                                            UserId = militaryUser.Id,
                                            Class = 1,
                                            IsEmail = true,
                                            IsPush = true,
                                            IsRightNow = true,
                                            IsSms = false,
                                            ScheduledDate = scheduledDate,
                                        };

                                        int originalPoints = militaryUser.AvailableMilitaryPoints ?? 0;
                                        int resultPoints = default;
                                        User adjustUser = militaryUser;
                                        adjustUser.AvailableMilitaryPoints = resultPoints;

                                        //年末清零
                                        MilitaryPoints_AdjustmentRecord yearClean = new MilitaryPoints_AdjustmentRecord
                                        {
                                            CustomerNo = Convert.ToString(militaryUser.Id),
                                            PointsYear = (DateTime.Now.Year - 1),
                                            AdjustmentTime = DateTime.Now,
                                            AdjustmentSource = SimplConstants.MP_TYPE_YEAR_CLEAN,
                                            AdjustmentPoints = Convert.ToInt32(originalPoints),
                                            OriginalPoints = originalPoints,
                                            ResultPoints = resultPoints,
                                            AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC,
                                            IsAdd = false,
                                            LatestUpdatedOn = DateTime.Now
                                        };
                                        militaryNoticeForm.removePoints = yearClean.AdjustmentPoints;

                                        adjustUser.LatestUpdatedOn = DateTime.Now;

                                        if (ups != null)
                                        {
                                            yearCleanList.Add(yearClean);
                                            while (!_userPointsSummaryService.CheckVersion(ups))
                                            {
                                                ups = _userPointsSummaryService.GetByValid(militaryUser.Id, DateTime.Now);
                                            }
                                            ups.ValidTo = DateTime.Now;
                                            ups.LatestUpdatedOn = DateTime.Now;
                                            ups.LatestUpdatedById = null;
                                            ups.AvailablePoints = 0;
                                            ups.ModificationPoints -= originalPoints;
                                        }
                                        else
                                        {
                                            _MilitaryPointsAdjustmentRecordRepository.Add(yearClean);
                                            _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                            ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, DateTime.Now, militaryUser, resultPoints, null, DateTime.Now);
                                            _userPointsSummaryRepository.Add(ups);
                                        }
                                        _userPointsSummaryRepository.SaveChanges();
                                        yearClean.UserPointsSummaryId = ups.Id;

                                        #endregion 

                                        yearGiveCount++;
                                        #region 年初核配
                                        //查詢今年的最後一筆年初和註冊核配點數紀錄
                                        var lastYearGiveRecord = _MilitaryPointsAdjustmentRecordRepository.Query()
                                            .Where(x => x.CustomerNo == Convert.ToString(militaryUser.Id) && x.PointsYear == currentDate.Year
                                                && (x.AdjustmentSource == SimplConstants.MP_TYPE_YEAR_GIVE || x.AdjustmentSource == SimplConstants.MP_TYPE_REGISTER_GIVE))
                                            .OrderByDescending(x => x.AdjustmentTime)
                                            .FirstOrDefault();
                                        if (lastYearGiveRecord == null)
                                        {
                                            int verifySeniorityYear = 0, adjustmentPoints = 0;
                                            DateTime? seniorityDate = militaryUser.MemberType.Value == MemberTypeConstants.TYPE_CADET ? militaryUser.CommissioningDate
                                                : (militaryUser.SoldierDate != null ? militaryUser.SoldierDate : (militaryUser.SergeantDate != null ? militaryUser.SergeantDate : (militaryUser.OfficerDate != null ? militaryUser.OfficerDate : militaryUser.CommissioningDate)));

                                            (verifySeniorityYear, adjustmentPoints) = CaculateSeniorityYearAndPoints(militaryUser.MemberType.Value, seniorityDate.Value, DateTime.Now, memberTypePointsDict);
                                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}確認是否要發放年初核配點數");

                                            militaryNoticeForm.verifySeniorityYear = verifySeniorityYear;
                                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}已滿年資:{verifySeniorityYear}");
                                            if (verifySeniorityYear >= 1)
                                            {
                                                adjustUser.AvailableMilitaryPoints = adjustmentPoints;

                                                //年初核配點數
                                                MilitaryPoints_AdjustmentRecord yearGive = new MilitaryPoints_AdjustmentRecord
                                                {
                                                    CustomerNo = Convert.ToString(militaryUser.Id),
                                                    PointsYear = DateTime.Now.Year,
                                                    AdjustmentTime = DateTime.Now,
                                                    AdjustmentSource = SimplConstants.MP_TYPE_YEAR_GIVE,
                                                    AdjustmentPoints = adjustmentPoints,
                                                    OriginalPoints = 0,
                                                    ResultPoints = adjustmentPoints,
                                                    AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_GIVE_DESC,
                                                    IsAdd = true,
                                                    LatestUpdatedOn = DateTime.Now
                                                };
                                                //_logger.LogInformation($"{execDesc}成功，使用者:{militaryUser.Id}符合任官滿{verifySeniorityYear}年年資條件，年初核配發放點數{yearGive.AdjustmentPoints}");
                                                yearGiveList.Add(yearGive);

                                                militaryNoticeForm.points = yearGive.AdjustmentPoints;
                                                militaryNoticeList.Add(militaryNoticeForm);

                                                (bool isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjustUser, scheduledDate, scheduledDate.Year - 1911, adjustmentPoints, "YEARGIVE", null);
                                                _logger.LogInformation($"userid:{militaryUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");

                                                UserPointsSummary upsYearGive = new UserPointsSummary
                                                {
                                                    UserId = militaryUser.Id,
                                                    ValidFrom = new DateTime(DateTime.Now.Year, 1, 1),
                                                    ValidTo = new DateTime(DateTime.Now.Year, 12, 31, 23, 59, 59),
                                                    IssuedPoints = adjustmentPoints,
                                                    RedeemedPoints = 0,
                                                    ModificationPoints = 0,
                                                    SpecialPoints = specialPoints,
                                                    AvailablePoints = adjustmentPoints+specialPoints,
                                                    CreatedOn = DateTime.Now,
                                                    LatestUpdatedOn = DateTime.Now
                                                };
                                                _userPointsSummaryRepository.Add(upsYearGive);
                                                _userPointsSummaryRepository.SaveChanges();
                                                yearGive.UserPointsSummaryId = upsYearGive.Id;
                                                specialAdj.UserPointsSummaryId = upsYearGive.Id;
                                                adjustUser.MemberDataExpirationTime = DateTime.Now;
                                                adjustUser.LatestUpdatedOn = DateTime.Now;
                                            }
                                            //else
                                            //{
                                            //    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}年資未滿一年，不發放年初核配點數");
                                            //}
                                        }
                                        updateUserList.Add(adjustUser);
                                        #endregion
                                    }
                                    else
                                    {
                                        _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}任官日期為空，不執行年末清零與年初核配點數");
                                    }
                                }
                                else
                                {
                                    // 判斷是否為現役軍人
                                    if (militaryUser.MemberType.Value == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
                                    {
                                        // 判斷任官日期為空
                                        if (militaryUser.CommissioningDate != null)
                                        {
                                            //計算滿幾年年資
                                            int verifySeniorityYear = 0, givePoint = 0;
                                            DateTime? seniorityDate = militaryUser.SoldierDate != null ?
                                            militaryUser.SoldierDate : (militaryUser.SergeantDate != null ?
                                            militaryUser.SergeantDate : (militaryUser.OfficerDate != null ? militaryUser.OfficerDate : militaryUser.CommissioningDate));

                                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}確認是否要發放任官滿年資點數");
                                            (verifySeniorityYear, givePoint) = CaculateSeniorityYearAndPoints(militaryUser.MemberType.Value, seniorityDate.Value, DateTime.Now, memberTypePointsDict);

                                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}已滿年資:{verifySeniorityYear}");
                                            if (verifySeniorityYear >= 1)
                                            {
                                                int totalSeniorityGivePoint = 0;
                                                //查詢今年的所有任官滿年份或專案補發點數之紀錄
                                                var lastSeniorityRecordList = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                    .Where(x => x.CustomerNo == Convert.ToString(militaryUser.Id) && x.PointsYear == currentDate.Year && x.AdjustmentSource == SimplConstants.MP_TYPE_MEET_SENIORITY)
                                                    .ToList();
                                                if (lastSeniorityRecordList != null && lastSeniorityRecordList.Count() != 0)
                                                {
                                                    foreach (var record in lastSeniorityRecordList)
                                                    {
                                                        totalSeniorityGivePoint += record.AdjustmentPoints;
                                                    }
                                                    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}曾發放{currentDate.Year}年任官滿年資或專案補發點數，紀錄有:{lastSeniorityRecordList.Count()}筆，共發放:{totalSeniorityGivePoint}點");
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}未曾發{currentDate.Year}年放任官滿年資或專案補發點數");
                                                }

                                                //查詢今年的最後一筆年初核配或註冊發放點數紀錄
                                                int lastRegOrYearGivePoint = 0;
                                                string[] givePointType = new string[] { SimplConstants.MP_TYPE_REGISTER_GIVE, SimplConstants.MP_TYPE_YEAR_GIVE };
                                                var giveRecord = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                    .Where(x => x.CustomerNo == Convert.ToString(militaryUser.Id) && x.PointsYear == currentDate.Year && givePointType.Contains(x.AdjustmentSource))
                                                    .OrderByDescending(x => x.AdjustmentTime)
                                                    .FirstOrDefault();
                                                if (giveRecord != null)
                                                {
                                                    lastRegOrYearGivePoint = giveRecord.AdjustmentPoints;
                                                    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}曾發放{currentDate.Year}年年初核配或註冊發放點數:{lastRegOrYearGivePoint}點");
                                                }
                                                else
                                                {
                                                    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}未曾發放{currentDate.Year}年年初核配或註冊發放點數");
                                                }

                                                int specialCasePoint = 0;
                                                var specialRecord = _MilitaryPointsAdjustmentRecordRepository.Query()
                                                    .Where(x => x.CustomerNo == Convert.ToString(militaryUser.Id) && x.PointsYear == currentDate.Year && x.AdjustmentSource == SimplConstants.MP_TYPE_SPECIAL_CASE)
                                                    .OrderByDescending(x => x.AdjustmentTime)
                                                    .ToList();
                                                if (specialRecord != null && specialRecord.Count > 0)
                                                {
                                                    foreach (var mpr in specialRecord)
                                                    {
                                                        specialCasePoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);

                                                    }
                                                    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}[{currentDate.Year}年]特殊處理:{specialCasePoint}點");
                                                }
                                                //計算滿年資應給予點數 = 滿年資點數 - 今年的最後一筆年初核配或註冊發放的點數 - 任官滿年資或專案補發點數 - 特殊處理
                                                givePoint = givePoint - lastRegOrYearGivePoint - totalSeniorityGivePoint - specialCasePoint;

                                                if (givePoint > 0)
                                                {
                                                    meetSeniorityCount++;
                                                    int originalPoints = militaryUser.AvailableMilitaryPoints ?? 0;
                                                    int resultPoints = default;
                                                    issuedPoints = givePoint;
                                                    militaryUser.AvailableMilitaryPoints = (militaryUser.AvailableMilitaryPoints != null ? militaryUser.AvailableMilitaryPoints : 0) + givePoint;
                                                    MilitaryPoints_AdjustmentRecord meetSeniority = new MilitaryPoints_AdjustmentRecord
                                                    {
                                                        CustomerNo = Convert.ToString(militaryUser.Id),
                                                        PointsYear = DateTime.Now.Year,
                                                        AdjustmentTime = DateTime.Now,
                                                        AdjustmentSource = SimplConstants.MP_TYPE_MEET_SENIORITY,
                                                        AdjustmentPoints = givePoint,
                                                        OriginalPoints = originalPoints,
                                                        ResultPoints = militaryUser.AvailableMilitaryPoints,
                                                        AdjustmentMemo = SimplConstants.MP_TYPE_MEET_SENIORITY_DESC,
                                                        IsAdd = true,
                                                        LatestUpdatedOn = DateTime.Now
                                                    };
                                                    _logger.LogInformation($"{execDesc}成功，使用者:{militaryUser.Id}符合發放任官滿{verifySeniorityYear}年年資條件，發放點數{givePoint}");

                                                    User adjustUser = militaryUser;
                                                    (bool isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjustUser, DateTime.Now, scheduledDate.Year - 1911, givePoint, "MEETSENIORITY", null);
                                                    givePoint = (adjustUser.AvailableMilitaryPoints ?? 0) - originalPoints;
                                                    UpdatetMilitaryPoints(ref adjustUser, SimplConstants.MP_TYPE_MEET_SENIORITY_DESC, givePoint, ref originalPoints, ref resultPoints);
                                                    _logger.LogInformation($"userid:{militaryUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");

                                                    adjustUser.MemberDataExpirationTime = DateTime.Now;
                                                    adjustUser.LatestUpdatedOn = DateTime.Now;
                                                    updateUserList.Add(adjustUser);
                                                    //_userRepository.SaveChanges();

                                                    MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                                    {
                                                        UserId = militaryUser.Id,
                                                        Class = 2,
                                                        points = meetSeniority.AdjustmentPoints,
                                                        verifySeniorityYear = verifySeniorityYear,
                                                        IsEmail = true,
                                                        IsPush = true,
                                                        IsRightNow = true,
                                                        IsSms = false,
                                                        ScheduledDate = scheduledDate
                                                    };
                                                    militaryNoticeList.Add(militaryNoticeForm);

                                                    if (ups != null)
                                                    {
                                                        meetSeniorityList.Add(meetSeniority);
                                                        while (!_userPointsSummaryService.CheckVersion(ups))
                                                        {
                                                            ups = _userPointsSummaryService.GetByValid(militaryUser.Id, DateTime.Now);
                                                        }
                                                        ups.LatestUpdatedOn = DateTime.Now;
                                                        ups.LatestUpdatedById = null;
                                                        ups.AvailablePoints = resultPoints;
                                                        ups.IssuedPoints += issuedPoints;
                                                        ups.SpecialPoints += specialPoints; 
                                                    }
                                                    else
                                                    {
                                                        _MilitaryPointsAdjustmentRecordRepository.Add(meetSeniority);
                                                        _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                                        ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, DateTime.Now, militaryUser, resultPoints, null, new DateTime(DateTime.Now.Year,12, 31, 23, 59, 59));
                                                        _userPointsSummaryRepository.Add(ups);
                                                    }
                                                    _userPointsSummaryRepository.SaveChanges();
                                                    meetSeniority.UserPointsSummaryId = ups.Id;

                                                }
                                                else if (givePoint == 0)
                                                {
                                                    _logger.LogWarning($"{execDesc}警告，使用者:{militaryUser.Id}發放點數等於0，年資為{verifySeniorityYear}");
                                                }
                                                else
                                                {
                                                    _logger.LogWarning($"{execDesc}錯誤，使用者:{militaryUser.Id}發放點數不應該小於0");
                                                }
                                            }
                                            //else
                                            //{
                                            //    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}年資未滿一年，不發放任官滿年資點數");
                                            //}
                                        }
                                        //else
                                        //{
                                        //    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}任官日期為空，不發放任官滿年資點數");
                                        //}
                                    }
                                    else
                                    {
                                        _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}身分為教官，不計算年資");
                                    }
                                }

                                //處理退伍前1天、前7天與前30天通知
                                if (militaryUser.DischargeTime != null && militaryUser.AvailableMilitaryPoints != null && ((int)militaryUser.AvailableMilitaryPoints) > 0
                                        && (((DateTime)militaryUser.DischargeTime).AddDays(-30).Date == currentDate || ((DateTime)militaryUser.DischargeTime).AddDays(-7).Date == currentDate
                                            || ((DateTime)militaryUser.DischargeTime).AddDays(-1).Date == currentDate))
                                {
                                    MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                    {
                                        UserId = militaryUser.Id,
                                        Class = 4,
                                        points = (int)militaryUser.AvailableMilitaryPoints,
                                        IsEmail = true,
                                        IsPush = true,
                                        IsRightNow = true,
                                        IsSms = false,
                                        ScheduledDate = (DateTime)militaryUser.DischargeTime
                                    };
                                    militaryNoticeList.Add(militaryNoticeForm);
                                }
                            }
                        }
                    }
                    else
                    {
                        // 使用者尚未註記為退伍人員
                        if (militaryUser.IsDischargeDeductExecuted == false || militaryUser.IsDischargeDeductExecuted == null)
                        {
                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}，是否發點:{militaryUser.IsCommissioning}，註冊時間:{militaryUser.RegistrationTime}，註銷時間:{militaryUser.DeactivationTime}");
                            // 判斷使用者是否符合退伍資格
                            if (militaryUser.DischargeTime != null && (((DateTime)militaryUser.DischargeTime).AddDays(1)) <= currentDate)
                            {
                                MilitaryPoints_AdjustmentRecord reinstated = null;
                                // 判斷有沒有暫停 
                                // if入伍日!=任官日
                                bool isEnlistmentEqualCommissioning = false;
                                if (militaryUser.EnlistmentDate.HasValue && militaryUser.CommissioningDate.HasValue)
                                {
                                    isEnlistmentEqualCommissioning = militaryUser.EnlistmentDate.Value == militaryUser.CommissioningDate.Value;
                                }
                                if (!isEnlistmentEqualCommissioning)
                                {
                                    int originalPoints = militaryUser.AvailableMilitaryPoints ?? 0;
                                    int resultPoints = default;
                                    // 註冊且符合退伍
                                    // 如果專案暫停 先復官
                                    if (militaryUser.IsPaused)
                                    {
                                        // 計算今年度復官須返還點數 是不是第一天
                                        var returnPoints = ReinstatedGivePoints(militaryUser, isFirstDayOfYear ? (currentDate.Year - 1) : currentDate.Year);
                                        if (returnPoints >= 0)
                                        {
                                            reinstatedCount++;
                                            // resultPoints = 使用者點數 + 復官點數
                                            resultPoints = originalPoints + returnPoints;
                                            modifyPoints += returnPoints;
                                            reinstated = new MilitaryPoints_AdjustmentRecord
                                            {
                                                CustomerNo = Convert.ToString(militaryUser.Id),
                                                PointsYear = DateTime.Now.Year,
                                                AdjustmentTime = DateTime.Now,
                                                AdjustmentSource = SimplConstants.MP_TYPE_REINSTATED_GIVE,
                                                AdjustmentPoints = returnPoints,
                                                OriginalPoints = originalPoints,
                                                ResultPoints = resultPoints,
                                                AdjustmentMemo = SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC,
                                                IsAdd = true,
                                                LatestUpdatedOn = DateTime.Now
                                            };

                                            if (returnPoints != 0)
                                            {
                                                User adjUser = militaryUser;
                                                adjUser.AvailableMilitaryPoints = resultPoints;
                                                (bool isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjUser, scheduledDate, scheduledDate.Year - 1911, returnPoints, "REINSTATED", null);
                                                _logger.LogInformation($"userid:{militaryUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                                                originalPoints = adjUser.AvailableMilitaryPoints ?? 0;
                                            }
                                            //else
                                            //{
                                            //    // 使用者點數 = resultPoints
                                            //    originalPoints = resultPoints;
                                            //}
                                        }
                                    }

                                    retireFreeezeCount++;
                                    modifyPoints -= resultPoints;
                                    // 使用者點數 歸0
                                    // 退伍凍結
                                    MilitaryPoints_AdjustmentRecord retireFreeze = new MilitaryPoints_AdjustmentRecord
                                    {
                                        CustomerNo = Convert.ToString(militaryUser.Id),
                                        PointsYear = DateTime.Now.Year,
                                        AdjustmentTime = DateTime.Now,
                                        AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                        AdjustmentPoints = originalPoints,
                                        OriginalPoints = originalPoints,
                                        ResultPoints = 0,
                                        AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                        IsAdd = false,
                                        LatestUpdatedOn = DateTime.Now
                                    };
                                    if (ups != null)
                                    {
                                        if (reinstated != null) { reinstatedList.Add(reinstated); }
                                        retireFreeezeList.Add(retireFreeze);
                                        while (!_userPointsSummaryService.CheckVersion(ups))
                                        {
                                            ups = _userPointsSummaryService.GetByValid(militaryUser.Id, DateTime.Now);
                                        }
                                        ups.ValidTo = DateTime.Now;
                                        ups.LatestUpdatedOn = DateTime.Now;
                                        ups.LatestUpdatedById = null;
                                        ups.AvailablePoints = 0;
                                        ups.ModificationPoints += modifyPoints;
                                        ups.SpecialPoints += specialPoints;
                                    }
                                    else
                                    {
                                        if (reinstated != null) { _MilitaryPointsAdjustmentRecordRepository.Add(reinstated); }
                                        _MilitaryPointsAdjustmentRecordRepository.Add(retireFreeze);
                                        _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                        ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, DateTime.Now, militaryUser, resultPoints, null, DateTime.Now);
                                        _userPointsSummaryRepository.Add(ups);
                                    }
                                    _userPointsSummaryRepository.SaveChanges();
                                    retireFreeze.UserPointsSummaryId = ups.Id;
                                    if (reinstated != null) { reinstated.UserPointsSummaryId = ups.Id; }

                                }
                                else
                                {
                                    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}未發點但符合退伍凍結條件，更新其資訊。");
                                }
                                #region 退伍後身分
                                updateMembertype = SwitchRetireMemberTye(militaryUser.MemberType.Value);
                                #endregion
                                militaryUser.AvailableMilitaryPoints = 0;
                                militaryUser.IsDischargeDeductExecuted = true;
                                militaryUser.MemberDataExpirationTime = DateTime.Now;
                                militaryUser.MemberType = updateMembertype;
                                militaryUser.IsCommissioning = false;
                                militaryUser.IsPaused = false;
                                militaryUser.LatestUpdatedOn = DateTime.Now;
                                updateUserList.Add(militaryUser);

                                UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == militaryUser.Id).FirstOrDefault();
                                if (subData != null)
                                {
                                    subData.MemberType = updateMembertype;
                                    updateUserSubDataList.Add(subData);
                                }
                            }
                            else
                            {
                                //判斷是否執行年末清零
                                if (isFirstDayOfYear)
                                {
                                    // 因IsCommissioning = null 或 false，直接將點數歸零
                                    int originalPoints = militaryUser.AvailableMilitaryPoints ?? 0;
                                    int resultPoints = default;
                                    User adjustUser = militaryUser;
                                    MilitaryPoints_AdjustmentRecord reinstated = null;

                                    bool isEnlistmentEqualCommissioning = false;
                                    if (militaryUser.EnlistmentDate.HasValue && militaryUser.CommissioningDate.HasValue)
                                    {
                                        isEnlistmentEqualCommissioning = militaryUser.EnlistmentDate.Value == militaryUser.CommissioningDate.Value;
                                    }

                                    if (!isEnlistmentEqualCommissioning)
                                    {
                                        // 入伍日!=任官日 & 專案暫停
                                        if (militaryUser.IsPaused)
                                        {
                                            // 計算今年度復官須返還點數
                                            var returnPoints = ReinstatedGivePoints(militaryUser, (currentDate.Year - 1));
                                            if (returnPoints >= 0)
                                            {
                                                // 還點
                                                adjustUser.AvailableMilitaryPoints = returnPoints;

                                                reinstated = new MilitaryPoints_AdjustmentRecord
                                                {
                                                    CustomerNo = Convert.ToString(militaryUser.Id),
                                                    PointsYear = (DateTime.Now.Year - 1),
                                                    AdjustmentTime = DateTime.Now,
                                                    AdjustmentSource = SimplConstants.MP_TYPE_REINSTATED_GIVE,
                                                    AdjustmentPoints = returnPoints,
                                                    OriginalPoints = originalPoints,
                                                    ResultPoints = originalPoints + returnPoints,
                                                    AdjustmentMemo = SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC,
                                                    IsAdd = true,
                                                    LatestUpdatedOn = DateTime.Now
                                                };
                                                originalPoints = originalPoints + returnPoints;

                                                if (returnPoints != 0)
                                                {
                                                    // 年初第一天執行上一年度年末清令，上一年度專案點數異動
                                                    User adjUser = militaryUser;
                                                    (bool isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjUser, scheduledDate.AddYears(-1), scheduledDate.AddYears(-1).Year - 1911, returnPoints, "REINSTATED", null);
                                                    _logger.LogInformation($"userid:{militaryUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                                                    originalPoints = adjUser.AvailableMilitaryPoints ?? 0;
                                                }
                                            }
                                        }
                                    }

                                    yearCleanCount++;
                                    //年末清零
                                    MilitaryPoints_AdjustmentRecord yearClean = new MilitaryPoints_AdjustmentRecord
                                    {
                                        CustomerNo = Convert.ToString(militaryUser.Id),
                                        PointsYear = (DateTime.Now.Year - 1),
                                        AdjustmentTime = DateTime.Now,
                                        AdjustmentSource = SimplConstants.MP_TYPE_YEAR_CLEAN,
                                        AdjustmentPoints = Convert.ToInt32(originalPoints),
                                        OriginalPoints = originalPoints,
                                        ResultPoints = resultPoints,
                                        AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC,
                                        IsAdd = false,
                                        LatestUpdatedOn = DateTime.Now
                                    };
                                    //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}新增年末清零紀錄。");

                                    adjustUser.AvailableMilitaryPoints = 0;
                                    adjustUser.LatestUpdatedOn = DateTime.Now;
                                    updateUserList.Add(adjustUser);

                                    if (ups != null)
                                    {
                                        if (reinstated != null) { reinstatedList.Add(reinstated); }
                                        yearCleanList.Add(yearClean);
                                        while (!_userPointsSummaryService.CheckVersion(ups))
                                        {
                                            ups = _userPointsSummaryService.GetByValid(militaryUser.Id, DateTime.Now);
                                        }
                                        ups.ValidTo = DateTime.Now;
                                        ups.LatestUpdatedOn = DateTime.Now;
                                        ups.LatestUpdatedById = null;
                                        ups.AvailablePoints = 0;
                                        ups.ModificationPoints -= originalPoints;
                                    }
                                    else
                                    {
                                        if (reinstated != null) { _MilitaryPointsAdjustmentRecordRepository.Add(reinstated); }
                                        _MilitaryPointsAdjustmentRecordRepository.Add(yearClean);
                                        _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
                                        ups = await _userPointsSummaryService.UpdateUserPointSummary(ups, DateTime.Now, militaryUser, resultPoints, null, DateTime.Now);
                                        _userPointsSummaryRepository.Add(ups);
                                    }
                                    _userPointsSummaryRepository.SaveChanges();
                                    yearClean.UserPointsSummaryId = ups.Id;
                                    if (reinstated != null) { reinstated.UserPointsSummaryId = ups.Id; }
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (militaryUser.IsDischargeDeductExecuted == false || militaryUser.IsDischargeDeductExecuted == null)
                    {
                        _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}，是否發點:{militaryUser.IsCommissioning}，註冊時間:{militaryUser.RegistrationTime}，註銷時間:{militaryUser.DeactivationTime}");
                        if (militaryUser.DischargeTime != null && (((DateTime)militaryUser.DischargeTime).AddDays(1)) <= currentDate)
                        {
                            #region 退伍後身分
                            updateMembertype = SwitchRetireMemberTye(militaryUser.MemberType.Value);
                            #endregion
                            _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}未發點但符合退伍凍結條件，更新其資訊。");
                            militaryUser.AvailableMilitaryPoints = 0;
                            militaryUser.IsDischargeDeductExecuted = true;
                            militaryUser.MemberDataExpirationTime = DateTime.Now;
                            militaryUser.MemberType = updateMembertype;
                            militaryUser.IsCommissioning = false;
                            militaryUser.LatestUpdatedOn = DateTime.Now;
                            updateUserList.Add(militaryUser);

                            UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == militaryUser.Id).FirstOrDefault();
                            if (subData != null)
                            {
                                subData.MemberType = updateMembertype;
                                updateUserSubDataList.Add(subData);
                            }
                        }
                    }
                }
            }
            #endregion

            #region 先收起來

            if (updateUserList.Count() != 0)
            {
                await _userRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，更新個人點數紀錄共 {updateUserList.Count()}筆");

            if (updateUserSubDataList.Count != 0)
            {
                await _userSubDataRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，退伍更新個人資訊(UserSubData)共 {updateUserSubDataList.Count()}筆"); 

            if (retireFreeezeList.Count() != 0)
            {
                _MilitaryPointsAdjustmentRecordRepository.AddRange(retireFreeezeList);
                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC}共 {retireFreeezeList.Count()}筆");

            if (reinstatedList.Count() != 0)
            {
                _MilitaryPointsAdjustmentRecordRepository.AddRange(reinstatedList);
                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC}共 {reinstatedList.Count()}筆");

            if (isFirstDayOfYear)
            {
                if (yearCleanList.Count() != 0)
                {
                    _MilitaryPointsAdjustmentRecordRepository.AddRange(yearCleanList);
                    await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                }
                _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_YEAR_CLEAN_DESC}共 {yearCleanList.Count()}筆");

                if (yearGiveList.Count() != 0)
                {
                    _MilitaryPointsAdjustmentRecordRepository.AddRange(yearGiveList);
                    await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                }
                _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_YEAR_GIVE_DESC}共 {yearGiveList.Count()}筆");
            }
            else
            {
                if (meetSeniorityList.Count() != 0)
                {
                    _MilitaryPointsAdjustmentRecordRepository.AddRange(meetSeniorityList);
                    await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                }
                _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_MEET_SENIORITY_DESC}共 {meetSeniorityList.Count()}筆");
            }

            _logger.LogInformation($"{execDesc}確認點，預計發送通知共 {militaryNoticeList.Count()}筆");
            MilitaryNotice(militaryNoticeList);
            _logger.LogInformation($"{execDesc}確認點，寫入發送通知共 {militaryNoticeList.Count()}筆");

            //if (reinstatedList.Count() != 0)
            //{
            //    _MilitaryPointsAdjustmentRecordRepository.AddRange(reinstatedList);
            //    _MilitaryPointsAdjustmentRecordRepository.SaveChanges();
            //}

            result.ResponseCode = 200;
            string msg = $"{execDesc}完成，今日符合任官條件，已註冊且未註銷帳號共有{militaryList.Count()}人";
            msg += $"；今日符合退伍凍結點數共{retireFreeezeCount}人";
            if (isFirstDayOfYear)
            {
                msg += $"；本年度符合年末清零共{yearCleanCount}人；本年度符合年初核配共{yearGiveCount}人。";
            }
            else
            {
                msg += $"；今日符合滿年資補足點數共{meetSeniorityCount}人。";
            }
            result.ResponseMsg = msg;
            return result;
            #endregion 先收起來
        }

        /// <summary>
        /// 發放點數通知
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        private void MilitaryNotice(List<MilitaryNoticeForm> militaryNoticeList)
        {
            DateTime now = DateTime.Now;
            int rocYear = now.Year - 1911;
            List<MessageSendLog> messageSendLogList = new List<MessageSendLog>();
            foreach (var form in militaryNoticeList) 
            {
                string execDesc = "寫入推播";
                _logger.LogInformation($"{execDesc}開始；參數:{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                
                var user = _userRepository.Query().Where(x => x.Id == form.UserId).FirstOrDefault();

                bool isPush = form.IsPush;//true
                bool isSms = form.IsSms;//false
                bool isEmail = form.IsEmail;//false
                var config = _sendMessageConfigRepository.Query().Where(x => x.ConfigName.Equals(SimplConstants.MILITARY_NOTICE)).FirstOrDefault();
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
                _logger.LogInformation($"{execDesc}確認點；form.Class :{form.Class}");
                switch (form.Class)
                {
                    case 1:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]{rocYear - 1}年度核配點數回收，{rocYear}年核配點數配發通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，依總部規定，{rocYear - 1}年核配點數(您的餘額；{form.removePoints}點)已於{rocYear - 1}年12月31日回收無法繼續使用；{rocYear}年核配點數(您任官{form.verifySeniorityYear}年，點數：{form.points}點)，現在已經配核至您個人的APP虛擬帳戶中，歡迎您繼續使用新年度核配點數購物，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008。";
                        break;
                    case 2:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]{rocYear}年度核配點數增加通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，依總部規定，恭喜您於{form.ScheduledDate:MM}月{form.ScheduledDate:dd}日因任官滿{form.verifySeniorityYear}年獲得{rocYear}年度核配點數：{form.points}點，此年度核配點數之使用期限為{rocYear}年12月31日，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008。";
                        break;
                    case 3:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]退伍點數凍結通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，恭喜您於{rocYear}年{form.ScheduledDate:MM}月{form.ScheduledDate:dd}日榮退，因依總部規定退伍後須將{rocYear}年度未使用點數：{form.points}點回收，您仍可繼續使用APP並以現金購物，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008。";
                        break;
                    case 4:
                        messageLog.Title = $"[{SimplConstants.EC_SYSTEM_NAME}]退伍即將到期通知";
                        messageLog.Content = $"敬愛的{user.Nickname}袍澤您好，恭喜您將於{rocYear}年{form.ScheduledDate:MM}月{form.ScheduledDate:dd}日榮退，依總部規定退伍後須將未使用完的點數回收，提醒您仍持有{rocYear}年度點數：{form.points}點未使用完，祝您購物愉快。{SimplConstants.EC_SYSTEM_NAME}敬上，客服電話：0809-095-008。";
                        break;
                }
                if (!string.IsNullOrEmpty(messageLog.Title) && !string.IsNullOrEmpty(messageLog.Content))
                {
                    messageSendLogList.Add( messageLog );
                    _logger.LogInformation($"{execDesc} End；messageLog :{JsonConvert.SerializeObject(messageLog, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");
                }
            }
            if (messageSendLogList != null && messageSendLogList.Count() != 0)
            {
                _messageSendLogRepository.AddRange(messageSendLogList);
                _messageSendLogRepository.SaveChanges();
            }
        }

        /// <summary>
        ///任官發放點數:異動List-ExportExcel
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public List<Dictionary<string, object>> GetMilitaryPointsList()
        {
            DailyUpdateMilitaryPointsForm result = new DailyUpdateMilitaryPointsForm();
            List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
           
            var MilitaryList = _userRepository.Query().Where(x => x.IsCommissioning == true).ToList();
          
            var AddString = "";
            var adjSource = "";           
            if (MilitaryList == null)
            {
                return null;
            }

            string[] adjSourceList = new string[] { SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_YEAR_CLEAN, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_REINSTATED_GIVE};
            foreach (var MilitaryItem in MilitaryList)
            {
                var mpAdRecDetail = _MilitaryPointsAdjustmentRecordRepository.Query().Where(x=> x.CustomerNo == Convert.ToString(MilitaryItem.Id) && adjSourceList.Contains(x.AdjustmentSource)).ToList();
                if (mpAdRecDetail == null)
                {
                    return null;
                }
                foreach (var adRecItem in mpAdRecDetail)
                {
                    Dictionary<string, object> dict = new Dictionary<string, object>();
                    dict.Add("CustomerNo", adRecItem.CustomerNo);
                    dict.Add("PointsYear", Convert.ToString(adRecItem.PointsYear));
                    dict.Add("AdjustmentTime", Convert.ToString(adRecItem.AdjustmentTime));
                    switch (adRecItem.AdjustmentSource)
                    {
                        case SimplConstants.MP_TYPE_YEAR_GIVE:
                            adjSource = SimplConstants.MP_TYPE_YEAR_GIVE_DESC;
                            break;
                        case SimplConstants.MP_TYPE_YEAR_CLEAN:
                            adjSource = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC;
                            break;
                        case SimplConstants.MP_TYPE_MEET_SENIORITY:
                            adjSource = SimplConstants.MP_TYPE_MEET_SENIORITY_DESC;
                            break;
                        case SimplConstants.MP_TYPE_RETIRE_FREEZE:
                            adjSource = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC;
                            break;
                        case SimplConstants.MP_TYPE_REINSTATED_GIVE:
                            adjSource = SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC;
                            break;
                    }
                    dict.Add("AdjustmentSource", adjSource);
                    if (adRecItem.IsAdd == true)
                        AddString = "增加";
                    else
                        AddString = "減少";
                    dict.Add("IsAdd", AddString);
                    dict.Add("AdjustmentPoints", adRecItem.AdjustmentPoints);
                    dataList.Add(dict);
                }               
            }       
           
            return dataList;
        }
        #endregion

        private int ReinstatedGivePoints(User u,int year)
        {
            int returnPoints = 0;
            List<MilitaryPoints_AdjustmentRecord> marList = _MilitaryPointsAdjustmentRecordRepository.Query()
                .Where(item => item.CustomerNo.Equals(u.Id.ToString()) && item.PointsYear == year && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_REINSTATED_GIVE.ToString()) && !item.AdjustmentSource.Equals(SimplConstants.MP_TYPE_PAUSE_TO_ZERO.ToString()))
                .ToList();
            if (marList != null && marList.Count() != 0)
            {
                foreach(var mpr in marList)
                {
                    returnPoints += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                }
            }
            return returnPoints;
        }

        private void UpdatetMilitaryPoints(ref User u, string type, int adjustmentPoints, ref int originalPoints, ref int resultPoints)
        {
            string execDesc =  $"更新點數-點數異動";
            bool checkVersion = default;
            long userId = u.Id;
            DateTimeOffset now = DateTimeOffset.Now;
            while (!checkVersion)
            {
                _dbcontext.Entry(u).State = EntityState.Detached;
                u = _dbcontext.Users.Find(userId);
                int currentMilitaryPointVersion = u.MilitaryPointVersion;
                originalPoints = u.AvailableMilitaryPoints ?? 0;
                _logger.LogInformation($"Version:{currentMilitaryPointVersion}");
                // 點數退還後，user點數(type : PAUSE(暫停點數)、RETURN(歸還點數)、EDIT(資料異動)、RETIRE(退伍))
                if (type.Equals(SimplConstants.MP_TYPE_YEAR_CLEAN_DESC, StringComparison.OrdinalIgnoreCase))// 年末清零
                {
                    resultPoints = 0;
                }
                else if (type.Equals(SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC, StringComparison.OrdinalIgnoreCase)) //復官返還
                {
                    resultPoints = originalPoints + adjustmentPoints;
                }
                else if (type.Equals(SimplConstants.MP_TYPE_YEAR_GIVE_DESC, StringComparison.OrdinalIgnoreCase)) //年初核配
                {
                    resultPoints = originalPoints + adjustmentPoints;
                }
                else if (type.Equals(SimplConstants.MP_TYPE_MEET_SENIORITY_DESC, StringComparison.OrdinalIgnoreCase)) //專案補發
                {
                    resultPoints = originalPoints + adjustmentPoints;
                    if (resultPoints < 0)
                    {
                        resultPoints = 0;
                    }
                }
                else if (type.Equals(SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC, StringComparison.OrdinalIgnoreCase)) // 退伍清零
                {
                    resultPoints = 0;
                }

                _logger.LogInformation($"開始更新使用者公費點數, originalPoints:{originalPoints}");
                object[] paramItems = new object[]
                {
                            new SqlParameter("@militaryPointVersion", currentMilitaryPointVersion),
                            new SqlParameter("@userId", userId),
                            new SqlParameter("@resultPoints", resultPoints),
                            new SqlParameter("@newMilitaryPointVersion", currentMilitaryPointVersion +1),
                            new SqlParameter("@now", now),
                            new SqlParameter("@originalPoints", originalPoints)

                };
                int execResult = _dbcontext.Database.ExecuteSqlRaw(
                        "update Core_User set AvailableMilitaryPoints = @resultPoints,MilitaryPointVersion = @newMilitaryPointVersion, LatestUpdatedOn = @now where MilitaryPointVersion = @militaryPointVersion and id = @userId and AvailableMilitaryPoints = @originalPoints"
                        , paramItems);
                _logger.LogInformation($"{execDesc}確認點，當前交易版本{currentMilitaryPointVersion}，更新筆數:{execResult}");
                if (execResult != 0)
                {
                    checkVersion = true;
                    _logger.LogInformation("結束更新使用者公費點數");
                }
            }
        }

        #region 匯入Excel檔案
        /// <summary>
        /// 任官發放點數-每日、退伍清零、復官點數歸還
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public DailyUpdateMilitaryPointsForm ImMilitaryMemberData(string fileInfo)
        {
            DailyUpdateMilitaryPointsForm result = new DailyUpdateMilitaryPointsForm();

            // target
            DataTable MilitaryMemberExcelTable = new DataTable();
            MilitaryMemberExcelTable = LoadExcelAsDataTable(2, 3, @"C:\temp\服裝站帳號清冊.xlsx");

           

            result.ResponseCode = 200;
            result.ResponseMsg = "更新任官發放點數-每日成功";

            return result;
        }

        /// <summary>
        /// load Excel97/Excel2007 as DataTable
        /// </summary>
        public static DataTable LoadExcelAsDataTable(int headRow,int rowStart, String xlsFilename= @"C:\temp\服裝站帳號清冊.xlsx")
        {
            FileInfo fi = new FileInfo(xlsFilename);
            using (FileStream fstream = new FileStream(fi.FullName, FileMode.Open))
            {
                IWorkbook wb;
                if (fi.Extension == ".xlsx")
                    wb = new XSSFWorkbook(fstream); // excel2007
                else
                    wb = new HSSFWorkbook(fstream); // excel97

                // 只取第一個sheet。
                ISheet sheet = wb.GetSheetAt(0);

                // target
                DataTable table = new DataTable();

                // 由第一列取標題做為欄位名稱
                IRow headerRow = sheet.GetRow(headRow);
                int cellCount = headerRow.LastCellNum; // 取欄位數
                for (int i = headerRow.FirstCellNum; i < cellCount; i++)
                {
                    table.Columns.Add(new DataColumn(headerRow.GetCell(i).StringCellValue));
                }

                // 略過第零列(標題列)，一直處理至最後一列
                //for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                for (int i = rowStart; i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    DataRow dataRow = table.NewRow();

                    //依先前取得的欄位數逐一設定欄位內容
                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        ICell cell = row.GetCell(j);
                        if (cell != null)
                        {
                            //如要針對不同型別做個別處理，可善用.CellType判斷型別
                            //再用.StringCellValue, .DateCellValue, .NumericCellValue...取值

                            switch (cell.CellType)
                            {
                                case CellType.Numeric:
                                    dataRow[j] = cell.NumericCellValue;
                                    break;
                                default: // String
                                         //此處只簡單轉成字串
                                    dataRow[j] = cell.StringCellValue;
                                    break;
                            }
                        }
                    }

                    table.Rows.Add(dataRow);
                }
               
                // success
                return table;
            }
        }
        #endregion

        public int CalculateUserSpecialAdjustment(long userId, int pointsYear, bool isCommissioning, long updateUserId, ref List<MilitaryPoints_SpecialAdjustment> adjList)
        {
            int totalAdj = 0;
            if (isCommissioning)
            {
                adjList = _militaryPointsSpecialAdjustmentRepository.Query().Where(x => x.UserId == userId && x.PointsYear == pointsYear && x.ExecuteStatus != SpecialAdjExecuteStatus.FINISH).OrderByDescending(x => x.CreatedOn).ToList();
                totalAdj = adjList.Sum(x => (x.IsAdd ? 1 : -1) * x.RemainPoints);
            }

            return totalAdj;
        }

        public void UpdateUserSpecialAdjustment(long userId, int remainPoints, long updateUserId, List<MilitaryPoints_SpecialAdjustment> adjList)
        {
            bool isIncrement = remainPoints >= 0;
            int absPoints = Math.Abs(remainPoints);

            adjList.ForEach(x =>
            {
                bool shouldFinish = isIncrement || x.IsAdd;
                if (shouldFinish)
                {
                    x.UsedPoints = x.AdjustmentPoints;
                    x.RemainPoints = 0;
                    x.ExecuteStatus = SpecialAdjExecuteStatus.FINISH;
                }
                else
                {
                    int deduction = absPoints >= x.RemainPoints ? x.RemainPoints : absPoints;
                    if(absPoints != 0)
                    {
                        //x.UsedPoints += deduction;
                        //x.RemainPoints = x.AdjustmentPoints - x.UsedPoints;
                        x.RemainPoints = deduction;
                        x.UsedPoints = x.AdjustmentPoints - x.UsedPoints;
                        x.ExecuteStatus = x.RemainPoints == x.AdjustmentPoints
                            ? SpecialAdjExecuteStatus.NOTEXECUTED
                            : (x.RemainPoints == 0 ? SpecialAdjExecuteStatus.FINISH : SpecialAdjExecuteStatus.EXECUTED);
                        absPoints -= x.RemainPoints;
                    }
                    else
                    {
                        x.UsedPoints = x.AdjustmentPoints;
                        x.RemainPoints = 0;
                        x.ExecuteStatus = SpecialAdjExecuteStatus.FINISH;
                    }
                }
                x.LatestUpdatedOn = DateTime.Now;
                x.LatestUpdatedById = updateUserId;
            });
        }

        public (bool, int, MilitaryPoints_AdjustmentRecord) ExecuteMilitaryPointsSpecialAdjustment(ref User target, DateTime now, int rocYear, int points, string type, string orderNo)
        {
            List<MilitaryPoints_SpecialAdjustment> adjList = new List<MilitaryPoints_SpecialAdjustment>();
            int specialPoints = CalculateUserSpecialAdjustment(target.Id, now.Year, true, target.Id, ref adjList);
            bool isIncrement = specialPoints >= 0;
            int absPoints = Math.Abs(specialPoints);
            int remainSpecialPoints = 0; 
            if (adjList.Count > 0)
            {
                if (specialPoints == 0)
                {
                    UpdateUserSpecialAdjustment(target.Id, remainSpecialPoints, target.Id, adjList);
                    return (true, specialPoints, null);
                }
                else
                {
                    if (!isIncrement && target.AvailableMilitaryPoints < absPoints)
                    {
                        absPoints = target.AvailableMilitaryPoints ?? 0;
                        remainSpecialPoints = specialPoints - absPoints * -1;
                    }
                    if (absPoints != 0)
                    {
                        int originalPoints = target.AvailableMilitaryPoints ?? 0;
                        int resultPoints = originalPoints + (isIncrement ? 1 : -1) * absPoints;
                        _logger.LogInformation($"userId:{target.Id},原點數:{originalPoints}, 專案異動後:{resultPoints}");

                        MilitaryPoints_AdjustmentRecord marAdj = new MilitaryPoints_AdjustmentRecord
                        {
                            CustomerNo = target.Id.ToString(),
                            PointsYear = now.Year,
                            AdjustmentTime = now,
                            AdjustmentSource = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN,
                            IsAdd = isIncrement,
                            AdjustmentPoints = absPoints,
                            AdjustmentMemo = SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN_DESC,
                            LatestUpdatedById = target.Id,
                            LatestUpdatedOn = now,
                            OriginalPoints = originalPoints,
                            ResultPoints = resultPoints
                        };
                        _MilitaryPointsAdjustmentRecordRepository.Add(marAdj);
                        target.AvailableMilitaryPoints = resultPoints;
                        UpdateUserSpecialAdjustment(target.Id, remainSpecialPoints, target.Id, adjList);

                        string note = $"{rocYear}/{now.ToString("MM/dd")}:";
                        if (type.Equals("REINSTATED"))
                        {
                            note += $"因復官返還{points}點,";
                        }
                        else if (type.Equals("REGISTER"))
                        {
                            note += $"因註冊發點{points}點,";
                        }
                        else if (type.Equals("YEARGIVE"))
                        {
                            note += $"因年初核配{points}點,";
                        }
                        else if (type.Equals("MEETSENIORITY"))
                        {
                            note += $"因任官滿年資補發{points}點,";
                        }
                        else if (type.Equals("CANCELORDER"))
                        {
                            note += $"因取消訂單[{orderNo ?? ""}]返還{points}點,";
                        }
                        else if (type.Equals("RETURNORDER"))
                        {
                            note += $"因退貨訂單[{orderNo ?? ""}]返還{points}點,";
                        }
                        note += $"執行{rocYear}年度專案點數異動,{(isIncrement ? "還點" : "扣點")}{absPoints}點{(remainSpecialPoints == 0 ? "" : $",不足{Math.Abs(remainSpecialPoints)}點")}。";
                        
                        UserRemark remark = new UserRemark
                        {
                            UserId = target.Id,
                            Content = note,
                            Type = isIncrement ? SimplConstants.EDIT_TYPE_MP_INC_DESC : SimplConstants.EDIT_TYPE_MP_DEC_DESC,
                            CreatedById = target.Id,
                            CreatedOn = now
                        };
                        _userRemarkRepository.Add(remark);

                        return (true, (isIncrement ? 1 : -1) * absPoints, marAdj);
                    }
                    return (false, 0, null);
                }
            }
            else
            {
                return (false, 0, null);
            }
        }

        public async Task<DailyUpdateMilitaryPointsForm> CadetMilitaryPointsCalculate(bool isFirstDayOfAugust)
        {
            string execDesc = $"軍校生點數補發";
            _logger.LogInformation($"{execDesc}開始");

            DailyUpdateMilitaryPointsForm result = new DailyUpdateMilitaryPointsForm();
            var currentDate = DateTime.Now.Date;

            List<MilitaryPoints_AdjustmentRecord> yearCleanList = new List<MilitaryPoints_AdjustmentRecord>();          //年末清零點數紀錄
            List<MilitaryPoints_AdjustmentRecord> yearGiveList = new List<MilitaryPoints_AdjustmentRecord>();           //年初核配點數紀錄
            List<MilitaryPoints_AdjustmentRecord> meetSeniorityList = new List<MilitaryPoints_AdjustmentRecord>();      //滿任官年份發放點數紀錄
            List<MilitaryPoints_AdjustmentRecord> retireFreeezeList = new List<MilitaryPoints_AdjustmentRecord>();      //退伍凍結紀錄列表
            List<MilitaryPoints_AdjustmentRecord> reinstatedList = new List<MilitaryPoints_AdjustmentRecord>();         //復官點數歸還紀錄列表
            List<MilitaryNoticeForm> militaryNoticeList = new List<MilitaryNoticeForm>();      //通知列表
            List<User> updateUserList = new List<User>();
            List<UserSubData> updateUserSubDataList = new List<UserSubData>();

            DateTime scheduledDate = DateTime.Now;
            var memberTypePointsDict = _systemValueRepository.Query()
                .Where(x => x.Type == SimplConstants.MEMBERTYPE_POINTS)
                .AsEnumerable()
                .GroupBy(x => x.Name)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToDictionary(
                        x => int.TryParse(x.Value, out var year) ? year : 0,
                        x => int.TryParse(x.Description, out var points) ? points : 0
                    )
                );
            #region 軍校生
            var cadetList = _userRepository.Query().Where(x => x.MemberType == MemberTypeConstants.TYPE_CADET).ToList();
            foreach (var cadetUser in cadetList)
            {
                // 判斷使用者是否符合更新點數條件: RegistrationTime->已有註冊時間 && DeactivationTime->未有帳號停用時間
                if (cadetUser.RegistrationTime != null && cadetUser.DeactivationTime == null)
                {
                    // 判斷使用者是否符合更新點數條件: IsCommissioning
                    if (cadetUser.IsCommissioning != null && cadetUser.IsCommissioning == true)
                    {
                        // 判斷使用者是否符合退伍資格
                        if (cadetUser.DischargeTime != null && (((DateTime)cadetUser.DischargeTime).AddDays(1)) <= currentDate)
                        {
                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}新增退伍凍結紀錄。");
                            int originalPoints = cadetUser.AvailableMilitaryPoints ?? 0;
                            int resultPoints = default;
                            //militaryUser.AvailableMilitaryPoints = 0;
                            User adjustUser = cadetUser;
                            UpdatetMilitaryPoints(ref adjustUser, SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC, originalPoints, ref originalPoints, ref resultPoints);

                            MilitaryPoints_AdjustmentRecord retireFreeze = new MilitaryPoints_AdjustmentRecord
                            {
                                CustomerNo = Convert.ToString(cadetUser.Id),
                                PointsYear = DateTime.Now.Year,
                                AdjustmentTime = DateTime.Now,
                                AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                AdjustmentPoints = Convert.ToInt32(originalPoints),
                                OriginalPoints = originalPoints,
                                ResultPoints = resultPoints,
                                AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                IsAdd = false,
                                LatestUpdatedOn = DateTime.Now
                            };
                            retireFreeezeList.Add(retireFreeze);

                            #region 暫時不發推播
                            MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                            {
                                UserId = cadetUser.Id,
                                Class = 3,
                                points = originalPoints,
                                verifySeniorityYear = DateTime.Now.Year,
                                IsEmail = true,
                                IsPush = true,
                                IsRightNow = true,
                                IsSms = false,
                                ScheduledDate = scheduledDate
                            };
                            //militaryNoticeList.Add(militaryNoticeForm);
                            #endregion

                            adjustUser.IsDischargeDeductExecuted = true;
                            adjustUser.MemberDataExpirationTime = DateTime.Now;
                            adjustUser.MemberType = 2;
                            adjustUser.IsCommissioning = false;
                            adjustUser.LatestUpdatedOn = DateTime.Now;
                            updateUserList.Add(adjustUser);

                            UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == cadetUser.Id).FirstOrDefault();
                            if (subData != null)
                            {
                                subData.MemberType = 2;
                                updateUserSubDataList.Add(subData);
                            }
                        }
                        else
                        {
                            // 判斷是否執行年末清零與年初配點
                            if (isFirstDayOfAugust)
                            {
                                // 判斷任官日期為空
                                if (cadetUser.CommissioningDate != null)
                                {
                                    MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                    {
                                        UserId = cadetUser.Id,
                                        Class = 1,
                                        IsEmail = true,
                                        IsPush = true,
                                        IsRightNow = true,
                                        IsSms = false,
                                        ScheduledDate = scheduledDate,
                                    };

                                    int originalPoints = cadetUser.AvailableMilitaryPoints ?? 0;
                                    int resultPoints = default;
                                    User adjustUser = cadetUser;
                                    adjustUser.AvailableMilitaryPoints = resultPoints;

                                    //年末清零
                                    MilitaryPoints_AdjustmentRecord yearClean = new MilitaryPoints_AdjustmentRecord
                                    {
                                        CustomerNo = Convert.ToString(cadetUser.Id),
                                        PointsYear = (DateTime.Now.Year - 1),
                                        AdjustmentTime = DateTime.Now,
                                        AdjustmentSource = SimplConstants.MP_TYPE_YEAR_CLEAN,
                                        AdjustmentPoints = Convert.ToInt32(originalPoints),
                                        OriginalPoints = originalPoints,
                                        ResultPoints = resultPoints,
                                        AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC,
                                        IsAdd = false,
                                        LatestUpdatedOn = DateTime.Now
                                    };
                                    //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}新增年末清零紀錄。");
                                    yearCleanList.Add(yearClean);

                                    militaryNoticeForm.removePoints = yearClean.AdjustmentPoints;

                                    adjustUser.LatestUpdatedOn = DateTime.Now;

                                    //查詢今年的年初和註冊核配點數紀錄
                                    var lastYearGiveRecord = _MilitaryPointsAdjustmentRecordRepository.Query()
                                        .Where(x => x.CustomerNo == Convert.ToString(cadetUser.Id) && x.PointsYear == currentDate.Year
                                            && (x.AdjustmentSource == SimplConstants.MP_TYPE_YEAR_GIVE || x.AdjustmentSource == SimplConstants.MP_TYPE_REGISTER_GIVE))
                                        .OrderByDescending(x => x.AdjustmentTime)
                                        .FirstOrDefault();
                                    if (lastYearGiveRecord == null)
                                    {
                                        int verifySeniorityYear = 0;
                                        DateTime? seniorityDate = cadetUser.SoldierDate != null ?
                                            cadetUser.SoldierDate : (cadetUser.SergeantDate != null ?
                                                cadetUser.SergeantDate : (cadetUser.OfficerDate != null ? cadetUser.OfficerDate : cadetUser.CommissioningDate));

                                        //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}確認是否要發放年初核配點數");
                                        for (int y = 3; y > 0; y--)
                                        {
                                            var verifySeniorityDate = Convert.ToDateTime(seniorityDate).AddYears(y).Date;
                                            //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}第{y}年日期:{verifySeniorityDate}");
                                            if (currentDate >= verifySeniorityDate)
                                            {
                                                verifySeniorityYear = y;
                                                break;
                                            }
                                        }

                                        militaryNoticeForm.verifySeniorityYear = verifySeniorityYear;
                                        //_logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}已滿年資:{verifySeniorityYear}");
                                        if (verifySeniorityYear >= 1)
                                        {
                                            int adjustmentPoints = memberTypePointsDict.TryGetValue(MemberTypeConstants.TYPE_CADET.ToString(), out var type) && type.TryGetValue(verifySeniorityYear, out int points) ? points : 0;
                                            //int adjustmentPoints = verifySeniorityYear == 1 ? SimplConstants.MP_FULLY_FIRST_YEAR : (verifySeniorityYear == 2 ? SimplConstants.MP_FULLY_SECOND_YEAR : SimplConstants.MP_FULLY_THIRD_YEAR);
                                            adjustUser.AvailableMilitaryPoints = adjustmentPoints;
                                            //UpdatetMilitaryPoints(ref adjustUser , SimplConstants.MP_TYPE_YEAR_GIVE_DESC, adjustmentPoints, ref originalPoints, ref resultPoints);

                                            //年初核配點數
                                            MilitaryPoints_AdjustmentRecord yearGive = new MilitaryPoints_AdjustmentRecord
                                            {
                                                CustomerNo = Convert.ToString(cadetUser.Id),
                                                PointsYear = DateTime.Now.Year,
                                                AdjustmentTime = DateTime.Now,
                                                AdjustmentSource = SimplConstants.MP_TYPE_YEAR_GIVE,
                                                AdjustmentPoints = adjustmentPoints,
                                                OriginalPoints = 0,
                                                ResultPoints = adjustmentPoints,
                                                AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_GIVE_DESC,
                                                IsAdd = true,
                                                LatestUpdatedOn = DateTime.Now
                                            };
                                            //_logger.LogInformation($"{execDesc}成功，使用者:{militaryUser.Id}符合任官滿{verifySeniorityYear}年年資條件，年初核配發放點數{yearGive.AdjustmentPoints}");
                                            yearGiveList.Add(yearGive);

                                            militaryNoticeForm.points = yearGive.AdjustmentPoints;
                                            //militaryNoticeList.Add(militaryNoticeForm);

                                            var (isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjustUser, scheduledDate, scheduledDate.Year - 1911, adjustmentPoints, "YEARGIVE", null);
                                            _logger.LogInformation($"userid:{cadetUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");

                                            adjustUser.MemberDataExpirationTime = DateTime.Now;
                                            adjustUser.LatestUpdatedOn = DateTime.Now;
                                        }
                                        //else
                                        //{
                                        //    _logger.LogInformation($"{execDesc}確認點，使用者:{militaryUser.Id}年資未滿一年，不發放年初核配點數");
                                        //}
                                    }
                                    updateUserList.Add(adjustUser);
                                }
                                else
                                {
                                    _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}任官日期為空，不執行年末清零與年初核配點數");
                                }
                            }
                            else
                            {
                                // 判斷任官日期為空
                                if (cadetUser.CommissioningDate != null)
                                {
                                    //計算滿幾年年資
                                    int verifySeniorityYear = 0;
                                    DateTime? seniorityDate = cadetUser.CommissioningDate;

                                    //_logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}確認是否要發放任官滿年資點數");
                                    for (int y = 3; y > 0; y--)
                                    {
                                        var verifySeniorityDate = Convert.ToDateTime(seniorityDate).AddYears(y).Date;
                                        //_logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}第{y}年日期:{verifySeniorityDate}");
                                        if (currentDate >= verifySeniorityDate)
                                        {
                                            verifySeniorityYear = y;
                                            break;
                                        }
                                    }

                                    //_logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}已滿年資:{verifySeniorityYear}");
                                    if (verifySeniorityYear >= 1)
                                    {
                                        //查詢今年的所有任官滿年份或專案補發點數之紀錄
                                        int totalSeniorityGivePoint = 0;
                                        var lastSeniorityRecordList = _MilitaryPointsAdjustmentRecordRepository.Query()
                                            .Where(x => x.CustomerNo == Convert.ToString(cadetUser.Id) && x.PointsYear == currentDate.Year && x.AdjustmentSource == SimplConstants.MP_TYPE_MEET_SENIORITY)
                                            .ToList();
                                        if (lastSeniorityRecordList != null && lastSeniorityRecordList.Count() != 0)
                                        {
                                            foreach (var record in lastSeniorityRecordList)
                                            {
                                                totalSeniorityGivePoint += record.AdjustmentPoints;
                                            }
                                            _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}曾發放{currentDate.Year}年任官滿年資或專案補發點數，紀錄有:{lastSeniorityRecordList.Count()}筆，共發放:{totalSeniorityGivePoint}點");
                                        }
                                        else
                                        {
                                            _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}未曾發{currentDate.Year}年放任官滿年資或專案補發點數");
                                        }

                                        //查詢今年的最後一筆年初核配或註冊發放點數紀錄
                                        int lastRegOrYearGivePoint = 0;
                                        string[] givePointType = new string[] { SimplConstants.MP_TYPE_REGISTER_GIVE, SimplConstants.MP_TYPE_YEAR_GIVE };
                                        var giveRecord = _MilitaryPointsAdjustmentRecordRepository.Query()
                                            .Where(x => x.CustomerNo == Convert.ToString(cadetUser.Id) && x.PointsYear == currentDate.Year && givePointType.Contains(x.AdjustmentSource))
                                            .OrderByDescending(x => x.AdjustmentTime)
                                            .FirstOrDefault();
                                        if (giveRecord != null)
                                        {
                                            lastRegOrYearGivePoint = giveRecord.AdjustmentPoints;
                                            _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}曾發放{currentDate.Year}年年初核配或註冊發放點數:{lastRegOrYearGivePoint}點");
                                        }
                                        else
                                        {
                                            _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}未曾發放{currentDate.Year}年年初核配或註冊發放點數");
                                        }

                                        int specialCasePoint = 0;
                                        var specialRecord = _MilitaryPointsAdjustmentRecordRepository.Query()
                                            .Where(x => x.CustomerNo == Convert.ToString(cadetUser.Id) && x.PointsYear == currentDate.Year && x.AdjustmentSource == SimplConstants.MP_TYPE_SPECIAL_CASE)
                                            .OrderByDescending(x => x.AdjustmentTime)
                                            .ToList();
                                        if (specialRecord != null && specialRecord.Count > 0)
                                        {
                                            foreach (var mpr in specialRecord)
                                            {
                                                specialCasePoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                                            }
                                            _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}[{currentDate.Year}年]特殊處理:{specialCasePoint}點");
                                        }

                                        int givePoint = memberTypePointsDict.TryGetValue(MemberTypeConstants.TYPE_CADET.ToString(), out var type) && type.TryGetValue(verifySeniorityYear, out int points) ? points : 0;

                                        //計算滿年資應給予點數 = 滿年資點數 - 今年的最後一筆年初核配或註冊發放的點數 - 任官滿年資或專案補發點數 - 特殊處理
                                        givePoint = givePoint - lastRegOrYearGivePoint - totalSeniorityGivePoint - specialCasePoint;

                                        if (givePoint > 0)
                                        {
                                            int originalPoints = cadetUser.AvailableMilitaryPoints ?? 0;
                                            int resultPoints = default;

                                            cadetUser.AvailableMilitaryPoints = (cadetUser.AvailableMilitaryPoints != null ? cadetUser.AvailableMilitaryPoints : 0) + givePoint;
                                            MilitaryPoints_AdjustmentRecord meetSeniority = new MilitaryPoints_AdjustmentRecord
                                            {
                                                CustomerNo = Convert.ToString(cadetUser.Id),
                                                PointsYear = DateTime.Now.Year,
                                                AdjustmentTime = DateTime.Now,
                                                AdjustmentSource = SimplConstants.MP_TYPE_MEET_SENIORITY,
                                                AdjustmentPoints = givePoint,
                                                OriginalPoints = originalPoints,
                                                ResultPoints = cadetUser.AvailableMilitaryPoints,
                                                AdjustmentMemo = SimplConstants.MP_TYPE_MEET_SENIORITY_DESC,
                                                IsAdd = true,
                                                LatestUpdatedOn = DateTime.Now
                                            };
                                            _logger.LogInformation($"{execDesc}成功，使用者:{cadetUser.Id}符合發放任官滿{verifySeniorityYear}年年資條件，發放點數{givePoint}");
                                            meetSeniorityList.Add(meetSeniority);

                                            User adjustUser = cadetUser;
                                            var (isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjustUser, DateTime.Now, scheduledDate.Year - 1911, givePoint, "MEETSENIORITY", null);
                                            givePoint = (adjustUser.AvailableMilitaryPoints ?? 0) - originalPoints;
                                            UpdatetMilitaryPoints(ref adjustUser, SimplConstants.MP_TYPE_MEET_SENIORITY_DESC, givePoint, ref originalPoints, ref resultPoints);
                                            _logger.LogInformation($"userid:{cadetUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");

                                            adjustUser.MemberDataExpirationTime = DateTime.Now;
                                            adjustUser.LatestUpdatedOn = DateTime.Now;
                                            updateUserList.Add(adjustUser);
                                            //_userRepository.SaveChanges();

                                            #region 暫時不發推播
                                            MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                            {
                                                UserId = cadetUser.Id,
                                                Class = 2,
                                                points = meetSeniority.AdjustmentPoints,
                                                verifySeniorityYear = verifySeniorityYear,
                                                IsEmail = true,
                                                IsPush = true,
                                                IsRightNow = true,
                                                IsSms = false,
                                                ScheduledDate = scheduledDate
                                            };
                                            //militaryNoticeList.Add(militaryNoticeForm);
                                            #endregion 
                                        }
                                        else if (givePoint == 0)
                                        {
                                            _logger.LogWarning($"{execDesc}警告，使用者:{cadetUser.Id}發放點數等於0，年資為{verifySeniorityYear}");
                                        }
                                        else
                                        {
                                            _logger.LogWarning($"{execDesc}錯誤，使用者:{cadetUser.Id}發放點數不應該小於0");
                                        }
                                    }
                                }
                            }

                            //處理退伍前1天、前7天與前30天通知
                            if (cadetUser.DischargeTime != null && cadetUser.AvailableMilitaryPoints != null && ((int)cadetUser.AvailableMilitaryPoints) > 0
                                    && (((DateTime)cadetUser.DischargeTime).AddDays(-30).Date == currentDate || ((DateTime)cadetUser.DischargeTime).AddDays(-7).Date == currentDate
                                        || ((DateTime)cadetUser.DischargeTime).AddDays(-1).Date == currentDate))
                            {
                                #region 暫時不發推播
                                MilitaryNoticeForm militaryNoticeForm = new MilitaryNoticeForm
                                {
                                    UserId = cadetUser.Id,
                                    Class = 4,
                                    points = (int)cadetUser.AvailableMilitaryPoints,
                                    IsEmail = true,
                                    IsPush = true,
                                    IsRightNow = true,
                                    IsSms = false,
                                    ScheduledDate = (DateTime)cadetUser.DischargeTime
                                };
                                //militaryNoticeList.Add(militaryNoticeForm);
                                #endregion
                            }
                        }
                    }
                    else
                    {
                        // 使用者尚未註記為退伍人員
                        if (cadetUser.IsDischargeDeductExecuted == false || cadetUser.IsDischargeDeductExecuted == null)
                        {
                            //_logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}，是否發點:{cadetUser.IsCommissioning}，註冊時間:{cadetUser.RegistrationTime}，註銷時間:{cadetUser.DeactivationTime}");
                            // 判斷使用者是否符合退伍資格
                            if (cadetUser.DischargeTime != null && (((DateTime)cadetUser.DischargeTime).AddDays(1)) <= currentDate)
                            {
                                // 判斷有沒有暫停 
                                // if入伍日!=任官日
                                bool isEnlistmentEqualCommissioning = false;
                                if (cadetUser.EnlistmentDate.HasValue && cadetUser.CommissioningDate.HasValue)
                                {
                                    isEnlistmentEqualCommissioning = cadetUser.EnlistmentDate.Value == cadetUser.CommissioningDate.Value;
                                }
                                if (!isEnlistmentEqualCommissioning)
                                {
                                    int originalPoints = cadetUser.AvailableMilitaryPoints ?? 0;
                                    int resultPoints = default;
                                    // 註冊且符合退伍
                                    // 如果專案暫停 先復官
                                    if (cadetUser.IsPaused)
                                    {
                                        // 計算今年度復官須返還點數 是不是第一天
                                        var returnPoints = ReinstatedGivePoints(cadetUser, currentDate.Year);
                                        if (returnPoints >= 0)
                                        {
                                            // resultPoints = 使用者點數 + 復官點數
                                            resultPoints = originalPoints + returnPoints;

                                            MilitaryPoints_AdjustmentRecord reinstated = new MilitaryPoints_AdjustmentRecord
                                            {
                                                CustomerNo = Convert.ToString(cadetUser.Id),
                                                PointsYear = DateTime.Now.Year,
                                                AdjustmentTime = DateTime.Now,
                                                AdjustmentSource = SimplConstants.MP_TYPE_REINSTATED_GIVE,
                                                AdjustmentPoints = returnPoints,
                                                OriginalPoints = originalPoints,
                                                ResultPoints = resultPoints,
                                                AdjustmentMemo = SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC,
                                                IsAdd = true,
                                                LatestUpdatedOn = DateTime.Now
                                            };
                                            reinstatedList.Add(reinstated);

                                            if (returnPoints != 0)
                                            {
                                                User adjUser = cadetUser;
                                                adjUser.AvailableMilitaryPoints = resultPoints;
                                                var (isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjUser, scheduledDate, scheduledDate.Year - 1911, returnPoints, "REINSTATED", null);
                                                _logger.LogInformation($"userid:{cadetUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                                                originalPoints = adjUser.AvailableMilitaryPoints ?? 0;
                                            }
                                        }
                                    }
                                    // 使用者點數 歸0
                                    // 退伍凍結
                                    MilitaryPoints_AdjustmentRecord retireFreeze = new MilitaryPoints_AdjustmentRecord
                                    {
                                        CustomerNo = Convert.ToString(cadetUser.Id),
                                        PointsYear = DateTime.Now.Year,
                                        AdjustmentTime = DateTime.Now,
                                        AdjustmentSource = SimplConstants.MP_TYPE_RETIRE_FREEZE,
                                        AdjustmentPoints = originalPoints,
                                        OriginalPoints = originalPoints,
                                        ResultPoints = 0,
                                        AdjustmentMemo = SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC,
                                        IsAdd = false,
                                        LatestUpdatedOn = DateTime.Now
                                    };
                                    retireFreeezeList.Add(retireFreeze);
                                }
                                else
                                {
                                    _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}未發點但符合退伍凍結條件，更新其資訊。");
                                }

                                cadetUser.AvailableMilitaryPoints = 0;
                                cadetUser.IsDischargeDeductExecuted = true;
                                cadetUser.MemberDataExpirationTime = DateTime.Now;
                                cadetUser.MemberType = 2;
                                cadetUser.IsCommissioning = false;
                                cadetUser.IsPaused = false;
                                cadetUser.LatestUpdatedOn = DateTime.Now;
                                updateUserList.Add(cadetUser);

                                UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == cadetUser.Id).FirstOrDefault();
                                if (subData != null)
                                {
                                    subData.MemberType = 2;
                                    updateUserSubDataList.Add(subData);
                                }
                            }
                            else
                            {
                                //判斷是否執行年末清零
                                if (isFirstDayOfAugust)
                                {
                                    // 因IsCommissioning = null 或 false，直接將點數歸零
                                    int originalPoints = cadetUser.AvailableMilitaryPoints ?? 0;
                                    int resultPoints = default;
                                    User adjustUser = cadetUser;

                                    bool isEnlistmentEqualCommissioning = false;
                                    if (cadetUser.EnlistmentDate.HasValue && cadetUser.CommissioningDate.HasValue)
                                    {
                                        isEnlistmentEqualCommissioning = cadetUser.EnlistmentDate.Value == cadetUser.CommissioningDate.Value;
                                    }

                                    if (!isEnlistmentEqualCommissioning)
                                    {
                                        // 入伍日!=任官日 & 專案暫停
                                        if (cadetUser.IsPaused)
                                        {
                                            // 計算今年度復官須返還點數
                                            var returnPoints = ReinstatedGivePoints(cadetUser, (currentDate.Year - 1));
                                            if (returnPoints >= 0)
                                            {
                                                // 還點
                                                adjustUser.AvailableMilitaryPoints = returnPoints;

                                                MilitaryPoints_AdjustmentRecord reinstated = new MilitaryPoints_AdjustmentRecord
                                                {
                                                    CustomerNo = Convert.ToString(cadetUser.Id),
                                                    PointsYear = (DateTime.Now.Year - 1),
                                                    AdjustmentTime = DateTime.Now,
                                                    AdjustmentSource = SimplConstants.MP_TYPE_REINSTATED_GIVE,
                                                    AdjustmentPoints = returnPoints,
                                                    OriginalPoints = originalPoints,
                                                    ResultPoints = originalPoints + returnPoints,
                                                    AdjustmentMemo = SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC,
                                                    IsAdd = true,
                                                    LatestUpdatedOn = DateTime.Now
                                                };
                                                reinstatedList.Add(reinstated);
                                                originalPoints = originalPoints + returnPoints;

                                                if (returnPoints != 0)
                                                {
                                                    // 年初第一天執行上一年度年末清令，上一年度專案點數異動
                                                    User adjUser = cadetUser;
                                                    var (isExecute, specialPoints, specialAdj) = ExecuteMilitaryPointsSpecialAdjustment(ref adjUser, scheduledDate.AddYears(-1), scheduledDate.AddYears(-1).Year - 1911, returnPoints, "REINSTATED", null);
                                                    _logger.LogInformation($"userid:{cadetUser.Id},是否執行專案異動:{(isExecute ? "是" : "否")}");
                                                    originalPoints = adjUser.AvailableMilitaryPoints ?? 0;
                                                }
                                            }
                                        }
                                    }
                                    //年末清零
                                    MilitaryPoints_AdjustmentRecord yearClean = new MilitaryPoints_AdjustmentRecord
                                    {
                                        CustomerNo = Convert.ToString(cadetUser.Id),
                                        PointsYear = (DateTime.Now.Year - 1),
                                        AdjustmentTime = DateTime.Now,
                                        AdjustmentSource = SimplConstants.MP_TYPE_YEAR_CLEAN,
                                        AdjustmentPoints = Convert.ToInt32(originalPoints),
                                        OriginalPoints = originalPoints,
                                        ResultPoints = resultPoints,
                                        AdjustmentMemo = SimplConstants.MP_TYPE_YEAR_CLEAN_DESC,
                                        IsAdd = false,
                                        LatestUpdatedOn = DateTime.Now
                                    };
                                    //_logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}新增年末清零紀錄。");
                                    yearCleanList.Add(yearClean);

                                    adjustUser.AvailableMilitaryPoints = 0;
                                    adjustUser.LatestUpdatedOn = DateTime.Now;
                                    updateUserList.Add(adjustUser);
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (cadetUser.IsDischargeDeductExecuted == false || cadetUser.IsDischargeDeductExecuted == null)
                    {
                        _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}，是否發點:{cadetUser.IsCommissioning}，註冊時間:{cadetUser.RegistrationTime}，註銷時間:{cadetUser.DeactivationTime}");
                        if (cadetUser.DischargeTime != null && (((DateTime)cadetUser.DischargeTime).AddDays(1)) <= currentDate)
                        {
                            _logger.LogInformation($"{execDesc}確認點，使用者:{cadetUser.Id}未發點但符合退伍凍結條件，更新其資訊。");
                            cadetUser.AvailableMilitaryPoints = 0;
                            cadetUser.IsDischargeDeductExecuted = true;
                            cadetUser.MemberDataExpirationTime = DateTime.Now;
                            cadetUser.MemberType = 2;
                            cadetUser.IsCommissioning = false;
                            cadetUser.LatestUpdatedOn = DateTime.Now;
                            updateUserList.Add(cadetUser);

                            UserSubData subData = _userSubDataRepository.Query().Where(item => item.UserId == cadetUser.Id).FirstOrDefault();
                            if (subData != null)
                            {
                                subData.MemberType = 2;
                                updateUserSubDataList.Add(subData);
                            }
                        }
                    }
                }
            }
            #endregion

            #region 先收起來

            if (updateUserList.Count() != 0)
            {
                await _userRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，更新個人點數紀錄共 {updateUserList.Count()}筆");

            if (updateUserSubDataList.Count != 0)
            {
                await _userSubDataRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，退伍更新個人資訊(UserSubData)共 {updateUserSubDataList.Count()}筆");

            if (retireFreeezeList.Count() != 0)
            {
                _MilitaryPointsAdjustmentRecordRepository.AddRange(retireFreeezeList);
                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_RETIRE_FREEZE_DESC}共 {retireFreeezeList.Count()}筆");

            if (reinstatedList.Count() != 0)
            {
                _MilitaryPointsAdjustmentRecordRepository.AddRange(reinstatedList);
                await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
            }
            _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_REINSTATED_GIVE_DESC}共 {retireFreeezeList.Count()}筆");

            if (isFirstDayOfAugust)
            {
                if (yearCleanList.Count() != 0)
                {
                    _MilitaryPointsAdjustmentRecordRepository.AddRange(yearCleanList);
                    await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                }
                _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_YEAR_CLEAN_DESC}共 {yearCleanList.Count()}筆");

                if (yearGiveList.Count() != 0)
                {
                    _MilitaryPointsAdjustmentRecordRepository.AddRange(yearGiveList);
                    await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                }
                _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_YEAR_GIVE_DESC}共 {yearGiveList.Count()}筆");
            }
            else
            {
                if (meetSeniorityList.Count() != 0)
                {
                    _MilitaryPointsAdjustmentRecordRepository.AddRange(meetSeniorityList);
                    await _MilitaryPointsAdjustmentRecordRepository.SaveChangesAsync();
                }
                _logger.LogInformation($"{execDesc}確認點，{SimplConstants.MP_TYPE_MEET_SENIORITY_DESC}共 {meetSeniorityList.Count()}筆");
            }

            //_logger.LogInformation($"{execDesc}確認點，預計發送通知共 {militaryNoticeList.Count()}筆");
            //MilitaryNotice(militaryNoticeList);
            //_logger.LogInformation($"{execDesc}確認點，寫入發送通知共 {militaryNoticeList.Count()}筆");

            result.ResponseCode = 200;
            string msg = $"{execDesc}完成，今日符合條件，已註冊且未註銷帳號共有{cadetList.Count()}人";
            msg += $"；今日符合退伍凍結點數共{retireFreeezeList.Count()}人";
            if (isFirstDayOfAugust)
            {
                msg += $"；本年度符合年末清零共{yearCleanList.Count()}人；本年度符合年初核配共{yearGiveList.Count()}人。";
            }
            else
            {
                msg += $"；今日符合滿年資補足點數共{meetSeniorityList.Count()}人。";
            }
            result.ResponseMsg = msg;
            return result;
            #endregion 先收起來
        }

        /// <summary>
        /// 計算年資、應發點數
        /// </summary>
        /// <param name="memberType"></param>
        /// <param name="verifySeniorityDate"></param>
        /// <param name="basic"></param>
        /// <param name="memberTypePointsDict"></param>
        /// <returns></returns>
        public (int,int) CaculateSeniorityYearAndPoints (int memberType, DateTime verifySeniorityDate, DateTime basic, Dictionary<string, Dictionary<int, int>> memberTypePointsDict)
        {
            int seniorityYear = 0;
            int givePoints = 0;
            if (memberType == 0 || verifySeniorityDate < DateTime.MinValue || basic < DateTime.MinValue) { return (seniorityYear, givePoints); }
            if(memberType == MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY)
            {
                for (int y = 3; y > 0; y--)
                {
                    var seniorityDate = Convert.ToDateTime(verifySeniorityDate).AddYears(y).Date;
                    if (basic.Date >= seniorityDate)
                    {
                        seniorityYear = y;
                        break;
                    }
                }
            }
            else if (memberType == MemberTypeConstants.TYPE_CADET)
            {
                var basicYear = basic.Year;
                var verifySeniorityYear = verifySeniorityDate.Year;
                var yearsDifference = basicYear - verifySeniorityYear;

                seniorityYear = Math.Min(4, Math.Max(0, yearsDifference));
            }
            givePoints = memberTypePointsDict.TryGetValue(memberType.ToString(), out var typeOne) && typeOne.TryGetValue(seniorityYear, out int points) ? points : 0;
            return (seniorityYear, givePoints);
        }

        private int SwitchRetireMemberTye (int userMemberType)
        {
            int updateMembertype = 0;
            switch (userMemberType)
            {
                case MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY:
                    updateMembertype = MemberTypeConstants.TYPE_VETERAN;
                    break;
                case MemberTypeConstants.TYPE_CADET:
                    updateMembertype = MemberTypeConstants.TYPE_CADET_WITHDRAWN;
                    break;
                case MemberTypeConstants.TYPE_INSTRUCTOR:
                    updateMembertype = MemberTypeConstants.TYPE_INSTRUCTOR_END;
                    break;
                default:
                    updateMembertype = userMemberType;
                    break;
            }
            return updateMembertype;
        }

    }
}
