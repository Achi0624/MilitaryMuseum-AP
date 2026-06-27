using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.PhysicalChannel.Areas.Channel.ViewModels;
using SimplCommerce.Module.PhysicalChannel.Models;
using SimplCommerce.Module.PhysicalChannel.Services;
using static SimplCommerce.Module.PhysicalChannel.Areas.Channel.ViewModels.PhysicalChannelEditFrom;

namespace SimplCommerce.Module.PhysicalChannel.Areas.Channel.Controllers
{
    [Area("Channel")]
    [Route("api/physical-channel")]
    public class PhysicalChannelApiController : Controller
    {
        private readonly IRepository<Models.PhysicalChannel> _physicalChannelRepository;
        private readonly IRepository<PhysicalChannelMeasureData> _measureDataRepository;
        private readonly IRepository<PhysicalChannelMultipleMeasureLocation> _measureLocationRepository;
        private readonly IRepository<PhysicalChannelStoreOpeningSetting> _storeOpeningSettingRepository;
        private readonly IRepository<SystemValue> _systemValueRepository;
        private readonly IRepository<CityArea> _cityAreaRepository;
        private readonly IRepository<SystemOperationLog> _systemOperationLog;


        private readonly IPhysicalChannelService _service;
        private readonly IWorkContext _workContext;


        public PhysicalChannelApiController(IRepository<Models.PhysicalChannel> physicalChannelRepository, 
            IRepository<Models.PhysicalChannelMeasureData> measureDataRepository, 
            IRepository<Models.PhysicalChannelMultipleMeasureLocation> measureLocationRepository,  
            IRepository<Models.PhysicalChannelStoreOpeningSetting> storeOpeningSettingRepository, 
            IRepository<SystemValue> systemValueRepository, 
            IPhysicalChannelService service, 
            IWorkContext workContext,
            IRepository<CityArea> cityAreaRepository,
            IRepository<SystemOperationLog> systemOperationLog)
        {
            _physicalChannelRepository = physicalChannelRepository;
            _measureDataRepository = measureDataRepository;
            _measureLocationRepository = measureLocationRepository;
            _storeOpeningSettingRepository = storeOpeningSettingRepository;
            _systemValueRepository = systemValueRepository;
            _service = service;
            _workContext = workContext;
            _cityAreaRepository = cityAreaRepository;
            _systemOperationLog = systemOperationLog;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var dataList = await _physicalChannelRepository.Query().ToListAsync();

            return Json(dataList);
        }

        [HttpPut]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Put([FromBody] PhysicalChannelEditFrom from)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var currentUser = await _workContext.GetCurrentUser();

            bool success = true;
            string message = "";
            if (string.IsNullOrEmpty(from.data.pC_Name))
            {
                message += "請輸入通路名稱\n";
            }
            else if(from.data.pC_Name.Length > 255)
            {
                message +=  "通路名稱長度不可超過255字元\n";
            }
            if (string.IsNullOrEmpty(from.data.pC_Type))
            {

                message += "請選擇通路類型\n";
            }
            //if (string.IsNullOrEmpty(from.data.area))
            //{
            //    message += "請選擇地區\n";
            //}
            //非必填欄位
            if (!string.IsNullOrEmpty(from.data.address) && from.data.address.Length > 255)
            {
                message += "聯絡地址長度不可超過255字元\n";
            }
            if (!string.IsNullOrEmpty(from.data.phone) && from.data.phone.Length > 100)
            {
                message += "市話長度不可超過100字元\n";
            }
            if (!string.IsNullOrEmpty(from.data.contactPerson) && from.data.contactPerson.Length > 100)
            {
                message +="聯絡人資訊-姓名長度不可超過100字元\n";
            }
            if (!string.IsNullOrEmpty(from.data.contactCellPhone) && from.data.contactCellPhone.Length > 20)
            {
                message += "聯絡人資訊-電話長度不可超過20字元\n";
            }
            if (!string.IsNullOrEmpty(from.data.contactEmail) && from.data.contactEmail.Length > 255)
            {
                message +=  "聯絡人資訊-Email長度不可超過255字元\n";
            }
            var physicalChannel = _physicalChannelRepository.Query().Where(x => x.StoreNo == from.data.storeNo).FirstOrDefault();
            if(physicalChannel != null && from.data.id == null)
            {
                message += "此門市編號已存在\n";
            }
            //if (from.data.serviceItem2)
            //{
            //    if (string.IsNullOrEmpty(from.measureData.contactPerson))
            //    {
            //        message += "請輸入量身資訊-聯絡人姓名\n";
            //    }
            //    else
            //    {
            //        message += from.measureData.contactPerson.Length > 100 ? "量身資訊-聯絡人姓名長度不可超過100字元\n" : "";
            //    }

