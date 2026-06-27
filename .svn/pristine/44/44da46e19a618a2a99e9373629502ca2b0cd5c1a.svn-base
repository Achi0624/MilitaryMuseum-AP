using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.PhysicalChannel.Models;

namespace SimplCommerce.Module.Measure.Areas.Measure.ViewModels
{
    public class ApiPcForm
    {
        public List<SystemValue> PcTypes { get; set; }

        //public List<SystemValue> Areas { get; set; }

        public List<SystemValue> ServiceItem { get; set; } 

        public List<PCDetail> PC { get; set; } 

        public class PCDetail
        {
            public long? id { get; set; }
            public string pC_Name { get; set; }
            public string pC_Type { get; set; }
            public string StoreNo { get; set; }
            public long? cityId { get;set; }
            public string city { get; set; }
            public long? areaId { get; set; }
            public string area { get; set; }
            public string address { get; set; }
            public string phone { get; set; }
            public string contactPerson { get; set; }
            public string contactCellPhone { get; set; }
            public string contactEmail { get; set; }
            public string Link { get; set; }
            public bool status { get; set; }
            public bool serviceItem1 { get; set; }
            public bool serviceItem2 { get; set; }
            public bool serviceItem3 { get; set; }
            public bool serviceItem4 { get; set; }
            public bool serviceItem5 { get; set; }
            public bool serviceItem6 { get; set; }
            public bool serviceItem7 { get; set; }
            public bool serviceItem8 { get; set; }
            public bool serviceItem9 { get; set; }
            public bool serviceItem10 { get; set; }
            public bool serviceItem11 { get; set; }
            public bool serviceItem12 { get; set; }
            public bool serviceItem13 { get; set; }
            public bool serviceItem14 { get; set; }
            public bool serviceItem15 { get; set; }
            public bool serviceItem16 { get; set; }
            public string openingTime { get; set; }
            public string displayMemo { get; set; } 
            public List<PhysicalChannelMeasureData> PCMData { get; set; } 
            public List<PhysicalChannelMultipleMeasureLocation> PCMML { get; set; }
            public List<PhysicalChannelStoreOpeningSetting> PCSOS { get; set; } 
        }
    }

    public class GetMeasureTime
    {
        public string pcId { get; set; }

        public DateTime dateTime { get; set; }
    }
    public class GetPhysicalChannelByStoreNo
    {
        public string StoreNo { get; set; }
    }
}
