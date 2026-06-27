using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.PhysicalChannel.Areas.Channel.ViewModels
{
    public class PhysicalChannelEditFrom
    {
       public PhysicalChannelFrom data { get; set; }
        public MeasureDataFrom measureData { get; set;}
        public List<LocationFrom> locations { get; set;}
        public List<OpeningSettingFrom> opens { get; set; }


        public class PhysicalChannelFrom
        {
            public long? id { get; set; }
            public string pC_Name { get; set; }
            public string pC_Type { get; set; }
            public string userIp { get; set; }
            public string storeNo { get; set; }
            public long cityId { get; set; }
            public string area { get; set; }
            public string address { get; set; } 
            public string phone { get; set; }
            public string contactPerson { get; set; }
            public string contactCellPhone { get; set; }
            public string contactEmail { get; set; }
            public bool status { get; set; }
            public string Link { get; set; }
            public string DisplayMemo { get; set; }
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
        }

        public class MeasureDataFrom
        {
            public string contactPerson { get; set; }
            public string contactCellPhone { get; set; }
            public string contactEmail { get; set; }
        }
        public class LocationFrom
        {
            public string name { get; set; }
            public string address { get; set; }
        }
        public class OpeningSettingFrom
        {
            public string openWeek { get; set; }
            public string openingTime { get; set; }
            public string closingTime { get; set; }
            public bool status { get; set; }

        }
    }
}
