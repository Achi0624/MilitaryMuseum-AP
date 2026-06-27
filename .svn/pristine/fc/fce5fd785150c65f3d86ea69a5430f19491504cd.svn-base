using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using static SimplCommerce.Module.Core.Services.EcOrderReturnService;
using System.Threading.Tasks;
using static SimplCommerce.Module.Core.Services.MilitaryPointsService;
using System.Collections.Generic;
using System;
using SimplCommerce.Module.Member.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Core.Services
{
    public interface IApiLogService
    {
        void SaveApiLog(ApiLog apiLog);

        ApiLogResp QueryApiLogList(QueryApiLogForm form);

        SysLogResp QuerySysLogList(QuerySysLogForm form);

        ApiLog QueryApiLogDetail(QueryApiLogDetailForm form);

        void AddOperationLog(SystemOperationLog sol);

        void AddOperationLogByList(List<SystemOperationLog> logList);
    }
}
