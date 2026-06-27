using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class MeasurePcQueryForm
    {
        public string PcType { get; set; }

        public string PcName { get; set; }
        
        public string Area { get; set; }

    }
}
