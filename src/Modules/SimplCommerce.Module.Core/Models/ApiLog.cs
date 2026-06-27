using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class ApiLog : EntityBase
    {
        public long ApiId { get;set; }

        public int RequestSystem { get; set; }
        
        [StringLength(256)]
        public string RequestIp { get; set; }
        
        public DateTime RequestTime { get; set; }

        [StringLength(256)]
        public string RequestMethod { get; set; }

        //[StringLength(1000)]
        public string RequestHeader { get; set; }

        public string RequestBody { get; set; }

        public int? ResponseSystem { get; set; }

        [StringLength(256)]
        public string ResponseIp { get; set; }

        public DateTime? ResponseTime { get; set; }

        [StringLength(256)]
        public string ResponseStatusCode { get; set; }

        //[StringLength(1000)]
        public string ResponseHeader { get; set; }

        public string ResponseBody { get; set; }

        [StringLength(450)]
        public string ErrorMessages { get; set; }
    }
}
