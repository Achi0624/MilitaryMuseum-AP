using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Catalog.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;
using NPOI.OpenXmlFormats.Dml;
using System.Net;

namespace SimplCommerce.Module.Core.Services
{
    public class UserPointsSummaryService : IUserPointsSummaryService
    {
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _militaryPointsAdjustmentRecordRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<UserPointsSummary> _userPointsSummaryRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly SimplDbContext _dbcontext;

        public UserPointsSummaryService(ILoggerFactory loggerFactory
            , IRepository<User> userRepository
            , IRepository<MilitaryPoints_AdjustmentRecord> militaryPointsAdjustmentRecordRepository
            , IRepository<Order> orderRepository
            , IRepository<UserPointsSummary> userPointSummaryRepository
            , IRepository<SystemValue> systemValueRepository
            , SimplDbContext dbcontext)
        {
            _logger = loggerFactory.CreateLogger<UserPointsSummaryService>();
            _userRepository = userRepository;
            _militaryPointsAdjustmentRecordRepository = militaryPointsAdjustmentRecordRepository;
            _orderRepository = orderRepository;
            _userPointsSummaryRepository = userPointSummaryRepository;
            _systemValueRepository = systemValueRepository;
            _dbcontext = dbcontext;
        }

        public UserPointsSummary GetById(long id)
        {
            return _userPointsSummaryRepository.Query().FirstOrDefault(x => x.Id == id);
        }

        public UserPointsSummary GetByValid(long userId, DateTime now)
        {
            return _userPointsSummaryRepository.Query().FirstOrDefault(x => x.UserId == userId && now >= x.ValidFrom && now < x.ValidTo);
        }

        public async Task insert(long userId, int memberType, DateTime validFrom, DateTime validTo, int issuedPoints, int redeemedPoints, int modificationPoints, int specialPoints, int availablePoints, DateTime now)
        {
            UserPointsSummary userPointsSummary = new UserPointsSummary()
            {
                UserId = userId,
                MemberType = memberType,
                ValidFrom = validFrom,
                ValidTo = validTo,
                IssuedPoints = issuedPoints,
                RedeemedPoints = redeemedPoints,
                ModificationPoints = modificationPoints,
                SpecialPoints = specialPoints,
                AvailablePoints = availablePoints,
                CreatedById = userId,
                CreatedOn = now,
                LatestUpdatedById = userId,
                LatestUpdatedOn = now,
            };
            await Add(userPointsSummary);
        }

        private async Task Add(UserPointsSummary userPointsSummary)
        {
            _userPointsSummaryRepository.Add(userPointsSummary);
            await _userPointsSummaryRepository.SaveChangesAsync();
        }

        public async Task CreateAndUpdateUserPointSummary(int year)
        {
            string execDesc = $"建立點數摘要週報";
            _logger.LogInformation($"{execDesc}，年份: {year}");
            DateTime currentDate;
            bool isThisYear = year == DateTime.Now.Year;
            if (isThisYear)
            {
                currentDate = DateTime.Now.Date;
            }
            else
            {
                DateTime endOfYear = new DateTime(year, 12, 31);
                currentDate = endOfYear.Date;
            }
            _logger.LogInformation($"{execDesc}確認點，開始處理人員資料");
            List<long> specialAccountId = new List<long>() { 2000, 2001, 2002, 2003 };

            var systemValue2 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.IS_MILITARY_MEMBER_TYPE_LIST);
            List<int> militaryMemberTypeList = systemValue2 != null ? systemValue2.Value.Split(',').Select(int.Parse).ToList() : new List<int>();
            // 查會員資料
            var militaryList = await _userRepository.Query()
                .Where(x => x.MilitaryNumber != null
                    && (specialAccountId.Contains(x.Id) || x.Id > 25000)
                    && x.IsManualDeactivation != true
                    && x.MemberType.HasValue
                    && militaryMemberTypeList.Contains(x.MemberType.Value))
                .OrderBy(x => x.Id)
                .ToListAsync();
            // 查點數異動紀錄
            var mpRecordsDict = _militaryPointsAdjustmentRecordRepository.Query()
                .Where(mpr => mpr.PointsYear == currentDate.Year)
                .ToList()
                .GroupBy(mpr => mpr.CustomerNo)
                .ToDictionary(g => g.Key, g => g.ToList());
            // 查訂單
            var userOrderDict = _orderRepository.Query()
                .Where(x => x.CreatedOn.Year == year && x.TransactionType == (int)OrderTransactionType.Sale && x.IsUsedMilitaryPointsStatus == true)
                .ToList()
                .GroupBy(x => x.CustomerId)
                .ToDictionary(g => g.Key, g => g.ToList());
            
