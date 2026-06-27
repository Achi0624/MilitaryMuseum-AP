using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Measure.Areas.Measure.ViewModels;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Measure.Services;
using SimplCommerce.Module.Orders.Models;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Infrastructure;
using System.Globalization;

namespace SimplCommerce.Module.Measure.Areas.Measure.Controllers
{
    [Area("Measure")]
    //[Authorize(Roles = "admin")]
    [Route("api/measure")]
    //[ApiExplorerSettings(IgnoreApi = true)]
    public class MeasureApiController : Controller
    {
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<ReservationSetting> _reservationSettingRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IWorkContext _workContext;
        private readonly IMeasureService _measureService;
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly ILogger _logger;

        public MeasureApiController(IRepository<ReservationSetting> reservationSettingRepository, 
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IMeasureService measureService,
            IRepository<SystemValue> systemValueRepository, IWorkContext workContext,
            IApiLogService apiLogServiceRepository,
            IRepository<Order> orderRepository,
            ILoggerFactory loggerFactory
            )
        {
            _logger = loggerFactory.CreateLogger<MeasureApiController>();
            _reservationSettingRepository = reservationSettingRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _systemValueRepository = systemValueRepository;
            _measureService = measureService;
            _workContext = workContext;
            _apiLogServiceRepository = apiLogServiceRepository;
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pc = _physicalChannelRepository.Query().Where(x => x.ServiceItem2).ToList();
            List<MeasurePcForm> mpfList = new List<MeasurePcForm>();
            if (pc.Count > 0)
            {
                for (int a = 0; a < pc.Count; a++)
                {
                    var pcrs = _reservationSettingRepository.Query().Where(x => x.PC_Id == pc[a].Id).OrderByDescending(x => x.ModifiedTime).FirstOrDefault();
                    if (pcrs != null)
                    {
                        var mpf = new MeasurePcForm
                        {
                            PcId = pc[a].Id,
                            PcName = pc[a].PC_Name,
                            PcArea = pc[a].Area,
                            PcType = pc[a].PC_Type,
                            ContactPerson = pc[a].ContactPerson,
                            // ModyfiedBy = pcrs.ModifiedUser.FullName,  有問題先註解
                            ModyfiedTime = pcrs.ModifiedTime.ToString()
                        };
                        mpfList.Add(mpf);
                    }
                    else
                    {
                        var mpf = new MeasurePcForm
                        {
                            PcId = pc[a].Id,
                            PcName = pc[a].PC_Name,
                            PcArea = pc[a].Area,
                            PcType = pc[a].PC_Type,
                            ContactPerson = pc[a].ContactPerson
                        };
                        mpfList.Add(mpf);
                    }
                }
            }
            var pcTypes = await _systemValueRepository.Query().Where(value => value.Type == "physicalChannel").ToListAsync();
            var areas = await _systemValueRepository.Query().Where(value => value.Type == "area").ToListAsync();
            var vm = new MeasureForm
            {
                DataList = mpfList,
                PcTypes = pcTypes,
                Areas = areas
            };
            return Json(vm);
        }


