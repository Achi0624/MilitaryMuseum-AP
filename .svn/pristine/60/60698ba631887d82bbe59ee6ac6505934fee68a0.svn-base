using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class ReservationForm
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public string Date { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string StartTime { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string EndTime { get; set; }
        
        public long? PC_MMLId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int MaximumQty { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public long PC_Id { get; set; }

    }
}
