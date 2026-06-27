using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using System;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.Measure.Models
{
    public class ReservationSetting : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long PC_Id { get; set; }

        public PhysicalChannel.Models.PhysicalChannel PC { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
          public DateTime Date { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime EndTime { get; set; }

        public long? PC_MMLId { get; set; }

        public PhysicalChannelMultipleMeasureLocation PCMML { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int MaximumQty { get; set; }

        public int ReservationQty { get; set; }

        public DateTime? ModifiedTime { get; set; }

        public long? ModifiedUserId { get; set; }

        public User ModifiedUser { get; set; }

    }
}
