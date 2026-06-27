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
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Measure.Areas.Measure.ViewModels;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Measure.Services;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.PhysicalChannel.Models;
using static SimplCommerce.Module.Measure.Areas.Measure.ViewModels.ApiPcForm;

namespace SimplCommerce.Module.Measure.Areas.Measure.Controllers
{
    [Area("Measure")]
    [Route("api/public/measure")]
    public class MeasureApiPublicController : Controller
    {
        private readonly IRepository<ReservationSetting> _reservationSettingRepository;
        private readonly IRepository<PhysicalChannel.Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<PhysicalChannelMultipleMeasureLocation> _physicalChannelMultipleMeasureLocationRepository;
        private readonly IRepository<PhysicalChannelStoreOpeningSetting> _physicalChannelStoreOpeningSettingRepository;
        private readonly IRepository<PhysicalChannelMeasureData> _physicalChannelMeasureDataRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly ILogger _logger;
        private readonly IRepository<CityArea> _cityAreaRepository;

        public MeasureApiPublicController(IRepository<ReservationSetting> reservationSettingRepository,
            IRepository<PhysicalChannel.Models.PhysicalChannel> physicalChannelRepository,
            IRepository<PhysicalChannelMultipleMeasureLocation> physicalChannelMultipleMeasureLocationRepository,
            IRepository<PhysicalChannelMeasureData> physicalChannelMeasureDataRepository,
            IRepository<PhysicalChannelStoreOpeningSetting> physicalChannelStoreOpeningSettingRepository,
            IRepository<SystemValue> systemValueRepository,
            ILoggerFactory loggerFactory,
            IRepository<CityArea> cityAreaRepository)
        {
            _reservationSettingRepository = reservationSettingRepository;
            _physicalChannelRepository = physicalChannelRepository;
            _physicalChannelMultipleMeasureLocationRepository =physicalChannelMultipleMeasureLocationRepository;
            _physicalChannelStoreOpeningSettingRepository = physicalChannelStoreOpeningSettingRepository;
            _physicalChannelMeasureDataRepository = physicalChannelMeasureDataRepository;
            _systemValueRepository = systemValueRepository;
            _logger = loggerFactory.CreateLogger<MeasureApiPublicController>();
            _cityAreaRepository = cityAreaRepository;
        }

