using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class ProductForm
    {
        public ProductVm Product { get; set; } = new ProductVm();

        public IFormFile ThumbnailImage { get; set; }

        public IList<IFormFile> ProductImages { get; set; } = new List<IFormFile>();

        public IList<IFormFile> ProductDocuments { get; set; } = new List<IFormFile>();

        //應該是只要一筆生產履歷即可，但設計上有困難，Product Api 那邊用 FirstOrDefault
        public IList<IFormFile> ProductHistoryDocuments { get; set; } = new List<IFormFile>();

    }
}
