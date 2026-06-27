using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    internal class ECSaleableQuantityResult
    {
        public long ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
