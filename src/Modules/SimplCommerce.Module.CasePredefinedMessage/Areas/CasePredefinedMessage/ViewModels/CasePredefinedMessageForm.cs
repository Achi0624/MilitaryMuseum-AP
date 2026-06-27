using System;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.CasePredefinedMessage.Areas.CasePredefinedMessage.ViewModels
{
    public class CasePredefinedMessageForm
    {
        public long? Id { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public long CategoryId { get; set;}

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public string Content { get; set; }


        public bool IsDeleted { get; set; }
        
        public long? CreatedById { get; set; }
        
        public DateTime CreatedOn { get; set; }
        
        public long? LatestUpdatedById { get; set; }
        
        public DateTime LatestUpdatedOn { get; set; }
    }
}
