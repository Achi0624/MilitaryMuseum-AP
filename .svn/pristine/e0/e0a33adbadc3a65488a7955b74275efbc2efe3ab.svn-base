using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class MilitaryPoints_SpecialAdjustment : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long UserId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int PointsYear { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public bool IsAdd { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int AdjustmentPoints { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int UsedPoints { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int RemainPoints { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int ExecuteStatus { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime CreatedOn { get; set; }

        public long? CreatedById { get; set; }
        public User CreatedBy { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }
        public User LatestUpdatedBy { get; set; }
    }
}