            //    if (string.IsNullOrEmpty(from.measureData.contactCellPhone))
            //    {
            //        message += "請輸入量身資訊-聯絡人手機\n";
            //    }
            //    else if(from.measureData.contactCellPhone.Length > 20)
            //    {
            //        message += "量身資訊-聯絡人手機長度不可超過20字元\n" ;
            //    }

            //    if (string.IsNullOrEmpty(from.measureData.contactEmail))
            //    {
            //        message += "請輸入量身資訊-聯絡人Email\n";
            //    }
            //    else if(from.measureData.contactEmail.Length > 255)
            //    {
            //        message += "量身資訊-聯絡人Email長度不可超過255字元\n";
            //    }

            //    if (from.locations.Count > 0)
            //    {
            //        int idx = 1;
            //        from.locations.ForEach(location =>
            //        {
            //            if (string.IsNullOrEmpty(location.name))
            //            {
            //                message += string.Format("請輸入項次{0}量身地點別名\n", idx); 
            //            }
            //            else if(location.name.Length > 255)
            //            {
            //                message +=  string.Format("項次{0}量身地點別名不可大於255字元\n", idx);
            //            }
            //            if (string.IsNullOrEmpty(location.address))
            //            {
            //                message += string.Format("請輸入項次{0}量身地點聯絡地址\n", idx); ;
            //            }
            //            else if(location.address.Length > 255)
            //            {
            //                message +=  string.Format("項次{0}量身地點聯絡地址不可大於255字元\n", idx);
            //            }
            //            idx++;
            //        });
            //    }
            //}
            from.opens.ForEach(open =>
            {
                if (open.status)
                {
                    if (string.IsNullOrEmpty(open.openingTime))
                    {
                        message += string.Format("請輸入營業日{0}開始時間\n", open.openWeek); ;

                    }
                    if (string.IsNullOrEmpty(open.closingTime))
                    {
                        message += string.Format("請輸入營業日{0}結束時間\n", open.openWeek); ;
                    }
                }
                if (!string.IsNullOrEmpty(open.openingTime) && open.openingTime.Length > 10)
                {
                    message += string.Format("營業日{0}開始時間長度不可超過10個字元\n", open.openWeek); ;
                }
                if (!string.IsNullOrEmpty(open.closingTime) && open.closingTime.Length > 10)
                {
                    message += string.Format("營業日{0}結束時間長度不可超過10個字元\n", open.openWeek); ;
                }
            });
            if (string.IsNullOrEmpty(message))
            {
                message = "更新成功";
                var measureData = new PhysicalChannelMeasureData
                {
                    ContactPerson = from.measureData.contactPerson,
                    ContactCellPhone = from.measureData.contactCellPhone,
                    ContactEmail = from.measureData.contactEmail,
                };

                var locations = new List<PhysicalChannelMultipleMeasureLocation>();
                if (from.locations.Count > 0)
                {
                    from.locations.ForEach((loc) =>
                    {
                        var location = new PhysicalChannelMultipleMeasureLocation
                        {
                            Name = loc.name,
                            Address = loc.address
                        };
                        locations.Add(location);
                    });
                }
                var opens = new List<PhysicalChannelStoreOpeningSetting>();
                if (from.opens.Count > 0)
                {
                    from.opens.ForEach((o) =>
                    {
                        var open = new PhysicalChannelStoreOpeningSetting
                        {
                            OpenWeek = o.openWeek,
                            OpeningTime = o.openingTime,
                            ClosingTime = o.closingTime,
                            Status = o.status
                        };
                        opens.Add(open);
                    });
                }

                //系統操作紀錄
                SystemOperationLog log = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    FunctionId = FunctionConstants.PHYSICAL_CHANNEL,
                    UserIp = from.data.userIp,
                    OperationTime = DateTimeOffset.Now,
                    OperationDataCount = 1,
                    OperationTable = DataBaseConstants.PHYSICAL_CHANNEL,
                };

