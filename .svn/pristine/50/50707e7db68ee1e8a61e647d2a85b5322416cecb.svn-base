using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class MilitaryPointsForm
    {
        public int MilitaryPoints { get; set; }

        public DateTime? MilitaryPointsExpirationDate { get; set; }

        public int UsedPoints { get; set; }

        public int RemainingPoints { get; set; }

        public IList<PointsRecord> Records { get; set; } = new List<PointsRecord>();

        public IList<int> YearList { get; set; } = new List<int>();

    }

    public class BonusForm
    {
        public int Bonus { get; set; }

        public IList<PointsRecord> Records { get; set; } = new List<PointsRecord>();

        public IList<int> YearList { get; set; } = new List<int>();
    }

    public class VoucherForm
    {
        public int Voucher { get; set; }

        public IList<PointsRecord> Records { get; set; } = new List<PointsRecord>();
    }

    public class PointsRecord
    {
        public long Id { get; set; }

        public DateTime AdjustmentTime { get; set; }

        public bool IsAdd { get; set; }

        public int Points { get; set; }

        public int Balance { get; set; }

        public string OrderNo { get; set; }

        public string AdjustmentMemo { get; set; }

        public string AdjustmentSource { get; set; }

    }

    public class MilitaryNoticeForm
    {
        [Required]
        public long UserId { get; set; }

        [Required]
        public int Class { get; set; }

        public int points { get; set; }

        public int? removePoints { get; set; }

        public int? verifySeniorityYear { get; set; }


        [Required]
        public bool IsPush { get; set; }

        [Required]
        public bool IsSms { get; set; }

        [Required]
        public bool IsEmail { get; set; }

        [Required]
        public bool IsRightNow { get; set; }

        public DateTime ScheduledDate { get; set; }

        public DateTime? DischargeTime { get; set; }

        public string Content { get; set; }

    }
}
