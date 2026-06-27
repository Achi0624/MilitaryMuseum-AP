using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels
{
    public class WidgetFormBase
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Name { get; set; }

        public long WidgetZoneId { get; set; }

        public DateTimeOffset? PublishStart { get; set; }

        public DateTimeOffset? PublishEnd { get; set; }

        public int DisplayOrder { get; set; }
    }

    public class WidgetFileForm
    {
        public string WidgetId { get; set; }

        public string Image { get; set; }

        public string ImageUrl { get; set; }

        public string LinkUrl { get; set; }

        public int Sort { get; set; }

        public DateTimeOffset PublishStartTime { get; set; }

        public DateTimeOffset PublishEndTime { get; set; }

        public IFormFile WidgetFile { get; set; }

        public bool? IsPublicShow { get; set; } = false;
    }

    public class WidgetFileEditForm
    {
        public string WidgetId { get; set; } = string.Empty;

        public string LinkUrl { get; set; } = string.Empty;

        //public int Sort { get; set; }

        public DateTimeOffset? PublishStartTime { get; set; }

        public DateTimeOffset? PublishEndTime { get; set; }

        public IFormFile WidgetFile { get; set; }
        
        public bool IsPublicShow { get; set; }
    }

    public class WidgetData
    {
        public string Image { get; set; }

        public string ImageUrl { get; set; }

        public string LinkUrl { get; set; }

        public int Sort { get; set; }

        public DateTimeOffset PublishStartTime { get; set; }

        public DateTimeOffset PublishEndTime { get; set; }

        public bool IsPublicShow { get; set; }
    }

    public class WidgetSortForm
    {
        public long WidgetFileId { get; set; }

        public int Sort { get; set; }
    }
}
