using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Orders.Models
{
    public class OrderDiscountDetail : EntityBase
    {
        /// <summary>
        /// 原訂單折扣明細序號
        /// </summary>
        public long? OriginalODDId { get; set; }

        /// <summary>
        /// 訂單序號
        /// </summary>
        public long OrderId { get; set; }

        public Order Order { get; set; }

        /// <summary>
        /// 折扣類別
        /// </summary>
        public int DiscountType { get; set; }

        /// <summary>
        /// 訂單明細序號
        /// </summary>
        public long OPDId { get; set; }

        /// <summary>
        /// 商品序號
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品條碼
        /// </summary>
        [StringLength(32)]
        public string BarCode { get; set; }

        /// <summary>
        /// 折扣金額(含稅)
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 紅利點數
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        [StringLength(1000)]
        public string Note { get; set; }
    }
}
