using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class SendMessageConfig : EntityBase
    {
        public string ConfigName { get; set; }

        public bool IsPush { get; set; }

        public bool IsSms { get; set; }

        public bool IsEmail { get; set; }
    }
}
