using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SimplCommerce.Infrastructure.Models;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.PhysicalChannel.Models
{
    public class PhysicalChannel : EntityBase
    {
        public PhysicalChannel()
        {
            CreatedOn = DateTime.Now;
            LatestUpdatedOn = DateTime.Now;
        }
        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(10)]
        public string PC_Type { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(255)]
        public string PC_Name { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(100)]
        public string StoreNo { get; set; }

        
        [StringLength(100)]
        public string Area { get; set; }

        public long? AreaId { get; set; }

        public long? CityId { get; set; }

        public CityArea? City { get; set; }

        [StringLength(255)]
        public string Address { get; set; }
       
        [StringLength(100)]
        public string Phone { get; set; }

        [StringLength(100)]
        public string ContactPerson { get; set; }

        [StringLength(20)]
        public string ContactCellPhone { get; set; }

        [StringLength(255)]
        public string ContactEmail { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public bool Status { get; set; }
        public long? CreatedById { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? LatestUpdatedById { get; set; }
        public DateTime LatestUpdatedOn { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem1 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem2 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem3 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem4 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem5 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem6 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem7 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem8 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem9 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem10 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem11 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem12 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem13 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem14 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem15 { get; set; }
        
        [Required(ErrorMessage = "The {0} field is required.")]
        public bool ServiceItem16 { get; set; }

        public User CreatedBy { get; set; }

        public User LatestUpdatedBy { get; set; }

        public string Link { get; set; }

        public string DisplayMemo { get; set; }

        /// <summary>
        /// 平均滿意度
        /// </summary>
        public decimal? ScoreAverage { get; set; }

        /// <summary>
        /// 商品評分次數
        /// </summary>
        public int? ScoreCount { get; set; }

        public PhysicalChannelMeasureData measureData { get; set; } = new PhysicalChannelMeasureData();
        public ICollection<PhysicalChannelStoreOpeningSetting> opens { get; } = new List<PhysicalChannelStoreOpeningSetting>();
        public ICollection<PhysicalChannelMultipleMeasureLocation> locations { get; } = new List<PhysicalChannelMultipleMeasureLocation>();
    }
}
