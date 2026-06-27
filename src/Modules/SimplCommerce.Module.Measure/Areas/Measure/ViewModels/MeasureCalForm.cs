using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Measure.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class MeasureCalForm
    {
        public List<ReservationSetting> RSList { get; set; }

        public PhysicalChannel.Models.PhysicalChannel PC { get; set; }

        public List<SystemValue> PcTypes { get; set; }

        public List<string> OrderNoList { get; set; }
    }
}
