using Microsoft.AspNetCore.Http;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class Catalogform
    {
        public long Id { get; set; }

        public string menuName { get; set; }

        public int menuLevel { get; set; }

        public long? parentMenuId { get; set; }

        public string menuType { get; set; }

        public bool IsPublished { get; set; }

        public string ImageUrl { get; set; }

        public string ImageName { get; set; }

        public IFormFile ImageFile { get; set; }
    }
}