                if (from.data.id == null)
                {
                    message = "新增成功";
                    var data = new Models.PhysicalChannel
                    {
                        CreatedById =  currentUser.Id,
                        LatestUpdatedById = currentUser.Id
                    };
                    data = SetDataValue(from.data, data);
                    await _service.Create(data, measureData, opens, locations);


                    var operationData = new Dictionary<string, object>();
                    operationData.Add("StoreNo", data.StoreNo);

                    log.OperationType = OperationType.ADD;
                    log.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                }
                else
                {
                    var data = _physicalChannelRepository.Query().FirstOrDefault(x => x.Id == from.data.id);
                    if(data == null)
                    {
                        success = false;
                        message = String.Format("更新失敗，查詢不到Id:{0}資料", from.data.id);
                    }
                    else
                    {
                        var beforData = new Dictionary<string, object>();
                        var afterData = new Dictionary<string, object>();

                        data.LatestUpdatedOn = DateTime.Now;
                        data.LatestUpdatedById = currentUser.Id;
                        
                        //判斷更新前後的資料
                        List<string> changeDetail = new List<string>();
                        if (from.data.storeNo != data.StoreNo)
                        {
                            changeDetail.Add($"【門市編號】'{data.StoreNo}'=>'{from.data.storeNo}'");
                            beforData.Add("StoreNo", data.StoreNo);
                            afterData.Add("StoreNo", from.data.storeNo);
                        }
                        if (from.data.pC_Name != data.PC_Name)
                        {
                            changeDetail.Add($"【門市名稱】'{data.PC_Name}'=>'{from.data.pC_Name}'");
                            beforData.Add("PC_Name", data.PC_Name);
                            afterData.Add("PC_Name", from.data.pC_Name);
                        }
                        if (from.data.address != data.Address)
                        {
                            changeDetail.Add($"【地址】'{data.Address}'=>'{from.data.address}'");
                            beforData.Add("Address", data.Address);
                            afterData.Add("Address", from.data.address);
                        }
                        if (from.data.phone != data.Phone)
                        {
                            changeDetail.Add($"【電話】'{data.Phone}'=>'{from.data.phone}'");
                            beforData.Add("Phone", data.Phone);
                            afterData.Add("Phone", from.data.phone);
                        }
                        if (from.data.DisplayMemo != data.DisplayMemo)
                        {
                            changeDetail.Add($"【備註】'{data.DisplayMemo}'=>'{from.data.DisplayMemo}'");
                        }
                        //log.OperationContent = $"編輯門市({data.StoreNo}{data.PC_Name})成功;操作結果:{string.Join(", ", changeDetail.ToArray())}";
                        data = SetDataValue(from.data, data);
                        await _service.Update(data, measureData, opens, locations);

                        var operationData = new Dictionary<string, object>
                        {
                            { "ID", data.Id },
                            { "StoreNo", data.StoreNo }
                        };

                        log.OperationType = OperationType.MODIFY;
                        log.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        log.OperationBeforeContent = JsonConvert.SerializeObject(beforData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        log.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    }
                }

                if (log.OperationBeforeContent != log.OperationAfterContent)
                {
                    _systemOperationLog.Add(log);
                    _systemOperationLog.SaveChanges();
                }
            }
            else
            {
                success = false;
            }
            Dictionary<string, object> res = new Dictionary<string, object>();
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(long id)
        {
            var message = await _physicalChannelRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (message == null)
            {
                return NotFound();
            }

            await _service.Delete(message);
            return NoContent();
        }

