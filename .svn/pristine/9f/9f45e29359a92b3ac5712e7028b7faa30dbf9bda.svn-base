using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class UserVerification : EntityBase
    {
        public long UserId { get; set; }

        public string PhoneNumber { get; set; }

        public int Type { get; set; }

        [StringLength(10)]
        public string VerificationCode { get; set; }

        public DateTime VerificationCodeExpirationTime { get; set; }

        public bool IsAvailable { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
