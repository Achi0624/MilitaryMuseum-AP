using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class MilitaryPoints_AdjustmentRecord : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(100)]
        public string CustomerNo { get; set; }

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
        public int AdjustmentPoints { get; set; }

        public int? OriginalPoints { get; set; }

        public int? ResultPoints { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public User LatestUpdatedBy { get; set; }
        
        public int? PointsYear { get; set; }
        
        public long? UserPointsSummaryId { get; set; }

    }
}
