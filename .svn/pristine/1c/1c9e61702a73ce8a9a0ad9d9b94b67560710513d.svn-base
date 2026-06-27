using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class Bonus_AdjustmentRecord : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long UserId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime AdjustmentTime { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(3)]
        public string AdjustmentSource { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public bool IsAdd { get; set; }

        [StringLength(100)]
        public string? AdjustmentMemo { get; set; }

        [StringLength(32)]
        public string? OrderNo { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int AdjustmentBonus { get; set; }

        public int? OriginalBonus { get; set; }

        public int? ResultBonus { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public int BonusYear { get; set; }
    }
}
