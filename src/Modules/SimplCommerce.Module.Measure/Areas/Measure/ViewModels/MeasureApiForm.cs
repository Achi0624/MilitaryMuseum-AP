using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class MeasureApiForm
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long Id { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public DateTime EndTime { get; set; }

        public int ReservationQty { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public int MaximumQty { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public long PCId { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string PCName { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string PCAddress { get; set; }
    }
}
