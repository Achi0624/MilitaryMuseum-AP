using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ExportProductForm
    {
        public string Name { get; set; }
        public string Barcode { get; set; }
        public int SaleableQuantity { get; set; }
    }
}
