using System.Collections.Generic;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Measure.Models;
using SimplCommerce.Module.Member.Models;
using static SimplCommerce.Module.Measure.Areas.Measure.ViewModels.ApiPcForm;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class CityPhysicalChannelForm
    {
        public CityArea city { get; set; }
        public List<PCDetail> pcDetailList { get; set; }
    }
}
