using System.Collections.Generic;

namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class CatalogDetail
    {
        public long menuId { get; set; }
    }

    public class RemoveForm
    {
        public long MenuId { get; set; }

        public long ProductId { get; set; }
    }

    public class AddForm
    {
        public long MenuId { get; set; }

        public List<long> ProductIds { get; set; }
    }

    public class SortForm
    {
        public long MenuId { get; set; }

        public List<UpdateMenuProductSort> UpdateMenuProductSorts { get; set; }
    }

    public class UpdateMenuProductSort
    {
        public long MenuId { get; set; }

        public long productId { get; set; }

        public int Sort { get; set; }
    }
}
