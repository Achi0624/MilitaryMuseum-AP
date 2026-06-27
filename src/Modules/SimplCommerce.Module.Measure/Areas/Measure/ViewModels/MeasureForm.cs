using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Measure.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class MeasureForm
    {
        public List<MeasurePcForm> DataList { get; set; }

        public List<SystemValue> PcTypes { get; set; }
        
        public List<SystemValue> Areas { get; set; }
    }
}
