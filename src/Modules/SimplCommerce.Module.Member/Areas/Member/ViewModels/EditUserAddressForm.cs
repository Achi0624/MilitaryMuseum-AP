using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class EditUserAddressForm
    {
        public string ApiToken { get; set; }

        public string? UserAddrId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string ContactName { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string CityId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string AreaId { get; set; }

    }
}
