using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductFileEditForm
    {
        public long FileId { get; set; }

        public IFormFile ProductFile { get; set; }
    }

    public class ProductFileAddForm
    {
        public long ProductId { get; set; }

        public int FileDisplayPlace { get; set; }

        public IFormFile ProductFile { get; set; }
    }
}
