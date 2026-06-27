using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using FirebaseAdmin.Auth;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Orders.Services
{
    public class DailyTradeSummaryScheduleService
    {
        private readonly ILogger _logger;
        private readonly IRepository<MilitaryPoints_AdjustmentRecord> _militaryPointsAdjustmentRecordRepository;
        private readonly IRepository<UserMilitaryPointsDailyClose> _userMilitaryPointsDailyCloseRepository;

        public DailyTradeSummaryScheduleService(ILoggerFactory loggerFactory,
            IRepository<MilitaryPoints_AdjustmentRecord> militaryPointsAdjustmentRecordRepository,
            IRepository<UserMilitaryPointsDailyClose> userMilitaryPointsDailyCloseRepository)
        {
            _logger = loggerFactory.CreateLogger<DailyTradeSummaryScheduleService>();
            _militaryPointsAdjustmentRecordRepository = militaryPointsAdjustmentRecordRepository;
            _userMilitaryPointsDailyCloseRepository = userMilitaryPointsDailyCloseRepository;
        }

        // 每個會員的點數日結紀錄到 Core_UserMilitaryPointsDailyClose table
        public async Task<bool> UserPointDailyClose(DateTime? startDate, DateTime? endDate)
        {
            var methodName = $"[{nameof(UserPointDailyClose)}]";

            try
            {
                _logger.LogInformation($"{methodName} 開始執行");

                var todayDate = DateTime.Now.Date;
                var defaultYesterdayDate = todayDate.AddDays(-1);
                // 當沒有給時間(null)就是拿當下往前一天為預設日期，有給範圍就拿該區間
                startDate = startDate.GetValueOrDefault(defaultYesterdayDate);
                endDate = endDate.GetValueOrDefault(defaultYesterdayDate);

                // 防呆，startDate 與 endDate 不該大於等於 今天
                if (startDate.Value >= todayDate)
                {
                    _logger.LogInformation($"{methodName}, artDate:{startDate.Value} 大於或等於今天 {todayDate}，請檢查參數是否正確！");

                    return false;
                }
                else if (endDate.Value >= todayDate)
                {
                    _logger.LogInformation($"{methodName}, endDate:{endDate.Value} 大於或等於今天 {todayDate}，請檢查參數是否正確！");

                    return false;
                }

                // 得到該區間日期
                _logger.LogInformation($"{methodName} 日期執行區間為 {startDate} ~ {endDate}");

                var dateRangeList = GetDatesInRange(startDate.Value, endDate.Value);

                foreach (var date in dateRangeList)
                {
                    var theDayStartDate = date;
                    var theDayEndDate = date.AddDays(1);
                    var theDayStartDateOfYesterday = date.AddDays(-1);

                    // 從每日使用者點數表，找出昨日資料
                    var yesterdayPointsDailyCloseResult = _userMilitaryPointsDailyCloseRepository.Query()
                                .Where(x => (x.DailyCloseDate == theDayStartDateOfYesterday))
                                .AsEnumerable();
                    // 找出會員昨日剩下多少點數
                    var yesterdayUserPointBalanceDetail = yesterdayPointsDailyCloseResult.Select(x =>
                        new UserPointDetail
                        {
                            UserId = x.UserId,
                            Balance = x.DailyCloseMilitaryPoints,
                            PointsChangesTotal = 0
                        }
                    );

                    // 從點數異動表，找出該時間區間結果
                    var pointsAdjustmentRecordQueryResult = _militaryPointsAdjustmentRecordRepository.Query()
                                        .Where(x => (x.AdjustmentTime >= theDayStartDate && x.AdjustmentTime < theDayEndDate))
                                        .AsEnumerable();

                    // 將每個會員，做異動點數的加總
                    var data = pointsAdjustmentRecordQueryResult.GroupBy(x => x.CustomerNo)
                                    .Select(x =>
                                    {
                                        var increasePoints = x.Where(y => y.IsAdd).Sum(z => z.AdjustmentPoints);
                                        var decreasePoints = x.Where(y => !y.IsAdd).Sum(z => z.AdjustmentPoints);
                                        var totalPoint = (increasePoints - decreasePoints);
                                        var pkIdMin = x.Min(x => x.Id);
                                        var pkIdMax = x.Max(x => x.Id);

                                        return new UserPointDetail
                                        {
                                            UserId = Convert.ToInt32(x.Key),
                                            Balance = 0,
                                            PointsChangesTotal = totalPoint,
                                            PkIdMin = pkIdMin,
                                            PkIdMax = pkIdMax
                                        };
                                    });

                    var updateDateTime = DateTime.Now;
                    var mergedList = yesterdayUserPointBalanceDetail.Concat(data)
                           .GroupBy(u => u.UserId)
                           .Select(g => new UserMilitaryPointsDailyClose
                           {
                               UserId = Convert.ToInt64(g.Key),
                               DailyCloseDate = theDayStartDate,
                               DailyCloseMilitaryPoints = (g.Sum(u => u.Balance) - g.Sum(u => u.PointsChangesTotal)),
                               AdjustmentRecordStartId = g.Where(f => f.PkIdMin != 0).Select(g => g.PkIdMin).FirstOrDefault(0),
                               AdjustmentRecordEndId = g.Where(f => f.PkIdMax != 0).Select(g => g.PkIdMax).FirstOrDefault(0),
                               LatestUpdatedOn = updateDateTime
                           })
                           .ToList();

                    // 如果有重算需求，會需要刪除在 table 裡已存在的資料
                    var preRemoveList = _userMilitaryPointsDailyCloseRepository.Query()
                        .Where(x => x.DailyCloseDate >= theDayStartDate && x.DailyCloseDate <= theDayEndDate)
                        .AsEnumerable();
                    _userMilitaryPointsDailyCloseRepository.RemoveRange(preRemoveList);
                    await _userMilitaryPointsDailyCloseRepository.SaveChangesAsync();
                    _logger.LogInformation($"{methodName}, 刪除已存在 table 裡的資訊");

                    // Insert 資料
                    _userMilitaryPointsDailyCloseRepository.AddRange(mergedList);
                    await _userMilitaryPointsDailyCloseRepository.SaveChangesAsync();
                    _logger.LogInformation($"{methodName}, 寫入資訊至 table");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{methodName} 發生錯誤");

                throw;
            }

            return true;
        }

        // 點數檢查
        public async Task<bool> PointCheck(DateTime? theDate)
        {
            var methodName = $"[{nameof(PointCheck)}]";

            try
            {
                // 昨日點數餘額
                var (isYesterdayPointBalanceSuccess, yesterdayTotalPoint) = await GetYesterdayPointBalance(theDate);
                // 前天點數餘額
                var (isBeforeYesterdayPointBalanceSuccess, beforeYesterdayTotalPoint) = await GetTheDayBeforeYesterdayPointBalance(theDate);
                // 昨日所有點數異動紀錄
                var (isYesterdayPointChangesRecordSuccess, yesterdayPointChangesRecord) = await GetYesterdayPointChangesRecord(theDate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{methodName} 發生錯誤");

                throw;
            }

            return true;
        }

        /// <summary>
        /// 昨日的總點數餘額
        /// </summary>
        /// <param name="specifiedDate">指定的日期</param>
        /// <returns></returns>
        private async Task<(bool isSuccess, long yesterdayTotalPoint)> GetYesterdayPointBalance(DateTime? specifiedDate)
        {
            var methodName = $"[{nameof(GetYesterdayPointBalance)}]";

            try
            {
                _logger.LogInformation($"{methodName} 開始執行");

                var todayDate = DateTime.Now.Date;
                // 當沒有給時間(null)就是拿當下往前一天為預設日期，有給範圍就拿該區間
                specifiedDate = specifiedDate.GetValueOrDefault(todayDate).AddDays(-1);

                var yesterdayTotalPoint = _userMilitaryPointsDailyCloseRepository.Query()
                    .Where(x => x.DailyCloseDate == specifiedDate)
                    .Sum(s => s.DailyCloseMilitaryPoints);

                return (isSuccess: true, yesterdayTotalPoint: yesterdayTotalPoint);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{methodName} 發生錯誤");

                throw;
            }
        }

        /// <summary>
        /// 前天的總點數餘額
        /// </summary>
        /// <param name="specifiedDate">指定的日期</param>
        /// <returns></returns>
        private async Task<(bool isSuccess, long beforeYesterdayTotalPoint)> GetTheDayBeforeYesterdayPointBalance(DateTime? specifiedDate)
        {
            var methodName = $"[{nameof(GetTheDayBeforeYesterdayPointBalance)}]";

            try
            {
                _logger.LogInformation($"{methodName} 開始執行");

                var todayDate = DateTime.Now.Date;
                // 當沒有給時間(null)就是拿當下往前兩天為預設日期，有給範圍就拿該區間
                specifiedDate = specifiedDate.GetValueOrDefault(todayDate).AddDays(-2);

                var beforeYesterdayTotalPoint = _userMilitaryPointsDailyCloseRepository.Query()
                    .Where(x => x.DailyCloseDate == specifiedDate)
                    .Sum(s => s.DailyCloseMilitaryPoints);

                return (isSuccess: true, beforeYesterdayTotalPoint: beforeYesterdayTotalPoint);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{methodName} 發生錯誤");

                throw;
            }
        }

        /// <summary>
        /// 昨日點數異動紀錄
        /// </summary>
        /// <param name="specifiedDate"></param>
        /// <returns></returns>
        private async Task<(bool isSuccess, IEnumerable<MilitaryPoints_AdjustmentRecord> yesterdayPointChangesRecord)> GetYesterdayPointChangesRecord(DateTime? specifiedDate)
        {
            var methodName = $"[{nameof(GetYesterdayPointChangesRecord)}]";

            try
            {
                _logger.LogInformation($"{methodName} 開始執行");

                var todayDate = DateTime.Now.Date;
                // 當沒有給時間(null)就是拿當下往前一天為預設日期，有給範圍就拿該區間
                var startDate = specifiedDate.GetValueOrDefault(todayDate).AddDays(-1);
                var endDate = startDate.AddDays(1);

                var yesterdayPointChangesRecord = _militaryPointsAdjustmentRecordRepository.Query()
                        .Where(x => x.AdjustmentTime >= startDate && x.AdjustmentTime < endDate)
                        .AsEnumerable();

                return (isSuccess: true, yesterdayPointChangesRecord: yesterdayPointChangesRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{methodName} 發生錯誤");

                throw;
            }
        }

        // 昨日現金交易總額
        public async Task<bool> YesterdayCashTradeTotalAmount()
        {
            return true;
        }

        // 歷史交易統計
        public async Task<bool> HistoryTradeStatistic()
        {
            return true;
        }

        public static List<DateTime> GetDatesInRange(DateTime startDate, DateTime endDate)
        {
            var datesInRange = new List<DateTime>();

            // 檢查開始日期和結束日期之間的每一天並添加到列表中
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                datesInRange.Add(date);
            }

            return datesInRange;
        }

        public class UserPointDetail
        {
            /// <summary>
            /// 使用者 ID
            /// </summary>
            public long UserId { get; set; }

            /// <summary>
            /// 點數餘額
            /// </summary>
            public int Balance { get; set; }

            /// <summary>
            /// 點數異動加總
            /// </summary>
            public int PointsChangesTotal { get; set; }

            /// <summary>
            /// 異動表的 PK ID 起始
            /// </summary>
            public long PkIdMin { get; set; }

            /// <summary>
            /// 異動表的 PK ID 結束
            /// </summary>
            public long PkIdMax { get; set; }
        }
    }
}
