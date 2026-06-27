using System;
using System.Linq;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Measure.Areas.Measure.ViewModels;
using Microsoft.EntityFrameworkCore;
using SimplCommerce.Module.Orders.Models;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Measure.Areas.Measure.Controllers;
using System.Collections.Generic;
using Newtonsoft.Json;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Extensions;


namespace SimplCommerce.Module.Measure.Services
{
    public class MeasureService : IMeasureService
    {
        private const string ReservationSettingEntityTypeId = "ReservationSetting";

        private readonly IRepository<ReservationSetting> _reservationSettingRepository;
        private readonly IEntityService _entityService;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly ILogger _logger;
        private readonly IWorkContext _workContext;
        private readonly IApiLogService _apiLogService;


        public MeasureService(
            IRepository<ReservationSetting> reservationSettingRepository, 
            IEntityService entityService,
            IWorkContext workContext,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IRepository<Order> orderRepository,
            IApiLogService apiLogService,
            ILoggerFactory loggerFactory
            )
        {
            _logger = loggerFactory.CreateLogger<MeasureService>();
            _reservationSettingRepository = reservationSettingRepository;
            _entityService = entityService;
            _orderRepository = orderRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _workContext = workContext;
            _apiLogService = apiLogService;

        }

        public async Task Create(ReservationSetting rs)
        {
            using (var transaction = _reservationSettingRepository.BeginTransaction())
            {
                _reservationSettingRepository.Add(rs);
                await _reservationSettingRepository.SaveChangesAsync();

                transaction.Commit();
            }
        }

        public async Task Update(ReservationSetting rs)
        {
            await _reservationSettingRepository.SaveChangesAsync();
        }

        public async Task Delete(long id)
        {
            var rs = _reservationSettingRepository.Query().First(x => x.Id == id);
            await Delete(rs);
        }

        public async Task Delete(ReservationSetting rs)
        {
            _reservationSettingRepository.Remove(rs);   
            await _entityService.Remove(rs.Id, ReservationSettingEntityTypeId);
            _reservationSettingRepository.SaveChanges();
        }

        public async Task<MeasureCalForm> QueryReservationSetting (long id)
        {
            try 
            {
                var rsList = await _reservationSettingRepository.Query().Where(x => x.Id == id).ToListAsync();

                if (!rsList.Any())
                {
                    return null;
                }

                var pc = _physicalChannelRepository.Query().FirstOrDefault(x => x.Id == rsList[0].Id);
                var orderNoList = await _orderRepository.Query().Where(x => x.PC_RSId == id && x.OrderStatus != (int)OrderStatus.Canceled).Select(x => x.OrderNo).ToListAsync();

                return new MeasureCalForm
                {
                    RSList = rsList,
                    PC = pc,
                    OrderNoList = orderNoList
                };
            }
            catch(Exception ex)
            {
                _logger.LogError(ex,"查詢量身時段發生錯誤");
                return null;
            }
        }

