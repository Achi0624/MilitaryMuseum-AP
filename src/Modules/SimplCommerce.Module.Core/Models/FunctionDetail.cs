using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class FunctionDetail : EntityBase
    {
        public long FunctionId { get; set; }
        public bool IsVisble { get; set; }
        [StringLength(1000)]
        public string FunctionDetailDescription { get; set; }
    }
}
