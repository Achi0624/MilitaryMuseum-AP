using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using MediatR;
using Microsoft.Extensions.Logging;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Services;
using SimplCommerce.Module.Orders.Models;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/apiLog")]    

    public class ApiLogController : Controller
    {
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<SystemOperationLog> _systemOperationLog;
        private readonly IRepository<Function> _functionRepository;
        private readonly ILogger _logger;

        public ApiLogController(
            IApiLogService apiLogServiceRepository,
            IWorkContext workContext,
            ILoggerFactory loggerFactory,
            IRepository<SystemOperationLog> systemOperationLog,
            IRepository<Function> functionRepository)
        {
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _logger = loggerFactory.CreateLogger<ApiLogController>();
            _systemOperationLog = systemOperationLog;
            _functionRepository = functionRepository;
        }

        /// <summary>
        /// 查詢外部API紀錄列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/apiLogList")]
        public IActionResult QueryApiLogList([FromBody] QueryApiLogForm form)
        {
            try
            {
                var resultList = _apiLogServiceRepository.QueryApiLogList(form);

                return Json(resultList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢外部API紀錄列表發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台查詢外部API明細
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/apiLogId")]
        public IActionResult QueryApiLogDetail([FromBody] QueryApiLogDetailForm form)
        {
            try
            {
                _logger.LogInformation("後台查詢外部API明細開始");
                var res = new Dictionary<String, object>();
                string message = "";
                bool success = false;
                var apiLogDetail = _apiLogServiceRepository.QueryApiLogDetail(form);
                if (apiLogDetail != null)
                {
                    message = "查詢apiLog明細成功";
                    success = true;
                    res.Add("message", message);
                    res.Add("success", success);
                    res.Add("apiLogDetail", apiLogDetail);
                }
                else
                {
                    message = "查無此apiLog明細";
                    success = false;
                    res.Add("message", message);
                    res.Add("success", success);
                    _logger.LogInformation("後台查詢外部API明細；查無此apiId");
                }
                _logger.LogInformation("後台查詢外部API明細結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢外部APILOG明細發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台查詢系統操作紀錄
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/sysLogList")]
        public IActionResult QuerySysLogList([FromBody] QuerySysLogForm form)
        {
            try
            {
                _logger.LogInformation("查詢後台系統操作紀錄開始");

                var sysLogDetail = _apiLogServiceRepository.QuerySysLogList(form);

                return Json(sysLogDetail);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢後台系統操作紀錄發生錯誤");
                return BadRequest();
            }
        }

        /// <summary>
        /// 後台查詢方法列表
        /// </summary>
        /// <param name="ApiToken"></param>
        /// <returns></returns>
        [HttpPost("query/functionList")]
        public IActionResult GetFunctionList()
        {
            try
            {
                Dictionary<string,object> res = new Dictionary<string,object>();
                bool success = false;
                string message = "";
                _logger.LogInformation("後台查詢方法列表開始");
                var result = _functionRepository.Query().ToArray();
                if (result != null )
                {
                    success = true;
                    message = "查詢方法列表成功";
                    res.Add("data", result);
                    _logger.LogWarning("查詢方法列表成功");
                }
                else
                {
                    success = false;
                    message = "查無方法列表";
                    res.Add("success", success);
                    res.Add("message", message);
                    _logger.LogWarning("查無方法列表");
                }
                _logger.LogInformation("後台查詢方法列表結束");
                return Json(res);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查詢後台方法列表發生錯誤");
                return BadRequest();
            }
        }
    }
}
