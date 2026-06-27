using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class EditUserDataForm
    {
        public string ApiToken { get; set; }

        public string NickName { get; set; }

        public string Email { get; set; }
       
        public string PhoneNumber { get; set; }

        public string Telephone { get; set; }

        public string MobileCarrier { get; set; }

    }
}
