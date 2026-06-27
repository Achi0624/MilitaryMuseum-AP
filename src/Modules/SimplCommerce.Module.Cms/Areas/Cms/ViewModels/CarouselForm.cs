using System.Collections.Generic;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class CarouselForm
    {
        public int? CarouselChangeSecond { get; set; }

        public List<CarouselItemForm> carouselItems = new List<CarouselItemForm>();

        public int displayOrder { get; set; }

        public bool isPublish { get; set; }
    }

    public class CarouselItemForm
    {
        public string Image { get; set; }

        public string ImageUrl { get; set; }

        public string LinkUrl { get; set; }

        public int Sort { get; set; }
        
        public string PublishStartTime { get; set; }

        public string PublishEndTime { get; set; }

        public bool IsPublicShow { get; set; } = false;

        public bool IsPublished { get; set; }
    }
}
