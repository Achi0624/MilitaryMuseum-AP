using System;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.CaseCategory.Areas.CaseCategory.ViewModels
{
    public class CaseCategoryForm
    {
        public long? Id { get; set; }


        [Required(ErrorMessage = "The {0} field is required.")]
        public string Name { get; set; }


        public bool IsPublished { get; set; }

        public long CreatedById { get; set; }

        public DateTime CreatedOn { get; set; }

        public long LatestUpdatedById { get; set; }

        public DateTime LatestUpdatedOn { get; set; }
    }
}
