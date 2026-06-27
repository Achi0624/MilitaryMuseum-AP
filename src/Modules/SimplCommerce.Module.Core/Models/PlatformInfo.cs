using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class PlatformInfo : EntityBase
    {
        public string PlatformName { get; set; }

        public DateTime CreateDate { get; set; }
    }
}
