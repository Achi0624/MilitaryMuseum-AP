using System;
using SimplCommerce.Infrastructure.Models;


namespace SimplCommerce.Module.Catalog.Models
{
    public class UserProductAllowed : EntityBase
    {
        public int MemberType { get; set; }

        public int AllowedSaleType { get; set; }

        public long? CreatedById { get; set; }

        public DateTime CreatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public DateTime LatestUpdatedOn { get; set; }
    }
}
