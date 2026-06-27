using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Measure.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class MeasurePcForm
    {
        public long PcId { get; set; }
        public string PcName { get; set; }
        public string PcArea { get; set; }
        public string PcType { get; set; }
        public string ContactPerson { get; set; }
        public string ModyfiedBy { get; set; }
        public string ModyfiedTime { get; set; }
    }
}