        /// <summary>
        /// 實體通路列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("physicalChannel")]
        public async Task<IActionResult> GetPcList()
        {
            try
            {
                // PC類型
                var pcTypes = await _systemValueRepository.Query().Where(value => value.Type == "physicalChannel").ToListAsync();
              
                // 服務項目
                var serviceItem = await _systemValueRepository.Query().Where(value => value.Type == "serviceItem").ToListAsync();
              
                // PC、營業時間、巡迴車服務地點、量身聯絡資訊
                var pc = await _physicalChannelRepository.Query().Where(x => x.Status).ToListAsync();

                List<PCDetail> PCDetailList = new List<PCDetail>();
                foreach (var p in pc)
                {
                    var pcMData = _physicalChannelMeasureDataRepository.Query().Where(x => x.PC_Id == p.Id).ToList();
                    var pcMML = _physicalChannelMultipleMeasureLocationRepository.Query().Where(x => x.PC_Id == p.Id).ToList();
                    var pcSOS = _physicalChannelStoreOpeningSettingRepository.Query().Where(x => x.PC_Id == p.Id).ToList();
                    var pcDetail = new PCDetail
                    {
                        id = p.Id,
                        pC_Name = p.PC_Name,
                        pC_Type = p.PC_Type,
                        StoreNo = p.StoreNo,
                        areaId =  p.AreaId == 0 ? null : p.AreaId ,
                        cityId = p.CityId == 0 ? null : p.CityId,
                        address = p.Address,
                        phone = p.Phone,
                        contactPerson = p.ContactPerson,
                        contactCellPhone = p.ContactCellPhone,
                        contactEmail = p.ContactEmail,
                        status = p.Status,
                        serviceItem1 = p.ServiceItem1,
                        serviceItem2 = p.ServiceItem2,
                        serviceItem3 = p.ServiceItem3,
                        serviceItem4 = p.ServiceItem4,
                        serviceItem5 = p.ServiceItem5,
                        serviceItem6 = p.ServiceItem6,
                        serviceItem7 = p.ServiceItem7,
                        serviceItem8 = p.ServiceItem8,
                        serviceItem9 = p.ServiceItem9,
                        serviceItem10 = p.ServiceItem10,
                        serviceItem11 = p.ServiceItem11,
                        serviceItem12 = p.ServiceItem12,
                        serviceItem13 = p.ServiceItem13,
                        serviceItem14 = p.ServiceItem14,
                        serviceItem15 = p.ServiceItem15,
                        serviceItem16 = p.ServiceItem16,
                        PCMData = pcMData,
                        PCMML = pcMML,
                        PCSOS = pcSOS,
                        Link = p.Link,
                        displayMemo = p.DisplayMemo,
                    };
                    if (p.AreaId != 0)
                    {
                        var areaValue = _cityAreaRepository.Query().Where(x => x.Id == p.AreaId && x.Type == "V" && x.Status == "enabled").FirstOrDefault();
                        if (areaValue != null)
                        {
                            pcDetail.area = areaValue.Value;
                        }
                    }
                    if (p.CityId != 0)
                    {
                        var cityValue = _cityAreaRepository.Query().Where(x => x.Id == p.CityId && x.Type == "C" && x.Status == "enabled").FirstOrDefault();
                        if (cityValue != null)
                        {
                            pcDetail.city = cityValue.Value;
                        }
                    }
                   
                    string opentime = "";
                    string week = "";
                    foreach (var op in pcSOS)
                    {
                        if (!string.IsNullOrEmpty(op.OpeningTime) && !string.IsNullOrEmpty(op.ClosingTime))
                        {
                            switch (op.OpenWeek)
                            {
                                case "1":
                                    week = "週一";
                                    break;
                                case "2":
                                    week = "週二";
                                    break;
                                case "3":
                                    week = "週三";
                                    break;
                                case "4":
                                    week = "週四";
                                    break;
                                case "5":
                                    week = "週五";
                                    break;
                                case "6":
                                    week = "週六";
                                    break;
                                case "7":
                                    week = "週日";
                                    break;
                            }
                            opentime += week + " " + op.OpeningTime + "~" + op.ClosingTime + "<br>";
                        }
                    }
                    if (!string.IsNullOrEmpty(opentime))
                    {
                        opentime = opentime.TrimEnd("<br>".ToCharArray());
                    }
                    pcDetail.openingTime = opentime;
                    PCDetailList.Add(pcDetail);
                    
                }

                var vm = new ApiPcForm
                {
                    PcTypes = pcTypes,
                    //Areas = areas,
                    ServiceItem = serviceItem,
                    PC = PCDetailList
                };
                return Json(vm);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "實體通路列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 各縣市實體通路列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("cityPhysicalChannel")]
        public async Task<IActionResult> GetCityPcList()
        {
            bool success = false;
            string message = "";
            var res = new Dictionary<string, object>();
            try
            {
                // PC類型
                //var pcTypes = await _systemValueRepository.Query().Where(value => value.Type == "physicalChannel").ToListAsync();

                // 服務項目
                //var serviceItem = await _systemValueRepository.Query().Where(value => value.Type == "serviceItem").ToListAsync();

                List<CityPhysicalChannelForm> cityPCList = new List<CityPhysicalChannelForm>();
                
                List<CityArea> cityList = _cityAreaRepository.Query().Where(x => x.Type.Equals("C")).ToList();
                foreach (CityArea cityArea in cityList)
                {
                    // PC、營業時間、巡迴車服務地點、量身聯絡資訊
                    var pc = await _physicalChannelRepository.Query().Where(x => x.Status && x.CityId == cityArea.Id).ToListAsync();

                    List<PCDetail> PCDetailList = new List<PCDetail>();
                    foreach (var p in pc)
                    {
                        var pcMData = _physicalChannelMeasureDataRepository.Query().Where(x => x.PC_Id == p.Id).ToList();
                        var pcMML = _physicalChannelMultipleMeasureLocationRepository.Query().Where(x => x.PC_Id == p.Id).ToList();
                        var pcSOS = _physicalChannelStoreOpeningSettingRepository.Query().Where(x => x.PC_Id == p.Id).ToList();
                        var pcDetail = new PCDetail
                        {
                            id = p.Id,
                            pC_Name = p.PC_Name,
                            pC_Type = p.PC_Type,
                            StoreNo = p.StoreNo,
                            areaId = p.AreaId == 0 ? null : p.AreaId,
                            cityId = p.CityId == 0 ? null : p.CityId,
                            address = p.Address,
                            phone = p.Phone,
                            contactPerson = p.ContactPerson,
                            contactCellPhone = p.ContactCellPhone,
                            contactEmail = p.ContactEmail,
                            status = p.Status,
                            serviceItem1 = p.ServiceItem1,
                            serviceItem2 = p.ServiceItem2,
                            serviceItem3 = p.ServiceItem3,
                            serviceItem4 = p.ServiceItem4,
                            serviceItem5 = p.ServiceItem5,
                            serviceItem6 = p.ServiceItem6,
                            serviceItem7 = p.ServiceItem7,
                            serviceItem8 = p.ServiceItem8,
                            serviceItem9 = p.ServiceItem9,
                            serviceItem10 = p.ServiceItem10,
                            serviceItem11 = p.ServiceItem11,
                            serviceItem12 = p.ServiceItem12,
                            serviceItem13 = p.ServiceItem13,
                            serviceItem14 = p.ServiceItem14,
                            serviceItem15 = p.ServiceItem15,
                            serviceItem16 = p.ServiceItem16,
                            PCMData = pcMData,
                            PCMML = pcMML,
                            PCSOS = pcSOS,
                            Link = p.Link,
                            displayMemo = p.DisplayMemo
                        };
                        if (p.AreaId != 0)
                        {
                            var areaValue = _cityAreaRepository.Query().Where(x => x.Id == p.AreaId && x.Type == "V" && x.Status == "enabled").FirstOrDefault();
                            if (areaValue != null)
                            {
                                pcDetail.area = areaValue.Value;
                            }
                        }
                        if (p.CityId != 0)
                        {
                            var cityValue = _cityAreaRepository.Query().Where(x => x.Id == p.CityId && x.Type == "C" && x.Status == "enabled").FirstOrDefault();
                            if (cityValue != null)
                            {
                                pcDetail.city = cityValue.Value;
                            }
                        }

                        string opentime = "";
                        string week = "";
                        foreach (var op in pcSOS)
                        {
                            switch (op.OpenWeek)
                            {
                                case "1":
                                    week = "週一";
                                    break;
                                case "2":
                                    week = "週二";
                                    break;
                                case "3":
                                    week = "週三";
                                    break;
                                case "4":
                                    week = "週四";
                                    break;
                                case "5":
                                    week = "週五";
                                    break;
                                case "6":
                                    week = "週六";
                                    break;
                                case "7":
                                    week = "週日";
                                    break;
                            }
                            if (!string.IsNullOrEmpty(op.OpeningTime) && !string.IsNullOrEmpty(op.ClosingTime))
                            {
                                opentime += week + " " + op.OpeningTime + "~" + op.ClosingTime + "<br>";
                            } 
                            else
                            {
                                opentime += week + " 公休 <br>"; 
                            }
                        }
                        if (!string.IsNullOrEmpty(opentime))
                        {
                            opentime = opentime.TrimEnd("<br>".ToCharArray());
                        }
                        pcDetail.openingTime = opentime;
                        PCDetailList.Add(pcDetail);
                    }

                    CityPhysicalChannelForm form = new CityPhysicalChannelForm();
                    form.city = cityArea;
                    form.pcDetailList = PCDetailList;

                    cityPCList.Add(form);
                }

                success = true;
                message = "取得各縣市實體通路成功";

                res.Add("list", cityPCList);
                res.Add("success", success);
                res.Add("message", message);
                //var vm = new ApiPcForm
                //{
                //    PcTypes = pcTypes,
                //    //Areas = areas,
                //    ServiceItem = serviceItem,
                //    PC = PCDetailList
                //};
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "各縣市實體通路發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 量身時段設定
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("GetMeasureTimeList")]
        public async Task<IActionResult> QueryMeasure([FromBody] GetMeasureTime form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(form.pcId))
                {
                    long pcId1;
                    if (long.TryParse(form.pcId, out pcId1))
                    {
                        var pc = await _physicalChannelRepository.Query().Where(x => x.Id == pcId1 && x.Status).FirstOrDefaultAsync();
                        if (pc != null)
                        {
                            var pcRs = await _reservationSettingRepository.Query().Include(x => x.PC).Where(x => x.PC.ServiceItem2).Where(x => x.PC_Id == pcId1 && x.Date == form.dateTime).ToListAsync();
                            List<MeasureApiForm> mf = new List<MeasureApiForm>();
                            if (pcRs.Count > 0)
                            {
                                foreach (var rs in pcRs)
                                {
                                    var vm = new MeasureApiForm
                                    {
                                        Id = rs.Id,
                                        Date = rs.Date,
                                        StartTime = rs.StartTime,
                                        EndTime = rs.EndTime,
                                        ReservationQty = rs.ReservationQty,
                                        MaximumQty = rs.MaximumQty,
                                        PCId = rs.PC_Id,
                                        PCName = rs.PC.PC_Name,
                                        PCAddress = rs.PC.Address

                                    };
                                    mf.Add(vm);
                                }
                                res.Add("reservationsetting", mf);
                            }
                            else
                            {
                                message = "實體通路沒有可量身時段。";
                            }
                        }
                        else
                        {
                            success = false;
                            message = "查無該實體通路。";
                        }
                    }
                    else
                    {
                        success = false;
                        message = "格式錯誤。";
                    }

                }
                else
                {
                    success = false;
                    message = "請選擇實體通路。";
                }

                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "量身時段設定發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 取得門市資訊By StoreNo
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("GetPhysicalChannelByStoreNo")]
        public async Task<IActionResult> GetPhysicalChannelByStoreNo([FromBody] GetPhysicalChannelByStoreNo form)
        {
            try
            {
                bool success = true;
                string message = "";
                var res = new Dictionary<string, object>();
                if (!string.IsNullOrEmpty(form.StoreNo))
                {
                    var pc = await _physicalChannelRepository.Query().Where(x => x.StoreNo == form.StoreNo && x.Status).FirstOrDefaultAsync();
                    if (pc != null)
                    {
                        res.Add("physicalChannel", pc);
                    }
                    else
                    {
                        success = false;
                        message = "查無該實體通路。";
                    }
                }
                else
                {
                    success = false;
                    message = "請輸入門市代碼";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "量身時段設定發生錯誤");
                return BadRequest();
            }
        }
    }
}
