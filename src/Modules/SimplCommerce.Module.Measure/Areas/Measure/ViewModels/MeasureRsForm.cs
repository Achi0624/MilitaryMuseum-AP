using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class MeasureRsForm : MeasureRsDeleteForm
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public List<TimeLocationForm> TimeLocations { get; set; } 


        public class TimeLocationForm
        {
            [Required(ErrorMessage = "The {0} field is required.")]
            public string StartTime { get; set; }

            [Required(ErrorMessage = "The {0} field is required.")]
            public string EndTime { get; set; }

            public long? Location { get; set; }

            [Required(ErrorMessage = "The {0} field is required.")]
            public int MaximumQty { get; set; }
        }

    }

    public class MeasureRsDeleteForm
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        public long PC_Id { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string StartDate { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string EndDate { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public string WeekDay { get; set; }

    }
}
