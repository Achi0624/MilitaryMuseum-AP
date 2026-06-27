using System;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;


namespace SimplCommerce.Module.Catalog.Models
{
    public class UserPointsSummary : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long UserId { get; set; }

        /// <summary>
        /// 身分別
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public int MemberType { get; set; }

        /// <summary>
        /// 可使用開始時間
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime ValidFrom { get; set; }

        /// <summary>
        /// 可使用結束時間
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime ValidTo { get; set; }

        /// <summary>
        /// 實發點數
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public int IssuedPoints { get; set; }

        /// <summary>
        /// 訂單花費點數
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public int RedeemedPoints { get; set; }

        /// <summary>
        /// 異動點數
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public int ModificationPoints { get; set; }

        /// <summary>
        /// 專案點數
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public int SpecialPoints { get; set; }

        /// <summary>
        /// 剩餘點數
        /// </summary>
        [Required(ErrorMessage = "The {0} field is required.")]
        public int AvailablePoints { get; set; }

        public long? CreatedById { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime CreatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime LatestUpdatedOn { get; set; }
    }
}
