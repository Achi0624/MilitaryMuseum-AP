using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Xml.Linq;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class LoginCheckForm
    {
        [Required(ErrorMessage = "The Account field is required.")]
        [EmailAddress(ErrorMessage = "The Account field is not a valid e-mail address.")]
        [Display(Name = "Account")]
        public string Account { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [DataType(DataType.Password)]
        public string Hash { get; set; }

        public bool IsApp { get; set; } = false;

        public string Code { get; set; }    
    }
}
