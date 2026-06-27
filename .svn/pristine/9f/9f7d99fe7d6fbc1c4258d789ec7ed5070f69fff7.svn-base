using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.WishList.Areas.WishList.ViewModels
{
    public class WishListForm
    {
        public long WishListId { get; set; }

        public List<WishListItemForm> WishListItems { get; set; } = new List<WishListItemForm>();
    }

    public class WishListItemForm
    {
        public long WishListItemId { get; set; }

        public long ProductId { get; set; }
        
        public string ProductName { get; set; }

        public string MetaTitle { get; set; }

        public int Quantity { get; set; }

        public string ProductImage { get; set; }
        
        public string ProductSalePrice { get; set; }

        public string ProductOriginalPrice { get; set; }

        public DateTimeOffset ItemLatestUpdatedOn { get; set; }
        public int? MilitaryPointsYealyQuantity { get; set; }

    }
}
