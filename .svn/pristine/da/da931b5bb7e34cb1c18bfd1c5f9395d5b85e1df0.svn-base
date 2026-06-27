using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;

namespace SimplCommerce.Module.Member.Models
{
    public class PaymentAdjustmentRecord : EntityBase
    {
        public long UserId { get; set; }

        public DateTime AdjustmentTime { get; set; }

        public int OrderSource { get; set; }

        public bool IsAdd { get; set; }

        [StringLength(100)]
        public string AdjustmentMemo { get; set; }

        [StringLength(32)]
        public string OrderNo { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int AdjustmentPayment { get; set; }

        public DateTime? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public User LatestUpdatedBy { get; set; }

        public int PaymentMethod { get; set; }
    }
}
