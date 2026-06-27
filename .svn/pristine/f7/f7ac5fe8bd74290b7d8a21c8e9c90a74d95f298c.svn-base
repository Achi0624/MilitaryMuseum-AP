using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class UserWishList : EntityBase
    {
        /// <summary>
        /// 最高可接受價格
        /// </summary>
        public int? HighestAcceptedPrice { get; set; }

        /// <summary>
        /// 說明
        /// </summary>
        [StringLength(1000)]
        public string Content { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public long CreatedById { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedOn { get; set; }


        public User CreateBy { get; set; }
    }
}
