using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Faq.Areas.Faq.ViewModels
{
    public class FaqItemForm
    {
        public FaqItemForm()
        {
            IsPublished = true;
        }

        public long Id { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Content { get; set; }

        public bool IsPublished { get; set; }
        
        public long CategoryId { get; set; }

        public int Sort { get; set; }
    }
}