            List<UserPointsSummary> upsList = new List<UserPointsSummary>();
            
            // 點數計算類別
            List<string> giveType = new List<string>() { SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_REGISTER_GIVE };
            List<string> usedType = new List<string>() { SimplConstants.MP_TYPE_EC_ORDER, SimplConstants.MP_TYPE_POS_RETURN_MINUS, SimplConstants.MP_TYPE_POS_ORDER };
            List<string> modificationType = new List<string>() { SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_PAUSE_TO_ZERO, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE, SimplConstants.MP_TYPE_YEAR_CLEAN };

            if (year == 2024)
            {
                usedType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);
            }
            else
            {
                giveType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);
            }
            foreach (User u in militaryList)
            {
                int realGivePoint = 0, redeemedPoint = 0, modificationPoints = 0, specialPoint = 0;
                int remainPoint = isThisYear ? (u.AvailableMilitaryPoints ?? 0) : 0;
                int membertype = MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;

                if (u.RegistrationTime != null)
                {
                    if (mpRecordsDict.TryGetValue(u.Id.ToString(), out var mpRecords))
                    {
                        foreach (var mpr in mpRecords)
                        {
                            if (giveType.Contains(mpr.AdjustmentSource))
                            {
                                realGivePoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                            }
                            else if (usedType.Contains(mpr.AdjustmentSource))
                            {
                                redeemedPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                            }
                            else if (modificationType.Contains(mpr.AdjustmentSource))
                            {
                                modificationPoints += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                            }
                            else if (SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN.Equals(mpr.AdjustmentSource))
                            {
                                specialPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                            }
                        }
                        DateTime startTime = new DateTime(year, 1, 1);
                        DateTime endTime = new DateTime(year + 1, 1, 1);
                        DateTime validTo = new DateTime(year, 12, 31, 23, 59, 59);
                        if (u.MemberType == MemberTypeConstants.TYPE_VETERAN && u.DischargeTime < endTime)
                        {
                            var e = mpRecords.Where(x => x.AdjustmentSource == SimplConstants.MP_TYPE_RETIRE_FREEZE).OrderByDescending(x => x.AdjustmentTime).FirstOrDefault();
                            if (e != null)
                            {
                                validTo = e.AdjustmentTime;
                            }

                            if (u.IsInstructor)
                            {
                                membertype = MemberTypeConstants.TYPE_INSTRUCTOR;
                            }
                        }
                        else
                        {
                            membertype = u.MemberType ?? MemberTypeConstants.TYPE_ACTIVE_DUTY_MILITARY;
                        }

                        UserPointsSummary ups = new UserPointsSummary
                        {
                            UserId = u.Id,
                            MemberType = membertype,
                            ValidFrom = new DateTime(year, 1, 1),
                            ValidTo = validTo,
                            IssuedPoints = realGivePoint,
                            RedeemedPoints =  redeemedPoint,
                            ModificationPoints =  modificationPoints,
                            SpecialPoints = specialPoint,
                            AvailablePoints = remainPoint,
                            CreatedOn = DateTime.Now,
                            LatestUpdatedOn = DateTime.Now
                        };
                        upsList.Add(ups);
                    }
                }
            }

             _userPointsSummaryRepository.AddRange(upsList);
            await _userPointsSummaryRepository.SaveChangesAsync();

            // 更新訂單 & 異動紀錄
            foreach (var ups in upsList)
            {
                if (userOrderDict.TryGetValue(ups.UserId, out var userOrders))
                {
                    userOrders.ForEach(x => x.UserPointsSummaryId = ups.Id);
                }

                if (mpRecordsDict.TryGetValue(ups.UserId.ToString(), out var mpRecords))
                {
                    mpRecords.ForEach(x => x.UserPointsSummaryId = ups.Id);
                }
            }

            _dbcontext.SaveChanges();
            _logger.LogInformation($"{execDesc}結束");
            return;

        }

        public bool CheckVersion(UserPointsSummary userPointsSummary)
        {
            var result = _userPointsSummaryRepository.Query().FirstOrDefault(x => x.Id == userPointsSummary.Id);

            return result.LatestUpdatedOn == userPointsSummary.LatestUpdatedOn;
        }

        /// <summary>
        /// 更新點數摘要
        /// </summary>
        /// <param name="ups"></param>
        /// <param name="currentDate"></param>
        /// <param name="user"></param>
        /// <param name="editorId"></param>
        /// <returns></returns>
        public async Task<UserPointsSummary> UpdateUserPointSummary(UserPointsSummary ups, DateTime currentDate, User user, int availablePoints, long? editorId, DateTime validTo)
        {
            string execDesc = $"更新點數摘要";
            _logger.LogInformation($"{execDesc}開始");
            var systemValue2 = _systemValueRepository.Query().FirstOrDefault(x => x.Type == SimplConstants.IS_MILITARY_MEMBER_TYPE_LIST);
            List<int> militaryMemberTypeList = systemValue2 != null ? systemValue2.Value.Split(',').Select(int.Parse).ToList() : new List<int>();

            if (user != null)
            {
                if (!militaryMemberTypeList.Contains(user.MemberType.Value)) { return ups; }
                long userId = user.Id;
                _logger.LogInformation($"{execDesc}，查詢點數異動紀錄");
                // 查點數異動紀錄
                var mpRecordsList = await _militaryPointsAdjustmentRecordRepository.Query()
                    .Where(mpr => mpr.PointsYear == currentDate.Year && mpr.CustomerNo == userId.ToString())
                    .ToListAsync();
                int realGivePoint = 0, redeemedPoint = 0, modificationPoints = 0, specialPoint = 0;

                if (user.RegistrationTime != null)
                {
                    _logger.LogInformation($"{execDesc}，計算點數");
                    CaculateUserPoints(mpRecordsList, ref realGivePoint, ref redeemedPoint, ref modificationPoints, ref specialPoint);

                    if (ups == null)
                    {
                        ups = new UserPointsSummary
                        {
                            UserId = user.Id,
                            MemberType = user.MemberType.Value,
                            ValidFrom = currentDate,
                            ValidTo = validTo,
                            IssuedPoints = realGivePoint,
                            RedeemedPoints = redeemedPoint,
                            ModificationPoints = modificationPoints,
                            SpecialPoints = specialPoint,
                            AvailablePoints = availablePoints,
                            CreatedOn = DateTime.Now,
                            LatestUpdatedOn = DateTime.Now
                        };
                        _userPointsSummaryRepository.Add(ups);
                    }
                    else
                    {
                        ups.IssuedPoints = realGivePoint;
                        ups.RedeemedPoints = redeemedPoint;
                        ups.ModificationPoints = modificationPoints;
                        ups.SpecialPoints = specialPoint;
                        ups.AvailablePoints = availablePoints;
                        ups.LatestUpdatedOn = DateTime.Now;
                        ups.LatestUpdatedById = editorId;
                    }
                }
            }
            _logger.LogInformation($"{execDesc}結束");
            return ups;
        }

        private void CaculateUserPoints(List<MilitaryPoints_AdjustmentRecord> mpRecordsList, ref int realGivePoint, ref int redeemedPoint, ref int modificationPoints, ref int specialPoint)
        {
            // 點數計算類別
            List<string> giveType = new List<string>() { SimplConstants.MP_TYPE_YEAR_GIVE, SimplConstants.MP_TYPE_MEET_SENIORITY, SimplConstants.MP_TYPE_REGISTER_GIVE };
            List<string> usedType = new List<string>() { SimplConstants.MP_TYPE_EC_ORDER, SimplConstants.MP_TYPE_POS_RETURN_MINUS, SimplConstants.MP_TYPE_POS_ORDER };
            List<string> modificationType = new List<string>() { SimplConstants.MP_TYPE_RETIRE_FREEZE, SimplConstants.MP_TYPE_REINSTATED_GIVE, SimplConstants.MP_TYPE_PAUSE_TO_ZERO, SimplConstants.MP_TYPE_RETURN_RETIRE_FREEZE, SimplConstants.MP_TYPE_YEAR_CLEAN };

            if (DateTime.Now.Year == 2024)
            {
                usedType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);
            }
            else
            {
                giveType.Add(SimplConstants.MP_TYPE_SPECIAL_CASE);
            }
            if (mpRecordsList.Count > 0)
            {
                foreach (var mpr in mpRecordsList)
                {
                    if (giveType.Contains(mpr.AdjustmentSource))
                    {
                        realGivePoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                    }
                    else if (usedType.Contains(mpr.AdjustmentSource))
                    {
                        redeemedPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                    }
                    else if (modificationType.Contains(mpr.AdjustmentSource))
                    {
                        modificationPoints += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                    }
                    else if (SimplConstants.MP_TYPE_SPECIAL_CASE_NO_RETURN.Equals(mpr.AdjustmentSource))
                    {
                        specialPoint += mpr.AdjustmentPoints * (mpr.IsAdd ? 1 : -1);
                    }
                }
            }
        }
    }
}
