using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class OrdersClothingSize : EntityBase
    {
       public long OrderId { get; set; }

        public int MeasrueType { get; set; }

        public string Name { get; set; }

        public string Value { get; set; }

        public DateTime? CreatedOn { get; set; }

        public  DateTime? LatestUpdatedOn { get; set; }
    }
}
