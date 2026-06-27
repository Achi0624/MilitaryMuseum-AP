using System;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;

namespace SimplCommerce.Module.Faq.Areas.Faq.ViewModels
{
    public class FaqCategoryForm
    {
        public FaqCategoryForm()
        {
            IsPublished = true;
        }

        public long Id { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Name { get; set; }

        public string? MetaTitle { get; set; }

        public string? MetaKeywords { get; set; }

        public string? MetaDescription { get; set; }

        public bool IsPublished { get; set; }

        public int Sort { get; set; }

        public DateTime? CreatedOn { get; set; }

    }
}
