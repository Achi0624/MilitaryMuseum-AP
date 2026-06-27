using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseListResult
    {
        public List<CaseModel> Data { get; set; }

        public int TotalPages { get; set; }

        public int TotalRecords { get; set; }

        public int Page { get; set; }

        public List<int>? Index { get; set; }  // 新增相對索引屬性

    }
}
