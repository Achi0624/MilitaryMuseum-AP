namespace SimplCommerce.Module.Catalog.Areas.Catalog.ViewModels
{
    public class MenuTokenForm
    {
        public string ApiToken { get; set; }

        public string MenuId { get; set; }
    }

    public class MenuByPageTokenForm
    {
        public string ApiToken { get; set; }

        public string MenuId { get; set; }

        public int CurrentPage { get; set; } = 1;

        public bool IsReturnToList { get; set; } = false;

        public int SortType { get; set; } = 0;
    }

    public class QueryProduct
    {
        public string ApiToken { get; set; }

        public string Query { get; set; }
    }
   
}
