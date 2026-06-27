using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class UserAttributeValue : EntityBase
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public long AttributeId { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
