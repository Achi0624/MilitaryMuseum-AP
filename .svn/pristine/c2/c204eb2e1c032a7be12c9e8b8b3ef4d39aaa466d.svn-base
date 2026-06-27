using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Catalog.Models
{
    public class UserExperience : EntityBase
    {
        /// <summary>
        /// 類型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 通路編號
        /// </summary>
        public long? PC_Id { get; set; }

        /// <summary>
        /// 滿意度
        /// </summary>
        public int Score { get; set; }

        /// <summary>
        /// 滿意度留言
        /// </summary>
        [StringLength(1000)]
        public string ScoreReason { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public long CreatedById { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedOn { get; set; }


        public User CreateBy { get; set; }

        [ForeignKey("PC_Id")]
        public PhysicalChannel.Models.PhysicalChannel PhysicalChannel { get; set; }
    }
}
