using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models
{
    public class UserClothingSize : EntityBase
    {
        public long UserId { get; set; }
        public long LatestUpdatedById { get; set; }
        public DateTime LatestUpdateOn { get; set; }
        public string LatestUpdatedByStoreNo { get; set; }
        public DateTime? LatestUpdatedByStoreOn { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public string Shoe { get; set; }
        public decimal Head { get; set; }
        public decimal Neck { get; set; }
        public decimal Sleeve { get; set; }
        public decimal Waist { get; set; }
        public decimal Hip { get; set; }
        public decimal Thigh { get; set; }
        public decimal Inseam { get; set; }
        public string UpperMeasurementsData { get; set; }
        public string LowerMeasurementsData { get; set; }
        public string CoatMeasurementsData { get; set; }
        public string OtherMeasurementsData { get; set; }
    }
}
