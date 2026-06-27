using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.Controllers;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;
using System.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Services
{
    public class ApiLogService : IApiLogService
    {        
        private readonly ILogger _logger;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<ApiLog> _ApiLogRepository;
        private readonly IRepository<SystemOperationLog> _systemOperationLog;

        public ApiLogService(ILoggerFactory loggerFactory
            , IRepository<User> userRepository
            , IRepository<ApiLog> ApiLogRepository
            ,IRepository<SystemOperationLog> systemOperationLog)
        {
            _logger = loggerFactory.CreateLogger<ExternalApiController>();
            _userRepository = userRepository;
            _ApiLogRepository = ApiLogRepository;
            _systemOperationLog = systemOperationLog;
        }

        public void SaveApiLog(ApiLog apiLog)
        {
            _ApiLogRepository.Add(apiLog);
            _ApiLogRepository.SaveChanges();
        }

        public ApiLogResp QueryApiLogList(QueryApiLogForm form)
        {
            int pageSize = 10;
            var query = _ApiLogRepository.Query()
                .Where(x => (form.ApiId == null || x.ApiId == form.ApiId)
                && (string.IsNullOrEmpty(form.ResponseStatusCode) || x.ResponseStatusCode.Equals(form.ResponseStatusCode))
                && (string.IsNullOrEmpty(form.RequestBodykeyWord) || (x.RequestBody.Contains(form.RequestBodykeyWord)))
                && (string.IsNullOrEmpty(form.ResponseBodykeyWord) || (x.ResponseBody.Contains(form.ResponseBodykeyWord)))
                && (form.StartTime == null || x.RequestTime > form.StartTime)
                && (form.EndTime == null || x.RequestTime <= form.EndTime.Value.AddDays(1)))
            .OrderByDescending(x => x.RequestTime);


            var totalRecords = query.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var data = query.Skip((form.Page - 1) * pageSize).Take(pageSize).ToList();

            var apiLogResp = new ApiLogResp
            {
                Data = data,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                Page = form.Page
            };

            return apiLogResp;
        }

        public SysLogResp QuerySysLogList(QuerySysLogForm form)
        {
            int pageSize = 10;
            var query = _systemOperationLog.Query()
                .Where(x => 
                    (form == null || form.FunctionId == 0 || x.FunctionId == form.FunctionId)
                    && (form.StartTime == null || x.OperationTime > form.StartTime)
                    && (form.EndTime == null || x.OperationTime <= form.EndTime.Value.AddDays(1))
                    && (form.UserName == null || x.User.UserName.Contains(form.UserName)))
                .OrderByDescending(x => x.OperationTime)
                .Include(x => x.User) 
                .Include(x => x.Function);

            var totalRecords = query.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var data = query
            .Skip((form.CurrentPage - 1) * pageSize)
            .Take(pageSize)
            .Select(log => new LogDataWithUserName
            {
                LogData = log, 
                UserName = log.User != null ? log.User.FullName : null ,
                FunctionName = log.Function != null ? log.Function.FunctionName : null,
            })
            .ToList();

            var sysLogResp = new SysLogResp
            {
                Data = data,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                Page = form.CurrentPage
            };

            return sysLogResp;
        }

        public ApiLog QueryApiLogDetail(QueryApiLogDetailForm form)
        {
            ApiLog result = _ApiLogRepository.Query().Where(x => x.Id == form.ApiId).FirstOrDefault();
            return result;
        }

        /// <summary>
        /// 後台系統操作紀錄新增
        /// </summary>
        public void AddOperationLog(SystemOperationLog sol)
        {
            _systemOperationLog.Add(sol);
            _systemOperationLog.SaveChanges();
        }

        public void AddOperationLogByList(List<SystemOperationLog> logList)
        {
            _systemOperationLog.AddRange(logList);
            _systemOperationLog.SaveChanges();
        }
    }
}
