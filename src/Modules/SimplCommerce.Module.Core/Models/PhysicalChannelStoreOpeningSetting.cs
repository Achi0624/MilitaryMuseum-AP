using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.PhysicalChannel.Models
{
    public class PhysicalChannelStoreOpeningSetting : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long PC_Id { get; set; }

        [StringLength(10)]
        public string OpenWeek { get; set; }

        [StringLength(10)]
        public string OpeningTime { get; set; }

        [StringLength(10)]
        public string ClosingTime { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public bool Status { get; set; }
    }
}
