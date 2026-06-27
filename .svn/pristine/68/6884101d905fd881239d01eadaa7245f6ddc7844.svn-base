using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class PlatformAuth : EntityBase
    {
        public string ApiKey { get; set; }

        public string Secret { get; set; }

        public string AuthCode { get; set; }

        public string BearerToken { get; set; }

        public int SecurityLevel { get; set; }
        
        public DateTime? ExpiresTime { get; set; }
        
        public DateTime CreateDate { get; set; }

        public DateTime ModifiedDate { get; set; }

        public long PlatformInfoId { get; set; }

        public PlatformInfo PlatformInfo { get; set; }
    }
}