        [HttpPost("querySystemValue")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> QuerySystemValue()
        {
            var pcTypes = await _systemValueRepository.Query().Where(value => value.Type == "physicalChannel").ToListAsync();
            var serviceItems = await _systemValueRepository.Query()
                .Where(value => value.Type == "serviceItem" && value.Value != "serviceItem4" && value.Value != "serviceItem7" && value.Value != "serviceItem6")
                .ToListAsync();

            var areas = await _systemValueRepository.Query().Where(value => value.Type == "area").ToListAsync();
            var vm = new PhaysicalChannelListVm
            {
                PcTypes = pcTypes,
                ServiceItems = serviceItems,
                Areas = areas
            };
            return Json(vm);
        }

        [HttpPost("query")]
        public async Task<IActionResult> Query([FromBody] PhysicalChannelQueryForm form)
        {
            const int ACTIVE = 1;
            var physicalChannelQuery = _physicalChannelRepository.Query();
            
            physicalChannelQuery = physicalChannelQuery.Where(x => (form.CityId == -1 || x.CityId == form.CityId)
                && (string.IsNullOrEmpty(form.PcStoreNo) || x.StoreNo.Contains(form.PcStoreNo))
                && (string.IsNullOrEmpty(form.PcName) || x.PC_Name.Contains(form.PcName))
                && (form.PcStatus == -1 || (x.Status == (form.PcStatus == ACTIVE)))
                && (form.ServiceItem2 == -1 || (x.ServiceItem2 == (form.ServiceItem2 == ACTIVE)))
                && (form.PcType == "-1" || x.PC_Type == form.PcType)
            );
            
            var dataList = await physicalChannelQuery.ToListAsync();

            return Json(dataList);
        }

        [HttpPost("queryPhysicalChannel/{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> QueryPhysicalChannel(long id)
        {
            await _measureDataRepository.Query().FirstOrDefaultAsync(x => x.PC_Id == id);
            await _storeOpeningSettingRepository.Query().Where(x=>x.PC_Id == id).ToListAsync();
            await _measureLocationRepository.Query().Where(x => x.PC_Id == id).ToListAsync();

            var data = await _physicalChannelRepository.Query().FirstOrDefaultAsync(x=>x.Id == id);
           
            if (data == null)
            {
                return NotFound();
            }

            return Json(data);
        }

        [HttpPost("create")]
        //[Authorize(Roles = "admin")]
        public Task<IActionResult> Create()
        {
            var vm = new PhaysicalChannelVm
            {
                Data = new Models.PhysicalChannel(),
                MeasureData = new PhysicalChannelMeasureData() 
            };
            vm.Data.Status = true;
            return Task.FromResult<IActionResult>(Json(vm));
        }

        /// <summary>
        /// 縣市 清單
        /// </summary>
        /// <returns></returns>
        [HttpGet("city-list")]
        public IActionResult GetCityList()
        {
            var cityAreaQuery = _cityAreaRepository.Query();
            var cityList = cityAreaQuery.Where(x => x.Type == "C")
                                .AsEnumerable()    
                                .Select(x => new
                                {
                                    id = x.Id,
                                    name = x.Value
                                });

            return Json(cityList);
        }

        private Models.PhysicalChannel SetDataValue(PhysicalChannelFrom from , Models.PhysicalChannel data) 
         {
                data.PC_Name = from.pC_Name;
                data.PC_Type = from.pC_Type;
                data.StoreNo = from.storeNo;
                data.CityId = from.cityId;
                data.Area = from.area;
                data.Address = from.address;
                data.Phone = from.phone;
                data.ContactPerson = from.contactPerson;
                data.ContactCellPhone = from.contactCellPhone;
                data.ContactEmail = from.contactEmail;
                data.Status = from.status;
                data.Link = from.Link;
                data.DisplayMemo = from.DisplayMemo;
                data.ServiceItem1 = from.serviceItem1;
                data.ServiceItem2 = from.serviceItem2;
                data.ServiceItem3 = from.serviceItem3;
                data.ServiceItem4 = from.serviceItem4;
                data.ServiceItem5 = from.serviceItem5;
                data.ServiceItem6 = from.serviceItem6;
                data.ServiceItem7 = from.serviceItem7;
                data.ServiceItem8 = from.serviceItem8;
                data.ServiceItem9 = from.serviceItem9;
                data.ServiceItem10 = from.serviceItem10;
                data.ServiceItem11 = from.serviceItem11;
                data.ServiceItem12 = from.serviceItem12;
                data.ServiceItem13 = from.serviceItem13;
                data.ServiceItem14 = from.serviceItem14;
                data.ServiceItem15 = from.serviceItem15;
                data.ServiceItem16 = from.serviceItem16;
                return data;
         }
    }
}
