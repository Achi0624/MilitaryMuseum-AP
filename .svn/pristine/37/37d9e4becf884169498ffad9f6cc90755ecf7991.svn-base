using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models;

public class MessageSendBatch : EntityBase
{
    /// <summary>
    /// 發送對象類別：0.全部 1.現役軍人 2.退伍軍人 3.軍人眷屬 4.個人代碼 5.電話號碼 6.軍校生(20250312加入)
    /// </summary>
    public int SendClass { get; set; }

    /// <summary>
    /// 個人代碼清單，SendClass = 4時，此欄位必填，多筆時使用半形逗號「,」隔開
    /// </summary>
    public string MilitaryNumberList { get; set; }

    /// <summary>
    /// 個人代碼清單，SendClass = 5時，此欄位必填，多筆時使用半形逗號「,」隔開
    /// </summary>
    public string PhoneNumberList { get; set; }

    /// <summary>
    /// 是否寄送簡訊
    /// </summary>
    public bool IsSms { get; set; }

    /// <summary>
    /// 是否推播
    /// </summary>
    public bool IsPush { get; set; }

    /// <summary>
    /// 是否寄送Email
    /// </summary>
    public bool IsEmail { get; set; }

    /// <summary>
    /// 通知類別
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 標題
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// 內容
    /// </summary>
    public string Content { get; set; }

    /// <summary>
    /// 是否立即發送
    /// </summary>
    public bool IsRightNow { get; set; }

    /// <summary>
    /// 是否取消
    /// </summary>
    public bool? IsCancel { get; set; }

    /// <summary>
    /// 預定發送日期
    /// </summary>
    public DateTime? ScheduledDate { get; set; }

    /// <summary>
    /// 推播實際發送時間
    /// </summary>
    public DateTime? PushSendTime { get; set; }

    /// <summary>
    /// 簡訊實際發送時間
    /// </summary>
    public DateTime? SmsSendTime { get; set; }

    /// <summary>
    /// 信件實際發送時間
    /// </summary>
    public DateTime? EmailSendTime { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public DateTime? CreatedOn { get; set; }

    /// <summary>
    /// 建立人
    /// </summary>
    public long? CreatedById { get; set; }

    public User? CreatedBy { get; set; }

    /// <summary>
    /// 最後修改時間
    /// </summary>
    public DateTime? LatestUpdatedOn { get; set; }

    /// <summary>
    /// 最後修改人
    /// </summary>
    public long? LatestUpdatedById { get; set; }

    public User? LatestUpdatedBy { get; set; }

    /// <summary>
    /// Email格式是否為HTML
    /// </summary>
    public bool? IsHtml { get; set; }

    /// <summary>
    /// 發送狀態 1.未發送 2.已發送 3.取消發送
    /// </summary>
    public int SendStatus { get; set; }

}
