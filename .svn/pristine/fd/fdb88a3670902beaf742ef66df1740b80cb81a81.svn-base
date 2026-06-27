using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models;

public partial class UserMilitaryPointsDailyClose : EntityBase
{
    /// <summary>
    /// 日結日期
    /// </summary>
    public DateTime DailyCloseDate { get; set; }

    /// <summary>
    /// 使用者 ID
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 每日剩餘公費點數
    /// </summary>
    public int DailyCloseMilitaryPoints { get; set; }

    /// <summary>
    /// 最後修改時間
    /// </summary>
    public DateTime? LatestUpdatedOn { get; set; }

    /// <summary>
    /// 指關聯於點數異動表的 PK ID
    /// </summary>
    public long AdjustmentRecordStartId { get; set; }

    /// <summary>
    /// 指關聯於點數異動表的 PK ID
    /// </summary>
    public long AdjustmentRecordEndId { get; set; }
}
