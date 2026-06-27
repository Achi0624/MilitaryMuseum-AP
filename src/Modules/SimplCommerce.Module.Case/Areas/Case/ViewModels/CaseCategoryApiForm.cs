using System;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Case.Areas.Case.ViewModels
{
    public class CaseCategoryApiForm
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long Id { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Name { get; set; }

    }
}
