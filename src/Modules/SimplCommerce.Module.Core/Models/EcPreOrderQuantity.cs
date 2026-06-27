using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Catalog.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class EcPreOrderQuantity : EntityBase
    {
        public long ProductId { get; set; }

        public Product Product { get; set; }

        public string BarCode { get; set; }

        public DateTime PreOrderShippingDate { get; set; }

        public int PreOrderQuantity { get; set; }

        public long ParentProductId { get; set; }

        public long CreatedById { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long LatestUpdatedById { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        /// <summary>
        /// 是否為保留庫存
        /// 0 是
        /// 1 不是
        /// 2 停用
        /// </summary>
        public int IsFinal { get; set; }
    }
}
