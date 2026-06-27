using System;
using System.ComponentModel.DataAnnotations;

namespace SimplCommerce.Module.Core.Areas.Core.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "帳號欄位為必填。")]
        [EmailAddress(ErrorMessage = "The Account field is not a valid e-mail address.")]
        [Display(Name = "Account")]
        public string Account { get; set; }

        [Required(ErrorMessage = "密碼欄位為必填。")]
        [DataType(DataType.Password)]
        public string Hash { get; set; }

        public bool IsApp { get; set; } = false;

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }

        [Required(ErrorMessage = "驗證碼欄位為必填。")]
        public string CheckCode { get; set; }

        public string SessId { get; set; }
    }
}
