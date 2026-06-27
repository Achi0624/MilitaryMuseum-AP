using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class ApiLogResp
    {
        public List<ApiLog> Data{get; set;}
        public int Page { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
    }

    public class SysLogResp
    {
        public List<LogDataWithUserName> Data { get; set; }
        public int Page { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
    }

    public class LogDataWithUserName
    {
        public SystemOperationLog LogData { get; set; }
        public string UserName { get; set; }
        public string FunctionName { get; set; }
        
    }
}
