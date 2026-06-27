using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class RegisterUserForm
    {
        public string MilitaryNumber { get; set; }

        public string UserName { get; set; }

        public DateTime Birthday { get; set; }
       
        public string Email { get; set; }

        public string Password { get; set; }

        public string CheckPassword { get; set; }

        public string PhoneNumber { get; set; }

        public int MemberType { get; set; }

    }

    public class RegisterDependentsUserForm
    {
        public string MilitaryNumber { get; set; }

        public string UserName { get; set; }

        public DateTime Birthday { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string CheckPassword { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public int? CityId { get; set; }

        public int? AreaId { get; set; }

        public int? Sex { get; set; }

        public string Identity { get; set; }

    }
}
