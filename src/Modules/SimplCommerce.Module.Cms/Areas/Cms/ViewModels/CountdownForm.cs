using System;
using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class CountdownForm
    {
        public int? CarouselChangeSecond { get; set; }

        public DateTime? Countdown { get; set; }

        public List<CountdownItemForm> countdownItems = new List<CountdownItemForm>();

        public int displayOrder { get; set; }

        public bool isPublish { get; set; }
    }
    
    public class CountdownItemForm
    {
        public string Image { get; set; }

        public string ImageUrl { get; set; }

        public string LinkUrl { get; set; }

        public int Sort { get; set; }

        public long ProductId { get; set; }

        public string ProductName { get; set; }

        public string SalePrice { get; set; }

        public string OriginalPrice { get; set; }

        public int IsWish { get; set; }

        public string PublishStartTime { get; set; }

        public string PublishEndTime { get; set; }
    }
   
}
