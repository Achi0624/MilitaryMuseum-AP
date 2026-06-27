using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class WidgetFile : EntityBase
    {
        [StringLength(32)]
        public string WidgetId { get; set; }

        [StringLength(450)]
        public string Image { get; set; }

        [StringLength(450)]
        public string ImageUrl { get; set; }

        public int Sort { get; set; }
            
        public DateTime PublishStartTime { get; set; }

        public DateTime PublishEndTime { get; set; }

        public DateTime CreateOn { get; set; }

        public string LinkUrl { get; set; }

        public bool? IsPublicShow { get; set; }
    }
}
