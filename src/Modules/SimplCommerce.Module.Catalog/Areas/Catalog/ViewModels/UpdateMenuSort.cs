namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class UpdateMenuSort
    {
        public long MenuId { get; set; }

        public string MenuName { get; set; }

        public int MenuLevel { get; set; }

        public long? ParentMenuId { get; set; }
    }
}
