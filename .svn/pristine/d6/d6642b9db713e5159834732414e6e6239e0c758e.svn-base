using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.PhysicalChannel.Models
{
    public class PhysicalChannelMultipleMeasureLocation : EntityBase
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long PC_Id { get; set; }

        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Address { get; set; }
    }
}
