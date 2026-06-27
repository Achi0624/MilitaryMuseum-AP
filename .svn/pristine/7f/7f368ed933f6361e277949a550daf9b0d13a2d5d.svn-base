using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.PhysicalChannel.Models
{
    public class PhysicalChannelMeasureData : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long PC_Id { get; set; }

        [StringLength(100)]
        public string ContactPerson { get; set; }

        [StringLength(20)]
        public string ContactCellPhone { get; set; }

        [StringLength(255)]
        public string ContactEmail { get; set; }
    }
}
