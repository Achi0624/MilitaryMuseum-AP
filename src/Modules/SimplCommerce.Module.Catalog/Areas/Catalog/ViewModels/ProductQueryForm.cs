using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductQueryForm
    {
        public int ItemsPerPage;

        public string Name { get; set; }
        public bool? HasOptions { get; set; }
        public bool? IsVisibleIndividually { get; set; }
        public bool? IsPublished { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string MainCategory {  get; set; }
        public string MediumCategory { get; set; }
        public string MilitaryNumber { get; set; }
        public string BarCode { get; set; }
        public string AllowedSaleType { get; set; }
        public int page { get; set; }
    }
}
