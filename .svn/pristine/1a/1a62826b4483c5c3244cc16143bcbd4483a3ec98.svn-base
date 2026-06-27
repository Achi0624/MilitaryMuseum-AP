using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class PrivilegeVm
    {
        public string Name { get; set; }
        public string NormalizedName { get; set; }
        public List<PrivilegeData> PrivilegeList { get; set;} = new List<PrivilegeData>();
    }
    public class PrivilegeData
    {
        public long FuncitonId { get; set; }
        public string FunctionUrl { get; set; }
        public string ModuleName { get; set; }
        public string FunctionName { get; set; }
        public bool IsVisble { get; set; } = false;
    }

    public class PrivilegeDetailData
    {
        public long FuncitonDetailId { get; set; }
        public long FunctionId { get; set; }
        public bool IsVisble { get; set; } = false;

        public string FunctionDetailDescription { get; set; }
    }
}
