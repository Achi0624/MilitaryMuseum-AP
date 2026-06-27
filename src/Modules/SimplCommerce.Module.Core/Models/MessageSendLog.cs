using System;
using SimplCommerce.Infrastructure.Models;

namespace SimplCommerce.Module.Core.Models;

public class MessageSendLog : EntityBase
{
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
    /// 是否使用Html郵件
    /// </summary>
    public bool? IsHtml { get; set; }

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
    /// 使用者id
    /// </summary>
    public long? UserId { get; set; }

    /// <summary>
    /// 電子信箱
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// 手機號碼
    /// </summary>
    public string PhoneNumber { get; set; }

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
    /// 錯誤訊息
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public DateTime? CreatedOn { get; set; }

    /// <summary>
    /// 是否已讀
    /// </summary>
    public bool? IsRead { get; set; }

    /// <summary>
    /// 已讀時間
    /// </summary>
    public DateTime? ReadTime { get; set; }

    /// <summary>
    /// APP推播URL
    /// </summary>
    public string AppNoticeUrl { get; set; }

    /// <summary>
    /// 訊息Click URL
    /// </summary>
    public string ClickUrl { get; set; }

    /// <summary>
    /// 最後修改時間
    /// </summary>
    public DateTime? LatestUpdatedOn { get; set; }

    /// <summary>
    /// 最後修改人
    /// </summary>
    public long? LatestUpdatedById { get; set; }

    /// <summary>
    /// 建立人
    /// </summary>
    public long? CreatedById { get; set; }

    /// <summary>
    /// 批次訊息ID
    /// </summary>
    public long? System_MsbId { get; set; }
}
