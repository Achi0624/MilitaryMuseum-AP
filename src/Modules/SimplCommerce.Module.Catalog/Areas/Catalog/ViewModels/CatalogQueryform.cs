using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class CatalogQueryform
    {
        [Required]
        public string menuName { get; set; }

        public int IsPublished { get; set; }
    }

    public class AllMenuResult
    {
        public long menuId { get; set; }

        public string menuName { get; set; }

        public bool isPublished { get; set; }

        public long? parentId { get; set; }
    }
}
