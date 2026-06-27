using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Orders.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class ProductScore : EntityBase
    {
        /// <summary>
        /// 商品編號
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 商品滿意度
        /// </summary>
        [Column("ProductScore")]
        public int Score { get; set; }

        /// <summary>
        /// 商品滿意度留言
        /// </summary>
        [StringLength(256)]
        public string ProductScoreReason { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public long CreatedById { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedOn { get; set; }


        public Product Product { get; set; }

        public User CreateBy { get; set; }

        public Order Order { get; set; }
    }
}
