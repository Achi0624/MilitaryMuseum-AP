using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class Function : EntityBase
    {
        [StringLength(256)]
        public string FunctionUrl { get; set; }

        [StringLength(256)]
        public string FunctionName { get; set; }

        public int FunctionNumber { get; set; }

        public bool IsVisble { get; set; }

        [StringLength(256)]
        public string ModuleName { get; set; }

        public int ModuleNumber { get; set; }

        public IList<FunctionDetail> FunctionDetailList { get; set; } = new List<FunctionDetail>();
    }
}
