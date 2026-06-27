using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/widget-instances")]
    public class WidgetInstanceApiController : Controller
    {
        private readonly ILogger _logger;
        private readonly IRepository<WidgetInstance> _widgetInstanceRepository;
        private readonly IRepositoryWithTypedId<Widget, string> _widgetRespository;
        private readonly IRepository<WidgetFile> _widgetFileRepository;
        private readonly IWorkContext _workContext;
        private readonly IWidgetInstanceService _widgetInstanceService;
        private readonly IMediaService _mediaService;
        private readonly IApiLogService _apiLogServiceRepository;

        public WidgetInstanceApiController(ILoggerFactory loggerFactory
            , IRepository<WidgetInstance> widgetInstanceRepository
            , IRepositoryWithTypedId<Widget, string> widgetRespository
            , IRepository<WidgetFile> widgetFileRepository
            , IWorkContext workContext
            , IWidgetInstanceService widgetInstanceService
            , IMediaService mediaService
            , IApiLogService apiLogServiceRepository)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _widgetInstanceRepository = widgetInstanceRepository;
            _widgetRespository = widgetRespository;
            _widgetFileRepository = widgetFileRepository;
            _workContext = workContext;
            _widgetInstanceService = widgetInstanceService;
            _mediaService = mediaService;
            _apiLogServiceRepository = apiLogServiceRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var widgetInstances = await _widgetInstanceRepository.Query()
                .Select(x => new
                {
                    Id = x.Id,
                    Name = x.Name,
                    WidgetType = x.Widget.Name,
                    WidgetZone = x.WidgetZone.Name,
                    CreatedOn = x.CreatedOn,
                    EditUrl = x.Widget.EditUrl,
                    PublishStart = x.PublishStart,
                    PublishEnd = x.PublishEnd,
                    DisplayOrder = x.DisplayOrder,
                    Data = x.Data,
                }).ToListAsync();

            return Json(widgetInstances);
        }

        [HttpDelete("widget-file/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var widgetFile = await _widgetFileRepository.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (widgetFile == null)
            {
                return NotFound();
            }

            _widgetFileRepository.Remove(widgetFile);
            _widgetFileRepository.SaveChanges();

            return NoContent();
        }

        [HttpGet("number-of-widgets")]
        public IActionResult GetNumberOfWidgets()
        {
            var total = _widgetInstanceRepository.Query().Count();

            return Json(total);
        }

        [HttpGet("getWidgetFile")]
        public async Task<IActionResult> GetWidgetFile()
        {
            var res = new Dictionary<string, object>();
            var currentUser = await _workContext.GetCurrentUser();
            string userIp = _workContext.GetUserIp();
            _logger.LogInformation($"{currentUser} 開始執行 getWidgetFile");

            try
            {
                var dataList = await _widgetFileRepository.Query().ToListAsync();
                var file = dataList.OrderBy(x => x.WidgetId).ThenBy(x => x.Sort);

                res.Add("Success", true);
                res.Add("Code", 200);
                res.Add("WidgetFile", file);

                _logger.LogInformation($"{currentUser} 執行結束 getWidgetFile");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"{currentUser} GetWidgetFile 查詢發生錯誤", ex);
                return BadRequest();
            }
        }

        /// <summary>
        /// 匯入WidgetFile 畫面不要用
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("importWidgetFile")]
        [Authorize(Roles = "admin")]
        public IActionResult ImportWidgetFile([FromBody] List<WidgetFileForm> form)
        {
            var res = new Dictionary<string, object>();
            var currentUser = _workContext.GetCurrentUser();
            _logger.LogInformation($"{currentUser.Id} 開始執行 addWidgetFile");
            try
            {
                List<WidgetFile> wfList = new List<WidgetFile>();
                foreach( var item in form )
                {
                    WidgetFile widgetFile = new WidgetFile
                    {
                        WidgetId = item.WidgetId.Trim(),
                        Image = item.Image,
                        ImageUrl = item.ImageUrl,
                        Sort = item.Sort,
                        PublishStartTime = item.PublishStartTime.DateTime,
                        PublishEndTime = item.PublishEndTime.DateTime,
                        CreateOn = DateTime.Now,
                        LinkUrl = item.LinkUrl,
                        IsPublicShow = item.IsPublicShow
                    };
                    wfList.Add(widgetFile);
                }
                _widgetFileRepository.AddRange(wfList);
                _widgetFileRepository.SaveChanges();

                res.Add("Success", true);
                res.Add("Code", 200);
                _logger.LogInformation($"{currentUser} 執行結束 addWidgetFile");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"{currentUser}AddWidgetFile 新增發生錯誤", ex);
                return BadRequest();
            }
        }

        /// <summary>
        /// 更新WidgetFile
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("updateWidgetFile/{id}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateWidgetFile(long id, [FromForm] WidgetFileEditForm form)
        {
            var res = new Dictionary<string, object>();
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>();
            var beforData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            SystemOperationLog sol = new SystemOperationLog
            {
                UserId = currentUser.Id,
                UserIp = userIp,
                FunctionId = FunctionConstants.WIDGET,
                OperationTable = DataBaseConstants.CORE_WIDGETFILE,
                OperationTime = now,
                OperationDataCount = 1,
                OperationType = OperationType.MODIFY,
            };

            _logger.LogInformation($"開始執行 updateWidgetFile, 代入參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            try
            {
                var widgetFile = await _widgetFileRepository.Query().Where(x => x.Id == id).FirstOrDefaultAsync();
                operationData.Add("WidgetFileId", widgetFile.Id);
                operationData.Add("WidgetId", widgetFile.WidgetId);
                operationData.Add("Image", widgetFile.Image);

                if (widgetFile != null)
                {
                    if (!string.IsNullOrEmpty(form?.WidgetId) && widgetFile.WidgetId != form.WidgetId)
                    {
                        beforData.Add("WidgetId", widgetFile.WidgetId);
                        widgetFile.WidgetId = form.WidgetId;
                        afterData.Add("WidgetId", widgetFile.WidgetId);
                    }

                    if (form.WidgetFile != null)
                    {
                        using (var image = Image.FromStream(form.WidgetFile.OpenReadStream()))
                        {
                            var imageWidth = image.Width;
                            var imageHeight = image.Height;
                            int maxWidth = 10000;
                            int maxHeight = 10000;

                            switch (form.WidgetId)
                            {
                                case WidhtConstants.FIRST_CONTENT:
                                    //天(頁首靜態內容)
                                    maxWidth = 1024; 
                                    maxHeight = 157;
                                    break;
                                case WidhtConstants.FIRST_CAROUSEL:
                                    //頁首輪播圖
                                    maxWidth = 900;
                                    maxHeight = 400;
                                    break;
                                case WidhtConstants.SECOND_CONTENT:
                                    //腰帶廣告(頁中靜態內容)
                                    maxWidth = 1024;
                                    maxHeight = 157;
                                    break;
                                case WidhtConstants.SECOND_CAROUSEL:
                                    //頁中輪播圖
                                    maxWidth = 900;
                                    maxHeight = 400;
                                    break;
                                case WidhtConstants.CONTENT_BEFORE_FOOTER:
                                    //首頁下四格廣告(頁尾四格靜態內容)
                                    maxWidth = 392;
                                    maxHeight = 190;
                                    break;
                                case WidhtConstants.FIRST_ADS:
                                    //首頁上四格廣告
                                    maxWidth = 240;
                                    maxHeight = 240;
                                    break;
                                case WidhtConstants.BRAND_SALE:
                                    //品牌促銷
                                    maxWidth = 406;
                                    maxHeight = 175;
                                    break;
                                case WidhtConstants.FRONT_CONTENT:
                                    //蓋版
                                    maxWidth = 800;
                                    maxHeight = 1200;
                                    break;
                            }
                            
                            if (imageWidth != maxWidth || imageHeight != maxHeight)
                            {
                                res.Add("Message", "圖檔尺寸不符");
                                res.Add("Success", false);
                                res.Add("Code", 406);
                                _logger.LogWarning("圖檔尺寸不符");
                                return Json(res);
                            }
                        }

                        beforData.Add("Image", widgetFile.Image);
                        beforData.Add("ImageUrl", widgetFile.ImageUrl);

                        var FileName = await _widgetInstanceService.SaveFile(form.WidgetFile);
                        widgetFile.Image = FileName;
                        widgetFile.ImageUrl = _mediaService.GetMediaUrl(FileName);

                        afterData.Add("Image", widgetFile.Image);
                        afterData.Add("ImageUrl", widgetFile.ImageUrl);
                    }

                    //if (form.Sort >= 0 && widgetFile.Sort != form.Sort)
                    //{
                    //    beforData.Add("Sort", widgetFile.Sort);
                    //    widgetFile.Sort = form.Sort;
                    //    afterData.Add("Sort", widgetFile.Sort);
                    //}

                    if (form.PublishStartTime != null && widgetFile.PublishStartTime != form.PublishStartTime.Value.DateTime)
                    {
                        beforData.Add("PublishStartTime", widgetFile.PublishStartTime);
                        widgetFile.PublishStartTime = ((DateTimeOffset)form.PublishStartTime).ToLocalTime().DateTime;
                        afterData.Add("PublishStartTime", widgetFile.PublishStartTime);
                    }

                    if (form.PublishEndTime != null && widgetFile.PublishEndTime != form.PublishEndTime.Value.DateTime)
                    {
                        beforData.Add("PublishEndTime", widgetFile.PublishEndTime);
                        widgetFile.PublishEndTime = ((DateTimeOffset)form.PublishEndTime).ToLocalTime().DateTime;
                        afterData.Add("PublishEndTime", widgetFile.PublishEndTime);
                    }

                    if (!string.IsNullOrEmpty(form.LinkUrl) && widgetFile.LinkUrl != form.LinkUrl)
                    {
                        beforData.Add("LinkUrl", widgetFile.LinkUrl);
                        widgetFile.LinkUrl = form.LinkUrl;
                        afterData.Add("LinkUrl", widgetFile.LinkUrl);
                    }

                    
                    beforData.Add("IsPublicShow", widgetFile.IsPublicShow);
                    widgetFile.IsPublicShow = form.IsPublicShow;
                    afterData.Add("IsPublicShow", widgetFile.IsPublicShow);

                    sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationBeforeContent = JsonConvert.SerializeObject(beforData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    _apiLogServiceRepository.AddOperationLog(sol);

                    _widgetFileRepository.SaveChanges();
                    _logger.LogInformation($"updateWidgetFile 更新資料庫");

                    res.Add("Success", true);
                    res.Add("Code", 200);
                }
                else
                {
                    res.Add("Success", false);
                    res.Add("Code", 404);
                }

                _logger.LogInformation($" 執行結束 updateWidgetFile");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"updateWidgetFile 更新發生錯誤", ex);
                return BadRequest();
            }
        }

        /// <summary>
        /// 新增WidgetFile
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("addWidgetFile")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> AddWidgetFile([FromForm] WidgetFileEditForm form)
        {
            var res = new Dictionary<string, object>();
            var message = string.Empty;
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var operationData = new Dictionary<string, object>();
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                UserIp = userIp,
                FunctionId = FunctionConstants.WIDGET,
                OperationTable = DataBaseConstants.CORE_WIDGETFILE,
                OperationTime = now,
                OperationDataCount = 1,
                OperationType = OperationType.ADD,
            };

            _logger.LogInformation($"開始執行 AddWidgetFile, 代入參數：{JsonConvert.SerializeObject(form, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore })}");

            // 判斷必填值
            if (string.IsNullOrEmpty(form?.WidgetId)) message += "請輸入類別\n";
            if (form?.WidgetFile == null) message += "請上傳圖片\n";
            if (form.PublishEndTime == null) message += "請輸入結束時間\n";
            if (form.PublishStartTime == null) message += "請輸入開始時間\n";

            using (var image = Image.FromStream(form.WidgetFile.OpenReadStream()))
            {
                var imageWidth = image.Width;
                var imageHeight = image.Height;
                int maxWidth = 10000;
                int maxHeight = 10000;

                switch (form.WidgetId)
                {
                    case WidhtConstants.FIRST_CONTENT:
                        //天(頁首靜態內容)
                        maxWidth = 1024;
                        maxHeight = 157;
                        break;
                    case WidhtConstants.FIRST_CAROUSEL:
                        //頁首輪播圖
                        maxWidth = 900;
                        maxHeight = 400;
                        break;
                    case WidhtConstants.SECOND_CONTENT:
                        //腰帶廣告(頁中靜態內容)
                        maxWidth = 1024;
                        maxHeight = 157;
                        break;
                    case WidhtConstants.SECOND_CAROUSEL:
                        //頁中輪播圖
                        maxWidth = 900;
                        maxHeight = 400;
                        break;
                    case WidhtConstants.CONTENT_BEFORE_FOOTER:
                        //首頁下四格廣告(頁尾四格靜態內容)
                        maxWidth = 392;
                        maxHeight = 190;
                        break;
                    case WidhtConstants.FIRST_ADS:
                        //首頁上四格廣告
                        maxWidth = 240;
                        maxHeight = 240;
                        break;
                    case WidhtConstants.BRAND_SALE:
                        //品牌促銷
                        maxWidth = 406;
                        maxHeight = 175;
                        break;
                    case WidhtConstants.FRONT_CONTENT:
                        //蓋版
                        maxWidth = 800;
                        maxHeight = 1200;
                        break;
                }

                if (imageWidth != maxWidth || imageHeight != maxHeight)
                {
                    message += "圖檔尺寸不符\n";
                }
            }

            if (message != string.Empty)
            {
                res.Add("Success", false);
                res.Add("Message", message);
                res.Add("Code", 404);

                _logger.LogInformation($" 執行結束 AddWidgetFile");

                return Json(res);
            }

            try
            {
                var fileName = await _widgetInstanceService.SaveFile(form.WidgetFile);
                var widgetFileList = await _widgetFileRepository.Query().Where(x => x.WidgetId.Equals(form.WidgetId)).OrderByDescending(x => x.Sort).ToListAsync();
                var widgetFile = new WidgetFile
                {
                    WidgetId = form.WidgetId,
                    Image = fileName,
                    ImageUrl = _mediaService.GetMediaUrl(fileName),
                    PublishStartTime = ((DateTimeOffset)form.PublishStartTime).ToLocalTime().DateTime,
                    PublishEndTime = ((DateTimeOffset)form.PublishEndTime).ToLocalTime().DateTime,
                    Sort = widgetFileList.Count > 0 ? widgetFileList[0].Sort + 1 : 0,
                    LinkUrl = (!string.IsNullOrEmpty(form.LinkUrl)) ? form.LinkUrl : string.Empty,
                    IsPublicShow = form.IsPublicShow,
                    CreateOn = DateTime.Now
                };

                _widgetFileRepository.Add(widgetFile);
                _widgetFileRepository.SaveChanges();

                operationData.Add("WidgetFileId", widgetFile.Id);
                operationData.Add("WidgetId", widgetFile.WidgetId);
                operationData.Add("Image", widgetFile.Image);
                sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                _apiLogServiceRepository.AddOperationLog(sol);

                _logger.LogInformation($" addWidgetFile 確認點，新增完成");

                res.Add("Success", true);
                res.Add("Code", 200);

                _logger.LogInformation($" 執行結束 AddWidgetFile");

                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"AddWidgetFile 新增發生錯誤", ex);

                return BadRequest();
            }
        }

        /// <summary>
        /// 更新WidgetInstances
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("updateWidgetInstances/{widgetId}")]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateWidgetInstances(string widgetId)
        {
            var res = new Dictionary<string, object>();
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();

            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                FunctionId = FunctionConstants.WIDGET,
                OperationTable = DataBaseConstants.CORE_WIDGETINSTANCE,
                OperationDataCount = 1,
                UserIp = userIp,
                OperationTime = now,
                OperationType = OperationType.MODIFY
            };

            _logger.LogInformation($" 開始執行 UpdateWidgetInstances");

            try
            {
                var widgetInstance = await _widgetInstanceRepository.Query()
                            .Where(x => x.WidgetId == widgetId)
                            .FirstOrDefaultAsync();
                if (widgetInstance != null)
                {
                    var operationData = new Dictionary<string, object>
                    {
                        { "widgetInstanceId", widgetInstance.Id },
                        { "Name", widgetInstance.Name }
                    };

                    sol.OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                    var widgetFileList = await _widgetFileRepository.Query()
                        .Where(x => x.WidgetId == widgetId)
                        .ToListAsync();
                    var widgetDatas = new List<WidgetData>();

                    foreach (var item in widgetFileList)
                    {
                        var data = new WidgetData
                        {
                            Image = item.Image,
                            ImageUrl = item.ImageUrl,
                            LinkUrl = item.LinkUrl,
                            PublishEndTime = item.PublishEndTime,
                            PublishStartTime = item.PublishStartTime,
                            Sort = item.Sort,
                            IsPublicShow = item.IsPublicShow??false
                        };

                        widgetDatas.Add(data);
                    }

                    sol.OperationBeforeContent = widgetInstance.Data;
                    sol.OperationAfterContent = JsonConvert.SerializeObject(widgetDatas, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    _apiLogServiceRepository.AddOperationLog(sol);

                    widgetInstance.Data = JsonConvert.SerializeObject(widgetDatas, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    widgetInstance.LatestUpdatedOn = DateTime.Now;

                    _widgetInstanceRepository.SaveChanges();

                    res.Add("Success", true);
                    res.Add("Code", 200);
                }
                else
                {
                    res.Add("Success", false);
                    res.Add("Code", 404);
                }

                _logger.LogInformation($" 執行結束 UpdateWidgetInstances");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"UpdateWidgetInstances 新增發生錯誤", ex);
                return BadRequest();
            }
        }

        [HttpGet("GetWidgetFileByWidgetId")]
        public async Task<IActionResult> GetWidgetFileByWidgetId(string widgetId)
        {
            var res = new Dictionary<string, object>();
            //var currentUser = await _workContext.GetCurrentUser();
            //string userIp = _workContext.GetUserIp();
            _logger.LogInformation($"GetWidgetFileByWidgetId 開始 ");

            try
            {
                var dataList = await _widgetFileRepository.Query().Where(x => x.WidgetId.Equals(widgetId)).ToListAsync();
                var file = dataList.OrderBy(x => x.WidgetId).ThenBy(x => x.Sort);

                res.Add("Success", true);
                res.Add("Code", 200);
                res.Add("WidgetFile", file);

                _logger.LogInformation($"GetWidgetFileByWidgetId 執行結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetWidgetFileByWidgetId 查詢發生錯誤", ex);
                return BadRequest();
            }
        }

        [HttpPost("SaveWidgetFileSort")]
        public async Task<IActionResult> SaveWidgetFileSort([FromBody] List<WidgetSortForm> form)
        {
            string exeDesc = "變更首頁圖檔排序";
            _logger.LogInformation($"{exeDesc} 開始 ");
            var res = new Dictionary<string, object>();
            List<long> errorIds = new List<long>();
            bool hasChange = false;
            int changeCount = 0;
            string message = "";
            bool success = true;

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new List<Dictionary<string, object>>();
            var afterData = new List<Dictionary<string, object>>();
            var operationData = new Dictionary<string, object>();
            operationData.Add("WidgetFileIds", form.Select(x => x.WidgetFileId).ToList());

            try
            {
                foreach(var widgetFile in form)
                {
                    var data = _widgetFileRepository.Query().Where(y => y.Id == widgetFile.WidgetFileId).FirstOrDefault();
                    if (data != null)
                    {
                        var beforeTemp = new Dictionary<string, object>();
                        var afterTemp = new Dictionary<string, object>();

                        beforeTemp.Add("WidgetFileId", widgetFile.WidgetFileId);
                        afterTemp.Add("WidgetFileId", widgetFile.WidgetFileId);

                        if (data.Sort != widgetFile.Sort)
                        {
                            beforeTemp.Add("Sort", data.Sort);
                            data.Sort = widgetFile.Sort;
                            afterTemp.Add("Sort", data.Sort);
                            hasChange = true;
                            changeCount++;
                            beforeData.Add(beforeTemp); 
                            afterData.Add(afterTemp);   
                        }
                    }
                    else
                    {
                        errorIds.Add(widgetFile.WidgetFileId);
                    }
                };

                if (errorIds.Count > 0)
                {
                    message = "系統資料不正確";
                    success = false;
                } 
                else
                {
                    if (hasChange)
                    {
                        //系統操作紀錄
                        SystemOperationLog sol = new SystemOperationLog
                        {
                            UserId = currentUser.Id,
                            UserIp = userIp,
                            FunctionId = FunctionConstants.WIDGET,
                            OperationTable = DataBaseConstants.CORE_WIDGETFILE,
                            OperationTime = now,
                            OperationDataCount = changeCount,
                            OperationType = OperationType.MODIFY,
                            OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            OperationBeforeContent = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            OperationAfterContent = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                            SystemType = 2
                        };

                        _apiLogServiceRepository.AddOperationLog(sol);

                        await _widgetFileRepository.SaveChangesAsync();
                        message = "排序變更成功";
                        success = true;
                    }
                    else
                    {
                        message = "排序無變更";
                        success = true;
                    }
                }

                res.Add("success", success);
                res.Add("message", message);

                _logger.LogInformation($"{exeDesc} 執行結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{exeDesc} 查詢發生錯誤");
                return BadRequest();
            }
        }
    }
}