        public async Task<Dictionary<string, object>> DeleteReservationSetting(long id)
        {
            try
            {
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;

                var rs = await _reservationSettingRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
                if (rs == null)
                {
                    var result = new Dictionary<string, object>
                {
                    { "success", false },
                    { "message", "無該時段資訊" }
                };
                    return result;
                }
                else
                {
                    if (rs.ReservationQty == 0)
                    {
                        var operationData = new Dictionary<string, object>
                    {
                        { "ID", rs.Id },
                        { "Date", rs.Date },
                        { "StartTime", rs.StartTime },
                        { "EndTime", rs.EndTime }
                    };

                        //系統操作紀錄
                        SystemOperationLog sol = new SystemOperationLog
                        {
                            SystemType = 2,
                            UserId = currentUser.Id,
                            OperationType = OperationType.DELETE,
                            FunctionId = FunctionConstants.MEASURE,
                            OperationTable = DataBaseConstants.PHYSICAL_CHANNEL_RESERVATION_SETTING,
                            OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            OperationDataCount = 1,
                            UserIp = userIp,
                            OperationTime = now
                        };

                        //儲存
                        _apiLogService.AddOperationLog(sol);

                        await Delete(rs);
                        var result = new Dictionary<string, object>
                        {
                            { "success", true },
                            { "message", "該時段已刪除" }
                        };
                        return result;
                    }
                    else
                    {
                        var result = new Dictionary<string, object>
                        {
                            { "success", false },
                            { "message", "該時段已有人預約，無法刪除" }
                        };
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢量身時段發生錯誤");
                return null;
            }
        }

        public async Task<Dictionary<string, object>> BatchDeleteReservationSetting(MeasureRsDeleteForm form)
        {
            try
            {
                var message = "";
                var success = false;
                int count = 0;

                var currentUser = await _workContext.GetCurrentUser();
                string userIp = _workContext.GetUserIp();

                var startDate = DateTime.ParseExact(form.StartDate, "yyyy/MM/dd", null);
                var endDate = DateTime.ParseExact(form.EndDate, "yyyy/MM/dd", null);
                endDate = endDate.AddDays(1);
                int[] weekDay = form.WeekDay.Split(',').Select(int.Parse).ToArray();
                List<ReservationSetting> deleteList = new List<ReservationSetting>();

                var operationData = new Dictionary<string, object>
                {
                    { "PC_ID", form.PC_Id },
                    { "StartDate", form.StartDate },
                    { "EndDate", form.EndDate }
                };

                while (startDate.CompareTo(endDate) == -1)
                {
                    int w = (int)startDate.DayOfWeek;

                    if (weekDay.Contains(w))
                    {
                        var rsList = _reservationSettingRepository.Query().Where(x => x.Date == startDate && x.PC_Id == form.PC_Id && x.ReservationQty == 0).ToList();
                        if (rsList.Count > 0)
                        {
                            deleteList.AddRange(rsList);
                        }
                        startDate = startDate.AddDays(1);
                    }
                    else
                    {
                        startDate = startDate.AddDays(1);
                    }
                }
                if (deleteList.Count > 0)
                {
                    count = deleteList.Count;
                    _reservationSettingRepository.RemoveRange(deleteList);
                    _reservationSettingRepository.SaveChanges();
                    success = true;
                    message = "刪除成功";

                    var pc = _physicalChannelRepository.Query().Where(x => x.Id == form.PC_Id).FirstOrDefault();
                    operationData.Add("PC_Name", pc.PC_Name);
                    SystemOperationLog sol = new SystemOperationLog
                    {
                        SystemType = 2,
                        UserId = currentUser.Id,
                        FunctionId = FunctionConstants.MEASURE,
                        UserIp = userIp,
                        OperationTime = DateTimeOffset.Now,
                        OperationType = OperationType.DELETE,
                        OperationTable = DataBaseConstants.PHYSICAL_CHANNEL_RESERVATION_SETTING,
                        OperationDataCount = count,
                        OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    };
                    //儲存
                    _apiLogService.AddOperationLog(sol);
                }
                else
                {
                    success = false;
                    message = "無法刪除量身時段";
                }
                var res = new Dictionary<string, object>
                {
                    { "success", success },
                    { "message", message }
                };
                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批次刪除量身時段發生錯誤");
                return null;
            }
        }

        public async Task<Dictionary<string, object>> Edit(long id, ReservationForm form)
        {
            try
            {
                var message = "";
                var success = false;
                var start = DateTime.ParseExact(form.Date, "yyyy/MM/dd", null);
                var res = new Dictionary<string, object>();

                //系統操作紀錄所需變數
                var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
                string userIp = _workContext.GetUserIp(); //取得使用者的IP
                DateTime now = DateTime.Now;
                var beforeData = new Dictionary<string, object>();
                var afterData = new Dictionary<string, object>();
                var operationData = new Dictionary<string, object>();
                operationData.Add("ID", id);
                bool isChange = false;

                if (DateTime.TryParseExact(form.Date + " " + form.StartTime, "yyyy/MM/dd HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime startTime) &&
                     DateTime.TryParseExact(form.Date + " " + form.EndTime, "yyyy/MM/dd HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime endTime))
                {
                    // 檢查有沒有同門市日期時間的時段
                    var check = _reservationSettingRepository.Query().Where(x => x.Id != id && x.PC_Id == form.PC_Id && x.Date == start && x.StartTime < endTime && x.EndTime > startTime).ToList();
                    if (check.Count > 0)
                    {
                        success = false;
                        message += "量身時段重複";
                    }
                    else
                    {
                        var rs = await _reservationSettingRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
                        if (rs == null)
                        {
                            success = false;
                            message = "查詢不到量身時段";
                            res.Add("success", success);
                            res.Add("message", message);
                            return res;

                        }
                        else
                        {
                            if (rs.StartTime.CompareTo(start) != 0)
                            {
                                beforeData.Add("StartTime", rs.StartTime);
                                afterData.Add("StartTime", start);
                                rs.StartTime = startTime;
                                isChange = true;
                            }
                            if (rs.EndTime.CompareTo(endTime) != 0)
                            {
                                beforeData.Add("EndTime", rs.EndTime);
                                afterData.Add("EndTime", endTime);
                                rs.EndTime = endTime;
                                isChange = true;
                            }
                            if (rs.PC_MMLId != (form.PC_MMLId != null ? form.PC_MMLId : null))
                            {
                                beforeData.Add("PC_MMLId", rs.StartTime);
                                afterData.Add("PC_MMLId", start);
                                rs.PC_MMLId = form.PC_MMLId != null ? form.PC_MMLId : null;
                                isChange = true;
                            }
                            if (rs.MaximumQty != form.MaximumQty)
                            {
                                if (form.MaximumQty < rs.ReservationQty)
                                {
                                    success = false;
                                    message += "預約人數上限不可小於已預約人數";
                                    isChange = false;
                                }
                                else
                                {
                                    beforeData.Add("MaximumQty", rs.MaximumQty);
                                    afterData.Add("MaximumQty", form.MaximumQty);
                                    rs.MaximumQty = form.MaximumQty;
                                    isChange = true;
                                }
                            }
                            if (isChange)
                            {
                                rs.ModifiedTime = DateTime.Now;
                                rs.ModifiedUser = currentUser;

                                await Update(rs);

                                //系統操作紀錄
                                SystemOperationLog sol = new SystemOperationLog
                                {
                                    SystemType = 2,
                                    UserId = currentUser.Id,
                                    OperationType = OperationType.MODIFY,
                                    FunctionId = FunctionConstants.MEASURE,
                                    OperationTable = DataBaseConstants.PHYSICAL_CHANNEL_RESERVATION_SETTING,
                                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    OperationDataCount = 1,
                                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                                    UserIp = userIp,
                                    OperationTime = now
                                };

                                //儲存
                                _apiLogService.AddOperationLog(sol);
                                success = true;
                                message += "量身時段編輯成功";
                            }
                        }
                    }
                }
                else
                {
                    success = false;
                    message += "量身時段格式錯誤";
                }
                res.Add("success", success);
                res.Add("message", message);

                return res;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批次刪除量身時段發生錯誤");
                return null;
            }
        }


    }
}
