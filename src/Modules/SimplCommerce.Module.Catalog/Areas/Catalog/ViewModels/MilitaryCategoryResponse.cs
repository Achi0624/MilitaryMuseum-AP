using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    internal class MilitaryCategoryResponse
    {
        public int MilitaryCategoryDataCount { get; set; }
        public List<CategoryPublicMenuItem> MilitaryCategoryList { get; set; }
    }
}
