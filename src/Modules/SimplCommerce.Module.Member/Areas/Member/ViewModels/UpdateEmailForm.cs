using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class UpdateEmailForm
    {
        public string MilitaryNumber { get; set; }
       
        public string Email { get; set; }

        public string PhoneNumber { get; set; }
    }
}