        [HttpPost("query")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Query([FromBody] MeasurePcQueryForm form)
        {
            string execDesc = "量身時段查詢";
            try
            {
                var query = _physicalChannelRepository.Query().Where(x => x.ServiceItem2);

                if (!string.IsNullOrEmpty(form.PcType))
                {
                    query = query.Where(x => x.PC_Type == form.PcType);
                }
                if (!string.IsNullOrEmpty(form.PcName))
                {
                    query = query.Where(x => x.PC_Name.Contains(form.PcName));
                }
                if (!string.IsNullOrEmpty(form.Area))
                {
                    query = query.Where(x => x.Area == form.Area);
                }
                var pc = query.ToList();
                List<MeasurePcForm> mpfList = new List<MeasurePcForm>();
                if (pc.Count > 0)
                {
                    for (int a = 0; a < pc.Count; a++)
                    {
                        var pcrs = await _reservationSettingRepository.Query().Where(x => x.PC_Id == pc[a].Id).OrderByDescending(x => x.ModifiedTime).FirstOrDefaultAsync();
                        if (pcrs != null)
                        {
                            var mpf = new MeasurePcForm
                            {
                                PcId = pc[a].Id,
                                PcName = pc[a].PC_Name,
                                PcArea = pc[a].Area,
                                PcType = pc[a].PC_Type,
                                ContactPerson = pc[a].ContactPerson,
                                ModyfiedBy = pcrs.ModifiedUser.FullName,
                                ModyfiedTime = pcrs.ModifiedTime.ToString()
                            };
                            mpfList.Add(mpf);
                        }
                        else
                        {
                            var mpf = new MeasurePcForm
                            {
                                PcName = pc[a].PC_Name,
                                PcArea = pc[a].Area,
                                PcType = pc[a].PC_Type,
                                ContactPerson = pc[a].ContactPerson
                            };
                            mpfList.Add(mpf);
                        }
                    }
                }
                var vm = new MeasureForm
                {
                    DataList = mpfList,
                };

                return Json(vm);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        [HttpGet("cal/{id}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> Get(long id)
        {
            string execDesc = "查詢門市量身時段";
            try
            {
                var pc = _physicalChannelRepository.Query().FirstOrDefault(x => x.Id == id);
                var pcTypes = await _systemValueRepository.Query().Where(value => value.Type == "physicalChannel").ToListAsync();
                if (pc == null)
                {
                    return NotFound();
                }
                else
                {
                    var rsList = _reservationSettingRepository.Query()
                        .Include(x => x.PC)
                        .Include(x => x.PCMML)
                        .Where(x => x.PC_Id == id)
                        .OrderBy(x => x.Date)
                        .ThenBy(x => x.StartTime)
                        .ToList();
                    var vm = new MeasureCalForm
                    {
                        RSList = rsList,
                        PC = pc,
                        PcTypes = pcTypes
                    };
                    return Json(vm);
                }
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 查一個量身時段
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("cal/detail/{id}")]
        public async Task<IActionResult> QueryRs(long id)
        {
            string execDesc = "查詢量身時段";
            try
            {
                var result = await _measureService.QueryReservationSetting(id);
                if (result == null)
                {
                    return NotFound();
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 刪除量身時段
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            string execDesc = "刪除量身時段";
            try
            {
                var result = await _measureService.DeleteReservationSetting(id);

                if (result == null)
                {
                    return NotFound();
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 批次新增量身時段
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MeasureRsForm form)
        {
            var message = "新增成功";
            var success = true;
            int count = 0;
            var currentUser = await _workContext.GetCurrentUser();
            string userIp =  _workContext.GetUserIp();
            var startDate = DateTime.ParseExact(form.StartDate, "yyyy/MM/dd", null);
            var endDate = DateTime.ParseExact(form.EndDate, "yyyy/MM/dd", null);
            endDate = endDate.AddDays(1);
            int[] weekDay = form.WeekDay.Split(',').Select(int.Parse).ToArray();
            var operationData = new Dictionary<string, object>
            {
                { "PC_ID", form.PC_Id },
                { "ReservationSettingList", form.TimeLocations },
                { "StartDate", form.StartDate },
                { "EndDate", form.EndDate }
            };

            while (startDate.CompareTo(endDate)== -1)
            {
                int w = (int)startDate.DayOfWeek;

                if (weekDay.Contains(w))
                {
                    foreach (var tl in form.TimeLocations)
                    {
                        if (DateTime.TryParseExact(startDate.ToString("yyyy/MM/dd") + " " + tl.StartTime, "yyyy/MM/dd HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime startTime) &&
                            DateTime.TryParseExact(startDate.ToString("yyyy/MM/dd") + " " + tl.EndTime, "yyyy/MM/dd HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime endTime))
                        {
                            var check = _reservationSettingRepository.Query().Where(x => x.Date == startDate && x.StartTime < endTime && x.EndTime > startTime && x.PC_Id == form.PC_Id).ToList();
                            if (check.Count() == 0)
                            {
                                var rs = new ReservationSetting
                                {
                                    PC_Id = form.PC_Id,
                                    Date = startDate,
                                    StartTime = startTime,
                                    EndTime = endTime,
                                    PC_MMLId = tl.Location != null ? tl.Location : null,
                                    MaximumQty = tl.MaximumQty,
                                    ModifiedTime = DateTime.Now,
                                    ModifiedUser = currentUser
                                };
                                await _measureService.Create(rs);
                                count++;
                            }
                        }
                        else
                        {
                            success = false;
                            message += "量身時段格式錯誤";
                        }
                    }
                    startDate = startDate.AddDays(1);
                }
                else
                {
                    startDate = startDate.AddDays(1);
                }
            }
            var pc = _physicalChannelRepository.Query().Where(x => x.Id ==  form.PC_Id).FirstOrDefault();
            operationData.Add("PC_Name", pc.PC_Name);
            SystemOperationLog sol = new SystemOperationLog {
                SystemType = 2,
                UserId = currentUser.Id,
                FunctionId = FunctionConstants.MEASURE,
                UserIp = userIp,
                OperationTime = DateTimeOffset.Now,
                OperationType = OperationType.ADD,
                OperationTable = DataBaseConstants.PHYSICAL_CHANNEL_RESERVATION_SETTING,
                OperationDataCount = count,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
            };
            //儲存
            _apiLogServiceRepository.AddOperationLog(sol);
            var res = new Dictionary<string, object>
            {
                { "count", count },
                { "success", success },
                { "message", message }
            };
            return Json(res);
        }
        /// <summary>
        /// 編輯量身時段
        /// </summary>
        /// <param name="id"></param>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, [FromBody] ReservationForm form)
        {
            string execDesc = "編輯量身時段";
            try
            {
                var result = await _measureService.Edit(id, form);

                if (result == null)
                {
                    return NotFound();
                }
                
                return Json(result);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"{execDesc}發生錯誤");
                return BadRequest();

            }

        }

        /// <summary>
        /// 批次刪除量身時段
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("batchDelete")]
        public async Task<IActionResult> BatchDelete([FromBody] MeasureRsDeleteForm form)
        {
            string execDesc = "批次刪除量身時段";
            try
            {
                DateTime startDate, endDate;
                bool isStartValid = DateTime.TryParseExact(form.StartDate, "yyyy/MM/dd",
                                                           null,
                                                           DateTimeStyles.None, out startDate);
                bool isEndValid = DateTime.TryParseExact(form.EndDate, "yyyy/MM/dd",
                                                         null,
                                                         DateTimeStyles.None, out endDate);

                if (!isStartValid || !isEndValid)
                {
                    return Json(new Dictionary<string, object> { { "success", false }, { "message", "日期格式錯誤，請使用【yyyy/MM/dd】格式" } });
                }
                if (string.IsNullOrEmpty(form.WeekDay))
                {
                    return Json(new Dictionary<string, object> { { "success", false }, { "message", "請至少選擇一個星期幾" } });
                }
                var result = await _measureService.BatchDeleteReservationSetting(form);

                if (result == null)
                {
                    return NotFound();
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,$"{execDesc}發生錯誤");
                return BadRequest();
            }
        }

    }
}
