using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Member.Models
{
    public class ApiToken : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long UserId { get; set; }

        public User User { get; set; }

        [StringLength(50)]
        public string Token { get; set; }

        [StringLength(100)]
        public string AesKey { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime CreateDate { get; set; }

        public DateTime? ExpiredDate { get; set; }

        [StringLength(20)]
        public string IP { get; set; }

        [StringLength(256)]
        public string DeviceInfo { get; set; }

        [StringLength(256)]
        public string DeviceToken { get; set; }

        [StringLength(16)]
        public string DeviceType { get; set; }
    }
}
